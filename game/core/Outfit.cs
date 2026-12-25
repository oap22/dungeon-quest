using Godot;
using System;
using System.Collections.Generic;

/// <summary>Dress the original strips at their native scale. Rebuild only on gear changes.</summary>
sealed class Outfit
{
    /// <summary>One picture holds the 48 x 54 body with room for the longest weapon on every side.</summary>
    public const int Width = 196, Height = 138, Margin = 74, Top = 54;
    /// <summary>The row under the boots.</summary>
    public const int Foot = Top + 47;
    readonly Dictionary<(int, bool, int), Image> strips = new();
    (string Weapon, string Shield, string Clothing) worn;

    /// <summary>Draw the traveller as they stand now. The picture is reused by the next call.</summary>
    public Image Pose(StreetRun run, Inventory gear, Image[] idle, Image[] jog, float clock)
    {
        Wear(gear);
        string weapon = worn.Weapon;
        var act = Acting(run, weapon);
        bool striking = !act.Idle;
        int d = act.Do switch { Act.Kind.Swing => run.SwingFacing, Act.Kind.Carry => run.Facing, _ => run.SpecialFacing };
        int pose = run.Moving ? (int)Math.Round(run.Travel / 1.5f) % 24 : (int)(clock * 12) % 48;
        int brace = striking || worn.Shield == "" ? 0 : Mathf.RoundToInt(run.BraceAmount * 3);
        if (striking) return Strike(idle, jog, d, run.Moving, pose, act);
        if (run.Moving && (brace > 0 || run.Mark != null) && run.TravelDirection != d) return GuardStep(jog, d, run.TravelDirection, pose, brace);
        action.Fill(Colors.Transparent);
        Stand(run.Moving ? jog[d] : idle[d], action, Vector2I.Zero, d, run.Moving, pose, brace);
        Canvas.Forget(action);
        return action;
    }

    // An ordinary swing wins over the end of a signature move.
    static Act Acting(StreetRun run, string weapon)
    {
        if (weapon == "") return Act.Carry;
        if (run.SwingTime > 0) return new(Act.Kind.Swing, run.SwingProgress, run.Thrusts(weapon));
        if (run.SpecialKind != weapon) return Act.Carry;
        if (run.SpecialCharging) return new(Act.Kind.Charge, run.SpecialProgress);
        return run.SpecialTime > 0 ? new(Act.Kind.Release, run.SpecialProgress) : Act.Carry;
    }

    void Wear(Inventory gear)
    {
        var selected = (gear.Item(Inventory.WeaponSlot), gear.Item(Inventory.ShieldSlot), gear.Item(Inventory.ClothingSlot));
        if (selected == worn) return;
        foreach (var strip in strips.Values) strip.Dispose();
        strips.Clear();
        foreach (var strip in strikes.Values) strip.Dispose();
        strikes.Clear();
        worn = selected;
    }

    void Stand(Image source, Image target, Vector2I at, int facing, bool running, int pose, int brace)
    {
        using var body = Image.CreateEmpty(48, 54, false, Image.Format.Rgba8);
        body.BlitRect(source, new Rect2I(pose * 48, 0, 48, 54), Vector2I.Zero);
        Dress(body, facing);
        if (brace > 0) Hunker(body, facing, brace);
        DrawPose(target, at, body, facing, running, pose, Act.Carry, brace);
    }

    /// <summary>Every pose of a walk or a rest side by side, for reviews and checks.</summary>
    public Image Strip(Image original, Inventory gear, int facing, bool running, int brace = 0)
    {
        Wear(gear);
        if (strips.TryGetValue((facing, running, brace), out var cached)) return cached;
        var result = Image.CreateEmpty(original.GetWidth() / 48 * Width, Height, false, Image.Format.Rgba8);
        for (int t = 0; t < original.GetWidth() / 48; t++) Stand(original, result, new(t * Width, 0), facing, running, t, brace);
        return strips[(facing, running, brace)] = result;
    }

    // Use the traveling legs below the belt, keeping shoulders, gaze and gear on guard.
    // For a retreat, step backward through the nearer forward-facing foot contacts.
    public Image GuardStep(Image[] jog, int facing, int travel, int pose, int depth)
    {
        bool backwards = (travel - facing + 8) % 8 is 3 or 4 or 5;
        int legs = backwards ? (travel + 4) % 8 : travel;
        int stride = backwards ? (24 - pose) % 24 : pose;
        using var body = Image.CreateEmpty(48, 54, false, Image.Format.Rgba8);
        body.BlitRect(jog[facing], new Rect2I(pose * 48, 0, 48, 33), Vector2I.Zero);
        body.BlitRect(jog[legs], new Rect2I(stride * 48, 33, 48, 21), new(0, 33));
        Dress(body, facing);
        if (depth > 0) Hunker(body, facing, depth);
        action.Fill(Colors.Transparent);
        DrawPose(action, Vector2I.Zero, body, facing, true, pose, Act.Carry, depth);
        Canvas.Forget(action);
        return action;
    }

    /// <summary>Face the viewer with both palms up under a find. Weapon and shield are put away.</summary>
    /// <param name="lift">0 with the hands at the chest, 1 with the arms straight.</param>
    public Image Raise(Image[] idle, int pose, float lift)
    {
        const int south = 2;
        using var body = Image.CreateEmpty(48, 54, false, Image.Format.Rgba8);
        body.BlitRect(idle[south], new Rect2I(pose * 48, 0, 48, 54), Vector2I.Zero);
        Dress(body, south);
        var hanging = Rest[south];
        for (int y = 19; y <= 32; y++) for (int x = 8; x < 41; x++)
            {
                // Both hands leave the hips, so clear them there.
                var pixel = body.GetPixel(x, y);
                var point = new Vector2(x, y);
                if (x is >= 19 and <= 28 || pixel.A == 0 || Wool(pixel)) continue;
                if (point.DistanceSquaredTo(hanging.Weapon) < 20 || point.DistanceSquaredTo(hanging.Shield) < 20)
                    body.SetPixel(x, y, Colors.Transparent);
            }
        action.Fill(Colors.Transparent);
        action.BlendRect(body, new Rect2I(0, 0, 48, 54), new(Margin, Top));
        void Dot(int x, int y, string hex)
        {
            action.SetPixel(Margin + x, Top + y, Color.FromHtml(hex));
        }
        foreach (int side in new[] { -1, 1 })
        {
            var shoulder = new Vector2(24 + side * 6, 19);
            var elbow = new Vector2(24 + side * 11, Mathf.Lerp(22, 13, lift));
            var wrist = new Vector2(24 + side * Mathf.Lerp(7, 9, lift), Mathf.Lerp(18, 5, lift));
            foreach (bool outline in new[] { true, false })
            {
                Limb(shoulder, elbow, false, outline);
                Limb(elbow, wrist, true, outline);
            }
            HeldArt.Fist(wrist + Vector2.Up, Dot);
        }
        Canvas.Forget(action);
        return action;
        void Limb(Vector2 from, Vector2 to, bool cuff, bool outline)
        {
            int steps = Math.Max(1, Mathf.CeilToInt(from.DistanceTo(to))), radius = outline ? 2 : 1;
            for (int i = 0; i <= steps; i++)
            {
                var at = from.Lerp(to, (float)i / steps);
                for (int y = -radius; y <= radius; y++) for (int x = -radius; x <= radius; x++)
                    {
                        if (x * x + y * y > 5) continue;
                        Dot(Mathf.RoundToInt(at.X) + x, Mathf.RoundToInt(at.Y) + y,
                            outline ? "201724" : cuff ? x < 0 ? "c98443" : "804027" : x < 0 ? "805037" : "492935");
                    }
            }
        }
    }

    // Grip coordinates in a 48x54 cell, clockwise from east. Pairs are
    // anatomical right (weapon) and left (shield), never mirrored gear.
    readonly record struct Hands(Vector2 Weapon, Vector2 Shield);
    static readonly Hands[] Rest ={
        new(new(27,27),new(25,26)),new(new(20,28),new(30,27)),
        new(new(16,28),new(31,28)),new(new(17,27),new(26,28)),
        new(new(22,26),new(20,27)),new(new(25,27),new(18,27)),
        new(new(31,26),new(17,26)),new(new(32,26),new(21,27))
    };
    // Every third source pose. Interpolate across the last-to-first seam.
    static readonly int[][] Right ={
        new[]{35,23,33,25,30,26,27,25,25,25,26,25,30,25,34,23},
        new[]{23,25,22,27,20,28,18,28,17,27,18,26,20,25,22,25},
        new[]{17,28,17,29,17,29,17,28,17,26,17,26,16,27,16,28},
        new[]{18,27,18,28,17,28,16,27,15,25,15,25,16,26,17,27},
        new[]{14,24,16,25,19,26,21,25,22,24,21,25,19,26,16,25},
        new[]{27,26,28,27,29,27,29,26,28,25,27,24,26,25,26,26},
        new[]{31,25,32,26,32,27,31,27,31,26,30,25,30,24,30,24},
        new[]{37,23,36,24,33,26,31,26,30,25,31,25,33,25,36,23}
    };
    static readonly int[][] Left ={
        new[]{25,25,26,25,30,25,34,23,35,23,33,25,30,26,27,25},
        new[]{30,27,31,28,31,28,31,27,31,26,30,25,30,25,30,26},
        new[]{31,27,32,26,32,26,31,27,31,28,31,29,31,29,31,28},
        new[]{24,26,25,25,27,26,29,27,30,28,29,28,27,27,25,27},
        new[]{22,24,21,25,18,26,14,25,13,23,15,24,18,26,21,25},
        new[]{19,25,18,26,15,26,13,24,13,23,14,24,16,25,18,26},
        new[]{17,26,16,25,16,24,17,24,17,25,18,26,18,27,18,27},
        new[]{22,25,21,26,19,27,18,27,18,26,19,25,20,24,21,24}
    };
    static Vector2 Grip(int[] keys, int t)
    {
        Vector2 Sample(int i) => new(keys[i % 8 * 2], keys[i % 8 * 2 + 1]);
        return Sample(t / 3).Lerp(Sample(t / 3 + 1), t % 3 / 3f);
    }
    // Standing, running, guarding and striking all wear the same clothes.
    void Dress(Image body, int d)
    {
        seen = d;
        if (worn.Clothing == "armor") ChangeArmor(body, d);
        else if (worn.Clothing == "adventurer") DyeCloak(body, d);
        else if (worn.Clothing == "tunic") ChangeTunic(body, d);
        else if (worn.Clothing != "cloak") { ChangeCoat(body, d); DropScraps(body); }
    }
    int seen;
    static readonly Color[] Midnight = Array.ConvertAll("16203f 21386f 3560a8 6c9de0 ffe08a".Split(' '), hex => Color.FromHtml(hex));
    internal static bool Wool(Color c) => c.R > c.G * 2.35f && c.B > c.G * .65f || Array.Exists(Midnight, c.IsEqualApprox);
    // The cloak keeps its folds in dark blue. Seven stitched stars follow it.
    static void DyeCloak(Image image, int d)
    {
        for (int y = 9; y < 46; y++) for (int x = 0; x < 48; x++)
            {
                Color c = image.GetPixel(x, y);
                if (c.A == 0 || !(c.R > c.G * 2.35f && c.B > c.G * .65f)) continue;
                int tone = c.R > .68f ? 3 : c.R > .42f ? 2 : c.R > .27f ? 1 : 0;
                bool star = tone > 0 && y > 17 && (x * 5 + y * 3) % 19 == 0 && x > 0 && x < 47 && image.GetPixel(x - 1, y).A > 0 && image.GetPixel(x + 1, y).A > 0 && image.GetPixel(x, y + 1).A > 0;
                image.SetPixel(x, y, Midnight[star ? 4 : tone]);
            }
        // The red cloak has warm light along its edge. Here that light is pale blue. Hands and pouch stay as they are.
        int side = d is 2 or 3 or 4 or 5 ? 1 : -1;
        for (int pass = 0; pass < 2; pass++) for (int y = 10; y < 45; y++) for (int x = 1; x < 47; x++)
                {
                    int away = (x - 24) * side;
                    if (away < 4 || y > 24 && away < 8) continue;
                    Color c = image.GetPixel(x, y);
                    if (c.A == 0 || c.R < .4f || c.R < c.B * 1.5f || Wool(c)) continue;
                    int near = 0;
                    for (int j = -1; j < 2; j++) for (int i = -1; i < 2; i++) if (image.GetPixel(x + i, y + j) is { A: > 0 } by && Wool(by)) near++;
                    if (near > 1) image.SetPixel(x, y, Midnight[c.R > .68f ? 3 : c.R > .5f ? 2 : 1]);
                }
    }
    static void ChangeCoat(Image image, int d)
    {
        // Cut the trailing red cloak back to the jacket and keep the collar.
        int trail = d is 3 or 4 or 5 ? 1 : -1;
        for (int y = 9; y < 40; y++) for (int x = 0; x < 48; x++)
            {
                Color c = image.GetPixel(x, y);
                if (c.A == 0) continue;
                bool red = c.R > c.G * 2.35f && c.B > c.G * .65f;
                bool tail = d is 0 or 1 or 3 or 4 or 5 or 7 && (x - 24) * trail > 7 && y >= 17 && y < 35;
                if (tail && (red || c.R < .23f || (x - 24) * trail > 11)) { image.SetPixel(x, y, Colors.Transparent); continue; }
                if (red) image.SetPixel(x, y, Color.FromHtml(c.R > .68f ? "b17749" : c.R > .42f ? "73482f" : "41293a"));
            }
    }
    // No cape hangs beside plate or tunic.
    static void DropCape(Image image)
    {
        for (int y = 18; y < 46; y++) for (int x = 0; x < 48; x++)
                if (Math.Abs(x - 24) > 8 && Wool(image.GetPixel(x, y))) image.SetPixel(x, y, Colors.Transparent);
    }
    // Drop the loose scraps that the cape leaves behind.
    static void DropScraps(Image image)
    {
        for (int y = 18; y < 40; y++) for (int x = 1; x < 47; x++)
            {
                if (Math.Abs(x - 24) < 9 || image.GetPixel(x, y).A == 0) continue;
                int near = 0;
                for (int a = -1; a < 2; a++) for (int b = -1; b < 2; b++) if (image.GetPixel(x + a, y + b).A > 0) near++;
                if (near < 6) image.SetPixel(x, y, Colors.Transparent);
            }
    }
    // A teal shirt over the jacket with a gold neck and hem, the same from every side.
    static readonly Color[] Weave = Array.ConvertAll("182c3c 214050 357b7b 4c9c95 65bdb0".Split(' '), hex => Color.FromHtml(hex));
    static void ChangeTunic(Image image, int d)
    {
        DropCape(image);
        ChangeCoat(image, d);
        DropScraps(image);
        for (int y = 14; y < 32; y++) for (int x = 12; x < 37; x++)
            {
                Color c = image.GetPixel(x, y);
                // Skin, cuffs and dark outlines stay.
                if (c.A == 0 || c.R > .78f && Math.Abs(x - 24) > 4 && c.R > c.B * 1.4f || c.R < c.B * 1.12f && c.R < .2f) continue;
                // The forearms stay in leather below the short sleeves.
                if (y > 23 && Math.Abs(x - 24) > 6) continue;
                float light = c.R * .5f + c.G * .35f + c.B * .15f;
                int tone = light > .42f ? 3 : light > .2f ? 2 : light > .12f ? 1 : 0;
                if (x < 22 && tone is > 0 and < 4) tone++;
                if (x > 28 && tone > 1) tone--;
                image.SetPixel(x, y, Weave[tone]);
            }
        if (d is 5 or 6 or 7) { Back(image, d, Weave, false); return; }
        Hem(image, d == 2);
        for (int x = 17; x < 32; x++)
        {
            if (Math.Abs(x - 24) < 5 && image.GetPixel(x, 14) is { A: > 0 } neck && neck.R < .78f) image.SetPixel(x, 14, Color.FromHtml(x < 24 ? "ffda79" : "bf792d"));
        }
    }
    // From behind, the folds of the missing cape are still in the drawing. Take the whole back out and lay clean cloth or plate there.
    static (int X, int Y) Back(Image image, int d, Color[] ramp, bool plate)
    {
        var stand = Posture(image, d);
        int drop = Mathf.RoundToInt(stand.Y);
        // The chest follows the head. The hips stay over the boots.
        int Shift(int y) => Mathf.RoundToInt(stand.X / .65f * (1 - Mathf.SmoothStep(21, 40, y)));
        for (int y = 14 + drop; y < 35; y++) for (int x = 0; x < 48; x++)
            {
                Color c = image.GetPixel(x, y);
                // Below the belt only the dark trousers and the boots belong to the legs.
                if (c.A > 0 && (y < 32 || Math.Abs(x - 24) > 7 || c.R > c.B * 1.12f && c.R < .5f || Array.Exists(ramp, c.IsEqualApprox))) image.SetPixel(x, y, Colors.Transparent);
            }
        // A torn end of the cape may still float beside the knee.
        for (int y = 32; y < 38; y++) for (int x = 1; x < 47; x++)
            {
                if (Math.Abs(x - 24) < 5 || image.GetPixel(x, y).A == 0) continue;
                int near = 0;
                for (int a = -1; a < 2; a++) for (int b = -1; b < 2; b++) if (image.GetPixel(x + a, y + b).A > 0) near++;
                if (near < 4) image.SetPixel(x, y, Colors.Transparent);
            }
        BackCloth.Paint(image, d, plate, ramp, Shift, drop);
        return (Shift(18), drop);
    }
    // The gold hem follows the lowest row of the shirt.
    static void Hem(Image image, bool front)
    {
        // From the front the shirt ends above the belt.
        if (front) for (int y = 27; y < 33; y++) for (int x = 15; x < 34; x++) if (Teal(x, y)) image.SetPixel(x, y, Color.FromHtml(x < 20 || x > 28 ? "1a1523" : "2a2232"));
        for (int x = 15; x < 34; x++)
        {
            int low = 0;
            for (int y = 24; y < 33; y++) if (Teal(x, y) && Teal(x, y - 1)) low = y;
            if (low == 0) continue;
            // Only where the edge is free. Over the belt or an arm it stops.
            bool level = Teal(x - 1, low - 1) || Teal(x + 1, low - 1);
            if (level) image.SetPixel(x, low, Color.FromHtml(x < 21 ? "ffda79" : x < 27 ? "e0a24a" : "a8662f"));
        }
        bool Teal(int x, int y) => image.GetPixel(x, y) is { A: > 0 } c && (Array.Exists(Weave, c.IsEqualApprox));
    }
    // Fitted plate over the jacket, with round shoulders and a gold gorget.
    static readonly Color[] Plate = Array.ConvertAll("1f2536 3f5068 6d8799 a5bfc8 e8f4ef".Split(' '), hex => Color.FromHtml(hex));
    static void ChangeArmor(Image image, int d)
    {
        DropCape(image);
        ChangeCoat(image, d);
        for (int y = 15; y < 35; y++) for (int x = 10; x < 39; x++)
            {
                Color c = image.GetPixel(x, y);
                // Skin and the bright cuffs stay. Leather and wool turn to steel.
                if (c.A == 0 || c.R > .78f && Math.Abs(x - 24) > 5 && c.R > c.B * 1.4f || c.R < c.B * 1.12f && c.R < .2f) continue;
                float light = c.R * .5f + c.G * .35f + c.B * .15f;
                int tone = light > .42f ? 4 : light > .31f ? 3 : light > .2f ? 2 : light > .13f ? 1 : 0;
                // Light falls from the left. Bands of plate overlap at the waist.
                if (x < 22 && tone is > 0 and < 4) tone++;
                if (y is 24 or 28 && tone > 1) tone -= 2;
                image.SetPixel(x, y, Plate[tone]);
            }
        DropScraps(image);
        if (d is 5 or 6 or 7)
        {
            var (dx, dy) = Back(image, d, Plate, true);
            Shoulder((d == 5 ? 19 : 18) + dx, dy); Shoulder((d == 7 ? 28 : 30) + dx, dy);
            return;
        }
        for (int x = 10; x < 39; x++) for (int y = 15; y < 17; y++)
                if (image.GetPixel(x, y).A > 0 && Math.Abs(x - 24) < 6) image.SetPixel(x, y, Color.FromHtml(y == 15 ? "f0c974" : "9a6a36"));
        if (d is 0 or 4) Shoulder(24);
        else { Shoulder(18); Shoulder(30); }
        void Shoulder(int middle, int drop = 0)
        {
            for (int y = 0; y < 6; y++) for (int x = -4; x <= 4; x++)
                {
                    if (x * x * 6 + (y - 3) * (y - 3) * 10 > 100) continue;
                    bool rim = x * x * 6 + (y - 3) * (y - 3) * 10 > 62;
                    image.SetPixel(middle + x, 15 + drop + y, Plate[rim ? 0 : x + y < 1 ? 4 : x + y < 4 ? 3 : 2]);
                }
        }
    }
    readonly Dictionary<int, Image> strikes = new();
    /// <summary>The standing swing in 24 frames, for reviews and checks.</summary>
    public Image AttackStrip(Image[] idle, Image[] jog, int d)
    {
        if (strikes.TryGetValue(d, out var cached)) return cached;
        var result = Image.CreateEmpty(Width * 24, Height, false, Image.Format.Rgba8);
        for (int t = 0; t < 24; t++)
            result.BlitRect(Strike(idle, jog, d, false, t, t / 23f), new Rect2I(0, 0, Width, Height), new(t * Width, 0));
        return strikes[d] = result;
    }

    readonly Image action = Image.CreateEmpty(Width, Height, false, Image.Format.Rgba8);
    public Image Strike(Image[] idle, Image[] jog, int d, bool running, int pose, float progress) =>
        Strike(idle, jog, d, running, pose, new Act(Act.Kind.Swing, progress));

    Image Strike(Image[] idle, Image[] jog, int d, bool running, int pose, Act act)
    {
        action.Fill(Colors.Transparent);
        var hold = WeaponRig.Sample(worn.Weapon, d, act, running, 0, Vector2.Zero);
        // A full spin turns the whole body. The feet cross under it.
        int view = Mathf.PosMod(d + Mathf.RoundToInt(WeaponRig.Spin(worn.Weapon, act) / (Mathf.Pi / 4)), 8);
        // From behind the cloak hides the shoulders, and swapping it would tear the cloth.
        int shoulders = view is 5 or 6 or 7 ? view : Mathf.PosMod(view + Mathf.RoundToInt(hold.Turn), 8);
        float heading = d * Mathf.Pi / 4;
        var shift = new Vector2(Mathf.Cos(heading) * hold.Lean, Mathf.Sin(heading) * hold.Lean * .5f);
        if (hold.Lean > 0) shift.Y += hold.Lean * .4f;
        // A heavy head drags the shoulders one pixel further down as it lands. The weapon keeps its own path.
        sunk = worn.Weapon is "axe" or "hammer" or "maul" && (act.Do == Act.Kind.Swing ? act.T is > .5f and < .63f : act.Do == Act.Kind.Release && act.T is > .12f and < .26f) ? 1 : 0;
        // Seen from behind the hips drop as the weight comes over the leading foot.
        if (hold.Lean > 1.3f && d is 5 or 6 or 7 && !running) sunk = 1;
        shift.Y += sunk;
        var source = running ? jog : idle;
        using var body = Image.CreateEmpty(48, 54, false, Image.Format.Rgba8);
        // Keep boots on their original contact pixels. Transfer the weight
        // through knees and belt, then turn shoulders independently of the gaze.
        for (int y = 0; y < 54; y++)
        {
            float weight = 1 - Mathf.SmoothStep(21, 40, y);
            int dx = Mathf.RoundToInt(shift.X * weight);
            int sy = Mathf.Clamp(y - Mathf.RoundToInt(shift.Y * weight), 0, 53);
            if (y - Mathf.RoundToInt(shift.Y * weight) < 0) continue;
            body.BlitRect(source[view], new Rect2I(pose * 48, sy, 48, 1), new(dx, y));
            // Only the chest turns, jacket onto jacket. The cape and the pouch keep their own side.
            if (shoulders != view && sy is >= 14 and < 29) for (int x = 17; x < 31; x++)
                {
                    Color turned = source[shoulders].GetPixel(pose * 48 + x, sy), under = body.GetPixel(x + dx, y);
                    if (turned.A > 0 && under.A > 0 && !Wool(turned) && !Wool(under) && turned.R < .62f && under.R < .62f) body.SetPixel(x + dx, y, turned);
                }
        }
        // The cape follows a moment later than the chest that pulls it, then swings past its rest.
        float past = act.T < .02f ? hold.Lean : WeaponRig.Sample(worn.Weapon, d, act with { T = Math.Max(0, act.T - .11f) }, running, 0, Vector2.Zero).Lean;
        if (view == d && d == 6 && act.Do == Act.Kind.Swing)
        {
            // Over the back the cloth lags behind the side that the blow comes from, then swings a little past its rest.
            float Side(float ago) => WeaponRig.Sample(worn.Weapon, d, act with { T = Math.Max(0, act.T - ago) }, running, 0, Vector2.Zero).Axis.X;
            float then = Side(.12f);
            Stance.Trail(body, view, Mathf.Clamp((then - Side(0)) * 2.4f + (then - Side(.26f)) * .7f, -3, 3));
        }
        else if (view == d) Stance.Trail(body, view, Mathf.Clamp((past - hold.Lean) * (view is 2 or 6 ? act.Do == Act.Kind.Charge ? 0 : .5f : .65f * Math.Sign(Mathf.Cos(heading))), -3, 3));
        // A heavy head is raised over gathered feet and lands over planted ones.
        int open = worn.Weapon is "axe" or "hammer" or "maul" && act.Do == Act.Kind.Swing ? act.T is > .12f and < .42f ? -1 : act.T is > .46f and < .72f ? 1 : 0 : 0;
        if (!running && view == d) Stance.Step(body, view, Mathf.Clamp(hold.Lean / (d is 0 or 4 ? 4 : 2.8f), 0, 1), open);
        Dress(body, view);
        DrawPose(action, Vector2I.Zero, body, d, running, pose, act, 0);
        sunk = 0;
        Canvas.Forget(action);
        return action;
    }
    int sunk;

    // The knees absorb the drop. Preserve every boot contact in the original stride.
    static void Hunker(Image body, int facing, int depth)
    {
        using var original = (Image)body.Duplicate();
        body.Fill(Colors.Transparent);
        float forward = Mathf.Cos(facing * Mathf.Pi / 4);
        for (int y = 0; y < 54; y++)
        {
            int drop = Mathf.RoundToInt(depth * (1 - Mathf.SmoothStep(29, 41, y)));
            int lean = Mathf.RoundToInt(forward * depth * (1 - Mathf.SmoothStep(16, 33, y)));
            int knee = Mathf.RoundToInt(forward * depth * .65f * Mathf.Clamp(1 - Math.Abs(y - 35) / 5f, 0, 1));
            if (y >= drop) body.BlitRect(original, new Rect2I(0, y - drop, 48, 1), new(lean + knee, y));
        }
    }

    // Pixels in front of and behind the body. The body is laid between them.
    readonly Color[] front = new Color[Width * Height], back = new Color[Width * Height];

    void DrawPose(Image target, Vector2I at, Image body, int d, bool running, int t, Act act, int depth)
    {
        Array.Clear(front); Array.Clear(back);
        Vector2I At(Vector2 p) => new(Mathf.RoundToInt(p.X), Mathf.RoundToInt(p.Y));
        var hand = running ? new Hands(Grip(Right[d], t), Grip(Left[d], t)) : Rest[d];
        var lead = Vector2.Right.Rotated(d * Mathf.Pi / 4);
        var posture = Posture(body, d) + Vector2.Up * sunk;
        float phase = running ? t / 24f : t / 48f;
        string weapon = worn.Weapon;
        var hold = WeaponRig.Sample(weapon, d, act, running, phase, posture);
        float heading = d * Mathf.Pi / 4 + WeaponRig.Spin(weapon, act);

        // A braced shield leads with the left forearm instead of dangling
        // from a free-running hand. Keep its boss directly over the fist.
        var brace = new Vector2(24, 24) + lead * 5 - lead.Rotated(Mathf.Pi / 2) * 10;
        var arm = At(brace.Lerp(hand.Shield, .22f));
        if (d == 0) arm = new Vector2I(34, arm.Y + 9);
        if (d == 4) arm = new Vector2I(17, arm.Y - 2);
        bool kite = worn.Shield is "shield" or "rusty-shield";
        if (kite) arm = KiteShield.Brace(d, arm);
        if (depth > 0)
        {
            if (d != 3) arm += At(new Vector2(lead.X * 1.6f - lead.Y * 1.65f, lead.Y * .25f - 1.5f) * depth);
            // Keep the rim below the chin and the sword hand outside the crest.
            else arm = At(((Vector2)arm).Lerp(new Vector2(25, 24), depth / 3f));
        }
        else if (!act.Idle) arm += At(new Vector2(lead.X, lead.Y * .5f) * hold.Lean * .7f);

        // A broad shield never climbs past the chin.
        int low = worn.Shield switch { "greatshield" => 27, "sunmirror" => 23, "buckler" => d == 7 ? 20 : 0, _ => d is 6 or 7 ? 22 : 0 };
        arm.Y = Math.Max(arm.Y, low);
        // Raised to the northeast it stands clear of the far shoulder, not behind the head.
        if (low > 0 && d == 7) arm.X -= worn.Shield == "sunmirror" ? 6 : kite ? depth * 3 : worn.Shield == "buckler" ? depth * 4 : 2;

        void Put(int x, int y, bool behind, string hex, float alpha = 1)
        {
            x += Margin; y += Top;
            if ((uint)x >= Width || (uint)y >= Height) return;
            var layer = behind ? back : front;
            if (alpha < 1 && layer[y * Width + x].A >= alpha) return;
            layer[y * Width + x] = new Color(Canvas.Ink(hex), alpha);
        }

        if (weapon != "") FreeHand(body, hand.Weapon);
        if (worn.Shield != "" || hold.Both && weapon != "") FreeHand(body, hand.Shield);
        Crumbs(body);
        // The painted back of the tunic and the plate has no arms, so an empty hand hangs from a sleeve too.
        bool bare = worn.Clothing is "tunic" or "armor" && seen is 5 or 6 or 7;

        // Draw the upper arm, forearm and cuff as one chain from the shoulder to the fist.
        void Sleeve(bool right, Vector2 wrist, float wristDepth, bool? behind = null, float slack = 5)
        {
            var shoulder = WeaponRig.Shoulder(right, heading, posture);
            var from = new Vector2(shoulder.X, shoulder.Y);
            var gap = wrist - from;
            float reach = gap.Length(), bend = Mathf.Sqrt(Math.Max(0, 56 - reach * reach / 4));
            var down = new Vector2(-gap.Y, gap.X) / Math.Max(1, reach);
            // The elbow drops, and swings away from the chest when the arm hangs.
            if (down.Y * 2 + down.X * Math.Sign(from.X - 24) < 0) down = -down;
            var elbow = from + gap * .5f + down * Math.Min(bend, slack);
            bool steel = worn.Clothing == "armor", teal = worn.Clothing == "tunic";
            for (int pass = 0; pass < 2; pass++) for (int part = 0; part < 2; part++)
                {
                    Vector2 a = part == 0 ? from : elbow, b = part == 0 ? elbow : wrist;
                    int steps = Math.Max(1, Mathf.CeilToInt(a.DistanceTo(b)));
                    for (int i = 0; i <= steps; i++)
                    {
                        float u = (float)i / steps;
                        var pt = At(a.Lerp(b, u));
                        // Over the open back a forearm that reaches forward goes behind the body as a whole.
                        bool far = behind ?? (bare && part == 1 && wristDepth < -1 || Mathf.Lerp(shoulder.Z, wristDepth, (part + u) / 2) < -1);
                        int radius = pass == 0 ? 2 : 1;
                        for (int y = -radius; y <= radius; y++) for (int x = -radius; x <= radius; x++)
                            {
                                if (pass == 0 ? x * x + y * y > 5 : x == 1 && y == 1) continue;
                                int px = pt.X + x, py = pt.Y + y;
                                // The mantle covers the upper sleeve. The forearm crosses over it.
                                if (part == 0 && !far && (uint)px < 48 && (uint)py < 54 && Mantle(body.GetPixel(px, py))) continue;
                                bool lit = x + y < 0, cuff = part == 1 && u > .55f;
                                Put(px, py, far, pass == 0 ? HeldArt.Ink : steel ? lit ? "a5bfc8" : "5a7086" :
                                    cuff ? lit ? "c98443" : "804027" : teal && part == 0 ? lit ? "4c9c95" : "2b6068" : lit ? "805037" : "54303a");
                            }
                    }
                }
        }
        void ShieldLayer(bool behind)
        {
            Sleeve(false, arm, 0, behind);
            Shield(behind);
        }
        void Shield(bool behind)
        {
            void ShieldDot(int x, int y, string hex) => Put(x, y, behind, hex);
            if (kite)
            {
                KiteShield.Paint(d, arm, hold.Turn * .6f, ShieldDot, worn.Shield == "rusty-shield");
                return;
            }
            bool round = worn.Shield == "buckler";
            int w = d switch { 0 or 4 => 4, 2 or 6 => 8, _ => 6 };
            int guardView = Mathf.PosMod(d + Mathf.RoundToInt(hold.Turn), 8);
            bool back = guardView is 5 or 6 or 7;
            if (worn.Shield is "sunmirror" or "greatshield")
            {
                bool mirror = worn.Shield == "sunmirror";
                // Turned to the side only a narrow slice of the face shows.
                float face = Math.Abs(Mathf.Sin((d + (act.Idle ? 0 : hold.Turn)) * Mathf.Pi / 4));
                int half = mirror ? face < .4f ? 4 : face < .9f ? 6 : 8 : face < .4f ? 5 : face < .9f ? 8 : 10;
                int slant = guardView is 0 or 1 or 7 ? 1 : guardView is 3 or 4 or 5 ? -1 : 0;
                HeldShield.Paint(mirror, arm, half, slant, back, lead.X * 1.5f - depth, ShieldDot);
                return;
            }
            if (!act.Idle) w = Mathf.Clamp(Mathf.RoundToInt(4 + 4 * Math.Abs(Mathf.Sin((d + hold.Turn) * Mathf.Pi / 4))) - (round ? 1 : 0), 3, 8);
            int h = round ? 6 : 9;
            if (round) w--;
            int cx = arm.X;
            int tilt = guardView is 0 or 1 or 7 ? 1 : guardView is 3 or 4 or 5 ? -1 : 0;
            for (int y = -h; y <= h; y++)
            {
                int r = round ? Mathf.RoundToInt(w * Mathf.Sqrt(1 - y * y / 42f)) :
                    y < -7 ? w - 2 : y <= 2 ? w : Mathf.RoundToInt(w * (9 - y) / 7f);
                for (int x = -r; x <= r; x++)
                {
                    int edge = r - Math.Abs(x);
                    int crest = Math.Abs(x) + Math.Abs(y + 1);
                    string c = edge == 0 || Math.Abs(y) == h ? "151321" :
                        edge == 1 || Math.Abs(y) == h - 1 ? (x <= 0 || y < -5 ? "ffda84" : "b57135") :
                        edge == 2 ? "57342b" :
                        round ? (x < 0 ? "b96132" : "733526") : (x < 0 ? "396f91" : "203c5d");
                    if (edge >= 2 && crest <= 3) c = crest == 3 ? "633326" : y < -1 ? "ffefa1" : y == -1 ? "f9b64f" : "ca702b";
                    if (back && edge >= 2 && Math.Abs(y) < h - 1)
                    {
                        c = (x + 8) % 4 == 0 ? "45262a" : x < 0 ? "995532" : "71402d";
                        if (Math.Abs(y) == 4) c = "302333";
                        if (Math.Abs(x) <= 1 && Math.Abs(y) <= 4) c = x == 0 ? "be8955" : "55352b";
                        if (x == 0 && Math.Abs(y) == 4) c = "ffc766";
                    }
                    if (edge == 1 && y is -5 or 2) c = "fff1bf";
                    ShieldDot(cx + x - tilt * y / 5, arm.Y + y, c);
                }
            }
        }

        // The left forearm stays on its anatomical side for the whole cut.
        bool shielded = worn.Shield != "";
        bool shieldBehind = kite ? d is 0 or 1 or 6 or 7 : d is 0 or 6 or 7;
        // A braced shield covers the sword hand from the southwest. A round one always rides in front.
        bool shieldOver = !kite || d == 3 && depth > 0;
        if (bare && !shielded && !(hold.Both && weapon != "")) Hang(false);
        if (bare && weapon == "") Hang(true);
        void Hang(bool right)
        {
            var free = seen == d ? hand : Rest[seen];
            var wrist = (right ? free.Weapon : free.Shield) + (act.Idle ? Vector2.Zero : posture * .5f) + Vector2.Down * 2;
            bool far = seen == (right ? 5 : 7);
            Sleeve(right, wrist, 0, far, 2);
            HeldArt.Fist(wrist, (x, y, hex) => Put(x, y, far, hex));
        }
        if (shielded && (kite || shieldBehind) && !(shieldOver && !shieldBehind)) ShieldLayer(shieldBehind);
        if (weapon != "")
        {
            if (!act.Idle) Trail(Put, d, act, running, phase, posture);
            bool bow = WeaponRig.Bow(weapon);
            // The far arm goes first, then the weapon, then the fists that hold it.
            bool leftNear = hold.Left.Z > hold.Right.Z;
            if (hold.Both && !leftNear) Sleeve(false, hold.Other, hold.Left.Z);
            Sleeve(true, hold.Grip, hold.Right.Z);
            if (hold.Both && leftNear) Sleeve(false, hold.Other, hold.Left.Z);
            if (bow) DrawBow(Put, hold, act, heading, posture);
            else if (WeaponRig.Whip(weapon)) DrawWhip(Put, hold, d, act, running, phase, posture);
            else DrawBlade(Put, hold, d, act);
            HeldArt.Fist(hold.Grip, (x, y, hex) => Put(x, y, hold.Right.Z < -1, hex));
            if (hold.Both) HeldArt.Fist(hold.Other, (x, y, hex) => Put(x, y, hold.Left.Z < -1, hex));
        }
        if (shielded && shieldOver && !shieldBehind) ShieldLayer(false);

        void Lay(Color[] layer)
        {
            for (int i = 0; i < layer.Length; i++)
            {
                if (layer[i].A == 0) continue;
                int x = at.X + i % Width, y = at.Y + i / Width;
                target.SetPixel(x, y, layer[i].A < 1 && target.GetPixel(x, y) is { A: > 0 } under ? under.Lerp(new Color(layer[i], under.A), layer[i].A) : layer[i]);
            }
        }
        Lay(back);
        if (act.Do is Act.Kind.Charge or Act.Kind.Release) for (int i = 0; i < covered.Length; i++) covered[i] = body.GetPixel(i % 48, i / 48).A > .5f;
        target.BlendRect(body, new Rect2I(0, 0, 48, 54), at + new Vector2I(Margin, Top));
        Lay(front);
    }

    readonly bool[] covered = new bool[48 * 54];
    /// <summary>The body of the last pose stands over this place. Counted from its ground point, so light that crosses the floor behind it stays behind it.</summary>
    public bool Covers(int x, int y) => x is >= -24 and < 24 && y is >= -47 and < 7 && covered[(y + 47) * 48 + x + 24];

    static bool Mantle(Color c) => c.A > 0 && (Wool(c) || c.G > c.R * 1.5f && c.B >= c.G);

    // Where the head sits compared with the idle drawing. The arms follow it through every step and lean.
    static readonly Vector2[] Heads = { new(25.3f, 1), new(23.5f, 1), new(23, 2), new(22.5f, 1), new(22.7f, 2), new(24.7f, 2), new(24.2f, 2), new(24.3f, 1) };
    static Vector2 Posture(Image body, int d)
    {
        int top = -1, count = 0;
        float sum = 0;
        for (int y = 0; y < 54 && (top < 0 || y < top + 9); y++) for (int x = 0; x < 48; x++)
            {
                if (body.GetPixel(x, y).A == 0) continue;
                if (top < 0) top = y;
                sum += x; count++;
            }
        return count == 0 ? Vector2.Zero : new((sum / count - Heads[d].X) * .65f, top - Heads[d].Y);
    }

    // The painted hand goes away when the arm bends to hold something.
    // Beside the body it is cut out. Over the jacket it turns to cloth.
    static void FreeHand(Image body, Vector2 hand)
    {
        for (int y = 21; y <= 32; y++) for (int x = 6; x < 43; x++)
            {
                var pixel = body.GetPixel(x, y);
                if (pixel.A == 0 || Wool(pixel) || new Vector2(x, y).DistanceSquaredTo(hand) >= 15) continue;
                if (x < 18 || x > 30) body.SetPixel(x, y, Colors.Transparent);
                else if (pixel.R > .7f && pixel.R > pixel.B * 1.3f) body.SetPixel(x, y, Color.FromHtml("4a2c30"));
            }
    }

    // A cut cape, a moved leg or a cleared hand can leave a few pixels hanging in the air. Take away every speck that touches nothing.
    static readonly byte[] crumb = new byte[48 * 54];
    static readonly int[] heap = new int[48 * 54];
    static void Crumbs(Image body)
    {
        const int from = 16, to = 40;
        for (int y = from; y < to; y++) for (int x = 0; x < 48; x++) crumb[y * 48 + x] = (byte)(body.GetPixel(x, y).A > 0 ? 1 : 0);
        for (int start = from * 48; start < to * 48; start++)
        {
            if (crumb[start] != 1) continue;
            int count = 1;
            bool joined = false;
            heap[0] = start; crumb[start] = 2;
            for (int i = 0; i < count; i++)
            {
                int x = heap[i] % 48, y = heap[i] / 48;
                // The head above and the boots below belong to the body.
                joined |= y == from || y == to - 1;
                for (int v = Math.Max(from, y - 1); v <= Math.Min(to - 1, y + 1); v++) for (int u = Math.Max(0, x - 1); u <= Math.Min(47, x + 1); u++)
                        if (crumb[v * 48 + u] == 1) { crumb[v * 48 + u] = 2; heap[count++] = v * 48 + u; }
            }
            if (!joined && count < 16) for (int i = 0; i < count; i++) body.SetPixel(heap[i] % 48, heap[i] / 48, Colors.Transparent);
        }
    }

    delegate void Dot(int x, int y, bool behind, string hex, float alpha = 1);

    // Which way the cutting edge points: forward at rest, along the cut in motion.
    int Lead(int d, Act act, Vector2 axis)
    {
        var across = new Vector2(-axis.Y, axis.X);
        if (act.Idle || WeaponRig.Points(worn.Weapon, act) || act.Do == Act.Kind.Swing && act.T is < .14f or > .9f)
            return across.Dot(new(Mathf.Cos(d * Mathf.Pi / 4), Mathf.Sin(d * Mathf.Pi / 4) * .6f)) >= 0 ? 1 : -1;
        Vector2 Cut(float t) { var v = WeaponRig.Sample(worn.Weapon, d, new(Act.Kind.Swing, t), false, 0, Vector2.Zero).Axis; return new(v.X, v.Y); }
        return Cut(.40f).Cross(Cut(.55f)) >= 0 ? 1 : -1;
    }

    void DrawBlade(Dot put, Hold hold, int d, Act act)
    {
        string id = worn.Weapon;
        var axis = new Vector2(hold.Axis.X, hold.Axis.Y);
        // A weapon that points at the viewer keeps enough length to read.
        float scale = Mathf.Clamp(axis.Length(), .5f, 1.06f);
        axis = axis.LengthSquared() < .001f ? Vector2.Down : axis.Normalized();
        var across = new Vector2(-axis.Y, axis.X);
        int light = across.X + across.Y < 0 ? -1 : 1;
        int side = HeldArt.Edged(id) ? Lead(d, act, axis) : light;
        var (butt, tip) = HeldArt.Span(id);
        const int R = 34, N = R * 2 + 1;
        var ink = new string[N * N];
        for (int y = 1; y < N - 1; y++) for (int x = 1; x < N - 1; x++)
            {
                Vector2 delta = new(x - R, y - R);
                float a = delta.Dot(axis) / scale;
                if (a < butt - 1 || a > tip + 1) continue;
                float c = delta.Dot(across);
                if (Math.Abs(c) < 11) ink[y * N + x] = HeldArt.At(id, a, c * side, light);
            }
        bool Solid(int i) => ink[i] != null && Canvas.Ink(ink[i]).Luminance > .16f;
        var grip = new Vector2I(Mathf.RoundToInt(hold.Right.X), Mathf.RoundToInt(hold.Right.Y));
        for (int y = 1; y < N - 1; y++) for (int x = 1; x < N - 1; x++)
            {
                int i = y * N + x;
                string hex = ink[i] ?? (Solid(i - 1) || Solid(i + 1) || Solid(i - N) || Solid(i + N) ? HeldArt.Ink : null);
                if (hex == null) continue;
                float a = new Vector2(x - R, y - R).Dot(axis) / scale;
                put(grip.X + x - R, grip.Y + y - R, hold.Along(a).Z < -1, hex);
            }
    }

    // The path of the edge over the last moments, brightest at the blade.
    void Trail(Dot put, int d, Act act, bool running, float phase, Vector2 posture)
    {
        if (WeaponRig.Bow(worn.Weapon) || WeaponRig.Whip(worn.Weapon) || act.Do == Act.Kind.Charge) return;
        bool swing = act.Do == Act.Kind.Swing, spin = WeaponRig.Spin(worn.Weapon, act) != 0;
        float from = swing ? .33f : 0, until = swing ? .80f : spin ? .62f : .42f;
        if (act.T <= from || act.T >= until) return;
        var (edge, wake) = HeldArt.Trail(worn.Weapon);
        float tip = HeldArt.Span(worn.Weapon).Tip - 1, length = swing ? .20f : spin ? .16f : .14f;
        if (WeaponRig.Points(worn.Weapon, act))
        {
            if (worn.Weapon == "rapier" && !swing) return; // The guard holds still.
            // Two streaks run beside a thrust while it is out. The third swing of the sword leaves a long bright line.
            float fade = 1 - Mathf.Clamp((act.T - from) / (swing ? .32f : .3f), 0, 1);
            var now = WeaponRig.Sample(worn.Weapon, d, act, running, phase, posture);
            var beside = new Vector2(-now.Axis.Y, now.Axis.X).Normalized();
            if (act.Third) for (float r = tip - 6; r < tip + 17 * fade && fade > .08f; r += .5f)
                {
                    var p = now.Along(r);
                    for (int k = -1; k <= 1; k++) put(Mathf.RoundToInt(p.X + beside.X * k), Mathf.RoundToInt(p.Y + beside.Y * k), p.Z < -1, k == 0 ? "ffffff" : edge, (k == 0 ? 1 : .6f) * Math.Min(1, fade * 1.6f));
                }
            for (int k = -1; k <= 1; k += 2) for (float r = tip - 4 - (act.Third ? 34 : 20) * fade; r < tip - 2 && fade > .1f; r += .6f)
                {
                    var p = now.Along(r);
                    put(Mathf.RoundToInt(p.X + beside.X * 5 * k), Mathf.RoundToInt(p.Y + beside.Y * 5 * k), p.Z < -1, edge, .9f * fade);
                }
            return;
        }
        // The broad head of a hammer leaves a broad wake.
        int wide = WeaponRig.Slams(worn.Weapon, act) && worn.Weapon != "winter" ? 6 : 0;
        float heading = d * Mathf.Pi / 4;
        var side = new Vector2(-Mathf.Sin(heading), Mathf.Cos(heading) * WeaponRig.Flat);
        const int samples = 220;
        if (wide > 0)
        {
            // Measure the wake by the way the head has come, not by time, or it would pile up where the head waits.
            var way = new List<(Hold Hold, float Far)>();
            float far = 0;
            for (int i = 0; i < samples && act.T - i * length / samples >= from; i++)
            {
                var hold = WeaponRig.Sample(worn.Weapon, d, act with { T = act.T - i * length / samples }, running, phase, posture);
                if (i > 0) far += new Vector2(hold.Along(tip).X, hold.Along(tip).Y).DistanceTo(new(way[^1].Hold.Along(tip).X, way[^1].Hold.Along(tip).Y));
                way.Add((hold, far));
            }
            if (far < 9) return;
            // After the blow the far end runs in toward the head, so the arc grows shorter and thinner until nothing is left.
            float kept = Mathf.Clamp(((swing ? .73f : .38f) - act.T) / (swing ? .19f : .16f), 0, 1);
            float fade = .55f + .45f * kept;
            if (d == 6)
            {
                // Away from the viewer the head hides its own way. A slim bow over its right shoulder shows the turn.
                var middle = way[0].Hold.Along(tip - 5);
                for (float s = 0; s < kept; s += .02f)
                {
                    float turn = Mathf.DegToRad(-12 - 92 * s), thick = 4.4f * Mathf.Pow(Mathf.Sin(Mathf.Pi * Mathf.Clamp(s / kept, 0, 1)), .7f) * kept;
                    for (float k = 0; k <= thick; k += .6f)
                        put(Mathf.RoundToInt(middle.X + Mathf.Cos(turn) * (14 - k)), Mathf.RoundToInt(middle.Y + Mathf.Sin(turn) * (10 - k)), true, k < 1 ? edge : wake, (k < 1 ? .85f : .55f) * (1 - s * .6f) * fade);
                }
                return;
            }
            far *= kept;
            if (far < 12) return;
            foreach (var (hold, come) in way)
            {
                if (come > far) break;
                // It bows out to one side and closes in a point, so the blow reads as an arc from the front too.
                float age = come / far, half = wide * Mathf.Sqrt(1 - age) * (.45f + .55f * kept), bow = 7 * Mathf.Sin(age * Mathf.Pi * .8f) * Math.Abs(side.X);
                for (float r = 0; r <= 6 * (1 - age); r += .7f) for (int k = -wide; k <= wide; k++)
                    {
                        if (Math.Abs(k) > half) continue;
                        var p = hold.Along(tip - r);
                        bool lit = k <= 1 - half || r < 1;
                        put(Mathf.RoundToInt(p.X + side.X * (k + bow)), Mathf.RoundToInt(p.Y + side.Y * (k + bow)), true, lit ? edge : wake, (lit ? .85f : .55f) * (1 - age * .7f) * fade);
                    }
            }
            return;
        }
        // A young or an ending wake is short, so it is thin too and never looks chopped off.
        float run = Math.Min(length, act.T - from), body = Mathf.Sqrt(run / length) * Mathf.Clamp((until - act.T) * 6, 0, 1);
        // Between the horns of the crescent there is nothing to cut with, so its wake leaves the rear horn in a point.
        bool horned = worn.Weapon == "crescent";
        int rear = !horned ? 0 : spin ? 1 : -Lead(d, act with { T = .5f }, new(1, 0));
        for (int i = 0; i < samples; i++)
        {
            float age = i / (float)samples, when = act.T - age * run;
            var past = WeaponRig.Sample(worn.Weapon, d, act with { T = when }, running, phase, posture);
            float deep = 7 * (1 - age) * body * (horned ? Mathf.Clamp(age / .16f, 0, 1) : 1);
            var horn = Vector2.Zero;
            if (horned)
            {
                // The same place on the blade that DrawBlade paints, also when the shaft points at the viewer.
                var axis = new Vector2(past.Axis.X, past.Axis.Y);
                float size = axis.Length();
                axis = axis.Normalized();
                horn = axis * (tip * (Mathf.Clamp(size, .5f, 1.06f) - size) - 1.5f) + new Vector2(-axis.Y, axis.X) * 7.5f * rear;
            }
            for (float r = 0; r <= deep; r += .7f)
                {
                    var p = past.Along(tip - r);
                    put(Mathf.RoundToInt(p.X + horn.X), Mathf.RoundToInt(p.Y + horn.Y), p.Z < -1, r < 1 ? edge : wake, (r < 1 ? .95f : .7f) * (1 - age * .75f));
                }
        }
    }

    static readonly string[] Vine = { "d3f58f", "7fc961", "3f8a4c" };
    void DrawWhip(Dot put, Hold hold, int d, Act act, bool running, float phase, Vector2 posture)
    {
        DrawBlade(put, hold, d, act);
        var line = new List<Vector3>();
        float t = act.Do == Act.Kind.Release ? Math.Min(1, .30f + act.T * .8f) : act.T;
        // The lash leaves its coil, cracks at full length, then gathers again.
        float length = act.Idle ? 0 : 78 * Mathf.SmoothStep(.12f, .36f, t) * (1 - Mathf.SmoothStep(.70f, .92f, t));
        if (length < 8)
        {
            var hang = hold.Along(-3);
            for (int i = 0; i <= 40; i++)
            {
                float turn = i / 40f * Mathf.Tau * 2, r = 5.5f - i * .04f;
                line.Add(new(hang.X + Mathf.Sin(turn) * r * .75f, hang.Y + 6 - Mathf.Cos(turn) * r + i * .03f, hang.Z));
            }
        }
        else
        {
            // Each length of the lash repeats the motion of the hand a little later.
            var at = hold.Along(5);
            for (int i = 0; i < length; i++)
            {
                line.Add(at);
                if (act.Do == Act.Kind.Release)
                {
                    // The vine shoots straight out and hauls its catch back.
                    at += hold.Axis with { Y = hold.Axis.Y + .5f * (1 - act.T) * MathF.Sin(i * .3f - act.T * 30) };
                    continue;
                }
                float late = Math.Max(.05f, t - .17f * i / 78f * (1 - Mathf.SmoothStep(.5f, .66f, t) * .5f));
                var axis = WeaponRig.Sample(worn.Weapon, d, new(Act.Kind.Swing, late), running, phase, posture).Axis;
                at += axis with { Y = axis.Y + .1f * MathF.Sin(i * .35f - t * 20) };
            }
        }
        for (int pass = 0; pass < 2; pass++) for (int i = 0; i < line.Count; i++)
            {
                int x = Mathf.RoundToInt(line[i].X), y = Mathf.RoundToInt(line[i].Y);
                bool thin = i > line.Count * .75f && !act.Idle, far = line[i].Z < -1;
                if (pass == 0) { for (int k = -1; k <= 2; k++) { put(x + k, y, far, "1c2a20"); put(x, y + k, far, "1c2a20"); } }
                else
                {
                    put(x, y, far, Vine[i % 6 == 0 ? 0 : 1]);
                    if (!thin) put(x + 1, y + 1, far, Vine[2]);
                    if (i % 7 == 3) put(x + (i % 2 == 0 ? 2 : -1), y - 1, far, Vine[0]);
                }
            }
    }

    void DrawBow(Dot put, Hold hold, Act act, float heading, Vector2 posture)
    {
        // The belly faces the target, so the tips bend back toward the archer.
        var ahead = WeaponRig.Project(new(1, 0, 0), heading, Vector2.Zero) - WeaponRig.Project(Vector3.Zero, heading, Vector2.Zero);
        float drawn = WeaponRig.Drawn(act);
        Vector3 Limb(float s) => hold.Left + hold.Axis * (15 - drawn * 1.5f) * s - ahead * ((5 + drawn * 3) * s * s);
        void Line(Vector3 a, Vector3 b, string hex, int thick, string rim)
        {
            int steps = Math.Max(1, Mathf.CeilToInt(a.DistanceTo(b) * 1.5f));
            for (int pass = rim == null ? 1 : 0; pass < 2; pass++) for (int i = 0; i <= steps; i++)
                {
                    var p = a.Lerp(b, i / (float)steps);
                    int x = Mathf.RoundToInt(p.X), y = Mathf.RoundToInt(p.Y);
                    if (pass == 0) { for (int k = -1; k <= thick; k++) { put(x + k, y, p.Z < -1, rim); put(x, y + k, p.Z < -1, rim); } }
                    else for (int k = 0; k < thick; k++) put(x + k, y, p.Z < -1, hex);
                }
        }
        var nock = drawn > .05f ? hold.Right : (Limb(1) + Limb(-1)) / 2;
        Line(Limb(1), nock, "e9e2ff", 1, null);
        Line(nock, Limb(-1), "e9e2ff", 1, null);
        for (int pass = 0; pass < 2; pass++) for (int i = -20; i <= 20; i++)
            {
                var p = Limb(i / 20f);
                int x = Mathf.RoundToInt(p.X), y = Mathf.RoundToInt(p.Y), far = Math.Abs(i);
                bool behind = p.Z < -1;
                if (pass == 0) { for (int k = -1; k <= 2; k++) { put(x + k, y, behind, "211a3a"); put(x, y + k, behind, "211a3a"); } continue; }
                string hex = far < 4 ? "ffcf6a" : far > 17 ? "f6ecff" : far > 10 ? "c4adff" : "7e68c8";
                put(x, y, behind, hex); put(x + 1, y, behind, hex); put(x, y + 1, behind, far < 4 ? "c17c35" : "7e68c8");
            }
        if (act.Do != Act.Kind.Charge) return;
        var head = hold.Left + ahead * 7;
        Line(nock, head, act.T >= 1 ? "ffffff" : "e9d9b0", 1, "2a2038");
        for (int k = -1; k <= 1; k++) for (int j = -1; j <= 1; j++)
                if (k == 0 || j == 0) put(Mathf.RoundToInt(head.X) + k, Mathf.RoundToInt(head.Y) + j, head.Z < -1, act.T >= 1 ? "fff0bd" : "c4adff");
    }
}
