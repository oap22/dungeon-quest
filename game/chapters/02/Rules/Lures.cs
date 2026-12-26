using System;
using System.Linq;
using System.Numerics;

public sealed partial class Visit
{
    /// <summary>How long a copy studies a real thing, and how near it has to be to notice.</summary>
    internal const float StudySeconds=3.4f,StudyReach=104;
    static readonly string[] carved={"Rootling","Briarwolf","Sporecap","Archer","Spitter"};
    partial void ShowCopy(Vector2 at,bool now,ref bool noticed)
    {
        var pack=(Band as WealdBand)?.Wilds ?? (Chamber is not null?(Challenge as RiverTrial)?.Pack:null);
        var one=pack?.Pack.Where(w=>w.Body.Life>0 && !w.Buried && w.Daze<=0 && Array.IndexOf(carved,w.Kind)>=0 && Vector2.Distance(w.Body.Enemy,at)<StudyReach)
            .MinBy(w=>Vector2.DistanceSquared(w.Body.Enemy,at));
        if(one==null)return;
        noticed=true;
        if(!now)return;
        one.Daze=StudySeconds;one.Body.Attack=0;
        one.Aim=Wilds.Unit(at-one.Body.Enemy);
    }
}
