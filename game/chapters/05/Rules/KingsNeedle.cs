using System;
using System.IO;
using System.Linq;
using System.Numerics;

// A mask hangs on the wall of the ballroom, with a needle through it. Auren used it once, on himself.
public sealed partial class Visit
{
    internal const string PinnedMask="Mask on the wall";
    internal static readonly Vector2 NeedleWall=new(96,40);
    /// <summary>The needle is still in the wall.</summary>
    internal bool NeedleHangs=>Progress.Area=="keep/5" && !Progress.Needle && Progress.Clears.Contains("keep/5");
    static void NeedleSight()=>Sights.Add(new(PinnedMask,"keep/5",NeedleWall,42,(v,_)=>{
        v.pages.Enqueue(()=>{v.PullNeedle();v.Advance();});
        return new[]{"A mask hangs here, with a long needle through the forehead. There is still gold thread in it.","I pull it out. The mask falls, and the music misses a beat."};
    },"",null,null,v=>v.NeedleHangs));
    void PullNeedle()
    {
        if(!NeedleHangs)return;
        Progress.Needle=true;
        Award("needle");
        (Challenge as RoyalTrial)?.Hears();
    }
}

internal sealed partial class RoyalTrial
{
    /// <summary>One guard heard the music stop. It turns round slowly, and there is time for one good thrust.</summary>
    internal void Hears()
    {
        var guard=new MaskedGuard(240,104,3){Turning=MaskedGuard.TurnSeconds,Awake=0};
        if(Horde==null)Horde=Horde.InHall(World,1,guard);else Horde.Add(guard);
        Quiet=1;
    }
    /// <summary>Seconds in which nobody plays.</summary>
    internal float Quiet {get;private set;}
}
