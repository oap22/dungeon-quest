using Godot;
using System.Collections.Generic;

/// <summary>Original slot artwork. The same icons appear in the pack and saved loadouts.</summary>
public static class ItemIcons
{
    static readonly Dictionary<string, Image> Cache = new();
    public static void Draw(Canvas image, string id, int x, int y)
    {
        if (!Cache.TryGetValue(id, out var icon)) Cache[id] = icon = Build(id);
        image.BlendRect(icon, new Rect2I(0, 0, 24, 24), new(x - 12, y - 12));
    }

    /// <summary>Carve the outline of a missing item into an empty slot.</summary>
    public static void Ghost(Canvas image, string id, int x, int y)
    {
        if (!Cache.TryGetValue(id, out var icon)) Cache[id] = icon = Build(id);
        var wood = Canvas.Ink("7a5140");
        for (int j = 0; j < 24; j++) for (int i = 0; i < 24; i++)
                if (icon.GetPixel(i, j) is { A: 1 } c) image.Tint(x - 12 + i, y - 12 + j, wood, .16f + c.Luminance * .3f);
    }

    // Each non-space character is a pixel. Add a dark border after painting.
    static readonly Dictionary<char, string> Palette = new()
    {
        ['#'] = "211622",
        ['s'] = "7194b0",
        ['w'] = "efffff",
        ['i'] = "b1d8e1",
        ['b'] = "365e83",
        ['d'] = "1c324d",
        ['g'] = "ffda79",
        ['a'] = "bf792d",
        ['l'] = "ffd5a2",
        ['o'] = "eb8645",
        ['r'] = "c72e44",
        ['p'] = "ff7071",
        ['m'] = "79213a",
        ['k'] = "461d31",
        ['c'] = "bd6336",
        ['u'] = "673323",
        ['t'] = "29938c",
        ['h'] = "7ddfbb",
        ['f'] = "225261",
        ['v'] = "709333",
        ['y'] = "fff0ab",
        ['e'] = "b39564"
    };

    static string[] Pattern(string id) => id switch
    {
        "shield" => new[]{
            "       gg","    gggyyggg"," gggyyggggggaaa","gygggabbbaaagggga",
            "gydibbbbsbbbbbdaa","gadbbbbbsbbbbbdaa","gadbbbbbgbbbbbdaa",
            "gadbbbbgygbbbbdaa","gadbbsgyyygsbbdaa","gadbbgyaagggbbdaa",
            "gadbbsgaaaasbbdaa"," gadbbbgaabbbdaa"," gadbbbbgbbbbdaa",
            "  gadbbbgbbbdaa","   gadbbgbbdaa","    gadbgbdaa","     gadgdaa",
            "      gadaa","       gaa","        a"},
        "buckler" => new[]{
            "     ggggga","   ggyygggaaa","  gyauuuuucaaa"," gyaocccucccuaa",
            " gaoouccucccuua","gyouucggggacuuaa","gacccgyyygauuuaa",
            "gacugyyggaaauuaa","gacuggggaaaauuaa","gacuugaaaaucuuaa",
            "gacuuuaaaaucuuaa"," gacccuccuccuaa"," gauuuuccuuuaaa",
            "  gaaauuuuaaaa","   ggaaaaaaaa","     aaaaaa"},
        "cloak" => new[]{
            "      pprrr","     prrrrmm","    prrmmmmm","    rrkkkkkm","    rmkkkkkm",
            "   prrmmkkmmr","  prrrrmggmrrm","  prmmrgyagrmm"," rrrmrmmgamrrmm",
            " prrrmmrmkmrrmm"," prrmmrrmkmrrmmm"," rrmmrrmmkmmrrmm",
            " rrmmrrmmkmmrrmmm"," rmmprrmmkkmrrmmm","rrmmrrmmkkkmmrrmm",
            "rmmrrrmmkkkmmrrmmm","rmmrrmm kk  mmmmmm","mm rmm        mmm"},
        "tunic" => new[]{
            "     gg    aa","   hhtggkkgaatt","  httttaggaattff"," httftttggttttfff",
            " httftttgattttfff","htttftttgattttffff","ggggftttgatttfaaaa",
            "aaaa tttgatttf aaaa","     tttgatttf","     uccggguuu","     uccgaguuu",
            "     tttttttff","    httttfttfff","    httttfttfff","    ggggggaaaaa"},
        "potion" => new[]{
            "     llcc","     occu","    wiiiis","    sbbbbd","     wbbs","     ibbs",
            "    wibbbs","   wibbbbss","  wiibbbbbss"," wipprrrrppss"," wwpprrrrrrms",
            " iwprrrrrrmms"," ipprrrrrmmms"," sprrrrrmmmms","  srrrrmmmms",
            "   smmmkmms","    siiiss"},
        "bread" => new[]{
            "      gggggg","    ggyyggggga","  ggyyacggacgga"," gyggaacggacggaa",
            "gyggacgggacgggaaa","ggggacggacgggaaaa","gggaagggaggggaacc",
            "aggggggggggaacccu"," caaaaaaaaaccccu","   uccccccccuu"},
        "coin" => new[]{
            "   ggggg","  gyyygga"," gyggaagaa"," gygayagaa"," gygayagaa",
            " gggaaggaa","  aggggaa","   aaaaa"},
        "apple" => new[]{
            "       u    hvv","       c  hvvvv","        uvvvv","        u",
            "    pprrurrpp","  ppprrrmrrrpm"," ppplprrrrrrrmm"," pwlprrrrrrrrmm",
            " pplprrrrrrrrmmm"," prrrrrrrrrrrmmm"," prrrrrrrrrrmmmm"," rrrrrrrrrmmmmmm",
            "  rrrrrrrmmmmmm","   rrrrmmmmmmm","    rmmm  mmm"},
        "map" => new[]{
            "     yy","   yyyye       yy"," yyyyyeee   yyyee","yyyyyyeeeeeyyyyle",
            "yylvyyeeeeeyyyyle","ylyvvyeeeeeyryrye","ylvvvyeeeeeyyryye",
            "ylyyyyeeeeeyryrye","ylyyyyeecreyyyyye","ylyyyyeceeeiyyyle",
            "ylyryrceeeeiyvvle","ylyryyeeeeeiyvvye","yyyyyyeeeeeiyyyle",
            "yyyyyyeeeeeyyy","yy     eeeey","         ee"},
        "lantern" => new[]{
            "     gga","    g  aa","    g  aa","    a  aa","    gggaa","   gcggaaa",
            "  gggaaaaaa"," ggggggggaaa"," auuuuuuuuua"," gaiiooooaua"," gaioyrooaua",
            " gaioyyooaua"," gaoyywyoaua"," gaoywwyoaua"," gayyyyyyaua"," auuuuuuuuua",
            " ggggggggaaa","ggaaaaaaaaaaa"," auuuuuuuuua"},
        "key" => new[]{
            "           gggg","          gyggga","         gygaaaa","         gg   aa",
            "         gg   aa","         ggaaaa","        ggggga","       ggaa",
            "      ggaa","     ggaa","    ggaa","   ggaagg","  gga  aa"," ggaag",
            "gga  a"," aa"},
        _ => System.Array.Empty<string>()
    };

    internal static string Hammer(int along,int cross)
    {
        if(along<10 || along>19 || System.Math.Abs(cross)>8)return null;
        if(along is 10 or 19 || System.Math.Abs(cross)==8)return "241d32";
        if(System.Math.Abs(cross) is 5 or 6)return along>=16?"ffd57b":"b45931";
        if(along==15 && System.Math.Abs(cross)<3)return "82ffff";
        return along>16?"bad4da":along<13?"3b425b":"688197";
    }
    static Image Build(string id)
    {
        var art = Image.CreateEmpty(24, 24, false, Image.Format.Rgba8);
        void Dot(int x, int y, string hex) { if (hex != null) art.SetPixel(x, y, Color.FromHtml(hex)); }
        if (id == "rusty-shield")
            KiteShield.Paint(2, new(11, 11), 0, Dot, true);
        else if (id is "sword" or "rusty-sword" or "axe" or "hammer")
        {
            bool axe = id is "axe" or "hammer";
            for (int y = 1; y < 23; y++) for (int x = 1; x < 23; x++)
                {
                    int along = Mathf.RoundToInt((x - y) * .707f) + 8;
                    int across = Mathf.RoundToInt((x + y - 23) * .707f);
                    int edge = System.Math.Abs(across);
                    string c = null;
                    if (along >= -5 && along <= (axe ? 14 : 3) && edge <= 1)
                        c = along == -5 ? "ffcb63" : across == -1 ? "d88e45" : "75362c";
                    if(id=="hammer") c=Hammer(along,across) ?? c;
                    else if (axe) c = AxeHead.Pixel(along, across) ?? c;
                    else
                    {
                        if (along is >= 3 and <= 20 && edge <= (along > 18 ? 0 : along > 16 ? 1 : 2))
                            c = across < 0 ? "efffff" : across == 0 ? "afd3e2" : across == 1 ? "668caa" : "3f5374";
                        if (along is 2 or 3 && edge <= 5) c = along == 3 ? "ffda7a" : "ab5b28";
                        if (along is 2 or 3 && edge <= 1) c = along == 3 ? "93ffea" : "198b91";
                    }
                    if (id == "rusty-sword" && c != null && along >= 2)
                        c = RustyGear.Blade(along, across, -1);
                    Dot(x, y, c);
                }
        }
        else
        {
            var rows = Pattern(id);
            int width = 0;
            foreach (var row in rows) width = System.Math.Max(width, row.Length);
            for (int y = 0; y < rows.Length; y++) for (int x = 0; x < rows[y].Length; x++)
                    if (rows[y][x] != ' ') Dot((24 - width) / 2 + x, (24 - rows.Length) / 2 + y, Palette[rows[y][x]]);
        }
        if (Heads.ContainsKey(id)) PaintWeapon(id, Dot);
        if (id is "sunmirror" or "greatshield" or "armor") PaintPlate(id, Dot);
        if (id == "adventurer") PaintNightCloak(Dot);
        PaintFind(id, Dot);
        if (id.StartsWith("life-")) PaintBlessing(Relics["relic-" + id[5..]], Dot);
        Finish(art);
        return art;
    }

    // One light from the upper left, a rim tinted by the material and a small shadow.
    static void Finish(Image art)
    {
        var cut = new Canvas(art);
        Canvas.Forget(art);
        bool Solid(int x, int y) => x is >= 0 and < 24 && y is >= 0 and < 24 && cut.GetPixel(x, y).A > 0;
        var night = Canvas.Ink("110e1c");
        for (int y = 0; y < 24; y++) for (int x = 0; x < 24; x++)
            {
                if (Solid(x, y))
                {
                    var c = cut.GetPixel(x, y);
                    if (!Solid(x - 1, y - 1)) c = c.Lerp(Colors.White, .22f);
                    else if (!Solid(x + 1, y + 1)) c = c.Lerp(night, .3f);
                    art.SetPixel(x, y, c);
                    continue;
                }
                Color? near = null;
                for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++)
                        if (Solid(x + i, y + j)) near ??= cut.GetPixel(x + i, y + j);
                if (near is { } ink) art.SetPixel(x, y, ink.Lerp(night, .88f));
                else if (Solid(x - 2, y - 2) || Solid(x - 1, y - 2)) art.SetPixel(x, y, new Color(night, .4f));
            }
    }

    // Four flat tones per material, from the lit side to the foot.
    static readonly Dictionary<string, string[]> Heads = new()
    {
        ["trident"] = ["d6ffff", "62dcec", "2c93b3", "1c5577"],
        ["crescent"] = ["fff0d8", "ffb37c", "b9603f", "6d3034"],
        ["winter"] = ["f4ffff", "a6e4ff", "5b9fd8", "36609c"],
        ["saber"] = ["f2ffff", "9deee6", "4fa9b5", "2d6684"],
        ["rapier"] = ["fffff2", "e6dcc0", "a79b94", "655f72"],
        ["needle"] = ["ffffff", "dbe6ee", "8fa3b8", "566880"],
        ["briar"] = ["f0ffd8", "a8dc8c", "4c9a68", "2a5a4a"],
        ["thornlash"] = ["d3f58f", "7fc961", "3f8a4c", "245540"],
        ["maul"] = ["dbe6ea", "93a5b4", "566477", "333a50"],
        ["fang"] = ["f2fffa", "aee0d6", "639ba4", "3a6076"],
        ["sting"] = ["eaff9c", "a9c94b", "68842f", "3c5230"],
        ["starfall"] = ["f6ecff", "c4adff", "7e68c8", "4b3c86"],
        ["dawnbringer"] = ["fffbd6", "ffe178", "e09b3c", "955530"]
    };

    static readonly string[] gold = ["fff0b0", "ffcf6a", "c17c35", "744029"], wood = ["e0a05c", "a86539", "6f3b2c", "482630"];
    // a runs up the weapon, c runs across it. Negative c faces the light.
    static string Tone(string[] ramp, float c, float half) => ramp[(int)System.Math.Clamp((c / half + 1) * 2, 0, 3)];

    /// <summary>The colour of a weapon at a point, or null outside it. The bag and the hand share it.</summary>
    /// <param name="butt">Where the shaft ends. A held two-handed weapon has a longer shaft than its icon.</param>
    internal static string Weapon(string id, float a, float c, float butt = -5.6f)
    {
        var metal = Heads[id];
        float side = System.Math.Abs(c);
        bool onehand = id is "saber" or "fang" or "sting";
        float haft = id switch { "trident" => 10, "crescent" => 12, "maul" => 11, "starfall" or "needle" => -9, "winter" => 5, _ => 3.6f };
        string ink = null;
        if (a > butt && a < haft && side < 1.5f) ink = (int)(a - butt + 3.4f) % 3 == 0 && a < 4 ? wood[3] : Tone(wood, c, 1.5f);
        if (a > butt - 1 && a < butt + 1.4f && side < 1.7f && haft > 0) ink = Tone(gold, c, 1.7f);
        if ((onehand || id == "winter") && a is >= 2.6f and < 4.8f && side < (onehand ? 4 : 5.6f)) ink = Tone(gold, c, 4);
        ink = Head(a, c) ?? ink;
        if (id is "saber" or "winter" && a is >= 2.6f and < 4.6f && side < 1.2f) ink = "5fe6d8";
        return ink;

        string Head(float a, float c)
        {
            float side = System.Math.Abs(c), bend;
            switch (id)
            {
                case "trident":
                    if (a is >= 8 and < 10.4f && side < 6.8f) return Tone(metal, a < 9 ? 1 : -1, 2);
                    if (a is >= 9 and < 17 && System.Math.Abs(side - 5.6f) < 1.5f - System.Math.Max(0, a - 14.5f) * .5f) return Tone(metal, side * System.Math.Sign(c) - 5.6f * System.Math.Sign(c), 1.5f);
                    return a is >= 9 and < 21.5f && side < 1.9f - System.Math.Max(0, a - 17.5f) * .45f ? Tone(metal, c, 1.7f) : null;
                case "crescent":
                    float outer = new Vector2(a - 11.5f, c).Length(), inner = new Vector2(a - 16.4f, c).Length();
                    if (outer < 9 && inner > 7.6f) return outer > 7.6f ? metal[0] : inner < 9 ? metal[3] : Tone(metal, c, 8);
                    return a is >= 5.5f and < 8 && side < 3 ? Tone(gold, c, 3) : null;
                case "winter":
                    bend = (a > 17 ? (22 - a) * .7f : 2.9f) + (a % 4 < 1.4f && a < 17 ? 1.1f : 0);
                    return a is >= 5 and < 22 && side < bend ? side < .6f ? metal[1] : Tone(metal, c, bend) : null;
                case "saber":
                    bend = (a - 4) * (20 - a) * .045f;
                    return a is >= 4 and < 22 && System.Math.Abs(c + bend) < (a > 17 ? (22.5f - a) * .4f : 1.9f) ? Tone(metal, c + bend, 1.9f) : null;
                case "rapier":
                    if (a is >= 5 and < 22 && side < 1.05f) return Tone(metal, c, 1.05f);
                    float cup = new Vector2(a - 2.4f, c).Length();
                    return cup is < 4.8f and > 3 ? Tone(gold, c - a + 2, 5) : null;
                case "needle":
                    // The gold thread goes through the eye and hangs from it.
                    if (a is > -6.4f and < -1 && System.Math.Abs(c - 2.6f - 1.5f * System.MathF.Sin(a * 1.4f)) < .8f || a is > -5 and < -3.4f && side < 3) return gold[a < -3 ? 1 : 0];
                    if (a is > -5.6f and < -1.4f && side < .7f) return "1a1830";
                    float thin = a < 0 ? 1.9f : a > 15 ? (22.6f - a) * .16f : 1.2f;
                    return a is > -7 and < 22 && side < thin ? Tone(metal, c, thin) : null;
                case "thornlash":
                    bend = 3.4f * System.MathF.Sin((a - 3) * .62f);
                    if (a is >= 3 and < 21.5f && System.Math.Abs(c - bend) < 1.5f - System.Math.Max(0, a - 17) * .22f) return Tone(metal, c - bend, 1.5f);
                    return a is > 5 and < 20 && a % 3 < 1 && System.Math.Abs(c - bend) < 2.9f ? metal[0] : null;
                case "maul":
                    if (a is < 10 or > 19.5f || side > 7.4f) return null;
                    if (side < 2.1f && a is > 12 and < 17.6f) return a > 15.5f ? "fff3a8" : a > 13.5f ? "ffb04a" : "e2622f";
                    return side is > 4.6f and < 5.8f ? Tone(gold, c, 7) : a > 18.3f ? metal[0] : Tone(metal, c - (a - 14) * .5f, 7);
                case "fang":
                    bend = 1.6f + (a - 4) * .19f;
                    return a is >= 4 and < 21 && c > -1.7f - (a - 4) * .04f && c < bend && c < (20.5f - a) * 1.5f - 1 ? c > bend - 1.3f ? metal[0] : Tone(metal, c, 3) : null;
                case "sting":
                    bend = -(a - 4) * (a - 4) * .022f;
                    if (a is < 3.5f or > 21 || System.Math.Abs(c - bend - 2) > 3.3f - (a - 4) * .19f) return null;
                    return a > 16 ? metal[0] : a % 3 < .8f ? metal[3] : Tone(metal, c - bend - 2, 3);
                case "starfall":
                    float limb = new Vector2(a - 4, c).Length();
                    if (side < 10.4f && a > 8 && limb is > 10.4f and < 13) return side < 2 ? Tone(gold, c, 2) : limb > 12.2f ? metal[0] : Tone(metal, c, 9);
                    return side < 10 && a is > 7.6f and < 8.7f ? "e9e2ff" : null;
                default:
                    if (a is >= 3 and < 5.2f && side < 6.4f || a is >= 5 and < 7 && side is > 4.6f and < 6.6f) return Tone(gold, c, 6);
                    bend = a > 18 ? (22.4f - a) * .75f : 3.1f;
                    return a is >= 5 and < 22 && side < bend ? side < .8f ? "ffffff" : Tone(metal, c, bend) : null;
            }
        }
    }

    static void PaintWeapon(string id, System.Action<int, int, string> dot)
    {
        for (int y = 1; y < 23; y++) for (int x = 1; x < 23; x++)
                dot(x, y, Weapon(id, (x - y) * .707f + 8, (x + y - 23) * .707f));
    }

    // Lit face, body, shade and foot of each relic stone.
    internal static readonly Dictionary<string, string[]> Relics = new()
    {
        ["relic-spring"] = ["f4ffe0", "b8e07a", "e08aa0", "8a4668"],
        ["relic-growth"] = ["dcffe0", "5fdc9c", "2a946a", "1a5248"],
        ["relic-flame"] = ["fff0b0", "ffa840", "d8542c", "7a2430"],
        ["relic-tides"] = ["dcffff", "5fc8e4", "2c7cb0", "20426e"],
        ["relic-memory"] = ["fff6cc", "f0c45c", "b87a34", "6a4030"],
        ["relic-winter"] = ["ffffff", "b4e2f8", "6c9cd4", "40588e"],
        ["relic-valor"] = ["ffe8e0", "e8787c", "a83450", "581c3c"]
    };

    /// <summary>A life blessing: a red heart in a gold setting around one stone in the guardian's color.</summary>
    static void PaintBlessing(string[] stone, System.Action<int, int, string> dot)
    {
        static bool Heart(float u, float v, float size)
        {
            u /= size; v /= size;
            float side = System.Math.Abs(u);
            return new Vector2(side - 4, v + 3).Length() < 4.8f || v is > -3 and < 7 && side < 8.4f - (v + 3) * .82f;
        }
        for (int y = 1; y < 23; y++) for (int x = 1; x < 23; x++)
            {
                float u = x - 11.5f, v = y - 11.5f, g = v + .5f, side = System.Math.Abs(u), high = System.Math.Abs(g);
                // The stone is wide enough to be known by its colour alone.
                float gem = System.Math.Max(System.Math.Max(side, high), (side + high) * .74f);
                string ink = gem < 4.1f ? u + g < -4 ? "ffffff" : u + g < -1.5f || g < -2.4f ? stone[0] : u + g < 3.2f ? stone[1] : stone[2]
                    : gem < 5.1f ? u + g < 0 ? "ffe08a" : "9a5c28"
                    : Heart(u, v, 1) ? new Vector2(u + 5.4f, v + 5).Length() < 1.7f ? "ffc0b0" : u - v * .3f < 5.4f ? u + v < -8 ? "f86a66" : "e23c4c" : "a02040"
                    : Heart(u, v, 1.2f) ? u + v < -2 ? "ffe08a" : u + v < 6 ? "d09040" : null : null;
                if (ink == null && Heart(u, v, 1.2f)) { dot(x, y, Color.FromHtml("a8692e").Lerp(Color.FromHtml(stone[2]), .4f).ToHtml(false)); continue; }
                if (ink != null) dot(x, y, ink);
            }
    }

    /// <summary>The Adventurer's Cloak: night blue, open on the right, with seven stitched stars.</summary>
    static void PaintNightCloak(System.Action<int, int, string> dot)
    {
        string[] wool = ["131a34", "16203f", "21386f", "3560a8", "6c9de0"];
        for (int y = 1; y < 23; y++) for (int x = 1; x < 23; x++)
            {
                float v = y - 11.5f, middle = 10.5f + (v + 9) * .1f, half = v < -7 ? 3.6f + (v + 9.5f) * .7f : 5.4f + (v + 7) * .32f, u = x - middle;
                // The hem ends in three long points that drift to the right.
                float hem = 7.2f + 3.2f * System.MathF.Abs(System.MathF.Sin((u + 1.5f) * .52f));
                if (v < -10 || v > hem || System.Math.Abs(u) > half) continue;
                float gap = u - 1 - (v + 5) * .16f;
                bool open = v > -4 && gap > 0 && gap < (v + 5) * .3f;
                int tone = open ? 0 : (int)System.Math.Clamp(3.6f - (u / half + 1) * 1.15f + 1.1f * System.MathF.Sin(u * 1.5f - v * .22f), 1, 4);
                // The hood lies folded round the neck.
                if (v < -5) tone = v < -8 ? u < 0 ? 4 : 3 : System.Math.Abs(u) < 2.4f && v < -6 ? 0 : u < 0 ? 3 : 2;
                dot(x, y, wool[tone]);
            }
        foreach (var (x, y) in new[] { (6, 10), (9, 9), (4, 14), (8, 14), (6, 18), (10, 18), (18, 15) }) dot(x, y, "ffe08a");
        foreach (var (x, y, hex) in new[] { (10, 6, "fff0b0"), (11, 6, "ffcf6a"), (10, 7, "ffcf6a"), (11, 7, "c17c35"), (12, 7, "744029"), (9, 6, "ffcf6a") }) dot(x, y, hex);
    }

    /// <summary>Things found in halls that never lie in the bag.</summary>
    static void PaintFind(string id, System.Action<int, int, string> dot)
    {
        bool relic = Relics.TryGetValue(id, out var stone);
        if (!relic && id is not ("heart" or "gear" or "seal" or "flame" or "star" or "hook" or "greaves")) return;
        for (int y = 1; y < 23; y++) for (int x = 1; x < 23; x++)
            {
                float u = x - 11.5f, v = y - 11.5f, side = System.Math.Abs(u), r = new Vector2(u, v).Length();
                string ink = null;
                if (relic)
                {
                    // A long cut stone in a gold collar.
                    float half = v < -4 ? (v + 10.5f) * 1.05f : (10.5f - v) * .48f;
                    if (v is > -10.5f and < 10.5f && side < half) ink = v < -4 ? u < 0 ? stone[0] : stone[1] : side < half * .34f ? stone[0] : u < 0 ? stone[1] : stone[2];
                    if (ink != null && v > 5) ink = u < 0 ? stone[2] : stone[3];
                    if (v is >= -4.6f and < -2.6f && side < 8.4f) ink = u < 0 ? "ffe08a" : "b9742e";
                }
                else switch (id)
                    {
                        case "heart":
                            float lobe = new Vector2(side - 4, v + 3).Length();
                            if (lobe < 4.8f || v > -3 && side < 8.4f - (v + 3) * .82f && v < 7) ink = u + v < -7 ? "ffd6c8" : u - v * .3f < 3 ? "f0525a" : "a82444";
                            break;
                        case "gear":
                            float tooth = System.MathF.Cos(System.MathF.Atan2(v, u) * 8) > 0 ? 10 : 7.6f;
                            if (r < tooth && r > 3) ink = r > 7.2f ? "b9794a" : r < 4.4f ? "7a4a34" : u + v < 0 ? "e8b070" : "a0663e";
                            break;
                        case "seal":
                            if (r < 9.6f) ink = r > 7.6f ? u + v < 0 ? "ffe49a" : "a8692e" : u + v < 0 ? "c98f48" : "a87038";
                            if (r < 7 && (side < 1 || System.Math.Abs(v) < 1 || System.Math.Abs(side - System.Math.Abs(v)) < .8f && r < 5)) ink = "fff0b0";
                            break;
                        case "flame":
                            float wide = v > 2 ? 7 - (v - 2) * .55f : (v + 11) * .54f;
                            if (v is > -10.5f and < 9 && side < wide) ink = side < wide * .36f && v > -1 ? "fff6bc" : side < wide * .7f && v > -6 ? "ffb040" : "dd4c2a";
                            break;
                        case "star":
                            if (side * System.Math.Abs(v) < 7.5f && r < 10.4f) ink = r < 3.4f ? "ffffff" : u + v < 0 ? "d6f4ff" : "7fb8e4";
                            break;
                        case "hook": ink = Grapnel(x, y); break;
                        case "greaves": ink = Greave(x - 14.5f, y - 1) is { } near && !(Greave(x - 7.5f, y - 2) != null) ? near : Greave(x - 7.5f, y - 2); break;
                    }
                if (ink != null) dot(x, y, ink);
            }
    }

    // How far a pixel lies from a line, and how far along it.
    internal static float Near(float x, float y, params float[] p)
    {
        float best = 99;
        for (int i = 0; i + 3 < p.Length; i += 2)
        {
            var a = new Vector2(p[i], p[i + 1]);
            var way = new Vector2(p[i + 2], p[i + 3]) - a;
            var from = new Vector2(x, y) - a;
            best = System.Math.Min(best, (from - way * System.Math.Clamp(from.Dot(way) / way.LengthSquared(), 0, 1)).Length());
        }
        return best;
    }
    /// <summary>The Tidehook: an iron grapnel with three barbed claws on a rope.</summary>
    internal static string Grapnel(float x, float y)
    {
        string Iron(float lit) => lit < -1 ? "eefaf6" : lit < 1 ? "a8cace" : lit < 3 ? "6c929c" : "456370";
        // The claw that points at the viewer lies over the shaft.
        if (Near(x, y, 16.6f, 6.4f, 14, 8, 13.4f, 12) < 1.1f) return y > 10 ? "eefaf6" : Iron(x + y - 23);
        if (Near(x, y, 17, 6, 12.6f, 2.4f, 8, 2.8f, 5.6f, 6.6f) < 1.2f) return Iron(x + y - 14);
        if (Near(x, y, 5.4f, 7, 8.4f, 7) < .8f) return "c4dcdc";
        if (Near(x, y, 17, 6, 20.6f, 10.4f, 20.2f, 15, 16.4f, 17.4f) < 1.2f) return Iron(x + y - 31);
        if (Near(x, y, 16, 17.6f, 16, 14.6f) < .8f) return "8ab0b8";
        if (Near(x, y, 18, 5, 8.6f, 14.4f) < 1.2f) return Iron((x + y - 23) * 1.6f);
        float ring = new Vector2(x - 6.6f, y - 16.4f).Length();
        if (ring is > 1.2f and < 2.8f) return x + y < 22 ? "ffda84" : "a8692e";
        // The rope makes two loops below the ring and runs off the lower left.
        float rope = Near(x, y, 7, 18.6f, 10.6f, 18.8f, 12.4f, 20.4f, 10.6f, 22, 5, 22, 1, 21);
        rope = System.Math.Min(rope, Near(x, y, 5, 18, 2, 17.4f, 1, 19));
        return rope < .95f ? (int)(x + y) % 3 == 0 ? "80502f" : y < 20 ? "e6c48a" : "bd9058" : null;
    }
    /// <summary>One of the greaves, turned a little to the left. (0,0) is the middle of the knee.</summary>
    internal static string Greave(float u, float v)
    {
        string Steel(float lit) => lit < -2.2f ? "f0fbff" : lit < 0 ? "b8d8e8" : lit < 2 ? "84a8c4" : "4d6d90";
        float knee = new Vector2(u * .95f, v - 4).Length();
        if (knee < 4.1f) return knee > 3.2f && v > 4 ? "a8692e" : knee < 1.2f ? "ffe49a" : Steel(u + v - 4);
        // The calf swells behind the shin and narrows at the ankle.
        float back = v < 9 ? 3.4f + (v - 6) * .3f : 4.3f - (v - 9) * .34f, front = -2.8f + (v > 13 ? .3f : 0);
        if (v is > 6 and < 17 && u > front && u < back)
        {
            if (v is >= 10 and < 12) return v < 11 ? u < 0 ? "ffda84" : "c98440" : "744029";
            return System.Math.Abs(u + .6f) < .6f ? "f0fbff" : Steel(u * 1.1f + .2f);
        }
        // The foot steps out to the left.
        if (v is >= 17 and < 21 && u < 2.8f && u > (v < 18 ? -3.4f : v < 19 ? -5 : -6)) return v >= 20 ? "38506e" : v < 18 ? "ffda84" : u < -3 ? "d8eef8" : u < 0 ? "9cc4dc" : "5c7c9e";
        return null;
    }

    static void PaintPlate(string id, System.Action<int, int, string> dot)
    {
        for (int y = 1; y < 23; y++) for (int x = 1; x < 23; x++)
            {
                float u = x - 11.5f, v = y - 11.5f, side = System.Math.Abs(u);
                string ink = null;
                if (id == "sunmirror")
                {
                    float r = new Vector2(u, v).Length();
                    bool ray = r < 11 && (side < 1 || System.Math.Abs(v) < 1 || System.Math.Abs(side - System.Math.Abs(v)) < 1);
                    if (r < 9.2f || ray) ink = u + v < -5 ? "fff0b0" : u + v < 4 ? "f0b652" : "a8662f";
                    if (r < 6.9f) ink = u + v < -6 ? "3f7f9d" : u + v < -2 ? "7fc4d4" : u + v < .5f ? "f4ffff" : u + v < 2.5f ? "a9e6e8" : u + v < 6 ? "5ba5bd" : "37708f";
                }
                else if (id == "greatshield")
                {
                    float half = v < 3 ? 8.6f : 8.6f - (v - 3) * (v - 3) * .115f;
                    if (System.Math.Abs(v) > 10.6f || side > half) continue;
                    bool rim = side > half - 1.7f || v < -9;
                    bool cross = side < 1.2f || System.Math.Abs(v + 3) < 1.2f;
                    ink = rim ? u < 0 || v < -9 ? "ffd98a" : "a8693a" : cross ? u + v < -1 ? "fff0c0" : "cf8f48"
                        : u < -4 ? "9db7c6" : u < 0 ? "6f8ba3" : u < 4 ? "4d657f" : "384a63";
                    if (new Vector2(u, v + 3).Length() < 2.6f) ink = u + v < -3 ? "ffffff" : "e2a24e";
                }
                else
                {
                    // Pauldrons, gorget, breastplate and a belted fauld.
                    float half = v < -4 ? 10.4f : v < 4 ? 6.8f - (v + 4) * .18f : 5.6f + (v - 4) * .45f;
                    if (v is < -8.5f or > 9.5f || side > half || v < -6.5f && side is < 3 or > 9 || v is > -5 and < -3 && side is > 6.9f and < 7.6f) continue;
                    ink = side > 7 ? v < -6 ? "f2fbff" : u < 0 ? "a8bfcd" : "6d839b"
                        : u < -4 ? "c9dbe4" : u < -1 ? "98b0c2" : u < 3 ? "6f87a0" : "4a5d78";
                    if (side < 1 && v < 4) ink = "ffd98a";
                    if (v is > 3.6f and < 5.4f) ink = u < 0 ? "d9984c" : "8f5733";
                    if (v > 5.4f && (int)(side + .5f) % 3 == 0) ink = "3a4a63";
                    if (v is > -7 and < -5 && side < 4) ink = u < 0 ? "ffd98a" : "b97a3e";
                }
                dot(x, y, ink);
            }
    }
}
