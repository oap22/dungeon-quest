using System.Collections.Generic;

/// <summary>What the player owns. Cells 20 to 22 hold the worn weapon, shield and clothing. All other cells are the pack, which grows.</summary>
public sealed class Inventory
{
    // Old saves have 20 pack cells before the worn gear. More pack cells follow it.
    public const int BagSize = 20;
    public const int WeaponSlot = 20;
    public const int ShieldSlot = 21;
    public const int ClothingSlot = 22;
    public const int SlotCount = 23;
    /// <summary>Places on the quick cross: up, right, down, left.</summary>
    public const int QuickCount = 4;

    // Every item has one fixed place on the Gear page, in this order.
    public static readonly string[] Weapons = { "rusty-sword", "sword", "briar", "saber", "thornlash", "axe", "hammer", "maul",
        "trident", "fang", "crescent", "sting", "winter", "starfall", "dawnbringer", "rapier", "needle" };
    public static readonly string[] Shields = { "rusty-shield", "buckler", "shield", "sunmirror", "greatshield" };
    public static readonly string[] Clothes = { "cloak", "tunic", "adventurer", "armor" };
    public static readonly string[] Food = { "potion", "bread", "apple" };

    // Public, settable state keeps System.Text.Json round trips straightforward.
    [System.Text.Json.Serialization.JsonRequired]
    public string[] Slots { get; set; } = StarterSlots();

    /// <summary>The four quick weapons. Read them with QuickWeapons, which keeps them owned and filled.</summary>
    public string[] Quick { get; set; }
    /// <summary>The shield that a two-handed weapon pushed off the arm. It returns with the next one-handed weapon.</summary>
    public string Stowed { get; set; }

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

    public static bool Worn(int slot) => slot is WeaponSlot or ShieldSlot or ClothingSlot;
    bool InPack(int slot) => slot >= 0 && slot < Slots.Length && !Worn(slot);

    public bool Valid()
    {
        if (Slots == null || Slots.Length < SlotCount) return false;
        for (int i = 0; i < Slots.Length; i++)
            if (!Fits(i, Item(i))) return false;
        return !TwoHanded(Item(WeaponSlot)) || Item(ShieldSlot) == "";
    }

    public static bool TwoHanded(string weapon)=>weapon is "axe" or "hammer" or "trident"
        or "crescent" or "winter" or "maul" or "starfall";

    static bool Fits(int index, string id) =>
        id == "" || (Catalog.TryGetValue(id, out var item) && (!Worn(index) || item.Slot == index));

    /// <summary>The cell that holds an item, or -1. Worn gear counts.</summary>
    public int Find(string id) => string.IsNullOrEmpty(id) ? -1 : System.Array.IndexOf(Slots, id);
    public bool Has(string id) => Find(id) >= 0;

    /// <summary>Put an item in the first free pack cell. The pack never refuses.</summary>
    public void Add(string id)
    {
        int slot = 0;
        while (slot < Slots.Length && (Worn(slot) || Item(slot) != "")) slot++;
        if (slot == Slots.Length)
        {
            var more = Slots;
            System.Array.Resize(ref more, slot + 1);
            Slots = more;
        }
        Slots[slot] = id;
    }

    /// <summary>Take one item out of the pack. Worn gear stays.</summary>
    public bool Take(string id)
    {
        for (int slot = 0; slot < Slots.Length; slot++)
        {
            if (!InPack(slot) || Item(slot) != id) continue;
            Slots[slot] = null;
            return true;
        }
        return false;
    }

    /// <summary>One thing becomes another in the same place, such as the smith's trade.</summary>
    public bool Replace(string old, string fresh)
    {
        int slot = Find(old);
        if (slot < 0) return false;
        Slots[slot] = fresh;
        if (Stowed == old) Stowed = fresh;
        if (Quick != null) for (int i = 0; i < Quick.Length; i++) if (Quick[i] == old) Quick[i] = fresh;
        return true;
    }

    public bool Move(int from, int to)
    {
        if (!Valid() || from < 0 || from >= Slots.Length || to < 0 || to >= Slots.Length) return false;
        // Check both directions before swapping an occupied slot.
        if (!Fits(from, Item(to)) || !Fits(to, Item(from))) return false;
        (Slots[from], Slots[to]) = (Slots[to], Slots[from]);
        if (Valid()) return true;
        (Slots[from], Slots[to]) = (Slots[to], Slots[from]);
        return false;
    }

    /// <summary>
    /// Wear a thing from the pack, or put worn gear back in it. A two-handed weapon sends the shield to the pack,
    /// and the next one-handed weapon brings it back. A shield picked under a two-handed weapon waits for that moment.
    /// </summary>
    public bool Equip(int index)
    {
        if (!Valid() || !Catalog.TryGetValue(Item(index), out var item) || item.Slot < 0) return false;
        string id = Item(index);
        if (index == ShieldSlot) Stowed = null;
        if (item.Slot == ShieldSlot && TwoHanded(Item(WeaponSlot)))
        {
            Stowed = Stowed == id ? null : id;
            return true;
        }
        if (Worn(index))
        {
            Slots[index] = null;
            Add(id);
        }
        else
        {
            if (TwoHanded(id) && Item(ShieldSlot) is { Length: > 0 } shield)
            {
                Slots[ShieldSlot] = null;
                Add(shield);
                Stowed = shield;
            }
            (Slots[index], Slots[item.Slot]) = (Slots[item.Slot], Slots[index]);
        }
        if (item.Slot != WeaponSlot || TwoHanded(Item(WeaponSlot)) || string.IsNullOrEmpty(Stowed)) return true;
        int rest = Find(Stowed);
        Stowed = null;
        if (InPack(rest) && Item(ShieldSlot) == "") Move(rest, ShieldSlot);
        return true;
    }

    /// <summary>The quick cross. Lost weapons leave it, and free places take the weapons the player has.</summary>
    public string[] QuickWeapons()
    {
        if (Quick?.Length != QuickCount) Quick = new string[QuickCount];
        for (int i = 0; i < QuickCount; i++)
            if (System.Array.IndexOf(Weapons, Quick[i]) < 0 || !Has(Quick[i]) || System.Array.IndexOf(Quick, Quick[i]) < i) Quick[i] = null;
        Offer(Item(WeaponSlot));
        foreach (string id in Weapons) Offer(id);
        return Quick;

        void Offer(string id)
        {
            int free = System.Array.IndexOf(Quick, null);
            if (free >= 0 && Has(id) && System.Array.IndexOf(Quick, id) < 0) Quick[free] = id;
        }
    }

    /// <summary>Choose a quick weapon. If it already has a place, the two places swap.</summary>
    public bool SetQuick(int place, string weapon)
    {
        if (place is < 0 or >= QuickCount || System.Array.IndexOf(Weapons, weapon) < 0 || !Has(weapon)) return false;
        var quick = QuickWeapons();
        int old = System.Array.IndexOf(quick, weapon);
        if (old >= 0) quick[old] = quick[place];
        quick[place] = weapon;
        return true;
    }

    /// <summary>Draw the weapon at one place of the quick cross.</summary>
    public bool DrawQuick(int place)
    {
        string id = place is >= 0 and < QuickCount ? QuickWeapons()[place] : null;
        return id != null && id != Item(WeaponSlot) && Equip(Find(id));
    }

    /// <summary>Step through the four quick weapons.</summary>
    public bool CycleWeapon(int direction)
    {
        if (direction is not (-1 or 1)) return false;
        int current = System.Array.IndexOf(QuickWeapons(), Item(WeaponSlot));
        if (current < 0 && direction < 0) current = 0;
        for (int step = 1; step <= QuickCount; step++)
            if (DrawQuick((current + direction * step + 2 * QuickCount) % QuickCount)) return true;
        return false;
    }

    public bool ConsumePotion() => Take("potion");

    public int Count(string id)
    {
        int n = 0;
        foreach (string held in Slots) if (held == id) n++;
        return n;
    }

    /// <summary>Shown numbers are twice the engine's, so the rusty sword reads as 1.</summary>
    const float Scale = 2;
    static string Number(float value) => (value * Scale).ToString("0.#", System.Globalization.CultureInfo.InvariantCulture);
    /// <param name="move">The Gear page prints this beside the special button.</param>
    static Definition Blade(string id, string name, string text, string move = "")
    {
        var profile = WeaponCombat.For(id);
        return new(name, $"Damage {Number(profile.Damage)}. {(profile.Hands == 2 ? "Two hands" : "One hand")}. {text}", WeaponSlot, move != "" ? move : text);
    }
    static Definition Guard(string name, string stops, float returned, string text = "") =>
        new(name, $"Stops {stops} of a blow. Sends shots back for {Number(returned)}.{text}", ShieldSlot);

    sealed record Definition(string Name, string Description, int Slot = -1, string Text = "");
    static readonly Dictionary<string, Definition> Catalog = new()
    {
        ["hammer"] = Blade("hammer", "Stonebreaker Hammer", "Breaks stone. Strike on the beat."),
        ["trident"] = Blade("trident", "Abyssal Trident", "Glow: sends a wave. Special: charge.", "A glowing thrust sends a wave. Hold to charge."),
        ["crescent"] = Blade("crescent", "Executioner's Crescent", "Cuts twice. Step away. Special: spin.", "Hold to charge. A plain cut comes back."),
        ["winter"] = Blade("winter", "Winter's Edge", "Cold. Special: a wave that slows foes.", "Hold to charge. The wave slows foes."),
        ["saber"] = Blade("saber", "Lyra's Saber", "Fast. Special: lunge past shields.", "A fast thrust that goes past shields."),
        ["rapier"] = Blade("rapier", "Rat King's Rapier", "Special: answer a blow.", "Wait for a blow, then answer it. The answer is as big as the blow."),
        ["needle"] = Blade("needle", "King's Needle", "Strike before they start."),
        ["thornlash"] = Blade("thornlash", "Thornlash", "Strong at the tip. Special: grab.", "Grabs a foe. Its tip hits harder."),
        ["maul"] = Blade("maul", "Furnace Maul", "Hits store heat. Special: let it out.", "Hits store heat. This lets it out."),
        ["fang"] = Blade("fang", "Corsair's Fang", "Stand still, then strike. Special: dash.", "A dash. Stand still first to hit harder."),
        ["sting"] = Blade("sting", "Sting of Khepra", "It writes. Five letters make a word.", "It writes. Five letters make a word."),
        ["starfall"] = Blade("starfall", "Starfall", "Bow. Hold for a shot that stays.", "Hold for a shot that stays."),
        ["dawnbringer"] = Blade("dawnbringer", "Dawnbringer", "Hits store light. Special: let it out.", "Hits store light. This lets it out."),
        ["sunmirror"] = Guard("Sunmirror", "3/4", Bolt.BucklerDamage, " Turns light."),
        ["greatshield"] = Guard("Warden's Greatshield", "15/16", Bolt.BucklerDamage),
        ["armor"] = new("Caelan's armor", "Plate of the last sentinel. Changes your look only.", ClothingSlot),
        ["rusty-sword"] = Blade("rusty-sword", "Rusty sword", "It remembers what killed you."),
        ["rusty-shield"] = Guard("Rusty shield", "1/2", Bolt.RustyDamage),
        ["sword"] = Blade("sword", "Warrior sword", "Sharp and well balanced."),
        ["briar"] = Blade("briar", "Briar Blade", "Every second swing throws a thorn."),
        ["axe"] = Blade("axe", "Axe", "Slow and broad. Throws foes."),
        ["shield"] = Guard("Warrior shield", "7/8", Bolt.OakDamage),
        ["buckler"] = Guard("Buckler", "3/4", Bolt.BucklerDamage),
        ["adventurer"] = new("Adventurer’s Cloak", "Seven stitched stars. Changes your look only.", ClothingSlot),
        ["cloak"] = new("Cloak", "Wool, for cold nights. Changes your look only.", ClothingSlot),
        ["tunic"] = new("Tunic", "Simple linen. Changes your look only.", ClothingSlot),
        ["potion"] = new("Potion", "Restores two hearts."),
        ["bread"] = new("Bread", "A fresh loaf from Nella."),
        ["apple"] = new("Apple", "A crisp apple for the journey."),
        ["map"] = new("Map", "A hand-drawn map of the valley."),
        ["lantern"] = new("Lantern", "A brass lantern with a fresh wick.")
    };

    public static string Name(string id) => Catalog.TryGetValue(id, out var item) ? item.Name : "";
    public static string Description(string id) => Catalog.TryGetValue(id, out var item) ? item.Description : "";
    /// <summary>What a weapon does, without the numbers that the Gear page draws as bars.</summary>
    public static string Text(string id) => Catalog.TryGetValue(id, out var item) ? item.Text != "" ? item.Text : item.Description : "";
}
