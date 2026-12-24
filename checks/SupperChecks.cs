using System;
using System.Linq;
using System.Numerics;
using System.Text.Json.Nodes;

/// <summary>The Forgotten Kingdom: the warm tables, the place cards, the hand bell and what is left after Caelan.</summary>
static class SupperChecks
{
    static void Require(bool ok,string message){if(!ok)throw new Exception("Supper check: "+message);}
    static readonly string[] roads={"walls","market","homes","sewers","hollow","barracks","library","royal","gardens"};
    static Visit City(string area,string[] found,params string[] asked)
    {
        var v=Visit.At(area,new(410,260));
        v.Progress.Found.UnionWith(found);v.Progress.Asked.UnionWith(asked);
        return v;
    }
    static bool Kept(Visit v,string list,string name)=>JsonNode.Parse(v.Save())["Progress"][list].AsArray().Any(n=>(string)n==name);
    static void Fall(Visit v)=>v.Progress.Victories=v.Progress.Victories.Append("Caelan").ToArray();

    internal static void Run()
    {
        string[] both={Visit.HandBell,Visit.PlaceCards};
        // Everything on the roads can be reached, answers, and is kept.
        foreach(var sight in Visit.Sights.Where(s=>roads.Contains(s.Area))){
            var v=City(sight.Area,both,Visit.Suppers.SelectMany(s=>sight.Name==s.Card?new[]{s.Clue}:sight.Area=="hollow" && sight.Name!="The long table"?new[]{s.Card}:Array.Empty<string>()).ToArray());
            Require(PeaksChecks.Stand(v,sight.At,sight.Reach,sight.Name)!=null,"cannot reach "+sight.Name);
            Require(PeaksChecks.Talk(v).Length>0 && Kept(v,"Asked",sight.Name),sight.Name+" says nothing");
        }
        foreach(var thing in Visit.Oddments.Where(o=>roads.Contains(o.Area))){
            var v=City(thing.Area,Array.Empty<string>());
            Require(PeaksChecks.Stand(v,thing.At,30,"Take the "+thing.Name)!=null,"cannot take the "+thing.Name);
            PeaksChecks.Talk(v);
            Require(Kept(v,"Found",thing.Name),thing.Name+" is not kept");
        }
        // The watchmen, hounds and butlers stand on the road. They never stand between the traveller and a table for good.
        foreach(string area in CityFolk.Streets.Keys)foreach(bool quiet in new[]{false,true}){
            var v=City(area,both,Visit.Suppers.Where(s=>s.Area==area).Select(s=>s.Clue).ToArray());
            v.Progress.Visited.Add(area);
            if(quiet)v.Progress.SafeRoads.Add(area);
            v.EnterPatrol();
            Require(v.Band==null==quiet,"no fight in "+area);
            foreach(var table in Visit.Suppers.Where(s=>s.Area==area))Require(PeaksChecks.Stand(v,table.At,46,table.Card)!=null,table.Card+" is blocked, quiet "+quiet);
            if(area is not ("sewers" or "library"))Require(PeaksChecks.Stand(v,new(410,260),30,"Ring the hand bell")!=null,"the bell is blocked in "+area);
            v.Progress.Found.Clear();
            foreach(var thing in Visit.Oddments.Where(o=>o.Area==area))Require(PeaksChecks.Stand(v,thing.At,30,"Take the "+thing.Name)!=null,thing.Name+" is blocked, quiet "+quiet);
        }
        // A card needs its clue first, and it calms that one table only.
        foreach(var table in Visit.Suppers){
            Require(PeaksChecks.Stand(City(table.Area,both),table.At,46,table.Card)==null,table.Card+" before its clue");
            Require(PeaksChecks.Stand(City(table.Area,Array.Empty<string>(),table.Clue),table.At,46,table.Card)==null,table.Card+" without a card");
            var v=City(table.Area,both,table.Clue);
            Require(PeaksChecks.Stand(v,table.At,46,table.Card)!=null && !v.Rests(table.Area),table.Card+" is not offered");
            PeaksChecks.Talk(v);
            Require(v.Rests(table.Area) && v.Target!=table.Card && Visit.Suppers.Count(s=>v.Rests(s.Area))==1,table.Card+" does not hold");
        }
        // The last card is the traveller's, once, and the dinner heals.
        var cards=Visit.Suppers.Select(s=>s.Card).ToArray();
        Require(PeaksChecks.Stand(City("hollow",both,cards.Skip(1).ToArray()),Visit.LongTable.At,52,"The last card")==null,"the last card came too soon");
        var guest=City("hollow",both,cards);
        guest.Hero.ChangeHealth(-1);
        Require(guest.Hero.Hearts<guest.Hero.MaxHearts && PeaksChecks.Stand(guest,Visit.LongTable.At,52,"The last card")!=null,"no place for the traveller");
        PeaksChecks.Talk(guest);
        Require(guest.Hero.Hearts==guest.Hero.MaxHearts && guest.Rests("hollow") && guest.Target!="The last card","dinner does nothing");
        // The bell: one ring, then the answer, then quiet.
        var bell=City("market",both);
        Require(PeaksChecks.Stand(bell,new(410,260),30,"Ring the hand bell")!=null && !bell.BellAnswered,"no bell");
        PeaksChecks.Talk(bell);
        Require(PeaksChecks.Stand(City("market",Array.Empty<string>()),new(410,260),30,"Ring the hand bell")==null,"a bell from nowhere");
        // The candles go out with him, and nobody sits down any more. The new morning ends that too.
        var after=City("hollow",both,cards);Fall(after);
        Require(after.CandlesOut && PeaksChecks.Stand(after,Visit.LongTable.At,52,"The last card")==null,"dinner goes on without him");
        after.Progress.Blessed=true;
        Require(!after.CandlesOut,"dark in the new morning");
        Console.WriteLine("PASS the Forgotten Kingdom: warm tables, place cards, the hand bell and the dark");
    }
}
