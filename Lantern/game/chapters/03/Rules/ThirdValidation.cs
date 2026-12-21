using System;
using System.IO;
using System.Linq;

public sealed partial class Visit
{
    internal static bool AreaExists(string id)=>country.ContainsKey(id);
    internal static string SiteGuardian(string door)=>sites.TryGetValue(door,out var site)?site.Rooms.Last().Guardian:"";
    partial void ValidateThird()
    {
        var ids=new[]{"undertow","tomb","glacier"};
        foreach(var id in ids)if(!sites.ContainsKey(id))throw new InvalidDataException("Missing Chapter III site");
        if(Progress.Victories.Where(v=>v is "Nerath" or "Azhar" or "Ylvara").Distinct().Count()!=Progress.Victories.Count(v=>v is "Nerath" or "Azhar" or "Ylvara"))
            throw new InvalidDataException("Duplicate guardian victory");
    }
}

public sealed partial class Visit
{
    internal sealed partial class Journey
    {
        // Chapter III milestones remain in the existing ordered victory ledger.
        internal bool Remembered(string guardian)=>Victories.Contains(guardian);
    }
}
