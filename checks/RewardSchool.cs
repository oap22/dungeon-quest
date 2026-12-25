using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text.Json;
using System.Threading.Tasks;

/// <summary>What a boss is paid for in training. The game never sees this: it only shapes the weights.
/// Written as text, such as "hit=1 taken=.5 win=5 half=8". Whatever is not named is 0.</summary>
/// <param name="Hit">A blow that lands on the player.</param>
/// <param name="Hurt">For each heart that the player loses.</param>
/// <param name="Taken">Off for each wound that the boss takes, whatever its size.</param>
/// <param name="Life">Off for the whole life of the boss, shared out over its wounds.</param>
/// <param name="Win">The player falls.</param>
/// <param name="Loss">Off when the boss falls.</param>
/// <param name="Time">Off for each second.</param>
/// <param name="Back">Off for a shot that is sent back.</param>
/// <param name="Half">Seconds after which credit has faded by half. 0: a choice answers only for what happens until its own attack ends.</param>
/// <param name="Own">Extra weight on the result of the attack itself, beside the credit.</param>
/// <param name="Blows">Without credit: each blow that lands before the next choice of the same kind, not only whether its own attack hit.</param>
/// <param name="Open">Without credit: off for a full opening that the boss gives away in that time, and less for a smaller one.</param>
/// <param name="Plain">1: no critic takes away what the moment itself was worth. That is how the nets learn today.</param>
internal sealed record Pay(float Hit=0,float Hurt=0,float Taken=0,float Life=0,float Win=0,float Loss=0,float Time=0,float Back=0,float Half=0,float Own=0,float Plain=0,float Blows=0,float Open=0)
{
    internal static readonly string[] Names={"hit","hurt","taken","life","win","loss","time","back","half","own","plain","blows","open"};
    /// <summary>The share of its life that a boss loses in a full opening. Measured on the random fights.</summary>
    internal float Full=1;
    internal static Pay Read(string text)
    {
        var x=new float[Names.Length];
        foreach(string part in text.Split(' ',StringSplitOptions.RemoveEmptyEntries)){
            var pair=part.Split('=');
            int at=Array.IndexOf(Names,pair[0]);
            if(at<0 || pair.Length!=2)throw new ArgumentException("Unknown part of a reward: "+part);
            x[at]=float.Parse(pair[1],CultureInfo.InvariantCulture);
        }
        return new(x[0],x[1],x[2],x[3],x[4],x[5],x[6],x[7],x[8],x[9],x[10],x[11],x[12]);
    }
}

/// <summary>Compares rewards. Every reward trains the same net on the same number of fights, and all of them are judged by the same
/// outside measures on the same simulated players, never by their own totals.</summary>
static class RewardSchool
{
    // ---- What happened in one fight. No reward is in here, so one set of random fights can teach every reward.
    internal sealed class Choice { internal float[] Seen;internal int Head,Output;internal uint Open;internal float At,End=float.NaN,Harm; }
    internal sealed class Tale
    {
        internal readonly List<Choice> Choices=new();
        internal readonly List<(float At,float Hearts)> Hits=new();
        internal readonly List<(float At,float Share)> Wounds=new();
        internal float Seconds;
        /// <summary>1: the player fell. 0: the boss fell. -1: the time ran out.</summary>
        internal int End=-1;
        /// <summary>Seconds without any marked ground, and seconds in which nothing can wound the boss.</summary>
        internal float Quiet,Shut,LongestQuiet;
    }
    sealed class Same:IEqualityComparer<float[]>
    {
        internal static readonly Same Rule=new();
        public bool Equals(float[] a,float[] b)=>ReferenceEquals(a,b);
        public int GetHashCode(float[] a)=>System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(a);
    }
    /// <summary>Writes down which answers were open. The rules ask Guess right before they choose.</summary>
    sealed class Witness(Brain brain):Brain
    {
        readonly Dictionary<float[],uint> open=new(Same.Rule);
        internal override float[] Guess(float[] seen,bool[] allowed)
        {
            uint mask=0;
            for(int i=0;i<allowed.Length;i++)if(allowed[i])mask|=1u<<i;
            open[seen]=mask;
            return brain.Guess(seen,allowed);
        }
        internal uint Mask(float[] seen){open.Remove(seen,out uint mask);return mask;}
    }
    /// <summary>QUEST_MOVING=1: nobody stops in the middle of a training fight. The judges keep everybody, and the tables count both groups.</summary>
    static readonly bool Moving=Environment.GetEnvironmentVariable("QUEST_MOVING")=="1";
    static int Number(string name,int fallback)=>int.TryParse(Environment.GetEnvironmentVariable(name),out int n)?n:fallback;

    /// <summary>Real fights: one potion, until somebody falls or four minutes pass. The boss remembers the habits between them.</summary>
    /// <param name="skip">Two fights in three start in a later part, so that every part gets lessons.</param>
    internal static Tale[] Meet(BossSchool.Pupil pupil,Brain brain,int seed,int fights,float curiosity,bool skip,float skill,bool lessons,bool plain=false,bool asleep=false,bool moving=false)
    {
        const float dt=1f/60;
        var player=new BossSpar(seed,plain,skill);
        if(moving)player.KeepMoving();
        bool late=seed%2==1;
        Grudge memory=null;float[] habits=null;
        var tales=new Tale[fights];
        for(int n=0;n<fights;n++){
            var tale=tales[n]=new();
            player.Potions=1;
            var v=pupil.Door(late);
            if(memory!=null){v.Progress.Grudges[pupil.Plan.Name]=memory;v.Progress.Habits=habits;v.Progress.Deaths=n;v.MeetAgain();v.Hero.ChangeHealth(v.Hero.MaxHearts);}
            if(v.Challenge?.Peaceful==true)v.Challenge.Begin();
            var fight=v.Boss;
            // The first foe on the list is the boss itself. Its life at the door is a whole life.
            float whole=v.Hero.Fight.Foes[0].Life;
            if(skip && (seed/2+n)%3 is int part and >0)fight.Skip(part+1);
            var mind=fight.Mind;
            var eye=new Witness(brain);
            mind.Brain=eye;mind.Curiosity=curiosity;mind.Fixed=!lessons;mind.Asleep=asleep;
            memory=mind.Grudge;habits=v.Progress.Habits;
            float start=v.Hero.Clock,now=0,quiet=0;
            mind.Sink=(move,harm)=>tale.Choices.Add(new(){Seen=move.Seen,Head=move.Head,Output=move.Output,Open=eye.Mask(move.Seen),At=move.At-start,End=v.Hero.Clock-start,Harm=harm});
            var lives=new Dictionary<Foe,float>();
            foreach(var foe in v.Hero.Fight.Foes)lives[foe]=foe.Life;
            for(int i=0;i<60*240;i++){
                float before=v.Hero.Hearts;int deaths=v.Progress.Deaths;
                player.Step(v,fight);
                if(v.Progress.Deaths>deaths){now+=dt;tale.Hits.Add((now,before));tale.End=1;break;}
                now=v.Hero.Clock-start;
                if(v.Hero.Hearts<before-.01f)tale.Hits.Add((now,before-v.Hero.Hearts));
                foreach(var foe in v.Hero.Fight.Foes){
                    if(lives.TryGetValue(foe,out float had) && foe.Life<had-.001f)tale.Wounds.Add((now,(had-foe.Life)/whole));
                    lives[foe]=foe.Life;
                }
                if(fight.Threats().Any()){tale.LongestQuiet=Math.Max(tale.LongestQuiet,quiet);quiet=0;}else{quiet+=dt;tale.Quiet+=dt;}
                if(fight.Target==null)tale.Shut+=dt;
                if(!fight.Alive){tale.End=0;break;}
            }
            tale.LongestQuiet=Math.Max(tale.LongestQuiet,quiet);
            tale.Seconds=now;
        }
        return tales;
    }

    // ---- From what happened to what each choice was worth
    /// <summary>A lesson: one choice, and the pay that it earned.</summary>
    internal struct Lesson { internal float[] Seen;internal int Head,Output;internal uint Open;internal float Worth; }
    /// <summary>When the boss makes the same kind of choice again. Until then this one still counts.</summary>
    static float Until(Tale tale,Choice one)
    {
        float next=tale.Seconds+1;
        foreach(var other in tale.Choices)if(other.Head==one.Head && other.At>one.At+.001f)next=Math.Min(next,other.At);
        return next;
    }
    static float Lost(Tale tale,Choice one,float until)=>tale.Wounds.Where(w=>w.At>=one.At && w.At<until).Sum(w=>w.Share);
    /// <summary>A full opening: only one in twenty of the openings that were used at all costs the boss more.</summary>
    static float FullOpening(Tale[][] pool)
    {
        var all=pool.Take(400).SelectMany(p=>p).SelectMany(t=>t.Choices.Select(c=>Lost(t,c,Until(t,c)))).Where(x=>x>0).Order().ToArray();
        return all.Length==0?1:all[(int)(.95f*(all.Length-1))];
    }
    internal static void Score(Tale tale,Pay pay,List<Lesson> to)
    {
        // Everything that pays or costs, in the order of time.
        var bill=new List<(float At,float Worth)>();
        foreach(var (at,hearts) in tale.Hits)bill.Add((at,pay.Hit+pay.Hurt*hearts));
        foreach(var (at,share) in tale.Wounds)bill.Add((at,-pay.Taken-pay.Life*share));
        if(tale.End==1)bill.Add((tale.Seconds,pay.Win));
        if(tale.End==0)bill.Add((tale.Seconds,-pay.Loss));
        foreach(var one in tale.Choices)if(one.Harm<0)bill.Add((one.End,-pay.Back));
        float fade=pay.Half>0?MathF.Log(2)/pay.Half:0;
        for(int n=0;n<tale.Choices.Count;n++){
            var one=tale.Choices[n];
            float worth=0;
            if(pay.Half>0){
                foreach(var (at,sum) in bill)if(at>=one.At-.001f)worth+=sum*MathF.Exp(-fade*(at-one.At));
                worth-=pay.Time*(1-MathF.Exp(-fade*(tale.Seconds-one.At)))/fade;
                worth+=pay.Own*(one.Harm>0?1:0);
            }else{
                // Only its own attack: whether that one landed, and what else happened until it was over.
                worth=one.Harm>0?pay.Hit:one.Harm<0?-pay.Back:0;
                foreach(var (at,hearts) in tale.Hits)if(one.Harm>0 && MathF.Abs(at-one.End)<.05f)worth+=pay.Hurt*hearts;
                foreach(var (at,share) in tale.Wounds)if(at>=one.At && at<=one.End+.02f)worth-=pay.Taken+pay.Life*share;
                if(tale.End==1 && one.Harm>0 && tale.Seconds-one.End<.05f)worth+=pay.Win;
                if(tale.End==0 && tale.Seconds-one.End<.05f)worth-=pay.Loss;
                worth-=pay.Time*(one.End-one.At);
                if(pay.Blows!=0 || pay.Open!=0){
                    float until=Until(tale,one);
                    foreach(var (at,_) in tale.Hits)if(at>=one.At && at<until)worth+=pay.Blows;
                    worth-=pay.Open*Math.Min(1,Lost(tale,one,until)/pay.Full);
                }
            }
            to.Add(new(){Seen=one.Seen,Head=one.Head,Output=one.Output,Open=one.Open,Worth=worth});
        }
    }

    // ---- Learning. The same Mind as in the game, with Adam in small batches.
    static float Dot(ReadOnlySpan<float> a,ReadOnlySpan<float> b)
    {
        int i=0,wide=Vector<float>.Count;float sum=0;
        for(;i+wide<=a.Length;i+=wide)sum+=Vector.Dot(new Vector<float>(a[i..]),new Vector<float>(b[i..]));
        for(;i<a.Length;i++)sum+=a[i]*b[i];
        return sum;
    }
    static void Add(Span<float> to,ReadOnlySpan<float> x,float times)
    {
        int i=0,wide=Vector<float>.Count;
        for(;i+wide<=to.Length;i+=wide)(new Vector<float>(to[i..])+new Vector<float>(x[i..])*times).CopyTo(to[i..]);
        for(;i<to.Length;i++)to[i]+=x[i]*times;
    }
    static void Fit(Mind net,float[][] seen,int[] output,float[] goal,int passes,float rate,int seed)
    {
        int n=net.Inputs,h=net.Hidden,trunk=h*(n+1);
        var w=net.Weights;
        float[] slope=new float[w.Length],first=new float[w.Length],second=new float[w.Length],hidden=new float[h];
        var random=new Random(seed);
        var order=Enumerable.Range(0,seen.Length).ToArray();
        long beat=0;
        const int Batch=256;
        for(int pass=0;pass<passes;pass++){
            random.Shuffle(order);
            // Calm steps at the end.
            float calm=rate*(1-.9f*pass/Math.Max(1,passes-1));
            for(int at=0;at+Batch<=order.Length;at+=Batch){
                Array.Clear(slope);
                for(int b=0;b<Batch;b++){
                    var x=seen[order[at+b]];
                    int row=trunk+output[order[at+b]]*(h+1);
                    float sum=w[row+h];
                    for(int j=0;j<h;j++){
                        var line=w.AsSpan(j*(n+1),n);
                        hidden[j]=MathF.Tanh(Dot(line,x)+w[j*(n+1)+n]);
                        sum+=w[row+j]*hidden[j];
                    }
                    float miss=(sum-goal[order[at+b]])/Batch;
                    for(int j=0;j<h;j++){
                        float back=miss*w[row+j]*(1-hidden[j]*hidden[j]);
                        slope[row+j]+=miss*hidden[j];
                        Add(slope.AsSpan(j*(n+1),n),x,back);
                        slope[j*(n+1)+n]+=back;
                    }
                    slope[row+h]+=miss;
                }
                beat++;
                float a=1-MathF.Pow(.9f,beat),c=1-MathF.Pow(.999f,beat);
                for(int k=0;k<w.Length;k++){
                    first[k]=.9f*first[k]+.1f*slope[k];
                    second[k]=.999f*second[k]+.001f*slope[k]*slope[k];
                    w[k]-=calm*(first[k]/a)/(MathF.Sqrt(second[k]/c)+1e-8f);
                }
            }
        }
    }
    static Mind Sprout(int inputs,int hidden,int outputs,int seed)
    {
        var net=new Mind(inputs,hidden,outputs);
        var random=new Random(83+seed);
        for(int i=0;i<hidden*(inputs+1);i++)net.Weights[i]=(float)(random.NextDouble()*2-1)/MathF.Sqrt(inputs);
        return net;
    }
    /// <summary>How open the choices of a net are: 1 picks anything, 0 always the same. Nets with other rewards speak in other sizes,
    /// so each one is stretched until its choices are as open as those of today's net. Then no reward wins only by being more stubborn.</summary>
    internal static float Openness(float[][] guesses,Lesson[] some,MindPlan plan,float stretch)
    {
        double sum=0;int count=0;
        for(int k=0;k<some.Length;k++){
            int from=plan.First(some[k].Head),size=plan.Heads[some[k].Head].Answers,open=0;
            float best=float.MinValue;
            for(int i=from;i<from+size;i++)if((some[k].Open>>i&1)!=0){open++;best=Math.Max(best,guesses[k][i]);}
            if(open<2)continue;
            double all=0,h=0;
            for(int i=from;i<from+size;i++)if((some[k].Open>>i&1)!=0)all+=Math.Exp((guesses[k][i]-best)*stretch/FoeMind.Heat);
            for(int i=from;i<from+size;i++)if((some[k].Open>>i&1)!=0){double p=Math.Exp((guesses[k][i]-best)*stretch/FoeMind.Heat)/all;if(p>1e-12)h-=p*Math.Log(p);}
            sum+=h/Math.Log(open);count++;
        }
        return (float)(sum/Math.Max(1,count));
    }
    static float[][] Guesses(Mind net,Lesson[] some)=>some.Select(l=>{var f=net.Features(l.Seen);return Enumerable.Range(0,net.Outputs).Select(i=>net.Value(f,i)).ToArray();}).ToArray();

    /// <summary>One run. Random fights first, shared by all rewards of this seed, then rounds with its own choices.</summary>
    /// <param name="open">How open its choices must be, or below 0 for no change.</param>
    internal static (Mind Net,float Open) Train(BossSchool.Pupil pupil,Pay pay,int seed,Tale[][] pool,float open,Action<int,Mind> watch=null)
    {
        var plan=pupil.Plan;
        int hidden=Number("QUEST_HIDDEN",24),rounds=Number("QUEST_ROUNDS",4),people=Number("QUEST_PEOPLE",1000),passes=Number("QUEST_PASSES",3),heads=plan.Heads.Length;
        float curious=Number("QUEST_CURIOSITY",25)/100f;
        if(pay.Open!=0){pay=pay with{Full=FullOpening(pool)};Console.WriteLine($"a full opening costs {pay.Full:P1} of its life");}
        var net=Sprout(plan.Inputs,hidden,plan.Outputs,seed);
        var shelf=pool.ToList();
        float reached=0;
        for(int round=0;round<=rounds;round++){
            if(round>0){
                var now=new Dense(new Mind(plan.Inputs,hidden,plan.Outputs,(float[])net.Weights.Clone()));
                var own=new Tale[people][];
                int from=seed*1_000_000+500_000+(round-1)*people;
                Parallel.For(0,people,k=>own[k]=Meet(pupil,now,from+k,3,curious,true,Skill(from+k),false,moving:Moving));
                shelf.AddRange(own);
                // What followed a choice depends on how the boss went on, so the oldest random fights leave first.
                if(pay.Half>0)shelf.RemoveRange(0,Math.Min(people,pool.Length/rounds));
            }
            var lessons=new List<Lesson>();
            foreach(var tales in shelf)foreach(var tale in tales)Score(tale,pay,lessons);
            var seen=lessons.Select(l=>l.Seen).ToArray();
            var output=lessons.Select(l=>l.Output).ToArray();
            var goal=lessons.Select(l=>l.Worth).ToArray();
            if(pay.Plain==0){
                // The critic learns what the moment was worth whatever the boss chose. The rest is the choice's own merit.
                var critic=Sprout(plan.Inputs,hidden,heads,seed+1000+round);
                Scale(goal);
                Fit(critic,seen,lessons.Select(l=>l.Head).ToArray(),goal,passes,.003f,seed*100+round+50);
                for(int i=0;i<goal.Length;i++)goal[i]-=critic.Value(critic.Features(seen[i]),lessons[i].Head);
                Scale(goal);
            }
            net=Sprout(plan.Inputs,hidden,plan.Outputs,seed);
            Fit(net,seen,output,goal,passes,.003f,seed*100+round);
            // The same number for all choices changes nothing for them, so only the stretch matters.
            var random=new Random(seed);
            var some=Enumerable.Range(0,8000).Select(_=>lessons[random.Next(lessons.Count)]).ToArray();
            var guesses=Guesses(net,some);
            if(open>=0){
                float low=.0001f,high=1000;
                for(int i=0;i<40;i++){float mid=MathF.Sqrt(low*high);if(Openness(guesses,some,plan,mid)>open)low=mid;else high=mid;}
                for(int i=hidden*(plan.Inputs+1);i<net.Weights.Length;i++)net.Weights[i]*=low;
                reached=open;
            }else reached=Openness(guesses,some,plan,1);
            watch?.Invoke(round,net);
        }
        return (net,reached);
    }
    static void Scale(float[] x)
    {
        double mean=x.Average(),spread=Math.Sqrt(x.Average(v=>(v-mean)*(v-mean)))+1e-6;
        for(int i=0;i<x.Length;i++)x[i]=(float)((x[i]-mean)/spread);
    }
    /// <summary>Practice players of every skill, from anyone to the most careful.</summary>
    static float Skill(int seed)=>(float)new Random(seed^0x51ce).NextDouble();

    // ---- The judges. The same for every reward.
    /// <summary>One row for each simulated player: fights won, fights lost, hits, seconds, life that the boss lost, seconds of quiet, seconds shut, longest quiet.</summary>
    internal static float[][] Judge(BossSchool.Pupil pupil,Brain brain,int people,int first,float skill,bool lessons,bool random=false,bool plain=false)
    {
        var rows=new float[people][];
        Parallel.For(0,people,k=>{
            var t=Meet(pupil,brain,first+k,4,random?1:0,false,skill,lessons,plain,random);
            rows[k]=new[]{t.Count(x=>x.End==1),t.Count(x=>x.End==0),t.Sum(x=>x.Hits.Count),t.Sum(x=>x.Seconds),t.Sum(x=>x.Wounds.Sum(w=>w.Share)),t.Sum(x=>x.Quiet),t.Sum(x=>x.Shut),t.Max(x=>x.LongestQuiet)};
        });
        return rows;
    }
    /// <summary>Which simulated players stand still at some time: "880000000 300" prints seed, boss fight, small fight at skill 0, small fight at skill 1, boss fight at skill 1, boss fight at skill .5.
    /// A win against somebody who stands still says little, so the tables also count the others alone.</summary>
    internal static void Traits(string text)
    {
        if(text=="hearts"){
            foreach(string kind in TimingSchool.Kinds){var v=TimingSchool.Enter(kind,"sword",1).Visit;Console.WriteLine($"{kind}: trains with {v.Hero.MaxHearts}, {string.Join(" ",PracticeRoom.Foes.Where(f=>f.Net?.Name==kind).Select(f=>f.Usual+":"+f.Id))}");}
            return;
        }
        var part=text.Split(' ').Select(int.Parse).ToArray();
        for(int seed=part[0];seed<part[0]+part[1];seed++)
            Console.WriteLine($"{seed},{(new BossSpar(seed).Stops?1:0)},{(new Fencer(seed).Stands?1:0)},{(new Fencer(seed,1).Stands?1:0)},{(new BossSpar(seed,false,1).Stops?1:0)},{(new BossSpar(seed,false,.5f).Stops?1:0)}");
    }
    static readonly string[] Marks={"won","lost","hits","seconds","life","quiet","shut","longest"};
    static string Pack(Mind net){var b=new byte[net.Weights.Length*4];Buffer.BlockCopy(net.Weights,0,b,0,b.Length);return Convert.ToBase64String(b);}

    /// <summary>Reads lines "name | reward" from a file and trains and judges each one for every seed. Finished runs are skipped, so new lines can be added to the file.</summary>
    internal static void Run(string list)
    {
        var pupil=BossSchool.Pick();
        string boss=Environment.GetEnvironmentVariable("QUEST_BOSS"),folder=Environment.GetEnvironmentVariable("QUEST_OUT") ?? throw new ArgumentException("QUEST_OUT names the folder for the results");
        int judges=Number("QUEST_JUDGES",300),picking=Number("QUEST_FIRST",880_000_000),many=Number("QUEST_POOL_PEOPLE",3000);
        Directory.CreateDirectory(folder);
        var jobs=File.ReadAllLines(list).Where(l=>l.Contains('|')).Select(l=>(Name:l.Split('|')[0].Trim(),Pay:l.Split('|')[1].Trim())).ToArray();
        foreach(int seed in (Environment.GetEnvironmentVariable("QUEST_SEEDS") ?? "0").Split(' ',StringSplitOptions.RemoveEmptyEntries).Select(int.Parse)){
            string Place(string name)=>Path.Combine(folder,$"{boss}.{name}.{seed}.json");
            var left=jobs.Where(j=>!File.Exists(Place(j.Name))).ToArray();
            if(left.Length==0)continue;
            var blank=new Dense(new Mind(pupil.Plan.Inputs,8,pupil.Plan.Outputs));
            var clock=System.Diagnostics.Stopwatch.StartNew();
            var pool=new Tale[many][];
            Parallel.For(0,many,k=>pool[k]=Meet(pupil,blank,seed*1_000_000+k,3,1,true,Skill(seed*1_000_000+k),false,moving:Moving));
            Console.WriteLine($"{boss} seed {seed}: pool of {many*3} fights, {pool.Sum(p=>p.Sum(t=>t.Choices.Count))} choices, the boss won {pool.Average(p=>p.Average(t=>t.End==1?1.0:0)):P0}, life lost in the fights it lost {pool.SelectMany(p=>p).Where(t=>t.End==0).Average(t=>t.Wounds.Sum(w=>w.Share)):F2}, {clock.Elapsed.TotalSeconds:F0} s");
            // Today's score, trained the way it is trained today, says how open the choices of all others must be.
            string mark=Path.Combine(folder,$"{boss}.open.{seed}");
            float open;
            if(File.Exists(mark))open=float.Parse(File.ReadAllText(mark),CultureInfo.InvariantCulture);
            else{open=Train(pupil,Pay.Read("hit=1 back=2 plain=1"),seed,pool,-1).Open;File.WriteAllText(mark,open.ToString(CultureInfo.InvariantCulture));}
            Console.WriteLine($"{boss} seed {seed}: openness {open:F3}, {clock.Elapsed.TotalSeconds:F0} s");
            Parallel.ForEach(left,new ParallelOptions{MaxDegreeOfParallelism=Number("QUEST_ABREAST",4)},job=>{
                var curve=new List<object>();
                Mind net=null;
                bool random=job.Pay=="random",none=job.Pay=="none";
                if(!random && !none)net=Train(pupil,Pay.Read(job.Pay),seed,pool,open,(round,now)=>{
                    var kept=new Dense(new Mind(now.Inputs,now.Hidden,now.Outputs,(float[])now.Weights.Clone()));
                    var rows=Judge(pupil,kept,100,870_000_000,.5f,false);
                    curve.Add(new{Fights=(many+round*Number("QUEST_PEOPLE",1000))*3,Won=rows.Average(r=>r[0])/4,Hits=rows.Sum(r=>r[2])/rows.Sum(r=>r[3])*60});
                }).Net;
                Brain brain=net==null?blank:new Dense(net);
                var results=new Dictionary<string,float[][]>();
                foreach(var (name,skill,lessons) in new[]{("anyone",0f,false),("skilled",1f,false),("lessons",.5f,true)})results[name]=Judge(pupil,brain,judges,picking,skill,lessons,random);
                File.WriteAllText(Place(job.Name),JsonSerializer.Serialize(new{Boss=boss,job.Name,job.Pay,Seed=seed,Open=open,First=picking,Marks,Curve=curve,Results=results,Hidden=net?.Hidden,Weights=net==null?null:Pack(net)}));
                string Say(string group){var r=results[group];return $"{group} won {r.Average(x=>x[0])/4:P1}, {r.Sum(x=>x[2])/r.Sum(x=>x[3])*60:F2} hits/min, {r.Average(x=>x[3])/4:F0} s, quiet {r.Sum(x=>x[5])/r.Sum(x=>x[3]):P0}";}
                Console.WriteLine($"{DateTime.Now:T} {boss} {seed} {job.Name}: {Say("anyone")}; {Say("skilled")}; {Say("lessons")} ({clock.Elapsed.TotalSeconds:F0} s)");
            });
        }
    }

    // ---- The small enemies, whose second net chooses when to strike or step away (TimingSchool)
    /// <summary>Judges finished runs of tools/train_timing.sh that lie in (folder)/(reward)/(kind)/seedN.json, all on the same players. Judged runs are skipped.</summary>
    internal static void JudgeTiming(string folder)
    {
        int people=Number("QUEST_JUDGES",1000),from=Number("QUEST_FIRST",31_000_000);
        string to=Environment.GetEnvironmentVariable("QUEST_OUT") ?? throw new ArgumentException("QUEST_OUT names the folder for the results");
        Directory.CreateDirectory(to);
        foreach(string kind in TimingSchool.Kinds){
            var files=Directory.GetDirectories(folder).Order().SelectMany(d=>Directory.Exists(Path.Combine(d,BrainFile.Folder(kind)))?Directory.GetFiles(Path.Combine(d,BrainFile.Folder(kind)),"seed*.json").Order():Enumerable.Empty<string>()).ToArray();
            void Judged(string name,Brain brain,string reward)
            {
              // Ordinary players first, then the most skilled ones.
              foreach(int skill in new[]{0,1}){
                string file=Path.Combine(to,skill==0?"anyone":"best",$"{BrainFile.Folder(kind)}.{name}.json");
                if(File.Exists(file))continue;
                Directory.CreateDirectory(Path.GetDirectoryName(file));
                var all=TimingSchool.Exam(kind,brain,people,from+skill*1_000_000,0,skill);
                File.WriteAllText(file,JsonSerializer.Serialize(new{Kind=kind,Name=name,Reward=reward,First=from,Marks=new[]{"won","fights","hits","life","steps","strikes","seconds"},
                    Rows=all.Select(n=>new float[]{n.Won,n.Fights,n.Hits,n.Life,n.Steps,n.Strikes,n.Seconds})}));
                float minutes=all.Sum(n=>n.Seconds)/60,fights=all.Sum(n=>(float)n.Fights);
                Console.WriteLine($"{kind} | {name} | {(skill==0?"anyone":"best")} | won {all.Sum(n=>n.Won)/fights:P1} | hits {all.Sum(n=>n.Hits)/minutes:F1}/min | strikes {all.Sum(n=>n.Strikes)/minutes:F1}/min | {minutes*60/fights:F1} s | life lost {all.Sum(n=>n.Life)/fights:P0} | steps {all.Sum(n=>n.Steps)/minutes:F1}/min");
              }
            }
            if(files.Length>0)Judged("rule",null,"");
            foreach(string f in files){
                var page=JsonDocument.Parse(File.ReadAllText(f)).RootElement;
                string name=Path.GetFileName(Path.GetDirectoryName(Path.GetDirectoryName(f)))+"."+Path.GetFileNameWithoutExtension(f);
                Judged(name,new Dense(Mind.Read(Poise.Inputs,page.GetProperty("Hidden").GetInt32(),Poise.Outputs,page.GetProperty("Weights").GetString())),page.GetProperty("Reward").GetString());
            }
        }
    }
}
