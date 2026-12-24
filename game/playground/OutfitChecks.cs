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
        using var review = Image.CreateEmpty(2 * Outfit.Width, Outfit.Height * 24, false, Image.Format.Rgba8);
        for (int column = 0; column < 2; column++)
        {
            if (column == 1) { items.Equip(0); items.Equip(1); }
            var strip = model.Strip(idle[2], items, 2, false);
            for (int frameIndex = 0; frameIndex < 24; frameIndex++)
            {
                var source = frameIndex == 0 ? strip : model.Strike(idle, jog, 2, false, frameIndex, frameIndex / 23f);
                review.BlitRect(source, new Rect2I(0, 0, Outfit.Width, Outfit.Height), new(column * Outfit.Width, frameIndex * Outfit.Height));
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
        CheckHolds();
        var frames = new Image[24];
        for (int t = 0; t < frames.Length; t++)
        {
            frames[t] = Image.CreateEmpty(8 * 80 + 60, 3 * 76 + 24, false, Image.Format.Rgba8);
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
        using var sheet = Image.CreateEmpty(24 * Outfit.Width, Outfit.Height * 8, false, Image.Format.Rgba8);
        var reference = OS.GetEnvironment("QUEST_REFERENCE");
        using var old = File.Exists(reference) ? Image.LoadFromFile(reference) : null;
        bool compare = old != null && !old.IsEmpty();
        if (compare && old.GetSize() != new Vector2I(24 * Outfit.Width, 8 * Outfit.Height)) throw new IOException("Wrong reference sheet size");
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
                var attacks = row == 0 ? checker.AttackStrip(idle, jog, d) : null;
                for (int t = 0; t < 24; t++)
                {
                    if (row < 2)
                    {
                        var offset = Vector2.Right.Rotated(d * Mathf.Pi / 4) * 86;
                        var pos = new Vector2I(120 - Outfit.Width / 2 + row * 240 + Mathf.RoundToInt(offset.X), 140 - Outfit.Foot + Mathf.RoundToInt(offset.Y));
                        runs[t].BlendRect(strip, new Rect2I(t * Outfit.Width, 0, Outfit.Width, Outfit.Height), pos);
                        var strike = checker.Strike(idle, jog, d, false, t, t / 23f);
                        if (row == 0 && compare)
                        {
                            var region = new Rect2I(t * Outfit.Width, d * Outfit.Height, Outfit.Width, Outfit.Height);
                            circles[t].BlendRect(old, region, pos);
                            circles[t].BlendRect(strike, new Rect2I(0, 0, Outfit.Width, Outfit.Height), pos + new Vector2I(240, 0));
                        }
                        if (row == 0)
                        {
                            using var cell = attacks.GetRegion(new Rect2I(t * Outfit.Width, 0, Outfit.Width, Outfit.Height));
                            if (!cell.GetData().AsSpan().SequenceEqual(strike.GetData())) throw new Exception("Cached attack mismatch");
                            if (cell.SavePng(Path.Combine(individual, $"{directions[d]}-{t:00}.png")) != Error.Ok)
                                throw new IOException("Sword frame export");
                            // Check the planted soles at their world pivot, excluding equipment.
                            for (int y = 45; y <= 47; y++) for (int x = 18; x < 30; x++)
                                    if (idle[d].GetPixel(t * 48 + x, y).A > 0 && strike.GetPixel(Outfit.Margin + x, Outfit.Top + y).A == 0)
                                        throw new Exception($"Lost planted foot {d} {t}");
                        }
                        sheet.BlitRect(strike, new Rect2I(0, 0, Outfit.Width, Outfit.Height), new(t * Outfit.Width, d * Outfit.Height));
                        if (!compare) circles[t].BlendRect(strike, new Rect2I(0, 0, Outfit.Width, Outfit.Height), pos);
                    }
                    var lineup = frames[t];
                    lineup.BlendRect(strip, new Rect2I(t * Outfit.Width, 0, Outfit.Width, Outfit.Height), new(d * 80, row * 76));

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
        string[] weapons={"sword","rusty-sword","axe","hammer","trident","crescent","winter","saber","rapier","thornlash","maul","fang","sting","starfall","dawnbringer","needle"};
        string[] shields={"shield","buckler","rusty-shield","sunmirror","greatshield"};
        string[] clothes={"cloak","tunic","armor","adventurer"};
        const int cellW=112,cellH=84,cols=5;
        var board=new Canvas(cols*cellW,5*cellH);
        board.Fill(Color.FromHtml("263044"));
        var model=new Outfit();
        Inventory Fresh(){var g=new Inventory();Array.Fill(g.Slots,"");return g;}
        void Cell(int index,Inventory gear,string id)
        {
            int x=index%cols*cellW,y=index/cols*cellH;
            var strip=model.Strip(idle[2],gear,2,false);
            board.BlendRect(strip,new Rect2I(0,0,Outfit.Width,Outfit.Height),new(x-20,y-8));
            ItemIcons.Draw(board,id,x+92,y+18);
        }
        int n=0;
        foreach(var weapon in weapons){var g=Fresh();g.Slots[Inventory.WeaponSlot]=weapon;Cell(n++,g,weapon);}
        foreach(var shield in shields){var g=Fresh();g.Slots[Inventory.WeaponSlot]="sword";g.Slots[Inventory.ShieldSlot]=shield;Cell(n++,g,shield);}
        foreach(var clothing in clothes){var g=Fresh();g.Slots[Inventory.WeaponSlot]="sword";g.Slots[Inventory.ClothingSlot]=clothing;Cell(n++,g,clothing);}
        string path=Path.Combine(output,"EquipmentGallery.png");
        if(board.SavePng(path)!=Error.Ok)throw new IOException(path);
        GD.Print("PASS isolated equipment gallery: weapons, shields and armor");
    }

    // Every weapon keeps its fists on the shaft and points at the target while it can hit.
    static void CheckHolds()
    {
        foreach (var profile in WeaponCombat.All) for (int d = 0; d < 8; d++)
            {
                string id = profile.Id, where = $"{id} {d}";
                for (int t = 0; t <= 60; t++) foreach (bool running in new[] { false, true })
                    {
                        foreach (var act in new[] { Act.Carry, new Act(Act.Kind.Swing, t / 60f), new Act(Act.Kind.Charge, t / 60f), new Act(Act.Kind.Release, t / 60f) })
                        {
                            if (act.Do == Act.Kind.Swing && WeaponRig.Bow(id)) continue;
                            float heading = d * Mathf.Pi / 4 + WeaponRig.Spin(id, act);
                            var hold = WeaponRig.Sample(id, d, act, running, t / 60f, Vector2.Zero);
                            if (hold.Both != (profile.Hands == 2)) throw new Exception("Hands on " + where);
                            foreach (bool right in new[] { true, false })
                            {
                                if (!right && !hold.Both) continue;
                                var arm = (right ? hold.Right : hold.Left) - WeaponRig.Shoulder(right, heading, Vector2.Zero);
                                if (new Vector2(arm.X, arm.Y).Length() > 21) throw new Exception($"Arm too long: {where} {act} {(right ? "right" : "left")} {arm}");
                            }
                        }
                    }
                if (WeaponRig.Bow(id)) continue;
                // Art that forgets its outline would fill the whole picture.
                int area = 0;
                for (int a = -34; a <= 34; a++) for (int c = -11; c <= 11; c++) if (HeldArt.At(id, a, c, -1) != null) area++;
                if (area is < 20 or > 330) throw new Exception($"Weapon outline {id} covers {area}");
                // The middle of the hit window, in ground space.
                bool late = id is "axe" or "hammer";
                float best = -1;
                for (float t = (late ? 10 : 8) / 23f; t <= 14 / 23f; t += .01f)
                {
                    var hit = WeaponRig.Sample(id, d, new Act(Act.Kind.Swing, t), false, 0, Vector2.Zero);
                    var tip = hit.Along(20);
                    best = Math.Max(best, new Vector2(tip.X - 24, tip.Z).Normalized().Dot(Vector2.Right.Rotated(d * Mathf.Pi / 4)));
                }
                if (best < .93f) throw new Exception($"Swing misses its target: {where} {best}");
            }
        GD.Print("PASS fists stay on every weapon and every swing crosses the target");
    }
}
