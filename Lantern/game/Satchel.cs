using Godot;
using System;
using System.IO;

using System.Collections.Generic;

public abstract partial class SatchelScreen
{
    protected int cursor, heldSlot = -1, slot, stickX, stickY;
    protected enum Operation { None, Save, Load }
    protected Operation confirm;
    protected enum Page { Inventory, Saves, Map, Journal, Settings, Chest }
    protected Page page;
    bool onSaves => page == Page.Saves;
    protected Rect2I TabRect(Page tab)
    {
        int i=Array.IndexOf(Tabs,tab);
        if(Tabs.Length==3)return new(108+i*89,25,86,24);
        if(Tabs.Length==5)return new(84+i*63,25,61,24);
        // Give Inventory and Settings the space saved by Map.
        int[] edges={76,136,190,232,282,342,400};
        return new(edges[i],25,edges[i+1]-edges[i]-2,24);
    }
    protected string notice = "";
    readonly List<Label> captions = new();
    int used;
    protected string saveRoot;
    readonly Inventory[] savedGear = new Inventory[4];
    readonly string[] dates = new string[4];
    static readonly string[] GearTypes = { "Weapon", "Shield", "Clothing" };
    protected static readonly string[] Slots = { "Slot I", "Slot II", "Slot III", "Quicksave" };
    protected static Rect2I Cell(int i) => i < 20 ? new(40 + i % 5 * 35, 70 + i / 5 * 35, 32, 32) : new(249 + (i - 20) * 58, 70, 32, 32);
    /// <summary>One tool or boon: icon, name and effect. These never take a bag slot.</summary>
    protected readonly record struct Keepsake(string Icon, string Name, string Text);
    protected virtual Keepsake[] Keepsakes => Array.Empty<Keepsake>();
    // The cursor runs past the 23 slots into the tools.
    protected const int FirstTool = Inventory.SlotCount, ToolsShown = 7;
    bool Tooled => Keepsakes.Length > 0;
    int ToolScroll => Math.Clamp(cursor - FirstTool - ToolsShown + 1, 0, Math.Max(0, Keepsakes.Length - ToolsShown));
    static Rect2I ToolCell(int shown) => new(238 + shown * 28, 124, 26, 26);

    // Where each stack is shown. A view choice only: saves keep one slot per item.
    readonly System.Collections.Generic.Dictionary<string, int> stacks = new();
    int Head(string id) => Items.StackHead(id, stacks.GetValueOrDefault(id, -1));
    /// <summary>What a cell shows. A second potion hides behind the first.</summary>
    protected string Shown(int slot)
    {
        string id = Items.Item(slot);
        return slot < Inventory.BagSize && Inventory.Stacks(id) && Head(id) != slot ? "" : id;
    }
    bool Shift(int from, int to)
    {
        string moved = Items.Item(from);
        // Pin every stack first, so a hidden loaf cannot jump out from under the hand.
        foreach (string id in new[] { "potion", "bread", "apple" }) stacks[id] = Head(id);
        if (!Items.Move(from, to)) return false;
        if (Inventory.Stacks(moved)) stacks[moved] = to;
        string swapped = Items.Item(from);
        if (Inventory.Stacks(swapped) && stacks[swapped] == to) stacks[swapped] = from;
        return true;
    }
    static Rect2I Entry(int i) => new(40, 66 + i * 36, 237, 31);
    static readonly Rect2I CloseButton = new(405, 27, 38, 22),
        OldEquip = new(242, 181, 94, 23), OldMove = new(342, 181, 94, 23);
    // The tool row pushes the buttons down.
    Rect2I EquipButton => Tooled ? new(242, 200, 94, 15) : OldEquip;
    Rect2I MoveButton => Tooled ? new(342, 200, 94, 15) : OldMove;
    protected static readonly Rect2I SaveButton = new(290, 181, 71, 23), LoadButton = new(365, 181, 71, 23);
    void RefreshSlots()
    {
        for (int i = 0; i < 4; i++)
        {
            string path = SlotFile(i);
            dates[i] = "Empty";
            savedGear[i] = null;
            if (!File.Exists(path)) continue;
            try
            {
                savedGear[i] = Preview(path);
                dates[i] = File.GetLastWriteTime(path).ToString("MMM d  HH:mm", System.Globalization.CultureInfo.InvariantCulture);
            }
            catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException or System.Text.Json.JsonException)
            {
                dates[i] = "Unreadable";
            }
        }
    }
    protected void Pause(bool open)
    {
        if (!open) { closing = true; return; }
        if (closing) { closing = false; return; }
        paused = true;
        heldSlot = -1; confirm = Operation.None; stickX = stickY = 0;
        page = Page.Inventory; notice = "";
        MenuVisibility(true);
        foreach (var label in captions) label.Hide();
    }
    protected void Flip(int step = 1) => SelectPage(Tabs[(Array.IndexOf(Tabs,page)+step+Tabs.Length)%Tabs.Length]);
    protected void SelectPage(Page target)
    {
        if (page == target) return;
        BackExtra();
        page = target;
        heldSlot = -1; confirm = Operation.None; notice = "";
        if (onSaves) RefreshSlots();
    }
    void StateAction(Operation action)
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
                RefreshSlots();
                notice = "Saved to " + Slots[slot];
            }
            else
            {
                Restore(file);
                heldSlot = -1;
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
    void SelectCell(bool equip)
    {
        string previousWeapon = Items.Item(Inventory.WeaponSlot);
        notice = "";
        if (cursor >= FirstTool) { notice = heldSlot < 0 ? "Always with you" : "Tools take no bag slot"; heldSlot = -1; return; }
        if (equip)
        {
            heldSlot = -1;
            if (!Items.Equip(cursor)) notice = Items.Conflicts(cursor) ? "Remove shield or 2H weapon first" : "Cannot equip here";
        }
        else if (heldSlot < 0)
        {
            if (Shown(cursor) != "") heldSlot = cursor;
        }
        else if (cursor == heldSlot || Shift(heldSlot, cursor)) heldSlot = -1;
        else notice = Items.Conflicts(heldSlot) || Items.Conflicts(cursor) ? "Remove shield or 2H weapon first" : "Incompatible slot";
        if (Items.Item(Inventory.WeaponSlot) != previousWeapon) WeaponChanged();
    }
    void Navigate(int dx, int dy)
    {
        confirm = Operation.None; notice = "";
        if (page is Page.Journal or Page.Settings or Page.Chest) { BrowseExtra(dx,dy); return; }
        if (page == Page.Map) return;
        if (onSaves) { slot = (slot + dy + 4) % 4; return; }
        int tools = Keepsakes.Length;
        if (cursor >= FirstTool)
        {
            if (dy < 0) cursor = Inventory.WeaponSlot;
            else if (dy > 0) cursor = 9;
            else if (dx < 0 && cursor == FirstTool) cursor = 14;
            else cursor = Math.Min(cursor + dx, FirstTool + tools - 1);
        }
        else if (cursor >= 20)
        {
            if (dx < 0 && cursor == 20) cursor = 4;
            else if (dy > 0 && tools > 0) cursor = FirstTool;
            else if (dy != 0) cursor = 4 + (dy > 0 ? 5 : 15);
            else cursor = Math.Clamp(cursor + dx, 20, 22);
        }
        else if (dx > 0 && cursor % 5 == 4) cursor = 20;
        else if (dx < 0 && cursor % 5 == 0) cursor = 22;
        else cursor = (cursor + dx + dy * 5 + 20) % 20;
    }
    protected virtual bool BackExtra()=>false;
    protected virtual void ClickExtra(Vector2I p) {}
    void MenuBack()
    {
        if (confirm != Operation.None || heldSlot >= 0) { confirm = Operation.None; heldSlot = -1; notice = ""; }
        else if (BackExtra()) return;
        else if (page != Page.Inventory) SelectPage(Page.Inventory);
        else Pause(false);
    }
    protected void MenuInput(InputEvent e)
    {
        bool KeyDown(Key k) => e is InputEventKey key && key.Pressed && !key.Echo && key.Keycode == k;
        if (Button(e, JoyButton.B, Key.Backspace))
            MenuBack();
        else if (Button(e, JoyButton.LeftShoulder, Key.F) || (KeyDown(Key.Tab) && e is InputEventKey { ShiftPressed: true })) Flip(-1);
        else if (Button(e, JoyButton.RightShoulder, Key.Tab)) Flip();
        else if (Button(e, JoyButton.DpadRight, Key.Right) || KeyDown(Key.D)) Navigate(1, 0);
        else if (Button(e, JoyButton.DpadLeft, Key.Left) || KeyDown(Key.A)) Navigate(-1, 0);
        else if (Button(e, JoyButton.DpadDown, Key.Down) || KeyDown(Key.S)) Navigate(0, 1);
        else if (Button(e, JoyButton.DpadUp, Key.Up) || KeyDown(Key.W)) Navigate(0, -1);
        else if (Button(e, JoyButton.A, Key.Enter) || KeyDown(Key.Space))
        {
            if(page is Page.Chest or Page.Journal) BrowseExtra(0,0); else if (page==Page.Settings) BrowseExtra(1,0); else if (onSaves) StateAction(Operation.Save); else if (page == Page.Inventory) SelectCell(false);
        }
        else if (Button(e, JoyButton.X, Key.E))
        {
            if (onSaves) StateAction(Operation.Load); else if (page == Page.Inventory) SelectCell(true);
        }
        else if (Button(e, JoyButton.Y, Key.F5))
        {
            SelectPage(Page.Saves); if (slot != 3) confirm = Operation.None; slot = 3; RefreshSlots(); StateAction(Operation.Save);
        }
        else if (e is InputEventJoypadMotion axis)
        {
            int n = Math.Abs(axis.AxisValue) < .5 ? 0 : Math.Sign(axis.AxisValue);
            if (axis.Axis == JoyAxis.LeftX) { if (n != 0 && n != stickX) Navigate(n, 0); stickX = n; }
            if (axis.Axis == JoyAxis.LeftY) { if (n != 0 && n != stickY) Navigate(0, n); stickY = n; }
        }
        else if (e is InputEventMouse m)
        {
            var p = Pointer(m) - new Vector2I(0, boardY);
            bool click = e is InputEventMouseButton b && b.Pressed && b.ButtonIndex == MouseButton.Left;
            bool right = e is InputEventMouseButton r && r.Pressed && r.ButtonIndex == MouseButton.Right;
            if (e is InputEventMouseButton {Pressed:true, ButtonIndex:MouseButton.WheelUp or MouseButton.WheelDown} wheel)
                Navigate(0,wheel.ButtonIndex==MouseButton.WheelUp?-1:1);
            else if (click && CloseButton.HasPoint(p) || right && page!=Page.Inventory) MenuBack();
            else if (click && p.Y >= 25 && p.Y < 49)
            {
                foreach (var tab in Tabs) if (TabRect(tab).HasPoint(p)) SelectPage(tab);
            }
            else if (page is Page.Map or Page.Journal or Page.Settings or Page.Chest) { if(click)ClickExtra(p); }
            else if (onSaves)
            {
                if (click && SaveButton.HasPoint(p)) StateAction(Operation.Save);
                else if (click && LoadButton.HasPoint(p)) StateAction(Operation.Load);
                else if (click) for (int i = 0; i < 4; i++) if (Entry(i).HasPoint(p)) { slot = i; confirm = Operation.None; notice = ""; }
            }
            else if (click && EquipButton.HasPoint(p)) SelectCell(true);
            else if (click && MoveButton.HasPoint(p)) SelectCell(false);
            else if (Tooled && p.Y >= 124 && p.Y < 150 && p.X >= 238)
            {
                int tool = (p.X - 238) / 28 + ToolScroll;
                if (tool < Keepsakes.Length && ToolCell(tool - ToolScroll).HasPoint(p)) cursor = FirstTool + tool;
            }
            else for (int i = 0; i < 23; i++) if (Cell(i).HasPoint(p))
                    {
                        cursor = i; if (click || right) SelectCell(right); break;
                    }
        }
    }
}
