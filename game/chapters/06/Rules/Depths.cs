using System;
using System.Numerics;

// Chapter VI, under the last puddle.
public sealed partial class Visit
{
    internal Below Deep {get;private set;}
    static partial void RegisterSixth()=>HasDepths=true;
    internal void GoDown()=>Descend();
    partial void Descend()
    {
        // Potions and gear stay in the pack. The save keeps the traveller beside the puddle.
        Progress.Health=EarnedHearts;
        Hero.MaxHearts=EarnedHearts;
        Deep=new Below(this,Progress.Depth);
        Map=Place.Dark;Under=true;
        Next(Beat.Free);
        Enter();
        Facing="n";
        void Enter(){Feet=Deep.Start;Hero.EnterEncounter(Deep.Battle,Feet,6);Follow(1);}
    }
    partial void StepDepths(float dt,Vector2 input,bool attack,bool guard,Vector2 aim)
    {
        if(Deep.Advance(dt)){
            Progress.Deaths++;
            Feet=Deep.Start;
            Hero.EnterEncounter(Deep.Battle,Feet,6);
            Follow(1);
        }
        if(Deep.Over){Surface();return;}
        if(Hero.Hearts<=0){
            if(Practice!=null)Practice.Fell=true;
            return;
        }
        bool free=Deep.Now!=Below.Part.Asleep;
        Hero.Upgrade=Progress.Temper.TryGetValue(Gear.Item(Inventory.WeaponSlot),out int temper)?temper:0;
        Hero.GuardHeld=guard && free;
        Hero.AimGuard(aim,Gear);
        if(attack && free)Hero.Swing(Gear);
        Hero.Step(free?input:Vector2.Zero,false,dt,Gear);
        Feet=Hero.Feet;
        Moving=Hero.Moving;
        Progress.Health=EarnedHearts;
        // Between the lights the window stands still, so every strike stays in view.
        var middle=Deep.Now==Below.Part.Walk?Feet-new Vector2(240,150):new Vector2(0,-18);
        Camera=Vector2.Lerp(Camera,middle,Deep.Now==Below.Part.Walk?1:1-MathF.Exp(-dt*4));
    }
    /// <summary>Three hearts, a dry village, and everything that was lost.</summary>
    void Surface()
    {
        Deep=null;Under=false;
        Progress.Returned=true;Progress.Depth=0;
        Progress.Farewell=2; // Pip wants the puddle again.
        Hero.MaxHearts=EarnedHearts;
        Hero.EnterEncounter(null,Puddle,2);
        RestAtInn();
        // North of the puddle, where nobody stands in the way.
        Transfer(Place.Bridge,Puddle-new Vector2(0,23),"s");
    }
    partial void ValidateDepths()
    {
        if(Progress.Depth is <0 or >2 || Progress.Depth>0 && !Progress.Rippled || Progress.Rippled && !Progress.Blessed ||
           Progress.Returned && !Progress.Rippled || Progress.Toll==null)
            throw new System.IO.InvalidDataException("Invalid depth");
        foreach(var (name,hearts) in Progress.Toll)
            if(Array.IndexOf(Below.Guardians,name)<0 || !(hearts>=0))throw new System.IO.InvalidDataException("Invalid toll");
    }
}
