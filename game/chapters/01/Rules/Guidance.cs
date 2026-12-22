using System.Collections.Generic;

// Where the story goes next. Bram says it in full. The journal keeps the short form.
public sealed partial class Visit
{
    internal readonly record struct Aim(string Note,string Speech="");
    internal Aim Goal
    {
        get {
            if(Progress.Blessed || !Quest)return default;
            if(!Armed)return new("I need a weapon before I go to the old mill. Oswin keeps the general store.");
            if(!AldrenFallen)return new("The old mill stands upstream, up the north road from the market.");
            if(!Progress.Spring)return new("Something still glows under the mill.");
            if(!Progress.RegionMap)return new("The stranger is back at the inn, by the window.");
            if(!Progress.FirstDream)return new("Bram has a room for me. The drawbridge comes down in the morning.");
            if(!Progress.SecondDream){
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
            if(!Progress.Drawing)return new("A white stag waits in the Royal Gardens. Pip and Bram are back in Willowbrook.");
            if(!Progress.Still)return new("Bram has offered me a bed for the night.");
            if(!Progress.CastleOpen)return new("Someone is waiting by the drawbridge.");
            return new("The way to the castle is open. It lies east of the Royal District.");
        }
    }
}
