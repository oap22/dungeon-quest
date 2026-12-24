using System;
using System.Collections.Generic;
using System.Numerics;

/// <summary>How a regular enemy chooses. Every kind has the same view of the fight and the same four choices,
/// so one trainer and one practice room fit them all. Without a trained net, a kind follows a fixed rule on the habits.</summary>
internal sealed class Wit
{
    internal const int States=8,Inputs=States+Habit.Count,Outputs=4;
    /// <summary>Strike at the traveller, a step to their west, a step to their east, or late.
    /// A side is seen from the enemy: across its line of attack. Each choice shows its whole warning.</summary>
    internal const int At=0,West=1,East=2,Late=3;
    /// <summary>How far to the side a strike can aim, in pixels. A traveller who stands still is safe from it.</summary>
    internal const float Lead=26;
    /// <summary>How much longer a late strike holds its warning.</summary>
    internal const float Hold=.38f;
    /// <summary>How often a trained net takes a choice that looks a little worse. The training tool measures other values.</summary>
    internal static float Heat=.04f;
    /// <summary>The nets that the story uses, by kind. A kind with null here follows the fixed rule, and the trainer uses that to compare.</summary>
    internal static readonly System.Collections.Concurrent.ConcurrentDictionary<string,Brain> Brains=new();
    /// <summary>The strongest level of game/models/(kind)/standard.json, or null for a kind that has no trained net.</summary>
    static Brain Trained(string kind)=>Brains.GetOrAdd(kind,name=>{
        using var stream=typeof(Wit).Assembly.GetManifestResourceStream($"models/{Folder(name)}/standard.json");
        if(stream==null)return null;
        var file=BrainFile.Read(new System.IO.StreamReader(stream).ReadToEnd());
        return file.Enemy==name && file.Inputs==Inputs && file.Outputs==Outputs?file.Levels[^1].Brain:throw new System.IO.InvalidDataException("The net of the "+name+" does not fit");
    });
    internal static string Folder(string kind)=>kind.ToLowerInvariant().Replace(' ','-').Replace("'","");

    internal sealed class Choice
    {
        internal int Output;
        internal float[] Seen;
        internal Vector2 From;
        internal bool Late=>Output==Wit.Late;
        internal bool Done;
    }
    readonly string kind;
    readonly Visit world;
    readonly Brain brain;
    readonly bool[] open;
    uint dice=2166136261;
    /// <summary>The trainer sees each finished choice: the situation, the choice and the harm.</summary>
    internal Action<Choice,float> Sink;
    /// <summary>The share of choices made at random. Only the trainer and an untrained level use it.</summary>
    internal float Curiosity;

    /// <param name="outputs">The choices that make sense for this kind.</param>
    internal Wit(Visit world,string kind,params int[] outputs)
    {
        (this.world,this.kind)=(world,kind);
        world.Thinkers.Add(kind);
        open=new bool[Outputs];
        foreach(int output in outputs.Length==0?new[]{At,West,East,Late}:outputs)open[output]=true;
        // A picked net belongs to one kind. Without a name it is for everyone, as in the school.
        brain=(world.Practice is {} fight && (fight.Kind==null || fight.Kind==kind)?fight.Brain:null) ?? Trained(kind);
        brain=brain?.Fresh();
        Curiosity=world.Practice?.Guesses==true?1:0;
    }
    // The dice take the traveller's own steps, so two fights differ and a replay of one fight does not.
    float Roll()
    {
        dice+=0x9E3779B9;
        uint z=dice;
        z=(z^z>>16)*0x21F0AAAD;
        z=(z^z>>15)*0x735A2D97;
        z^=z>>15;
        return (z>>8)/16777216f;
    }
    void Stir(float value){dice=(dice^(uint)(int)(value*64))*16777619;}

    /// <summary>Another start for the dice. The trainer gives each fight its own.</summary>
    internal void Shake(int seed)=>dice=(dice^(uint)seed)*16777619;

    float[] Look(Foe foe,float share)
    {
        var hero=world.Hero;
        var gap=hero.Feet-foe.Enemy;
        var x=new float[Inputs];
        x[0]=gap.X/100;x[1]=gap.Y/100;x[2]=gap.Length()/100-1;
        x[3]=hero.Moving?MathF.Cos(hero.TravelDirection*MathF.PI/4):0;x[4]=hero.Moving?MathF.Sin(hero.TravelDirection*MathF.PI/4):0;
        x[5]=hero.GuardHeld?1:-1;x[6]=hero.Hearts/hero.MaxHearts*2-1;x[7]=share*2-1;
        world.Progress.Habits.CopyTo(x,States);
        return x;
    }
    /// <param name="share">The part of the enemy's life that is left.</param>
    internal Choice Choose(Foe foe,float share)
    {
        var feet=world.Hero.Feet;
        Stir(feet.X);Stir(feet.Y);Stir(foe.Enemy.X);
        var pick=new Choice{Seen=Look(foe,share),From=feet};
        if(Curiosity>0 && Roll()<Curiosity){
            do pick.Output=(int)(Roll()*Outputs)%Outputs;while(!open[pick.Output]);
        }else if(brain==null)pick.Output=Rule();
        else{
            var guess=brain.Guess(pick.Seen,open);
            float best=float.MinValue,sum=0;
            for(int i=0;i<Outputs;i++)if(open[i])best=Math.Max(best,guess[i]);
            for(int i=0;i<Outputs;i++)sum+=guess[i]=open[i]?MathF.Exp((guess[i]-best)/Heat):0;
            float roll=Roll()*sum;
            pick.Output=Array.FindLastIndex(guess,g=>g>0);
            for(int i=0;i<Outputs;i++)if((roll-=guess[i])<0){pick.Output=i;break;}
        }
        brain?.Chose(pick.Output,pick.Seen);
        return pick;
    }
    // A clear habit decides most of the time. A traveller without one gets the plain strike.
    int Rule()
    {
        float side=world.Progress.Habits[Habit.DodgeSide],quick=world.Progress.Habits[Habit.Quick];
        if(Math.Abs(side)>.25f && Roll()<Math.Abs(side)*.7f && open[side<0?West:East])return side<0?West:East;
        if(open[Late] && Roll()<.12f+.3f*Math.Max(0,quick))return Late;
        return open[At]?At:Array.FindIndex(open,o=>o);
    }
    /// <summary>The spot that a choice aims at.</summary>
    internal static Vector2 Spot(Choice pick,Vector2 from,Vector2 feet)
    {
        if(pick==null || pick.Output is not (West or East))return feet;
        return feet+Across(Encounter.Unit(feet-from))*(pick.Output==West?-Lead:Lead);
    }
    /// <summary>The direction across a line that counts as east. For a line from west to east, south counts.</summary>
    internal static Vector2 Across(Vector2 aim)
    {
        var side=new Vector2(-aim.Y,aim.X);
        return Math.Abs(side.X)>.2f?side.X<0?-side:side:side.Y<0?-side:side;
    }
    /// <summary>The attack is over. Harm is 1 for a blow, 0 for a miss and -2 for a shot sent back.</summary>
    internal void Result(Choice pick,float harm,bool guarded=false)
    {
        if(pick==null || pick.Done)return;
        pick.Done=true;
        Sink?.Invoke(pick,harm);
        brain?.Ended(new(pick.Output,pick.Seen,harm,0,guarded,false,pick.From,world.Hero.Feet,false));
    }
}

public sealed partial class Visit
{
    /// <summary>The kinds of regular enemies that have chosen with a Wit since the start.</summary>
    internal readonly HashSet<string> Thinkers=new();
    /// <summary>Seconds in which the map stays blank. A breath of a sporecap's dust does this.</summary>
    internal float Forgetting;
    /// <summary>What the enemies know about one habit of this traveller, from -1 to 1. Every foe reads the same profile.</summary>
    internal float HabitOf(int habit)=>Progress.Habits[habit];
    internal void Learn(int habit,float value)
    {
        if(Practice?.Learns!=false)Habit.Note(Progress.Habits,habit,Math.Clamp(value,-1,1));
    }
}
