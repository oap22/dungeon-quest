using System.Collections.Generic;

// Where the story goes next. Bram says it in full. The journal keeps the short form.
public sealed partial class Visit
{
    internal readonly record struct Aim(string Note,string Speech="");
    /// <summary>The next step for a traveller who has started on the Weald. It names the person or the place that comes next.</summary>
    string WealdStep()
    {
        if(GroveFreed || !Progress.Visited.Contains("mossroad") || Progress.Area is "pass" or "ironhaven" ||
            Progress.Area?.StartsWith("mines")==true)return "";
        bool Been(string area)=>Progress.Visited.Contains(area);
        bool Heard(string who)=>Progress.Asked.Contains(who);
        if(Been("grove/0"))return SanctumStep();
        if(Been("grove"))return "The Elder Sanctum is at the north end of the Silent Grove. The roots come from inside it.";
        if(Heard("Rowan") || Heard("Bryn") || Heard("Maud"))return "The roots come from the Silent Grove. It is north of the Deepwood, straight up the road.";
        if(Been("deepwood"))return "Rowan should be near the young oak in the Deepwood. I can ask where the roots come from.";
        if(Heard("Tobin") || Heard("Wil"))return "The Deepwood is north of Elderhollow. Rowan is there, taking care of Tobin's oak.";
        if(Been("elderhollow"))return Heard("Hesper")?"Hesper's grandson Tobin is somewhere in Elderhollow. I should talk to him.":
            "People in Elderhollow may know where the roots come from. A boy stands in the square.";
        if(Heard("Hesper"))return "Hesper's grandson Tobin went to Elderhollow. It is west, down Mossroad.";
        return "This is the Weald. An old woman on Mossroad looks worried. I should talk to her.";
    }
    string SanctumStep()
    {
        bool Got(string item)=>Progress.Taken.Contains("grove:"+item);
        bool west=Got("West brazier"),east=Got("East brazier");
        if(west && east && Progress.Clears.Contains("grove/14") && !Progress.Visited.Contains("grove/8"))
            return Progress.Area=="grove/14" && Challenge?.Allows(chambers["grove/8"].Hall)==true?"The four stones are awake. The last door is open. What feeds the roots is behind it.":
                "Roots hold the last door shut. Four carved stones lie in the floor of the Heart Stair. The stone in the Archive said how to wake them.";
        if(west && east)return "Both bowls burn. The great door in the Atrium is open. What feeds the roots is behind it.";
        if(west)return "One bowl burns. The other brazier is in the Hanging Gardens. Go east through the Archive, then north.";
        if(east)return "One bowl burns. The other brazier is in the Western Shrine. Go west through the thorns and the Root Gallery, then north.";
        if(Got("Ember Lantern"))return "The great door in the Atrium has two dark fire bowls. A brazier in the west and a brazier in the east will light them.";
        if(Progress.Visited.Contains("grove/3"))return "The great door in the Atrium is sealed. I need a flame. The lantern in the middle of the room still burns.";
        if(Got("Map"))return "The chart shows a large room to the north, the Atrium. A great door stands there.";
        return "This is the Elder Sanctum. The next room may hold a chart of it. The way on is north.";
    }
    internal Aim Goal
    {
        get {
            if(Progress.Rippled && !Progress.Returned)return new("The one in the puddle did not move. It is still down there.");
            if(Progress.Blessed || !Quest)return default;
            if(!Armed)return new("There is a mill up the river. The road starts north of the green.");
            if(!AldrenFallen)return new("The old mill stands upstream, up the north road from the market.");
            if(!Progress.Spring)return new("Something still glows under the mill.");
            if(!Progress.RegionMap)return new("The stranger is back at the inn, by the window.");
            if(!Progress.FirstDream)return new("Bram has a room for me. The drawbridge comes down in the morning.");
            if(!Progress.SecondDream){
                if(WealdStep() is {Length:>0} step)return new(step,"Cross the drawbridge and go west to Elderhollow. Ask the people there about the roots."+(MinesCooled?"":" Ironhaven, to the east, needs help too."));
                if(!GroveFreed && !MinesCooled)return new("The Weald, to the west, and Ironhaven, to the east, both need help.",
                    "Cross the drawbridge, east of the market. Then west takes you to the Weald, and east takes you to Ironhaven. They both need help. Pick either one.");
                if(!MinesCooled)return new("The Weald is safe. Ironhaven, over the eastern pass, still needs help.",
                    "The Weald is safe, thanks to you! Now Ironhaven needs help. Cross the drawbridge and go east, over the mountain pass.");
                if(!GroveFreed)return new("Ironhaven is safe. The Weald, to the west, still needs help.",
                    "Ironhaven is safe, thanks to you! Now the Weald needs help. Cross the drawbridge and go west to Elderhollow.");
                return new("The Weald and Ironhaven are both safe. Bram will want to know.");
            }
            if(Fallen<6){
                var places=new List<string>();
                var ways=new List<string>();
                void Add(string guardian,string place,string way){
                    if(System.Array.IndexOf(Progress.Victories,guardian)>=0)return;
                    places.Add(place);ways.Add(way);
                }
                Add("Nerath","Salthaven","West is Salthaven, by the sea.");
                Add("Ylvara","Greyhold","North is Greyhold, in the snow.");
                Add("Azhar","Sunhaven","East is Sunhaven, in the desert.");
                string list=places.Count==1?places[0]:string.Join(", ",places.GetRange(0,places.Count-1))+" and "+places[^1];
                return new($"The old junction, north of the trade road, leads to {list}. {(places.Count==1?"It needs":"They need")} help.",
                    "The rockslide is gone. Cross the drawbridge and go north to the old junction. "+string.Join(" ",ways));
            }
            if(Fallen==6){
                if(Progress.Escort)return new("I found Pip. Bram is waiting for him at the inn.");
                if(Progress.Searching && !Progress.Reunited)return new("Pip went up the mill road. I can follow his boot prints.");
                if(!Progress.Reunited)return new("Someone is waiting for me in Willowbrook.");
                if(Progress.Visited.Contains("walls"))return new("The last knight is in the cathedral, past the Royal Gardens.","You found the old city? Then keep going north. The cathedral is at the far end.");
                return Progress.Passage?new("The northern gate stands at the old junction.",
                        "A gate, you say? There's one at the old junction. Cross the drawbridge and keep going north."):
                    new("The stranger is waiting by the drawbridge.","That hooded fellow is out by the drawbridge. He asked for you.");
            }
            if(!Progress.SevenDream)return default;
            if(!Progress.Drawing)return new("A door stands open in the Royal Gardens. Pip and Bram are back in Willowbrook.");
            if(!Progress.Still)return new("Bram has offered me a bed for the night.");
            if(!Progress.CastleOpen)return new("Someone is waiting by the drawbridge.");
            return new("The way to the castle is open. It lies east of the Royal District.");
        }
    }
}
