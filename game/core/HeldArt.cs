using Godot;
using System;
using Vector2=Point2;

/// <summary>Weapons at the size of the traveller. The relics share their shapes with the bag icons.</summary>
/// <remarks>a is measured up the shaft from the right fist, c across it. Negative c faces the light.</remarks>
static class HeldArt
{
    public const string Ink = "171320";
    /// <summary>Deaths, cut into the rusty sword.</summary>
    public static int Notches;
    /// <summary>The tide breathes out, so the trident's points glow.</summary>
    public static bool Tide;
    /// <summary>Heat in the maul, from 0 to 5.</summary>
    public static float Heat;

    /// <summary>Lights saved in Dawnbringer, from 0 to 3.</summary>
    public static int Light;

    /// <summary>The ends of the weapon, measured from the right fist.</summary>
    public static (float Butt, float Tip) Span(string id) => id switch
    {
        "axe" => (-13, 22), "hammer" => (-13, 23), "maul" => (-13, 23), "crescent" => (-13, 24), "trident" => (-11, 27),
        "winter" => (-10, 26), "rapier" => (-4, 25), "needle" => (-8, 32), "sting" => (-4, 16), "thornlash" => (-5, 5), _ => (-5, 23)
    };
    /// <summary>No part of the weapon is wider than this. Between From and To the limit is Wide, elsewhere Slim.</summary>
    /// <remarks>Most points around a weapon are empty, and this finds them without asking for a colour. Keep it in step with ItemIcons.Weapon.</remarks>
    public static (float From, float To, float Wide, float Slim) Girth(string id) => id switch
    {
        "sword" => (1.9f, 4.5f, 5.2f, 2.8f), "maul" => (12.8f, 99, 7.6f, 2), "crescent" => (5.3f, 99, 9.2f, 2), "trident" => (13.3f, 99, 7.3f, 2), "winter" => (2.4f, 99, 5.8f, 2),
        "rapier" => (-2.6f, 8, 5, 2), "needle" => (-6.6f, -.8f, 5.2f, 2.1f), "saber" => (2.4f, 99, 5, 2), "fang" => (2.4f, 99, 5.1f, 2),
        "dawnbringer" or "briar" => (2.8f, 7.2f, 6.8f, 3.5f), "sting" => (2.4f, 99, 4.7f, 2), "thornlash" => (0, 0, 0, 1.5f), _ => (0, 0, 0, 11)
    };
    /// <summary>These weapons cut with one side, so they roll in the hand to lead with it.</summary>
    public static bool Edged(string id) => id is "axe" or "saber" or "fang" or "sting";

    public static string At(string id, float a, float c, int light)
    {
        switch (id)
        {
            case "sword" or "rusty-sword":
                if (a is > -5 and < 2 && Math.Abs(c) < 1.4f) return a < -3.4f ? "ffc665" : c < 0 ? "aa583a" : "633030";
                if (id == "rusty-sword") return Rusted(a, c * 1.15f);
                return Sword(a, c);
            case "axe":
                return AxeHead.Pixel(Mathf.RoundToInt(a - 3), Mathf.RoundToInt(c)) ?? Shaft(a, c, 18);
            case "hammer":
                return ItemIcons.Hammer(Mathf.RoundToInt(a - 3), Mathf.RoundToInt(c)) ?? Shaft(a, c, 14);
            case "maul": return Hot(ItemIcons.Weapon(id, a - 3, c, -15), a);
            case "crescent": return ItemIcons.Weapon(id, a - 3, c, -15);
            case "trident":
                string point = ItemIcons.Weapon(id, a - 5.5f, c, -15.5f);
                return point != null && Tide && a > 18 ? a > 22 ? "ffffff" : "a8fbff" : point;
            case "winter": return a < 4 ? ItemIcons.Weapon(id, a, c, -9) : ItemIcons.Weapon(id, 4 + (a - 4) * .82f, c);
            case "rapier": return ItemIcons.Weapon(id, a < 4 ? a : 4 + (a - 4) * .86f, c);
            case "needle": return ItemIcons.Weapon(id, a < 3 ? a : 3 + (a - 3) * .66f, c);
            case "dawnbringer":
                string blade = ItemIcons.Weapon(id, a, c);
                // Each saved light fills one more third of the blade.
                return blade != null && a > 6 && a < 6 + Light * 5.8f ? Math.Abs(c) < 1.4f ? "ffffff" : "fff6b8" : blade;
            case "sting": return ItemIcons.Weapon(id, a < 3 ? a : 3 + (a - 3) * 1.4f, c * 1.2f);
            case "thornlash": return a is > -5 and < 5 && Math.Abs(c) < 1.4f ? Mathf.PosMod(a, 3) < 1 ? "245540" : c < 0 ? "a86539" : "6f3b2c" : null;
            default: return ItemIcons.Weapon(id, a, c);
        }
    }
    static string Shaft(float a, float c, float top)
    {
        if (a <= -13 || a >= top || Math.Abs(c) >= 1.5f) return null;
        if (a < -11) return "ffc665";
        // Leather wraps mark the two grips.
        if (a is > -3 and < 3 or > -11 and < -6) return Mathf.PosMod(a, 2) < 1 ? "4a2928" : "7a4632";
        return c < 0 ? "c98046" : "8a4c30";
    }
    // Each blow brings the metal closer to white.
    static string Hot(string ink, float a)
    {
        if (ink == null || a < 12 || Heat < 1) return ink;
        var warm = Canvas.Ink(ink).Lerp(Canvas.Ink(Heat >= 5 ? "ffe98a" : "ff8a3c"), Mathf.Min(.65f, Heat * .13f));
        return warm.ToHtml(false);
    }
    static string Rusted(float a, float c)
    {
        // RustyGear paints any point, so the outline is cut here. Its marks run from 2 to 18.
        int along = Mathf.RoundToInt(2 + (a - 2) * .78f), cross = Mathf.RoundToInt(c);
        // One notch for each death. The blade has room for five.
        if (cross == (along >= 12 ? 1 : 2) && along >= 7 && along < 7 + Mathf.Min(Notches, 5) * 2 && along % 2 == 1) return Ink;
        int half = along <= 5 ? 5 : along >= 18 ? 0 : along >= 16 ? 1 : along >= 12 ? 2 : 3;
        return along is >= 2 and <= 18 && Math.Abs(cross) <= half ? RustyGear.Blade(along, cross, -1) : null;
    }
    static string Sword(float a, float c)
    {
        float side = Math.Abs(c);
        if (a is >= 2 and < 4.4f && side < 5) return a < 3 ? "b97135" : side < 1.2f ? "9affee" : "ffdf83";
        float half = a > 18.5f ? (23.4f - a) * .52f : 2.4f;
        if (a < 4 || a > 23 || side > half) return null;
        return c < -.6f ? "ecffff" : c < .7f ? a > 16 ? "d8f2f8" : "91bbce" : c < 1.6f ? "7195ab" : "4e6b8f";
    }

    // A small closed fist. The thumb lies toward the blade.
    static readonly string[] Knuckles = { " hl ", "hlml", "lmmd", " dd " };
    public static void Fist(Vector2 grip, Action<int, int, string> dot)
    {
        int x = Mathf.RoundToInt(grip.X - .5f), y = Mathf.RoundToInt(grip.Y - .5f);
        for (int j = -2; j < 4; j++) for (int i = -2; i < 4; i++)
                if (i is > -2 and < 3 || j is > -2 and < 3)
                    if (!(i is -2 or 3 && j is -1 or 2) && !(j is -2 or 3 && i is -1 or 2)) dot(x + i, y + j, Ink);
        for (int j = 0; j < 4; j++) for (int i = 0; i < 4; i++)
                if (Knuckles[j][i] != ' ')
                    dot(x + i - 1, y + j - 1, Knuckles[j][i] switch { 'h' => "ffcd83", 'l' => "e09a58", 'm' => "a8512e", _ => "6b3226" });
    }

    /// <summary>Trail colours: the bright edge and the light behind it.</summary>
    public static (string Edge, string Wake) Trail(string id) => id switch
    {
        "winter" => ("f4ffff", "a7eaff"), "thornlash" => ("d3f58f", "7fc961"), "briar" => ("f0ffd8", "a8dc8c"), "sting" => ("eaff9c", "b8df62"),
        "dawnbringer" => ("fffbd6", "ffd977"), "maul" => ("fff3a8", "ff9951"), "crescent" => ("fff0d8", "ffb37c"),
        "trident" => ("d6ffff", "62dcec"), "saber" => ("f2ffff", "9deee6"), "fang" => ("f2fffa", "aee0d6"),
        "starfall" => ("f6ecff", "c4adff"), "needle" => ("ffffff", "f0cf7a"), "rusty-sword" => ("f1dbb5", "cf9665"), "axe" or "hammer" => ("fffdf0", "cfd9e4"), _ => ("fffdf0", "cfe9f4")
    };
}
