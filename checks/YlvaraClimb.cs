using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

/// <summary>Measures Ylvara for the hill climb. QUEST_CLIMB="pull [QUESTION]" forces each answer in turn, which shows how much one choice can matter at all.
/// QUEST_CLIMB="where" shows how long each turn lasts and how often it hits skilled players who move. QUEST_CLIMB="nets FOLDER ..." measures the last round of trained runs. Both use one potion and players that no training has seen.</summary>
static class YlvaraClimb
{
    /// <summary>Always wants one answer to one question, and finds all others equally good.</summary>
    internal sealed class Bent(params int[] outputs):Brain
    {
        internal override float[] Guess(float[] seen,bool[] allowed){var guess=new float[allowed.Length];foreach(int one in outputs)guess[one]=9;return guess;}
    }
    internal sealed record Row(double Wins,double Error,double Pace,double PaceError,double Turns,double Harm,double Seconds)
    {
        public override string ToString()=>FormattableString.Invariant($"wins {Wins*100,5:F1} +- {Error*100:F1}  {Pace,5:F2} +- {PaceError:F2} hits/min  {Turns,5:F1} turns/min  {Harm:F2} harm a turn  {Seconds,4:F0} s");
    }
    /// <summary>Four fights with each player. The error is the spread between players, not between fights, because the fights of one player are alike.</summary>
    /// <param name="moving">Only players who never stop for long, or only those who do. One in six stops, and she wins most of those fights, whatever she chooses.</param>
    internal static Row Measure(Brain brain,int first,int people,float skill,bool random=false,bool lessons=true,bool moving=true)
    {
        var who=Enumerable.Range(first,people*(moving?2:12)).Where(k=>new BossSpar(k,false,skill).Stops!=moving).Take(people).ToArray();
        people=who.Length;
        var pupil=BossSchool.Pupils["ylvara"];
        var bouts=new BossSchool.Bout[people][];
        var turns=new (int Count,float Harm)[people];
        Parallel.For(0,people,k=>{
            // A sink makes the school start some fights late, so parts is off.
            bouts[k]=BossSchool.Meet(pupil,brain,who[k],4,m=>{m.Asleep=!lessons;m.Curiosity=random?1:0;},(move,harm)=>{
                if(move.Head==LakeTrial.HeadTurn){turns[k].Count++;turns[k].Harm+=harm;}
            },parts:false,skill:skill,real:true);
        });
        var wins=bouts.Select(b=>b.Average(x=>x.Won?1.0:0)).ToArray();
        double mean=wins.Average(),time=bouts.Sum(b=>b.Sum(x=>(double)x.Seconds))/60;
        int count=turns.Sum(t=>t.Count);
        double pace=bouts.Sum(b=>b.Sum(x=>(double)x.Hits))/time;
        double off=Math.Sqrt(bouts.Sum(b=>Math.Pow(b.Sum(x=>x.Hits)-pace*b.Sum(x=>(double)x.Seconds)/60,2)))/time;
        return new(mean,Math.Sqrt(wins.Sum(w=>(w-mean)*(w-mean))/people/(people-1)),pace,off,count/time,turns.Sum(t=>t.Harm)/count,time*60/people/4);
    }
    /// <summary>Where the time goes, and where the hits fall, with random choices.</summary>
    static void Where(int first,int people,float skill,int after)
    {
        var plan=LakeTrial.Plan;
        var who=Enumerable.Range(first,people*2).Where(k=>!new BossSpar(k,false,skill).Stops).Take(people).ToArray();
        var all=new Dictionary<string,(int Frames,int Hits)>[people];
        var answers=new List<(int Output,float Harm)>[people];
        Parallel.For(0,people,k=>{
            var mine=all[k]=new();var notes=answers[k]=new();
            var player=new BossSpar(who[k],false,skill){Potions=1};
            var v=BossSchool.Pupils["ylvara"].Door(k%2==1);
            var fight=(LakeTrial)v.Boss;
            fight.Mind.Brain=new Bent(plan.First(LakeTrial.HeadAfter)+after);
            (fight.Mind.Asleep,fight.Mind.Sink)=(true,(m,h)=>notes.Add((m.Output,h)));
            for(int i=0;i<60*240 && fight.Alive;i++){
                float before=v.Hero.Hearts;int deaths=v.Progress.Deaths;
                string now=$"part {fight.Part} {fight.Now}";
                player.Step(v,fight);
                bool dead=v.Progress.Deaths>deaths;
                var old=mine.GetValueOrDefault(now);
                mine[now]=(old.Frames+1,old.Hits+(dead || v.Hero.Hearts<before-.01f?1:0));
                if(dead)break;
            }
        });
        Console.WriteLine((skill==0?"ordinary":"skilled")+", After "+after);
        double time=all.Sum(a=>a.Values.Sum(x=>(double)x.Frames)),hits=all.Sum(a=>a.Values.Sum(x=>(double)x.Hits));
        foreach(var group in all.SelectMany(a=>a).GroupBy(a=>a.Key).OrderBy(g=>g.Key))
            Console.WriteLine($"  {group.Key,-16} {group.Sum(x=>x.Value.Frames)/60.0/people,5:F1} s  {group.Sum(x=>x.Value.Hits)/(double)people,6:F3} hits a fight");
        Console.WriteLine($"  all              {time/60/people,5:F1} s  {hits/people,6:F3} hits a fight");
        for(int head=0,output=0;head<plan.Heads.Length;head++)for(int i=0;i<plan.Heads[head].Answers;i++,output++){
            var some=answers.SelectMany(a=>a).Where(a=>a.Output==output).ToArray();
            if(some.Length>0)Console.WriteLine($"  {plan.Heads[head].Name,-6} {i} {some.Length,6} times  {some.Average(a=>a.Harm):F3} harm");
        }
    }
    internal static Brain Load(string file)
    {
        var plan=LakeTrial.Plan;
        var recipe=NetSchool.Plans(plan).First(p=>file.Contains("/"+p.File+"/"));
        var design=Design.Make(recipe.Kind,plan.Inputs,plan.Outputs,recipe.Shape);
        var weights=new float[design.Weights];
        Buffer.BlockCopy(Convert.FromBase64String((string)JsonNode.Parse(File.ReadAllText(file))["Weights"]),0,weights,0,weights.Length*4);
        return new NetBrain(design,weights);
    }
    internal static void Run(string request)
    {
        var words=request.Split(' ',StringSplitOptions.RemoveEmptyEntries);
        int people=int.TryParse(Environment.GetEnvironmentVariable("QUEST_JUDGES"),out int n)?n:500;
        // The climb looks at 910 million and up. 990 million is only for the last check.
        int first=Environment.GetEnvironmentVariable("QUEST_FINAL")!=null?990_000_000:910_000_000;
        var plan=LakeTrial.Plan;
        if(words[0]=="where"){foreach(int after in new[]{0,1,2})Where(first,people,1,after);return;}
        bool stops=Environment.GetEnvironmentVariable("QUEST_STOPS")!=null;
        void Show(string name,Brain brain,bool random=false,bool lessons=true)
        {
            foreach(int skill in new[]{0,1})Console.WriteLine($"{name,-22} {(skill==0?"ordinary":"skilled ")} {Measure(brain,first,people,skill,random,lessons)}");
            if(stops)foreach(int skill in new[]{0,1})Console.WriteLine($"{name,-22} {(skill==0?"ordinary":"skilled ")} who stop {Measure(brain,first,people/4,skill,random,lessons,false)}");
        }
        var blank=new Dense(new Mind(plan.Inputs,8,plan.Outputs));
        Show("random",blank,true,false);
        Show("no net, lessons",blank);
        if(words[0]=="pull"){
            for(int head=0;head<plan.Heads.Length;head++)if(words.Length<2 || words[1]==plan.Heads[head].Name)for(int i=0;i<plan.Heads[head].Answers;i++)Show($"{plan.Heads[head].Name} {i}",new Bent(plan.First(head)+i),false,false);
            return;
        }
        foreach(string folder in words[1..]){
            var last=Directory.GetFiles(folder,"round*.json").OrderBy(f=>f.Length).ThenBy(f=>f,StringComparer.Ordinal).Last();
            Show(Path.GetFileName(folder)+", no lessons",Load(last),false,false);
            Show(Path.GetFileName(folder)+", lessons",Load(last));
        }
    }
}
