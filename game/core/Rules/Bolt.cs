using System;
using System.Numerics;

// Ground coordinates match the actor feet. The renderer lifts the orb to shield height.
public sealed class Bolt
{
    public Vector2 Position, Direction;
    // Snapshot the shield at impact. Swapping gear cannot upgrade a shot in flight.
    public float ReturnDamage;
    internal bool Reflected => ReturnDamage > 0;
    internal const float OakDamage = 1.5f, BucklerDamage = 1, RustyDamage = .5f;
    // In-flight returns in older saves retain the damage locked in at contact.
    internal bool OakReturn => ReturnDamage is OakDamage or 3;
    const float IncomingSpeed = 126, ReturnSpeed = 185;

    internal bool Valid() => Encounter.Inside(Position) == Position &&
        MathF.Abs(Direction.LengthSquared() - 1) < .001f && ReturnDamage is 0 or RustyDamage or BucklerDamage or OakDamage or 2 or 3;

    internal void Advance(Encounter room, StreetRun hero, Inventory gear, float dt)
    {
        // Short steps prevent a fast return from skipping its first target.
        float travel = dt * (Reflected ? ReturnSpeed : IncomingSpeed);
        while (travel > 0)
        {
            float step = Math.Min(4, travel);
            travel -= step;
            Position += Direction * step;
            if (room.Constrain(Position) != Position) { room.Shot = null; return; }
            if (!Reflected)
            {
                if (Vector2.DistanceSquared(Position, hero.Feet) > 14 * 14) continue;
                if (!room.ResolveHit(hero, gear, -Direction, Encounter.AttackKind.Projectile, room.ShotHearts))
                {
                    room.Shot = null;
                    return;
                }
                float angle = hero.Facing * MathF.PI / 4;
                Direction = new(MathF.Cos(angle), MathF.Sin(angle));
                Position = room.Constrain(hero.Feet + Direction * 14);
                ReturnDamage = gear.Item(Inventory.ShieldSlot) switch {
                    "shield" => OakDamage, "rusty-shield" => RustyDamage, _ => BucklerDamage
                };
                return;
            }
            foreach (var foe in room.Foes)
            {
                if (foe.Life <= 0 || foe.Walked || Vector2.DistanceSquared(Position, foe.Enemy) > 16 * 16) continue;
                room.Damage(foe, Direction, ReturnDamage * room.Stats(foe).ReflectedDamage * (hero.Gifts.Has(Gift.HeldDoor) ? Gifts.ShotShare : 1), 12, false);
                room.Shot = null;
                return;
            }
        }
    }
}
