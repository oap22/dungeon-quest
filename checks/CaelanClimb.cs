using System;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

/// <summary>Measures Caelan for the hill climb: real fights won with one potion, and how often each choice lands, against ordinary and skilled players.
/// QUEST_CLIMB=1000 is the number of players. QUEST_NET names round files of tools/train_designs.sh (dense-24), with commas between them. Without it the net is blank.
/// QUEST_FIRST is the first player in millions: 870 while climbing, and 960 only for the last check.</summary>
static class CaelanClimb
{
    /// <summary>Another brain, but some of its answers to one question are taken away. Without both turned cuts he is the Caelan of before.</summary>
    sealed class Without(Brain brain,params int[] outputs):Brain
    {
        internal override float[] Guess(float[] seen,bool[] allowed)
        {
            var guess=brain.Guess(seen,allowed);
            foreach(int one in outputs)guess[one]=-99;
            return guess;
        }
        internal override void Chose(int output,float[] seen)=>brain.Chose(output,seen);
        internal override void Ended(Outcome end)=>brain.Ended(end);
        internal override Brain Fresh()=>new Without(brain.Fresh(),outputs);
        internal override float[] Remember()=>brain.Remember();
        internal override void Recall(float[] memory)=>brain.Recall(memory);
    }
    internal static Brain Read(string file)
    {
        var plan=DinnerTrial.Plan;
        var design=Design.Make("dense",plan.Inputs,plan.Outputs,new System.Collections.Generic.Dictionary<string,int>{["Hidden"]=24});
        var weights=new float[design.Weights];
        Buffer.BlockCopy(Convert.FromBase64String((string)JsonNode.Parse(File.ReadAllText(file))["Weights"]),0,weights,0,weights.Length*4);
        return new NetBrain(design,weights);
    }
    internal static void Run(int people)
    {
        var plan=DinnerTrial.Plan;
        var pupil=BossSchool.Pupils["caelan"];
        int first=(int.TryParse(Environment.GetEnvironmentVariable("QUEST_FIRST"),out int f)?f:870)*1_000_000,again=plan.First(DinnerTrial.HeadAgain);
        string nets=Environment.GetEnvironmentVariable("QUEST_NET");
        foreach(string file in string.IsNullOrEmpty(nets)?new[]{""}:nets.Split(',')){
            Brain net=file==""?new Dense(new Mind(plan.Inputs,8,plan.Outputs)):Read(file);
            Console.WriteLine(file==""?"blank net":file);
            foreach(var (name,brain) in new (string,Brain)[]{("before: never turns",new Without(net,again+1,again+2)),("turns, his choice",net),
                ("always cuts near",new Without(net,again,again+2)),("always cuts far",new Without(net,again,again+1))}){
                // QUEST_ROWS picks some of these rows, such as before,step.
                if(Environment.GetEnvironmentVariable("QUEST_ROWS") is {Length:>0} rows && !rows.Split(',').Any(name.Contains))continue;
                foreach(float skill in Environment.GetEnvironmentVariable("QUEST_SKILL")=="100-100"?new[]{1f}:new[]{0f,1f}){
                    var all=new BossSchool.Bout[people][];
                    var counts=new int[people][];var harms=new float[people][];
                    Parallel.For(0,people,k=>{
                        var count=new int[plan.Outputs];var harm=new float[plan.Outputs];
                        // Every fight starts at the beginning, as in the game.
                        all[k]=BossSchool.Meet(pupil,brain,first+k,4,_=>{},(move,h)=>{count[move.Output]++;harm[move.Output]+=h;},parts:false,skill:skill,real:true);
                        (counts[k],harms[k])=(count,harm);
                    });
                    // One player's four fights belong together, so the error comes from the players.
                    var wins=all.Select(b=>b.Average(x=>x.Won?100.0:0)).ToArray();
                    double mean=wins.Average(),error=Math.Sqrt(wins.Average(w=>(w-mean)*(w-mean))/people);
                    double minutes=all.Sum(b=>b.Sum(x=>(double)x.Seconds))/60;
                    Console.WriteLine($"  {name,-27} {(skill>0?"skilled ":"ordinary")} wins {mean:F1} +- {error:F1} in 100, {all.Sum(b=>b.Sum(x=>x.Hits))/minutes:F2} hits/min, {minutes*60/people/4:F0} s; "+
                        string.Join("; ",new[]{DinnerTrial.HeadTurn,DinnerTrial.HeadAgain}.Select(head=>string.Join(" ",Enumerable.Range(plan.First(head),plan.Heads[head].Answers).Select(o=>{
                            int n=counts.Sum(c=>c[o]);return $"{plan.Heads[head].Name}{o-plan.First(head)} {(n==0?0:harms.Sum(h=>h[o])/n*100):F0}% of {n}";})))));
                }
            }
        }
    }
}
