using System;
using System.IO;
using V=System.Numerics.Vector2;

// QUEST_LOOK="outdir azhar" draws Azhar's three parts without the fight.
public partial class Room
{
    partial void AzharLook(string folder,string save)
    {
        void Scene(string name,V hero,Action draw)
        {
            visit=Visit.Peek(save,"tomb/5",hero,true);
            mill=null;titleActive=false;paused=false;clock=7;staged=draw;
            Render();
            var watch=System.Diagnostics.Stopwatch.StartNew();
            for(int i=0;i<10;i++)Render();
            Godot.GD.Print($"{name} {watch.Elapsed.TotalMilliseconds/10:F1} ms");
            frame.SavePng(Path.Combine(folder,name+".png"));
        }
        void Dead(int frame,V at,int side)=>Sorted(at.Y,()=>Pedestal("Mummy",new(frame),side,(int)at.X,(int)at.Y));
        // In the first part he is still inside the middle door.
        void Reader(int mode,float glow,V stone,bool holds=true)
        {
            RoyalLimb(DeepArms.Curve(new V[]{new(262,-90),new(258,-60),new(250,-40),new(243,-18),new(240,8),new(240,20)}),false,19,13);
            StampKing("Folded King Head",new(240,28),1,mode);
            if(!holds)return;
            KingArm(new(218,-20),new(178,46),stone+new V(-26,4));KingArm(new(262,-20),new(304,44),stone+new V(26,4));
            KingTablet(stone,glow);
            KingHand(stone+new V(-24,4),.1f,.7f);KingHand(stone+new V(24,4),3.04f,.7f);
        }
        Scene("0-hall",new(240,200),()=>TombFires());
        Scene("1-reads",new(236,226),()=>{TombFires();WallName(4,NameState.Broken,1);Reader(Bestiary.Reads,.2f,new(240,92));});
        Scene("1-name",new(250,226),()=>{TombFires();WallName(4,NameState.Blank);WallName(7,NameState.Lit);TombLight(1,.35f);Reader(Bestiary.Speaks,.7f,new(240,92));Dead(2,new(118,78),1);Dead(0,new(330,196),-1);});
        V foot=new(196,150),head=new(292,58);
        Scene("1-scrape",new(262,220),()=>{TombFires();Reader(Bestiary.Stares,0,default,false);BladeScrape(new(96,150),new(190,214),.9f);KingArm(new(218,-14),new(128,72),new(128,122));KingBlade(new(130,126),.62f,78,.2f);KingHand(new(128,122),.9f,1);});
        Scene("2-folds",new(250,232),()=>{TombFires();foreach(int i in new[]{4,7,15})WallName(i,NameState.Blank);
            FoldedKing(foot,head,Bestiary.Stares);KingArm(foot+new V(-20,-84),new(120,96),new(150,140));KingTablet(new(158,150),.1f);KingHand(new(146,142),.3f,.6f);
            KingArm(foot+new V(22,-84),new(262,112),new(306,142));KingBlade(new(306,144),1.0f,72);KingHand(new(306,142),1.2f,1);});
        Scene("2-doors",new(128,150),()=>{TombFires();foreach(int i in new[]{4,7,15})WallName(i,NameState.Blank);TombLight(3,1);TombLight(1,1);SwingWarning(3,.8f);SwingWarning(1,.8f);
            V f=new(286,164);FoldedKing(f,new(204,76),Bestiary.Stares);KingArm(f+new V(-20,-84),new(238,130),new(222,168));KingTablet(new(214,176),.1f);KingHand(new(226,170),2.8f,.6f);
            KingArm(f+new V(22,-84),new(376,70),TombDoors.Mouth(3)+new V(-4,14));KingHand(TombDoors.Mouth(3)+new V(-2,14),.2f,.3f);});
        Scene("2-through",new(206,204),()=>{TombFires();foreach(int i in new[]{4,7,15})WallName(i,NameState.Blank);TombLight(3,.8f);TombLight(1,1);
            BladeTrail(TombDoors.Feet[1],2.9f,.62f,TombDoors.Reach);
            V f=new(286,164);FoldedKing(f,new(204,76),Bestiary.Stares);KingArm(f+new V(-20,-84),new(238,130),new(222,168));KingTablet(new(214,176),.1f);KingHand(new(226,170),2.8f,.6f);
            KingArm(f+new V(22,-84),new(376,70),TombDoors.Mouth(3)+new V(4,14));
            KingArm(TombDoors.Mouth(1)+new V(0,-14),new(112,50),new(134,82));KingBlade(new(134,84),.55f,62,.4f);KingHand(new(134,82),.7f,1);});
        Scene("2-stuck",new(396,96),()=>{TombFires();foreach(int i in new[]{4,7,15})WallName(i,NameState.Blank);
            V f=new(286,164);FoldedKing(f,new(204,76),Bestiary.Bows);KingArm(f+new V(-20,-84),new(238,130),new(222,168));KingTablet(new(214,176),.1f);KingHand(new(226,170),2.8f,.6f);
            KingArm(f+new V(22,-84),new(376,70),TombDoors.Mouth(3)+new V(4,14),true);Ring(new(404,54),20,"ffd25e");});
        Scene("2-shadow",new(300,220),()=>{TombFires();KingShadow(4,1);});
        void Blank(int but){for(int i=0;i<TombDoors.Stones;i++)if(i!=but)WallName(i,NameState.Blank);}
        Scene("3-dark",new(24,82),()=>{TombFires(.4f);Blank(10);for(int i=1;i<6;i++)TombLight(i,1);DarkDoorWarning(0,.7f);
            V f=new(240,150);FoldedKing(f,new(322,64),Bestiary.Speaks);KingArm(f+new V(-20,-84),new(186,128),new(206,170));KingTablet(new(216,178),.6f);KingHand(new(204,172),.3f,.6f);KingArm(f+new V(22,-84),new(350,150),TombDoors.Mouth(5));});
        Scene("3-bows",new(214,214),()=>{TombFires(.4f);Blank(10);V f=new(286,150);FoldedKing(f,new(196,128),Bestiary.Reads);KingArm(f+new V(-20,-84),new(224,116),new(214,180));KingTablet(new(196,186),.5f);KingHand(new(214,184),2.9f,.6f);KingArm(f+new V(22,-84),new(344,122),new(336,172));KingBlade(new(336,174),1.3f,66);KingHand(new(336,172),1.3f,1);Ring(new(196,128),34,"ffd25e");});
        Scene("4-open",new(290,190),()=>{TombFires(.4f);Blank(10);WallName(10,NameState.Yours);LongFootprints();KingTablet(new(196,206),0);});
        staged=null;
    }
}
