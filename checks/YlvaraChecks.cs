using System;
using System.Linq;
using System.Numerics;
using System.Text.Json.Nodes;

/// <summary>Ylvara: a reflection that strikes first, ice that breaks, and a wind that only stones and fires stop.</summary>
static class YlvaraChecks
{
    /// <summary>A save before the door of the frozen lake.</summary>
    internal static JsonNode Lake()=>NerathChecks.Below("glacier",5,new[]{0,1,2,3,4,5},new[]{"Map","Frostwalker Greaves","Ember Brazier","Four Braziers"},"winter");
    internal static Visit Door(string weapon,bool late)=>BossFair.Open(Lake(),weapon,late?new[]{"Aldren","Sylvaran","Varkun","Nerath","Azhar"}:new[]{"Aldren","Sylvaran","Varkun"});
    internal static readonly BossFair Fair=new("Ylvara",Door,new[]{"Reach","Ice Spikes","White Wind","Two Hands","Own Steps"},.9f){Tell=t=>((LakeTrial)t).Now.ToString()};
    /// <summary>The follow-up and the strength of this boss. See BossSuite. Over the broken ice a slide is rare, because holes shelter the traveller.</summary>
    internal static readonly BossSuite Suite=new(Fair,"ylvara",t=>{
        var lake=(LakeTrial)t;
        if(lake.Slide is {Shown:true} slide)return new(slide,true,slide.Down);
        return lake.Blows.Count>0 && lake.Blows[^1] is {Shown:true} blow?new(blow,false,blow.Down):null;
    }){Go=LakeTrial.Plan.First(LakeTrial.HeadAfter)+1,Stop=LakeTrial.Plan.First(LakeTrial.HeadAfter),Parts=new[]{1,3},Spent=t=>((LakeTrial)t).Driven};
    static void Require(bool ok,string message){if(!ok)throw new Exception("Ylvara check: "+message);}
    /// <summary>Plays the second part until the snow hangs still, then puts the traveller on this ground and waits for the wind.</summary>
    static float Wind(Vector2 feet,bool fire)
    {
        var v=Door("sword",false);
        var t=(LakeTrial)v.Challenge;
        t.Skip(2);
        for(int i=0;i<60*90 && t.Gale==null;i++){var pad=Footwork.Careful(v,t);v.Step(1f/60,pad.Move,false);v.Hero.ChangeHealth(9);}
        Require(t.Gale>1,"the wind gives a warning");
        v.Hero.EnterEncounter(v.Hero.Fight,feet,6);
        if(fire)Require(t.Prompt=="Ember Brazier" && t.Use() && t.Lit.Any(l=>l),"the brazier lights a fire at a stone");
        float before=v.Hero.Hearts;
        for(int i=0;i<60*8 && t.Gale!=null;i++)v.Step(1f/60,default,false);
        Require(!t.Lit.Any(l=>l),"the wind puts the fires out");
        return before-v.Hero.Hearts;
    }
    static void Shelter()
    {
        // South of a stone at the side is no shelter, but its fire keeps that ground warm.
        var stone=LakeIce.Stones[1];
        var beside=stone+new Vector2(-14,24);
        Require(Array.TrueForAll(LakeTrial.Places,p=>!LakeIce.Sheltered(beside,p)),"the test stands in the open");
        Require(Wind(beside,false)>0,"the open lake is no shelter");
        Require(Wind(beside,true)==0,"a fire keeps off the wind");
    }
    /// <summary>At least half of the lake stays whole, and no hand strikes where the ice shows nothing.</summary>
    static void Clear()
    {
        var v=Door("sword",true);
        var t=(LakeTrial)v.Challenge;
        t.Skip(2);
        for(int i=0;i<60*60 && t.Part==2;i++){
            v.Step(1f/60,default,false);v.Hero.ChangeHealth(9);
            float area=t.Holes.Count*MathF.PI*LakeTrial.HoleWide*LakeTrial.HoleWide*.7f;
            Require(area<.5f*(Arena.Right-Arena.Left)*(Arena.Bottom-LakeIce.Shore),"half of the lake stays whole");
        }
    }
    /// <summary>When she has bent down to the cracks, they are gone, also when a blade drove her off.</summary>
    static void Mended()
    {
        foreach(string weapon in new[]{"sword","sting"}){
            var v=Door(weapon,false);
            var t=(LakeTrial)v.Challenge;
            t.Skip(2);
            bool bent=false;int times=0;
            for(int i=0;i<60*120 && t.Part==2;i++){
                var pad=Footwork.Careful(v,t);
                v.Step(1f/60,pad.Move,false,attack:pad.Attack,aim:pad.Aim);v.Hero.ChangeHealth(9);
                bool now=t.Now==LakeTrial.Turn.Mend;
                if(bent && !now && t.Part==2){times++;Require(t.Holes.Count==0,"closed cracks are gone");}
                bent=now;
            }
            Require(times>0,"she closes the cracks");
        }
    }
    internal static void Run()
    {
        Mended();
        Shelter();
        Clear();
        Fair.Run();
    }
}
