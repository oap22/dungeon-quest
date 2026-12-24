using System;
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
    /// <summary>A model file can say how strict its choices are. The brain keeps that in every fight, and a strict one takes its best guess more often.</summary>
    static void Heats()
    {
        Require(BrainFile.Read(Sample().ToJsonString()).Levels[1].Brain.Fresh().Heat==null,"no heat in the file means that of the game");
        foreach(string kind in new[]{"dense","linear"}){
            var page=Sample();
            page["Heat"]=.02f;
            if(kind=="linear"){
                page["Kind"]=kind;
                page["Shape"]=new JsonObject();
                var bytes=new byte[Design.Make(kind,HollowTrial.Plan.Inputs,HollowTrial.Plan.Outputs,new System.Collections.Generic.Dictionary<string,int>()).Weights*4];
                foreach(var level in page["Levels"].AsArray())level["Weights"]=Convert.ToBase64String(bytes);
            }
            Require(BrainFile.Read(page.ToJsonString()).Levels[1].Brain.Fresh().Heat==.02f,kind+" keeps its heat in the next fight");
        }
        double Best(float? heat)
        {
            var page=Sample();
            if(heat!=null)page["Heat"]=heat;
            var v=PracticeRoom.Start(new(){Learns=false},BrainFile.Read(page.ToJsonString()).Levels[1].Brain);
            var mind=((HollowTrial)v.Challenge).Mind;
            int best=0;
            for(int i=0;i<4000;i++){
                var move=mind.Choose(0);
                int from=HollowTrial.Plan.First(0),count=HollowTrial.Plan.Heads[0].Answers;
                var guess=mind.Brain.Guess(move.Seen,Enumerable.Repeat(true,HollowTrial.Plan.Outputs).ToArray());
                if(guess[move.Output]>=guess[from..(from+count)].Max())best++;
            }
            return best/4000.0;
        }
        double strict=Best(.02f),usual=Best(null),same=Best(.07f);
        Require(strict>usual+.05 && usual==same,$"a strict foe takes its best guess more often: {strict:P0} against {usual:P0}");
    }
    internal static void Run()
    {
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
        Refused("a heat of nothing",f=>f["Heat"]=0);
        Heats();
        // Every model in the game must load.
        var folder=new DirectoryInfo(AppContext.BaseDirectory);
        while(folder!=null && !Directory.Exists(Path.Combine(folder.FullName,"game","chapters")))folder=folder.Parent;
        string models=Path.Combine(folder.FullName,"game","models");
        int count=0;
        if(Directory.Exists(models))foreach(string path in Directory.GetFiles(models,"*.json",SearchOption.AllDirectories)){
            BrainFile model;
            try{model=BrainFile.Read(File.ReadAllText(path));count++;}
            catch(InvalidDataException ex){throw new Exception($"Brain check: {Path.GetFileName(path)}: {ex.Message}");}
            if(!PracticeRoom.Foes.Any(foe=>foe.Net?.Name==model.Enemy))throw new Exception($"Brain check: {model.Enemy} has a model, but it cannot be picked in the practice room");
            if(model.Enemy==HollowTrial.Plan.Name)foreach(var level in model.Levels)HollowChecks.Fair($"{model.Name}, {level.Name}",level.Brain);
            if(Array.Find(new[]{VarkunChecks.Fair,NerathChecks.Fair,AzharChecks.Fair,YlvaraChecks.Fair,CaelanChecks.Fair,AurenChecks.Fair},boss=>boss.Name==model.Enemy) is {} fair)foreach(var level in model.Levels)fair.Level($"{model.Name}, {level.Name}",level.Brain);
        }
        Console.WriteLine($"PASS model files load, sort and refuse damage. {count} in the game");
    }
}
