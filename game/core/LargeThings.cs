using System;

// Shields, clothes, food, tools, relics and blessings at 48 by 48. (0,0) is the middle of the picture.
static partial class LargeArt
{
    static string Kite(float x, float y, bool rusty)
    {
        // A flat top with a small rise in the middle, then a long point.
        float top = -19.5f + Math.Abs(x) * .16f, half = y < -2 ? 16.4f : 16.4f * MathF.Sqrt(Math.Max(0, 1 - MathF.Pow((y + 2) / 23.5f, 2.1f))), side = Math.Abs(x);
        float edge = Math.Min(half - side, y - top);
        if (rusty && (Far(x - 16, y + 9) < 3 || Far(x + 11, y - 13) < 2.4f || Far(x - 3, y + 20) < 2)) return null;
        if (edge < 0) return null;
        bool lit = x + y * .3f < 0;
        if (edge < 3)
        {
            // Rivets hold the rim.
            foreach (var (a, b) in new[] { (15f, -14f), (15, -2), (11.4f, 11) }) if (Far(side - a + .4f, y - b) < 1.2f) return rusty ? "d8c8b0" : x < 0 ? "fffbe0" : "ffd97e";
            if (rusty) return edge < 1 ? lit ? "b06238" : "5c2e28" : Wrap(x * 1.3f + y * 2.1f, 9) < 4 ? "823c26" : lit ? "8a7c70" : "504348";
            return edge < 1 ? lit || y < -17 ? "fff0b4" : "a8662f" : edge < 2 ? lit ? "ffd97e" : "c17c35" : lit ? "c98440" : "744029";
        }
        if (edge < 4) return rusty ? "2c1c26" : "15233c";
        if (rusty)
        {
            float boss = Far(x, y + 3);
            if (boss < 5) return boss > 4 ? "241923" : Far(x + 1.6f, y + 4.6f) < 1.4f ? "e4d8c4" : x + y < -4 ? "a89a8a" : x + y < 0 ? "766a68" : "4a4148";
            if (side < 1 || Math.Abs(y + 3) < 1) return "39242c";
            // Scabs of rust spread from the crossing.
            foreach (var (a, b, r) in new[] { (-8f, -11f, 5f), (8, 2, 5.4f), (-7, 6, 3.4f), (6, -13, 3) })
            {
                float far = Far(x - a, y - b) + .5f * MathF.Sin(x * 1.1f - y * 1.3f);
                if (far < r * .45f) return "e18a47";
                if (far < r) return "ba582c";
                if (far < r + 1.2f) return "6e3026";
            }
            return Math.Abs(x + y * .8f + 4) < .6f && y > 2 ? "b7afa1" : x < 0 ? y < -3 ? "8a7864" : "766251" : y < -3 ? "5c4e50" : "4a3e44";
        }
        // A gold star over a small lozenge, as on the shield in the hand.
        float crest = side * 1.2f + Math.Abs(y + 3), ray = Math.Min(side, Math.Abs(y + 3)) * 2.6f + Math.Max(side, Math.Abs(y + 3));
        if (crest < 6.2f) return crest > 5.2f ? "633326" : x + y < -6 ? "ffffe4" : x + y < -2 ? "ffe08a" : x + y < 1 ? "f4b04e" : "b46b30";
        if (ray < 11.6f) return x + y < -3 ? "ffe08a" : "b9742e";
        // The two halves of the field meet on a low ridge.
        if (side < .8f) return x < 0 ? "8fc0d2" : "1c324d";
        if (x < 0) return y < -9 - x * .3f && x < -7 ? "6fa6bd" : edge < 5.4f ? "2b587a" : "3c7394";
        return edge < 5.4f ? "17294a" : y < -10 ? "31628a" : "264c72";
    }
    static string Buckler(float x, float y)
    {
        float r = Far(x, y), lit = x + y;
        if (r > 18.5f) return null;
        if (r > 15.4f)
        {
            for (int i = 0; i < 8; i++) { float a = i * MathF.PI / 4 + .39f; if (Far(x - 16.9f * MathF.Cos(a), y - 16.9f * MathF.Sin(a)) < 1.2f) return MathF.Cos(a) + MathF.Sin(a) < .3f ? "fffbe0" : "ffd97e"; }
            return r > 17.4f ? lit < 0 ? "fff0b4" : "8a5232" : lit < -8 ? "ffd97e" : lit < 8 ? "e0a24a" : "a8662f";
        }
        if (r > 14.4f) return "45201f";
        if (r < 6.4f) return r > 5.4f ? lit < 0 ? "a8662f" : "4a2428" : Far(x + 2, y + 2) < 1.5f ? "ffffff" : lit < -3 ? "fff0b4" : lit < 1 ? "ffd97e" : lit < 5 ? "d8974a" : "9a5c2c";
        if (r < 7.4f) return "45201f";
        // Boards run up and down, and iron straps cross them.
        if (Math.Abs(Math.Abs(x) - Math.Abs(y)) < 1.6f) return Math.Abs(Math.Abs(x) - Math.Abs(y)) > .9f ? "5a2c28" : lit < 0 ? "f0a668" : "b06a3c";
        float board = Wrap(x + 25, 5);
        if (board < 1) return "5a2c28";
        return ((board < 2 ? 1 : 0) + (lit < -6 ? 2 : lit < 7 ? 1 : 0)) switch { 3 => "e8935a", 2 => "d07a46", 1 => "a85834", _ => "803f2c" };
    }
    static string Mirror(float x, float y)
    {
        float r = Far(x, y), lit = x + y;
        for (int i = 0; i < 8; i++)
        {
            // Eight short rays with round ends.
            float a = i * MathF.PI / 4, along = x * MathF.Cos(a) + y * MathF.Sin(a), off = Math.Abs(y * MathF.Cos(a) - x * MathF.Sin(a));
            if (along > 17 && Far(along - 20.4f, off) < 2.1f || along is > 17 and < 21 && off < 1.6f) return MathF.Cos(a) + MathF.Sin(a) < -.2f ? off < 1 ? "fffbe0" : "ffd97e" : off < 1 ? "e0a24a" : "9a5c2c";
        }
        if (r > 18.4f) return null;
        if (r > 14)
        {
            if (r > 17.4f) return lit < 2 ? "fff0b4" : "a8662f";
            if (r is > 15.2f and < 16.4f) return Wrap(MathF.Atan2(y, x) + 4, .262f) < .1f ? "7a4430" : lit < 0 ? "e0a24a" : "a8662f";
            return r < 15 ? lit < 0 ? "8a5232" : "ffd97e" : lit < -8 ? "ffe9a4" : lit < 6 ? "f0b652" : "c17c35";
        }
        if (r > 13) return lit < 0 ? "2a5a7a" : "8ed4de";
        // One broad and one narrow band of light lie across the glass.
        float k = lit + .02f * (x - y) * (x - y) - 2;
        if (k is > -7 and < 0) return "f4ffff";
        if (k is > 2.4f and < 4.6f) return "d2f6f6";
        return k < -13 ? "3f7f9d" : k < -7 ? "7fc4d4" : k < 9 ? "7cc6d6" : k < 14 ? "5ba5bd" : "37708f";
    }
    static string Great(float x, float y)
    {
        float half = y < 5 ? 17 : 17 - (y - 5) * (y - 5) * .052f, side = Math.Abs(x), edge = Math.Min(half - side, y + 21.4f);
        if (edge < 0 || y > 21.4f) return null;
        if (edge < 3.4f || y > 19)
        {
            foreach (var (a, b) in new[] { (15.4f, -19.6f), (15.4f, -5), (15, 6) }) if (Far(side - a, y - b) < 1.3f) return x < 0 ? "fffbe0" : "ffe08a";
            return edge < 1 ? x < 0 || y < -19 ? "fff0b4" : "8a5232" : edge < 2.4f ? x < 0 || y < -19 ? "ffd97e" : "c17c35" : x < 0 || y < -17 ? "c98440" : "6b3a28";
        }
        if (edge < 4.2f) return "2b3850";
        float boss = Far(x, y + 6);
        if (boss < 5.4f) return boss > 4.6f ? "8a5232" : Far(x + 1.5f, y + 7.6f) < 1.4f ? "ffffff" : x + y < -8 ? "fff0b4" : x + y < -3.5f ? "ffd97e" : "d08c42";
        if (boss < 6.2f) return "2b3850";
        // The gold cross stands proud of the steel.
        if (side < 2 || Math.Abs(y + 6) < 2) return side < 2 ? x < -1 ? "fff0c0" : x < 1 ? "f0b652" : "a8662f" : y < -7 ? "fff0c0" : y < -5 ? "f0b652" : "a8662f";
        if (side < 3 || Math.Abs(y + 6) < 3) return "33435c";
        bool left = x < 0, high = y < -6;
        // Each quarter is a bowed plate with a rivet in its corner.
        if (Far(side - 11.4f, y - (high ? -14.6f : -.6f)) < 1.3f) return x < 0 ? "f4ffff" : "9db7c6";
        float bow = side - 8 + (y - (high ? -13 : 5)) * .25f;
        int tone = (left ? high ? 0 : 1 : high ? 2 : 3) + ((left ? bow > 3 : bow < -2) ? -1 : (left ? bow < -2 : bow > 3) ? 1 : 0) + (y > 10 ? 1 : 0);
        return Quarters[Math.Clamp(tone, 0, 5)];
    }
    static readonly string[] Quarters = { "c9dde8", "9db7c6", "7d99b0", "5f7a96", "4a607c", "384a63" };

    static readonly string[][] Wools = { new[] { "f27a78", "d9404e", "a82a42", "791f3c", "4c1832" }, new[] { "7fb0ee", "4a7cc8", "2f5a9e", "21386f", "16203f" } };
    static string Cloak(float x, float y, bool stars)
    {
        var wool = Wools[stars ? 1 : 0];
        // Hung by the neck: the shoulders slope out, the hem ends in long points that drift to the right.
        float v = y + 21, middle = v * .05f - 1, half = v < 9 ? 6.6f + v * .62f : 12.2f + (v - 9) * .24f, u = x - middle;
        float hem = 35 + 4.4f * MathF.Abs(MathF.Sin((u + 3) * .24f)) + u * .1f;
        if (v < 1 || v > hem || Math.Abs(u) > half) return null;
        if (Far(u + .5f, v - 11) < 2.6f) return Knob(-(v - 11), u + .5f, 2.7f, Gold);
        if (Math.Abs(v - 11 + Math.Abs(u) * .1f) < 1.1f && Math.Abs(u) < 7) return u < 0 ? Gold[1] : Gold[3];
        // The hood lies in two rolls round the neck.
        if (v < 9.4f)
        {
            float roll = Far(u / 1.5f, v - 4.6f);
            if (roll < 2.7f) return v < 4.4f ? wool[4] : "120d1c";
            if (roll < 3.6f) return v < 4.6f ? wool[0] : wool[3];
            return v < 2.2f || u < -5 ? wool[0] : u < 2 ? v < 7 ? wool[1] : wool[2] : u < 6 ? wool[2] : wool[3];
        }
        if (v < 10.6f && Math.Abs(u) > 2) return wool[4];
        // An open front shows the lining.
        float gap = u - 1.4f - (v - 12) * .1f, open = (v - 12) * .17f;
        if (v > 13 && gap > 0 && gap < open) return gap < 1 ? wool[4] : gap > open - 1 ? wool[3] : "1a1428";
        if (v > hem - 1.4f) return u < 0 ? wool[2] : wool[4];
        // Long folds fan out from the clasp.
        float fan = u / half, wave = MathF.Sin(fan * 10.5f + (u > 0 ? 1.4f : 0) + v * .035f);
        int tone = (fan < -.62f ? 0 : fan < .2f ? 1 : 2) + (wave > .5f ? 0 : wave > -.55f ? 1 : 2) + (v > 30 && wave < 0 ? 1 : 0);
        if (stars) foreach (var (a, b) in Seven)
            {
                float p = Math.Abs(x - a), q = Math.Abs(y - b);
                if (p < .6f && q < .6f) return "fff6cc";
                if (p + q < 2.1f && (p < .6f || q < .6f)) return "ffd97e";
            }
        return wool[Math.Clamp(tone, 0, 4)];
    }
    static readonly (float X, float Y)[] Seven = { (-10.5f, -5.5f), (-5.5f, 1.5f), (-13.5f, 5.5f), (-7.5f, 10.5f), (9.5f, -2.5f), (13.5f, 6.5f), (-12.5f, 14.5f) };
    static string Tunic(float x, float y)
    {
        string[] weave = { "a4e6cc", "65bdb0", "3f8d8a", "2f6672", "1f4456" };
        float side = Math.Abs(x), v = y + 19;
        if (v < 0 || v > 38) return null;
        // Neck, with a short laced slit.
        if (v < 8.6f - side * .9f + 1 && side < 6.4f)
        {
            float rim = 8.6f - side * .9f + 1 - v;
            if (rim < 1.4f) return x < 0 ? Gold[0] : Gold[2];
            if (rim < 2.6f) return x < 0 ? Gold[2] : Gold[3];
            return v > 2 ? "1b2636" : null;
        }
        if (side < 1.2f && v is > 9 and < 17) return Wrap(v, 3) < 1.4f ? Gold[1] : "1b2636";
        // Sleeves hang a little away from the body.
        float across = side - 9.6f, slope = v - 2.6f - Math.Max(0, side - 6) * .34f;
        bool sleeve = side > 9.6f + (v - 6) * .05f && side < 19.6f && slope > 0 && v < 20.4f - (19.6f - side) * .28f && (v < 9 || side > 10.4f);
        if (sleeve)
        {
            float cuff = 20.4f - (19.6f - side) * .28f - v;
            if (cuff < 3) return cuff is > 1 and < 2 ? x < 0 ? Gold[2] : Gold[3] : x < 0 ? Gold[0] : Gold[2];
            int fold = (x < 0 ? 0 : 2) + (across < 2.4f ? 2 : across < 6 ? 1 : 0) - (x > 0 && across > 7 ? -1 : 0);
            return weave[Math.Clamp(fold, 0, 4)];
        }
        float half = v < 22 ? 9.8f - (v - 8) * .05f : 9.2f + (v - 22) * .24f;
        if (side > half || slope < 0) return null;
        // A belt with a buckle, then a skirt in loose pleats.
        if (v is > 21 and < 25.4f)
        {
            if (Math.Max(side, Math.Abs(v - 23.2f) * 1.2f) < 3) return Math.Max(side, Math.Abs(v - 23.2f) * 1.2f) < 1.6f ? "3a2428" : x < 0 ? Gold[0] : Gold[2];
            return v < 22 ? x < 0 ? Leather[0] : Leather[1] : v > 24.4f ? Leather[3] : x < 0 ? Leather[1] : Leather[2];
        }
        if (v > 34.6f) return v > 36.6f ? x < 0 ? Gold[2] : Gold[4] : Wrap(x + 30, 4) < 1 ? Gold[3] : x < 0 ? Gold[0] : Gold[2];
        if (v is > 25.4f and < 26.6f) return weave[4];
        float pleat = v > 25 ? MathF.Sin(x * .95f - Math.Sign(x) * (v - 25) * .08f) : MathF.Sin(x * .5f + (v - 10) * .22f) * .8f;
        int tone = (x < -4 ? 0 : x < 3 ? 1 : 2) + (pleat > .3f ? 0 : pleat > -.6f ? 1 : 2);
        return weave[Math.Clamp(tone, 0, 4)];
    }
    static string Armor(float x, float y)
    {
        string[] plate = { "f4fbff", "c9dbe4", "9ab3c4", "6f87a0", "4a5d78", "2f3b54" };
        float side = Math.Abs(x), v = y + 18;
        if (v < 0 || v > 37) return null;
        // Shoulder plates in three lames.
        float px = side - 13.4f, py = v - 8;
        if (side > 7.6f && px * px / 46 + py * py / 58 < 1 && v < 15)
        {
            float lame = Wrap(v - Math.Abs(px) * .12f, 4.6f);
            if (px * px / 46 + py * py / 58 > .8f && v > 10) return x < 0 ? Gold[1] : Gold[3];
            if (lame < 1 && v > 4) return plate[5];
            return plate[Math.Clamp((x < 0 ? 0 : 2) + (px * Math.Sign(x) > 2 ? 2 : px * Math.Sign(x) > -2.4f ? 1 : 0) + (lame > 3.4f ? 1 : 0), 0, 4)];
        }
        // The gorget stands open for the neck.
        if (v < 7 && side < 7.4f)
        {
            float lip = Far(x / 1.7f, v - 2.4f);
            if (lip < 1.9f) return "141826";
            if (lip < 3) return v < 2.6f ? Gold[1] : x < 0 ? Gold[0] : Gold[2];
            return v < 1 ? null : v > 5.8f ? "2f3b54" : x < -2 ? plate[1] : x < 3 ? plate[2] : plate[3];
        }
        float half = v < 22 ? 12.4f - Math.Max(0, v - 9) * .21f : 9.8f + (v - 22) * .36f;
        if (side > half || v < 5) return null;
        if (v is > 20.4f and < 24.4f)
        {
            if (Math.Max(side, Math.Abs(v - 22.4f)) < 2.6f) return Math.Max(side, Math.Abs(v - 22.4f)) < 1.3f ? "3a2428" : x < 0 ? Gold[0] : Gold[2];
            return v < 21.4f ? x < 0 ? Leather[0] : Leather[1] : v > 23.4f ? Leather[3] : x < 0 ? Leather[1] : Leather[2];
        }
        if (v > 24)
        {
            // The skirt: four plates on each lap, trimmed with gold.
            float hem = 35.6f - Math.Abs(Wrap(side, 5.2f) - 2.6f) * .5f;
            if (v > hem) return null;
            if (v > hem - 1.6f) return x < 0 ? Gold[1] : Gold[3];
            if (Wrap(side, 5.2f) < 1) return plate[5];
            if (Math.Abs(v - 29.6f) < .6f) return plate[4];
            return plate[Math.Clamp((x < -5 ? 1 : x < 0 ? 2 : x < 6 ? 3 : 4) - (v is > 24.8f and < 26 or > 30 and < 31.4f ? 1 : 0), 0, 4)];
        }
        // Breastplate: a ridge down the middle and two bowed halves.
        if (side < 1.1f) return x < 0 ? Gold[0] : Gold[2];
        if (side < 2) return x < 0 ? plate[2] : plate[5];
        if (Math.Abs(v - 15.4f - side * -.34f) < .7f && side > 3) return plate[x < 0 ? 3 : 5];
        float bulge = Far((side - 6) * 1.1f, v - 10.6f);
        if (x < 0) return bulge < 2 ? plate[0] : bulge < 4.4f ? plate[1] : side > half - 1.4f ? plate[3] : plate[2];
        return bulge < 3 ? plate[2] : side > half - 1.4f ? plate[5] : bulge < 5.6f ? plate[3] : plate[4];
    }

    static string Potion(float x, float y)
    {
        float r = Far(x, (y - 6.6f) * 1.04f), side = Math.Abs(x);
        if (y is > -20.5f and < -14 && side < 3.6f + (y < -17 ? .8f : 0)) return y > -15.4f ? "4c2830" : Wrap(y + x * .4f + 30, 2.6f) < .8f ? "8a5234" : x < -1 ? "e6b070" : x < 2 ? "c08048" : "8a5234";
        if (y is >= -14 and < -11 && side < 5.4f) return x < -3 ? "ffffff" : y < -13 ? "d6f4fa" : x < 2 ? "8fc0d4" : "4f7f9e";
        if (y is >= -11 and < -4 && side < 3.7f + Math.Max(0, y + 7) * .8f)
        {
            // A cord with a tag of plain leather is tied round the neck.
            if (y is > -9.4f and < -7.6f) return x < 0 ? "ffd97e" : "a8662f";
            return x < -2 ? "e8fbff" : x < 1 ? "86b8ce" : x < 2.6f ? "5e92b0" : "365e83";
        }
        if (r > 14.4f) return null;
        if (r > 13) return x + y < -2 ? "e8fbff" : x + y < 12 ? "7fb0c8" : "365e83";
        float level = -.6f + .7f * MathF.Sin(x * .5f);
        if (y < level) return Far(x + 6, y + 1) < 2 ? "ffffff" : y > level - 1.2f ? "f4a8a4" : x < 0 ? "5f8ea8" : "44708f";
        if (y < level + 1.4f) return "ffb0a4";
        // Light falls through the drink and gathers low on the right.
        if (Math.Abs(Far(x, y - 6.6f) - 10.4f) < 1 && x < -3 && y is > 2 and < 11) return "ffe0d8";
        foreach (var (a, b, q) in new[] { (-2f, 9f, 1.5f), (3.4f, 4.6f, 1.1f), (.6f, 14, 1.1f) }) if (Far(x - a, y - b) < q) return x < a && y < b ? "ffd0c0" : "ff8a80";
        float deep = Far(x + 3, y - 4);
        return Far(x - 5, y - 12) < 4.4f ? "e84858" : deep < 6 ? "e23c4c" : deep < 11 ? "c72e44" : deep < 14 ? "a02040" : "79213a";
    }
    static string Bread(float x, float y)
    {
        // The loaf leans up to the right.
        float a = x * .97f - y * .22f, b = y * .97f + x * .22f - 1.6f, high = 11.4f * MathF.Sqrt(Math.Max(0, 1 - a * a / 436f)), low = 8 * MathF.Sqrt(Math.Max(0, 1 - a * a / 436f));
        if (b < -high || b > low) return null;
        if (b > low - 3) return b > low - 1.2f ? "673323" : a < 2 ? "a8602f" : "8a4a2a";
        // Three slanted cuts have opened in the oven.
        for (int i = -1; i <= 1; i++)
        {
            float mid = i * 8.6f + 1, along = (b + 3.4f) * .8f + (a - mid) * .5f, off = (a - mid) * .82f - (b + 3.4f) * .52f;
            if (Math.Abs(along) > 6.2f) continue;
            float open = 2.3f * MathF.Sqrt(1 - along * along / 38.4f);
            if (off < open && off > -open) return off > open - 1 ? "fff6d4" : off < -open + 1.1f ? "a45a2a" : Wrap(along + off, 2.6f) < .8f ? "f0c884" : "ffe6aa";
        }
        float top = b + a * .18f;
        if (Wrap(x * 5.3f + y * 9.1f, 23) < .7f && top < 0) return "fff0c8";
        return top < -8 ? "ffd88c" : top < -4.4f ? "f0b45c" : top < 0 ? "dd9440" : top < 3 ? "c87a34" : "b0662c";
    }
    static string Apple(float x, float y)
    {
        // Two leaves and a stem that bends to the left.
        if (y < -8)
        {
            float stem = x - 1 + (y + 8) * .22f;
            if (y > -18 && Math.Abs(stem) < 1.3f && y < -8) return stem < 0 ? "a86a40" : "5a3024";
            float lu = (x - 8.4f) * .86f - (y + 14) * .5f, lv = (y + 14) * .86f + (x - 8.4f) * .5f;
            if (Math.Abs(lu) < 7.4f && Math.Abs(lv) < 3.4f * (1 - lu * lu / 54.8f)) return Math.Abs(lv) < .55f ? "3f6a34" : lv < 0 ? lu > 1 ? "c2dc72" : "9cc258" : "5f8a3c";
        }
        float side = Math.Abs(x), dip = 3.6f * MathF.Exp(-x * x / 18), r = MathF.Pow(MathF.Pow(side / 17f, 2.3f) + MathF.Pow(Math.Abs(y - 5) / 14.4f, 2.3f), .435f);
        if (r > 1 || y < -9.4f + dip || y > 18.8f - 1.6f * MathF.Exp(-x * x / 9)) return null;
        if (y < -7.6f + dip && side < 5) return "6a1c34";
        float glow = Far(x + 7, (y - 0) * 1.1f), lit = x * .9f + y - 3;
        if (Far((x + 8.6f) * .8f, y + 1.6f) < 2.2f) return "fff0e4";
        if (Far((x + 8.4f) * .7f, y + .8f) < 4) return "ffa890";
        if (Wrap(x * 3.7f + y * 7.9f, 29) < .8f && lit < 8) return "ff9a86";
        // A patch near the stem stayed yellow.
        if (Far(x - 3, (y + 6) * 1.6f) < 5.6f && y < 0) return lit < -4 ? "f8c070" : "e89a58";
        if (r > .93f && lit > 6) return "a83a50";
        return glow < 8 ? "f05a5c" : glow < 14 ? "d8384c" : glow < 20 ? "b8283f" : glow < 25 ? "8e2038" : "6a1c34";
    }

    static string Relic(string[] stone, float x, float y)
    {
        float side = Math.Abs(x);
        // A gold band holds the shoulder of the stone.
        if (y is > -7.4f and < -2.6f && side < 14.6f)
        {
            if (Far(side - 13.4f, y + 5) < 2) return x < 0 ? Gold[y < -5 ? 0 : 1] : Gold[y < -5 ? 2 : 3];
            if (Far(x, y + 5) < 1.7f) return y < -5 ? Gold[0] : Gold[1];
            return y < -6.2f ? x < 4 ? Gold[0] : Gold[1] : y > -3.8f ? x < 0 ? Gold[3] : Gold[4] : Wrap(x + 30, 4) < 1 ? Gold[3] : x < -4 ? Gold[1] : x < 7 ? Gold[2] : Gold[3];
        }
        float half = y < -5 ? (y + 22) * .78f : (22.4f - y) * .47f;
        if (Math.Abs(y) > 22 || side > half) return null;
        float t = x / half;
        if (y < -7)
        {
            // The crown: a table in the middle with a slanted face on each side.
            float table = (y + 17) * .5f;
            if (y > -17 && side < table) return y < -15.6f || x < -table + 1.2f ? "ffffff" : x + y < -13 ? stone[0] : Blend(stone[0], stone[1], .55f);
            if (y > -17 && side < table + 1) return x < 0 ? stone[0] : stone[2];
            return x < 0 ? y < -13 ? "ffffff" : stone[0] : t > .8f ? stone[2] : stone[1];
        }
        // Long faces run together at the foot, each with its own flat tone.
        float seam = .34f + (y > 8 ? (y - 8) * .012f : 0);
        if (y < 11 && Math.Abs(side / half - seam) < .5f / half) return x < 0 ? "ffffff" : stone[0];
        if (Math.Abs(t) < seam)
        {
            float glint = y + x * 1.4f;
            if (y < 11 && glint is > 0 and < 2.4f or > 4 and < 5) return "ffffff";
            return y < 6 + x ? stone[0] : y < 14 ? Blend(stone[0], stone[1], .6f) : stone[1];
        }
        if (x < 0) return y < 4 - x * .6f ? stone[1] : y < 13 ? Blend(stone[1], stone[2], .5f) : stone[2];
        if (t > .9f && y < 12) return Blend(stone[1], stone[2], .4f);
        return y < 1 + x * .5f ? stone[2] : y < 12 ? Blend(stone[2], stone[3], .5f) : stone[3];
    }
    static string Blend(string a, string b, float part) => Canvas.Ink(a).Lerp(Canvas.Ink(b), part).ToHtml(false);

    static string Blessing(string[] stone, float x, float y)
    {
        // A swelling heart. Its gold border carries small beads.
        static float Heart(float u, float v)
        {
            float side = Math.Abs(u), lobe = Far(side - 8.4f, v + 6.4f) - 8.6f;
            float flank = (side * .77f + (v + 6.4f) * .64f) - 15.1f;
            return v > -6.4f + (side - 8.4f) * .9f ? flank : Math.Min(lobe, Math.Max(flank, lobe));
        }
        y -= 1.4f;
        float far = Heart(x, y), lit = x + y, gem = Math.Max(Math.Max(Math.Abs(x), Math.Abs(y + .6f)), (Math.Abs(x) + Math.Abs(y + .6f)) * .72f);
        if (y > 17.6f || far > 2.4f) return null;
        if (gem < 8.2f)
        {
            if (gem > 7.2f) return lit < 0 ? Gold[0] : Gold[3];
            if (gem > 6.2f) return lit < 0 ? Gold[3] : Gold[1];
            // The cut stone: a lit table and eight slanted faces.
            if (gem < 3.4f) return x + y < -2.4f ? "ffffff" : lit < 1.4f ? stone[0] : Blend(stone[0], stone[1], .6f);
            float v = y + .6f;
            bool corner = Math.Abs(Math.Abs(x) - Math.Abs(v)) < 2;
            return lit < -4 ? corner ? "ffffff" : stone[0] : lit < 1 ? corner ? stone[1] : stone[0] : lit < 5 ? corner ? stone[2] : stone[1] : corner ? stone[2] : stone[3];
        }
        if (far > 0)
        {
            float bead = Wrap(MathF.Atan2(y, x) + 7, .3f);
            return far > 1.4f ? lit < -4 ? Gold[0] : lit < 10 ? Gold[2] : Gold[4] : bead < .1f ? Gold[4] : lit < -4 ? Gold[1] : lit < 10 ? Gold[2] : Gold[3];
        }
        if (far > -1) return "6a1c34";
        if (gem < 9.2f) return "8a1e3a";
        if (Far((x + 11) * .8f, (y + 9.4f) * 1.2f) < 2.4f) return "fff0e4";
        if (Far((x + 10.4f) * .7f, y + 8.4f) < 4.4f) return "ff9a88";
        return lit < -9 ? "f86a66" : lit < 3 ? "e23c4c" : lit < 11 ? "c02c46" : "982040";
    }

    static string Lantern(float x, float y)
    {
        float side = Math.Abs(x), v = y + 22;
        // The ring, the vented cap, four posts round the flame and a wide foot.
        float ring = Far(x, v - 5);
        if (ring is < 5 and > 2.8f && v < 8) return x + v < 4 ? Gold[0] : x < 1 ? Gold[1] : x < 3.4f ? Gold[2] : Gold[3];
        if (v is >= 8 and < 10.4f && side < 3.4f) return Across(Gold, x, 3.4f);
        if (v is >= 10.4f and < 17)
        {
            float half = 4 + (v - 10.4f) * 1.25f;
            if (side > half) return null;
            if (v is > 12.4f and < 14.4f && (int)(side + .5f) % 3 == 1) return "3a2028";
            return v > 15.8f ? x < 3 ? Gold[1] : Gold[2] : x < -half * .5f ? Gold[0] : x < half * .1f ? Gold[1] : x < half * .6f ? Gold[2] : Gold[3];
        }
        if (v is >= 17 and < 19) return side > 13.4f ? null : v < 18 ? x < 4 ? Gold[1] : Gold[2] : Gold[4];
        if (v is >= 37 and < 39) return side > 13.4f ? null : v < 38 ? x < 4 ? Gold[0] : Gold[2] : Gold[3];
        if (v >= 39) return v > 44 || side > 13.4f + (v > 41 ? 1.8f : 0) ? null : v < 40 ? "4c2830" : v < 42 ? x < -5 ? Gold[1] : x < 5 ? Gold[2] : Gold[3] : v > 43 ? Gold[4] : x < 0 ? Gold[2] : Gold[3];
        if (v < 19 || side > 12) return null;
        if (side > 9.4f) return x < 0 ? side > 11 ? Gold[1] : Gold[2] : side > 11 ? Gold[4] : Gold[3];
        // The flame stands on a wick inside the glass.
        float f = v - 34, wide = f > -3 ? 4 - Math.Max(0, f + .6f) * 1.5f : (f + 14) * .36f, u = x + MathF.Sin(f * .4f) * .7f;
        if (Math.Abs(u) < wide && f > -13.4f) return Math.Abs(u) < wide * .4f && f > -7 ? "ffffff" : Math.Abs(u) < wide * .74f && f > -10 ? "fff0ab" : f > -9 ? "ffb040" : "e8703a";
        if (v > 34.6f) return side < 1 ? "4c2830" : v > 35.8f ? "744029" : "a8662f";
        if (Math.Abs(x + v * .7f - 10.6f) < 1.1f) return "fff0c8";
        float glow = Far(x, (v - 29) * .8f);
        return glow < 6.4f ? "e09a48" : glow < 8.4f ? "a8602f" : glow < 10.6f ? "743c2c" : "4a2832";
    }
    // The bag icon draws both tools as smooth strokes, so a finer grid gives them real edges.
    static string Hook(float x, float y)
    {
        float u = x * .5f + 11.5f, v = y * .5f + 11.5f;
        string ink = ItemIcons.Grapnel(u, v);
        if (ink == null) return null;
        // The socket where the claws meet is bound with a brass collar.
        float collar = Far(u - 16.4f, v - 6.6f);
        if (collar < 2) return collar > 1.5f ? "5a3a34" : x + y < 0 - 1 ? "ffe9a4" : u + v < 23.4f ? "ffda84" : "b9742e";
        return ink;
    }
    static string Greaves(float x, float y)
    {
        float u = x * .5f + 11.5f, v = y * .5f + 11.5f;
        // The near leg stands lower and covers the far one.
        if (ItemIcons.Greave(u - 7.5f, v - 2) is { } near) return near;
        return ItemIcons.Greave(u - 14.5f, v - 1) is { } far ? Blend(far, "26344e", .22f) : null;
    }
}
