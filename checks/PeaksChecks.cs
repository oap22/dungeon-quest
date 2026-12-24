using System;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text.Json.Nodes;

/// <summary>The Ashen Peaks: what can be looked at, the three things from the road, and the room behind the fallen bridge.</summary>
static class PeaksChecks
{
    static void Require(bool ok,string message){if(!ok)throw new Exception("Peaks check: "+message);}
    internal static string Talk(Visit v)
    {
        string said="";
        v.Step(1f/60,default,true);
        for(int i=0;i<12 && v.Line!="";i++){said+=v.Speaker+": "+v.Line+"\n";v.Step(1f/60,default,true);}
        Require(v.Line=="","a talk that does not end");
        return said;
    }
    /// <summary>A place to stand from which this sight answers.</summary>
    internal static Vector2? Stand(Visit v,Vector2 at,float reach,string name)
    {
        for(float r=0;r<reach;r+=3)for(int i=0;i<16;i++){
            var p=at+r*new Vector2(MathF.Sin(i*MathF.PI/8),MathF.Cos(i*MathF.PI/8));
            if(v.Chamber==null?!v.Current.Open(p):v.Clear(p)!=p)continue;
            v.PutAt(p);
            if(v.Target==name)return p;
        }
        return null;
    }
    static Visit Deep(string area,bool cooled,params string[] found)
    {
        var save=HallChecks.Hall("mines/5");
        var progress=save["Progress"].AsObject();
        var visited=progress["Visited"].AsArray();
        foreach(string more in new[]{"mines/0","mines/1","mines/2","mines/3","mines/4","mines/5"})if(!visited.Any(n=>(string)n==more))visited.Add(more);
        progress["Clears"]=new JsonArray("mines/0","mines/1","mines/2","mines/3","mines/4","mines/5");
        progress["Area"]=area;
        progress["Found"]=new JsonArray(found.Select(f=>(JsonNode)f).ToArray());
        save["X"]=240;save["Y"]=200;
        return Visit.Resume(save.ToJsonString());
    }

    internal static void Run()
    {
        // Every person and thing on the roads can be reached, says something, and survives a save.
        foreach(var sight in Visit.Sights.Where(s=>s.Area is "pass" or "ironhaven" or "mines")){
            var v=Visit.At(sight.Area,new(410,260));
            var stand=Stand(v,sight.At,sight.Reach,sight.Name);
            Require(stand!=null,"cannot reach "+sight.Name);
            string first=Talk(v);
            Require(first.Length>0 && v.Progress.Asked.Contains(sight.Name),sight.Name+" says nothing");
            Require(Visit.Resume(v.Save()).Progress.Asked.Contains(sight.Name),sight.Name+" is lost in a save");
            if(sight.Art=="")continue;
            Require(!v.Current.Open(sight.At) && first.StartsWith(sight.Name),sight.Name+" is not solid or does not speak");
            for(int i=-18;i<=18;i+=6)Require(v.Current.Open(new(sight.At.X,260+i)) && v.Current.Open(new(410+i,sight.At.Y)),"road blocked by "+sight.Name);
            var after=Visit.At(sight.Area,stand.Value);
            after.Progress.Taken.Add("mines:Relic of Flame");
            Require(Talk(after)!=first,sight.Name+" does not notice the win");
        }
        foreach(var thing in Visit.Oddments.Where(o=>o.Area is "pass" or "ironhaven" or "mines")){
            var v=Visit.At(thing.Area,new(410,260));
            Require(Stand(v,thing.At,30,"Take the "+thing.Name)!=null,"cannot take the "+thing.Name);
            Talk(v);
            Require(v.Holds(thing.Name) && v.Target!="Take the "+thing.Name && Visit.Resume(v.Save()).Holds(thing.Name),thing.Name+" is not kept");
            Require(v.WealdNotes().Contains(thing.Note),"no note about the "+thing.Name);
        }
        var spoiled=JsonNode.Parse(Visit.At("pass",new(410,260)).Save()).AsObject();
        spoiled["Progress"]["Found"]=new JsonArray("moon");
        bool refused=false;
        try{Visit.Resume(spoiled.ToJsonString());}catch(InvalidDataException){refused=true;}
        Require(refused,"a save with an unknown find");

        // The bridge stays down without the star iron, and up for good with it.
        var bare=Deep("mines/5",false);
        Require(!bare.PassageOpen("mines/7") && bare.StonePull==0,"the hidden room is out");
        Require(Stand(bare,new(Arena.Right-6,145),30,"Fallen bridge")!=null,"no gap to look at");
        Talk(bare);
        Require(!bare.PassageOpen("mines/7"),"the bridge rises by itself");
        var lift=Deep("mines/5",false,Visit.StarIron,Visit.WarmStone);
        float far=lift.StonePull;
        Require(Stand(lift,new(Arena.Right-6,145),30,"Fallen bridge")!=null && lift.StonePull>far+.3f,"the warm stone does not answer");
        Talk(lift);
        Require(lift.PassageOpen("mines/7") && lift.Target!="Fallen bridge" && lift.StonePull==0,"the bridge stays down");
        for(int i=0;i<200 && lift.Progress.Area!="mines/7";i++)lift.Step(1f/60,new(1,0),lift.Rewards.Count>0);
        Require(lift.Progress.Area=="mines/7","no way over the bridge");
        for(int i=0;i<90;i++)lift.Step(1f/60,default,false);
        lift=Visit.Resume(lift.Save());
        Require(Stand(lift,new(240,196),44,"The last bed")!=null && Talk(lift).Contains("thirteenth"),"the thirteenth bed");
        for(int i=0;i<300 && lift.Progress.Area!="mines/5";i++)lift.Step(1f/60,Vector2.Normalize(new Vector2(-1,(145-lift.Feet.Y)*.05f)),false);
        Require(lift.Progress.Area=="mines/5","no way back");

        // What can be looked at in the halls, and never during a fight.
        foreach(var sight in Visit.Sights.Where(s=>s.Area.StartsWith("mines/") && s.Area is not ("mines/6" or "mines/7") && s.Name!="Fallen bridge")){
            var v=Deep(sight.Area,false);
            Require(Stand(v,sight.At,sight.Reach,sight.Name)!=null && Talk(v).Length>0,"cannot look at "+sight.Name+" in "+sight.Area);
        }
        var busy=Visit.Resume(HallChecks.Hall("mines/2").ToJsonString());
        busy.PutAt(new(125,50));
        Require(busy.Target!="Soft wall","looking around in a fight");

        var before=Visit.At("mines",new(410,260));
        float slow=before.BeatSeconds;
        Require(!before.TunnelClosed,"the tunnel is shut too early");
        before.Progress.Taken.Add("mines:Relic of Flame");before.Progress.Visited.Add("mines/1");
        Require(before.TunnelClosed && before.BeatSeconds<slow,"nothing changes in the mountain");
        Console.WriteLine("PASS the Peaks: people, finds, the fallen bridge and the beat");
    }
}
