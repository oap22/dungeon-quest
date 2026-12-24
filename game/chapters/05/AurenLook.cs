using System;
using System.IO;
using V=System.Numerics.Vector2;

// QUEST_LOOK="outdir auren" draws Auren's three parts without the fight.
public partial class Room
{
    partial void AurenLook(string folder,string save)
    {
        void Scene(string name,V hero,Action draw,Action over=null)
        {
            visit=Visit.Peek(save,"keep/15",hero,true);
            mill=null;titleActive=false;paused=false;clock=7;
            staged=()=>{draw();if(over!=null)nearer.Add(over);};
            Render();
            var watch=System.Diagnostics.Stopwatch.StartNew();
            for(int i=0;i<10;i++)Render();
            Godot.GD.Print($"{name} {watch.Elapsed.TotalMilliseconds/10:F1} ms");
            frame.SavePng(Path.Combine(folder,name+".png"));
        }
        Memory[] order={Memory.Mother,Memory.Blow,Memory.Armour,Memory.Turn,Memory.Hand,Memory.Red,Memory.Crown,Memory.Child};
        // Burn holds how far each picture has gone.
        void Walls(bool over,params (int Index,float Burn)[] burn)
        {
            for(int i=0;i<8;i++){float b=0;foreach(var one in burn)if(one.Index==i)b=one.Burn;MemoryPicture(MemoryRoom.Picture(i),order[i],b,over);}
        }
        // The body and both arms. Hands are places on the screen.
        void King(V at,Pose pose,V left,V right,float fire=0,float spread=.3f,bool rightFire=false)
        {
            float bow=pose.Rank==Bestiary.Forgets?9:pose.Rank==Bestiary.Clings?6:0;
            V a=at+new V(-20,-68+bow),b=at+new V(20,-68+bow);
            V Elbow(V s,V h,int d)=>(s+h)*.5f+new V(d*8,11);
            AurenArm(b,Elbow(b,right,1),right,spread,rightFire?fire:0);
            Figure("Auren",at,1,pose);
            AurenArm(a,Elbow(a,left,-1),left,spread,rightFire?0:fire);
        }
        Scene("0-hall",new(240,232),()=>{MemoryFloor(0);Walls(false);Figure("Old Throne",new(240,92),1,new(0));MemoryLamp(0);});
        V k=new(206,150);
        Scene("1-stands",new(262,232),()=>{MemoryFloor(0);Walls(false);MemoryLamp(.05f);King(k,new(2),k+new V(-44,-24),k+new V(46,-30));});
        V pays=new(90,140);
        Scene("1-pays",new(150,212),()=>{MemoryFloor(0);Walls(false,(1,.5f));MemoryLamp(0);King(pays,new(2,Bestiary.Remembers),new(46,38),pays+new V(44,-26),1);Ring(pays+new V(0,-50),42,"ffd25e");});
        V aim=new(196,216);
        Scene("1-blow",new(196,222),()=>{MemoryFloor(0);Walls(false,(1,1));MemoryLamp(0);GreatBlow(aim,.85f);King(new(290,150),new(10),new(262,38),new(322,40),1,.4f);});
        Scene("1-struck",new(300,226),()=>{MemoryFloor(0);Walls(false,(1,1));MemoryLamp(0);King(new(290,150),new(11),new(236,150),new(330,140),.5f);GreatBlow(aim,1.25f);});
        V hand=new(270,112),way=V.Normalize(new V(100,232)-hand);
        Scene("1-hand",new(148,196),()=>{MemoryFloor(0);Walls(false,(1,1),(4,1));MemoryLamp(0);King(new(320,164),new(11),hand,new(366,136),1,.06f);HandOfLight(hand,way,1.2f);});
        Scene("2-warning",new(240,214),()=>{MemoryFloor(0,.07f);Walls(false,(1,1),(3,.6f),(4,1));TurnWarning(1,.8f);MemoryLamp(1.0f);King(new(188,150),new(9,Bestiary.Remembers),new(150,44),new(234,122),1);});
        Scene("2-turns",new(300,200),()=>{MemoryFloor(0,.62f);MemoryLamp(-.62f);King(new(180,150),new(2,Bestiary.Clings),new(150,60),new(214,64));});
        Scene("2-side",new(222,216),()=>{MemoryFloor(1);Walls(false,(1,1),(3,1),(4,1));MemoryLamp(-.12f);FallingChair(new(150,196),.86f);FallingChair(new(330,226),1.3f);FallingChair(new(400,150),.55f);
            Figure("Old Throne",new(256,140),1,new(0));King(new(238,146),new(1,Bestiary.Clings),new(226,96),new(284,92));Ring(new(236,96),40,"ffd25e");});
        Scene("2-ceiling",new(150,220),()=>{MemoryFloor(2);Walls(true,(1,1),(3,1),(4,1));MemoryLamp(3.04f,new(240,170));King(new(330,160),new(2),new(288,130),new(376,130));});
        var red=MemoryRoom.Picture(5);
        Scene("3-steps",new(240,230),()=>{MemoryFloor(0);Walls(false,(0,1),(1,1),(3,1),(4,1));MemoryLamp(0);StepsOut("Auren Red",red,new(380,120),-1,.5f);StepsOut("Auren Bright",MemoryRoom.Picture(2),new(110,120),1,.85f);King(new(240,150),new(2),new(196,120),new(284,120));});
        Scene("3-two",new(224,206),()=>{MemoryFloor(0);Walls(false,(0,1),(1,1),(2,1),(3,1),(4,1),(5,1));MemoryLamp(0);King(new(240,124),new(2),new(196,98),new(286,98));Figure("Auren Bright",new(164,214),1,new(10));Figure("Auren Red",new(300,206),-1,new(11));Figure("Auren Child",new(438,196),-1,new(1,1));});
        Scene("3-forgets",new(300,200),()=>{MemoryFloor(0);Walls(false,(0,1),(1,1),(2,1),(3,1),(4,1),(5,1));MemoryLamp(0);V at=new(224,158);King(at,new(2,Bestiary.Forgets),at+new V(-20,-72),at+new V(20,-72),0,.2f);Ring(at+new V(0,-44),46,"ffd25e");Figure("Auren Child",new(420,206),-1,new(1,0));});
        Scene("4-asks",new(280,206),()=>{MemoryFloor(0);for(int i=0;i<8;i++)MemoryPicture(MemoryRoom.Picture(i),i==7?Memory.You:Memory.Mother,i==7?0:1);MemoryLamp(0);Figure("Old Throne",new(240,92),1,new(0));Figure("Empty Robe",new(206,158),1,new(0));Figure("Auren Child",new(316,190),-1,new(1,1));});
        staged=null;
    }
}
