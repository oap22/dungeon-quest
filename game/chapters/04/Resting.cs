using System;

// How a boss stands still. The walk owns frames 0 to 7, so rest has eight frames of its own.
static partial class Bestiary
{
    /// <summary>The first of the eight frames of rest.</summary>
    internal const int Rests=16;
    /// <summary>The frame of rest at this moment. One breath takes a second and a half.</summary>
    internal static int RestFrame(float clock)=>Rests+((int)(clock*5.3f)&7);
    static bool Resting(Pose p)=>p.Frame>=Rests;
    /// <summary>One pixel up while the chest is full. A part that follows later has a delay in frames.</summary>
    static float Inhale(Pose p,int late=0)=>Resting(p) && (p.Frame-Rests-late+8)%8 is >=1 and <=4?-1:0;
    /// <summary>A slow wave through cloth, from -1 to 1. It starts at the shoulder and reaches the edge later.</summary>
    static float Wave(Pose p,float late)=>Resting(p)?MathF.Sin((p.Frame-Rests)*MathF.Tau/8-late):0;
}
