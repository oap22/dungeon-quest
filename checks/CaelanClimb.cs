using System;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

/// <summary>Measures Caelan for the hill climb: hits a minute, real fights won with one potion, and how often each choice lands, against ordinary and skilled players.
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
    static double Error(System.Collections.Generic.IEnumerable<double> list){var d=list.ToArray();double mean=d.Average();return Math.Sqrt(d.Sum(x=>(x-mean)*(x-mean))/(d.Length-1)/d.Length);}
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
            var old=new System.Collections.Generic.Dictionary<(float,bool),(double[] Wins,double Pace,double[] Pulls)>();
            // A habit gives one answer to one question for ever, and the net answers the rest.
            var habits=plan.Heads.SelectMany((h,head)=>Enumerable.Range(0,h.Answers).Select(a=>($"habit {h.Name} {a}",(Brain)new Without(net,Enumerable.Range(plan.First(head),h.Answers).Where(o=>o!=plan.First(head)+a).ToArray()))));
            foreach(var (name,brain) in new (string,Brain)[]{("before: never turns",new Without(net,again+1,again+2)),("turns, his choice",net),
                ("always cuts near",new Without(net,again,again+2)),("always cuts far",new Without(net,again,again+1))}.Concat(Environment.GetEnvironmentVariable("QUEST_ROWS")?.Contains("habit")==true?habits:[])){
                // QUEST_ROWS picks some of these rows, such as before,near. The habits are many, so they run only when asked for: choice,habit.
                if(Environment.GetEnvironmentVariable("QUEST_ROWS") is {Length:>0} only && !only.Split(',').Any(name.Contains))continue;
                foreach(float skill in Environment.GetEnvironmentVariable("QUEST_SKILL")=="100-100"?new[]{1f}:new[]{0f,1f}){
                    var all=new BossSchool.Bout[people][];
                    var counts=new int[people][];var harms=new float[people][];
                    Parallel.For(0,people,k=>{
                        var count=new int[plan.Outputs];var harm=new float[plan.Outputs];
                        // Every fight starts at the beginning, as in the game.
                        all[k]=BossSchool.Meet(pupil,brain,first+k,4,_=>{},(move,h)=>{count[move.Output]++;harm[move.Output]+=h;},parts:false,skill:skill,real:true);
                        (counts[k],harms[k])=(count,harm);
                    });
                    // Players who stop at some moment lose most fights to any boss, so they have a line of their own.
                    foreach(bool stops in new[]{false,true}){
                        if(stops && skill>=1)continue; // A fully skilled player never stops.
                        var rows=Enumerable.Range(0,people).Where(k=>new BossSpar(first+k,skill:skill).Stops==stops).ToArray();
                        // One player's four fights belong together, so the error comes from the players.
                        var wins=rows.Select(k=>all[k].Average(x=>x.Won?100.0:0)).ToArray();
                        var hits=rows.Select(k=>all[k].Sum(x=>(double)x.Hits)).ToArray();var time=rows.Select(k=>all[k].Sum(x=>(double)x.Seconds)/60).ToArray();
                        double pace=hits.Sum()/time.Sum();
                        var pulls=rows.Select((_,i)=>(hits[i]-pace*time[i])/time.Average()).ToArray();
                        var key=(skill,stops);
                        // The first row is the Caelan of before, and the gain is over the same players.
                        if(!old.ContainsKey(key))old[key]=(wins,pace,pulls);
                        var was=old[key];
                        Console.WriteLine($"  {name,-24} {(skill>0?"skilled ":"ordinary")} {(stops?"stop":"move")}: {pace:F3} hits/min ({pace-was.Pace:+0.000;-0.000} +- {Error(pulls.Zip(was.Pulls,(x,y)=>x-y)):F3}), {hits.Average()/4:F3} hits a fight of {time.Average()/4*60:F0} s, wins {wins.Average():F1} ({wins.Average()-was.Wins.Average():+0.0;-0.0} +- {Error(wins.Zip(was.Wins,(x,y)=>x-y)):F1})"+
                            (stops?"":"; "+string.Join(" ",new[]{DinnerTrial.HeadTurn,DinnerTrial.HeadAgain}.SelectMany(head=>Enumerable.Range(plan.First(head),plan.Heads[head].Answers).Select(o=>{
                                int n=rows.Sum(k=>counts[k][o]);return $"{plan.Heads[head].Name}{o-plan.First(head)} {(n==0?0:rows.Sum(k=>harms[k][o])/n*100):F0}% of {n}";})))));
                    }
                }
            }
        }
    }
}
