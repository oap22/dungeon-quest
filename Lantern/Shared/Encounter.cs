using System;
using System.Numerics;

// Fixed-room melee. Times are seconds, positions are ground pixels.
// All mutable fields belong to the save so a loaded attack cannot hit twice.
public sealed class Encounter
{
    public static readonly Vector2 Entrance = new(124, 153);
    public static Vector2 Inside(Vector2 p) => Vector2.Clamp(p, new(32, 83), new(448, 223));
    public const int BossLife = 12, SmallLife = 3;
    public const float Windup = .58f, Recovery = .64f, PushSeconds = .18f;
    public const float ProtectionSeconds = .32f;
    const float UnshieldedPush = 52, BucklerPush = 40, OakPush = 24;
    const float Engage = 31, ClawReach = 40;
    public Vector2 Push;
    public float PushTime, Impact, HitStop;
    public int GuardFacing;
    public bool Blocked;
    public Crab[] Crabs;
    internal static Encounter Vault() => new()
    {
        Crabs = new Crab[]
    {
        new() { Enemy = new(353,153), Life = BossLife },
        new() { Enemy = new(272,92), Life = SmallLife },
        new() { Enemy = new(311,215), Life = SmallLife }
    }
    };

    internal bool Cleared => Array.TrueForAll(Crabs, crab => crab.Life == 0);
    internal bool IsBoss(Crab crab) => Crabs.Length == 3 && crab == Crabs[0];
    internal bool Valid() => Crabs != null && Crabs.Length is 1 or 3 &&
        Array.TrueForAll(Crabs, crab => crab != null && crab.Valid(IsBoss(crab) ? BossLife : SmallLife)) &&
        HitStop is >= 0 and <= .08f && GuardFacing is >= 0 and < 8 &&
        PushTime is >= 0 and <= PushSeconds && Push.LengthSquared() <= UnshieldedPush * UnshieldedPush + .01f && Impact is >= 0 and <= ProtectionSeconds;

    internal bool Clear(Vector2 p)
    {
        foreach (var crab in Crabs)
            if (crab.Life > 0 && Vector2.DistanceSquared(p, crab.Enemy) < 20 * 20) return false;
        return true;
    }

    internal static bool InArc(Vector2 delta, int facing, float cosine)
    {
        float angle = facing * MathF.PI / 4;
        return Vector2.Dot(delta, new(MathF.Cos(angle), MathF.Sin(angle))) >= delta.Length() * cosine;
    }

    internal void Step(StreetRun hero, Inventory gear, float dt)
    {
        Impact = Math.Max(0, Impact - dt);
        foreach (var crab in Crabs) UpdateCrab(crab, hero, gear, dt);
        if (Crabs.Length > 1) Separate(hero.Feet);
    }

    // Keep bodies apart so the smaller claws remain visible around the boss.
    void Separate(Vector2 feet)
    {
        for (int i = 0; i < Crabs.Length; i++)
        {
            var crab = Crabs[i];
            if (crab.Life == 0) continue;
            for (int j = 0; j < i; j++)
            {
                var other = Crabs[j];
                if (other.Life == 0) continue;
                var gap = crab.Enemy - other.Enemy;
                float spacing = IsBoss(other) ? 31 : 24;
                if (gap.LengthSquared() >= spacing * spacing) continue;
                var away = gap.LengthSquared() < .001f ? Vector2.UnitY : Vector2.Normalize(gap);
                var correction = away * (spacing - gap.Length()) * .5f;
                crab.Enemy = Inside(crab.Enemy + correction);
                other.Enemy = Inside(other.Enemy - correction);
            }
            var delta = crab.Enemy - feet;
            if (delta.LengthSquared() < 400)
            {
                var away = delta.LengthSquared() < .001f ? Vector2.UnitX : Vector2.Normalize(delta);
                crab.Enemy = Inside(feet + away * 20);
            }
        }
    }

    void UpdateCrab(Crab crab, StreetRun hero, Inventory gear, float dt)
    {
        float speed = IsBoss(crab) || Crabs.Length == 1 ? 49 : 63;
        crab.Flash = Math.Max(0, crab.Flash - dt);
        if (crab.Life == 0) return;
        var delta = crab.Enemy - hero.Feet;
        float distance = delta.Length();
        var direction = distance > .001f ? delta / distance : Vector2.UnitX;
        string weapon = gear.Item(Inventory.WeaponSlot);
        bool axe = weapon == "axe";
        float frame = 23 * hero.SwingProgress;
        if (!crab.HitThisSwing && weapon != "" && frame >= (axe ? 10 : 8) && frame <= 14 &&
            distance <= (axe ? 35 : 39) && InArc(delta, hero.SwingFacing, axe ? .45f : .60f))
        {
            crab.Life--;
            crab.HitThisSwing = true;
            crab.Flash = .16f;
            crab.HeavyHit = axe;
            HitStop = axe ? .08f : .03f;
            var before = crab.Enemy;
            crab.Enemy = Inside(crab.Enemy + direction * (axe ? 16 : 6));
            crab.Recoil = crab.Enemy - before;
            if (crab.Life == 0) return;
            delta = crab.Enemy - hero.Feet;
            distance = delta.Length();
        }

        // Commit to the direction at windup. A sidestep can evade the claw.
        if (crab.Attack <= 0)
        {
            crab.Facing = ((int)MathF.Round(MathF.Atan2(-direction.Y, -direction.X) * 4 / MathF.PI) + 8) % 8;
            if (distance > Engage) crab.Enemy = Inside(crab.Enemy - direction * Math.Min(distance - Engage, speed * dt));
            else crab.Attack = Windup + Recovery;
            return;
        }
        bool beforeContact = crab.Attack > Recovery;
        crab.Attack = Math.Max(0, crab.Attack - dt);
        if (!beforeContact || crab.Attack > Recovery || distance > ClawReach || !InArc(-delta, crab.Facing, .65f)) return;
        ResolveHit(hero, gear, direction, AttackKind.Melee, 1);
    }

    internal enum AttackKind { Melee, Projectile }

    // towardSource points from the hero to the attacker or incoming shot.
    internal void ResolveHit(StreetRun hero, Inventory gear, Vector2 towardSource, AttackKind kind, float hearts)
    {
        if (Impact > 0 || hero.Hearts == 0) return;
        string shield = gear.Item(Inventory.ShieldSlot);
        Blocked = hero.SwingTime == 0 && shield != "" && InArc(towardSource, hero.Facing, .7071067f);
        float fraction = !Blocked ? 1 : kind == AttackKind.Projectile ? 0 :
            shield == "shield" ? .125f : .25f;
        Impact = ProtectionSeconds;
        GuardFacing = hero.Facing;
        if (Blocked) HitStop = .045f;
        // One impact window prevents overlapping claws from taking three hearts at once.
        float push = !Blocked ? UnshieldedPush : shield == "shield" ? OakPush : BucklerPush;
        hero.ReceiveBlow(-Vector2.Normalize(towardSource) * push, Blocked, hearts * fraction);
    }
}
