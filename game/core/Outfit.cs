using Godot;
using System;
using System.Collections.Generic;

/// <summary>Dress the original strips at their native scale. Rebuild only on gear changes.</summary>
sealed class Outfit
{
    bool IsSword => worn.Weapon is "sword" or "rusty-sword";
    public const int Width = 64; // Eight extra pixels per side for the blade.
    readonly Dictionary<(int, bool, int), Image> strips = new();
    (string Weapon, string Shield, string Clothing) worn;

    public (Image strip, int pose) Pose(StreetRun run, Inventory gear, Image[] idle, Image[] jog, float clock)
    {
        bool striking = run.SwingTime > 0 && gear.Item(Inventory.WeaponSlot) != "";
        int d = striking ? run.SwingFacing : run.Facing;
        int pose = run.Moving ? (int)Math.Round(run.Travel / 1.5f) % 24 : (int)(clock * 12) % 48;
        var source = run.Moving ? jog[d] : idle[d];
        int brace = striking || gear.Item(Inventory.ShieldSlot) == "" ? 0 : Mathf.RoundToInt(run.BraceAmount * 3);
        var strip = Strip(source, gear, d, run.Moving, brace);
        if (run.Moving && brace > 0 && run.TravelDirection != d)
        {
            strip = GuardStep(jog, d, run.TravelDirection, pose, brace);
            pose = 0;
        }
        if (striking)
        {
            float progress = run.SwingProgress;
            if (run.Moving)
            {
                strip = Strike(idle, jog, d, true, pose, progress);
                pose = 0;
            }
            else
            {
                strip = AttackStrip(idle, jog, d);
                pose = Mathf.RoundToInt(progress * 23);
            }
        }
        return (strip, pose);
    }

    public Image Strip(Image original, Inventory gear, int facing, bool running, int brace = 0)
    {
        var selected = (gear.Item(Inventory.WeaponSlot), gear.Item(Inventory.ShieldSlot), gear.Item(Inventory.ClothingSlot));
        if (selected != worn)
        {
            foreach (var strip in strips.Values) strip.Dispose();
            strips.Clear();
            foreach (var strip in strikes.Values) strip.Dispose();
            strikes.Clear();
            worn = selected;
        }
        if (strips.TryGetValue((facing, running, brace), out var cached)) return cached;
        var result = Image.CreateEmpty(original.GetWidth() / 48 * Width, 54, false, Image.Format.Rgba8);
        using var body = Image.CreateEmpty(48, 54, false, Image.Format.Rgba8);
        for (int t = 0; t < original.GetWidth() / 48; t++)
        {
            body.BlitRect(original, new Rect2I(t * 48, 0, 48, 54), Vector2I.Zero);
            Dress(body, facing);
            if (brace > 0) Hunker(body, facing, brace);
            DrawPose(result, body, facing, running, t, depth: brace);
        }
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
        Hunker(body, facing, depth);
        action.Fill(Colors.Transparent);
        DrawPose(action, body, facing, true, pose, depth: depth);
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
        action.BlendRect(body, new Rect2I(0, 0, 48, 54), new(8, 0));
        void Dot(int x, int y, string hex)
        {
            if ((uint)(x + 8) < Width && (uint)y < 54) action.SetPixel(8 + x, y, Color.FromHtml(hex));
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
            GripArt.Paint(new(Mathf.RoundToInt(wrist.X), Mathf.RoundToInt(wrist.Y) - 1), Vector2.Up, Dot);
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
        if (worn.Clothing == "armor") ChangeArmor(body, d);
        else if (worn.Clothing == "adventurer") DyeCloak(body);
        else if (worn.Clothing != "cloak") ChangeCoat(body, worn.Clothing == "tunic", d);
    }
    static readonly Color[] Midnight = Array.ConvertAll("16203f 21386f 3560a8 6c9de0 ffe08a".Split(' '), hex => Color.FromHtml(hex));
    static bool Wool(Color c) => c.R > c.G * 2.35f && c.B > c.G * .65f || Array.Exists(Midnight, c.IsEqualApprox);
    // The cloak keeps its folds in dark blue. Seven stitched stars follow it.
    static void DyeCloak(Image image)
    {
        for (int y = 9; y < 46; y++) for (int x = 0; x < 48; x++)
            {
                Color c = image.GetPixel(x, y);
                if (c.A == 0 || !(c.R > c.G * 2.35f && c.B > c.G * .65f)) continue;
                int tone = c.R > .68f ? 3 : c.R > .42f ? 2 : c.R > .27f ? 1 : 0;
                bool star = tone > 0 && y > 17 && (x * 5 + y * 3) % 19 == 0;
                image.SetPixel(x, y, Midnight[star ? 4 : tone]);
            }
    }
    static void ChangeCoat(Image image, bool tunic, int d)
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
                if (red) image.SetPixel(x, y, Color.FromHtml(tunic ?
                    (c.R > .68f ? "65bdb0" : c.R > .42f ? "357b7b" : "214050") :
                    (c.R > .68f ? "b17749" : c.R > .42f ? "73482f" : "41293a")));
            }
    }
    // Fitted plate over the jacket, with round shoulders and a gold gorget.
    static readonly Color[] Plate = Array.ConvertAll("1f2536 3f5068 6d8799 a5bfc8 e8f4ef".Split(' '), hex => Color.FromHtml(hex));
    static void ChangeArmor(Image image, int d)
    {
        // No cape hangs beside the plate.
        for (int y = 18; y < 46; y++) for (int x = 0; x < 48; x++)
                if (Math.Abs(x - 24) > 8 && Wool(image.GetPixel(x, y))) image.SetPixel(x, y, Colors.Transparent);
        ChangeCoat(image, false, d);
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
        // Drop the loose scraps that the cape leaves behind.
        for (int y = 18; y < 40; y++) for (int x = 1; x < 47; x++)
            {
                if (Math.Abs(x - 24) < 9 || image.GetPixel(x, y).A == 0) continue;
                int near = 0;
                for (int a = -1; a < 2; a++) for (int b = -1; b < 2; b++) if (image.GetPixel(x + a, y + b).A > 0) near++;
                if (near < 6) image.SetPixel(x, y, Colors.Transparent);
            }
        for (int x = 10; x < 39; x++) for (int y = 15; y < 17; y++)
                if (image.GetPixel(x, y).A > 0 && Math.Abs(x - 24) < 6) image.SetPixel(x, y, Color.FromHtml(y == 15 ? "f0c974" : "9a6a36"));
        if (d is 0 or 4) Shoulder(24);
        else { Shoulder(18); Shoulder(30); }
        void Shoulder(int middle)
        {
            for (int y = 0; y < 6; y++) for (int x = -4; x <= 4; x++)
                {
                    if (x * x * 6 + (y - 3) * (y - 3) * 10 > 100) continue;
                    bool rim = x * x * 6 + (y - 3) * (y - 3) * 10 > 62;
                    image.SetPixel(middle + x, 15 + y, Plate[rim ? 0 : x + y < 1 ? 4 : x + y < 4 ? 3 : 2]);
                }
        }
    }
    // Offsets are authored in sprite space. Keep a bent elbow in profile
    // and a high shoulder carry when the far wrist would disappear behind the cape.
    static Vector2I CarryGrip(int d, bool axe, bool running, int t, Vector2 freeHand)
    {
        float cycle = running ? t * Mathf.Tau / 24 : 0;
        int reach = running ? Mathf.RoundToInt(Mathf.Cos(cycle)) : 0;
        int lift = running ? Mathf.RoundToInt(Mathf.Sin(cycle * 2)) : 0;
        return d switch
        {
            0 => new((axe ? 39 : 35) + reach, (axe ? 26 : 22) + lift),
            1 when axe => new(20 + reach, 26 + lift),
            2 when !axe => new(16 + reach, 27 + lift),
            4 => new((axe ? 9 : 12) - reach, 22 + lift),
            5 when !axe => new(16 + reach, 23 + lift),
            6 when !axe => new(29, 16 + lift),
            5 => new(37 + reach, 16 + lift),
            6 => new(32 + reach, 20 + lift),
            7 => new(34 + reach, 20 + lift),
            _ => new(Mathf.RoundToInt(freeHand.X), Mathf.RoundToInt(freeHand.Y))
        };
    }

    public static Vector2 CuttingDirection(int facing, bool axe, bool running, int pose)
    {
        float pitch = running ? Mathf.Sin(pose * Mathf.Tau / 24 - .6f) * (axe ? .055f : .095f) : 0;
        if (!axe && facing is 0 or 4) pitch = pitch * .65f + (facing == 0 ? -.15f : .15f);
        if (!axe && facing == 2) pitch = .18f + .35f * pitch;
        if (!axe && facing == 5) pitch = -.17f + .45f * pitch;
        if (axe && facing == 0) pitch += .15f;
        return Vector2.Right.Rotated(facing * Mathf.Pi / 4 + pitch);
    }

    static Vector2 CarryAxis(int d, bool axe, bool running, int pose)
    {
        var edge = CuttingDirection(d, axe, running, pose);
        if (!axe) return edge;
        // In profile the haft rises and the bevel points out. For the
        // rear views a dedicated head below presents the cutting edge on top.
        return d switch { 0 => edge.Rotated(-Mathf.Pi / 2), 1 or >= 5 => edge, _ => edge.Rotated(Mathf.Pi / 2) };
    }

    static float Lean(float t) => -2.5f * Mathf.SmoothStep(0, .26f, t)
        + 6 * Mathf.SmoothStep(.26f, .49f, t) - 3.5f * Mathf.SmoothStep(.53f, .92f, t);

    readonly Dictionary<int, Image> strikes = new();
    public Image AttackStrip(Image[] idle, Image[] jog, int d)
    {
        if (strikes.TryGetValue(d, out var cached)) return cached;
        var result = Image.CreateEmpty(Width * 24, 54, false, Image.Format.Rgba8);
        for (int t = 0; t < 24; t++)
            result.BlitRect(Strike(idle, jog, d, false, t, t / 23f), new Rect2I(0, 0, Width, 54), new(t * Width, 0));
        return strikes[d] = result;
    }

    readonly Image action = Image.CreateEmpty(Width, 54, false, Image.Format.Rgba8);
    public Image Strike(Image[] idle, Image[] jog, int d, bool running, int pose, float progress)
    {
        if (IsSword) return SwordStrike(idle, jog, d, running, pose, progress);
        // Hold the loaded shoulder and the follow-through. An axe spends
        // longer loading and takes a shorter, heavier cut than a sword.
        float load = worn.Weapon is "axe" or "hammer" ? .34f : .24f;
        float finish = worn.Weapon is "axe" or "hammer" ? .58f : .55f;
        progress = progress < load ? .29f * Mathf.SmoothStep(0, load, progress)
            : progress < finish ? Mathf.Lerp(.30f, .60f, (progress - load) / (finish - load))
            : progress < .73f ? .61f : Mathf.Lerp(.62f, 1, (progress - .73f) / .27f);
        action.Fill(Colors.Transparent);
        // Turn the upper body into the backswing and through the follow-through.
        // Keep the moving gait continuous. At rest take a single bracing step.
        int twist = progress switch { < .14f => 0, < .39f => 1, < .53f => 0, < .76f => -1, _ => 0 };
        int shoulders = (d + twist + 8) % 8;
        bool step = !running && progress is > .32f and < .77f;
        int stride = running ? pose : Mathf.Clamp(Mathf.RoundToInt((progress - .32f) * 22), 0, 10);
        using var body = Image.CreateEmpty(48, 54, false, Image.Format.Rgba8);
        var legs = running || step ? jog[d] : idle[d];
        body.BlitRect(legs, new Rect2I((running || step ? stride : pose) * 48, 30, 48, 24), new(0, 30));
        var torso = running ? jog[shoulders] : idle[shoulders];
        float lean = Lean(progress);
        var shift = Vector2.Right.Rotated(d * Mathf.Pi / 4) * lean;
        int drop = Mathf.RoundToInt(Math.Abs(lean) * .65f);
        for (int y = 0; y < 30; y++)
        {
            int dx = Mathf.RoundToInt(shift.X * Mathf.Clamp((30 - y) / 12f, 0, 1));
            int sourceY = Math.Max(0, y - Mathf.RoundToInt(drop * Mathf.Clamp((30 - y) / 12f, 0, 1)));
            body.BlitRect(torso, new Rect2I(pose * 48, sourceY, 48, 1), new(dx, y));
        }
        Dress(body, d);
        DrawPose(action, body, d, running, pose, progress);
        Canvas.Forget(action);
        return action;
    }

    Image SwordStrike(Image[] idle, Image[] jog, int d, bool running, int pose, float progress)
    {
        action.Fill(Colors.Transparent);
        var poseKey = SwordPose.Sample(d, progress, Vector2.Zero, Vector2.Zero, 0);
        int shoulders = (d + 8 + Mathf.RoundToInt(poseKey.Turn)) % 8;
        var source = running ? jog : idle;
        using var body = Image.CreateEmpty(48, 54, false, Image.Format.Rgba8);
        // Keep boots on their original contact pixels. Transfer the weight
        // through knees and belt, then turn shoulders independently of the gaze.
        for (int y = 0; y < 54; y++)
        {
            float weight = 1 - Mathf.SmoothStep(21, 40, y);
            int dx = Mathf.RoundToInt(poseKey.Shift.X * weight);
            int sy = Math.Max(0, y - Mathf.RoundToInt(poseKey.Shift.Y * weight));
            int view = sy is >= 14 and < 29 ? shoulders : d;
            body.BlitRect(source[view], new Rect2I(pose * 48, sy, 48, 1), new(dx, y));
        }
        Dress(body, d);
        DrawPose(action, body, d, running, pose, progress);
        Canvas.Forget(action);
        return action;
    }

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

    void DrawPose(Image target, Image body, int d, bool running, int t, float progress = -1, int depth = 0)
    {
        int origin = target == action ? 8 : t * Width + 8;
        Vector2I At(Vector2 p) => new(Mathf.RoundToInt(p.X), Mathf.RoundToInt(p.Y));
        var hand = running ? new Hands(Grip(Right[d], t), Grip(Left[d], t)) : Rest[d];
        var grip = CarryGrip(d, worn.Weapon is "axe" or "hammer", running, t, hand.Weapon);
        var arm = At(hand.Shield);
        // A braced shield leads with the left forearm instead of dangling
        // from a free-running hand. Keep its boss directly over the fist.
        var brace = new Vector2(24, 24) + Vector2.Right.Rotated(d * Mathf.Pi / 4) * 5
            - Vector2.Down.Rotated(d * Mathf.Pi / 4) * 10;
        arm = At(brace.Lerp(hand.Shield, .22f));
        if (d == 0) arm = new Vector2I(34, arm.Y + 9);
        if (d == 4) arm = new Vector2I(17, arm.Y - 2);
        bool kite = (worn.Shield is "shield" or "rusty-shield") && worn.Weapon != "axe";
        if (kite) arm = KiteShield.Brace(d, arm);
        if (depth > 0)
        {
            var lead = Vector2.Right.Rotated(d * Mathf.Pi / 4);
            if (d != 3) arm += At(new Vector2(lead.X * 1.6f - lead.Y * 1.65f, lead.Y * .25f - 1.5f) * depth);
            grip += At(new Vector2(-lead.X, .7f) * depth);
            if (d == 3)
            {
                // Keep the rim below the chin and the sword hand outside the crest.
                arm = At(((Vector2)arm).Lerp(new Vector2(25, 24), depth / 3f));
                if (IsSword) grip.X -= depth * 2;
            }
        }
        bool swordSwing = progress >= 0 && IsSword;
        var key = swordSwing ? SwordPose.Sample(d, progress, grip, arm, CarryAxis(d, false, running, t).Angle()) : default;
        if (swordSwing)
        {
            grip = At(key.Fist);
            arm = kite ? At(((Vector2)arm).Lerp(key.Guard, d is 0 or 1 ? .20f : .38f) + key.Shift * .4f) : At(key.Guard);
        }
        else if (progress >= 0)
        {
            var forward = Vector2.Right.Rotated(d * Mathf.Pi / 4);
            arm += At(-forward * Lean(progress));
        }

        // Clear the free hand at the outside of the silhouette when its
        // replacement bends away. Retain the cloak and the belt underneath.
        if (worn.Weapon != "" || worn.Shield != "")
        {
            for (int y = 21; y <= 29; y++) for (int x = 8; x < 41; x++)
                {
                    if (x >= 18 && x <= 30) continue;
                    var pixel = body.GetPixel(x, y);
                    if (pixel.A == 0 || Wool(pixel)) continue;
                    var point = new Vector2(x, y);
                    if ((worn.Weapon != "" && point.DistanceSquaredTo(hand.Weapon) < 15) ||
                       (worn.Shield != "" && point.DistanceSquaredTo(hand.Shield) < 15))
                        body.SetPixel(x, y, Colors.Transparent);
                }
        }

        void Dot(int x, int y, string hex)
        {
            if ((uint)(x + 8) < Width && (uint)y < 54) target.SetPixel(origin + x, y, Color.FromHtml(hex));
        }
        // Draw the upper arm, cuff and palm as one chain. The grip is shared
        // by the weapon hilt and the closed fingers drawn over it.
        void Sleeve(bool right, Vector2I wrist)
        {
            var forward = Vector2.Right.Rotated(d * Mathf.Pi / 4);
            var outward = forward.Rotated(Mathf.Pi / 2) * (right ? 1 : -1);
            var shoulder = new Vector2(24, 18) + outward * 4;
            if (right && d is 5 or 6 or 7) shoulder = new Vector2(28, 18);
            if (swordSwing) shoulder = new Vector2(24, 18) + key.Shift + outward.Rotated(key.Turn * Mathf.Pi / 4) * 5;
            else if (progress >= 0) shoulder += forward * Lean(progress);
            shoulder += new Vector2(forward.X * .85f, 1) * depth;
            var elbow = shoulder.Lerp(wrist, .54f) + outward * 1.5f + new Vector2(0, 2);
            if (right && d is 0 or 4 && progress < 0) elbow = new Vector2(d == 0 ? 26 : 20, 26);
            if (right && d is 5 or 6 or 7 && progress < 0) elbow = new Vector2(33, 23);
            // Outline the entire bent arm first. Stamping outlined dots
            // in sequence erased the previous dot's fill along the forearm.
            void Segment(Vector2 from, Vector2 to, bool cuff, bool outline)
            {
                int steps = Math.Max(1, Mathf.CeilToInt(from.DistanceTo(to)));
                for (int i = 0; i <= steps; i++)
                {
                    var pt = At(from.Lerp(to, (float)i / steps));
                    int radius = outline ? 2 : 1;
                    for (int y = -radius; y <= radius; y++)
                        for (int x = -radius; x <= radius; x++)
                        {
                            if (x * x + y * y > 5) continue;
                            bool lit = Math.Abs(to.Y - from.Y) > Math.Abs(to.X - from.X) ? x < 0 : y < 0;
                            string shade = outline ? "201724" :
                                cuff ? lit ? "c98443" : "804027" :
                                lit ? "805037" : "492935";
                            // The mantle covers the upper sleeve. Keep the forearm
                            // free to cross it when the hand rises for a strike.
                            int px = pt.X + x, py = pt.Y + y;
                            if (!cuff && py <= 21 && (uint)px < 48 && py >= 0)
                            {
                                var cloth = body.GetPixel(px, py);
                                bool cloak = Wool(cloth);
                                bool tunic = cloth.G > cloth.R * 1.5f && cloth.B >= cloth.G;
                                if (cloth.A > 0 && (cloak || tunic)) continue;
                            }
                            Dot(px, py, shade);
                        }
                }
            }
            Segment(shoulder, elbow, false, true);
            Segment(elbow, wrist, true, true);
            Segment(shoulder, elbow, false, false);
            Segment(elbow, wrist, true, false);
        }
        void Weapon()
        {
            if (worn.Weapon == "") return;

            bool axe = worn.Weapon is "axe" or "hammer" or "crescent" or "maul";
            Vector2 axis = CarryAxis(d, axe, running, t);
            if (swordSwing)
            {
                axis = Vector2.Right.Rotated(key.Angle);
                float frame = progress * 23;
                if (frame > 8 && frame < 15)
                {
                    // Trace the actual tip path, including the moving wrist.
                    for (int i = 0; i < 48; i++)
                    {
                        float when = Mathf.Max(8, frame - i / 16f) / 23;
                        var past = SwordPose.Sample(d, when, Vector2.Zero, Vector2.Zero, 0);
                        var ray = Vector2.Right.Rotated(past.Angle);
                        int end = 17 - Mathf.RoundToInt(3 * ray.Y * ray.Y);
                        for (int r = end - 4 + i / 10; r <= end; r++)
                        {
                            var point = At(past.Fist + ray * r);
                            Dot(point.X, point.Y, worn.Weapon == "rusty-sword"
                                ? (r == end ? "f1dbb5" : i < 26 ? "cf9665" : "945440")
                                : r == end ? "fff7ce" : i < 26 ? "d3edf2" : "85acc3");
                        }
                    }
                }
            }
            else if (progress >= 0)
            {
                // Wind up for 30%, cut for 30%, then ease back to the live carry pose.
                float weight = Mathf.SmoothStep(0, .30f, progress) * (1 - Mathf.SmoothStep(.60f, 1, progress));
                float cut = Mathf.Clamp((progress - .30f) / .30f, 0, 1);
                const float sign = -1;
                float heading = d * Mathf.Pi / 4;
                float span = axe ? .98f : 1.38f;
                float sweep = heading + sign * Mathf.Lerp(-span, span, cut);
                axis = Vector2.Right.Rotated(Mathf.LerpAngle(axis.Angle(), sweep, weight));
                Vector2 center = new(24, 26);
                var wrist = center + axis * 8 + Vector2.Right.Rotated(heading) * Lean(progress);
                grip = At(((Vector2)grip).Lerp(wrist, weight));
                // Taper the trail toward the previous blade position.
                if (cut > 0 && cut < 1)
                {
                    for (int i = 0; i < 48; i++)
                    {
                        var ray = Vector2.Right.Rotated(sweep - sign * i * .022f);
                        int tip = axe ? 23 : Mathf.RoundToInt(25 - 3 * ray.Y * ray.Y);
                        for (int radius = tip - 3 + i / 12; radius <= tip; radius++)
                        {
                            var point = At(center + Vector2.Right.Rotated(heading) * Lean(progress) + ray * radius);
                            Dot(point.X, point.Y, radius == tip ? "ffedb2" : i < 25 ? "fffce4" : "9db5ce");
                        }
                    }
                }
            }
            Sleeve(true, grip);
            Vector2 across = new(-axis.Y, axis.X);
            // Project depth into the street plane. The near edge is lit from
            // above-left in world space, including after a half-turn.
            float depth = Math.Abs(axis.Y);
            float lengthScale = axe ? 1 - .09f * depth : 1 - .23f * depth * depth;
            int lightSide = across.X + across.Y < 0 ? 1 : -1;
            // Sample every destination pixel so diagonal edges stay solid.
            for (int y = -20; y <= 20; y++)
                for (int x = -20; x <= 20; x++)
                {
                    Vector2 delta = new(x, y);
                    float distance = delta.Dot(axis);
                    int along = Mathf.RoundToInt(distance > 4 ? 4 + (distance - 4) / lengthScale : distance);
                    int cross = Mathf.RoundToInt(delta.Dot(across));
                    int edge = Math.Abs(cross);
                    string color = null;
                    if (along is >= -5 and <= 4 && edge <= 2)
                        color = edge == 2 || along == -5 ? "191425" : along == -4 ? "ffc665" : cross < 0 ? "aa583a" : "633030";
                    if (axe)
                    {
                        if (along is >= 2 and <= 16 && edge <= 1)
                            color = edge == 1 ? "2c1920" : along is 3 or 5 or 9 ? "e9a44d" : "b55c30";
                        bool carry = progress < .18f || progress > .83f;
                        if (worn.Weapon=="hammer") color=ItemIcons.Hammer(along,cross) ?? color;
                        else if (carry && d == 1) color = AxeHead.Southeast(along, cross) ?? color;
                        else if (carry && d >= 5) color = AxeHead.Rear(along, cross) ?? color;
                        else color = AxeHead.Pixel(along, carry && d == 0 ? cross : -cross) ?? color;
                    }
                    else
                    {
                        int radius = along >= 18 ? 0 : along >= 16 ? 1 : along >= 12 ? 2 : 3;
                        int bevel = cross * lightSide;
                        if (along is >= 4 and <= 18 && edge <= radius)
                            color = edge == radius ? "171727" : bevel > 0 ? "ecffff" : bevel == 0 ?
                                (along >= 13 ? "f6ffff" : "91bbce") : bevel == -1 ? "4e6b8f" : "7195ab";
                        if (along is >= 2 and <= 5 && edge <= 5)
                            color = edge == 5 || along is 2 or 5 ? "24172a" : along == 4 ? "ffdf83" : "b97135";
                        if (along is 3 or 4 && edge <= 1) color = along == 4 ? "9affee" : "167693";
                    }
                    string blade = worn.Weapon switch { "winter"=>"95dfff", "saber"=>"8ffff0", "rapier"=>"fff1bd",
                        "thornlash"=>"82d275", "briar"=>"a8dc8c", "fang"=>"c7f3ed", "sting"=>"b9db58", "starfall"=>"c4adff",
                        "dawnbringer"=>"ffe178", "crescent"=>"ffb37c", "trident"=>"55dcf3", "maul"=>"c9d8e0", _=>"d7eef5" };
                    if (along is >= 15 and <= 18 && edge <= 2 && worn.Weapon is "winter" or "saber" or "rapier" or "thornlash" or "briar" or "fang" or "sting" or "dawnbringer")
                        color = edge==0?blade:edge==1?"211622":color;
                    if (worn.Weapon == "trident" && along is 16 or 17 && edge <= 3) color=edge==2?"211622":blade;
                    if (worn.Weapon == "starfall" && along is 14 or 15 && edge <= 4) color=edge==4?"211622":blade;
                    if (worn.Weapon == "crescent" && along is 13 or 14 && edge <= 3) color=edge==3?"211622":blade;
                    if (worn.Weapon == "maul" && along is >= 11 and <= 17 && edge <= 4) color=edge==4?"211622":along==14?"ff9744":blade;
                    if (color != null && worn.Weapon == "rusty-sword" && along >= 2)
                        color = RustyGear.Blade(along, cross, lightSide);
                    if (along is 0 or 1 && edge <= 1) color = along == 1 ? "ed9956" : "8f4125";
                    if (color != null) Dot(grip.X + x, grip.Y + y, color);
                }
            GripArt.Paint(grip, axis, Dot);
        }
        void Shield()
        {
            if (worn.Shield == "") return;
            if (kite)
            {
                KiteShield.Paint(d, arm, key.Turn, Dot, worn.Shield == "rusty-shield");
                return;
            }
            Sleeve(false, arm);
            bool round = worn.Shield == "buckler";
            bool great = worn.Shield == "greatshield";
            int w = great ? d is 2 or 6 ? 11:9 : d switch { 0 or 4 => 4, 2 or 6 => 8, _ => 6 };
            int guardView = swordSwing ? (d + 8 + Mathf.RoundToInt(key.Turn)) % 8 : d;
            bool back = worn.Weapon != "axe" && guardView is 5 or 6 or 7;
            if (swordSwing) w = Mathf.Clamp(Mathf.RoundToInt(4 + 4 * Math.Abs(Mathf.Sin((d + key.Turn) * Mathf.Pi / 4))) - (round ? 1 : 0), 3, 8);
            int h = great ? 12 : round ? 6 : 9;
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
                    if(worn.Shield=="sunmirror" && edge>=2)c=x<0?"fff4a7":y%2==0?"a5f5ef":"4ea4bd";
                    if(worn.Shield=="greatshield" && edge>=2 && crest<=4)c=crest==4?"22384a":crest==3?"dae7e9":"8299a7";
                    Dot(cx + x - tilt * y / 5, arm.Y + y, c);
                }
            }
            if(worn.Shield=="sunmirror") { Dot(cx,arm.Y-5,"ffffff"); Dot(cx+2,arm.Y-3,"fff5ae"); Dot(cx-2,arm.Y+2,"dbffff"); }
        }
        bool bladeBehind = progress is > .12f and < .88f ? d is 5 or 6 or 7 : d == 4 || d is 5 or 6 && IsSword;
        bool shieldBehind = d is 0 or 6 or 7;
        if (swordSwing && progress is > .13f and < .83f)
        {
            bladeBehind = grip.Y < 20 && d is 4 or 5 or 6 or 7;
            shieldBehind = arm.Y < 20 || d is 0 or 6 or 7;
        }
        // The left forearm stays on its anatomical side for the whole cut.
        // Let the sword pass in front of a braced shield on the forward stroke.
        if (kite)
        {
            shieldBehind = d is 0 or 1 or 6 or 7;
            if (shieldBehind) Sleeve(false, arm);
        }
        if (bladeBehind) Weapon();
        if (shieldBehind) Shield();
        target.BlendRect(body, new Rect2I(0, 0, 48, 54), new(origin, 0));
        bool shieldInFront = !kite || (d == 3 && depth > 0);
        if (kite && !shieldBehind) Sleeve(false, arm);
        if (!shieldBehind && !shieldInFront) Shield();
        if (!bladeBehind) Weapon();
        if (!shieldBehind && shieldInFront) Shield();
        // Pass the high northwest carry behind the hair, leaving the fist
        // and lower guard visible over the shoulder.
        if (d == 5 && worn.Weapon is "axe" or "hammer" && progress < 0) target.BlendRect(body, new Rect2I(10, 0, 17, 15), new(origin + 10, 0));
    }
}
