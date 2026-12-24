using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

/// <summary>Trains the Everroot's net against practice opponents, and measures it. See tools/train_everroot.sh.</summary>
static class EverrootSchool
{
    readonly record struct Lesson(float[] Seen,int Output,float Harm);
    readonly record struct Bout(bool Won,int Hits,float Lost,float Seconds);
    static int Number(string name,int fallback)=>int.TryParse(Environment.GetEnvironmentVariable(name),out int n)?n:fallback;

    /// <summary>One opponent fights the tree several times. The tree keeps its memory between fights, as it does in the game.</summary>
    static Bout[] Meet(int seed,int fights,Action<EverrootMind> prepare,Action<EverrootMind.Move,float> sink=null,bool stranger=false)
    {
        var player=new Sparring(seed,stranger:stranger);
        bool late=seed%2==1;
        Grudge memory=null;
        float[] habits=null;
        var bouts=new Bout[fights];
        for(int n=0;n<fights;n++){
            var v=EverrootChecks.Crown("sword",late);
            if(memory!=null){v.Progress.Grudges["Everroot"]=memory;v.Progress.Habits=habits;v.Progress.Deaths=n;v.EnterHall();v.Hero.ChangeHealth(9);}
            var t=(RiverTrial)v.Challenge;
            prepare(t.Mind);
            t.Mind.Sink=sink;
            memory=t.Mind.Grudge;habits=v.Progress.Habits;
            float lost=0;int i=0,hits=0;
            for(;i<60*120;i++){
                float before=v.Hero.Hearts;
                int deaths=v.Progress.Deaths;
                player.Step(v,t);
                if(v.Progress.Deaths>deaths){lost+=before;bouts[n]=new(true,hits+1,lost,i/60f);break;}
                if(v.Hero.Hearts<before-.01f)hits++;
                lost+=Math.Max(0,before-v.Hero.Hearts);
                if(!t.Alive)break;
            }
            if(!bouts[n].Won)bouts[n]=new(false,hits,lost,i/60f);
        }
        return bouts;
    }

    internal static void Train(string file)
    {
        int rounds=Number("QUEST_ROUNDS",12),people=Number("QUEST_PEOPLE",4000),passes=Number("QUEST_PASSES",3);
        EverrootMind.Base=new(EverrootMind.States+EverrootMind.Traits,EverrootMind.Hidden,EverrootMind.Choices);
        // Another seed gives other opponents and another order of lessons. The arena's opponents start at 900 million.
        int seed=Number("QUEST_SEED",0);
        if(seed is <0 or >799)throw new ArgumentException("QUEST_SEED goes from 0 to 799");
        var random=new Random(83+seed);
        var shelf=new List<Lesson>();
        float best=float.MaxValue;
        for(int round=0;round<rounds;round++){
            // Kept in the order of the opponents, so the same command writes the same weights.
            var books=new List<Lesson>[people];
            float curiosity=round==0?1:.35f;
            Parallel.For(0,people,k=>{
                var notes=new List<Lesson>();
                Meet(seed*1_000_000+round*people+k,3,m=>{m.Curiosity=curiosity;m.Fixed=true;},(move,harm)=>notes.Add(new(move.Seen,EverrootMind.Output(move),harm)));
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
                EverrootMind.Base.Train(one.Seen,one.Output,one.Harm,rate);
            }
            double error=0,mean=test.Average(l=>l.Harm),spread=test.Average(l=>(l.Harm-mean)*(l.Harm-mean));
            foreach(var l in test){float e=EverrootMind.Base.Value(EverrootMind.Base.Features(l.Seen),l.Output)-l.Harm;error+=e*e/test.Length;}
            Console.WriteLine($"round {round+1}/{rounds}: {shelf.Count} choices, exam error {error:F4} (guessing the mean {spread:F4}), mean harm {mean:F3}");
            // The exam changes with the tree, so compare against its own spread.
            float score=(float)(error/spread);
            if(float.IsFinite(score) && (round==rounds-1 || score<best)){best=Math.Min(best,score);Write(file);}
        }
        Arena(400);
    }
    static void Write(string file)
    {
        File.WriteAllText(file,"internal sealed partial class EverrootMind\n{\n    // Written by tools/train_everroot.sh. Do not edit by hand.\n    const string Born=\n"+
            string.Join("+\n",EverrootMind.Base.Write().Chunk(120).Select(line=>"        \""+new string(line)+"\""))+";\n}\n");
    }

    /// <summary>How often each attack lands, on opponents of each kind.</summary>
    internal static void Census(int people)
    {
        var all=new ConcurrentBag<(int Kind,EverrootMind.Move Move,float Harm)>();
        Parallel.For(0,people,k=>Meet(800_000_000+k,2,m=>{m.Asleep=true;m.Curiosity=1;},(m,h)=>all.Add((k%2,m,h))));
        foreach(var g in all.GroupBy(a=>(a.Kind,Out:EverrootMind.Output(a.Move),a.Move.Head,a.Move.Pick)).OrderBy(g=>g.Key))
            Console.WriteLine($"late={g.Key.Kind} {g.Key.Head,-6} {g.Key.Pick}: {g.Count(),6} attacks, mean harm {g.Average(a=>a.Harm):F2}");
    }

    static double Pace(Bout[][] all,int n)=>all.Sum(b=>(double)b[n].Hits)/all.Sum(b=>(double)b[n].Seconds)*60;
    /// <summary>One standard error of the pace, from the spread between opponents.</summary>
    static double Error(Bout[][] all,int n)
    {
        double pace=Pace(all,n)/60;
        return Math.Sqrt(all.Sum(b=>Math.Pow(b[n].Hits-pace*b[n].Seconds,2)))/all.Sum(b=>(double)b[n].Seconds)*60;
    }

    /// <summary>New opponents, four fights each, against three trees.</summary>
    internal static void Arena(int people)
    {
        if(Number("QUEST_CENSUS",0)>0){Census(people);return;}
        var trained=EverrootMind.Base;
        var blank=new Mind(trained.Inputs,trained.Hidden,trained.Outputs);
        foreach(var (name,net,prepare) in new (string,Mind,Action<EverrootMind>)[]{
            ("random choices",blank,m=>{m.Asleep=true;m.Curiosity=1;}),
            ("trained, no memory",trained,m=>m.Asleep=true),
            ("trained, habits only",trained,m=>m.Fixed=true),
            ("trained, learns",trained,m=>{})}){
            EverrootMind.Base=net;
            var all=new Bout[people][];
            Parallel.For(0,people,k=>all[k]=Meet(900_000_000+k,4,prepare));
            Console.WriteLine($"{name,-22}"+string.Join("  ",Enumerable.Range(0,4).Select(n=>
                $"fight {n+1}: {Pace(all,n),5:F2} +- {Error(all,n):F2} hits/min, {all.Average(b=>b[n].Seconds):F0} s, kills {all.Average(b=>b[n].Won?1.0:0):P0}")));
        }
        EverrootMind.Base=trained;
        // How much should the net trust its own guess? The same opponents meet the tree eight times.
        if(Number("QUEST_SWEEP",0)==0)return;
        float usual=Grudge.Trust;
        var plain=new double[people];
        foreach(bool stranger in new[]{false,true})foreach(float trust in new[]{0f,2,4,8,16}){
            // 0 stands for no lessons at all.
            Grudge.Trust=trust==0?usual:trust;
            var all=new Bout[people][];
            Parallel.For(0,people,k=>all[k]=Meet(930_000_000+k,8,m=>m.Fixed=trust==0,null,stranger));
            var score=all.Select(b=>b.Skip(1).Sum(x=>(double)x.Hits)/b.Skip(1).Sum(x=>(double)x.Seconds)*60).ToArray();
            // The same opponent with and without lessons, so the luck of the opponent drops out.
            if(trust==0)plain=score;
            var gain=score.Zip(plain,(a,b)=>a-b).ToArray();
            double mean=gain.Average(),error=Math.Sqrt(gain.Average(x=>(x-mean)*(x-mean))/people);
            Console.WriteLine($"{(stranger?"strangers":"known kind"),-10} {(trust==0?"no lessons":"trust "+trust),-10}"+string.Join(" ",Enumerable.Range(0,8).Select(n=>$"{Pace(all,n),6:F2}"))+$"   per opponent {score.Average():F2}, gain {mean:F2} +- {error:F2}");
        }
        Grudge.Trust=usual;
    }
}
