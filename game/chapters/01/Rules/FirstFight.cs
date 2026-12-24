using System;
using System.Numerics;

/// <summary>The fight before the game. Something in the dark learns which way the traveller dodges.</summary>
/// <remarks>
/// It cannot be won. The light goes out after about half a minute, always between two strikes.
/// Movement, swings, blocks and damage all come from the shared combat rules.
/// </remarks>
internal sealed class FirstFight
{
    internal enum Move { Black, Gap, Sweep, Shadow, Strike, Linger, Still, Lights, Stopped, Word, Rain, Title, Done }
    internal const int LightCount=7;
    internal const float FightSeconds=27, FirstLesson=9, LastLesson=18;
    const float BlackSeconds=1.2f,StillSeconds=1.8f,LightSeconds=.2f;
    internal const float TitleSeconds=5;
    // One entry for each part of the fight: slow, learning, guessing.
    static readonly float[] gaps={.8f,.5f,.4f},sweeps={1.6f,1.1f,1f},warnings={.8f,.68f,.62f},lingers={1f,.6f,.55f};
    const float StrikeSeconds=.14f;
    // The strike covers a lane along its direction. It reaches further on the side the traveller likes.
    internal const float Near=16,Wide=88,Even=22,Behind=34,FarBehind=82;

    internal readonly Encounter Battle;
    internal Move Phase {get;private set;}
    internal float Time {get;private set;}
    internal float Fought {get;private set;}
    /// <summary>The light that goes dark last. The strike comes from there.</summary>
    internal int Source {get;private set;}
    internal Vector2 Origin {get;private set;}
    /// <summary>The side the strike reaches for: -1 left, 1 right, 0 both.</summary>
    internal int Side {get;private set;}
    /// <summary>The side the traveller dodges to, from -1 to 1. It follows the last few dodges.</summary>
    internal float Habit {get;private set;}
    internal int Strikes {get;private set;}
    internal int Landed {get;private set;}
    internal int Wounds {get;private set;}
    internal bool Lost {get;private set;}
    internal bool Moved,Struck,Guarded,Dodged;
    internal Vector2 StillAt {get;private set;}
    float life=1000;
    readonly Random random=new(1937);

    internal FirstFight()
    {
        Battle=new Encounter{Foes=new[]{new Foe{Life=life,Below=true}},Boundary=p=>p,Pattern=Step,SignatureAllowed=_=>false};
        Source=2; // To the east, where the first swing goes.
    }

    internal int Part=>Fought<FirstLesson?0:Fought<LastLesson?1:2;
    internal bool Fighting=>Phase is >=Move.Gap and <=Move.Linger;
    internal bool Warning=>Phase is Move.Shadow or Move.Strike;
    internal float WarningSeconds=>warnings[Part];
    internal float SweepSeconds=>sweeps[Part];
    /// <summary>Where a light hangs, measured from the middle of the window.</summary>
    internal static Vector2 Light(int i)
    {
        float angle=(i%LightCount)*MathF.Tau/LightCount-MathF.PI/2;
        return new(MathF.Cos(angle)*285,MathF.Sin(angle)*146);
    }
    /// <summary>From the traveller towards the light the strike comes from.</summary>
    internal Vector2 Toward=>Vector2.Normalize(Light(Source));
    /// <summary>The traveller's right hand when facing the strike.</summary>
    internal Vector2 Across=>new(-Toward.Y,Toward.X);
    internal (float From,float To) Lane=>Side==0?(-Even,Even):Side>0?(-Near,Wide):(-Wide,Near);
    internal bool Covers(Vector2 feet)
    {
        var d=feet-Origin;
        float across=Vector2.Dot(d,Across),back=-Vector2.Dot(d,Toward);
        var (from,to)=Lane;
        return across>=from && across<=to && back<=(Side==0?Behind:FarBehind);
    }
    internal bool Lit(int i)
    {
        switch(Phase){
            case Move.Gap:return true;
            // The dark runs round the ring and stops on the light it will strike from.
            case Move.Sweep:return (i-Source-1+2*LightCount)%LightCount>=(int)(Time/SweepSeconds*LightCount);
            case Move.Shadow or Move.Strike:return false;
            case Move.Linger:return i!=Source;
            case Move.Still:return true;
            case Move.Lights:return i>=(int)(Time/LightSeconds);
            default:return false;
        }
    }
    internal bool Lantern=>Fighting || Phase==Move.Still || Phase==Move.Lights && Time<LightCount*LightSeconds+.5f;
    internal bool Raining=>Phase is not (Move.Stopped or Move.Word);
    /// <summary>How far the reflection has gone ahead, from 0 to 1. Only in the last part.</summary>
    internal float Ahead
    {
        get {
            if(Part<2 || Side==0)return 0;
            float t=Phase switch{Move.Shadow=>Time/.3f,Move.Strike=>1,Move.Linger=>1-Time/.3f,_=>0};
            t=Math.Clamp(t,0,1);
            return t*t*(3-2*t);
        }
    }

    void Next(Move move){Phase=move;Time=0;}
    /// <summary>Time outside the shared combat step. Returns true once, when the picture comes up.</summary>
    internal bool Advance(float dt,Vector2 feet)
    {
        Time+=dt;
        if(Fighting)Fought+=dt;
        switch(Phase){
            case Move.Black when Time>=BlackSeconds:
                // It is already within reach, so the first swing hits something.
                Origin=feet;Next(Move.Linger);
                return true;
            case Move.Still when Time>=StillSeconds:Next(Move.Lights);break;
            case Move.Lights when Time>=LightCount*LightSeconds+.9f:Next(Move.Stopped);break;
            case Move.Stopped when Time>=1:Next(Move.Word);break;
            case Move.Word when Time>=2:Next(Move.Rain);break;
            case Move.Rain when Time>=.8f:Next(Move.Title);break;
            case Move.Title when Time>=TitleSeconds:Next(Move.Done);break;
        }
        return false;
    }
    internal void Skip()
    {
        if(Phase<Move.Rain)Next(Move.Rain);
        else if(Phase==Move.Title && Time>1.5f)Next(Move.Done);
    }
    void End(StreetRun hero)
    {
        StillAt=hero.Feet;
        Battle.Foes[0].Below=true;
        Next(Move.Still);
    }

    void Step(StreetRun hero,Inventory gear,float dt)
    {
        var it=Battle.Foes[0];
        it.Flash=Math.Max(0,it.Flash-dt);
        Moved|=hero.Moving;
        Struck|=hero.SwingTime>0 && Fought>.6f;
        Guarded|=hero.Guarding(gear);
        if(!Fighting)return;
        switch(Phase){
            case Move.Gap:
                if(Time<gaps[Part])break;
                if(Fought>=FightSeconds){End(hero);break;}
                Source=(Source+random.Next(2,LightCount-1))%LightCount;
                Next(Move.Sweep);
                break;
            case Move.Sweep:
                if(Time<SweepSeconds)break;
                Origin=hero.Feet;
                Side=0;
                if(Part>0){
                    Side=MathF.Abs(Habit)<.05f?random.Next(2)*2-1:MathF.Sign(Habit);
                    // By now it only guesses, and one guess in four is wrong.
                    if(Part==2 && random.Next(4)==0)Side=-Side;
                }
                Next(Move.Shadow);
                break;
            case Move.Shadow:
                if(Time>=WarningSeconds){Land(hero,gear);Next(Move.Strike);}
                break;
            case Move.Strike:
                if(Time>=StrikeSeconds)Next(Move.Linger);
                break;
            case Move.Linger:
                it.Enemy=Origin+Toward*24;
                if(Battle.Strike(it,hero,gear,Toward)){
                    // Steel on something. It pulls back at once.
                    it.Life=life;
                    Wounds++;
                    Next(Move.Gap);
                }else if(Time>=lingers[Part])Next(Move.Gap);
                break;
        }
        if(hero.Hearts<=0){
            // Losing early leads to the same end. The shared rules would restart a practice room here.
            hero.ChangeHealth(.5f);
            Lost=true;
            End(hero);
        }
    }
    void Land(StreetRun hero,Inventory gear)
    {
        Strikes++;
        float across=Vector2.Dot(hero.Feet-Origin,Across);
        if(MathF.Abs(across)>9)Habit+=.4f*(MathF.Sign(across)-Habit);
        if(!Covers(hero.Feet)){Dodged=true;return;}
        Battle.ResolveHit(hero,gear,Toward,Encounter.AttackKind.Melee,Part==0?.5f:.75f);
        if(!Battle.Blocked)Landed++;
    }
}

public sealed partial class Visit
{
    internal FirstFight Vision {get;private set;}
    /// <summary>A new game. It opens in the middle of a fight that somebody already lost.</summary>
    internal static Visit Begin()
    {
        var v=new Visit{Vision=new(),Map=Place.Dark,Scene=Beat.Free,Feet=new(240,150)};
        v.Gear.Slots[Inventory.WeaponSlot]="sword";
        v.Gear.Slots[Inventory.ShieldSlot]="shield";
        v.Gear.Slots[Inventory.ClothingSlot]="armor";
        v.Hero.EnterEncounter(v.Vision.Battle,v.Feet,0);
        v.Follow(1);
        return v;
    }
    void StepDark(float dt,Vector2 input,bool attack,bool guard,Vector2 aim)
    {
        if(Vision.Advance(dt,Hero.Feet))Hero.Swing(Gear);
        bool control=Vision.Fighting || Vision.Phase is FirstFight.Move.Still or FirstFight.Move.Lights;
        if(control){
            Hero.GuardHeld=guard;
            Hero.AimGuard(aim,Gear);
            if(attack)Hero.Swing(Gear);
            Hero.Step(input,false,dt,Gear);
            Feet=Hero.Feet;
            Moving=Hero.Moving;
        }
        Follow(1);
        if(Vision.Phase==FirstFight.Move.Done)WalkIn();
    }
    // The same person comes up the road with empty hands.
    void WalkIn()
    {
        Vision=null;
        Array.Clear(Gear.Slots);
        Hero.ChangeHealth(Hero.MaxHearts);
        Map=Place.Road;Feet=RoadStart;Facing="e";
        Hero.EnterEncounter(null,Feet,0);
        Next(Beat.Arrival);
        Follow(1);
    }
}
