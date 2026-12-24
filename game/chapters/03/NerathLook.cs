using System;
using System.IO;
using V=System.Numerics.Vector2;

// QUEST_LOOK="outdir nerath" draws Nerath's three parts without the fight.
public partial class Room
{
    partial void NerathLook(string folder,string save)
    {
        void Scene(string name,V hero,bool front,Action draw,Action over=null)
        {
            visit=Visit.Peek(save,"undertow/5",hero,true);
            mill=null;titleActive=false;paused=false;clock=7;
            // Fog and light lie over the traveller as well.
            staged=()=>{draw();if(over!=null)nearer.Add(over);};
            Render();
            var watch=System.Diagnostics.Stopwatch.StartNew();
            for(int i=0;i<10;i++)Render();
            Godot.GD.Print($"{name} {watch.Elapsed.TotalMilliseconds/10:F1} ms");
            frame.SavePng(Path.Combine(folder,name+".png"));
            _=front;
        }
        void Arms(params (int Arm,V Tip,float Lift,ArmLook Look)[] all){foreach(var one in all)PressArm(one.Arm,one.Tip,one.Lift,one.Look);}
        V Rest(int i,float breath=0)=>DeepArms.Rests[i]-new V(0,3+6*breath);
        const ArmLook whole=ArmLook.Whole,spent=ArmLook.Spent;
        V high=new(240,4),low=new(240,30),near=new(240,62);
        Scene("1-arms",new(240,232),true,()=>{GreyChest(.2f,false);ChestAir(1);Arms((0,Rest(0),0,whole),(1,Rest(1),0,whole),(2,Rest(2),0,whole),(3,Rest(3),0,whole),(4,Rest(4),0,whole),(5,Rest(5),0,whole));},()=>DeepFog(.45f,78));
        V at=new(214,226);
        Scene("1-raise",at,true,()=>{GreyChest(1,false);ChestAir(-1);PressWarning(at,.8f);Arms((0,Rest(0,1),0,whole),(1,Rest(1,1),0,whole),(2,Rest(2,1),0,whole),(3,Rest(3,1),0,whole),(5,Rest(5,1),0,whole),(4,at,1,whole));},()=>DeepFog(.4f,72));
        Scene("1-press",new(276,226),true,()=>{GreyChest(.1f,false);ChestAir(1);Arms((0,Rest(0),0,whole),(1,Rest(1),0,whole),(2,Rest(2),0,whole),(3,Rest(3),0,whole),(5,Rest(5),0,whole),(4,at,0,spent));PressBurst(at,.35f);},()=>DeepFog(.4f,72));
        const float line=214;
        Scene("1-clear",new(300,214),true,()=>{GreyChest(.6f,false);Arms((0,Rest(0),0,whole),(1,Rest(1),0,whole),(2,Rest(2),0,whole),(3,Rest(3),0,whole));SweepWarning(line,.7f);},()=>DeepFog(.62f,72,(x,y)=>SweepClear(y,line,.7f)));
        Scene("1-sweep",new(330,176),true,()=>{GreyChest(.2f,false);Arms((0,Rest(0),0,whole),(1,Rest(1),0,whole),(2,Rest(2),0,whole),(3,Rest(3),0,whole));DeepArm(DeepArms.Across(-1,line,.8f,clock),1);},()=>DeepFog(.45f,72,(x,y)=>SweepClear(y,line,1)));
        void Six(float breath){for(int i=0;i<6;i++)PressArm(i,Rest(i,breath),0);}
        Scene("2-face",new(240,240),true,()=>{GreyChest(.5f,false);NerathFace(low,Bestiary.OnChest);ChestAir(.7f);Six(.5f);},()=>DeepFog(.22f,-60));
        Scene("2-held",new(240,240),true,()=>{GreyChest(1,true);NerathFace(low,Bestiary.OnYou);Six(1);},()=>{DeepFog(.18f,-60,still:true);HeldBreath(low,new(240,240),1);});
        Scene("2-out",new(214,232),true,()=>{GreyChest(0,false);NerathFace(high,Bestiary.OnChest);ChestAir(1);for(int i=0;i<6;i++)PressArm(i,Rest(i),0,i<4?whole:spent);},()=>DeepFog(.35f,-50));
        Scene("2-ink",new(300,236),true,()=>{GreyChest(.4f,false);NerathFace(low,Bestiary.Blind);Six(.4f);DeepInk(new(150,232),46,1.1f);DeepInk(new(388,216),40,.85f);},()=>DeepFog(.22f,-60));
        Scene("3-feelers",new(250,222),true,()=>{GreyChest(.7f,false);NerathFace(near,Bestiary.Spread);BeakWarning(new(240,190),.8f);Arms((4,Rest(4),0,whole),(5,Rest(5),0,whole));},()=>DeepFog(.2f,-70));
        Scene("3-bite",new(312,214),true,()=>{GreyChest(.2f,false);Arms((4,Rest(4),0,whole),(5,Rest(5),0,whole));NerathFace(new(240,104),Bestiary.Bite);PressBurst(new(240,196),.3f);},()=>DeepFog(.2f,-70));
        Scene("4-lost",new(240,240),true,()=>{GreyChest(1,true);NerathFace(new(240,58),Bestiary.Lost);Arms((4,new(150,236),0,ArmLook.Pale),(5,new(336,232),0,ArmLook.Pale));});
        staged=null;
    }
}
