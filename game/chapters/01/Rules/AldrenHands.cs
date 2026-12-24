using System.Numerics;

/// <summary>What one of Aldren's hands is doing. Closed and Open are the true and the false reach.</summary>
internal enum Grip { Hold, Closed, Open, Flat, Stuck, Pull, Broken }

/// <summary>One of Aldren's six hands. The drawing works out the shoulder, the elbows and the fingers.</summary>
/// <param name="Arm">0 and 1 are the top pair, 2 and 3 the middle pair, 4 and 5 the low pair. Even arms are on the left.</param>
/// <param name="At">Ground point below the palm. A hand that holds the door or is broken has its own place.</param>
/// <param name="Height">Height of the palm above the ground.</param>
/// <param name="Strain">How far a warning has come, from 0 to 1.</param>
/// <param name="Flash">Seconds left of the flash after a hit.</param>
/// <param name="Way">The way that a flat hand points: -1 is left, 1 is right.</param>
internal readonly record struct AldrenHand(int Arm,Vector2 At,float Height,Grip Grip,float Strain=0,float Flash=0,int Way=1);
