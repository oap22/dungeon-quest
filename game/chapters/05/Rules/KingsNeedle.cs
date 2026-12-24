using System;
using System.IO;
using System.Linq;
using System.Numerics;

// A mask hangs on the wall of the ballroom, with a needle through it. Auren used it once, on himself.
public sealed partial class Visit
{
    internal const string PinnedMask="Mask on the wall";
    static void NeedleSight()=>Sights.Add(new(PinnedMask,"keep/5",NeedleWall,42,(v,_)=>{
        v.Say("Traveller","A mask hangs here, with a long needle through the forehead. There is still gold thread in it.");
        v.Say("Traveller","I pull it out. The mask falls, and the music misses a beat.");
        v.pages.Enqueue(()=>{v.PullNeedle();v.Advance();});
        return Array.Empty<string>();
    },"",null,null,v=>v.NeedleHangs));
}

internal sealed partial class RoyalTrial
{
    /// <summary>One guard heard the music stop. It turns round slowly, and there is time for one good thrust.</summary>
    internal override void Hears()
    {
        var guard=new MaskedGuard(240,104,3){Turning=MaskedGuard.TurnSeconds,Awake=0};
        if(Horde==null)Horde=Horde.InHall(World,1,guard);else Horde.Add(guard);
        Quiet=1;
    }
    /// <summary>Seconds in which nobody plays.</summary>
    internal float Quiet {get;private set;}
}
