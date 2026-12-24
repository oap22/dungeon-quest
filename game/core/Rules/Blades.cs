using System;
using System.Numerics;

// The warrior sword, the needle, the rapier and Dawnbringer. The numbers here are first numbers for a playtest.
public sealed partial class Encounter
{
    /// <summary>This foe has not begun an attack. A fight that marks its blows by itself has to say so.</summary>
    internal Func<Foe,bool> Poised;
    /// <summary>The needle hit this foe cleanly.</summary>
    internal Action<Foe> Bared;
    internal const float PrickSeconds=.35f;
    /// <summary>A thrust that arrives before the attack begins, from a hand that does not shake.</summary>
    internal bool Clean(StreetRun hero,string weapon,Foe foe)=>weapon=="needle" && hero.Shaken<=0 &&
        (Poised?.Invoke(foe) ?? (Gallery?Shot==null:foe.Attack<=0));

    /// <summary>What the rapier gave back last: its damage, its age, and where it landed.</summary>
    internal float Answer,AnswerAge=9;
    internal Vector2? AnswerAt;
    /// <summary>The answer is as big as the blow.</summary>
    internal static float Reply(float hearts)=>Math.Clamp(hearts*4,2,4);

    /// <summary>The light shows whoever hides near the traveller, also behind a door.</summary>
    void Illuminate(StreetRun hero)
    {
        hero.OpenDawn();
        foreach(var foe in Foes)
            if(foe.Below && Lunged(foe) && hero.Shows(foe.Enemy))foe.Shown=StreetRun.DawnSeconds;
    }

    // What these swings still do before they end.
    void Finish(StreetRun hero,string weapon,float dt)
    {
        AnswerAge+=dt;
        foreach(var foe in Foes){
            foe.Shown=Math.Max(0,foe.Shown-dt);
            foe.Pricked=Math.Max(0,foe.Pricked-dt);
        }
        if(hero.SwingTime<=0)return;
        float frame=23*hero.SwingProgress;
        if(hero.Thrusts(weapon) && frame<11)hero.StepIn(StreetRun.ThrustStep*dt/(hero.SwingDuration*11/23));
        // A long thin thrust into nothing leaves the traveller open.
        if(weapon=="needle" && frame>14 && !hero.Touched && !Cleared){
            hero.Touched=true;
            hero.Stumble(hero.SwingTime+StreetRun.MissSeconds);
        }
    }
}

public sealed partial class Visit
{
    internal static readonly Vector2 NeedleWall=new(96,40);
    /// <summary>The needle is still in the wall.</summary>
    internal bool NeedleHangs=>Progress.Area=="keep/5" && !Progress.Needle && Progress.Clears.Contains("keep/5");
    internal void PullNeedle()
    {
        if(!NeedleHangs)return;
        Progress.Needle=true;
        Award("needle");
        // It is already in the hand that pulled it out.
        int at=Array.FindIndex(Gear.Slots,Inventory.WeaponSlot+1,item=>item=="needle");
        if(at<0)at=Array.FindIndex(Gear.Slots,item=>item=="needle");
        if(at>=0 && at!=Inventory.WeaponSlot)Gear.Equip(at);
        Challenge?.Hears();
    }
}
