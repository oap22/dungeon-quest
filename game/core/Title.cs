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
    int titleVictories;
    readonly int[] victoriesBySlot=new int[8];
    bool titleActive, choosingSlot, titleStick;
    float titleTime, transition;
    int selection;
    string titleError;

    readonly string[] chapterSlots={"Willowbrook","Old Mill","Vault","Autosave","Slot I","Slot II","Slot III","Quicksave"};
    readonly string[] dates=new string[8];
    string ChapterFile(int slot)=>Path.Combine(saveRoot,$"chapter-{Visit.ChapterNumber}-{slot}.json");
    void RefreshSlots(){
        for(int i=0;i<chapterSlots.Length;i++){
            string path=ChapterFile(i);
            dates[i]=null;
            if(!File.Exists(path))continue;
            try{
                var saved=Visit.Resume(File.ReadAllText(path)).Progress;
                victoriesBySlot[i]=saved.Blessed?8:saved.Victories.Length;
                dates[i]=File.GetLastWriteTime(path).ToString("MMM d  HH:mm", System.Globalization.CultureInfo.InvariantCulture);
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
        titleKept = false;
        int latest = -1;
        for (int i = 0; i < chapterSlots.Length; i++)
        {
            if (dates[i] is null or "Unreadable") continue;
            if (latest < 0 || File.GetLastWriteTimeUtc(ChapterFile(i)) > File.GetLastWriteTimeUtc(ChapterFile(latest)))
                latest = i;
            if (slots) rows.Add(new(chapterSlots[i], Choice.Slot, i));
        }
        titleVictories=latest<0?0:victoriesBySlot[latest];
        if (slots) { rows.Add(new("Back", Choice.Back)); return; }
        if (latest >= 0) rows.Add(new("Continue", Choice.Continue, latest));
        rows.Add(new("New Game", Choice.New));
        if (latest >= 0) rows.Add(new("Load Game", Choice.Load));
        else if (Array.IndexOf(dates, "Unreadable") >= 0) titleError = "Cannot read saves";
        rows.Add(new("Quit", Choice.Quit));
    }

    int RowStep => rows.Count>5?15:22;
    int RowY(int i) => rows.Count>5 ? 122+i*RowStep : 154 + RowStep * i - (rows.Count - 2) * 9;

    void TitleInput(InputEvent e)
    {
        if (transition > 0) return;
        if (Button(e, JoyButton.B, Key.Escape) || e is InputEventKey { Pressed:true, Keycode:Key.Backspace }
            || e is InputEventMouseButton {Pressed:true,ButtonIndex:MouseButton.Right})
        {
            if (choosingSlot) { TitleRows(false); selection = Math.Max(0, rows.FindIndex(r => r.Action == Choice.Load)); }
            return;
        }
        if(e is InputEventMouseButton{Pressed:true,ButtonIndex:MouseButton.WheelDown or MouseButton.WheelUp} wheel){
            selection=(selection+rows.Count+(wheel.ButtonIndex==MouseButton.WheelDown?1:-1))%rows.Count;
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
            int hit = Mathf.FloorToInt((Pointer(mouse).Y - RowY(0) + 5f) / RowStep);
            if (Pointer(mouse).X is < TitleCenter-75 or >= TitleCenter+75 || hit < 0 || hit >= rows.Count) return;
            selection = hit;
            if (mouse is not InputEventMouseButton { Pressed:true, ButtonIndex:MouseButton.Left }) return;
        }
        else if (!Button(e, JoyButton.A, Key.Enter) && !Button(e, JoyButton.Start, Key.KpEnter)) return;

        var row = rows[selection];
        switch (row.Action)
        {
            case Choice.New:
                visit=Visit.Begin();mill=null;lastSave=null;OpenDark();
                break;
            case Choice.Load: TitleRows(true); return;
            case Choice.Back: TitleRows(false); return;
            case Choice.Quit: GetTree().Quit(); return;
            case Choice.Continue:
            case Choice.Slot:
                try { visit=Visit.Resume(File.ReadAllText(ChapterFile(row.Index)));mill=null; }
                catch (Exception ex) when (ex is System.Text.Json.JsonException or IOException or InvalidDataException or UnauthorizedAccessException)
                {
                    TitleRows(false);
                    titleError = "Cannot load save";
                    return;
                }
                break;
        }
        lastArea=-1;
        transition = .001f;
    }

    void AdvanceTitle(float dt)
    {
        titleTime += dt;
        if (transition > 0) transition += dt;
        bool same = false;
        if (transition < .45f) { PaintTitle(); same = titleSame; }
        else if (transition < .6f) { frame.Fill(Colors.Black); titleKept = false; }
        else
        {
            titleKept = false;
            Render();
            if (transition >= 1.1f)
            {
                titleActive = false;
            }
        }
        float brightness = transition < .45f ? 1 - transition / .45f : Mathf.Clamp((transition - .6f) * 2, 0, 1);
        Modulate = new Color(brightness, brightness, brightness);
        // The texture still holds a picture that did not change.
        if (!same) screen.Update(frame.Image);
    }
}
