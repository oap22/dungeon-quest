using System;
using System.Numerics;

/// <summary>A long hand scrapes a line in the dust and then follows it. With open fingers the first line is a lie, and a second one shows the real path.
/// It needs only a floor and a pair of feet, so any fight can use it.</summary>
internal sealed class LongReach
{
    internal enum Stage { Lie, Line, Strike, Landed }
    internal const float HalfWidth=13,Lock=.45f;
    internal const float Speed=330;
    const float Past=28,Shortest=52;
    internal Stage Now {get;private set;}
    internal readonly Vector2 From;
    internal Vector2 To {get;private set;}
    internal Vector2 Palm {get;private set;}
    internal Vector2 Direction {get;private set;}=Vector2.UnitY;
    /// <summary>Open fingers: this line is not the real path.</summary>
    internal bool Open=>Now==Stage.Lie;
    /// <summary>How far the warning has come, from 0 to 1.</summary>
    internal float Progress=>Now is Stage.Lie or Stage.Line?1-time/warning:1;
    /// <summary>Steps west or east between the last move of the line and the end of the reach, in pixels. Null while it is not known, or on a line that runs sideways.</summary>
    internal float? Stepped {get;private set;}
    internal bool Struck {get;private set;}
    readonly Func<Vector2,bool> floor;
    readonly float warning,lean;
    float time;
    Vector2 locked;
    /// <param name="floor">Says whether the hand can pass a point.</param>
    /// <param name="lean">Pixels west or east of the feet where the real line goes.</param>
    internal LongReach(Vector2 from,Vector2 feet,Func<Vector2,bool> floor,float warning,bool lie,float lean=0)
    {
        (From,Palm,this.floor,this.warning,this.lean)=(from,from,floor,warning,lean);
        time=warning;
        Now=lie?Stage.Lie:Stage.Line;
        Aim(feet);
    }
    void Aim(Vector2 feet)
    {
        locked=feet;
        // The lie always points at the feet.
        var way=feet+(Open?default:new Vector2(lean,0))-From;
        float length=way.Length();
        Direction=length<1?Vector2.UnitY:way/length;
        length=Math.Max(Shortest,length+Past);
        To=From;
        for(float d=4;d<=length && floor(From+Direction*d);d+=4)To=From+Direction*d;
    }
    /// <summary>One moment. Returns true in the moment when the hand strikes the feet.</summary>
    internal bool Step(Vector2 feet,float dt)
    {
        time=Math.Max(0,time-dt);
        switch(Now){
            case Stage.Lie:
                if(time>Lock)Aim(feet);
                if(time==0){Now=Stage.Line;time=warning;Aim(feet);}
                return false;
            case Stage.Line:
                if(time>Lock)Aim(feet);
                if(time==0)Now=Stage.Strike;
                return false;
            case Stage.Strike:
                var before=Palm;
                float left=Vector2.Distance(Palm,To);
                Palm=left<=Speed*dt?To:Palm+Direction*Speed*dt;
                bool hit=!Struck && Gap(feet,before,Palm)<HalfWidth;
                if(hit || Palm==To && !Struck)Stepped=MathF.Abs(Direction.Y)>.5f?feet.X-locked.X:null;
                Struck|=hit;
                if(Palm==To)Now=Stage.Landed;
                return hit;
        }
        return false;
    }
    internal static float Gap(Vector2 p,Vector2 a,Vector2 b)
    {
        var line=b-a;
        return Vector2.Distance(p,a+line*Math.Clamp(Vector2.Dot(p-a,line)/Math.Max(.01f,line.LengthSquared()),0,1));
    }
}
