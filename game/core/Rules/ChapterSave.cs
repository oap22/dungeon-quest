using System;
using System.Numerics;
using System.Text.Json;
using System.IO;
using System.Linq;

public sealed partial class Visit
{
    // Save only at rest between story beats. The dialogue queue contains callbacks.
    public bool CanSave => Vision==null && !Memory && !Locked && (Map!=Place.Mill || Mill.PushPose<0);
    record State(int Version,Place Place,float X,float Y,string Facing,bool Entered,
        Clue Known,bool Quest,bool Armed,int Coins,int Bread,bool Potion,MillRoute.State Mill,Lead[] Heard=null,bool MetPip=false,string[] Items=null,Journey Progress=null,string[] Quick=null,string Stowed=null);

    public string Save()
    {
        if(!CanSave)throw new InvalidOperationException("Wait for the scene to finish");
        return JsonSerializer.Serialize(new State(2,Under?Place.Bridge:Map,Under?Puddle.X:Feet.X,Under?Puddle.Y:Feet.Y,Under?"s":Facing,entered,
            Known,Quest,Armed,Coins,Bread,Potion,Mill.Capture(),heard.ToArray(),MetPip,Gear.Slots,Progress,Gear.QuickWeapons(),Gear.Stowed));
    }

    internal static void WriteSave(string path,string data)
    {
        // Validate before touching the previous slot, including on autosave.
        Resume(data);
        if(File.Exists(path)){
            bool legacy;
            try{
                using var previous=JsonDocument.Parse(File.ReadAllText(path));
                var root=previous.RootElement;
                legacy=root.ValueKind==JsonValueKind.Object && root.TryGetProperty("Version",out var version)
                    && version.ValueKind==JsonValueKind.Number && version.TryGetInt32(out int value) && value==1;
            }catch(JsonException){
                // Retain an unreadable original for recovery when its slot is reused.
                legacy=true;
            }
            if(legacy){
                string backup=path+".v1.bak";
                var bytes=File.ReadAllBytes(path);
                for(int i=1;File.Exists(backup);i++){
                    if(File.ReadAllBytes(backup).SequenceEqual(bytes))break;
                    backup=path+".v1."+i+".bak";
                }
                if(!File.Exists(backup)){
                    File.WriteAllBytes(backup+".tmp",bytes);
                    File.Move(backup+".tmp",backup);
                }
            }
        }
        File.WriteAllText(path+".tmp",data);
        File.Move(path+".tmp",path,true);
    }

    partial void ValidateSecrets();
    partial void ValidateThird();
    public static Visit Resume(string json)
    {
        var s=JsonSerializer.Deserialize<State>(json);
        // Version 1 allowed standing partway inside the shop furniture.
        if(s?.Version==1){
            float y=s.Place switch {
                Place.Store when s.Y>=158=>Math.Max(s.Y,StoreFront),
                Place.Bakery when s.Y>=164=>Math.Max(s.Y,BakeryFront),
                Place.Apothecary when s.Y>=156=>Math.Max(s.Y,MariFront),
                _=>s.Y
            };
            s=s with {Y=y};
        }
        if(s?.Place==Place.Inn && s.X is >=5 and <=177 && s.Y is >225 and <=242)
            s=s with {Y=270};
        if(s?.Place==Place.Inn && s.X is >=330 and <=480 && s.Y is >232 and <=249)
            s=s with {Y=270};
        // Move legacy saves off the newly solid river chest.
        if(s?.Place==Place.Riverside && Math.Abs(s.X-RiverChest.X)<15 && Math.Abs(s.Y-RiverChest.Y)<12)
            s=s with {X=RiverBounds(new(s.X,s.Y)).X};
        // The old carving on the green is solid too.
        if(s?.Place==Place.Green && Math.Abs(s.X-Carving.X)<17 && Math.Abs(s.Y-Carving.Y)<8)
            s=s with {Y=Carving.Y+8};
        // The drawbridge used to run north. Its deck and the water east of it are river now.
        if(s?.Place==Place.Green && s.X>820 && !Walkable(s.Place,new(s.X,s.Y)))
            s=s with {X=TownBank.X,Y=TownBank.Y};
        if(s is not {Version:1 or 2} ||
           s.Version==2 && (s.Items==null || s.Heard==null) ||
           (s.Known & ~(Clue.Bread|Clue.Water|Clue.Wheat))!=0 || !Enum.IsDefined(s.Place) || s.Place==Place.Dark ||
           s.Facing is not ("n" or "s" or "w" or "e") || s.Armed && !s.Quest ||
           s.Place is Place.Mill or Place.Riverside && !s.Armed || s.Version==1 && s.Place is Place.Riverside or Place.Country || s.Coins<0 || s.Bread is <0 or >2 ||
           s.Place is not (Place.Mill or Place.Country) && !Walkable(s.Place,new(s.X,s.Y)))
            throw new InvalidDataException("Invalid chapter save");
        var v=new Visit {Map=s.Place,Feet=new Vector2(s.X,s.Y),Facing=s.Facing,entered=s.Entered,MetPip=s.MetPip,
            Known=s.Known,Quest=s.Quest,Coins=s.Coins,Bread=s.Bread,Potion=s.Potion,Scene=Beat.Free};
        // Earlier saves have no transcript. Keep their quest flags without guessing dialogue.
        if(s.Heard!=null)foreach(var lead in s.Heard){
            if(!Enum.IsDefined(lead) || v.heard.Contains(lead))throw new InvalidDataException("Invalid journal");
            v.heard.Add(lead);
        }
        if(s.Armed)v.EquipLoan(s.Version==2 && s.Progress?.Traded==true);
        v.Mill.Restore(s.Mill);
        if(s.Version==1 && s.Mill.Room>3)throw new InvalidDataException("Invalid legacy room");
        for(int i=0;i<s.Bread;i++)v.Pack("bread");
        if(s.Version==2 && s.Progress!=null)v.Progress=s.Progress;
        v.ValidateLoot();
        v.ValidateSpoils();
        // Each coin has one source, and each source pays once.
        int earned=v.Progress.GoldTaken.Count+(v.Progress.Cache?3:0)+(v.Progress.RiverCoin?1:0)
            +v.Progress.Purse.Count+HoardGold*v.Progress.Hoards.Count;
        if(v.Progress.Taken==null || v.Progress.ExtraFills is <0 or >3 || !s.Potion && v.Progress.ExtraFills!=0 ||
           v.Filled>v.Bottles || v.Progress.Drunk<0 || v.Progress.Eaten<0 || v.Progress.Loops<0 || v.Progress.Loaves is <0 or >2 ||
           (long)s.Coins+s.Bread+v.Filled+v.Progress.Drunk+v.Progress.Eaten+(v.Progress.ElowenBottle?1:0)!=3L+earned+v.Progress.Loaves)
            throw new InvalidDataException("Invalid purchases");
        for(int i=0;i<v.Filled;i++)v.Pack("potion");
        if(v.Progress.Taken==null || v.Progress.Chest==null || v.Progress.Chest.Any(string.IsNullOrEmpty))
            throw new InvalidDataException("Invalid chest");
        // Old saves use the placements above. New ones must contain exactly those items.
        if(s.Items!=null){
            // Before the loan had its own art, saves used the practice IDs.
            if(s.Version==1)for(int i=0;i<s.Items.Length;i++)
                if(s.Items[i] is "sword" or "shield")s.Items[i]="rusty-"+s.Items[i];
            // The old physical chart occupied one bag cell. Retire only that cell.
            int chart=Array.IndexOf(s.Items,"map");
            if(chart>=0 && chart<Inventory.BagSize && v.Mill.Map)s.Items[chart]=null;
            var saved=new Inventory { Slots=s.Items };
            if(!saved.Valid() || !saved.Slots.Concat(v.Progress.Chest).Where(id=>id!=null).Order()
                .SequenceEqual(v.Gear.Slots.Where(id=>id!=null).Concat(v.EarnedGear()).Order()))
                throw new InvalidDataException("Invalid chapter inventory");
            v.Gear.Slots=s.Items;
            // Older saves could leave things in the inn chest. The pack has room for all of them now.
            foreach(string left in v.Progress.Chest)v.Gear.Add(left);
            v.Progress.Chest.Clear();
            v.Gear.Quick=s.Quick;
            v.Gear.Stowed=Array.IndexOf(Inventory.Shields,s.Stowed)>=0 && Inventory.TwoHanded(v.Gear.Item(Inventory.WeaponSlot)) && v.Gear.Has(s.Stowed)?s.Stowed:null;
        }
        if(s.Version==2 && s.Progress!=null){
            v.ValidateProgress();
            v.Hero.MaxHearts=v.EarnedHearts;
            v.Hero.ChangeHealth(v.Progress.Health-v.Hero.Hearts);
        }
        v.ValidateRoads();
        v.ValidateSecrets();
        v.ValidateForge();
        v.ValidateGrudges();
        v.ValidateTrade();
        v.ValidateThird();
        v.ValidateChronicle();
        v.ValidateNight();
        v.ValidateNights();
        v.ValidateBlessings();
        v.ValidateDepths();
        v.RestHero();
        if(v.Chamber!=null)v.EnterHall();
        else if(v.Map==Place.Country)v.EnterPatrol();
        if(v.Map==Place.Mill)v.EnterMillRoom();
        if(v.Map==Place.Riverside)v.EnterRiver();
        v.Follow(1);
        return v;
    }

    void EquipLoan(bool traded=false)
    {
        Gear.Slots[Inventory.WeaponSlot]=traded?"sword":"rusty-sword";
        Gear.Slots[Inventory.ShieldSlot]=traded?"shield":"rusty-shield";
        Gear.Slots[Inventory.ClothingSlot]="cloak";
    }
}
