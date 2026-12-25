using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

/// <summary>What one net does to simulated players in real fights with one potion: how many it wins, and how often each of its answers hurts.
/// QUEST_CLIMB is "random", "blank", or files of BossSchool, NetSchool (roundN.json, with QUEST_DESIGN for the shape) or game/models, with ';' between them.
/// "FILE@16" is that net, but it always gives answer 16 where it is allowed. Players who stand still at some moment are counted apart, because they lose far more often.
/// QUEST_PEOPLE is how many players each one meets, four times each. QUEST_FIRST is the number of the first player, so a last check can use players whom no run has met.</summary>
static class HollowClimb
{
    static int Number(string name,int fallback)=>int.TryParse(Environment.GetEnvironmentVariable(name),out int n)?n:fallback;
    /// <summary>Always gives one answer where it may.</summary>
    sealed class Always(int output,Brain inner):Brain
    {
        internal override float[] Guess(float[] seen,bool[] allowed){var guess=(float[])inner.Guess(seen,allowed).Clone();if(allowed[output])guess[output]+=1000;return guess;}
        internal override void Chose(int o,float[] seen)=>inner.Chose(o,seen);
        internal override void Ended(Outcome end)=>inner.Ended(end);
        internal override Brain Fresh()=>new Always(output,inner.Fresh());
        internal override float[] Remember()=>inner.Remember();
        internal override void Recall(float[] memory)=>inner.Recall(memory);
    }
    static Brain Load(MindPlan foe,string file)
    {
        if(file.Split('@') is {Length:2} two)return new Always(int.Parse(two[1]),Load(foe,two[0]));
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
                var won=new double[people];var hits=new double[people];var minutes=new double[people];
                var stops=Enumerable.Range(0,people).Select(k=>new BossSpar(first+k,skill:skill).Stops).ToArray();
                Parallel.For(0,people,k=>{
                    var bouts=BossSchool.Meet(pupil,brain,first+k,4,m=>{if(file=="random"){m.Curiosity=1;m.Asleep=true;}},(m,h)=>{if(!stops[k])all.Add((m.Output,h));},parts:false,skill:skill,real:true);
                    won[k]=bouts.Average(b=>b.Won?1.0:0);
                    hits[k]=bouts.Sum(b=>(double)b.Hits);minutes[k]=bouts.Sum(b=>(double)b.Seconds)/60;
                });
                foreach(bool still in new[]{false,true}){
                    var some=Enumerable.Range(0,people).Where(k=>stops[k]==still).ToArray();
                    // Nobody good stands still for long, so this group can be empty.
                    if(some.Length==0)continue;
                    double mean=some.Average(k=>won[k]),error=Math.Sqrt(some.Sum(k=>(won[k]-mean)*(won[k]-mean)))/some.Length;
                    double time=some.Sum(k=>minutes[k]),pace=some.Sum(k=>hits[k])/time,off=Math.Sqrt(some.Sum(k=>Math.Pow(hits[k]-pace*minutes[k],2)))/time;
                    Console.WriteLine(FormattableString.Invariant($"{Path.GetFileName(file)} {(skill==0?"ordinary":"skilled"),-8} {(still?"stop":"move")}: {pace:F3} +- {off:F3} hits a minute, wins {mean*100:F1} +- {error*100:F1} in 100, {time/some.Length/4*60:F0} s a fight"));
                }
                if(Number("QUEST_CENSUS",0)>0)for(int head=0,output=0;head<foe.Heads.Length;head++){
                    int from=output,count=foe.Heads[head].Answers,sum=all.Count(a=>a.Output>=from && a.Output<from+count);
                    Console.WriteLine($"    {foe.Heads[head].Name,-10}"+string.Join("  ",Enumerable.Range(from,count).Select(o=>{var some=all.Where(a=>a.Output==o).ToArray();return FormattableString.Invariant($"{100.0*some.Length/Math.Max(1,sum),3:F0} % at {(some.Length==0?0:some.Average(a=>a.Harm)),5:F2}");}))+$"   ({(double)sum/stops.Count(s=>!s)/4:F1} a fight, players who move)");
                    output+=count;
                }
            }
        }
    }
}
