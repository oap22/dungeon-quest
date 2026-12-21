using Godot;
using System;

// Shade the static plate once. Light levels stay on the building grid.
static class Storm
{
    static float Spill(int x, int y, int cx, int cy, int rx, int ry)
    {
        float dx = (x - cx) / (float)rx, dy = (y - cy) / (float)ry;
        return MathF.Floor(6 * Math.Max(0, 1 - MathF.Sqrt(dx * dx + dy * dy))) / 6;
    }

    public static Image Shade(Image source)
    {
        var result = Image.CreateEmpty(480, 270, false, Image.Format.Rgba8);
        for (int row = 0; row < 270; row++)
            for (int col = 0; col < 480; col++)
            {
                int x = col & ~1, y = row & ~1;
                var c = source.GetPixel(col, row);
                int eave = x < 134 ? 72 : x < 344 ? 90 : 86;
                float shade = 1;
                if (y >= eave && y < eave + 10) shade = y < eave + 4 ? .58f : .78f;
                if (x >= 344 && x < 410 && y >= 138 && y < 146) shade = .68f;
                if (y >= 124 && y < 130 && x > 132) shade = .76f;
                if (y >= 178 && y < 186) shade = .77f;
                float light = Math.Max(Spill(x, y, 52, 138, 48, 42), Spill(x, y, 242, 160, 52, 48));
                foreach (int lamp in LampX) light = Math.Max(light, Spill(x, y, lamp, 144, 20, 23));
                float emission = Math.Clamp((c.R - .48f) * 3, 0, 1) * Math.Clamp((c.R - c.B) * 4, 0, 1);
                if (x >= 346 && x <= 410 && y >= 140 && y <= 160) emission = Math.Max(emission, .55f);
                var night = new Color(c.R * .64f * shade, c.G * .72f * shade, c.B * .86f * shade + .013f);
                var lit = night.Lerp(c, emission) + new Color(.19f, .095f, .019f, 0) * light;
                if (y >= 180)
                {
                    float reflection = Math.Max(Spill(x, y, 242, 182, 25, 73), Spill(x, y, 52, 167, 17, 58));
                    float glint = (row * 17 + (col / 5) * 7) % 13 < 4 ? 1f : .32f;
                    lit += new Color(.26f, .14f, .045f, 0) * reflection * glint;
                }
                result.SetPixel(col, row, lit.Clamp());
            }
        return result;
    }
    static readonly int[] LampX = { 82, 214, 272, 416 };
}
