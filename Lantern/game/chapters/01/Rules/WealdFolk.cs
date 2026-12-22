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
                if(dawn)Tell("No more rain, and a full cart. What a day!");
                else if(Progress.SecondDream)Tell("They cleared the rocks! The north road is open. It goes to the old junction.");
                else if(GroveFreed && MinesCooled)Tell("Everyone came to help clear these rocks. The road will be open by morning.",
                    "You look tired. Go back to Willowbrook and get some sleep.");
                else if(GroveFreed)Tell("The Weald is safe again! But Ironhaven still needs help. Go east, over the mountain pass.");
                else if(MinesCooled)Tell("Ironhaven is safe again! But the Weald still needs help. Go west, through Mossroad.");
                else Tell("The north road is blocked. Rocks fell on it, so nobody can get through.",
                    "You can still go west to the Weald, or east to Ironhaven. They both need help. Pick either one.");
                break;
            case "Hesper":
                if(dawn)Tell("Look at that sun! We're so happy to be home.");
                else if(GroveFreed)Tell("The roots are gone. We're going home! We just need a short rest.");
                else Tell("Giant roots broke our house in the Deepwood. We had to run.",
                    "My grandson Tobin went to Elderhollow. Can you check on him? Just follow this road west.");
                break;
            case "Tobin":
                if(dawn)Tell("My tree is taller than my knee now!");
                else if(GroveFreed)Tell("Rowan says my tree has a leaf! I have to tell Gran.");
                else Tell("I planted a little oak tree in the Deepwood. Then the giant roots came and broke our house.",
                    "Rowan is taking care of my tree. Go north from here. Can you see if it's still alive?");
                break;
            case "Bryn":
                if(dawn)Tell("I put my axe away. The forest is healthy again.");
                else if(GroveFreed)Tell("The roots are dead! Listen. The birds came back.");
                else Tell("I'm trying to cut these roots, but they grow back too fast.",
                    "They come from the Silent Grove. Go north from here and look for two stone pillars. Something in there is making them grow.");
                break;
            case "Rowan":
                if(GroveFreed)Tell("Look! There's a new leaf, right at the top.","Tobin planted this oak. He'll be so happy.");
                else Tell("This is a young oak tree. My neighbour's boy, Tobin, planted it. Now it's dying.",
                    "Giant roots are killing everything here. They destroyed Tobin's house too.",
                    "The roots come from the Silent Grove. It's north, straight up this road. Please stop them.");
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
