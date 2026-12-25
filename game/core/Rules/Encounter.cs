using System;
using System.Numerics;

// Fixed-room combat. Times are seconds, positions are ground pixels.
// All mutable fields belong to the save so a loaded attack cannot hit twice.
public sealed partial class Encounter
{
    public static readonly Vector2 Entrance = new(124, 153);
    public static Vector2 Inside(Vector2 p) => Vector2.Clamp(p, new(32, 83), new(448, 223));
    public static int BossLife => EnemyStats.Mudbell.Health;
    public static int SmallLife => EnemyStats.SmallCrab.Health;
    public bool Gallery;
    public Bolt Shot;
    public int FlightTarget, FlightSeed;
    public bool PauseToAim = true;
    public Vector2 Glide;
    const int PauseEvery = 3; // One chance in three after the opening shot.
    const float Drift = .28f; // Sideways speed as a fraction of forward speed.
    // Ground pixels per second. PauseSeconds also sets the firing animation length.
    const float FlightSpeed = 96, GlideSpeed = 47;
    internal const float PauseSeconds = .46f;
    static readonly Vector2[] FiringPoints =
    {
        new(333, 153), new(302, 102), new(369, 190), new(268, 206), new(350, 112)
    };
    // Campaign paths use world coordinates. Practice and fixed rooms retain the default bounds.
    internal Func<Vector2,Vector2> Boundary;
    internal Vector2 Constrain(Vector2 p)=>Boundary?.Invoke(p) ?? Inside(p);
    internal Vector2 FlightOffset;
    /// <summary>Hearts that an unblocked shot costs.</summary>
    internal float ShotHearts = 1;
    internal Action<StreetRun,Inventory,float> Pattern;
    // Chapter trials supply their own vulnerability gate for signature attacks.
    internal Func<Foe,bool> SignatureAllowed { get; set; }
    internal bool Original => Boundary==null && !Gallery && Foes.Length == 1;
    internal EnemyStats Stats(Foe foe) => Gallery ? EnemyStats.Gloamwing :
        IsBoss(foe) ? EnemyStats.Mudbell : EnemyStats.SmallCrab;

    internal static Encounter ShootingGallery() => new()
    {
        Gallery = true, FlightSeed = Random.Shared.Next(),
        Foes = new[] { new Foe { Enemy = new(375, 110), Life = EnemyStats.Gloamwing.Health, Attack = PauseSeconds } }
    };
    public const float Windup = .58f, Recovery = .64f, PushSeconds = .18f;
    public const float ProtectionSeconds = .32f;
    const float UnshieldedPush = 52, BucklerPush = 40, OakPush = 24;
    const float Engage = 31, ClawReach = 40;
    public Vector2 Push;
    public float PushTime, Impact, HitStop;
    public int GuardFacing;
    public bool Blocked;
    // Preserve the array key in existing vault saves.
    [System.Text.Json.Serialization.JsonPropertyName("Crabs")]
    public Foe[] Foes;
    internal static Encounter Vault() => new()
    {
        Foes = new Foe[]
    {
        new() { Enemy = new(353,153), Life = BossLife },
        new() { Enemy = new(272,92), Life = SmallLife },
        new() { Enemy = new(311,215), Life = SmallLife }
    }
    };

    internal bool Cleared
    {
        get { foreach (var crab in Foes) if (crab.Life != 0) return false; return true; }
    }
    internal bool IsBoss(Foe crab) => Boundary==null && Foes.Length == 3 && crab == Foes[0];
    internal bool Valid() => Foes != null && Foes.Length is 1 or 3 && (!Gallery || Foes.Length == 1) &&
        FlightTarget >= 0 && FlightTarget < FiringPoints.Length && Glide.LengthSquared() <= 1.001f &&
        (Shot == null || (Gallery && Shot.Valid())) &&
        Array.TrueForAll(Foes, crab => crab != null && crab.Valid(Stats(crab).Health)) &&
        HitStop is >= 0 and <= .08f && GuardFacing is >= 0 and < 8 &&
        PushTime is >= 0 and <= PushSeconds && Push.LengthSquared() <= UnshieldedPush * UnshieldedPush + .01f && Impact is >= 0 and <= ProtectionSeconds;

    /// <summary>The ground under a great body. Nobody walks into it.</summary>
    internal Func<Vector2,bool> Solid;
    /// <summary>Whether the hero may step to p. A step away from a foe is always free, so nobody gets pinned.</summary>
    internal bool Clear(Vector2 p, Vector2 from)
    {
        if (Solid?.Invoke(p) == true && !Solid(from)) return false;
        foreach (var crab in Foes)
        {
            float gap = Vector2.DistanceSquared(p, crab.Enemy);
            if (crab.Life > 0 && !crab.Below && gap < 20 * 20 && gap <= Vector2.DistanceSquared(from, crab.Enemy)) return false;
        }
        return !OverHole(p, from);
    }

    internal static Vector2 Unit(Vector2 v) => v.LengthSquared() > .001f ? Vector2.Normalize(v) : Vector2.UnitX;
    internal static bool InArc(Vector2 delta, int facing, float cosine)
    {
        return Vector2.Dot(delta, Toward(facing)) >= delta.Length() * (cosine - .000001f);
    }
    static readonly Vector2[] eight = Array.ConvertAll(new[] { 0, 1, 2, 3, 4, 5, 6, 7 }, Turned);
    static Vector2 Turned(int facing)
    {
        float angle = facing * MathF.PI / 4;
        return new(MathF.Cos(angle), MathF.Sin(angle));
    }
    /// <summary>The direction of a facing, clockwise from east.</summary>
    internal static Vector2 Toward(int facing) => (uint)facing < 8 ? eight[facing] : Turned(facing);

    internal void Step(StreetRun hero, Inventory gear, float dt)
    {
        Impact = Math.Max(0, Impact - dt);
        // Held Breath stops the enemies, not the traveller.
        float theirs = StepGifts(hero, gear, dt);
        TickPoison(dt);
        StepFrost(dt);
        ResolveSignature(hero, gear);
        FlyThorns(dt);
        WieldArms(hero, gear, dt);
        RunPattern(hero, gear, theirs);
        StepWalkers(dt);
        StepHoles(hero, dt);
        if (Cleared) Shot = null;
        Shot?.Advance(this, hero, gear, Shot.Reflected ? dt : theirs);
        if (!Original && Pattern==null) Separate(hero.Feet);
    }

    /// <summary>A thorn in flight from the Briar Blade.</summary>
    internal sealed class Thorn { internal Vector2 At, Way; internal float Flown, Damage; }
    internal readonly System.Collections.Generic.List<Thorn> Thorns = new();
    internal const float ThornReach = 150;
    const float ThornSpeed = 230, ThornDamage = .75f;
    internal void Throw(StreetRun hero)
    {
        var way = Toward(hero.Facing);
        Thorns.Add(new() { At = hero.Feet + way * 16, Way = way, Damage = ThornDamage * (1 + .15f * hero.Upgrade) });
    }
    void FlyThorns(float dt)
    {
        for (int i = Thorns.Count - 1; i >= 0; i--)
        {
            var thorn = Thorns[i];
            bool spent = false;
            // Short steps, so a thorn never skips a foe or a wall.
            for (float left = dt * ThornSpeed; left > 0 && !spent; left -= 4)
            {
                float step = Math.Min(4, left);
                thorn.At += thorn.Way * step;
                thorn.Flown += step;
                spent = thorn.Flown > ThornReach || Constrain(thorn.At) != thorn.At;
                foreach (var foe in Foes)
                {
                    if (spent || foe.Life <= 0 || foe.Below || foe.Walked || Vector2.DistanceSquared(thorn.At, foe.Enemy) > 15 * 15) continue;
                    // A guarded foe stops the thorn without a wound.
                    if (Exposed(foe)) Damage(foe, thorn.Way, thorn.Damage, 4, false);
                    spent = true;
                }
            }
            if (spent) Thorns.RemoveAt(i);
        }
    }

    void TickPoison(float dt)
    {
        foreach(var foe in Foes)
        {
            if(foe.Life<=0 || foe.Walked || foe.Poison<=0)continue;
            foe.PoisonTime+=dt;
            if(foe.PoisonTime>=1){foe.PoisonTime-=1;foe.Life=Math.Max(LifeFloor?.Invoke(foe)??0,foe.Life-foe.Poison);foe.Flash=.16f;if(foe.Life<=0)Fell();}
        }
    }

    // Signature attacks resolve in the shared encounter layer so practice and
    // campaign combat use identical geometry. Chapter bosses still own their
    // vulnerability windows; this only damages foes that their encounter exposes.
    void ResolveSignature(StreetRun hero, Inventory gear)
    {
        if (!hero.ConsumeSpecial(out string weapon, out int facing)) return;
        var direction = Toward(facing);
        float radius = weapon switch { "crescent" => 62, "thornlash" => 90, "winter" => 57, "maul"=>56, _ => 45 };
        float cosine = weapon switch { "rapier" => .92f, "trident" => .98f, "sting" => .65f, "winter"=>.24f, _ => .12f };
        float charge=hero.SpecialCharge;
        var profile=WeaponCombat.For(weapon);
        int heat=weapon=="maul"?Math.Max(1,(int)MathF.Ceiling(hero.ConsumeWeaponHeat())):0;
        int stored=weapon=="dawnbringer"?hero.ConsumeRadiance():0,radiance=weapon=="dawnbringer"?Math.Max(1,stored):0;
        // Only light that was saved can show who hides here.
        if(stored>0)Illuminate(hero);
        bool full=profile.Charged?charge>=profile.ChargeSeconds:heat==5||radiance==3;
        Vector2 dashStart=hero.Feet,dashFrom=hero.Feet;
        if(weapon is "fang" or "saber")dashFrom=dashStart+hero.Dash(direction,weapon=="fang"?52:32);
        float answer=weapon=="saber"?hero.ConsumeAnswer():1;
        bool grabbed=false;
        if(weapon=="rapier"){hero.OpenRiposte(WeaponCombat.For(weapon).SpecialSeconds);return;}
        foreach (var foe in Foes)
        {
            if (foe.Life <= 0 || foe.Walked) continue;
            bool open = Exposed(foe);
            // Fire reaches a foe behind its guard. It does no harm there, but the burn stays.
            if (weapon=="maul" && Vector2.Distance(foe.Enemy,dashFrom)<=radius) foe.Burnt = true;
            var delta = foe.Enemy - dashFrom;
            float distance = delta.Length();
            bool hit;
            if(weapon=="crescent")hit=distance<=radius;
            else if(weapon is "fang" or "saber")hit=DistanceToSegment(foe.Enemy,dashStart,dashFrom)<=12;
            else if(weapon=="trident")hit=distance<=52+charge*65&&InArc(delta,facing,.96f);
            else if(weapon=="starfall")hit=distance<=145&&InArc(delta,facing,.985f);
            else if(weapon=="dawnbringer")hit=distance<=48+radiance*18&&InArc(delta,facing,.96f);
            else hit=distance<=radius&&InArc(delta,facing,cosine);
            if (!hit) continue;
            // A guard keeps out the wound, not the Cut Name.
            if (full) CutName(hero, foe);
            if (!open && !(weapon=="saber" && Lunged(foe))) continue;
            float damage=WeaponCombat.Damage(weapon,hero.Upgrade);
            if(weapon=="crescent")damage*=1+charge;
            if(weapon=="maul")damage*=heat;
            if(weapon=="starfall"&&charge>=WeaponCombat.For(weapon).ChargeSeconds)damage*=1.75f;
            if(weapon=="dawnbringer")damage*=radiance;
            if(weapon=="saber")damage*=answer;
            if(weapon=="thornlash")
            {
                // The whip holds on. A small foe comes to you, and you go to a big one.
                if(foe.Life<=4&&Moves(foe)){if(distance>30)foe.Enemy=Constrain(dashFrom+direction*26);}
                else if(distance>34&&!grabbed)hero.PullTo(foe.Enemy,distance-28);
                grabbed=true;
            }
            if(weapon=="sting"){foe.Flash=.16f;Landed(foe,hero,weapon,direction,false);continue;}
            if(foe.Frozen>0)damage*=2;
            Damage(foe,direction,damage,weapon=="thornlash"?0:weapon is "crescent" or "maul"?14:5,weapon is "crescent" or "maul");
            Shatter(foe);
            if (weapon=="winter")foe.SlowTime=Math.Max(foe.SlowTime,2.5f);
        }
        if(grabbed)hero.Tangle();
        if(weapon=="maul")Embers.Add(new(){At=dashFrom});
        if(weapon=="starfall"&&charge>=WeaponCombat.For(weapon).ChargeSeconds)
            for(int i=-1;i<=1;i+=2) foreach(var foe in Foes)
            {var d=foe.Enemy-dashFrom; if(foe.Life>0&&!foe.Walked&&d.Length()<=145&&InArc(d,(facing+i+8)%8,.94f)&&Exposed(foe))Damage(foe,direction,WeaponCombat.Damage(weapon,hero.Upgrade)*.45f,0,false);}
        if(weapon=="starfall"&&charge>=WeaponCombat.For(weapon).ChargeSeconds)OpenWindow(dashFrom,facing);
    }

    static float DistanceToSegment(Vector2 p,Vector2 a,Vector2 b)
    {var ab=b-a;float t=Math.Clamp(Vector2.Dot(p-a,ab)/Math.Max(.001f,ab.LengthSquared()),0,1);return Vector2.Distance(p,a+ab*t);}

    // Keep bodies apart so the smaller claws remain visible around the boss.
    void Separate(Vector2 feet)
    {
        for (int i = 0; i < Foes.Length; i++)
        {
            var crab = Foes[i];
            if (crab.Life == 0 || crab.Walked) continue;
            for (int j = 0; j < i; j++)
            {
                var other = Foes[j];
                if (other.Life == 0 || other.Walked) continue;
                var gap = crab.Enemy - other.Enemy;
                float spacing = IsBoss(other) ? 31 : 24;
                if (gap.LengthSquared() >= spacing * spacing) continue;
                var away = gap.LengthSquared() < .001f ? Vector2.UnitY : Vector2.Normalize(gap);
                var correction = away * (spacing - gap.Length()) * .5f;
                crab.Enemy = Constrain(crab.Enemy + correction);
                other.Enemy = Constrain(other.Enemy - correction);
            }
            var delta = crab.Enemy - feet;
            if (delta.LengthSquared() < 400)
            {
                var away = delta.LengthSquared() < .001f ? Vector2.UnitX : Vector2.Normalize(delta);
                crab.Enemy = Constrain(feet + away * 20);
            }
        }
    }

    internal Func<Foe,float> LifeFloor {get;set;}
    internal void Damage(Foe foe, Vector2 direction, float damage, float push, bool heavy, bool mine = true)
    {
        float life = foe.Life;
        if (mine) damage = Bless(foe, damage);
        foe.Life = Math.Max(LifeFloor?.Invoke(foe)??0, foe.Life - damage);
        foe.Flash = .16f;
        foe.HeavyHit = heavy;
        HitStop = heavy ? .08f : .03f;
        var before = foe.Enemy;
        foe.Enemy = Constrain(before + direction * (push * Stats(foe).Knockback));
        foe.Recoil = foe.Enemy - before;
        if (mine) Wounded(foe, life);
    }

    internal bool Strike(Foe foe, StreetRun hero, Inventory gear, Vector2 direction)
    {
        var delta = foe.Enemy - hero.Feet;
        string weapon = gear.Item(Inventory.WeaponSlot);
        bool axe = weapon is "axe" or "hammer" or "crescent" or "winter" or "maul";
        if (!foe.HitThisSwing && hero.Hits(delta, gear))
        {
            foe.HitThisSwing = true;
            Damage(foe, direction, Blow(hero,weapon,foe), weapon == "axe" ? 0 : axe ? 16 : 6, axe);
            Landed(foe, hero, weapon, direction, true);
            return true;
        }
        return false;
    }

    void UpdateFoe(Foe foe, StreetRun hero, Inventory gear, float dt)
    {
        float speed = IsBoss(foe) || Foes.Length == 1 ? 49 : 63;
        foe.Flash = Math.Max(0, foe.Flash - dt);
        if (foe.Life == 0) return;
        var delta = foe.Enemy - hero.Feet;
        float distance = delta.Length();
        var direction = distance > .001f ? delta / distance : Vector2.UnitX;
        if (Strike(foe, hero, gear, direction))
        {
            if (foe.Life == 0) return;
            delta = foe.Enemy - hero.Feet;
            distance = delta.Length();
        }

        if (foe.Frozen > 0) return;
        dt = Pace(foe, dt);
        if (Gallery)
        {
            FlyAndFire(foe, hero.Feet, dt);
            return;
        }

        // Commit to the direction at windup. A sidestep can evade the claw.
        if (foe.Attack <= 0)
        {
            if (Unseen) return;
            foe.Facing = ((int)MathF.Round(MathF.Atan2(-direction.Y, -direction.X) * 4 / MathF.PI) + 8) % 8;
            if (distance > Engage) foe.Enemy = Constrain(foe.Enemy - direction * Math.Min(distance - Engage, speed * dt));
            else if (Starts(foe)) foe.Attack = Windup + Recovery;
            return;
        }
        bool beforeContact = foe.Attack > Recovery;
        foe.Attack = Math.Max(0, foe.Attack - dt);
        if (!beforeContact || foe.Attack > Recovery || distance > ClawReach || !InArc(-delta, foe.Facing, .65f)) return;
        ResolveHit(hero, gear, direction, AttackKind.Melee, 1);
    }

    void FlyAndFire(Foe foe, Vector2 player, float dt)
    {
        var aim = player - foe.Enemy;
        foe.Facing = ((int)MathF.Round(MathF.Atan2(aim.Y, aim.X) * 4 / MathF.PI) + 8) % 8;
        if (foe.Flash > 0) return;
        if (Shot != null)
        {
            // Commit at launch. The shield can turn the bolt without steering the moth.
            if (aim.LengthSquared() < 42 * 42 && Vector2.Dot(Glide, aim) > 0)
                Glide = new(-Glide.Y, Glide.X);
            foe.Enemy = Constrain(foe.Enemy + Glide * (GlideSpeed * dt));
            return;
        }

        var offset = FiringPoints[FlightTarget] + FlightOffset - foe.Enemy;
        // Usually aim during the approach. Occasionally hover for the entire cast.
        float distance = offset.Length();
        if (distance > 1 && (aim.LengthSquared() > 21 * 21 || Vector2.Dot(offset, aim) <= 0))
        {
            float speed = PauseToAim ? FlightSpeed : Math.Min(FlightSpeed, distance / Math.Max(dt, foe.Attack));
            foe.Enemy += offset * (Math.Min(distance, speed * dt) / distance);
            if (PauseToAim || distance > FlightSpeed * PauseSeconds) return;
            aim = player - foe.Enemy;
        }

        foe.Attack = Math.Max(0, foe.Attack - dt);
        if (foe.Attack > 0 || !Starts(foe)) return;
        Shot = new Bolt { Position = foe.Enemy, Direction = aim.LengthSquared() > .001f ? Vector2.Normalize(aim) : Vector2.UnitX };
        // Save the next seed so replaying a save makes the same choices.
        var random = new Random(FlightSeed);
        FlightTarget = (FlightTarget + random.Next(1, FiringPoints.Length)) % FiringPoints.Length;
        float drift = PauseToAim ? 0 : random.Next(-1, 2) * Drift;
        var side = new Vector2(-Shot.Direction.Y, Shot.Direction.X);
        Glide = Vector2.Normalize(Shot.Direction + side * drift);
        PauseToAim = random.Next(PauseEvery) == 0;
        FlightSeed = random.Next();
        foe.Attack = PauseSeconds;
    }

    internal enum AttackKind { Melee, Projectile }

    // towardSource points from the hero to the attacker or incoming shot.
    internal bool ResolveHit(StreetRun hero, Inventory gear, Vector2 towardSource, AttackKind kind, float hearts, bool grab = false)
    {
        // An enemy that stands frozen cannot hurt, and Growth gives a moment to get away.
        if (hero.Gifts.Stopped > 0 || hero.Gifts.Grace > 0) return false;
        // Nobody can answer a hand that closes.
        if(kind==AttackKind.Melee&&!grab&&hero.ConsumeRiposte())
        {
            Foe target=null;float nearest=float.MaxValue;
            foreach(var foe in Foes){float d=Vector2.DistanceSquared(foe.Enemy,hero.Feet);if(foe.Life>0&&!foe.Walked&&(SignatureAllowed==null||SignatureAllowed(foe))&&d<nearest&&InArc(foe.Enemy-hero.Feet,hero.SpecialFacing,.5f)){target=foe;nearest=d;}}
            Answer=Reply(hearts);AnswerAge=0;AnswerAt=target?.Enemy;
            if(target!=null)Damage(target,Unit(target.Enemy-hero.Feet),Answer*Tempered(hero),8,Answer>=4);
            return true;
        }
        if (Impact > 0 || hero.Hearts == 0) return false;
        string shield = gear.Item(Inventory.ShieldSlot);
        Blocked = hero.Blocks(towardSource, gear);
        float fraction = !Blocked ? 1 : kind == AttackKind.Projectile ? 0 :
            shield switch { "rusty-shield" => .5f, "greatshield" => .0625f, "shield" => .125f, _ => .25f };
        Impact = ProtectionSeconds;
        GuardFacing = hero.Facing;
        if (Blocked) HitStop = .045f;
        if (!Blocked && hero.Gifts.BreakIce())
        {
            Blocked = true;
            HitStop = .045f;
            return false;
        }
        if (Blocked && shield == "greatshield") hero.OpenAnswer();
        // One impact window prevents overlapping claws from taking three hearts at once.
        float push = !Blocked ? UnshieldedPush : shield is "shield" or "greatshield" ? OakPush : BucklerPush;
        if (Blocked && hero.Gifts.Has(Gift.HeldDoor))
        {
            push = 0;
            fraction *= Gifts.GuardShare;
        }
        hero.ReceiveBlow(-Vector2.Normalize(towardSource) * push, Blocked, hero.Gifts.Absorb(hearts * fraction));
        return Blocked;
    }
}
