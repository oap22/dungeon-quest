using Godot;
using System;
using System.IO;

public partial class Room
{
    Mill mill;
    readonly Outfit outfit=new();
    void WriteSlot(int slot,string data){
        string path=ChapterFile(slot);
        File.WriteAllText(path+".tmp",data);
        File.Move(path+".tmp",path,true);
    }
    int lastArea=-1;
    float elapsed;
    string lastSave;
    bool saveError;
    void Checkpoint(float dt)
    {
        elapsed+=dt;
        if(elapsed<1 || !visit.CanSave)return;
        elapsed=0;
        var data=visit.Save();
        if(data==lastSave)return;
        try{
            int area=visit.Map!=Visit.Place.Mill?0:visit.Mill.Room<2?1:2;
            if(area!=lastArea){
                WriteSlot(area,data);
                lastArea=area;
            }
            WriteSlot(3,data);
            lastSave=data;
            saveError=false;
        }
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException){
            if(!saveError)GD.PushWarning(ex.Message);
            saveError=true;
        }
    }

    void Counter()
    {
        cx=cy=0;
        var key=visit.Counter;
        bool store=visit.Map==Visit.Place.Store;
        var (actor,x,y)=key switch {
            "oswin" or "oswin-return"=>("keeper",240,123),"mari"=>("03",214,115),_=>("05",202,133)
        };
        int dx=store?30:0,dy=store?17:0;
        frame.Fill(new Color("191623"));
        Stamp(key,dx,dy);
        Person(visit.Map switch {Visit.Place.Store=>"Oswin",Visit.Place.Bakery=>"Nella",_=>"Mari"},actor,x,y+5);
        Stamp(key,x-26,y,new(x-26-dx,y-dy,52,20));
        Hero();
    }

    void InteractionPrompt()
    {
        if(visit.Locked)return;
        string target=visit.Target;
        bool push=visit.Map==Visit.Place.Mill && visit.Mill.AtBar;
        if(target=="" && !push && !saveError)return;
        string hint=saveError?"Unable to save progress":push?"Left stick    Push":"A    "+(target switch {
            "Mill road"=>"Path", "Stranger"=>"???", "Door"=>"Door", _=>target
        });
        int width=Width(hint)+16;
        Box(240-width/2,249,width,17,"171827");
        Label(hint,248-width/2,253,"gold");
    }
}
