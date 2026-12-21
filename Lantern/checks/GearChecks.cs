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

        var restored = JsonSerializer.Deserialize<Inventory>(JsonSerializer.Serialize(inventory));
        Check(restored != null && restored.Valid() && restored.Item(20) == inventory.Item(20));
        var invalidLength = new Inventory { Slots = new string[22] };
        var wrongGear = new Inventory();
        wrongGear.Slots[21] = "axe";
        Check(!invalidLength.Valid() && !wrongGear.Valid());
        Check(Inventory.Name("lantern") == "Lantern" && Inventory.Description("lantern").Length > 0);
        Console.WriteLine("Inventory swaps, equip/unequip, invalid state rejection, and JSON round trip passed.");
    }
}
