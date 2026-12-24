using Godot;
using System;
using System.IO;

using System.Collections.Generic;
using System.Linq;

public abstract partial class SatchelScreen
{
    protected int cursor, slot, stickX, stickY;
    /// <summary>The next direction gives the chosen weapon a place on the quick cross.</summary>
    protected bool placing;
    protected enum Operation { None, Save, Load }
    protected Operation confirm;
    protected enum Page { Gear, Relics, Map, Journal, System, Saves }
    protected Page page;
    bool onSaves => page == Page.Saves;
    protected Rect2I TabRect(Page tab) => new(66 + (5 - Tabs.Length) * 34 + Array.IndexOf(Tabs, tab) * 69, 25, 68, 24);
    static readonly Rect2I LeftCap = new(38, 25, 26, 24), RightCap = new(412, 25, 26, 24);
    protected string notice = "";
    readonly List<Label> captions = new();
    int used;
    protected string saveRoot;
    protected readonly Inventory[] savedGear = new Inventory[4];
    protected readonly string[] slotDates = new string[4];
    protected static readonly string[] Slots = { "Slot I", "Slot II", "Slot III", "Quicksave" };
    // The Gear page is a grid of eight columns, and nine narrower ones for the weapons. Each item keeps its place, found or not.
    protected static readonly string[] GearPlaces = Inventory.Weapons.Concat(Inventory.Shields).Concat(Inventory.Clothes).Concat(Inventory.Food).ToArray();
    static readonly int FirstShield = Inventory.Weapons.Length, FirstClothes = FirstShield + Inventory.Shields.Length,
        FirstFood = FirstClothes + Inventory.Clothes.Length;
    static (int Column, int Row) Spot(int i) => i < FirstShield ? (i % Broad, i / Broad) : i < FirstClothes ? (i - FirstShield, 2) :
        i < FirstFood ? (i - FirstClothes, 3) : (i - FirstFood + 5, 3);
    const int Broad = 9;
    static readonly int[] RowTops = { 67, 95, 138, 181 };
    protected static Rect2I Cell(int i) => new(40 + Spot(i).Column * (i < FirstShield ? 25 : 28), RowTops[Spot(i).Row], 26, 26);
    protected string Chosen => GearPlaces[Math.Clamp(cursor, 0, GearPlaces.Length - 1)];
    protected bool OnWeapon => cursor < FirstShield;
    /// <summary>Eat or drink from the pack.</summary>
    protected virtual void Consume(string id) { }
    static Rect2I Entry(int i) => new(40, 66 + i * 36, 237, 31);
    protected static readonly Rect2I SaveButton = new(290, 181, 71, 23), LoadButton = new(365, 181, 71, 23);
    protected void RefreshSaves()
    {
        for (int i = 0; i < 4; i++)
        {
            string path = SlotFile(i);
            slotDates[i] = "Empty";
            savedGear[i] = null;
            if (!File.Exists(path)) continue;
            try
            {
                savedGear[i] = Preview(path);
                slotDates[i] = File.GetLastWriteTime(path).ToString("MMM d  HH:mm", System.Globalization.CultureInfo.InvariantCulture);
            }
            catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException or System.Text.Json.JsonException)
            {
                slotDates[i] = "Unreadable";
            }
        }
    }
    protected void Pause(bool open)
    {
        if (!open) { closing = true; return; }
        if (closing) { closing = false; return; }
        paused = true;
        placing = false; confirm = Operation.None; stickX = stickY = 0;
        page = Page.Gear; notice = "";
        MenuVisibility(true);
        foreach (var label in captions) label.Hide();
    }
    protected void Flip(int step = 1) => SelectPage(Tabs[(Array.IndexOf(Tabs,page)+step+Tabs.Length)%Tabs.Length]);
    protected void SelectPage(Page target)
    {
        if (page == target) return;
        BackExtra();
        page = target;
        placing = false; confirm = Operation.None; notice = "";
        if (page is Page.Saves or Page.System) RefreshSaves();
    }
    protected void StateAction(Operation action)
    {
        string file = SlotFile(slot);
        if (action == Operation.Load && !File.Exists(file)) { notice = "Empty slot"; confirm = Operation.None; return; }
        if (confirm != action && (action == Operation.Load || File.Exists(file)))
        {
            confirm = action; notice = action == Operation.Save ? "Confirm overwrite" : "Confirm load"; return;
        }
        confirm = Operation.None;
        try
        {
            if (action == Operation.Save)
            {
                Directory.CreateDirectory(saveRoot);
                Store(file);
                RefreshSaves();
                notice = "Saved to " + Slots[slot];
            }
            else
            {
                Restore(file);
                notice = "Loaded " + Slots[slot];
            }
        }
        catch (InvalidOperationException) { notice="Finish the scene first"; }
        catch (Exception ex)
        {
            notice = action == Operation.Save ? "Save failed" : "Invalid save";
            GD.PushWarning(ex.Message);
        }
    }
    void UseGear()
    {
        notice = "";
        string id = Chosen;
        if (!Items.Has(id)) return;
        if (cursor >= FirstFood) { Consume(id); return; }
        string before = Items.Item(Inventory.WeaponSlot);
        Items.Equip(Items.Find(id));
        if (Items.Item(Inventory.WeaponSlot) != before) WeaponChanged();
    }
    protected void PlaceQuick(int place)
    {
        placing = false;
        if (OnWeapon) Items.SetQuick(place, Chosen);
    }
    void Navigate(int dx, int dy)
    {
        confirm = Operation.None; notice = "";
        if (placing) { PlaceQuick(dy < 0 ? 0 : dx > 0 ? 1 : dy > 0 ? 2 : 3); return; }
        if (page == Page.Map) return;
        if (page == Page.Saves) { slot = (slot + dy + 4) % 4; return; }
        if (page != Page.Gear) { BrowseExtra(dx, dy); return; }
        var (column, row) = Spot(cursor);
        if (dx != 0) do column = (column + dx + Broad) % Broad; while (At(column, row) < 0);
        if (dy != 0)
        {
            row = (row + dy + RowTops.Length) % RowTops.Length;
            // Step to the nearest place when this row is shorter.
            for (int far = 0; far < Broad; far++)
                if (At(column - far, row) >= 0) { column -= far; break; }
                else if (At(column + far, row) >= 0) { column += far; break; }
        }
        cursor = At(column, row);
        static int At(int column, int row)
        {
            for (int i = 0; i < GearPlaces.Length; i++) if (Spot(i) == (column, row)) return i;
            return -1;
        }
    }
    protected virtual bool BackExtra()=>false;
    protected virtual void ClickExtra(Vector2I p, bool click) {}
    /// <summary>The main button on a page of the scene.</summary>
    protected virtual void PressExtra() {}
    /// <summary>The second button on a page of the scene.</summary>
    protected virtual void SecondExtra() {}
    void MenuBack()
    {
        if (confirm != Operation.None || placing) { confirm = Operation.None; placing = false; notice = ""; }
        else if (!BackExtra()) Pause(false);
    }
    void Press()
    {
        if (page == Page.Gear) { if (placing) placing = false; else UseGear(); }
        else if (onSaves) StateAction(Operation.Save);
        else if (page != Page.Map) PressExtra();
    }
    void Second()
    {
        if (page == Page.Gear) { notice = ""; placing = !placing && OnWeapon && Items.Has(Chosen); }
        else if (onSaves) StateAction(Operation.Load);
        else SecondExtra();
    }
    protected virtual void QuickSave() { SelectPage(Page.Saves); if (slot != 3) confirm = Operation.None; slot = 3; RefreshSaves(); StateAction(Operation.Save); }
    protected void MenuInput(InputEvent e)
    {
        bool KeyDown(params Key[] all) => e is InputEventKey key && key.Pressed && !key.Echo && Array.IndexOf(all, key.Keycode) >= 0;
        if (Button(e, JoyButton.B, Key.Backspace)) MenuBack();
        else if (Button(e, JoyButton.LeftShoulder, Key.Q) || KeyDown(Key.Pageup)) Flip(-1);
        else if (Button(e, JoyButton.RightShoulder, Key.F) || KeyDown(Key.Pagedown)) Flip();
        else if (page == Page.Gear && OnWeapon && KeyDown(Key.Key1, Key.Key2, Key.Key3, Key.Key4)) PlaceQuick((int)((InputEventKey)e).Keycode - (int)Key.Key1);
        else if (Button(e, JoyButton.DpadRight, Key.Right) || KeyDown(Key.D)) Navigate(1, 0);
        else if (Button(e, JoyButton.DpadLeft, Key.Left) || KeyDown(Key.A)) Navigate(-1, 0);
        else if (Button(e, JoyButton.DpadDown, Key.Down) || KeyDown(Key.S)) Navigate(0, 1);
        else if (Button(e, JoyButton.DpadUp, Key.Up) || KeyDown(Key.W)) Navigate(0, -1);
        else if (Button(e, JoyButton.A, Key.Enter) || KeyDown(Key.Space, Key.E, Key.KpEnter)) Press();
        else if (Button(e, JoyButton.X, Key.X)) Second();
        else if (Button(e, JoyButton.Y, Key.F5)) QuickSave();
        else if (e is InputEventJoypadMotion axis)
        {
            int n = Math.Abs(axis.AxisValue) < .5 ? 0 : Math.Sign(axis.AxisValue);
            if (axis.Axis == JoyAxis.LeftX) { if (n != 0 && n != stickX) Navigate(n, 0); stickX = n; }
            if (axis.Axis == JoyAxis.LeftY) { if (n != 0 && n != stickY) Navigate(0, n); stickY = n; }
        }
        else if (e is InputEventMouse m) MenuMouse(m);
    }
    void MenuMouse(InputEventMouse m)
    {
        var p = Pointer(m) - new Vector2I(0, boardY);
        bool Down(MouseButton which) => m is InputEventMouseButton { Pressed: true } b && b.ButtonIndex == which;
        bool click = Down(MouseButton.Left), right = Down(MouseButton.Right);
        if (Down(MouseButton.WheelUp) || Down(MouseButton.WheelDown)) { if (!placing) Navigate(0, Down(MouseButton.WheelUp) ? -1 : 1); return; }
        if (click)
        {
            if (LeftCap.HasPoint(p)) { Flip(-1); return; }
            if (RightCap.HasPoint(p)) { Flip(); return; }
            foreach (var tab in Tabs) if (TabRect(tab).HasPoint(p)) { SelectPage(tab); return; }
            foreach (var (rect, pad) in hints)
                if (rect.HasPoint(p)) { if (pad == "A") Press(); else if (pad == "X") Second(); else if (pad == "B") MenuBack(); return; }
        }
        if (page == Page.Gear)
        {
            if (placing)
            {
                if (right) placing = false;
                else if (click) for (int i = 0; i < Inventory.QuickCount; i++) if (CrossCell(i).HasPoint(p)) { PlaceQuick(i); break; }
                return;
            }
            for (int i = 0; i < GearPlaces.Length; i++)
                if (Cell(i).HasPoint(p)) { if (cursor != i) notice = ""; cursor = i; if (click) Press(); else if (right) Second(); return; }
            if (right) MenuBack();
        }
        else if (right) MenuBack();
        else if (onSaves && click)
        {
            if (SaveButton.HasPoint(p)) StateAction(Operation.Save);
            else if (LoadButton.HasPoint(p)) StateAction(Operation.Load);
            else for (int i = 0; i < 4; i++) if (Entry(i).HasPoint(p)) { slot = i; confirm = Operation.None; notice = ""; }
        }
        else if (page is not (Page.Map or Page.Saves)) ClickExtra(p, click);
    }
}
