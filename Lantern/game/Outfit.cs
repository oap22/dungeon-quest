using Godot;
using System;
using System.Collections.Generic;

/// <summary>Dress the original strips at their native scale. Rebuild only on gear changes.</summary>
sealed class Outfit
{
    public const int Width = 64; // Eight extra pixels per side for the blade.
    readonly Dictionary<(int, bool), Image> strips = new();
    (string Weapon, string Shield, string Clothing) worn;

    public Image Strip(Image original, Inventory gear, int facing, bool running)
    {
        var selected = (gear.Item(Inventory.WeaponSlot), gear.Item(Inventory.ShieldSlot), gear.Item(Inventory.ClothingSlot));
        if (selected != worn)
        {
            foreach (var strip in strips.Values) strip.Dispose();
            strips.Clear();
            worn = selected;
        }
        if (strips.TryGetValue((facing, running), out var cached)) return cached;
        var result = Image.CreateEmpty(original.GetWidth() / 48 * Width, 54, false, Image.Format.Rgba8);
        using var body = Image.CreateEmpty(48, 54, false, Image.Format.Rgba8);
        for (int t = 0; t < original.GetWidth() / 48; t++)
        {
            body.BlitRect(original, new Rect2I(t * 48, 0, 48, 54), Vector2I.Zero);
            if (worn.Clothing != "cloak") ChangeCoat(body, worn.Clothing == "tunic", facing);
            DrawPose(result, body, facing, running, t);
        }
        return strips[(facing, running)] = result;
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
    // Sword pitch in degrees, every third pose just like the hand anchors.
    // The point lags the wrist on the backswing and rises on the forward step.
    static readonly int[][] SwordPitch =
    {
        new[] { 43, 39, 27, 15, 10, 14, 23, 36 },
        new[] { 62, 52, 48, 54, 63, 70, 73, 69 },
        new[] { 60, 55, 53, 59, 69, 76, 75, 68 },
        new[] { 48, 39, 32, 29, 34, 44, 52, 54 },
        new[] { 43, 46, 40, 29, 20, 18, 24, 34 },
        new[] { 28, 22, 17, 23, 33, 39, 41, 36 },
        new[] { 66, 59, 52, 50, 55, 64, 72, 73 },
        new[] { 58, 54, 43, 34, 30, 34, 44, 53 }
    };

    static float BladeAngle(int direction, int pose)
    {
        var pitch = SwordPitch[direction];
        int i = pose / 3;
        return Mathf.Lerp(pitch[i], pitch[(i + 1) % 8], pose % 3 / 3f);
    }

    void DrawPose(Image target, Image body, int d, bool running, int t)
    {
        int origin = t * Width + 8;
        Vector2I At(Vector2 p) => new(Mathf.RoundToInt(p.X), Mathf.RoundToInt(p.Y));
        var hand = running ? new Hands(Grip(Right[d], t), Grip(Left[d], t)) : Rest[d];
        var grip = At(hand.Weapon);
        // Extend the far wrist past the near shield in the west profile.
        if (d == 4) grip.X -= 5;
        // Lift the far arm on the northwest stride so steel clears the cape.
        if (d == 5) grip += new Vector2I(4, -2);
        var arm = At(hand.Shield);
        float swing = running ? Mathf.Cos(t * Mathf.Tau / 24) : 0;
        void Dot(int x, int y, string hex)
        {
            if ((uint)(x + 8) < Width && (uint)y < 54) target.SetPixel(origin + x, y, Color.FromHtml(hex));
        }
        void Weapon()
        {
            if (worn.Weapon == "") return;

            // Low guard in profile, upright guard when approaching the camera.
            int side = d is 0 or 5 or 6 or 7 ? 1 : -1;
            bool axe = worn.Weapon == "axe";
            float angle = d switch { 0 => 23, 4 => 30, 1 => 60, 3 => 42, 2 => 74, 6 => 61, 5 => 32, _ => 48 };
            angle = Mathf.DegToRad(running && !axe ? BladeAngle(d, t) : angle + 6 * swing);
            // Open the guard away from the chest, with the point above the fist.
            Vector2 axis = new(side * Mathf.Cos(angle), -Mathf.Sin(angle));
            Vector2 across = new(-axis.Y, axis.X);
            // Sample every destination pixel so diagonal edges stay solid.
            for (int y = -20; y <= 20; y++)
                for (int x = -20; x <= 20; x++)
                {
                    Vector2 delta = new(x, y);
                    int along = Mathf.RoundToInt(delta.Dot(axis));
                    int cross = Mathf.RoundToInt(delta.Dot(across));
                    int edge = Math.Abs(cross);
                    string color = null;
                    if (along is >= -5 and <= 4 && edge <= 2)
                        color = edge == 2 || along == -5 ? "191425" : along == -4 ? "ffc665" : cross < 0 ? "aa583a" : "633030";
                    if (axe)
                    {
                        if (along is >= 2 and <= 16 && edge <= 1)
                            color = edge == 1 ? "2c1920" : along is 3 or 5 or 9 ? "e9a44d" : "b55c30";
                        color = AxeHead.Pixel(along, cross * side) ?? color;
                    }
                    else
                    {
                        int radius = along >= 18 ? 0 : along >= 17 ? 1 : along >= 15 ? 2 : 3;
                        if (along is >= 4 and <= 18 && edge <= radius)
                            color = edge == radius ? "171727" : cross < 0 ? "efffff" : cross == 0 ? "a8d3e2" : cross == 1 ? "7297b6" : "425471";
                        if (along is >= 2 and <= 5 && edge <= 5)
                            color = edge == 5 || along is 2 or 5 ? "24172a" : along == 4 ? "ffdf83" : "b97135";
                        if (along is 3 or 4 && edge <= 1) color = along == 4 ? "9affee" : "167693";
                    }
                    if (along is 0 or 1 && edge <= 1) color = along == 1 ? "ed9956" : "8f4125";
                    if (color != null) Dot(grip.X + x, grip.Y + y, color);
                }
        }
        void Shield()
        {
            if (worn.Shield == "") return;
            bool round = worn.Shield == "buckler";
            int w = d switch { 0 or 4 => 4, 2 or 6 => 8, _ => 6 };
            int h = round ? 6 : 9;
            if (round) w--;
            int cx = arm.X + (d == 0 ? 6 : d is 1 or 2 ? 3 : d == 6 ? -4 : d == 4 ? 0 : -3);
            int tilt = d is 0 or 1 or 7 ? 1 : d is 3 or 4 or 5 ? -1 : 0;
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
                    if (edge == 1 && y is -5 or 2) c = "fff1bf";
                    Dot(cx + x - tilt * y / 5, arm.Y + y, c);
                }
            }
        }
        bool bladeBehind = d is 3 or 4;
        bool shieldBehind = d is 0 or 6 or 7;
        if (bladeBehind) Weapon();
        if (shieldBehind) Shield();
        target.BlendRect(body, new Rect2I(0, 0, 48, 54), new(origin, 0));
        if (!bladeBehind) Weapon();
        if (!shieldBehind) Shield();
    }
}
