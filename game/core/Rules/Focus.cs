using System;
using System.Linq;
using System.Numerics;

public sealed partial class Encounter
{
    /// <summary>Foes that the traveller cannot see for what they are, such as a strawman that has not moved yet. No sign may give them away.</summary>
    internal Func<Foe, bool> Unnoticed;
    /// <summary>Replaces the usual rule for a foe whose parts can be seen before they can be hit.</summary>
    internal Func<Foe, bool> Markable;
    /// <summary>One that hides can be marked for as long as Dawnbringer's light shows it.</summary>
    internal bool CanMark(Foe foe) => foe.Life > 0 && !foe.Walked && foe.Enemy.X >= 0 &&
        (Markable?.Invoke(foe) ?? (!foe.Below || foe.Shown > 0)) && Unnoticed?.Invoke(foe) != true;
}

// Lock-on. Holding the guard button turns the traveller to one foe. A weapon for two hands still cannot block.
public sealed partial class StreetRun
{
    internal const float MarkRange = 190, KeepRange = 240, FocusSpeed = .8f;
    const float AgainSeconds = .6f;
    /// <summary>The player's setting. Without it the guard works by hand, as it did before.</summary>
    public bool LockOn;
    /// <summary>The foe that the traveller faces while the guard button is held.</summary>
    internal Foe Mark { get; private set; }
    Foe lastMark;
    float letGo = -9;
    bool holding, flicked, byHand;

    /// <summary>One frame of the guard button and the aiming stick.</summary>
    internal void Hold(bool guard, Vector2 aim, Inventory gear)
    {
        bool pressed = guard && !holding;
        holding = guard;
        GuardHeld = guard && gear.Item(Inventory.ShieldSlot) != "";
        if (!guard || !LockOn || Fight == null || Hearts <= 0)
        {
            if (Mark != null) { lastMark = Mark; letGo = Clock; }
            Mark = null;
            AimGuard(aim, gear);
            return;
        }
        if (Mark != null && !Keeps(Mark)) Mark = null;
        if (Mark == null)
        {
            // Two quick presses go to the next foe around the traveller, and of two at the same angle to the nearer one.
            bool again = pressed && Clock - letGo < AgainSeconds && lastMark != null && Near(lastMark) && Array.IndexOf(Fight.Foes, lastMark) >= 0;
            Foe next = null;
            float least = 0, turn = 0;
            foreach (var foe in Fight.Foes)
            {
                if (!Near(foe)) continue;
                float far = Far(foe);
                if (Mark == null || far < least) (Mark, least) = (foe, far);
                if (!again || foe == lastMark) continue;
                float around = Around(lastMark, foe);
                if (next == null || around < turn || around == turn && far < Far(next)) (next, turn) = (foe, around);
            }
            Mark = next ?? Mark;
            byHand = false;
        }
        float tilt = aim.Length();
        if (tilt < .35f) flicked = byHand = false;
        else if (Mark != null && tilt > .6f && !flicked)
        {
            flicked = true;
            if (Beside(aim) is { } other) Mark = other;
            // Nobody stands on that side, so the stick turns the shield for as long as it is held.
            else byHand = Braced(gear);
        }
        if (Mark == null || byHand) AimGuard(aim, gear);
        else Face(Mark.Enemy - Feet);
    }
    void DropMark() { Mark = lastMark = null; holding = flicked = byHand = false; }

    bool Near(Foe foe) => Fight.CanMark(foe) && Far(foe) <= MarkRange;
    float Far(Foe foe) => Vector2.Distance(foe.Enemy, Feet);
    bool Keeps(Foe foe) => Array.IndexOf(Fight.Foes, foe) >= 0 && Fight.CanMark(foe) && Far(foe) <= KeepRange;
    static float Angle(Vector2 v) => MathF.Atan2(v.Y, v.X);
    float Around(Foe from, Foe to)
    {
        float turn = (Angle(to.Enemy - Feet) - Angle(from.Enemy - Feet)) % MathF.Tau;
        return turn <= 0 ? turn + MathF.Tau : turn;
    }
    Foe Beside(Vector2 aim)
    {
        var way = Vector2.Normalize(aim);
        return Fight.Foes.Where(f => f != Mark && Fight.CanMark(f) && Far(f) <= MarkRange &&
            Vector2.Dot(f.Enemy - Mark.Enemy, way) > .5f * Vector2.Distance(f.Enemy, Mark.Enemy))
            .MinBy(f => Vector2.Distance(f.Enemy, Mark.Enemy));
    }
    // The same small resistance as the stick, so a foe on the line between two directions does not make the body shake.
    void Face(Vector2 way)
    {
        if (way.LengthSquared() < 1) return;
        float octant = Angle(way) / Octant;
        if (Math.Abs(WrapEight(octant - Facing)) <= .58) return;
        Facing = ((int)MathF.Round(octant) + 8) % 8;
        poseAngle = MathF.IEEERemainder(Facing * Octant, MathF.Tau);
    }
    /// <summary>How fast the traveller walks while guarding or facing a foe.</summary>
    internal float Pace(Inventory gear) => Braced(gear) ? GuardSpeed : Mark != null ? FocusSpeed : 1;
    /// <summary>Where the walk goes. While a foe is marked, the body looks elsewhere.</summary>
    internal int Walks => Mark != null ? TravelDirection : Facing;
}
