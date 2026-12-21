using Godot;

public partial class Street
{
    readonly Image timber = BoardArt.Paint();
    readonly Image board = Image.CreateEmpty(480, 270, false, Image.Format.Rgba8);
    const float OpenSeconds = .32f;
    const float CloseSeconds = .24f;
    float openness;
    bool closing;
    int boardY;

    void AnimateMenu(float dt)
    {
        openness = Mathf.MoveToward(openness, closing ? 0 : 1, dt / (closing ? CloseSeconds : OpenSeconds));
        // Smooth acceleration, then snap the whole board to the same pixel grid.
        float ease = openness * openness * (3 - 2 * openness);
        boardY = Mathf.RoundToInt(262 * (1 - ease));
        if (closing && openness == 0)
        {
            closing = paused = false;
            status.Visible = help.Visible = true;
            foreach (var label in captions) label.Hide();
        }
    }

    void Ink(Rect2I rect, string color) => board.FillRect(rect, Color.FromHtml(color));
    void Rim(Rect2I rect, string color, string fill)
    {
        Ink(rect, color); Ink(rect.Grow(-1), fill);
    }
    void TextAt(int x, int y, string text, int size = 11, string color = "f5e4bf")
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
    void ActionBox(Rect2I rect, string name, bool active = false)
    {
        Rim(rect, active ? "ffda83" : "b57b47", active ? "73442e" : "40252a");
        Ink(new(rect.Position.X + 1, rect.Position.Y + 1, rect.Size.X - 2, 2), "845033");
        Ink(new(rect.Position.X + 1, rect.End.Y - 3, rect.Size.X - 2, 2), "271921");
        TextAt(rect.Position.X + 7, rect.Position.Y + 4, name, 10);
    }
    void DrawMenu()
    {
        used = 0;
        board.BlitRect(timber, new Rect2I(0, 0, 480, 270), Vector2I.Zero);
        Ink(new(37, 51, 405, 1), "73583c");
        Ink(new(37, 216, 405, 1), "73583c");
        Ink(new(104, 23, 272, 28), "1e151e");
        foreach (var tab in System.Enum.GetValues<Page>())
        {
            var r = TabRect(tab);
            bool selected = page == tab;
            Rim(r, selected ? "ffd47c" : "895234", selected ? "78442c" : "332028");
            if (selected) Ink(new(r.Position.X + 3, 45, 80, 2), "eeae56");
            int inset = tab switch { Page.Inventory => 16, Page.Saves => 27, _ => 31 };
            TextAt(r.Position.X + inset, 28, tab.ToString(), 11, selected ? "fff0b8" : "d8baa0");
        }
        TextAt(40, 30, Input.GetConnectedJoypads().Count > 0 ? "LB / RB" : "Tab  ›", 10, "efc081");
        ActionBox(CloseButton, "Esc");
        if (page == Page.Map) DrawMap();
        else if (journal)
        {
            for (int i = 0; i < 4; i++)
            {
                var rect = Entry(i);
                Rim(rect, slot == i ? "ffd07a" : "95633f", slot == i ? "694032" : "2d2024");
                TextAt(51, rect.Position.Y + 7, Slots[i]);
                TextAt(113, rect.Position.Y + 8, dates[i], 9, "bfc8d2");
                if (savedGear[i] != null) for (int item = 0; item < 3; item++)
                    {
                        var id = savedGear[i].Item(Inventory.WeaponSlot + item);
                        if (id != "") ItemIcons.Draw(board, id, 202 + item * 28, rect.Position.Y + 15);
                    }
            }
            Rim(new(286, 65, 151, 106), "865134", "321f23");
            TextAt(294, 71, "Current journey", 12, "f6ca79");
            TextAt(294, 95, run.Fight?.Gallery == true ? "Gloam Gallery" : run.Fight != null ? "Lantern Vault" : run.Village == null ? "V5 street" : "Lantern town", 10);
            TextAt(294, 113, run.Fight != null ? "Underground" : rain ? "Rain" : "Clear");
            TextAt(294, 145, notice, 11, "ffcb74");
            ActionBox(SaveButton, confirm == Operation.Save ? "Confirm" : "Save   A", confirm == Operation.Save);
            ActionBox(LoadButton, confirm == Operation.Load ? "Confirm" : "Load   X", confirm == Operation.Load);
            TextAt(40, 225, "↑ ↓  Select      A / Enter  Save      X / E  Load      Y / F5  Quicksave", 10);
        }
        else
        {
            TextAt(40, 53, "BAG", 10, "ffdb99");
            TextAt(245, 53, "EQUIPPED", 10, "ffdb99");
            for (int i = 0; i < 23; i++)
            {
                var rect = Cell(i);
                Rim(rect, i == cursor ? "ffda79" : heldSlot == i ? "77dbcc" : "a36d46", i == cursor ? "644435" : "241b21");
                Ink(new(rect.Position.X + 1, rect.Position.Y + 1, 30, 3), "150f18");
                Ink(new(rect.Position.X + 1, rect.End.Y - 2, 30, 2), "7b4a33");
                if (i == cursor) Rim(rect.Grow(-2), "bf8844", "503931");
                if (gear.Item(i) != "") ItemIcons.Draw(board, gear.Item(i), rect.Position.X + 16, rect.Position.Y + 16);
                if (i >= 20) TextAt(rect.Position.X - 2, 103, GearTypes[i - 20], 9, "ffe7be");
            }
            if (run.HasKey) ItemIcons.Draw(board, "key", 423, 85);
            Rim(new(237, 120, 200, 57), "915c38", "2b1c20");
            string item = gear.Item(cursor);
            TextAt(242, 123, item == "" ? "Empty slot" : Inventory.Name(item), 13, "ffdb8e");
            if (item != "") TextAt(242, 141, Inventory.Description(item), 9);
            TextAt(242, 161, notice != "" ? notice : heldSlot < 0 ? "" : "Moving " + Inventory.Name(gear.Item(heldSlot)), 10, "7cdbcc");
            ActionBox(EquipButton, cursor >= 20 ? "Unequip   X" : "Equip   X");
            ActionBox(MoveButton, heldSlot < 0 ? "Move   A" : "Place   A", heldSlot >= 0);
            TextAt(40, 225, "A / Enter  Move     X / E  Equip     LB / RB  Tabs     B / Esc  Back", 10);
        }
        frame.BlendRect(board, new Rect2I(0, 0, 480, 270), new Vector2I(0, boardY));
        for (int i = used; i < captions.Count; i++) captions[i].Hide();
    }
}
