using System;
using System.Text.Json;

public static class GearChecks
{
    static void Check(bool condition)
    {
        if (!condition) throw new Exception("Gear check failed");
    }

    public static void Run()
    {
        var inventory = new Inventory();
        Check(inventory.Valid() && inventory.Item(20) == "sword" && inventory.Item(22) == "cloak");
        Check(inventory.Item(-1) == "" && inventory.Item(23) == "");
        Check(!inventory.Move(4, 20) && !inventory.Move(21, 0) && !inventory.Move(22, 20));
        Check(inventory.Valid() && inventory.Item(4) == "potion" && inventory.Item(20) == "sword");
        Check(inventory.Move(0, 1) && inventory.Item(0) == "shield" && inventory.Item(1) == "axe");
        Check(!inventory.Move(-1, 0) && !inventory.Move(0, 23));
        Check(inventory.Equip(0) && inventory.Item(21) == "shield" && inventory.Item(0) == "");
        Check(inventory.Equip(21) && inventory.Item(0) == "shield" && inventory.Item(21) == "");
        Check(inventory.Equip(1) && inventory.Item(20) == "axe" && inventory.Item(1) == "sword");

        foreach(var id in new[]{"axe","hammer","trident","crescent","winter","maul","starfall"}){
            var bag=new Inventory();
            bag.Slots[0]=id;
            Check(bag.Equip(1) && bag.Item(21)=="shield");
            // A two-handed weapon takes the shield off, and a one-handed one brings it back.
            Check(!bag.Move(0,20) && bag.Equip(0) && bag.Item(20)==id && bag.Item(21)=="" && bag.Count("shield")==1 && bag.Valid());
            var saved=JsonSerializer.Deserialize<Inventory>(JsonSerializer.Serialize(bag));
            Check(saved.Equip(saved.Find("sword")) && saved.Item(20)=="sword" && saved.Item(21)=="shield" && saved.Count("shield")==1);
            // Another shield picked now waits for the free hand. Picked again, it stays in the pack.
            Check(bag.Equip(bag.Find("buckler")) && bag.Item(21)=="" && bag.Stowed=="buckler");
            Check(bag.Equip(bag.Find("sword")) && bag.Item(21)=="buckler" && bag.Has("shield"));
            Check(bag.Equip(bag.Find(id)) && bag.Equip(bag.Find("buckler")) && bag.Stowed==null);
            Check(bag.Equip(bag.Find("sword")) && bag.Item(21)=="");
            // A shield that the player took off stays off.
            Check(bag.Equip(bag.Find(id)) && bag.Equip(bag.Find("sword")) && bag.Item(21)=="");
            bag.Slots[20]=id;bag.Slots[21]="shield";
            Check(!bag.Valid());
        }
        Quick();
        Places();
        var restored = JsonSerializer.Deserialize<Inventory>(JsonSerializer.Serialize(inventory));
        Check(restored != null && restored.Valid() && restored.Item(20) == inventory.Item(20));
        var invalidLength = new Inventory { Slots = new string[22] };
        var wrongGear = new Inventory();
        wrongGear.Slots[21] = "axe";
        Check(!invalidLength.Valid() && !wrongGear.Valid());
        Check(Inventory.Name("lantern") == "Lantern" && Inventory.Description("lantern").Length > 0);
        Remap();
        Console.WriteLine("Inventory swaps, equip/unequip, invalid state rejection, and JSON round trip passed.");
    }

    static void Quick()
    {
        var bag=new Inventory();
        Check(string.Join(",",bag.QuickWeapons())=="sword,axe,,");
        foreach(string id in new[]{"hammer","saber","fang"})bag.Add(id);
        Check(string.Join(",",bag.QuickWeapons())=="sword,axe,saber,hammer");
        Check(!bag.DrawQuick(0) && bag.DrawQuick(2) && bag.Item(20)=="saber" && !bag.DrawQuick(4));
        // Only the four chosen weapons take part, and both ways around.
        string seen="";
        for(int i=0;i<4;i++){Check(bag.CycleWeapon(1));seen+=bag.Item(20)+" ";}
        Check(seen=="hammer sword axe saber " && bag.CycleWeapon(-1) && bag.Item(20)=="axe");
        Check(bag.SetQuick(0,"fang") && string.Join(",",bag.QuickWeapons())=="fang,axe,saber,hammer");
        Check(bag.SetQuick(1,"fang") && string.Join(",",bag.QuickWeapons())=="axe,fang,saber,hammer");
        Check(!bag.SetQuick(1,"rapier") && !bag.SetQuick(1,"shield") && !bag.SetQuick(4,"fang"));
        // A weapon outside the cross goes to its first weapon.
        Check(bag.Equip(bag.Find("sword")) && bag.CycleWeapon(1) && bag.Item(20)=="axe");
        Check(bag.Replace("fang","rapier") && bag.QuickWeapons()[1]=="rapier" && bag.Take("rapier") && bag.QuickWeapons()[1]=="sword");
        bag.Quick=new[]{"axe","axe","moon",null};
        Check(string.Join(",",bag.QuickWeapons())=="axe,sword,saber,hammer");
    }

    static void Places()
    {
        // Every weapon in the game has one place on the Gear page.
        var all=new System.Collections.Generic.List<string>();
        foreach(var row in new[]{Inventory.Weapons,Inventory.Shields,Inventory.Clothes,Inventory.Food})all.AddRange(row);
        Check(new System.Collections.Generic.HashSet<string>(all).Count==all.Count && all.TrueForAll(id=>Inventory.Name(id)!="" && Inventory.Text(id)!=""));
        foreach(var weapon in WeaponCombat.All){
            Check(Array.IndexOf(Inventory.Weapons,weapon.Id)>=0);
            var (damage,speed,reach)=WeaponCombat.Rating(weapon.Id);
            Check(damage is >=1 and <=5 && speed is >=1 and <=5 && reach is >=1 and <=5);
            foreach(var other in WeaponCombat.All)
                Check((weapon.Damage<=other.Damage || damage>=WeaponCombat.Rating(other.Id).Damage) && (weapon.SwingSeconds>=other.SwingSeconds || speed>=WeaponCombat.Rating(other.Id).Speed));
        }
    }

    static void Remap()
    {
        // Pad buttons 0 to 12 and keys 100 to 116. Walking has no pad button, and the sword has two.
        var map=new Buttons(deed=>new[]{deed<Deed.WalkUp?new Bind('b',(int)deed):default,deed==Deed.Sword?new Bind('t',5):default,new Bind('k',100+(int)deed),default});
        Check(map.First(Deed.WalkUp,true).Empty && map.First(Deed.Sword,true)==new Bind('b',1));
        // A taken button changes places with the old one.
        Check(map.Set(Deed.Act,0,new('b',3))==null && map.Has(Deed.Act,new('b',3)) && map.Has(Deed.Heal,new('b',0)));
        // The last button of a deed cannot go to an empty place.
        Check(map.Set(Deed.Act,1,new('b',0))==Deed.Heal && map.Has(Deed.Heal,new('b',0)) && map[Deed.Act,1].Empty);
        // A spare one can.
        Check(map.Set(Deed.Act,1,new('t',5))==null && map[Deed.Sword,1].Empty && map.Has(Deed.Act,new('t',5)));
        Check(map.Set(Deed.Act,0,new('t',5))==null && map[Deed.Act,1]==new Bind('b',3) && map.Set(Deed.Act,2,new('m',1))==null);
        foreach(Deed deed in Buttons.Deeds)foreach(bool pad in new[]{true,false})
            Check(!map.First(deed,pad).Empty || pad && deed>=Deed.WalkUp);
        var copy=new Buttons(deed=>new[]{deed<Deed.WalkUp?new Bind('b',(int)deed):default,default,new Bind('k',100+(int)deed),default});
        Check(copy.Read(map.Write));
        foreach(Deed deed in Buttons.Deeds)Check(copy.Write(deed)==map.Write(deed));
        // A damaged file changes nothing.
        foreach(string bad in new[]{"b1","b1 - k5","x1 - k900 -","k900 - k901 -","b9 - k900 -","- - k900 -","b900 - - -","bq - k900 -"})
            Check(!copy.Read(deed=>deed==Deed.Act?bad:copy.Write(deed)) && copy.Write(Deed.Act)==map.Write(Deed.Act));
        Check(copy.Read(deed=>"") && copy.Has(Deed.Act,new('b',0)));
    }
}
