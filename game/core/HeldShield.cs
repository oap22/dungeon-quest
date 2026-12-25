using Godot;
using System;

/// <summary>The Sunmirror and the Warden's Greatshield on the arm. Both match their pictures in the bag.</summary>
static class HeldShield
{
    const int R = 15, N = R * 2 + 1;
    const string Ink = "171320";

    /// <param name="half">Half of the width that shows. A narrow shield also shows its side wall.</param>
    /// <param name="back">The wooden side with its straps faces the viewer.</param>
    /// <param name="slide">Moves the light across the glass of the mirror.</param>
    public static void Paint(bool mirror, Vector2I at, int half, int tilt, bool back, float slide, Action<int, int, string> dot)
    {
        var ink = new string[N * N];
        int wall = half <= 5 ? 2 : half < 9 ? 1 : 0, lip = tilt == 0 ? 1 : -tilt;
        for (int y = -R + 1; y < R; y++)
        {
            int cx = R - tilt * y / 5, reach = -1;
            for (int x = 0; x < R - 2; x++) if (Color(x, y) != null || Color(-x, y) != null) reach = x;
            for (int x = -R + 3; x < R - 2; x++) if (Color(x, y) is { } hex) Set(cx + x, y, hex);
            // The rim has a thickness on the side that turns away.
            bool solid = mirror ? Math.Abs(y) <= 8 : Math.Abs(y) <= 12;
            if (solid && reach >= 0) for (int k = 1; k <= wall; k++) Set(cx + lip * (reach + k), y, y < -2 ? "8a5632" : "5a342c");
        }
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
            {
                int i = y * N + x;
                if (ink[i] != null) dot(at.X + x - R, at.Y + y - R, ink[i]);
                else if (x > 0 && ink[i - 1] != null || x < N - 1 && ink[i + 1] != null || y > 0 && ink[i - N] != null || y < N - 1 && ink[i + N] != null)
                    dot(at.X + x - R, at.Y + y - R, Ink);
            }
        void Set(int x, int y, string hex) { if (x is >= 0 and < N) ink[(y + R) * N + x] = hex; }
        string Color(int x, int y) => mirror ? Mirror(x, y) : Great(x, y);

        // A round glass in a rim of gold. Eight studs stand for the rays.
        string Mirror(int x, int y)
        {
            float u = x * 8f / half, r = new Vector2(u, y).Length();
            if (r > 8.45f)
            {
                bool stud = y == 0 && Math.Abs(x) == half + 1 || x == 0 && Math.Abs(y) == 9 || Math.Abs(y) == 7 && Math.Abs(x) == Mathf.RoundToInt(half * .8f);
                return stud ? x + y < 0 ? "ffe9a4" : "c98440" : null;
            }
            bool side = new Vector2((Math.Abs(x) + 1) * 8f / half, y).Length() > 8.45f;
            if (r > 6.7f || side) return u + y < -7 ? "fff0b4" : u + y < 0 ? "ffda84" : u + y < 7 ? "d8974a" : "b57135";
            if (back) return Wood(x, y, 6);
            float k = u + y + slide;
            return k < -6 ? "3f7f9d" : k < -2 ? "7fc4d4" : k < 1 ? "f4ffff" : k < 3 ? "a9e6e8" : k < 7 ? "5ba5bd" : "37708f";
        }

        // Steel quarters under a gold cross.
        string Great(int x, int y)
        {
            if (Math.Abs(y) > 11) return null;
            int w = y < 3 ? half : Mathf.RoundToInt(half * (1 - (y - 3) * (y - 3) * .0105f)), side = Math.Abs(x);
            if (y == -11) w--;
            if (side > w) return null;
            bool narrow = half <= 5;
            // Seen from the side, only the near rim and the top catch the light.
            if (narrow && !back && (side > w - 1 || y < -9 || y > 9)) return x < 0 && side > w - 1 ? "ffda84" : y < -9 ? "c98440" : "8a5232";
            if (side > w - (narrow ? 1 : 2) || y < -9 || y > 9) return y < -10 || x < 0 && side == w ? "fff0b4" : x < 0 || y < -9 ? "ffda84" : side == w ? "8a5232" : "b57135";
            if (back) return Wood(x, y, 7);
            if (!narrow && side == w - 2 && y is -9 or 2) return "f4fbff";
            float boss = new Vector2(x * (narrow ? 1.7f : 1), y + 3).Length();
            if (boss < 2.7f) return x + y < -4 ? "fffbe0" : x + y < -1 ? "ffda84" : "c98440";
            if (boss < 3.7f && !narrow) return "3a3350";
            if (narrow ? x == 0 : x is 0 or -1) return x < 0 || narrow ? "ffe29a" : "cf8f48";
            // A dark gap parts the cross from the rim.
            if (narrow && side == w - 1 && (y is -3 or -4)) return "3a3350";
            if (y is -3 or -4) return y == -4 ? "ffe29a" : "cf8f48";
            // The light falls off from the upper left quarter to the lower right.
            int tone = (x < -half / 2 ? 0 : x < 0 ? 1 : x < half / 2 ? 2 : 3) + (y > 5 ? 1 : 0) - (y < -6 && x < 0 ? 1 : 0);
            if (narrow) tone = x < 0 ? 1 + (y > 5 ? 1 : 0) : 3 + (y > 5 ? 1 : 0);
            return Steel[Math.Clamp(tone, 0, 4)];
        }
        string Wood(int x, int y, int strap)
        {
            // Boards, two leather straps and the grip between them.
            if (x is 0 or 1 && Math.Abs(y) < strap - 2) return x == 0 ? "d9a05c" : "8a5530";
            if (Math.Abs(y) == strap - 2 && Math.Abs(x) < half - 1) return x is 0 or 1 ? "ffc766" : "302333";
            if (Math.Abs(y) == strap - 3 && Math.Abs(x) < half - 1) return "5a3a3c";
            return (x + 16) % 4 == 0 ? "45262a" : x < -1 ? "a5613a" : x < 3 ? "8a4e34" : "6a3b2c";
        }
    }
    static readonly string[] Steel = { "c0d4de", "9db7c6", "6f8ba3", "4d657f", "384a63" };
}
