using Godot;
using System;
using static Mathf;
using Vector2=Point2;
using Vector3=Point3;

/// <summary>What the traveller does with the weapon. T runs from 0 to 1.</summary>
/// <param name="Third">The third swing of the warrior sword, which is a thrust.</param>
readonly record struct Act(Act.Kind Do, float T, bool Third = false)
{
    public enum Kind { Carry, Swing, Charge, Release }
    public static readonly Act Carry = new(Kind.Carry, 0);
    public bool Idle => Do == Kind.Carry;
}

/// <summary>One moment of a held weapon, in screen pixels of the 48 x 54 body cell. Depth grows toward the viewer.</summary>
readonly record struct Hold(Vector3 Right, Vector3 Left, Vector3 Axis, bool Both, float Lean, float Turn)
{
    public Vector2 Grip => new(Right.X, Right.Y);
    public Vector2 Other => new(Left.X, Left.Y);
    /// <summary>A point on the weapon, measured up the shaft from the right fist.</summary>
    public Vector3 Along(float a) => Right + Axis * a;
}

/// <summary>Moves weapons in space around the body, then projects them to the street.</summary>
/// <remarks>
/// Every key is written once for all eight directions. A place is (forward, right, up) in pixels
/// from the ground under the traveller. Yaw turns from forward toward the right hand. Rise is up.
/// Combat timing stays in the rules: the blade crosses the target during frames 8 to 14 of 23,
/// or 10 to 14 for the axe and hammer. See StreetRun.Hits.
/// </remarks>
static class WeaponRig
{
    /// <summary>Ground depth is drawn this much shorter than height.</summary>
    public const float Flat = .6f;
    const float ArmReach = 15;

    enum Move { Cut, Sweep, Slam, Thrust, Stab, Lash, Guard }
    readonly record struct Style(Move Swing, Move Signature, float Second, bool Long = false);
    static Style For(string id) => id switch
    {
        "axe" => new(Move.Sweep, Move.Sweep, -9),
        "hammer" => new(Move.Slam, Move.Slam, -9),
        "maul" => new(Move.Slam, Move.Slam, -9),
        "crescent" => new(Move.Sweep, Move.Sweep, -9),
        "winter" => new(Move.Sweep, Move.Slam, -5),
        "trident" => new(Move.Thrust, Move.Thrust, 9, true),
        "rapier" => new(Move.Stab, Move.Guard, 0),
        "sting" or "needle" => new(Move.Stab, Move.Stab, 0),
        "saber" or "fang" => new(Move.Cut, Move.Stab, 0),
        "dawnbringer" => new(Move.Cut, Move.Stab, 0),
        "thornlash" => new(Move.Lash, Move.Stab, 0),
        _ => new(Move.Cut, Move.Cut, 0)
    };
    public static bool Bow(string id) => id == "starfall";
    public static bool Whip(string id) => id == "thornlash";
    /// <summary>A point leads these attacks, so no edge has to turn into the cut.</summary>
    static Move Now(string id, Act act) => act.Third ? Move.Stab : act.Do == Act.Kind.Swing ? For(id).Swing : For(id).Signature;
    public static bool Points(string id, Act act) => Now(id, act) is Move.Stab or Move.Thrust or Move.Guard;
    public static bool Slams(string id, Act act) => Now(id, act) == Move.Slam;
    public static bool Slams(string id) => For(id).Swing == Move.Slam;

    readonly record struct Key(float T, float Yaw, float Rise, float F, float R, float U, float Lean, float Turn);
    // The hold at .33 loads the shoulder. The cut runs from there to .60 and stays out until .74.
    static readonly Key[] Cut = {
        new(.20f, 125, 52, -1, 8, 31, -3, 1), new(.33f, 112, 44, 1, 8, 30, -2, 1),
        new(.46f, 5, 8, 12, 2, 23, 3, 0), new(.60f, -92, -18, 7, -5, 19, 4, -1), new(.74f, -106, -24, 5, -6, 18, 3, -1)
    };
    static readonly Key[] Sweep = {
        new(.22f, 135, 42, -1, 6, 27, -4, 1), new(.34f, 122, 36, 0, 6, 27, -4, 1),
        new(.47f, 10, 4, 11, 1, 21, 3, 0), new(.60f, -95, -14, 7, -5, 19, 4, -1), new(.76f, -112, -18, 5, -6, 19, 3, -1)
    };
    static readonly Key[] Slam = {
        new(.24f, 0, 118, 1, 3, 35, -4, 0), new(.40f, 0, 108, 2, 3, 36, -3, 0),
        new(.52f, 0, -24, 12, 1, 17, 5, 0), new(.60f, 0, -28, 12, 1, 16, 5, 0), new(.77f, 0, -26, 12, 1, 16, 4, 0)
    };
    static readonly Key[] Thrust = {
        new(.20f, 4, 6, -5, 6, 22, -4, 1), new(.33f, 2, 3, -6, 6, 22, -4, 1),
        new(.42f, 0, 0, 13, 3, 22, 5, 0), new(.61f, 0, 0, 14, 3, 22, 5, 0), new(.74f, 0, 4, 8, 4, 22, 2, 0)
    };
    static readonly Key[] Stab = {
        new(.18f, 8, 8, -3, 7, 24, -3, 1), new(.32f, 4, 4, -4, 7, 24, -3, 1),
        new(.41f, 0, 0, 16, 3, 24, 5, 0), new(.60f, 0, 0, 16, 3, 24, 5, 0), new(.74f, 5, 8, 9, 5, 21, 2, 0)
    };

    // The rapier waits upright for a blow to answer.
    static readonly Key[] Guard = { new(.36f, 10, 72, 10, 3, 24, -2, 0), new(.74f, 10, 74, 10, 3, 24, -2, 0) };

    // At rest, clockwise from east. Weapons stay beside or above the body so the outline is clear.
    readonly record struct Rest(float Yaw, float Rise, float F, float R, float U);
    static readonly Rest[] OneHand = {
        new(0, -12, 9, 5, 19), new(25, -36, 7, 7, 19), new(42, -46, 4, 8, 19), new(15, -28, 9, 5, 19),
        new(0, -10, 10, 4, 19), new(0, 14, 12, 4, 20), new(35, 42, 4, 9, 20), new(8, 12, 8, 6, 19)
    };
    static readonly Rest[] TwoHand = {
        new(0, 62, 9, 3, 24), new(132, 50, 5, 7, 23), new(90, 54, 7, 4, 23), new(45, 58, 8, 3, 23),
        new(0, 62, 9, 3, 24), new(0, 56, 9, 3, 23), new(90, 54, 7, 4, 23), new(45, 58, 8, 3, 23)
    };

    static float Away(float heading) => Max(0, -Sin(heading));
    static Vector3 Carry(Style style, string id, int d, bool running, float phase, out float yaw, out float rise)
    {
        var rest = (style.Second != 0 ? TwoHand : OneHand)[d];
        yaw = rest.Yaw; rise = rest.Rise;
        var place = new Vector3(rest.F, rest.R, rest.U);
        if (style.Long) { rise -= d is 0 or 4 ? 14 : 4; place.Z -= 2; }
        if (id is "rapier" or "needle" && d is 0 or 4) rise += 26;
        if (Whip(id)) rise = 24;
        // The weight of the weapon trails each step. At rest it moves with the breath.
        float cycle = phase * Tau;
        if (running)
        {
            rise += (style.Second != 0 ? 5 : 8) * Sin(cycle * 2 - .8f);
            place.X += (style.Second != 0 ? .8f : 1.8f) * Cos(cycle);
        }
        else rise += 1.5f * Sin(cycle * 2);
        return place;
    }

    /// <summary>A weapon that starts high on the far side and ends low on the near side reads as a downward cut.</summary>
    static int Side(int d) => d is 0 or 1 or 7 ? -1 : 1;

    static float SwingTime(Act act) => act.Do switch
    {
        Act.Kind.Swing => act.T,
        // Draw back early, then strain against the hold.
        Act.Kind.Charge => .30f * SmoothStep(0, .45f, act.T),
        // The rules resolve a signature on its first tick, so the blade is already moving.
        _ => act.T < .16f ? Lerp(.36f, .60f, act.T / .16f) : act.T < .5f ? Lerp(.60f, .74f, (act.T - .16f) / .34f) : Lerp(.74f, 1, (act.T - .5f) / .5f)
    };

    /// <summary>The spin of the crescent turns the whole body once.</summary>
    public static float Spin(string id, Act act) => id == "crescent" && act.Do == Act.Kind.Release
        ? -Tau * SmoothStep(0, .5f, act.T) : 0;

    /// <param name="both">False skips the search for the second fist, for callers that follow only the blade.</param>
    public static Hold Sample(string id, int facing, Act act, bool running, float phase, Vector2 body, bool both = true) =>
        Bow(id) ? Bent(id, facing, act, running, phase, body) : new Blow(id, facing, act, running, phase, body).At(act.T, both);

    static Hold Bent(string id, int facing, Act act, bool running, float phase, Vector2 body)
    {
        float spin = Spin(id, act), heading = facing * Pi / 4 + spin;
        int d = PosMod(facing + RoundToInt(spin / (Pi / 4)), 8);
        return Archer(heading, d, act, running, phase, body);
    }

    [System.Runtime.CompilerServices.InlineArray(7)]
    struct Keys { Key first; }

    /// <summary>One move of a weapon, worked out once and then asked for many moments. Not for the bow.</summary>
    /// <remarks>The spin of the crescent changes its heading all the time, so each moment of it needs its own Blow.</remarks>
    public readonly struct Blow
    {
        readonly Act act;
        readonly Style style;
        readonly Move move;
        // The first and the last key are the carried weapon.
        readonly Keys keys;
        readonly int count;
        readonly float yaw, rise, spin, cos, sin;
        readonly Vector3 place;
        readonly Vector2 body;

        public Blow(string id, int facing, Act act, bool running, float phase, Vector2 body)
        {
            this.act = act; this.body = body;
            spin = Spin(id, act);
            float heading = facing * Pi / 4 + spin;
            int d = PosMod(facing + RoundToInt(spin / (Pi / 4)), 8);
            cos = Cos(heading); sin = Sin(heading);
            style = For(id);
            place = Carry(style, id, d, running, phase, out yaw, out rise);
            if (act.Idle) return;
            move = act.Third ? Move.Stab : act.Do == Act.Kind.Swing ? style.Swing : style.Signature;
            var from = move switch { Move.Sweep => Sweep, Move.Slam => Slam, Move.Thrust => Thrust, Move.Stab => Stab, Move.Guard => Guard, _ => Cut };
            int side = move is Move.Cut or Move.Sweep or Move.Lash ? Side(facing) : 1;
            float away = Away(heading);
            bool late = id is "axe" or "hammer";
            count = from.Length;
            keys[0] = new(0, yaw, rise, place.X, place.Y, place.Z, 0, 0);
            keys[count + 1] = new(1, yaw, rise, place.X, place.Y, place.Z, 0, 0);
            for (int i = 0; i < count; i++)
            {
                var k = from[i];
                // Seen from behind, a low blade would vanish in front of the body. Keep it higher there.
                if (k.Rise < 20) k = k with { Rise = k.Rise + away * move switch { Move.Slam => 62, Move.Thrust or Move.Stab => 17, _ => 34 }, U = k.U + 3 * away };
                if (late && k.T is > .3f and < .5f) k = k with { T = k.T + .05f };
                keys[i + 1] = k with { Yaw = k.Yaw * side, R = k.R * side, Turn = k.Turn * side };
            }
        }

        public Hold At(float moment, bool both)
        {
            float yaw = this.yaw, rise = this.rise, lean = 0, turn = 0;
            var place = this.place;
            if (!act.Idle)
            {
                float t = SwingTime(act with { T = moment });
                if (spin != 0 && moment < .5f)
                {
                    // Hold the blade level and let the body carry it round.
                    (yaw, rise, place, lean) = (35, 2, new(11, 3, 21), 1);
                }
                else
                {
                    int i = -1;
                    while (i < count - 1 && keys[i + 2].T <= t) i++;
                    ref readonly Key a = ref keys[i + 1], b = ref keys[i + 2];
                    float f = Clamp((t - a.T) / Max(.001f, b.T - a.T), 0, 1);
                    // The strike runs at full speed. Everything else eases.
                    if (i is < 1 or > 2 || move == Move.Guard) f = SmoothStep(0, 1, f);
                    yaw = Lerp(a.Yaw, b.Yaw, f); rise = Lerp(a.Rise, b.Rise, f);
                    place = new(Lerp(a.F, b.F, f), Lerp(a.R, b.R, f), Lerp(a.U, b.U, f));
                    lean = Lerp(a.Lean, b.Lean, f); turn = Lerp(a.Turn, b.Turn, f);
                }
                if (act.Do == Act.Kind.Charge && moment > .45f) place.Z += .6f * Sin(moment * 90);
            }
            // Keep the right fist within the reach of its shoulder.
            var shoulder = new Vector3(0, 5, 27);
            if (place.DistanceTo(shoulder) > ArmReach + 1.5f) place = shoulder + (place - shoulder).Normalized() * (ArmReach + 1.5f);
            float y = DegToRad(yaw), r = DegToRad(rise), flat = Cos(r);
            var axis = new Vector3(flat * Cos(y), flat * Sin(y), Sin(r));
            // The second fist slides along the shaft to the closest place that the left arm can reach.
            float second = style.Second;
            if (second != 0 && both)
            {
                var left = new Vector3(0, -5, 27);
                float best = float.MaxValue;
                for (float a = style.Second; Math.Abs(a) >= 4; a -= Math.Sign(style.Second) * .5f)
                {
                    float miss = Max(0, (place + axis * a).DistanceTo(left) - ArmReach);
                    if (miss < best - .01f) { best = miss; second = a; }
                }
            }
            return new(Project(place, cos, sin, body), Project(place + axis * second, cos, sin, body), Turned(axis, cos, sin), style.Second != 0, lean, turn);
        }
    }

    /// <summary>Screen position and depth of a place beside the body.</summary>
    public static Vector3 Project(Vector3 place, float heading, Vector2 body) => Project(place, Cos(heading), Sin(heading), body);
    static Vector3 Project(Vector3 place, float c, float s, Vector2 body)
    {
        var p = Turned(place, c, s);
        return new(24 + body.X + p.X, 46 + body.Y + p.Y, p.Z);
    }
    static Vector3 Turned(Vector3 v, float heading) => Turned(v, Cos(heading), Sin(heading));
    static Vector3 Turned(Vector3 v, float c, float s)
    {
        float deep = v.X * s + v.Y * c;
        return new(v.X * c - v.Y * s, deep * Flat - v.Z, deep);
    }
    public static Vector3 Shoulder(bool right, float heading, Vector2 body) => Project(new(0, right ? 5 : -5, 27), heading, body);

    // The bow rides in the left hand. Axis is the upper limb. The right hand draws the string.
    static Hold Archer(float heading, int d, Act act, bool running, float phase, Vector2 body)
    {
        float raised = act.Do switch { Act.Kind.Charge => SmoothStep(0, .25f, act.T), Act.Kind.Release => 1 - SmoothStep(.55f, 1, act.T), _ => 0 };
        float drawn = act.Do == Act.Kind.Charge ? SmoothStep(.1f, .85f, act.T) : 0;
        float sway = running ? Cos(phase * Tau) : 0;
        var bow = new Vector3((d is 0 or 7 ? 11 : 6) + sway, d == 0 ? -4 : -8, 19).Lerp(new(14, -2, 25), raised);
        var free = new Vector3(2 - sway * 3, 8, 18).Lerp(new(10, 1, 25), raised);
        free = free.Lerp(new(-1, 5, 26), act.Do == Act.Kind.Release ? raised * (1 - SmoothStep(.2f, .5f, act.T)) : drawn);
        // Lay the bow over when it points up or down the screen, so its curve stays in view.
        float roll = Math.Abs(Sin(heading)) * Lerp(.7f, 1.25f, raised);
        var limb = new Vector3(Lerp(-.25f, 0, raised), -Sin(roll), Cos(roll)).Normalized();
        return new(Project(free, heading, body), Project(bow, heading, body), Turned(limb, heading), true, drawn * -1.5f, 0);
    }
    public static float Drawn(Act act) => act.Do == Act.Kind.Charge ? SmoothStep(.1f, .85f, act.T) : 0;
}
