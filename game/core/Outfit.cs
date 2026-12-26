using Godot;
using System;
using System.Collections.Generic;
using Vector2=Point2;
using Vector3=Point3;

/// <summary>Dress the original strips at their native scale. Rebuild only on gear changes.</summary>
[Ready]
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
        Compose(run, gear, idle, jog, clock, false);
        return Publish();
    }
    /// <summary>A finished picture without its empty edges.</summary>
    /// <param name="Crop">The part of the sheet that holds the picture.</param>
    /// <param name="At">Where that part lies in the full Width x Height cell.</param>
    public readonly record struct Look(Canvas.Sheet Sheet, Rect2I Crop, Vector2I At);
    /// <summary>The same picture as plain pixels. Nothing goes through the engine, so this is the way to draw each frame.</summary>
    public Look Stance(StreetRun run, Inventory gear, Image[] idle, Image[] jog, float clock) => Compose(run, gear, idle, jog, clock, true);

    // Poses without a blow come back every few seconds, so they are kept until the gear changes.
    // The key holds everything else that shows: direction, gait, frame, guard, side step and the state of the weapon itself.
    readonly Dictionary<(int Facing, bool Running, int Frame, int Brace, int Travel, int Weapon), Look> carried = new();
    const int Kept = 400;
    Image[] posed;
    Look Compose(StreetRun run, Inventory gear, Image[] idle, Image[] jog, float clock, bool keep)
    {
        Wear(gear);
        string weapon = worn.Weapon;
        var act = Acting(run, weapon);
        bool striking = !act.Idle;
        int d = act.Do switch { Act.Kind.Swing => run.SwingFacing, Act.Kind.Carry => run.Facing, _ => run.SpecialFacing };
        int pose = run.Moving ? (int)Math.Round(run.Travel / 1.5f) % 24 : (int)(clock * 12) % 48;
        int brace = striking || worn.Shield == "" ? 0 : Mathf.RoundToInt(run.BraceAmount * 3);
        if (striking) { Attack(idle, jog, d, run.Moving, pose, act); return Whole(); }
        int travel = run.Moving && (brace > 0 || run.Mark != null) && run.TravelDirection != d ? run.TravelDirection : -1;
        // The heat of the maul runs through many colours.
        keep &= weapon != "maul" || HeldArt.Heat < 1;
        if (posed != idle) { carried.Clear(); posed = idle; }
        int state = weapon switch { "rusty-sword" => HeldArt.Notches, "trident" => HeldArt.Tide ? 1 : 0, "dawnbringer" => HeldArt.Light, _ => 0 };
        var key = (d, run.Moving, pose, brace, travel, state);
        if (keep && carried.TryGetValue(key, out var look)) return look;
        if (travel >= 0) Sidestep(jog, d, travel, pose, brace);
        else Stand(Canvas.Read(run.Moving ? jog[d] : idle[d]), d, run.Moving, pose, brace);
        look = Whole();
        if (!keep) return look;
        if (carried.Count >= Kept) carried.Clear();
        int wide = look.Crop.Size.X, high = look.Crop.Size.Y;
        var small = new uint[wide * high];
        for (int y = 0; y < high; y++) Array.Copy(shown, (look.At.Y + y) * Width + look.At.X, small, y * wide, wide);
        return carried[key] = new(new(small, wide, high), new(0, 0, wide, high), look.At);
    }
    // The picture that was just finished, cut to the pixels that it touched.
    Look Whole()
    {
        int left = Width, right = -1, top = Height, bottom = -1;
        for (int y = 0; y < Height; y++)
        {
            if (last[y] < 0) continue;
            left = Math.Min(left, first[y]); right = Math.Max(right, last[y]);
            top = Math.Min(top, y); bottom = y;
        }
        var crop = new Rect2I(left, top, right - left + 1, bottom - top + 1);
        return new(picture, crop, crop.Position);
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
        Array.Clear(leads);
        carried.Clear();
    }

    void Stand(Canvas.Sheet source, int facing, bool running, int pose, int brace)
    {
        Array.Clear(body);
        for (int y = 0; y < 54; y++) Row(source, pose * 48, y, 48, 0, y);
        Dress(facing);
        if (brace > 0) Hunker(facing, brace);
        DrawPose(facing, running, pose, Act.Carry, brace);
    }

    /// <summary>Every pose of a walk or a rest side by side, for reviews and checks.</summary>
    public Image Strip(Image original, Inventory gear, int facing, bool running, int brace = 0)
    {
        Wear(gear);
        if (strips.TryGetValue((facing, running, brace), out var cached)) return cached;
        var source = Canvas.Read(original);
        int count = source.Width / 48;
        var result = new uint[count * Width * Height];
        for (int t = 0; t < count; t++) { Stand(source, facing, running, t, brace); Cell(result, count, t); }
        return strips[(facing, running, brace)] = Canvas.Finish(new(result, count * Width, Height));
    }
    // Add the finished picture to an empty strip.
    void Cell(uint[] strip, int count, int t)
    {
        for (int y = 0; y < Height; y++) for (int x = 0; x < Width; x++)
            {
                uint p = shown[y * Width + x];
                if (p >> 24 != 0) strip[(y * count + t) * Width + x] = p;
            }
    }

    // Use the traveling legs below the belt, keeping shoulders, gaze and gear on guard.
    // For a retreat, step backward through the nearer forward-facing foot contacts.
    public Image GuardStep(Image[] jog, int facing, int travel, int pose, int depth)
    {
        Sidestep(jog, facing, travel, pose, depth);
        return Publish();
    }
    void Sidestep(Image[] jog, int facing, int travel, int pose, int depth)
    {
        bool backwards = (travel - facing + 8) % 8 is 3 or 4 or 5;
        int legs = backwards ? (travel + 4) % 8 : travel;
        int stride = backwards ? (24 - pose) % 24 : pose;
        Array.Clear(body);
        Canvas.Sheet above = Canvas.Read(jog[facing]), below = Canvas.Read(jog[legs]);
        for (int y = 0; y < 54; y++) Row(y < 33 ? above : below, (y < 33 ? pose : stride) * 48, y, 48, 0, y);
        Dress(facing);
        if (depth > 0) Hunker(facing, depth);
        DrawPose(facing, true, pose, Act.Carry, depth);
    }

    /// <summary>Face the viewer with both palms up under a find. Weapon and shield are put away.</summary>
    /// <param name="lift">0 with the hands at the chest, 1 with the arms straight.</param>
    public Look Raise(Image[] idle, int pose, float lift)
    {
        const int south = 2;
        Array.Clear(body);
        var source = Canvas.Read(idle[south]);
        for (int y = 0; y < 54; y++) Row(source, pose * 48, y, 48, 0, y);
        Dress(south);
        var hanging = Rest[south];
        for (int y = 19; y <= 32; y++) for (int x = 8; x < 41; x++)
            {
                // Both hands leave the hips, so clear them there.
                uint pixel = body[y * 48 + x];
                var point = new Vector2(x, y);
                if (x is >= 19 and <= 28 || pixel >> 24 == 0 || Wool(pixel)) continue;
                if (point.DistanceSquaredTo(hanging.Weapon) < 20 || point.DistanceSquaredTo(hanging.Shield) < 20)
                    body[y * 48 + x] = Clear;
            }
        front.Empty(); back.Empty();
        void Dot(int x, int y, string hex) => front.Put(x, y, Set(Raw(hex)));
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
        Finish();
        return Whole();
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
    // The undressed and then dressed traveller, 48 x 54, and the finished picture around it.
    readonly uint[] body = new uint[48 * 54], spare = new uint[48 * 54];
    readonly uint[] shown = new uint[Width * Height];
    readonly Canvas.Sheet picture;
    readonly Image action = Image.CreateEmpty(Width, Height, false, Image.Format.Rgba8);
    public Outfit()
    {
        picture = new(shown, Width, Height);
        Array.Fill(shown, Clear); Array.Fill(last, -1);
    }
    // Reviews and other pages want an engine picture. It shares the pixels, so reading it stays free.
    Image Publish()
    {
        Canvas.Finish(action, picture);
        return action;
    }

    // What the engine leaves in place of a cleared pixel.
    const uint Clear = 0xffffff;
    /// <summary>A hex colour as one pixel, exactly as written.</summary>
    static uint Raw(string hex)
    {
        int Digit(char c) => c <= '9' ? c - '0' : (c | 32) - 'a' + 10;
        return (uint)(Digit(hex[0]) << 4 | Digit(hex[1]) | Digit(hex[2]) << 12 | Digit(hex[3]) << 8 | Digit(hex[4]) << 20 | Digit(hex[5]) << 16) | 0xff000000;
    }
    static readonly float[] unit = Array.ConvertAll(Numbers(), i => i / 255f);
    // The engine stores a colour through doubles and cuts off the rest, which darkens many bytes by one. That is part of the pictures.
    static readonly uint[] cuts = Array.ConvertAll(Numbers(), i => (uint)(i / 255f * 255.0));
    static int[] Numbers()
    {
        var all = new int[256];
        for (int i = 0; i < 256; i++) all[i] = i;
        return all;
    }
    /// <summary>The pixel that the engine keeps after this colour is set.</summary>
    static uint Set(uint raw) => cuts[raw & 255] | cuts[raw >> 8 & 255] << 8 | cuts[raw >> 16 & 255] << 16 | cuts[raw >> 24] << 24;
    // The first byte that is brighter than a limit.
    static int Above(float limit)
    {
        int i = 0;
        while (i < 256 && i / 255f <= limit) i++;
        return i;
    }
    static readonly int Bright = Above(.68f), Mid = Above(.42f), Dim = Above(.27f), Dusky = Array.FindLastIndex(unit, v => v < .23f), Skin = Above(.7f), Cuff = Above(.78f);

    // One row of a strip into the body. Anything outside either picture is left alone.
    void Row(Canvas.Sheet from, int sx, int sy, int wide, int x, int y)
    {
        int trim = Math.Max(0, -x);
        sx += trim; x += trim; wide -= trim;
        wide = Math.Min(wide, Math.Min(48 - x, from.Width - sx));
        if (wide > 0 && sy < from.Height) Array.Copy(from.Pixels, sy * from.Width + sx, body, y * 48 + x, wide);
    }

    // Standing, running, guarding and striking all wear the same clothes.
    void Dress(int d)
    {
        if (worn.Clothing == "armor") ChangeArmor(d);
        else if (worn.Clothing == "adventurer") DyeCloak();
        else if (worn.Clothing != "cloak") ChangeCoat(worn.Clothing == "tunic", d);
    }
    static readonly uint[] midnight = Array.ConvertAll("16203f 21386f 3560a8 6c9de0 ffe08a".Split(' '), Raw), midnightSet = Array.ConvertAll(midnight, Set);
    // The red of the cloak: far more red than green, and some blue. One limit for each green.
    static readonly int[] redAbove = Array.ConvertAll(unit, g => Above(g * 2.35f)), blueAbove = Array.ConvertAll(unit, g => Above(g * .65f));
    static bool Red(uint p)
    {
        uint g = p >> 8 & 255;
        return (p & 255) >= redAbove[g] && (p >> 16 & 255) >= blueAbove[g];
    }
    static bool Wool(uint p) => Red(p) || p == midnight[0] || p == midnight[1] || p == midnight[2] || p == midnight[3] || p == midnight[4];
    // The cloak keeps its folds in dark blue. Seven stitched stars follow it.
    void DyeCloak()
    {
        for (int y = 9; y < 46; y++) for (int x = 0; x < 48; x++)
            {
                uint c = body[y * 48 + x];
                if (c >> 24 == 0 || !Red(c)) continue;
                int r = (int)(c & 255), tone = r >= Bright ? 3 : r >= Mid ? 2 : r >= Dim ? 1 : 0;
                bool star = tone > 0 && y > 17 && (x * 5 + y * 3) % 19 == 0;
                body[y * 48 + x] = midnightSet[star ? 4 : tone];
            }
    }
    static readonly uint[] tunicTones = Array.ConvertAll("214050 357b7b 65bdb0".Split(' '), h => Set(Raw(h))), coatTones = Array.ConvertAll("41293a 73482f b17749".Split(' '), h => Set(Raw(h)));
    void ChangeCoat(bool tunic, int d)
    {
        // Cut the trailing red cloak back to the jacket and keep the collar.
        int trail = d is 3 or 4 or 5 ? 1 : -1;
        var tones = tunic ? tunicTones : coatTones;
        for (int y = 9; y < 40; y++) for (int x = 0; x < 48; x++)
            {
                uint c = body[y * 48 + x];
                if (c >> 24 == 0) continue;
                int r = (int)(c & 255);
                bool red = Red(c);
                bool tail = d is 0 or 1 or 3 or 4 or 5 or 7 && (x - 24) * trail > 7 && y >= 17 && y < 35;
                if (tail && (red || r <= Dusky || (x - 24) * trail > 11)) { body[y * 48 + x] = Clear; continue; }
                if (red) body[y * 48 + x] = tones[r >= Bright ? 2 : r >= Mid ? 1 : 0];
            }
    }
    // Fitted plate over the jacket, with round shoulders and a gold gorget.
    static readonly uint[] Plate = Array.ConvertAll("1f2536 3f5068 6d8799 a5bfc8 e8f4ef".Split(' '), h => Set(Raw(h)));
    static readonly uint Gorget = Set(Raw("f0c974")), GorgetShade = Set(Raw("9a6a36"));
    void ChangeArmor(int d)
    {
        // No cape hangs beside the plate.
        for (int y = 18; y < 46; y++) for (int x = 0; x < 48; x++)
                if (Math.Abs(x - 24) > 8 && Wool(body[y * 48 + x])) body[y * 48 + x] = Clear;
        ChangeCoat(false, d);
        for (int y = 15; y < 35; y++) for (int x = 10; x < 39; x++)
            {
                uint p = body[y * 48 + x];
                float r = unit[p & 255], g = unit[p >> 8 & 255], b = unit[p >> 16 & 255];
                // Skin and the bright cuffs stay. Leather and wool turn to steel.
                if (p >> 24 == 0 || (p & 255) >= Cuff && Math.Abs(x - 24) > 5 && r > b * 1.4f || r < b * 1.12f && r < .2f) continue;
                float light = r * .5f + g * .35f + b * .15f;
                int tone = light > .42f ? 4 : light > .31f ? 3 : light > .2f ? 2 : light > .13f ? 1 : 0;
                // Light falls from the left. Bands of plate overlap at the waist.
                if (x < 22 && tone is > 0 and < 4) tone++;
                if (y is 24 or 28 && tone > 1) tone -= 2;
                body[y * 48 + x] = Plate[tone];
            }
        // Drop the loose scraps that the cape leaves behind.
        for (int y = 18; y < 40; y++) for (int x = 1; x < 47; x++)
            {
                if (Math.Abs(x - 24) < 9 || body[y * 48 + x] >> 24 == 0) continue;
                int near = 0;
                for (int a = -1; a < 2; a++) for (int b = -1; b < 2; b++) if (body[(y + b) * 48 + x + a] >> 24 != 0) near++;
                if (near < 6) body[y * 48 + x] = Clear;
            }
        for (int x = 19; x < 30; x++) for (int y = 15; y < 17; y++)
                if (body[y * 48 + x] >> 24 != 0) body[y * 48 + x] = y == 15 ? Gorget : GorgetShade;
        if (d is 0 or 4) Shoulder(24);
        else { Shoulder(18); Shoulder(30); }
        void Shoulder(int middle)
        {
            for (int y = 0; y < 6; y++) for (int x = -4; x <= 4; x++)
                {
                    if (x * x * 6 + (y - 3) * (y - 3) * 10 > 100) continue;
                    bool rim = x * x * 6 + (y - 3) * (y - 3) * 10 > 62;
                    body[(15 + y) * 48 + middle + x] = Plate[rim ? 0 : x + y < 1 ? 4 : x + y < 4 ? 3 : 2];
                }
        }
    }
    readonly Dictionary<int, Image> strikes = new();
    /// <summary>The standing swing in 24 frames, for reviews and checks.</summary>
    public Image AttackStrip(Image[] idle, Image[] jog, int d)
    {
        if (strikes.TryGetValue(d, out var cached)) return cached;
        var result = new uint[Width * 24 * Height];
        for (int t = 0; t < 24; t++)
        {
            Attack(idle, jog, d, false, t, new Act(Act.Kind.Swing, t / 23f));
            for (int y = 0; y < Height; y++) Array.Copy(shown, y * Width, result, (y * 24 + t) * Width, Width);
        }
        return strikes[d] = Canvas.Finish(new(result, Width * 24, Height));
    }

    public Image Strike(Image[] idle, Image[] jog, int d, bool running, int pose, float progress)
    {
        Attack(idle, jog, d, running, pose, new Act(Act.Kind.Swing, progress));
        return Publish();
    }

    // How much of the lean each row of the body takes: all of it at the shoulders, none in the boots.
    static readonly float[] weights = Array.ConvertAll(Numbers()[..54], y => 1 - Mathf.SmoothStep(21, 40, y));
    void Attack(Image[] idle, Image[] jog, int d, bool running, int pose, Act act)
    {
        var hold = WeaponRig.Sample(worn.Weapon, d, act, running, 0, Vector2.Zero);
        // A full spin turns the whole body. The feet cross under it.
        int view = Mathf.PosMod(d + Mathf.RoundToInt(WeaponRig.Spin(worn.Weapon, act) / (Mathf.Pi / 4)), 8);
        // From behind the cloak hides the shoulders, and swapping it would tear the cloth.
        int shoulders = view is 5 or 6 or 7 ? view : Mathf.PosMod(view + Mathf.RoundToInt(hold.Turn), 8);
        float heading = d * Mathf.Pi / 4;
        var shift = new Vector2(Mathf.Cos(heading) * hold.Lean, Mathf.Sin(heading) * hold.Lean * .5f);
        if (hold.Lean > 0) shift.Y += hold.Lean * .4f;
        var source = running ? jog : idle;
        Canvas.Sheet still = Canvas.Read(source[view]), turned = shoulders == view ? still : Canvas.Read(source[shoulders]);
        Array.Clear(body);
        // Keep boots on their original contact pixels. Transfer the weight
        // through knees and belt, then turn shoulders independently of the gaze.
        for (int y = 0; y < 54; y++)
        {
            float weight = weights[y];
            int dx = Mathf.RoundToInt(shift.X * weight), drop = Mathf.RoundToInt(shift.Y * weight);
            int sy = Mathf.Clamp(y - drop, 0, 53);
            if (y - drop < 0) continue;
            Row(still, pose * 48, sy, 48, dx, y);
            // Only the chest turns. The cape keeps hanging on its own side.
            if (shoulders != view && sy is >= 14 and < 29) Row(turned, pose * 48 + 17, sy, 14, 17 + dx, y);
        }
        Dress(view);
        DrawPose(d, running, pose, act, 0);
    }

    // The knees absorb the drop. Preserve every boot contact in the original stride.
    void Hunker(int facing, int depth)
    {
        Array.Copy(body, spare, body.Length);
        Array.Fill(body, Clear);
        float forward = Mathf.Cos(facing * Mathf.Pi / 4);
        for (int y = 0; y < 54; y++)
        {
            int drop = Mathf.RoundToInt(depth * (1 - Mathf.SmoothStep(29, 41, y)));
            int lean = Mathf.RoundToInt(forward * depth * (1 - Mathf.SmoothStep(16, 33, y)));
            int knee = Mathf.RoundToInt(forward * depth * .65f * Mathf.Clamp(1 - Math.Abs(y - 35) / 5f, 0, 1));
            int x = lean + knee, from = Math.Max(0, -x), to = Math.Max(0, x);
            if (y >= drop) Array.Copy(spare, (y - drop) * 48 + from, body, y * 48 + to, 48 - from - to);
        }
    }

    /// <summary>Pixels in front of the body or behind it.</summary>
    /// <remarks>Every row knows its first and last touched pixel, so nothing walks over the empty rest.</remarks>
    sealed class Layer
    {
        // Zero is empty. A faint pixel has a 1 in the top byte, and its strength stands in the second array.
        public readonly uint[] Pixels = new uint[Width * Height];
        public readonly float[] Strength = new float[Width * Height];
        public readonly int[] First = new int[Height], Last = new int[Height];
        public Layer() { Array.Fill(First, Width); Array.Fill(Last, -1); }
        public void Empty()
        {
            for (int y = 0; y < Height; y++)
            {
                if (Last[y] < 0) continue;
                Array.Clear(Pixels, y * Width + First[y], Last[y] - First[y] + 1);
                First[y] = Width; Last[y] = -1;
            }
        }
        /// <summary>A solid pixel, ready to store.</summary>
        public void Put(int x, int y, uint ink)
        {
            x += Margin; y += Top;
            if ((uint)x >= Width || (uint)y >= Height) return;
            Pixels[y * Width + x] = ink;
            if (x < First[y]) First[y] = x;
            if (x > Last[y]) Last[y] = x;
        }
        /// <summary>A faint pixel of a trail. It never weakens what is there.</summary>
        public void Glow(int x, int y, uint raw, float alpha)
        {
            x += Margin; y += Top;
            if ((uint)x >= Width || (uint)y >= Height) return;
            int i = y * Width + x;
            uint old = Pixels[i];
            if (old == 0 ? 0 >= alpha : old >> 24 == 255 || Strength[i] >= alpha) return;
            Pixels[i] = raw & 0xffffff | 1u << 24;
            Strength[i] = alpha;
            if (x < First[y]) First[y] = x;
            if (x > Last[y]) Last[y] = x;
        }
    }
    readonly Layer front = new(), back = new();
    void Put(int x, int y, bool behind, uint ink) => (behind ? back : front).Put(x, y, ink);
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    void Glow(int x, int y, bool behind, uint raw, float alpha)
    {
        if (alpha < 1) (behind ? back : front).Glow(x, y, raw, alpha);
        else (behind ? back : front).Put(x, y, Set(raw));
    }

    // Lay what is behind the body, the body, and what is in front of it over the picture.
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    void Lay(Layer layer)
    {
        for (int y = 0; y < Height; y++) for (int i = y * Width + layer.First[y], end = y * Width + layer.Last[y]; i <= end; i++)
            {
                uint p = layer.Pixels[i];
                if (p >> 24 == 255) { shown[i] = p; continue; }
                if (p == 0) continue;
                uint under = shown[i];
                var ink = Tinted(p, layer.Strength[i]);
                if (under >> 24 != 0) { var ground = Canvas.Unpack(under); ink = ground.Lerp(new Color(ink, ground.A), ink.A); }
                shown[i] = Canvas.Stored(ink);
            }
        static Color Tinted(uint p, float alpha) => new(unit[p & 255], unit[p >> 8 & 255], unit[p >> 16 & 255], alpha);
    }
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    void Lay()
    {
        for (int y = 0; y < 54; y++)
        {
            var from = body.AsSpan(y * 48, 48);
            var to = shown.AsSpan((Top + y) * Width + Margin, 48);
            for (int x = 0; x < 48; x++)
            {
                uint p = from[x];
                if (p >> 24 == 255) to[x] = Set(p);
                else if (p >> 24 != 0) to[x] = Canvas.Stored(Canvas.Unpack(to[x]).Blend(Canvas.Unpack(p)));
            }
        }
    }

    static readonly uint inkSet = Set(Raw(HeldArt.Ink)), steelLit = Set(Raw("a5bfc8")), steelDark = Set(Raw("5a7086")), cuffLit = Set(Raw("c98443")), cuffDark = Set(Raw("804027")),
        clothLit = Set(Raw("805037")), clothDark = Set(Raw("54303a"));
    static Vector2I At(Vector2 p) => new(Mathf.RoundToInt(p.X), Mathf.RoundToInt(p.Y));

    void DrawPose(int d, bool running, int t, Act act, int depth)
    {
        front.Empty(); back.Empty();
        var hand = running ? new Hands(Grip(Right[d], t), Grip(Left[d], t)) : Rest[d];
        var lead = Vector2.Right.Rotated(d * Mathf.Pi / 4);
        var posture = Posture(d);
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

        if (weapon != "") FreeHand(hand.Weapon);
        if (worn.Shield != "" || hold.Both && weapon != "") FreeHand(hand.Shield);

        // The left forearm stays on its anatomical side for the whole cut.
        bool shielded = worn.Shield != "";
        bool shieldBehind = kite ? d is 0 or 1 or 6 or 7 : d is 0 or 6 or 7;
        // A braced shield covers the sword hand from the southwest. A round one always rides in front.
        bool shieldOver = !kite || d == 3 && depth > 0;
        void ShieldLayer(bool behind)
        {
            Sleeve(false, arm, 0, heading, posture, behind);
            DrawShield(d, arm, hold.Turn, act.Idle, behind);
        }
        if (shielded && (kite || shieldBehind) && !(shieldOver && !shieldBehind)) ShieldLayer(shieldBehind);
        if (weapon != "")
        {
            if (!act.Idle) Trail(d, act, running, phase, posture);
            // The far arm goes first, then the weapon, then the fists that hold it.
            bool leftNear = hold.Left.Z > hold.Right.Z;
            if (hold.Both && !leftNear) Sleeve(false, hold.Other, hold.Left.Z, heading, posture);
            Sleeve(true, hold.Grip, hold.Right.Z, heading, posture);
            if (hold.Both && leftNear) Sleeve(false, hold.Other, hold.Left.Z, heading, posture);
            if (WeaponRig.Bow(weapon)) DrawBow(hold, act, heading, posture);
            else if (WeaponRig.Whip(weapon)) DrawWhip(hold, d, act, running, phase, posture);
            else DrawBlade(hold, d, act);
            Fist(hold.Grip, hold.Right.Z < -1);
            if (hold.Both) Fist(hold.Other, hold.Left.Z < -1);
        }
        if (shielded && shieldOver && !shieldBehind) ShieldLayer(false);

        Finish();
    }

    // The touched part of each row of the picture.
    readonly int[] first = new int[Height], last = new int[Height];
    void Finish()
    {
        for (int y = 0; y < Height; y++)
        {
            if (last[y] >= 0) Array.Fill(shown, Clear, y * Width + first[y], last[y] - first[y] + 1);
            bool torso = y is >= Top and < Top + 54;
            first[y] = Math.Min(torso ? Margin : Width, Math.Min(front.First[y], back.First[y]));
            last[y] = Math.Max(torso ? Margin + 47 : -1, Math.Max(front.Last[y], back.Last[y]));
        }
        Lay(back); Lay(); Lay(front);
    }

    static readonly (int X, int Y, uint Ink)[] fist = Knuckles();
    static (int, int, uint)[] Knuckles()
    {
        var dots = new List<(int, int, uint)>();
        HeldArt.Fist(new(.5f, .5f), (x, y, hex) => dots.Add((x, y, Set(Raw(hex)))));
        return dots.ToArray();
    }
    void Fist(Vector2 grip, bool behind)
    {
        int left = Mathf.RoundToInt(grip.X - .5f), top = Mathf.RoundToInt(grip.Y - .5f);
        var layer = behind ? back : front;
        foreach (var (x, y, ink) in fist) layer.Put(left + x, top + y, ink);
    }

    // Draw the upper arm, forearm and cuff as one chain from the shoulder to the fist.
    void Sleeve(bool right, Vector2 wrist, float wristDepth, float heading, Vector2 posture, bool? behind = null)
    {
        var shoulder = WeaponRig.Shoulder(right, heading, posture);
        var from = new Vector2(shoulder.X, shoulder.Y);
        var gap = wrist - from;
        float reach = gap.Length(), bend = Mathf.Sqrt(Math.Max(0, 56 - reach * reach / 4));
        var down = new Vector2(-gap.Y, gap.X) / Math.Max(1, reach);
        // The elbow drops, and swings away from the chest when the arm hangs.
        if (down.Y * 2 + down.X * Math.Sign(from.X - 24) < 0) down = -down;
        var elbow = from + gap * .5f + down * Math.Min(bend, 5);
        bool steel = worn.Clothing == "armor";
        for (int pass = 0; pass < 2; pass++) for (int part = 0; part < 2; part++)
            {
                Vector2 a = part == 0 ? from : elbow, b = part == 0 ? elbow : wrist;
                int steps = Math.Max(1, Mathf.CeilToInt(a.DistanceTo(b)));
                int radius = pass == 0 ? 2 : 1;
                (Vector2I, bool, bool) last = default;
                for (int i = 0; i <= steps; i++)
                {
                    float u = (float)i / steps;
                    var pt = At(a.Lerp(b, u));
                    bool far = behind ?? Mathf.Lerp(shoulder.Z, wristDepth, (part + u) / 2) < -1, cuff = part == 1 && u > .55f;
                    // The same stamp again changes nothing.
                    if (i > 0 && last == (pt, far, cuff)) continue;
                    last = (pt, far, cuff);
                    var layer = far ? back : front;
                    for (int y = -radius; y <= radius; y++) for (int x = -radius; x <= radius; x++)
                        {
                            if (pass == 0 ? x * x + y * y > 5 : x == 1 && y == 1) continue;
                            int px = pt.X + x, py = pt.Y + y;
                            // The mantle covers the upper sleeve. The forearm crosses over it.
                            if (part == 0 && !far && (uint)px < 48 && (uint)py < 54 && Mantle(body[py * 48 + px])) continue;
                            bool lit = x + y < 0;
                            layer.Put(px, py, pass == 0 ? inkSet : steel ? lit ? steelLit : steelDark : cuff ? lit ? cuffLit : cuffDark : lit ? clothLit : clothDark);
                        }
                }
            }
    }

    void DrawShield(int d, Vector2I arm, float turn, bool idle, bool behind)
    {
        var layer = behind ? back : front;
        if (worn.Shield is "shield" or "rusty-shield")
        {
            KiteShield.Paint(d, arm, turn * .6f, (x, y, hex) => layer.Put(x, y, Set(Raw(hex))), worn.Shield == "rusty-shield");
            return;
        }
        bool round = worn.Shield == "buckler", mirror = worn.Shield == "sunmirror";
        bool great = worn.Shield == "greatshield";
        int w = great ? d is 2 or 6 ? 11:9 : d switch { 0 or 4 => 4, 2 or 6 => 8, _ => 6 };
        int guardView = Mathf.PosMod(d + Mathf.RoundToInt(turn), 8);
        bool inside = guardView is 5 or 6 or 7;
        if (!idle) w = Mathf.Clamp(Mathf.RoundToInt(4 + 4 * Math.Abs(Mathf.Sin((d + turn) * Mathf.Pi / 4))) - (round ? 1 : 0), 3, 8);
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
                if (inside && edge >= 2 && Math.Abs(y) < h - 1)
                {
                    c = (x + 8) % 4 == 0 ? "45262a" : x < 0 ? "995532" : "71402d";
                    if (Math.Abs(y) == 4) c = "302333";
                    if (Math.Abs(x) <= 1 && Math.Abs(y) <= 4) c = x == 0 ? "be8955" : "55352b";
                    if (x == 0 && Math.Abs(y) == 4) c = "ffc766";
                }
                if (edge == 1 && y is -5 or 2) c = "fff1bf";
                if(mirror && edge>=2)c=x<0?"fff4a7":y%2==0?"a5f5ef":"4ea4bd";
                if(great && edge>=2 && crest<=4)c=crest==4?"22384a":crest==3?"dae7e9":"8299a7";
                layer.Put(cx + x - tilt * y / 5, arm.Y + y, Set(Raw(c)));
            }
        }
        if(mirror) { layer.Put(cx,arm.Y-5,Set(Raw("ffffff"))); layer.Put(cx+2,arm.Y-3,Set(Raw("fff5ae"))); layer.Put(cx-2,arm.Y+2,Set(Raw("dbffff"))); }
    }

    static bool Mantle(uint p) => p >> 24 != 0 && (Wool(p) || unit[p >> 8 & 255] > unit[p & 255] * 1.5f && (p >> 16 & 255) >= (p >> 8 & 255));

    // Where the head sits compared with the idle drawing. The arms follow it through every step and lean.
    static readonly Vector2[] Heads = { new(25.3f, 1), new(23.5f, 1), new(23, 2), new(22.5f, 1), new(22.7f, 2), new(24.7f, 2), new(24.2f, 2), new(24.3f, 1) };
    Vector2 Posture(int d)
    {
        int top = -1, count = 0, sum = 0;
        for (int y = 0; y < 54 && (top < 0 || y < top + 9); y++) for (int x = 0; x < 48; x++)
            {
                if (body[y * 48 + x] >> 24 == 0) continue;
                if (top < 0) top = y;
                sum += x; count++;
            }
        return count == 0 ? Vector2.Zero : new(((float)sum / count - Heads[d].X) * .65f, top - Heads[d].Y);
    }

    static readonly uint handCloth = Set(Raw("4a2c30"));
    // The painted hand goes away when the arm bends to hold something.
    // Beside the body it is cut out. Over the jacket it turns to cloth.
    void FreeHand(Vector2 hand)
    {
        int near = (int)hand.X, high = (int)hand.Y;
        for (int y = Math.Max(21, high - 4); y <= Math.Min(32, high + 5); y++) for (int x = Math.Max(6, near - 4); x <= Math.Min(42, near + 5); x++)
            {
                uint pixel = body[y * 48 + x];
                if (pixel >> 24 == 0 || Wool(pixel) || new Vector2(x, y).DistanceSquaredTo(hand) >= 15) continue;
                if (x < 18 || x > 30) body[y * 48 + x] = Clear;
                else if ((pixel & 255) >= Skin && unit[pixel & 255] > unit[pixel >> 16 & 255] * 1.3f) body[y * 48 + x] = handCloth;
            }
    }

    // Which way the cutting edge points: forward at rest, along the cut in motion.
    int Lead(int d, Act act, Vector2 axis)
    {
        var across = new Vector2(-axis.Y, axis.X);
        if (act.Idle || WeaponRig.Points(worn.Weapon, act) || act.Do == Act.Kind.Swing && act.T is < .14f or > .9f)
            return across.Dot(new(Mathf.Cos(d * Mathf.Pi / 4), Mathf.Sin(d * Mathf.Pi / 4) * .6f)) >= 0 ? 1 : -1;
        if (leads[d] != 0) return leads[d];
        Vector2 Cut(float t) { var v = WeaponRig.Sample(worn.Weapon, d, new(Act.Kind.Swing, t), false, 0, Vector2.Zero).Axis; return new(v.X, v.Y); }
        return leads[d] = Cut(.40f).Cross(Cut(.55f)) >= 0 ? 1 : -1;
    }
    // The side of the cut for each direction, for the weapon in hand.
    readonly int[] leads = new int[8];

    const int R = 34, N = R * 2 + 1;
    // The weapon around the fist: raw colours, with one in the top byte for a colour that is bright enough to need an outline.
    readonly uint[] metal = new uint[N * N];
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    void DrawBlade(Hold hold, int d, Act act)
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
        var (swell, end, broad, slim) = HeldArt.Girth(id);
        // The weapon lies in a slanted box. Its corners give the rows and columns to look at.
        float low = (butt - 1) * scale, high = (tip + 1) * scale;
        float bottom = Math.Min(low * axis.Y, high * axis.Y) - 11 * Math.Abs(across.Y), top = Math.Max(low * axis.Y, high * axis.Y) + 11 * Math.Abs(across.Y);
        int y0 = Math.Max(1, R + (int)MathF.Floor(bottom) - 1), y1 = Math.Min(N - 2, R + (int)MathF.Ceiling(top) + 1);
        int left = N, right = -1, above = N, below = -1;
        for (int y = y0; y <= y1; y++)
        {
            // Where this row runs through the box, with a pixel to spare. The exact tests follow.
            float from = -R, to = R;
            Cut(axis.X, axis.Y * (y - R), low, high);
            Cut(across.X, across.Y * (y - R), -11, 11);
            void Cut(float slope, float start, float least, float most)
            {
                if (Math.Abs(slope) < .01f) return;
                float u = (least - start) / slope, v = (most - start) / slope;
                from = Math.Max(from, Math.Min(u, v)); to = Math.Min(to, Math.Max(u, v));
            }
            int x0 = Math.Max(1, R + (int)MathF.Floor(from) - 1), x1 = Math.Min(N - 2, R + (int)MathF.Ceiling(to) + 1);
            for (int x = x0; x <= x1; x++)
            {
                Vector2 delta = new(x - R, y - R);
                float a = delta.Dot(axis) / scale;
                if (a < butt - 1 || a > tip + 1) continue;
                float c = delta.Dot(across);
                if (Math.Abs(c) >= (a >= swell && a < end ? broad : slim) || HeldArt.At(id, a, c * side, light) is not { } hex) continue;
                uint raw = Raw(hex);
                metal[y * N + x] = raw & 0xffffff | (0.2126f * unit[raw & 255] + 0.7152f * unit[raw >> 8 & 255] + 0.0722f * unit[raw >> 16 & 255] > .16f ? 3u << 24 : 1u << 24);
                left = Math.Min(left, x); right = Math.Max(right, x); above = Math.Min(above, y); below = y;
            }
        }
        if (right < 0) return;
        int gx = Mathf.RoundToInt(hold.Right.X) - R, gy = Mathf.RoundToInt(hold.Right.Y) - R;
        for (int y = Math.Max(1, above - 1); y <= Math.Min(N - 2, below + 1); y++) for (int x = Math.Max(1, left - 1); x <= Math.Min(N - 2, right + 1); x++)
            {
                int i = y * N + x;
                uint raw = metal[i];
                if (raw == 0 && ((metal[i - 1] | metal[i + 1] | metal[i - N] | metal[i + N]) & 2u << 24) == 0) continue;
                float a = new Vector2(x - R, y - R).Dot(axis) / scale;
                Put(gx + x, gy + y, hold.Right.Z + hold.Axis.Z * a < -1, raw == 0 ? inkSet : Set(raw | 0xff000000));
            }
        for (int y = above; y <= below; y++) Array.Clear(metal, y * N + left, right - left + 1);
    }

    // The path of the edge over the last moments, brightest at the blade.
    void Trail(int d, Act act, bool running, float phase, Vector2 posture)
    {
        if (WeaponRig.Bow(worn.Weapon) || WeaponRig.Whip(worn.Weapon) || act.Do == Act.Kind.Charge) return;
        bool swing = act.Do == Act.Kind.Swing, spin = WeaponRig.Spin(worn.Weapon, act) != 0;
        float from = swing ? .33f : 0, until = swing ? .80f : spin ? .62f : .42f;
        if (act.T <= from || act.T >= until) return;
        var (bright, soft) = HeldArt.Trail(worn.Weapon);
        uint edge = Raw(bright), wake = Raw(soft);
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
                    for (int k = -1; k <= 1; k++) Glow(Mathf.RoundToInt(p.X + beside.X * k), Mathf.RoundToInt(p.Y + beside.Y * k), p.Z < -1, k == 0 ? 0xffffffff : edge, (k == 0 ? 1 : .6f) * Math.Min(1, fade * 1.6f));
                }
            for (int k = -1; k <= 1; k += 2) for (float r = tip - 4 - (act.Third ? 34 : 20) * fade; r < tip - 2 && fade > .1f; r += .6f)
                {
                    var p = now.Along(r);
                    Glow(Mathf.RoundToInt(p.X + beside.X * 5 * k), Mathf.RoundToInt(p.Y + beside.Y * 5 * k), p.Z < -1, edge, .9f * fade);
                }
            return;
        }
        // The broad head of a hammer leaves a broad wake.
        int wide = WeaponRig.Slams(worn.Weapon, act) && worn.Weapon != "winter" ? 6 : 0;
        float heading = d * Mathf.Pi / 4;
        var side = new Vector2(-Mathf.Sin(heading), Mathf.Cos(heading) * WeaponRig.Flat);
        const int samples = 220;
        // Only the spinning crescent has to work out its whole move again for each moment.
        var blow = new WeaponRig.Blow(worn.Weapon, d, act, running, phase, posture);
        Span<float> acrossX = stackalloc float[wide * 2 + 1], acrossY = stackalloc float[wide * 2 + 1];
        for (int k = -wide; k <= wide; k++) { acrossX[k + wide] = side.X * k; acrossY[k + wide] = side.Y * k; }
        for (int i = 0; i < samples; i++)
        {
            float age = i / (float)samples, when = act.T - age * length;
            if (when < from) break;
            var past = spin ? WeaponRig.Sample(worn.Weapon, d, act with { T = when }, running, phase, posture, false) : blow.At(when, false);
            float deep = 7 * (1 - age), keen = .95f * (1 - age * .75f), faint = .7f * (1 - age * .75f);
            int reach = wide;
            while (reach > wide * (1 - age * .6f)) reach--;
            for (float r = 0; r <= deep; r += .7f)
            {
                float at = tip - r, x = past.Right.X + past.Axis.X * at, y = past.Right.Y + past.Axis.Y * at;
                uint ink = r < 1 ? edge : wake;
                float strength = r < 1 ? keen : faint;
                var layer = wide > 0 || past.Right.Z + past.Axis.Z * at < -1 ? back : front;
                for (int k = wide - reach; k <= wide + reach; k++)
                    layer.Glow((int)MathF.Round(x + acrossX[k]), (int)MathF.Round(y + acrossY[k]), ink, strength);
            }
        }
    }

    static readonly uint[] Vine = Array.ConvertAll("d3f58f 7fc961 3f8a4c 1c2a20".Split(' '), h => Set(Raw(h)));
    readonly List<Vector3> line = new();
    void DrawWhip(Hold hold, int d, Act act, bool running, float phase, Vector2 posture)
    {
        DrawBlade(hold, d, act);
        line.Clear();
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
            var swing = new WeaponRig.Blow(worn.Weapon, d, new(Act.Kind.Swing, t), running, phase, posture);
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
                var axis = swing.At(late, false).Axis;
                at += axis with { Y = axis.Y + .1f * MathF.Sin(i * .35f - t * 20) };
            }
        }
        for (int pass = 0; pass < 2; pass++) for (int i = 0; i < line.Count; i++)
            {
                int x = Mathf.RoundToInt(line[i].X), y = Mathf.RoundToInt(line[i].Y);
                bool thin = i > line.Count * .75f && !act.Idle, far = line[i].Z < -1;
                if (pass == 0) { for (int k = -1; k <= 2; k++) { Put(x + k, y, far, Vine[3]); Put(x, y + k, far, Vine[3]); } }
                else
                {
                    Put(x, y, far, Vine[i % 6 == 0 ? 0 : 1]);
                    if (!thin) Put(x + 1, y + 1, far, Vine[2]);
                    if (i % 7 == 3) Put(x + (i % 2 == 0 ? 2 : -1), y - 1, far, Vine[0]);
                }
            }
    }

    void DrawBow(Hold hold, Act act, float heading, Vector2 posture)
    {
        void put(int x, int y, bool behind, string hex) => Put(x, y, behind, Set(Raw(hex)));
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
