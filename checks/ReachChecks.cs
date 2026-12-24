using System;
using System.Linq;
using System.Numerics;
using System.Text.Json.Nodes;

/// <summary>The Frostbound Reach: the shape under the ice, the snow that hides it, the flags and the lens.</summary>
static class ReachChecks
{
    static void Require(bool ok,string message){if(!ok)throw new Exception("Reach check: "+message);}
    const float Frame=1f/60;
    static readonly string[] roads={"frostroad","whitewood","greyhold","watch","frostpass","tower","caverns","glacier"};
    static Visit Lake(params string[] found)
    {
        var save=JsonNode.Parse(Visit.At("watch",new(300,260)).Save());
        save["Progress"]["SafeRoads"]=new JsonArray("watch");
        save["Progress"]["Found"]=new JsonArray(found.Select(f=>(JsonNode)f).ToArray());
        return Visit.Resume(save.ToJsonString());
    }

    internal static void Run()
    {
        foreach(var sight in Visit.Sights.Where(s=>roads.Contains(s.Area))){
            // Standing on the thin ice would carry the traveller off, so nothing to look at may be there.
            if(sight.Area=="watch")Require(Visit.ThinSpots.All(t=>Vector2.Distance(t,sight.At)>22),sight.Name+" is on thin ice");
            var v=Visit.At(sight.Area,new(410,260));
            var spot=PeaksChecks.Stand(v,sight.At,sight.Reach,sight.Name);
            Require(spot!=null,"cannot reach "+sight.Name);
            string first=PeaksChecks.Talk(v);
            Require(first.Length>0 && Visit.Resume(v.Save()).Progress.Asked.Contains(sight.Name),sight.Name+" says nothing");
            if(sight.Art=="")continue;
            Require(!v.Current.Open(sight.At),sight.Name+" is not solid");
            for(int i=-18;i<=18;i+=6)Require(v.Current.Open(new(sight.At.X,260+i)) && v.Current.Open(new(410+i,sight.At.Y)),"road blocked by "+sight.Name);
            var after=Visit.At(sight.Area,spot.Value);after.Progress.Taken.Add("glacier:Relic of Winter");
            Require(PeaksChecks.Talk(after)!=first,sight.Name+" does not notice the win");
        }
        foreach(var thing in Visit.Oddments.Where(o=>roads.Contains(o.Area))){
            var v=Visit.At(thing.Area,new(410,260));
            Require(PeaksChecks.Stand(v,thing.At,30,"Take the "+thing.Name)!=null,"cannot take the "+thing.Name);
            PeaksChecks.Talk(v);
            Require(Visit.Resume(v.Save()).Holds(thing.Name),thing.Name+" is not kept");
        }
        // It only ever moves behind the snow, it always moves, and it shows every part of itself.
        var lake=Lake(Visit.Flags);
        lake.Step(Frame,default,false);
        var seen=new System.Collections.Generic.HashSet<int>();
        int place=lake.ShapePlace,moves=0;
        for(int i=0;i<60*125;i++){
            lake.Step(Frame,default,false);
            seen.Add(lake.ShapePlace);
            if(lake.ShapePlace==place)continue;
            Require(lake.Squall>.9f,"the shape moved in plain sight");
            place=lake.ShapePlace;moves++;
        }
        Require(moves==11 && seen.Count==Visit.ShapeSpots.Length,"the shape moved "+moves+" times and was in "+seen.Count+" places");
        Require(lake.ShapeMarks.Count==6 && lake.Feet==new Vector2(300,260),"the flags do not mark where it was");
        Require(Lake() is var none && Enumerable.Range(0,60*30).All(_=>{none.Step(Frame,default,false);return none.ShapeMarks.Count==0;}),"flags from nowhere");
        // Nothing moves, and no snow blows, once the ice is clear.
        var clear=Lake();clear.Progress.Taken.Add("glacier:Relic of Winter");clear.Step(Frame,default,false);place=clear.ShapePlace;
        Require(clear.LakeClear && Enumerable.Range(0,60*25).All(_=>{clear.Step(Frame,default,false);return clear.Squall==0 && clear.ShapePlace==place;}),"something is still down there");
        Console.WriteLine("PASS the Reach: the shape under the ice, the snow, the flags and the people");
    }
}
