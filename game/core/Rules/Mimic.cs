using System;
using System.Collections.Generic;
using System.Numerics;

/// <summary>A wooden copy of the traveller. It does what the traveller does, half a second late.
/// A copied swing lands where the traveller stood, so step aside after each swing.</summary>
/// <param name="steer">The way to walk around something solid. An open room needs none.</param>
/// <param name="sight">Whether nothing solid stands between two places.</param>
internal sealed class Mimic(Foe body,Func<Vector2,Vector2,Vector2> step,Func<Vector2,Vector2,Vector2> steer=null,Func<Vector2,Vector2,bool> sight=null)
{
    internal const float Late=.5f,Strike=.14f,After=.42f,Reach=40,Width=13,Notice=112;
    const float Creep=24,Close=31,Seek=52;
    internal readonly Foe Body=body;
    readonly Queue<(float Due,Vector2 Way)> seen=new();
    float clock,swing,speed=1;
    Vector2 last,stood;
    /// <summary>Set once when a copied swing is over: whether it landed, and how far the traveller stepped east of the place it aimed at.</summary>
    internal (bool Hit,float East)? Ended;
    bool awake;
    /// <summary>Whether its swing could land on this spot.</summary>
    internal bool Threatens(Vector2 spot)
    {
        var gap=spot-Body.Enemy;
        return (Warning || Striking) && Vector2.Dot(gap,Aim)>-6 && gap.Length()<Reach+8 && Math.Abs(gap.X*Aim.Y-gap.Y*Aim.X)<Width+9+(Lean!=0?18:0);
    }
    internal void Wake(Vector2 feet){awake=true;last=feet;}
    internal Vector2 Aim {get;private set;}=Vector2.UnitX;
    /// <summary>The side that it means to step to: -1 west, 0 or 1 east. The head turns there first.</summary>
    internal int Lean {get;private set;}
    internal bool Awake=>awake;
    internal bool Warning=>Body.Attack>Strike+After;
    internal bool Striking=>Body.Attack is >After and <=Strike+After;
    /// <summary>How far the copied arm is raised, from 0 to 1.</summary>
    internal float Raised=>Warning?1-(Body.Attack-Strike-After)/Late:0;

    /// <param name="lean">Asked once for each swing: the side that this traveller steps to, -1 west, 1 east, 0 unknown. A copy that knows it is not late.</param>
    /// <param name="free">False while another copy swings. Then this one only copies the steps.</param>
    internal void Tick(Encounter battle,StreetRun hero,Inventory gear,float dt,Func<int> lean=null,bool free=true)
    {
        // Held Breath stops the clock. It misses what the traveller does in that time.
        if(dt<=0){last=hero.Feet;swing=hero.SwingTime;return;}
        if(Body.Frozen>0){
            // In the ice it sees nothing. It starts again with the next step.
            seen.Clear();last=hero.Feet;swing=hero.SwingTime;
            return;
        }
        speed=battle.Pace(Body,1);
        var gap=hero.Feet-Body.Enemy;
        if(!awake){
            last=hero.Feet;
            if((battle.Unseen || gap.Length()>Notice) && Body.Flash<=0)return;
            awake=true;
        }
        clock+=dt;
        seen.Enqueue((clock+Late,hero.Feet-last));
        last=hero.Feet;
        var toward=Encounter.Unit(gap);
        // Copy the steps. A mirror walks to you when you walk to it.
        var way=Vector2.Zero;
        while(seen.Count>0 && seen.Peek().Due<=clock){
            var old=seen.Dequeue().Way;
            way+=old-2*Vector2.Dot(old,toward)*toward;
        }
        bool fresh=hero.SwingTime>0 && hero.SwingTime>swing;
        swing=hero.SwingTime;
        if(Body.Attack>0){
            float before=Body.Attack;
            Body.Attack=Math.Max(0,before-dt*speed);
            if(before>After && Body.Attack<=After)Ended=(false,Vector2.Dot(hero.Feet-stood,Wit.Across(Aim)));
            if(Warning){
                Move(way);
                return;
            }
            if(before>Strike+After && Lean!=0){
                // It knows where this traveller goes after a swing.
                var across=Wit.Across(Aim)*Lean;
                Body.Enemy=step(Body.Enemy,Body.Enemy+across*18);
                Aim=Encounter.Unit(Aim+across*.45f);
            }
            float along=Vector2.Dot(gap,Aim),off=Math.Abs(gap.X*Aim.Y-gap.Y*Aim.X);
            if(Striking && along>0 && along<Reach && off<Width){
                battle.ResolveHit(hero,gear,-toward,Encounter.AttackKind.Melee,.5f);
                Body.Attack=After;
                Ended=(true,0);
            }
            return;
        }
        Lean=0;
        if(battle.Unseen)return;
        // It cannot copy what it cannot see. It comes around first, and then it is your mirror again.
        // Once it can come no nearer, it goes on with your steps from its own side.
        if(steer!=null && sight?.Invoke(Body.Enemy,hero.Feet)==false){
            var around=steer(Body.Enemy,hero.Feet);
            Move(around==Vector2.Zero?way:around*Seek*dt);
            return;
        }
        if(fresh && free && gap.Length()<Notice && battle.Starts(Body)){
            Aim=toward;
            stood=hero.Feet;
            Lean=lean?.Invoke() ?? 0;
            Body.Attack=Late+Strike+After;
            return;
        }
        Move(way+(gap.Length()>Close?toward*Creep*dt:Vector2.Zero));
    }
    void Move(Vector2 way)
    {
        if(way!=Vector2.Zero)Body.Enemy=step(Body.Enemy,Body.Enemy+way*speed);
    }
}
