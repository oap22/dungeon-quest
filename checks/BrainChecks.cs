using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;

/// <summary>Model files load, sort by training, and a broken one is refused.</summary>
static class BrainChecks
{
    static void Require(bool ok,string message){if(!ok)throw new Exception("Brain check: "+message);}
    static readonly Mind strong=Grown();
    static Mind Grown()
    {
        var net=new Mind(HollowTrial.Plan.Inputs,8,HollowTrial.Plan.Outputs);
        for(int i=0;i<net.Weights.Length;i++)net.Weights[i]+=MathF.Sin(i*.7f)*.2f;
        return net;
    }
    internal static JsonNode Sample()
    {
        JsonNode Level(string name,float hits,Mind net)=>new JsonObject{["Name"]=name,["Fights"]=100,["HitsPerMinute"]=hits,["Error"]=.1f,["Weights"]=net.Write()};
        var blank=new Mind(HollowTrial.Plan.Inputs,8,HollowTrial.Plan.Outputs);
        return new JsonObject{["Format"]=1,["Enemy"]="Old Hollow",["Name"]="Sample",["Kind"]="dense",["About"]="For the checks",
            ["Inputs"]=blank.Inputs,["Outputs"]=blank.Outputs,["Shape"]=new JsonObject{["Hidden"]=blank.Hidden},
            ["Levels"]=new JsonArray(Level("Strong",12,strong),Level("Weak",8,blank))};
    }
    /// <summary>A practice opponent has the hearts, the blows and the potion of a player at the same point of the story. PracticeRoom.Start is the game's own way to that door.</summary>
    static void SameAsTheGame()
    {
        foreach(var (key,pupil) in BossSchool.Pupils)foreach(bool late in new[]{false,true}){
            var v=pupil.Door(late);
            var foe=Array.Find(PracticeRoom.Foes,f=>f.Group==PracticeRoom.Guardians && f.Name==pupil.Plan.Name) ?? throw new Exception(pupil.Plan.Name+" is not in the practice room");
            var real=PracticeRoom.Start(PracticeRoom.Against(new(),foe) with {Beaten=v.Progress.Victories.Length,Potions=1});
            Require(v.Hero.MaxHearts==real.Hero.MaxHearts && v.Hero.Hearts==v.Hero.MaxHearts && v.Rank==real.Rank,
                $"{key}, late {late}: practice has {v.Hero.Hearts} of {v.Hero.MaxHearts} hearts and rank {v.Rank}, the game has {real.Hero.MaxHearts} hearts and rank {real.Rank}");
            // One potion here, and one that the player of the game drinks.
            foreach(var one in new[]{v,real})one.Hero.ChangeHealth(1-one.Hero.Hearts);
            real.Drink();
            var player=new BossSpar(1){DrinkAt=1,Potions=1};
            player.Step(v,v.Boss);
            Require(real.Hero.Hearts>1 && v.Hero.Hearts==real.Hero.Hearts && player.Potions==0,$"{key}, late {late}: a potion gives {v.Hero.Hearts-1} hearts in practice and {real.Hero.Hearts-1} in the game");
        }
    }
    internal static void Run()
    {
        SameAsTheGame();
        var file=BrainFile.Read(Sample().ToJsonString());
        Require(file.Levels.Select(l=>l.Name).SequenceEqual(new[]{"Weak","Strong"}),"levels go from weak to strong");
        var seen=Enumerable.Range(0,file.Inputs).Select(i=>MathF.Sin(i)).ToArray();
        var allowed=Enumerable.Repeat(true,file.Outputs).ToArray();
        var hidden=strong.Features(seen);
        Require(file.Levels[1].Brain.Guess(seen,allowed).SequenceEqual(allowed.Select((_,i)=>strong.Value(hidden,i))),"a file gives the numbers of its net");
        void Refused(string why,Action<JsonNode> spoil)
        {
            var bad=Sample();
            spoil(bad);
            bool refused=false;
            try{BrainFile.Read(bad.ToJsonString());}catch(InvalidDataException){refused=true;}
            Require(refused,why+" is refused");
        }
        Refused("another format",f=>f["Format"]=2);
        Refused("an unknown kind",f=>f["Kind"]="oracle");
        Refused("a missing shape",f=>f["Shape"]=new JsonObject());
        Refused("a wrong size",f=>f["Shape"]["Hidden"]=7);
        Refused("a file without levels",f=>f["Levels"]=new JsonArray());
        Refused("broken weights",f=>f["Levels"][0]["Weights"]="not base64!");
        Refused("weights that are not numbers",f=>f["Levels"][0]["Weights"]=Convert.ToBase64String(BitConverter.GetBytes(float.NaN)));
        // A net for the story learns nothing about the habits, and so it does not care about them.
        var plan=HeartTrial.Plan;
        void Ignores(string name,Brain brain,MindPlan foe)
        {
            var all=Enumerable.Repeat(true,foe.Outputs).ToArray();
            float[] Seen(float habit)=>Enumerable.Range(0,foe.Inputs).Select(i=>i<foe.States?.1f*(i%5):habit).ToArray();
            if(!brain.Guess(Seen(0),all).SequenceEqual(brain.Guess(Seen(.7f),all)))throw new Exception($"Brain check: {name} sees the habit profile");
        }
        var taught=new Mind(plan.Inputs,8,plan.Outputs);
        BossSchool.Blind(taught,plan.States);
        var before=(float[])taught.Weights.Clone();
        for(int i=0;i<200;i++)taught.Train(Enumerable.Range(0,plan.Inputs).Select(k=>k<plan.States?((i*7+k*3)%11)/11f:0).ToArray(),i%plan.Outputs,i%2,.05f);
        if(taught.Weights.SequenceEqual(before))throw new Exception("Brain check: a blind net learns nothing");
        Ignores("a blind net",new Dense(taught),plan);
        // Every model in the game must load.
        var folder=new DirectoryInfo(AppContext.BaseDirectory);
        while(folder!=null && !Directory.Exists(Path.Combine(folder.FullName,"game","chapters")))folder=folder.Parent;
        string models=Path.Combine(folder.FullName,"game","models");
        int count=0;
        var fights=new List<Action>();
        if(Directory.Exists(models))foreach(string path in Directory.GetFiles(models,"*.json",SearchOption.AllDirectories)){
            BrainFile model;
            try{model=BrainFile.Read(File.ReadAllText(path));count++;}
            catch(InvalidDataException ex){fights.Add(()=>throw new Exception($"Brain check: {Path.GetFileName(path)}: {ex.Message}"));break;}
            if(!PracticeRoom.Foes.Any(foe=>foe.Net?.Name==model.Enemy)){fights.Add(()=>throw new Exception($"Brain check: {model.Enemy} has a model, but it cannot be picked in the practice room"));break;}
            if(model.Name=="standard" && MindPlan.All.TryGetValue(model.Enemy,out var foe))foreach(var level in model.Levels)fights.Add(()=>Ignores(model.Enemy+" in the story",level.Brain,foe));
            if(model.Enemy==HollowTrial.Plan.Name)foreach(var level in model.Levels)fights.Add(()=>HollowChecks.Fair($"{model.Name}, {level.Name}",level.Brain));
            if(Array.Find(new[]{VarkunChecks.Fair,NerathChecks.Fair,AzharChecks.Fair,YlvaraChecks.Fair,CaelanChecks.Fair,AurenChecks.Fair},boss=>boss.Name==model.Enemy) is {} fair)foreach(var level in model.Levels)fights.Add(()=>fair.Level($"{model.Name}, {level.Name}",level.Brain));
        }
        Together.Run(fights);
        Console.WriteLine($"PASS model files load, sort and refuse damage. {count} in the game");
    }
}
