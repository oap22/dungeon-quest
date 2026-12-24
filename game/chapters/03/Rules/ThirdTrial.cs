using System;
using System.Numerics;

internal sealed partial class ThirdTrial(Visit visit):Trial(visit)
{
    internal float Clock,Window;
    /// <summary>The regular enemies of this hall.</summary>
    internal Horde Horde {get;private set;}
    internal int Cycle;
    internal bool Nerath=>Species=="Nerath";
    internal bool Azhar=>Species=="Azhar";
    internal bool Ylvara=>Species=="Ylvara";
    internal bool Boss=>Nerath||Azhar||Ylvara;
    internal int Tier=>Math.Clamp(Rank-3,0,2);
    // Each guardian who fell before leaves less time to step away and less time to strike back.
    float Haste=>1-.07f*Tier;
    float Mercy=>1-.1f*Tier;
    internal override bool SignatureAllowed(Foe foe)=>Horde!=null?Horde.Reachable(foe):Sentinel?ShieldGone:Duel?Open:Azhar && foe!=Battle.Foes[0] || (foe==Arm?Sea==Tide.Exposed:!Boss || Window>0);
    bool Court=>Azhar || Executioner;
    internal override bool LungeOnly(Foe foe)=>Horde!=null?Horde.Lunged(foe):Court && Array.IndexOf(Battle.Foes,foe) is >0 and var i && Shielded(i);
    internal override bool Movable(Foe foe)=>Horde!=null?Horde.Movable(foe):Court?foe!=Battle.Foes[0]:!Boss && !Duel && !Sentinel;
    internal override string Kind(Foe foe)=>Horde!=null?Horde.KindOf(foe):Court && Array.IndexOf(Battle.Foes,foe) is >0 and var i?Role(i).ToString():Species;
    internal override string Prompt
    {
        get{
            if(Battle.Cleared)return DevicePrompt;
            if(Sentinel)return ShieldPrompt;
            if(Duel)return DuelPrompt;
            if(!Boss)return "";
            if(Azhar && Light<=0 && World.Has("Sunmirror")&&
                Vector2.Distance(World.Feet,new(240,145))<42)return "Sunmirror";
            if(Ylvara)return FirePrompt;
            if(Nerath)return HookPrompt;
            return "";
        }
    }
    internal override bool Use()
    {
        if(Battle.Cleared)return UseDevice();
        if(Sentinel && ShieldPrompt!=""){ShieldGone=true;return true;}
        if(Duel)return DuelUse();
        if(Prompt=="Sunmirror"){Illuminate();return true;}
        if(Prompt=="Ember Brazier"){Lit[NearestFire(World.Feet)]=true;return true;}
        if(Nerath)return Hook();
        return false;
    }
    internal override void Collected()=>World.ThirdFarewell(Species);
    internal override void Start(bool cleared)
    {
        SetDevice();
        if(cleared||Species=="")return;
        if(ThirdFolk.Hall(World.Chamber.Name) is {} folk){Horde=Horde.InHall(World,1,folk);return;}
        var f=new Foe{Enemy=new(240,105),Life=Boss?8+Tier:Species is "Abyssal Lancer" or "Golden Executioner" or "Commander Eirik" or "Winter Knight"?4:2};
        if(Duel)BeginDuel(f);
        if(Nerath){BeginTide(f);return;}
        if(Ylvara)BeginWinter(f);
        if(Azhar || Executioner){BeginCourt(f);return;}
        Battle.Foes=new[]{f};
    }
    internal override void Tick(StreetRun hero,Inventory gear,float dt)
    {
        if(Battle.Cleared){StepDevice(dt);return;}
        Clock+=dt;Window=Math.Max(0,Window-dt);
        if(Horde!=null){Horde.Tick(hero,gear,dt);return;}
        foreach(var f in Battle.Foes) f.Flash=Math.Max(0,f.Flash-dt);
        var boss=Battle.Foes[0];if(boss.Life<=0){foreach(var echo in Battle.Foes)echo.Life=0;return;}
        if(Sentinel){SentinelStep(boss,dt);return;}
        if(Duel){DuelStep(boss,dt);return;}
        if(Nerath){TideStep(boss,dt);return;}
        if(Ylvara){WinterStep(boss);return;}
        if(Azhar || Executioner){CourtStep(boss,dt);return;}
        // The Winter Knight still fights the plain way.
        var delta=World.Feet-boss.Enemy;var dir=Unit(delta);
        Strike(boss);
        if(boss.Attack<=0&&delta.Length()<120 && Battle.Starts(boss))boss.Attack=1.8f;
        if(boss.Attack>0){boss.Attack=Math.Max(0,boss.Attack-dt);if(delta.Length()<48 && boss.Attack is >.65f and <.72f)Hit(boss.Enemy);}
        if(delta.Length()>54 && !Battle.Unseen)boss.Enemy=Visit.FloorPoint(boss.Enemy+dir*dt*28);
    }
}
