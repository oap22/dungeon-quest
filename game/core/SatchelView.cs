using Godot;
using System;

public abstract partial class SatchelScreen
{
    readonly Image timber = BoardArt.Paint();
    protected readonly Canvas board = new(480, 270);
    const float OpenSeconds = .32f;
    const float CloseSeconds = .24f;
    protected float openness;
    protected bool closing;
    protected int boardY;

    protected void AnimateMenu(float dt)
    {
        openness = Mathf.MoveToward(openness, closing ? 0 : 1, dt / (closing ? CloseSeconds : OpenSeconds));
        // Smooth acceleration, then snap the whole board to the same pixel grid.
        float ease = openness * openness * (3 - 2 * openness);
        boardY = Mathf.RoundToInt((View.Bottom - 8) * (1 - ease));
        if (closing && openness == 0)
        {
            closing = paused = false;
            MenuVisibility(false);
            foreach (var label in captions) label.Hide();
        }
    }

    // A page writes down what it wants on the board. The board is painted again only when that list changes.
    enum Thing : byte { Fill, Rim, Text, Icon, Large, Face, Paper, Chart }
    readonly record struct Mark(Thing What, int X, int Y, int W, int H, string A, string B);
    System.Collections.Generic.List<Mark> marks = new(), shown = new();
    (short From, short To)[] solid;
    // The chart paints the board itself while it is made.
    bool direct;
    void Note(Mark mark) { if (direct) Lay(mark); else marks.Add(mark); }
    void Lay(Mark m)
    {
        Rect2I rect = new(m.X, m.Y, m.W, m.H);
        switch (m.What)
        {
            case Thing.Fill: board.FillRect(m.X, m.Y, m.W, m.H, Canvas.Bits(m.A)); break;
            case Thing.Rim: Carve(rect, Canvas.Bits(m.A), Canvas.Bits(m.B)); break;
            case Thing.Text: LayText(m.X, m.Y, m.A, m.B); break;
            case Thing.Icon: ItemIcons.Draw(board, m.A, m.X, m.Y); break;
            case Thing.Large: LayLarge(m.A, m.X, m.Y); break;
            case Thing.Face: LayFace(m.A, m.X, m.Y); break;
            case Thing.Paper: Parchment(board, rect, m.A != ""); break;
            case Thing.Chart: direct = true; try { LayChart(m.A, m.B != ""); } finally { direct = false; } break;
        }
    }
    void PaintBoard()
    {
        if (solid != null && System.Runtime.InteropServices.CollectionsMarshal.AsSpan(marks).SequenceEqual(System.Runtime.InteropServices.CollectionsMarshal.AsSpan(shown))) return;
        solid = null;
        board.BlitRect(timber, new Rect2I(0, 0, 480, 270), Vector2I.Zero);
        foreach (var mark in marks) Lay(mark);
        solid = board.Solid();
        (marks, shown) = (shown, marks);
    }
    protected virtual void LayText(int x, int y, string text, string tone) { }
    protected virtual void LayFace(string name, int x, int y) { }
    protected virtual void LayChart(string key, bool fresh) { }

    protected void Ink(Rect2I rect, string color) => Note(new(Thing.Fill, rect.Position.X, rect.Position.Y, rect.Size.X, rect.Size.Y, color, null));
    protected void Rim(Rect2I rect, string color, string fill) => Note(new(Thing.Rim, rect.Position.X, rect.Position.Y, rect.Size.X, rect.Size.Y, color, fill));
    protected void Print(int x, int y, string text, string tone) => Note(new(Thing.Text, x, y, 0, 0, text, tone));
    protected void Icon(string id, int x, int y) => Note(new(Thing.Icon, x, y, 0, 0, id, null));
    protected void Face(string name, int x, int y) => Note(new(Thing.Face, x, y, 0, 0, name, null));
    /// <summary>The land chart. A fresh one is painted, and an old one is the picture kept from last time.</summary>
    protected void Chart(string key, bool fresh) => Note(new(Thing.Chart, 0, 0, 0, 0, key, fresh ? "fresh" : ""));
    /// <summary>A worn sheet with darker, uneven borders.</summary>
    protected void Parchment(Rect2I area, bool blank = false) => Note(new(Thing.Paper, area.Position.X, area.Position.Y, area.Size.X, area.Size.Y, blank ? "blank" : "", null));

    void Carve(Rect2I rect, uint color, uint fill)
    {
        void Ink(Rect2I r, uint ink) => board.FillRect(r.Position.X, r.Position.Y, r.Size.X, r.Size.Y, ink);
        Ink(rect, color); Ink(rect.Grow(-1), fill);
        if (rect.Size.X < 28 || rect.Size.Y < 20) return;
        // Larger frames are carved into the board: shaded above, lit below.
        var (at, size) = (rect.Position, rect.Size);
        uint night = Canvas.Bits("0b0914"), lit = Canvas.Bits("ffcf8a");
        for (int j = 1; j < 4; j++) board.Shade(at.X + 1, at.Y + j, size.X - 2, 1, night, Canvas.Weight(.62f - j * .15f));
        for (int j = 1; j < 3; j++) board.Shade(at.X + j, at.Y + 4, 1, size.Y - 5, night, Canvas.Weight(.5f - j * .16f));
        board.Shade(at.X, rect.End.Y - 1, size.X, 1, lit, Canvas.Weight(.28f));
        board.Shade(at.X - 1, at.Y - 1, size.X + 2, 1, night, Canvas.Weight(.4f));
    }
    protected virtual void TextAt(int x, int y, string text, int size = 11, string color = "f5e4bf")
    {
        if (used == captions.Count) captions.Add(Caption(y));
        var label = captions[used++];
        label.Position = new Vector2(x, y + boardY);
        label.Text = text;
        label.AddThemeFontSizeOverride("font_size", size);
        label.AddThemeConstantOverride("outline_size", 0);
        label.AddThemeColorOverride("font_color", Color.FromHtml(color));
        label.Show();
    }
    protected virtual int TextWidth(string text)=>text.Length*6;
    /// <summary>Split a text into lines that fit a width.</summary>
    protected virtual string[] Lines(string text, int width)
    {
        var lines = new System.Collections.Generic.List<string>();
        string row = "";
        foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (row != "" && TextWidth(row + " " + word) > width) { lines.Add(row); row = ""; }
            row += (row == "" ? "" : " ") + word;
        }
        if (row != "") lines.Add(row);
        return lines.ToArray();
    }
    /// <summary>A button drawn as a small brass cap. Returns its width.</summary>
    protected int Cap(string name, int x, int y)
    {
        int w = CapWidth(name);
        Ink(new(x + 1, y - 1, w - 2, 14), "0e0b18"); Ink(new(x, y, w, 12), "0e0b18");
        Ink(new(x + 1, y, w - 2, 12), "a96a34"); Ink(new(x + 1, y, w - 2, 10), "f0bd6c"); Ink(new(x + 2, y, w - 4, 1), "ffe2a4");
        TextAt(x + (w - TextWidth(name) + 1) / 2, y - 1, name, 10, DarkInk);
        return w;
    }
    protected int CapWidth(string name) => Math.Max(13, TextWidth(name) + 7);
    protected const string DarkInk = "2a1a14", FaintInk = "8a7f86";
    readonly System.Collections.Generic.List<(Rect2I Rect, string Pad)> hints = new();
    /// <summary>The row under the page: each button beside what it does. A click on one works too.</summary>
    protected void Hint(params (string Pad, string Key, string Words)[] parts)
    {
        int x = 54;
        foreach (var (pad, key, words) in parts)
        {
            int from = x;
            x += Cap(keys ? key : pad, x, 225) + 4;
            TextAt(x, 225, words, 10);
            x += TextWidth(words);
            hints.Add((new(from, 222, x - from, 17), pad));
            x += 14;
        }
    }
    /// <summary>A raised timber button or tab with a lit top and a thick foot.</summary>
    protected void Block(Rect2I rect, bool active)
    {
        var (x, y) = (rect.Position.X, rect.Position.Y);
        int w = rect.Size.X, h = rect.Size.Y;
        Ink(new(x + 1, y + h, w, 1), "1c1118");
        Ink(rect, active ? "ffd883" : "9a6440");
        Ink(new(x + 1, y + 1, w - 2, h - 2), active ? "80492e" : "4a2c2c");
        Ink(new(x + 1, y + 1, w - 2, 1), active ? "d38f51" : "7d4d37");
        Ink(new(x + 1, y + 2, 1, h - 5), active ? "ad6a3d" : "633b30");
        Ink(new(x + 1, y + h - 4, w - 2, 3), active ? "59301f" : "2c1a20");
    }
    protected void ActionBox(Rect2I rect, string name, bool active = false)
    {
        Block(rect, active);
        TextAt(rect.Position.X + (rect.Size.X-TextWidth(name))/2, rect.Position.Y + (rect.Size.Y < 20 ? 1 : 4), name, 10);
    }
    protected void DrawMenu()
    {
        used = 0;
        hints.Clear();
        marks.Clear();
        Ink(new(37, 51, 403, 1), "8f6240");
        Ink(new(37, 216, 403, 1), "8f6240");
        Ink(new(37, 23, 403, 28), "1e151e");
        Ink(new(37, 23, 403, 3), "120c14");
        foreach (var tab in Tabs)
        {
            var r = TabRect(tab);
            bool selected = page == tab;
            Block(r, selected);
            if (selected) Ink(new(r.Position.X + 3, 45, r.Size.X-6, 2), "eeae56");
            string name = tab.ToString();
            TextAt(r.Position.X + (r.Size.X - TextWidth(name)) / 2, 30, name, 11, selected ? "f5e4bf" : "d8baa0");
        }
        string back = keys ? "Q" : "LB", next = keys ? "F" : "RB";
        Cap(back, 51 - CapWidth(back) / 2, 30);
        Cap(next, 425 - CapWidth(next) / 2, 30);
        if (page is Page.Journal or Page.System or Page.Relics) DrawExtra();
        else if (page == Page.Map) DrawMap();
        else if (page == Page.Saves)
        {
            for (int i = 0; i < 4; i++)
            {
                var rect = Entry(i);
                Rim(rect, slot == i ? "ffd07a" : "95633f", slot == i ? "694032" : "2d2024");
                TextAt(51, rect.Position.Y + 7, Slots[i]);
                TextAt(120, rect.Position.Y + 7, slotDates[i], 9, "bfc8d2");
                if (savedGear[i] != null) for (int item = 0; item < 3; item++)
                    {
                        var id = savedGear[i].Item(Inventory.WeaponSlot + item);
                        if (id != "") Icon(id, 202 + item * 28, rect.Position.Y + 15);
                    }
            }
            Rim(new(286, 65, 151, 106), "865134", "321f23");
            TextAt(294, 71, "Current journey", 12, "f6ca79");
            TextAt(294, 95, Location, 10);
            TextAt(294, 113, Detail);
            TextAt(294, 145, notice, 11, "ffcb74");
            ActionBox(SaveButton, confirm == Operation.Save ? "Confirm" : "Save", confirm == Operation.Save);
            ActionBox(LoadButton, confirm == Operation.Load ? "Confirm" : "Load", confirm == Operation.Load);
            Hint(("A", "Enter", "Save"), ("X", "X", "Load"), ("Y", "F5", "Quicksave"), ("B", "Backspace", "Close"));
        }
        else DrawGear();
        // The game stays visible but falls back behind the board.
        PaintBoard();
        frame.Hang(board, solid, boardY, Canvas.Bits("0d1024"), Canvas.Weight(.52f * openness));
        for (int i = used; i < captions.Count; i++) captions[i].Hide();
    }
    /// <summary>One place for one thing. A dark place says that something is still out there.</summary>
    protected void Cubby(Rect2I rect, string id, bool chosen, bool worn = false, bool waits = false, int quick = -1, int count = 0)
    {
        var (x, y) = (rect.Position.X, rect.Position.Y);
        Rim(rect, chosen ? "ffda79" : id == "" ? "4a3330" : "a36d46", chosen ? "5b3d31" : id == "" ? "1e161c" : "241b21");
        if (chosen) Rim(rect.Grow(-1), "bf8844", "5b3d31");
        if (id == "") return;
        Icon(id, x + 13, y + 13);
        // A lit corner marks what is worn. A grey one marks the shield that comes back with a one-handed weapon.
        if (worn || waits) for (int k = 0; k < 6; k++) Ink(new(x + 19 + k, y + 1, 1, k + 1), worn ? "77dbcc" : "9a8f96");
        if (quick >= 0)
        {
            Ink(new(x + 1, y + 16, 9, 9), "0e0b18");
            Ink(new(x + 4, y + 17, 3, 7), "6d4a38"); Ink(new(x + 2, y + 19, 7, 3), "6d4a38");
            var way = Ways[quick] * 2;
            Ink(new(x + 4 + way.X, y + 19 + way.Y, 3, 3), "ffda79");
        }
        if (count < 2) return;
        string tag = "x" + count;
        int wide = TextWidth(tag);
        Ink(new(x + 23 - wide, y + 14, wide + 2, 11), "0e0b18");
        TextAt(x + 24 - wide, y + 13, tag, 9);
    }
    // Up, right, down and left, like the quick weapons.
    protected static readonly Vector2I[] Ways = { new(0, -1), new(1, 0), new(0, 1), new(-1, 0) };
    static Rect2I CrossCell(int i) => new(342 + Ways[i].X * 34, 124 + Ways[i].Y * 34, 26, 26);
    void DrawGear()
    {
        cursor = Math.Clamp(cursor, 0, GearPlaces.Length - 1);
        TextAt(40, 54, "WEAPONS", 10, "ffdb99");
        TextAt(40, 125, "SHIELDS", 10, "ffdb99");
        TextAt(40, 168, "CLOTHES", 10, "ffdb99");
        TextAt(180, 168, "FOOD", 10, "ffdb99");
        var quick = Items.QuickWeapons();
        for (int i = 0; i < GearPlaces.Length; i++)
        {
            string id = Items.Has(GearPlaces[i]) ? GearPlaces[i] : "";
            int slot = Items.Find(id);
            Cubby(Cell(i), id, i == cursor, Inventory.Worn(slot), id != "" && id == Items.Stowed, id == "" ? -1 : Array.IndexOf(quick, id), i >= FirstFood && id != "" ? Items.Count(id) : 0);
        }
        DrawCurrency();
        Rim(new(272, 56, 166, 155), "805036", "241b21");
        string chosen = Items.Has(Chosen) ? Chosen : "";
        if (placing) DrawCross(quick);
        else if (chosen == "") TextAt(280, 64, "Not found yet", 11, FaintInk);
        else DrawDetail(chosen);
        if (notice != "") { TextAt(54, 225, notice); return; }
        string one = keys ? "Arrow" : "D-pad";
        if (placing) Hint((one, one, "Pick a side"), ("B", "Backspace", "Cancel"));
        else if (chosen == "") Hint(("B", "Backspace", "Close"));
        else if (cursor >= FirstFood) Hint(("A", "Enter", chosen == "potion" ? "Drink" : "Eat"), ("B", "Backspace", "Close"));
        else if (OnWeapon) Hint(("A", "Enter", Wearing(chosen) ? "Put away" : "Equip"), ("X", "X", "Set quick weapon"), ("B", "Backspace", "Close"));
        else Hint(("A", "Enter", Wearing(chosen) ? "Take off" : "Equip"), ("B", "Backspace", "Close"));
    }
    bool Wearing(string id) => Inventory.Worn(Items.Find(id)) || id == Items.Stowed;
    void DrawCross(string[] quick)
    {
        TextAt(280, 62, "Quick place for", 11);
        TextAt(280, 74, Inventory.Name(Chosen), 11, "ffdb99");
        for (int i = 0; i < Inventory.QuickCount; i++) Cubby(CrossCell(i), quick[i] ?? "", quick[i] == Chosen);
        Ink(new(352, 131, 6, 12), "a08a78"); Ink(new(349, 134, 12, 6), "a08a78");
    }
    void Bars(int y, string name, int full)
    {
        TextAt(280, y - 2, name, 10);
        for (int i = 0; i < 5; i++) { Ink(new(328 + i * 13, y + 1, 11, 7), "120c14"); Ink(new(329 + i * 13, y + 2, 9, 5), i < full ? "f0bd6c" : "3a2a2c"); }
    }
    void DrawDetail(string id)
    {
        Rim(new(280, 64, 58, 58), "a36d46", "17101a");
        Note(new(Thing.Large, 285, 69, 0, 0, id, null));
        int y = 64;
        foreach (string line in Lines(Inventory.Name(id), 90)) { TextAt(345, y, line, 11, "ffdb99"); y += 12; }
        bool two = OnWeapon && Inventory.TwoHanded(id);
        if (OnWeapon) { TextAt(345, y + 2, two ? "Two hands" : "One hand", 10); y += 12; }
        if (Inventory.Worn(Items.Find(id))) TextAt(345, y + 4, OnWeapon ? "In hand" : "Worn", 10, "77dbcc");
        int text = 128;
        if (OnWeapon)
        {
            var (damage, speed, reach) = WeaponCombat.Rating(id);
            Bars(128, "Damage", damage); Bars(139, "Speed", speed); Bars(150, "Reach", reach);
            Ink(new(280, 163, 150, 1), "71513f");
            var profile = WeaponCombat.For(id);
            text = 166;
            if (profile.SpecialSeconds > 0 && SpecialName != "")
            {
                TextAt(280 + Cap(SpecialName, 280, 169) + 4, 168, profile.Signature, 10, "ffdb99");
                text = 183;
            }
        }
        else if (id == Items.Stowed) text = DrawLines("It comes back with a one-handed weapon.", text) + 4;
        DrawLines(Description(id), text);
    }
    /// <summary>The icon at twice its size.</summary>
    void LayLarge(string id, int x, int y)
    {
        var icon = new Canvas(24, 24);
        ItemIcons.Draw(icon, id, 12, 12);
        for (int j = 0; j < 24; j++) for (int i = 0; i < 24; i++)
            {
                uint c = icon.Pixels[j * 24 + i];
                if (c >> 24 == 255) board.FillRect(x + i * 2, y + j * 2, 2, 2, c);
                else if (c >> 24 > 0) board.Shade(x + i * 2, y + j * 2, 2, 2, c, (int)((c >> 24) + (c >> 31)));
            }
    }
    int DrawLines(string text, int y)
    {
        foreach (string line in Lines(text, 150)) { TextAt(280, y, line, 9); y += 12; }
        return y;
    }
}
