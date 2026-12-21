using System.Numerics;

// Each claw commits independently. A swing can catch several crabs once each.
public sealed class Crab
{
    public Vector2 Enemy, Recoil;
    public int Life, Facing = 4;
    public float Attack, Flash;
    public bool HeavyHit, HitThisSwing;

    internal bool Valid(int maxLife) =>
        Encounter.Inside(Enemy) == Enemy && Recoil.LengthSquared() <= 257 &&
        Facing is >= 0 and < 8 && Life >= 0 && Life <= maxLife &&
        Attack >= 0 && Attack <= Encounter.Windup + Encounter.Recovery &&
        Flash is >= 0 and <= .16f;
}
