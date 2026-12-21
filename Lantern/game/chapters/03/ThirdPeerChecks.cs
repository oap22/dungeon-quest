using Godot;
using System;
using System.IO;

public partial class Room
{
    partial void CheckEnding(string directory,Visit start,string route);
    partial void CheckThirdPeers(string directory)
    {
        string supplied=System.Environment.GetEnvironmentVariable("LANTERN_THIRD_PEERS")??directory;
        string[] starts={"weald-first.json","peaks-first.json"};
        string[][] orders={
            new[]{"coast","expanse","reach"},new[]{"coast","reach","expanse"},
            new[]{"expanse","coast","reach"},new[]{"expanse","reach","coast"},
            new[]{"reach","coast","expanse"},new[]{"reach","expanse","coast"}};
        foreach(string file in starts){
            string path=Path.Combine(supplied,file);
            if(!File.Exists(path))throw new FileNotFoundException("Supplied Chapter III starting save",path);
            string json=File.ReadAllText(path);
            foreach(var order in orders){
                var proof=new ThirdProof(Visit.Resume(json),(game,id)=>{
                    if(file!="weald-first.json" && !id.StartsWith("Raised-") && id is not ("Tower" or "Beacon" or "Homecoming"))return;
                    var previous=visit;
                    visit=game;
                    Render();
                    if(frame.SavePng(Path.Combine(directory,id+".png"))!=Error.Ok)throw new Exception(id);
                    visit=previous;
                },allowChant:file=="peaks-first.json");
                proof.Play(order);
                string output=Path.Combine(directory,"third-"+Path.GetFileNameWithoutExtension(file)+"-"+string.Join('-',order)+".json");
                Visit.WriteSave(output,proof.Game.Save());
                CheckEnding(directory,proof.Game,Path.GetFileNameWithoutExtension(output));
                GD.Print("PASS Chapter III "+(file=="peaks-first.json"?"resurrection capped ":"resurrection interrupted ")+Path.GetFileName(file)+" order "+string.Join(" / ",order)+" -> "+string.Join(",",proof.Game.Progress.Victories));
            }
        }
    }
}
