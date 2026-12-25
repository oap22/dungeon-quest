using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

/// <summary>Picks the net that a boss uses in the story, out of several training runs. See tools/train_story.sh.</summary>
static class StorySchool
{
    static int Number(string name,int fallback)=>int.TryParse(Environment.GetEnvironmentVariable(name),out int n)?n:fallback;
    const int Fights=4,Picking=980_000_000,Exam=985_000_000;
    static readonly BossFair[] Fair={VarkunChecks.Fair,NerathChecks.Fair,AzharChecks.Fair,YlvaraChecks.Fair,CaelanChecks.Fair,AurenChecks.Fair};
    static readonly Dictionary<string,Action> Rules=new(){
        ["aldren"]=AldrenChecks.Run,["old-hollow"]=HollowChecks.Run,["varkun"]=VarkunChecks.Run,["nerath"]=NerathChecks.Run,
        ["azhar"]=AzharChecks.Run,["ylvara"]=YlvaraChecks.Run,["caelan"]=CaelanChecks.Run,["auren"]=AurenChecks.Run};
    /// <summary>The same questions that the rule checks ask: of every model file, and of the boss with this net in the story. Throws when the net is not fair.</summary>
    static void Ask(MindPlan plan,string run,Brain brain)
    {
        var usual=plan.Standard;
        plan.Standard=brain;
        try{
            Rules[plan.Folder]();
            if(plan.Name==HollowTrial.Plan.Name)HollowChecks.Fair(run,brain);
            Array.Find(Fair,f=>f.Name==plan.Name)?.Level(run,brain);
        }finally{plan.Standard=usual;}
    }

    /// <summary>Every opponent fights the boss some times, and the boss learns from it as in the game. Opponents run from ordinary to skilled.</summary>
    static BossSchool.Bout[][] Play(BossSchool.Pupil pupil,Brain brain,int first,int people,bool real=false,float? skill=null)
    {
        var all=new BossSchool.Bout[people][];
        Parallel.For(0,people,k=>all[k]=BossSchool.Meet(pupil,brain,first+k,Fights,m=>{},skill:skill ?? (k+.5f)/people,real:real));
        return all;
    }
    static (double Hits,double Time) Sum(BossSchool.Bout[] one,int from,int to)=>(one[from..to].Sum(b=>(double)b.Hits),one[from..to].Sum(b=>(double)b.Seconds)/60);
    static double Pace(BossSchool.Bout[][] all,int from,int to)=>all.Sum(b=>Sum(b,from,to).Hits)/all.Sum(b=>Sum(b,from,to).Time);
    /// <summary>How many percent more hits a minute the first boss lands than the second, with one standard error. Both met the same opponents, so the error comes from the difference of each one.</summary>
    static (double More,double Error) Gain(BossSchool.Bout[][] net,BossSchool.Bout[][] now,int from,int to)
    {
        double ratio=Pace(net,from,to)/Pace(now,from,to);
        double[] Pull(BossSchool.Bout[][] all)
        {
            double pace=Pace(all,from,to),hits=all.Sum(b=>Sum(b,from,to).Hits);
            return all.Select(b=>{var (h,t)=Sum(b,from,to);return (h-pace*t)/hits;}).ToArray();
        }
        double error=Math.Sqrt(Pull(net).Zip(Pull(now),(a,b)=>(a-b)*(a-b)).Sum());
        return (100*(ratio-1),100*ratio*error);
    }
    static (double More,double Error) Wins(BossSchool.Bout[][] net,BossSchool.Bout[][] now)
    {
        var each=net.Zip(now,(a,b)=>a.Average(x=>x.Won?100.0:0)-b.Average(x=>x.Won?100.0:0)).ToArray();
        double mean=each.Average();
        return (mean,Math.Sqrt(each.Sum(e=>(e-mean)*(e-mean)))/each.Length);
    }
    static string Text((double More,double Error) one,string unit)=>FormattableString.Invariant($"{one.More:+0.0;-0.0} {unit} +- {one.Error:F1}");

    /// <summary>Measures every run of one boss against the blank net. The best run goes into the game only if it is clearly better, also than the luck of a seed, and if a careful player can still answer it.</summary>
    /// <param name="from">The folder of the runs: (boss)/seed(n).json.</param>
    internal static void Publish(string from)
    {
        string folder=Environment.GetEnvironmentVariable("QUEST_BOSS") is {Length:>0} name?name:throw new ArgumentException("QUEST_BOSS names the boss");
        string to=Environment.GetEnvironmentVariable("QUEST_OUT") ?? throw new ArgumentException("QUEST_OUT names the folder for the models");
        var pupil=BossSchool.Pick();
        var plan=pupil.Plan;
        int people=Number("QUEST_JUDGES",1000);
        var files=Directory.GetFiles(Path.Combine(from,folder),"seed*.json").Order().ToArray();
        if(files.Length<2)throw new ArgumentException("One run says nothing about the luck of a seed. Train at least two.");
        var blank=new Dense(new Mind(plan.Inputs,8,plan.Outputs));
        var brains=files.Select(f=>BrainFile.Read(File.ReadAllText(f)).Levels[^1].Brain).ToArray();
        var now=Play(pupil,blank,Picking,people);
        var gains=brains.Select(b=>Gain(Play(pupil,b,Picking,people),now,0,Fights).More).ToArray();
        double spread=gains.Max()-gains.Min();
        Console.WriteLine($"{plan.Name}\n  each seed against the blank net, hits a minute on the picking opponents: {string.Join(", ",gains.Select(g=>g.ToString("+0.0;-0.0")))} %");
        foreach(int i in Enumerable.Range(0,files.Length).OrderByDescending(i=>gains[i])){
            string run=Path.GetFileName(files[i]);
            try{Ask(plan,run,brains[i]);}
            catch(Exception ex) when(ex is not OutOfMemoryException){
                Console.WriteLine($"  {run} is out: {(ex is AggregateException all?all.InnerException:ex).Message}");
                continue;
            }
            // Other opponents than the ones that picked it.
            var (net,old)=(Play(pupil,brains[i],Exam,people),Play(pupil,blank,Exam,people));
            var gain=Gain(net,old,0,Fights);
            Console.WriteLine($"  {run}: {Pace(old,0,Fights):F2} to {Pace(net,0,Fights):F2} hits a minute, {Text(gain,"%")}. First fight {Text(Gain(net,old,0,1),"%")}, last {Text(Gain(net,old,Fights-1,Fights),"%")}");
            foreach(var (who,skill) in new[]{("ordinary",0f),("skilled",1f)}){
                var (a,b)=(Play(pupil,brains[i],Exam,people,true,skill),Play(pupil,blank,Exam,people,true,skill));
                Console.WriteLine($"  real fights, {who} opponents: he wins {b.Average(x=>x.Average(y=>y.Won?100.0:0)):F1} % to {a.Average(x=>x.Average(y=>y.Won?100.0:0)):F1} %, {Text(Wins(a,b),"points")}");
            }
            bool better=gain.More>3*gain.Error && gain.More>spread;
            Console.WriteLine($"  {(better?"SHIP":"NO NET")}: the gain must be more than three errors ({3*gain.Error:F1}) and more than the gap between the seeds ({spread:F1})");
            if(!better)return;
            var page=JsonNode.Parse(File.ReadAllText(files[i]));
            var level=page["Levels"].AsArray().MaxBy(l=>(int)l["Fights"]).DeepClone();
            page["Name"]="standard";
            page["About"]=$"{(string)page["About"]} The best of {files.Length} runs. It does not see the habit profile.";
            page["Levels"]=new JsonArray(level);
            string path=Path.Combine(to,folder,"standard.json");
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path,page.ToJsonString(new(){WriteIndented=true})+"\n");
            return;
        }
        Console.WriteLine("  NO NET: no run is fair to a careful player");
    }
}
