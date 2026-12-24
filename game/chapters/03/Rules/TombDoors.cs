using System;
using System.Numerics;

/// <summary>The doors and name stones of Azhar's Rest, in room pixels. The picture and the hits read the same places.</summary>
static class TombDoors
{
    /// <summary>The back wall comes down to here. Nobody can stand above this line.</summary>
    public const int WallFoot=46;
    /// <summary>Six doors: four in the back wall from left to right, then one in each side wall.</summary>
    public static readonly Vector2[] Feet={new(14,WallFoot),new(118,WallFoot),new(362,WallFoot),new(466,WallFoot),new(-16,196),new(496,196)};
    /// <summary>The tall door in the middle is his own.</summary>
    public static readonly Vector2 Middle=new(240,WallFoot);
    /// <summary>The middle of the sill as it is painted. The side doors stand back from the room.</summary>
    public static Vector2 Frame(int door)=>door<4?Feet[door]:new(door==4?-49:529,176);
    /// <summary>The way out of a door into the room.</summary>
    public static Vector2 Out(int door)=>door<4?new(0,1):door==4?new(1,0):new(-1,0);
    /// <summary>Where an arm comes through, above the floor.</summary>
    public static Vector2 Mouth(int door)=>Frame(door)-new Vector2(0,34);
    /// <summary>How far the blade reaches from a door.</summary>
    public const float Reach=86;
    /// <summary>True on the ground that the blade cuts in front of a door.</summary>
    public static bool Swing(Vector2 p,int door)=>p.Y>WallFoot && Vector2.Distance(p,Feet[door])<Reach;
    /// <summary>In the last part the blade comes out of every door but one. This circle at the dark door is safe.</summary>
    public const float Safe=50;
    /// <summary>Stones with names: eight columns of three between the doors.</summary>
    public const int Stones=24;
    static readonly int[] columns={52,82,152,182,298,328,400,430};
    /// <summary>The middle of one stone on the wall. The numbers run down each column.</summary>
    public static Vector2 Stone(int index)=>new(columns[index/3],-24+index%3*20);
}
