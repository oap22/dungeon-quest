using Godot;
using System;
using System.IO;

public partial class Room
{
    partial void CheckEnding(string directory,Visit start,string route);
    static readonly string[][] thirdOrders={
        new[]{"coast","expanse","reach"},new[]{"coast","reach","expanse"},
        new[]{"expanse","coast","reach"},new[]{"expanse","reach","coast"},
        new[]{"reach","coast","expanse"},new[]{"reach","expanse","coast"}};
    // In a shared proof the other processes play the other orders.
    partial void CheckThirdPeers(string directory)=>PlayOrders(directory,directory,Shared?thirdOrders[..1]:thirdOrders);
    partial void HelpOrder(int order,string directory)
    {
        // The first order keeps its pictures beside the first chapters. Each other one has its own folder.
        string own=Path.Combine(directory,"order"+order);
        Directory.CreateDirectory(own);
        PlayOrders(own,directory,thirdOrders[order]);
    }
    void PlayOrders(string directory,string supplied,params string[][] orders)
    {
        var captured=new System.Collections.Generic.HashSet<string>();
        double totalMs=0;
        int frames=0;
        foreach(string file in new[]{"weald-first.json","peaks-first.json"}){
            if(Shared)Await(supplied,file);
            string json=File.ReadAllText(Path.Combine(supplied,file));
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
