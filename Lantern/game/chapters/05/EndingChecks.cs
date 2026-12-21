using Godot;
using System;
using System.IO;

public partial class Room
{
    partial void CheckEnding(string directory,Visit start,string route)
    {
        var previous=visit;
        var proof=new EndingProof(start,(game,id)=>{
            visit=game;
            if(route=="third-weald-first-coast-expanse-reach"){
                Render();
                if(frame.SavePng(Path.Combine(directory,id+".png"))!=Error.Ok)throw new Exception(id);
            }
        });
        proof.Play();
        Visit.WriteSave(Path.Combine(directory,"morning-"+route+".json"),proof.V.Save());
        GD.Print("PASS escort, dreams, Cathedral, drawing, ritual, credits and morning "+route);
        if(route=="third-weald-first-coast-expanse-reach"){
            proof.Postgame();
            Visit.WriteSave(Path.Combine(directory,"postgame.json"),proof.V.Save());
            GD.Print("PASS awakened memory isolation and all seven secrets after credits");
        }
        visit=previous;
    }
}
