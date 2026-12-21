using System;
using System.Numerics;
using System.IO;

static class CombatChecks
{
    public static void Run()
    {
        const float dt = 1f / 60;
        var gear = new Inventory();
        var hero = StreetRun.Dungeon();
        void Tick(int ticks) { for (int i = 0; i < ticks; i++) hero.Step(Vector2.Zero, false, dt, gear); }
        void Check(bool value, string label) { if (!value) throw new Exception(label); }
        for (int i = 0; i < 8; i++)
        {
            hero = StreetRun.Dungeon();
            var aim = new Vector2(MathF.Cos(i * MathF.PI / 4), MathF.Sin(i * MathF.PI / 4));
            hero.Step(aim, false, dt, gear);
            hero.Fight.Enemy = hero.Feet + aim * 29;
            hero.Swing(gear);
            Tick(6); Check(hero.Fight.Life == 3, "early hit");
            Tick(6); Check(hero.Fight.Life == 2, "directional contact");
            Tick(13); Check(hero.Fight.Life == 2, "repeat hit");
        }
        hero = StreetRun.Dungeon();
        Tick(300); Check(hero.Hearts == 2, "first claw");
        Tick(180); Check(hero.Hearts == 0, "defeat");
        Tick(100); Check(hero.Hearts == 3 && hero.Feet == Encounter.Entrance, "respawn");
        gear.Equip(1);
        hero = StreetRun.Dungeon();
        Tick(300); Check(hero.Hearts == 3 && hero.Feet.X < 124, "shield push");
        Check(Encounter.InArc(new(1, -1), 6, .7071067f) && !Encounter.InArc(new(1.01f, -1), 6, .7071067f), "shield edge");
        hero = StreetRun.Dungeon();
        hero.Fight.Enemy = hero.Feet + new Vector2(26, 0);
        Tick(31);
        hero.Swing(gear);
        Tick(12);
        Check(hero.Hearts == 2 && hero.Fight.Life == 3, "late swing pushed out of reach");
        hero = StreetRun.Dungeon();
        hero.Fight.Enemy = hero.Feet + new Vector2(26, 0);
        Tick(24);
        hero.Swing(gear);
        Tick(15);
        Check(hero.Hearts == 2 && hero.Fight.Life == 2, "attack opens guard");
        string file = Path.GetTempFileName();
        try
        {
            SaveGame.Write(file, new(hero, gear, true, 0, 0));
            hero = SaveGame.Read(file).Run;
            Tick(10);
            Check(hero.Fight.Life == 2 && hero.Hearts == 2 && hero.Fight.Attack > 0, "resume hit");
        }
        finally { File.Delete(file); }
        foreach (bool axe in new[] { false, true })
        {
            hero = StreetRun.Dungeon();
            gear = new Inventory();
            if (axe) gear.Equip(0);
            hero.Fight.Enemy = hero.Feet + new Vector2(30, 0);
            hero.Swing(gear);
            Tick(axe ? 14 : 6);
            Check(hero.Fight.Life == 3, "windup");
            Tick(1);
            Check(hero.Fight.Life == 2 && hero.Fight.HeavyHit == axe, "first active frame");
            Check(hero.Fight.Enemy.X - hero.Feet.X == (axe ? 46 : 36), "push distance");
            float remaining = hero.SwingTime;
            Tick(axe ? 5 : 2);
            Check(hero.SwingTime == remaining && hero.Fight.HitStop == 0, "contact hold");
            Tick(axe ? 12 : 5);
            hero.Swing(gear);
            Tick(6);
            Check(hero.SwingTime == hero.SwingDuration && !hero.Fight.HitThisSwing, "queued follow-up");
        }
        Console.WriteLine("PASS sword and axe windup, contact hold, push distance and early presses");
        Console.WriteLine("PASS eight melee directions, hit timing, guards, defeat, respawn and saved recovery");
    }
}
