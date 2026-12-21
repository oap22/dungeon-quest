using System;
using System.Numerics;

// Fixed-room melee. Times are seconds, positions are ground pixels.
// All mutable fields belong to the save so a loaded attack cannot hit twice.
public sealed class Encounter
{
    public static readonly Vector2 Entrance = new(124, 153);
    public static Vector2 Inside(Vector2 p) => Vector2.Clamp(p, new(32, 83), new(448, 223));
    public const int MaxLife = 3;
    public const float Windup = .58f, Recovery = .64f;
    const float Speed = 49, Engage = 31, ClawReach = 40;
    public Vector2 Recoil;
    public Vector2 Enemy = new(353, 153);
    public int Life = MaxLife, Facing = 4;
    public float Attack, Flash, Impact, HitStop;
    public bool HeavyHit;
    public int GuardFacing;
    public bool HitThisSwing, Blocked;
    public bool Valid() => Inside(Enemy) == Enemy && Recoil.LengthSquared() <= 257 && Facing is >= 0 and < 8 &&
        Life is >= 0 and <= MaxLife && Attack >= 0 && Attack <= Windup + Recovery &&
        HitStop is >= 0 and <= .08f && GuardFacing is >= 0 and < 8 &&
        Flash is >= 0 and <= .16f && Impact is >= 0 and <= .32f;

    internal static bool InArc(Vector2 delta, int facing, float cosine)
    {
        float angle = facing * MathF.PI / 4;
        return Vector2.Dot(delta, new(MathF.Cos(angle), MathF.Sin(angle))) >= delta.Length() * cosine;
    }

    internal void Step(StreetRun hero, Inventory gear, float dt)
    {
        Flash = Math.Max(0, Flash - dt);
        Impact = Math.Max(0, Impact - dt);
        if (Life == 0) return;
        var delta = Enemy - hero.Feet;
        float distance = delta.Length();
        var direction = distance > .001f ? delta / distance : Vector2.UnitX;
        string weapon = gear.Item(Inventory.WeaponSlot);
        bool axe = weapon == "axe";
        float frame = 23 * hero.SwingProgress;
        if (!HitThisSwing && weapon != "" && frame >= (axe ? 10 : 8) && frame <= 14 &&
            distance <= (axe ? 35 : 39) && InArc(delta, hero.SwingFacing, axe ? .45f : .60f))
        {
            Life--;
            HitThisSwing = true;
            Flash = .16f;
            HeavyHit = axe;
            HitStop = axe ? .08f : .03f;
            var before = Enemy;
            Enemy = Inside(Enemy + direction * (axe ? 16 : 6));
            Recoil = Enemy - before;
            if (Life == 0) return;
            delta = Enemy - hero.Feet;
            distance = delta.Length();
        }

        // Commit to the direction at windup. A sidestep can evade the claw.
        if (Attack <= 0)
        {
            Facing = ((int)MathF.Round(MathF.Atan2(-direction.Y, -direction.X) * 4 / MathF.PI) + 8) % 8;
            if (distance > Engage) Enemy = Inside(Enemy - direction * Math.Min(distance - Engage, Speed * dt));
            else Attack = Windup + Recovery;
            return;
        }
        bool beforeContact = Attack > Recovery;
        Attack = Math.Max(0, Attack - dt);
        if (!beforeContact || Attack > Recovery || distance > ClawReach || !InArc(-delta, Facing, .65f)) return;
        Blocked = hero.SwingTime == 0 && gear.Item(Inventory.ShieldSlot) != "" &&
            InArc(delta, hero.Facing, .7071067f);
        Impact = .32f;
        GuardFacing = hero.Facing;
        if (Blocked) HitStop = .045f;
        hero.ReceiveBlow(-direction * (Blocked ? 10 : 18), Blocked);
    }
}
