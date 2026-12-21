using Godot;
using System;

/// <summary>One stable wood grain pattern shared by both journal pages.</summary>
static class BoardArt
{
    public static Image Paint()
    {
        var wood = Image.CreateEmpty(480, 270, false, Image.Format.Rgba8);
        var rng = new Random(153);
        void Block(int x, int y, int w, int h, string hex) =>
            wood.FillRect(new Rect2I(x, y, w, h), Color.FromHtml(hex));
        void Rivet(int x, int y)
        {
            Block(x - 2, y - 2, 6, 6, "181522");
            Block(x - 1, y - 2, 4, 5, "8d5938");
            Block(x - 1, y - 2, 3, 2, "e8bd70");
        }
        void Split(int x, int y, int direction)
        {
            for (int n = 0; n < 5; n++)
            {
                int len = rng.Next(2, 8);
                if (direction < 0) x -= len;
                Block(x, y + 2, len, 1, "875436");
                Block(x, y, len, 2, "271921");
                if (direction > 0) x += len;
                y += rng.Next(-1, 2) * 2;
            }
        }

        Block(16, 17, 450, 244, "110f19");
        Block(14, 11, 450, 246, "231822");
        string[] colors = { "553226", "482a26", "613628", "4f2c25", "583226", "482828" };
        for (int i = 0; i < 6; i++)
        {
            int y = 14 + 40 * i;
            int x = 16 + rng.Next(3);
            int end = 462 - rng.Next(3);
            Block(x, y, end - x, 39, colors[i]);
            Block(x, y, end - x, 2, "936044");
            Block(x, y + 36, end - x, 3, "301c20");
            for (int j = 0; j < 86; j++)
            {
                int u = rng.Next(x, end - 32), v = y + 2 * rng.Next(1, 18);
                Block(u, v, 2 * rng.Next(2, 16), 2, j % 3 == 0 ? "693c2b" : "462626");
            }
            Split(34, y + 13, 1); Split(446, y + 28, -1);
            int knot = rng.Next(218, 234);
            Block(knot - 5, y + 21, 14, 6, "74432e");
            Block(knot - 7, y + 21, 14, 4, "301d21");
            Block(knot - 4, y + 20, 8, 2, "482623");
        }
        // Splits run along the grain, branching near worn seams.
        foreach (var (x, y) in new[] { (176, 30), (250, 45), (217, 88), (376, 62), (214, 157), (219, 204), (369, 238) })
        {
            Split(x, y, 1);
            Split(x + 12, y - 3, 1);
            Block(x + 7, y - 2, 4, 4, "2b1a1c");
        }
        foreach (int x in new[] { 18, 444 })
        {
            Block(x, 13, 17, 242, "281a20");
            Block(x + 2, 13, 13, 239, "76432d");
            Block(x + 2, 15, 2, 235, "bd8050");
            for (int j = 0; j < 22; j++) Block(x + 4 + rng.Next(5) * 2, rng.Next(21, 228), 2, rng.Next(3, 20), "543026");
            foreach (int y in new[] { 18, 121, 231 })
            {
                int left = x < 100 ? x - 2 : x - 4;
                Block(left, y, 22, 20, "1b1722");
                Block(left + 1, y, 20, 17, "45404a");
                Block(left + 2, y, 18, 2, "81726a");
                Block(left + 2, y + 13, 18, 3, "302d38");
                Rivet(left + 10, y + 8);
            }
        }
        // Dark leather insets leave visible timber between compartments.
        Block(36, 218, 407, 24, "291c20");
        Block(36, 219, 407, 1, "955c36");
        // Inlaid brass stops on the lower rail.
        foreach(int x in new[]{42,436}){
            Block(x-3,229,7,1,"815137");
            Block(x-1,227,3,5,"a86c3e");
            Block(x,227,1,3,"ffda83");
        }
        return wood;
    }
}
