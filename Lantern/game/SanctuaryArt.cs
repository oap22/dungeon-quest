using System;
using Godot;

static class SanctuaryArt
{
    public static void Vault(Canvas frame,Image court)
    {
        void Box(int x,int y,int w,int h,string color)=>frame.FillRect(new(x,y,w,h),Color.FromHtml(color));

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
    }

    public static void Gallery(Canvas frame)
    {
        void Box(int x,int y,int w,int h,string color)=>frame.FillRect(new(x,y,w,h),Color.FromHtml(color));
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
    }
}
