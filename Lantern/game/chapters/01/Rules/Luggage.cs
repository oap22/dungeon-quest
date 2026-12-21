using System;

public sealed partial class Visit
{
    internal bool AtInn=>Progress.Area is "keep/14" or "keep/15" || Map==Place.Inn || Current?.Settlement==true;

    internal bool Deposit(int slot)
    {
        if(!AtInn || slot<0 || slot>=Inventory.BagSize || Gear.Item(slot)=="")return false;
        Progress.Chest.Add(Gear.Item(slot));
        Gear.Slots[slot]=null;
        return true;
    }

    internal bool Withdraw(int row)
    {
        if(!AtInn || row<0 || row>=Progress.Chest.Count || !Pack(Progress.Chest[row]))return false;
        Progress.Chest.RemoveAt(row);
        return true;
    }
}
