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
    const int TitleCenter = 111;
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
    void Word(string text, int top, int scale)
    {
        int advance = 10 * scale + 1;
        int left = TitleCenter - ((text.Length - 1) * advance + 9 * scale) / 2;
        for (int pass = 0; pass < 3; pass++)
        for (int i = 0; i < text.Length; i++)
        {
            var glyph = Crest[text[i]];
            for (int y = 0; y < glyph.Length; y++)
            for (int x = 0; x < 9; x++)
            {
                if ((glyph[y] & (256 >> x)) == 0) continue;
                var r = new Rect2I(left + i * advance + x * scale, top + y * scale, scale, scale);
                if (pass == 0) frame.FillRect(r.Grow(2), Color.FromHtml("101222"));
                if (pass == 1) frame.FillRect(new(r.Position + new Vector2I(0, 2), r.Size), Color.FromHtml("85422d"));
                if (pass == 2) frame.FillRect(r, Color.FromHtml(y < 2 ? "fffce2" : y < 6 ? "ffeaba" : y < 9 ? "ffcf80" : "eda655"));
            }
        }
    }

    void PaintTitle()
    {
        frame.BlitRect(willow, new(0, 0, 480, 270), Vector2I.Zero);
        int t = (int)(titleTime * 24);
        // Break up the reflected light below the bridge, keeping the banks still.
        for (int y = 198; y < 270; y += 2)
        {
            int dx = Mathf.RoundToInt(1.5f * MathF.Sin(y * 9 + t * .23f));
            frame.BlitRect(willow, new(383 + dx, y, 39, 1), new(383, y));
        }
        // Small overlapping puffs drift away from the inn.
        for (int i = 0; i < 7; i++)
        {
            int age = (t / 4 + 4 * i) % 28;
            int cx = 450 - age / 2 + Mathf.RoundToInt(2 * MathF.Sin(age * .35f + t * .06f));
            int cy = 30 - age;
            int radius = 2 + age / 7;
            for (int y = -radius; y <= radius; y++)
            for (int x = -radius; x <= radius; x++)
                if (x*x + y*y <= radius*radius && cy+y >= 0)
                    frame.SetPixel(cx+x, cy+y, frame.GetPixel(cx+x, cy+y).Lerp(Colors.AliceBlue, (28-age)*.009f));
        }
        float glow = .09f + .05f * MathF.Sin(t * .48f) + .04f * MathF.Sin(t * .79f);
        for (int y = -17; y <= 17; y++)
        for (int x = -17; x <= 17; x++)
        {
            float f = 1 - (x*x + y*y) / 289f;
            if (f > 0) frame.SetPixel(267+x, 115+y, frame.GetPixel(267+x, 115+y).Lerp(Colors.Gold, glow*f));
        }
        if(titleVictories>0){
            // Grain barges have resumed trading beneath the stone bridge.
            int x=315+(int)(12*Math.Sin(titleTime*.3)),y=196+(int)Math.Sin(titleTime*3);
            for(int i=0;i<6;i++)Box(x-19+i,y+i,39-2*i,1,i==0?"c78f4a":"422f31");
            for(int j=-2;j<=2;j++){
                Oval(x+j*6,y-3,3,4,"885331");
                Oval(x+j*6-1,y-4,2,3,"e5ab54");
                Box(x+j*6-2,y-5,5,1,"ae763b");
            }
            Box(x-20,y,40,1,"eeb665");
            for(int j=0;j<6;j++)Box(x-10+j*7%12,y+7+j*2,13,1,"99734d");
        }
        for (int i = 0; i < (titleVictories==8?0:115+titleVictories*130); i++)
        {
            int x = Mathf.PosMod(73*i + 13*i*i - t/2, 480);
            int y = (i*109 + t*(3+i%3)) % 267;
            for (int j = 0; j < 3; j++)
                frame.SetPixel(x, y+j, frame.GetPixel(x,y+j).Lerp(Colors.LightBlue, x < 200 ? .09f : .28f));
        }
        Word("DUNGEON", 47, 2);
        Word("QUEST", 75, 3);
        for (int d = -56; d <= 56; d++)
        {
            int a = Math.Abs(d);
            int h = a < 4 ? 3-a : a == 7 || a == 51 ? 1 : 0;
            if (a < 4 || a > 5) frame.FillRect(new(TitleCenter+d, 128-h, 1, 2*h+1),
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
        if (titleError != "") Lettering(titleError, 244, "ffb691", 6);
        else if (row.Index >= 0) Lettering(chapterSlots[row.Index] + "   " + dates[row.Index], 244, "c3d8dc", 6);
    }
}
