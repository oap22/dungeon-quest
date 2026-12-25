using System;
using System.Collections.Generic;
using System.Numerics;

/// <summary>Ground that is about to hurt, as it is drawn on the floor. The fight that made it knows its shape, so that a frame of reading costs no memory.</summary>
/// <param name="Key">The same object for as long as it is the same attack.</param>
/// <param name="Kind">Which of the shapes of this fight it is.</param>
/// <param name="In">Seconds until it hurts.</param>
/// <param name="Shield">A raised shield stops it from any side.</param>
internal readonly record struct Threat(IBossFight Fight,object Key,int Kind,float In,bool Shield=false,Vector2 A=default,Vector2 B=default,float C=0,float D=0)
{
    /// <summary>What the shape is measured from, where that is not the key.</summary>
    internal object Of {get;init;}
    internal bool Covers(Vector2 p)=>Fight.Covers(this,p);
}

/// <summary>A fight that a simulated player can read. It hands over only what a person can see.</summary>
internal interface IBossFight
{
    FoeMind Mind {get;}
    bool Alive {get;}
    int Part {get;}
    /// <summary>Adds what is marked now.</summary>
    void Threats(List<Threat> into);
    bool Covers(in Threat one,Vector2 p);
    /// <summary>What a blade can wound now.</summary>
    Vector2? Target {get;}
    /// <summary>A good place to wait.</summary>
    Vector2 Post {get;}
    /// <summary>The next place to walk to, where something large stands in the way.</summary>
    Vector2 Path(Vector2 from,Vector2 to)=>to;
    /// <summary>Start later in the fight, for checks and playtests.</summary>
    void Skip(int part);
}

public sealed partial class Visit
{
    /// <summary>The boss of this place, if a simulated player can read it. Aldren stands in the mill, and the others in halls.</summary>
    internal IBossFight Boss=>Map==Place.Mill?Shrine:Challenge as IBossFight;
    /// <summary>Starts the fight of this place again.</summary>
    internal void MeetAgain(){if(Map==Place.Mill)EnterMillRoom();else EnterHall();}
}

internal static class ThreatReader
{
    [ThreadStatic] static List<Threat> spare;
    /// <summary>What the boss threatens now, in a list that the next call on this thread fills again.</summary>
    internal static List<Threat> Now(IBossFight fight){var all=spare??=new();all.Clear();fight.Threats(all);return all;}
    internal static bool Threatens(this IBossFight fight)=>Now(fight).Count>0;
    /// <summary>True if something lands within so many seconds of this moment.</summary>
    internal static bool Lands(this IBossFight fight,float time,float within)
    {
        foreach(var one in Now(fight))if(MathF.Abs(one.In-time)<within)return true;
        return false;
    }
}

/// <summary>What a player does in one frame.</summary>
internal readonly record struct Pad(Vector2 Move,bool Attack=false,bool Guard=false,Vector2 Aim=default);

/// <summary>Walks a simulated player through dangerous ground.</summary>
internal static class Footwork
{
    /// <summary>What a walker asks about the ground. The answers do not change during one call of Way.</summary>
    internal interface ILand
    {
        bool Danger(Vector2 p);
        Vector2 Ground(Vector2 p);
        /// <summary>True if a blow falls on this ground about so many seconds from now.</summary>
        bool Lands(Vector2 p,float time);
    }
    static readonly Vector2[] sixteen=Fan(16),sixtyFour=Fan(64);
    static Vector2[] Fan(int ways)
    {
        var fan=new Vector2[ways];
        for(int i=0;i<ways;i++){float a=i*MathF.Tau/ways;fan[i]=new(MathF.Cos(a),MathF.Sin(a));}
        return fan;
    }
    /// <summary>True if one of these threats covers the ground. The last one that did usually covers the next point too, so it is asked first.</summary>
    internal static bool Danger(List<Threat> threats,Vector2 p,ref int last)
    {
        var all=System.Runtime.InteropServices.CollectionsMarshal.AsSpan(threats);
        if(last<all.Length && all[last].Fight.Covers(all[last],p))return true;
        for(int i=0;i<all.Length;i++)if(i!=last && all[i].Fight.Covers(all[i],p)){last=i;return true;}
        return false;
    }
    static bool Bad<T>(ref T land,Vector2 p) where T:struct,ILand=>
        land.Danger(p) || land.Danger(p+new Vector2(5,0)) || land.Danger(p-new Vector2(5,0)) || land.Danger(p+new Vector2(0,5)) || land.Danger(p-new Vector2(0,5));
    /// <summary>A first step into a wall goes nowhere, however little of it is in the way. A traveller moves on one axis at a time.</summary>
    static bool Starts<T>(ref T land,Vector2 feet,Vector2 way) where T:struct,ILand
    {
        if(MathF.Abs(way.X)>.2f){var x=feet+new Vector2(way.X*2,0);if(land.Ground(x)==x)return true;}
        if(MathF.Abs(way.Y)>.2f){var y=feet+new Vector2(0,way.Y*2);if(land.Ground(y)==y)return true;}
        return false;
    }
    /// <summary>The way out of danger, or toward the goal if the ground on the way is safe.</summary>
    /// <param name="pace">The way they walk now. A person who runs does not turn round at every step.</param>
    /// <param name="side">Above 0 it likes to leave to the east, below 0 to the west.</param>
    /// <param name="lands">Whether to ask for the blows that come first.</param>
    internal static Vector2 Way<T>(ref T land,Vector2 feet,Vector2 goal,float near,float side=0,Vector2 pace=default,bool lands=false) where T:struct,ILand
    {
        if(Bad(ref land,feet)){
            Vector2 best=default;float least=float.MaxValue;
            // How far each way was looked at, and whether something ends it: a wall, or another blow that comes first. Nothing was looked at yet while Wall is 0.
            Span<(float Wall,float Blow,bool Ends)> room=stackalloc (float,float,bool)[64];
            Span<float> across=stackalloc float[64],down=stackalloc float[64],lean=stackalloc float[64],turn=stackalloc float[64],costs=stackalloc float[Vector<float>.Count];
            // A small safe place far away hides between sixteen directions.
            for(int fine=0;fine<2;fine++){
                var fan=fine==0?sixteen:sixtyFour;
                var seen=room[..fan.Length];
                seen.Clear();
                for(int i=0;i<fan.Length;i++){across[i]=fan[i].X;down[i]=fan[i].Y;lean[i]=fan[i].X*side;turn[i]=Vector2.Dot(fan[i],pace)*20;}
                for(float far=8;far<=(fine==0?150:290) && far<least+70;far+=8)for(int from=0;from<fan.Length;from+=Vector<float>.Count){
                    // The cost of a few ways at once. Most of them cost too much already.
                    var gapX=new Vector<float>(feet.X)+new Vector<float>(across[from..])*far-new Vector<float>(goal.X);
                    var gapY=new Vector<float>(feet.Y)+new Vector<float>(down[from..])*far-new Vector<float>(goal.Y);
                    var price=new Vector<float>(far)-new Vector<float>(lean[from..])*far*.6f+Vector.SquareRoot(gapX*gapX+gapY*gapY)*.05f-new Vector<float>(turn[from..]);
                    if(Vector.GreaterThanOrEqualAll(price,new Vector<float>(least)))continue;
                    price.CopyTo(costs);
                    for(int lane=0;lane<Vector<float>.Count;lane++){
                        int i=from+lane;
                        ref var one=ref seen[i];
                        float cost=costs[lane];
                        if(one.Ends || cost>=least)continue;
                        var way=fan[i];
                        if(Bad(ref land,feet+way*far))continue;
                        if(one.Wall==0)one=(2,6,!Starts(ref land,feet,way));
                        for(;one.Wall<=far && !one.Ends;one.Wall+=3){var q=feet+way*one.Wall;one.Ends=!(Vector2.Distance(land.Ground(q),q)<=.5f);}
                        if(lands)for(;one.Blow<=far && !one.Ends;one.Blow+=6)one.Ends=land.Lands(feet+way*one.Blow,one.Blow/StreetRun.Speed);
                        if(!one.Ends){least=cost;best=way;}
                    }
                }
                if(least<float.MaxValue)break;
            }
            return best;
        }
        var to=goal-feet;
        if(to.Length()<=near)return default;
        to=Vector2.Normalize(to);
        if(!Bad(ref land,feet+to*9))return to;
        // Walk round the danger if one of the two sides is free.
        for(int d=1;d>=-1;d-=2){var round=new Vector2(-to.Y,to.X)*d;if(!Bad(ref land,feet+round*9+to*4) && land.Ground(feet+round*9)==feet+round*9)return Vector2.Normalize(round+to*.3f);}
        return default;
    }
    /// <summary>The ground of a fight as a careful player reads it.</summary>
    struct Marked(List<Threat> threats,Visit v,Encounter battle,Vector2 feet):ILand
    {
        int last;
        bool held;
        public bool Danger(Vector2 p)=>Footwork.Danger(threats,p,ref last);
        public readonly bool Lands(Vector2 p,float time)
        {
            foreach(ref readonly var one in System.Runtime.InteropServices.CollectionsMarshal.AsSpan(threats))if(MathF.Abs(one.In-time)<.12f && one.Fight.Covers(one,p))return true;
            return false;
        }
        /// <summary>True if a blow falls here in less than .7 seconds.</summary>
        internal readonly bool Soon(Vector2 p)
        {
            foreach(ref readonly var one in System.Runtime.InteropServices.CollectionsMarshal.AsSpan(threats))if(one.In<.7f && one.Fight.Covers(one,p))return true;
            return false;
        }
        // Steps that a body in the way would stop are no way out.
        public Vector2 Ground(Vector2 p)
        {
            // Most frames ask for no ground, so the floor is only read when one does.
            if(!held){held=true;v.HoldFloor();}
            return battle.Clear(p,feet)?battle.Constrain(p):p+Vector2.One*9;
        }
        internal readonly void Leave(){if(held)v.LetFloor();}
    }
    [ThreadStatic] static List<Threat> read;
    internal static Vector2 Pace(Visit v)
    {
        return v.Hero.Moving?StreetRun.Way(v.Hero.TravelDirection):default;
    }
    /// <summary>One frame of a careful player who reads every warning.</summary>
    internal static Pad Careful(Visit v,IBossFight fight)
    {
        var feet=v.Hero.Feet;
        var threats=read??=new();
        threats.Clear();fight.Threats(threats);
        var land=new Marked(threats,v,v.Hero.Fight,feet);
        // Two short of the longest reach that a dagger has, because a foe that moves away is soon too far.
        float reach=Math.Max(23,WeaponCombat.For(v.Gear.Item(Inventory.WeaponSlot)).Range-6);
        var target=fight.Target;
        var goal=target ?? fight.Post;
        var step=fight.Path(feet,goal);
        var move=Way(ref land,feet,step,step!=goal?1:target==null?6:Math.Min(26,reach),pace:Pace(v),lands:true);
        land.Leave();
        var aim=goal-feet;
        // A long weapon reaches from far away, so leaving in time comes before another swing.
        bool safe=!land.Soon(feet);
        // The thrust takes a step, so the ground in front must be safe too.
        if(safe && aim!=default && v.Hero.ThrustNext(v.Gear.Item(Inventory.WeaponSlot))){
            var landing=feet+Vector2.Normalize(aim)*StreetRun.ThrustStep;
            safe=!land.Soon(landing);
        }
        bool strike=target!=null && aim.Length()<reach && v.Hero.SwingTime<=0 && safe;
        // Nobody runs in the middle of a swing from something that is still far off.
        if(safe && target!=null && v.Hero.SwingTime>0 && v.Hero.SwingProgress<=14/23f && aim.Length()<reach+6 && land.Danger(feet))return new(default,false,false,aim);
        // A blow goes where the traveller looks. Whoever came along a wall turns to the foe first.
        if(strike && aim!=default && !Encounter.InArc(aim,v.Hero.Facing,WeaponCombat.For(v.Gear.Item(Inventory.WeaponSlot)).ArcCosine))return new(Vector2.Normalize(aim),false,false,aim);
        return strike?new(aim*.001f,true,false,aim):new(move,false,false,aim);
    }
}
