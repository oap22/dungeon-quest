using System.Collections.Generic;
using System.Numerics;

// What people say about the sword, the rapier and the needle. Nothing here is saved: they say it once in each sitting.
public sealed partial class Visit
{
    internal const string OldWoman="Old woman",GuessWho="Guess who?";
    internal static readonly Vector2 HerSeat=new(400,294);
    readonly HashSet<string> bladeTales=new();
    bool Owns(string item)=>System.Array.IndexOf(Gear.Slots,item)>=0;
    /// <summary>In the new morning, the owner of the rapier is home again.</summary>
    internal bool SheIsHome=>Map==Place.Inn && Progress.Blessed && Owns("rapier");
    /// <summary>The rusty sword is gone from its hook, and somebody left prints.</summary>
    internal bool HookEmpty=>Map==Place.Store && Progress.Blessed && KeepsBlade;

    bool BladeTalk(string who)
    {
        string held=Gear.Item(Inventory.WeaponSlot);
        if(who==OldWoman){
            Say(OldWoman,"Show me that. There is a name on the plate.");
            Say("Traveller","She reads it. She laughs until she cries. Then she bows to me, very low.");
            Say(OldWoman,"Keep it. But let them go first.");
        }else if(who=="Pip" && Progress.Blessed && Progress.Needle && bladeTales.Add("mask")){
            Say("Pip",GuessWho);
            Say("Traveller","It is a paper mask, with two holes. It is my face.");
            Say("Traveller","I leave the needle where it is.");
        }else if(who=="Oswin" && Fallen>=4 && !Progress.Blessed && held=="sword" && bladeTales.Add("mark")){
            Say("Traveller","Oswin turns my sword over, and looks for the mark of the miller. The metal is smooth.");
            Say("Oswin","I bought this from somebody.");
        }else if(held=="rapier" && AldrenFallen && !Progress.Blessed && Line=="" && who is "Nella" or "Mari" or "Bram" or "Farmer" or "Oswin" && Map is Place.Bakery or Place.Apothecary or Place.Inn or Place.Green or Place.Store or Place.Bridge && bladeTales.Add("hand "+who)){
            Say("Traveller","First, a hand is held out for the rapier.");
            Say(who,"I'm sorry. I don't know why I did that.");
        }else return false;
        Advance();
        return true;
    }
    /// <summary>After the farewell with Oswin: the other traveller was faster.</summary>
    void AskForTheRustyOne()
    {
        if(!KeepsBlade)return;
        Say("Traveller","I ask him for the rusty sword. The hook is empty.");
        Say("Oswin","But you came for it this morning.");
        Say("Traveller","There are boot prints on the floor. They are my size.");
    }
}
