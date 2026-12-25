using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;

public sealed partial class Visit
{
    internal sealed record Hall(int X,int Y,string Name,string Object="",string Enemy="",string Requires="",string Gear="",string Guardian="",
        string Walls="",bool Secret=false);
    internal sealed record Site(string Name,string Door,Hall[] Rooms,Func<Visit,Trial> Create);
    static readonly Dictionary<string,Site> sites=new();
    static readonly Dictionary<string,(Site Site,Hall Hall)> chambers=new();
    internal Hall Chamber
    {
        get {
            if(Map!=Place.Country)return null;
            // Asked many times in every frame, nearly always about the same place.
            if(!ReferenceEquals(lastArea,Progress.Area) || lastHall is null){
                lastHall=chambers.TryGetValue(Progress.Area,out var pair)?pair.Hall:null;
                lastArea=Progress.Area;
            }
            return lastHall;
        }
    }
    string lastArea;
    Hall lastHall;
    internal Site Temple
    {
        get {
            if(!ReferenceEquals(templeArea,Progress.Area) || temple is null){temple=chambers[Progress.Area].Site;templeArea=Progress.Area;}
            return temple;
        }
    }
    string templeArea;
    Site temple;
    static string Key(Site site,Hall hall)=>site.Door+"/"+Array.IndexOf(site.Rooms,hall);
    static void RegisterSite(int chapter,string name,string door,Func<Visit,Trial> create,params Hall[] rooms)
    {
        var site=new Site(name,door,rooms,create);
        sites.Add(door,site);
        foreach(var h in rooms){
            // A letter in Walls (N, S, W, E) means solid wall, even with a room behind it.
            string Neighbor(int x,int y)=>rooms.SingleOrDefault(n=>n.X==h.X+x && n.Y==h.Y+y) is Hall next &&
                !h.Walls.Contains(x<0?'W':x>0?'E':y<0?'N':'S') && !next.Walls.Contains(x<0?'E':x>0?'W':y<0?'S':'N')?Key(site,next):"";
            string key=Key(site,h);
            chambers.Add(key,(site,h));
            country.Add(key,new(chapter,h.Name,Neighbor(-1,0),Neighbor(1,0),Neighbor(0,-1),
                h==rooms[0]?door:Neighbor(0,1)));
        }
        country[door]=country[door] with {North=Key(site,rooms[0])};
    }

    internal DungeonChart Chart()
    {
        var site=Temple;
        var nodes=site.Rooms.Select((h,i)=>new DungeonChart.Room(i,h.X,h.Y,Progress.Visited.Contains(Key(site,h)),h.Secret)).ToArray();
        var edges=from a in nodes from b in nodes where a.Id<b.Id && country[Key(site,site.Rooms[a.Id])] is var here && Key(site,site.Rooms[b.Id]) is var there &&
                      (here.North==there || here.South==there || here.West==there || here.East==there)
                  select new DungeonChart.Door(a.Id,b.Id);
        return new DungeonChart(nodes,edges.ToArray(),Array.IndexOf(site.Rooms,Chamber),Has("Map")).Visible();
    }

    // The chart case holds the hook. Keep the original Anchor Court key for saved trident ownership.
    internal bool Tidehook=>Progress.Taken.Contains("undertow:Map") || Progress.Taken.Contains("undertow:Tidehook");
    internal bool Has(string item)
    {
        // Asked for the same few things many times in every frame, so their names are not joined again each time.
        string door=Temple.Door;
        foreach(var (its,what,key) in asked)if(ReferenceEquals(its,door) && ReferenceEquals(what,item))return Progress.Taken.Contains(key);
        string full=door+":"+item;
        asked[askedNext++%asked.Length]=(door,item,full);
        return Progress.Taken.Contains(full);
    }
    readonly (string Door,string Item,string Key)[] asked=new (string,string,string)[6];
    uint askedNext;
    internal bool Available=>Chamber.Object!="" && (Calm || Brambles) && !Challenge.Sealed && !Has(Chamber.Object);
    /// <summary>Nobody in this hall wants to fight.</summary>
    internal bool Calm=>Hero.Fight.Cleared || Challenge.Yields;
    internal sealed partial class Journey
    {
        /// <summary>Hidden rooms whose wall the traveller has burned open.</summary>
        public HashSet<string> Opened {get;set;}=new();
        /// <summary>The four stones of the Heart Stair are awake. A solved puzzle stays solved.</summary>
        public bool HeartAwake {get;set;}
    }
    /// <summary>A hidden room behind a wall of this hall, and the place on the wall that gives it away.</summary>
    internal (string Id,Vector2 At,int Side)? HiddenDoor
    {
        get {
            if(Chamber is null)return null;
            var here=Current;
            string[] ways={here.North,here.South,here.West,here.East};
            for(int i=0;i<4;i++)if(Hidden(ways[i]))
                return (ways[i],i==0?new(240,Arena.Top+4):i==1?new(240,Arena.Bottom-4):i==2?new(Arena.Left+4,145):new(Arena.Right-4,145),i);
            return null;
        }
    }
    internal bool Hidden(string id)=>chambers.TryGetValue(id,out var room) && room.Hall.Secret && !Progress.Opened.Contains(id);
    /// <summary>The dry wall within reach of the lantern.</summary>
    internal (string Id,Vector2 At,int Side)? DryWall=>HiddenDoor is {} door && Has("Ember Lantern") && Hero.Fight?.Cleared!=false && Vector2.Distance(Feet,door.At)<(Marked(door.Id)?30:62)?door:null;
    /// <summary>A room with a weapon is a deep secret. Three old marks on the wall are its only sign.</summary>
    internal static bool Marked(string id)=>chambers.TryGetValue(id,out var room) && room.Hall.Secret && room.Hall.Gear!="";
    internal void OpenWall()
    {
        if(DryWall is not {} door)return;
        Progress.Opened.Add(door.Id);
        Rewards.Add(new("flame",1,0,"A hidden room",Marked(door.Id)?"The wall was only painted bark. Someone hid a room here.":"The dry roots burn away. There is a door behind them."));
    }
    internal bool Unlocked(Hall h)=>(!h.Secret || Progress.Opened.Contains(Key(Temple,h))) && (h.Requires=="" || h.Requires.Split('|').All(Has));
    internal static readonly Vector2 Plinth=new(240,131);
    internal static Vector2 FloorPoint(Vector2 p)=>Vector2.Clamp(p,new(Arena.Left,Arena.Top),new(Arena.Right,Arena.Bottom));
    internal Trial Challenge {get;private set;}
    /// <summary>Fire reaches farther than a hand.</summary>
    internal bool AtObject=>Chamber is not null && Vector2.Distance(Feet,Spot)<(Brambles?82:34);
    // The stone can be read again, and the spring still runs for a hurt traveller.
    bool Reusable=>Hero.Fight.Cleared && Has(Chamber.Object) &&
        (Leaves || Chamber.Object=="Inscription" || Chamber.Object=="Fountain" && Hero.Hearts<Hero.MaxHearts);
    /// <summary>A beaten guardian leaves a way straight back to the road.</summary>
    internal bool Leaves=>Chamber is {Guardian.Length:>0} && Has(Chamber.Object) && Current.Chapter<=3 && !Memory && Hero.Fight.Cleared;
    /// <summary>What lies past the door of the first room.</summary>
    internal string Beyond=>Chamber is null || Current.South!=Temple.Door?"":SecretHomes.TryGetValue(Temple.Door,out string home)?
        home=="green"?"Willowbrook":country[home].Name:country[Temple.Door].Name;
    /// <summary>The land where the door of this site stands, or "green" for the village.</summary>
    internal string Outside=>SecretHomes.TryGetValue(Temple.Door,out string home)?home:Temple.Door;
    internal static bool Indoors(string area)=>chambers.ContainsKey(area);
    internal static (Site Site,Hall Hall) Indoor(string area)=>chambers[area];
    void LeaveSite()
    {
        string door=Temple.Door;
        if(!SecretHomes.TryGetValue(door,out string home))ToDistrict(door,new(410,60),"s");
        else if(home=="green")Transfer(Place.Green,new(530,535),"n");
        else ToDistrict(home,Stair+new Vector2(0,34),"s");
    }
    internal string RoomPrompt=>Challenge?.Prompt is {Length:>0} prompt?prompt:AtHoard?"Open chest":
        !AtObject || !Available && !Reusable?"":Leaves?"Step into the light":Chamber.Gear=="trident"?"Abyssal Trident":
        Here?.Prompt is {Length:>0} act?act:Chamber.Object;

    void Collect()
    {
        var h=Chamber;
        if(Leaves){LeaveSite();return;}
        if(h.Object=="Heavy switch" && Gear.Item(20)!="hammer"){
            if(Rewards.Count==0)Rewards.Add(new("hammer",1,0,"Heavy switch","It needs Stonebreaker in your hands."));
            return;
        }
        if(h.Object=="Fountain")RestAtInn();
        bool first=Progress.Taken.Add(Temple.Door+":"+h.Object);
        // A weapon on a plinth announces itself below.
        if((first || h.Object=="Fountain") && (h.Gear=="" || Here.Kind!=FindKind.Item || h.Object is "Tidehook" or "Frostwalker Greaves"))
            Announce(Temple.Door,h.Object);
        if(h.Object=="Inscription"){
            Say("Inscription","Two fires open the great door in the Atrium.");
            Say("Inscription","One burns in the west, past the thorns, where the knight keeps watch. One burns here in the east, in the gardens. Light both.");
            Say("Inscription","Past the great door, the heart sleeps. Wake it the way a tree grows: seed, root, leaf, flower.");
            Say("Inscription","The garden keeps its gold under its own roots.");
            Advance();
        }
        if(!first)return;
        if(h.Gear!="")Award(h.Gear);
        if(h.Object=="Wardens' arms")Award("greatshield");
        if(h.Object=="Rest")RestAtInn();
        Challenge.Collected();
        if(h.Guardian!="" && Fallen==6 && SixRelics){
            Say("Voice","Come home.");
            if(Line=="")Advance();
        }
        if(h.Guardian=="Caelan")StartWalk(true);
    }

    internal void Award(string gear)
    {
        Gain(gear);
        Pack(gear);
    }

    IEnumerable<string> EarnedGear()=>chambers.Values.Where(pair=>pair.Hall.Gear!="" &&
        Progress.Taken.Contains(pair.Site.Door+":"+pair.Hall.Object)).Select(pair=>pair.Hall.Gear)
        .Concat(Progress.Taken.Contains("gardens:Wardens' arms")?new[]{"greatshield"}:Array.Empty<string>())
        .Concat(Progress.AdventurerCloak?new[]{"adventurer"}:Array.Empty<string>())
        .Concat(Progress.Axe?new[]{"axe"}:Array.Empty<string>())
        .Concat(Progress.Needle?new[]{"needle"}:Array.Empty<string>())
        .Concat(Progress.Armor?new[]{"armor"}:Array.Empty<string>())
        .Concat(Progress.BladeBack?new[]{"rusty-sword"}:Array.Empty<string>());

    void ValidateTemples()
    {
        if(Progress.Taken==null || Progress.Clears==null ||
           Progress.Clears.Any(key=>!chambers.ContainsKey(key) || !Progress.Visited.Contains(key)))
            throw new InvalidDataException("Invalid dungeon history");
        if(Progress.Opened==null || Progress.Opened.Any(key=>key==null || !chambers.TryGetValue(key,out var room) || !room.Hall.Secret))
            throw new InvalidDataException("Invalid hidden room");
        if(Progress.HeartAwake && !Progress.Visited.Contains("grove/14"))throw new InvalidDataException("Stones woken from afar");
        var legal=new HashSet<string>();
        foreach(var (key,(site,h)) in chambers){
            if(!Progress.Visited.Contains(key))continue;
            if(h.Requires!="" && !h.Requires.Split('|').All(id=>Progress.Taken.Contains(site.Door+":"+id)))
                throw new InvalidDataException("Unopened route");
            if(h.Secret && !Progress.Opened.Contains(key))throw new InvalidDataException("Hidden room without a door");
            if(h.Object!="" && (h.Guardian=="" || Progress.Victories.Contains(h.Guardian)))
                legal.Add(site.Door+":"+h.Object);
        }
        if(!Progress.Taken.IsSubsetOf(legal))throw new InvalidDataException("Invalid dungeon item");
        var seen=new HashSet<string>();
        foreach(var name in Progress.Victories.Skip(1)){
            if(!seen.Add(name) || !chambers.Any(pair=>pair.Value.Hall.Guardian==name &&
                Progress.Clears.Contains(pair.Key)))throw new InvalidDataException("Unknown guardian");
        }
        foreach(var key in Progress.Clears){
            var h=chambers[key].Hall;
            if(h.Guardian!="" && !seen.Contains(h.Guardian))throw new InvalidDataException("Missing guardian");
        }
    }

    internal void EnterHall()
    {
        heart=null;
        burnt.Clear();standingIn=null;
        Camera=Vector2.Zero;
        if(!Progress.Clears.Contains(Progress.Area))SweepHearts();
        var battle=new Encounter{Boundary=Ground,Foes=Array.Empty<Foe>(),
            ShotHearts=ShotCost};
        Hero.EnterEncounter(battle,Feet,Array.IndexOf(Directions,Facing));
        Challenge=Temple.Create(this);
        Challenge.Start(Progress.Clears.Contains(Progress.Area));
        battle.Pattern=Challenge.Tick;
        battle.SignatureAllowed=Challenge.SignatureAllowed;
        battle.LungeOnly=Challenge.LungeOnly;
        battle.Movable=Challenge.Movable;
        battle.Floats=Challenge.Floats;
        battle.Armoured=Challenge.Armoured;
        battle.Icy=Temple.Door is "glacier" or "crystalabyss";
        battle.KindOf=Challenge.Kind;
        if(Challenge is IBossFight boss)battle.Poised=_=>!boss.Threatens();
        // A trial can bring its own floor. The furniture stands on it all the same.
        if(battle.Boundary is {} floor && floor!=Ground)battle.Boundary=p=>{
            Vector2 on=floor(p),beside=Ground(on);
            // Whoever ends where they began stands on the same floor again.
            return beside==p?on:floor(beside);
        };
        // An older save may stand where something solid is now.
        var free=Clear(Hero.Feet);
        if(free!=Hero.Feet){
            Hero.EnterEncounter(battle,free,Array.IndexOf(Directions,Facing));
            Feet=free;
        }
    }


    internal bool PassageOpen(string id)
    {
        if(LockedIn)return false;
        if(id==Temple.Door)return true;
        var next=chambers[id].Hall;
        return Challenge.Allows(next) && Unlocked(next) && (Calm || next.Y>Chamber.Y || Math.Abs(next.X)<Math.Abs(Chamber.X));
    }

    internal void DropHeart(Vector2 p)
    {
        if(!Array.Exists(Hero.Fight.Foes,f=>(f.Walked || f.Sat) && f.Enemy==p))heart=p;
    }
    partial void RitualLoss(ref bool handled);
    void StepHall(float dt,Vector2 input,bool talk,bool attack,bool guard,Vector2 aim)
    {
        if(talk){
            if(!Challenge.Use()){
                if(AtHoard)OpenHoard();
                else if(AtObject && (Available || Reusable))Collect();
                else if(!SetDown() && SightNear() is {Length:>0} sight && SightStory(sight))Advance();
            }
            if(Locked)return;
        }
        Hero.Hold(guard,aim,Gear);
        if(attack)Hero.Swing(Gear);
        float whole=Hero.Hearts;
        FightInHall(dt,input);
        Mark(Chamber.Guardian,whole);
        Feet=Hero.Feet;
        Moving=Hero.Moving;
        if(heart is Vector2 drop && Hero.Hearts>0 && Hero.Hearts<Hero.MaxHearts && Vector2.Distance(Feet,drop)<29){
            GainHeart();heart=null;
        }
        GatherSpoils();
        Progress.Health=Hero.Hearts;
        bool won=Hero.Fight.Cleared && Progress.Clears.Add(Progress.Area);
        // The Relic of Spring gives a heart back for each room that is won.
        if(won && Chamber.Enemy!="" && SpringBoon && Hero.Hearts>0 && Hero.Hearts<Hero.MaxHearts)GainHeart();
        if(won && Chamber.Guardian!=""){
            Progress.Victories=Progress.Victories.Append(Chamber.Guardian).ToArray();
            Bless(Chamber.Guardian);
            RestAtInn();
        }
        if(Hero.Hearts==0){
            Challenge?.Defeated();
            if(Practice!=null){Practice.Fell=true;return;}
            if(!Memory)LoseDrops();
            bool handled=false;
            SecretLoss(ref handled);
            if(!handled)RitualLoss(ref handled);
            if(handled)return;
            Progress.Deaths++;
            HoldGrudge();
            var site=Temple;
            Progress.Clears.RemoveWhere(key=>chambers[key].Site==site && chambers[key].Hall.Guardian=="" &&
                !Miniboss(site,chambers[key].Hall));
            RestAtInn();
            Revival=3;
            ToDistrict(Key(site,site.Rooms[0]),new(240,Arena.Bottom-28),"n");
            return;
        }
        if(Locked)return;
        void Door(string id,Vector2 point,string facing){
            if(id=="")return;
            if(!PassageOpen(id))return;
            if(id==Temple.Door)LeaveSite();
            else ToDistrict(id,point,facing);
        }
        if(Math.Abs(Feet.X-240)<29){
            if(input.Y<0 && Feet.Y<=Arena.Top+3)Door(Current.North,new(240,Arena.Bottom-22),"n");
            if(input.Y>0 && Feet.Y>=Arena.Bottom-3)Door(Current.South,new(240,Arena.Top+23),"s");
        }
        if(Math.Abs(Feet.Y-145)<26){
            if(input.X<0 && Feet.X<=Arena.Left+3)Door(Current.West,new(Arena.Right-24,145),"w");
            if(input.X>0 && Feet.X>=Arena.Right-3)Door(Current.East,new(Arena.Left+24,145),"e");
        }
    }
}
