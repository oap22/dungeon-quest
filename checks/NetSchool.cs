using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

/// <summary>Trains any design from Designs.cs on any boss of BossSchool.Pupils, keeps a level after several rounds, and measures each one. See tools/train_design.sh.</summary>
static class NetSchool
{
    /// <summary>The recipe for one model in the menu.</summary>
    internal sealed record Plan(string File,string Name,string Kind,string About,Dictionary<string,int> Shape);
    static Dictionary<string,int> Shape(params (string,int)[] sizes)=>sizes.ToDictionary(s=>s.Item1,s=>s.Item2);
    static Dictionary<string,int> Groups(MindPlan foe)=>foe.Heads.Select((head,i)=>("Group"+(i+1),head.Answers)).ToDictionary(g=>g.Item1,g=>g.Answers);
    internal static Plan[] Plans(MindPlan foe)
    {
        int States=foe.States;
        return new Plan[]{
            new("linear","Linear","linear","Weighs what it sees and adds it up. No hidden layer.",Shape()),
            new("dense-8","Dense, small","dense","One hidden layer of 8.",Shape(("Hidden",8))),
            new("dense-24","Dense, medium","dense","One hidden layer of 24.",Shape(("Hidden",24))),
            new("dense-96","Dense, large","dense","One hidden layer of 96.",Shape(("Hidden",96))),
            new("deep","Deep","deep","Two hidden layers of 48, for more complex patterns.",Shape(("Hidden",48),("Second",48))),
            new("split","Split","split","A separate small net for each question it answers.",new(Groups(foe)){["Hidden"]=12}),
            new("experts","Experts","experts","Four nets, and a gate that guesses your type from your habits.",Shape(("States",States),("Experts",4),("Hidden",12))),
            new("recurrent","Recurrent","recurrent","Builds its own memory of how you fight.",Shape(("States",States),("Memory",24),("Hidden",24))),
            new("attention","Attention","attention","Looks back at its last 32 attacks and what you did.",Shape(("States",States),("Length",32),("Width",16),("Hidden",24))),
            new("ensemble","Ensemble","ensemble","Six nets that learned from different fights and take turns.",Shape(("Members",6),("Hidden",16))),
            new("council","Council","council","A dense, a recurrent and an attention net. A gate gives each one a probability.",Shape(("States",States),("Dense",24),("Memory",24),("Length",32),("Width",16),("Hidden",24)))};
    }

    /// <summary>What one opponent showed the tree, in order: a choice (with the harm it did) or the end of an attack.</summary>
    internal sealed class Step { internal float[] Seen,Facts;internal int Output;internal float Harm=float.NaN; }

    /// <summary>Thinks with another brain and writes down everything.</summary>
    sealed class Scribe(Brain brain,List<Step> notes,int outputs):Brain
    {
        internal override float[] Guess(float[] seen,bool[] allowed)=>brain.Guess(seen,allowed);
        internal override void Chose(int output,float[] seen){brain.Chose(output,seen);notes.Add(new(){Seen=seen,Output=output});}
        internal override void Ended(Outcome end)
        {
            brain.Ended(end);
            // The inputs of a choice are a new array each time, so this finds the choice itself.
            notes.Last(s=>ReferenceEquals(s.Seen,end.Seen)).Harm=end.Harm;
            notes.Add(new(){Facts=NetBrain.Facts(end,outputs)});
        }
    }

    internal static float[] Start(string kind,Design design,int seed)
    {
        // Small random numbers everywhere. The size of a layer's weights hardly matters here, because Adam sets its own pace.
        var random=new Random(83+seed);
        var weights=new float[design.Weights];
        float scale=kind=="linear"?0:.25f;
        for(int i=0;i<weights.Length;i++)weights[i]=(float)(random.NextDouble()*2-1)*scale;
        return weights;
    }
    /// <summary>The squared error on one opponent. With slopes it also adds the slope of every weight. It returns the error and the number of choices.</summary>
    internal static (double Error,int Count) Study(Design design,float[] weights,float[] slopes,List<Step> steps,int salt,Columns columns=null)
    {
        // Each thread reads one opponent after another, and needs vectors of the same sizes for all of them.
        var g=new Graph(weights,slopes,columns,slopes==null?reading??=new():learning??=new());
        var memory=design.Fresh(g);
        var marks=marked??=new();
        marks.Clear();
        double error=0;int count=0,at=0;
        foreach(var step in steps){
            at++;
            if(step.Facts!=null){
                if(!design.Remembers)continue;
                if(slopes==null)g.Recycle();
                design.Observe(g,memory,step.Facts);
                if(slopes==null)g.Keep(memory);
                continue;
            }
            // The fight ended before this attack did.
            if(float.IsNaN(step.Harm))continue;
            if(slopes==null){
                g.Recycle();
                float miss=design.Values(g,step.Seen,memory).V[step.Output]-step.Harm;
                error+=miss*miss;count++;
                continue;
            }
            var voices=design.Voices(g,step.Seen,memory);
            float first=voices[0].V[step.Output]-step.Harm;
            error+=first*first;
            for(int k=0;k<voices.Length;k++){
                if(design.Halves && ((uint)(salt*31+7)*2654435761u>>(8+k)&1)==0)continue;
                marks.Add((voices[k],step.Output,2*(voices[k].V[step.Output]-step.Harm)));
            }
            count++;
        }
        if(slopes!=null){
            foreach(var (v,output,slope) in marks)v.G[output]+=slope;
            g.Back();
        }
        return (error,count);
    }

    [ThreadStatic] static Graph.Store reading,learning;
    [ThreadStatic] static List<(Graph.Vec V,int Output,float Slope)> marked;

    /// <summary>Where the time of a run goes. Processor seconds count all threads, so another job on the machine changes them little.</summary>
    sealed class Ledger
    {
        readonly Dictionary<string,(double Clock,double Work)> spent=new();
        readonly System.Diagnostics.Process self=System.Diagnostics.Process.GetCurrentProcess();
        double Work(){self.Refresh();return self.TotalProcessorTime.TotalSeconds;}
        internal T Time<T>(string kind,Func<T> job)
        {
            var clock=System.Diagnostics.Stopwatch.StartNew();
            double before=Work();
            T result=job();
            var old=spent.GetValueOrDefault(kind);
            spent[kind]=(old.Clock+clock.Elapsed.TotalSeconds,old.Work+Work()-before);
            return result;
        }
        public override string ToString()=>string.Join(", ",spent.Select(s=>FormattableString.Invariant($"{s.Key} {s.Value.Clock:F1} s ({s.Value.Work:F0} processor s)")));
    }
    static int Number(string name,int fallback)=>int.TryParse(Environment.GetEnvironmentVariable(name),out int n)?n:fallback;
    /// <summary>What a foe may use against one opponent, over four fights.</summary>
    internal enum Memory { Random, None, Habits, All }
    /// <summary>Hits per minute over the fights after the first one, and in each fight, with one standard error.</summary>
    internal sealed record Grade(double Hits,double Error,(double Hits,double Error)[] Each,double Seconds,double Kills,Group Moving,Group Stopping)
    {
        /// <summary>Those who keep moving and those who stop for long are two groups: a boss beats the second one with any net.</summary>
        internal string Groups=>$"who keep moving: {Moving}; who stop for long: {Stopping}";
        public override string ToString()=>$"{Hits:F2} +- {Error:F2} hits/min (by fight {string.Join(" ",Each.Select(e=>e.Hits.ToString("F2")))}), {Seconds:F0} s, kills {Kills:P1}";
    }
    /// <summary>Some of the opponents: how many, the share of their fights that the boss wins, and its hits a minute in all four fights. Each with one standard error.</summary>
    internal readonly record struct Group(int People,double Kills,double KillsError,double Hits,double Error)
    {
        public override string ToString()=>People==0?"nobody":$"{People} players, wins {Kills:P1} +- {KillsError:P1}, {Hits:F2} +- {Error:F2} hits/min";
    }
    /// <summary>New opponents, four fights each. What it learns goes through the save, so the caps of the game hold.</summary>
    internal static Grade Measure(BossSchool.Pupil pupil,Brain brain,int people,int first,Memory memory,bool plain=false,float skill=0,bool real=false)
    {
        var all=new BossSchool.Bout[people][];
        Parallel.For(0,people,k=>all[k]=BossSchool.Meet(pupil,brain,first+k,4,m=>{
            m.Asleep=memory<=Memory.None;m.Fixed=memory==Memory.Habits;m.Curiosity=memory==Memory.Random?1:0;},null,plain,true,skill,real));
        (double,double) Rate(int from,int to)
        {
            var rows=all.Select(b=>(Hits:b[from..to].Sum(x=>(double)x.Hits),Time:b[from..to].Sum(x=>(double)x.Seconds)/60)).ToArray();
            double time=rows.Sum(r=>r.Time),rate=rows.Sum(r=>r.Hits)/time;
            return (rate,Math.Sqrt(rows.Sum(r=>Math.Pow(r.Hits-rate*r.Time,2)))/time);
        }
        Group Only(bool stops)
        {
            var some=all.Where((_,k)=>new BossSpar(first+k,plain,skill).Stops==stops).ToArray();
            if(some.Length==0)return default;
            var won=some.Select(b=>b.Average(x=>x.Won?1.0:0)).ToArray();
            double mean=won.Average(),time=some.Sum(b=>b.Sum(x=>(double)x.Seconds))/60,rate=some.Sum(b=>b.Sum(x=>(double)x.Hits))/time;
            return new(some.Length,mean,Math.Sqrt(won.Sum(w=>(w-mean)*(w-mean)))/some.Length,
                rate,Math.Sqrt(some.Sum(b=>Math.Pow(b.Sum(x=>(double)x.Hits)-rate*b.Sum(x=>(double)x.Seconds)/60,2)))/time);
        }
        var (hits,error)=Rate(1,4);
        return new(hits,error,Enumerable.Range(0,4).Select(n=>Rate(n,n+1)).ToArray(),all.Average(b=>b.Average(x=>x.Seconds)),all.Average(b=>b.Average(x=>x.Won?1.0:0)),Only(false),Only(true));
    }
    /// <summary>Three fights with each of these opponents, written down.</summary>
    internal static List<Step>[] Gather(BossSchool.Pupil pupil,Func<Brain> make,int first,int people,float curiosity)
    {
        var books=new List<Step>[people];
        Parallel.For(0,people,k=>{
            var notes=new List<Step>();
            var brain=new Scribe(make(),notes,pupil.Plan.Outputs);
            BossSchool.Meet(pupil,brain,first+k,3,m=>{m.Brain=brain;m.Curiosity=curiosity;m.Fixed=true;},(_,_)=>{},skill:BossSchool.Skill(first+k));
            books[k]=notes;
        });
        return books;
    }
    // ---- A pool of fights with random choices. Every design can read the same one, so it is fought only once for each seed.
    internal static void Pool(string file)
    {
        var pupil=BossSchool.Pick();
        int seed=Number("QUEST_SEED",0),people=Number("QUEST_PEOPLE",6000);
        var blank=new Dense(new Mind(pupil.Plan.Inputs,8,pupil.Plan.Outputs));
        var books=Gather(pupil,()=>blank,seed*1_000_000,people,1);
        Write(books,file);
        Console.WriteLine($"pool of seed {seed}: {people*3} fights, {books.Sum(b=>b.Count(s=>s.Facts!=null))} scored choices");
    }
    internal static void Write(List<Step>[] books,string file)
    {
        using var to=new BinaryWriter(File.Create(file));
        to.Write(books.Length);
        foreach(var book in books){
            to.Write(book.Count);
            foreach(var s in book){
                var row=s.Facts ?? s.Seen;
                to.Write(s.Facts!=null);to.Write(s.Output);to.Write(s.Harm);to.Write(row.Length);
                foreach(float x in row)to.Write(x);
            }
        }
    }
    internal static List<Step>[] Open(string file)
    {
        using var from=new BinaryReader(new BufferedStream(File.OpenRead(file),1<<20));
        var books=new List<Step>[from.ReadInt32()];
        for(int k=0;k<books.Length;k++){
            books[k]=new();
            for(int n=from.ReadInt32();n>0;n--){
                bool facts=from.ReadBoolean();
                var step=new Step{Output=from.ReadInt32(),Harm=from.ReadSingle()};
                var row=new float[from.ReadInt32()];
                for(int i=0;i<row.Length;i++)row[i]=from.ReadSingle();
                if(facts)step.Facts=row;else step.Seen=row;
                books[k].Add(step);
            }
        }
        return books;
    }

    /// <summary>One step of Adam. Each weight has its own sums, so several weights go at a time.</summary>
    static void Learn(float[] weights,float[] first,float[] second,ReadOnlySpan<float[]> slopes,float share,float calm,float a,float b)
    {
        int w=0,wide=Vector<float>.Count;
        for(;w+wide<=weights.Length;w+=wide){
            var slope=Vector<float>.Zero;
            foreach(var one in slopes)slope+=new Vector<float>(one,w);
            slope*=share;
            var f=.9f*new Vector<float>(first,w)+.1f*slope;
            var s=.999f*new Vector<float>(second,w)+.001f*slope*slope;
            f.CopyTo(first,w);s.CopyTo(second,w);
            (new Vector<float>(weights,w)-calm*(f/new Vector<float>(a))/(Vector.SquareRoot(s/new Vector<float>(b))+new Vector<float>(1e-8f))).CopyTo(weights,w);
        }
        for(;w<weights.Length;w++){
            float slope=0;
            foreach(var one in slopes)slope+=one[w];
            slope*=share;
            first[w]=.9f*first[w]+.1f*slope;
            second[w]=.999f*second[w]+.001f*slope*slope;
            weights[w]-=calm*(first[w]/a)/(MathF.Sqrt(second[w]/b)+1e-8f);
        }
    }

    /// <summary>First the pool, in three helpings, so there are truly weak levels too. Then rounds of fights with its own choices.</summary>
    internal static void Train(string name)
    {
        var pupil=BossSchool.Pick();
        var foe=pupil.Plan;
        var plan=Plans(foe).First(p=>p.File==name);
        string folder=Environment.GetEnvironmentVariable("QUEST_OUT") ?? throw new ArgumentException("QUEST_OUT names the folder for the results");
        int seed=Number("QUEST_SEED",0),people=Number("QUEST_PEOPLE",1000),passes=Number("QUEST_PASSES",4),judges=Number("QUEST_JUDGES",600),own=Number("QUEST_ROUNDS",2);
        float curious=Number("QUEST_CURIOSITY",35)/100f,pace=Number("QUEST_RATE",30)/10000f;
        if(seed is <0 or >799)throw new ArgumentException("QUEST_SEED goes from 0 to 799");
        string source=Environment.GetEnvironmentVariable("QUEST_POOL") ?? throw new ArgumentException("QUEST_POOL names the file of random fights");
        var ledger=new Ledger();
        var pool=ledger.Time("reading",()=>Open(source));
        var ends=new List<int>{Math.Min(40,pool.Length),Math.Min(400,pool.Length),pool.Length};
        for(int i=0;i<own;i++)ends.Add(ends[^1]+people);
        var design=Design.Make(plan.Kind,foe.Inputs,foe.Outputs,plan.Shape);
        var weights=Start(plan.Kind,design,seed);
        float[] first=new float[weights.Length],second=new float[weights.Length];
        long beat=0;
        var random=new Random(8300+seed);
        var shelf=new List<List<Step>>();
        Directory.CreateDirectory(folder);
        Console.WriteLine($"{foe.Name}, {plan.File}, seed {seed}: {weights.Length} weights");
        // The curve of the training. It only watches: the weights are the same with and without it.
        using var curve=new StreamWriter(Path.Combine(folder,"loss.csv")){AutoFlush=true};
        curve.WriteLine("step,level,training error,exam error,error of the mean");
        // After every level, two groups of new opponents: anyone, and the most skilled.
        using var hits=new StreamWriter(Path.Combine(folder,"hits.csv")){AutoFlush=true};
        hits.WriteLine("fights,skill,hits a minute,standard error");
        int watch=Number("QUEST_WATCH",150);
        string Row(FormattableString row)=>FormattableString.Invariant(row);
        for(int round=0,met=0;round<ends.Count;round++){
            var now=(float[])weights.Clone();
            var books=round<3?pool[met..ends[round]]:ledger.Time("fights",()=>Gather(pupil,()=>new NetBrain(design,now),seed*1_000_000+500_000+met,people,curious));
            int begin=met;
            met=ends[round];
            // One pair of opponents in ten is only for the exam: one early fight and one late fight.
            shelf.AddRange(books.Where((_,k)=>(begin+k)%20>1));
            var exam=(round<3?pool.Where((_,k)=>k%20<=1):books.Where((_,k)=>(begin+k)%20<=1)).ToArray();
            // Guessing the mean of each choice is the least that a net must beat.
            var harms=exam.SelectMany(e=>e).Where(s=>s.Facts==null && !float.IsNaN(s.Harm)).ToArray();
            double plain=harms.GroupBy(s=>s.Output).Sum(g=>{double mean=g.Average(s=>s.Harm);return g.Sum(s=>(s.Harm-mean)*(s.Harm-mean));})/harms.Length;
            double Exam()
            {
                var marks=new (double Error,int Count)[exam.Length];
                var columns=new Columns(weights);
                Parallel.For(0,exam.Length,k=>marks[k]=Study(design,weights,null,exam[k],0,columns));
                return marks.Sum(m=>m.Error)/marks.Sum(m=>m.Count);
            }
            double error=ledger.Time("exams",Exam);
            curve.WriteLine(Row($"{beat},{round+1},,{error:F5},{plain:F5}"));
            const int Batch=16;
            var slopes=new float[Batch][];
            // A short shelf is read more often.
            int readings=round<2?passes*5:round==2?passes*2:passes;
            // However many rounds there are, the last one ends at the same calm pace.
            float rate=pace*MathF.Pow(.6f,Math.Max(0,round-2)*2f/Math.Max(1,own));
            var order=Enumerable.Range(0,shelf.Count).ToArray();
            for(int pass=0;pass<readings;pass++){
                // The pace falls to a tenth within a round, so the round ends on calm steps.
                float calm=rate*(1-.9f*pass/readings);
                random.Shuffle(order);
                ledger.Time("learning",()=>{
                for(int at=0;at<order.Length;at+=Batch){
                    int size=Math.Min(Batch,order.Length-at);
                    var columns=new Columns(weights);
                    var counts=new int[size];
                    var misses=new double[size];
                    int begun=at,salt=pass*7+round*131;
                    Parallel.For(0,size,i=>{
                        if(slopes[i]==null)slopes[i]=new float[weights.Length];else Array.Clear(slopes[i]);
                        // The ensemble's halves belong to the opponent, not to the reading, so its nets stay different.
                        (misses[i],counts[i])=Study(design,weights,slopes[i],shelf[order[begun+i]],order[begun+i],columns);
                    });
                    // Added up in a fixed order, so the same command writes the same weights.
                    float share=1f/Math.Max(1,counts.Sum());
                    beat++;
                    curve.WriteLine(Row($"{beat},{round+1},{misses.Sum()*share:F5},,"));
                    float a=1-MathF.Pow(.9f,beat),b=1-MathF.Pow(.999f,beat);
                    Learn(weights,first,second,slopes.AsSpan(0,size),share,calm,a,b);
                }
                return 0;});
                error=ledger.Time("exams",Exam);
                curve.WriteLine(Row($"{beat},{round+1},,{error:F5},{plain:F5}"));
            }
            var kept=(float[])weights.Clone();
            // These opponents pick between trainings. The final table uses others.
            foreach(int skill in watch>0?new[]{0,1}:Array.Empty<int>()){
                var grade=ledger.Time("measuring",()=>Measure(pupil,new NetBrain(design,kept),watch,870_000_000,Memory.All,false,skill));
                hits.WriteLine(Row($"{met*3},{skill},{grade.Hits:F3},{grade.Error:F3}"));
            }
            var full=round<ends.Count-1?null:ledger.Time("measuring",()=>Measure(pupil,new NetBrain(design,kept),judges,880_000_000,Memory.All));
            Console.WriteLine($"level {round+1}: {met*3} fights, exam error {error:F4} (the mean of each choice {plain:F4}), {full}");
            var bytes=new byte[kept.Length*4];
            Buffer.BlockCopy(kept,0,bytes,0,bytes.Length);
            File.WriteAllText(Path.Combine(folder,$"round{round+1}.json"),new JsonObject{["Fights"]=met*3,["Hits"]=full?.Hits,["Weights"]=Convert.ToBase64String(bytes)}.ToJsonString());
        }
        Console.WriteLine($"time: {ledger}");
    }
    /// <summary>Measures every level of every run on new opponents, says what each memory is worth, and writes the best run of each design as a model file.
    /// Runs lie in (from)/(design)/seed*/round*.json.</summary>
    internal static void Publish(string from)
    {
        var pupil=BossSchool.Pick();
        var foe=pupil.Plan;
        string to=Environment.GetEnvironmentVariable("QUEST_OUT") ?? throw new ArgumentException("QUEST_OUT names the folder for the models");
        int people=Number("QUEST_JUDGES",1000);
        Directory.CreateDirectory(to);
        var blank=new Dense(new Mind(foe.Inputs,8,foe.Outputs));
        Console.WriteLine($"random choices: {Measure(pupil,blank,people,900_000_000,Memory.Random)}");
        Console.WriteLine($"blank net, lessons only: {Measure(pupil,blank,people,900_000_000,Memory.All)}");
        // The same table for skilled opponents, and the share of real fights (one potion) that each level wins.
        void More(Brain brain,Memory memory)
        {
            Console.WriteLine($"    skilled: {Measure(pupil,brain,people,900_000_000,memory,false,1)}");
            var any=Measure(pupil,brain,people,950_000_000,memory,false,0,true);
            var skilled=Measure(pupil,brain,people,950_000_000,memory,false,1,true);
            Console.WriteLine($"    one potion: wins {any.Kills:P1}, against skilled ones {skilled.Kills:P1}");
            Console.WriteLine($"        anyone, {any.Groups}");
            Console.WriteLine($"        skilled, {skilled.Groups}");
        }
        Console.WriteLine("  random choices");More(blank,Memory.Random);
        Console.WriteLine("  blank net");More(blank,Memory.All);
        foreach(var plan in Plans(foe)){
            string home=Path.Combine(from,plan.File);
            if(!Directory.Exists(home))continue;
            var design=Design.Make(plan.Kind,foe.Inputs,foe.Outputs,plan.Shape);
            NetBrain Net(string text)
            {
                var weights=new float[design.Weights];
                Buffer.BlockCopy(Convert.FromBase64String(text),0,weights,0,weights.Length*4);
                return new(design,weights);
            }
            var runs=Directory.GetDirectories(home,"seed*").Order().Select(run=>(Name:Path.GetFileName(run),
                Rounds:Directory.GetFiles(run,"round*.json").Select(f=>JsonNode.Parse(File.ReadAllText(f))).OrderBy(n=>(int)n["Fights"]).ToArray())).Where(r=>r.Rounds.Length>0).ToArray();
            var ends=runs.Select(r=>(double)r.Rounds[^1]["Hits"]).ToArray();
            Console.WriteLine($"{plan.Name}: {design.Weights} weights. Last level of each run on the picking opponents: "+string.Join(", ",ends.Select(e=>e.ToString("F2")))+" hits/min");
            var best=runs[Array.IndexOf(ends,ends.Max())];
            var last=Net((string)best.Rounds[^1]["Weights"]);
            foreach(var memory in new[]{Memory.None,Memory.Habits,Memory.All})Console.WriteLine($"  {best.Name}, memory {memory}: {Measure(pupil,last,people,900_000_000,memory)}");
            Console.WriteLine($"  {best.Name}, opponents without reflexes: {Measure(pupil,last,people,930_000_000,Memory.All,true)}");
            var levels=new List<(Grade Grade,int Fights,string Weights)>();
            foreach(var round in best.Rounds){
                string text=(string)round["Weights"];
                var grade=Measure(pupil,Net(text),people,900_000_000,Memory.All);
                Console.WriteLine($"  level after {(int)round["Fights"]} fights: {grade}");
                More(Net(text),Memory.All);
                levels.Add((grade,(int)round["Fights"],text));
            }
            var page=new JsonObject{["Format"]=1,["Enemy"]=foe.Name,["Name"]=plan.Name,["Kind"]=plan.Kind,["About"]=plan.About,["Inputs"]=foe.Inputs,["Outputs"]=foe.Outputs,
                ["Shape"]=new JsonObject(plan.Shape.Select(s=>KeyValuePair.Create(s.Key,(JsonNode)s.Value))),
                ["Levels"]=new JsonArray(levels.OrderBy(l=>l.Grade.Hits).Select(l=>(JsonNode)new JsonObject{["Name"]=$"After {l.Fights} fights",["Fights"]=l.Fights,
                    ["HitsPerMinute"]=Math.Round(l.Grade.Hits,2),["Error"]=Math.Round(l.Grade.Error,2),["Weights"]=l.Weights}).ToArray())};
            string json=page.ToJsonString();
            BrainFile.Read(json);
            File.WriteAllText(Path.Combine(to,plan.File+".json"),json+"\n");
        }
    }
}
