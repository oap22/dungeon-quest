using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Numerics;

public sealed partial class Visit
{
    internal sealed partial class Journey
    {
        /// <summary>What the bosses of the hidden dungeons have learned from their own attacks, by name.</summary>
        public Dictionary<string,Grudge> Rivals {get;set;}=new();
        /// <summary>What Sir Veyron knows about the traveller. He found it out himself, and he shares it with nobody.</summary>
        public float[] VeyronKnows {get=>veyronKnows;set=>veyronKnows=Habit.Grown(value);}
        float[] veyronKnows=new float[Habit.Count];
    }
}

/// <summary>How the boss of a hidden dungeon picks its next move. A net guesses the harm of each move, and the lessons of
/// this traveller go on top. Only fair moves are on the list, so it can become smarter but never cheap.</summary>
/// <remarks>Without a trained net each guess is 0, and only the habits and the lessons decide.</remarks>
internal sealed class Cunning
{
    internal const int States=6,Inputs=States+Habit.Count,Hidden=16;
    /// <summary>Moves of each boss. The number is part of the save, so a new move goes at the end.</summary>
    internal static readonly Dictionary<string,int> Choices=new(){["Rat King"]=10,["Sir Veyron"]=15,["Rosethorn"]=9,["Iron Colossus"]=9,["Silas Blackwake"]=15,["Astraea"]=9,["Khepra"]=9,["Abyssal Lancer"]=9,["Commander Eirik"]=9,["Golden Executioner"]=9,["Twins"]=9,["Perfect Knight"]=9,["Castellan"]=9};
    /// <summary>One net for each boss: the most trained level of game/models/(boss)/standard.json. Without that file every guess is 0. The training tool puts others here.</summary>
    internal static readonly ConcurrentDictionary<string,Brain> Nets=new();
    static Brain Trained(string name)=>Nets.GetOrAdd(name,_=>BrainFile.Standard(name,Inputs,Choices[name]) ?? new Dense(new(Inputs,Hidden,Choices[name])));
    const float Heat=.11f;

    readonly Visit world;
    readonly int section,choices;
    readonly Grudge grudge;
    /// <summary>The boss's own net, or the one that was picked in the practice room.</summary>
    internal Brain Brain {get;}
    // The practice room can ask for a boss that picks at random, or for one that learns nothing.
    readonly bool wild,asleep;
    uint dice=2166136261;
    int pick=-1,cell;
    float expected;
    internal float[] Habits {get;}
    internal Grudge Lessons=>grudge;
    /// <summary>For training: note habits but take no lessons.</summary>
    internal bool Fixed;
    /// <summary>For the training tool: every choice with what the boss saw and the harm that it did.</summary>
    internal Action<int,float[],float> Sink;
    float[] seen;
    Vector2 from;

    internal Cunning(Visit visit,string name)
    {
        world=visit;section=visit.Current.Chapter;choices=Choices[name];
        Brain=visit.Practice?.Brain ?? Trained(name);
        wild=visit.Practice?.Guesses==true;asleep=visit.Practice?.Learns==false;
        if(!visit.Progress.Rivals.TryGetValue(name,out grudge))visit.Progress.Rivals[name]=grudge=Grudge.Fresh(choices*2);
        Habits=name=="Sir Veyron"?visit.Progress.VeyronKnows:visit.Progress.Habits;
        Stir(visit.Progress.Deaths);
        foreach(int count in grudge.Lessons.Values)Stir(count);
    }
    internal static void Validate(Visit.Journey journey)
    {
        if(!Habit.Valid(journey.VeyronKnows))throw new InvalidDataException("Invalid memory of a teacher");
        if(journey.Rivals==null)throw new InvalidDataException("Invalid memory of a rival");
        foreach(var (name,one) in journey.Rivals)
            if(!Choices.TryGetValue(name,out int count) || one==null || !one.Valid(count*2))throw new InvalidDataException("Invalid memory of a rival");
    }
    // The dice take the traveller's own steps, so two fights differ and a replay of one fight does not.
    void Stir(int value){dice=(dice^(uint)value)*16777619;}
    internal float Roll(){dice^=dice<<13;dice^=dice>>17;dice^=dice<<5;return dice/4294967296f;}

    float[] Look(Vector2 self,float life)
    {
        var hero=world.Hero;
        var x=new float[Inputs];
        x[0]=(hero.Feet.X-240)/240;x[1]=(hero.Feet.Y-145)/130;x[2]=(self.X-240)/240;x[3]=(self.Y-145)/130;
        x[4]=life*2-1;x[5]=hero.Hearts/hero.MaxHearts*2-1;
        Array.Copy(Habits,0,x,States,Habit.Count);
        return x;
    }
    /// <param name="wish">What the design wants from each move now. A move with the wish -9 is not allowed.</param>
    internal int Choose(Vector2 self,float life,float[] wish)
    {
        Stir((int)(world.Hero.Feet.X*64));Stir((int)(world.Hero.Feet.Y*64));
        seen=Look(self,life);
        var guess=Brain.Guess(seen,Array.ConvertAll(wish,w=>w>-9));
        int half=world.Hero.Feet.X<240?0:1;
        var weight=new float[choices];
        float best=float.MinValue,sum=0;
        for(int i=0;i<choices;i++)if(wish[i]>-9)best=Math.Max(best,weight[i]=wild?0:guess[i]+grudge.Shift(i*2+half)+wish[i]);
        for(int i=0;i<choices;i++)sum+=weight[i]=wish[i]>-9?MathF.Exp((weight[i]-best)/Heat):0;
        float roll=Roll()*sum;
        pick=Array.FindLastIndex(weight,w=>w>0);
        for(int i=0;i<choices;i++)if((roll-=weight[i])<0){pick=i;break;}
        cell=pick*2+half;expected=guess[pick];from=world.Hero.Feet;
        Brain.Chose(pick,seen);
        return pick;
    }
    /// <summary>The move is over. Harm is 1 for a blow that landed and 0 for a miss.</summary>
    internal void Ended(float harm)
    {
        if(pick<0)return;
        Sink?.Invoke(pick,seen,harm);
        Brain.Ended(new(pick,seen,harm,0,false,false,from,world.Hero.Feet,false));
        if(!asleep && !Fixed)grudge.Learn(section,cell,harm-expected);
        pick=-1;
    }
    internal void Note(int habit,float value){if(!asleep)Habit.Note(Habits,habit,Math.Clamp(value,-1,1));}
}
