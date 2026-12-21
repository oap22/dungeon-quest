using System;

// Object-space marks stay on the same patch of iron through turns and foreshortening.
static class RustyGear
{
    const string Ink = "241923", Pit = "4a2928", Scale = "823c26", Rust = "ba582c",
        Flake = "e18a47", Iron = "686467", Edge = "b7afa1";

    public static string Blade(int along, int cross, int lightSide)
    {
        int width = Math.Abs(cross);
        if (along <= 5)
        {
            if (width == 5 || along is 2 or 5) return Ink;
            if (width <= 1) return cross == 0 ? Pit : Iron;
            return along == 3 ? Scale : width == 3 ? Flake : Rust;
        }
        int radius = along >= 18 ? 0 : along >= 16 ? 1 : along >= 12 ? 2 : 3;
        if (width == radius || (along, cross) is (10, -2) or (14, 1)) return Ink;
        if (along is 6 or 7 || along == 8 && cross >= 0) return cross == 1 ? Flake : Scale;
        if (along is >= 10 and <= 13 && cross <= 0)
            return along == 11 ? Pit : cross == 0 ? Rust : Flake;
        if (along == 15 || along == 9 && cross > 0) return Rust;
        return cross * lightSide > 0 ? Edge : cross == 0 ? "928b7c" : "51494a";
    }

    public static string Shield(int u, int y, int edge, bool back)
    {
        if (edge == 0 || y is -8 or 9) return Ink;
        if (edge == 1 || y == -7)
        {
            if (y is -5 or 2) return Edge;
            if (u < 0 && y is -2 or -1 || u >= 3 && y == -7) return Pit;
            return ((u + 2*y + 24) % 5) switch { 0 => Iron, 1 => Flake, 2 => Scale, _ => Rust };
        }
        if (back)
        {
            if (Math.Abs(y) == 4) return Math.Abs(u) < 2 ? Iron : Pit;
            if (Math.Abs(u) < 2 && Math.Abs(y) < 4) return u < 0 ? "956243" : "57342a";
            return (u + 8) % 4 == 0 ? Ink : u < 0 ? "79432e" : "563029";
        }
        int boss = Math.Abs(u) + Math.Abs(y + 1);
        if (boss <= 3) return boss == 3 ? Ink : y < -1 ? Edge : u < 0 ? Iron : Pit;
        if (edge == 2 || u is -3 or 2) return Pit;
        if (u + y is 2 or 3 && y > 0) return y == 2 ? Edge : Scale;
        if (u < 0 && y < -2 || u > 0 && y > -3)
            return (u - y + 24) % 4 == 0 ? Flake : y % 3 == 0 ? Scale : Rust;
        return u < 0 ? "766251" : "504348";
    }
}
