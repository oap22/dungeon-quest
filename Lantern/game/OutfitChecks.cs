using Godot;
using System;
using System.IO;

public partial class Street
{
    void CaptureGear(string output)
    {
        var frames = new Image[24];
        for (int t = 0; t < frames.Length; t++)
        {
            frames[t] = Image.CreateEmpty(480, 194, false, Image.Format.Rgba8);
            frames[t].Fill(Color.FromHtml("30384a"));
        }
        var checker = new Outfit();
        var items = new Inventory();
        items.Equip(1);
        for (int row = 0; row < 3; row++)
        {
            if (row == 1) { items.Equip(0); items.Equip(2); items.Equip(3); }
            if (row == 2) { items.Equip(20); items.Equip(21); items.Equip(22); }
            for (int d = 0; d < 8; d++)
            {
                var strip = checker.Strip(jog[d], items, d, true);
                _ = checker.Strip(idle[d], items, d, false);
                for (int t = 0; t < 24; t++)
                {
                    var lineup = frames[t];
                    lineup.BlendRect(strip, new Rect2I(t * Outfit.Width, 0, Outfit.Width, 54), new(d * 60 - 2, row * 64 + 5));

                }
            }
        }
        for (int t = 0; t < frames.Length; t++)
        {
            string path = Path.Combine(output, $"pose-{t:000}.png");
            if (frames[t].SavePng(path) != Error.Ok) throw new IOException(path);
            frames[t].Dispose();
        }
        GD.Print("PASS eight directions with three outfits");
        GetTree().Quit();
    }
}
