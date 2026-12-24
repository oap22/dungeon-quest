using System.Numerics;

// Multipliers are independent. 1 means full effect, 0 means immune.
public sealed record EnemyStats(int Health, float Knockback = 1, float ReflectedDamage = 1)
{
    public static readonly EnemyStats Mudbell = new(12, Knockback: .5f, ReflectedDamage: .5f);
    public static readonly EnemyStats SmallCrab = new(3);
    public static readonly EnemyStats Gloamwing = new(6);
}

// A swing can catch several targets once each.
public sealed class Foe
{
    public Vector2 Enemy, Recoil;
    public float Life;
    public int Facing = 4;
    public float Attack, Flash;
    public bool HeavyHit, HitThisSwing;
    public int Poison;
    public float PoisonTime;
    public float SlowTime;
    /// <summary>The Cut Name: the attack used last, the one held back, and for how long.</summary>
    internal string LastAttack = "", Cut = "";
    internal float CutTime;
    /// <summary>Time that the second of two beats still shows.</summary>
    internal float BeatTime;
    /// <summary>Letters that the sting has cut. A whole word sends an ordinary foe away.</summary>
    internal int Letters;
    /// <summary>It has stopped fighting and is leaving. It drops nothing.</summary>
    internal bool Walked;
    internal Vector2 Away;
    internal float WalkTime;
    /// <summary>The maul's fire touched it. It can't heal.</summary>
    internal bool Burnt;
    /// <summary>Hits of cold so far, and the seconds that are left in the ice.</summary>
    internal int Frost;
    internal float Frozen;
    /// <summary>It came out of the ice by itself, and it hurries.</summary>
    internal float Rush;
    /// <summary>The ice just broke.</summary>
    internal float Shards;
    /// <summary>It died in the ice. The others never learn what it saw.</summary>
    internal bool Dreamless;
    /// <summary>A hole in its shield or armour. Blows go straight through.</summary>
    internal bool Pierced;
    /// <summary>Seconds that Dawnbringer still shows it. It can be hit, wherever it hides.</summary>
    internal float Shown;
    /// <summary>The needle hit it cleanly a moment ago.</summary>
    internal float Pricked;
    /// <summary>It lost its mask and sat down. It drops nothing.</summary>
    internal bool Sat;
    /// <summary>Under the ground or out of the way. Nobody bumps into it.</summary>
    internal bool Below;

    internal bool Valid(int maxLife) =>
        Encounter.Inside(Enemy) == Enemy && Recoil.LengthSquared() <= 48 * 48 + 1 &&
        Facing is >= 0 and < 8 && Life >= 0 && Life <= maxLife && Poison is >= 0 and <= 3 && PoisonTime is >= 0 and <= 1 && SlowTime is >= 0 and <= 3 &&
        Attack >= 0 && Attack <= Encounter.Windup + Encounter.Recovery &&
        Flash is >= 0 and <= .16f;
}
