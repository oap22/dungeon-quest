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
        new("deepwood","Bryn","06",new(694,229)),
        new("mossroad","Corin","13",new(330,214)),
        new("mossroad","Wren","11",new(446,410)),
        new("elderhollow","Perrin","16",new(178,231)),
        new("elderhollow","Marta","05",new(376,394)),
        new("elderhollow","Wil","15",new(444,150)),
        new("deepwood","Maud","03",new(604,231))};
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
        return CopyNear() is {Length:>0} copy?copy:Chamber is null?SightNear():"";
    }

    bool WealdStory(string who)
    {
        if(CopyStory(who) || SightStory(who))return true;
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
                else if(GroveFreed)Tell("The roots are dead! Listen. The birds came back.",
                    "The ground is still open where I cut that one. I put a board over it.");
                else Tell("I cut through one of these roots. The ground under it came open. Then the root grew back and pulled it shut.",
                    "I dream about that. In the dream I'm the one on the wrong side. But a root is a root, and it broke these houses.",
                    "They come from the Silent Grove. Go north from here and look for two stone pillars. Something in there is making them grow.");
                break;
            case "Corin":
                if(dawn)Tell("No wolves for weeks. I may take up fishing.");
                else if(GroveFreed)Tell("The wolves went back to the deep forest. The road is safe.");
                else if(Progress.SafeRoads.Contains("mossroad"))Tell("You drove the wolves off! They may come back, so stay ready.",
                    "Elderhollow is just ahead. Keep going west.");
                else Tell("Careful! Two wolves are on the road, just west of here.",
                    "They circle you, then they jump. Step aside when one jumps. Hit it while it rests.",
                    "Elderhollow is past them. You can sleep at the inn there.");
                break;
            case "Wren":
                if(dawn)Tell("The ducks have babies now! Seven of them!");
                else if(GroveFreed)Tell("All the ducks came back! I counted them.");
                else Tell("I'm counting ducks. There used to be more.","My dad says the forest went quiet when the roots came. Even the birds left.");
                break;
            case "Perrin":
                if(dawn)Tell("I can breathe the forest air again. It smells like flowers.");
                else if(GroveFreed)Tell("The dust is gone, and so is my cough. Thank you!");
                else Tell("Cough! Sorry. I breathed in sporecap dust, up in the Deepwood.",
                    "They look like big mushrooms. When you beat one, dust comes out. Get away from it fast.",
                    "Elowen is making me better. Her shop is across the square.");
                break;
            case "Marta":
                if(dawn)Tell("Fresh bread, fresh apples, and nobody is afraid. A good day!");
                else if(GroveFreed){
                    Tell("The first cart came through this morning! We'll have fresh food again.",
                        "And did you see the chair by the trees? It can do chairs now.");
                    if(!BladeFound)Tell("Did you see any old marks in that temple? Three of them? My grandfather would laugh at me for asking.");
                }
                else Tell("No carts can reach us, so this is all the food we have left.",
                    "We put a chair out by the trees at night. In the morning there are two. It still can't do chairs.",
                    "Going north? Buy a potion from Elowen first. She's by the red bottles.",
                    "My grandfather used to hunt up there. He hid his best blade in the old temple, and he never told us where.",
                    "He only laughed. 'Three marks on the wall,' he said, 'where the wolves sleep.'");
                break;
            case "Wil":
                if(dawn)Tell("Nothing to report. I love saying that.");
                else if(GroveFreed)Tell("The north road is quiet. People are going home to the Deepwood!",
                    "Someone asked me who lived beside the potion shop. Nobody did. That's just a gap.");
                else Tell("This road goes north to the Deepwood. The roots took every house up there. You'll still see the doors.",
                    "Rootlings knock under the dirt. If the ground moves, step back. The one who stands up does what you do, a little late.",
                    "Find Rowan first. Rowan knows where the roots come from.");
                break;
            case "Maud":
                if(dawn)Tell("New roof, new door, same old stove. I'm home.");
                else if(GroveFreed)Tell("The root in my kitchen turned to dust! I can build the house again.");
                else Tell("That was my house. A root came up through the kitchen floor.",
                    "Every night the roots grow a little more. They all come from the north, from the Silent Grove.");
                break;
            case "Rowan":
                if(GroveFreed)Tell("Look! There's a new leaf, right at the top.","Tobin planted this oak. He'll be so happy.");
                else Tell("This is a young oak tree. My neighbour's boy, Tobin, planted it. Now it's dying.",
                    "Giant roots are killing everything here. They destroyed Tobin's house too.",
                    "The roots come from the Silent Grove. It's north, straight up this road.",
                    "There is an old temple there, the Elder Sanctum. Something inside it is awake. Please stop it.");
                break;
            case Eyes:
                if(dawn)Say("Traveller","Two owls. Only two owls.");
                else if(Fallen>=6)Tell("So few of them left standing. The ground breathes easier. Can you hear it?",
                    "They all thank you. Has any of them slept?",
                    "A guard who faces the road keeps you out. What does a guard do when he faces the door?");
                else if(GroveFreed)Tell("You cut him down. He was holding something, you know. He held it for a very long time.",
                    "They thanked you, didn't they? They always do. At first.",
                    "It rained harder that night. Did nobody tell you?",
                    "You are not very good at this, are you? You break every lock and call it help.",
                    "Seven of them, once, in a ring. Ask yourself which way they were facing.");
                else Tell("There you are. I heard the stag fall. Did it feel like a good deed?",
                    "He was standing in front of something. You did not look behind him. Why not?",
                    "What are you doing here, little traveller? No. What do you THINK you are doing?",
                    "Someone sends you, and you go. Did you ask him why he does not go himself?",
                    "North, then. The old root is holding on so very tightly. Pull. See what comes up.");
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

    bool BladeFound=>Progress.Opened.Contains("grove/11");
    bool HeardFrom(string who)=>Progress.Asked.Contains(who);
    /// <summary>What the people of the Weald and the Trade Road said about their places. Landmarks only.</summary>
    string[] PlaceNotes()
    {
        var notes=new List<string>();
        if(!GroveFreed){
            if(HeardFrom("Rowan") || HeardFrom("Bryn") || HeardFrom("Maud"))notes.Add("The roots spread from the Silent Grove, north of the Deepwood, past two stone pillars.");
            if(HeardFrom("Rowan") || HeardFrom("Tobin"))notes.Add("Tobin planted an oak sapling in the Deepwood, north of Elderhollow. Rowan watches over it.");
            if(HeardFrom("Hesper"))notes.Add("Hesper's family lost their house to the roots. Tobin ran ahead to Elderhollow, west of Mossroad.");
            if(HeardFrom("Marta"))notes.Add("Elowen sells potions in Elderhollow, by the red bottles.");
        }else if(Array.Exists(Wayfarers,w=>w.Area!="crossroads" && HeardFrom(w.Name)) || HeardFrom("Rowan"))notes.Add("Tobin's oak has a leaf. His family is going home.");
        if(Progress.SecondDream){
            if(HeardFrom(Slide) || HeardFrom("Garrick"))notes.Add("The rockslide is cleared. The north road runs on to the old junction.");
        }else{
            if(HeardFrom("Garrick"))notes.Add(GroveFreed && MinesCooled?"Miners and woodcutters are digging out the slide. Bram keeps a bed for me in Willowbrook.":
                GroveFreed?"Wagons leave the Weald again. Ironhaven, over the eastern pass, is still silent.":
                MinesCooled?"Ore comes down from Ironhaven again. The Weald, to the west, is still silent.":
                "Garrick says both the Weald, to the west, and Ironhaven, over the eastern pass, sent for help.");
            if(HeardFrom(Slide) || HeardFrom("Garrick"))notes.Add("A rockslide shuts the north road. It needs a whole crew to clear it.");
        }
        return notes.ToArray();
    }
    /// <summary>How to beat what waits on the roads.</summary>
    string[] DangerNotes()
    {
        var notes=new List<string>();
        if(GroveFreed)return notes.ToArray();
        if(HeardFrom("Corin"))notes.Add("Wolves circle, then jump. Step aside, then hit them while they rest.");
        if(HeardFrom("Wil"))notes.Add("Rootlings hide under moving dirt. Step back when the ground cracks. Then they do what I do, a little late. Step aside after each swing.");
        if(Progress.Real.Count>0)notes.Add("I carry real things: "+string.Join(", ",RealThings.Where(t=>Carries(t.Name)).Select(t=>"a "+t.Name))+". Set one down near a wooden copy, and it stops to look.");
        if(HeardFrom("Perrin"))notes.Add("Sporecaps let out poison dust, and more when they fall. Get away from the dust fast.");
        return notes.ToArray();
    }
    string[] MysteryNotes()
    {
        var notes=new List<string>();
        if(HeardFrom("Marta") && !BladeFound)notes.Add("Marta's grandfather hid his best blade in the old temple. Three marks on the wall, where the wolves sleep.");
        if(Progress.Taken.Contains("grove:Inscription") && !Progress.Visited.Contains("grove/8"))notes.Add("The stone in the Archive said: wake the heart the way a tree grows. Seed, root, leaf, flower.");
        if(HeardFrom(Chairs))notes.Add(CopiesStill?"A perfect chair stands outside Elderhollow. Nobody there made it.":"Elderhollow leaves a chair out at night. In the morning there is a second one, and it is wrong.");
        if(HeardFrom(Knock) && !CopiesStill)notes.Add("Doors stand in the Deepwood with no houses behind them. Something knocks back.");
        if(HeardFrom(Guest) && !CopiesStill)notes.Add("A wooden traveller sits by a fire in the Deepwood. It says what I say, and once it said it first.");
        if(HeardFrom("Last sleeper"))notes.Add("The last wooden sleeper in the Silent Grove wears my cloak. The bed across from it is empty.");
        if(HeardFrom("Wren") && !GroveFreed)notes.Add("The birds left the Weald when the roots came.");
        if(HeardFrom(Eyes) && !Progress.Blessed)notes.Add(GroveFreed?"The hollow tree asked which way the seven were facing.":"The hollow tree asked what the stag was standing in front of.");
        notes.AddRange(SightNotes());
        foreach(var (door,seal) in Seals)if(HeardFrom(door) && !Progress.Visited.Contains(door+"/0"))
            notes.Add(SecretReady(door)?seal.Note.Split(". ")[0].TrimEnd('.')+". I think I can open it now.":seal.Note);
        return notes.ToArray();
    }
    internal string[] WealdNotes()=>PlaceNotes().Concat(DangerNotes()).Concat(MysteryNotes()).ToArray();
    /// <summary>The journal, sorted by what the reader looks for. Empty pages stay out.</summary>
    internal (string Name,string[] Lines)[] Topics()
    {
        bool aim=Goal.Note is {Length:>0};
        return new (string Name,string[] Lines)[]{
            ("Next step",aim?new[]{Goal.Note}:Array.Empty<string>()),("Places",PlaceNotes()),("Dangers",DangerNotes()),
            ("Mysteries",MysteryNotes()),("My story",Notes.Skip(aim?1:0).ToArray())}.Where(t=>t.Lines.Length>0).ToArray();
    }
    void ValidateWeald()
    {
        if(Progress.Asked==null || Progress.Asked.Any(who=>who is not (Slide or Eyes or "Rowan") &&
            (who==null || !KnownCopy(who) && !KnownSight(who) && !Seals.ContainsKey(who) && !Array.Exists(Wayfarers,w=>w.Name==who))))
            throw new InvalidDataException("Invalid Weald conversation");
        if(Progress.Real==null || Progress.Real.Any(name=>!Array.Exists(RealThings,t=>t.Name==name)))
            throw new InvalidDataException("Unknown thing in the pack");
        ValidateSights();
    }
}
