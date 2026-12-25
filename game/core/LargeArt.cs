using Godot;
using System;
using System.Collections.Generic;

/// <summary>The big picture of a thing on the gear and relic pages, painted at its real size of 48 by 48.</summary>
/// <remarks>Each one keeps the design and the colours of its bag icon. Every picture is baked once.</remarks>
static partial class LargeArt
{
    public const int Size = 48;
    static readonly Dictionary<string, Canvas> Cache = new();
    public static Canvas Of(string id)
    {
        if (Cache.TryGetValue(id, out var done)) return done;
        var art = new string[Size * Size];
        Func<float, float, string> paint = id switch
        {
            "lantern" => Lantern, "hook" => Hook, "greaves" => Greaves,
            "shield" or "rusty-shield" => (x, y) => Kite(x, y, id == "rusty-shield"),
            "buckler" => Buckler, "sunmirror" => Mirror, "greatshield" => Great,
            "cloak" or "adventurer" => (x, y) => Cloak(x, y, id == "adventurer"), "tunic" => Tunic, "armor" => Armor,
            "potion" => Potion, "bread" => Bread, "apple" => Apple,
            _ => null
        };
        if (id.StartsWith("life-")) paint = (x, y) => Blessing(ItemIcons.Relics["relic-" + id[5..]], x, y);
        else if (id.StartsWith("relic-")) paint = (x, y) => Relic(ItemIcons.Relics[id], x, y);
        else if (Array.IndexOf(Inventory.Weapons, id) >= 0)
            // Weapons lie on the diagonal: s runs from the pommel to the tip, q across. Negative q faces the light.
            paint = (x, y) => Weapon(id, (x - y) * .7071f + 30, (x + y) * .7071f);
        Canvas picture;
        if (paint == null)
        {
            // Anything without a large picture lies in the middle at its own size.
            picture = new Canvas(Size, Size);
            ItemIcons.Draw(picture, id, Size / 2, Size / 2);
        }
        else
        {
            for (int y = 1; y < Size - 1; y++) for (int x = 1; x < Size - 1; x++) art[y * Size + x] = paint(x - 23.5f, y - 23.5f);
            picture = Finish(art);
        }
        return Cache[id] = picture;
    }

    // A thin outline tinted by the material, and one hard shadow down and to the right.
    static Canvas Finish(string[] art)
    {
        var picture = new Canvas(Size, Size);
        Color night = Canvas.Ink("0f0c1a");
        string At(int x, int y) => (uint)x < Size && (uint)y < Size ? art[y * Size + x] : null;
        var solid = new bool[Size * Size];
        for (int y = 0; y < Size; y++) for (int x = 0; x < Size; x++)
            {
                string own = At(x, y), near = own ?? At(x, y + 1) ?? At(x + 1, y) ?? At(x, y - 1) ?? At(x - 1, y);
                if (near == null) continue;
                solid[y * Size + x] = true;
                picture.SetPixel(x, y, own != null ? Canvas.Ink(own) : Canvas.Ink(near).Lerp(night, .86f));
            }
        for (int y = 2; y < Size; y++) for (int x = 2; x < Size; x++)
                if (!solid[y * Size + x] && solid[(y - 2) * Size + x - 2]) picture.SetPixel(x, y, Canvas.Ink("0d1024"));
        return picture;
    }

    static readonly string[] Gold = { "fff6cc", "ffd97e", "e0a24a", "a8662f", "6b3a28" }, Leather = { "c98a54", "a0623a", "754030", "4c2830" },
        Wood = { "e6b070", "bd7c46", "8a5234", "5a3230" }, Steel = { "f4ffff", "c2dae6", "8caabf", "5b7894", "394e6e" };
    // t runs from 0 on the lit side to 1 on the far side.
    static string Tone(string[] ramp, float t) => ramp[Math.Clamp((int)(t * ramp.Length), 0, ramp.Length - 1)];
    static string Across(string[] ramp, float q, float half) => Tone(ramp, (q / half + 1) * .5f);
    static float Far(float x, float y) => MathF.Sqrt(x * x + y * y);
    static float Wrap(float value, float size) => value - MathF.Floor(value / size) * size;
    /// <summary>A round knob, lit from one side.</summary>
    static string Knob(float s, float q, float r, string[] ramp)
    {
        float far = Far(s, q);
        return far > r ? null : Far(s, q + r * .45f) < r * .3f ? ramp[0] : Tone(ramp, .22f + (q / r + 1) * .36f + (far > r * .75f && q > 0 ? .12f : 0));
    }
    /// <summary>Leather wound round a grip. The cord shows as slanted lines.</summary>
    static string Grip(float s, float q, float half)
    {
        if (Math.Abs(q) > half) return null;
        float turn = Wrap(s + q * .7f, 3.6f);
        return turn < 1.1f ? Leather[3] : turn < 2.1f ? Across(Leather[..3], q - .5f, half) : Across(Leather[..3], q + .6f, half);
    }
    /// <summary>A round pole of wood with grain, a leather grip near the hand and a metal foot.</summary>
    static string Pole(float s, float q, float top, float grip = 16)
    {
        const float half = 2.2f;
        if (s < 0 || s > top || Math.Abs(q) > half) return null;
        if (s < 3.4f) return s > 2.4f ? Gold[4] : Across(Gold, q, half);
        if (s > 6 && s < grip) return Grip(s, q, half);
        if (s > 5 && s <= 6 || s >= grip && s < grip + 1) return Across(Gold, q, half);
        return Wrap(s * .9f + q * 3, 11) < 1.2f ? Wood[3] : Across(Wood, q, half);
    }
    /// <summary>Is a point inside a closed outline? Points are given as s, q pairs.</summary>
    static bool Inside(float s, float q, float[] p)
    {
        bool inside = false;
        for (int i = 0, j = p.Length - 2; i < p.Length; j = i, i += 2)
            if (p[i + 1] > q != p[j + 1] > q && s < (p[j] - p[i]) * (q - p[i + 1]) / (p[j + 1] - p[i + 1]) + p[i]) inside = !inside;
        return inside;
    }

    static string Weapon(string id, float s, float q) => id switch
    {
        "axe" => Axe(s, q), "hammer" => Hammer(s, q, false), "maul" => Hammer(s, q, true), "trident" => Trident(s, q),
        "crescent" => Crescent(s, q), "starfall" => Bow(s, q), "needle" => Needle(s, q), "thornlash" => Whip(s, q),
        _ => Blade(id, s, q)
    };

    // Every blade with a pommel, a wound grip and a guard.
    static string Blade(string id, float s, float q)
    {
        float side = Math.Abs(q);
        bool rusty = id == "rusty-sword", broad = id is "dawnbringer" or "briar" or "winter";
        string[] trim = rusty ? Rusted : Gold;
        float end = broad ? 12.6f : id == "sword" ? 11 : id == "rapier" ? 0 : rusty ? 10 : 7.4f;
        if (rusty) q = q + (s is > 15 and < 19 && q > 8 ? .8f : 0);
        // The cup of the rapier lies over the hand.
        if (id == "rapier" && Far(s - 19, q) is < 9.4f and > 6.8f) return Rapier(s, q);
        // The stone sits over everything else.
        if (id is "sword" or "saber" or "winter")
        {
            float stone = Far((s - 18.6f) * .9f, q);
            if (stone < 2.6f) return stone > 1.9f && q > 0 ? "145e6e" : q < -.6f ? "d8fff4" : q < .9f ? "5fe6d8" : "24929a";
            if (stone < 3.6f) return q < 0 ? Gold[1] : Gold[3];
        }
        if (s is > 16.6f and < 20.6f && side < end && end > 0)
        {
            // The guard swells at both ends. Its upper face takes the light.
            if (side > end - 3.2f) return Knob(s - 18.6f, side - end + 1.7f, 2.2f, trim) is { } knob ? q < 0 ? knob : Tone(trim, .55f + (s < 18 ? .25f : 0)) : null;
            if (s < 17.4f || s > 19.9f) return s < 18 ? trim[4] : trim[q < 0 ? 0 : 1];
            return Tone(trim, .3f + (q / end + 1) * .2f + (s < 18.4f ? .2f : 0));
        }
        if (broad && id != "winter" && s is >= 20.6f and < 26 && Math.Abs(side - end + 1.7f) < 1.9f - (s - 20.6f) * .28f) return q < 0 ? trim[1] : trim[3];
        if (Knob(s - 3.2f, q, 3.2f, trim) is { } ball) return ball;
        if (s is > 5.6f and < 16.8f) return s < 6.6f || s > 16 ? side < 2.8f ? Across(trim, q, 2.8f) : null : Grip(s, q, 2.5f);
        if (s < 19) return null;
        switch (id)
        {
            case "sword": return Straight(s, q, 4.9f, 49, 60, Steel, true);
            case "dawnbringer": return Dawn(s, q);
            case "briar": return Leaf(s, q);
            case "winter": return Ice(s, q);
            case "rusty-sword": return Rust(s, q);
            case "rapier": return Rapier(s, q);
            case "saber":
                float x = s * .5f + 1.4f - 8.4f, bend = (x - 1) * (18.6f - x) * .075f + q;
                float half = s > 48 ? (60 - s) * .33f : 4.1f;
                if (s < 20.6f || s > 60 || bend > half || bend < -half) return null;
                // The cutting edge lies on the outside of the curve.
                if (bend < -half + 1.3f) return "f2ffff";
                if (bend < -half + 2.5f) return "9deee6";
                if (Math.Abs(bend - 1.2f) < .55f && s < 46) return "2a5f7c";
                return bend < 1.2f ? "6fd0cf" : bend < half - 1.2f ? "4fa9b5" : "2d6684";
            case "fang":
                // A broad tooth. The long lower edge does the biting.
                float back = -3.4f - (s - 22) * .04f, bite = 3.2f + (s - 22) * .2f, tip = (58.5f - s) * 1.45f - 1;
                if (s < 20.6f || s > 58 || q < back || q > Math.Min(bite, tip)) return null;
                float rim = Math.Min(bite, tip) - q;
                if (rim < 1.2f) return "f2fffa";
                if (rim < 2.4f) return "aee0d6";
                if (q < back + 1.2f) return "d2f2ea";
                if (Math.Abs(q - back - 3) < .6f && s < 48) return "3a6076";
                return Wrap(s - q * .8f, 9) < 1 && q > back + 3.6f ? "4e8090" : q < 1.5f ? "82b8ba" : "639ba4";
            default:
                // Stinger: a hooked thorn made of plates.
                float a = (s - 22) * .5f, hook = -a * a * .044f, wide = 6.6f - a * .38f, v = q - hook - 3.6f;
                if (s < 20.6f || s > 57 || wide < 0 || Math.Abs(v) > wide) return null;
                if (s > 50) return "eaff9c";
                if (v < -wide + 1.2f) return "eaff9c";
                float plate = Wrap(s + v * .5f, 6.4f);
                return plate < 1 ? "31431f" : plate < 2.2f ? v < 0 ? "d6f084" : "8bae42" : Tone(new[] { "a9c94b", "a9c94b", "84a53c", "68842f", "4c6432" }, (v / wide + 1) * .5f);
        }
    }
    // A double-edged blade: bright bevel, flat, a dark groove and the shaded bevel.
    static string Straight(float s, float q, float wide, float narrows, float tip, string[] metal, bool groove)
    {
        float half = s > narrows ? (tip - s) * wide / (tip - narrows) : wide, side = Math.Abs(q);
        if (s < 20 || s > tip || side > half) return null;
        if (q < -half + 1.2f) return metal[0];
        if (q > half - 1.2f) return metal[2];
        if (groove && s < narrows - 4 && side < 1) return q < 0 ? metal[4] : metal[1];
        // Two slanted glints lie across the lit face.
        if (q < 0) return Wrap(s + q, 17) is > 12 and < 14 ? metal[0] : metal[1];
        return s > narrows - 4 && q < .8f ? metal[2] : metal[3];
    }
    static string Dawn(float s, float q)
    {
        string[] metal = { "fffbe0", "ffe88e", "f2b850", "cf8238", "8f4e30" };
        // Short rays rise from the guard along the middle of the blade.
        if (s < 34 && Math.Abs(q) < 1.6f + (34 - s) * .12f && s > 20) return Math.Abs(q) < .8f ? "ffffff" : q < 0 ? "f2b850" : "a85e30";
        return Math.Abs(q) < .8f && s < 57 ? "ffffff" : Straight(s, q, 6.2f, 48, 59.5f, metal, false);
    }
    static string Leaf(float s, float q)
    {
        string[] metal = { "f4ffe2", "b2e494", "4fa06c", "347a5a", "245046" };
        string ink = Straight(s, q, 6.2f, 47, 59.5f, metal, false);
        if (ink == null) return null;
        // Veins of a leaf run out from a pale rib.
        if (Math.Abs(q) < .8f) return q < 0 ? "f4ffe2" : "cdf0b0";
        return Math.Abs(q) < 4.8f && Wrap(s - Math.Abs(q) * 1.1f, 6.5f) < 1.1f && s < 52 ? q < 0 ? "6fbd7e" : "245046" : ink;
    }
    static string Ice(float s, float q)
    {
        // Icicles step outward along both edges.
        float side = Math.Abs(q), step = Wrap(s - 22 + (q > 0 ? 4 : 0), 8), half = s > 48 ? (60 - s) * .52f : 4.8f + (8 - step) * .32f;
        if (s < 20.6f || s > 60 || side > half) return null;
        if (q < -half + 1.2f) return "f4ffff";
        if (side < .7f) return "eafaff";
        // Flat facets meet on slanted lines.
        float facet = Wrap(s + side * 1.2f, 13);
        if (facet < 1) return q < 0 ? "f4ffff" : "8cc4ee";
        return q < 0 ? facet < 7 ? "bdeaff" : "93d2f6" : q > half - 1.2f ? "2f558c" : facet < 6 ? "5b9fd8" : "4482be";
    }
    static readonly string[] Rusted = { "c9bba6", "b06238", "8a4028", "5c2e28", "38222a" };
    static readonly (float S, float Q, float R)[] Scabs = { (23, .4f, 3.2f), (34.4f, -2.8f, 2.8f), (42.6f, 2.6f, 2.8f), (51, -2, 2.2f) };
    static string Rust(float s, float q)
    {
        // The edge has worn down in two steps. The point broke off at a slant.
        float half = s < 38 ? 5.2f : s < 50 ? 4.6f : 4, side = Math.Abs(q);
        if (s < 20 || s > 56 - q * .8f || side > half) return null;
        // One notch in the lower edge and one in the upper.
        if (q > 0 && half - side < 2.4f - Math.Abs(s - 31) || q < 0 && half - side < 2 - Math.Abs(s - 46)) return null;
        foreach (var (a, b, r) in Scabs)
        {
            float far = Far((s - a) * .62f, q - b);
            if (far < r - 1.3f) return q < b - .6f ? "ba582c" : "8a3c26";
            if (far < r) return q < b ? "e18a47" : "6e3026";
        }
        if (q < -half + 1.2f) return s % 9 < 6.4f ? "d8cebc" : "a89a88";
        if (side < .9f && s < 47) return q < 0 ? "3f383e" : "a49c90";
        return q < 0 ? "938c82" : q > half - 1.2f ? "45404a" : "6a6468";
    }
    static string Rapier(float s, float q)
    {
        float side = Math.Abs(q), cup = Far(s - 19, q);
        if (cup is < 9.4f and > 6.8f) return q < -6.6f ? Gold[0] : Tone(Gold, .1f + (q / 9.4f + 1) * .4f + (cup < 7.6f ? .16f : 0));
        // Two bars cross the open cup.
        if (cup <= 6.8f && (Math.Abs(s - 19 - q) < 1 || Math.Abs(s - 19 + q) < 1) && cup > 2.4f) return q < 0 ? Gold[1] : Gold[3];
        if (cup < 2.6f) return Knob(s - 19, q, 2.6f, Gold);
        if (s < 20 || s > 60) return null;
        float half = s > 52 ? .5f + (60 - s) * .19f : 2;
        if (side > half) return null;
        return q < -half + 1.3f ? "fffff2" : q < .6f ? "e6dcc0" : "8d8390";
    }

    static string Axe(float s, float q)
    {
        float[] head = { 45, 2, 47, 6, 51.4f, 11, 50, 13, 46, 16.4f, 41, 18.4f, 36, 18.4f, 31, 16.4f, 26.6f, 12, 24, 6, 25, 5, 28, 7.4f, 32, 8.6f, 35.4f, 7, 37, 2 };
        if (Inside(s, q, head))
        {
            float edge = ItemIcons.Near(s, q, 51.4f, 11, 50, 13, 46, 16.4f, 41, 18.4f, 36, 18.4f, 31, 16.4f, 26.6f, 12, 24, 6);
            if (edge < 1.2f) return "f4ffff";
            if (edge < 3) return "c2dae6";
            if (edge < 3.9f) return "394e6e";
            // The cheek is flat and dark, with a lit spine on its upper side.
            if (ItemIcons.Near(s, q, 45, 2, 47, 6, 51.4f, 11) < 1.6f) return "8caabf";
            return Wrap(s * .7f - q, 9) < 1 ? "6d8ba6" : q < 7 ? "526581" : "445671";
        }
        // The eye clasps the wood between two brass bands.
        if (s is > 35 and < 47 && q is > -7.4f and <= 2.6f)
        {
            if (q < -4.4f) return s < 36.6f || s > 45.4f ? null : q < -6.2f ? "e8f4f6" : s > 41 ? "8caabf" : "526581";
            if (Math.Abs(q) <= 2.6f && s is < 37 or > 45) return Across(Gold, q, 2.6f);
            return s > 43.6f ? "9db8ca" : s < 38.4f ? "303a52" : Far(s - 41, q) < 1.5f ? q < 0 ? Gold[0] : Gold[3] : "63799a";
        }
        return Pole(s, q, 51);
    }
    static string Hammer(float s, float q, bool hot)
    {
        string[] metal = hot ? new[] { "eef4f4", "a9bac6", "74879a", "4e5f76", "333a50" } : new[] { "e6f6f8", "a4c0cc", "688197", "4a5c76", "323c56" };
        float side = Math.Abs(q), low = hot ? 32 : 33, high = hot ? 50 : 48.6f, wide = hot ? 14.6f : 15.6f;
        // Chamfered corners.
        float cut = Math.Max(0, side - wide + 2);
        if (s > low + cut && s < high - cut && side < wide)
        {
            if (hot && side < 4.6f && s > 35.4f && s < 46.6f)
            {
                // The core glows through three bars.
                if (side > 3.6f || s < 36.4f || s > 45.6f) return s < 36.4f || q > 0 ? "2a2436" : "3c3648";
                if (Math.Abs(Wrap(s - 36, 3.4f) - 2.9f) < .5f) return "a83c28";
                return s > 43 ? "fff6bc" : s > 39.6f ? "ffb84e" : "ec6c30";
            }
            float band = hot ? 9.6f : 10.4f;
            if (side > band && side < band + 2.8f)
            {
                if (Far(s - 41, side - band - 1.4f) < 1.1f) return Gold[0];
                return s > high - 2 ? Gold[0] : s < low + 3 ? Gold[4] : side > band + 1.8f ? Gold[3] : q < 0 ? Gold[1] : Gold[2];
            }
            if (Math.Abs(side - band + .5f) < .5f) return "232940";
            // Both faces are struck smooth. The upper left one looks at the light.
            if (q < -wide + 1.6f) return metal[0];
            if (s > high - 2.4f) return q > band ? metal[1] : metal[0];
            if (s > high - 5) return metal[1];
            if (s < low + 2.6f) return metal[4];
            if (!hot && side < 7 && s is > 39.4f and < 43.4f)
                return side > 6 || s < 40.4f || s > 42.4f ? "26304a" : q < -3 ? "e4ffff" : q < 3 ? "82ffff" : "3cb8c8";
            if (q > band) return metal[3];
            return s < 38 ? metal[3] : metal[2];
        }
        if (s >= high && s < high + 3 && side < 3) return s < high + 1 ? Gold[3] : Across(Gold, q, 3);
        if (s <= low && s > low - 3 && side < 3.2f) return Across(Gold, q, 3.2f);
        return Pole(s, q, low);
    }
    static string Trident(float s, float q)
    {
        string[] tide = { "e4ffff", "9df2f6", "4fcfe2", "2c93b3", "1c5577" };
        float side = Math.Abs(q), arm = 10.6f;
        // Three points with a barb on each side.
        string Point(float across, float from, float tip)
        {
            float half = s < tip - 9 ? 2 : s < tip - 7 ? 2 + (tip - 7 - s) * .5f + 1.4f : (tip - s) * .46f + .3f;
            if (s < from || s > tip || Math.Abs(across) > half) return null;
            return across < -half + 1.2f ? tide[0] : across < 0 ? tide[1] : across < half - 1 ? tide[2] : tide[3];
        }
        if (Point(q, 33, 60) is { } middle) return middle;
        if (Point(side - arm < 0 == q > 0 ? -Math.Abs(side - arm) : Math.Abs(side - arm), 32, 49.6f) is { } outer) return outer;
        // The yoke curves up into the side points.
        float yoke = 30 + side * side * .022f;
        if (s > yoke && s < yoke + 3.8f && side < arm + 2) return s > yoke + 2.8f ? q < 0 ? tide[1] : tide[2] : s < yoke + 1 ? tide[4] : tide[3];
        if (s is > 26 and < 31 && side < 3) return s is > 28 and < 29 ? Gold[4] : Across(Gold, q, 3);
        return Pole(s, q, 30);
    }
    static string Crescent(float s, float q)
    {
        string[] bone = { "fffaf0", "ffdcb4", "f0a470", "b9603f", "6d3034" };
        float outer = Far(s - 38, q), inner = Far(s - 47.6f, q);
        if (outer < 18 && inner > 14.6f)
        {
            if (outer > 16.8f) return bone[0];
            if (outer > 15) return bone[1];
            if (outer > 14.2f) return q < 0 ? "c98a58" : "8f4a38";
            if (inner < 15.8f) return q < 0 ? bone[3] : bone[4];
            // Short cuts follow the curve.
            float turn = MathF.Atan2(q, 38 - s);
            if (Math.Abs(outer - 12.4f) < 1.6f && Wrap(turn + 3, .42f) < .09f && Math.Abs(turn) < 1.5f) return bone[4];
            return turn < -.35f ? bone[1] : turn < .5f ? bone[2] : bone[3];
        }
        if (s is > 19 and < 26 && Math.Abs(q) < 2.8f + (s - 19) * .35f) return s < 20 ? Gold[4] : s is > 22 and < 23 ? Gold[3] : Across(Gold, q, 5);
        return Pole(s, q, 24, 14);
    }
    static string Needle(float s, float q)
    {
        float side = Math.Abs(q);
        // The gold thread goes through the eye, makes one loop and hangs down.
        float thread = ItemIcons.Near(s, q, 7.4f, -3.4f, 7.4f, 5, 12, 9.6f, 18, 11, 22, 8.6f, 20, 6, 16.4f, 7.4f, 15, 12, 18, 16.4f);
        if (thread < .95f && !(q < 0 && s < 6.6f)) return Wrap(s - q, 4) < 1 ? Gold[3] : q < 5 ? Gold[0] : q < 11 ? Gold[1] : Gold[2];
        float half = s < 14 ? 3.9f - Math.Max(0, 3 - s) * .8f : s < 18 ? 3.9f - (s - 14) * .36f : s > 46 ? (60.6f - s) * .165f : 2.5f;
        if (s < 0 || s > 60 || side > half) return null;
        if (s is > 3.4f and < 11.6f && side < 1.6f) return "171428";
        if (q < -half + 1.2f) return "ffffff";
        if (Wrap(s + q * .4f, 15) < 1.2f && s > 18) return "f4f8fc";
        return q < 0 ? "dbe6ee" : q < half - 1.1f ? "a3b5c8" : "566880";
    }
    static string Whip(float s, float q)
    {
        if (s < 18) return Knob(s - 3, q, 3, Gold) ?? (s is > 5 and < 17 ? Grip(s, q, 2.6f) : s is >= 17 && Math.Abs(q) < 3.4f ? Across(Gold, q, 3.4f) : null);
        // The vine leaves the handle in a soft bend, turns one open loop and runs out thin. Later lengths lie on top.
        var vine = Vine;
        float Away(int i) => Far(s - vine[i].X, q - vine[i].Y);
        int top = vine.Length - 1;
        while (top >= 0 && Away(top) >= Half(top)) top--;
        // Go on to the middle of the stem, so that the light falls on its round side.
        while (top > 0 && Away(top - 1) <= Away(top)) top--;
        if (top >= 0)
        {
            // Lit where the round stem faces the upper left.
            float off = (q - vine[top].Y) * .9f - (s - vine[top].X) * .55f, half = Half(top);
            string tone = off < -half * .4f ? "d3f58f" : off < half * .2f ? "7fc961" : off < half * .62f ? "3f8a4c" : "245540";
            // The upper length throws a shadow on the lower one, down and to the right.
            for (int i = vine.Length - 1; i > top + 90; i--)
                if (Far(s - vine[i].X, q - 1.6f - vine[i].Y) < Half(i) + .5f) return "1a3d38";
            return tone;
        }
        for (int k = 0; k < Thorns.Length; k++)
        {
            int root = Thorns[k], way = root is > 180 and < 400 ? -1 : k % 2 == 0 ? 1 : -1;
            var along = (vine[root + 1] - vine[root - 1]).Normalized();
            var from = new Vector2(s, q) - vine[root];
            float up = (from.X * -along.Y + from.Y * along.X) * way, lean = from.Dot(along) - (up - Half(root)) * .35f;
            if (up > 0 && up < Half(root) + 3.6f && Math.Abs(lean) < 1.9f - (up - Half(root)) * .4f) return up > Half(root) + 1.9f ? "f6ffd0" : from.Y < 0 ? "7fc961" : "3f8a4c";
        }
        return null;
        static float Half(int i) => 2.3f - 1.9f * MathF.Pow(i / (float)Length, 1.7f);
    }
    const int Length = 600;
    static readonly int[] Thorns = { 40, 88, 132, 222, 292, 372, 462, 508 };
    static readonly Vector2[] Vine = Winding();
    static Vector2[] Winding()
    {
        var line = new Vector2[Length];
        for (int i = 0; i < Length; i++)
        {
            float u = i / (float)(Length - 1), turn = MathF.Tau * Math.Clamp((u - .24f) / .46f, 0, 1);
            line[i] = new(18 + 39 * u + 10.5f * MathF.Sin(turn), 9.6f * (1 - MathF.Cos(turn)) - 5 * MathF.Sin(u * MathF.Tau * .5f) - 3.5f * MathF.Sin(MathF.Min(u / .24f, 1) * MathF.PI) + 5 * u * u);
        }
        return line;
    }
    static string Bow(float s, float q)
    {
        string[] night = { "f6ecff", "c4adff", "9a80e0", "6f59b8", "43357c" };
        // The middle of the bow points to the upper right.
        float side = Math.Abs(q), limb = Far(s - 25, q);
        if (s > 25 && side < 4 && limb is > 20.4f and < 26) return Wrap(q + s * .3f, 2.6f) < .9f ? Gold[4] : limb > 24 ? Gold[0] : q < 0 ? Gold[1] : Gold[2];
        if (s > 25 && side < 5.4f && limb is > 20.6f and < 26) return limb > 24.6f ? Gold[0] : Gold[3];
        if (side < 21 && s > 34.4f && limb > 20.8f + side * .05f && limb < 26)
            return limb > 25 ? night[0] : side > 18.4f ? Gold[1] : limb < 22 ? night[4] : limb > 24 ? night[q < 0 ? 1 : 2] : night[q < 0 ? 2 : 3];
        // The tips curl back over the string.
        if (Far(s - 33.6f, side - 20.6f) < 2) return q < 0 ? Gold[0] : Gold[2];
        return side < 20 && Math.Abs(s - 33) < .7f ? side < 3 ? "c4adff" : "f0eaff" : null;
    }
}
