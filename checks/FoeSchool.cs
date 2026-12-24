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
    readonly float react,habit,shield,rush,slip,reach;
    readonly int side;
    float lag,step;
    bool seen,guards;
    Vector2 way;
    internal FoeSparring(int seed)
    {
        random=new(seed);
        float R(float a,float b)=>a+(b-a)*(float)random.NextDouble();
        react=R(.1f,.42f);habit=R(.5f,1);side=random.Next(2)*2-1;
        shield=random.Next(3) switch{0=>0,1=>R(.2f,.8f),_=>1};
        rush=R(0,1);slip=R(0,.15f);reach=R(24,33);
    }
    internal void Step(Visit v,Func<Vector2,bool> threat)
    {
        const float dt=1f/60;
        var battle=v.Hero.Fight;
        var feet=v.Hero.Feet;
        var foe=battle.Foes.Where(f=>f.Life>0).OrderBy(f=>f.Below).ThenBy(f=>Vector2.Distance(f.Enemy,feet)).FirstOrDefault();
        if(foe==null){v.Step(dt,default,false);return;}
        var gap=foe.Enemy-feet;
        bool shot=battle.Shot is {Reflected:false} b && Vector2.Dot(feet-b.Position,b.Direction)>0;
        bool danger=threat(feet) || shot;
        if(danger && !seen){
            // It takes a moment to read a warning, and sometimes it is misread.
            lag=react+(random.NextDouble()<slip?.5f:0);
            guards=shot && random.NextDouble()<shield;
            var line=shot?battle.Shot.Direction:Encounter.Unit(gap);
            way=Wit.Across(line)*(random.NextDouble()<habit?side:-side);
            step=.34f;
        }
        seen=danger;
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

/// <summary>Trains one net for each kind of regular enemy, in the real fights, against simulated players.
/// QUEST_FOES is a list of kinds or "all". QUEST_OUT is the folder for the model files.</summary>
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
        // The three jobs of the Mad Sailors share one net. The others fight alone.
        Rooms["Mad Sailor"]=p=>HordeChecks.Yard(p,new MadSailor(200,95,2.5f,MadSailor.Part.Cutlass),new MadSailor(240,80,2.5f,MadSailor.Part.Hook),new MadSailor(290,95,2.5f,MadSailor.Part.Net)).Visit;
        foreach(var (name,make) in HordeChecks.Kinds)if(!name.StartsWith("Mad Sailor") && make().Choices.Length>1)Rooms[name]=p=>HordeChecks.Yard(p,make()).Visit;
        // One of these falls too fast to teach anything, so they come in a group.
        Rooms["Scarab"]=p=>HordeChecks.Yard(p,new Scraper(200,95,1),new Scraper(240,80,1),new Scraper(290,95,1)).Visit;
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
    static Func<Vector2,bool> Threat(Visit v)=>HordeChecks.Yards.TryGetValue(v,out var horde)?horde.Threatens:v.Challenge is RiverTrial {Pack:{} pack}?pack.Threatens:v.Folk!=null?v.Folk.Threatens:_=>false;
    static IEnumerable<(string Kind,Wit Wit)> Wits(Visit v)=>HordeChecks.Yards.TryGetValue(v,out var horde)?horde.Pack.Where(f=>f.Wit!=null).Select(f=>(f.Kind,f.Wit)):v.Challenge is RiverTrial {Pack:{} pack}?pack.Pack.Select(w=>(w.Kind,w.Wit)):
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
    internal static (float PerMinute,float Error) Measure(string kind,Brain brain,int people,int from,float curiosity=0)
    {
        var each=new float[people];
        Parallel.For(0,people,i=>{var bout=Bout(kind,from+i,brain,curiosity);each[i]=bout.Blows/(bout.Seconds/60);});
        float mean=each.Average();
        return (mean,MathF.Sqrt(each.Sum(x=>(x-mean)*(x-mean))/Math.Max(1,people-1)/people));
    }
    internal static void Train(string kinds,string folder)
    {
        int Setting(string name,int normal)=>int.TryParse(Environment.GetEnvironmentVariable(name),out int n)?n:normal;
        int rounds=Setting("QUEST_ROUNDS",6),people=Setting("QUEST_PEOPLE",240),passes=Setting("QUEST_PASSES",3),hidden=Setting("QUEST_HIDDEN",24),exam=Setting("QUEST_EXAM",200),seed=Setting("QUEST_SEED",0);
        foreach(string kind in kinds=="all"?Rooms.Keys.ToArray():kinds.Split(',')){
            var net=new Mind(Wit.Inputs,hidden,Wit.Outputs);
            var levels=new JsonArray();
            var kept=new List<Lesson>();
            // Players of the exam are never in training.
            const int Exam=9_000_000;
            void Level(string name,int fights,Brain brain,float curiosity=0)
            {
                var (hits,error)=Measure(kind,brain,exam,Exam,curiosity);
                Console.WriteLine($"{kind} {name}: {hits:F2} ± {error:F2} hits per minute after {fights} fights");
                levels.Add(new JsonObject{["Name"]=name,["Fights"]=fights,["HitsPerMinute"]=hits,["Error"]=error,["Weights"]=net.Write()});
            }
            var rule=Measure(kind,null,exam,Exam);
            Console.WriteLine($"{kind} fixed rule: {rule.PerMinute:F2} ± {rule.Error:F2}");
            Level("Untrained",0,new Dense(net),1);
            for(int round=0;round<rounds;round++){
                var bag=new ConcurrentBag<List<Lesson>>();
                var now=new Dense(Mind.Read(Wit.Inputs,hidden,Wit.Outputs,net.Write()));
                float curiosity=round==0?1:.5f-.35f*round/rounds;
                Parallel.For(0,people,i=>bag.Add(Bout(kind,1+seed*1_000_000+round*people+i,now,curiosity).Lessons));
                kept.AddRange(bag.SelectMany(l=>l));
                var random=new Random(seed+round);
                for(int pass=0;pass<passes;pass++)foreach(var lesson in kept.OrderBy(_=>random.Next()))net.Train(lesson.Seen,lesson.Output,lesson.Harm,.01f/(1+round*.4f));
                if(round==rounds/2 || round==rounds-1)Level(round==rounds-1?"Trained":"Half trained",(round+1)*people,new Dense(net));
            }
            var file=new JsonObject{["Format"]=1,["Enemy"]=kind,["Name"]="Dense",["Kind"]="dense",["About"]=$"One hidden layer of {hidden}. Trained in {rounds} rounds of {people} practice players.",
                ["Inputs"]=Wit.Inputs,["Outputs"]=Wit.Outputs,["Shape"]=new JsonObject{["Hidden"]=hidden},["Levels"]=levels};
            string path=Path.Combine(folder,kind.Replace(' ','-'));
            Directory.CreateDirectory(path);
            File.WriteAllText(Path.Combine(path,"dense.json"),file.ToJsonString());
        }
    }
}
