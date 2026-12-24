using System;
using System.Linq;

/// <summary>Everything the player can do with a button.</summary>
public enum Deed { Act, Sword, Special, Heal, Guard, QuickUp, QuickRight, QuickDown, QuickLeft, LastWeapon, NextWeapon, Map, Pack, WalkUp, WalkLeft, WalkDown, WalkRight }

/// <summary>One button: b for a pad button, t for a pad trigger, k for a key, m for a mouse button. The code is Godot's own number.</summary>
public readonly record struct Bind(char Kind, int Code)
{
    public bool Empty => Kind == default;
    public bool OnPad => Kind is 'b' or 't';
}

/// <summary>
/// Which button does what. Each deed has two places for the pad and two for the keyboard and mouse.
/// A button has one deed at a time, and no deed loses its last button on a device.
/// </summary>
public sealed class Buttons
{
    public const int Places = 4, PadPlaces = 2;
    public static readonly Deed[] Deeds = Enum.GetValues<Deed>();
    readonly Bind[][] first;
    Bind[][] table;

    public Buttons(Func<Deed, Bind[]> defaults)
    {
        first = Array.ConvertAll(Deeds, deed => defaults(deed));
        Reset();
    }
    public void Reset() => table = Array.ConvertAll(first, row => (Bind[])row.Clone());
    public Bind this[Deed deed, int place] => table[(int)deed][place];
    public bool Has(Deed deed, Bind bind) => !bind.Empty && Array.IndexOf(table[(int)deed], bind) >= 0;
    public bool Used(Bind bind) => Array.Exists(Deeds, deed => Has(deed, bind));

    /// <summary>The first button of a deed on one device.</summary>
    public Bind First(Deed deed, bool pad) => table[(int)deed].FirstOrDefault(bind => !bind.Empty && bind.OnPad == pad);

    /// <summary>
    /// Give a deed a new button. The deed that had it takes the old button in exchange.
    /// Returns the deed that would be left with nothing, and then changes nothing.
    /// </summary>
    public Deed? Set(Deed deed, int place, Bind bind)
    {
        if (bind.Empty || bind.OnPad != place < PadPlaces) throw new ArgumentException("That button belongs to the other device");
        Bind old = table[(int)deed][place];
        foreach (Deed other in Deeds)
        {
            int at = Array.IndexOf(table[(int)other], bind);
            if (at < 0) continue;
            table[(int)other][at] = old;
            if (First(other, bind.OnPad).Empty && other != deed) { table[(int)other][at] = bind; return other; }
        }
        table[(int)deed][place] = bind;
        return null;
    }

    public string Write(Deed deed) => string.Join(' ', table[(int)deed].Select(bind => bind.Empty ? "-" : bind.Kind + bind.Code.ToString()));

    /// <summary>Read the rows of a settings file. A damaged file gives the usual buttons.</summary>
    public bool Read(Func<Deed, string> rows)
    {
        var fresh = new Bind[Deeds.Length][];
        foreach (Deed deed in Deeds)
        {
            var row = fresh[(int)deed] = (Bind[])first[(int)deed].Clone();
            // A deed that is newer than the file keeps its usual buttons.
            if (rows(deed) is not { Length: > 0 } text) continue;
            string[] parts = text.Split(' ');
            if (parts.Length != Places) return false;
            for (int i = 0; i < Places; i++)
            {
                row[i] = default;
                if (parts[i] == "-") continue;
                if (parts[i].Length < 2 || "btkm".IndexOf(parts[i][0]) < 0 || !int.TryParse(parts[i][1..], out int code) || code < 0) return false;
                row[i] = new(parts[i][0], code);
                if (row[i].OnPad != i < PadPlaces) return false;
            }
        }
        var all = fresh.SelectMany(row => row).Where(bind => !bind.Empty).ToArray();
        if (all.Distinct().Count() != all.Length) return false;
        foreach (Deed deed in Deeds) foreach (bool pad in new[] { true, false })
            if (first[(int)deed].Any(bind => !bind.Empty && bind.OnPad == pad) && !fresh[(int)deed].Any(bind => !bind.Empty && bind.OnPad == pad)) return false;
        table = fresh;
        return true;
    }
}
