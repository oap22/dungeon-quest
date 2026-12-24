using System;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text.Json.Nodes;

/// <summary>The Drowned Coast: the breath, the bell and the roofs, and what can be looked at.</summary>
static class CoastChecks
{
    static void Require(bool ok,string message){if(!ok)throw new Exception("Coast check: "+message);}
    const float Frame=1f/60;
    static readonly string[] roads={"saltroad","salthaven","quarter","shoals","graveyard","undertow"};
    static Visit Quarter(Vector2 feet,params string[] found)
    {
        var save=JsonNode.Parse(Visit.At("quarter",feet).Save());
        save["Progress"]["SafeRoads"]=new JsonArray("quarter");
        save["Progress"]["Found"]=new JsonArray(found.Select(f=>(JsonNode)f).ToArray());
        return Visit.Resume(save.ToJsonString());
    }
    static void Wait(Visit v,Func<Visit,bool> until,string what)
    {
        for(int i=0;i<60*20;i++){if(until(v))return;v.Step(Frame,default,false);}
        throw new Exception("Coast check: never "+what);
    }
    static void Won(Visit v)=>v.Progress.Taken.Add("undertow:Relic of the Tides");

    internal static void Run()
    {
        foreach(var sight in Visit.Sights.Where(s=>roads.Contains(s.Area) && s.Reach>0)){
            var v=Visit.At(sight.Area,new(410,260));
            var stand=PeaksChecks.Stand(v,sight.At,sight.Reach,sight.Name);
            if(stand==null){
                // Something to pick up lies in front of it.
                foreach(var thing in Visit.Oddments)v.Progress.Found.Add(thing.Name);
                stand=PeaksChecks.Stand(v,sight.At,sight.Reach,sight.Name);
            }
            Require(stand!=null,"cannot reach "+sight.Name);
            string first=PeaksChecks.Talk(v);
            Require(first.Length>0 && Visit.Resume(v.Save()).Progress.Asked.Contains(sight.Name),sight.Name+" says nothing");
            if(sight.Art=="")continue;
            Require(!v.Current.Open(sight.At) && first.StartsWith(sight.Name),sight.Name+" is not solid or does not speak");
            for(int i=-18;i<=18;i+=6)Require(v.Current.Open(new(sight.At.X,260+i)) && v.Current.Open(new(410+i,sight.At.Y)),"road blocked by "+sight.Name);
            var after=Visit.At(sight.Area,stand.Value);Won(after);
            Require(PeaksChecks.Talk(after)!=first,sight.Name+" does not notice the win");
            // Nobody in Salthaven talks while the wind turns.
            var quiet=Visit.At(sight.Area,stand.Value);
            Wait(quiet,x=>x.Hush,"a turn of the wind");
            Require(quiet.Target!=sight.Name,sight.Name+" talks while the wind turns");
        }
        foreach(var thing in Visit.Oddments.Where(o=>roads.Contains(o.Area))){
            var v=Visit.At(thing.Area,new(410,260));
            Require(PeaksChecks.Stand(v,thing.At,30,"Take the "+thing.Name)!=null,"cannot take the "+thing.Name);
            PeaksChecks.Talk(v);
            Require(Visit.Resume(v.Save()).Holds(thing.Name) && v.WealdNotes().Contains(thing.Note),thing.Name+" is not kept");
        }

        // A bell rings for four seconds before the street gets wet. That is enough time from anywhere in it.
        for(int y=20;y<=500;y+=40){
            var v=Quarter(new(410,y));
            Wait(v,x=>x.BellRings,"a bell");
            float rang=v.BreathTime;
            int side=y%80<40?-1:1;
            for(int i=0;i<60*4;i++){
                float row=Math.Clamp(v.Feet.Y,225,296);
                var way=MathF.Abs(row-v.Feet.Y)>2 && Visit.InStreet(v.Feet) && MathF.Abs(v.Feet.X-410)<4?new Vector2(0,row-v.Feet.Y):new Vector2(Visit.InStreet(v.Feet)?side:0,0);
                v.Step(Frame,way==Vector2.Zero?way:Vector2.Normalize(way),false);
            }
            Require(v.BreathTime-rang<4.1f && !Visit.InStreet(v.Feet),"no time to reach a roof from "+y);
            Wait(v,x=>x.WaveFront>500,"a wave");
            var dry=v.Feet;
            for(int i=0;i<40;i++)v.Step(Frame,new(-side,0),false);
            Require(!Visit.InStreet(v.Feet) && !v.Transitioning,"walked off a roof into the sea");
            Wait(v,x=>x.WaveFront<0,"dry again");
        }
        // A straight walk through never meets the wave.
        var walk=Quarter(new(410,485));
        for(int i=0;i<60*6 && walk.Progress.Area=="quarter";i++)walk.Step(Frame,new(0,-1),false);
        Require(walk.Progress.Area=="shoals","caught on a straight walk");
        // Whoever stays in the street is carried back, and loses nothing.
        var slow=Quarter(new(410,120));
        float hearts=slow.Hero.Hearts;
        Wait(slow,x=>x.Transitioning,"carried off");
        Wait(slow,x=>x.Line!="","told what happened");
        Require(slow.Feet.Y>440 && slow.Hero.Hearts==hearts && slow.Progress.Area=="quarter","the sea did harm");
        PeaksChecks.Talk(slow);
        Require(Visit.Resume(slow.Save()).WealdNotes().Any(n=>n.Contains("roofs are safe")),"no note about the bell");
        // The tide bell rings earlier.
        var early=Quarter(new(300,260),Visit.TideBell);
        Wait(early,x=>x.BellRings,"a tide bell");
        Require(early.BreathTime<3.2f,"the tide bell is late");
        // Nothing breathes after the win.
        var still=Quarter(new(410,260));Won(still);
        for(int i=0;i<60*18;i++)still.Step(Frame,default,false);
        Require(still.Wind==0 && !still.BellRings && still.WaveFront<0 && !still.Transitioning && still.Feet==new Vector2(410,260),"the sea still breathes");
        Console.WriteLine("PASS the Coast: the breath, the bell, the roofs, people and finds");
    }
}
