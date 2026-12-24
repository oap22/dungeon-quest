using System;
using System.Linq;
using System.Numerics;
using System.Text.Json.Nodes;

/// <summary>Azhar: names that walk, one swing through two doors, and the wall that goes blank.</summary>
static class AzharChecks
{
    /// <summary>A save before the door of the last room of the tomb.</summary>
    internal static JsonNode Tomb()=>NerathChecks.Below("tomb",5,new[]{0,1,2,3,4,5},new[]{"Map","Sunmirror","Open Cistern","Glyph of Seven"},"sunmirror","crescent");
    internal static Visit Door(string weapon,bool late)=>BossFair.Open(Tomb(),weapon,late?new[]{"Aldren","Sylvaran","Varkun","Nerath","Ylvara"}:new[]{"Aldren","Sylvaran","Varkun"});
    internal static readonly BossFair Fair=new("Azhar",Door,new[]{"Name","Long Swing","Two Doors","Door Step","All Doors"},1.1f){Tell=t=>((TombTrial)t).Now.ToString(),Shortest=30};
    static void Require(bool ok,string message){if(!ok)throw new Exception("Azhar check: "+message);}
    /// <summary>Stands still until he reads a name aloud.</summary>
    static (Visit,TombTrial) Named()
    {
        var v=Door("sword",false);
        var t=(TombTrial)v.Challenge;
        for(int i=0;i<60*20 && !t.Court.Any(d=>d.Coming);i++){v.Step(1f/60,default,false);v.Hero.ChangeHealth(9);}
        Require(t.Court.Any(d=>d.Coming),"he reads a name");
        return (v,t);
    }
    static void Stones()
    {
        // A blade breaks a glowing stone, and nobody comes out.
        var (v,t)=Named();
        var one=t.Court.First(d=>d.Coming);
        int stone=one.Stone;
        v.Hero.EnterEncounter(v.Hero.Fight,one.Name.Enemy+new Vector2(0,16),6);
        for(int i=0;i<30 && t.Wall[stone]==0;i++)v.Step(1f/60,default,false,attack:i==0,aim:-Vector2.UnitY);
        Require(t.Wall[stone]==2 && one.Free,"a blade breaks a glowing stone");
        for(int i=0;i<90;i++)v.Step(1f/60,default,false);
        Require(!one.Walks,"the dead one stays away");
        // The light of the Sunmirror does it from any fire.
        (v,t)=Named();
        one=t.Court.First(d=>d.Coming);
        Require(t.Prompt=="","the mirror needs light");
        v.Hero.EnterEncounter(v.Hero.Fight,new(TombTrial.Fires[0],70),6);
        Require(t.Prompt=="Sunmirror" && t.Use() && one.Free,"the Sunmirror breaks a glowing stone");
    }
    internal static void Run()
    {
        Stones();
        Fair.Run();
    }
}
