using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics;

/// <summary>The Everroot's mind. It chooses among fair attacks, and it learns from how each one ends.</summary>
internal sealed partial class EverrootMind
{
    internal enum Head { Lane, Shot, Sprout, Grasp }
    // Choices of each head, in the order of the outputs.
    // Lane: quiet ground goes west or east. Shot: straight, ahead of a step west, ahead of a step east, or none.
    // Sprout: west or east. Grasp: under the feet, a step west, a step east.
    static readonly int[] first={0,2,6,8,11};
    internal const int Withhold=3;
    internal const int States=8,Traits=8,Hidden=24,Choices=11;
    const float Heat=.07f;
    /// <summary>Lessons are kept apart for a traveller in the west and in the east half of the room.</summary>
    internal const int Cells=Choices*2;
    /// <summary>The trained net. Only the training tool replaces it.</summary>
    internal static Mind Base=Mind.Read(States+Traits,Hidden,Choices,Born);

    internal sealed class Move { internal Head Head;internal int Pick;internal float[] Seen;internal float Expected;internal int Cell;internal Vector2 From; }
    /// <summary>For the training tool: receives every choice with its result.</summary>
    internal Action<Move,float> Sink;
    /// <summary>For the training tool: how often the tree tries a random choice.</summary>
    internal float Curiosity;
    /// <summary>For checks and training: remember nothing, or note habits but take no lessons.</summary>
    internal bool Asleep,Fixed;

    readonly Visit world;
    readonly RiverTrial trial;
    readonly int section;
    readonly Grudge grudge;
    readonly float[] habits;
    uint dice;
    internal Grudge Grudge=>grudge;
    /// <summary>The net that guesses. The practice room and the training tool can put in another one.</summary>
    internal Brain Brain=new Dense(Base);
    internal static int Output(Move move)=>first[(int)move.Head]+move.Pick;
    internal EverrootMind(Visit visit,RiverTrial river)
    {
        (world,trial)=(visit,river);
        section=visit.Current.Chapter;
        if(!visit.Progress.Grudges.TryGetValue("Everroot",out grudge))
            visit.Progress.Grudges["Everroot"]=grudge=Grudge.Fresh(Cells);
        habits=visit.Progress.Habits;
        dice=2166136261;
        Stir(visit.Progress.Deaths);
        foreach(var count in grudge.Lessons.Values)Stir(count);
        if(visit.Practice is not {} practice)return;
        if(practice.Brain!=null)Brain=practice.Brain;
        Curiosity=practice.Guesses?1:0;
        Asleep=!practice.Learns;
    }
    internal static void Validate(Visit.Journey journey)
    {
        if(!Habit.Valid(journey.Habits))throw new InvalidDataException("Invalid habits");
        if(journey.Grudges==null)throw new InvalidDataException("Invalid memory of a guardian");
        foreach(var (name,one) in journey.Grudges)
            if(name!="Everroot" || one==null || !one.Valid(Cells))throw new InvalidDataException("Invalid memory of a guardian");
    }
    // The dice take the traveller's own steps, so two fights differ and a replay of one fight does not.
    void Stir(int value){dice=(dice^(uint)value)*16777619;}
    float Roll(){dice^=dice<<13;dice^=dice>>17;dice^=dice<<5;return dice/4294967296f;}

    float[] Look()
    {
        var hero=world.Hero;
        var feet=hero.Feet;
        var x=new float[States+Traits];
        x[0]=(feet.X-240)/120;x[1]=(feet.Y-145)/60;x[2]=(trial.SafeX-242.5f)/112.5f;
        x[3]=hero.Hearts/hero.MaxHearts*2-1;x[4]=trial.Phase-1;x[5]=trial.Late?1:-1;
        x[6]=Vector2.Distance(feet,new(240,77))/80-1;x[7]=hero.Moving?MathF.Cos(hero.Facing*MathF.PI/4):0;
        Array.Copy(habits,0,x,States,Traits);
        return x;
    }
    internal Move Choose(Head head,Func<int,bool> allowed=null)
    {
        Stir((int)(world.Hero.Feet.X*64));Stir((int)(world.Hero.Feet.Y*64));Stir((int)head);
        var seen=Look();
        int from=first[(int)head],count=first[(int)head+1]-from;
        var weight=new float[count];
        var open=new bool[Choices];
        for(int i=0;i<count;i++)open[from+i]=allowed?.Invoke(i)!=false;
        var guess=Brain.Guess(seen,open);
        int Cell(int output)=>output*2+(world.Hero.Feet.X<240?0:1);
        float sum=0,best=float.MinValue;
        for(int i=0;i<count;i++)if(open[from+i])best=Math.Max(best,weight[i]=guess[from+i]+grudge.Shift(Cell(from+i)));
        bool wild=Curiosity>0 && Roll()<Curiosity;
        for(int i=0;i<count;i++)sum+=weight[i]=!open[from+i]?0:wild?1:MathF.Exp((weight[i]-best)/Heat);
        float roll=Roll()*sum;
        int pick=Array.FindLastIndex(weight,w=>w>0);
        for(int i=0;i<count;i++)if((roll-=weight[i])<0){pick=i;break;}
        Brain.Chose(from+pick,seen);
        return new(){Head=head,Pick=pick,Seen=seen,Expected=guess[from+pick],Cell=Cell(from+pick),From=world.Hero.Feet};
    }
    /// <summary>The attack is over. Harm is 1 for a blow, 0 for a miss, and -2 for a shot sent back, which holds the mouth open.</summary>
    internal void Result(Move move,float harm,float quick=0,bool guarded=false,bool cut=false)
    {
        if(move==null)return;
        Sink?.Invoke(move,harm);
        Brain.Ended(new(Output(move),move.Seen,harm,quick,guarded,cut,move.From,world.Hero.Feet,move.Head==Head.Shot && move.Pick==Withhold));
        // An attack never made teaches nothing.
        if(Asleep || move.Head==Head.Shot && move.Pick==Withhold)return;
        if(!Fixed)grudge.Learn(section,move.Cell,harm-move.Expected);
        float side=Math.Clamp((world.Hero.Feet.X-move.From.X)/24,-1,1);
        Note(Habit.Distance,Vector2.Distance(move.From,new(240,77))/80-1);
        switch(move.Head){
            case Head.Lane:Note(Habit.Quick,quick);Note(Habit.Home,Math.Clamp((move.From.X-240)/60,-1,1));break;
            case Head.Shot:Note(Habit.Guards,guarded?1:-1);if(!guarded)Note(Habit.DodgeSide,side);break;
            case Head.Sprout:Note(Habit.Cuts,cut?1:-1);break;
            case Head.Grasp:Note(Habit.StepSide,side);break;
        }
    }
    void Note(int habit,float value)=>Habit.Note(habits,habit,Math.Clamp(value,-1,1));
    /// <summary>The traveller drank with this share of life left.</summary>
    internal void Drank(float share){if(!Asleep)Note(Habit.Heals,share*2-1);}
}

public sealed partial class Visit
{
    partial void ValidateMinds()=>EverrootMind.Validate(Progress);
}
