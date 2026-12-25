using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

/// <summary>One blow of the traveller: the weapon, a swing or a signature, and the time since the blow before it.</summary>
internal readonly record struct OwnBlow(string Weapon,bool Special,float Gap);

/// <summary>Remembers the last three blows of a traveller, in order. Blessings are not blows, so it never sees them.</summary>
internal sealed class BlowBook
{
    readonly List<OwnBlow> deeds=new();
    float since=2;
    bool landed,signature;
    /// <summary>For the shared habits: a new blow has just landed.</summary>
    internal Action<OwnBlow> Landed;
    internal void Watch(StreetRun hero,Inventory gear,Foe[] foes,float dt)
    {
        since+=dt;
        bool hit=false;
        if(hero.SwingTime>0)foreach(var f in foes)if(f.HitThisSwing){hit=true;break;}
        if(hit && !landed)Add(gear,false);
        landed=hit;
        bool now=hero.SpecialTime>0;
        if(now && !signature)Add(gear,true);
        signature=now;
    }
    void Add(Inventory gear,bool special)
    {
        var deed=new OwnBlow(gear.Item(Inventory.WeaponSlot),special,since);
        since=0;
        if(deeds.Count==3)(deeds[0],deeds[1],deeds[2])=(deeds[1],deeds[2],deed);
        else deeds.Add(deed);
        Landed?.Invoke(deed);
    }
    /// <summary>Always three. Plain swings stand in for blows that never came.</summary>
    internal OwnBlow[] Last(Inventory gear)
    {
        var last=new OwnBlow[3];
        int missing=3-deeds.Count;
        for(int i=0;i<3;i++)last[i]=i<missing?new(gear.Item(Inventory.WeaponSlot),false,1):deeds[i-missing];
        return last;
    }
}

/// <summary>A wooden you. It walks up and does your last three blows, in your order and with your pauses.</summary>
internal sealed class WoodenCopy
{
    /// <summary>The ground that its next blow hurts.</summary>
    internal readonly record struct Arc(Vector2 At,Vector2 Way,float Radius,float Cosine,float Progress)
    {
        internal bool Covers(Vector2 p)
        {
            var d=p-At;
            return d.Length()<=Radius && Vector2.Dot(d,Way)>=d.Length()*Cosine;
        }
    }
    /// <summary>The first blow comes slowly. After it there is at least a second between two blows.</summary>
    internal const float FirstWarning=1.25f,LeastGap=1,MostGap=1.9f,Pause=.12f,BareSeconds=.88f;
    /// <summary>A rough copy is slower than you. The last one is exactly as fast.</summary>
    static readonly float[] paces={1,.92f,.84f};
    /// <summary>How long before a blow the copy stops following you. A bad copy stops early.</summary>
    static readonly float[] settles={.42f,.5f,.65f};

    internal readonly Foe Wood;
    /// <summary>The copy moves with the same rules as the traveller.</summary>
    internal readonly StreetRun Body=new();
    internal Inventory Gear {get;private set;}
    /// <summary>2 is a rough copy, 1 is better and 0 has none.</summary>
    internal int Mistakes;
    internal Arc? Threat {get;private set;}
    /// <summary>It has just struck, or it was knocked off balance. Now it can be hit, once.</summary>
    internal float Bare {get;private set;}
    internal bool Open=>Bare>0 && Wood.Life>floor && Wood.Life>0;
    internal bool Busy {get;private set;}
    /// <summary>A blade has just slid off the wood, because the copy was not open.</summary>
    internal float Glance {get;private set;}
    internal const float GlanceSeconds=.3f;
    internal void Turn(){if(Glance<=0)Glance=GlanceSeconds;}
    /// <summary>Which of the three blows comes next, from 0.</summary>
    internal int Blow {get;private set;}
    /// <summary>Pixels ahead of the feet, to the west or the east, where the next blow goes.</summary>
    internal float Lead;
    /// <summary>Seconds until the next blow.</summary>
    internal float Left=>Math.Max(0,time);
    OwnBlow[] deeds=Array.Empty<OwnBlow>();
    readonly Inventory source;
    float time,length,approach,floor;
    bool raised;

    internal WoodenCopy(Foe wood,Inventory gear,Func<Vector2,Vector2> ground,Vector2 at,float life,int mistakes)
    {
        (Wood,source,Mistakes)=(wood,gear,mistakes);
        Body.EnterEncounter(new Encounter{Boundary=ground,Foes=Array.Empty<Foe>()},at,2);
        Body.Rate=paces[mistakes];
        Wood.Life=floor=life;Wood.Enemy=at;Wood.Poison=0;Wood.HitThisSwing=true;
        Hold(gear.Item(Inventory.WeaponSlot));
    }
    void Hold(string weapon)
    {
        if(Gear?.Item(Inventory.WeaponSlot)==weapon)return;
        Gear=new(){Slots=(string[])source.Slots.Clone()};
        Gear.Slots[Inventory.WeaponSlot]=weapon;
        if(Inventory.TwoHanded(weapon))Gear.Slots[Inventory.ShieldSlot]=null;
    }
    internal float LifeFloor=>floor;
    /// <summary>How far each weapon reaches. A signature reaches further, as it does for the traveller.</summary>
    internal static (float Radius,float Cosine) Reach(OwnBlow deed)
    {
        var weapon=WeaponCombat.For(deed.Weapon);
        if(deed.Weapon=="starfall")return (145,.97f);
        // Its whip is of wood and stops short. Nobody walks out of the whole length in time.
        if(!deed.Special)return (Math.Min(weapon.Range,62)+3,weapon.ArcCosine);
        return deed.Weapon switch{"crescent"=>(62,-1),"thornlash"=>(60,.45f),"winter"=>(57,.24f),"maul"=>(56,.18f),
            "trident"=>(95,.96f),"dawnbringer"=>(84,.95f),"fang"=>(76,.93f),"saber"=>(62,.9f),"rapier"=>(58,.93f),"needle"=>(61,.96f),_=>(48,.45f)};
    }
    internal void Begin(OwnBlow[] three)
    {
        deeds=three;Blow=0;Busy=true;approach=1.4f;
        Hold(deeds[0].Weapon);
        Threat=null;
    }
    internal void Stop(){Busy=false;Threat=null;}
    /// <summary>It loses its balance and the rest of its blows.</summary>
    internal void Knock(float seconds)
    {
        Stop();
        Bare=seconds;floor=Math.Max(0,Wood.Life-1);
    }
    void Raise(float warning){time=length=warning;raised=false;}
    /// <summary>One moment. Calls strike with the exact ground in the moment of a blow.</summary>
    internal void Step(Vector2 feet,float dt,Action<Arc> strike,Vector2? stand=null)
    {
        Wood.Flash=Math.Max(0,Wood.Flash-dt);
        Glance=Math.Max(0,Glance-dt);
        if(Wood.Life<=0){Stop();return;}
        Bare=Math.Max(0,Bare-dt);
        if(Bare==0)floor=Wood.Life;
        var move=Vector2.Zero;
        float speed=1;
        var way=feet-Body.Feet;
        float far=way.Length();
        if(!Busy){
            if(Bare==0 && stand is Vector2 post && Vector2.Distance(post,Body.Feet)>4)move=Vector2.Normalize(post-Body.Feet);
        }else if(approach>0){
            approach-=dt;
            float close=Reach(deeds[0]).Radius*.6f;
            if(far>close)move=way/far;
            if(far<=close || approach<=0){approach=0;Raise(FirstWarning);}
        }else{
            time-=dt;
            var (radius,cosine)=Reach(deeds[Blow]);
            float settle=settles[Mistakes];
            var aim=feet+new Vector2(Lead,0)-Body.Feet;
            if(time>settle || Threat==null){
                if(Threat!=null && far>radius*.5f)move=way/far;
                Threat=new(Body.Feet,aim.LengthSquared()<1?Vector2.UnitY:Vector2.Normalize(aim),radius,cosine,.75f*Math.Clamp((length-time)/(length-settle),0,1));
            }else Threat=Threat.Value with{Progress=.75f+.25f*(1-Math.Max(0,time)/settle)};
            // The first swing starts slowly. The others come at the speed of the weapon.
            float swing=WeaponCombat.For(deeds[Blow].Weapon).SwingSeconds*.37f,begin=Blow==0?settle:swing;
            if(time<=begin && !raised){
                raised=true;
                Hold(deeds[Blow].Weapon);
                Body.Step(Threat.Value.Way,false,.001f,Gear);
                if(deeds[Blow].Special)Body.Special(Gear);
                Body.Swing(Gear);
            }
            if(raised)speed=swing/begin;
            if(time<=0){
                var ground=Threat.Value;
                Threat=null;
                Bare=BareSeconds;floor=Math.Max(0,Wood.Life-1);
                if(++Blow<deeds.Length)Raise(Math.Clamp(deeds[Blow].Gap,LeastGap,MostGap));
                else{Busy=false;Bare+=.45f;}
                strike(ground);
            }
        }
        // It stands still for a moment after each blow, and it never pins the traveller against a wall.
        if(Bare>BareSeconds-Pause || far<30 && Vector2.Dot(move,way)>0)move=default;
        Body.Step(move,false,dt*speed,Gear);
        Wood.Enemy=Body.Feet;
    }
}
