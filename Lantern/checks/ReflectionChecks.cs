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

    static StreetRun GuardedGallery()
    {
        var room = StreetRun.Gallery();
        room.GuardHeld = true;
        return room;
    }

    static void CheckFlight()
    {
        var room = GuardedGallery();
        var gear = new Inventory();
        gear.Equip(1);
        room.Fight.FlightSeed = 14;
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
            saved.Run.GuardHeld = true;
            for (int i = 0; i < 120; i++)
            {
                room.Step(Vector2.Zero, false, Dt, gear);
                saved.Run.Step(Vector2.Zero, false, Dt, saved.Gear);
                Check(wing.Enemy == saved.Run.Fight.Foes[0].Enemy &&
                    room.Fight.Shot?.Position == saved.Run.Fight.Shot?.Position &&
                    room.Fight.FlightSeed == saved.Run.Fight.FlightSeed &&
                    room.Fight.FlightTarget == saved.Run.Fight.FlightTarget, "resume flight");
            }
        }
        finally { File.Delete(file); }
        Console.WriteLine("PASS Gloamwing flight, pause, firing line, lane change and exact resume");
    }

    static void CheckRoutes()
    {
        var gear = new Inventory();
        gear.Equip(1);
        var targets = new System.Collections.Generic.HashSet<int>();
        int pauses = 0, moving = 0, drifts = 0;
        for (int seed = 0; seed < 64; seed++)
        {
            var room = GuardedGallery();
            var fight = room.Fight;
            fight.FlightSeed = seed;
            var wing = fight.Foes[0];
            for (int i = 0; i < 200 && fight.Shot?.Reflected != true; i++)
                room.Step(Vector2.Zero, false, Dt, gear);
            Check(fight.Shot?.Reflected == true, "opening reflection");
            var atBlock = wing.Enemy;
            for (int i = 0; i < 10; i++) room.Step(Vector2.Zero, false, Dt, gear);
            Check(wing.Enemy.X < atBlock.X - 3, "keeps flying during return");
            targets.Add(fight.FlightTarget);
            bool hover = fight.PauseToAim;
            int still = 0;
            for (int i = 0; i < 300 && fight.Shot?.Reflected != false; i++)
            {
                var before = wing.Enemy;
                room.Step(Vector2.Zero, false, Dt, gear);
                still = before == wing.Enemy ? still + 1 : 0;
            }
            Check(fight.Shot?.Reflected == false, "second launch");
            if (hover) { Check(still > 20, "occasional hover"); pauses++; }
            else
            {
                Check(still <= 1, "aim in motion");
                moving++;
                if (Vector2.Dot(fight.Glide, fight.Shot.Direction) < .99f)
                    drifts++;
            }
        }
        Check(targets.Count == 4 && !targets.Contains(0) && pauses > 0 && moving > pauses && drifts > 0, "route diversity");
        Console.WriteLine($"PASS 64 routes: {moving} moving casts, {pauses} pauses, {drifts} drifting shots");
    }

    static void CheckGuardAim()
    {
        var gear = new Inventory();
        var hero = StreetRun.Gallery();
        hero.GuardHeld = true;
        hero.AimGuard(Aim(4), gear);
        Check(hero.Facing == 0, "no shield");
        gear.Equip(1);
        hero.GuardHeld = false;
        hero.AimGuard(Aim(4), gear);
        Check(hero.Facing == 0, "unbraced");
        hero.GuardHeld = true;
        hero.AimGuard(Aim(4) * .3f, gear);
        hero.AimGuard(new Vector2(1, .45f), gear);
        Check(hero.Facing == 0, "dead zone and octant jitter");
        for (int i = 0; i < 16; i++)
        {
            hero.AimGuard(i < 8 ? Aim(2) : Aim(3), gear);
            hero.Step(Vector2.UnitX, false, Dt, gear);
        }
        Check(hero.Facing == 3 && hero.Feet.X > Encounter.Entrance.X && hero.Feet.Y == Encounter.Entrance.Y,
            "retarget without changing travel");
        hero.Swing(gear);
        hero.AimGuard(Aim(6), gear);
        Check(hero.SwingFacing == 3 && !hero.Guarding(gear), "committed swing");
        for (int i = 0; i < 20; i++) hero.Step(Vector2.Zero, false, Dt, gear);
        Check(hero.Facing == 6 && hero.Guarding(gear), "recover facing new aim");
        Console.WriteLine("PASS guard aim, drift rejection, strafe and swing recovery");
    }

    static void CheckReturnCount(int slot, int expected)
    {
        var gear = new Inventory();
        gear.Equip(slot);
        var room = GuardedGallery();
        room.Fight.FlightSeed = 14;
        var wing = room.Fight.Foes[0];
        int hits = 0;
        for (int i = 0; i < 1800 && !room.Fight.Cleared; i++)
        {
            var delta = wing.Enemy - room.Feet;
            room.AimGuard(Vector2.Normalize(delta), gear);
            var walk = room.Fight.Shot == null && delta.Length() > 78 ? Vector2.Normalize(delta) : Vector2.Zero;
            float before = wing.Life;
            room.Step(walk, false, Dt, gear);
            if (wing.Life < before) hits++;
        }
        Check(room.Fight.Cleared && hits == expected && room.Hearts == 3, "shield-only clear");
        Console.WriteLine($"PASS {Inventory.Name(gear.Item(Inventory.ShieldSlot))}: {hits} returns");
    }

    public static void Run()
    {
        CheckGuardAim();
        CheckReturnCount(1, 4);
        CheckReturnCount(2, 6);
        CheckRoutes();
        CheckFlight();
        foreach (int slot in new[] { 1, 2 })
        {
            var gear = new Inventory();
            gear.Equip(slot);
            float damage = slot == 1 ? 1.5f : 1;
            for (int facing = 0; facing < 8; facing++)
                for (int offset = -1; offset <= 1; offset++)
                {
                    var hero = StreetRun.Gallery();
                    hero.GuardHeld = true;
                    hero.AimGuard(Aim(facing), gear);
                    hero.AimGuard(Vector2.Zero, gear);
                    var direction = Aim(facing + offset);
                    hero.Fight.Shot = new Bolt { Position = hero.Feet + direction * 15, Direction = -direction };
                    hero.Step(-Aim(facing), false, Dt, gear);
                    var shot = hero.Fight.Shot;
                    Check(hero.Hearts == 3 && shot?.ReturnDamage == damage &&
                        Vector2.Distance(shot.Direction, Aim(facing)) < .00001f, $"aim {facing}, offset {offset}");
                }
            var room = GuardedGallery();
            for (int i = 0; i < 180; i++) room.Step(Vector2.Zero, false, Dt, gear);
            Check(room.Fight.Shot?.Reflected == true, "actual launch");
            string file = Path.GetTempFileName();
            try
            {
                gear.Equip(slot == 1 ? 2 : 1);
                SaveGame.Write(file, new(room, gear, false, 0, 0));
                var saved = SaveGame.Read(file);
                saved.Run.GuardHeld = true;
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
        var miss = GuardedGallery();
        // Observe just the first return. A fast next lane may already fire by frame 240.
        for (int i = 0; i < 170; i++)
        {
            miss.GuardHeld = i != 150;
            miss.Step(i == 150 ? Aim(7) : Vector2.Zero, false, Dt, oak);
        }
        Check(miss.Fight.Shot?.Reflected == true, "angled return launched");
        for (int i = 0; i < 70 && miss.Fight.Shot != null; i++) miss.Step(Vector2.Zero, false, Dt, oak);
        Check(miss.Fight.Shot == null && miss.Hearts == 3 && miss.Fight.Foes[0].Life == 6, "angled return misses");
        var lowered = StreetRun.Gallery();
        for (int i = 0; i < 180; i++) lowered.Step(Vector2.Zero, false, Dt, oak);
        Check(lowered.Hearts == 2 && !lowered.Fight.Blocked, "equipped shield requires guard");
        var unguarded = GuardedGallery();
        var empty = new Inventory();
        for (int i = 0; i < 180; i++) unguarded.Step(Vector2.Zero, false, Dt, empty);
        Check(unguarded.Hearts == 2 && unguarded.Fight.Shot == null, "unblocked shot");
        Console.WriteLine("PASS eight reflection directions, guard edges, miss, damage, recoil and saved returns");
    }
}
