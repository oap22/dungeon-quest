using System;
using System.Numerics;

/// <summary>What one stitch of the seam is doing.</summary>
enum Stitch { Dust, Rise, Stuck, Sewn, Cut }
/// <summary>One loop of root over the tear. Progress runs from 0 to 1 within its state.</summary>
readonly record struct HollowLoop(Vector2 At,Stitch State,float Progress=0,float Flash=0);
/// <summary>The line of the tear across the hall, in room pixels.</summary>
static class HollowSeam
{
    /// <summary>The ground that a rising loop hurts: an ellipse this wide and .6 as high.</summary>
    public const float Reach=17;
    /// <param name="t">0 at the left end, 1 at the right end.</param>
    public static Vector2 At(float t)=>new(44+392*t,132+7*MathF.Sin(t*7.5f+.6f)-14*MathF.Sin(t*MathF.PI)*.4f);
}
