using System;
using System.Linq;
using System.Numerics;

internal sealed class Sanctuary
{
    internal enum Move { Bound, Scrape, Charge, Stunned, Rear, Recover, Ripple, Thorns, Bow, Farewell, Release, Quiet, Prowl }
    internal Move Phase {get;private set;}
    internal float Time {get;private set;}
    internal Vector2 Target {get;private set;}
    internal Vector2 Direction {get;private set;}=Vector2.UnitY;
    internal static readonly Vector2[] Pillars={new(139,111),new(341,111),new(139,192),new(341,192)};
    internal static readonly Vector2 Altar=new(240,130);
    internal const int Life=8;
    internal Vector2? ImpactPoint;
    internal float Dust;
    /// <summary>Last pillar hit by a charge, and how badly each one is broken.</summary>
    internal int Struck {get;private set;}
    internal readonly int[] Cracks=new int[4];
    internal const float CrashSeconds=1.3f;
    internal float CrashTime {get;private set;}
    internal const float BowSeconds=3.4f, ReleaseSeconds=3.2f;
    internal bool Ending=>Phase is Move.Bow or Move.Farewell or Move.Release;
    int lineIndex;
    internal (string Speaker,string Text) Farewell=>Phase!=Move.Farewell?("",""):lineIndex switch{
        0=>("Aldren","Listen. Do you hear it?"),
        1=>("Traveller","The wheel. It's turning again."),
        _=>("Aldren","I'd forgotten the sound. Thank you.")
    };
    internal void NextLine()
    {
        if(Phase==Move.Farewell && ++lineIndex==3)Begin(Move.Release,ReleaseSeconds);
    }
    int pattern,strays;
    bool chained,shaken,rooting;
    readonly Encounter room;
    internal readonly Foe Stag;
    internal bool Rising=>Stag.Life<=Life/2;
    internal bool Vulnerable=>Phase is Move.Stunned or Move.Recover;
    // The body on the ground: as long as it is drawn, and a little deeper behind than in front.
    static readonly Vector2 tail=new(-30,-15),chest=new(30,3);
    /// <summary>The point of the body nearest to p.</summary>
    internal Vector2 Flank(Vector2 p)=>Vector2.Clamp(p,Stag.Enemy+tail,Stag.Enemy+chest);
    /// <summary>A charge hurts a little inside the drawn body, so a near miss is a miss.</summary>
    bool Tramples(Vector2 p)=>Vector2.Distance(p,Vector2.Clamp(p,Stag.Enemy+new Vector2(-14,-8),Stag.Enemy+new Vector2(14,2)))<13;
    /// <summary>A standing stag is solid. A running one is not, so it can never trap the hero.</summary>
    bool Solid=>Stag.Life>0 && Phase is not (Move.Charge or Move.Prowl);
    /// <summary>Where a swing last glanced off the bark, and how long the spark still shows.</summary>
    internal Vector2 GlancePoint {get;private set;}
    internal float Glance {get;private set;}
    internal const float GlanceSeconds=.3f;
    Vector2 Ground(Vector2 p)
    {
        p=Floor(p);
        // Only steps of the hero are stopped: shots pass, and a hero who is already inside may walk out.
        const float room=5;
        if(!Solid || Vector2.Distance(p,feet)>8 || Vector2.Distance(Flank(feet),feet)<room)return p;
        var d=p-Flank(p);
        if(d.Length()>=room)return p;
        d=d.LengthSquared()<.01f?feet-Stag.Enemy:d;
        d=d.LengthSquared()<.01f?Vector2.UnitY:Vector2.Normalize(d);
        return p+d*room;
    }
    Vector2 feet;
    internal static Vector2 Floor(Vector2 p)
    {
        p=Encounter.Inside(p);
        foreach(var pillar in Pillars){
            var d=p-pillar;
            if(d.LengthSquared()<16*16)p=pillar+(d==Vector2.Zero?Vector2.UnitY:Vector2.Normalize(d))*16.01f;
        }
        return p;
    }

    internal Sanctuary(Encounter encounter,bool defeated)
    {
        room=encounter;
        room.SignatureAllowed=_=>Vulnerable;
        Stag=new Foe{Life=defeated?0:Life,Enemy=Altar};
        room.Foes=new[]{Stag};
        room.Boundary=Ground;
        room.Pattern=Step;
        Begin(defeated?Move.Quiet:Move.Bound,1.6f);
    }

    void Begin(Move move,float duration)
    {
        Phase=move;
        Time=duration;
    }

    // Between attacks the stag trots to open ground, so a pillar never holds it.
    internal const float Berth=44;
    static readonly Vector2[] stances=(from x in new[]{62f,190,240,290,418} from y in new[]{88f,150,214} select new Vector2(x,y)).ToArray();
    static float Gap(Vector2 p)=>Pillars.Min(q=>Vector2.Distance(p,q));
    /// <summary>Distance from the nearest pillar to the straight line between two points.</summary>
    static float Lane(Vector2 a,Vector2 b)=>Pillars.Min(q=>{
        var line=b-a;
        float t=Math.Clamp(Vector2.Dot(q-a,line)/Math.Max(.01f,line.LengthSquared()),0,1);
        return Vector2.Distance(q,a+line*t);
    });
    void Prowl(Vector2 hero)
    {
        // Keep a running distance from the hero. The angry stag also wants a clear lane.
        Target=stances.Where(p=>Encounter.Inside(p)==p && Gap(p)>=Berth).MinBy(p=>
            Math.Abs(Vector2.Distance(p,hero)-135)+.1f*Vector2.Distance(p,Stag.Enemy)
            +(Vector2.Distance(p,Stag.Enemy)<110?120:0)+(Lane(p,hero)<30?Rising?160:90:0));
        Begin(Move.Prowl,2.2f);
    }
    void Trot(float dt)
    {
        var way=Target-Stag.Enemy;
        float stride=(Rising?158:128)*dt;
        if(way.Length()<=stride){Time=0;return;}
        way=Vector2.Normalize(way);
        var post=Pillars.MinBy(q=>Vector2.DistanceSquared(q,Stag.Enemy));
        var away=Stag.Enemy-post;
        float gap=away.Length();
        if(gap<Berth && Vector2.Dot(way,post-Stag.Enemy)>0){
            // Pass on the side that already leads to the goal.
            away=gap<.01f?Vector2.UnitY:away/gap;
            var side=new Vector2(-away.Y,away.X);
            if(Vector2.Dot(side,way)<0)side=-side;
            way=Vector2.Normalize(side+away*(Berth-gap)/20);
        }
        Direction=way;
        Stag.Enemy=Encounter.Inside(Stag.Enemy+way*stride);
    }

    void Step(StreetRun hero,Inventory gear,float dt)
    {
        Time=Math.Max(0,Time-dt);
        CrashTime=Math.Max(0,CrashTime-dt);
        Stag.Flash=Math.Max(0,Stag.Flash-dt);
        var offset=hero.Feet-Stag.Enemy;
        var toward=offset.LengthSquared()<.001f?Vector2.UnitY:Vector2.Normalize(offset);
        feet=hero.Feet;
        Glance=Math.Max(0,Glance-dt);
        // Measure from the nearest side of the body, not from its middle.
        var side=Flank(hero.Feet);
        var reach=side-hero.Feet;
        if(reach.LengthSquared()<1)reach=-toward;
        if(Stag.Life>0 && !Stag.HitThisSwing && hero.Hits(reach,gear)){
            Stag.HitThisSwing=true;
            if(Vulnerable)room.Damage(Stag,-toward,gear.Item(Inventory.WeaponSlot)=="rusty-sword"?.5f:1,0,false);
            else{Glance=GlanceSeconds;GlancePoint=side;}
        }
        if(Stag.Life<=0){
            if(Phase==Move.Bow && Time==0)Begin(Move.Farewell,0);
            else if(Phase==Move.Release && Time==0)Begin(Move.Quiet,0);
            else if(!Ending && Phase!=Move.Quiet){
                room.Shot=null;
                Begin(Move.Bow,BowSeconds);
            }
            return;
        }
        void Hurt()=>room.ResolveHit(hero,gear,-toward,Encounter.AttackKind.Melee,1);
        switch(Phase){
            case Move.Bound:
                if(Time==0)Prowl(hero.Feet);
                break;
            case Move.Prowl:
                Trot(dt);
                if(Time>0)break;
                if(rooting){
                    rooting=false;
                    Target=hero.Feet;
                    Begin(Move.Ripple,1.15f);
                }else Begin(Move.Scrape,Rising?1.12f:1.4f);
                break;
            case Move.Scrape:
                if(Time>.45f)Direction=toward;
                if(Time>0)break;
                // A pillar right in front of the antlers is no charge. Find better ground.
                if(strays<2 && Lane(Stag.Enemy,Stag.Enemy+Direction*40)<27){strays++;Prowl(hero.Feet);}
                else{strays=0;Begin(Move.Charge,1.4f);}
                break;
            case Move.Charge:
                var next=Stag.Enemy+Direction*dt*(Rising?273:214);
                int struck=Array.FindIndex(Pillars,p=>Vector2.Distance(p,next)<27 && Vector2.Dot(p-Stag.Enemy,Direction)>0);
                if(struck>=0){
                    shaken=true;Struck=struck;Cracks[struck]=Math.Min(3,Cracks[struck]+1);CrashTime=CrashSeconds;
                    // The stag shakes off a second blow on the same stone sooner.
                    Begin(Move.Stunned,Rising || Cracks[struck]>1?1.9f:2.55f);
                    break;
                }
                if(Encounter.Inside(next)!=next || Time==0){
                    // The angry stag wheels round once and charges again.
                    if(Rising && !chained){chained=true;Begin(Move.Scrape,.9f);}
                    else Begin(Move.Rear,1.05f);
                    break;
                }
                Stag.Enemy=next;
                if(Tramples(hero.Feet))Hurt();
                break;
            case Move.Stunned:
                if(Time==0)Begin(Move.Rear,1.1f);
                break;
            case Move.Rear:
                if(Time==0){
                    ImpactPoint=Stag.Enemy;Dust=.7f;
                    if(offset.Length()<61)Hurt();
                    chained=false;
                    // A stunned stag has already given its opening. It leaves the pillar sooner.
                    Begin(Move.Recover,shaken?1:1.65f);
                    shaken=false;
                }
                break;
            case Move.Recover:
                if(Time>0)break;
                rooting=Rising && pattern++%2==0;
                Prowl(hero.Feet);
                break;
            case Move.Ripple:
                if(Time==0){
                    if(Vector2.Distance(hero.Feet,Target)<34)Hurt();
                    Begin(Move.Thorns,1.2f);
                }
                break;
            case Move.Thorns:
                if(Time==0){
                    room.Shot=new Bolt{Position=Stag.Enemy,Direction=toward};
                    Begin(Move.Recover,1.4f);
                }
                break;
        }
    }
}
