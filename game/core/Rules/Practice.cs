using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

// The practice room: any foe, any trained model, any level and any setup, without the story around it.
// New halls, guardians and roads show up by themselves. A foe with a net needs one line in PracticeRoom.Learners.

/// <summary>How one practice fight differs from the story. The story has none.</summary>
/// <param name="Brain">The net to fight. Null keeps the one that the game uses.</param>
/// <param name="Guesses">The foe picks at random, as before any training.</param>
/// <param name="Learns">The foe notes habits and takes lessons, as in the story.</param>
/// <param name="Gifts">The blessings to carry. Null carries the last ones won, as in the story.</param>
internal sealed record PracticeFight(Brain Brain,bool Guesses,bool Learns,Gift? Gifts=null)
{
    /// <summary>The kind that the brain belongs to. Others in the same fight keep their own.</summary>
    internal string Kind {get;init;}
    /// <summary>The traveller has fallen. The practice room takes over from the story here.</summary>
    internal bool Fell;
}

/// <summary>A foe with a net. Its models are in game/models, with this name in them.</summary>
/// <param name="Cells">Size of its Grudge.</param>
/// <param name="About">What the net in the game is.</param>
internal sealed record Learner(string Name,int Inputs,int Outputs,int Cells,string About)
{
    /// <summary>One of the regular enemies, whose nets all have the same shape.</summary>
    internal bool Regular {get;init;}
    internal const string Blank="This net has no training yet. The habits and the lessons decide.";
}

/// <summary>One fight that can be picked.</summary>
/// <param name="Id">A hall such as grove/8, a road such as mossroad, a mill room such as Mill:5, a band by the river such as River:3, or Below for the last fight.</param>
/// <param name="Crowd">How many foes stand there, when they fight as a group that can be made smaller. Otherwise 1.</param>
/// <param name="Parts">The moments at which the fight can start.</param>
/// <param name="Usual">Guardians beaten at the point of the story where this foe waits.</param>
/// <param name="Most">The largest number of guardians that can be beaten before this fight.</param>
/// <param name="Weapon">The weapon to start with. A few foes only fall to one.</param>
/// <param name="Reads">A foe without a net that still uses the habits of the player.</param>
internal sealed record PracticeFoe(string Id,string Group,string Name,Learner Net,int Crowd,string[] Parts,int Usual,int Most,string Weapon,bool Reads=false)
{
    internal bool Learns=>Reads || Net!=null;
}

/// <summary>What the player picked.</summary>
internal sealed record PracticeSetup
{
    public string Foe {get;init;}="grove/8";
    public string Model {get;init;}=PracticeRoom.GameNet;
    public string Level {get;init;}="Full";
    public bool Learns {get;init;}=true;
    public int Part {get;init;}
    public int Beaten {get;init;}=1;
    /// <summary>0 is everyone.</summary>
    public int Crowd {get;init;}
    /// <summary>StoryGifts, "" for none, or the name of a blessing. The second one needs a first.</summary>
    public string Blessing {get;init;}=PracticeRoom.StoryGifts;
    public string Second {get;init;}="";
    public string Weapon {get;init;}="sword";
    public string Shield {get;init;}="shield";
    public int Potions {get;init;}=1;
}

/// <summary>What foes remember between practice fights. The habits belong to the player, so every model shares them.
/// Lessons and the brain's own memory belong to one model at one level.</summary>
internal sealed class PracticeMemory
{
    public int Fights {get;set;}
    public float[] Habits {get;set;}=new float[Habit.Count];
    /// <summary>Sir Veyron found these out by himself.</summary>
    public float[] VeyronKnows {get;set;}=new float[Habit.Count];
    public Dictionary<string,Grudge> Grudges {get;set;}=new();
    public Dictionary<string,float[]> Brains {get;set;}=new();
}

internal static class PracticeRoom
{
    /// <summary>The model that the story uses, and the level that picks at random.</summary>
    internal const string GameNet="In the game now",Untrained="Untrained";
    internal const string StoryGifts="The last two won";
    // Not a field. Visit registers nets here while it starts, so this class must not need Visit to start.
    internal static string[] Blessings=>Visit.Blessings.Select(b=>b.Name).ToArray();
    static Gift Named(string name)=>Array.Find(Visit.Blessings,b=>b.Name==name)?.Gift ?? Gift.None;
    internal const string Guardians="Guardians",Champions="Champions",Small="Small foes",Roads="Roads";
    internal static readonly string[] Groups={Guardians,Champions,Small,Roads};
    internal static readonly string[] Shields={"","rusty-shield","buckler","shield","greatshield","sunmirror"};
    internal const int MostPotions=3;
    /// <summary>Foes with a net, by the enemy name of their hall. Each chapter adds its own.</summary>
    internal static readonly Dictionary<string,Learner> Learners=Cunning.Choices.ToDictionary(c=>c.Key,
        c=>new Learner(c.Key,Cunning.Inputs,c.Value,c.Value*2,BrainFile.Stored(c.Key)?.About ?? Learner.Blank));
    /// <summary>Regular enemies share one shape of net. They keep no Grudge, only the habits of the traveller.</summary>
    internal static void Teach(params string[] kinds)
    {
        foreach(string kind in kinds)Learners.Add(kind,new(kind,Wit.Inputs,Wit.Outputs,1,BrainFile.Stored(kind)?.About ?? "This foe has no trained net. Your habits decide."){Regular=true});
    }
    static PracticeRoom()=>Teach("Strawman","Neighbour","Plough Horse","Mower","Mudbell");
    /// <summary>The net that decides in this fight: that of its leader, or of the first foe that has one.
    /// An old fight can hold a foe with the name of a new one and no net. A fight that names no kinds has only its leader.</summary>
    internal static Learner In(Visit v,string leader="")=>v.Hero.Fight.Foes.Select(f=>v.Hero.Fight.KindOf?.Invoke(f) ?? "").Prepend(leader)
        .Select(kind=>Learners.GetValueOrDefault(kind)).FirstOrDefault(net=>net!=null && (!net.Regular || v.Thinkers.Contains(net.Name)));
    /// <summary>Names to show, where a save uses another one.</summary>
    internal static readonly Dictionary<string,string> Names=new(){["Sylvaran"]="Old Hollow"};
    internal static readonly string[] Thirds={"The start","Two thirds of its life left","One third of its life left"};

    static PracticeFoe[] foes;
    internal static PracticeFoe[] Foes=>foes??=Visit.PracticeFoes();
    internal static PracticeFoe Find(string id)=>Array.Find(Foes,f=>f.Id==id) ?? Foes[0];
    /// <summary>Where the save keeps the lessons of this foe.</summary>
    static Dictionary<string,Grudge> Lessons(Visit.Journey p,Learner net)=>Cunning.Choices.ContainsKey(net.Name)?p.Rivals:p.Grudges;
    internal static string Key(Learner net,PracticeSetup s)=>net.Name+"|"+s.Model+"|"+s.Level;

    /// <summary>Keeps a setup inside what its foe offers. Files and older versions can hold anything.</summary>
    internal static PracticeSetup Fit(PracticeSetup s)
    {
        var foe=Find(s.Foe);
        bool blade=Array.IndexOf(Inventory.Weapons,s.Weapon)>=0;
        string weapon=blade?s.Weapon:foe.Weapon;
        string first=s.Blessing==StoryGifts || Array.IndexOf(Blessings,s.Blessing)>=0?s.Blessing:s.Blessing==""?"":StoryGifts;
        return s with {Blessing=first,Second=Named(first)==Gift.None || s.Second==first || Array.IndexOf(Blessings,s.Second)<0?"":s.Second,
            Foe=foe.Id,Model=s.Model ?? GameNet,Level=s.Level ?? "Full",Part=Math.Clamp(s.Part,0,foe.Parts.Length-1),Beaten=Math.Clamp(s.Beaten,0,foe.Most),
            Crowd=foe.Crowd<2 || s.Crowd<1 || s.Crowd>=foe.Crowd?0:s.Crowd,Weapon=weapon,
            Shield=Inventory.TwoHanded(weapon) || Array.IndexOf(Shields,s.Shield)<0?"":s.Shield,Potions=Math.Clamp(s.Potions,0,MostPotions)};
    }
    /// <summary>Another foe, with the setup that suits it.</summary>
    internal static PracticeSetup Against(PracticeSetup s,PracticeFoe foe)
    {
        // Leave a weapon alone that the player chose, unless the last foe or this one asks for its own.
        string weapon=foe.Weapon!="sword" || s.Weapon==Find(s.Foe).Weapon?foe.Weapon:s.Weapon;
        return Fit(s with {Foe=foe.Id,Beaten=foe.Usual,Part=0,Crowd=0,Weapon=weapon,Model=GameNet,Level="Full",
            Shield=s.Shield=="" && Inventory.TwoHanded(s.Weapon)?"shield":s.Shield});
    }

    /// <param name="brain">The picked net, or null for the one that the game uses.</param>
    internal static Visit Start(PracticeSetup setup,Brain brain=null,PracticeMemory memory=null)
    {
        setup=Fit(setup);
        var foe=Find(setup.Foe);
        // The net of the game can have a memory too.
        brain=(brain ?? (foe.Net!=null && MindPlan.All.TryGetValue(foe.Net.Name,out var plan)?plan.Standard:null))?.Fresh();
        var fight=new PracticeFight(brain,setup.Level==Untrained,setup.Learns,
            setup.Blessing==StoryGifts?null:Named(setup.Blessing)|Named(setup.Second)){Kind=foe.Net?.Name};
        return Visit.PracticeAt(setup,foe,fight,p=>{
            if(memory==null)return;
            p.Deaths=memory.Fights;
            if(!setup.Learns)return;
            if(Habit.Valid(memory.Habits))p.Habits=(float[])memory.Habits.Clone();
            if(Habit.Valid(memory.VeyronKnows))p.VeyronKnows=(float[])memory.VeyronKnows.Clone();
            if(foe.Net==null)return;
            string key=Key(foe.Net,setup);
            if(memory.Grudges.TryGetValue(key,out var grudge) && grudge?.Valid(foe.Net.Cells)==true)Lessons(p,foe.Net)[foe.Net.Name]=grudge;
            if(brain!=null && memory.Brains.TryGetValue(key,out var kept) && kept!=null)brain.Recall(kept);
        });
    }
    /// <summary>The fight is over. Keep what the foe learned, if it was allowed to learn.</summary>
    internal static void Finish(Visit v,PracticeSetup setup,PracticeMemory memory)
    {
        memory.Fights++;
        if(!setup.Learns)return;
        memory.Habits=(float[])v.Progress.Habits.Clone();
        memory.VeyronKnows=(float[])v.Progress.VeyronKnows.Clone();
        if(Find(setup.Foe).Net is not {} net)return;
        string key=Key(net,setup);
        if(Lessons(v.Progress,net).TryGetValue(net.Name,out var grudge))memory.Grudges[key]=grudge;
        if(v.Practice.Brain?.Remember() is {Length:>0} kept)memory.Brains[key]=kept;
    }
}

public sealed partial class Visit
{
    internal PracticeFight Practice {get;set;}
    internal static readonly string[] StoryOrder={"Aldren","Sylvaran","Varkun","Nerath","Azhar","Ylvara","Caelan"};

    /// <summary>True when every foe of the practice fight is beaten.</summary>
    internal bool PracticeWon=>Practice is {Fell:false} && !Under && (Map==Place.Riverside?Progress.BankClears==(1<<MillBands)-1:
        Progress.Returned || Hero.Fight?.Cleared==true || Map==Place.Country && Progress.SafeRoads.Contains(Progress.Area));
    /// <summary>The traveller has walked off without a result.</summary>
    internal bool PracticeLeft(string foe)=>Map==Place.Riverside?Folk==null:Map==Place.Country && Progress.Area!=foe;

    internal static PracticeFoe[] PracticeFoes()
    {
        var list=new List<PracticeFoe>{
            new("Mill:5",PracticeRoom.Guardians,"Aldren",null,1,new[]{"Part 1: one hand","Part 2: the door opens a crack","Part 3: he holds the door"},0,0,"sword",true),
            new("Mill:2",PracticeRoom.Champions,"Mudbell",null,1,PracticeRoom.Thirds[..1],0,7,"sword"),
            new("Mill:3",PracticeRoom.Small,"Gloamwing",null,1,PracticeRoom.Thirds[..1],0,7,"sword"),
            new("Mill:4",PracticeRoom.Small,"Rootling (mill cellar)",null,1,PracticeRoom.Thirds[..1],0,7,"sword",true),
            new("River:1",PracticeRoom.Small,"Strawmen",null,2,PracticeRoom.Thirds[..1],0,7,"sword",true),
            new("River:3",PracticeRoom.Small,"Neighbour",null,1,PracticeRoom.Thirds[..1],0,7,"sword",true),
            new("River:4",PracticeRoom.Small,"Corn dolls",null,5,PracticeRoom.Thirds[..1],0,7,"sword",true),
            new("River:5",PracticeRoom.Small,"Plough horse",null,1,PracticeRoom.Thirds[..1],0,7,"sword",true),
            new("River:6",PracticeRoom.Small,"Mower",null,1,PracticeRoom.Thirds[..1],0,7,"sword",true)};
        if(HasDepths)list.Add(new("Below",PracticeRoom.Guardians,"The thing below",null,1,new[]{"The walk in","Your reflection","The seven hearts"},7,7,"sword",true));
        list=list.ConvertAll(foe=>foe with {Net=PracticeAt(new PracticeSetup(),foe,new(null,false,false),null) is {Hero.Fight:{}} v?PracticeRoom.In(v,foe.Name):null});
        foreach(var (id,(site,hall)) in chambers){
            if(hall.Enemy=="")continue;
            var draft=new PracticeFoe(id,"",hall.Enemy,null,1,PracticeRoom.Thirds[..1],1,7,"sword");
            // Every hall is opened once to see what stands there.
            var v=PracticeAt(new PracticeSetup(),draft,new(null,false,false),null);
            if(v.Challenge.Peaceful || v.Hero.Fight.Foes.Length==0)continue; // A puzzle, not a fight.
            bool guardian=hall.Guardian!="" || hall.Enemy=="Auren",leader=guardian || Miniboss(site,hall);
            int chapter=country[id].Chapter;
            int usual=Array.IndexOf(StoryOrder,hall.Guardian) is >=0 and var place?place:chapter switch{<=2=>1,3=>3,4=>6,_=>7};
            string name=PracticeRoom.Names.GetValueOrDefault(hall.Enemy,hall.Enemy);
            list.Add(draft with {Group=guardian?PracticeRoom.Guardians:leader?PracticeRoom.Champions:PracticeRoom.Small,
                Name=leader?name:$"{name} ({hall.Name})",Net=PracticeRoom.In(v,hall.Enemy),
                Crowd=v.Challenge.Crowd?v.Hero.Fight.Foes.Length:1,
                Parts=leader?v.Challenge.Parts:PracticeRoom.Thirds[..1],Usual=usual,Most=hall.Guardian!=""?6:7,Weapon=v.Challenge.Needs});
        }
        foreach(var (area,haunt) in Haunts){
            var draft=new PracticeFoe(area,PracticeRoom.Roads,country[area].Name,null,1,PracticeRoom.Thirds[..1],country[area].Chapter<3?1:3,6,"sword");
            var v=PracticeAt(new PracticeSetup{Foe=area},draft,new(null,false,false),null);
            if(v.Hero.Fight!=null)list.Add(draft with {Crowd=v.Hero.Fight.Foes.Length,Net=PracticeRoom.In(v)});
        }
        return list.OrderBy(f=>Array.IndexOf(PracticeRoom.Groups,f.Group)).ThenBy(f=>f.Usual).ToArray();
    }

    /// <summary>The tools for each foe, because the halls never change and a trainer starts fights all the time. Each fight gets a copy.</summary>
    static readonly System.Collections.Concurrent.ConcurrentDictionary<string,HashSet<string>> ToolsFor=new();
    static HashSet<string> ToolsBut(string here)
    {
        var tools=new HashSet<string>();
        foreach(var (id,(site,hall)) in chambers)
            if(id!=here && hall.Object!="" && !hall.Object.StartsWith("Relic") && hall.Enemy!="Auren")tools.Add(site.Door+":"+hall.Object);
        return tools;
    }
    /// <summary>A traveller at the door of one fight, with all that the setup asks for. It is never saved.</summary>
    internal static Visit PracticeAt(PracticeSetup setup,PracticeFoe foe,PracticeFight fight,Action<Journey> remember)
    {
        var v=new Visit{Scene=Beat.Free,Facing="n",entered=true,Quest=true,MetPip=true,Practice=fight};
        v.EquipLoan(true);
        v.Gear.Slots[Inventory.WeaponSlot]=setup.Weapon;
        v.Gear.Slots[Inventory.ShieldSlot]=setup.Shield==""?null:setup.Shield;
        v.Potion=setup.Potions>0;
        var p=v.Progress;
        p.Traded=true;
        p.ExtraFills=Math.Max(0,setup.Potions-1);
        for(int i=0;i<setup.Potions;i++)v.Pack("potion");
        bool mill=foe.Id.StartsWith("Mill:");
        string guardian=chambers.TryGetValue(foe.Id,out var own)?own.Hall.Guardian:Haunts.TryGetValue(foe.Id,out var road)?road.Guardian:"";
        p.Victories=StoryOrder.Where(name=>name!=guardian).Take(setup.Beaten).ToArray();
        // The tools that a hall may ask for. Relics and the prize of this hall stay where they are.
        p.Taken=new(ToolsFor.GetOrAdd(foe.Id,ToolsBut));
        remember?.Invoke(p);
        v.Hero.MaxHearts=v.EarnedHearts;
        v.Hero.ChangeHealth(v.Hero.MaxHearts);
        if(foe.Id=="Below"){
            p.Depth=setup.Part;
            v.Descend();
        }else if(foe.Id.StartsWith("River:"))v.MeetBand(int.Parse(foe.Id[6..]));
        else if(mill){
            v.Map=Place.Mill;
            int room=int.Parse(foe.Id[5..]),x=room==5?240:124,y=room==5?211:153;
            for(int i=1;i<200 && !MillRoute.OnFloor(room,x,y,true);i++)x=240+(i%2==0?i/2:-i/2-1);
            v.Mill.Restore(new(room,x,y,111,72,true));
            v.EnterMillRoom();
            if(setup.Part>0)v.Shrine?.Skip(setup.Part+1);
        }else{
            v.Map=Place.Country;
            p.Area=foe.Id;
            p.Visited.Add(foe.Id);
            if(own.Hall!=null){
                v.Feet=new(240,215);
                v.EnterHall();
                v.Challenge.Begin();
                if(setup.Part>0)v.Challenge.SkipTo(setup.Part);
            }else{
                v.Feet=District.Center;
                v.EnterPatrol();
            }
        }
        if(setup.Crowd>0)foreach(var one in v.Hero.Fight.Foes.Skip(setup.Crowd))one.Life=0;
        v.Follow(1);
        return v;
    }
}
