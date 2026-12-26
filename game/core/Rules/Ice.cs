using System;
using System.Collections.Generic;
using System.Numerics;

// Winter's Edge stops things. Starfall opens windows that stay open. The numbers are first numbers for a playtest.
public sealed partial class Encounter
{
    internal const float FreezeSeconds=3,ChillSeconds=2.5f,RushSeconds=1.5f,GuardianPace=.75f;
    internal const int FreezeHits=3;
    /// <summary>Everybody except a guardian can freeze. A guardian only slows down.</summary>
    internal bool Freezes(Foe foe)=>!foe.Walked && !IsBoss(foe) && (Moves(foe) || Mortal?.Invoke(foe)==true);
    /// <summary>Regular enemies. They freeze even while no blow can push them.</summary>
    internal Func<Foe,bool> Mortal;
    /// <summary>Seconds that pass for this foe: fewer in the cold, more just after a thaw.</summary>
    internal float Pace(Foe foe,float dt)=>foe.Frozen>0?0:!Freezes(foe)?dt*(Pattern==null && foe.SlowTime>0?GuardianPace:1):foe.SlowTime>0?dt*.5f:foe.Rush>0?dt*1.5f:dt;

    /// <summary>A hit from Winter's Edge. The third one freezes, but only one foe at a time.</summary>
    void Chill(Foe foe)
    {
        if(foe.Life<=0)return;
        foe.Frost=Math.Min(FreezeHits,foe.Frost+1);
        foe.SlowTime=Math.Max(foe.SlowTime,ChillSeconds);
        if(foe.Frost<FreezeHits)return;
        if(Freezes(foe) && !Array.Exists(Foes,f=>f.Frozen>0 && f.Life>0)){
            foe.Frozen=FreezeSeconds;
            foe.SlowTime=0;
        }else foe.Frost=FreezeHits-1;
    }
    /// <summary>The blow that breaks the ice. A foe that dies in it has nothing to pass on.</summary>
    void Shatter(Foe foe)
    {
        if(foe.Frozen<=0)return;
        foe.Dreamless=foe.Life<=0;
        foe.Frozen=foe.Frost=0;
        foe.Shards=.4f;
    }
    void StepFrost(float dt)
    {
        foreach(var foe in Foes){
            foe.Shards=Math.Max(0,foe.Shards-dt);
            foe.Rush=Math.Max(0,foe.Rush-dt);
            foe.SlowTime=Math.Max(0,foe.SlowTime-dt);
            if(foe.Frozen>0){
                if(foe.Life<=0){foe.Dreamless=true;foe.Frozen=foe.Frost=0;continue;}
                // Ice that nobody breaks lets go of somebody who is angry.
                if((foe.Frozen-=dt)<=0){foe.Frozen=foe.Frost=0;foe.Rush=RushSeconds;}
            }else if(foe.SlowTime<=0)foe.Frost=0;
        }
    }

    /// <summary>A round window with stars in it. It stays open until the fight is over.</summary>
    internal sealed class Hole
    {
        internal Vector2 At;
        /// <summary>Seconds that the traveller has stood beside it.</summary>
        internal float Near;
        /// <summary>The ice broke here once, and the window is wider now.</summary>
        internal bool Broken;
        /// <summary>How far a troll has come with closing it, from 0 to 1.</summary>
        internal float Shut;
        /// <summary>Somebody just fell in.</summary>
        internal float Splash;
        internal float Radius=>Broken?21:14;
    }
    internal readonly List<Hole> Holes=new();
    internal const float ShotReach=145,HoleReach=42,HoleSeconds=5,ShutSeconds=4;
    /// <summary>The floor of this fight is ice. Only ice breaks.</summary>
    internal bool Icy;
    /// <summary>Foes in the air, and foes that know better, never fall into a hole.</summary>
    internal Func<Foe,bool> Floats;
    /// <summary>Foes with a shield or armour that an arrow of stars can open.</summary>
    internal Func<Foe,bool> Armoured;
    static float Apart(Vector2 a,Vector2 b)=>((a-b)*new Vector2(1,1.5f)).Length();

    /// <summary>What a full pull of Starfall leaves: holes in armour, and one where the arrow comes down.</summary>
    void OpenWindow(Vector2 from,int facing)
    {
        float angle=facing*MathF.PI/4;
        var way=new Vector2(MathF.Cos(angle),MathF.Sin(angle));
        foreach(var foe in Foes){
            var d=foe.Enemy-from;
            if(foe.Life>0 && !foe.Below && !foe.Walked && d.Length()<=ShotReach && InArc(d,facing,.985f) && Armoured?.Invoke(foe)==true)
                foe.Pierced=true;
        }
        var at=from;
        for(float gone=0;gone<ShotReach;gone+=4){
            var next=at+way*4;
            if(Vector2.Distance(Constrain(next),next)>.5f)break;
            at=next;
        }
        // Two windows never touch, and none opens under the archer.
        if(Vector2.Distance(at,from)>=HoleReach+4 && !Holes.Exists(h=>Apart(h.At,at)<44))Holes.Add(new(){At=at});
    }
    void StepHoles(StreetRun hero,float dt)
    {
        if(Cleared){Holes.Clear();return;}
        foreach(var hole in Holes){
            hole.Splash=Math.Max(0,hole.Splash-dt);
            if(!Icy)continue;
            foreach(var foe in Foes){
                if(!Exposed(foe) || !Moves(foe) || Floats?.Invoke(foe)==true || Apart(foe.Enemy,hole.At)>=hole.Radius)continue;
                foe.Enemy=hole.At;
                foe.Life=0;
                Fell();
                hole.Splash=.7f;
            }
            // Away from it, the stars come back.
            hole.Near=Apart(hero.Feet,hole.At)<HoleReach?hole.Near+dt:Math.Max(0,hole.Near-dt);
            if(hole.Near<HoleSeconds)continue;
            hole.Near=0;hole.Broken=true;hole.Splash=.7f;
            // Blessings help here as they do against a blow.
            if(hero.Gifts.Grace>0 || hero.Gifts.BreakIce())continue;
            var away=hero.Feet-hole.At;
            Blocked=false;Impact=ProtectionSeconds;
            hero.ReceiveBlow((away.LengthSquared()<.01f?Vector2.UnitY:Vector2.Normalize(away))*50,false,hero.Gifts.Absorb(1));
        }
    }
    bool OverHole(Vector2 p,Vector2 from)
    {
        if(!Icy)return false;
        foreach(var h in Holes)if(Apart(p,h.At)<h.Radius && Apart(p,h.At)<Apart(from,h.At))return true;
        return false;
    }
}
