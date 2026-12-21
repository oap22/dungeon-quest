using Godot;
using System;
using V = System.Numerics.Vector2;

public partial class Street : Node2D
{
    StreetRun run = new(new Town());
    readonly Image[] jog = new Image[8], idle = new Image[8];
    Image backdrop, storm, keeper, frame;
    ImageTexture screen;
    Label status, help;
    float camera;
    bool interact, restart, paused, rain = true;
    float rate = 1;
    int tick;
    string capture;
    static Image LoadArt(string name)
    {
        var img = Image.LoadFromFile(ProjectSettings.GlobalizePath($"res://art/{name}.png"));
        img.Convert(Image.Format.Rgba8);
        return img;
    }
    Label Caption(int y)
    {
        var label = new Label { Position = new Vector2(8, y) };
        label.AddThemeFontSizeOverride("font_size", 10);
        label.AddThemeConstantOverride("outline_size", 3);
        label.AddThemeColorOverride("font_color", Color.FromHtml("fff2cd"));
        AddChild(label);
        return label;
    }
    public override void _Ready()
    {
        string[] dirs = { "e", "se", "s", "sw", "w", "nw", "n", "ne" };
        for (int i = 0; i < 8; i++)
        {
            jog[i] = LoadArt("run-" + dirs[i]);
            idle[i] = LoadArt("idle-" + dirs[i]);
            if (jog[i].GetWidth() != 1152 || idle[i].GetWidth() != 2304) throw new Exception("Invalid strip");
        }
        backdrop = LoadArt("shops");
        storm = Storm.Shade(backdrop);
        keeper = LoadArt("keeper");
        LoadTown();
        Follow(1);
        frame = Image.CreateEmpty(480, 270, false, Image.Format.Rgba8);
        screen = ImageTexture.CreateFromImage(frame);
        AddChild(new Sprite2D { Centered = false, Texture = screen, TextureFilter = TextureFilterEnum.Nearest });
        status = Caption(4);
        help = Caption(250);
        status.Position = new Vector2(65, 6);
        speaker = Caption(0);
        speaker.AddThemeColorOverride("font_color", Color.FromHtml("ffce73"));
        speech = Caption(0);
        speech.AddThemeFontSizeOverride("font_size", 11);
        speaker.Visible = speech.Visible = false;
        saveRoot = ProjectSettings.GlobalizePath("user://saves");
        string poses = OS.GetEnvironment("LANTERN_POSES");
        if (poses != "") { CaptureGear(poses); return; }
        string menuShots = OS.GetEnvironment("LANTERN_MENU_CAPTURE");
        if (menuShots != "") { CaptureMenus(menuShots); return; }
        capture = OS.GetEnvironment("LANTERN_CAPTURE");
        if (!string.IsNullOrEmpty(capture))
        {
            // Same 60 Hz simulation as the interactive run, sampled at 35 fps.
            gear.Equip(1);
            SaveOverview();
            int step = 0;
            for (int i = 0; i < 245; i++)
            {
                while (step <= i * 60 / 35)
                {
                    V dir = step switch
                    {
                        < 28 => V.UnitY,
                        < 280 => V.UnitX,
                        < 325 => new V(1, -1),
                        < 378 => V.UnitX,
                        _ => V.Zero
                    };
                    if (step is 91 or 232 or 296) run.Swing(gear);
                    run.Step(dir, false, 1f / 60);
                    Follow(.14f);
                    step++;
                }
                Render();
                if (frame.SavePng($"{capture}/{i:000}.png") != Error.Ok) throw new Exception("capture");
            }
            GD.Print("Captured 245 frames, x=", run.Feet.X);
            GetTree().Quit();
        }
        if (OS.GetEnvironment("LANTERN_TEST") == "yes") Smoke();
    }
    static bool Button(InputEvent e, JoyButton pad, Key key) =>
        e is InputEventJoypadButton j && j.Pressed && j.ButtonIndex == pad ||
        e is InputEventKey k && k.Pressed && !k.Echo && k.Keycode == key;
    bool attackDown, guardDown;
    public override void _Notification(int what)
    {
        if (what == NotificationApplicationFocusOut) attackDown = guardDown = false;
    }
    // Separate press/release thresholds keep analog trigger noise from repeating attacks.
    static bool TriggerDown(float value, bool held) => value >= (held ? .25f : .55f);

    public override void _Input(InputEvent e)
    {
        if (e is InputEventJoypadMotion { Axis: JoyAxis.TriggerLeft } guard)
        {
            guardDown = TriggerDown(guard.AxisValue, guardDown);
            return;
        }
        if (e is InputEventJoypadMotion { Axis: JoyAxis.TriggerRight } trigger)
        {
            bool down = TriggerDown(trigger.AxisValue, attackDown);
            if (down && !attackDown && !paused) { ReadGuard(); run.Swing(gear); }
            attackDown = down;
            return;
        }
        if (Button(e, JoyButton.Start, Key.Escape)) { Pause(!paused || closing); return; }
        if (paused) { if (!closing) MenuInput(e); return; }
        if (Button(e, JoyButton.B, Key.Space)) { ReadGuard(); run.Swing(gear); }
        if (Button(e, JoyButton.Back, Key.Tab)) switchMap = true;
        if (Button(e, JoyButton.Y, Key.R)) restart = true;
        if (Button(e, JoyButton.X, Key.H)) run.Heal(gear);
        if (run.SwingTime == 0 && run.Hearts > 0)
        {
            if (Button(e, JoyButton.LeftShoulder, Key.Q)) gear.CycleWeapon(-1);
            if (Button(e, JoyButton.RightShoulder, Key.F)) gear.CycleWeapon(1);
        }
        if (e is InputEventKey { Pressed: true, Echo: false } key)
        {
            if (key.Keycode == Key.T) rain = !rain;
            if (key.Keycode == Key.Minus) rate = Math.Max(.7f, rate - .1f);
            if (key.Keycode == Key.Equal) rate = Math.Min(1.8f, rate + .1f);
        }
        if (!paused && Button(e, JoyButton.A, Key.E)) interact = true;
    }
    void ReadGuard()
    {
        run.GuardHeld = guardDown || Input.IsKeyPressed(Key.Shift);
        if (!run.Braced(gear)) return;
        V aim = V.Zero;
        foreach (int id in Input.GetConnectedJoypads())
        {
            var stick = new V(Input.GetJoyAxis(id, JoyAxis.RightX), Input.GetJoyAxis(id, JoyAxis.RightY));
            if (stick.LengthSquared() > aim.LengthSquared()) aim = stick;
        }
        run.AimGuard(aim, gear);
    }

    readonly StickFilter stickFilter = new();
    V ReadDirection()
    {
        static int Down(Key a, Key b) => Input.IsKeyPressed(a) || Input.IsKeyPressed(b) ? 1 : 0;
        var keys = new V(Down(Key.D, Key.Right) - Down(Key.A, Key.Left), Down(Key.S, Key.Down) - Down(Key.W, Key.Up));
        if (keys != V.Zero) { stickFilter.Read(V.Zero); return keys; }
        V strongest = V.Zero;
        foreach (int id in Input.GetConnectedJoypads())
        {
            int Press(JoyButton b) => Input.IsJoyButtonPressed(id, b) ? 1 : 0;
            var pad = new V(Press(JoyButton.DpadRight) - Press(JoyButton.DpadLeft), Press(JoyButton.DpadDown) - Press(JoyButton.DpadUp));
            if (pad != V.Zero) { stickFilter.Read(V.Zero); return pad; }
            var stick = new V(Input.GetJoyAxis(id, JoyAxis.LeftX), Input.GetJoyAxis(id, JoyAxis.LeftY));
            if (stick.LengthSquared() > strongest.LengthSquared()) strongest = stick;
        }
        return stickFilter.Read(strongest);
    }
    public override void _PhysicsProcess(double dt)
    {
        if (paused)
        {
            AnimateMenu((float)dt);
            Render();
            if (paused) DrawMenu();
            screen.Update(frame);
            return;
        }
        if (restart || switchMap)
        {
            // View cycles Town -> V5 -> Vault -> Gallery -> Town. Retry stays in place.
            int scene = run.Village != null ? 0 : run.Fight == null ? 1 : run.Fight.Gallery ? 3 : 2;
            if (switchMap) scene = (scene + 1) % 4;
            run = scene switch
            {
                0 => new(new Town(Random.Shared.Next())),
                1 => new(),
                2 => StreetRun.Dungeon(),
                _ => StreetRun.Gallery()
            };
            Follow(1);
            switchMap = restart = paused = interact = false;
        }
        ReadGuard();
        run.Rate = rate;
        run.Step(ReadDirection(), interact, (float)dt, gear);
        interact = false;
        Follow(.14f);
        Render();
        screen.Update(frame);
        status.Text = run.Hint;
        if (run.Fight != null)
        {
            string destination = run.Fight.Gallery ? "Town" : "Gallery";
            help.Text = Input.GetConnectedJoypads().Count > 0
                ? $"LT Guard  RS Aim  RT Hit  LB/RB Weapon  X Heal  View {destination}"
                : $"Shift Guard  Space Attack  Q/F Weapon  H Heal  Tab {destination}";
            if (run.Fight.Gallery && gear.Item(Inventory.ShieldSlot) == "" && run.Hearts > 0 && !run.Fight.Cleared)
                status.Text = "Gloam Gallery   ·   Equip a shield to reflect shots";
            else if (!run.Fight.Gallery && gear.Item(Inventory.WeaponSlot) == "" && run.Hearts > 0 && !run.Fight.Cleared)
                status.Text = "Equip a weapon in the pack";
            return;
        }
        help.Text = Input.GetConnectedJoypads().Count > 0
            ? "A Talk  LT Guard  RT Attack  LB/RB Weapon  X Heal  Menu Pack  View Map"
            : $"E Talk  Shift Guard  Space Attack  Esc Pack  Tab Map  −/+ {rate:P0}";
    }
    void Box(int x, int y, int w, int h, string color)
    {
        var rect = new Rect2I(x - (int)Math.Round(camera), y, w, h).Intersection(new Rect2I(0, 0, 480, 270));
        if (rect.HasArea()) frame.FillRect(rect, Color.FromHtml(color));
    }
    void Actor(Image strip, int pose, V feet, int row = 0, int width = 48)
    {
        // Keep resting residents locked to the same pixel grid as the street.
        int Project(float world, float view) => width == Outfit.Width
            ? (int)Math.Round(world - view) : (int)Math.Round(world) - (int)Math.Round(view);
        int x = Project(feet.X, camera), y = Project(feet.Y, cameraY);
        if (x < -width / 2 || x >= 480 + width / 2 || y < -6 || y >= 318) return;
        if (rain && run.Fight == null)
        {
            int lamp = feet.X < 145 ? 52 : feet.X < 340 ? 242 : 416;
            float slope = Math.Clamp((feet.X - lamp) / 65f, -1, 1);
            for (int j = 1; j <= 10; j++)
            {
                if (y + j < 0 || y + j >= 270) continue;
                int cx = x + (int)(slope * j), r = j < 4 ? 6 : 4;
                for (int i = Math.Max(0, cx - r); i <= Math.Min(479, cx + r); i++)
                    frame.SetPixel(i, y + j, frame.GetPixel(i, y + j).Darkened(.43f - .024f * j));
            }
        }
        for (int j = -3; j <= 3; j++)
        {
            if (y + j < 0 || y + j >= 270) continue;
            int r = (int)(12 * Math.Sqrt(1 - j * j / 13.0));
            for (int i = Math.Max(0, x - r); i <= Math.Min(479, x + r); i++)
                frame.SetPixel(i, y + j, frame.GetPixel(i, y + j).Darkened(.56f));
        }
        frame.BlendRect(strip, new Rect2I(pose * width, row * 54, width, 54), new Vector2I(x - width / 2, y - 47));
    }
    void Props()
    {
        // Brass-bound chest and lock.
        Box(44, 203, 24, 13, "171728"); Box(46, 205, 20, 9, "84422b");
        Box(45, run.HasKey || run.Open ? 198 : 202, 22, 5, "45242a");
        Box(46, run.HasKey || run.Open ? 199 : 203, 20, 2, "db8943");
        foreach (int x in new[] { 48, 62 }) Box(x, 204, 2, 10, "ce8a43");
        if (!run.HasKey && !run.Open) Box(54, 207, 4, 4, "ffdc73");
        if (Math.Round(camera) == 0) return;
        for (int i = 0; i < 5; i++)
        {
            Box(476, 143 + i * 13, 12, 12, "272937"); Box(477, 144 + i * 13, 10, 3, "626375");
        }
        Box(476, 238, 12, 32, "272937");
        if (!run.Open)
        {
            for (int y = 206; y < 238; y += 5) Box(479, y, 7, 4, "734131");
            Box(477, 216, 11, 10, "261e29"); Box(480, 218, 5, 6, "f0bc54");
        }
        Box(562, 174, 3, 49, "332536"); Box(563, 174, 1, 48, "f2bc64");
        for (int y = 0; y < 17; y++) Box(565, 175 + y, 23 - Math.Abs(y - 8), 1, y < 3 ? "ffd478" : "bd3542");
    }
    void Render()
    {
        tick = (int)(run.Clock * 35);
        int offset = (int)Math.Round(camera);
        if (run.Fight != null) { RenderVault(); DrawHud(); return; }
        if (run.Village != null) RenderTown(offset);
        else RenderStreet(offset);
        Weather(offset);
        DrawHud();
    }
    void CaptureSouthwest(string output)
    {
        using var sheet = Image.CreateEmpty(64 * 6, 54 * 4, false, Image.Format.Rgba8);
        sheet.Fill(Color.FromHtml("302d42"));
        for (int row = 0; row < 4; row++)
        {
            var items = new Inventory();
            items.Equip(row % 2 + 1);
            if (row >= 2) items.Equip(0);
            for (int col = 0; col < 6; col++)
            {
                bool moving = col >= 2;
                var strip = outfit.Strip(moving ? jog[3] : idle[3], items, 3, moving, col == 0 ? 0 : 3);
                sheet.BlendRect(strip, new Rect2I(Math.Max(0, col - 2) * 6 * 64, 0, 64, 54), new(col * 64, row * 54));
            }
        }
        sheet.Resize(1152, 648, Image.Interpolation.Nearest);
        sheet.SavePng(System.IO.Path.Combine(output, "Southwest.png"));
    }

    void CaptureStance(string output)
    {
        gear = new Inventory();
        gear.Equip(1);
        run = StreetRun.Gallery();
        run.Fight.Foes[0].Life = 0;
        for (int i = 0; i < 180; i++)
        {
            run.GuardHeld = i is >= 24 and < 145;
            V movement = i switch
            {
                1 => new V(-1, 1),
                >= 35 and < 73 => new V(1, -1),
                >= 78 and < 109 => new V(1, 1),
                >= 150 => -V.UnitX,
                _ => V.Zero
            };
            if (i == 112) run.Swing(gear);
            run.Step(movement, false, 1f / 60, gear);
            if (i % 3 != 0) continue;
            Render();
            using var crop = frame.GetRegion(new Rect2I(75, 62, 160, 100));
            crop.Resize(640, 400, Image.Interpolation.Nearest);
            crop.SavePng(System.IO.Path.Combine(output, $"stance{i}.png"));
        }
    }

    void CaptureGuards(string output)
    {
        foreach (var (slot, name) in new[] { (-1, "direct"), (2, "buckler"), (1, "oak") })
        {
            run = StreetRun.Dungeon();
            run.GuardHeld = true;
            run.Fight.Foes[0].Enemy = run.Feet + new V(31, 0);
            gear = new Inventory();
            if (slot >= 0) gear.Equip(slot);
            for (int i = 0; i < 78; i++)
            {
                run.Step(V.Zero, false, 1f / 60, gear);
                if (i % 2 != 0) continue;
                Render();
                if (frame.SavePng(System.IO.Path.Combine(output, name + i + ".png")) != Error.Ok)
                    throw new Exception("Guard capture");
            }
        }
    }

    // Synchronized equipment review using the same fixed steps as play.
    void CaptureDuel(string output, bool axe)
    {
        run = StreetRun.Dungeon();
        run.GuardHeld = true;
        run.Fight.Foes = new[] { new Foe { Enemy = run.Feet + new V(31, 0), Life = 3 } };
        gear = new Inventory();
        gear.Equip(1);
        if (axe) gear.Equip(0);
        string weapon = axe ? "axe" : "sword";
        for (int i = 0; i < 108; i++)
        {
            if (i == 64) run.Swing(gear);
            run.Step(i >= 48 && i < 60 ? V.UnitX : V.Zero, false, 1f / 60, gear);
            if (i % 2 != 0) continue;
            Render();
            if (frame.SavePng(System.IO.Path.Combine(output, weapon + i + ".png")) != Error.Ok)
                throw new Exception("Duel capture");
        }
        if (!run.Fight.Blocked || run.Hearts != 2.875f || run.Fight.Foes[0].Life != 2)
            throw new Exception("Expected a guard and one " + weapon + " hit");
    }

    void RenderStreet(int offset)
    {
        frame.BlitRect(rain ? storm : backdrop, new Rect2I(offset, 0, 480 - offset, 270), Vector2I.Zero);
        if (offset > 0)
        {
            frame.BlitRect(rain ? storm : backdrop, new Rect2I(0, 0, offset, 270), new Vector2I(480 - offset, 0));
            Box(480, 0, 120, 179, rain ? "171e30" : "23293b");
            for (int y = 0; y < 180; y += 10)
                for (int x = 480; x < 600; x += 18) Box(x, y, 17, 9, rain ? ((x + y) % 4 == 0 ? "24304b" : "202940") : ((x + y) % 4 == 0 ? "37435a" : "31394c"));
            Box(488, 174, 112, 6, "151e2e");
        }
        if (run.Feet.Y < 198) DrawHero();
        Actor(keeper, (int)(run.Clock * 12) % 48, StreetRun.Keeper);
        if (run.Feet.Y >= 198 && run.Feet.Y < 215) DrawHero();
        Props();
        if (run.Feet.Y >= 215) DrawHero();
    }
    void Weather(int offset)
    {
        if (!rain) return;
        for (int i = 0; i < 35; i++)
        {
            int age = (tick + i * 13) % 37;
            if (age > 10) continue;
            int x = Mathf.PosMod(i * 113 - offset, 460) + 10, y = 186 + i * 23 % 80;
            if (run.Village != null)
            {
                y = Mathf.PosMod(i * 73 - (int)Math.Round(cameraY), 270);
                if (!Town.Street(new V(offset + x, cameraY + y))) continue;
            }
            foreach (int side in new[] { -1, 1 })
            {
                int px = x + side * (age / 2 + 1);
                frame.SetPixel(px, y, frame.GetPixel(px, y).Lightened(.23f - age * .02f));
            }
        }
        for (int i = 0; i < 115; i++)
        {
            int x = Mathf.PosMod(i * 367 + i * i * 53 - tick - offset, 480), y = (i * 137 + i * i * 17 + tick * (6 + i % 3)) % 270;
            for (int j = 0; j < 4 + i % 3; j++)
            {
                int px = (x - j / 3 + 480) % 480, py = (y + j) % 270;
                frame.SetPixel(px, py, frame.GetPixel(px, py).Lerp(Color.FromHtml("bed6ef"), .21f));
            }
        }
    }
    void Smoke()
    {
        float startY = cameraY;
        for (int i = 0; i < 90; i++)
        {
            run.Step(stickFilter.Read(new(.83f, i % 2 == 0 ? .07f : -.07f)), false, 1f / 60);
            Follow(.14f);
            if (cameraY != startY) throw new Exception("Jitter on horizontal run");
        }
        GD.Print("PASS no vertical camera drift under lateral stick noise");
        stickFilter.Read(V.Zero);
        run = new(new Town());
        Follow(1);
        for (int i = 0; i < 480; i++)
        {
            run.Step(i < 28 ? V.UnitY : V.UnitX, false, 1f / 60);
            Follow(.14f);
            if (i % 8 == 0) Render();
        }
        CheckMenu();
        if (run.Feet.X < 700) throw new Exception("Town crossing");
        _Input(new InputEventJoypadButton { ButtonIndex = JoyButton.Back, Pressed = true });
        _PhysicsProcess(1.0 / 60);
        if (run.Village != null) throw new Exception("Map switch");
        CheckCombatInput();
        foreach (var button in new[] { JoyButton.A, JoyButton.Y })
            _Input(new InputEventJoypadButton { ButtonIndex = button, Pressed = true });
        if (!interact || !restart || paused) throw new Exception("Xbox buttons");
        _PhysicsProcess(1.0 / 60);
        void Walk(int dir, int count)
        {
            for (int i = 0; i < count; i++) run.Step(new V(dir, 0), false, 1f / 60);
            camera = Math.Clamp(run.Feet.X - 355, 0, 120);
            Render();
        }
        void A()
        {
            _Input(new InputEventJoypadButton { ButtonIndex = JoyButton.A, Pressed = true });
            _PhysicsProcess(1.0 / 60);
        }
        Walk(-1, 52); A(); Walk(1, 450); A(); Walk(1, 110);
        if (!run.Won) throw new Exception("Route");
        GD.Print("PASS Xbox button events, loaded strips, street route, flag");
        _Input(new InputEventJoypadButton { ButtonIndex = JoyButton.Back, Pressed = true });
        _PhysicsProcess(1.0 / 60);
        gear = new Inventory();
        gear.Equip(1);
        Trigger(JoyAxis.TriggerLeft, 1);
        _PhysicsProcess(1.0 / 60);
        if (!run.Guarding(gear)) throw new Exception("LT guard");
        if (run.Fight == null || camera != 0 || cameraY != 0) throw new Exception("Vault entry");
        string proof = OS.GetEnvironment("LANTERN_VAULT");
        for (int i = 0; i < 2400 && !run.Fight.Cleared; i++)
        {
            var target = System.Linq.Enumerable.MinBy(run.Fight.Foes, c => c.Life == 0 ? float.MaxValue : V.DistanceSquared(run.Feet, c.Enemy));
            var delta = target.Enemy - run.Feet;
            bool danger = Array.Exists(run.Fight.Foes, c => c.Life > 0 && c.Attack > Encounter.Recovery && c.Attack < Encounter.Recovery + .38f);
            // Drop guard to turn toward the next target before raising it again.
            run.GuardHeld = Encounter.InArc(delta, run.Facing, .84f);
            if (!danger && delta.Length() <= 35 && run.SwingTime <= 0)
            {
                Trigger(JoyAxis.TriggerRight, 1);
                Trigger(JoyAxis.TriggerRight, 0);
            }
            run.Step(!run.GuardHeld || delta.Length() > 28 ? V.Normalize(delta) : V.Zero, false, 1f / 60, gear);
            if (run.Hearts == 0) throw new Exception($"Vault defeat at {i}");
            if (proof != "" && i % 3 == 0)
            {
                Render();
                frame.SavePng(System.IO.Path.Combine(proof, $"pack{i}.png"));
            }
        }
        Render();
        if (!run.Fight.Cleared || run.Hearts == 0) throw new Exception("Vault clear");
        GD.Print($"PASS all three crabs defeated in {run.Clock:F1}s");
        if (proof != "")
        {
            frame.SavePng(System.IO.Path.Combine(proof, "vaultClear.png"));
            CaptureDuel(proof, false);
            CaptureDuel(proof, true);
            CaptureSouthwest(proof);
            CaptureStance(proof);
            CaptureGuards(proof);
        }
        _Input(new InputEventJoypadButton { ButtonIndex = JoyButton.Y, Pressed = true });
        _PhysicsProcess(1.0 / 60);
        if (run.Fight?.Foes[0].Life != Encounter.BossLife || run.Hearts != StreetRun.MaxHearts) throw new Exception("Vault retry");
        _Input(new InputEventJoypadButton { ButtonIndex = JoyButton.Back, Pressed = true });
        _PhysicsProcess(1.0 / 60);
        if (run.Fight?.Gallery != true) throw new Exception("Gallery entry");
        gear = new Inventory();
        gear.Equip(1);
        run.Fight.FlightSeed = 14; // Repeatable upper-lane capture.
        int last = 0;
        for (int i = 0; i < 1200 && !run.Fight.Cleared; i++)
        {
            // Track the shooter with the right stick and close the gap between shots.
            var delta = run.Fight.Foes[0].Enemy - run.Feet;
            run.GuardHeld = guardDown;
            run.AimGuard(V.Normalize(delta), gear);
            var walk = run.Fight.Shot == null && delta.Length() > 78 ? V.Normalize(delta) : V.Zero;
            run.Step(walk, false, 1f / 60, gear);
            Render();
            if (proof != "" && i % 3 == 0) frame.SavePng(System.IO.Path.Combine(proof, $"wing{i}.png"));
            last = i;
        }
        if (!run.Fight.Cleared || run.Hearts != 3) throw new Exception("Reflection clear");
        if (proof != "") frame.SavePng(System.IO.Path.Combine(proof, "wingClear.png"));
        GD.Print($"PASS Gallery shield-only clear at frame {last}");
        _Input(new InputEventJoypadButton { ButtonIndex = JoyButton.Y, Pressed = true });
        _PhysicsProcess(1.0 / 60);
        if (run.Fight?.Gallery != true || run.Fight.Cleared) throw new Exception("Gallery retry");
        _Input(new InputEventJoypadButton { ButtonIndex = JoyButton.Back, Pressed = true });
        _PhysicsProcess(1.0 / 60);
        if (run.Village == null) throw new Exception("Town return");
        GD.Print("PASS Xbox View enters fixed vault, RT defeats Mudbell");
        GetTree().Quit();
    }
}
