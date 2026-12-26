using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

/// <summary>A practice opponent for the regular enemies. It has habits, delays and mistakes, and moves with the same inputs as a player.</summary>
sealed class FoeSparring
{
    readonly Random random;
    readonly float react,habit,shield,rush,slip,reach,freeze;
    readonly bool idle,swings;
    readonly int side;
    float lag,step;
    bool seen,guards,frozen;
    Vector2 way;
    internal FoeSparring(int seed)
    {
        random=new(seed);
        float R(float a,float b)=>a+(b-a)*(float)random.NextDouble();
        react=R(.1f,.42f);habit=R(.5f,1);side=random.Next(2)*2-1;
        shield=random.Next(3) switch{0=>0,1=>R(.2f,.8f),_=>1};
        rush=R(0,1);slip=R(0,.15f);reach=R(24,33);
        // Some stand still through a warning, and some never move. Without them a net learns to aim beside everybody.
        idle=random.Next(8)==0;swings=random.Next(2)==0;freeze=random.Next(4)==0?R(.3f,1):0;
    }
    internal void Step(Visit v,Func<Vector2,bool> threat)
    {
        const float dt=1f/60;
        var battle=v.Hero.Fight;
        var feet=v.Hero.Feet;
        // The nearest one, but whoever is under the ground comes last.
        Foe foe=null;float nearest=0;
        foreach(var f in battle.Foes){
            if(f.Life<=0)continue;
            float far=Vector2.Distance(f.Enemy,feet);
            if(foe==null || f.Below.CompareTo(foe.Below)<0 || f.Below==foe.Below && far.CompareTo(nearest)<0)(foe,nearest)=(f,far);
        }
        if(foe==null){v.Step(dt,default,false);return;}
        var gap=foe.Enemy-feet;
        // Half of those who never move still strike at whatever comes near. A Rootling only answers a blow.
        if(idle){v.Step(dt,default,false,attack:swings && gap.Length()<44 && !foe.Below && v.Hero.SwingTime<=0,aim:gap);return;}
        bool shot=battle.Shot is {Reflected:false} b && Vector2.Dot(feet-b.Position,b.Direction)>0;
        bool danger=threat(feet) || shot;
        if(danger && !seen){
            // It takes a moment to read a warning, and sometimes it is misread.
            lag=react+(random.NextDouble()<slip?.5f:0);
            guards=shot && random.NextDouble()<shield;
            frozen=random.NextDouble()<freeze;
            var line=shot?battle.Shot.Direction:Encounter.Unit(gap);
            way=Wit.Across(line)*(random.NextDouble()<habit?side:-side);
            step=.34f;
        }
        seen=danger;
        if(danger && frozen){v.Step(dt,default,false,aim:gap);return;}
        lag-=dt;
        if((danger || step>0 && step<.34f) && lag<=0){
            if(shot && guards){v.Step(dt,default,false,guard:true,aim:-battle.Shot.Direction);return;}
            step-=dt;
            // A wall on the favourite side sends it the other way.
            if(!v.Hero.CanStand(feet+way*10))way=-way;
            v.Step(dt,way,false,aim:gap);
            return;
        }
        float keep=foe.Attack>0 && rush<.5f?58:reach;
        bool hit=gap.Length()<36 && !foe.Below && v.Hero.SwingTime<=0;
        v.Step(dt,gap.Length()>keep?Encounter.Unit(gap):default,false,attack:hit,aim:gap);
    }
}

/// <summary>Trains one net for each kind of regular enemy and for each boss of a hidden dungeon, in the real fights, against simulated players.
/// QUEST_FOES is a list of names, "all" for the regular enemies, or "bosses". See tools/train_foes.sh.</summary>
static class FoeSchool
{
    internal sealed record Lesson(float[] Seen,int Output,float Harm);
    /// <summary>Where each kind can be met alone or with its pack. A new kind needs one line here.</summary>
    internal static readonly Dictionary<string,Func<PracticeFight,Visit>> Rooms=new(){
        ["Briarwolf"]=p=>Hall("grove/1",p),["Archer"]=p=>Hall("grove/6",p),["Sporecap"]=p=>Hall("grove/7",p),["Rootling"]=p=>Hall("grove/4",p),
        ["Spitter"]=p=>Hall("grove/9",p),
        ["Strawman"]=p=>Road(1660,p),["Neighbour"]=p=>Road(2290,p),["Plough Horse"]=p=>Road(1345,p),["Mower"]=p=>Road(1010,p)
    };
    static FoeSchool()
    {
        // The practice room lists the foes that the chapters register, so the chapters load first, as in the game.
        System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(Visit).TypeHandle);
        // The three jobs of the Mad Sailors share one net. The others fight alone.
        Rooms["Mad Sailor"]=p=>HordeChecks.Yard(p,new MadSailor(200,95,2.5f,MadSailor.Part.Cutlass),new MadSailor(240,80,2.5f,MadSailor.Part.Hook),new MadSailor(290,95,2.5f,MadSailor.Part.Net)).Visit;
        foreach(var (name,make) in HordeChecks.Kinds)if(!name.StartsWith("Mad Sailor") && make().Choices.Length>1)Rooms[name]=p=>HordeChecks.Yard(p,make()).Visit;
        // One of these falls too fast to teach anything, so they come in a group.
        Rooms["Scarab"]=p=>HordeChecks.Yard(p,new Scraper(200,95,1),new Scraper(240,80,1),new Scraper(290,95,1)).Visit;
        Rooms["Mudbell"]=p=>{var toad=PracticeRoom.Find("Mill:2");return Visit.PracticeAt(PracticeRoom.Against(new(),toad),toad,p,_=>{});};
        Rooms["Hollow Star"]=p=>HordeChecks.Yard(p,new HollowStar(200,95,3),new HollowStar(290,95,3)).Visit;
    }
    static readonly ConcurrentDictionary<string,string> saves=new();
    static Visit Hall(string area,PracticeFight practice)
    {
        var v=Visit.Resume(saves.GetOrAdd(area,a=>HallChecks.Side(a).ToJsonString()));
        v.Practice=practice;v.EnterHall();
        if(v.Challenge is RiverTrial {Pack:{} pack})foreach(var one in pack.Pack)one.Asleep=false;
        return v;
    }
    static Visit Road(int y,PracticeFight practice)
    {
        var v=Visit.Resume(saves.GetOrAdd("road"+y,_=>MillRoadChecks.Save(y+80)));
        v.Practice=practice;v.EnterRiver();
        return v;
    }
    static Func<Vector2,bool> Threat(Visit v)=>v.Toad is {} toad?p=>toad.Threat(p):HordeChecks.Yards.TryGetValue(v,out var horde)?horde.Threatens:v.Challenge is RiverTrial {Pack:{} pack}?pack.Threatens:v.Folk!=null?v.Folk.Threatens:_=>false;
    static IEnumerable<(string Kind,Wit Wit)> Wits(Visit v)=>v.Toad is {} toad?new[]{("Mudbell",toad.Mind)}:HordeChecks.Yards.TryGetValue(v,out var horde)?horde.Pack.Where(f=>f.Wit!=null).Select(f=>(f.Kind,f.Wit)):v.Challenge is RiverTrial {Pack:{} pack}?pack.Pack.Select(w=>(w.Kind,w.Wit)):
        v.Folk?.Band.Where(r=>r.Wit!=null).Select(r=>(r.Kind,r.Wit)) ?? Array.Empty<(string,Wit)>();

    /// <summary>One simulated player meets one kind for a while. The foes come back, so that the player shows its habits.</summary>
    internal static (List<Lesson> Lessons,float Seconds,int Blows) Bout(string kind,int seed,Brain brain,float curiosity,float seconds=45)
    {
        var practice=new PracticeFight(brain,false,true);
        var lessons=new List<Lesson>();
        var player=new FoeSparring(seed);
        var habits=new float[Habit.Count];
        int blows=0;
        float time=0;
        while(time<seconds){
            var v=Rooms[kind](practice);
            habits.CopyTo(v.Progress.Habits,0);
            habits=v.Progress.Habits;
            foreach(var (k,wit) in Wits(v)){
                wit.Curiosity=curiosity;wit.Shake(seed*31+(int)(time*60));
                if(k==kind)wit.Sink=(pick,harm)=>{lessons.Add(new(pick.Seen,pick.Output,harm));if(harm>0)blows++;};
            }
            var threat=Threat(v);
            for(int i=0;i<60*20 && time<seconds && !v.Hero.Fight.Cleared && !v.Transitioning;i++,time+=1f/60){
                if(v.Hero.Hearts<2)v.Hero.ChangeHealth(9);
                player.Step(v,threat);
            }
            time+=.01f;
        }
        return (lessons,seconds,blows);
    }
    /// <summary>What one group of players went through. Score is what training aims for: a hit is 1, and a shot sent back costs 2.</summary>
    sealed record Tally((float Hits,float Score)[] Each,string Choices)
    {
        internal float Hits=>Each.Average(e=>e.Hits);
        internal float Score=>Each.Average(e=>e.Score);
        internal static float Error(IEnumerable<float> all){var x=all.ToArray();float mean=x.Average();return MathF.Sqrt(x.Sum(v=>(v-mean)*(v-mean))/Math.Max(1,x.Length-1)/x.Length);}
        public override string ToString()=>$"{Hits:F2} ± {Error(Each.Select(e=>e.Hits)):F2} hits, score {Score:F2} ± {Error(Each.Select(e=>e.Score)):F2} a minute, {Choices}";
    }
    static Tally Watch(string kind,Brain brain,int people,int from,float curiosity=0)
    {
        var all=new (List<Lesson> Lessons,float Seconds,int Blows)[people];
        Parallel.For(0,people,i=>all[i]=Meet(kind,from+i,brain,curiosity));
        var lessons=all.SelectMany(a=>a.Lessons).ToArray();
        return new(all.Select(a=>(a.Blows/(a.Seconds/60),a.Lessons.Sum(l=>l.Harm)/(a.Seconds/60))).ToArray(),
            "choices "+string.Join(" ",Enumerable.Range(0,Outputs(kind)).Select(o=>$"{100f*lessons.Count(l=>l.Output==o)/Math.Max(1,lessons.Length):F0}%")));
    }
    static int Setting(string name,int normal)=>int.TryParse(Environment.GetEnvironmentVariable(name),out int n)?n:normal;
    static string[] Named(string kinds)=>kinds=="all"?Rooms.Keys.Order().ToArray():kinds=="bosses"?Cunning.Choices.Keys.Order().ToArray():kinds.Split(',');
    // A regular enemy without a net follows a fixed rule. A boss without one follows the wishes of its design.
    static bool Boss(string kind)=>Cunning.Choices.ContainsKey(kind);
    static int Inputs(string kind)=>Boss(kind)?Cunning.Inputs:Wit.Inputs;
    static int Outputs(string kind)=>Boss(kind)?Cunning.Choices[kind]:Wit.Outputs;
    static (List<Lesson> Lessons,float Seconds,int Blows) Meet(string kind,int seed,Brain brain,float curiosity)=>Boss(kind)?BoutSpar.Meet(kind,seed,brain,curiosity):Bout(kind,seed,brain,curiosity);
    /// <summary>One run for each kind. Its levels go to (folder)/(kind)/seed(n).json, and Publish picks among the seeds.</summary>
    internal static void Train(string kinds,string folder)
    {
        int rounds=Setting("QUEST_ROUNDS",6),people=Setting("QUEST_PEOPLE",1000),passes=Setting("QUEST_PASSES",3),hidden=Setting("QUEST_HIDDEN",24),seed=Setting("QUEST_SEED",0);
        if(seed is <0 or >29)throw new ArgumentException("QUEST_SEED goes from 0 to 29. The players from 30 million on are for the exams");
        foreach(string kind in Named(kinds)){
            string path=Path.Combine(folder,BrainFile.Folder(kind),$"seed{seed}.json");
            if(File.Exists(path))continue;
            var net=new Mind(Inputs(kind),hidden,Outputs(kind));
            var levels=new JsonArray();
            void Level(int fights)=>levels.Add(new JsonObject{["Fights"]=fights,["Weights"]=net.Write()});
            var kept=new List<Lesson>();
            for(int round=0;round<rounds;round++){
                // Kept in the order of the players, so the same command writes the same weights.
                var books=new List<Lesson>[people];
                var now=new Dense(Mind.Read(Inputs(kind),hidden,Outputs(kind),net.Write()));
                float curiosity=round==0?1:.5f-.35f*round/rounds;
                Parallel.For(0,people,i=>books[i]=Meet(kind,1+seed*1_000_000+round*people+i,now,curiosity).Lessons);
                var random=new Random(seed*100+round);
                if(round==0){
                    // A first small bite gives a truly weak level.
                    foreach(var lesson in books.Take(people/50).SelectMany(l=>l))net.Train(lesson.Seen,lesson.Output,lesson.Harm,.01f);
                    Level(people/50);
                }
                kept.AddRange(books.SelectMany(l=>l));
                for(int pass=0;pass<passes;pass++)foreach(var lesson in kept.OrderBy(_=>random.Next()))net.Train(lesson.Seen,lesson.Output,lesson.Harm,.01f/(1+round*.4f));
                if(round==0 || round==rounds/2 || round==rounds-1)Level((round+1)*people);
            }
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path,new JsonObject{["Hidden"]=hidden,["Levels"]=levels}.ToJsonString());
            Console.WriteLine($"{kind}, seed {seed}: {kept.Count} choices");
        }
    }
    /// <summary>Picks the best seed of each kind, measures it on new players beside the fixed rule, and writes a model only when it has a clearly better score.</summary>
    internal static void Publish(string kinds,string from,string to)
    {
        int exam=Setting("QUEST_EXAM",1000);
        foreach(string kind in Named(kinds)){
            string home=Path.Combine(from,BrainFile.Folder(kind));
            if(!Directory.Exists(home))continue;
            // The comparison is without a net, also for a kind that already has one.
            if(!Boss(kind))Wit.Brains[kind]=null;
            var runs=Directory.GetFiles(home,"seed*.json").Order().Select(f=>JsonNode.Parse(File.ReadAllText(f))).ToArray();
            Brain Net(JsonNode run,JsonNode level)=>new Dense(Mind.Read(Inputs(kind),(int)run["Hidden"],Outputs(kind),(string)level["Weights"]));
            var ends=runs.Select(run=>Watch(kind,Net(run,run["Levels"].AsArray()[^1]),exam/2,30_000_000).Score).ToArray();
            var best=runs[Array.IndexOf(ends,ends.Max())];
            var rule=Watch(kind,null,exam,40_000_000);
            var blank=new Dense(new Mind(Inputs(kind),(int)best["Hidden"],Outputs(kind)));
            Console.WriteLine($"{kind}\n  seeds, score on the picking players: {string.Join(", ",ends.Select(e=>e.ToString("F2")))}\n  random: {Watch(kind,blank,exam,40_000_000,1)}\n  without a net: {rule}");
            var levels=new List<(Tally Tally,int Fights,string Weights)>();
            foreach(var level in best["Levels"].AsArray()){
                var one=Watch(kind,Net(best,level),exam,40_000_000);
                Console.WriteLine($"  after {(int)level["Fights"]} fights: {one}");
                levels.Add((one,(int)level["Fights"],(string)level["Weights"]));
            }
            // The same players met both, so the difference is taken player by player.
            var gain=levels[^1].Tally.Each.Zip(rule.Each,(a,b)=>a.Score-b.Score).ToArray();
            float more=gain.Average(),error=Tally.Error(gain);
            bool better=more>3*error && more>.03f*Math.Abs(rule.Score);
            Console.WriteLine($"  net against no net: {more:+0.00;-0.00} ± {error:F2} score. {(better?"SHIP":"NO NET")}");
            if(!better)continue;
            var file=new JsonObject{["Format"]=1,["Enemy"]=kind,["Name"]="Dense",["Kind"]="dense",["About"]=$"One hidden layer of {(int)best["Hidden"]}. The best of {runs.Length} runs.",
                ["Inputs"]=Inputs(kind),["Outputs"]=Outputs(kind),["Shape"]=new JsonObject{["Hidden"]=(int)best["Hidden"]},
                ["Levels"]=new JsonArray(levels.OrderBy(l=>l.Tally.Hits).Select(l=>(JsonNode)new JsonObject{["Name"]=$"After {l.Fights} fights",["Fights"]=l.Fights,
                    ["HitsPerMinute"]=MathF.Round(l.Tally.Hits,2),["Error"]=MathF.Round(Tally.Error(l.Tally.Each.Select(e=>e.Hits)),2),["Weights"]=l.Weights}).ToArray())};
            string path=Path.Combine(to,BrainFile.Folder(kind),"dense.json");
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path,file.ToJsonString()+"\n");
        }
    }
}
