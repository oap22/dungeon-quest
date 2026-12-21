using Godot;
using System;

public partial class Street
{
    Image vault, mudbell;

    void BuildVault()
    {
        mudbell = LoadArt("mudbell");
        // Match the traveller's medium grid and anchor the feet below the shell.
        mudbell.Resize(mudbell.GetWidth() / 128 * 80, mudbell.GetHeight() / 128 * 80, Image.Interpolation.Nearest);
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
        int x = Mathf.RoundToInt(foe.Enemy.X), y = Mathf.RoundToInt(foe.Enemy.Y);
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
            frame.BlendRect(mudbell, new Rect2I(pose * 80, row * 80, 80, 80), new Vector2I(x - 40, y - 64));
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
            Sparks((int)run.Feet.X, (int)run.Feet.Y - 16, foe.Impact / .32f, foe.Blocked ? "a6edff" : "ff624d");
        if (foe.Flash > 0) Sparks(x, y - 23, foe.Flash / .16f, "ffdb82");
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
