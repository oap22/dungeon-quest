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
        return !HandConflict(Item(WeaponSlot),Item(ShieldSlot));
    }

    public static bool TwoHanded(string weapon)=>weapon is "axe" or "hammer" or "trident"
        or "crescent" or "winter" or "maul" or "starfall";

    static bool HandConflict(string weapon,string shield)=>TwoHanded(weapon) && shield!="";

    public bool Conflicts(int slot)=>slot>=0 && slot<BagSize &&
        (HandConflict(Item(slot),Item(ShieldSlot)) ||
         Catalog.TryGetValue(Item(slot),out var def) && def.Slot==ShieldSlot && TwoHanded(Item(WeaponSlot)));

    static bool Fits(int index, string id) =>
        id == "" || (Catalog.TryGetValue(id, out var item) && (index < BagSize || item.Slot == index));

    public bool Move(int from, int to)
    {
        if (!Valid() || from < 0 || from >= SlotCount || to < 0 || to >= SlotCount) return false;
        // Check both directions before swapping an occupied slot.
        if (!Fits(from, Item(to)) || !Fits(to, Item(from))) return false;
        if (Conflicts(from) && to>=BagSize || Conflicts(to) && from>=BagSize) return false;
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
    static readonly string[] WeaponOrder = { "sword", "briar", "axe", "rusty-sword", "hammer", "trident", "crescent", "winter",
        "saber", "rapier", "thornlash", "maul", "fang", "sting", "starfall", "dawnbringer" };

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
                if (Item(slot) == weapon && Equip(slot)) return true;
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

    /// <summary>Equal items of these kinds share one cell on the inventory page.</summary>
    public static bool Stacks(string id) => id is "potion" or "bread" or "apple";
    /// <summary>The slot that shows a stack. A preferred slot wins while it still holds the item.</summary>
    public int StackHead(string id, int preferred = -1)
    {
        if (preferred >= 0 && preferred < BagSize && Item(preferred) == id) return preferred;
        for (int i = 0; i < BagSize; i++) if (Item(i) == id) return i;
        return -1;
    }
    public int Count(string id)
    {
        int n = 0;
        for (int i = 0; i < BagSize; i++) if (Item(i) == id) n++;
        return n;
    }

    /// <summary>Shown numbers are twice the engine's, so the rusty sword reads as 1.</summary>
    const float Scale = 2;
    static string Number(float value) => (value * Scale).ToString("0.#", System.Globalization.CultureInfo.InvariantCulture);
    static Definition Blade(string id, string name, string text)
    {
        var profile = WeaponCombat.For(id);
        return new(name, $"Damage {Number(profile.Damage)}. {(profile.Hands == 2 ? "Two hands" : "One hand")}. {text}", WeaponSlot);
    }
    static Definition Guard(string name, string stops, float returned, string text = "") =>
        new(name, $"Stops {stops} of a blow. Sends shots back for {Number(returned)}.{text}", ShieldSlot);

    sealed record Definition(string Name, string Description, int Slot = -1);
    static readonly Dictionary<string, Definition> Catalog = new()
    {
        ["hammer"] = Blade("hammer", "Stonebreaker Hammer", "Breaks cracked stone."),
        ["trident"] = Blade("trident", "Abyssal Trident", "R / Y: piercing charge."),
        ["crescent"] = Blade("crescent", "Executioner's Crescent", "R / Y: wide spin."),
        ["winter"] = Blade("winter", "Winter's Edge", "R / Y: wave that slows foes."),
        ["saber"] = Blade("saber", "Lyra's Saber", "Fast. R / Y: lunge."),
        ["rapier"] = Blade("rapier", "Rat King's Rapier", "R / Y: counter a blow for double."),
        ["thornlash"] = Blade("thornlash", "Thornlash", "Longest reach. R / Y: pulls foes in."),
        ["maul"] = Blade("maul", "Furnace Maul", "Hits store heat. R / Y: burst."),
        ["fang"] = Blade("fang", "Corsair's Fang", "R / Y: dash through foes."),
        ["sting"] = Blade("sting", "Sting of Khepra", "Short. Poisons over time."),
        ["starfall"] = Blade("starfall", "Starfall", "Bow. Hold for a stronger shot."),
        ["dawnbringer"] = Blade("dawnbringer", "Dawnbringer", "Hits store light. R / Y: beam."),
        ["sunmirror"] = Guard("Sunmirror", "3/4", Bolt.BucklerDamage, " Turns light."),
        ["greatshield"] = Guard("Warden's Greatshield", "15/16", Bolt.BucklerDamage),
        ["armor"] = new("Caelan's armor", "Plate of the last sentinel. Changes your look only.", ClothingSlot),
        ["rusty-sword"] = Blade("rusty-sword", "Rusty sword", "Pitted edge."),
        ["rusty-shield"] = Guard("Rusty shield", "1/2", Bolt.RustyDamage),
        ["sword"] = Blade("sword", "Warrior sword", "Sharp and well balanced."),
        ["briar"] = Blade("briar", "Briar Blade", "Every second swing throws a thorn."),
        ["axe"] = Blade("axe", "Axe", "Slow, broad swing."),
        ["shield"] = Guard("Warrior shield", "7/8", Bolt.OakDamage),
        ["buckler"] = Guard("Buckler", "3/4", Bolt.BucklerDamage),
        ["adventurer"] = new("Adventurer’s Cloak", "Seven stitched stars. Changes your look only.", ClothingSlot),
        ["cloak"] = new("Cloak", "Wool, for cold nights. Changes your look only.", ClothingSlot),
        ["tunic"] = new("Tunic", "Simple linen. Changes your look only.", ClothingSlot),
        ["potion"] = new("Potion", "Restores two hearts. X or H."),
        ["bread"] = new("Bread", "A fresh loaf from Nella."),
        ["apple"] = new("Apple", "A crisp apple for the journey."),
        ["map"] = new("Map", "A hand-drawn map of the valley."),
        ["lantern"] = new("Lantern", "A brass lantern with a fresh wick.")
    };

    public static string Name(string id) => Catalog.TryGetValue(id, out var item) ? item.Name : "";
    public static string Description(string id) => Catalog.TryGetValue(id, out var item) ? item.Description : "";
}
