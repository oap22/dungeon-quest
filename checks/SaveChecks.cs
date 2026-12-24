using System;
using System.IO;
using System.Numerics;

public static class SaveChecks
{
    public static void Run()
    {
        string dir = Path.Combine(Path.GetTempPath(), "dq-save-check-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        try
        {
            string file = Path.Combine(dir, "slot.json");
            var run = new StreetRun(new Town(83)) { Rate = 1.4f };
            for (int i = 0; i < 170; i++) run.Step(i % 60 < 35 ? Vector2.UnitX : Vector2.UnitY, i % 47 == 0, 1f / 60);
            run.ChangeHealth(-1);
            var bag = new Inventory();
            Require(bag.Equip(0), "equip axe");
            run.Swing(bag);
            SaveGame.Write(file, new(run, bag, true, 321.5f, 14));
            var (loaded, inventory, rain, camera, cameraY) = SaveGame.Read(file);
            Require(loaded.SwingTime == StreetRun.AxeSeconds && loaded.SwingFacing == run.Facing, "mid-swing save");
            Require(loaded.Hearts == 2, "health round trip");
            var oldSave = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(file));
            oldSave["Gear"]["Slots"][1]=null;
            oldSave["Gear"]["Slots"][21]="shield";
            File.WriteAllText(file,oldSave.ToJsonString());
            var oldAxe=SaveGame.Read(file);
            Require(oldAxe.Gear.Item(20)=="axe" && oldAxe.Gear.Item(1)=="shield" &&
                oldAxe.Gear.Item(21)=="" && File.ReadAllText(file)==oldSave.ToJsonString(),"legacy axe and shield");
            oldSave["Hero"].AsObject().Remove("Hearts");
            oldSave["Hero"].AsObject().Remove("KeeperSpeaking");
            File.WriteAllText(file, oldSave.ToJsonString());
            Require(SaveGame.Read(file).Run.Hearts == StreetRun.StartHearts, "older saves start healthy");
            Require(inventory.Item(20) == "axe" && rain && camera == 321.5f && cameraY == 14, "metadata round trip");
            Require(loaded.Feet == run.Feet && loaded.Facing == run.Facing && loaded.Clock == run.Clock && loaded.Travel == run.Travel && loaded.Rate == run.Rate, "player round trip");
            for (int i = 0; i < 600; i++)
            {
                Vector2 input = i % 90 < 55 ? Vector2.UnitX : i % 90 < 70 ? Vector2.UnitY : Vector2.Zero;
                bool use = i % 101 == 0;
                run.Step(input, use, 1f / 60); loaded.Step(input, use, 1f / 60);
                Require(run.Feet == loaded.Feet && run.Clock == loaded.Clock, "player deterministic continuation");
                for (int p = 0; p < run.Village!.People.Length; p++) Require(run.Village.People[p].Feet == loaded.Village!.People[p].Feet && run.Village.People[p].Goal == loaded.Village.People[p].Goal, "resident deterministic continuation");
            }
            var street = new StreetRun();
            for (int i = 0; i < 52; i++) street.Step(-Vector2.UnitX, false, 1f / 60);
            street.Step(Vector2.Zero, true, 1f / 60);
            SaveGame.Write(file, new(street, bag, false, 0, 0));
            var resumed = SaveGame.Read(file);
            Require(resumed.Run.HasKey && resumed.Run.Village == null && !resumed.Rain, "V5 key and weather");
            var previous = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(file));
            previous["Version"] = 2;
            previous["Hero"]["Hearts"] = 2;
            File.WriteAllText(file, previous.ToJsonString());
            Require(SaveGame.Read(file).Run.Hearts == 2, "version two whole hearts");
            var legacy = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(file));
            legacy["Version"] = 1;
            legacy["Hero"]["HasKey"] = false;
            legacy["Hero"]["Feet"] = System.Text.Json.Nodes.JsonNode.Parse("""{"X":124,"Y":153}""");
            legacy["Hero"]["Fight"] = System.Text.Json.Nodes.JsonNode.Parse("""{"Enemy":{"X":166,"Y":153},"Life":2,"Attack":0.75,"Facing":4,"HitThisSwing":true}""");
            File.WriteAllText(file, legacy.ToJsonString());
            var original = SaveGame.Read(file).Run.Fight;
            Require(original.Foes.Length == 1 && original.Foes[0].Life == 2 && original.Foes[0].Attack == .75f && original.Foes[0].HitThisSwing, "original solo vault");
            File.WriteAllText(file, "{bad json");
            bool rejected = false; try { SaveGame.Read(file); } catch (InvalidDataException) { rejected = true; }
            Require(rejected, "malformed save rejection");
            Console.WriteLine("Versioned save round trip, exact town continuation and malformed input passed.");
        }
        finally { Directory.Delete(dir, true); }
    }
    static void Require(bool condition, string check) { if (!condition) throw new Exception("Save check failed: " + check); }
}
