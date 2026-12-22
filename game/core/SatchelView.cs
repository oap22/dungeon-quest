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
    /// <summary>Top of the item description. The tool row moves it down.</summary>
    protected int DescriptionTop=>Tooled?167:136;
    protected virtual void DescriptionAt(string text)=>TextAt(242,DescriptionTop+5,text,9);
    /// <summary>A raised timber button or tab with a lit top and a thick foot.</summary>
    void Block(Rect2I rect, bool active)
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
            int inset = Tabs.Length>3 ? (r.Size.X-TextWidth(tab.ToString()))/2 : tab switch { Page.Inventory => 16, Page.Saves => 27, _ => 31 };
            TextAt(r.Position.X + inset, 30, tab.ToString(), 11, selected ? "fff0b8" : "d8baa0");
        }
        TextAt(40, 30, "LB/RB", 10, "efc081");
        ActionBox(CloseButton, "B");
        if (page is Page.Journal or Page.Settings or Page.Chest) DrawExtra();
        else if (page == Page.Map) DrawMap();
        else if (onSaves)
        {
            for (int i = 0; i < 4; i++)
            {
                var rect = Entry(i);
                Rim(rect, slot == i ? "ffd07a" : "95633f", slot == i ? "694032" : "2d2024");
                TextAt(51, rect.Position.Y + 7, Slots[i]);
                TextAt(120, rect.Position.Y + 7, dates[i], 9, "bfc8d2");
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
            ActionBox(SaveButton, confirm == Operation.Save ? "Confirm" : "Save   A", confirm == Operation.Save);
            ActionBox(LoadButton, confirm == Operation.Load ? "Confirm" : "Load   X", confirm == Operation.Load);
            TextAt(53,225, "D-pad   Select      A   Save      X   Load      Y   Quicksave", 10);
        }
        else DrawBag();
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
    void DrawBag()
    {
        int filled = 0;
        for (int i = 0; i < Inventory.BagSize; i++) if (Items.Item(i) != "") filled++;
        var tools = Keepsakes;
        cursor = Math.Min(cursor, FirstTool + tools.Length - 1);
        TextAt(40, 53, $"BAG   {filled}/{Inventory.BagSize}", 10, "ffdb99");
        TextAt(245, 53, "EQUIPPED", 10, "ffdb99");
        void Frame(Rect2I rect, bool chosen, bool held)
        {
            Rim(rect, chosen ? "ffda79" : held ? "77dbcc" : "a36d46", chosen ? "644435" : "241b21");
            if (!chosen) return;
            Ink(rect.Grow(-1), "bf8844");
            Rim(rect.Grow(-2), "2a1a1f", "5b3d31");
        }
        for (int i = 0; i < 23; i++)
        {
            var rect = Cell(i);
            string shown = Shown(i);
            Frame(rect, i == cursor, heldSlot == i);
            if (shown != "") ItemIcons.Draw(board, shown, rect.Position.X + 16, rect.Position.Y + 16);
            else if (i >= 20) ItemIcons.Ghost(board, new[] { "sword", "shield", "cloak" }[i - 20], rect.Position.X + 16, rect.Position.Y + 16);
            if (i < 20 && Inventory.Stacks(shown) && Items.Count(shown) is > 1 and int many)
            {
                // Always a dark tag, so the number reads over any icon.
                string tag = "x" + many;
                int wide = TextWidth(tag);
                Ink(new(rect.End.X - wide - 4, rect.End.Y - 12, wide + 3, 11), "1c1118");
                TextAt(rect.End.X - wide - 2, rect.End.Y - 13, tag, 9, "ffe7be");
            }
            if (i >= 20) TextAt(rect.Position.X - 2, Tooled ? 99 : 103, GearTypes[i - 20], 9, "ffe7be");
        }
        DrawCurrency();
        if (Tooled)
        {
            TextAt(245, 113, "TOOLS", 10, "ffdb99");
            TextAt(245, 154, "RELICS   one at a time", 10, "ffdb99");
            for (int i = 0; i < 14; i++) Rim(new(238 + i % 7 * 28, i < 7 ? 124 : 165, 26, 26), "4a3330", "1e161c");
            for (int i = 0; i < tools.Length; i++)
            {
                var rect = ToolCell(i);
                Frame(rect, cursor == FirstTool + i, tools[i].Active);
                ItemIcons.Draw(board, tools[i].Icon, rect.Position.X + 13, rect.Position.Y + 13);
                // A lit corner marks the relic in use.
                if (tools[i].Active) for (int k = 0; k < 6; k++) Ink(new(rect.End.X - 7 + k, rect.Position.Y + 1, 1, k + 1), "77dbcc");
            }
            InfoBox(tools);
            return;
        }
        bool onTool = cursor >= FirstTool;
        int top = Tooled ? 152 : 120;
        Rim(new(237, top, 200, Tooled ? 46 : 57), "915c38", "2b1c20");
        string item = onTool ? "" : Shown(cursor);
        string title = onTool ? tools[cursor - FirstTool].Name : item == "" ? "Empty slot" : Inventory.Name(item);
        if (item != "" && cursor < 20 && Inventory.Stacks(item) && Items.Count(item) > 1) title += "   x" + Items.Count(item);
        TextAt(242, top + 3, title, 13, "ffdb8e");
        string note = notice != "" ? notice : heldSlot < 0 ? "" : "Moving " + Inventory.Name(Items.Item(heldSlot));
        // The short panel has no spare line, so a notice takes the place of the text.
        if (note != "" && Tooled) TextAt(242, DescriptionTop, note, 10, "7cdbcc");
        else if (onTool) DescriptionAt(tools[cursor - FirstTool].Text);
        else if (item != "") DescriptionAt(Description(item));
        if (!Tooled) TextAt(242, 162, note, 10, "7cdbcc");
        ActionBox(EquipButton, onTool ? "In use" : cursor >= 20 ? "Unequip   X" : "Equip   X");
        ActionBox(MoveButton, onTool ? "Kept" : heldSlot < 0 ? "Move   A" : "Place   A", heldSlot >= 0);
        TextAt(53,225, "A   Move      X   Equip      LB / RB   Tabs      B   Back", 10);
    }
    /// <summary>The name and effect of the chosen thing, in a box right below it.</summary>
    void InfoBox(Keepsake[] tools)
    {
        bool onTool = cursor >= FirstTool;
        var kept = onTool ? tools[cursor - FirstTool] : default;
        string item = onTool ? "" : Shown(cursor);
        ActionBox(EquipButton, onTool ? kept.Boon ? kept.Active ? "In use" : "Use   A" : "Kept" : cursor >= 20 ? "Unequip   X" : "Equip   X");
        ActionBox(MoveButton, onTool ? "" : heldSlot < 0 ? "Move   A" : "Place   A", heldSlot >= 0);
        TextAt(53, 225, onTool && kept.Boon ? "A   Use this relic      LB / RB   Tabs      B   Back" : "A   Move      X   Equip      LB / RB   Tabs      B   Back", 10);
        string note = notice != "" ? notice : heldSlot < 0 ? "" : "Moving " + Inventory.Name(Items.Item(heldSlot));
        if (!onTool && item == "" && note == "") return;
        string title = onTool ? kept.Name : item == "" ? "Empty slot" : Inventory.Name(item);
        if (kept.Active) title += "   in use";
        if (item != "" && cursor < 20 && Inventory.Stacks(item) && Items.Count(item) > 1) title += "   x" + Items.Count(item);
        var lines = Lines(onTool ? kept.Text : item == "" ? "" : Description(item));
        var cell = onTool ? ToolCell(cursor - FirstTool) : Cell(cursor);
        int h = 21 + lines.Length * 12 + (note != "" ? 12 : 0), w = 204;
        int x = Math.Clamp(cell.GetCenter().X - w / 2, 40, 436 - w), y = cell.End.Y + 3;
        if (y + h > 215) y = cell.Position.Y - h - 3;
        for (int i = 0; i < w; i++) for (int j = 0; j < 3; j++) board.Tint(x + i + 2, y + h + j, Canvas.Ink("0b0914"), .5f - j * .14f);
        Ink(new(x - 1, y - 1, w + 2, h + 2), "140c12");
        Rim(new(x, y, w, h), "d9a25c", "2b1c20");
        TextAt(x + 7, y + 4, title, 13, "ffdb8e");
        for (int i = 0; i < lines.Length; i++) TextAt(x + 7, y + 18 + i * 12, lines[i], 9);
        if (note != "") TextAt(x + 7, y + 18 + lines.Length * 12, note, 10, "7cdbcc");
    }
    protected virtual string[] Lines(string text) => text == "" ? Array.Empty<string>() : new[] { text };
}
