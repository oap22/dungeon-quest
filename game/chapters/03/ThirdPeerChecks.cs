using Godot;
using System;
using System.IO;

public partial class Room
{
    partial void CheckEnding(string directory,Visit start,string route);
    partial void CheckThirdPeers(string directory)
    {
        string supplied=System.Environment.GetEnvironmentVariable("QUEST_THIRD_PEERS")??directory;
        string[] starts={"weald-first.json","peaks-first.json"};
        string[][] orders={
            new[]{"coast","expanse","reach"},new[]{"coast","reach","expanse"},
            new[]{"expanse","coast","reach"},new[]{"expanse","reach","coast"},
            new[]{"reach","coast","expanse"},new[]{"reach","expanse","coast"}};
        // prove.sh gives each process one order. Without this setting, one process plays all six.
        int only=int.TryParse(System.Environment.GetEnvironmentVariable("QUEST_PROOF_ORDER"),out int number)?number:-1;
        if(only>=0)orders=new[]{orders[only]};
        var captured=new System.Collections.Generic.HashSet<string>();
        double totalMs=0;
        int frames=0;
        foreach(string file in starts){
            string path=Path.Combine(supplied,file);
            // prove.sh writes peers.done after the processes that write these saves.
            if(only>=0)while(!File.Exists(path) && !File.Exists(Path.Combine(supplied,"peers.done")))System.Threading.Thread.Sleep(50);
            if(!File.Exists(path))throw new FileNotFoundException("Supplied Chapter III starting save",path);
            string json=File.ReadAllText(path);
            foreach(var order in orders){
                ThirdProof proof=null;
                proof=new ThirdProof(Visit.Resume(json),(game,id)=>{
                    if(id.StartsWith("View-")){if(!captured.Add(id))return;}
                    else if(file!="weald-first.json" && !id.StartsWith("Raised-") && id is not ("Tower" or "Beacon" or "Homecoming"))return;
                    var previous=visit;
                    float previousClock=clock;
                    visit=game;
                    // Visit.Time pauses during StepHall. The live renderer keeps advancing.
                    clock=proof.Elapsed;
                    var watch=System.Diagnostics.Stopwatch.StartNew();
                    Render();
                    watch.Stop();
                    totalMs+=watch.Elapsed.TotalMilliseconds;
                    frames++;
                    frame.Keep(Path.Combine(directory,id+".png"));
                    visit=previous;
                    clock=previousClock;
                },allowChant:file=="peaks-first.json");
                proof.Play(order);
                string output=Path.Combine(directory,"third-"+Path.GetFileNameWithoutExtension(file)+"-"+string.Join('-',order)+".json");
                Visit.WriteSave(output,proof.Game.Save());
                CheckEnding(directory,proof.Game,Path.GetFileNameWithoutExtension(output));
                GD.Print("PASS Chapter III "+(file=="peaks-first.json"?"resurrection capped ":"resurrection interrupted ")+Path.GetFileName(file)+" order "+string.Join(" / ",order)+" -> "+string.Join(",",proof.Game.Progress.Victories));
            }
        }
        GD.Print($"Chapter III {frames} renders including area bakes, {totalMs/frames:F2} ms mean before PNG encoding");
    }
}
