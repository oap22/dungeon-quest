using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Numerics;

/// <summary>Dice for a foe. They take the traveller's own steps, so two fights differ and a replay of one fight does not.</summary>
internal sealed class Dice
{
    uint state=2166136261;
    internal float Roll()
    {
        state+=0x9E3779B9;
        uint z=state;
        z=(z^z>>16)*0x21F0AAAD;
        z=(z^z>>15)*0x735A2D97;
        z^=z>>15;
        return (z>>8)/16777216f;
    }
    internal void Stir(float value){state=(state^(uint)(int)(value*64))*16777619;}
    internal void Shake(int seed)=>state=(state^(uint)seed)*16777619;
    /// <summary>Any allowed answer.</summary>
    internal int Any(bool[] open)
    {
        int pick;
        do pick=(int)(Roll()*open.Length)%open.Length;while(!open[pick]);
        return pick;
    }
    /// <summary>Mostly the best allowed answer. With more heat it more often takes one that looks a little worse.</summary>
    internal int Best(float[] guess,bool[] open,float heat)
    {
        float best=float.MinValue,sum=0;
        for(int i=0;i<open.Length;i++)if(open[i])best=Math.Max(best,guess[i]);
        for(int i=0;i<open.Length;i++)sum+=guess[i]=open[i]?MathF.Exp((guess[i]-best)/heat):0;
        float roll=Roll()*sum;
        int last=Array.FindLastIndex(guess,g=>g>0);
        for(int i=0;i<open.Length;i++)if((roll-=guess[i])<0)return i;
        return last;
    }
}

/// <summary>When an enemy strikes, when it waits, and when it steps away from the traveller's blade.
/// Wit chooses how it strikes. A second small net here chooses the moment.</summary>
/// <remarks>It sees an attack as late as a person does, so it must guess a quick one, and a traveller can trick it.
/// It decides nothing during its own blow or in the rest after it, so an opening that was earned stays open.
/// Without a trained net it strikes as soon as it can and never steps away.</remarks>
internal sealed class Poise
{
    internal const int States=20,Inputs=States+Habit.Count,Outputs=5;
    internal const int Strike=0,Wait=1,West=2,East=3,Back=4;
    /// <summary>Seconds until it sees what the traveller's weapon does.</summary>
    internal const float Reaction=.2f;
    /// <summary>The length of a step in pixels, its seconds, and the seconds until the next one.</summary>
    internal const float Stride=32,StrideSeconds=.15f,Rests=3;
    /// <summary>Seconds between two decisions, and the longest time that it holds back a strike.</summary>
    internal const float Every=.1f,Patience=1.6f;
    // Farther away than this no weapon matters, and it only comes closer.
    const float Near=100;
    // The net was trained with these odds, so play uses the same ones.
    const float Heat=1;
    internal static readonly ConcurrentDictionary<string,Brain> Brains=new();
    /// <summary>Whether this enemy has a trained net for its moments.</summary>
    internal static bool Has(string kind)=>Trained(kind)!=null;
    static Brain Trained(string kind)=>Brains.GetOrAdd(kind,name=>BrainFile.Stored(name,"timing") is not {} file?null:
        file.Inputs==Inputs && file.Outputs==Outputs?file.Levels[^1].Brain:throw new System.IO.InvalidDataException("The timing net of "+name+" does not fit"));

    /// <summary>One decision, for the training tool.</summary>
    internal readonly record struct Decision(float[] Seen,bool[] Open,int Output,float Time);
    internal Action<Decision> Sink;
    internal enum Event {Hit,Wound,Step}
    /// <summary>The training tool hears of each blow that lands, each wound and each step, with its time.
    /// A wound comes with the share of the whole life that it took.</summary>
    internal Action<float,Event,float> Felt;
    internal float Clock=>clock;
    internal float Curiosity;

    readonly record struct Glimpse(float Time,bool Swinging,float Progress,float Charge,bool Special);
    readonly Queue<Glimpse> late=new();
    Glimpse seen;
    readonly Visit world;
    readonly Brain brain;
    readonly bool steps;
    readonly Func<Vector2,Vector2,Vector2> step;
    readonly float[] habits;
    readonly Dice dice=new();
    float clock,think,held,rest,life=-1,swung=9;
    bool could,asked;
    int now=Strike;
    Vector2 way,before;
    /// <summary>Seconds that are left of the step.</summary>
    internal float Stepping {get;private set;}
    /// <summary>How high it is in its step, from 0 to 1. The drawing uses it.</summary>
    internal float Hop=>Stepping>0?MathF.Sin(MathF.PI*(1-Stepping/StrideSeconds)):0;
    /// <summary>Steps taken. The checks read it.</summary>
    internal int Steps {get;private set;}
    /// <summary>Blows begun, blows that hurt the traveller, and the part of its life that it has lost. The training tool reads them.</summary>
    internal int Strikes {get;private set;}
    internal int Hits {get;private set;}
    internal float Lost {get;private set;}

    /// <param name="steps">Whether this kind can step away. Large, rooted and slow ones can't.</param>
    /// <param name="step">Move from one point to another as far as the ground allows.</param>
    /// <param name="habits">What it knows about the traveller. Without it, what every foe knows.</param>
    internal Poise(Visit world,string kind,bool steps,Func<Vector2,Vector2,Vector2> step,float[] habits=null)
    {
        (this.world,this.steps,this.step,this.habits)=(world,steps,step,habits);
        brain=world.Practice?.Rushes==true?null:Trained(kind)?.Fresh();
    }
    internal void Shake(int seed)=>dice.Shake(seed);
    bool Idle=>brain==null && Curiosity<=0;

    /// <summary>Every moment, whatever it does: look at the traveller, and feel wounds.</summary>
    /// <param name="left">Its life now.</param>
    /// <param name="whole">Its life when it is unhurt.</param>
    internal void Look(float left,float whole,float dt)
    {
        clock+=dt;
        left=Math.Max(0,left);
        if(life>=0 && left<life){Lost+=(life-left)/whole;Felt?.Invoke(clock,Event.Wound,(life-left)/whole);}
        life=left;
        if(Idle)return;
        rest=Math.Max(0,rest-dt);
        swung+=dt;
        // A light or a blow that stops it also ends its step.
        if(dt>0){if(!asked)Stepping=0;asked=false;}
        var hero=world.Hero;
        late.Enqueue(new(clock,hero.SwingTime>0,hero.SwingTime>0?hero.SwingProgress:0,hero.SpecialCharging?hero.SpecialProgress:0,hero.SpecialTime>0));
        while(late.Count>0 && late.Peek().Time<=clock-Reaction){
            var next=late.Dequeue();
            if(next.Swinging && (!seen.Swinging || next.Progress<seen.Progress))swung=0;
            seen=next;
        }
    }
    /// <summary>A blow of its own has hurt the traveller. One that a shield stops does not count.</summary>
    internal void Hit(){Hits++;Felt?.Invoke(clock,Event.Hit,1);}

    /// <summary>How far it can go this way before something solid stops it, up to one step.</summary>
    float Room(Vector2 from,Vector2 way)
    {
        for(float far=8;far<=Stride;far+=8)if(Vector2.Distance(step(from,from+way*far),from+way*far)>1)return far-8;
        return Stride;
    }
    /// <summary>One moment between two blows. True if it begins a blow now. While Stepping is above 0 it moves, and does nothing else.</summary>
    /// <param name="can">It could strike now.</param>
    /// <param name="share">The part of its life that is left.</param>
    /// <param name="bare">A weapon can hurt it now. Behind a shield it has no reason to step away.</param>
    internal bool Between(Foe foe,bool can,float share,float dt,bool bare=true)
    {
        // While its time stands still it decides nothing.
        if(!Idle && dt<=0)return false;
        bool begins=Decide(foe,can,share,dt,bare);
        if(begins)Strikes++;
        return begins;
    }
    bool Decide(Foe foe,bool can,float share,float dt,bool bare)
    {
        if(Idle)return can;
        asked=true;
        if(Stepping>0){
            foe.Enemy=step(foe.Enemy,foe.Enemy+way*(Stride/StrideSeconds*Math.Min(dt,Stepping)));
            Stepping=Math.Max(0,Stepping-dt);
            return false;
        }
        var feet=world.Hero.Feet;
        if(can && now==Wait)held+=dt;
        think-=dt;
        // A chance to strike can be short, so it decides about a new one at once.
        if(think>0 && (could || !can)){could=can;return false;}
        could=can;
        think=Every;
        var gap=feet-foe.Enemy;
        var aim=Encounter.Unit(gap);
        var across=Wit.Across(aim);
        bool free=steps && bare && rest<=0 && gap.Length()<Near;
        float west=0,east=0,back=0;
        if(free){west=Room(foe.Enemy,-across);east=Room(foe.Enemy,across);back=Room(foe.Enemy,-aim);}
        var open=new[]{can,!can || held<Patience,west>=16,east>=16,back>=16};
        if(!can && !free){now=Wait;before=feet;return false;}
        var x=See(foe,gap,aim,can,share,west,east,back);
        before=feet;
        dice.Stir(feet.X);dice.Stir(feet.Y);dice.Stir(foe.Enemy.X);
        now=Curiosity>0 && dice.Roll()<Curiosity || brain==null?Guess(open):dice.Best(brain.Guess(x,open),open,Heat);
        Sink?.Invoke(new(x,open,now,clock));
        if(now==Wait)return false;
        if(now==Strike){held=0;return true;}
        way=now==West?-across:now==East?across:-aim;
        Stepping=StrideSeconds;rest=Rests;Steps++;
        Felt?.Invoke(clock,Event.Step,1);
        return false;
    }
    // Steps are rare in a good fight, so a guess is mostly to strike or to wait.
    int Guess(bool[] open)
    {
        if(dice.Roll()<.8f && (open[Strike] || open[Wait]))return open[Strike] && (!open[Wait] || dice.Roll()<.35f)?Strike:Wait;
        return dice.Any(open);
    }
    float[] See(Foe foe,Vector2 gap,Vector2 aim,bool can,float share,float west,float east,float back)
    {
        var hero=world.Hero;
        var weapon=WeaponCombat.For(world.Gear.Item(Inventory.WeaponSlot));
        float face=hero.Walks*MathF.PI/4;
        var x=new float[Inputs];
        x[0]=gap.X/100;x[1]=gap.Y/100;x[2]=gap.Length()/50-1;
        // Whether the traveller comes closer or goes away, and whether they last walked this way. Lock-on turns the face, so the face says nothing.
        x[3]=before==default?0:Math.Clamp(-Vector2.Dot(world.Hero.Feet-before,aim)/(StreetRun.Speed*Every),-1,1);
        x[4]=-Vector2.Dot(new(MathF.Cos(face),MathF.Sin(face)),aim);
        x[5]=seen.Swinging?1:0;x[6]=seen.Progress;x[7]=seen.Charge;x[8]=seen.Special?1:0;
        x[9]=Math.Min(swung,2)-1;
        x[10]=weapon.Range/50-1;x[11]=weapon.SwingSeconds*2-1;
        x[12]=hero.GuardHeld?1:-1;
        x[13]=hero.Hearts/hero.MaxHearts*2-1;x[14]=share*2-1;
        x[15]=can?1:-1;x[16]=held/Patience;
        x[17]=west/Stride;x[18]=east/Stride;x[19]=back/Stride;
        (habits ?? world.Progress.Habits).CopyTo(x,States);
        return x;
    }
}
