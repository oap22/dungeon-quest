using System;
using System.Numerics;

internal sealed class Sanctuary
{
    internal enum Move { Bound, Scrape, Charge, Stunned, Rear, Recover, Ripple, Thorns, Bow, Farewell, Release, Quiet }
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
    int pattern;
    readonly Encounter room;
    internal readonly Foe Stag;
    internal bool Rising=>Stag.Life<=Life/2;
    internal bool Vulnerable=>Phase is Move.Stunned or Move.Recover;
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
        room.Boundary=Floor;
        room.Pattern=Step;
        Begin(defeated?Move.Quiet:Move.Bound,1.6f);
    }

    void Begin(Move move,float duration)
    {
        Phase=move;
        Time=duration;
    }

    void Step(StreetRun hero,Inventory gear,float dt)
    {
        Time=Math.Max(0,Time-dt);
        CrashTime=Math.Max(0,CrashTime-dt);
        Stag.Flash=Math.Max(0,Stag.Flash-dt);
        var offset=hero.Feet-Stag.Enemy;
        var toward=offset.LengthSquared()<.001f?Vector2.UnitY:Vector2.Normalize(offset);
        if(Vulnerable && !Stag.HitThisSwing && hero.Hits(-offset,gear)){
            Stag.HitThisSwing=true;
            room.Damage(Stag,-toward,gear.Item(Inventory.WeaponSlot)=="rusty-sword"?.5f:1,0,false);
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
                if(Time==0)Begin(Move.Scrape,1.4f);
                break;
            case Move.Scrape:
                if(Time>.45f)Direction=toward;
                if(Time==0)Begin(Move.Charge,1.4f);
                break;
            case Move.Charge:
                var next=Stag.Enemy+Direction*dt*(Rising?273:214);
                int struck=Array.FindIndex(Pillars,p=>Vector2.Distance(p,next)<27);
                if(struck>=0){
                    Struck=struck;Cracks[struck]=Math.Min(3,Cracks[struck]+1);CrashTime=CrashSeconds;
                    Begin(Move.Stunned,2.55f);
                    break;
                }
                if(Encounter.Inside(next)!=next || Time==0){
                    Begin(Move.Rear,1.05f);
                    break;
                }
                Stag.Enemy=next;
                if(offset.Length()<26)Hurt();
                break;
            case Move.Stunned:
                if(Time==0)Begin(Move.Rear,1.1f);
                break;
            case Move.Rear:
                if(Time==0){
                    ImpactPoint=Stag.Enemy;Dust=.7f;
                    if(offset.Length()<61)Hurt();
                    Begin(Move.Recover,1.65f);
                }
                break;
            case Move.Recover:
                if(Time>0)break;
                if(Rising && pattern++%2==0){
                    Target=hero.Feet;
                    Begin(Move.Ripple,1.15f);
                }else Begin(Move.Scrape,Rising?1.12f:1.4f);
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
