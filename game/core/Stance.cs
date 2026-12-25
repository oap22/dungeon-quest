using Godot;
using System;

/// <summary>What the body does under a swing: a step into the blow, a knee that gives, and a cape that arrives late.</summary>
/// <remarks>The feet part around the same middle, so the ground point under the traveller never moves.</remarks>
static class Stance
{
    // How far the leading boot goes, and which half of the drawing it stands in. 0 means that the legs overlap.
    static readonly (int X, int Y, int Half)[] Steps = { (4, 0, 0), (3, 1, 1), (0, 2, -1), (-3, 1, -1), (-4, 0, 0), (-3, -1, 0), (0, -2, 1), (3, -1, 0) };
    const int Hip = 30, Sole = 48;

    /// <param name="weight">0 at rest, 1 with the whole weight on the leading foot.</param>
    /// <param name="open">Straight ahead or away: -1 gathers the boots and lifts the rear heel under a heavy raise, 1 plants them wide as it lands.</param>
    public static void Step(Image body, int d, float weight, int open = 0)
    {
        if (d is not (2 or 6)) open = 0;
        var (far, down, half) = Steps[d];
        int dx = Mathf.RoundToInt(far * weight), dy = Mathf.RoundToInt(down * weight);
        if (dx == 0 && dy == 0 && open == 0) return;
        using var old = (Image)body.Duplicate();
        bool Leads(int x) => half > 0 ? x >= 24 : x < 24;
        // Leave the shaded lining of the cape where it hangs beside the legs.
        int low = d is 0 or 1 or 7 ? 18 : 14, high = d is 3 or 4 or 5 ? 30 : 34;
        for (int y = Hip; y < 54; y++) for (int x = low; x < high; x++) if (!Mantle(old, x, y)) body.SetPixel(x, y, Colors.Transparent);
        if (half == 0) { Lunge(body, Math.Sign(far), d is 0 or 4 ? weight : weight * .7f, d is 5 or 7 ? weight * 2.4f : 0); return; }
        // The rear leg first. Its knee gives a little toward the blow.
        for (int y = Hip; y < Sole; y++)
        {
            float give = 1.6f * Mathf.Clamp(1 - Math.Abs(y - 35) / 5f, 0, 1);
            // Straight ahead or away the knee has only the outer side to go to.
            int knee = Mathf.RoundToInt((dx == 0 ? -half * .7f : Math.Sign(dx)) * give * weight);
            knee -= Mathf.RoundToInt(half * open * Mathf.SmoothStep(Hip, 41, y));
            // The heel comes off the ground and the shin above it shortens by the same pixel.
            int lift = open < 0 && y > 37 ? 1 : 0;
            for (int x = 12; x < 38; x++) if (x >= low && x < high && !Leads(x)) Copy(x, y + lift, x + knee, y);
        }
        for (int y = Hip; y < Sole + dy; y++)
        {
            float along = Mathf.SmoothStep(Hip, 41, y);
            int from = dy == 0 ? y : Mathf.RoundToInt(Hip + (y - Hip) * (Sole - Hip) / (float)(Sole + dy - Hip));
            int slide = Mathf.RoundToInt((dx + half * open) * along);
            for (int x = low; x < high; x++) if (Leads(x)) Copy(x, from, x + slide, y);
        }
        void Copy(int x, int y, int u, int v)
        {
            var c = old.GetPixel(x, y);
            if (c.A == 0 || Mantle(old, x, y) || (uint)u >= 48 || (uint)v >= 54 || Mantle(body, u, v)) return;
            body.SetPixel(u, v, c);
        }
    }
    static readonly Color[] Trousers = Array.ConvertAll("1a1523 2a2232 40354a".Split(' '), hex => Color.FromHtml(hex)),
        Boots = Array.ConvertAll("2a1620 6f3a22 a35a2a cf8440".Split(' '), hex => Color.FromHtml(hex));
    // In profile the legs hide each other at rest, so an open stance needs both of them drawn.
    // Walking away from the viewer, the leading boot also stands higher on the screen.
    static void Lunge(Image body, int way, float weight, float rise)
    {
        Leg(23, 24 - 1 * weight, 23 - 5 * weight, true);
        Leg(24, 25 + 4 * weight, 25 + 4 * weight, false);
        void Leg(float hip, float knee, float ankle, bool far)
        {
            void Dot(float x, int y, Color c)
            {
                int u = Mathf.RoundToInt(way > 0 ? x : 47 - x);
                if (!far && rise > 0) y -= Mathf.RoundToInt(rise * Mathf.SmoothStep(Hip, 41, y));
                if (!Mantle(body, u, y)) body.SetPixel(u, y, far ? c.Lerp(Night, .32f) : c);
            }
            for (int y = Hip; y < 42; y++)
            {
                float at = Mathf.Round(y < 36 ? Mathf.Lerp(hip, knee, (y - Hip) / 6f) : Mathf.Lerp(knee, ankle, (y - 36) / 6f));
                // Two folds of cloth above the shaft of the boot.
                for (int x = -3; x <= 3; x++) if (y > Hip || Math.Abs(x) < 3) Dot(at + x, y, Trousers[Math.Abs(x) == 3 ? 0 : x * way is < 0 and > -3 ? 2 : 1]);
            }
            float foot = Mathf.Round(ankle);
            for (int y = 40; y < 47; y++)
            {
                int toe = y < 43 ? 1 : y == 43 ? 2 : 4;
                for (int x = -2; x <= toe; x++)
                    Dot(foot + x, y, Boots[y == 46 || x == toe ? 0 : y is 40 ? 3 : y is 41 or 43 ? 1 : (way > 0 ? x < 0 : x > 0) ? 3 : 2]);
            }
        }
    }
    static readonly Color Night = Color.FromHtml("171320");
    static bool Mantle(Image image, int x, int y) => Outfit.Wool(image.GetPixel(x, y));

    /// <summary>Drag the lower rows of the cape sideways. The collar stays on the shoulders.</summary>
    public static void Trail(Image body, int d, float sway)
    {
        if (Math.Abs(sway) < .5f) return;
        using var old = (Image)body.Duplicate();
        for (int y = 17; y < 38; y++)
        {
            int a = Mathf.RoundToInt(sway * Mathf.SmoothStep(15, 30, y));
            if (a == 0) continue;
            if (d == 6)
            {
                // Seen from behind the cloth lies over the back. The jacket shows where it leaves.
                // Left of the body the whole edge belongs to it, with its warm fringe.
                bool Cloth(int x) => Mantle(old, x, y) || x < 17 && old.GetPixel(x, y).A > 0 && (Mantle(old, x + 1, y) || Mantle(old, x + 2, y) || Mantle(old, x + 1, y - 1) || Mantle(old, x + 1, y + 1));
                for (int x = 6; x < 42; x++) if (Cloth(x)) body.SetPixel(x, y, Math.Abs(x - 24) < 7 ? Jacket : Colors.Transparent);
                for (int x = 6; x < 42; x++) if (Cloth(x)) body.SetPixel(x + a, y, old.GetPixel(x, y));
                continue;
            }
            foreach (int side in new[] { -1, 1 })
            {
                // Only the side where the cape hangs.
                if (side != (d is 2 or 3 or 4 or 5 ? 1 : -1)) continue;
                int edge = 24 + side * (d is 0 or 4 ? 5 : 8);
                for (int x = edge; x is >= 0 and < 48; x += side)
                {
                    int from = x - a;
                    if ((from - edge) * side < 0) from = edge;
                    body.SetPixel(x, y, (uint)from < 48 ? old.GetPixel(from, y) : Colors.Transparent);
                }
            }
        }
    }
    static readonly Color Jacket = Color.FromHtml("2a1a24");
}
