using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

/// <summary>Trains the net of any boss against practice opponents, and measures it. See tools/train_boss.sh.</summary>
static class BossSchool
{
    /// <summary>One boss that can be trained: its plan, and the visit that stands at its door.</summary>
    internal sealed record Pupil(MindPlan Plan,Func<bool,Visit> Door);
    internal static readonly Dictionary<string,Pupil> Pupils=new(){
        ["aldren"]=new(Sanctuary.Plan,_=>MillChecks.Door()),
        ["old-hollow"]=new(HollowTrial.Plan,late=>HollowChecks.Crown("sword",late)),
        ["varkun"]=new(HeartTrial.Plan,late=>VarkunChecks.Door("sword",late)),
        ["nerath"]=new(DeepTrial.Plan,late=>NerathChecks.Door("sword",late)),
        ["azhar"]=new(TombTrial.Plan,late=>AzharChecks.Door("sword",late)),
        ["ylvara"]=new(LakeTrial.Plan,late=>YlvaraChecks.Door("sword",late)),
        ["caelan"]=new(DinnerTrial.Plan,late=>CaelanChecks.Door("sword",late)),
        ["auren"]=new(MemoryTrial.Plan,late=>AurenChecks.Door("sword",late))
    };
    readonly record struct Lesson(float[] Seen,int Output,float Harm);
    internal readonly record struct Bout(bool Won,int Hits,float Lost,float Seconds);
    static int Number(string name,int fallback)=>int.TryParse(Environment.GetEnvironmentVariable(name),out int n)?n:fallback;
    internal static Pupil Pick()
    {
        string name=Environment.GetEnvironmentVariable("QUEST_BOSS") is {Length:>0} one?one:"old-hollow";
        return Pupils.TryGetValue(name,out var pupil)?pupil:throw new ArgumentException("Unknown boss "+name+". Known: "+string.Join(", ",Pupils.Keys));
    }

    /// <summary>How good an opponent is: QUEST_SKILL is a range in percent, such as 0-100. Each one gets its own place in it. Without it all have skill 0, as before.</summary>
    internal static float Skill(int seed)
    {
        string text=Environment.GetEnvironmentVariable("QUEST_SKILL");
        if(string.IsNullOrEmpty(text))return 0;
        var ends=text.Split('-').Select(t=>int.Parse(t)/100f).ToArray();
        if(ends.Length!=2 || ends[0]<0 || ends[1]>1 || ends[0]>ends[1])throw new ArgumentException("QUEST_SKILL is a range such as 0-100");
        return ends[0]+(ends[1]-ends[0])*(float)new Random(seed^0x51ce).NextDouble();
    }
    /// <summary>The opponent of the fight on this thread. Only the study in Trials.cs looks at it.</summary>
    [ThreadStatic] internal static BossSpar Opponent;
    /// <summary>QUEST_MOVING=1: nobody stands still for long in training. The judges keep everybody, and count those who stop apart.</summary>
    static readonly bool Moving=Environment.GetEnvironmentVariable("QUEST_MOVING")=="1";
    /// <summary>One opponent fights the boss several times. The boss keeps its memory between fights, as it does in the game.</summary>
    internal static Bout[] Meet(Pupil pupil,Brain brain,int seed,int fights,Action<FoeMind> prepare,Action<FoeMind.Move,float> sink=null,bool plain=false,bool parts=true,float skill=0,bool real=false)
    {
        var player=Opponent=new BossSpar(seed,plain,skill);
        // Only training listens to each choice.
        if(Moving && sink!=null)player.KeepMoving();
        bool late=seed%2==1;
        Grudge memory=null;
        float[] habits=null;
        Dictionary<string,float[]> recalled=null;
        var bouts=new Bout[fights];
        // A real fight has one potion and lasts until somebody falls, or four minutes. Practice has no end of potions.
        int length=real?60*240:60*120;
        for(int n=0;n<fights;n++){
            player.Potions=real?1:int.MaxValue;
            var v=pupil.Door(late);
            if(memory!=null){v.Progress.Grudges[pupil.Plan.Name]=memory;v.Progress.Habits=habits;v.Progress.Recalled=recalled;v.Progress.Deaths=n;v.MeetAgain();v.Hero.ChangeHealth(v.Hero.MaxHearts);}
            var fight=v.Boss;
            // Nobody here talks to a boss who waits for a word.
            if(v.Challenge?.Peaceful==true)v.Challenge.Begin();
            // Every part of the fight gets lessons, also from opponents who would never reach it.
            if(parts && sink!=null && (seed/2+n)%3 is int part and >0)fight.Skip(part+1);
            var mind=fight.Mind;
            mind.Brain=brain.Fresh();
            if(v.Progress.Recalled.TryGetValue(pupil.Plan.Name,out var kept))mind.Brain.Recall(kept);
            prepare(mind);
            mind.Sink=sink;
            memory=mind.Grudge;habits=v.Progress.Habits;recalled=v.Progress.Recalled;
            float lost=0;int i=0,hits=0;
            for(;i<length;i++){
                float before=v.Hero.Hearts;
                int deaths=v.Progress.Deaths;
                player.Step(v,fight);
                // In the last keep a fall is not counted as a death: the place lets go of the traveller, and the fight is gone.
                if(v.Progress.Deaths>deaths || fight.Alive && !ReferenceEquals(v.Boss,fight)){lost+=before;bouts[n]=new(true,hits+1,lost,i/60f);break;}
                if(v.Hero.Hearts<before-.01f)hits++;
                lost+=Math.Max(0,before-v.Hero.Hearts);
                if(!fight.Alive)break;
            }
            if(!bouts[n].Won)bouts[n]=new(false,hits,lost,i/60f);
        }
        return bouts;
    }

    /// <summary>A net for the story does not see the habit profile. Its weights for the habits start at 0, and an input of 0 never moves them.</summary>
    internal static void Blind(Mind net,int states)
    {
        for(int j=0;j<net.Hidden;j++)Array.Clear(net.Weights,j*(net.Inputs+1)+states,Habit.Count);
    }
    internal static void Train(string file)
    {
        var pupil=Pick();
        var plan=pupil.Plan;
        int rounds=Number("QUEST_ROUNDS",12),people=Number("QUEST_PEOPLE",4000),passes=Number("QUEST_PASSES",3),hidden=Number("QUEST_HIDDEN",24);
        var net=new Mind(plan.Inputs,hidden,plan.Outputs);
        bool blind=Environment.GetEnvironmentVariable("QUEST_BLIND")=="1";
        if(blind)Blind(net,plan.States);
        // Another seed gives other opponents and another order of lessons. The arena's opponents start at 900 million.
        int seed=Number("QUEST_SEED",0);
        if(seed is <0 or >799)throw new ArgumentException("QUEST_SEED goes from 0 to 799");
        var random=new Random(83+seed);
        var shelf=new List<Lesson>();
        var levels=new List<(string Name,int Fights,float[] Weights)>();
        for(int round=0;round<rounds;round++){
            // Kept in the order of the opponents, so the same command writes the same weights.
            var books=new List<Lesson>[people];
            float curiosity=round==0?1:.35f;
            var brain=new Dense(net);
            Parallel.For(0,people,k=>{
                var notes=new List<Lesson>();
                int one=seed*1_000_000+round*people+k;
                Meet(pupil,brain,one,3,m=>{m.Curiosity=curiosity;m.Fixed=true;},(move,harm)=>{
                    if(blind)Array.Clear(move.Seen,plan.States,Habit.Count);
                    notes.Add(new(move.Seen,move.Output,harm));
                },skill:Skill(one));
                books[k]=notes;
            });
            // One pair of opponents in ten is only for the exam: one early fight and one late fight.
            shelf.AddRange(books.Where((_,k)=>k%20>1).SelectMany(x=>x));
            int keep=Number("QUEST_KEEP",3_000_000);
            if(shelf.Count>keep)shelf.RemoveRange(0,shelf.Count-keep);
            var test=books.Where((_,k)=>k%20<=1).SelectMany(x=>x).ToArray();
            float rate=.01f*MathF.Pow(.75f,round);
            for(int pass=0;pass<passes;pass++)for(int i=0;i<shelf.Count;i++){
                var one=shelf[random.Next(shelf.Count)];
                net.Train(one.Seen,one.Output,one.Harm,rate);
            }
            double error=0,mean=test.Average(l=>l.Harm),spread=test.Average(l=>(l.Harm-mean)*(l.Harm-mean));
            foreach(var l in test){float e=net.Value(net.Features(l.Seen),l.Output)-l.Harm;error+=e*e/test.Length;}
            if(!double.IsFinite(error))throw new Exception("The net broke. Try another seed or fewer passes.");
            Console.WriteLine($"round {round+1}/{rounds}: {shelf.Count} choices, exam error {error:F4} (guessing the mean {spread:F4}), mean harm {mean:F3}");
            if(round==0 || round==rounds/3 || round==rounds-1)
                levels.Add((round==0?"Young":round==rounds-1?"Old":"Grown",(round+1)*people*3,(float[])net.Weights.Clone()));
        }
        // The levels of the file are in the order of their measured strength.
        var pages=levels.Select(level=>{
            var (pace,off)=Strength(pupil,new Dense(new(plan.Inputs,hidden,plan.Outputs,level.Weights)),Number("QUEST_EXAM",600));
            return new{level.Name,level.Fights,Weights=new Mind(plan.Inputs,hidden,plan.Outputs,level.Weights).Write(),HitsPerMinute=(float)Math.Round(pace,2),Error=(float)Math.Round(off,2)};
        }).ToArray();
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(file)));
        File.WriteAllText(file,JsonSerializer.Serialize(new{Format=1,Enemy=plan.Name,Name=Path.GetFileNameWithoutExtension(file),Kind="dense",
            About=$"One hidden layer of {hidden}. {rounds} rounds, {people} opponents each, seed {seed}.",Inputs=plan.Inputs,Outputs=plan.Outputs,
            Shape=new Dictionary<string,int>{["Hidden"]=hidden},Levels=pages},new JsonSerializerOptions{WriteIndented=true})+"\n");
        plan.Standard=BrainFile.Read(File.ReadAllText(file)).Levels[^1].Brain;
        // tools/train_story.sh measures its nets itself.
        if(!blind)Arena(pupil,400);
    }

    static double Pace(Bout[][] all,int n)=>all.Sum(b=>(double)b[n].Hits)/all.Sum(b=>(double)b[n].Seconds)*60;
    /// <summary>One standard error of the pace, from the spread between opponents.</summary>
    static double Error(Bout[][] all,int n)
    {
        double pace=Pace(all,n)/60;
        return Math.Sqrt(all.Sum(b=>Math.Pow(b[n].Hits-pace*b[n].Seconds,2)))/all.Sum(b=>(double)b[n].Seconds)*60;
    }
    /// <summary>Hits per minute in a second fight against the same new opponent, with the habits known.</summary>
    internal static (double Pace,double Error) Strength(Pupil pupil,Brain brain,int people)
    {
        var all=new Bout[people][];
        Parallel.For(0,people,k=>all[k]=Meet(pupil,brain,950_000_000+k,2,m=>m.Fixed=true));
        return (Pace(all,1),Error(all,1));
    }

    /// <summary>New opponents, four fights each, against four kinds of the same boss.</summary>
    internal static void Arena(Pupil pupil,int people)
    {
        if(Number("QUEST_CENSUS",0)>0){Census(pupil,people);return;}
        var trained=pupil.Plan.Standard;
        var blank=new Dense(new Mind(pupil.Plan.Inputs,8,pupil.Plan.Outputs));
        foreach(var (name,brain,prepare) in new (string,Brain,Action<FoeMind>)[]{
            ("random choices",blank,m=>{m.Asleep=true;m.Curiosity=1;}),
            ("trained, no memory",trained,m=>m.Asleep=true),
            ("trained, habits only",trained,m=>m.Fixed=true),
            ("trained, learns",trained,m=>{})}){
            var all=new Bout[people][];
            Parallel.For(0,people,k=>all[k]=Meet(pupil,brain,900_000_000+k,4,prepare));
            Console.WriteLine($"{name,-22}"+string.Join("  ",Enumerable.Range(0,4).Select(n=>
                $"fight {n+1}: {Pace(all,n),5:F2} +- {Error(all,n):F2} hits/min, {all.Average(b=>b[n].Seconds):F0} s, kills {all.Average(b=>b[n].Won?1.0:0):P0}")));
        }
    }
    /// <summary>How often each attack lands when the boss picks at random. He still sees habits, because some questions need one.</summary>
    static void Census(Pupil pupil,int people)
    {
        var all=new System.Collections.Concurrent.ConcurrentBag<(int Output,float Harm)>();
        Parallel.For(0,people,k=>Meet(pupil,pupil.Plan.Standard,800_000_000+k,3,m=>{m.Fixed=true;m.Curiosity=1;},(m,h)=>all.Add((m.Output,h)),skill:Skill(800_000_000+k)));
        for(int head=0,output=0;head<pupil.Plan.Heads.Length;head++)for(int i=0;i<pupil.Plan.Heads[head].Answers;i++,output++){
            var some=all.Where(a=>a.Output==output).ToArray();
            Console.WriteLine($"{pupil.Plan.Heads[head].Name,-10} {i}: {some.Length,6} times, mean harm {(some.Length==0?0:some.Average(a=>a.Harm)):F2}");
        }
    }
}
