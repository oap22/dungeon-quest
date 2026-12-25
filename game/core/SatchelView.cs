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

    protected void Ink(Rect2I rect, string color) => board.FillRect(rect, Canvas.Ink(color));
    protected void Rim(Rect2I rect, string color, string fill)
    {
        Ink(rect, color); Ink(rect.Grow(-1), fill);
        if (rect.Size.X < 28 || rect.Size.Y < 20) return;
        // Larger frames are carved into the board: shaded above, lit below.
        var (at, size) = (rect.Position, rect.Size);
        Color night = Canvas.Ink("0b0914"), lit = Canvas.Ink("ffcf8a");
        for (int x = 1; x < size.X - 1; x++) for (int j = 1; j < 4; j++)
                board.Tint(at.X + x, at.Y + j, night, .62f - j * .15f);
        for (int y = 4; y < size.Y - 1; y++) for (int j = 1; j < 3; j++)
                board.Tint(at.X + j, at.Y + y, night, .5f - j * .16f);
        for (int x = 0; x < size.X; x++) board.Tint(at.X + x, rect.End.Y - 1, lit, .28f);
        for (int x = -1; x <= size.X; x++) board.Tint(at.X + x, at.Y - 1, night, .4f);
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
        board.BlitRect(timber, new Rect2I(0, 0, 480, 270), Vector2I.Zero);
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
                        if (id != "") ItemIcons.Draw(board, id, 202 + item * 28, rect.Position.Y + 15);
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
        frame.Wash(Canvas.Ink("0d1024"), .52f * openness);
        for (int i = 0; i < 9; i++)
        {
            float dim = i < 5 ? .5f : .26f;
            for (int y = 26 + i; y < 264 + i; y++) frame.Tint(470 + i, y + boardY, Colors.Black, dim);
            for (int x = 26 + i; x < 470 + i; x++) frame.Tint(x, 264 + i + boardY, Colors.Black, dim);
        }
        frame.BlendRect(board, new Rect2I(0, 0, 480, 270), new Vector2I(0, boardY));
        for (int i = used; i < captions.Count; i++) captions[i].Hide();
    }
    /// <summary>One place for one thing. A dark place says that something is still out there.</summary>
    protected void Cubby(Rect2I rect, string id, bool chosen, bool worn = false, bool waits = false, int quick = -1, int count = 0)
    {
        var (x, y) = (rect.Position.X, rect.Position.Y);
        if (id == "" && !chosen)
        {
            // An empty place is a hollow in the wood: shaded above and on the left, with light on its lower lip.
            Ink(rect, "120c12"); Ink(new(x + 1, y + 1, 25, 25), "7d5038");
            Ink(new(x + 1, y + 1, 24, 24), "261a1d");
            Ink(new(x + 1, y + 1, 24, 3), "150e14"); Ink(new(x + 1, y + 1, 2, 24), "150e14");
            Ink(new(x + 3, y + 4, 22, 2), "1d1419"); Ink(new(x + 3, y + 4, 1, 21), "1d1419");
            Ink(new(x + 5, y + 21, 18, 3), "2e2022"); Ink(new(x + 21, y + 8, 3, 14), "2e2022");
            return;
        }
        Rim(rect, chosen ? "ffda79" : "a36d46", chosen ? "5b3d31" : "241b21");
        if (chosen) Rim(rect.Grow(-1), "bf8844", "5b3d31");
        if (id == "") return;
        ItemIcons.Draw(board, id, x + 13, y + 13);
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
    /// <summary>The large picture of the chosen thing. Null leaves the frame empty.</summary>
    protected void DrawPicture(string id)
    {
        Rim(new(280, 64, 58, 58), id == null ? "5e4034" : "a36d46", "17101a");
        if (id == null) return;
        var icon = new Canvas(24, 24);
        ItemIcons.Draw(icon, id, 12, 12);
        var big = (Image)icon.Image.Duplicate();
        big.Resize(48, 48, Image.Interpolation.Nearest);
        board.BlendRect(big, new Rect2I(0, 0, 48, 48), new(285, 69));
    }
    void DrawDetail(string id)
    {
        DrawPicture(id);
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
    int DrawLines(string text, int y)
    {
        foreach (string line in Lines(text, 150)) { TextAt(280, y, line, 9); y += 12; }
        return y;
    }
}
