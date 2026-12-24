using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text.Json.Nodes;

/// <summary>Auren: he pays with pictures, the castle turns, and his younger selves never strike together.</summary>
static class AurenChecks
{
    /// <summary>A save before the door of the Dream Chamber.</summary>
    internal static JsonNode Dream()=>NerathChecks.Below("keep",15,Enumerable.Range(0,16).ToArray(),new[]{"Map","West key","East key","Rest","Dance","Seal","Iron circuit","Glass circuit","Star circuit","Reflection","Crossing","Seven lights","Rest at the seal"});
    static readonly string[] seven={"Aldren","Sylvaran","Varkun","Nerath","Azhar","Ylvara","Caelan"};
    internal static Visit Door(string weapon,bool late)=>BossFair.Open(Dream(),weapon,seven);
    internal static readonly BossFair Fair=new("Auren",Door,new[]{"Great Blow","Hand of Light","Falling Chairs","The Turn","Red Step","Bright Fall"},1.2f){Tell=t=>((MemoryTrial)t).Now.ToString()};
    static void Require(bool ok,string message){if(!ok)throw new Exception("Auren check: "+message);}
    /// <summary>Plays whole fights and looks at everything that must hold from the first moment to the last.</summary>
    static void Whole()
    {
        foreach(string weapon in new[]{"sword","sting","hammer"}){
            var v=Door(weapon,false);
            var t=(MemoryTrial)v.Challenge;
            t.Skip(1);
            var burned=new float[8];
            var landed=new Dictionary<MemoryTrial.Mark,float>();
            var blows=new HashSet<MemoryTrial.Mark>();
            int turned=0,floor=0;
            float now=0;
            for(;now<300 && t.Alive;now+=1f/60){
                var pad=Footwork.Careful(v,t);
                v.Step(1f/60,pad.Move,v.Line!="",attack:pad.Attack,guard:pad.Guard,aim:pad.Aim);v.Hero.ChangeHealth(9);
                for(int i=0;i<8;i++){Require(t.Burn[i]>=burned[i] || !t.Alive,$"picture {i} came back");burned[i]=t.Burn[i];}
                foreach(var one in t.Marks){
                    if(one.Kind==MemoryTrial.What.Blow)blows.Add(one);
                    if(!one.Down || one.By<0 || !landed.TryAdd(one,now))continue;
                    Require(landed.All(l=>l.Key==one || now-l.Value>MemoryTrial.Apart-.05f),"two younger kings strike together");
                }
                if(t.Now is MemoryTrial.Turn.Turning or MemoryTrial.Turn.Meadow)Require(t.Marks.TrueForAll(m=>m.Down),"a blow lands while the room turns");
                if(t.Floor!=floor){floor=t.Floor;turned++;}
                Require(v.Hero.Fight.Foes.Length==3,"the youngest one is nobody's enemy");
            }
            Require(!t.Alive,"the fight with "+weapon+" ends");
            Require(blows.Count<=3,$"he paid for {blows.Count} great blows with three pictures");
            Require(turned>=2 && t.Floor==0,"the castle turns, and it turns back");
            Require(t.ChildStep>=1,"he fell before the youngest one had asked");
        }
    }
    /// <summary>He falls to a swing. A flame or a poison that is left on him does not end him.</summary>
    static void Falls()
    {
        var v=Door("sword",true);
        var t=(MemoryTrial)v.Challenge;
        t.Skip(3);
        bool Until(float seconds,Func<bool> done)
        {
            for(int i=0;i<60*seconds && !done();i++){var pad=Footwork.Careful(v,t);v.Step(1f/60,pad.Move,v.Line!="",attack:pad.Attack,aim:pad.Aim);v.Hero.ChangeHealth(9);}
            return done();
        }
        Require(Until(120,()=>t.ChildStep>=1 && t.Open),"he opens after the youngest one has asked");
        var foe=v.Hero.Fight.Foes[0];
        foe.Life=.5f;foe.Poison=9;
        for(int i=0;i<60*2;i++)v.Step(1f/60,default,false);
        Require(foe.Life>0 && t.Alive,"poison does not end him");
        Require(Until(60,()=>!t.Alive) && v.Line!="" && v.Hero.Fight.Cleared,"a swing ends it, and he speaks");
        // The younger kings can go in any way. Poison ends them too, and the fight goes on.
        v=Door("sword",true);t=(MemoryTrial)v.Challenge;t.Skip(3);
        Require(Until(20,()=>t.Ages.All(a=>!a.Body.Below)),"the younger kings step out");
        foreach(var a in t.Ages)a.Body.Life=0;
        Require(Until(30,()=>t.ChildStep>=1),"the fight goes on when both younger kings are gone at once");
    }
    /// <summary>The false meadow ends when somebody shows the drawing, and also when nobody does.</summary>
    static void Meadow()
    {
        foreach(bool shows in new[]{true,false}){
            var v=Door("sword",true);
            var t=(MemoryTrial)v.Challenge;
            t.Skip(1);
            for(int i=0;i<60*150 && t.Now!=MemoryTrial.Turn.Meadow;i++){var pad=Footwork.Careful(v,t);v.Step(1f/60,pad.Move,v.Line!="",attack:pad.Attack,aim:pad.Aim);v.Hero.ChangeHealth(9);}
            Require(t.Now==MemoryTrial.Turn.Meadow && t.Peaceful,"the meadow comes after the first part");
            for(int i=0;i<60*20 && t.Now==MemoryTrial.Turn.Meadow;i++){
                bool there=shows && v.Line=="" && t.Prompt=="Show drawing";
                v.Step(1f/60,shows && !there?v.Steer(v.Feet,MemoryTrial.Drawing):default,there || v.Line!="");
            }
            Require(t.Now==MemoryTrial.Turn.Tip && t.Part==2,"the meadow ends, drawing shown: "+shows);
            Require(!shows || v.Line=="What drawing?","Pip does not know his drawing");
        }
    }
    internal static void Run()
    {
        Whole();
        Falls();
        Meadow();
        Fair.Run();
    }
}
