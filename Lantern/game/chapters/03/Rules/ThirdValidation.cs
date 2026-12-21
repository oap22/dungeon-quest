using System;
using System.IO;
using System.Linq;

public sealed partial class Visit
{
    internal static bool AreaExists(string id)=>country.ContainsKey(id);
    internal static string SiteGuardian(string door)=>sites.TryGetValue(door,out var site)?site.Rooms.Single(h=>h.Guardian!="").Guardian:"";
    partial void ValidateThird()
    {
        if(Progress.SafeRoads==null || Progress.SafeRoads.Any(key=>key==null || !Progress.Visited.Contains(key) || !Patrol.Routes.ContainsKey(key)))
            throw new InvalidDataException("Unknown road encounter");
        if(Progress.HighTide && (!Progress.Visited.Contains("undertow/6") || !Tidehook))
            throw new InvalidDataException("Tide changed outside the nave");
        if(Progress.Devices==null || Progress.Devices.Any(id=>id==null || !Progress.Visited.Contains(id) ||
           !chambers.TryGetValue(id,out var room) || !ThirdTrial.IsDevice(room.Hall.Name)))
            throw new InvalidDataException("Invalid mechanism history");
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
        public System.Collections.Generic.HashSet<string> Devices {get;set;}=new();
        public System.Collections.Generic.HashSet<string> SafeRoads {get;set;}=new();
        public bool HighTide {get;set;}
        // Chapter III milestones remain in the existing ordered victory ledger.
        internal bool Remembered(string guardian)=>Victories.Contains(guardian);
    }
}
