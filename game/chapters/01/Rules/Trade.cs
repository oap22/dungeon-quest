using System;
using System.IO;

// Oswin takes the rusty pair from the mud and hands over a sound one.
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
        Say("Oswin","The miller made these too. They have the same mark as the rusty ones.");
        Say("Oswin","This sword hits twice as hard. The shield stops almost everything.");
        pages.Enqueue(()=>{Trade();Advance();});
    }
    void ValidateTrade()
    {
        if(Progress.Traded && !AldrenFallen)throw new InvalidDataException("Invalid trade");
    }
}
