using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

/// <summary>A practice player who fences: it has a weapon, a rhythm, a way to come in and go out, and it can bluff.
/// FoeSparring only teaches how to hit. This one also teaches when a blade is about to come.</summary>
sealed class Fencer
{
    static readonly string[] blades={"sword","sword","briar","axe","hammer","saber","rapier","sting","trident","crescent","winter"};
    readonly Random random;
    // Skill rolls its own dice, so a player without it does the same as ever.
    readonly Random wits;
    readonly float react,habit,pause,bluff,charge,away,misread=.07f,rethinks;
    float freeze;
    readonly int chain;
    readonly bool patient;
    bool still;
    int side;
    float hearts;
    internal readonly string Weapon;
    float lag,step,wait,hold;
    int left;
    bool seen,frozen,feint;
    Vector2 way;
    /// <summary>It stays where it is for the whole fight, or it often freezes in front of a blow.</summary>
    internal bool Stands=>still || freeze>.05f;
    /// <summary>The same player, but it never stands still and never freezes.</summary>
    internal void KeepMoving(){still=false;freeze=0;}
    /// <param name="skill">0 is anyone. Up to 1 it sees sooner, misreads and freezes less, bluffs more, waits for openings and changes its side after a hit. It keeps some habits, because people do.</param>
    internal Fencer(int seed,float skill=0)
    {
        random=new(seed);wits=new(seed^0x7a11);
        react=R(.12f,.4f);habit=R(.5f,1);side=random.Next(2)*2-1;
        pause=R(.05f,1.1f);chain=random.Next(1,5);bluff=random.Next(3)==0?R(.2f,.6f):0;
        charge=random.Next(2)==0?R(.2f,.8f):0;away=random.Next(2)==0?R(48,75):R(26,34);
        // Some stand where they are, and some wait for the foe to strike first.
        still=random.Next(8)==0;patient=random.Next(3)==0;freeze=random.Next(4)==0?R(.3f,1):0;
        Weapon=blades[random.Next(blades.Length)];
        left=chain;
        if(skill<=0)return;
        react=MathF.Max(.14f,react*(1-.55f*skill));misread*=1-.9f*skill;freeze*=1-skill;
        // Nobody good stands still for a whole fight.
        if(wits.NextDouble()<skill)still=false;
        if(wits.NextDouble()<.6f*skill)patient=true;
        if(bluff<=0 && wits.NextDouble()<.5f*skill)bluff=.2f+.4f*(float)wits.NextDouble();
        rethinks=.6f*skill;
    }
    float R(float a,float b)=>a+(b-a)*(float)random.NextDouble();
    internal void Arm(Visit v)
    {
        v.Gear.Slots[Inventory.WeaponSlot]=Weapon;
        if(Inventory.TwoHanded(Weapon))v.Gear.Slots[Inventory.ShieldSlot]=null;
    }
    /// <param name="refuge">The way out of a large blow. Without it a step to the side is enough.</param>
    /// <param name="errand">Something else that it must strike first.</param>
    /// <param name="around">It walks around what stands in the hall.</param>
    internal void Step(Visit v,Func<Vector2,bool> threat,Func<Foe,bool> open,Func<Vector2,Vector2> refuge=null,Func<Vector2,Vector2?> errand=null,bool around=false)
    {
        const float dt=1f/60;
        if(rethinks>0 && v.Hero.Hearts<hearts-.01f && wits.NextDouble()<rethinks)side=-side;
        hearts=v.Hero.Hearts;
        var feet=v.Hero.Feet;
        var foe=v.Hero.Fight.Foes.Where(f=>f.Life>0).OrderBy(f=>f.Below).ThenBy(f=>Vector2.Distance(f.Enemy,feet)).FirstOrDefault();
        if(foe==null){v.Step(dt,default,false);return;}
        var job=errand?.Invoke(feet);
        var gap=(job ?? foe.Enemy)-feet;
        float far=gap.Length();
        var to=Encounter.Unit(gap);
        var profile=WeaponCombat.For(Weapon);
        float reach=Math.Max(24,profile.Range-5);
        bool danger=threat(feet);
        if(danger && !seen){
            lag=react+(random.NextDouble()<misread?.5f:0);
            frozen=random.NextDouble()<freeze;
            way=Wit.Across(to)*(random.NextDouble()<habit?side:-side);
            step=.34f;
        }
        seen=danger;
        lag-=dt;wait-=dt;
        // A charge that has begun goes on until it is full, and then until the foe is near.
        if(v.Hero.SpecialCharging){
            hold+=dt;
            v.Hero.SpecialHeld=hold<profile.ChargeSeconds+.05f || far>reach+10 && hold<2;
            v.Step(dt,default,false,aim:gap);
            return;
        }
        if(!still && !frozen && (danger || step>0 && step<.34f) && lag<=0){
            step-=dt;
            if(refuge!=null && danger)way=Encounter.Unit(refuge(feet)-feet);
            if(!v.Hero.CanStand(feet+way*10))way=-way;
            v.Step(dt,way,false,aim:gap);
            return;
        }
        bool turn=wait<=0 && (job!=null || !foe.Below) && (!patient || job!=null || open(foe) || wait<-2.5f);
        bool hit=false;
        if(turn && far<reach && v.Hero.SwingTime<=0){
            if(left==chain && random.NextDouble()<bluff){feint=true;wait=.35f;}
            else if(charge>0 && profile.Charged && random.NextDouble()<charge){
                if(v.Hero.Special(v.Gear)){hold=0;v.Hero.SpecialHeld=true;}
                wait=pause;
            }else{
                hit=true;
                if(--left<=0){left=chain;wait=pause*R(.7f,1.3f)+profile.SwingSeconds;}
            }
        }
        // It comes in for its turn, and stays at its own distance between two turns.
        float keep=turn?Math.Min(reach-6,30):away;
        var walk=still?default:far>90 && around?v.Steer(feet,feet+gap):far>keep+3?to:far<keep-8?-to:default;
        if(feint && wait>0)walk=-to;else feint=false;
        v.Step(dt,walk,false,attack:hit,aim:gap);
    }
}

/// <summary>What a fight is worth to an enemy. Owen decides these numbers.</summary>
/// <param name="Hit">A blow of its own lands.</param>
/// <param name="Wound">It loses its whole life. A smaller wound costs its share.</param>
/// <param name="Win">The player falls.</param>
/// <param name="Step">One step to the side or back.</param>
/// <param name="Second">Each second, so that it does not only wait.</param>
/// <param name="Half">Seconds after which something counts half for a decision.</param>
internal sealed record Reward(float Hit=1,float Wound=-3,float Win=5,float Step=-.05f,float Second=-.01f,float Half=10)
{
    /// <summary>QUEST_REWARD holds the six numbers with commas between them.</summary>
    internal static readonly Reward Now=Environment.GetEnvironmentVariable("QUEST_REWARD") is {Length:>0} text &&
        Array.ConvertAll(text.Split(','),x=>float.Parse(x,System.Globalization.CultureInfo.InvariantCulture)) is {Length:6} x?new(x[0],x[1],x[2],x[3],x[4],x[5]):new();
}

/// <summary>Trains the net that chooses when an enemy strikes, waits or steps away (Poise), in whole fights with an end.
/// QUEST_TIMING is a list of kinds or "all". QUEST_OUT is a folder for the runs.</summary>
static class TimingSchool
{
    internal readonly record struct Lesson(float[] Seen,bool[] Open,int Output,float Gain,float Fade,bool Last);
    /// <summary>What happened in all fights of one player.</summary>
    internal readonly record struct Night(int Fights,int Won,float Hits,float Life,float Steps,float Strikes,float Seconds)
    {
        internal float Score=>(Hits*Reward.Now.Hit+Life*Reward.Now.Wound+Won*Reward.Now.Win+Steps*Reward.Now.Step+Seconds*Reward.Now.Second)/Fights;
    }
    internal static readonly string[] Kinds=Hordes().Concat(new[]{"Briarwolf","Archer","Sporecap","Spitter","Strawman","Neighbour","Plough Horse","Mower","Mudbell"}).Concat(BoutChecks.Rooms.Select(r=>r.Name)).ToArray();
    static IEnumerable<string> Hordes()=>HordeChecks.Kinds.Keys.Where(k=>!k.StartsWith("Mad Sailor ")).Where(k=>HordeChecks.Kinds[k]().Choices.Length>0).Order();
    /// <summary>A fight that nobody has won after this time ends without a winner.</summary>
    static float Longest(string kind)=>Boss(kind)?120:60;
    static bool Boss(string kind)=>Array.Exists(BoutChecks.Rooms,r=>r.Name==kind);
    const int Fights=5;

    /// <summary>One enemy that chooses its moment.</summary>
    /// <param name="Busy">It strikes, or it rests after a blow.</param>
    internal sealed record Chooser(Poise Poise,Action<int> Shake,Func<bool> Alive,Func<bool> Busy,Func<Vector2> At);
    /// <summary>One fight against one kind, whatever part of the game it comes from.</summary>
    internal sealed record Ring(Visit Visit,Chooser[] Pack,Func<bool> Over,Action<Fencer> Play);
    /// <summary>How many guardians are beaten where the story first brings this enemy. The practice room of the game starts there too.</summary>
    static readonly Dictionary<string,int> beaten=Kinds.ToDictionary(k=>k,k=>PracticeRoom.Foes.Where(f=>f.Net?.Name==k).Select(f=>f.Usual).DefaultIfEmpty(0).Min());
    static int Beaten(string kind)=>beaten[kind];
    internal static Ring Enter(string kind,string weapon,int seed,bool rushes=false)
    {
        var practice=new PracticeFight(null,false,true){Rushes=rushes};
        if(Boss(kind)){
            var hall=Visit.Trialled(BoutChecks.Rooms.First(r=>r.Name==kind).Area,weapon);
            // The dice of a boss begin with the falls of the traveller.
            hall.Progress.Deaths=seed;hall.Practice=practice;
            // The blows of a hidden boss cost more later in the story, and the player has more hearts then.
            hall.Progress.Victories=Visit.StoryOrder.Take(Beaten(kind)).ToArray();
            BossFair.Fill(hall);
            hall.EnterHall();
            var bout=(Bout)hall.Challenge;
            if(bout is CommanderEirik man){man.Begin();man.Body.Life=man.FullLife/2;}
            return new(hall,new[]{new Chooser(bout.Poise,_=>{},()=>!bout.Beaten,()=>bout.Open || bout.Blows.Exists(b=>!b.Landed),()=>bout.At)},()=>bout.Beaten,
                p=>p.Step(hall,at=>bout.Threat(at),_=>bout.Open && bout.Hurtable,bout.Refuge,at=>bout.Open && bout.Hurtable?null:bout.Errand(at),true));
        }
        var v=FoeSchool.Rooms[kind](practice);
        // Small enemies hit as hard as ever, but the player who meets them late has more hearts.
        v.Hero.MaxHearts=StreetRun.StartHearts+Beaten(kind);
        Chooser One(Foe body,Poise poise,Wit wit)=>new(poise,wit.Shake,()=>body.Life>0,()=>body.Attack>0,()=>body.Enemy);
        Ring Of(IEnumerable<Chooser> pack,Func<Vector2,bool> threat,Func<Foe,bool> open)=>new(v,pack.ToArray(),()=>v.Hero.Fight.Cleared || v.Transitioning,p=>p.Step(v,threat,open,v.Folk==null?null:from=>Free(v,threat,from),around:v.Folk==null && !HordeChecks.Yards.TryGetValue(v,out _)));
        if(HordeChecks.Yards.TryGetValue(v,out var horde))
            return Of(horde.Pack.Where(f=>f.Kind==kind && f.Poise!=null).Select(f=>One(f.Body,f.Poise,f.Wit)),horde.Threatens,f=>horde.Of(f)?.Open==true);
        if(v.Toad is {} toad)return new(v,new[]{new Chooser(toad.Poise,toad.Mind.Shake,()=>toad.Body.Life>0,()=>toad.State!=BellToad.Do.Rest,()=>toad.Body.Enemy)},()=>toad.Body.Life<=0,
            // A person strikes the full throat, and runs from the ring only when it is late.
            p=>p.Step(v,at=>toad.Threat(at) && !(toad.State==BellToad.Do.Swell && toad.Part<.75f),f=>f==toad.Body && (toad.Open || toad.Full),around:true));
        if(v.Folk is {} folk)return Of(folk.Band.Where(r=>r.Kind==kind).Select(r=>One(r.Body,r.Poise,r.Wit)),folk.Threatens,f=>Array.Exists(folk.Band,r=>r.Body==f && r.Open));
        var wild=((RiverTrial)v.Challenge).Pack;
        bool Shot(Vector2 at)=>v.Hero.Fight.Shot is {Reflected:false} b && Vector2.Dot(at-b.Position,b.Direction)>0 && Math.Abs(Vector2.Dot(at-b.Position,Wit.Across(b.Direction)))<18;
        return Of(wild.Pack.Where(w=>w.Kind==kind && w.Poise!=null).Select(w=>One(w.Body,w.Poise,w.Wit)),at=>wild.Threatens(at) || Shot(at),f=>f.Attack>0 && f.Attack<=Wilds.Spent);
    }

    /// <summary>The nearest place that is safe. A step to the side does not help against a scythe: go in under it, or out.</summary>
    static Vector2 Free(Visit v,Func<Vector2,bool> threat,Vector2 from)
    {
        for(int far=8;far<=56;far+=8)for(int i=0;i<12;i++){
            var p=from+new Vector2(MathF.Cos(i*MathF.Tau/12),MathF.Sin(i*MathF.Tau/12))*far;
            if(!threat(p) && v.Hero.CanStand(p))return p;
        }
        return from;
    }

    internal static (List<Lesson> Lessons,Night Night) Meet(string kind,int seed,Brain brain,float curiosity,bool learn,float skill=0)
    {
        var worth=Reward.Now;
        var player=new Fencer(seed,skill);
        if(learn && moving)player.KeepMoving();
        var lessons=new List<Lesson>();
        float[] habits=new float[Habit.Count],own=new float[Habit.Count];
        float hits=0,life=0,steps=0,strikes=0,seconds=0;
        int won=0;
        for(int fight=0;fight<Fights;fight++){
            var ring=Enter(kind,player.Weapon,seed%100_000*Fights+fight);
            var v=ring.Visit;
            player.Arm(v);
            v.Hero.ChangeHealth(v.Hero.MaxHearts);
            // The enemies keep what they know about this player. Sir Veyron has his own memory.
            habits.CopyTo(v.Progress.Habits,0);habits=v.Progress.Habits;
            own.CopyTo(v.Progress.VeyronKnows,0);own=v.Progress.VeyronKnows;
            var books=new List<(Chooser One,List<Poise.Decision> Picks,List<(float Time,float Worth)> Felt)>();
            foreach(var one in ring.Pack){
                var book=(One:one,Picks:new List<Poise.Decision>(),Felt:new List<(float Time,float Worth)>());books.Add(book);
                one.Poise.Curiosity=curiosity;one.Poise.Shake(seed*31+fight);one.Shake(seed*17+fight);
                if(!learn)continue;
                one.Poise.Sink=book.Picks.Add;
                one.Poise.Felt=(t,what,much)=>book.Felt.Add((t,much*(what==Poise.Event.Hit?worth.Hit:what==Poise.Event.Wound?worth.Wound:worth.Step)));
            }
            bool fell=false;
            int i=0;
            for(;i<60*Longest(kind) && !fell && !ring.Over();i++){
                ring.Play(player);
                fell=v.Hero.Hearts<=0 || v.Practice.Fell;
            }
            if(fell)won++;
            seconds+=i/60f;
            // The enemy counts these with and without a net, in the same way.
            foreach(var one in ring.Pack){steps+=one.Poise.Steps;hits+=one.Poise.Hits;strikes+=one.Poise.Strikes;}
            life+=ring.Pack.Average(f=>f.Poise.Lost);
            foreach(var (one,picks,felt) in books){
                // The one who still stands when the player falls has won.
                if(fell && one.Alive())felt.Add((one.Poise.Clock,worth.Win));
                // What happens between two decisions belongs to the first one. The trainer carries later things back to it.
                float Fade(float t)=>MathF.Pow(.5f,t/worth.Half);
                int from=0;
                for(int p=0;p<picks.Count;p++){
                    bool last=p==picks.Count-1;
                    float at=picks[p].Time,end=last?one.Poise.Clock:picks[p+1].Time,gain=worth.Second*(end-at);
                    while(from<felt.Count && felt[from].Time<at)from++;
                    for(;from<felt.Count && (last || felt[from].Time<end);from++)gain+=felt[from].Worth*Fade(felt[from].Time-at);
                    lessons.Add(new(picks[p].Seen,picks[p].Open,picks[p].Output,gain,Fade(end-at),last));
                }
            }
        }
        return (lessons,new(Fights,won,hits,life,steps,strikes,seconds));
    }
    static int Setting(string name,int normal)=>int.TryParse(Environment.GetEnvironmentVariable(name),out int n)?n:normal;
    static float Error(float[] x){float mean=x.Average();return MathF.Sqrt(x.Sum(v=>(v-mean)*(v-mean))/Math.Max(1,x.Length-1)/x.Length);}
    /// <summary>QUEST_MOVING=1: nobody stands still in training. The exams keep everybody.</summary>
    static readonly bool moving=Environment.GetEnvironmentVariable("QUEST_MOVING")=="1";
    /// <summary>How good the practice players are: QUEST_SKILL is a range in percent, such as 0-100. Each one has its own place in it. Without it all have skill 0.</summary>
    static readonly string able=Environment.GetEnvironmentVariable("QUEST_SKILL");
    internal static float Skill(int seed)
    {
        if(string.IsNullOrEmpty(able))return 0;
        var ends=Array.ConvertAll(able.Split('-'),t=>int.Parse(t)/100f);
        if(ends.Length!=2 || ends[0]<0 || ends[1]>1 || ends[0]>ends[1])throw new ArgumentException("QUEST_SKILL is a range such as 0-100");
        return ends[0]+(ends[1]-ends[0])*(float)new Random(seed^0x51ce).NextDouble();
    }
    internal static Night[] Exam(string kind,Brain brain,int people,int from,float curiosity=0,float skill=0)
    {
        var all=new Night[people];
        Poise.Brains[kind]=brain;
        Parallel.For(0,people,i=>all[i]=Meet(kind,from+i,brain,curiosity,false,skill).Night);
        return all;
    }
    internal static string Say(Night[] n)
    {
        float M(Func<Night,float> f)=>n.Average(f);
        float minutes=n.Sum(x=>x.Seconds)/60;
        return $"score {M(x=>x.Score):F2} ± {Error(n.Select(x=>x.Score).ToArray()):F2} a fight, wins {100*M(x=>(float)x.Won/x.Fights):F1} ± {100*Error(n.Select(x=>(float)x.Won/x.Fights).ToArray()):F1} %, {M(x=>x.Seconds/x.Fights):F0} s, hits {M(x=>x.Hits/x.Fights):F2}, steps {M(x=>x.Steps/x.Fights):F2}, strikes {n.Sum(x=>x.Strikes)/minutes:F1} a minute";
    }
    static JsonObject With(this JsonObject page,string name,JsonNode value){if(value!=null)page[name]=value;return page;}
    static Dense Copy(Mind net)=>new(Mind.Read(net.Inputs,net.Hidden,net.Outputs,net.Write()));

    /// <summary>Adam on the numbers of one small net.</summary>
    sealed class Tutor(Mind net,float rate)
    {
        readonly float[] first=new float[net.Weights.Length],second=new float[net.Weights.Length];
        internal readonly float[] Slope=new float[net.Weights.Length];
        int steps;
        /// <summary>Adds the slope of one lesson. Back is how the loss changes with each output.</summary>
        internal void Add(float[] x,float[] hidden,float[] back)
        {
            int trunk=net.Hidden*(net.Inputs+1);
            for(int j=0;j<net.Hidden;j++){
                float sum=0;
                for(int o=0;o<back.Length;o++){sum+=back[o]*net.Weights[trunk+o*(net.Hidden+1)+j];Slope[trunk+o*(net.Hidden+1)+j]+=back[o]*hidden[j];}
                sum*=1-hidden[j]*hidden[j];
                int row=j*(net.Inputs+1);
                for(int i=0;i<net.Inputs;i++)Slope[row+i]+=sum*x[i];
                Slope[row+net.Inputs]+=sum;
            }
            for(int o=0;o<back.Length;o++)Slope[trunk+o*(net.Hidden+1)+net.Hidden]+=back[o];
        }
        internal void Turn(int count)
        {
            steps++;
            float a=1-MathF.Pow(.9f,steps),b=1-MathF.Pow(.999f,steps);
            for(int i=0;i<Slope.Length;i++){
                float g=Slope[i]/count;Slope[i]=0;
                first[i]=.9f*first[i]+.1f*g;second[i]=.999f*second[i]+.001f*g*g;
                net.Weights[i]-=rate*(first[i]/a)/(MathF.Sqrt(second[i]/b)+1e-8f);
            }
        }
    }
    static float[] Odds(Mind net,float[] hidden,bool[] open)
    {
        var p=new float[net.Outputs];
        float best=float.MinValue,sum=0;
        for(int i=0;i<p.Length;i++)if(open[i])best=Math.Max(best,p[i]=net.Value(hidden,i));
        for(int i=0;i<p.Length;i++)sum+=p[i]=open[i]?MathF.Exp(p[i]-best):0;
        for(int i=0;i<p.Length;i++)p[i]/=sum;
        return p;
    }
    /// <summary>PPO: moves the odds toward decisions that went better than expected, a little at a time.</summary>
    internal static void Train(string kinds,string folder)
    {
        int rounds=Setting("QUEST_ROUNDS",40),people=Setting("QUEST_PEOPLE",400),passes=Setting("QUEST_PASSES",4),hidden=Setting("QUEST_HIDDEN",32),seed=Setting("QUEST_SEED",0),exam=Setting("QUEST_EXAM",1000);
        // How far back credit goes beyond the critic's guess, how far one round may change the odds, and how much it keeps trying things.
        float trace=Setting("QUEST_TRACE",95)/100f,clip=.2f,curious=Setting("QUEST_CURIOUS",5)/1000f;
        const int batch=512;
        if(seed is <0 or >29)throw new ArgumentException("QUEST_SEED goes from 0 to 29. The players from 30 million on are for the exams");
        if(rounds*people>1_000_000)throw new ArgumentException("One seed has a million players");
        foreach(string kind in kinds=="all"?Kinds:kinds.Split(',')){
            string home=Path.Combine(folder,BrainFile.Folder(kind)),path=Path.Combine(home,$"seed{seed}.json");
            if(File.Exists(path))continue;
            Directory.CreateDirectory(home);
            var random=new Random(seed);
            Mind Start(int outputs){
                var one=new Mind(Poise.Inputs,hidden,outputs);
                for(int i=0;i<hidden*(Poise.Inputs+1);i++)one.Weights[i]=(float)(random.NextDouble()*2-1)/MathF.Sqrt(Poise.Inputs);
                return one;
            }
            var actor=Start(Poise.Outputs);var critic=Start(1);
            // It begins close to an enemy without a net: strike when it can, and hardly ever step.
            int trunk=hidden*(Poise.Inputs+1);
            foreach(var (o,b) in new[]{(Poise.Strike,2f),(Poise.West,-4.5f),(Poise.East,-4.5f),(Poise.Back,-4.5f)})actor.Weights[trunk+o*(hidden+1)+hidden]=b;
            var act=new Tutor(actor,.001f);var judge=new Tutor(critic,.002f);
            using var log=new StreamWriter(Path.Combine(home,$"loss{seed}.csv"));
            log.WriteLine("round,step,policy,value,entropy,score,wins");
            int turns=0;
            var plain=Exam(kind,null,exam,30_000_000);
            for(int round=0;round<rounds;round++){
                var books=new (List<Lesson> Lessons,Night Night)[people];
                var now=Copy(actor);
                Poise.Brains[kind]=now;
                Parallel.For(0,people,i=>books[i]=Meet(kind,1+seed*1_000_000+round*people+i,now,0,true,Skill(1+seed*1_000_000+round*people+i)));
                var all=books.SelectMany(b=>b.Lessons).ToArray();
                // Better or worse than the critic expected, with later surprises fading back.
                var value=new float[all.Length];var more=new float[all.Length];var goal=new float[all.Length];var old=new float[all.Length];
                Parallel.For(0,all.Length,i=>{
                    value[i]=critic.Value(critic.Features(all[i].Seen),0);
                    old[i]=Odds(actor,actor.Features(all[i].Seen),all[i].Open)[all[i].Output];
                });
                for(int i=all.Length-1;i>=0;i--){
                    var l=all[i];
                    more[i]=l.Gain-value[i]+(l.Last?0:l.Fade*(value[i+1]+trace*more[i+1]));
                    goal[i]=more[i]+value[i];
                }
                float mean=more.Average(),wide=MathF.Sqrt(more.Average(m=>(m-mean)*(m-mean)))+1e-6f;
                float score=books.Average(b=>b.Night.Score),wins=books.Average(b=>(float)b.Night.Won/b.Night.Fights);
                var order=Enumerable.Range(0,all.Length).ToArray();
                for(int pass=0;pass<passes;pass++){
                    random.Shuffle(order);
                    for(int from=0;from+batch<=order.Length;from+=batch){
                        float policy=0,wrong=0,spread=0;
                        for(int k=from;k<from+batch;k++){
                            int i=order[k];var l=all[i];
                            var h=actor.Features(l.Seen);
                            var p=Odds(actor,h,l.Open);
                            float a=(more[i]-mean)/wide,ratio=p[l.Output]/Math.Max(1e-8f,old[i]);
                            bool held=a>0?ratio>1+clip:ratio<1-clip;
                            policy-=Math.Min(ratio*a,Math.Clamp(ratio,1-clip,1+clip)*a);
                            float entropy=0;
                            foreach(float q in p)if(q>0)entropy-=q*MathF.Log(q);
                            spread+=entropy;
                            var back=new float[p.Length];
                            for(int o=0;o<p.Length;o++){
                                if(!l.Open[o])continue;
                                if(!held)back[o]-=a*ratio*((o==l.Output?1:0)-p[o]);
                                if(p[o]>0)back[o]+=curious*p[o]*(MathF.Log(p[o])+entropy);
                            }
                            act.Add(l.Seen,h,back);
                            var g=critic.Features(l.Seen);
                            float miss=critic.Value(g,0)-goal[i];
                            wrong+=miss*miss;
                            judge.Add(l.Seen,g,new[]{miss});
                        }
                        act.Turn(batch);judge.Turn(batch);
                        log.WriteLine(FormattableString.Invariant($"{round},{++turns},{policy/batch:F5},{wrong/batch:F5},{spread/batch:F4},{score:F4},{wins:F4}"));
                    }
                }
                if(Setting("QUEST_WHY",0)==1 && (round%10==9 || round==0))Console.WriteLine($"  round {round}: {all.Length} decisions, {Say(books.Select(b=>b.Night).ToArray())}");
            }
            var own=Exam(kind,Copy(actor),exam,30_000_000);
            var gain=own.Zip(plain,(a,b)=>a.Score-b.Score).ToArray();
            var won=own.Zip(plain,(a,b)=>100f*(a.Won-b.Won)/a.Fights).ToArray();
            Console.WriteLine($"{kind}, seed {seed}, {Reward.Now}\n  without: {Say(plain)}\n  net:     {Say(own)}\n  gain {gain.Average():+0.00;-0.00} ± {Error(gain):F2} score, {won.Average():+0.0;-0.0} ± {Error(won):F1} % wins");
            // The exam above is always against ordinary players, so all runs can be compared. Runs with skilled ones also face the best.
            JsonNode hard=null;
            if(!string.IsNullOrEmpty(able)){
                var bare=Exam(kind,null,exam,40_000_000,0,1);var best=Exam(kind,Copy(actor),exam,40_000_000,0,1);
                var more=best.Zip(bare,(a,b)=>100f*(a.Won-b.Won)/a.Fights).ToArray();
                Console.WriteLine($"  against the best players\n  without: {Say(bare)}\n  net:     {Say(best)}\n  gain {more.Average():+0.0;-0.0} ± {Error(more):F1} % wins");
                hard=new JsonObject{["Skill"]=able,["Score"]=best.Average(n=>n.Score),["Wins"]=best.Average(n=>(float)n.Won/n.Fights),["WinsWithout"]=bare.Average(n=>(float)n.Won/n.Fights)};
            }
            File.WriteAllText(path,new JsonObject{["Hidden"]=hidden,["Fights"]=rounds*people*Fights,["Reward"]=Reward.Now.ToString(),["Score"]=own.Average(n=>n.Score),["Wins"]=own.Average(n=>(float)n.Won/n.Fights),
                ["WinsWithout"]=plain.Average(n=>(float)n.Won/n.Fights),["Weights"]=actor.Write()}.With("Best",hard).ToJsonString());
        }
    }
}
