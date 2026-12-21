using Godot;
using System;
using System.Collections.Generic;
using System.IO;

public partial class Room
{
    enum Choice { Continue, New, Load, Quit, Slot, Back }
    readonly record struct Row(string Text, Choice Action, int Index = -1);
    readonly List<Row> rows = new();
    Image willow;
    bool titleActive, choosingSlot, titleStick;
    float titleTime, transition;
    int selection;
    string titleError;

    static bool Button(InputEvent e, JoyButton pad, Key key) =>
        e is InputEventJoypadButton j && j.Pressed && j.ButtonIndex == pad ||
        e is InputEventKey k && k.Pressed && !k.Echo && k.Keycode == key;

    readonly string[] Slots={"Willowbrook","Old Mill","Vault","Autosave"};
    readonly string[] dates=new string[4];
    string saveRoot;
    string SlotFile(int slot)=>Path.Combine(saveRoot,$"chapter-1-{slot}.json");
    void RefreshSlots(){
        for(int i=0;i<Slots.Length;i++){
            string path=SlotFile(i);
            dates[i]=null;
            if(!File.Exists(path))continue;
            try{
                Visit.Resume(File.ReadAllText(path));
                dates[i]=File.GetLastWriteTime(path).ToString("MMM d  HH:mm");
            }catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or System.Text.Json.JsonException or InvalidDataException){
                dates[i]="Unreadable";
            }
        }
    }
    void OpenTitle()
    {
        willow = art["willowbrook"];
        titleActive = true;
        transition = 0;
        titleStick = false;

        TitleRows(false);
        AdvanceTitle(0);
    }

    void TitleRows(bool slots)
    {
        RefreshSlots();
        choosingSlot = slots;
        selection = 0;
        titleError = "";
        rows.Clear();
        int latest = -1;
        for (int i = 0; i < Slots.Length; i++)
        {
            if (dates[i] is null or "Unreadable") continue;
            if (latest < 0 || File.GetLastWriteTimeUtc(SlotFile(i)) > File.GetLastWriteTimeUtc(SlotFile(latest)))
                latest = i;
            if (slots) rows.Add(new(Slots[i], Choice.Slot, i));
        }
        if (slots) { rows.Add(new("Back", Choice.Back)); return; }
        if (latest >= 0) rows.Add(new("Continue", Choice.Continue, latest));
        rows.Add(new("New Game", Choice.New));
        if (latest >= 0) rows.Add(new("Load Game", Choice.Load));
        else if (Array.IndexOf(dates, "Unreadable") >= 0) titleError = "Cannot read saves";
        rows.Add(new("Quit", Choice.Quit));
    }

    int RowY(int i) => 166 + 20 * i - (rows.Count - 2) * 6;

    void TitleInput(InputEvent e)
    {
        if (transition > 0) return;
        if (Button(e, JoyButton.B, Key.Escape) || e is InputEventKey { Pressed:true, Keycode:Key.Backspace })
        {
            if (choosingSlot) { TitleRows(false); selection = Math.Max(0, rows.FindIndex(r => r.Action == Choice.Load)); }
            return;
        }
        int step = Button(e, JoyButton.DpadDown, Key.Down) ? 1 : Button(e, JoyButton.DpadUp, Key.Up) ? -1 : 0;
        if (e is InputEventKey { Pressed:true, Echo:false } k && k.Keycode is Key.W or Key.S)
            step = k.Keycode == Key.W ? -1 : 1;
        if (e is InputEventJoypadMotion { Axis:JoyAxis.LeftY } stick)
        {
            if (Math.Abs(stick.AxisValue) < .3f) titleStick = false;
            if (titleStick || Math.Abs(stick.AxisValue) < .6f) return;
            titleStick = true;
            step = Math.Sign(stick.AxisValue);
        }
        if (step != 0) selection = (selection + step + rows.Count) % rows.Count;
        if (e is InputEventMouse mouse)
        {
            if (mouse is InputEventMouseButton { Pressed: false }) return;
            int hit = Mathf.FloorToInt((mouse.Position.Y - RowY(0) + 6) / 20);
            if (mouse.Position.X is < 52 or >= 172 || hit < 0 || hit >= rows.Count) return;
            selection = hit;
            if (mouse is not InputEventMouseButton { Pressed:true, ButtonIndex:MouseButton.Left }) return;
        }
        else if (!Button(e, JoyButton.A, Key.Enter) && !Button(e, JoyButton.Start, Key.KpEnter)) return;

        var row = rows[selection];
        switch (row.Action)
        {
            case Choice.New:
                visit=new();mill=null;lastSave=null;
                break;
            case Choice.Load: TitleRows(true); return;
            case Choice.Back: TitleRows(false); return;
            case Choice.Quit: GetTree().Quit(); return;
            case Choice.Continue:
            case Choice.Slot:
                try { visit=Visit.Resume(File.ReadAllText(SlotFile(row.Index)));mill=null; }
                catch (Exception ex) when (ex is System.Text.Json.JsonException or IOException or InvalidDataException or UnauthorizedAccessException)
                {
                    TitleRows(false);
                    titleError = "Cannot load save";
                    return;
                }
                break;
        }
        transition = .001f;
    }

    void AdvanceTitle(float dt)
    {
        titleTime += dt;
        if (transition > 0) transition += dt;
        if (transition < .45f) PaintTitle();
        else if (transition < .6f) frame.Fill(Colors.Black);
        else
        {
            Render();
            if (transition >= 1.1f)
            {
                titleActive = false;
            }
        }
        float brightness = transition < .45f ? 1 - transition / .45f : Mathf.Clamp((transition - .6f) * 2, 0, 1);
        Modulate = new Color(brightness, brightness, brightness);
        screen.Update(frame);
    }
}
