using System;
using System.IO;
using System.Numerics;
using System.Text.Json;

// Only changing the file schema requires a new version. Static town art,
// dialogue and speed profiles come from the current build on load.
public static class SaveGame
{
    const int CurrentVersion = 6;
    static readonly JsonSerializerOptions Options = new() { WriteIndented = true, IncludeFields = true };
    public sealed record Session(StreetRun Run, Inventory Gear, bool Rain, float Camera, float CameraY);
    internal sealed record Player(Vector2 Feet, int Facing, bool HasKey, bool Open, bool Won,
        bool Moving, float Travel, float Clock, float Rate, float Held, float MessageTime,
        float Heading, float PoseAngle, string Message, float Hearts = StreetRun.StartHearts, bool KeeperSpeaking = false,
        float SwingTime = 0, int SwingFacing = 0, Encounter Fight = null, float SwingDuration = .4f, bool Queued = false);
    sealed record Person(string Name, Vector2 Feet, Vector2 Goal, float Wait, float Distance, int Facing, bool Walking);
    sealed record Village(uint RandomState, int SpeakingIndex, float Conversation, Person[] People);
    sealed record Snapshot(int Version, Player Hero, Inventory Gear, bool Rain, float Camera, float CameraY, Village Town);

    static Village Capture(Town town)
    {
        if (town == null) return null;
        var people = Array.ConvertAll(town.People, p =>
            new Person(p.Name, p.Feet, p.Goal, p.Wait, p.Distance, p.Facing, p.Walking));
        return new Village(town.RandomState, town.SpeakingIndex, town.Conversation, people);
    }

    public static void Write(string path, Session session)
    {
        var snapshot = new Snapshot(CurrentVersion, session.Run.Capture(), session.Gear,
            session.Rain, session.Camera, session.CameraY, Capture(session.Run.Village));
        Validate(snapshot);
        string full = Path.GetFullPath(path);
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        // Keep the last complete slot until the new file is ready.
        string staging = full + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(staging, JsonSerializer.Serialize(snapshot, Options));
            File.Move(staging, full, true);
        }
        finally { if (File.Exists(staging)) File.Delete(staging); }
    }

    public static Session Read(string path)
    {
        Snapshot snapshot;
        try
        {
            var json = File.ReadAllText(path);
            snapshot = JsonSerializer.Deserialize<Snapshot>(json, Options);
            // Version one stored the only crab directly on the encounter.
            if (snapshot?.Version == 1)
            {
                if (snapshot.Hero?.Fight is Encounter fight)
                {
                    using var doc = JsonDocument.Parse(json);
                    var old = doc.RootElement.GetProperty("Hero").GetProperty("Fight");
                    fight.Foes = new[] { old.Deserialize<Foe>(Options) };
                }
                snapshot = snapshot with { Version = CurrentVersion };
            }
        }
        catch (JsonException e) { throw new InvalidDataException("Unreadable save.", e); }
        // Version two stored whole hearts, which read exactly as floats.
        if (snapshot?.Version is 2 or 3 or 4 or 5) snapshot = snapshot with { Version = CurrentVersion };
        // Earlier practice builds allowed an axe alongside a shield. Preserve
        // both and the active swing. Campaign gear is validated separately.
        if(snapshot?.Gear is Inventory gear && gear.Slots?.Length==Inventory.SlotCount &&
           gear.Item(Inventory.WeaponSlot)=="axe" && gear.Item(Inventory.ShieldSlot) is "shield" or "buckler"){
            int free=Array.FindIndex(gear.Slots,0,Inventory.BagSize,string.IsNullOrEmpty);
            if(free>=0){
                gear.Slots[free]=gear.Slots[Inventory.ShieldSlot];
                gear.Slots[Inventory.ShieldSlot]=null;
            }
        }
        Validate(snapshot);
        var town = RestoreTown(snapshot.Town);
        var run = new StreetRun(town);
        run.RestoreState(snapshot.Hero);
        if (!run.CanStand(run.Feet)) throw new InvalidDataException("Blocked player position.");
        return new Session(run, snapshot.Gear, snapshot.Rain, snapshot.Camera, snapshot.CameraY);
    }

    static Town RestoreTown(Village saved)
    {
        if (saved == null) return null;
        var town = new Town();
        if (saved.People?.Length != town.People.Length || saved.RandomState == 0 || !float.IsFinite(saved.Conversation))
            throw new InvalidDataException("Invalid town state.");
        town.RandomState = saved.RandomState;
        town.RestoreConversation(saved.SpeakingIndex, saved.Conversation);
        for (int i = 0; i < town.People.Length; i++)
        {
            var entry = saved.People[i];
            var person = town.People[i];
            if (entry == null || entry.Name != person.Name || entry.Facing is < 0 or > 3 || entry.Distance < 0 ||
                !Town.Street(entry.Goal) || !float.IsFinite(entry.Wait + entry.Distance + entry.Goal.X + entry.Goal.Y))
                throw new InvalidDataException("Invalid resident state.");
            person.Feet = entry.Feet;
            person.Goal = entry.Goal;
            person.Wait = entry.Wait;
            person.Distance = entry.Distance;
            person.Facing = entry.Facing;
            person.Walking = entry.Walking;
        }
        foreach (var person in town.People)
            if (!town.Clear(person.Feet, person)) throw new InvalidDataException("Blocked resident position.");
        return town;
    }

    static void Validate(Snapshot data)
    {
        if (data == null || data.Version != CurrentVersion) throw new InvalidDataException("Unknown save version.");
        if (data.Gear == null || !data.Gear.Valid()) throw new InvalidDataException("Invalid inventory.");
        bool town = data.Town != null;
        if (data.Camera < 0 || data.Camera > (town ? Town.Width - 480 : 120) ||
            data.CameraY < 0 || data.CameraY > (town ? Town.Height - 270 : 0))
            throw new InvalidDataException("Invalid camera.");
        var hero = data.Hero;
        if (hero?.Fight != null && (town || data.Camera != 0 || data.CameraY != 0 ||
            hero.Open || hero.HasKey || hero.Won || !hero.Fight.Valid()))
            throw new InvalidDataException("Invalid encounter.");
        if (hero == null || hero.Facing is < 0 or > 7 || hero.Travel < 0 || hero.Clock < 0 ||
           hero.SwingDuration is not (StreetRun.SwordSeconds or StreetRun.AxeSeconds or .4f) ||
           hero.SwingTime < 0 || hero.SwingTime > hero.SwingDuration || hero.SwingFacing is < 0 or > 7 ||
           hero.Rate is < .7f or > 1.8f || hero.Hearts is < 0 or > StreetRun.StartHearts || hero.Held < 0 || hero.Message == null)
            throw new InvalidDataException("Invalid player state.");
    }
}
