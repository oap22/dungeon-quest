using Godot;
using System;
using System.IO;

public partial class Room
{
    partial void CheckThirdPeers(string directory);
    partial void CheckPeers(string directory)
    {
        var start=visit;
        foreach(bool west in new[]{true,false}){
            var proof=new PeerProof(Visit.Resume(start.Save()),(game,name)=>{
                visit=game;
                Render();
                if(frame.SavePng(Path.Combine(directory,name+".png"))!=Error.Ok)throw new Exception(name);
            });
            proof.Play(west);
            visit=proof.Game;
            string slot=Path.Combine(directory,west?"weald-first.json":"peaks-first.json");
            Visit.WriteSave(slot,visit.Save());
            visit=Visit.Resume(File.ReadAllText(slot));
            GD.Print("PASS early visits, maps, wings, pickups, reload, "+string.Join(", ",visit.Progress.Victories));
        }
        CheckThirdPeers(directory);
        visit=start;
    }
}
