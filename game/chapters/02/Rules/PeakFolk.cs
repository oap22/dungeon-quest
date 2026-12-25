using System;
using System.Numerics;

/// <summary>The Peaks are one body with one heart. Every blow lands on its beat.</summary>
internal abstract class PeakFiend(string kind,float x,float y,float life):Fiend(kind,x,y,life)
{
    internal const float Beat=1.6f;
    /// <summary>How far the heart is from its last beat, from 0 to 1.</summary>
    internal static float Pulse(float clock)=>clock/Beat%1;
    // The warning starts so that the blow falls on the beat. A late one waits for the next beat.
    internal override float LateBy=>Beat;
    protected bool InTime
    {
        get{
            float land=(Horde.Clock+Blow.Warn)%Beat;
            return land<.05f || land>Beat-.02f;
        }
    }
}

/// <summary>Still digs. The lamp flares, then the pick lands on the beat.</summary>
internal sealed class Miner(float x,float y,float life):PeakFiend("Miner",x,y,life)
{
    internal override Timing Blow=>new(.95f,.14f,.75f);
    internal override Ground Cover=>new(global::Cover.Arc,47,.95f);
    internal override bool Wants(float far)=>far<44 && InTime;
    internal override void Wander(float far,float dt){if(far>30)Approach(44,dt);}
}

/// <summary>A drop of night sky. Its planets hurt when they swing out, and it breaks into two.</summary>
internal sealed class Galaxy(float x,float y,float life,bool small=false):PeakFiend("Slime",x,y,life)
{
    internal readonly bool Small=small;
    internal float Turn;
    /// <summary>The way the planets go around: 1 or -1.</summary>
    internal int Spin=1;
    internal int Planets=>Small?2:3;
    internal const float Size=9;
    internal override Timing Blow=>new(.8f,1.7f,.9f);
    internal override Ground Cover=>new(global::Cover.None);
    internal override float Follows=>.3f;
    internal override int Rank=>Small?1:0;
    /// <summary>How far out the planets go. They rest close to the body.</summary>
    internal float Orbit=>Warning?15+7*Ready:Striking?22+(Reach-Size-26)*MathF.Sin(MathF.PI*Swept):15;
    /// <summary>The farthest ground that a planet can touch.</summary>
    internal float Reach=>Small?53:65;
    internal Vector2 Planet(int i)
    {
        float a=Turn+i*MathF.Tau/Planets;
        return Body.Enemy+new Vector2(MathF.Cos(a),MathF.Sin(a)*.8f)*Orbit;
    }
    internal override bool Wants(float far)=>far<72 && InTime;
    internal override void Wander(float far,float dt){if(far>26)Approach(Small?46:34,dt);}
    internal override void Tick(float dt)
    {
        if(Warning && Pick!=null && Ready<.3f)Spin=Pick.Output==Wit.West?-1:Pick.Output==Wit.East?1:Spin;
        Turn+=dt*Spin*(Striking?3.3f:1.2f);
    }
    internal override bool Covers(Vector2 spot,float spare=0)
    {
        for(int i=0;i<Planets;i++)if(Vector2.Distance(spot,Planet(i))<Size+4+spare)return true;
        return false;
    }
    // Step in between them, or stay outside. A planet that comes closer is the danger.
    internal override bool Threatens(Vector2 spot)
    {
        if(Warning)return Ready>=Follows && Vector2.Distance(spot,Body.Enemy)<Reach+3;
        if(!Striking)return false;
        for(int i=0;i<Planets;i++){
            float a=Turn+i*MathF.Tau/Planets;
            for(float ahead=0;ahead<.35f;ahead+=.07f)
                if(Vector2.Distance(spot,Body.Enemy+new Vector2(MathF.Cos(a+Spin*ahead*3.3f),MathF.Sin(a+Spin*ahead*3.3f)*.8f)*Math.Max(Orbit,30))<Size+7)return true;
        }
        return false;
    }
    internal override void Beaten()
    {
        if(Small)return;
        for(int d=-1;d<=1;d+=2)Horde.Add(new Galaxy(Body.Enemy.X,Body.Enemy.Y,1,true){Spin=d,Awake=0,Rest=.9f,Turn=d,
            Body={Enemy=Horde.Step(Body.Enemy,Body.Enemy+new Vector2(d*24,0))}});
    }
}

/// <summary>A star that died inside the body. On each beat it pulls. Then it throws back what it swallowed.</summary>
internal sealed class HollowStar(float x,float y,float life):PeakFiend("Hollow Star",x,y,life)
{
    internal const float Pulls=128;
    float last;
    internal float Tug;
    internal override Timing Blow=>new(1.05f,.5f,.9f);
    internal override Ground Cover=>new(global::Cover.Line,168,11);
    internal override string Art=>"Beetle";
    internal override int Lift=>5;
    internal override bool Wants(float far)=>far<150 && Awake>2.2f && InTime;
    internal override float Pause=>1.7f;
    internal override void Wander(float far,float dt){if(far>104-22*Knows(Habit.Distance))Approach(26,dt);}
    internal override void Tick(float dt)
    {
        Tug=Math.Max(0,Tug-dt*2.4f);
        float pulse=Pulse(Horde.Clock);
        if(pulse<last && Gap.Length()<Pulls && Body.Attack<=0)Tug=1;
        last=pulse;
        // It pulls softly, so one who walks away gets away.
        if(Tug>0 && Gap.Length()>24)Hero.PullTo(Body.Enemy,58*Tug*dt);
    }
    /// <summary>How far the thrown stone has come.</summary>
    internal float Thrown=>Cover.Far*Swept;
    internal override bool Covers(Vector2 spot,float spare=0)
    {
        if(spare>0)return base.Covers(spot,spare);
        return Vector2.Distance(spot,Body.Enemy+Aim*Thrown)<14;
    }
    // The stone is wider than the line that it follows.
    internal override (Vector2,Ground) Marked=>(Body.Enemy,Cover with {Far=Cover.Far+14,Wide=14});
}

/// <summary>A star with an eye, on a nerve. It opens on the beat and burns what it looks at.</summary>
internal sealed class StarEyed(float x,float y,float life):PeakFiend("Star Eye",x,y,life)
{
    internal override Timing Blow=>new(1.0f,1.15f,1.1f);
    internal override Ground Cover=>new(global::Cover.Line,176,12);
    internal override string Art=>"Bat";
    internal override int Lift=>8;
    internal override bool Magic=>true;
    internal override bool Wants(float far)=>far<158 && InTime;
    internal override void Wander(float far,float dt)
    {
        if(far<74)Walk(-Aim,34,dt);
        else if(far>130)Approach(38,dt);
        else Walk(new(-Aim.Y,Aim.X),22,dt);
    }
    // The look follows, but slower than a traveller walks around it.
    internal override void Lunge(float dt)
    {
        float turn=MathF.IEEERemainder(MathF.Atan2(Gap.Y,Gap.X)-MathF.Atan2(Aim.Y,Aim.X),MathF.Tau),most=.42f*dt;
        float a=MathF.Atan2(Aim.Y,Aim.X)+Math.Clamp(turn,-most,most);
        Aim=new(MathF.Cos(a),MathF.Sin(a));
    }
}
