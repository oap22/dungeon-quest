using Godot;
using System;

static class KiteShield
{
    // Each facing has its own rest position and signed half width.
    // Negative widths expose the wood lining. At zero only the rim shows.
    static readonly Vector2I[] Centers = {
        new(36,23),new(35,24),new(33,26),new(27,26),
        new(17,25),new(14,24),new(14,22),new(19,21)
    };
    static readonly float[] Faces = { 3, 4, 7, 7, 4, -3, -7, -7 };
    static readonly float[] Slants = { .23f, .18f, .06f, -.14f, -.22f, -.16f, -.04f, .16f };
    public static Vector2I Brace(int d, Vector2I hand) =>
        new(Centers[d].X, Centers[d].Y + Math.Clamp(hand.Y - Centers[d].Y, -1, 1));

    public static void Paint(int d, Vector2I center, float turn, Action<int, int, string> dot, bool rusty = false)
    {
        float projection = Faces[d] + turn * 1.7f;
        int half = Math.Max(2, Mathf.RoundToInt(Math.Abs(projection)));
        float lean = Slants[d] + turn * .13f;
        int lip = d is 0 or 1 or 7 ? -1 : 1;
        for (int y = -8; y <= 9; y++)
        {
            int radius = y switch
            {
                -8 => half - 2,
                -7 => half - 1,
                <= 2 => half,
                _ => Mathf.RoundToInt(half * (9 - y) / 7f)
            };
            int cx = center.X - Mathf.RoundToInt(y * lean);
            // Exposed side wall on the receding edge of the shield.
            dot(cx + lip * (radius + 2), center.Y + y, "191520");
            dot(cx + lip * (radius + 1), center.Y + y, rusty ? "59332b" : y < 0 ? "976138" : "5a342c");
            for (int x = -radius; x <= radius; x++)
            {
                int edge = radius - Math.Abs(x);
                int u = Mathf.RoundToInt(x * 7f / half);
                string color;
                if (edge == 0 || y is -8 or 9) color = "1e1724";
                else if (edge == 1 || y == -7) color = y is -5 or 2 ? "fff1bc" : x < 0 || y == -7 ? "f3c577" : "b07640";
                else if (projection < 0)
                {
                    color = (u + 8) % 4 == 0 ? "48232b" : u < 0 ? "9c5835" : "723e2b";
                    if (Math.Abs(y) == 4) color = "3c2730";
                    if (Math.Abs(u) < 2 && Math.Abs(y) <= 4) color = y is 4 or -4 ? "f9c575" : "bb8149";
                    if (Math.Abs(y) <= 1 && Math.Abs(u) <= 2) color = y == -1 ? "dd9152" : "743826";
                }
                else
                {
                    int crest = Math.Abs(u) + Math.Abs(y + 1);
                    color = crest <= (half <= 3 ? 2 : 3) ? (y < -1 ? "ffe8a4" : y == -1 ? "ffc156" : "b46b30") :
                        edge == 2 ? "412735" : u < 0 ? "3c7394" : "204361";
                }
                if (rusty) color = RustyGear.Shield(u, y, edge, projection < 0);
                dot(cx + x, center.Y + y, color);
            }
        }
    }
}
