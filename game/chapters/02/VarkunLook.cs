using System;
using System.Collections.Generic;
using System.IO;
using V=System.Numerics.Vector2;

// QUEST_LOOK="outdir varkun" draws Varkun's three parts without the fight.
public partial class Room
{
    partial void VarkunLook(string folder,string save)
    {
        void Scene(string name,V hero,bool done,Action draw)
        {
            visit=Visit.Peek(save,"mines/6",hero,true);
            mill=null;titleActive=false;paused=false;clock=7;staged=draw;
            Render();
            var watch=System.Diagnostics.Stopwatch.StartNew();
            for(int i=0;i<10;i++)Render();
            Godot.GD.Print($"{name} {watch.Elapsed.TotalMilliseconds/10:F1} ms");
            frame.SavePng(Path.Combine(folder,name+".png"));
        }
        // Lights sit on the ring at fixed turns.
        List<StarLight> Lights(float[] shut,params (float Turn,Swallowed State)[] all)
        {
            var made=new List<StarLight>();
            foreach(var one in all)made.Add(new(HeartRing.At(one.Turn,shut),one.State));
            return made;
        }
        const Swallowed cold=Swallowed.Cold,warm=Swallowed.Warm,gone=Swallowed.Gone;
        void Hall(float beat,float heat,float power,Func<V,float> lit=null){StarSky(lit);HeartLight(beat,power);StarHeart(beat,power);StarForges(heat);}
        Scene("0-hall",new(240,200),false,()=>Hall(.6f,1,1));

        V from=new(-60,60),to=new(560,262);
        Scene("1-lane",new(262,182),false,()=>{Hall(.2f,1,1,p=>DiveDark(p,from,to,.8f));DiveWarning(from,to,.8f);});
        Scene("1-dive",new(300,226),false,()=>{
            Hall(.2f,1,1,p=>DiveDark(p,from,to,1));
            var way=V.Normalize(to-from);var side=new V(-way.Y,way.X);
            var line=new List<V>();
            for(int i=0;i<190;i++)line.Add(from+way*(420-i*3)+side*(9*MathF.Sin(i*.075f)*MathF.Min(1,i/25f)));
            StarBody(line,.16f,0,new[]{new StarLight(line[62],warm),new StarLight(line[104],cold),new StarLight(line[34],cold)},110);
            StarHead(line[0],1,MathF.Atan2(way.Y,way.X),Bestiary.Shut);
        });
        var loose=new float[4];
        var squeeze=new[]{0,.0f,0,1f};
        Scene("2-ring",new(230,206),false,()=>{Hall(1,1,1);StarRing(new(424,18),-1,.17f,Bestiary.Shut,1,0,loose,Lights(loose,(.3f,cold),(.42f,cold),(.56f,cold),(.7f,cold),(.82f,cold),(.93f,cold)));});
        Scene("2-frost",new(150,190),false,()=>{Hall(.4f,1,1);SqueezeWarning(squeeze,.8f);StarRing(new(424,18),-1,.17f,Bestiary.Watching,1,0,loose,Lights(loose,(.3f,cold),(.42f,cold),(.56f,cold),(.7f,cold),(.82f,gone),(.93f,cold)));});
        Scene("2-squeeze",new(170,190),false,()=>{Hall(1,1,1);StarRing(new(420,24),-1,.34f,Bestiary.Biting,1,0,squeeze,Lights(squeeze,(.3f,cold),(.42f,cold),(.56f,cold),(.69f,warm),(.78f,warm),(.93f,cold)));});
        V head=new(392,58);float dip=.51f;
        Scene("3-drink",new(116,232),false,()=>{Hall(.3f,.25f,.6f,p=>.6f);StarRing(head,-1,dip,Bestiary.Drinking,1,.75f,loose,Lights(loose,(.3f,cold),(.42f,gone),(.56f,cold),(.7f,gone),(.82f,gone),(.93f,cold)));DrinkSparks(StarMouth(head,-1,dip),1);});
        Scene("3-breath",new(118,232),false,()=>{Hall(.3f,0,.6f,p=>.6f);StarRing(head,-1,dip,Bestiary.Freezing,1,.95f,loose,Lights(loose,(.3f,cold),(.42f,gone),(.56f,cold),(.7f,gone),(.82f,gone),(.93f,gone)));ColdBreath(StarMouth(head,-1,dip),new(140,210),1.3f);});
        Scene("3-warn",new(240,216),false,()=>{Hall(.3f,0,.6f,p=>.6f);ColdBreath(StarMouth(head,-1,dip),new(140,210),.85f);StarRing(head,-1,dip,Bestiary.Freezing,1,.95f,loose,Lights(loose,(.3f,cold),(.42f,gone),(.56f,cold)));});
        // He lets go. Every star that he drank is back in the sky.
        Scene("4-beaten",new(214,222),true,()=>{Hall(1,1,1);StarRing(new(352,168),-1,.17f,Bestiary.Slack,.5f,.12f,loose,Lights(loose,(.3f,gone),(.42f,gone),(.56f,gone),(.7f,gone),(.82f,gone),(.93f,gone)));});
        Scene("5-blink",new(214,222),true,()=>{StarSky(null,.5f);HeartLight(1);StarHeart(1);StarForges(1);});
        staged=null;
    }
}
