using System;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text.Json.Nodes;

/// <summary>The wooden copies of the Weald, the real things, and what changes when the old tree lets go.</summary>
static class CopyChecks
{
    static void Require(bool ok,string message){if(!ok)throw new Exception("Copy check: "+message);}
    static Visit At(string area,Vector2 at,bool freed=false,bool lantern=false,params string[] real)
    {
        var v=Visit.At(area,at);
        if(freed)v.Progress.Taken.Add("grove:Relic of Growth");
        if(lantern)v.Progress.Taken.Add("grove:Ember Lantern");
        foreach(string thing in real)v.Progress.Real.Add(thing);
        return v;
    }
    static string Talk(Visit v)
    {
        string said="";
        v.Step(1f/60,default,true);
        for(int i=0;i<12 && v.Line!="";i++){said+=v.Speaker+": "+v.Line+"\n";v.Step(1f/60,default,true);}
        Require(v.Line=="","a talk that does not end");
        return said;
    }

    internal static void Run()
    {
        // Everything can be reached from open road, and it changes once the tree is gone.
        foreach(var (area,name,at) in new[]{
            ("mossroad",Visit.TreeDoor,new Vector2(712,240)),("mossroad",Visit.FirstSign,new(778,222)),("mossroad",Visit.OddSign,new(236,298)),
            ("elderhollow",Visit.Chairs,new(650,290)),("elderhollow",Visit.Gap,new(724,224)),
            ("deepwood",Visit.Knock,new(250,298)),("deepwood",Visit.Knock,new(366,70)),("deepwood",Visit.Guest,new(714,270)),
            ("grove",Visit.Sleepers,new(368,430)),("grove","Last sleeper",new(320,334)),("grove",Visit.EmptyBed,new(500,334))}){
            var v=At(area,at);
            Require(v.Current.Open(at),name+" stands beside closed ground");
            Require(v.Target==name,name+" is out of reach, found '"+v.Target+"'");
            string before=Talk(v);
            Require(before.Length>0 && v.Progress.Asked.Contains(name),name+" says nothing");
            var again=Visit.Resume(v.Save());
            Require(again.Progress.Asked.Contains(name),name+" is lost in a save");
            string after=Talk(At(area,at,true));
            if(name is Visit.Chairs or Visit.Knock or Visit.Guest or Visit.TreeDoor)Require(before!=after,name+" does not change after the win");
        }
        Require(Talk(At("elderhollow",new(650,290))).Contains("five legs") && Talk(At("elderhollow",new(650,290),true)).Contains("perfect"),"the chairs");
        Require(Talk(At("elderhollow",new(650,290),false,true)).Contains("grain"),"the lantern shows no grain");
        var door=At("deepwood",new(250,298));
        string first=Talk(door);
        Require(Talk(door)!=first && door.Knocks==2,"every knock is the same");
        var guest=At("deepwood",new(714,270));
        Talk(guest);
        Require(Talk(guest).StartsWith("Wooden guest"),"the Guest does not speak first the second time");

        // The three real things: found once, kept in a save, and refused if a save names another one.
        foreach(var thing in Visit.RealThings){
            var near=thing.At with {Y=thing.At.Y>260?298:228};
            var v=At(thing.Area,near);
            Require(v.Target=="Take the "+thing.Name,"cannot reach the "+thing.Name+", found '"+v.Target+"'");
            Talk(v);
            Require(v.Carries(thing.Name) && v.Target!="Take the "+thing.Name,"the "+thing.Name+" stays where it was");
            Require(Visit.Resume(v.Save()).Carries(thing.Name),"the "+thing.Name+" is lost in a save");
        }
        var spoiled=JsonNode.Parse(At("deepwood",Visit.District.Center).Save()).AsObject();
        spoiled["Progress"]["Real"]=new JsonArray("crown");
        bool refused=false;
        try{Visit.Resume(spoiled.ToJsonString());}catch(InvalidDataException){refused=true;}
        Require(refused,"a save with an unknown thing");

        // Set down in a fight, a real thing holds one wolf still. The other wolf goes on. Then it is back in the pack.
        var fight=At("mossroad",new(250,262),false,false,"cup");
        fight.EnterPatrol();
        var pack=((WealdBand)fight.Band).Wilds.Pack;
        Require(fight.LurePrompt=="Set down the cup" && fight.Target=="Set down the cup","no way to set the cup down");
        fight.Step(1f/60,default,true);
        Require(pack.Count(w=>w.Daze>0)==1 && fight.Laid.Count==1,"nobody looks at the cup");
        Require(fight.LurePrompt=="","one cup set down twice");
        var still=pack.First(w=>w.Daze>0);
        var spot=still.Body.Enemy;
        for(int i=0;i<150;i++){fight.Hero.ChangeHealth(9);fight.Step(1f/60,default,false);}
        Require(Vector2.Distance(spot,still.Body.Enemy)<12,"the copy walks away from the cup");
        for(int i=0;i<120;i++){fight.Hero.ChangeHealth(9);fight.Step(1f/60,default,false);}
        Require(still.Daze<=0,"the copy looks forever");
        fight.EnterPatrol();
        Require(fight.Laid.Count==0 && fight.LurePrompt!="","the cup is not back for the next fight");
        Require(At("mossroad",new(250,262)).LurePrompt=="","a cup from nowhere");
        Console.WriteLine("PASS wooden copies, real things and what the forest does after the win");
    }
}
