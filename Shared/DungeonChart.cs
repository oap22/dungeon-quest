using System.Collections.Generic;
using System.Linq;

// Room coordinates are in map cells. Only discovered geometry reaches the renderer.
internal sealed record DungeonChart(DungeonChart.Room[] Rooms, DungeonChart.Door[] Doors, int Current, bool HasMap)
{
    internal readonly record struct Room(int Id, int X, int Y, bool Visited = false, bool Secret = false);
    internal readonly record struct Door(int A, int B);
    internal DungeonChart Visible()
    {
        var rooms = Rooms.Where(r => r.Id == Current || r.Visited || (HasMap && !r.Secret)).ToArray();
        var ids = rooms.Select(r => r.Id).ToHashSet();
        return new(rooms, Doors.Where(d => ids.Contains(d.A) && ids.Contains(d.B)).ToArray(), Current, HasMap);
    }
}
