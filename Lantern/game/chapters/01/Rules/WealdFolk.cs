using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;

public sealed partial class Visit
{
    internal sealed partial class Journey
    {
        // People and things the traveller has asked about in the Weald.
        public HashSet<string> Asked {get;set;}=new();
    }
    internal sealed record Wayfarer(string Area,string Name,string Art,Vector2 At);
    internal static readonly Wayfarer[] Wayfarers={
        new("crossroads","Garrick","04",new(298,206)),
        new("mossroad","Hesper","14",new(502,205)),
        new("elderhollow","Tobin","09",new(476,322)),
        new("deepwood","Bryn","06",new(694,229))};
    internal const string Slide="Rockslide",Eyes="Eyes in the dark",Sealed="Examine the stair";
    bool GroveFreed=>Progress.Taken.Contains("grove:Relic of Growth");
    bool MinesCooled=>Progress.Taken.Contains("mines:Relic of Flame");

    string Wayside()
    {
        if(Map!=Place.Country)return "";
        foreach(var one in Wayfarers)
            if(one.Area==Progress.Area && Vector2.Distance(Feet,one.At)<34)return one.Name;
        if(ClosedPass && Feet.Y<SlideFoot+30)return Slide;
        if(Progress.Area=="deepwood" && Vector2.Distance(Feet,HollowTree)<62)return Eyes;
        return "";
    }

    bool WealdStory(string who)
    {
        void Tell(params string[] lines){foreach(string line in lines)Say(who==Eyes?"Hollow tree":who,line);}
        bool dawn=Progress.Blessed;
        switch(who){
            case Slide:
                Say("Traveller","Rock and broken timber, right across the road. Nobody goes north until this is dug out.");
                break;
            case "Garrick":
                if(dawn)Tell("Dry road, full cart. I keep looking up for the rain.");
                else if(Progress.SecondDream)Tell("They dug all night. The north road is open, all the way to the old junction.");
                else if(GroveFreed && MinesCooled)Tell("Miners on one side of that slide, woodcutters on the other. They'll be through by morning.",
                    "You look worn out. Isn't there a bed for you in Willowbrook?");
                else if(GroveFreed)Tell("Wagons are rolling out of the Weald again! No word from Ironhaven, though. East, over the pass.");
                else if(MinesCooled)Tell("Ore came down the pass this morning! Nobody has come out of the Weald, though. West, past the mossy wall.");
                else Tell("The hill came down on the north road and nearly took my horse. It needs a whole crew to dig it out.",
                    "West is the Weald. East is the pass to Ironhaven. Both of them sent for help, and I'm one man with a broken axle.");
                break;
            case "Hesper":
                if(dawn)Tell("Sun on the moss. I'd forgotten it was this green.");
                else if(GroveFreed)Tell("The roots let go of our house. We're just resting our feet before the walk home.");
                else Tell("Roots came up through our floor in the Deepwood. We left with what we could carry.",
                    "My grandson Tobin ran ahead to Elderhollow. Follow this road west until you see the inn lantern.");
                break;
            case "Tobin":
                if(dawn)Tell("My oak is taller than my knee now!");
                else if(GroveFreed)Tell("Rowan says my oak has a leaf! I'm going to show Gran.");
                else Tell("I planted an oak by the road in the Deepwood. It had two leaves. Then the roots took our house.",
                    "Rowan is looking after it. Go north, under the big trees. Can you see if it's still standing?");
                break;
            case "Bryn":
                if(dawn)Tell("I put the axe down. Nothing here needs cutting.");
                else if(GroveFreed)Tell("One swing and the root came clean away. And listen. Birds!");
                else Tell("I came to cut the roots back. They grow faster than I can swing.",
                    "They all run down from the Silent Grove. Take the road north to the two stone pillars. The birds stop before you get there.");
                break;
            case "Rowan":
                if(GroveFreed)Tell("A leaf, right there at the tip.","Tobin will want to see it. He planted this oak himself.");
                else Tell("This was an oak sapling. Tobin planted it, the boy from the house next to mine.",
                    "Then roots came up from below the Silent Grove. They choked his oak. They choke everything, and they pushed his family out.",
                    "The grove is north, straight up this road. Nothing will grow here until those roots let go.");
                break;
            case Eyes:
                if(dawn)Say("Traveller","Two owls. Only two owls.");
                else if(Fallen>=6)Tell("So few of them left standing. The ground breathes easier. Can you hear it?",
                    "They all thank you. Has any of them slept?",
                    "A guard who faces the road keeps you out. What does a guard do when he faces the door?");
                else if(GroveFreed)Tell("The old root let go. I felt it, under me.",
                    "So green up there now. So loose down here.",
                    "Seven of them, once, in a ring. Nobody remembers which way they were facing.");
                else Tell("Little traveller. You smell of mill water.",
                    "The stag lay down for you. Did you ask what he was standing in front of?",
                    "Go north, then. The old root is holding on so very tightly.",
                    "I wonder what he would drop, if he let go.");
                break;
            default:return false;
        }
        Progress.Asked.Add(who);
        return true;
    }

    // Each sealed stair names the tool that opens it without naming where the tool lies.
    static readonly Dictionary<string,(string Clue,string Note)> Seals=new(){
        ["thorncourt"]=("Black thorns grip the grate. They shrink from the warmth of my hand. A flame that never goes out might part them.",
            "Thorns bind a stair in the Deepwood. They shrink from heat."),
        ["crucible"]=("Slag has set hard over the hatch. My blade only scratches it. This wants a hammer made for breaking stone.",
            "Slag seals a hatch in the Old Mines. It needs a hammer made for breaking stone."),
        ["blackwake"]=("A ship's hatch, held shut by the water below. The ring is too deep to reach. A hook on a line would catch it.",
            "A sunken ring holds a hatch in the Shipwreck Graveyard. A hook on a line would catch it."),
        ["khepra"]=("A stone sun covers the stair. Its rays are cut to catch the light. It wants daylight thrown straight at it.",
            "A stone sun covers a stair in the Glass Dunes. It wants daylight thrown at it."),
        ["crystalabyss"]=("Blue ice, smooth as a mirror, all the way down. I would need boots that grip to stand on those steps.",
            "Smooth ice covers a stair on Dragon's Ascent. I need boots that grip."),
        ["armory"]=("A kneeling knight is carved on the lid. 'Until our captain is relieved.' It will not move for me yet.",
            "A knight's seal in King's Square waits until their captain is relieved.")};
    static bool HasStair(string area)=>area!="green" && SecretHomes.ContainsValue(area);
    internal bool StairOpen=>HasStair(Progress.Area) && SecretReady(SecretHomes.First(x=>x.Value==Progress.Area).Key);
    bool SecretReady(string door)=>door switch {
        "burrow" or "blackwake"=>HasAnywhere("Tidehook"),
        "thorncourt"=>Progress.Taken.Contains("grove:Ember Lantern"),
        "crucible"=>Progress.Taken.Contains("mines:Stonebreaker"),
        "khepra"=>HasAnywhere("Sunmirror") || HasAnywhere("sunmirror"),
        "crystalabyss"=>HasAnywhere("Frostwalker Greaves") || HasAnywhere("greaves"),
        "armory"=>Progress.Victories.Contains("Caelan") || Progress.Victories.Length==7,
        _=>false};

    /// <summary>What the people of the Weald said, for the journal. Landmarks only.</summary>
    internal string[] WealdNotes()
    {
        var notes=new List<string>();
        bool Heard(string who)=>Progress.Asked.Contains(who);
        if(!GroveFreed){
            if(Heard("Rowan") || Heard("Bryn"))notes.Add("The roots spread from the Silent Grove, north of the Deepwood, past two stone pillars.");
            if(Heard("Rowan") || Heard("Tobin"))notes.Add("Tobin planted an oak sapling in the Deepwood, north of Elderhollow. Rowan watches over it.");
            if(Heard("Hesper"))notes.Add("Hesper's family lost their house to the roots. Tobin ran ahead to Elderhollow, west of Mossroad.");
        }else if(Heard("Rowan") || Heard("Tobin") || Heard("Hesper"))notes.Add("Tobin's oak has a leaf. His family is going home.");
        if(Progress.SecondDream){
            if(Heard(Slide) || Heard("Garrick"))notes.Add("The rockslide is cleared. The north road runs on to the old junction.");
        }else{
            if(Heard("Garrick"))notes.Add(GroveFreed && MinesCooled?"Miners and woodcutters are digging out the slide. Bram keeps a bed for me in Willowbrook.":
                GroveFreed?"Wagons leave the Weald again. Ironhaven, over the eastern pass, is still silent.":
                MinesCooled?"Ore comes down from Ironhaven again. The Weald, to the west, is still silent.":
                "Garrick says both the Weald, to the west, and Ironhaven, over the eastern pass, sent for help.");
            if(Heard(Slide) || Heard("Garrick"))notes.Add("A rockslide shuts the north road. It needs a whole crew to clear it.");
        }
        if(Heard(Eyes) && !Progress.Blessed)notes.Add(GroveFreed?"The hollow tree asked which way the seven were facing.":"The hollow tree asked what the stag was standing in front of.");
        foreach(var (door,seal) in Seals)if(Heard(door) && !Progress.Visited.Contains(door))
            notes.Add(SecretReady(door)?seal.Note.Split(". ")[0].TrimEnd('.')+". I think I can open it now.":seal.Note);
        return notes.ToArray();
    }
    void ValidateWeald()
    {
        if(Progress.Asked==null || Progress.Asked.Any(who=>who is not (Slide or Eyes or "Rowan") &&
            (who==null || !Seals.ContainsKey(who) && !Array.Exists(Wayfarers,w=>w.Name==who))))
            throw new InvalidDataException("Invalid Weald conversation");
    }
}
