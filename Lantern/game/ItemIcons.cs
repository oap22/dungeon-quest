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
        "cloak" or "adventurer" => new[]{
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
        if (WeaponIcon(id)) PaintWeapon(id, Dot);
        if (id is "sunmirror" or "greatshield" or "armor") PaintEquipment(id, Dot);
        using var mask = art.GetRegion(new Rect2I(0, 0, 24, 24));
        for (int y = 1; y < 23; y++) for (int x = 1; x < 23; x++)
                if (mask.GetPixel(x, y).A > 0)
                    for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++)
                            if (mask.GetPixel(x + i, y + j).A == 0) Dot(x + i, y + j, "16121d");
        return art;
    }

    static bool WeaponIcon(string id) => id is "trident" or "crescent" or "winter" or "saber" or "rapier" or
        "thornlash" or "maul" or "fang" or "sting" or "starfall" or "dawnbringer";

    static void PaintWeapon(string id, System.Action<int,int,string> dot)
    {
        string metal = id switch { "winter" => "95dfff", "saber" => "8ffff0", "rapier" => "fff1bd",
            "thornlash" => "82d275", "maul" => "c9d8e0", "fang" => "c7f3ed", "sting" => "b9db58",
            "starfall" => "c4adff", "dawnbringer" => "ffe178", "crescent" => "ffb37c", _ => "55dcf3" };
        void Line(int x0,int y0,int x1,int y1,string c,int width=0)
        {
            int n=System.Math.Max(System.Math.Abs(x1-x0),System.Math.Abs(y1-y0));
            for(int i=0;i<=n;i++) { int x=x0+(x1-x0)*i/System.Math.Max(1,n), y=y0+(y1-y0)*i/System.Math.Max(1,n);
                for(int a=-width;a<=width;a++)for(int b=-width;b<=width;b++)dot(x+a,y+b,c); }
        }
        // Warm leather grip, dark wrapped haft, then the weapon's unmistakable head.
        Line(15,8,7,17,"211622",1); Line(15,8,7,17,"81432b");
        Line(13,10,10,13,"e6aa58"); Line(14,9,12,11,"402339");
        switch(id)
        {
            case "trident": Line(15,8,17,3,metal,1); Line(15,8,13,3,metal,1); Line(15,8,15,2,"e7ffff"); Line(15,8,19,6,metal); break;
            case "crescent": Line(15,8,20,3,metal,1); Line(20,3,21,7,metal); Line(20,3,17,2,metal); break;
            case "winter": Line(15,8,20,3,metal,1); Line(19,4,22,4,"d7faff"); Line(20,3,20,1,"fff1bd"); break;
            case "thornlash": Line(15,8,20,3,metal); Line(17,6,21,6,metal); Line(19,4,18,2,metal); break;
            case "maul": Line(15,8,18,7,"9fb2c5",2); Line(16,6,21,8,"d9e8e9",2); Line(18,7,18,9,"ff9c48"); break;
            case "starfall": Line(15,8,20,3,metal); Line(20,3,21,7,metal); Line(20,3,17,3,metal); Line(17,3,17,7,metal); dot(20,2,"fff1bd"); break;
            case "fang": Line(15,8,20,4,metal); Line(20,4,20,7,"fff0b4"); Line(17,6,21,5,"7ce4dd"); break;
            case "sting": Line(15,8,20,3,metal); Line(20,3,18,5,"ecff9a"); dot(21,2,"ecff9a"); break;
            default: Line(15,8,21,3,metal, id=="dawnbringer"?1:0); Line(19,4,21,5,"e9ffff"); break;
        }
    }

    static void PaintEquipment(string id, System.Action<int,int,string> dot)
    {
        if(id=="armor")
        {
            string[] rows={"    gggggg","   gsswssg","  gsbwwbsg","  gsbssbsg","   ggbbgg","  sbbbbbbs"," sbbgbbgbbs"," sbbbbbbbbs","  gggggg"};
            for(int y=0;y<rows.Length;y++)for(int x=0;x<rows[y].Length;x++)if(rows[y][x]!=' ')dot(x+4,y+7,Palette[rows[y][x]]);
            return;
        }
        bool mirror=id=="sunmirror"; int top=mirror?3:2, bottom=mirror?21:22;
        for(int y=top;y<=bottom;y++)
        {
            int half=mirror?8:9-(y-top)/3; if(half<3)half=3;
            for(int x=12-half;x<=12+half;x++)
            {
                bool edge=x==12-half||x==12+half||y==top||y==bottom;
                dot(x,y,edge?"211622":mirror?(x<12?"fff2a5":"56a9bc"):(x<12?"6f8998":"344957"));
            }
        }
        if(mirror){for(int k=0;k<4;k++){dot(12+k,7+k,"fffbd0");dot(11-k,14-k,"a7fff1");}dot(12,12,"ffffff");}
        else {for(int y=8;y<17;y++)dot(12,y,y%2==0?"c9d8e0":"637687");dot(12,5,"ffe08b");}
    }
}
