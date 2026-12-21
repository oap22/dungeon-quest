using Godot;
using System;

public partial class Street
{
    Image gallery, moth;
    const int WingSize = 80;

    void DrawGallery()
    {
        if (gallery == null)
        {
            moth = LoadArt("gloamwing");
            moth.Resize(32 * WingSize, 16 * WingSize, Image.Interpolation.Nearest);
            // Cool stone and an inlaid brass compass mark the reflection room.
            for (int y = 24; y < 238; y++)
                for (int x = 16; x < 464; x++)
                {
                    var c = frame.GetPixel(x, y);
                    frame.SetPixel(x, y, new Color(c.B * .7f, c.G * .88f, c.R * .65f + c.B * .6f));
                }
            for (int r = 0; r < 360; r++)
            {
                var ray = Vector2.Right.Rotated(Mathf.DegToRad(r));
                foreach (int radius in new[] { 49, 53 })
                    Box(240 + (int)(ray.X * radius), 153 + (int)(ray.Y * radius * .76f), 1, 1, "856446");
            }
            for (int i = 0; i < 8; i++)
            {
                var ray = Vector2.Right.Rotated(i * Mathf.Pi / 4);
                for (int j = 0; j < 20; j++)
                {
                    int w = 1 + (19 - j) / 5;
                    Box(240 + (int)(ray.X * (32 + j)) - w, 153 + (int)(ray.Y * (32 + j) * .76f) - w, 2 * w, 2 * w, "665047");
                }
            }
            gallery = (Image)frame.Duplicate();
        }
        frame.BlitRect(gallery, new Rect2I(0, 0, 480, 270), Vector2I.Zero);
    }

    void DrawGloamwing(Foe foe)
    {
        int x = Mathf.RoundToInt(foe.Enemy.X), y = Mathf.RoundToInt(foe.Enemy.Y);
        if (foe.Life > 0)
        {
            int pose = (tick / 2) % 8;
            if (foe.Attack < Encounter.PauseSeconds)
                pose = 16 + Math.Min(15, (int)(16 * (1 - foe.Attack / Encounter.PauseSeconds)));
            int row = (foe.Facing + 2) % 8;
            for (int i = -3; i <= 3; i++) Box(x - 13 + 2 * Math.Abs(i), y + i, 27 - 4 * Math.Abs(i), 1, "141129");
            int hover = 22 + Mathf.RoundToInt(2 * Mathf.Sin(run.Clock * 8));
            frame.BlendRect(moth, new Rect2I(pose * WingSize, row * WingSize, WingSize, WingSize),
                new Vector2I(x - WingSize / 2, y - hover - WingSize / 2));
            int width = EnemyStats.Gloamwing.Health * 7;
            Box(x - width / 2 - 1, y - 55, width + 2, 5, "1b1022");
            for (int i = 0; i < foe.Life; i++)
            {
                int fill = Mathf.CeilToInt(6 * Math.Min(1, foe.Life - i));
                Box(x - width / 2 + i * 7, y - 54, fill, 3, foe.Flash > 0 ? "fffce2" : "ed7495");
            }
        }
        if (foe.Flash > 0) HitBurst(x, y - 22, foe.Flash / .16f, false);
    }

    void DrawBolt(Bolt shot)
    {
        int x = Mathf.RoundToInt(shot.Position.X), y = Mathf.RoundToInt(shot.Position.Y) - 20;
        string rim = shot.Reflected ? "268dff" : "f25627";
        string core = shot.Reflected ? "79edff" : "ffbc48";
        if (shot.OakReturn)
        {
            Box(x - 8, y, 17, 1, core);
            Box(x, y - 8, 1, 17, core);
        }
        for (int i = 4; i > 0; i--)
        {
            int size = 5 - i;
            var tail = shot.Direction * (4 * i);
            Box(x - (int)tail.X - size / 2, y - (int)tail.Y - size / 2, size, size, i > 2 ? rim : core);
        }
        for (int j = -5; j <= 5; j++)
        {
            int w = (int)MathF.Sqrt(30 - j * j);
            Box(x - w, y + j, 2 * w + 1, 1, rim);
            if (w > 2) Box(x - w + 2, y + j, 2 * w - 3, 1, core);
        }
        Box(x - 1, y - 2, 3, 4, "ffffe6");
    }
}
