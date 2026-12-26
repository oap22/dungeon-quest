using Godot;
using System;
using System.IO;

public partial class Room
{
    partial void CheckPeers(string directory)
    {
        var start=visit;
        float previousClock=clock;
        if(Shared){
            // The six orders wait for the end of both roads, so play the roads without pictures first. Another process makes the pictures.
            foreach(bool west in new[]{true,false}){
                var proof=new PeerProof(Visit.Resume(start.Save()),(game,_)=>{
                    // A later area copies the last picture of this place, so draw it here too.
                    if(game.Map!=Visit.Place.Bridge)return;
                    (visit,clock)=(game,game.Time);
                    Render();
                });
                proof.Play(west);
                Visit.WriteSave(Path.Combine(directory,RoadSave(west)),proof.Game.Save());
            }
        }else foreach(bool west in new[]{true,false})PlayRoad(start,west,directory,directory);
        clock=previousClock;
        CheckThirdPeers(directory);
        visit=start;
    }
    static string RoadSave(bool west)=>west?"weald-first.json":"peaks-first.json";
    void PlayRoad(Visit start,bool west,string pictures,string directory)
    {
        var times=new System.Collections.Generic.List<double>();
        var proof=new PeerProof(Visit.Resume(start.Save()),(game,name)=>{
            visit=game;
            clock=game.Time;
            long stamp=System.Diagnostics.Stopwatch.GetTimestamp();
            Render();
            if(name.Contains("-cycle-"))times.Add(System.Diagnostics.Stopwatch.GetElapsedTime(stamp).TotalMilliseconds);
            frame.Keep(Path.Combine(pictures,name+".png"));
        });
        proof.Play(west);
        visit=proof.Game;
        string slot=Path.Combine(directory,RoadSave(west));
        if(!Shared)Visit.WriteSave(slot,visit.Save());
        visit=Visit.Resume(Shared?visit.Save():File.ReadAllText(slot));
        GD.Print("PASS early visits, maps, wings, pickups, reload, "+string.Join(", ",visit.Progress.Victories));
        times.Sort();
        if(times.Count>0)GD.Print($"Chapter II boss Render only, {times.Count} samples, median {times[times.Count/2]:F2} ms, p95 {times[times.Count*95/100]:F2} ms");
    }
    partial void HelpRoad(bool west,string directory)
    {
        // Chapter I ends on the controller, so its buttons show.
        keys=false;
        string pictures=Path.Combine(directory,west?"west":"east");
        Directory.CreateDirectory(pictures);
        PlayRoad(Visit.Resume(File.ReadAllText(Path.Combine(directory,"chapter-two.json"))),west,pictures,directory);
    }
}
