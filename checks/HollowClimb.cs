using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

/// <summary>What one net does to simulated players in real fights with one potion: how many it wins, and how often each of its answers hurts.
/// QUEST_CLIMB is "random", "blank", or files of BossSchool, NetSchool (roundN.json, with QUEST_DESIGN for the shape) or game/models, with ';' between them.
/// QUEST_PEOPLE is how many players each one meets, four times each. QUEST_FIRST is the number of the first player, so a last check can use players whom no run has met.</summary>
static class HollowClimb
{
    static int Number(string name,int fallback)=>int.TryParse(Environment.GetEnvironmentVariable(name),out int n)?n:fallback;
    static Brain Load(MindPlan foe,string file)
    {
        if(file is "random" or "blank")return new Dense(new Mind(foe.Inputs,8,foe.Outputs));
        string text=File.ReadAllText(file);
        var page=JsonNode.Parse(text);
        if(page["Levels"]!=null)return BrainFile.Read(text).Levels[^1].Brain;
        var plan=NetSchool.Plans(foe).First(p=>p.File==(Environment.GetEnvironmentVariable("QUEST_DESIGN") is {Length:>0} name?name:"dense-24"));
        var design=Design.Make(plan.Kind,foe.Inputs,foe.Outputs,plan.Shape);
        var weights=new float[design.Weights];
        Buffer.BlockCopy(Convert.FromBase64String((string)page["Weights"]),0,weights,0,weights.Length*4);
        return new NetBrain(design,weights);
    }
    internal static void Run(string files)
    {
        var pupil=BossSchool.Pick();
        var foe=pupil.Plan;
        int people=Number("QUEST_PEOPLE",1000),first=Number("QUEST_FIRST",950_000_000);
        foreach(string file in files.Split(';',StringSplitOptions.RemoveEmptyEntries)){
            var brain=Load(foe,file);
            foreach(int skill in new[]{0,1}){
                var all=new ConcurrentBag<(int Output,float Harm)>();
                var won=new double[people];double seconds=0,hits=0;
                object door=new();
                Parallel.For(0,people,k=>{
                    var bouts=BossSchool.Meet(pupil,brain,first+k,4,m=>{if(file=="random"){m.Curiosity=1;m.Asleep=true;}},(m,h)=>all.Add((m.Output,h)),parts:false,skill:skill,real:true);
                    won[k]=bouts.Average(b=>b.Won?1.0:0);
                    lock(door){seconds+=bouts.Sum(b=>(double)b.Seconds);hits+=bouts.Sum(b=>(double)b.Hits);}
                });
                double mean=won.Average(),error=Math.Sqrt(won.Sum(w=>(w-mean)*(w-mean)))/people;
                Console.WriteLine(FormattableString.Invariant($"{file} {(skill==0?"ordinary":"skilled")}: wins {mean*100:F1} +- {error*100:F1} in 100, {hits/seconds*60:F2} hits a minute, {seconds/people/4:F0} s a fight"));
                if(Number("QUEST_CENSUS",0)>0)for(int head=0,output=0;head<foe.Heads.Length;head++){
                    int from=output,count=foe.Heads[head].Answers,sum=all.Count(a=>a.Output>=from && a.Output<from+count);
                    Console.WriteLine($"    {foe.Heads[head].Name,-10}"+string.Join("  ",Enumerable.Range(from,count).Select(o=>{var some=all.Where(a=>a.Output==o).ToArray();return FormattableString.Invariant($"{100.0*some.Length/Math.Max(1,sum),3:F0} % at {(some.Length==0?0:some.Average(a=>a.Harm)),5:F2}");}))+$"   ({(double)sum/people/4:F1} a fight)");
                    output+=count;
                }
            }
        }
    }
}
