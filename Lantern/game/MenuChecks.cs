using Godot;
using System;
using System.IO;

public partial class Street
{
    static DungeonChart SampleDungeon(bool unlocked) => new(
        new DungeonChart.Room[] { new(0, 0, 1, true), new(1, 1, 1, true), new(2, 2, 1), new(3, 2, 0), new(4, 2, 2), new(5, 3, 2), new(6, 3, 1, false, true) },
        new DungeonChart.Door[] { new(0, 1), new(1, 2), new(2, 3), new(2, 4), new(4, 5), new(2, 6) }, 2, unlocked);

    void Trigger(JoyAxis axis, float value) =>
        _Input(new InputEventJoypadMotion { Axis = axis, AxisValue = value });

    void CheckCombatInput()
    {
        void Press(JoyButton button) => _Input(new InputEventJoypadButton { ButtonIndex = button, Pressed = true });
        gear = new Inventory();
        gear.Equip(1);
        gear.Move(4, 17);
        Press(JoyButton.X);
        if (gear.Item(17) != "potion") throw new Exception("Wasted potion");
        run.ChangeHealth(-1.5f);
        Press(JoyButton.X);
        Press(JoyButton.X);
        if (!rain || run.Hearts != 2.5f || gear.Item(17) != "") throw new Exception("Potion or weather");
        Press(JoyButton.RightShoulder);
        if (gear.Item(20) != "sword" || gear.Item(21) != "shield" || !gear.Equip(21)) throw new Exception("Manual shield removal");
        Press(JoyButton.RightShoulder);
        if (gear.Item(20) != "axe" || gear.Item(21) != "" || rate != 1) throw new Exception("Next weapon");
        Press(JoyButton.LeftShoulder);
        if (gear.Item(20) != "sword" || gear.Item(21) != "" || rate != 1) throw new Exception("Previous weapon");
        if (!gear.Equip(1)) throw new Exception("Restore shield");
        Trigger(JoyAxis.TriggerLeft, .8f);
        _PhysicsProcess(1.0 / 60);
        if (!run.Guarding(gear)) throw new Exception("Guard raised");
        Trigger(JoyAxis.TriggerLeft, .1f);
        _PhysicsProcess(1.0 / 60);
        if (run.Guarding(gear)) throw new Exception("Guard released");
        Trigger(JoyAxis.TriggerRight, .4f);
        if (run.SwingTime > 0) throw new Exception("Trigger noise");
        Trigger(JoyAxis.TriggerRight, .8f);
        Press(JoyButton.RightShoulder);
        if (run.SwingTime <= 0 || gear.Item(20) != "sword") throw new Exception("Attack and weapon lock");
        run.CancelSwing();
        Trigger(JoyAxis.TriggerRight, .45f);
        Trigger(JoyAxis.TriggerRight, .8f);
        if (run.SwingTime > 0) throw new Exception("Trigger repeated");
        Trigger(JoyAxis.TriggerRight, 0);
        _Input(new InputEventKey { Keycode = Key.Equal, Pressed = true });
        _Input(new InputEventKey { Keycode = Key.T, Pressed = true });
        if (rain || rate < 1.09f) throw new Exception("Keyboard speed and rain");
        GD.Print("PASS RT thresholds, weapon swaps, potion use and full health");
    }

    void CheckMenu()
    {
        void Press(JoyButton button) => _Input(new InputEventJoypadButton { ButtonIndex = button, Pressed = true });
        void Click(Rect2I rect) => _Input(new InputEventMouseButton { Position = rect.GetCenter() - Canvas.Window.Position, ButtonIndex = MouseButton.Left, Pressed = true });
        void Expect(bool condition, string action)
        {
            if (!condition) throw new Exception("Menu check failed at " + action + ": " + notice);
        }
        // Never touch a player's actual slots in a smoke test.
        var originalRoot = saveRoot;
        saveRoot = Path.Combine(Path.GetTempPath(), "lantern-" + Guid.NewGuid().ToString("N"));
        var start = run.Clock;
        Press(JoyButton.Start);
        _PhysicsProcess(1.0 / 60);
        Expect(paused && run.Clock == start && boardY > 0, "opening");
        for (int i = 0; i < 20; i++) _PhysicsProcess(1.0 / 60);
        Expect(boardY == 0 && run.Clock == start, "pause");
        Press(JoyButton.LeftShoulder);
        Expect(page == Page.Map, "backward tab wrap");
        var hidden = SampleDungeon(false).Visible();
        var revealed = SampleDungeon(true).Visible();
        Expect(hidden.Rooms.Length == 3 && hidden.Doors.Length == 2, "hide unknown rooms");
        Expect(revealed.Rooms.Length == 6 && revealed.Doors.Length == 5, "hide secrets");
        Press(JoyButton.X);
        Expect(gear.Item(20) == "sword", "map ignores equipment actions");
        Click(TabRect(Page.Inventory));
        Expect(page == Page.Inventory, "mouse tab");
        Click(Cell(0)); Click(Cell(9));
        Expect(gear.Item(9) == "axe" && gear.Item(0) == "", "mouse swap");
        Press(JoyButton.X);
        Expect(gear.Item(20) == "axe", "equip");
        Press(JoyButton.RightShoulder);
        for (int i = 0; i < 3; i++)
        {
            Press(JoyButton.A);
            Expect(File.Exists(SlotFile(i)), "manual slot " + i);
            Press(JoyButton.DpadDown);
        }
        Press(JoyButton.Y);
        Expect(File.Exists(SlotFile(3)), "quicksave");
        Click(SaveButton);
        Expect(confirm == Operation.Save, "overwrite protection");
        Press(JoyButton.B);
        gear.Equip(20);
        rain = false;
        Click(LoadButton);
        Expect(confirm == Operation.Load && gear.Item(20) == "", "load protection");
        Click(LoadButton);
        Expect(rain && gear.Item(20) == "axe" && run.Clock == start, "restore");
        _PhysicsProcess(1.0 / 60);
        Press(JoyButton.Start);
        for (int i = 0; i < 15; i++) _PhysicsProcess(1.0 / 60);
        Expect(!paused && run.Clock == start && boardY >= 260, "closing");
        Press(JoyButton.B);
        Expect(run.SwingTime > 0, "swing starts");
        for (int i = 0; i < Mathf.CeilToInt(run.SwingDuration * 60); i++) _PhysicsProcess(1.0 / 60);
        Expect(run.SwingTime == 0, "swing recovers");
        saveRoot = originalRoot;
        GD.Print("PASS frozen pause, mouse move, Xbox equip, three slots, quicksave and restore");
    }

    async void CaptureMenus(string output)
    {
        SetPhysicsProcess(false);
        saveRoot = Path.Combine(Path.GetTempPath(), "dq-preview-" + Guid.NewGuid().ToString("N"));
        gear.Equip(1);
        for (int n = 0; n < 27; n++)
        {
            run.Step(new System.Numerics.Vector2(1, -1), false, 1f / 60);
            Follow(.14f);
        }
        interact = true;
        _PhysicsProcess(1.0 / 60);
        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        using (var talk = GetViewport().GetTexture().GetImage())
            talk.SavePng(Path.Combine(output, "Talk.png"));
        SaveGame.Write(SlotFile(0), new(run, gear, rain, camera, cameraY));
        Pause(true);
        for (int i = 0; i < 80; i++)
        {
            if (i == 39) Flip();
            if (i == 58) Flip();
            if (i == 59) ActiveDungeon = SampleDungeon(false);
            if (i == 60) ActiveDungeon = SampleDungeon(true);
            if (i == 61) ActiveDungeon = null;
            if (i == 64) Pause(false);
            _PhysicsProcess(1.0 / 60);
            await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
            using var picture = GetViewport().GetTexture().GetImage();
            string file = Path.Combine(output, $"menu-{i:000}.png");
            if (picture.SavePng(file) != Error.Ok) throw new IOException("Menu capture failed");
            if (i is 59 or 60) File.Copy(file, Path.Combine(output, i == 59 ? "Explored.png" : "Unlocked.png"), true);
            if (i == 62) File.Copy(file, Path.Combine(output, "Map.png"), true);
            if (i == 30 || i == 56) File.Copy(file, Path.Combine(output, i == 30 ? "Pack.png" : "Journal.png"), true);
        }
        GetTree().Quit();
    }
}
