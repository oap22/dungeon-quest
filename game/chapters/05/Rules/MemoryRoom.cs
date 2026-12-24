using System;
using System.Numerics;

/// <summary>What each picture shows. Two of them are the moves that he pays for.</summary>
enum Memory { Blow, Hand, Turn, Mother, Crown, Red, Armour, Child, You }

/// <summary>Auren's room, in room pixels. It has three floors, and the pictures hang in new places on each.</summary>
static class MemoryRoom
{
    public const int Turns=3;
    /// <summary>The wall behind him comes down to here on every floor. Nobody can stand above this line.</summary>
    public const int WallFoot=48;
    /// <summary>The middle of each picture. There are eight on every floor.</summary>
    public static Vector2 Picture(int index)=>new(index<4?-24+index*56:312+(index-4)*56,4);
    /// <summary>Half the size of a picture, with its frame.</summary>
    public const int HalfWide=22,HalfHigh=28;
    /// <summary>The great blow hits this circle.</summary>
    public const float Blow=70;
    /// <summary>Half the width of the hand of light.</summary>
    public const float Beam=13;
    /// <summary>A falling chair hits this circle.</summary>
    public const float Chair=24;
    public static bool InBeam(Vector2 p,Vector2 from,Vector2 way)
    {
        var to=p-from;
        return Vector2.Dot(to,way)>0 && MathF.Abs(to.X*way.Y-to.Y*way.X)<Beam;
    }
}
