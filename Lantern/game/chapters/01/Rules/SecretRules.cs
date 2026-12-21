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
        ["burrow"]="green",["thorncourt"]="deepwood",["crucible"]="mines",["blackwake"]="graveyard",
        ["khepra"]="glassdunes",["crystalabyss"]="glacier",["armory"]="hollow"};
    static readonly Dictionary<string,string> SecretItems=new(){
        ["burrow"]="Rat King's Rapier",["thorncourt"]="Thornlash",["crucible"]="Furnace Maul",
        ["blackwake"]="Corsair's Fang",["khepra"]="Sting of Khepra",["crystalabyss"]="Starfall",["armory"]="Dawnbringer"};
    static readonly Dictionary<string,string> SecretBosses=new(){
        ["burrow"]="Rat King",["thorncourt"]="Rosethorn",["crucible"]="Iron Colossus",["blackwake"]="Silas Blackwake",
        ["khepra"]="Khepra",["crystalabyss"]="Astraea",["armory"]="Sir Veyron"};
    static partial void RegisterSecrets()
    {
        RegisterSecret("burrow","The Forgotten Burrow",new(0,0,"Waterfall Hollow"),new(0,-1,"Streambed","Map","Rat"),new(0,-2,"Fence Bridge","Bottle","Beetle"),new(-1,-2,"Stolen Goods","Nella's rolling pin","Rat"),new(1,-2,"Mushroom Grotto","Glowcap","Mushroom"),new(1,-3,"Furniture Maze","Broken bridge","Badger"),new(0,-3,"Rat King's Throne","Rat King's Rapier","Rat King",Requires:"Bottle",Gear:"rapier"));
        RegisterSecret("thorncourt","Court of Thorns",new(0,0,"Memorial Steps"),new(0,-1,"Garden Map","Map","Thorn"),new(0,-2,"Luminous Blooms","Lantern flower","Bloom"),new(-1,-2,"Marble Walk","Root lever","Vine"),new(1,-2,"Black Pool","White rose","Butterfly"),new(0,-3,"Briar Court","Thornlash","Rosethorn",Requires:"Lantern flower",Gear:"thornlash"));
        RegisterSecret("crucible","The Crucible",new(0,0,"Workshop Lift"),new(0,-1,"Work Order","Map","Spider"),new(-1,-1,"Conveyor Hall","Reverse belt","Spider"),new(1,-1,"Molten Channel","Cool iron","Slime"),new(0,-2,"Assembly Floor","Forged workpiece","Hammer"),new(0,-3,"Furnace Heart","Furnace Maul","Iron Colossus",Requires:"Forged workpiece",Gear:"maul"));
        RegisterSecret("blackwake","The Blackwake",new(0,0,"Ghost Gangplank"),new(0,-1,"Cargo Manifest","Map","Skeleton"),new(-1,-1,"Cannon Deck","Cannon","Ghost"),new(1,-1,"Flooded Hold","Pulley","Crab"),new(0,-2,"Captain's Quarters","Key","Drowned Sailor"),new(0,-3,"Broken Mast","Corsair's Fang","Silas Blackwake",Requires:"Key",Gear:"fang"));
        RegisterSecret("khepra","Scorpion God's Den",new(0,0,"Sun Door"),new(0,-1,"Star Map","Map","Scarab"),new(-1,-1,"Poison Walk","Drain","Snake"),new(1,-1,"Constellation Hall","Align disks","Centipede"),new(0,-2,"Dormant Nest","Sun weight","Scorpion"),new(0,-3,"King's Sepulchre","Sting of Khepra","Khepra",Requires:"Sun weight",Gear:"sting"));
        RegisterSecret("crystalabyss","The Crystal Abyss",new(0,0,"Glacial Mirror"),new(0,-1,"Survey Lens","Map","Shard"),new(-1,-1,"Reflecting Lake","Turn mirror","Spider"),new(1,-1,"Paired Reflections","Melt seal","Wisp"),new(0,-2,"Threaded Grotto","Cut strand","Elemental"),new(0,-3,"Weaver's Vault","Starfall","Astraea",Requires:"Cut strand",Gear:"starfall"));
        RegisterSecret("armory","The Forgotten Armory",new(0,0,"Memorial Hall"),new(0,-1,"Trial Register","Map","Knight"),new(-1,-1,"Precision","Precision seal","Knight"),new(1,-1,"Defense","Defense seal","Knight"),new(-1,-2,"Mobility","Mobility seal","Knight"),new(1,-2,"Endurance","Endurance seal","Knight"),new(0,-2,"Adaptation","Adaptation seal","Knight"),new(0,-3,"Mastery","Dawnbringer","Sir Veyron",Requires:"Precision seal|Defense seal|Mobility seal|Endurance seal|Adaptation seal",Gear:"dawnbringer"));
    }
    static void RegisterSecret(string door,string name,params Hall[] halls)
    {
        if(door=="burrow"?!country.ContainsKey("undertow"):!country.ContainsKey(SecretHomes[door]))return;
        country.TryAdd(door,new(door=="armory"?4:door=="burrow"?2:door=="thorncourt"||door=="crucible"?2:3,name));
        RegisterSite(door=="armory"?4:door=="burrow"?3:door=="thorncourt"||door=="crucible"?2:3,name,door,v=>new SecretTrial(v,door),halls);
    }
    partial void SecretTarget(ref string target)
    {
        if(Map==Place.Green && Vector2.Distance(Feet,new(704,310))<42){
            target=Progress.AdventurerCloak?"Old well":"Well";
            return;
        }
        string door=SecretHomes.FirstOrDefault(x=>Map==Place.Green && x.Key=="burrow" || Map==Place.Country && (Progress.Area==x.Value || Progress.Area==x.Key)).Key;
        if(door==null || !sites.ContainsKey(door))return;
        bool ready=door switch {
            "burrow"=>HasAnywhere("Tidehook"),"thorncourt"=>Progress.Taken.Contains("grove:Ember Lantern"),
            "crucible"=>Progress.Taken.Contains("mines:Stonebreaker"),"blackwake"=>HasAnywhere("Tidehook"),
            "khepra"=>HasAnywhere("Sunmirror")||HasAnywhere("sunmirror"),"crystalabyss"=>HasAnywhere("Frostwalker Greaves")||HasAnywhere("greaves"),
            "armory"=>Progress.Victories.Contains("Caelan") || Progress.Victories.Length==7, _=>false};
        if(ready && Progress.Area!=door && Vector2.Distance(Feet,door=="burrow"?new(530,535):District.Center)<58)target=door=="burrow"?"Waterfall cave":"Hidden entrance";
        if(Map==Place.Country && Progress.Area==door && Feet.Y<52)target="Return to " + SecretHomes[door];
    }
    partial void SecretUse(ref bool handled)
    {
        if(Map==Place.Green && Vector2.Distance(Feet,new(704,310))<42){
            handled=true;
            if(Progress.AdventurerCloak){Say("Traveller","Seven lights shine below.");Advance();return;}
            int clears=SecretClears();
            if(clears==7){Progress.AdventurerCloak=true;Progress.SevenWellClaimed=true;Award("adventurer");Say("Traveller","Seven lights answer from the well. A dark blue cloak waits below, embroidered with their marks.");}
            else if(AldrenFallen && clears==0)Say("Traveller","Clear water again. I can hear them singing at the tavern.");
            else Say("Traveller",$"The old well is quiet. {clears} of seven lights have answered.");
            Advance();
            return;
        }
        string door=SecretHomes.FirstOrDefault(x=>Map==Place.Green && x.Key=="burrow" || Map==Place.Country && (Progress.Area==x.Value || Progress.Area==x.Key)).Key;
        if(door==null || !sites.ContainsKey(door))return;
        string destination=door;
        if(Map==Place.Country && Progress.Area==door && Feet.Y<52){
            var home=SecretHomes[door];
            if(home=="green")Transfer(Place.Green,new(530,535),"n");else ToDistrict(home,District.Center,"s");
            handled=true;return;
        }
        if(Progress.Area==door)return;
        bool ready=door switch {"burrow"=>HasAnywhere("Tidehook"),"thorncourt"=>Progress.Taken.Contains("grove:Ember Lantern"),"crucible"=>Progress.Taken.Contains("mines:Stonebreaker"),"blackwake"=>HasAnywhere("Tidehook"),"khepra"=>HasAnywhere("Sunmirror")||HasAnywhere("sunmirror"),"crystalabyss"=>HasAnywhere("Frostwalker Greaves")||HasAnywhere("greaves"),"armory"=>Progress.Victories.Contains("Caelan") || Progress.Victories.Length==7,_=>false};
        if(!ready)return;
        bool atEntrance=door=="burrow"?Map==Place.Green && Vector2.Distance(Feet,new(530,535))<58:Map==Place.Country && Progress.Area==SecretHomes[door] && Vector2.Distance(Feet,District.Center)<58;
        if(atEntrance){ToDistrict(destination,new(410,36),"n");handled=true;}
    }
    bool HasAnywhere(string item)=>item=="Tidehook" && Tidehook || Progress.Taken.Any(x=>x.EndsWith(":"+item,StringComparison.Ordinal)) || Gear.Slots.Any(x=>x==item);
    partial void ValidateSecrets()
    {
        foreach(var key in Progress.Clears.Where(x=>sites.ContainsKey(x) && SecretDoors.Contains(sites[x].Door)))
            if(!Progress.Visited.Contains(key))throw new InvalidDataException("Unvisited secret clear");
        foreach(var pair in SecretBosses)if(Progress.Victories.Contains(pair.Value) && !Progress.Clears.Any(x=>x.StartsWith(pair.Key+"/",StringComparison.Ordinal)))throw new InvalidDataException("Missing secret guardian clear");
        if(Progress.AdventurerCloak!=Progress.SevenWellClaimed || Progress.AdventurerCloak && SecretClears()!=7)
            throw new InvalidDataException("Invalid adventurer cloak reward");
    }
    int SecretClears()=>SecretDoors.Count(door=>sites.ContainsKey(door) && Progress.Clears.Contains(door+"/"+(sites[door].Rooms.Length-1)));
    internal void CheckSecretActionRoute()
    {
        if(SecretDoors.Any(door=>!sites.ContainsKey(door) && country.ContainsKey(SecretHomes[door])))throw new InvalidDataException("Missing registered secret");
        foreach(var door in SecretDoors.Where(sites.ContainsKey)){
            var site=sites[door];
            if(site.Rooms.Length<6 || site.Rooms[1].Object!="Map" || site.Rooms[^1].Gear=="")throw new InvalidDataException("Incomplete secret reward route");
            var mapTest=new Visit();string mapRoom=door+"/1";mapTest.Map=Place.Country;mapTest.Progress.Area=mapRoom;
            mapTest.Progress.Visited.Add(mapRoom);mapTest.Progress.Clears.Add(mapRoom);mapTest.EnterHall();mapTest.Collect();
            if(!mapTest.Progress.Taken.Contains(door+":Map"))throw new InvalidDataException("Secret map pickup failed: "+door);
            string final=door+"/"+(site.Rooms.Length-1);
            var test=new Visit();
            test.Progress.Area=final;test.Progress.Visited.Add(final);test.Map=Place.Country;test.Feet=new(240,110);test.Facing="n";
            test.EnterHall();
            var foe=test.Hero.Fight.Foes[0];
            for(int frame=0;frame<120 && foe.Life==3;frame++){
                if(frame%12==0)test.Hero.Swing(test.Gear);
                test.Hero.Step(Vector2.Zero,false,1/60f,test.Gear);
                test.Challenge.Tick(test.Hero,test.Gear,1/60f);
            }
            if(foe.Attack<=0)throw new InvalidDataException("Secret boss action cycle did not advance");
            var rewardTest=new Visit();rewardTest.Map=Place.Country;rewardTest.Progress.Area=final;
            rewardTest.Progress.Visited.Add(final);rewardTest.Progress.Clears.Add(final);rewardTest.EnterHall();
            for(int slot=0;slot<Inventory.BagSize;slot++)rewardTest.Gear.Slots[slot]="bread";
            rewardTest.Collect();
            if(!rewardTest.Progress.Taken.Contains(door+":"+site.Rooms[^1].Object) || !rewardTest.Progress.Chest.Contains(site.Rooms[^1].Gear))
                throw new InvalidDataException("Secret reward full-pack fallback failed: "+door);
        }
        if(SecretDoors.All(sites.ContainsKey)){
            foreach(var door in SecretDoors){
                var visit=new Visit();var home=SecretHomes[door];
                if(door=="burrow"){visit.Map=Place.Green;visit.Feet=new(530,535);visit.Gear.Slots[0]="Tidehook";}
                else{visit.Map=Place.Country;visit.Progress.Area=home;visit.Feet=District.Center;
                    if(door=="thorncourt")visit.Progress.Taken.Add("grove:Ember Lantern");
                    if(door=="crucible")visit.Progress.Taken.Add("mines:Stonebreaker");
                    if(door=="blackwake")visit.Gear.Slots[0]="Tidehook";
                    if(door=="khepra")visit.Gear.Slots[0]="sunmirror";
                    if(door=="crystalabyss")visit.Gear.Slots[0]="greaves";
                    if(door=="armory")visit.Progress.Victories=new[]{"Aldren","Sylvaran","Varkun","Nerath","Azhar","Ylvara","Caelan"};
                }
                string target="";visit.SecretTarget(ref target);
                bool entryHandled=false;visit.SecretUse(ref entryHandled);
                if(target=="" || !entryHandled || !visit.Transitioning)throw new InvalidDataException("Secret entrance action failed: "+door);
                visit=new Visit{Map=Place.Country};visit.Progress.Area=door;visit.Feet=new(410,36);
                target="";visit.SecretTarget(ref target);entryHandled=false;visit.SecretUse(ref entryHandled);
                if(target=="" || !entryHandled || !visit.Transitioning)throw new InvalidDataException("Secret return action failed: "+door);
            }
            var test=new Visit();test.Map=Place.Green;test.Feet=new(704,310);
            foreach(var door in SecretDoors.Take(6))test.Progress.Clears.Add(door+"/"+(sites[door].Rooms.Length-1));
            bool handled=false;test.SecretUse(ref handled);
            if(!handled || test.Progress.AdventurerCloak)throw new InvalidDataException("Cloak granted before seven clears");
            string finalDoor=SecretDoors[^1];test.Progress.Clears.Add(finalDoor+"/"+(sites[finalDoor].Rooms.Length-1));
            test.SecretUse(ref handled);
            if(!test.Progress.AdventurerCloak || !test.Progress.SevenWellClaimed)throw new InvalidDataException("Seven-clear well reward missing");
            test.SecretUse(ref handled);
            if(!test.Progress.AdventurerCloak || !test.Progress.SevenWellClaimed)throw new InvalidDataException("Repeated well interaction duplicated reward");
        }
    }
    partial void SecretLoss(ref bool handled)
    {
        if(Progress.Area!="armory/7")return;
        Hero.ChangeHealth(StreetRun.MaxHearts);
        Progress.Health=Hero.Hearts;
        ToDistrict("armory/0",new(240,205),"n");
        handled=true;
        Say("Sir Veyron","Catch your breath. We can try again.");Advance();
    }
}
