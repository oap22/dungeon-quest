using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;

// The rusty sword gets a notch for each death. It cuts deeper into a kind that has killed the traveller.
public sealed partial class Visit
{
    internal sealed partial class Journey
    {
        /// <summary>Kinds of creature that have killed the traveller. One death for each kind counts.</summary>
        public HashSet<string> Killers {get;set;}=new();
        /// <summary>Oswin gave the rusty sword back after the trade.</summary>
        public bool BladeBack {get;set;}
    }
    void HoldGrudge()
    {
        if(Memory || Hero.Fight is not {} fight)return;
        var killer=fight.Foes.Where(f=>f.Life>0 && !f.Walked).MinBy(f=>Vector2.DistanceSquared(f.Enemy,Hero.Feet));
        if(killer!=null && fight.Kind(killer) is {Length:>0} kind)Progress.Killers.Add(kind);
    }
    /// <summary>The rusty sword is in Oswin's shop, and he will give it back.</summary>
    internal bool KeepsBlade=>Progress.Traded && !Progress.BladeBack;
    const string AskBlade="Do you still have the rusty sword?";
    void ReturnBlade()
    {
        // Without room in the bag, it goes to the chest at the inn.
        if(!KeepsBlade)return;
        Progress.BladeBack=true;
        if(!Pack("rusty-sword"))Progress.Chest.Add("rusty-sword");
        Gain("rusty-sword");
    }
    void ValidateGrudges()
    {
        if(Progress.BladeBack && !Progress.Traded || Progress.Killers==null || Progress.Killers.Count>80 || Progress.Killers.Any(kind=>string.IsNullOrEmpty(kind) || kind.Length>40))
            throw new InvalidDataException("Invalid grudges");
    }
}
