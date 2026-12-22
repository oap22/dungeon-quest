using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;

public sealed partial class Visit
{
    internal sealed record Hall(int X,int Y,string Name,string Object="",string Enemy="",string Requires="",string Gear="",string Guardian="");
    internal sealed record Site(string Name,string Door,Hall[] Rooms,Func<Visit,Trial> Create);
    static readonly Dictionary<string,Site> sites=new();
    static readonly Dictionary<string,(Site Site,Hall Hall)> chambers=new();
    internal Hall Chamber=>Current!=null && chambers.TryGetValue(Progress.Area,out var pair)?pair.Hall:null;
    internal Site Temple=>chambers[Progress.Area].Site;
    static string Key(Site site,Hall hall)=>site.Door+"/"+Array.IndexOf(site.Rooms,hall);
    static void RegisterSite(int chapter,string name,string door,Func<Visit,Trial> create,params Hall[] rooms)
    {
        var site=new Site(name,door,rooms,create);
        sites.Add(door,site);
        foreach(var h in rooms){
            string Neighbor(int x,int y)=>rooms.SingleOrDefault(n=>n.X==h.X+x && n.Y==h.Y+y) is Hall next?Key(site,next):"";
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
        var nodes=site.Rooms.Select((h,i)=>new DungeonChart.Room(i,h.X,h.Y,Progress.Visited.Contains(Key(site,h)))).ToArray();
        var edges=from a in nodes from b in nodes where a.Id<b.Id && Math.Abs(a.X-b.X)+Math.Abs(a.Y-b.Y)==1
                  select new DungeonChart.Door(a.Id,b.Id);
        return new DungeonChart(nodes,edges.ToArray(),Array.IndexOf(site.Rooms,Chamber),Has("Map")).Visible();
    }

    // The chart case holds the hook. Keep the original Anchor Court key for saved trident ownership.
    internal bool Tidehook=>Progress.Taken.Contains("undertow:Map") || Progress.Taken.Contains("undertow:Tidehook");
    internal bool Has(string item)=>Progress.Taken.Contains(Temple.Door+":"+item);
    internal bool Available=>!Challenge.Sealed && Chamber.Object!="" && !Has(Chamber.Object) && Hero.Fight.Cleared;
    internal bool Unlocked(Hall h)=>h.Requires=="" || h.Requires.Split('|').All(Has);
    internal static readonly Vector2 Plinth=new(240,131);
    internal static Vector2 FloorPoint(Vector2 p)=>Vector2.Clamp(p,new(Arena.Left,Arena.Top),new(Arena.Right,Arena.Bottom));
    internal Trial Challenge {get;private set;}
    bool AtObject=>Vector2.Distance(Feet,Spot)<34;
    // The stone can be read again, and the spring still runs for a hurt traveller.
    bool Reusable=>Hero.Fight.Cleared && Has(Chamber.Object) &&
        (Chamber.Object=="Inscription" || Chamber.Object=="Fountain" && Hero.Hearts<StreetRun.MaxHearts);
    internal string RoomPrompt=>Challenge?.Prompt is {Length:>0} prompt?prompt:AtHoard?"Open chest":
        !AtObject || !Available && !Reusable?"":Chamber.Gear=="trident"?"Abyssal Trident":
        Here?.Prompt is {Length:>0} act?act:Chamber.Object;

    void Collect()
    {
        var h=Chamber;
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
        if(!Pack(gear))Progress.Chest.Add(gear);
    }

    IEnumerable<string> EarnedGear()=>chambers.Values.Where(pair=>pair.Hall.Gear!="" &&
        Progress.Taken.Contains(pair.Site.Door+":"+pair.Hall.Object)).Select(pair=>pair.Hall.Gear)
        .Concat(Progress.Taken.Contains("gardens:Wardens' arms")?new[]{"greatshield"}:Array.Empty<string>())
        .Concat(Progress.AdventurerCloak?new[]{"adventurer"}:Array.Empty<string>())
        .Concat(Progress.Axe?new[]{"axe"}:Array.Empty<string>())
        .Concat(Progress.Armor?new[]{"armor"}:Array.Empty<string>());

    void ValidateTemples()
    {
        if(Progress.Taken==null || Progress.Clears==null ||
           Progress.Clears.Any(key=>!chambers.ContainsKey(key) || !Progress.Visited.Contains(key)))
            throw new InvalidDataException("Invalid dungeon history");
        var legal=new HashSet<string>();
        foreach(var (key,(site,h)) in chambers){
            if(!Progress.Visited.Contains(key))continue;
            if(h.Requires!="" && !h.Requires.Split('|').All(id=>Progress.Taken.Contains(site.Door+":"+id)))
                throw new InvalidDataException("Unopened route");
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
        burnt.Clear();
        Camera=Vector2.Zero;
        if(!Progress.Clears.Contains(Progress.Area))SweepHearts();
        var battle=new Encounter{Boundary=Ground,Foes=Array.Empty<Foe>(),
            ShotHearts=Flame && Chamber.Enemy!="Archer"?.5f:1};
        Hero.EnterEncounter(battle,Feet,Array.IndexOf(Directions,Facing));
        Challenge=Temple.Create(this);
        Challenge.Start(Progress.Clears.Contains(Progress.Area));
        battle.Pattern=Challenge.Tick;
        battle.SignatureAllowed=Challenge.SignatureAllowed;
        // A trial can bring its own floor. The furniture stands on it all the same.
        if(battle.Boundary is {} floor && floor!=Ground)battle.Boundary=p=>floor(Ground(floor(p)));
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
        return Challenge.Allows(next) && Unlocked(next) && (Hero.Fight.Cleared || next.Y>Chamber.Y || Math.Abs(next.X)<Math.Abs(Chamber.X));
    }

    internal void DropHeart(Vector2 p)=>heart=p;
    partial void RitualLoss(ref bool handled);
    void StepHall(float dt,Vector2 input,bool talk,bool attack,bool guard,Vector2 aim)
    {
        if(talk){
            if(!Challenge.Use()){
                if(AtHoard)OpenHoard();
                else if(AtObject && (Available || Reusable))Collect();
            }
            if(Locked)return;
        }
        Hero.GuardHeld=guard;
        Hero.AimGuard(aim,Gear);
        if(attack)Hero.Swing(Gear);
        FightInHall(dt,input);
        Feet=Hero.Feet;
        Moving=Hero.Moving;
        if(heart is Vector2 drop && Hero.Hearts>0 && Hero.Hearts<StreetRun.MaxHearts && Vector2.Distance(Feet,drop)<29){
            GainHeart();heart=null;
        }
        GatherSpoils();
        Progress.Health=Hero.Hearts;
        if(Hero.Fight.Cleared && Progress.Clears.Add(Progress.Area) && Chamber.Guardian!=""){
            Progress.Victories=Progress.Victories.Append(Chamber.Guardian).ToArray();
            RestAtInn();
        }
        if(Hero.Hearts==0){
            if(!Memory)LoseDrops();
            bool handled=false;
            SecretLoss(ref handled);
            if(!handled)RitualLoss(ref handled);
            if(handled)return;
            Progress.Deaths++;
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
            if(id==Temple.Door)ToDistrict(id,new(410,36),"s");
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
