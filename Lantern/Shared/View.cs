using System;
using System.Numerics;

/// <summary>The visible window in stage coordinates.</summary>
/// <remarks>
/// Rooms, menus and boss patterns were laid out on a 480 x 270 stage. The wider
/// view keeps that stage in the middle and shows more world on every side, so
/// old positions and saves stay valid.
/// </remarks>
public static class View
{
    public const int Width=640,Height=360;
    public const int Left=-80,Top=-45,Right=Left+Width,Bottom=Top+Height;

    // Keep a world of this size filling the window. A smaller world stays centred.
    static float Track(float target,float low,float high)=>
        low>high?(low+high)/2:Math.Clamp(target,low,high);
    /// <summary>Hold the camera where the window stays inside a map area.</summary>
    public static Vector2 Hold(Vector2 target,float left,float top,float right,float bottom)=>
        new(Track(target.X,left-Left,right-Right),Track(target.Y,top-Top,bottom-Bottom));
}

/// <summary>Walkable floor and doorways of every dungeon chamber.</summary>
public static class Arena
{
    public const int Left=-16,Top=11,Right=496,Bottom=278;
}
