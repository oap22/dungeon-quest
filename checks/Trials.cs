using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

/// <summary>One experiment of the search over net designs and training settings. The search tool writes the settings to a file and reads the result. See tools/net_search.py.
/// The fight and its score are the same for every trial. Only the net and the way it learns differ.</summary>
static class Trials
{
    /// <summary>Everything that a trial can change. The values here are those of NetSchool.</summary>
    internal sealed class Settings
    {
        public string Boss {get;set;}="azhar";
        public string Kind {get;set;}="dense";
        public Dictionary<string,int> Shape {get;set;}=new(){["Hidden"]=24};
        public int Seed {get;set;}
        /// <summary>Opponents with random choices, three fights each, and then opponents in each round with the net's own choices.</summary>
        public int Pool {get;set;}=6000;
        public int Round {get;set;}=1000;
        public int Rounds {get;set;}=2;
        public float Rate {get;set;}=.003f;
        /// <summary>The pace after each round, compared with the round before.</summary>
        public float Fall {get;set;}=.6f;
        public int Batch {get;set;}=16;
        public int Passes {get;set;}=4;
        public float Decay {get;set;}
        /// <summary>Above 0 the kept weights are a running average, with this share of the old average at each step.</summary>
        public float Average {get;set;}
        /// <summary>Learn only from the fights with its own choices once there are some.</summary>
        public bool Forget {get;set;}
        public float Curiosity {get;set;}=.35f;
        /// <summary>The heat of the choice while it practises, and while it is measured. The game uses .07.</summary>
        public float LearnHeat {get;set;}=.07f;
        public float PlayHeat {get;set;}=.07f;
        /// <summary>A question for the search only, never for the game: how well would a net do that knows the true traits of the opponent?</summary>
        public bool Oracle {get;set;}
        /// <summary>Measures these answers again with one answer forced whenever it is allowed. For the study of the limit.</summary>
        public bool Force {get;set;}
        public int Judges {get;set;}=1000;
        public int JudgesFrom {get;set;}=860_000_000;
        /// <summary>The skill of the opponents that it practises against, from 0 to 1.</summary>
        public float SkillFrom {get;set;}
        public float SkillTo {get;set;}=1;
        /// <summary>Measure the net after every round, not only at the end. For curves.</summary>
        public bool Watch {get;set;}
        /// <summary>A folder where trials share the fights with random choices.</summary>
        public string Pools {get;set;}
        /// <summary>Measure random choices and an empty net instead of training.</summary>
        public bool Baseline {get;set;}
        /// <summary>Measure the net against ordinary players too. The first test of the search does not look at them.</summary>
        public bool Ordinary {get;set;}=true;
    }
    const int Traits=17;
    /// <summary>What an opponent is like at this moment. The net of the game never sees this.</summary>
    static float[] TraitsNow()
    {
        var s=BossSchool.Opponent;
        return new[]{s.React*4-1,s.Side,s.Habit*4-3,s.Shield*2-1,s.Greed*3-1,s.Slip*12-1,s.DrinkAt-2,s.Far/40,s.West/90,s.Late*4-1,s.Reflex*2-1,s.Early*4-2,s.Leap*8-2,s.Down,
            Math.Min(s.Patience,4)/2-1,Math.Min(s.Back,2)-1,s.Halt<1000?s.Strikes?1:.5f:-1};
    }
    /// <summary>Adds the traits to what the net sees, and can force one answer.</summary>
    sealed class Helped(Brain inner,bool traits,int forced=-1):Brain
    {
        internal readonly Dictionary<float[],float[]> Wides=new(ReferenceEqualityComparer.Instance);
        float[] Wide(float[] seen)
        {
            if(!traits)return seen;
            if(!Wides.TryGetValue(seen,out var wide))Wides[seen]=wide=seen.Concat(TraitsNow()).ToArray();
            return wide;
        }
        internal override float[] Guess(float[] seen,bool[] allowed)
        {
            var guess=inner.Guess(Wide(seen),allowed);
            if(forced>=0 && allowed[forced]){guess=(float[])guess.Clone();guess[forced]+=1000;}
            return guess;
        }
        internal override void Chose(int output,float[] seen)=>inner.Chose(output,Wide(seen));
        internal override void Ended(Outcome end)=>inner.Ended(end with{Seen=Wide(end.Seen)});
        internal override Brain Fresh()=>new Helped(inner.Fresh(),traits,forced);
        internal override float[] Remember()=>inner.Remember();
        internal override void Recall(float[] memory)=>inner.Recall(memory);
    }

    /// <summary>How one brain did against every judge, over the fights after the first one.</summary>
    sealed class Score
    {
        internal int[] Hits;internal float[] Minutes;internal int[] Wins;
        internal double[] Share;
        internal bool[] Stops;
        internal double Rate=>Hits.Sum()/(double)Minutes.Sum(m=>(double)m);
        internal double Error
        {
            get=>Off(Hits,Minutes);
        }
        static double Off(int[] hits,float[] minutes)
        {
            double rate=hits.Sum()/(double)minutes.Sum(m=>(double)m);return Math.Sqrt(hits.Zip(minutes,(h,m)=>Math.Pow(h-rate*m,2)).Sum())/minutes.Sum(m=>(double)m);
        }
        /// <summary>The players who keep moving, or those who stop at some moment. A boss beats most of the second kind, so one number for both says little.</summary>
        internal object Part(bool stops)
        {
            var rows=Enumerable.Range(0,Hits.Length).Where(k=>Stops[k]==stops).ToArray();
            if(rows.Length==0)return null;
            var hits=rows.Select(k=>Hits[k]).ToArray();var minutes=rows.Select(k=>Minutes[k]).ToArray();
            // Hits in a whole fight: a change that only makes fights shorter raises the hits a minute, but not these.
            return new{Players=rows.Length,Wins=Math.Round(rows.Sum(k=>Wins[k])/(3.0*rows.Length),5),Whole=Math.Round(hits.Average()/3,4),Seconds=Math.Round(minutes.Average(m=>(double)m)*20,2),Rate=Math.Round(hits.Sum()/(double)minutes.Sum(m=>(double)m),4),Error=Math.Round(Off(hits,minutes),4)};
        }
    }
    static Score Judge(BossSchool.Pupil pupil,Func<Brain> make,Settings s,bool skilled,bool random=false,bool asleep=false)
    {
        // A foe whose plan is Sharp keeps the heat of the game while it is measured.
        FoeMind.Heat=s.PlayHeat;FoeMind.SharpHeat=.02f;
        var score=new Score{Hits=new int[s.Judges],Minutes=new float[s.Judges],Wins=new int[s.Judges],Stops=Enumerable.Range(0,s.Judges).Select(k=>new BossSpar(s.JudgesFrom+k,skill:skilled?1:0).Stops).ToArray()};
        var picks=new long[pupil.Plan.Outputs];
        Parallel.For(0,s.Judges,k=>{
            int seed=s.JudgesFrom+k;
            var own=new long[picks.Length];
            var bouts=BossSchool.Meet(pupil,make(),seed,4,m=>{m.Asleep=asleep;m.Curiosity=random?1:0;},(move,_)=>own[move.Output]++,parts:false,skill:skilled?1:0,real:true);
            for(int n=1;n<4;n++){score.Hits[k]+=bouts[n].Hits;score.Minutes[k]+=bouts[n].Seconds/60;score.Wins[k]+=bouts[n].Won?1:0;}
            lock(picks)for(int i=0;i<own.Length;i++)picks[i]+=own[i];
        });
        score.Share=new double[picks.Length];
        for(int head=0,at=0;head<pupil.Plan.Heads.Length;at+=pupil.Plan.Heads[head++].Answers){
            double all=Math.Max(1,picks.Skip(at).Take(pupil.Plan.Heads[head].Answers).Sum());
            for(int i=0;i<pupil.Plan.Heads[head].Answers;i++)score.Share[at+i]=picks[at+i]/all;
        }
        return score;
    }
    /// <summary>Three fights with each of these opponents, written down.</summary>
    static List<NetSchool.Step>[] Gather(BossSchool.Pupil pupil,Func<Brain> make,int first,int people,float curiosity,Settings s)
    {
        var books=new List<NetSchool.Step>[people];
        Parallel.For(0,people,k=>{
            var notes=new List<NetSchool.Step>();
            var own=make();
            var brain=new NetSchool.Scribe(own,notes,pupil.Plan.Outputs);
            BossSchool.Meet(pupil,brain,first+k,3,m=>{m.Brain=brain;m.Curiosity=curiosity;m.Fixed=true;},(_,_)=>{},skill:s.SkillFrom+(s.SkillTo-s.SkillFrom)*(float)new Random((first+k)^0x51ce).NextDouble());
            if(own is Helped {Wides.Count:>0} helped)foreach(var step in notes)if(step.Seen!=null)step.Seen=helped.Wides[step.Seen];
            books[k]=notes;
        });
        return books;
    }
    /// <summary>The fights with random choices. They are the same for every net with this seed, so trials share them.</summary>
    static List<NetSchool.Step>[] First(BossSchool.Pupil pupil,Func<Brain> make,int first,Settings s)
    {
        if(s.Pools==null || s.Oracle)return Gather(pupil,make,first,s.Pool,1,s);
        string file=Path.Combine(s.Pools,FormattableString.Invariant($"{s.Boss}-{s.Seed}-{s.Pool}-{s.SkillFrom}-{s.SkillTo}.pool"));
        Directory.CreateDirectory(s.Pools);
        // Another trial may be fighting the same fights now. Then this one waits for them.
        FileStream key=null;
        while(key==null && !File.Exists(file)){
            try{key=new FileStream(file+".lock",FileMode.OpenOrCreate,FileAccess.Write,FileShare.None);}
            catch(IOException){System.Threading.Thread.Sleep(500);}
        }
        using(key)if(!File.Exists(file)){
            // No memory here: random choices do not ask the net, but a brain with a memory would do needless work.
            var blank=new Dense(new Mind(pupil.Plan.Inputs,8,pupil.Plan.Outputs));
            NetSchool.Write(Gather(pupil,()=>blank,first,s.Pool,1,s),file+".part");
            File.Move(file+".part",file,true);
        }
        return NetSchool.Open(file);
    }
    static object Page(string name,Score s,bool each=false)=>new{Name=name,Rate=Math.Round(s.Rate,4),Error=Math.Round(s.Error,4),
        Wins=Math.Round(s.Wins.Sum()/(3.0*s.Wins.Length),4),Share=s.Share.Select(x=>Math.Round(x,3)),Moving=s.Part(false),Stopping=s.Part(true),
        Hits=each?s.Hits:null,Minutes=each?s.Minutes.Select(m=>Math.Round(m,3)):null};

    internal static void Run(string file)
    {
        var watch=Stopwatch.StartNew();
        var s=JsonSerializer.Deserialize<Settings>(File.ReadAllText(file));
        if(s.Seed is <0 or >799)throw new ArgumentException("Seed goes from 0 to 799");
        if(s.Pool+(long)s.Round*s.Rounds>1_000_000)throw new ArgumentException("A seed has a million opponents");
        var pupil=BossSchool.Pupils[s.Boss];
        var foe=pupil.Plan;
        var pages=new List<object>();
        var losses=new List<object>();
        var curve=new List<object>();
        var labels=foe.Heads.SelectMany(h=>Enumerable.Range(0,h.Answers).Select(i=>h.Name+" "+i)).ToArray();
        int weightsUsed=0;
        if(s.Baseline){
            var blank=new Dense(new Mind(foe.Inputs,8,foe.Outputs));
            foreach(bool skilled in new[]{true,false}){
                string who=skilled?"skilled":"ordinary";
                pages.Add(Page("random, "+who,Judge(pupil,()=>blank,s,skilled,true,true),true));
                pages.Add(Page("empty, "+who,Judge(pupil,()=>blank,s,skilled),true));
            }
            if(s.Force)for(int i=0;i<foe.Outputs;i++){int one=i;pages.Add(Page("force "+labels[i],Judge(pupil,()=>new Helped(blank,false,one),s,true)));}
        }
        else{
            int inputs=foe.Inputs+(s.Oracle?Traits:0);
            var shape=new Dictionary<string,int>(s.Shape);
            if(s.Kind is "experts" or "recurrent" or "attention" or "council")shape["States"]=foe.States;
            if(s.Kind=="split")for(int i=0;i<foe.Heads.Length;i++)shape["Group"+(i+1)]=foe.Heads[i].Answers;
            var design=Design.Make(s.Kind,inputs,foe.Outputs,shape);
            weightsUsed=design.Weights;
            var weights=NetSchool.Start(s.Kind,design,s.Seed);
            float[] first=new float[weights.Length],second=new float[weights.Length],calmed=null;
            var random=new Random(8300+s.Seed);
            var shelf=new List<List<NetSchool.Step>>();
            Brain Net(float[] w,int forced=-1)
            {
                var net=new NetBrain(design,w);
                return s.Oracle || forced>=0?new Helped(net,s.Oracle,forced):net;
            }
            long beat=0;
            for(int round=0,met=0;round<=s.Rounds;round++){
                int people=round==0?s.Pool:s.Round;
                var now=(float[])(calmed ?? weights).Clone();
                FoeMind.Heat=FoeMind.SharpHeat=s.LearnHeat;
                int from=s.Seed*1_000_000+met;
                var books=round==0?First(pupil,()=>Net(now),from,s):Gather(pupil,()=>Net(now),from,people,s.Curiosity,s);
                if(round>0 && s.Forget)shelf.Clear();
                int begin=met;
                met+=people;
                // One pair of opponents in ten is only for the exam: one early fight and one late fight.
                shelf.AddRange(books.Where((_,k)=>(begin+k)%20>1));
                var exam=books.Where((_,k)=>(begin+k)%20<=1).ToArray();
                int readings=round==0?s.Passes*2:s.Passes;
                float pace=s.Rate*MathF.Pow(s.Fall,round);
                var order=Enumerable.Range(0,shelf.Count).ToArray();
                for(int pass=0;pass<readings;pass++){
                    float calm=pace*(1-.9f*pass/readings);
                    random.Shuffle(order);
                    double sum=0;long seen=0;
                    for(int at=0;at<order.Length;at+=s.Batch){
                        int size=Math.Min(s.Batch,order.Length-at),begun=at;
                        var slopes=new float[size][];
                        var marks=new (double Error,int Count)[size];
                        Parallel.For(0,size,i=>{
                            slopes[i]=new float[weights.Length];
                            marks[i]=NetSchool.Study(design,weights,slopes[i],shelf[order[begun+i]],order[begun+i]);
                        });
                        sum+=marks.Sum(m=>m.Error);seen+=marks.Sum(m=>m.Count);
                        // Added up in a fixed order, so the same settings write the same weights.
                        float share=1f/Math.Max(1,marks.Sum(m=>m.Count));
                        beat++;
                        float a=1-MathF.Pow(.9f,beat),b=1-MathF.Pow(.999f,beat);
                        for(int w=0;w<weights.Length;w++){
                            float slope=0;
                            for(int i=0;i<size;i++)slope+=slopes[i][w];
                            slope*=share;
                            first[w]=.9f*first[w]+.1f*slope;
                            second[w]=.999f*second[w]+.001f*slope*slope;
                            weights[w]-=calm*((first[w]/a)/(MathF.Sqrt(second[w]/b)+1e-8f)+s.Decay*weights[w]);
                        }
                        if(s.Average>0){
                            calmed??=(float[])weights.Clone();
                            for(int w=0;w<weights.Length;w++)calmed[w]=s.Average*calmed[w]+(1-s.Average)*weights[w];
                        }
                    }
                    var (error,mean)=Exam(design,calmed ?? weights,exam);
                    losses.Add(new{Round=round,Pass=pass,Beat=beat,Train=Math.Round(sum/Math.Max(1,seen),5),Exam=Math.Round(error,5),Mean=Math.Round(mean,5)});
                }
                if(!Array.TrueForAll(weights,float.IsFinite))throw new Exception("The net broke");
                var kept=(float[])(calmed ?? weights).Clone();
                if(!s.Watch && round<s.Rounds)continue;
                var grade=Judge(pupil,()=>Net(kept),s,true);
                curve.Add(new{Fights=met*3,Wins=Math.Round(grade.Wins.Sum()/(3.0*s.Judges),4),Rate=Math.Round(grade.Rate,4),Error=Math.Round(grade.Error,4)});
                if(round<s.Rounds)continue;
                pages.Add(Page("trained, skilled",grade,true));
                if(s.Ordinary)pages.Add(Page("trained, ordinary",Judge(pupil,()=>Net(kept),s,false),true));
                if(s.Force)for(int i=0;i<foe.Outputs;i++){int one=i;pages.Add(Page("force "+labels[i],Judge(pupil,()=>Net(kept,one),s,true)));}
                var bytes=new byte[kept.Length*4];
                Buffer.BlockCopy(kept,0,bytes,0,bytes.Length);
                File.WriteAllText(Path.ChangeExtension(file,".net"),Convert.ToBase64String(bytes));
            }
        }
        string to=Path.ChangeExtension(file,".result");
        File.WriteAllText(to+".part",JsonSerializer.Serialize(new{Settings=s,Weights=weightsUsed,Labels=labels,Seconds=Math.Round(watch.Elapsed.TotalSeconds,1),Curve=curve,Losses=losses,Pages=pages}));
        File.Move(to+".part",to,true);
        Console.WriteLine($"{Path.GetFileNameWithoutExtension(file)}: {watch.Elapsed.TotalSeconds:F0} s");
    }
    static (double Error,double Mean) Exam(Design design,float[] weights,List<NetSchool.Step>[] exam)
    {
        var marks=new (double Error,int Count)[exam.Length];
        Parallel.For(0,exam.Length,k=>marks[k]=NetSchool.Study(design,weights,null,exam[k],0));
        var harms=exam.SelectMany(e=>e).Where(x=>x.Facts==null && !float.IsNaN(x.Harm)).ToArray();
        double plain=harms.GroupBy(x=>x.Output).Sum(g=>{double mean=g.Average(x=>x.Harm);return g.Sum(x=>(x.Harm-mean)*(x.Harm-mean));})/Math.Max(1,harms.Length);
        return (marks.Sum(m=>m.Error)/Math.Max(1,marks.Sum(m=>m.Count)),plain);
    }
}
