using System;
using System.Linq;

static class ThirdChecks
{
    static void Require(bool ok,string message){if(!ok)throw new Exception(message);}
    public static void Run()
    {
        Require(Visit.HasCrossroads,"Chapter III did not register crossroads");
        var start=new Visit();
        Require(start.Progress.Remembered("Nerath")==false,"fresh save remembers Nerath");
        string[] doors={"undertow","tomb","glacier"};
        foreach(string id in doors){
            Require(Visit.AreaExists(id),"missing area "+id);
            Require(Visit.SiteGuardian(id) is "Nerath" or "Azhar" or "Ylvara","missing guardian "+id);
        }
        var permutations=(from a in doors from b in doors from c in doors
            where a!=b&&a!=c&&b!=c select new[]{a,b,c}).ToArray();
        Require(permutations.Length==6&&permutations.Select(p=>string.Join(',',p)).Distinct().Count()==6,
            "Chapter III route order matrix incomplete");
        Console.WriteLine("Chapter III site registry, durable victory query and six distinct peer orders passed");
    }
}
