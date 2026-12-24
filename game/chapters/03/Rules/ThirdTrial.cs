using System;
using System.Numerics;

internal sealed partial class ThirdTrial(Visit visit):Trial(visit)
{
    internal float Clock;
    internal Vector2 Target;
    /// <summary>The regular enemies of this hall.</summary>
    internal Horde Horde {get;private set;}
    internal int Tier=>Math.Clamp(Rank-3,0,2);
    internal override bool SignatureAllowed(Foe foe)=>Horde!=null?Horde.Reachable(foe):!Sentinel || ShieldGone;
    internal override bool LungeOnly(Foe foe)=>Horde!=null && Horde.Lunged(foe);
    internal override bool Floats(Foe foe)=>Horde?.Floats(foe)==true;
    internal override bool Movable(Foe foe)=>Horde!=null?Horde.Movable(foe):!Sentinel;
    internal override string Kind(Foe foe)=>Horde!=null?Horde.KindOf(foe):Species;
    internal override string Prompt
    {
        get{
            if(Battle.Cleared)return DevicePrompt;
            if(Sentinel)return ShieldPrompt;
            return "";
        }
    }
    internal override bool Use()
    {
        if(Battle.Cleared)return UseDevice();
        if(Sentinel && ShieldPrompt!=""){ShieldGone=true;return true;}
        return false;
    }
    internal override void Collected()=>World.ThirdFarewell(Species);
    internal override void Start(bool cleared)
    {
        SetDevice();
        if(cleared||Species=="")return;
        if(ThirdFolk.Hall(World.Chamber.Name) is {} folk){Horde=Horde.InHall(World,1,folk);return;}
        var f=new Foe{Enemy=new(240,105),Life=Species=="Winter Knight"?4:2};
        Battle.Foes=new[]{f};
    }
    internal override void Tick(StreetRun hero,Inventory gear,float dt)
    {
        if(Battle.Cleared){StepDevice(dt);return;}
        Clock+=dt;
        if(Horde!=null){Horde.Tick(hero,gear,dt);return;}
        foreach(var f in Battle.Foes) f.Flash=Math.Max(0,f.Flash-dt);
        var boss=Battle.Foes[0];if(boss.Life<=0){foreach(var echo in Battle.Foes)echo.Life=0;return;}
        if(Sentinel){SentinelStep(boss,dt);return;}
        // The Winter Knight still fights the plain way.
        var delta=World.Feet-boss.Enemy;var dir=Unit(delta);
        Strike(boss);
        if(boss.Frozen>0)return;
        dt=Battle.Pace(boss,dt);
        if(boss.Attack<=0&&delta.Length()<120 && Battle.Starts(boss))boss.Attack=1.8f;
        if(boss.Attack>0){boss.Attack=Math.Max(0,boss.Attack-dt);if(delta.Length()<48 && boss.Attack is >.65f and <.72f)Hit(boss.Enemy);}
        if(delta.Length()>54 && !Battle.Unseen)boss.Enemy=Visit.FloorPoint(boss.Enemy+dir*dt*28);
    }
}
