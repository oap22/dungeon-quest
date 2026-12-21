using Godot;
using System;
using System.IO;

public partial class Room
{
    partial void CheckThirdPeers(string directory);
    partial void CheckPeers(string directory)
    {
        var start=visit;
        var times=new System.Collections.Generic.List<double>();
        float previousClock=clock;
        foreach(bool west in new[]{true,false}){
            var proof=new PeerProof(Visit.Resume(start.Save()),(game,name)=>{
                visit=game;
                clock=game.Time;
                long stamp=System.Diagnostics.Stopwatch.GetTimestamp();
                Render();
                if(name.Contains("-cycle-"))times.Add(System.Diagnostics.Stopwatch.GetElapsedTime(stamp).TotalMilliseconds);
                if(frame.SavePng(Path.Combine(directory,name+".png"))!=Error.Ok)throw new Exception(name);
            });
            proof.Play(west);
            visit=proof.Game;
            string slot=Path.Combine(directory,west?"weald-first.json":"peaks-first.json");
            Visit.WriteSave(slot,visit.Save());
            visit=Visit.Resume(File.ReadAllText(slot));
            GD.Print("PASS early visits, maps, wings, pickups, reload, "+string.Join(", ",visit.Progress.Victories));
        }
        clock=previousClock;
        times.Sort();
        if(times.Count>0)GD.Print($"Chapter II boss Render only, {times.Count} samples, median {times[times.Count/2]:F2} ms, p95 {times[times.Count*95/100]:F2} ms");
        CheckThirdPeers(directory);
        visit=start;
    }
}
