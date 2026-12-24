using Godot;
using System;
using System.IO;

public partial class Room
{
    partial void CheckEnding(string directory,Visit start,string route)
    {
        var previous=visit;
        bool artRoute=route=="third-weald-first-coast-expanse-reach";
        void Capture(Visit game,string id)
        {
            visit=game;
            Render();
            if(frame.SavePng(Path.Combine(directory,id+".png"))!=Error.Ok)throw new Exception(id);
        }
        if(artRoute)Visit.ArtViews(start,Capture);
        EndingProof proof=null;
        proof=new(start,(game,id)=>{
            visit=game;
            if(artRoute){
                if(id.StartsWith("Caelan-"))clock=proof.Elapsed;
                if(id=="descent"){
                    for(int phase=1;phase<=4;phase++)
                        new EndingProof(Visit.Resume(game.Save()),(_,_)=>{}).Retry(phase);
                    GD.Print("PASS all four Auren phase losses and retries");
                }
                Capture(game,id);
                if(id=="fall"){
                    var before=clock;
                    for(int i=1;i<=24;i++){
                        clock=before+i*.1f;
                        if(i%6==0)Capture(game,"fall-"+i/6);else Render();
                    }
                    clock=before;
                }
                if(id=="Caelan-silence"){
                    // The candle that he lit goes out first, then the last one.
                    for(int i=1;i<=70;i++){
                        clock+=.1f;
                        if(i is 6 or 14 or 32 or 48 or 70)Capture(game,"Caelan-silence-"+i);else Render();
                    }
                }
                if(id=="Auren3"){
                    var before=clock;
                    for(int i=0;i<=12;i++){
                        clock=before+i*MathF.Tau/36;
                        Capture(game,"seal-loop-"+i.ToString("D2"));
                    }
                    clock=before;
                    var timer=System.Diagnostics.Stopwatch.StartNew();
                    for(int i=0;i<60;i++)Render();
                    GD.Print($"Dream Chamber cached Render mean {timer.Elapsed.TotalMilliseconds/60:F2} ms (60 headless frames)");
                }
            }
        });
        proof.Play();
        Visit.WriteSave(Path.Combine(directory,"morning-"+route+".json"),proof.V.Save());
        GD.Print("PASS escort, dreams, Cathedral, drawing, ritual, credits and morning "+route);
        if(artRoute){
            Visit.ArtViews(proof.V,(game,id)=>Capture(game,"restored-"+id));
            visit=proof.V;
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

// Isolated camera studies. No changes to the route or its save.
public sealed partial class Visit
{
    internal static void ArtViews(Visit start,Action<Visit,string> snap)
    {
        string save=start.Save();
        foreach(var (area,district) in country){
            if(district.Chapter is not (4 or 5))continue;
            var v=Resume(save);
            v.Map=Place.Country;
            v.Progress.Area=area;
            v.Facing="n";
            if(v.Chamber!=null){
                if(v.Progress.Blessed)continue;
                v.Feet=new(240,210);
                v.EnterHall();
                snap(v,area.Replace('/','-'));
                continue;
            }
            foreach(var (name,x,y) in new[]{("west",125,260),("east",695,260),("south",410,421),("north",410,110),("center",410,260)}){
                if(v.Progress.Blessed && name!="center" && name!="north" && !(area=="royal" && name=="east"))continue;
                v.Feet=new(x,y);
                v.Hero.EnterEncounter(null,v.Feet,Array.IndexOf(Directions,v.Facing));
                v.Camera=View.Hold(v.Feet-new System.Numerics.Vector2(240,146),0,0,820,520);
                snap(v,area+"-"+name);
            }
        }
    }
}
