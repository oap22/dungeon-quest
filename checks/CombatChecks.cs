using System;
using System.Numerics;
using System.IO;

static class CombatChecks
{
    static StreetRun Solo()
    {
        var hero = StreetRun.Dungeon();
        hero.GuardHeld = true;
        hero.Fight.Foes = new[] { new Foe { Enemy = new(353, 153), Life = 3 } };
        return hero;
    }

    public static void Run()
    {
        const float dt = 1f / 60;
        var gear = new Inventory();
        var hero = Solo();
        void Tick(int ticks) { for (int i = 0; i < ticks; i++) hero.Step(Vector2.Zero, false, dt, gear); }
        void Check(bool value, string label) { if (!value) throw new Exception(label); }
        gear.Slots[Inventory.WeaponSlot]="rusty-sword";
        gear.Slots[Inventory.ShieldSlot]="rusty-shield";
        hero.Fight.Foes[0].Enemy=hero.Feet+Vector2.UnitX*29;
        hero.Swing(gear);
        Tick(12);
        Check(hero.Fight.Foes[0].Life==2.5f,"rusty strike");
        hero=Solo();
        Check(hero.Fight.ResolveHit(hero,gear,Vector2.UnitX,Encounter.AttackKind.Melee,1)
            && hero.Hearts==2.5f,"rusty shield chip damage");
        hero=Solo();
        var bolt=new Bolt { Position=hero.Feet+Vector2.UnitX*15, Direction=-Vector2.UnitX };
        bolt.Advance(hero.Fight,hero,gear,dt);
        Check(bolt.ReturnDamage==.5f && bolt.Valid() && hero.Hearts==3,"weak reflection");
        Console.WriteLine("PASS rusty loan damage, block and reflection");
        gear=new Inventory();
        for (int i = 0; i < 8; i++)
        {
            hero = Solo();
            var aim = new Vector2(MathF.Cos(i * MathF.PI / 4), MathF.Sin(i * MathF.PI / 4));
            hero.Step(aim, false, dt, gear);
            hero.Fight.Foes[0].Enemy = hero.Feet + aim * 29;
            hero.Swing(gear);
            Tick(6); Check(hero.Fight.Foes[0].Life == 3, "early hit");
            Tick(6); Check(hero.Fight.Foes[0].Life == 2, "directional contact");
            Tick(13); Check(hero.Fight.Foes[0].Life == 2, "repeat hit");
        }
        hero = Solo();
        Tick(300); Check(hero.Hearts == 2, "first claw");
        Tick(180); Check(hero.Hearts == 0, "defeat");
        Tick(100); Check(hero.Hearts == 3 && hero.Feet == Encounter.Entrance, "respawn");
        gear.Equip(1);
        for (int facing = 0; facing < 8; facing++)
        {
            var forward = new Vector2(MathF.Cos(facing * MathF.PI / 4), MathF.Sin(facing * MathF.PI / 4));
            var side = new Vector2(-forward.Y, forward.X);
            foreach (var move in new[] { -forward, side, -side })
            {
                hero = StreetRun.Gallery();
                hero.Step(forward, false, dt, gear);
                hero.Step(Vector2.Zero, false, dt, gear);
                hero.GuardHeld = true;
                var start = hero.Feet;
                for (int i = 0; i < 16; i++) hero.Step(move, false, dt, gear);
                Check(hero.Facing == facing && Vector2.Dot(hero.Feet - start, move) > 9, "guard strafe");
                hero.Swing(gear);
                for (int i = 0; i < 24; i++) hero.Step(move, false, dt, gear);
                Check(hero.SwingFacing == facing && hero.Facing == facing && hero.Guarding(gear), "guarded swing");
                hero.GuardHeld = false;
                for (int i = 0; i < 10; i++) hero.Step(move, false, dt, gear);
                Check(hero.Facing == hero.TravelDirection, "turn after release");
            }
        }
        Console.WriteLine("PASS backpedal, both strafes, attack and release in eight guard directions");
        float Travel(bool held, Inventory equipment)
        {
            var walker = new StreetRun();
            walker.GuardHeld = held;
            for (int i = 0; i < 30; i++) walker.Step(Vector2.UnitX, false, dt, equipment);
            return walker.Travel;
        }
        float normal = Travel(false, gear);
        Check(Math.Abs(Travel(true, gear) - normal * StreetRun.GuardSpeed) < .001f, "hunker pace");
        Check(Travel(true, new Inventory()) == normal, "no slowdown with empty shield slot");
        hero = StreetRun.Dungeon();
        hero.Fight.ResolveHit(hero, gear, Vector2.UnitX, Encounter.AttackKind.Melee, 1);
        Check(hero.Hearts == 2 && !hero.Fight.Blocked, "no passive melee guard");
        hero = Solo();
        Tick(300); Check(hero.Hearts == 2.875f && hero.Feet.X < 124, "shield push");
        Check(Encounter.InArc(new(1, -1), 6, .7071067f) && !Encounter.InArc(new(1.01f, -1), 6, .7071067f), "shield edge");
        hero = Solo();
        hero.Fight.Foes[0].Enemy = hero.Feet + new Vector2(26, 0);
        Tick(31);
        hero.Swing(gear);
        Tick(12);
        Check(hero.Hearts == 2 && hero.Fight.Foes[0].Life == 3, "late swing pushed out of reach");
        hero = Solo();
        hero.Fight.Foes[0].Enemy = hero.Feet + new Vector2(26, 0);
        Tick(24);
        hero.Swing(gear);
        Tick(15);
        Check(hero.Hearts == 2 && hero.Fight.Foes[0].Life == 2, "attack opens guard");
        string file = Path.GetTempFileName();
        try
        {
            SaveGame.Write(file, new(hero, gear, true, 0, 0));
            hero = SaveGame.Read(file).Run;
            Tick(10);
            Check(hero.Fight.Foes[0].Life == 2 && hero.Hearts == 2 && hero.Fight.Foes[0].Attack > 0, "resume hit");
        }
        finally { File.Delete(file); }
        foreach (bool axe in new[] { false, true })
        {
            hero = Solo();
            gear = new Inventory();
            if (axe) gear.Equip(0);
            hero.Fight.Foes[0].Enemy = hero.Feet + new Vector2(30, 0);
            hero.Swing(gear);
            Tick(axe ? 14 : 6);
            Check(hero.Fight.Foes[0].Life == 3, "windup");
            Tick(1);
            Check(hero.Fight.Foes[0].Life == (axe ? 1.25f : 2) && hero.Fight.Foes[0].HeavyHit == axe, "first active frame");
            Check(hero.Fight.Foes[0].Enemy.X - hero.Feet.X == (axe ? 30 + Encounter.ThrowReach : 36), "push distance");
            float remaining = hero.SwingTime;
            Tick(axe ? 5 : 2);
            Check(hero.SwingTime == remaining && hero.Fight.HitStop == 0, "contact hold");
            Tick(axe ? 12 : 5);
            hero.Swing(gear);
            Tick(6);
            Check(hero.SwingTime == hero.SwingDuration && !hero.Fight.Foes[0].HitThisSwing, "queued follow-up");
        }
        foreach (bool axe in new[] { false, true })
        {
            hero = StreetRun.Dungeon();
            hero.GuardHeld = true;
            gear = new Inventory();
            if (axe) gear.Equip(0);
            var group = hero.Fight.Foes;
            group[0].Enemy = hero.Feet + new Vector2(26, -16);
            group[1].Enemy = hero.Feet + new Vector2(26, 16);
            group[2].Enemy = hero.Feet - new Vector2(30, 0);
            hero.Swing(gear);
            Tick(25);
            Check(group[0].Life == (axe ? 10.25f : 11) && group[1].Life == (axe ? 1.25f : 2) && group[2].Life == 3, "one hit per target in arc");
            group[0].Life = 0;
            Check(!hero.Fight.Cleared, "minions must also fall");
        }
        foreach (var (slot, pixels) in new[] { (-1, 52), (2, 40), (1, 24) })
        {
            gear = new Inventory();
            if (slot >= 0) gear.Equip(slot);
            hero = StreetRun.Dungeon();
            hero.GuardHeld = true;
            void Strike(Foe c)
            {
                c.Enemy = hero.Feet + new Vector2(30, 0);
                c.Attack = Encounter.Recovery + dt / 2;
                c.Facing = 4;
            }
            var group = hero.Fight.Foes;
            Strike(group[0]); Strike(group[1]);
            Tick(1);
            float damage = slot < 0 ? 1 : slot == 2 ? .25f : .125f;
            float expected = 3 - damage;
            Check(hero.Hearts == expected && hero.Fight.Impact > 0, "simultaneous claws");
            Tick(5);
            string path = Path.GetTempFileName();
            try
            {
                SaveGame.Write(path, new(hero, gear, false, 0, 0));
                var loaded = SaveGame.Read(path).Run;
                Check(loaded.Fight.Foes.Length == 3 && loaded.Fight.PushTime == hero.Fight.PushTime &&
                    loaded.Fight.Impact == hero.Fight.Impact && loaded.Fight.Foes[1].Attack == group[1].Attack, "saved pack");
                hero = loaded;
                hero.GuardHeld = true;
            }
            finally { File.Delete(path); }
            Tick(10);
            Check(Math.Abs(Encounter.Entrance.X - hero.Feet.X - pixels) < .01f, "shield knockback");
            Strike(hero.Fight.Foes[2]); Tick(1);
            Check(hero.Hearts == expected && hero.Fight.PushTime == 0, "no chained impact");
            Tick(10);
            Strike(hero.Fight.Foes[0]); Tick(1);
            Check(hero.Fight.PushTime > 0 && hero.Hearts == expected - damage, "protection expires");
        }
        foreach (int slot in new[] { 1, 2 })
        {
            gear = new Inventory();
            gear.Equip(slot);
            hero = StreetRun.Dungeon();
            hero.GuardHeld = true;
            hero.Fight.ResolveHit(hero, gear, Vector2.UnitX, Encounter.AttackKind.Projectile, 2);
            Check(hero.Fight.Blocked && hero.Hearts == 3, "projectile immunity");
            hero = StreetRun.Dungeon();
            hero.GuardHeld = true;
            hero.Fight.ResolveHit(hero, gear, -Vector2.UnitX, Encounter.AttackKind.Projectile, 2);
            Check(!hero.Fight.Blocked && hero.Hearts == 1, "rear shot");
            hero = StreetRun.Dungeon();
            hero.GuardHeld = true;
            hero.Fight.ResolveHit(hero, gear, Vector2.UnitX, Encounter.AttackKind.Melee, 2);
            Check(hero.Hearts == (slot == 1 ? 2.75f : 2.5f), "proportional guard");
            hero = StreetRun.Dungeon();
            hero.GuardHeld = true;
            for (int i = 0; i < (slot == 1 ? 24 : 12); i++)
            {
                hero.Fight.Impact = 0;
                hero.Fight.ResolveHit(hero, gear, Vector2.UnitX, Encounter.AttackKind.Melee, 1);
            }
            Check(hero.Hearts == 0, "held guard eventually fails");
        }
        Console.WriteLine("PASS shield fractions, lethal chip damage and full frontal projectile blocks");
        Console.WriteLine("PASS multi-target swings, overlapping claws, recovery save and shield distances");
        Console.WriteLine("PASS sword and axe windup, contact hold, push distance and early presses");
        Console.WriteLine("PASS eight melee directions, hit timing, guards, defeat, respawn and saved recovery");
    }
}
