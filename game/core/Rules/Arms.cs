using System;
using System.Collections.Generic;
using System.Numerics;

// What each weapon does beyond its damage. The numbers here are first numbers for a playtest.
public sealed partial class Encounter
{
    /// <summary>What kind of creature this is. The rusty sword remembers kinds, and the axe splits wood.</summary>
    internal Func<Foe,string> KindOf;
    /// <summary>Foes that a blow may throw or pull. A fight with rules of its own has to say so.</summary>
    internal Func<Foe,bool> Movable;
    /// <summary>Foes behind a shield or out of sight. Only a lunge finds them.</summary>
    internal Func<Foe,bool> LungeOnly;
    internal string Kind(Foe foe)=>KindOf?.Invoke(foe) ?? (Gallery?"Gloamwing":IsBoss(foe)?"Mudbell":
        Pattern==null?"Crab":SignatureAllowed==null?"Root":"Aldren");
    internal bool Moves(Foe foe)=>!foe.Walked && (Movable?.Invoke(foe) ?? SignatureAllowed==null);
    bool Exposed(Foe foe)=>foe.Life>0 && !foe.Walked && (!foe.Below || foe.Shown>0) && (foe.Pierced || foe.Shown>0 || SignatureAllowed==null || SignatureAllowed(foe));
    bool Lunged(Foe foe)=>foe.Life>0 && !foe.Walked && LungeOnly?.Invoke(foe)==true;
    /// <summary>Someone is near who cannot be seen.</summary>
    internal bool Lurks(Vector2 feet)=>Array.Exists(Foes,f=>f.Below && Lunged(f) && Vector2.Distance(f.Enemy,feet)<130);
    static float Tempered(StreetRun hero)=>1+.15f*Math.Clamp(hero.Upgrade,0,3);

    internal const float WhipTip=58,WhipClose=34;
    /// <summary>Damage of one swing against this foe.</summary>
    internal float Blow(StreetRun hero,string weapon,Foe foe)
    {
        float far=Vector2.Distance(foe.Enemy,hero.Feet);
        return WeaponCombat.Damage(weapon,hero.Upgrade)*(foe.Frozen>0?2:1)*weapon switch {
            // A kind that killed you once.
            "rusty-sword"=>hero.Grudges?.Contains(Kind(foe))==true?2.5f:1,
            "fang"=>hero.Patience,
            "thornlash"=>far>=WhipTip?1.6f:far<=WhipClose?.5f:1,
            "axe"=>Kind(foe) is "Rootling" or "Briarwolf" or "Sporecap" or "Archer" or "Spitter"?1.5f:1,
            "sword"=>hero.Thrusts(weapon)?1.5f:1,
            "needle"=>Clean(hero,weapon,foe)?2.5f:1,
            _=>1
        };
    }

    internal const int Word=5;
    /// <summary>What a swing leaves behind on the foe that it hit.</summary>
    internal void Landed(Foe foe,StreetRun hero,string weapon,Vector2 direction,bool thrown)
    {
        hero.RegisterWeaponHit(weapon);
        if(foe.Frozen>0)Shatter(foe);
        else if(weapon=="winter")Chill(foe);
        if(weapon=="sting" && Exposed(foe)){
            foe.Poison=Math.Min(3,foe.Poison+1);
            if(++foe.Letters>=Word && Moves(foe))WalkOff(foe,direction);
        }
        if(Clean(hero,weapon,foe)){foe.Pricked=PrickSeconds;Bared?.Invoke(foe);}
        if(weapon=="axe" && thrown && Moves(foe))Fling(foe,direction,ThrowReach*Stats(foe).Knockback,.5f*Tempered(hero));
    }

    internal const float ThrowReach=44;
    /// <summary>Throws a foe. A wall or another foe in the way hurts.</summary>
    void Fling(Foe foe,Vector2 direction,float far,float crash)
    {
        var from=foe.Enemy;
        for(float gone=0;gone<far;gone+=4){
            var next=foe.Enemy+direction*Math.Min(4,far-gone);
            bool wall=Vector2.Distance(Constrain(next),next)>.5f;
            var other=Array.Find(Foes,f=>f!=foe && Exposed(f) && Vector2.Distance(f.Enemy,next)<19 &&
                Vector2.Dot(f.Enemy-foe.Enemy,direction)>0);
            if(crash>0 && (wall || other!=null)){
                if(foe.Life>0 && Exposed(foe))Wound(foe,crash);
                if(other!=null){
                    Wound(other,crash);
                    if(Moves(other))Fling(other,direction,14,0);
                }
                HitStop=.08f;
                break;
            }
            if(wall)break;
            foe.Enemy=next;
        }
        foe.Recoil=foe.Enemy-from;
    }
    void Wound(Foe foe,float damage)
    {
        float before=foe.Life;
        foe.Life=Math.Max(LifeFloor?.Invoke(foe)??0,before-damage);
        foe.Flash=.16f;
        if(before>0 && foe.Life<=0)Fell();
    }

    // A foe with a whole word on it stops fighting and leaves. While it walks, the fight's own rules see it as gone.
    internal const float WalkSeconds=2.4f;
    void WalkOff(Foe foe,Vector2 way)
    {
        if(foe.Life<=0)return;
        foe.Walked=true;foe.Below=true;
        foe.Away=way;foe.WalkTime=WalkSeconds;
        foe.Attack=foe.Poison=0;
    }
    void StepWalkers(float dt)
    {
        foreach(var foe in Foes){
            if(!foe.Walked || foe.Life<=0)continue;
            foe.Below=true;
            foe.Flash=Math.Max(0,foe.Flash-dt);
            foe.WalkTime-=dt;
            if(foe.WalkTime<=0){foe.Life=0;continue;}
            for(int turn=0;turn<8;turn++){
                float a=(turn+1)/2*(turn%2==0?1:-1)*MathF.PI/4;
                var way=new Vector2(foe.Away.X*MathF.Cos(a)-foe.Away.Y*MathF.Sin(a),foe.Away.X*MathF.Sin(a)+foe.Away.Y*MathF.Cos(a));
                var next=foe.Enemy+way*dt*34;
                if(Vector2.Distance(Constrain(next),next)>.2f)continue;
                foe.Enemy=next;foe.Away=way;
                foe.Facing=((int)MathF.Round(MathF.Atan2(way.Y,way.X)*4/MathF.PI)+8)%8;
                break;
            }
        }
    }
    /// <summary>Runs the fight's own rules without the foes that are leaving.</summary>
    void RunPattern(StreetRun hero,Inventory gear,float dt)
    {
        // Nearly always nobody walks away, and then this costs no memory.
        List<(Foe Foe,float Life)> gone=null;
        foreach(var foe in Foes)if(foe.Walked && foe.Life>0){(gone??=new()).Add((foe,foe.Life));foe.Life=0;}
        // Cold slows the whole mind of a guardian a little.
        if(Pattern!=null)Pattern(hero,gear,Chilled()?dt*GuardianPace:dt);
        else foreach(var foe in Foes)UpdateFoe(foe,hero,gear,dt);
        if(gone!=null)foreach(var (foe,life) in gone)foe.Life=life;
    }
    bool Chilled()
    {
        foreach(var f in Foes)if(f.Life>0 && f.SlowTime>0 && !Freezes(f))return true;
        return false;
    }

    /// <summary>The trident's wave runs along the ground and pushes a whole line back.</summary>
    internal sealed class Surge { internal Vector2 At,Way; internal float Flown,Damage; internal readonly HashSet<Foe> Struck=new(); }
    internal readonly List<Surge> Surges=new();
    internal const float SurgeReach=122;
    /// <summary>The rest of a crescent's swing. It arrives from the other side.</summary>
    internal sealed class Echo { internal Vector2 At; internal int Facing; internal float Wait,Damage,Age; }
    internal readonly List<Echo> Echoes=new();
    internal const float EchoWait=.5f,EchoReach=56,EchoSelf=15;
    /// <summary>Ground that the maul set on fire.</summary>
    internal sealed class Ember { internal Vector2 At; internal float Left=EmberSeconds; }
    internal readonly List<Ember> Embers=new();
    internal const float EmberSeconds=2.5f,EmberReach=56,PullReach=110;
    internal const float FullHeatSeconds=4;
    float scald;

    /// <summary>Runs before the foes act, so a pull is over when the hammer lands.</summary>
    void WieldArms(StreetRun hero,Inventory gear,float dt)
    {
        string weapon=gear.Item(Inventory.WeaponSlot);
        // Only these two weapons ask which way it goes.
        float angle=weapon is "hammer" or "trident"?hero.SwingFacing*MathF.PI/4:0;
        var way=angle==0?Vector2.UnitX:new Vector2(MathF.Cos(angle),MathF.Sin(angle));
        Finish(hero,weapon,dt);
        bool lands=hero.Lands(weapon);
        if(weapon=="hammer" && hero.OnBeat && hero.SwingTime>0 && !hero.HasLanded)Gather(hero,way,dt);
        if(lands && weapon=="hammer" && hero.OnBeat){
            Gather(hero,way,1);
            if(Shot is {Reflected:false} shot && Vector2.Distance(shot.Position,hero.Feet)<PullReach)Shot=null;
        }
        if(lands && weapon=="trident" && hero.BreathOut)
            Surges.Add(new(){At=hero.Feet+way*20,Way=way,Damage=.5f*Tempered(hero)});
        if(lands && weapon=="crescent")
            Echoes.Add(new(){At=hero.Feet,Facing=hero.SwingFacing,Wait=EchoWait,Damage=Tempered(hero)});
        for(int i=Surges.Count-1;i>=0;i--)if(!Roll(Surges[i],dt))Surges.RemoveAt(i);
        for(int i=Echoes.Count-1;i>=0;i--){
            var echo=Echoes[i];
            echo.Age+=dt;
            if(echo.Wait>0 && (echo.Wait-=dt)<=0)Return(echo,hero,gear);
            if(echo.Age>EchoWait+.25f)Echoes.RemoveAt(i);
        }
        foreach(var ember in Embers){
            ember.Left-=dt;
            foreach(var foe in Foes)
                if(Exposed(foe) && Vector2.Distance(foe.Enemy,ember.At)<EmberReach){
                    foe.Burnt=true;
                    foe.Life=Math.Max(LifeFloor?.Invoke(foe)??0,foe.Life-.5f*dt);
                    if(foe.Life<=0)Fell();
                }
        }
        Embers.RemoveAll(e=>e.Left<=0);
        // At full heat the maul burns its owner until the fire is let out. It never takes the last half heart.
        if(weapon=="maul" && hero.WeaponHeat>=5 && !Cleared){
            if((scald+=dt)>=FullHeatSeconds){
                scald=0;
                if(hero.Hearts>.5f)hero.ChangeHealth(-Math.Min(.5f,hero.Hearts-.5f));
            }
        }else scald=0;
    }
    void Gather(StreetRun hero,Vector2 way,float dt)
    {
        var side=new Vector2(-way.Y,way.X);
        int n=0;
        foreach(var foe in Foes){
            if(!Exposed(foe) || !Moves(foe) || Vector2.Distance(foe.Enemy,hero.Feet)>PullReach)continue;
            var goal=Constrain(hero.Feet+way*25+side*((n+1)/2*(n%2==0?9:-9)));
            n++;
            var gap=goal-foe.Enemy;
            if(gap.Length()>1)foe.Enemy=Constrain(foe.Enemy+gap*Math.Min(1,dt*480/gap.Length()));
        }
        if(Shot is {Reflected:false} shot){
            var gap=hero.Feet+way*25-shot.Position;
            if(gap.Length() is <PullReach and >1)shot.Position+=gap*Math.Min(1,dt*300/gap.Length());
        }
    }
    bool Roll(Surge wave,float dt)
    {
        for(float left=dt*210;left>0;left-=4){
            float step=Math.Min(4,left);
            wave.At+=wave.Way*step;wave.Flown+=step;
            if(wave.Flown>SurgeReach || Vector2.Distance(Constrain(wave.At),wave.At)>.5f)return false;
            foreach(var foe in Foes){
                if(!Exposed(foe) || Vector2.Distance(foe.Enemy,wave.At)>17 || !wave.Struck.Add(foe))continue;
                Wound(foe,wave.Damage);
                if(Moves(foe))Fling(foe,wave.Way,30,0);else foe.Recoil=Vector2.Zero;
            }
        }
        return true;
    }
    void Return(Echo echo,StreetRun hero,Inventory gear)
    {
        foreach(var foe in Foes){
            // From behind, a shield does not help.
            if((!Exposed(foe) && (foe.Below || !Lunged(foe))) || Vector2.Distance(foe.Enemy,echo.At)>EchoReach)continue;
            Wound(foe,echo.Damage);
            foe.Recoil=Vector2.Zero;
        }
        if(Vector2.Distance(hero.Feet,echo.At)>EchoSelf || Impact>0 || hero.Hearts<=0 || hero.Gifts.Grace>0 || hero.Gifts.BreakIce())return;
        float angle=echo.Facing*MathF.PI/4;
        Blocked=false;
        Impact=ProtectionSeconds;
        hero.ReceiveBlow(new Vector2(MathF.Cos(angle),MathF.Sin(angle))*24,false,hero.Gifts.Absorb(.5f));
    }
}
