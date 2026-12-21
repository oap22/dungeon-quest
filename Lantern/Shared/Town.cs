using System;
using System.Numerics;

public sealed class Resident
{
    public readonly string Name, Line;
    public readonly Vector2 Home;
    public readonly int Radius;
    public readonly float Pace;
    public readonly bool StayFacingWork;
    public Vector2 Feet, Goal;
    public float Wait, Distance;
    public int Facing;
    public bool Walking;

    public Resident(string name, int x, int y, int radius, string line, float pace = 0, bool stayFacingWork = false)
    {
        Name = name;
        Home = Feet = Goal = new(x, y);
        Radius = radius;
        Pace = pace;
        StayFacingWork = stayFacingWork;
        Line = line;
    }

    public void Face(Vector2 delta)
    {
        Facing = Math.Abs(delta.X) > Math.Abs(delta.Y) ? (delta.X > 0 ? 1 : 3) : (delta.Y > 0 ? 0 : 2);
    }
}

public sealed class Town
{
    const float Separation = 14;
    const float TalkRange = 28;
    const float EndTalkRange = 38;
    const float TalkSeconds = 3;
    public const int Width = 1160, Height = 940;
    public readonly record struct Prop(string Art, int X, int Y, int HalfWidth, int Depth);
    public static readonly Prop[] Props = {
        new("fountain",640,523,37,14),
        new("cart",89,229,26,9),new("cart",1006,865,26,9),new("cart",542,823,26,9),
        new("tree",46,285,10,6),new("tree",48,594,10,6),new("tree",1090,574,10,6),
        new("tree",590,262,10,6),new("tree",692,274,10,6),new("tree",684,734,10,6),
        new("tree",1085,832,10,6),new("tree",72,864,10,6),new("tree",520,877,10,6),
        new("tree",371,291,10,6),new("tree",878,288,10,6),new("tree",971,592,10,6)
    };
    public readonly Resident[] People ={
        new("Keykeeper",360,498,0,"The narrow lanes join all three streets."),
        new("Ada",159,501,0,"Mind the sparks. Even wet boots burn.", stayFacingWork:true),
        new("Bram",287,496,0,"A dry seat by the fire, if you need one."),
        new("Iris",463,497,0,"The blue bottle is for people. Green is for roses."),
        new("Tobin",991,201,0,"The west lane leads down to the docks."),
        new("Nella",780,504,0,"Fresh loaves at sunrise. Come early."),
        new("Orin",187,798,0,"Oak bends before it breaks."),
        new("Mira",140,201,0,"I keep the old maps here."),
        new("Pip",250,548,73,"I can jump that puddle. Watch!",26),
        new("Kit",423,553,76,"Have you seen a little wooden boat?",22),
        new("Linn",462,238,62,"School is out when the bell rings twice.",23),
        new("Finn",362,844,94,"We found a frog in the rain barrel!",28),
        new("Tess",927,533,74,"Your cloak could use a stitch.",20),
        new("Nils",812,836,69,"The river is high today.",18),
        new("Elva",290,240,72,"I planted that tree when I was ten.",14),
        new("Ren",557,543,83,"A letter for the cooper. Again.",32),
        new("Sera",646,340,122,"Keep this lane clear for the watch.",25)
    };
    // Keep the generator's single state word so a reload preserves the next destination.
    uint randomState;
    Resident speaking;
    public Resident Speaker => speaking;
    float conversation;
    internal int SpeakingIndex => speaking == null ? -1 : Array.IndexOf(People, speaking);
    internal float Conversation => conversation;
    internal uint RandomState { get => randomState; set => randomState = value; }

    internal void RestoreConversation(int index, float time)
    {
        if (index < -1 || index >= People.Length) throw new ArgumentOutOfRangeException(nameof(index));
        speaking = index < 0 ? null : People[index];
        conversation = time;
    }

    public Town(int seed = 47)
    {
        randomState = unchecked((uint)seed) ^ 0x9E3779B9u;
        if (randomState == 0) randomState = 1;
        foreach (var p in People) p.Wait = NextSingle() * 2;
    }
    uint NextUInt() { uint x = randomState; x ^= x << 13; x ^= x >> 17; x ^= x << 5; randomState = x; return x; }
    float NextSingle() => (NextUInt() >> 8) / 16777216f;
    int Next(int min, int max) => min + (int)(NextUInt() % (uint)(max - min));
    public static bool Street(Vector2 p)
    {
        if (p.X < 10 || p.X > Width - 10 || p.Y < 10 || p.Y > Height - 10) return false;
        bool building = (p.X > 73 && p.X < 567) || (p.X > 713 && p.X < 1047);
        if (building && p.Y < 784 && (p.Y % 300 < 184 || p.Y % 300 > 296)) return false;
        foreach (var prop in Props)
            if (Math.Abs(p.X - prop.X) < prop.HalfWidth + 5 && Math.Abs(p.Y - prop.Y) < prop.Depth + 4) return false;
        return true;
    }
    public bool Clear(Vector2 point, Resident self = null)
    {
        if (!Street(point)) return false;
        foreach (var p in People)
            if (p != self && Vector2.DistanceSquared(point, p.Feet) < Separation * Separation) return false;
        return true;
    }
    Resident Closest(Vector2 point)
    {
        Resident nearest = null;
        float best = TalkRange * TalkRange;
        foreach (var p in People)
        {
            float d = Vector2.DistanceSquared(p.Feet, point);
            if (d < best) { nearest = p; best = d; }
        }
        return nearest;
    }
    public string Prompt(Vector2 point)
    {
        if (speaking != null) return speaking.Name + "   " + speaking.Line;
        var p = Closest(point);
        if (p != null) return "A / E   Talk to " + p.Name;
        if (point.X >= 567 && point.X <= 713) return "Fountain Lane";
        return point.Y < 300 ? "Bell Street" : point.Y < 600 ? "Lantern Row" : "Dock Street";
    }
    public void Step(Vector2 player, bool use, float dt)
    {
        conversation -= dt;
        if (conversation <= 0 || (speaking != null && Vector2.DistanceSquared(player, speaking.Feet) > EndTalkRange * EndTalkRange)) speaking = null;
        if (use) { speaking = Closest(player); conversation = TalkSeconds; }
        foreach (var p in People) UpdateResident(p, player, dt);
    }

    void UpdateResident(Resident p, Vector2 player, float dt)
    {
        p.Walking = false;
        if (p == speaking) { if (!p.StayFacingWork) p.Face(player - p.Feet); return; }
        if (p.Radius == 0) { p.Facing = 0; return; }
        if ((p.Wait -= dt) > 0) return;
        if (Vector2.DistanceSquared(p.Feet, p.Goal) < 1)
        {
            // Short local trips. Reject targets behind buildings and occupied waypoints.
            for (int attempt = 0; attempt < 8; attempt++)
            {
                var dest = p.Home + new Vector2(Next(-p.Radius, p.Radius + 1), Next(-36, 37));
                if (Clear(dest) && Vector2.DistanceSquared(p.Feet, dest) > 15 * 15) { p.Goal = dest; break; }
            }
            p.Wait = .5f + NextSingle() * 2.5f;
            return;
        }
        var direction = Vector2.Normalize(p.Goal - p.Feet);
        float amount = Math.Min(Vector2.Distance(p.Goal, p.Feet), dt * p.Pace);
        var next = p.Feet + direction * amount;
        if (!Clear(next, p) || Vector2.DistanceSquared(player, next) < Separation * Separation)
        {
            p.Goal = p.Feet;
            return;
        }
        p.Face(direction);
        p.Distance += amount;
        p.Feet = next;
        p.Walking = true;
    }
}
