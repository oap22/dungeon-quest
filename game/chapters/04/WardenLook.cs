using Godot;
using System;
using V=System.Numerics.Vector2;

// QUEST_LOOK="outdir wardens" draws the Twin Wardens without the fight.
public partial class Room
{
    partial void WardenLook(string folder,string save)
    {
        void Scene(string name,V hero,Action draw)
        {
            visit=Visit.Peek(save,"gardens/6",hero,true);
            mill=null;titleActive=false;paused=false;clock=7;
            foreach(var foe in visit.Hero.Fight.Foes)foe.Life=1;
            staged=draw;
            Render();
            var watch=System.Diagnostics.Stopwatch.StartNew();
            for(int i=0;i<10;i++)Render();
            GD.Print($"{name} {watch.Elapsed.TotalMilliseconds/10:F1} ms");
            frame.SavePng(System.IO.Path.Combine(folder,name+".png"));
        }
        V a=new(170,138),b=new(312,140);
        Scene("0-stand",new(240,222),()=>{WardenShadow(a,b);DrawWarden("Aldric",a,1,new(2));DrawWarden("Lyra",b,-1,new(3));});
        V hero=new(330,196);
        Scene("1-charge",hero,()=>{WardenShadow(a,b,0,.7f);WardenLane(a,new(356,206),17,.8f,false);DrawWarden("Aldric",a,1,new(10));DrawWarden("Lyra",b,-1,new(1));});
        Scene("1-runs",new(320,222),()=>{WardenShadow(new(250,166),b,0,.5f);DrawWarden("Aldric",new(250,166),1,new(11));DrawWarden("Lyra",b,-1,new(6));});
        Scene("2-glance",new(180,206),()=>{WardenShadow(a,b,0,.7f);WardenLane(b,new(150,216),9,.8f,true);DrawWarden("Aldric",a,1,new(0));DrawWarden("Lyra",b,-1,new(10,Bestiary.Glances));});
        Scene("2-lunge",new(180,214),()=>{V go=new(222,184);WardenShadow(a,go,0,.5f);DrawWarden("Aldric",a,1,new(4));DrawWarden("Lyra",go,-1,new(11));});
        Scene("3-thin",new(240,222),()=>{WardenShadow(a,b,.95f,.25f);DrawWarden("Aldric",a,1,new(2));DrawWarden("Lyra",b,-1,new(3));});
        Scene("3-sinks",new(240,222),()=>{WardenShadow(a,b,1,0);DrawWarden("Aldric",a,1,new(2),.45f);DrawWarden("Lyra",b,-1,new(3),.45f);});
        Scene("4-crash",new(150,214),()=>{V l=new(286,160),k=new(246,158);WardenShadow(k,l,0,.4f);DrawWarden("Aldric",k,1,new(1,Bestiary.Dazed));DrawWarden("Lyra",l,-1,new(3,Bestiary.Dazed));Ring(l+new V(0,-24),36,"ffd25e");});
        Scene("5-lyra",new(170,214),()=>{WardenShadow(a,b,0,1);DrawWarden("Aldric",a,1,new(0,Bestiary.Fallen));DrawWarden("Lyra",b,-1,new(2,Bestiary.Alone));});
        Scene("5-aldric",new(170,214),()=>{WardenShadow(a,b,0,1);DrawWarden("Aldric",a,1,new(10,Bestiary.Alone));DrawWarden("Lyra",b,-1,new(0,Bestiary.Fallen));});
        staged=null;
    }
}
