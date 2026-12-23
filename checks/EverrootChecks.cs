using System;
using System.Linq;
using System.Numerics;
using System.Text.Json.Nodes;

/// <summary>The Everroot must be hard for a careless traveller and fair to a careful one.</summary>
static class EverrootChecks
{
    static void Require(bool ok,string message){if(!ok)throw new Exception("Everroot check: "+message);}
    static Visit Crown(string weapon,bool late)
    {
        var save=BlessingChecks.Crown();
        save["Items"][20]=weapon;
        if(weapon!="rusty-sword"){save["Items"][21]="shield";save["Progress"]["Traded"]=true;}
        var v=Visit.Resume(save.ToJsonString());
        if(late){v.Progress.Victories=new[]{"Aldren","Varkun"};v.EnterHall();}
        v.Hero.ChangeHealth(9);
        return v;
    }
    static (float Seconds,float Lost,int Deepest) Fight(string weapon,bool late,Action<Visit,RiverTrial> player)
    {
        var v=Crown(weapon,late);
        var t=(RiverTrial)v.Challenge;
        float lost=0;int phase=0;
        for(int i=0;i<60*240;i++){
            float before=v.Hero.Hearts;
            player(v,t);
            lost+=Math.Max(0,before-v.Hero.Hearts);
            // Keep the traveller alive, so the whole fight is measured.
            v.Hero.ChangeHealth(9);
            phase=Math.Max(phase,t.Phase);
            if(!t.Alive)return (i/60f,lost,phase);
        }
        return (240,lost,phase);
    }
    internal static void Run()
    {
        foreach(bool late in new[]{false,true})foreach(string weapon in new[]{"rusty-sword","sword"}){
            var (seconds,lost,deepest)=Fight(weapon,late,PeerProof.FaceEverroot);
            Require(lost<(weapon=="sword"?4:6),$"a careful traveller with the {weapon} loses {lost} hearts, late {late}");
            Require(deepest==2 && seconds is >25 and <200,$"{weapon} needs {seconds:F0} seconds and sees part {deepest+1}");
        }
        foreach(bool late in new[]{false,true}){
            var (seconds,lost,_)=Fight("sword",late,(v,t)=>{
                // Stand at the trunk and swing, as the old fight allowed.
                var way=new Vector2(240,102)-v.Feet;
                v.Step(1f/60,way.Length()>3?Vector2.Normalize(way):default,false,attack:v.Hero.SwingTime<=0,aim:-Vector2.UnitY);
            });
            Require(lost>=12,"standing still costs only "+lost);
        }
        Console.WriteLine("PASS the Everroot punishes a careless traveller and spares a careful one");
    }
}
