using Godot;
using System;
using System.Linq;

public partial class Street
{
    // Dungeon scenes supply their current chart when entering a room.
    internal DungeonChart ActiveDungeon { get; set; }

    protected override void DrawMap()
    {
        Rim(new(40, 58, 245, 152), "ac713f", "211925");
        Rim(new(290, 58, 150, 152), "805036", "241b21");
        Rim(new(43, 61, 239, 146), "8e5830", "d6ae71");
        if (run.Fight != null) DrawRooms(new DungeonChart(new[] { new DungeonChart.Room(0, 0, 0, true) }, Array.Empty<DungeonChart.Door>(), 0, false),run.Fight.Gallery?"Gallery":"Dungeon");
        else if (ActiveDungeon != null) DrawRooms(ActiveDungeon.Visible());
        else DrawOverworld();
        TextAt(53,225, "LB / RB   Switch tabs       B   Inventory", 10);
    }
    void DrawOverworld()
    {
        bool town = run.Village != null;
        float scale = town ? .15f : .37f;
        int X(float world) => Mathf.RoundToInt(162 + scale * (world - (town ? Town.Width : 600) / 2));
        int Y(float world) => Mathf.RoundToInt(134 + scale * (world - (town ? Town.Height : 270) / 2));
        void Roof(int x, int y, int w, int h)
        {
            Ink(new(x + 2, y + 3, w, h), "96653e");
            Rim(new(x, y, w, h), "542d29", "963d2c");
            Ink(new(x + 1, y + 1, w - 2, h / 2), "c3613c");
            Ink(new(x + 1, y + h / 2, w - 2, 1), "ed9d55");
            Ink(new(x + w / 2 - 2, y + h - 3, 4, 3), "462736");
            // Worn tiles, ridge caps and chimney silhouettes.
            for (int j = 3; j < h - 2; j += 3)
                for (int i = 2; i < w - 4; i += 4)
                    if ((i * 7 + j * 5 + x + y) % 9 < 4)
                        Ink(new(x + i + (j % 2), y + j, 3, 1), j < h / 2 ? "98422c" : "773127");
            Ink(new(x + 1, y + h / 2, w - 2, 1), "f3b56d");
            Ink(new(x + 3, y + 2, 4, 5), "64372f");
            Ink(new(x + 3, y + 2, 4, 1), "e1975c");
            Ink(new(x + 3, y + h - 5, 3, 2), "f1ba64");
            Ink(new(x + w - 6, y + h - 5, 3, 2), "f1ba64");
        }
        for (int i = 0; i < 490; i++)
            Ink(new(46 + i * 73 % 232, 64 + (i * 47 + i * i) % 139, 1 + i % 2, 1), i % 2 == 0 ? "c99e61" : "e1b878");
        if (town)
        {
            // Compass rose in the blank western margin.
            for (int i = -10; i <= 10; i++)
            {
                int width = (10 - Math.Abs(i)) / 4;
                Ink(new(59 - width, 98 + i, 1 + 2 * width, 1), i < 0 ? "812e28" : "72452d");
                Ink(new(59 + i, 98 - width, 1, 1 + 2 * width), "885236");
            }
            TextAt(55, 72, "N", 10, "58352c");
        }
        int lanes = town ? 3 : 1;
        for (int row = 0; row < lanes; row++)
        {
            int y = Y(row * 300);
            Ink(new(X(10), Y(row * 300 + 194), X(town ? 1150 : 590) - X(10), Mathf.RoundToInt(77 * scale)), "f2d29a");
            for (int col = 0; col < (town ? 5 : 3); col++)
            {
                int start = town ? (col < 3 ? 80 + col * 160 : 720 + (col - 3) * 160) : col * 160;
                Roof(X(start) + 1, y + 2, Mathf.RoundToInt(160 * scale) - 2, Mathf.RoundToInt(178 * scale) - 3);
            }
        }
        if (town)
        {
            Ink(new(X(580), Y(0), 18, 141), "f2d29a");
            foreach (var p in Town.Props)
            {
                int px = X(p.X), py = Y(p.Y);
                if (p.Art == "tree")
                {
                    Ink(new(px - 3, py - 2, 7, 5), "405237");
                    Ink(new(px - 2, py - 4, 5, 5), "638049");
                    Ink(new(px - 1, py - 3, 2, 2), "aabb64");
                }
                else if (p.Art == "fountain")
                {
                    for (int dy = -6; dy <= 6; dy++)
                    {
                        int r = Mathf.RoundToInt(Mathf.Sqrt(40 - dy * dy));
                        Ink(new(px - r, py + dy, 2 * r + 1, 1), "544249");
                        if (r > 2) Ink(new(px - r + 1, py + dy, 2 * r - 1, 1), "598b99");
                    }
                    Ink(new(px - 2, py - 2, 5, 4), "beebe0");
                }
                else Rim(new(px - 4, py - 2, 9, 5), "5e3425", "985834");
            }
        }
        else
        {
            Rim(new(X(476), Y(160), 5, 40), "543138", run.Open ? "879461" : "b94431");
            Ink(new(X(564), Y(187), 2, 13), "392334");
            Ink(new(X(564), Y(187), 9, 5), "ca3132");
        }
        Pin(X(run.Feet.X), Y(run.Feet.Y));
        TextAt(300, 66, town ? "Lantern Town" : "V5 Street", 15, "ffdc93");
        Pin(305, 100);
        TextAt(318, 92, "You are here");
        TextAt(300, 120, town ? "15 buildings" : "Gate route", 11);
        if (town)
        {
            TextAt(300, 142, "Bell Street", 10);
            TextAt(300, 159, "Lantern Row", 10);
            TextAt(300, 176, "Dock Street", 10);
        }
    }

}
public abstract partial class SatchelScreen
{
    /// <summary>A worn sheet with darker, uneven borders.</summary>
    protected void Parchment(Rect2I area, bool blank = false) => Parchment(board, area, blank);
    internal static void Parchment(Canvas target, Rect2I area, bool blank = false)
    {
        void Mark(int x, int y, int w, string color) => target.FillRect(new(x, y, w, 1), Canvas.Ink(color));
        string[] tone = blank ? ["55494a", "4a3f43", "3c333a", "5d5150"] : ["dcb676", "cfa465", "b88850", "e6c58a"];
        for (int y = 0; y < area.Size.Y; y++)
        {
            int edge = Math.Min(y, area.Size.Y - 1 - y), at = area.Position.Y + y;
            int wear = 3 + (y / 3 * 7 + y / 11 * 5) % 5;
            Mark(area.Position.X, at, area.Size.X, tone[edge < 2 ? 2 : edge < 6 ? 1 : 0]);
            if (edge < 2) continue;
            Mark(area.Position.X, at, wear + 3, tone[1]); Mark(area.End.X - wear - 3, at, wear + 3, tone[1]);
            Mark(area.Position.X, at, wear / 2 + 1, tone[2]); Mark(area.End.X - wear / 2 - 1, at, wear / 2 + 1, tone[2]);
        }
        for (int i = 0; i < area.Size.X * area.Size.Y / 260; i++)
        {
            int x = 8 + (i * 67 + i * i) % (area.Size.X - 24), y = 6 + i * 29 % (area.Size.Y - 12);
            Mark(area.Position.X + x, area.Position.Y + y, 3 + i % 6, i % 3 == 0 ? tone[3] : tone[1]);
        }
    }
    protected void Pin(int x, int y)
    {
        for (int j = -5; j <= 5; j++)
        {
            int half = 5 - Math.Abs(j);
            Ink(new(x - half, y + j, half * 2 + 1, 1), "321627");
            if (half > 0) Ink(new(x - half + 1, y + j, half * 2 - 1, 1), j < 0 ? "f05250" : "b3283c");
        }
        Ink(new(x - 1, y - 1, 3, 3), "fff2b0");
    }


    internal void DrawRooms(DungeonChart chart,string title="Dungeon")
    {
        var rooms = chart.Rooms.ToDictionary(r => r.Id);
        int minX = chart.Rooms.Min(r => r.X), minY = chart.Rooms.Min(r => r.Y);
        int spanX = chart.Rooms.Max(r => r.X) - minX, spanY = chart.Rooms.Max(r => r.Y) - minY;
        int step = Math.Min(36, Math.Min(220 / (spanX + 1), 136 / (spanY + 1)));
        Vector2I Center(int id) => new(162 + (2 * (rooms[id].X - minX) - spanX) * step / 2, 134 + (2 * (rooms[id].Y - minY) - spanY) * step / 2);
        Parchment(new(44, 62, 237, 144), !chart.HasMap);
        // Shadows first, so no room darkens its neighbour.
        foreach (var r in chart.Rooms)
        {
            int w = Math.Max(2, step / 3);
            Ink(new(Center(r.Id) - Vector2I.One * (w - 2), Vector2I.One * (2 * w + 1)), chart.HasMap ? "8d6640" : "241c28");
        }
        foreach (var door in chart.Doors)
        {
            var a = Center(door.A); var b = Center(door.B);
            foreach (var (grow, tone) in new[] { (2, "332130"), (1, "a9764a") })
            {
                Ink(new(Math.Min(a.X, b.X) - grow, a.Y - grow, Math.Abs(a.X - b.X) + 2 * grow + 1, 2 * grow + 1), tone);
                Ink(new(b.X - grow, Math.Min(a.Y, b.Y) - grow, 2 * grow + 1, Math.Abs(a.Y - b.Y) + 2 * grow + 1), tone);
            }
        }
        foreach (var r in chart.Rooms)
        {
            var point = Center(r.Id);
            int w = Math.Max(2, step / 3);
            Rim(new(point.X - w, point.Y - w, 2 * w + 1, 2 * w + 1), "332130", r.Visited || r.Id == chart.Current ? "f2d590" : "957c64");
            bool seen = r.Visited || r.Id == chart.Current;
            if (w < 4) continue;
            Ink(new(point.X - w + 1, point.Y - w + 1, 2 * w - 1, 1), seen ? "fff3c6" : "b39a7c");
            Ink(new(point.X - w + 1, point.Y - w + 1, 1, 2 * w - 1), seen ? "fff3c6" : "b39a7c");
            Ink(new(point.X - w + 1, point.Y + w - 2, 2 * w - 1, 2), seen ? "c99a5b" : "6f5a50");
        }
        var here = Center(chart.Current); Pin(here.X, here.Y);
        TextAt(299, 65, title, 15, "ffdb8e");
        TextAt(299, 92, chart.HasMap ? "Map acquired" : "Explored rooms only", 11);
        Pin(305, 129); TextAt(318, 121, "Current room");
        TextAt(299, 154, "Gold   Explored", 10);
        if (chart.HasMap) TextAt(299, 173, "Grey   Unexplored", 10);
    }
}
