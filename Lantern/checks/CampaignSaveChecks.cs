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
                restored.Gear.Slots.Count(x=>x=="map")==1,"gallery migration");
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
        var v=Visit.Resume(Gallery);
        v.Hero.EnterEncounter(null,Vector2.Zero,0);
        v.Mill.Restore(new(1,337,145,111,72,false));
        Array.Fill(v.Gear.Slots,"bread",0,Inventory.BagSize);
        var before=v.Gear.Slots.ToArray();
        v.Step(1f/60,Vector2.UnitX,false);
        Require(!v.Mill.Map && v.Mill.ChartBlocked && before.SequenceEqual(v.Gear.Slots),"full bag chart");
        v.Gear.Slots[9]=null;
        for(int i=0;i<10;i++)v.Step(1f/60,Vector2.UnitX,false);
        Require(v.Mill.Map && !v.Mill.ChartBlocked && v.Gear.Slots.Count(x=>x=="map")==1,"retry chart");
        Console.WriteLine("PASS v1 backups, eight slots, failed backup, Gallery bounds, full bag chart retry");
    }
}
