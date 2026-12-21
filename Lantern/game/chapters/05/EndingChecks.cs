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
                if(id=="descent"){
                    for(int phase=1;phase<=4;phase++)
                        new EndingProof(Visit.Resume(game.Save()),(_,_)=>{}).Retry(phase);
                    GD.Print("PASS all four Auren phase losses and retries");
                }
                Render();
                if(frame.SavePng(Path.Combine(directory,id+".png"))!=Error.Ok)throw new Exception(id);
            }
        });
        proof.Play();
        Visit.WriteSave(Path.Combine(directory,"morning-"+route+".json"),proof.V.Save());
        GD.Print("PASS escort, dreams, Cathedral, drawing, ritual, credits and morning "+route);
        if(route=="third-weald-first-coast-expanse-reach"){
            proof.Postgame(copy=>{
                visit=copy;
                if(copy.Awakened)_Input(new InputEventKey{Pressed=true,Keycode=Key.M});
                else _Input(new InputEventJoypadButton{Pressed=true,ButtonIndex=JoyButton.Back});
                return visit;
            });
            Visit.WriteSave(Path.Combine(directory,"postgame.json"),proof.V.Save());
            GD.Print("PASS awakened memory isolation and all seven secrets after credits");
        }
        visit=previous;
    }
}
