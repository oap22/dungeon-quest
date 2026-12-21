using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;

public sealed partial class Visit
{
    partial void SecretLoss(ref bool handled);
    static readonly string[] SecretDoors={"burrow","thorncourt","crucible","blackwake","khepra","crystalabyss","armory"};
    static readonly Dictionary<string,string> SecretHomes=new(){
        ["burrow"]="green",["thorncourt"]="deepwood",["crucible"]="mines",["blackwake"]="shoals",
        ["khepra"]="glassdunes",["crystalabyss"]="glacier",["armory"]="hollow"};
    static readonly Dictionary<string,string> SecretItems=new(){
        ["burrow"]="Rat King's Rapier",["thorncourt"]="Thornlash",["crucible"]="Furnace Maul",
        ["blackwake"]="Corsair's Fang",["khepra"]="Sting of Khepra",["crystalabyss"]="Starfall",["armory"]="Dawnbringer"};
    static readonly Dictionary<string,string> SecretBosses=new(){
        ["burrow"]="Rat King",["thorncourt"]="Rosethorn",["crucible"]="Iron Colossus",["blackwake"]="Silas Blackwake",
        ["khepra"]="Khepra",["crystalabyss"]="Astraea",["armory"]="Sir Veyron"};
    static partial void RegisterSecrets()
    {
        RegisterSecret("burrow","The Forgotten Burrow",new(0,0,"Waterfall Hollow"),new(0,-1,"Streambed","Map","Rat"),new(0,-2,"Fence Bridge","Bottle","Beetle"),new(-1,-2,"Stolen Goods","Nella's rolling pin","Rat"),new(1,-2,"Mushroom Grotto","Glowcap","Mushroom"),new(1,-3,"Furniture Maze","Broken bridge","Badger"),new(0,-3,"Rat King's Throne","Rat King's Rapier","Rat King",Gear:"rapier"));
        RegisterSecret("thorncourt","Court of Thorns",new(0,0,"Memorial Steps"),new(0,-1,"Garden Map","Map","Thorn"),new(0,-2,"Luminous Blooms","Lantern flower","Bloom"),new(-1,-2,"Marble Walk","Root lever","Vine"),new(1,-2,"Black Pool","White rose","Butterfly"),new(0,-3,"Briar Court","Thornlash","Rosethorn",Gear:"thornlash"));
        RegisterSecret("crucible","The Crucible",new(0,0,"Workshop Lift"),new(0,-1,"Work Order","Map","Spider"),new(-1,-1,"Conveyor Hall","Reverse belt","Spider"),new(1,-1,"Molten Channel","Cool iron","Slime"),new(0,-2,"Assembly Floor","Forged workpiece","Hammer"),new(0,-3,"Furnace Heart","Furnace Maul","Iron Colossus",Gear:"maul"));
        RegisterSecret("blackwake","The Blackwake",new(0,0,"Ghost Gangplank"),new(0,-1,"Cargo Manifest","Map","Skeleton"),new(-1,-1,"Cannon Deck","Cannon","Ghost"),new(1,-1,"Flooded Hold","Pulley","Crab"),new(0,-2,"Captain's Quarters","Key","Drowned Sailor"),new(0,-3,"Broken Mast","Corsair's Fang","Silas Blackwake",Gear:"fang"));
        RegisterSecret("khepra","Scorpion God's Den",new(0,0,"Sun Door"),new(0,-1,"Star Map","Map","Scarab"),new(-1,-1,"Poison Walk","Drain","Snake"),new(1,-1,"Constellation Hall","Align disks","Centipede"),new(0,-2,"Dormant Nest","Sun weight","Scorpion"),new(0,-3,"King's Sepulchre","Sting of Khepra","Khepra",Gear:"sting"));
        RegisterSecret("crystalabyss","The Crystal Abyss",new(0,0,"Glacial Mirror"),new(0,-1,"Survey Lens","Map","Shard"),new(-1,-1,"Reflecting Lake","Turn mirror","Spider"),new(1,-1,"Paired Reflections","Melt seal","Wisp"),new(0,-2,"Threaded Grotto","Cut strand","Elemental"),new(0,-3,"Weaver's Vault","Starfall","Astraea",Gear:"starfall"));
        RegisterSecret("armory","The Forgotten Armory",new(0,0,"Memorial Hall"),new(0,-1,"Trial Register","Map"),new(-1,-1,"Precision","Precision seal","Knight"),new(1,-1,"Defense","Defense seal","Knight"),new(-1,-2,"Mobility","Mobility seal","Knight"),new(1,-2,"Endurance","Endurance seal","Knight"),new(0,-2,"Adaptation","Adaptation seal","Knight"),new(0,-3,"Mastery","Dawnbringer","Sir Veyron",Gear:"dawnbringer"));
    }
    static void RegisterSecret(string door,string name,params Hall[] halls)
    {
        if(!country.ContainsKey(SecretHomes[door]))return;
        country.TryAdd(door,new(door=="armory"?4:door=="burrow"?1:door=="thorncourt"||door=="crucible"?2:3,name));
        RegisterSite(door=="armory"?4:door=="burrow"?1:door=="thorncourt"||door=="crucible"?2:3,name,door,v=>new SecretTrial(v,door),halls);
    }
    partial void SecretTarget(ref string target)
    {
        string door=SecretHomes.FirstOrDefault(x=>Map==Place.Green && x.Key=="burrow" || Map==Place.Country && Progress.Area==x.Value).Key;
        if(door==null || !sites.ContainsKey(door))return;
        bool ready=door switch {
            "burrow"=>HasAnywhere("Tidehook"),"thorncourt"=>Progress.Taken.Contains("grove:Ember Lantern"),
            "crucible"=>Progress.Taken.Contains("mines:Stonebreaker"),"blackwake"=>HasAnywhere("Tidehook"),
            "khepra"=>HasAnywhere("Sunmirror Shield"),"crystalabyss"=>HasAnywhere("Frostwalker Greaves"),
            "armory"=>Progress.Victories.Contains("Caelan") || Progress.Victories.Length==7, _=>false};
        if(ready && Vector2.Distance(Feet,door=="burrow"?new(530,570):District.Center)<58)target=door=="burrow"?"Waterfall cave":"Hidden entrance";
        if(Map==Place.Country && Progress.Area==door && Feet.Y<52)target="Return to " + SecretHomes[door];
    }
    partial void SecretUse(ref bool handled)
    {
        string door=SecretHomes.FirstOrDefault(x=>Map==Place.Green && x.Key=="burrow" || Map==Place.Country && Progress.Area==x.Value).Key;
        if(door==null || !sites.ContainsKey(door))return;
        string destination=door;
        if(Map==Place.Country && Progress.Area==door){ToDistrict(SecretHomes[door],new(410,470),"s");handled=true;return;}
        bool ready=door switch {"burrow"=>HasAnywhere("Tidehook"),"thorncourt"=>Progress.Taken.Contains("grove:Ember Lantern"),"crucible"=>Progress.Taken.Contains("mines:Stonebreaker"),"blackwake"=>HasAnywhere("Tidehook"),"khepra"=>HasAnywhere("Sunmirror Shield"),"crystalabyss"=>HasAnywhere("Frostwalker Greaves"),"armory"=>Progress.Victories.Contains("Caelan") || Progress.Victories.Length==7,_=>false};
        if(!ready)return;
        bool atEntrance=door=="burrow"?Map==Place.Green && Vector2.Distance(Feet,new(530,570))<58:Map==Place.Country && Progress.Area==SecretHomes[door] && Vector2.Distance(Feet,District.Center)<58;
        if(atEntrance){ToDistrict(destination,new(240,210),"n");handled=true;}
    }
    bool HasAnywhere(string item)=>Progress.Taken.Any(x=>x.EndsWith(":"+item,StringComparison.Ordinal)) || Gear.Item(20)==item;
    partial void ValidateSecrets()
    {
        foreach(var key in Progress.Clears.Where(x=>sites.ContainsKey(x) && SecretDoors.Contains(sites[x].Door)))
            if(!Progress.Visited.Contains(key))throw new InvalidDataException("Unvisited secret clear");
        foreach(var pair in SecretBosses)if(Progress.Victories.Contains(pair.Value) && !Progress.Clears.Any(x=>x.StartsWith(pair.Key+"/",StringComparison.Ordinal)))throw new InvalidDataException("Missing secret guardian clear");
    }
    partial void SecretLoss(ref bool handled)
    {
        if(Progress.Area!="armory/7")return;
        Hero.ChangeHealth(StreetRun.MaxHearts);
        Progress.Health=Hero.Hearts;
        Hero.Fight.Foes=Array.Empty<Foe>();
        handled=true;
        Say("Sir Veyron","Rest now. You've earned it. Again.");
    }
}
