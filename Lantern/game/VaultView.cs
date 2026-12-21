using Godot;
using System;

public partial class Street
{
    Image vault, mudbell, struck;

    void BuildVault()
    {
        mudbell = LoadArt("mudbell");
        // Match the traveller's medium grid and anchor the feet below the shell.
        mudbell.Resize(mudbell.GetWidth() / 128 * 80, mudbell.GetHeight() / 128 * 80, Image.Interpolation.Nearest);
        struck = (Image)mudbell.Duplicate();
        var tint = Color.FromHtml("ffefb2");
        for (int y = 0; y < 8 * 80; y++)
            for (int x = 0; x < struck.GetWidth(); x++)
            {
                var pixel = struck.GetPixel(x, y);
                if (pixel.A > 0) struck.SetPixel(x, y, pixel.Lerp(tint, .8f));
            }
        using var court = LoadArt("court");
        frame.Fill(Color.FromHtml("0d1020"));
        for (int side = 0; side < 2; side++)
        {
            frame.BlitRect(court, new Rect2I(side * 48, 0, 224, 180), new Vector2I(16 + 224 * side, 58));
            court.FlipX();
        }
        // Recessed arch with iron bars and two courses of overhanging stone.
        var random = new Random(37);
        string[] stone = { "26344c", "2d3850", "35415a", "28354e" };
        for (int row = 0; row < 4; row++)
            for (int x = 16 + row % 2 * 8; x < 450; x += 18)
            {
                int y = 24 + row * 9;
                Box(x, y, 17, 8, stone[random.Next(4)]);
                Box(x + 1, y, 15, 1, "465369");
                Box(x + 2, y + 7, 14, 1, "1a233b");
                Box(x + random.Next(2, 14), y + 2, 2, 1, "212940");
            }
        for (int y = 0; y < 44; y++)
        {
            int w = y < 21 ? (int)Math.Sqrt(441 - (21 - y) * (21 - y)) : 21;
            Box(240 - w, 24 + y, 2 * w + 1, 1, "596076");
            Box(243 - w, 24 + y, 2 * w - 5, 1, "131627");
        }
        for (int x = 226; x <= 254; x += 7) Box(x, 36, 2, 31, "43455a");
        Box(223, 48, 35, 3, "664638");
        for (int i = 0; i < 3; i++) Box(215 - i * 4, 67 + i * 3, 50 + i * 8, 2, stone[2 - i]);
        vault = (Image)frame.Duplicate();
    }

    void RenderVault()
    {
        if (vault == null) BuildVault();
        frame.BlitRect(vault, new Rect2I(0, 0, 480, 270), Vector2I.Zero);
        var foe = run.Fight;
        // Hold contact on the blade, then catch up to the simulation over 100 ms.
        float recoil = Mathf.Clamp((foe.Flash - .06f) / .10f, 0, 1);
        var drawn = foe.Enemy - foe.Recoil * recoil * recoil;
        int x = Mathf.RoundToInt(drawn.X), y = Mathf.RoundToInt(drawn.Y);
        if (run.Feet.Y < y) DrawHero();
        if (foe.Life > 0)
        {
            int pose = tick % 8;
            if (foe.Attack > Encounter.Recovery)
            {
                float windup = 1 - (foe.Attack - Encounter.Recovery) / Encounter.Windup;
                pose = 8 + (int)(windup * 11);
                var aim = Vector2.Right.Rotated(foe.Facing * Mathf.Pi / 4);
                for (int i = 12; i <= 40; i += 3)
                    Box(x + (int)(aim.X * i), y + (int)(aim.Y * i), 2, 2, windup > .7f ? "ffcf68" : "df5544");
            }
            else if (foe.Attack > 0) pose = 19 + (int)(9 * (1 - foe.Attack / Encounter.Recovery));
            for (int j = -4; j <= 4; j++) Box(x - 15 + Math.Abs(j) * 2, y + j, 31 - 4 * Math.Abs(j), 1, "0c1021");
            // Enemy atlas starts at north. The shared simulation starts at east.
            int row = (foe.Facing + 2) % 8;
            frame.BlendRect(foe.Flash > .11f ? struck : mudbell, new Rect2I(pose * 80, row * 80, 80, 80), new Vector2I(x - 40, y - 64));
            if (foe.Attack > Encounter.Recovery)
            {
                int length = (int)(30 * (1 - (foe.Attack - Encounter.Recovery) / Encounter.Windup));
                Box(x - 15, y - 63, length, 2, "ffbd52");
            }
            Box(x - 16, y - 60, 32, 5, "160f1c");
            for (int i = 0; i < foe.Life; i++) Box(x - 15 + 10 * i, y - 59, 9, 3, foe.Flash > 0 ? "ffffce" : "ec584a");
        }
        if (run.Feet.Y >= y) DrawHero();
        if (foe.Impact > 0)
        {
            if (foe.Blocked) GuardArc(foe.GuardFacing, foe.Impact / .32f);
            else Sparks((int)run.Feet.X, (int)run.Feet.Y - 16, foe.Impact / .32f, "ff624d");
        }
        if (foe.Flash > 0) HitBurst(x, y - 23, foe.Flash / .16f, foe.HeavyHit);
    }

    void GuardArc(int facing, float remaining)
    {
        int x = (int)run.Feet.X, y = (int)run.Feet.Y - 19;
        float radius = 16 + 9 * (1 - remaining);
        var forward = Vector2.Right.Rotated(facing * Mathf.Pi / 4);
        for (int i = -22; i <= 22; i++)
        {
            var ray = forward.Rotated(i * .044f);
            var p = ray * radius;
            Box(x + (int)p.X, y + (int)p.Y, 2, 2, remaining > .3f ? "53dbff" : "3979ac");
            if (Math.Abs(i) < 18 * remaining)
            {
                p = ray * (radius - 2);
                Box(x + (int)p.X, y + (int)p.Y, 2, 2, "efffff");
            }
        }
        Sparks(x + (int)(forward.X * 16), y + (int)(forward.Y * 16), remaining, "adfaff");
    }

    void HitBurst(int x, int y, float remaining, bool heavy)
    {
        int reach = heavy ? 32 : 23;
        for (int i = 0; i < 10; i++)
        {
            var ray = Vector2.Right.Rotated(i * Mathf.Tau / 10 + .23f);
            float tip = (reach - i % 2 * 7) * (1.25f - .45f * remaining);
            int length = 1 + (int)(remaining * (heavy ? 13 : 9));
            for (int j = 0; j < length; j++)
            {
                var p = ray * (tip - j);
                int size = j < length / 2 ? 1 : 2;
                Box(x + (int)p.X, y + (int)p.Y, size, size, j < length / 2 ? "ff9137" : "fff6bb");
            }
        }
    }

    void Sparks(int x, int y, float time, string color)
    {
        for (int i = 0; i < 8; i++)
        {
            var ray = Vector2.Right.Rotated(i * Mathf.Pi / 4) * (9 + 12 * (1 - time));
            Box(x + (int)ray.X, y + (int)ray.Y, 2, 2, color);
        }
    }
}
