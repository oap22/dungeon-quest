using Godot;
using System;
using V=System.Numerics.Vector2;

// QUEST_LOOK="outdir castellan" draws the Castellan without the fight.
public partial class Room
{
    partial void CastellanLook(string folder,string save)
    {
        void Scene(string name,V hero,Action draw)
        {
            visit=Visit.Peek(save,"keep/6",hero,true);
            mill=null;titleActive=false;paused=false;clock=7;
            staged=()=>{ThroneHall();draw();};
            Render();
            var watch=System.Diagnostics.Stopwatch.StartNew();
            for(int i=0;i<10;i++)Render();
            GD.Print($"{name} {watch.Elapsed.TotalMilliseconds/10:F1} ms");
            frame.SavePng(System.IO.Path.Combine(folder,name+".png"));
        }
        V at=new(240,166),star=at-new V(0,StarHigh);
        void Orbit(float turn,Pose pose,float pull=0,bool hurt=false,string[] arms=null)
        {
            CastellanRing(star+new V(0,18),104,40,false);
            void Arms(bool near){int i=0;foreach(string arm in arms??new[]{"spear","axe","shield"}){float a=turn+i++*MathF.Tau/3;if(MathF.Sin(a)>0==near)DrawCastellanArm(arm,at+new V(104*MathF.Cos(a),40*MathF.Sin(a)),arm=="shield"?.12f*MathF.Sin(a):arm=="axe"?-1.4f:1.3f,StarHigh-18);}}
            Arms(false);DrawCastellan(at,1,pose,hurt);BlackStar(star,13,pull);CastellanRing(star+new V(0,18),104,40,true);Arms(true);
        }
        Scene("1-stands",new(240,236),()=>Orbit(.5f,new(2,Bestiary.Waits)));
        Scene("2-orders",new(330,236),()=>{Orbit(2.6f,new(10,Bestiary.Waits),0,false,new[]{"axe","shield"});DrawCastellanArm("spear",new(140,196),.16f,30);LineUp(new(196,205),new(470,248),6,.6f);});
        Scene("3-strikes",new(300,226),()=>{Orbit(2.6f,new(11,Bestiary.Waits),0,false,new[]{"spear","shield"});DrawCastellanArm("axe",new(286,222),.05f,14);});
        Scene("4-line",new(330,250),()=>{LineUp(new(240,176),new(438,262),13,.7f);DrawCastellan(at,1,new(10,Bestiary.Waits));BlackStar(star,14,.3f);int i=0;foreach(string arm in new[]{"spear","axe","shield"})DrawCastellanArm(arm,new V(284+i*58,196+i++*25),arm=="shield"?0:.41f,34);});
        Scene("5-stuck",new(250,240),()=>{Orbit(4.4f,new(1,Bestiary.Waits),0,false,Array.Empty<string>());StuckCastellanArm("spear",new(130,216),false);StuckCastellanArm("axe",new(350,226),true);StuckCastellanArm("shield",new(420,190),true);});
        Scene("6-pulls",new(300,236),()=>{Orbit(0,new(3,Bestiary.Draws),1,false,Array.Empty<string>());StarPull(star,190,.9f);DrawCastellanArm("spear",new(120,230),.2f,2,Bestiary.Broken);DrawCastellanArm("axe",new(380,240),2.8f,2,Bestiary.Broken);DrawCastellanArm("shield",new(420,190),.3f,2,Bestiary.Broken);});
        Scene("7-beaten",new(300,226),()=>{DrawCastellan(at,1,new(0,Bestiary.Empty));BlackStar(at-new V(0,46),4);});
        staged=null;
    }
}
