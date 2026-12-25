using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;

/// <summary>What one kind of foe can choose, and how much it sees when it chooses.</summary>
/// <param name="Name">The key of its memory in the save.</param>
/// <param name="Folder">Its models are in game/models/(folder).</param>
/// <param name="States">How many numbers the fight gives. The shared habits follow them.</param>
/// <param name="Heads">The questions it answers, each with its number of answers.</param>
internal sealed record MindPlan(string Name,string Folder,int States,params (string Name,int Answers)[] Heads)
{
    /// <summary>The only habits that this foe sees, or null for all of them.</summary>
    internal int[] Knows {get;init;}
    /// <summary>This foe follows its net and its lessons more closely: it seldom takes an answer that looks worse, and a lesson counts only as far as it differs from the other lessons about the same question.</summary>
    internal bool Sharp {get;init;}
    /// <summary>Every foe that thinks. Each chapter adds its own.</summary>
    internal static readonly Dictionary<string,MindPlan> All=new();
    /// <param name="enemy">The enemy name of its hall. The practice room offers its models there.</param>
    internal void Register(string enemy)
    {
        All.Add(Name,this);
        PracticeRoom.Learners.Add(enemy,new(Name,Inputs,Outputs,Cells,Load("standard")?.About ?? Learner.Blank));
    }
    internal int Inputs=>States+Habit.Count;
    internal int Outputs=>Heads.Sum(head=>head.Answers);
    /// <summary>Lessons are kept apart for a traveller in the west and in the east half of the room.</summary>
    internal int Cells=>Outputs*2;
    internal int First(int head)=>Heads.Take(head).Sum(h=>h.Answers);
    Brain standard;
    /// <summary>The model that the story uses: the most trained level of standard.json. Without a file every answer looks equally good.</summary>
    internal Brain Standard
    {
        get => standard ??= Load("standard") is {} file?file.Levels[^1].Brain:new Dense(new Mind(Inputs,8,Outputs));
        set => standard=value;
    }
    internal BrainFile Load(string model)
    {
        using var stream=typeof(MindPlan).Assembly.GetManifestResourceStream($"models/{Folder}/{model}.json");
        if(stream==null)return null;
        var file=BrainFile.Read(new StreamReader(stream).ReadToEnd());
        return file.Inputs==Inputs && file.Outputs==Outputs?file:throw new InvalidDataException($"The model {Folder}/{model} does not fit its foe");
    }
}

/// <summary>A foe that chooses among fair attacks and learns from how each one ends. The fight itself keeps every choice fair.</summary>
internal sealed class FoeMind
{
    /// <summary>How often it takes a choice that looks a little worse. The training tool measures other values.</summary>
    internal static float Heat=.07f;
    /// <summary>The same for a foe whose plan is Sharp.</summary>
    internal static float SharpHeat=.02f;
    /// <summary>A sharp foe still takes each allowed answer at least so often, so that nobody can count on never seeing one.</summary>
    internal static float Least=.04f;
    /// <summary>For the training tool: every foe chooses sharply, or none does, whatever its plan says.</summary>
    internal static bool? AllSharp;
    internal sealed class Move { internal int Head,Pick,Output,Cell;internal float[] Seen;internal float Expected,At;internal Vector2 From; }
    /// <summary>For the training tool: receives every choice with its result.</summary>
    internal Action<Move,float> Sink;
    /// <summary>For the training tool: how often the foe tries a random choice.</summary>
    internal float Curiosity;
    /// <summary>For checks and training: remember nothing, or note habits but take no lessons.</summary>
    internal bool Asleep,Fixed;
    internal Brain Brain;
    internal readonly MindPlan Plan;
    internal readonly Grudge Grudge;
    readonly Visit world;
    readonly Func<float[]> look;
    readonly int section;
    readonly float[] habits;
    uint dice=2166136261;
    // When the last aimed attack began that the traveller stood through, or below 0.
    float stood=-1;

    internal FoeMind(Visit visit,MindPlan plan,Func<float[]> look)
    {
        (world,Plan,this.look)=(visit,plan,look);
        section=visit.Current?.Chapter ?? 1;
        if(!visit.Progress.Grudges.TryGetValue(plan.Name,out Grudge))
            visit.Progress.Grudges[plan.Name]=Grudge=Grudge.Fresh(plan.Cells);
        habits=visit.Progress.Habits;
        Stir(visit.Progress.Deaths);
        foreach(int count in Grudge.Lessons.Values)Stir(count);
        // The practice room brings its own copy, with what it remembers, and saves that same one after the fight.
        Brain=visit.Practice?.Brain ?? plan.Standard.Fresh();
        if(visit.Practice is not {} practice){
            // Another kind of net may have written this. Then it starts fresh. The length says nothing: some memories grow.
            if(visit.Progress.Recalled.TryGetValue(plan.Name,out var kept))Brain.Recall(kept);
            return;
        }
        Curiosity=practice.Guesses?1:0;
        Asleep=!practice.Learns;
    }
    // The dice take the traveller's own steps, so two fights differ and a replay of one fight does not.
    void Stir(int value){dice=(dice^(uint)value)*16777619;if(dice==0)dice=1;}
    internal float Roll(){dice^=dice<<13;dice^=dice>>17;dice^=dice<<5;return dice/4294967296f;}
    internal float Knows(int habit)=>habits[habit];

    internal Move Choose(int head,Func<int,bool> allowed=null)
    {
        var feet=world.Hero.Feet;
        Stir((int)(feet.X*64));Stir((int)(feet.Y*64));Stir(head);
        var state=look();
        if(state.Length!=Plan.States)throw new InvalidOperationException(Plan.Name+" sees another number of things than its plan says");
        var seen=state.Concat(habits.Select((h,i)=>Plan.Knows==null || Array.IndexOf(Plan.Knows,i)>=0?h:0)).ToArray();
        // Every boss calls this question Lead, and its first answer is always the feet. To aim beside someone is a guess
        // about their next step. Who did not walk during the last aimed attack gets the next one at the feet.
        // Otherwise a boss who is full of lessons could aim beside a traveller who just stands there, for ever.
        if(Plan.Heads[head].Name=="Lead" && stood>=0 && world.Hero.Idle>=world.Hero.Clock-stood)allowed=i=>i==0;
        int from=Plan.First(head),count=Plan.Heads[head].Answers;
        var open=new bool[Plan.Outputs];
        for(int i=0;i<count;i++)open[from+i]=allowed?.Invoke(i)!=false;
        var guess=Brain.Guess(seen,open);
        int Cell(int output)=>output*2+(feet.X<240?0:1);
        bool sharp=AllSharp ?? Plan.Sharp;
        float heat=sharp?SharpHeat:Heat;
        var weight=new float[count];
        float sum=0,best=float.MinValue,worst=float.MaxValue;
        for(int i=0;i<count;i++)if(open[from+i])best=Math.Max(best,weight[i]=guess[from+i]+(sharp?Grudge.Compared(Cell(from+i),from*2,(from+count)*2):Grudge.Shift(Cell(from+i))));
        for(int i=0;i<count;i++)if(open[from+i])worst=Math.Min(worst,weight[i]);
        bool wild=Curiosity>0 && Roll()<Curiosity;
        for(int i=0;i<count;i++)sum+=weight[i]=!open[from+i]?0:wild?1:MathF.Exp((weight[i]-best)/heat);
        // No net says that one answer is worth five blows more than another. A check does, to see one answer for ever.
        if(sharp && !wild && best-worst<5){
            // Only the answers below the least share are lifted. The others give up a part of theirs for it.
            float high=0;int low=0;
            for(int i=0;i<count;i++)if(open[from+i]){if((weight[i]/=sum)<Least)low++;else high+=weight[i];}
            for(int i=0;i<count;i++)if(open[from+i])weight[i]=weight[i]<Least?Least:weight[i]*(1-low*Least)/high;
            sum=1;
        }
        float roll=Roll()*sum;
        int pick=Array.FindLastIndex(weight,w=>w>0);
        for(int i=0;i<count;i++)if((roll-=weight[i])<0){pick=i;break;}
        Brain.Chose(from+pick,seen);
        return new(){Head=head,Pick=pick,Output=from+pick,Seen=seen,Expected=guess[from+pick],Cell=Cell(from+pick),From=feet,At=world.Hero.Clock};
    }
    /// <summary>The attack is over. Harm is 1 for a blow, 0 for a miss, and -2 for one that was sent back.</summary>
    internal void Result(Move move,float harm,float quick=0,bool guarded=false,bool cut=false)
    {
        if(move==null)return;
        if(Plan.Heads[move.Head].Name=="Lead")stood=world.Hero.Idle>=world.Hero.Clock-move.At?move.At:-1;
        Sink?.Invoke(move,harm);
        Brain.Ended(new(move.Output,move.Seen,harm,quick,guarded,cut,move.From,world.Hero.Feet,false));
        if(Asleep || Fixed || !Grudge.CanLearn(section))return;
        Grudge.Learn(section,move.Cell,harm-move.Expected);
        // The net's own memory has the same limit: in a full chapter the save keeps what it held before.
        if(world.Practice==null && Brain.Remember() is {Length:>0} kept)world.Progress.Recalled[Plan.Name]=kept;
    }
    /// <summary>Add to the profile that all foes share.</summary>
    internal void Note(int habit,float value){if(!Asleep)Habit.Note(habits,habit,Math.Clamp(value,-1,1));}
}

public sealed partial class Visit
{
    void ValidateMinds()
    {
        if(!Habit.Valid(Progress.Habits))throw new InvalidDataException("Invalid habits");
        if(Progress.Grudges==null)throw new InvalidDataException("Invalid memory of a guardian");
        // Old Hollow took the place of the Everroot. An older save may still hold what that one learned.
        Progress.Grudges.Remove("Everroot");
        Progress.Recalled??=new();
        foreach(var (name,kept) in Progress.Recalled)
            if(!MindPlan.All.ContainsKey(name) || kept is not {Length:>0 and <=4096} || !Array.TrueForAll(kept,x=>Math.Abs(x)<=1000))throw new InvalidDataException("Invalid memory of a net");
        foreach(var (name,one) in Progress.Grudges)if(one!=null && MindPlan.All.TryGetValue(name,out var grown))one.Grow(grown.Cells);
        foreach(var (name,one) in Progress.Grudges)
            if(!MindPlan.All.TryGetValue(name,out var plan) || one==null || !one.Valid(plan.Cells))throw new InvalidDataException("Invalid memory of a guardian");
    }
}
