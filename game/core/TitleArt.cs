using Godot;
using System;
using System.Collections.Generic;

public partial class Room
{
    // Nine-pixel carved capitals. Each value is one horizontal scanline.
    static readonly Dictionary<char, int[]> Crest = new()
    {
        ['D'] = [508,198,199,195,195,195,195,195,199,198,508],
        ['U'] = [495,198,198,198,198,198,198,198,198,108,56],
        ['N'] = [463,230,230,246,246,222,222,206,206,198,486],
        ['G'] = [125,199,387,384,384,399,387,387,387,199,125],
        ['E'] = [511,195,193,200,216,248,216,200,193,195,511],
        ['O'] = [124,198,387,387,387,387,387,387,387,198,124],
        ['Q'] = [124,198,387,387,387,387,387,419,435,222,124,14,7],
        ['S'] = [253,391,387,448,240,124,30,7,387,451,382],
        ['T'] = [511,307,305,48,48,48,48,48,48,48,120]
    };
    const int TitleCenter = 85, TitleRule = 108;
    int TitleWidth(string text) => Width(text.ToUpperInvariant()) + text.Length - 2;
    void Lettering(string text, int y, uint ink)
    {
        // The menu alphabet in capitals, one pixel wider apart.
        text = text.ToUpperInvariant();
        int x = TitleCenter - TitleWidth(text) / 2;
        foreach (char c in text)
        {
            if (c == ' ') { x += 5; continue; }
            frame.Stencil(Stencil(c), x, y, ink);
            x += Advance(c) + 1;
        }
    }
    // Carved and gilded: lit from the upper left, thick on the lower right.
    void Word(Canvas target, string text, int top, int scale, int center = TitleCenter)
    {
        int advance = 10 * scale + 1;
        int left = center - ((text.Length - 1) * advance + 9 * scale) / 2;
        for (int pass = 0; pass < 4; pass++)
        for (int i = 0; i < text.Length; i++)
        {
            var glyph = Crest[text[i]];
            bool Solid(int x, int y) => y >= 0 && y < glyph.Length && x is >= 0 and < 9 && (glyph[y] & (256 >> x)) != 0;
            for (int y = 0; y < glyph.Length; y++)
            for (int x = 0; x < 9; x++)
            {
                if (!Solid(x, y)) continue;
                var r = new Rect2I(left + i * advance + x * scale, top + y * scale, scale, scale);
                void Paint(Rect2I area, string hex) => target.FillRect(area, Canvas.Ink(hex));
                if (pass == 0) target.Contact(r.Position.X + scale + 3, r.Position.Y + scale + 5, 5, 5, .3f);
                if (pass == 1) Paint(new(r.Position - Vector2I.One * 2, r.Size + new Vector2I(4, 6)), "0c0d1c");
                if (pass == 2) { Paint(new(r.Position + new Vector2I(0, 1), r.Size + Vector2I.One), "8a452c"); Paint(new(r.Position + new Vector2I(0, 3), r.Size), "54262a"); }
                if (pass < 3) continue;
                Paint(r, y < 2 ? "fff0c4" : y < 5 ? "ffdf9c" : y < 8 ? "f8bf6e" : "e09a4f");
                if (!Solid(x, y + 1)) Paint(new(r.Position.X, r.End.Y - 1, scale, 1), y < 5 ? "dc9a55" : "b8703c");
                if (!Solid(x + 1, y)) Paint(new(r.End.X - 1, r.Position.Y, 1, scale), y < 5 ? "e9ac63" : "bd763f");
                if (!Solid(x, y - 1)) Paint(new(r.Position, new(scale, 1)), y < 5 ? "fffdf0" : "ffe3a4");
                if (!Solid(x - 1, y)) Paint(new(r.Position, new(1, scale)), y < 5 ? "fffdf0" : "ffdb98");
            }
        }
    }

    Canvas crest;
    int Ripple(int y, int t) => Mathf.RoundToInt(1.5f * MathF.Sin(y * 9 + t * .23f));
    // The title stays on the frame, so each picture only mends what the last one touched.
    // Whoever draws something else on the frame sets titleKept to false.
    bool titleKept, titleSame;
    readonly List<Rect2I> stains = new();
    readonly List<int> drops = new();
    (int Time, int Victories, int Selection, int Rows, string Error, string Date, int BargeX, int BargeY) titleShown;
    void Stain(int x, int y, int width, int height) => stains.Add(new(x, y, width, height));
    void PaintTitle()
    {
        if (crest == null)
        {
            crest = new Canvas();
            crest.BlitRect(willow, new(0, 0, View.Width, View.Height), Canvas.Window.Position);
            crest.Glow(267 + 80, 115, 70, 60, Canvas.Ink("e08a3c"), .22f);
            Word(crest, "DUNGEON", Head(56), 3);
            Word(crest, "QUEST", Head(94), 4);
            titleKept = false;
        }
        int t = (int)(titleTime * 24);
        var chosen = rows[selection];
        // The rows are only replaced by TitleRows, which starts the picture again.
        int bargeX = 430 + (int)(12 * Math.Sin(titleTime * .3)), bargeY = 214 + (int)Math.Sin(titleTime * 3);
        var show = (t, titleVictories, selection, rows.Count, titleError, chosen.Index >= 0 ? dates[chosen.Index] : null, titleVictories > 0 ? bargeX : 0, titleVictories > 0 ? bargeY : 0);
        // Everything but the fireflies moves in steps, 24 or fewer a second, so many pictures are the same as the one before.
        titleSame = titleKept && titleVictories != 8 && show == titleShown;
        if (titleSame) return;
        titleShown = show;
        var pixels = frame.Pixels;
        if (titleKept)
        {
            foreach (var spot in stains) frame.BlitRect(crest, spot, spot.Position);
            var clean = crest.Pixels;
            foreach (int at in drops) pixels[at] = clean[at];
        }
        else frame.Blit(crest);
        titleKept = true;
        stains.Clear(); drops.Clear();
        // Break up the reflected light below the bridge, keeping the banks still.
        for (int y = 190; y < View.Bottom; y += 2)
            frame.BlitRect(crest, new(466 + Ripple(y, t), y, 40, 1), new(466, y));
        for (int y = 212; y < View.Bottom; y += 2)
            frame.BlitRect(crest, new(536 + Ripple(y + 5, t), y, 22, 1), new(536, y));
        // Small overlapping puffs drift away from the inn.
        uint smoke = Canvas.Bits(Colors.AliceBlue);
        for (int i = 0; i < 9; i++)
        {
            int age = (t / 4 + 4 * i) % 36;
            int cx = 530 - age / 2 + Mathf.RoundToInt(2 * MathF.Sin(age * .35f + t * .06f));
            int cy = 21 - age * 3 / 2;
            int radius = 2 + age / 6, weight = Canvas.Weight((36 - age) * .006f);
            Stain(cx - radius, cy - radius, 2 * radius + 1, 2 * radius + 1);
            for (int y = -radius; y <= radius; y++)
            {
                int half = radius;
                while (half * half + y * y > radius * radius) half--;
                frame.Shade(cx - half, cy + y, 2 * half + 1, 1, smoke, weight);
            }
        }
        float glow = .22f + .06f * MathF.Sin(t * .48f) + .05f * MathF.Sin(t * .79f);
        frame.Glow(347, 107, 34, 32, Colors.Gold, glow);
        Stain(347 - 34, 107 - 32, 69, 65);
        if(titleVictories>0){
            // Grain barges have resumed trading beneath the stone bridge.
            int x=bargeX,y=bargeY;
            Stain(x-24,y-10,49,30);
            for(int j=0;j<5;j++)frame.Contact(x+3,y+7+j,21-3*j,1,.3f);
            for(int i=0;i<6;i++)Box(x-19+i,y+i,39-2*i,1,i==0?"c78f4a":i==1?"7d4c33":"422f31");
            for(int j=-2;j<=2;j++){
                Oval(x+j*6,y-3,3,4,"885331");
                Oval(x+j*6-1,y-4,2,3,"e5ab54");
                Box(x+j*6-2,y-5,5,1,"ae763b");
            }
            Box(x-20,y,40,1,"eeb665");
            for(int j=0;j<6;j++)Box(x-10+j*7%12,y+7+j*2,13,1,"99734d");
        }
        if (titleVictories == 8)
        {
            // Fireflies come out once the rain has stopped.
            for (int i = 0; i < 26; i++)
            {
                float phase = titleTime * (.5f + i % 4 * .12f) + i * 2.4f;
                int x = View.Left + (i * 97 + 40) % 520 + (int)(14 * MathF.Sin(phase)), y = 90 + i * 53 % 200 + (int)(8 * MathF.Cos(phase * 1.3f));
                float light = MathF.Sin(phase * 2.1f);
                if (light < 0) continue;
                Stain(x - 6, y - 6, 13, 13);
                frame.Glow(x, y, 6, 6, Colors.Gold, light * .5f);
                frame.Tint(x, y, Canvas.Ink("fff3a0"), light);
            }
        }
        else
        {
            uint water = Canvas.Bits("b9dcf0");
            void Wet(int x, int y, int weight)
            {
                x += frame.OffsetX; y += frame.OffsetY;
                if ((uint)x >= (uint)View.Width || (uint)y >= (uint)View.Height) return;
                int at = y * View.Width + x;
                pixels[at] = Canvas.Mix(pixels[at], water, weight);
                drops.Add(at);
            }
            Span<int> thin = stackalloc int[6];
            for (int k = 0; k < 6; k++) thin[k] = Canvas.Weight((k < 3 ? .07f : .16f) + k % 3 * .04f);
            int count = 190 + titleVictories * 170;
            for (int i = 0; i < count; i++)
            {
                // Near drops are longer, faster and brighter.
                int near = i % 3;
                int x = View.Left + Mathf.PosMod(73*i + 13*i*i - t*(near+1)/2, View.Width);
                int y = View.Top + (i*109 + t*(5+near*3)) % (View.Height + 8);
                int weight = thin[x < 215 ? near : near + 3];
                for (int j = 0; j < 3 + near*2; j++) Wet(x - j/3, y + j, weight);
            }
            // Drops open rings on the river.
            for (int i = 0; i < 18 + titleVictories * 5; i++)
            {
                int age = (t + i * 7) % 24, turn = (t + i * 7) / 24;
                int y = 230 + (i * 37 + turn * 53) % 82, x = 452 + (i * 61 + turn * 29) % 104;
                if (age > 9) continue;
                int span = 1 + age / 2, edge = Canvas.Weight(.5f - age * .04f), side = Canvas.Weight(.3f - age * .03f);
                for (int j = -span; j <= span; j++)
                    if (Math.Abs(j) > span - 2) Wet(x + j, y, edge);
                    else { Wet(x + j, y - 1, side); Wet(x + j, y + 1, side); }
            }
        }
        Stain(TitleCenter - 84, TitleRule - 3, 169, 7);
        uint bright = Canvas.Bits("ffe6a0"), dull = Canvas.Bits("ba7743"), wheat = Canvas.Bits(Colors.Wheat);
        for (int d = -84; d <= 84; d++)
        {
            int a = Math.Abs(d);
            int h = a < 4 ? 3-a : a == 7 || a == 79 ? 1 : 0;
            if (a < 4 || a > 5) frame.FillRect(TitleCenter+d, TitleRule-h, 1, 2*h+1, a < 4 ? bright : dull);
        }
        for (int i = 0; i < rows.Count; i++)
        {
            int y = RowY(i);
            string text = rows[i].Text;
            int offset = TitleWidth(text) / 2 + 9;
            Stain(TitleCenter - offset, y - 1, 2 * offset + 2, GlyphTall + 2);
            Lettering(text, y+1, Canvas.Bits("050d1c"));
            Lettering(text, y, Canvas.Bits(i == selection ? "ffcf72" : "e1e9e3"));
            if (i != selection) continue;
            for (int j = -3; j <= 3; j++)
            {
                int w = 4 - Math.Abs(j);
                frame.FillRect(TitleCenter-offset, y+3+j, w, 1, wheat);
                frame.FillRect(TitleCenter+offset-w+1, y+3+j, w, 1, wheat);
            }
        }
        string foot = titleError != "" ? titleError : chosen.Index >= 0 ? chapterSlots[chosen.Index] + "   " + dates[chosen.Index] : "";
        if (foot == "") return;
        int wide = TitleWidth(foot) / 2 + 2;
        Stain(TitleCenter - wide, Foot(250), 2 * wide + 4, GlyphTall);
        Lettering(foot, Foot(250), Canvas.Bits(titleError != "" ? "ffb691" : "c3d8dc"));
    }
}
