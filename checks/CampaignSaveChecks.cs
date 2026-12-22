using System;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text.Json.Nodes;

static class CampaignSaveChecks
{
    const string Gallery="""
        {"Version":1,"Place":3,"X":297,"Y":227,"Facing":"n","Armed":true,"Quest":true,
         "Coins":3,"Mill":{"Room":3,"X":240,"Y":208,"Weight":111,"Drain":72,"Map":true}}
        """;

    static void Require(bool ok,string message)
    {
        if(!ok)throw new Exception(message);
    }

    public static void Run()
    {
        string root=Directory.CreateTempSubdirectory("campaign-slots-").FullName;
        for(int slot=0;slot<8;slot++){
            string path=Path.Combine(root,$"chapter-1-{slot}.json");
            File.WriteAllText(path,Gallery);
            var visit=Visit.Resume(File.ReadAllText(path));
            Require(!File.Exists(path+".v1.bak") && File.ReadAllText(path)==Gallery,"load mutated v1");
            Require(visit.Gear.Equip(Inventory.WeaponSlot),"put sword in bag");
            string data=visit.Save();
            Require(JsonNode.Parse(data)["Version"].GetValue<int>()==2,"wrong version");
            Visit.WriteSave(path,data);
            var restored=Visit.Resume(File.ReadAllText(path));
            Require(restored.Armed && restored.Gear.Item(20)=="" && restored.Mill.Room==3 &&
                restored.Mill.Map && !restored.Gear.Slots.Contains("map"),"gallery migration");
            Visit.WriteSave(path,restored.Save());
            Require(File.ReadAllText(path+".v1.bak")==Gallery,"lost backup");
            Require(!File.Exists(path+".v1.1.bak"),"duplicate backup");
        }
        string blocked=Path.Combine(root,"blocked.json");
        File.WriteAllText(blocked,Gallery);
        Directory.CreateDirectory(blocked+".v1.bak");
        try{
            Visit.WriteSave(blocked,Visit.Resume(Gallery).Save());
            throw new Exception("overwrote unprotected slot");
        }catch(IOException){}
        Require(File.ReadAllText(blocked)==Gallery,"failed backup changed slot");
        foreach(var (key,value) in new[]{("X",24),("Y",260),("Y",82)}){
            var json=JsonNode.Parse(Gallery);
            json["Mill"][key]=value;
            try{Visit.Resume(json.ToJsonString());throw new Exception("invalid Gallery position");}
            catch(InvalidDataException){}
        }
        var legacy=JsonNode.Parse(Gallery);
        var items=Visit.Resume(Gallery).Gear.Slots;
        items[7]="map";
        legacy["Items"]=System.Text.Json.JsonSerializer.SerializeToNode(items);
        Require(Visit.Resume(legacy.ToJsonString()).Gear.Item(7)=="","legacy chart cell");
        legacy["Items"][8]="map";
        try{Visit.Resume(legacy.ToJsonString());throw new Exception("duplicate chart");}
        catch(InvalidDataException){}
        legacy["Items"][8]=null;
        legacy["Place"]=(int)Visit.Place.Inn;
        legacy["X"]=240;
        legacy["Y"]=254;
        var inn=Visit.Resume(legacy.ToJsonString());
        Require(inn.Gear.Equip(20) && inn.Deposit(0) && inn.Armed,"stored loan");
        inn=Visit.Resume(inn.Save());
        Require(inn.Armed && inn.Progress.Chest.Single()=="rusty-sword","stored loan reload");
        Array.Fill(inn.Gear.Slots,"bread",0,Inventory.BagSize);
        Require(!inn.Withdraw(0) && inn.Progress.Chest.Count==1,"full bag lost stored loan");
        inn.Gear.Slots[9]=null;
        Require(inn.Withdraw(0) && inn.Gear.Item(9)=="rusty-sword" && !inn.Withdraw(0),"retrieve once");
        var v=Visit.Resume(Gallery);
        Require(!v.Deposit(0) && !v.Withdraw(0),"remote chest");
        v.Hero.EnterEncounter(null,Vector2.Zero,0);
        v.Mill.Restore(new(1,337,145,111,72,false));
        Array.Fill(v.Gear.Slots,"bread",0,Inventory.BagSize);
        var before=v.Gear.Slots.ToArray();
        v.Step(1f/60,Vector2.UnitX,false);
        Require(v.Mill.Map && before.SequenceEqual(v.Gear.Slots),"full bag chart");

        for(int i=0;i<10;i++)v.Step(1f/60,Vector2.UnitX,false);
        Require(v.Mill.Map && before.SequenceEqual(v.Gear.Slots),"repeat chart contact");
        Console.WriteLine("PASS v1 backups, eight slots, failed backup, Gallery bounds, full bag chart");
    }
}
