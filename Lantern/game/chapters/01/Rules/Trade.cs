using System;
using System.IO;

// Oswin takes his rusty loan back and hands over a sound pair.
public sealed partial class Visit
{
    internal sealed partial class Journey
    {
        public bool Traded {get;set;}
    }
    internal bool CanTrade=>AldrenFallen && Armed && !Progress.Traded;
    static readonly (string Old,string New)[] bargain={("rusty-sword","sword"),("rusty-shield","shield")};
    internal void Trade()
    {
        if(!CanTrade)return;
        Progress.Traded=true;
        foreach(var (old,fresh) in bargain){
            // The new piece takes the place of the old one, in a hand or in the bag.
            int slot=Array.IndexOf(Gear.Slots,old);
            if(slot>=0)Gear.Slots[slot]=fresh;
            else if(Progress.Chest.Remove(old) && !Pack(fresh))Progress.Chest.Add(fresh);
            if(Progress.Temper.Remove(old,out int level))Progress.Temper[fresh]=level;
            Gain(fresh);
        }
    }
    void OfferTrade()
    {
        Say("Oswin","My brother forged this pair before he took to the wheel. Same maker's mark as the rusty ones.");
        Say("Oswin","The sword cuts twice as deep. The shield stops nearly everything.");
        pages.Enqueue(()=>{Trade();Advance();});
    }
    void ValidateTrade()
    {
        if(Progress.Traded && !AldrenFallen)throw new InvalidDataException("Invalid trade");
    }
}
