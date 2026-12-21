using Godot;
using System;
using System.IO;

using System.Collections.Generic;

public partial class Street
{
    Inventory gear = new();
    int cursor, heldSlot = -1, slot, stickX, stickY;
    enum Operation { None, Save, Load }
    Operation confirm;
    bool journal;
    string notice = "";
    readonly List<Label> captions = new();
    int used;
    string saveRoot;
    readonly Inventory[] savedGear = new Inventory[4];
    readonly string[] dates = new string[4];
    static readonly string[] GearTypes = { "Weapon", "Shield", "Clothing" };
    static readonly string[] Slots = { "Slot I", "Slot II", "Slot III", "Quicksave" };
    static Rect2I Cell(int i) => i < 20 ? new(40 + i % 5 * 35, 70 + i / 5 * 35, 32, 32) : new(249 + (i - 20) * 58, 70, 32, 32);
    static Rect2I Entry(int i) => new(40, 66 + i * 36, 237, 31);
    static readonly Rect2I PageButton = new(306, 27, 93, 22), CloseButton = new(405, 27, 38, 22),
        EquipButton = new(242, 181, 94, 23), MoveButton = new(342, 181, 94, 23);
    static readonly Rect2I SaveButton = new(290, 181, 71, 23), LoadButton = new(365, 181, 71, 23);
    string SlotFile(int index) => Path.Combine(saveRoot, "state-" + index + ".json");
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
                savedGear[i] = SaveGame.Read(path).Gear;
                dates[i] = File.GetLastWriteTime(path).ToString("MMM d  HH:mm");
            }
            catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)
            {
                dates[i] = "Unreadable";
            }
        }
    }
    void Pause(bool open)
    {
        if (!open) { closing = true; return; }
        if (closing) { closing = false; return; }
        paused = true;
        heldSlot = -1; confirm = Operation.None; stickX = stickY = 0;
        journal = false; notice = "";
        interact = restart = switchMap = false;
        status.Visible = help.Visible = !paused;
        foreach (var label in captions) label.Hide();
    }
    void Flip()
    {
        journal = !journal;
        heldSlot = -1; confirm = Operation.None; notice = "";
        if (journal) RefreshSlots();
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
                SaveGame.Write(file, new(run, gear, rain, camera, cameraY));
                RefreshSlots();
                notice = "Saved to " + Slots[slot];
            }
            else
            {
                var state = SaveGame.Read(file);
                gear = state.Gear;
                run = state.Run;
                rate = run.Rate;
                rain = state.Rain;
                camera = state.Camera;
                cameraY = state.CameraY;
                heldSlot = -1;
                notice = "Loaded " + Slots[slot];
            }
        }
        catch (Exception ex)
        {
            notice = action == Operation.Save ? "Save failed" : "Invalid save";
            GD.PushWarning(ex.Message);
        }
    }
    void SelectCell(bool equip)
    {
        notice = "";
        if (equip)
        {
            heldSlot = -1;
            if (!gear.Equip(cursor)) notice = "Cannot equip here";
        }
        else if (heldSlot < 0)
        {
            if (gear.Item(cursor) != "") heldSlot = cursor;
        }
        else if (cursor == heldSlot || gear.Move(heldSlot, cursor)) heldSlot = -1;
        else notice = "Incompatible slot";
    }
    void Navigate(int dx, int dy)
    {
        confirm = Operation.None; notice = "";
        if (journal) { slot = (slot + dy + 4) % 4; return; }
        if (cursor >= 20)
        {
            if (dx < 0 && cursor == 20) cursor = 4;
            else if (dy != 0) cursor = 4 + (dy > 0 ? 5 : 15);
            else cursor = Math.Clamp(cursor + dx, 20, 22);
        }
        else if (dx > 0 && cursor % 5 == 4) cursor = 20;
        else if (dx < 0 && cursor % 5 == 0) cursor = 22;
        else cursor = (cursor + dx + dy * 5 + 20) % 20;
    }
    void MenuInput(InputEvent e)
    {
        bool KeyDown(Key k) => e is InputEventKey key && key.Pressed && !key.Echo && key.Keycode == k;
        if (Button(e, JoyButton.B, Key.Backspace))
        {
            if (confirm != Operation.None || heldSlot >= 0) { confirm = Operation.None; heldSlot = -1; notice = ""; }
            else if (journal) Flip(); else Pause(false);
        }
        else if (Button(e, JoyButton.RightShoulder, Key.Tab) || Button(e, JoyButton.LeftShoulder, Key.F)) Flip();
        else if (Button(e, JoyButton.DpadRight, Key.Right) || KeyDown(Key.D)) Navigate(1, 0);
        else if (Button(e, JoyButton.DpadLeft, Key.Left) || KeyDown(Key.A)) Navigate(-1, 0);
        else if (Button(e, JoyButton.DpadDown, Key.Down) || KeyDown(Key.S)) Navigate(0, 1);
        else if (Button(e, JoyButton.DpadUp, Key.Up) || KeyDown(Key.W)) Navigate(0, -1);
        else if (Button(e, JoyButton.A, Key.Enter) || KeyDown(Key.Space))
        {
            if (journal) StateAction(Operation.Save); else SelectCell(false);
        }
        else if (Button(e, JoyButton.X, Key.E))
        {
            if (journal) StateAction(Operation.Load); else SelectCell(true);
        }
        else if (Button(e, JoyButton.Y, Key.F5))
        {
            journal = true; if (slot != 3) confirm = Operation.None; slot = 3; RefreshSlots(); StateAction(Operation.Save);
        }
        else if (e is InputEventJoypadMotion axis)
        {
            int n = Math.Abs(axis.AxisValue) < .5 ? 0 : Math.Sign(axis.AxisValue);
            if (axis.Axis == JoyAxis.LeftX) { if (n != 0 && n != stickX) Navigate(n, 0); stickX = n; }
            if (axis.Axis == JoyAxis.LeftY) { if (n != 0 && n != stickY) Navigate(0, n); stickY = n; }
        }
        else if (e is InputEventMouse m)
        {
            var p = (Vector2I)m.Position - new Vector2I(0, boardY);
            bool click = e is InputEventMouseButton b && b.Pressed && b.ButtonIndex == MouseButton.Left;
            bool right = e is InputEventMouseButton r && r.Pressed && r.ButtonIndex == MouseButton.Right;
            if (click && CloseButton.HasPoint(p)) Pause(false);
            else if (click && PageButton.HasPoint(p)) Flip();
            else if (journal)
            {
                if (click && SaveButton.HasPoint(p)) StateAction(Operation.Save);
                else if (click && LoadButton.HasPoint(p)) StateAction(Operation.Load);
                else if (click) for (int i = 0; i < 4; i++) if (Entry(i).HasPoint(p)) { slot = i; confirm = Operation.None; notice = ""; }
            }
            else if (click && EquipButton.HasPoint(p)) SelectCell(true);
            else if (click && MoveButton.HasPoint(p)) SelectCell(false);
            else for (int i = 0; i < 23; i++) if (Cell(i).HasPoint(p))
                    {
                        cursor = i; if (click || right) SelectCell(right); break;
                    }
        }
    }
}
