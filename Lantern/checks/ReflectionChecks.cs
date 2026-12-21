using System;
using System.IO;
using System.Numerics;

static class ReflectionChecks
{
    const float Dt = 1f / 60;
    static void Check(bool ok, string label)
    {
        if (!ok) throw new Exception("Reflection: " + label);
    }

    static Vector2 Aim(int facing) => new(MathF.Cos(facing * MathF.PI / 4), MathF.Sin(facing * MathF.PI / 4));

    static void CheckFlight()
    {
        var room = StreetRun.Gallery();
        var gear = new Inventory();
        gear.Equip(1);
        var wing = room.Fight.Foes[0];
        var start = wing.Enemy;
        int still = 0;
        for (int i = 0; i < 180 && room.Fight.Shot == null; i++)
        {
            var previous = wing.Enemy;
            room.Step(Vector2.Zero, false, Dt, gear);
            still = wing.Enemy == previous ? still + 1 : 0;
        }
        Check(room.Fight.Shot != null && Vector2.Distance(start, wing.Enemy) > 30, "moves before firing");
        Check(MathF.Abs(still * Dt - Encounter.PauseSeconds) <= Dt, "pre-shot pause");
        var launch = wing.Enemy;
        var shotDirection = room.Fight.Shot.Direction;
        for (int i = 0; i < 30; i++) room.Step(Vector2.Zero, false, Dt, gear);
        Check(Vector2.Distance(wing.Enemy, launch) > 10 &&
            Vector2.Dot(Vector2.Normalize(wing.Enemy - launch), shotDirection) > .9999f, "glides along shot");
        for (int i = 0; i < 300 && wing.Enemy.Y > launch.Y - 10; i++)
            room.Step(Vector2.Zero, false, Dt, gear);
        Check(wing.Enemy.Y <= launch.Y - 10, "changes lane after return");

        string file = Path.GetTempFileName();
        try
        {
            SaveGame.Write(file, new(room, gear, false, 0, 0));
            var saved = SaveGame.Read(file);
            for (int i = 0; i < 120; i++)
            {
                room.Step(Vector2.Zero, false, Dt, gear);
                saved.Run.Step(Vector2.Zero, false, Dt, saved.Gear);
                Check(wing.Enemy == saved.Run.Fight.Foes[0].Enemy &&
                    room.Fight.Shot?.Position == saved.Run.Fight.Shot?.Position, "resume flight");
            }
        }
        finally { File.Delete(file); }
        Console.WriteLine("PASS Gloamwing flight, pause, firing line, lane change and exact resume");
    }

    public static void Run()
    {
        CheckFlight();
        foreach (int slot in new[] { 1, 2 })
        {
            var gear = new Inventory();
            gear.Equip(slot);
            float damage = slot == 1 ? 3 : 2;
            for (int facing = 0; facing < 8; facing++)
                for (int offset = -1; offset <= 1; offset++)
                {
                    var hero = StreetRun.Gallery();
                    var direction = Aim(facing + offset);
                    hero.Fight.Shot = new Bolt { Position = hero.Feet + direction * 15, Direction = -direction };
                    hero.Step(Aim(facing), false, Dt, gear);
                    var shot = hero.Fight.Shot;
                    Check(hero.Hearts == 3 && shot?.ReturnDamage == damage &&
                        Vector2.Distance(shot.Direction, Aim(facing)) < .00001f, $"aim {facing}, offset {offset}");
                }
            var room = StreetRun.Gallery();
            for (int i = 0; i < 180; i++) room.Step(Vector2.Zero, false, Dt, gear);
            Check(room.Fight.Shot?.Reflected == true, "actual launch");
            string file = Path.GetTempFileName();
            try
            {
                gear.Equip(slot == 1 ? 2 : 1);
                SaveGame.Write(file, new(room, gear, false, 0, 0));
                var saved = SaveGame.Read(file);
                Check(saved.Run.Fight.Gallery && saved.Run.Fight.Shot.Position == room.Fight.Shot.Position, "mid-flight resume");
                for (int i = 0; i < 100; i++) saved.Run.Step(Vector2.Zero, false, Dt, saved.Gear);
                Check(saved.Run.Fight.Foes[0].Life == 6 - damage && saved.Run.Hearts == 3, "locked return damage");
            }
            finally { File.Delete(file); }

            var vault = StreetRun.Dungeon();
            for (int index = 0; index < 2; index++)
            {
                var target = vault.Fight.Foes[index];
                var start = target.Enemy;
                var bolt = new Bolt { Position = start - new Vector2(17, 0), Direction = Vector2.UnitX, ReturnDamage = damage };
                vault.Fight.Shot = bolt;
                bolt.Advance(vault.Fight, vault, gear, Dt);
                float expected = index == 0 ? 12 - damage * .5f : 3 - damage;
                Check(target.Life == expected && target.Enemy.X - start.X == (index == 0 ? 6 : 12), "resistance");
            }
        }
        var oak = new Inventory();
        oak.Equip(1);
        var miss = StreetRun.Gallery();
        for (int i = 0; i < 240; i++) miss.Step(i == 150 ? Aim(7) : Vector2.Zero, false, Dt, oak);
        Check(miss.Fight.Shot == null && miss.Hearts == 3 && miss.Fight.Foes[0].Life == 6, "angled return misses");
        var unguarded = StreetRun.Gallery();
        var empty = new Inventory();
        for (int i = 0; i < 180; i++) unguarded.Step(Vector2.Zero, false, Dt, empty);
        Check(unguarded.Hearts == 2 && unguarded.Fight.Shot == null, "unblocked shot");
        Console.WriteLine("PASS eight reflection directions, guard edges, miss, damage, recoil and saved returns");
    }
}
