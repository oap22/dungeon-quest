using System.Numerics;

// What the drawing needs to know about Aldren's hands. No game rules here.
/// <summary>Closed and open fingers must never look alike: the fight depends on it.</summary>
internal enum Grip { Hold, Closed, Open, Flat, Stuck, Pull, Broken }
/// <summary>One of six hands. Even arms are on the left of the screen, odd arms on the right. 0 and 1 are the top pair, 4 and 5 the low pair.
/// At is the palm on the floor and Height is how far it is above it. Strain runs from 0 to 1 with a warning. Flash is the hit flash in seconds.</summary>
internal readonly record struct AldrenHand(int Arm,Vector2 At,float Height,Grip Grip,float Strain,float Flash);
