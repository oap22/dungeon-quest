using Godot;
using System;
using System.IO;

public partial class Room
{
    Mill mill;
    readonly Outfit outfit=new();
    void WriteSlot(int slot,string data){
        string path=SlotFile(slot);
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
        if(key=="oswin" && visit.Armed)key="oswin-return";
        var (actor,x,y)=key switch {
            "oswin" or "oswin-return"=>("keeper",240,121),"mari"=>("03",214,115),_=>("05",202,133)
        };
        Stamp(key);
        Actor(actor,x,y+5);
        Stamp(key,x-26,y,new(x-26,y,52,20));
        Actor("idle-n",x,y+82,0,(int)(clock*12)%48);
    }

    void Guide()
    {
        if(visit.PackOpen || visit.Journal)return;
        if(!visit.Locked || visit.Scene==Visit.Beat.Arrival){
            Box(5,5,98,17,"171827");
            Label("I / X  Inventory",12,9,"gold");
        }
        if(visit.Locked){
            if(visit.Line!="" && visit.Map==Visit.Place.Bridge && visit.Scene==Visit.Beat.Arrival){
                Box(361,5,114,17,"171827");
                Label("E / A  Continue",374,9,"gold");
            }
            return;
        }
        string hint;
        if(visit.Map==Visit.Place.Mill){
            var m=visit.Mill;
            hint=m.Room switch {
                -1=>"Old Mill    North to enter / South to Willowbrook",
                0=>"Mill floor    North stairs / South to the river",
                1 when m.Weight>111=>"Sluice    Hold north against the brass bar",
                1 when !m.Docked=>"Sluice    The water is falling...",
                1 when !m.Map=>"Sluice    Cross east and take the chart",
                1=>"Map found    North arch to the Lantern Vault",
                2=>"Lantern Vault    North to Gallery / South to sluice",
                _=>"Gloam Gallery    The gate is sealed. Return south."
            };
        }else if(visit.Target!="")hint="E / A    "+visit.Target;
        else if(visit.Map==Visit.Place.Inn && visit.Quest)hint="Leave by the south door";
        else if(visit.Map==Visit.Place.Bridge && visit.Quest)hint="East to the village green";
        else if(visit.Map==Visit.Place.Green && !visit.Quest)hint="West to the inn across the green";
        else hint=visit.Objective;
        if(saveError)hint="Unable to save progress";
        int width=Width(hint)+16;
        Box(240-width/2,249,width,17,"171827");
        Label(hint,248-width/2,253,"gold");
        Box(388,5,87,16,"171827");
        Label("J / Y  Journal",393,9);
    }
}
