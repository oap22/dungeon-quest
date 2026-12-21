using Godot;
using System.Collections.Generic;

/// <summary>Small, hand-drawn inventory glyphs for the town panel.</summary>
public static class ItemIcons
{
    static readonly Color Ink = C("211b25");
    static readonly Color Shade = C("49303a");
    static readonly Color Leather = C("78452f");
    static readonly Color LeatherLight = C("b36a3c");
    static readonly Color Steel = C("8897a2");
    static readonly Color SteelLight = C("d6d8c6");
    static readonly Color Brass = C("bd823e");
    static readonly Color Gold = C("f3cb70");
    static readonly Color Cloth = C("43566c");
    static readonly Color ClothLight = C("75879a");
    static readonly Color Red = C("b9473d");
    static readonly Color Green = C("567647");

    static Color C(string hex) => Color.FromHtml(hex);

    static void P(Image image, int x, int y, Color color)
    {
        if ((uint)x < 20 && (uint)y < 20) image.SetPixel(x, y, color);
    }

    static void R(Image image, int x, int y, int width, int height, Color color)
    {
        for (int py = y; py < y + height; py++)
            for (int px = x; px < x + width; px++) P(image, px, py, color);
    }

    static void Line(Image image, int x1, int y1, int x2, int y2, Color color)
    {
        int dx = System.Math.Abs(x2 - x1), sx = x1 < x2 ? 1 : -1;
        int dy = -System.Math.Abs(y2 - y1), sy = y1 < y2 ? 1 : -1, error = dx + dy;
        while (true)
        {
            P(image, x1, y1, color);
            if (x1 == x2 && y1 == y2) break;
            int twice = 2 * error;
            if (twice >= dy) { error += dy; x1 += sx; }
            if (twice <= dx) { error += dx; y1 += sy; }
        }
    }

    static readonly Dictionary<string, Image> Cache = new();

    /// <summary>Draw the cached pixel art centered on the given slot.</summary>
    public static void Draw(Image image, string id, int x, int y)
    {
        if (!Cache.TryGetValue(id, out var icon))
        {
            icon = Build(id);
            Cache.Add(id, icon);
        }
        image.BlendRect(icon, new Rect2I(Vector2I.Zero, icon.GetSize()),
            new Vector2I(x, y) - icon.GetSize() / 2);
    }

    static Image Build(string id)
    {
        using Image glyph = Image.CreateEmpty(20, 20, false, Image.Format.Rgba8);
        switch (id)
        {
            case "sword":
                Line(glyph, 5, 15, 14, 4, Ink); Line(glyph, 6, 14, 14, 4, Steel);
                P(glyph, 14, 3, SteelLight); P(glyph, 15, 3, Ink); P(glyph, 13, 4, SteelLight);
                Line(glyph, 3, 12, 9, 16, Ink); Line(glyph, 4, 12, 8, 15, Gold);
                P(glyph, 7, 15, Brass); P(glyph, 6, 16, LeatherLight); P(glyph, 5, 17, Ink);
                break;
            case "axe":
                Line(glyph, 6, 16, 13, 5, Ink); Line(glyph, 7, 15, 13, 5, LeatherLight);
                R(glyph, 12, 3, 2, 3, Brass); R(glyph, 13, 2, 4, 2, Ink); R(glyph, 14, 3, 4, 2, Steel);
                R(glyph, 14, 3, 3, 1, SteelLight); P(glyph, 17, 4, Ink);
                P(glyph, 6, 14, Leather); P(glyph, 5, 15, LeatherLight); P(glyph, 4, 16, Ink);
                break;
            case "shield":
                R(glyph, 4, 3, 12, 2, Ink); R(glyph, 3, 5, 14, 8, Ink);
                R(glyph, 4, 5, 12, 7, Steel); R(glyph, 5, 6, 10, 5, Cloth);
                R(glyph, 8, 5, 4, 7, Brass); R(glyph, 9, 6, 2, 5, Gold);
                P(glyph, 4, 13, Ink); R(glyph, 5, 13, 10, 2, Ink); R(glyph, 6, 13, 8, 1, Steel);
                P(glyph, 7, 15, Ink); R(glyph, 8, 15, 4, 1, Ink); P(glyph, 9, 16, Ink);
                P(glyph, 5, 6, SteelLight); P(glyph, 14, 6, SteelLight);
                break;
            case "buckler":
                R(glyph, 5, 4, 10, 2, Ink); R(glyph, 4, 6, 12, 7, Ink);
                R(glyph, 5, 6, 10, 6, Brass); R(glyph, 6, 7, 8, 4, Leather);
                R(glyph, 8, 6, 4, 6, Gold); R(glyph, 9, 7, 2, 4, Brass);
                P(glyph, 6, 12, Ink); R(glyph, 7, 13, 6, 2, Ink); R(glyph, 8, 13, 4, 1, LeatherLight);
                P(glyph, 9, 15, Ink); P(glyph, 10, 8, SteelLight); P(glyph, 10, 9, Steel);
                break;
            case "cloak":
                P(glyph, 8, 3, Ink); R(glyph, 9, 3, 2, 1, Gold); P(glyph, 11, 3, Ink);
                R(glyph, 7, 4, 6, 2, Ink); R(glyph, 5, 6, 10, 2, Ink);
                R(glyph, 4, 8, 12, 7, Ink); R(glyph, 3, 15, 14, 2, Ink);
                R(glyph, 5, 8, 10, 6, Cloth); R(glyph, 4, 15, 12, 1, Cloth);
                Line(glyph, 6, 8, 9, 14, ClothLight); Line(glyph, 14, 8, 11, 14, Shade);
                P(glyph, 9, 6, Gold); P(glyph, 10, 6, Brass);
                break;
            case "tunic":
                R(glyph, 7, 3, 6, 2, Ink); R(glyph, 8, 4, 4, 2, Shade);
                R(glyph, 4, 6, 12, 2, Ink); R(glyph, 3, 8, 14, 7, Ink); R(glyph, 5, 15, 10, 2, Ink);
                R(glyph, 5, 7, 10, 7, Cloth); R(glyph, 6, 14, 8, 2, Cloth);
                Line(glyph, 7, 7, 7, 13, ClothLight); Line(glyph, 12, 7, 12, 13, Shade);
                R(glyph, 8, 8, 4, 1, Gold); P(glyph, 9, 11, Brass); P(glyph, 10, 13, Brass);
                break;
            case "potion":
                R(glyph, 8, 3, 4, 2, Ink); R(glyph, 7, 5, 6, 2, Brass);
                R(glyph, 6, 7, 8, 2, Ink); R(glyph, 5, 9, 10, 6, Ink);
                P(glyph, 6, 15, Ink); R(glyph, 7, 16, 6, 1, Ink);
                R(glyph, 7, 9, 6, 6, Red); R(glyph, 8, 11, 4, 3, C("e7774c"));
                P(glyph, 7, 10, C("f6aa61")); P(glyph, 10, 4, Gold); P(glyph, 7, 8, SteelLight);
                break;
            case "apple":
                R(glyph, 7, 5, 6, 2, Ink); R(glyph, 5, 7, 10, 2, Ink);
                R(glyph, 4, 9, 12, 5, Ink); R(glyph, 6, 14, 8, 2, Ink); R(glyph, 8, 16, 4, 1, Ink);
                R(glyph, 6, 8, 8, 6, Red); R(glyph, 7, 14, 6, 1, Red);
                P(glyph, 9, 5, Leather); Line(glyph, 10, 5, 13, 3, Ink); R(glyph, 12, 3, 3, 2, Green);
                P(glyph, 6, 9, C("ef7650")); P(glyph, 7, 10, C("ef7650")); P(glyph, 13, 12, Shade);
                break;
            case "map":
                R(glyph, 3, 4, 14, 13, Ink); R(glyph, 4, 5, 12, 11, C("d1b875"));
                Line(glyph, 8, 5, 8, 16, Leather); Line(glyph, 12, 5, 12, 16, LeatherLight);
                Line(glyph, 4, 13, 7, 10, Green); Line(glyph, 7, 10, 10, 12, Green); Line(glyph, 10, 12, 14, 7, Green);
                P(glyph, 12, 9, Red); P(glyph, 13, 9, Red); P(glyph, 12, 10, Gold);
                P(glyph, 5, 6, SteelLight); P(glyph, 15, 15, Leather);
                break;
            case "lantern":
                R(glyph, 7, 2, 6, 1, Ink); Line(glyph, 8, 3, 8, 5, Brass); Line(glyph, 11, 3, 11, 5, Brass);
                R(glyph, 6, 5, 8, 2, Ink); R(glyph, 5, 7, 10, 8, Ink); R(glyph, 6, 8, 8, 6, Gold);
                R(glyph, 7, 9, 6, 4, C("fff0a0")); P(glyph, 9, 8, C("fff7cc"));
                R(glyph, 6, 14, 8, 2, Brass); R(glyph, 7, 16, 6, 1, Ink);
                P(glyph, 5, 8, Steel); P(glyph, 14, 8, Steel); P(glyph, 5, 11, Ink); P(glyph, 14, 11, Ink);
                break;
            case "key":
                R(glyph, 3, 7, 2, 5, Ink); R(glyph, 5, 6, 5, 7, Ink); R(glyph, 6, 7, 3, 5, Gold);
                P(glyph, 10, 8, Ink); R(glyph, 10, 8, 6, 2, Gold); P(glyph, 15, 8, Ink);
                R(glyph, 13, 10, 2, 3, Brass); R(glyph, 15, 10, 2, 2, Ink); P(glyph, 16, 11, Brass);
                P(glyph, 4, 8, SteelLight); P(glyph, 4, 10, SteelLight); P(glyph, 7, 8, C("fff0a0"));
                break;
        }
        var icon = glyph.GetRegion(glyph.GetUsedRect());
        var size = icon.GetSize();
        float scale = 23f / System.Math.Max(size.X, size.Y);
        icon.Resize(Mathf.RoundToInt(size.X * scale), Mathf.RoundToInt(size.Y * scale), Image.Interpolation.Nearest);
        return icon;
    }
}
