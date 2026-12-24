using System;
using System.Linq;
using System.Numerics;
using System.Text.Json.Nodes;

/// <summary>The Castle of the Veil: the servants, the pictures, what Auren gave away, and the hole he falls into.</summary>
static class CastleChecks
{
    static void Require(bool ok,string message){if(!ok)throw new Exception("Castle check: "+message);}
    static bool Inside(string area)=>area=="keep" || area.StartsWith("keep/");
    static Visit Room(string area,params string[] found)
    {
        var v=Visit.At(area,area=="keep"?new(410,260):new(240,230));
        v.Progress.Found.UnionWith(found);
        if(area=="keep")return v;
        v.Progress.Clears.Add(area);
        v.EnterHall();
        return v;
    }
    static bool Kept(Visit v,string list,string name)=>JsonNode.Parse(v.Save())["Progress"][list].AsArray().Any(n=>(string)n==name);

    internal static void Run()
    {
        var things=Visit.Sights.Where(s=>Inside(s.Area)).ToArray();
        Require(things.Length>=15 && Visit.Servants.All(one=>things.Any(s=>s.Name==one.Name)),"a servant without words");
        foreach(var sight in things){
            var v=Room(sight.Area);
            bool after=sight.Name=="The hole";
            if(after){
                Require(PeaksChecks.Stand(v,sight.At,sight.Reach,sight.Name)==null,"a hole before he fell");
                v.Progress.Victories=v.Progress.Victories.Append("Auren").ToArray();
            }
            var spot=PeaksChecks.Stand(v,sight.At,sight.Reach,sight.Name);
            Require(spot!=null,"cannot reach "+sight.Name);
            string first=PeaksChecks.Talk(v);
            Require(first.Length>0 && Kept(v,"Asked",sight.Name),sight.Name+" says nothing");
            if(after)continue;
            // The mask falls when the needle comes out, so nobody can look at it a second time.
            if(sight.Name==Visit.PinnedMask){Require(v.Progress.Needle && v.Target!=sight.Name,"the mask still hangs without its needle");continue;}
            // When he is gone, his servants are gone, and the rooms are only rooms.
            v.Progress.Victories=v.Progress.Victories.Append("Auren").ToArray();
            bool serves=Visit.Servants.Any(one=>one.Name==sight.Name);
            Require(serves==(v.Target!=sight.Name),sight.Name+" does not notice the win");
            if(!serves)Require(PeaksChecks.Talk(v)!=first,sight.Name+" says the same after the win");
        }
        foreach(var (name,_) in Visit.GivenAway){
            var thing=Visit.Oddments.Single(o=>o.Name==name);
            var v=Room(thing.Area);
            Require(PeaksChecks.Stand(v,thing.At,30,"Take the "+name)!=null,"cannot take the "+name);
            PeaksChecks.Talk(v);
            Require(Kept(v,"Found",name),name+" is not kept");
        }
        // The letter changes what the smallest page hears.
        string Page(params string[] found){var v=Room("keep/14",found);PeaksChecks.Stand(v,new(384,58),40,"Smallest page");return PeaksChecks.Talk(v);}
        Require(Page()!=Page(Visit.OldLetter),"nobody reads the letter");
        Memories();
        Console.WriteLine("PASS the Castle of the Veil: servants, pictures, lost memories and the hole");
    }
    /// <summary>He stops for a moment, once for each memory. No mark appears while he thinks.</summary>
    static void Memories()
    {
        var v=Visit.At("keep/15",new(240,150));
        v.Progress.Found.UnionWith(Visit.GivenAway.Select(k=>k.Name));
        v.Progress.RitualSeen=true;
        v.EnterHall();
        var king=(MemoryTrial)v.Challenge;
        Require(!v.Target.StartsWith("Give"),"he takes a memory before the fight");
        king.Begin();
        var given=new System.Collections.Generic.HashSet<string>();
        for(int i=0;i<3;i++){
            v.PutAt(king.At+new Vector2(0,44));
            v.Step(1f/60,default,false);
            Require(v.Target.StartsWith("Give back the ") && given.Add(v.Target),"memory "+i+" is not offered");
            PeaksChecks.Talk(v);
            Require(king.Calm>2.8f && !king.Threats().Any() && !v.Target.StartsWith("Give"),"he does not stop");
            float life=v.Hero.Hearts;
            for(int k=0;k<170;k++){v.Step(1f/60,default,false);Require(!king.Threats().Any() && v.Hero.Hearts==life,"he strikes while he thinks");}
            for(int k=0;k<30;k++)v.Step(1f/60,default,false);
        }
        Require(!v.Target.StartsWith("Give"),"a memory came back twice");
        for(int k=0;k<900 && !king.Threats().Any();k++)v.Step(1f/60,default,false);
        Require(king.Threats().Any(),"the fight does not go on");
        // Without the finds, nothing in the fight changes.
        var plain=Visit.At("keep/15",new(240,150));plain.Progress.RitualSeen=true;plain.EnterHall();
        ((MemoryTrial)plain.Challenge).Begin();
        Require(!plain.Target.StartsWith("Give"),"a memory from nowhere");
    }
}
