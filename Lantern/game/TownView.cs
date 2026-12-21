using Godot;
using System;
using System.Collections.Generic;
using V = System.Numerics.Vector2;

public partial class Street
{
    Image townDay, townRain;
    readonly Dictionary<string, Image> props = new(), wetProps = new();
    readonly Image[] locals = new Image[17];
    readonly List<(float depth, int id)> order = new();
    float cameraY;
    bool switchMap;
    string TownArt(string name) => "town/" + name;
    void LoadTown()
    {
        townDay = LoadArt(TownArt("ground"));
        if (townDay.GetSize() != new Vector2I(Town.Width, Town.Height)) throw new Exception("Street size");
        townRain = Dim(townDay);
        string[] rows = { "north-west", "north-east", "shops", "middle-east", "south-west", "south-east" };
        for (int i = 0; i < rows.Length; i++)
        {
            var panel = i == 2 ? backdrop : LoadArt(TownArt(rows[i]));
            int width = i % 2 == 0 ? 480 : 320;
            if (panel.GetWidth() != width || panel.GetHeight() < 180) throw new Exception(rows[i]);
            var origin = new Vector2I(i % 2 == 0 ? 80 : 720, i / 2 * 300);
            var crop = new Rect2I(0, 0, width, 180);
            townDay.BlitRect(panel, crop, origin);
            townRain.BlitRect(i == 2 ? storm : Dim(panel), crop, origin);
        }
        foreach (var prop in Town.Props)
            if (!props.ContainsKey(prop.Art))
            {
                props[prop.Art] = LoadArt(TownArt(prop.Art));
                wetProps[prop.Art] = Dim(props[prop.Art]);
            }
        for (int i = 1; i < locals.Length; i++)
        {
            locals[i] = LoadArt(TownArt(i.ToString("00")));
            if (locals[i].GetSize() != new Vector2I(576, 648)) throw new Exception($"Resident {i} layout");
        }
    }
    static Image Dim(Image original)
    {
        byte[] rgba = original.GetData();
        for (int k = 0; k < rgba.Length; k += 4)
        {
            if (rgba[k] > 155 && rgba[k] > rgba[k + 2] + 35) continue;
            rgba[k] = (byte)(rgba[k] * .64);
            rgba[k + 1] = (byte)(rgba[k + 1] * .72);
            rgba[k + 2] = (byte)(rgba[k + 2] * .86 + 3);
        }
        return Image.CreateFromData(original.GetWidth(), original.GetHeight(), false, Image.Format.Rgba8, rgba);
    }
    void Follow(float blend)
    {
        if (run.Fight != null) { camera = cameraY = 0; return; }
        bool town = run.Village != null;
        float x = town ? Math.Clamp(run.Feet.X - 240, 0, Town.Width - 480) : Math.Clamp(run.Feet.X - 355, 0, 120);
        float y = town ? Math.Clamp(run.Feet.Y - 200, 0, Town.Height - 270) : 0;
        // Keep small corrections inside a quiet area. Jump directly on map changes.
        float Track(float current, float target)
        {
            if (blend == 1) return target;
            float error = target - current;
            return current + (error - Math.Clamp(error, -3f, 3f)) * blend;
        }
        camera = Track(camera, x);
        cameraY = Track(cameraY, y);
    }
    void SaveOverview()
    {
        using var map = Image.CreateEmpty(Town.Width, Town.Height, false, Image.Format.Rgba8);
        foreach (int y in new[] { 0, 270, 540, Town.Height - 270 })
            foreach (int x in new[] { 0, 480, Town.Width - 480 })
            {
                camera = x;
                cameraY = y;
                RenderTown(x);
                map.BlitRect(frame, new Rect2I(0, 0, 480, 270), new Vector2I(x, y));
            }
        Follow(1);
        if (map.SavePng($"{capture}/Town.png") != Error.Ok) throw new Exception("Town overview");
    }
    // Draw before nearer actors so water stays behind passers-by.
    void Water(Vector2I origin)
    {
        var glint = Color.FromHtml(rain ? "76a2b4" : "abd3dc");
        void Pixel(int x, int y)
        {
            var p = origin + new Vector2I(x, y);
            if ((uint)p.X < 480 && (uint)p.Y < 270) frame.SetPixel(p.X, p.Y, glint);
        }
        for (int side = 0; side < 2; side++)
        {
            int age = ((int)(run.Clock * 12) + side * 4) % 12;
            int x = side == 0 ? 27 : 53;
            int y = side == 0 ? 37 : 38;
            int drop = age * age / 12;
            Pixel(x, y - 11 + drop);
            Pixel(x, y - 10 + drop);
            int radius = 1 + age / 3;
            Pixel(x - radius, y + 1);
            Pixel(x + radius, y + 1);
            if (age < 6) Pixel(x, y + 2);
        }
    }
    void RenderTown(int offset)
    {
        int top = (int)Math.Round(cameraY);
        frame.BlitRect(rain ? townRain : townDay, new Rect2I(offset, top, 480, 270), Vector2I.Zero);
        order.Clear();
        var people = run.Village.People;
        order.Add((run.Feet.Y, -1));
        for (int i = 0; i < people.Length; i++) order.Add((people[i].Feet.Y, i));
        for (int i = 0; i < Town.Props.Length; i++) order.Add((Town.Props[i].Y, people.Length + i));
        order.Sort();
        foreach (var (depth, id) in order)
        {
            if (depth < top - 5 || depth > top + 360) continue;
            if (id < 0)
            {
                DrawHero();
            }
            else if (id == 0)
            {
                Actor(keeper, (int)(run.Clock * 12) % 48, people[0].Feet);
            }
            else if (id < people.Length)
            {
                var resident = people[id];
                float stride = id is >= 8 and <= 11 ? 15f : 20f;
                float idleFps = 2.4f + (id * 7 % 9) * .17f;
                int pose = resident.Walking ? 12 + (int)(resident.Distance * 24 / stride) % 24
                                          : ((int)(run.Clock * idleFps) + id) % 12;
                Actor(locals[id], pose % 12, resident.Feet, resident.Facing * 3 + pose / 12);
            }
            else
            {
                var item = Town.Props[id - people.Length];
                var art = (rain ? wetProps : props)[item.Art];
                var point = new Vector2I(item.X - offset - art.GetWidth() / 2, item.Y - top - art.GetHeight());
                frame.BlendRect(art, new Rect2I(Vector2I.Zero, art.GetSize()), point);
                if (item.Art == "fountain") Water(point);
            }
        }
    }
    readonly Outfit outfit = new();
    void DrawHero()
    {
        bool striking = run.SwingTime > 0 && gear.Item(Inventory.WeaponSlot) != "";
        int d = striking ? run.SwingFacing : run.Facing;
        int pose = run.Moving ? (int)Math.Round(run.Travel / 1.5f) % 24 : (int)(run.Clock * 12) % 48;
        var source = run.Moving ? jog[d] : idle[d];
        int brace = striking || gear.Item(Inventory.ShieldSlot) == "" ? 0 : Mathf.RoundToInt(run.BraceAmount * 3);
        var strip = outfit.Strip(source, gear, d, run.Moving, brace);
        if (run.Moving && brace > 0 && run.TravelDirection != d)
        {
            strip = outfit.GuardStep(jog, d, run.TravelDirection, pose, brace);
            pose = 0;
        }
        if (striking)
        {
            float progress = run.SwingProgress;
            if (run.Moving)
            {
                strip = outfit.Strike(idle, jog, d, true, pose, progress);
                pose = 0;
            }
            else
            {
                strip = outfit.AttackStrip(idle, jog, d);
                pose = Mathf.RoundToInt(progress * 23);
            }
        }
        if (run.Fight?.Impact > 0 && run.Hearts > 0)
        {
            // Tint a single copied cell so cached gear and the ground never flash.
            using var cell = strip.GetRegion(new Rect2I(pose * Outfit.Width, 0, Outfit.Width, 54));
            float remaining = run.Fight.Impact / Encounter.ProtectionSeconds;
            float pulse = .34f + .16f * Mathf.Cos(remaining * 4 * Mathf.Pi);
            var light = Color.FromHtml(run.Fight.Blocked ? "ceefff" : "ffdfbc");
            for (int y = 0; y < 54; y++)
                for (int x = 0; x < Outfit.Width; x++)
                {
                    var pixel = cell.GetPixel(x, y);
                    if (pixel.A == 0) continue;
                    light.A = pixel.A;
                    cell.SetPixel(x, y, pixel.Lerp(light, pulse));
                }
            Actor(cell, 0, run.Feet, width: Outfit.Width);
        }
        else Actor(strip, pose, run.Feet, width: Outfit.Width);
    }
}
