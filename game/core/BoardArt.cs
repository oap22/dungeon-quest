using Godot;
using System;

/// <summary>One timber board shared by all menu pages, lit from the upper left.</summary>
static class BoardArt
{
    public static Image Paint()
    {
        var wood = new Canvas(480, 270);
        var rng = new Random(153);
        void Block(int x, int y, int w, int h, string hex) => wood.FillRect(new(x, y, w, h), Canvas.Ink(hex));

        // The board is a thick slab. Its foot and right side stay in shade.
        Block(15, 13, 455, 251, "150e17");
        Block(17, 250, 451, 12, "3b2121");
        Block(17, 256, 451, 1, "4f2d25");
        Block(17, 261, 451, 1, "24151b");
        Block(462, 15, 6, 244, "2e1b1f");
        for (int x = 40; x < 460; x += 61) Block(x + rng.Next(20), 257, 2, 5, "20131a");
        Block(13, 10, 451, 246, "1d131c");
        string[] colors = ["5a3428", "522f27", "603829", "553127", "5c3528", "502e27"];
        // The seams run between the rows of every page, so no heading looks struck through.
        int[] seams = [12, 50, 98, 146, 191, 232, 254];
        for (int i = 0; i < 6; i++)
        {
            int y = seams[i], h = seams[i + 1] - y;
            var tone = Canvas.Ink(colors[i]);
            Block(15, y, 447, h, colors[i]);
            // Long fibres follow the plank. Short ones would read as noise.
            for (int j = 0; j < 30; j++)
            {
                int u = rng.Next(10, 440), v = y + rng.Next(4, h - 5), n = rng.Next(18, 90);
                var ink = tone.Lerp(Canvas.Ink(j % 3 == 0 ? "8b5638" : "2b1820"), .22f);
                wood.FillRect(new(u, v, Math.Min(n, 462 - u), 1), ink);
            }
            // Fibres part around a knot.
            int knot = new[] { 214, 100, 224, 120, 226, 300 }[i], mid = y + h / 2;
            for (int j = -5; j <= 5; j++)
            {
                int half = (int)(Math.Sqrt(25 - j * j) * 2.2);
                Block(knot - half, mid + j, half * 2, 1, j < 0 ? "6d422e" : "452720");
                if (Math.Abs(j) < 4) Block(knot - half + 4, mid + j, Math.Max(1, half * 2 - 8), 1, j < 0 ? "3c2220" : "5b3527");
                if (Math.Abs(j) < 2) Block(knot - 2, mid + j, 5, 1, "24141b");
            }
            Block(15, y, 447, 1, "95613f");
            Block(15, y + 1, 447, 1, "754632");
            Block(15, y + h - 3, 447, 1, "3c2220");
            Block(15, y + h - 2, 447, 2, "20131a");
        }
        // The lower rail is carved in, with brass stops at its ends.
        Block(36, 218, 407, 24, "271a20");
        Block(36, 218, 407, 3, "140d15");
        Block(36, 241, 407, 1, "99623f");
        foreach (int x in new[] { 42, 436 })
        {
            Block(x - 3, 229, 7, 1, "815137");
            Block(x - 1, 227, 3, 5, "a86c3e");
            Block(x, 227, 1, 3, "ffda83");
        }
        // Rounded posts throw a shadow on the planks beside them.
        string[] post = ["2a1a1f", "c08a58", "a56c43", "8c5636", "82502f", "7a4a31", "6c402d", "5b3428", "482923", "2e1a1f"];
        foreach (int x in new[] { 15, 443 })
        {
            for (int i = 0; i < 18; i++) Block(x + i, 11, 1, 244, post[Math.Min(9, i < 3 ? i : 2 + (i - 2) / 2)]);
            for (int j = 0; j < 26; j++)
            {
                int u = x + 3 + rng.Next(12), v = rng.Next(20, 226);
                Block(u, v, 1, rng.Next(8, 26), j % 2 == 0 ? "5d3729" : "9b6440");
            }
            Block(x, 11, 18, 1, "d09a64");
            if (x < 100)
                for (int i = 0; i < 5; i++) for (int y = 12; y < 252; y++)
                        wood.Tint(x + 18 + i, y, Canvas.Ink("0b0914"), .5f - i * .1f);
            foreach (int y in new[] { 17, 121, 231 }) Strap(x - 3, y);
        }
        void Strap(int x, int y)
        {
            Block(x + 2, y + 3, 23, 19, "120c14");
            Block(x, y, 24, 19, "17131f");
            Block(x + 1, y + 1, 22, 17, "4c4a58");
            Block(x + 1, y + 1, 22, 1, "a09a9c");
            Block(x + 1, y + 2, 1, 15, "7d7a84");
            Block(x + 22, y + 2, 1, 16, "2f2e3b");
            Block(x + 1, y + 15, 22, 3, "302f3c");
            Block(x + 9, y + 6, 7, 7, "1c1824");
            Block(x + 9, y + 5, 6, 6, "8d5938");
            Block(x + 9, y + 5, 5, 4, "d29a58");
            Block(x + 10, y + 5, 2, 2, "ffe9ae");
        }
        // A lit upper edge finishes the slab.
        Block(33, 10, 410, 1, "c08a58");
        return wood.Image;
    }
}
