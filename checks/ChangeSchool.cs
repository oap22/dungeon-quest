using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

/// <summary>Does a boss learn somebody new? Each opponent fights it QUEST_BEFORE times (five without it), and then somebody else fights it five times with the same memory.
/// QUEST_CHANGE is the number of opponents, QUEST_MODEL a model of the practice room (without it the net of the story),
/// QUEST_REAL=1 gives one potion and lets each fight run until somebody falls, QUEST_FADE is the fade in percent, QUEST_FIRST the first opponent and QUEST_OUT a file for the hits and seconds of every fight.</summary>
static class ChangeSchool
{
    static readonly int Change=int.TryParse(Environment.GetEnvironmentVariable("QUEST_BEFORE"),out int before)?Math.Max(2,before):5,Fights=Change+5;
    internal static void Run(int people)
    {
        var pupil=BossSchool.Pick();
        string model=Environment.GetEnvironmentVariable("QUEST_MODEL") ?? "";
        var brain=model==""?pupil.Plan.Standard:(pupil.Plan.Load(model) ?? throw new ArgumentException("No model "+model)).Levels[^1].Brain;
        int first=int.TryParse(Environment.GetEnvironmentVariable("QUEST_FIRST"),out int f)?f:960_000_000;
        bool real=Environment.GetEnvironmentVariable("QUEST_REAL")=="1";
        // The same opponents meet both, so what they do alone does not count in the difference.
        BossSchool.Bout[][] Meet(bool asleep)
        {
            var all=new BossSchool.Bout[people][];
            Parallel.For(0,people,k=>all[k]=BossSchool.Meet(pupil,brain,first+k,Fights,m=>m.Asleep=asleep,real:real,change:Change));
            return all;
        }
        var none=Meet(true);
        var own=Meet(false);
        Console.WriteLine($"{pupil.Plan.Name}, {(model==""?"the net of the story":model)}, {people} opponents from {first}: hits a minute without and with lessons");
        void Row(string name,int from,int to)
        {
            (double Hits,double Time)[] Sum(BossSchool.Bout[][] all)=>all.Select(b=>(b[from..to].Sum(x=>(double)x.Hits),b[from..to].Sum(x=>(double)x.Seconds)/60)).ToArray();
            var (a,b)=(Sum(none),Sum(own));
            double ta=a.Sum(x=>x.Time),tb=b.Sum(x=>x.Time),ra=a.Sum(x=>x.Hits)/ta,rb=b.Sum(x=>x.Hits)/tb;
            // The standard error of the ratio, from what each opponent adds to both rates.
            double error=Math.Sqrt(a.Zip(b,(x,y)=>Math.Pow((y.Hits-rb*y.Time)/(tb*rb)-(x.Hits-ra*x.Time)/(ta*ra),2)).Sum())*rb/ra;
            // Adding 0.0 turns -0 into 0.
            Console.WriteLine($"  {name}: {ra:F2} and {rb:F2}, {Math.Round(rb/ra*100-100,1)+0.0:+0.0;-0.0;0.0} % +- {error:P1}; the boss wins {none.Average(o=>o[from..to].Average(x=>x.Won?1.0:0)):P1} and {own.Average(o=>o[from..to].Average(x=>x.Won?1.0:0)):P1}");
        }
        Row($"the same opponent, fights 2 to {Change}",1,Change);
        Row($"somebody new, fights {Change+1} to {Fights}",Change,Fights);
        if(Environment.GetEnvironmentVariable("QUEST_OUT") is {Length:>0} file)
            File.WriteAllLines(file,new[]{("none",none),("own",own)}.SelectMany(arm=>arm.Item2.SelectMany((b,k)=>b.Select((x,n)=>FormattableString.Invariant($"{arm.Item1},{k},{n},{x.Hits},{x.Seconds:F2},{(x.Won?1:0)}")))));
    }
}
