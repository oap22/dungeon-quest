using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

/// <summary>Who keeps the Forgotten Kingdom quiet.</summary>
internal static class CityFolk
{
    internal static readonly Dictionary<string,Func<Fiend[]>> Streets=new(){
        ["walls"]=()=>new Fiend[]{new Watchman(372,232,3),new Watchman(448,232,3)},
        ["market"]=()=>new Fiend[]{new BellRinger(410,190,3),new Watchman(350,216,3),new Watchman(470,216,3)},
        ["homes"]=()=>new Fiend[]{new UnseenHound(410,210,3)},
        ["sewers"]=()=>new Fiend[]{new UnseenHound(370,220,2.5f),new UnseenHound(450,290,2.5f)},
        ["barracks"]=()=>new Fiend[]{new Watchman(360,220,3),new Watchman(410,200,3),new Watchman(460,220,3)},
        ["library"]=()=>new Fiend[]{new Butler(410,200,5),new Watchman(470,220,3)},
        ["royal"]=()=>new Fiend[]{new Butler(410,190,5),new Watchman(350,216,3),new Watchman(470,216,3)}
    };
    internal static void Register()
    {
        foreach(var (area,pack) in Streets)Visit.Haunts.Add(area,new("Caelan",false,v=>new RoadHorde(v,1,pack())));
    }
    internal static Fiend[] Hall(string hall)=>hall=="Hall of Records"?
        new Fiend[]{new Watchman(170,100,3),new Watchman(310,100,3),new Butler(240,90,4)}:null;
    /// <summary>Every watchman turns to you.</summary>
    internal static void Alarm(Horde horde)
    {
        foreach(var one in horde.Pack.OfType<Watchman>())if(one.Awake<0)one.Awake=0;
    }
    /// <summary>The alarm, and two more of them if nobody is left to hear it.</summary>
    internal static void Call(Horde horde,Vector2 at)
    {
        Alarm(horde);
        if(horde.Pack.Exists(f=>f is Watchman && f.Body.Life>0) || horde.Pack.Count(f=>f is Watchman)>3)return;
        for(int d=-1;d<=1;d+=2)horde.Add(new Watchman(at.X,at.Y,2){Awake=0,Rest=1.2f,Body={Enemy=horde.Step(at,at+new Vector2(d*56,0))}});
    }
}

/// <summary>It stands on the inside of the door. When one of them turns, all of them turn.</summary>
internal sealed class Watchman(float x,float y,float life):Fiend("Watchman",x,y,life)
{
    bool turned;
    internal override float Sight=>62;
    internal override int Rank=>Awake>=0?1:0;
    internal override Timing Blow=>new(.95f,.14f,.95f);
    internal override Ground Cover=>new(global::Cover.Line,80,9);
    internal override bool Wants(float far)=>Awake>.5f && far<72;
    internal override void Wander(float far,float dt){if(Awake>.5f && far>56)Approach(48,dt);}
    internal override void Tick(float dt)
    {
        if(turned)return;
        turned=true;
        CityFolk.Alarm(Horde);
    }
}

/// <summary>You see prints, and a table with a cloth that moves. It growls before it jumps.</summary>
internal sealed class UnseenHound(float x,float y,float life):Fiend("Hound",x,y,life)
{
    /// <summary>The table that it waits under.</summary>
    internal readonly Vector2 Table=new(x,y);
    internal bool Under=true;
    internal readonly List<(Vector2 At,Vector2 Way,float Age)> Prints=new();
    internal override string Art=>Under?"Hound Table":Kind;
    // Dust shows the rest of it for a moment after a blow.
    internal override int Rank=>Body.Flash>0 || Open?1:0;
    internal override float Sight=>112;
    internal override Timing Blow=>new(1,.34f,1.15f);
    internal override Ground Cover=>new(global::Cover.Line,122,14);
    internal override bool Hidden=>Body.Attack<=0 || Warning;
    // It may be close, too: one who corners it gets no peace.
    internal override bool Wants(float far)=>far<108;
    internal override void Wander(float far,float dt)
    {
        if(Under)return;
        if(far<62)Walk(-Aim,82,dt);
        else if(far>98)Approach(82,dt);
        else Walk(new Vector2(-Aim.Y,Aim.X)*(Knows(Habit.StepSide)>=0?1:-1),70,dt);
    }
    internal override void Lunge(float dt){Under=false;Walk(Aim,Cover.Far/Blow.Strike,dt);}
    internal override void Tick(float dt)
    {
        for(int i=0;i<Prints.Count;i++)Prints[i]=Prints[i] with {Age=Prints[i].Age+dt};
        Prints.RemoveAll(p=>p.Age>1.6f);
        if(!Under && (Prints.Count==0 || Vector2.Distance(Prints[^1].At,Body.Enemy)>13)){
            var way=Prints.Count==0?Aim:Encounter.Unit(Body.Enemy-Prints[^1].At);
            Prints.Add((Body.Enemy+new Vector2(-way.Y,way.X)*(Prints.Count%2==0?4:-4),way,0));
        }
        // Someone who comes too close to the table sends it away first.
        if(Under && Gap.Length()<34)Under=false;
    }
    internal override bool Covers(Vector2 spot,float spare=0)=>base.Covers(spot,spare) && (spare>0 || Vector2.Distance(spot,Body.Enemy)<20);
    internal override (Vector2,Ground) Marked=>Charged(20);
}

/// <summary>It never hits. After the third ring, every watchman turns.</summary>
internal sealed class BellRinger(float x,float y,float life):Fiend("Bell Ringer",x,y,life)
{
    internal int Rings;
    bool rung;
    internal override int[] Choices=>Array.Empty<int>();
    internal override float Harm=>0;
    // A wall does not stop the sound.
    internal override bool Through=>true;
    internal override float Sight=>190;
    internal override bool Alone=>true;
    internal override Timing Blow=>new(1.3f,.2f,.6f);
    internal override Ground Cover=>new(global::Cover.None);
    // It hurries for someone who waits.
    internal override float Pause=>1.3f-.5f*Knows(Habit.Waits);
    internal override bool Wants(float far)=>Rings<3;
    internal override void Wander(float far,float dt){if(far<74)Walk(-Aim,38,dt);}
    internal override void Lunge(float dt)
    {
        if(rung)return;
        rung=true;
        if(++Rings==3)CityFolk.Call(Horde,Body.Enemy);
    }
    internal override void Over()=>rung=false;
}

/// <summary>He goes to the loudest thing in the room. He would like you to sit down.</summary>
internal sealed class Butler(float x,float y,float life):Fiend("Butler",x,y,life)
{
    /// <summary>How loud you are, from 0 to 1, and where he heard you last.</summary>
    internal float Noise;
    internal Vector2 Heard=new(x,y);
    /// <summary>Seconds that you still sit, and where the chair stands.</summary>
    internal float Seated;
    internal Vector2 Chair;
    float swing;
    internal override int[] Choices=>new[]{Wit.At,Wit.Late};
    internal override float Sight=>200;
    internal override Timing Blow=>new(.95f,.16f,1.2f);
    internal override Ground Cover=>new(global::Cover.Arc,42,.8f);
    internal override bool Wants(float far)=>Seated<=0 && Noise>.2f && far<38;
    internal override void Tick(float dt)
    {
        bool loud=Hero.SwingTime>swing;
        swing=Hero.SwingTime;
        Noise=Math.Clamp(Noise+(Hero.Moving?.9f:-.75f)*dt+(loud?.35f:0),0,1);
        if(Hero.Moving || loud)Heard=Hero.Feet;
        if(Seated<=0)return;
        Seated-=dt;
        Hero.PullTo(Chair,140*dt);
    }
    internal override void Wander(float far,float dt)
    {
        var way=Heard-Body.Enemy;
        if(way.Length()>26)Walk(Horde.Steer(Body.Enemy,Heard),(26+(62+12*Knows(Habit.Quick))*Noise)*(Seated>0?0:1),dt);
    }
    internal override Vector2 Seek()=>Vector2.Distance(Heard,Hero.Feet)<30?base.Seek():Heard;
    internal override void Landed(bool guarded)
    {
        if(guarded)return;
        Seated=1.2f;Chair=Hero.Feet;Noise=0;
        CityFolk.Call(Horde,Body.Enemy);
    }
}
