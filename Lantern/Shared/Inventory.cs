using System.Collections.Generic;

/// <summary>Twenty bag slots followed by weapon, shield, and clothing slots.</summary>
public sealed class Inventory
{
    public const int BagSize = 20;
    public const int WeaponSlot = 20;
    public const int ShieldSlot = 21;
    public const int ClothingSlot = 22;
    public const int SlotCount = 23;

    // Public, settable state keeps System.Text.Json round trips straightforward.
    [System.Text.Json.Serialization.JsonRequired]
    public string[] Slots { get; set; } = StarterSlots();

    public Inventory() { }

    static string[] StarterSlots()
    {
        var slots = new string[SlotCount];
        slots[0] = "axe";
        slots[1] = "shield";
        slots[2] = "buckler";
        slots[3] = "tunic";
        slots[4] = "potion";
        slots[5] = "apple";
        slots[6] = "map";
        slots[7] = "lantern";
        slots[WeaponSlot] = "sword";
        slots[ClothingSlot] = "cloak";
        return slots;
    }

    public string Item(int index) => Slots != null && index >= 0 && index < Slots.Length
        ? Slots[index] ?? "" : "";

    public bool Valid()
    {
        if (Slots == null || Slots.Length != SlotCount) return false;
        for (int i = 0; i < Slots.Length; i++)
            if (!Fits(i, Item(i))) return false;
        return true;
    }

    static bool Fits(int index, string id) =>
        id == "" || (Catalog.TryGetValue(id, out var item) && (index < BagSize || item.Slot == index));

    public bool Move(int from, int to)
    {
        if (!Valid() || from < 0 || from >= SlotCount || to < 0 || to >= SlotCount) return false;
        // Check both directions before swapping an occupied slot.
        if (!Fits(from, Item(to)) || !Fits(to, Item(from))) return false;
        (Slots[from], Slots[to]) = (Slots[to], Slots[from]);
        return true;
    }

    public bool Equip(int index)
    {
        if (!Valid() || !Catalog.TryGetValue(Item(index), out var item)) return false;
        if (index < BagSize) return item.Slot >= 0 && Move(index, item.Slot);
        for (int i = 0; i < BagSize; i++)
            if (Item(i) == "") return Move(index, i);
        return false;
    }

    // Stable order regardless of where the player moved an item in the bag.
    static readonly string[] WeaponOrder = { "sword", "axe", "rusty-sword" };

    public bool CycleWeapon(int direction)
    {
        if (direction is not (-1 or 1)) return false;
        int current = System.Array.IndexOf(WeaponOrder, Item(WeaponSlot));
        if (current < 0 && direction < 0) current = 0;
        for (int step = 1; step <= WeaponOrder.Length; step++)
        {
            int index = (current + direction * step + WeaponOrder.Length) % WeaponOrder.Length;
            string weapon = WeaponOrder[index];
            if (weapon == Item(WeaponSlot)) continue;
            for (int slot = 0; slot < BagSize; slot++)
                if (Item(slot) == weapon) return Equip(slot);
        }
        return false;
    }

    public bool ConsumePotion()
    {
        for (int slot = 0; slot < BagSize; slot++)
        {
            if (Item(slot) != "potion") continue;
            Slots[slot] = null;
            return true;
        }
        return false;
    }

    sealed record Definition(string Name, string Description, int Slot = -1);
    static readonly Dictionary<string, Definition> Catalog = new()
    {
        ["rusty-sword"] = new("Rusty sword", "Pitted edge. Half damage.", WeaponSlot),
        ["rusty-shield"] = new("Rusty shield", "Stops half of melee damage.", ShieldSlot),
        ["sword"] = new("Sword", "A balanced blade for the road.", WeaponSlot),
        ["axe"] = new("Axe", "A heavy axe with a broad edge.", WeaponSlot),
        ["shield"] = new("Shield", $"1/8 melee. Reflects {Bolt.OakDamage}.", ShieldSlot),
        ["buckler"] = new("Buckler", $"1/4 melee. Reflects {Bolt.BucklerDamage}.", ShieldSlot),
        ["cloak"] = new("Cloak", "A wool cloak for cold nights.", ClothingSlot),
        ["tunic"] = new("Tunic", "A simple linen tunic.", ClothingSlot),
        ["potion"] = new("Potion", "Restores one heart. X or H."),
        ["bread"] = new("Bread", "A fresh loaf from Nella."),
        ["apple"] = new("Apple", "A crisp apple for the journey."),
        ["map"] = new("Map", "A hand-drawn map of the valley."),
        ["lantern"] = new("Lantern", "A brass lantern with a fresh wick.")
    };

    public static string Name(string id) => Catalog.TryGetValue(id, out var item) ? item.Name : "";
    public static string Description(string id) => Catalog.TryGetValue(id, out var item) ? item.Description : "";
}
