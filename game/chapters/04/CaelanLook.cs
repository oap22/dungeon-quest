using System;
using System.Collections.Generic;
using System.IO;
using V=System.Numerics.Vector2;

// QUEST_LOOK="outdir caelan" draws Sir Caelan's three parts without the fight.
public partial class Room
{
    partial void CaelanLook(string folder,string save)
    {
        void Scene(string name,V hero,Action draw,Action over=null)
        {
            visit=Visit.Peek(save,"gardens/9",hero,true);
            mill=null;titleActive=false;paused=false;clock=7;
            staged=()=>{draw();if(over!=null)nearer.Add(over);};
            Render();
            var watch=System.Diagnostics.Stopwatch.StartNew();
            for(int i=0;i<10;i++)Render();
            Godot.GD.Print($"{name} {watch.Elapsed.TotalMilliseconds/10:F1} ms");
            frame.SavePng(Path.Combine(folder,name+".png"));
        }
        void Candles(float gust,params int[] lit){for(int i=0;i<6;i++)DinnerCandle(i,Array.IndexOf(lit,i)>=0?1:0,gust);}
        void Dark(float amount,V hero,params int[] lit)
        {
            var all=new List<(V,float,float)>{(hero-new V(0,12),58,.72f)};
            foreach(int i in lit)all.Add((SetTables.Candles[i]+new V(0,8),SetTables.Light,1));
            CandleDark(amount,all.ToArray());
        }
        int[] six={0,1,2,3,4,5};
        V at=new(240,132);
        Scene("0-hall",new(240,232),()=>{Candles(0,six);DinnerSteam();},()=>Dark(.45f,new(240,232),six));
        V me=new(206,214);
        void Part1(string name,V hero,V he,int side,Pose pose,Action more=null,Action last=null)=>Scene(name,hero,()=>{Candles(0,six);DinnerSteam();more?.Invoke();DrawCaelan(he,side,pose);},()=>{Dark(.45f,hero,six);last?.Invoke();SwordEdge(he,side,pose);});
        Part1("1-stands",me,at,-1,new(2,Bestiary.Guarded));
        Part1("1-raises",new(204,176),new(250,170),-1,new(10,Bestiary.Unguarded));
        Part1("1-swings",new(196,186),new(238,174),-1,new(11,Bestiary.Unguarded));
        Part1("1-noise",new(122,132),new(292,166),-1,new(1,Bestiary.Listens),()=>BrokenPlate(2,.5f),()=>NoiseRings(SetTables.Plates[2],.55f));
        Part1("1-hush",new(122,140),new(214,160),-1,new(3,Bestiary.Hurries),()=>BrokenPlate(2,1),()=>NoiseRings(SetTables.Plates[2],.9f));
        int[] three={0,3,5};
        V he=new(320,118);
        Scene("2-snuffs",new(262,212),()=>{Candles(0,0,2,3,5);DinnerSteam();DrawCaelan(he,1,new(2,Bestiary.Snuffs));Ring(he+new V(0,-28),34,"ffd25e");},()=>{Dark(.8f,new(262,212),0,2,3,5);SwordEdge(he,1,new(2,Bestiary.Snuffs));});
        V waits=new(206,150);
        Scene("2-smoke",new(290,206),()=>{Candles(0,three);DinnerSteam();CandleSmoke(2,-1,.35f);DrawCaelan(waits,1,new(9,Bestiary.Unguarded));},()=>{Dark(.86f,new(290,206),three);CandleSmoke(2,-1,.35f);WaitingEdge(waits,1,new(9,Bestiary.Unguarded));});
        Scene("3-last",new(170,190),()=>{Candles(0,1);DrawCaelan(new(226,176),-1,new(10,Bestiary.Unguarded));},()=>{Dark(.93f,new(170,190),1);WaitingEdge(new(226,176),-1,new(10,Bestiary.Unguarded));SwordEdge(new(226,176),-1,new(10,Bestiary.Unguarded),1);});
        Scene("3-looks",new(150,186),()=>{Candles(0,1);DinnerSteam();DrawCaelan(new(206,164),-1,new(0,Bestiary.Listens));Ring(new(206,136),34,"ffd25e");},()=>{Dark(.93f,new(150,186),1);WaitingEdge(new(206,164),-1,new(0,Bestiary.Listens));});
        Scene("4-kindles",new(200,196),()=>{Candles(0);DrawCaelan(new(166,122),-1,new(1,Bestiary.Kindles));},()=>{CandleDark(.93f,(new V(200,184),58,.72f),(new V(116,74),72,1));DinnerCandle(1,.55f);WaitingEdge(new(166,122),-1,new(1,Bestiary.Kindles));});
        Scene("4-falls",new(204,206),()=>{Candles(0);CandleSmoke(1,1,.3f);DrawCaelan(new(250,166),-1,new(0,Bestiary.Kneels));},()=>{Dark(.9f,new(204,206));CandleSmoke(1,1,.3f);WaitingEdge(new(250,166),-1,new(0,Bestiary.Kneels));});
        staged=null;
    }
}
