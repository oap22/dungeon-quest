using Godot;
using System;

public partial class Street
{
    Image vault, mudbell, struck, small, smallStruck;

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
        small = (Image)mudbell.Duplicate();
        smallStruck = (Image)struck.Duplicate();
        foreach (var sheet in new[] { small, smallStruck })
            sheet.Resize(sheet.GetWidth() / 80 * 52, sheet.GetHeight() / 80 * 52, Image.Interpolation.Nearest);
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
        var fight = run.Fight;
        if (fight.Gallery) DrawGallery();
        // Sort a copy so drawing never changes simulation or save order.
        var order = (Foe[])fight.Foes.Clone();
        Array.Sort(order, (a, b) => a.Enemy.Y.CompareTo(b.Enemy.Y));
        bool painted = false;
        foreach (var crab in order)
        {
            if (!painted && run.Feet.Y < crab.Enemy.Y) { DrawHero(); painted = true; }
            if (fight.Gallery) DrawGloamwing(crab);
            else DrawCrab(crab, fight.IsBoss(crab), order.Length == 1);
        }
        if (!painted) DrawHero();
        if (fight.Shot != null) DrawBolt(fight.Shot);
        if (fight.Impact > 0)
        {
            if (fight.Blocked) GuardArc(fight.GuardFacing, fight.Impact / Encounter.ProtectionSeconds);
            else Sparks((int)run.Feet.X, (int)run.Feet.Y - 16, fight.Impact / Encounter.ProtectionSeconds, "ff624d");
        }
    }

    void DrawCrab(Foe foe, bool boss, bool original)
    {
        int size = boss || original ? 80 : 52;
        // Hold contact on the blade, then catch up to the simulation over 100 ms.
        float recoil = Mathf.Clamp((foe.Flash - .06f) / .10f, 0, 1);
        var drawn = foe.Enemy - foe.Recoil * recoil * recoil;
        int x = Mathf.RoundToInt(drawn.X), y = Mathf.RoundToInt(drawn.Y);

        if (foe.Life > 0)
        {
            int pose = tick % 8;
            if (foe.Attack > Encounter.Recovery)
            {
                float windup = 1 - (foe.Attack - Encounter.Recovery) / Encounter.Windup;
                pose = 8 + (int)(windup * 11);
            }
            else if (foe.Attack > 0) pose = 19 + (int)(9 * (1 - foe.Attack / Encounter.Recovery));
            int shadow = size == 80 ? 15 : 9;
            for (int j = -3; j <= 3; j++)
            {
                int radius = shadow - 2 * Math.Abs(j);
                Box(x - radius, y + j, 2 * radius + 1, 1, "0c1021");
            }
            // Enemy atlas starts at north. The shared simulation starts at east.
            int row = (foe.Facing + 2) % 8;
            var sheet = size == 80 ? mudbell : small;
            if (foe.Flash > .11f) sheet = size == 80 ? struck : smallStruck;
            frame.BlendRect(sheet, new Rect2I(pose * size, row * size, size, size), new Vector2I(x - size / 2, y - size * 4 / 5));
            // Pin the long boss meter above the room, away from nearby claws.
            int segment = boss ? 10 : 8;
            int width = segment * (boss ? Encounter.BossLife : Encounter.SmallLife);
            int top = boss ? 29 : y - size * 3 / 4;
            int left = (boss ? 240 : x) - width / 2;
            if (boss) Box(left - 3, top - 2, width + 6, 9, "966336");
            Box(left - 1, top, width + 2, 5, "160f1c");
            for (int i = 0; i < foe.Life; i++)
                Box(left + i * segment, top + 1, Mathf.CeilToInt(Math.Min(1, foe.Life - i) * (segment - 1)), 3, foe.Flash > .11f ? "ffffce" : boss ? "ffa947" : "ec584a");
        }
        if (foe.Flash > 0) HitBurst(x, y - size * 3 / 10, foe.Flash / .16f, foe.HeavyHit);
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
