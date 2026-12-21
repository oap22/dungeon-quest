using Godot;
using System;
using System.IO;

public partial class Street
{
    // Match the south-facing tunic and axe used in the grip review.
    void CaptureGrips(string output)
    {
        var items = new Inventory();
        items.Equip(3);
        items.Equip(0);
        var model = new Outfit();
        using var review = Image.CreateEmpty(2 * Outfit.Width, 54 * 24, false, Image.Format.Rgba8);
        for (int column = 0; column < 2; column++)
        {
            if (column == 1) { items.Equip(0); items.Equip(1); }
            var strip = model.Strip(idle[2], items, 2, false);
            for (int frameIndex = 0; frameIndex < 24; frameIndex++)
            {
                var source = frameIndex == 0 ? strip : model.Strike(idle, jog, 2, false, frameIndex, frameIndex / 23f);
                review.BlitRect(source, new Rect2I(0, 0, Outfit.Width, 54), new(column * Outfit.Width, frameIndex * 54));
            }
        }
        if (review.SavePng(Path.Combine(output, "Grips.png")) != Error.Ok) throw new IOException("Grip review");
    }

    void CaptureGear(string output)
    {
        var individual = Path.Combine(output, "SwordFrames");
        Directory.CreateDirectory(individual);
        string[] directions = { "E", "SE", "S", "SW", "W", "NW", "N", "NE" };
        CaptureGrips(output);
        CaptureEquipmentGallery(output);
        var frames = new Image[24];
        for (int t = 0; t < frames.Length; t++)
        {
            frames[t] = Image.CreateEmpty(480, 194, false, Image.Format.Rgba8);
            frames[t].Fill(Color.FromHtml("30384a"));
        }
        var circles = new Image[24];
        for (int t = 0; t < 24; t++)
        {
            circles[t] = Image.CreateEmpty(480, 240, false, Image.Format.Rgba8);
            circles[t].Fill(Color.FromHtml("222134"));
            for (int deg = 0; deg < 720; deg++)
            {
                var axis = Vector2.Right.Rotated(Mathf.DegToRad(deg / 2f));
                foreach (int center in new[] { 120, 360 })
                {
                    void Mark(int r) => circles[t].SetPixel(center + Mathf.RoundToInt(r * axis.X), 120 + Mathf.RoundToInt(r * axis.Y), Color.FromHtml("423958"));
                    Mark(86);
                    if (deg % 90 == 0) for (int r = 8; r < 86; r++) Mark(r);
                }
            }
        }
        var runs = Array.ConvertAll(circles, image => image.GetRegion(new Rect2I(0, 0, 480, 240)));
        using var sheet = Image.CreateEmpty(24 * Outfit.Width, 54 * 8, false, Image.Format.Rgba8);
        var reference = OS.GetEnvironment("LANTERN_REFERENCE");
        using var old = File.Exists(reference) ? Image.LoadFromFile(reference) : null;
        bool compare = old != null && !old.IsEmpty();
        if (compare && old.GetSize() != new Vector2I(24 * Outfit.Width, 8 * 54)) throw new IOException("Wrong reference sheet size");
        var checker = new Outfit();
        var items = new Inventory();
        items.Equip(1);
        for (int row = 0; row < 3; row++)
        {
            if (row == 1) { items.Equip(21); items.Equip(0); items.Equip(3); }
            if (row == 2) { items.Equip(20); items.Equip(22); }
            for (int d = 0; d < 8; d++)
            {
                var strip = checker.Strip(jog[d], items, d, true);
                var rest = checker.Strip(idle[d], items, d, false);
                var attacks = row == 0 ? checker.AttackStrip(idle, jog, d) : null;
                for (int t = 0; t < 24; t++)
                {
                    if (row < 2)
                    {
                        var offset = Vector2.Right.Rotated(d * Mathf.Pi / 4) * 86;
                        var pos = new Vector2I(88 + row * 240 + Mathf.RoundToInt(offset.X), 93 + Mathf.RoundToInt(offset.Y));
                        var cutting = Outfit.CuttingDirection(d, row == 1, true, t);
                        if (cutting.Dot(offset.Normalized()) < .975f) throw new Exception("Reversed weapon");
                        runs[t].BlendRect(strip, new Rect2I(t * Outfit.Width, 0, Outfit.Width, 54), pos);
                        var strike = checker.Strike(idle, jog, d, false, t, t / 23f);
                        if (row == 0 && compare)
                        {
                            var region = new Rect2I(t * Outfit.Width, d * 54, Outfit.Width, 54);
                            circles[t].BlendRect(old, region, pos);
                            circles[t].BlendRect(strike, new Rect2I(0, 0, Outfit.Width, 54), pos + new Vector2I(240, 0));
                        }
                        if (row == 0)
                        {
                            using var cell = attacks.GetRegion(new Rect2I(t * Outfit.Width, 0, Outfit.Width, 54));
                            if (!cell.GetData().AsSpan().SequenceEqual(strike.GetData())) throw new Exception("Cached attack mismatch");
                            if (cell.SavePng(Path.Combine(individual, $"{directions[d]}-{t:00}.png")) != Error.Ok)
                                throw new IOException("Sword frame export");
                            // Check the planted soles at their world pivot, excluding equipment.
                            for (int y = 45; y <= 47; y++) for (int x = 26; x < 38; x++)
                                    if (rest.GetPixel(t * Outfit.Width + x, y).A > 0 && strike.GetPixel(x, y).A == 0)
                                        throw new Exception($"Lost planted foot {d} {t}");
                        }
                        sheet.BlitRect(strike, new Rect2I(0, 0, Outfit.Width, 54), new(t * Outfit.Width, d * 54));
                        if (!compare) circles[t].BlendRect(strike, new Rect2I(0, 0, Outfit.Width, 54), pos);
                    }
                    var lineup = frames[t];
                    lineup.BlendRect(strip, new Rect2I(t * Outfit.Width, 0, Outfit.Width, 54), new(d * 60 - 2, row * 64 + 5));

                }
            }
            if (row < 2 && sheet.SavePng(Path.Combine(output, row == 0 ? "Sword.png" : "Axe.png")) != Error.Ok)
                throw new IOException("Attack strip");
        }
        for (int t = 0; t < frames.Length; t++)
        {
            string path = Path.Combine(output, $"pose-{t:000}.png");
            if (frames[t].SavePng(path) != Error.Ok) throw new IOException(path);
            frames[t].Dispose();
            if (circles[t].SavePng(Path.Combine(output, $"circle-{t:000}.png")) != Error.Ok) throw new IOException(path);
            circles[t].Dispose();
            if (runs[t].SavePng(Path.Combine(output, $"carry-{t:000}.png")) != Error.Ok) throw new IOException(path);
            runs[t].Dispose();
        }
        GD.Print("PASS eight directions with three outfits");
        GetTree().Quit();
    }

    void CaptureEquipmentGallery(string output)
    {
        string[] weapons={"sword","rusty-sword","axe","hammer","trident","crescent","winter","saber","rapier","thornlash","maul","fang","sting","starfall","dawnbringer"};
        string[] shields={"shield","buckler","rusty-shield","sunmirror","greatshield"};
        string[] clothes={"cloak","tunic","armor"};
        const int cellW=88,cellH=70,cols=5;
        using var board=Image.CreateEmpty(cols*cellW,5*cellH,false,Image.Format.Rgba8);
        board.Fill(Color.FromHtml("263044"));
        var model=new Outfit();
        Inventory Fresh(){var g=new Inventory();Array.Fill(g.Slots,"");return g;}
        void Cell(int index,Inventory gear,string id)
        {
            int x=index%cols*cellW,y=index/cols*cellH;
            var strip=model.Strip(idle[2],gear,2,false);
            board.BlitRect(strip,new Rect2I(0,0,Outfit.Width,54),new(x+20,y+2));
            ItemIcons.Draw(board,id,x+66,y+18);
        }
        int n=0;
        foreach(var weapon in weapons){var g=Fresh();g.Slots[Inventory.WeaponSlot]=weapon;Cell(n++,g,weapon);}
        foreach(var shield in shields){var g=Fresh();g.Slots[Inventory.WeaponSlot]="sword";g.Slots[Inventory.ShieldSlot]=shield;Cell(n++,g,shield);}
        foreach(var clothing in clothes){var g=Fresh();g.Slots[Inventory.WeaponSlot]="sword";g.Slots[Inventory.ClothingSlot]=clothing;Cell(n++,g,clothing);}
        string path=Path.Combine(output,"EquipmentGallery.png");
        if(board.SavePng(path)!=Error.Ok)throw new IOException(path);
        GD.Print("PASS isolated equipment gallery: weapons, shields and armor");
    }
}
