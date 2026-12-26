using System;
using System.Linq;

// What holds a room shut, what a death takes away and which foes come back.
public sealed partial class Visit
{
    static readonly string[] minibosses={"Stonebound","Bronze Sentinel","Abyssal Lancer","Golden Executioner",
        "Commander Eirik","Winter Knight","Sentinel","Twins","Castellan","Perfect Knight","Auren"};
    /// <summary>A named foe that stays beaten. Everything else returns after a death.</summary>
    static bool Miniboss(Site site,Hall hall)=>Array.IndexOf(minibosses,hall.Enemy)>=0 ||
        SecretBosses.ContainsValue(hall.Enemy) || site.Door=="grove" && hall.Enemy=="Knight";
    /// <summary>The first foe leads the room, and the rest fall with it. Pairs and swarms have no leader.</summary>
    bool Led
    {
        get {
            var hall=Chamber;
            if(!ReferenceEquals(ledHall,hall))(led,ledHall)=(Miniboss(Temple,hall) && hall.Enemy!="Twins" && !SecretBosses.ContainsValue(hall.Enemy),hall);
            return led;
        }
    }
    Hall ledHall;
    bool led;

    /// <summary>No door opens while a foe in the room can still fight.</summary>
    internal bool LockedIn=>Chamber is not null && Hero.Fight?.Cleared==false && !Challenge.Peaceful && !Challenge.Yields;

    /// <summary>Hearts and coins on the ground are lost with the traveller. A foe that returns can drop its coin again.</summary>
    void LoseDrops()
    {
        Fragments.Clear();
        heart=null;
        Progress.Spoils.Clear();
        Progress.SafeRoads.RemoveWhere(area=>Haunts.TryGetValue(area,out var haunt) && haunt.Returns);
        // Mudbell (20) and the Gloamwing (30) never return, so their record stays.
        Progress.FallenFoes.RemoveWhere(id=>id is not (20 or 30) && Progress.Prizes.ContainsKey(id));
        Progress.Prizes.Clear();
    }
}
