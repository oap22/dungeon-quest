using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;

public sealed partial class Visit
{
    internal sealed partial class Journey
    {
        public Dictionary<string,int> Temper {get;set;}=new();
        public bool Axe {get;set;}
        /// <summary>The needle is out of the ballroom wall.</summary>
        public bool Needle {get;set;}
        /// <summary>Somebody hit a rat that bowed. They all remember it.</summary>
        public bool RatsStruck {get;set;}
    }
    internal int Iron=>Fallen+SecretClears()-Progress.Temper.Values.Sum();
    internal bool AtForge=>Progress.Area=="ironhaven" && Vector2.Distance(Feet,new(500,215))<36 ||
        Progress.Area=="keep/14" && Vector2.Distance(Feet,new(134,137))<35;
    void ValidateForge()
    {
        if(Progress.Temper==null || Progress.Temper.Count>14 ||
            Progress.Temper.Any(p=>p.Value is <1 or >3 || !WeaponCombat.IsKnown(p.Key) ||
                !Gear.Slots.Contains(p.Key)) || Iron<0 ||
            Progress.Axe && !Progress.Visited.Contains("ironhaven") ||
            Progress.Needle && !Progress.Visited.Contains("keep/5"))throw new InvalidDataException("Invalid forge record");
    }
    void Forge()
    {
        string weapon=Gear.Item(20);
        int level=Progress.Temper.GetValueOrDefault(weapon);
        Speaker="Forge";
        Line=$"Iron marks: {Iron}. Each victory leaves a mark on the anvil.";
        Options=new[]{
            new Reply(weapon==""?"No weapon equipped":$"Temper {Inventory.Name(weapon)} +{level}",""),
            new Reply(Progress.Axe || Progress.Area!="ironhaven"?"Inspect anvil":"Take the woodcutter's axe",""),
            new Reply("Leave","")};
    }
    void Smith(int choice)
    {
        string weapon=Gear.Item(20);
        if(choice==2){Advance();return;}
        Options=Array.Empty<Reply>();Selected=0;
        if(choice==1){
            if(Progress.Axe || Progress.Area!="ironhaven")Line="Three notches for each blade.";
            else{Progress.Axe=true;Award("axe");Line="An axe, freshly sharpened. Heavy enough to need both hands.";}
        }else if(weapon=="")Line="The anvil is empty.";
        else if(Progress.Temper.GetValueOrDefault(weapon)>=3)Line="The edge sings. No more hammering.";
        else if(Iron==0)Line="No marks remain.";
        else{
            Progress.Temper[weapon]=Progress.Temper.GetValueOrDefault(weapon)+1;
            Line=$"{Inventory.Name(weapon)} +{Progress.Temper[weapon]}. The iron holds.";
        }
    }
}
