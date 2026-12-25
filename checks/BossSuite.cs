using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Threading.Tasks;

/// <summary>One frame of a combination, as the boss's own checks read it.</summary>
/// <param name="Key">The key of this blow in Threats.</param>
/// <param name="Follows">This is the follow-up, not the first blow.</param>
/// <param name="Landed">It has come down.</param>
readonly record struct Combo(object Key,bool Follows,bool Landed);

/// <summary>What a boss with a follow-up must show, the same for all of them. A new boss needs one static field called Suite in its own checks.
/// Run (every check run, or QUEST_ONLY=suites) asks if the follow-up is fair. Prove (QUEST_PROVE=azhar, some minutes) asks if the boss is good:
/// every choice is used, none wins by itself, and the net beats random choices and the boss as it was before.</summary>
/// <param name="Key">The name in BossSchool.Pupils, in game/models and in checks/before.</param>
/// <param name="Read">The combination that runs now, or null.</param>
sealed record BossSuite(BossFair Fair,string Key,Func<IBossFight,Combo?> Read)
{
    /// <summary>Every static field called Suite in the checks. A new boss does not change this file, so branches for different bosses do not meet here.</summary>
    internal static readonly BossSuite[] All=typeof(BossSuite).Assembly.GetTypes().OrderBy(t=>t.Name,StringComparer.Ordinal)
        .Select(t=>t.GetField("Suite",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Public)?.GetValue(null)).OfType<BossSuite>().ToArray();
    internal static BossSuite Get(string key)=>Array.Find(All,s=>s.Key==key) ?? throw new ArgumentException("No suite for "+key+". Known: "+string.Join(", ",All.Select(s=>s.Key)));
    internal static void RunAll()
    {
        if(All.Length==0)throw new Exception("No boss suite was found");
        foreach(var suite in All)suite.Run();
    }

    /// <summary>The outputs that say "go on" and "stop" after the first blow.</summary>
    internal required int Go {get;init;}
    internal required int Stop {get;init;}
    /// <summary>The parts of the fight that have the combination.</summary>
    internal int[] Parts {get;init;}=new[]{1,2,3};
    /// <summary>For a boss whose move does not follow a miss: its own checks, in the place of Watch and Stubborn. They must ask for the same things: the full warning, still ground, an end and an opening.
    /// A boss whose follow-up comes after a miss never uses this.</summary>
    internal Action Fairly {get;init;}
    /// <summary>For a boss whose net has no answer that says "stop": switches the new move on and off.</summary>
    internal Action<bool> Switch {get;init;}
    /// <summary>The follow-up may not move any more for this long before it lands.</summary>
    internal float Still {get;init;}=.6f;
    /// <summary>After the follow-up the boss can be wounded within Wait seconds, and for Open seconds in all.</summary>
    internal float Wait {get;init;}=1;
    internal float Open {get;init;}=1.5f;
    /// <summary>For a boss who opens far from the traveller: the seconds that are left at the opening after the walk to it. 0 does not ask.</summary>
    internal float Walk {get;init;}
    /// <summary>For a boss whose opening ends as soon as a blow of the traveller lands: what is left of its life. Such a blow counts as a full opening.</summary>
    internal Func<IBossFight,float> Life {get;init;}
    /// <summary>The model in game/models that Prove measures.</summary>
    internal string Model {get;init;}="dense-24";
    /// <summary>The least share that each answer gets of the choices where it was allowed and another one was too, and the most fights that one forced answer may win against skilled and ordinary players.</summary>
    internal double Used {get;init;}=.03;
    internal double MostSkilled {get;init;}=.4;
    internal double MostOrdinary {get;init;}=.85;
    /// <summary>So much more of the fights against ordinary players gives a warning, not a failure.</summary>
    const double MuchHarder=.1;
    /// <summary>Between these shares of fights won by the boss before, the wins against ordinary players show whether a boss got weaker. Nearer to none or all of the fights they hardly move, and then hits in a whole fight must hold too.</summary>
    const double FewWins=.1,ManyWins=.9;
    /// <summary>The wins against ordinary players may fall by two standard errors, but never by more than this, so a test with few players cannot hide a loss.</summary>
    const double MostLost=.02;
    /// <summary>The players of Prove. No training and no search may use them.</summary>
    internal const int People=1_100_000_000;

    MindPlan Plan=>BossSchool.Pupils[Key].Plan;
    void Require(bool ok,string message){if(!ok)throw new Exception(Fair.Name+" suite: "+message);}
    /// <summary>Always gives one answer to one question. What another brain thinks of the rest stays.</summary>
    sealed class Bent(int output,Brain inner=null):Brain
    {
        internal override float[] Guess(float[] seen,bool[] allowed)
        {
            var guess=(float[])(inner?.Guess(seen,allowed) ?? new float[allowed.Length]).Clone();
            if(allowed[output])guess[output]+=1000;
            return guess;
        }
        internal override void Chose(int o,float[] seen)=>inner?.Chose(o,seen);
        internal override void Ended(Outcome end)=>inner?.Ended(end);
        internal override Brain Fresh()=>new Bent(output,inner?.Fresh());
        internal override float[] Remember()=>inner?.Remember() ?? Array.Empty<float>();
        internal override void Recall(float[] memory)=>inner?.Recall(memory);
    }
    /// <summary>Counts how often each answer was allowed next to another one, and how often it was taken then. Some answers belong to one part of the fight.</summary>
    sealed class Counted(Brain inner,long[] offered,long[] taken):Brain
    {
        bool[] open;
        internal override float[] Guess(float[] seen,bool[] allowed){open=(bool[])allowed.Clone();return inner.Guess(seen,allowed);}
        internal override void Chose(int o,float[] seen)
        {
            if(open.Count(x=>x)>1){
                for(int i=0;i<open.Length;i++)if(open[i])offered[i]++;
                taken[o]++;
            }
            inner.Chose(o,seen);
        }
        internal override void Ended(Outcome end)=>inner.Ended(end);
        internal override Brain Fresh()=>new Counted(inner.Fresh(),offered,taken);
        internal override float[] Remember()=>inner.Remember();
        internal override void Recall(float[] memory)=>inner.Recall(memory);
    }
    /// <summary>The boss before its follow-up: the net of that time, which knew fewer answers, and it always stops.</summary>
    sealed class Earlier(Brain old,int outputs,int stop):Brain
    {
        internal override float[] Guess(float[] seen,bool[] allowed)
        {
            var guess=new float[allowed.Length];
            old.Guess(seen,allowed[..outputs]).CopyTo(guess,0);
            guess[stop]+=1000;
            return guess;
        }
        internal override void Chose(int o,float[] seen){if(o<outputs)old.Chose(o,seen);}
        internal override void Ended(Outcome end){if(end.Output<outputs)old.Ended(end);}
        internal override Brain Fresh()=>new Earlier(old.Fresh(),outputs,stop);
    }

    /// <summary>Plays one part with a brain that always goes on, or always stops, and watches each combination.</summary>
    (int Follows,int Hits) Watch(int part,bool late,bool goes,int player)
    {
        var v=Fair.Door("sword",late);
        var t=(IBossFight)v.Challenge;
        t.Skip(part);t.Mind.Brain=new Bent(goes?Go:Stop);
        var random=new Random(player*7+part);
        var spar=player==0?null:new BossSpar(player,skill:random.Next(3)/2f);
        Combo? last=null;
        float landed=-9,hurt=-9,ended=-9,open=0,since=0,need=Open;
        bool followed=false,firstHurt=false;
        int follows=0,hits=0;
        string drawn=null;
        float life=0;
        for(int i=0;i<60*90 && t.Alive && t.Part==part;i++){
            float now=i/60f,before=v.Hero.Hearts;
            if(spar==null){var pad=Footwork.Careful(v,t);v.Step(1f/60,pad.Move,false,guard:pad.Guard,aim:pad.Aim);}
            else spar.Step(v,t);
            bool struck=v.Hero.Hearts<before-.01f;
            if(struck)hurt=now;
            // A potion of the player must not look like a wound, so hearts are full before each frame.
            v.Hero.ChangeHealth(9);
            var combo=Read(t);
            if(combo is {} one){
                bool begins=last is not {} was || !ReferenceEquals(was.Key,one.Key);
                if(one.Follows && begins){
                    follows++;since=now;drawn=null;
                    Require(last is {Follows:false,Landed:true},$"a follow-up in part {part} comes after a first blow that has landed, and never after another follow-up");
                    Require(!firstHurt,$"a follow-up in part {part} comes only after a miss");
                }
                if(begins)firstHurt=false;
                if(one.Landed && (begins || last is {Landed:false})){
                    landed=now;firstHurt=struck;
                    if(one.Follows){
                        Require(now-since>=Fair.Least-.02f,$"a follow-up in part {part} was marked for only {now-since:F2} s");
                        ended=now;followed=true;open=0;need=Open;life=Life?.Invoke(t) ?? 0;
                        if(struck)hits++;
                    }
                }
                if(one.Follows && !one.Landed)foreach(var threat in t.Threats().Where(x=>ReferenceEquals(x.Key,one.Key))){
                    if(threat.In>Still)continue;
                    var shape=string.Concat(Enumerable.Range(0,24*14).Select(k=>threat.Covers(new(100+k%24*12,70+k/24*12))?'1':'0'));
                    Require(drawn==null || shape==drawn,$"the ground of a follow-up in part {part} still moves {threat.In:F2} s before the blow");
                    drawn=shape;
                }
            }
            if(followed){
                // The careful player does not strike here, so nothing but the clock ends the opening.
                if(open==0 && Walk>0 && spar==null && t.Target is {} place)need=Math.Max(Open,Vector2.Distance(v.Feet,place)/StreetRun.Speed+Walk);
                if(t.Target!=null)open+=1/60f;
                if(Life!=null && open>0 && Life(t)<life)open=need;
                Require(open>0 || now-ended<Wait,$"no opening within {Wait} s after a follow-up in part {part}");
                if(open>=need || now-ended>Wait+need*2){
                    Require(open>=need,$"only {open:F2} s to strike after a follow-up in part {part}, and it takes {need:F2} s with the walk");
                    followed=false;
                }
            }
            last=combo;
        }
        return (follows,hits);
    }
    /// <summary>A careful traveller can answer a boss that has fallen in love with any one answer.</summary>
    void Stubborn()
    {
        var plan=Plan;
        var losses=BossFair.Together(plan.Outputs*2,n=>{
            var v=Fair.Door("sword",n%2==1);
            ((IBossFight)v.Challenge).Mind.Brain=new Bent(n/2);
            var (seconds,lost,part)=Fair.Fight(v,Footwork.Careful);
            Require(part==3 && seconds<240,$"a careful traveller does not finish when it always wants {Label(n/2)}");
            return lost;
        });
        for(int i=0;i<plan.Outputs;i++)Require((losses[i*2]+losses[i*2+1])/2<Fair.Careful,$"a careful traveller loses {(losses[i*2]+losses[i*2+1])/2:F1} hearts when it always wants {Label(i)}");
    }
    string Label(int output)
    {
        foreach(var (name,answers) in Plan.Heads){if(output<answers)return name+" "+output;output-=answers;}
        throw new ArgumentOutOfRangeException(nameof(output));
    }
    internal void Run()
    {
        // The obstacles are the same question for every boss.
        if(Fairly!=null){Fairly();PathChecks.Boss(Fair.Name);return;}
        // Player 0 is the careful one. The others have habits, delays and mistakes.
        var rows=BossFair.Together(Parts.Length*2*8,n=>Watch(Parts[n/16],n/8%2==1,true,n%8));
        for(int k=0;k<Parts.Length;k++)Require(rows[(k*16)..(k*16+16)].Sum(r=>r.Follows)>=10,$"part {Parts[k]} has almost no follow-ups");
        Require(BossFair.Together(Parts.Length*4,n=>Watch(Parts[n/4],n/2%2==1,false,n%2)).All(r=>r.Follows==0),"a boss that stops does not go on");
        Stubborn();
        int walks=PathChecks.Boss(Fair.Name);
        Console.WriteLine($"PASS {Fair.Name}: {rows.Sum(r=>r.Follows)} follow-ups with a full warning, only after a miss, never a third, and then an opening. No stubborn choice beats a careful traveller. {(walks==0?"Nothing solid stands in this hall":walks+" walks around obstacles")}");
    }

    // ---- Is the boss good?
    static int Number(string name,int fallback)=>int.TryParse(Environment.GetEnvironmentVariable(name),out int n)?n:fallback;
    /// <summary>What happened to each player, and how the boss chose.</summary>
    sealed record Page(double[] Wins,int[] Hits,float[] Minutes,bool[] Stops,long[] Offered,long[] Taken)
    {
        internal double Share(int output)=>Taken[output]/(double)Math.Max(1,Offered[output]);
        /// <summary>Only the players who keep moving, or only those who stop at some moment.</summary>
        internal Page Only(bool stops)
        {
            var rows=Enumerable.Range(0,Wins.Length).Where(k=>Stops[k]==stops).ToArray();
            return new(rows.Select(k=>Wins[k]).ToArray(),rows.Select(k=>Hits[k]).ToArray(),rows.Select(k=>Minutes[k]).ToArray(),rows.Select(_=>stops).ToArray(),Offered,Taken);
        }
        /// <summary>The fights of each player that count.</summary>
        internal const int Fights=3;
        internal double Rate=>Wins.Average();
        internal double Pace=>Hits.Sum()/Minutes.Sum(m=>(double)m);
        /// <summary>Hits in a whole fight. A move that only makes the fight shorter raises the pace, but not this.</summary>
        internal double Whole=>Hits.Average()/Fights;
        internal double Length=>Minutes.Average(m=>(double)m)/Fights*60;
        /// <summary>How much each player moves the pace. The mean of these is 0.</summary>
        internal double[] Pulls(){double pace=Pace,all=Minutes.Average(m=>(double)m);return Hits.Zip(Minutes,(h,m)=>(h-pace*m)/all).ToArray();}
        public override string ToString()=>Wins.Length==0?"nobody":$"wins {Rate,6:P1}, {Pace:F2} hits/min, {Whole:F2} hits a fight, {Length:F0} s a fight";
    }
    /// <summary>Real fights with one potion, four for each new player. The first one is for learning and does not count.</summary>
    Page Meet(Brain brain,int first,int people,bool skilled,bool random=false)
    {
        var pupil=BossSchool.Pupils[Key];
        var wins=new double[people];var hits=new int[people];var time=new float[people];
        long[] offered=new long[pupil.Plan.Outputs],taken=new long[pupil.Plan.Outputs];
        Parallel.For(0,people,k=>{
            long[] some=new long[offered.Length],own=new long[offered.Length];
            var bouts=BossSchool.Meet(pupil,new Counted(brain,some,own),first+k,4,m=>{m.Asleep=random;m.Curiosity=random?1:0;},parts:false,skill:skilled?1:0,real:true);
            for(int n=1;n<4;n++){wins[k]+=bouts[n].Won?1/3.0:0;hits[k]+=bouts[n].Hits;time[k]+=bouts[n].Seconds/60;}
            lock(offered)for(int i=0;i<own.Length;i++){offered[i]+=some[i];taken[i]+=own[i];}
        });
        return new(wins,hits,time,Enumerable.Range(0,people).Select(k=>new BossSpar(first+k,skill:skilled?1:0).Stops).ToArray(),offered,taken);
    }
    static double Error(double[] d){double mean=d.Average();return Math.Sqrt(d.Sum(x=>(x-mean)*(x-mean))/(d.Length-1)/d.Length);}
    /// <summary>The gain over the same players, with one standard error: share of fights won, hits a minute and hits in a whole fight.</summary>
    static (double Wins,double WinsError,double Hits,double HitsError,double Whole,double WholeError) Gain(Page a,Page b)=>
        (a.Rate-b.Rate,Error(a.Wins.Zip(b.Wins,(x,y)=>x-y).ToArray()),a.Pace-b.Pace,Error(a.Pulls().Zip(b.Pulls(),(x,y)=>x-y).ToArray()),
        a.Whole-b.Whole,Error(a.Hits.Zip(b.Hits,(x,y)=>(x-y)/(double)Page.Fights).ToArray()));
    static string Repo()
    {
        if(Directory.Exists(Path.Combine("game","chapters")))return Directory.GetCurrentDirectory();
        var folder=new DirectoryInfo(AppContext.BaseDirectory);
        while(folder!=null && !Directory.Exists(Path.Combine(folder.FullName,"game","chapters")))folder=folder.Parent;
        return folder?.FullName ?? throw new DirectoryNotFoundException("The repo");
    }
    /// <summary>QUEST_PEOPLE players of each kind. QUEST_MODELS names model files of other training seeds, with ':' in between. Each one must pass by itself.</summary>
    internal void Prove()
    {
        int people=Number("QUEST_PEOPLE",2000);
        string[] files=Environment.GetEnvironmentVariable("QUEST_MODELS") is {Length:>0} list?list.Split(':'):new[]{Path.Combine(Repo(),"game","models",Key,Model+".json")};
        var old=BrainFile.Read(File.ReadAllText(Path.Combine(Repo(),"checks","before",Key+".json")));
        Require(old.Inputs==Plan.Inputs && old.Outputs<=Stop,"the net of the earlier boss has the same inputs, and new answers stand at the end");
        var before=new Earlier(old.Levels[^1].Brain,old.Outputs,Stop);
        var blank=new Dense(new Mind(Plan.Inputs,8,Plan.Outputs));
        var troubles=new List<string>();
        Brain main=null;
        foreach(bool skilled in new[]{true,false}){
            string who=skilled?"skilled":"ordinary";
            Page chance=Meet(blank,People,people,skilled,true);
            // The boss before also chose as every boss did then.
            var sharp=FoeMind.AllSharp;
            Switch?.Invoke(false);FoeMind.AllSharp=false;
            Page was;
            try{was=Meet(before,People,people,skilled);}finally{Switch?.Invoke(true);FoeMind.AllSharp=sharp;}
            // The main score is about players who keep moving. Those who stop have a line of their own, and nothing passes because of them.
            foreach(bool stops in new[]{false,true})
                Console.WriteLine($"{who}, {(stops?"stop at some moment":"keep moving")} ({chance.Only(stops).Wins.Length} players): random choices {chance.Only(stops)}. {Fair.Name} before {was.Only(stops)}");
            var rates=new List<double>();
            foreach(string file in files){
                var model=BrainFile.Read(File.ReadAllText(file));
                Require(model.Enemy==Plan.Name && model.Inputs==Plan.Inputs && model.Outputs==Plan.Outputs,Path.GetFileName(file)+" fits this boss");
                var brain=model.Levels[^1].Brain;main??=brain;
                var page=Meet(brain,People,people,skilled);
                string name=Path.GetFileNameWithoutExtension(file);
                foreach(bool stops in new[]{false,true}){
                    var some=page.Only(stops);
                    Console.WriteLine($"  {name}, {(stops?"stop":"move")}: {some}");
                    // The best players never stop, so this group may be empty or too small for an error.
                    if(some.Wins.Length<2)continue;
                    foreach(var (rival,other) in new[]{("random choices",chance),("the boss before",was)}){
                        var gain=Gain(some,other.Only(stops));
                        Console.WriteLine($"      over {rival}: {gain.Wins*100:+0.0;-0.0} +- {gain.WinsError*100:F1} points of wins, {gain.Hits:+0.00;-0.00} +- {gain.HitsError:F2} hits/min, {gain.Whole:+0.00;-0.00} +- {gain.WholeError:F2} hits a fight");
                        if(stops)continue;
                        if(!skilled && rival!="random choices"){
                            // The new move is for the skilled. For ordinary players the boss may stay as hard as it was, but not get easier.
                            // A boss who wins sooner lands fewer hits in a whole fight, so the wins decide, and an opening too many costs wins.
                            double usual=was.Only(false).Rate;
                            if(usual is <FewWins or >ManyWins && gain.Whole<-2*gain.WholeError)troubles.Add($"{name} hits less often in a whole fight than {rival}, {who} players who keep moving, and the wins cannot show whether that matters");
                            if(gain.Wins<-Math.Min(2*gain.WinsError,MostLost))troubles.Add($"{name} wins less often than {rival}, {who} players who keep moving");
                            if(gain.Wins>MuchHarder)Console.WriteLine($"WARNING {name} wins {gain.Wins*100:F1} points more often than {rival} against ordinary players. That may be too hard for them: Owen decides");
                            continue;
                        }
                        // Wins are rare against a skilled player who moves, so the hits decide, and the wins may not fall.
                        if(gain.Hits<2*gain.HitsError)troubles.Add($"{name} does not hit more often than {rival}, {who} players who keep moving");
                        // An opening more makes the fight shorter, and then the pace goes up without one more hit.
                        if(gain.Whole<2*gain.WholeError)troubles.Add($"{name} does not hit more often in a whole fight than {rival}, {who} players who keep moving");
                        if(gain.Wins<-2*gain.WinsError)troubles.Add($"{name} wins less often than {rival}, {who} players who keep moving");
                    }
                }
                rates.Add(page.Only(false).Pace);
                for(int o=0;o<Plan.Outputs;o++){
                    if(page.Offered[o]==0)troubles.Add($"{Label(o)} is never allowed, {who}");
                    else if(page.Share(o)<Used)troubles.Add($"{Path.GetFileName(file)} takes {Label(o)} in only {page.Share(o):P1} of the choices where it is allowed, {who}");
                }
                if(file==files[0])Console.WriteLine("  taken when allowed, %: "+string.Join(", ",Plan.Heads.Select((h,head)=>h.Name+" "+string.Join("/",Enumerable.Range(Plan.First(head),h.Answers).Select(o=>(100*page.Share(o)).ToString("F0"))))));
            }
            if(files.Length>1)Console.WriteLine($"  {files.Length} training seeds, players who keep moving: {rates.Min():F2} to {rates.Max():F2} hits/min, mean {rates.Average():F2}");
            if(Environment.GetEnvironmentVariable("QUEST_FORCED")=="no")continue;
            // One answer for ever, and the net decides the rest.
            var pages=Enumerable.Range(0,Plan.Outputs).Select(o=>(Name:Label(o),Page:Meet(new Bent(o,main),People,people/4,skilled))).ToArray();
            var forced=pages.Select(p=>(p.Name,p.Page.Rate)).OrderByDescending(x=>x.Rate).ToArray();
            Console.WriteLine($"  forced answers win {forced[^1].Rate:P1} to {forced[0].Rate:P1}. The strongest: "+string.Join(", ",forced.Take(3).Select(f=>$"{f.Name} {f.Rate:P1}")));
            // Does the net know better than each fixed answer? Only told, not asked: the same players, only those who keep moving. With so many answers, one is two errors better by chance, so the line is at three.
            var free=Meet(main,People,people/4,skilled);
            if(free.Only(false).Wins.Length>1){
                var better=pages.Select(p=>(p.Name,Gain:Gain(p.Page.Only(false),free.Only(false)))).OrderByDescending(p=>p.Gain.Whole).ToArray();
                string Told((string Name,(double Wins,double WinsError,double Hits,double HitsError,double Whole,double WholeError) Gain) p)=>$"{p.Name} {p.Gain.Whole:+0.00;-0.00} +- {p.Gain.WholeError:F2} hits a fight, {p.Gain.Wins*100:+0.0;-0.0} +- {p.Gain.WinsError*100:F1} points of wins";
                var sure=better.Where(p=>p.Gain.Whole>3*p.Gain.WholeError || p.Gain.Wins>3*p.Gain.WinsError).ToArray();
                Console.WriteLine($"  on the same players who keep moving the net is {free.Only(false)}. "+(sure.Length==0?"No fixed answer is clearly better. The closest: "+Told(better[0]):"FIXED ANSWERS THAT BEAT THE NET: "+string.Join("; ",sure.Select(Told))));
            }
            foreach(var (name,rate) in forced)if(rate>(skilled?MostSkilled:MostOrdinary))troubles.Add($"{name} for ever wins {rate:P0}, {who}");
        }
        Require(troubles.Count==0,string.Join("; ",troubles));
        Console.WriteLine($"PASS {Fair.Name} beats random choices and the boss before, uses every answer"+(Environment.GetEnvironmentVariable("QUEST_FORCED")=="no"?". The forced answers were not asked":", and no answer wins by itself"));
    }
}
