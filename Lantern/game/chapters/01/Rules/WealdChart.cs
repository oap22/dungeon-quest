using System;
using System.Collections.Generic;
using System.Linq;

public sealed partial class Visit
{
    internal enum Land { Farm, Forest, Peak, Plain, Coast, Sand, Snow, City }
    internal sealed record ChartSpot(string Name,int X,int Y,Land Land);
    // Columns run west to east, rows run south to north. Drawn like a traveller's chart, not to scale.
    internal static readonly Dictionary<string,ChartSpot> Spots=new(){
        ["mill"]=new("Old Mill",-2,0,Land.Farm),["millroad"]=new("Mill Road",-1,0,Land.Farm),["home"]=new("Willowbrook",0,0,Land.Farm),
        ["crossroads"]=new("Trade Road",0,-1,Land.Farm),["mossroad"]=new("Mossroad",-1,-1,Land.Forest),
        ["elderhollow"]=new("Elderhollow",-2,-1,Land.Forest),["deepwood"]=new("Deepwood",-2,-2,Land.Forest),["grove"]=new("Silent Grove",-2,-3,Land.Forest),
        ["pass"]=new("Mountain Pass",1,-1,Land.Peak),["ironhaven"]=new("Ironhaven",2,-1,Land.Peak),["mines"]=new("Old Mines",2,-2,Land.Peak),
        ["junction"]=new("Sevenfold Junction",0,-3,Land.Plain),
        ["saltroad"]=new("Windward Cliffs",-1,-4,Land.Coast),["salthaven"]=new("Salthaven",-2,-4,Land.Coast),["quarter"]=new("Flooded Quarter",-2,-5,Land.Coast),
        ["shoals"]=new("Pilgrim's Causeway",-2,-6,Land.Coast),["graveyard"]=new("Shipwreck Graveyard",-1,-6,Land.Coast),["undertow"]=new("Drowned Coast",-2,-7,Land.Coast),
        ["caravan"]=new("Caravan Road",1,-4,Land.Sand),["sunhaven"]=new("Sunhaven",2,-4,Land.Sand),["glassdunes"]=new("Glass Dunes",2,-5,Land.Sand),["tomb"]=new("Tomb of Kings",2,-6,Land.Sand),
        ["frostroad"]=new("Northern Road",0,-4,Land.Snow),["whitewood"]=new("Whitewood",0,-5,Land.Snow),["greyhold"]=new("Greyhold",0,-6,Land.Snow),
        ["watch"]=new("Mirror Lake",-1,-7,Land.Snow),["frostpass"]=new("Frostpass",-1,-8,Land.Snow),["tower"]=new("Abandoned Watchtower",0,-8,Land.Snow),
        ["caverns"]=new("Glacial Caverns",-1,-9,Land.Snow),["glacier"]=new("Dragon's Ascent",-1,-10,Land.Snow),
        ["walls"]=new("Outer Walls",4,-4,Land.City),["market"]=new("Abandoned Market",4,-5,Land.City),["homes"]=new("Shuttered Homes",3,-5,Land.City),["sewers"]=new("Old Sewers",5,-5,Land.City),
        ["hollow"]=new("King's Square",4,-6,Land.City),["barracks"]=new("Knight's Barracks",3,-6,Land.City),["library"]=new("Grand Library",5,-6,Land.City),
        ["royal"]=new("Royal District",4,-7,Land.City),["gardens"]=new("Royal Gardens",4,-8,Land.City),["keep"]=new("The Seven Statues",5,-7,Land.City)
    };
    internal static bool Settled(string spot)=>spot=="home" || country.TryGetValue(spot,out var place) && place.Settlement;
    internal string ChartPlace {
        get {
            if(Map==Place.Riverside)return "millroad";
            if(Map==Place.Mill)return "mill";
            if(Map!=Place.Country)return "home";
            string area=Progress.Area.Split('/')[0];
            // A secret court lies under the place that hides its stair.
            return Spots.ContainsKey(area)?area:SecretHomes.TryGetValue(area,out var above) && Spots.ContainsKey(above)?above:"home";
        }
    }
    internal bool Reached(string spot)=>spot=="home" || spot==ChartPlace || spot switch{
        "millroad"=>Progress.BankClears>0 || Progress.MillVisits>0 || Mill.Map,
        "mill"=>Progress.MillVisits>0 || Mill.Map,
        _=>Progress.Visited.Contains(spot)};
    /// <summary>Roads with at least one end the traveller has reached.</summary>
    internal (string From,string To)[] Roads()
    {
        var roads=new HashSet<(string,string)>();
        void Join(string a,string b)
        {
            if(!Spots.ContainsKey(a) || !Spots.ContainsKey(b) || !Reached(a) && !Reached(b))return;
            if(!roads.Contains((b,a)))roads.Add((a,b));
        }
        Join("home","millroad");
        Join("millroad","mill");
        // The way over the river is only known from the stranger's map.
        if(Progress.RegionMap || Progress.FirstDream)Join("home","crossroads");
        foreach(var (area,place) in country)
            foreach(string next in new[]{place.West,place.East,place.North,place.South})
                if(area!="crossroads" || next!="home")Join(area,next);
        return roads.ToArray();
    }
    internal bool Cut((string From,string To) road)=>!Progress.SecondDream && (road==("crossroads","junction") || road==("junction","crossroads"));
}
