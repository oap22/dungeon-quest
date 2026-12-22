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
    // Five columns per glyph, least significant bit at the top.
    static readonly string[] Small = {
        "7e1111117e","7f49494936","3e41414122","7f4141221c","7f49494941","7f09090901",
        "3e41495172","7f0808087f","00417f4100","2040413f01","7f08142241","7f40404040",
        "7f020c027f","7f0408107f","3e4141413e","7f09090906","3e4151215e","7f09192946",
        "4649494931","01017f0101","3f4040403f","1f2040201f","7f2018207f","6314081463",
        "0304780403","6151494543","3e5149453e","00427f4000","4261514946","2145494b31",
        "1814127f10","2745454539","3c4a494930","0171090503","3649494936","064949291e","0036360000"
    };
    const int TitleCenter = 85, TitleRule = 108;
    void Lettering(string text, int y, string ink, int spacing = 8)
    {
        int x = TitleCenter - (text.Length * spacing - spacing + 5) / 2;
        foreach (char c in text.ToUpperInvariant())
        {
            int index = c is >= 'A' and <= 'Z' ? c - 'A' : c is >= '0' and <= '9' ? c - '0' + 26 : c == ':' ? 36 : -1;
            if (index >= 0)
                for (int i = 0; i < 5; i++)
                {
                    byte bits = Convert.ToByte(Small[index].Substring(i * 2, 2), 16);
                    for (int j = 0; j < 7; j++)
                        if ((bits & (1 << j)) != 0) frame.SetPixel(x + i, y + j, Color.FromHtml(ink));
                }
            x += spacing;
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
    void PaintTitle()
    {
        if (crest == null)
        {
            crest = new Canvas();
            crest.BlitRect(willow, new(0, 0, View.Width, View.Height), Canvas.Window.Position);
            crest.Glow(267 + 80, 115, 70, 60, Canvas.Ink("e08a3c"), .22f);
            Word(crest, "DUNGEON", Head(56), 3);
            Word(crest, "QUEST", Head(94), 4);
        }
        frame.Blit(crest);
        int t = (int)(titleTime * 24);
        // Break up the reflected light below the bridge, keeping the banks still.
        for (int y = 190; y < View.Bottom; y += 2)
            frame.BlitRect(crest, new(466 + Ripple(y, t), y, 40, 1), new(466, y));
        for (int y = 212; y < View.Bottom; y += 2)
            frame.BlitRect(crest, new(536 + Ripple(y + 5, t), y, 22, 1), new(536, y));
        // Small overlapping puffs drift away from the inn.
        for (int i = 0; i < 9; i++)
        {
            int age = (t / 4 + 4 * i) % 36;
            int cx = 530 - age / 2 + Mathf.RoundToInt(2 * MathF.Sin(age * .35f + t * .06f));
            int cy = 21 - age * 3 / 2;
            int radius = 2 + age / 6;
            for (int y = -radius; y <= radius; y++)
            for (int x = -radius; x <= radius; x++)
                if (x*x + y*y <= radius*radius) frame.Tint(cx + x, cy + y, Colors.AliceBlue, (36 - age) * .006f);
        }
        float glow = .22f + .06f * MathF.Sin(t * .48f) + .05f * MathF.Sin(t * .79f);
        frame.Glow(347, 107, 34, 32, Colors.Gold, glow);
        if(titleVictories>0){
            // Grain barges have resumed trading beneath the stone bridge.
            int x=430+(int)(12*Math.Sin(titleTime*.3)),y=214+(int)Math.Sin(titleTime*3);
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
                frame.Glow(x, y, 6, 6, Colors.Gold, light * .5f);
                frame.Tint(x, y, Canvas.Ink("fff3a0"), light);
            }
        }
        else
        {
            var water = Canvas.Ink("b9dcf0");
            int count = 190 + titleVictories * 170;
            for (int i = 0; i < count; i++)
            {
                // Near drops are longer, faster and brighter.
                int near = i % 3;
                int x = View.Left + Mathf.PosMod(73*i + 13*i*i - t*(near+1)/2, View.Width);
                int y = View.Top + (i*109 + t*(5+near*3)) % (View.Height + 8);
                bool shade = x < 215;
                for (int j = 0; j < 3 + near*2; j++)
                    frame.Tint(x - j/3, y + j, water, (shade ? .07f : .16f) + near*.04f);
            }
            // Drops open rings on the river.
            for (int i = 0; i < 18 + titleVictories * 5; i++)
            {
                int age = (t + i * 7) % 24, turn = (t + i * 7) / 24;
                int y = 230 + (i * 37 + turn * 53) % 82, x = 452 + (i * 61 + turn * 29) % 104;
                if (age > 9) continue;
                int span = 1 + age / 2;
                for (int j = -span; j <= span; j++)
                    if (Math.Abs(j) > span - 2) frame.Tint(x + j, y, water, .5f - age * .04f);
                    else { frame.Tint(x + j, y - 1, water, .3f - age * .03f); frame.Tint(x + j, y + 1, water, .3f - age * .03f); }
            }
        }
        for (int d = -84; d <= 84; d++)
        {
            int a = Math.Abs(d);
            int h = a < 4 ? 3-a : a == 7 || a == 79 ? 1 : 0;
            if (a < 4 || a > 5) frame.FillRect(new(TitleCenter+d, TitleRule-h, 1, 2*h+1),
                Color.FromHtml(a < 4 ? "ffe6a0" : "ba7743"));
        }
        for (int i = 0; i < rows.Count; i++)
        {
            int y = RowY(i);
            string text = rows[i].Text;
            Lettering(text, y+1, "050d1c");
            Lettering(text, y, i == selection ? "ffcf72" : "e1e9e3");
            if (i != selection) continue;
            int offset = text.Length * 4 + 8;
            for (int j = -3; j <= 3; j++)
            {
                int w = 4 - Math.Abs(j);
                frame.FillRect(new(TitleCenter-offset, y+3+j, w, 1), Colors.Wheat);
                frame.FillRect(new(TitleCenter+offset-w+1, y+3+j, w, 1), Colors.Wheat);
            }
        }
        var row = rows[selection];
        if (titleError != "") Lettering(titleError, Foot(250), "ffb691", 6);
        else if (row.Index >= 0) Lettering(chapterSlots[row.Index] + "   " + dates[row.Index], Foot(250), "c3d8dc", 6);
    }
}
