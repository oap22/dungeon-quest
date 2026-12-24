using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

/// <summary>Ground that is about to hurt, as it is drawn on the floor.</summary>
/// <param name="Key">The same object for as long as it is the same attack.</param>
/// <param name="In">Seconds until it hurts.</param>
/// <param name="Shield">A raised shield stops it from any side.</param>
internal readonly record struct Threat(object Key,Func<Vector2,bool> Covers,float In,bool Shield=false);

/// <summary>A fight that a simulated player can read. It hands over only what a person can see.</summary>
internal interface IBossFight
{
    FoeMind Mind {get;}
    bool Alive {get;}
    int Part {get;}
    IEnumerable<Threat> Threats();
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

/// <summary>What a player does in one frame.</summary>
internal readonly record struct Pad(Vector2 Move,bool Attack=false,bool Guard=false,Vector2 Aim=default);

/// <summary>Walks a simulated player through dangerous ground.</summary>
internal static class Footwork
{
    /// <summary>The way out of danger, or toward the goal if the ground on the way is safe.</summary>
    /// <param name="pace">The way they walk now. A person who runs does not turn round at every step.</param>
    /// <param name="lands">True if a blow falls on this ground about so many seconds from now.</param>
    /// <param name="side">Above 0 it likes to leave to the east, below 0 to the west.</param>
    internal static Vector2 Way(Vector2 feet,Vector2 goal,float near,Func<Vector2,bool> danger,Func<Vector2,Vector2> ground,float side=0,Vector2 pace=default,Func<Vector2,float,bool> lands=null)
    {
        bool Bad(Vector2 p)=>danger(p) || danger(p+new Vector2(5,0)) || danger(p-new Vector2(5,0)) || danger(p+new Vector2(0,5)) || danger(p-new Vector2(0,5));
        bool Free(Vector2 p)=>Vector2.Distance(ground(p),p)<=.5f;
        // A first step into a wall goes nowhere, however little of it is in the way. A traveller moves on one axis at a time.
        bool Starts(Vector2 way)
        {
            Vector2 x=feet+new Vector2(way.X*2,0),y=feet+new Vector2(0,way.Y*2);
            return MathF.Abs(way.X)>.2f && ground(x)==x || MathF.Abs(way.Y)>.2f && ground(y)==y;
        }
        if(Bad(feet)){
            Vector2 best=default;float least=float.MaxValue;
            // A small safe place far away hides between sixteen directions.
            foreach(int ways in new[]{16,64}){
                // How far each way was looked at, and whether something ends it: a wall, or another blow that comes first.
                var seen=new (float Wall,float Blow,bool Ends)[ways];
                for(int i=0;i<ways;i++){float a=i*MathF.Tau/ways;seen[i]=(2,6,!Starts(new(MathF.Cos(a),MathF.Sin(a))));}
                for(float far=8;far<=(ways==16?150:290) && far<least+70;far+=8)for(int i=0;i<ways;i++){
                    if(seen[i].Ends)continue;
                    float a=i*MathF.Tau/ways;
                    var way=new Vector2(MathF.Cos(a),MathF.Sin(a));
                    var p=feet+way*far;
                    float cost=far-way.X*side*far*.6f+Vector2.Distance(p,goal)*.05f-Vector2.Dot(way,pace)*20;
                    if(cost>=least || Bad(p))continue;
                    ref var one=ref seen[i];
                    for(;one.Wall<=far && !one.Ends;one.Wall+=3)one.Ends=!Free(feet+way*one.Wall);
                    if(lands!=null)for(;one.Blow<=far && !one.Ends;one.Blow+=6)one.Ends=lands(feet+way*one.Blow,one.Blow/StreetRun.Speed);
                    if(!one.Ends){least=cost;best=way;}
                }
                if(least<float.MaxValue)break;
            }
            return best;
        }
        var to=goal-feet;
        if(to.Length()<=near)return default;
        to=Vector2.Normalize(to);
        if(!Bad(feet+to*9))return to;
        // Walk round the danger if one of the two sides is free.
        foreach(int d in new[]{1,-1}){var round=new Vector2(-to.Y,to.X)*d;if(!Bad(feet+round*9+to*4) && ground(feet+round*9)==feet+round*9)return Vector2.Normalize(round+to*.3f);}
        return default;
    }
    internal static Vector2 Pace(Visit v)
    {
        float a=v.Hero.TravelDirection*MathF.PI/4;
        return v.Hero.Moving?new(MathF.Cos(a),MathF.Sin(a)):default;
    }
    /// <summary>One frame of a careful player who reads every warning.</summary>
    internal static Pad Careful(Visit v,IBossFight fight)
    {
        var feet=v.Hero.Feet;
        var threats=fight.Threats().ToArray();
        var battle=v.Hero.Fight;
        // Steps that a body in the way would stop are no way out.
        Vector2 Ground(Vector2 p)=>battle.Clear(p,feet)?battle.Constrain(p):p+Vector2.One*9;
        bool Danger(Vector2 p)=>Array.Exists(threats,t=>t.Covers(p));
        bool Lands(Vector2 p,float time)=>Array.Exists(threats,t=>MathF.Abs(t.In-time)<.12f && t.Covers(p));
        // Two short of the longest reach that a dagger has, because a foe that moves away is soon too far.
        float reach=Math.Max(23,WeaponCombat.For(v.Gear.Item(Inventory.WeaponSlot)).Range-6);
        var goal=fight.Target ?? fight.Post;
        var step=fight.Path(feet,goal);
        var move=Way(feet,step,step!=goal?1:fight.Target==null?6:Math.Min(26,reach),Danger,Ground,pace:Pace(v),lands:Lands);
        var aim=goal-feet;
        // A long weapon reaches from far away, so leaving in time comes before another swing.
        bool safe=!Array.Exists(threats,t=>t.In<.7f && t.Covers(feet));
        // The thrust takes a step, so the ground in front must be safe too.
        if(safe && aim!=default && v.Hero.ThrustNext(v.Gear.Item(Inventory.WeaponSlot))){
            var landing=feet+Vector2.Normalize(aim)*StreetRun.ThrustStep;
            safe=!Array.Exists(threats,t=>t.In<.7f && t.Covers(landing));
        }
        bool strike=fight.Target!=null && aim.Length()<reach && v.Hero.SwingTime<=0 && safe;
        // Nobody runs in the middle of a swing from something that is still far off.
        if(safe && fight.Target!=null && v.Hero.SwingTime>0 && v.Hero.SwingProgress<=14/23f && aim.Length()<reach+6 && Danger(feet))return new(default,false,false,aim);
        // A blow goes where the traveller looks. Whoever came along a wall turns to the foe first.
        if(strike && aim!=default && !Encounter.InArc(aim,v.Hero.Facing,WeaponCombat.For(v.Gear.Item(Inventory.WeaponSlot)).ArcCosine))return new(Vector2.Normalize(aim),false,false,aim);
        return strike?new(aim*.001f,true,false,aim):new(move,false,false,aim);
    }
}
