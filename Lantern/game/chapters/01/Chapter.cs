using Godot;
using System;
using System.IO;

public partial class Room
{
    Mill mill;
    readonly Outfit outfit=new();
    void WriteSlot(int slot,string data)=>Visit.WriteSave(ChapterFile(slot),data);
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
        catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or InvalidDataException){
            if(!saveError)GD.PushWarning(ex.Message);
            saveError=true;
        }
    }

    // The shop plate is scaled to 420x236. Keep the light pools on its lanterns.
    void Lanterns()
    {
        foreach(int lamp in new[]{186,294}){
            float t=clock*MathF.Tau/4+lamp;
            int flame=4+(int)MathF.Round(MathF.Sin(t*3)+MathF.Cos(t*5));
            Box(lamp-1,70-flame,3,flame,"fffacc");
            for(int i=0;i<24;i++){
                float phase=t+i*1.7f;
                int dx=i*17%53-26+(int)MathF.Round(4*MathF.Sin(phase));
                int dy=i*29%63-17+(int)MathF.Round(5*MathF.Cos(phase));
                float fade=1-new Vector2(dx,dy-7).Length()/32;
                if(fade<=0)continue;
                int x=lamp+dx,y=64+dy;
                var mote=frame.GetPixel(x,y).Lerp(new Color("ffe298"),fade*(.42f+.31f*MathF.Cos(phase)));
                frame.SetPixel(x,y,mote);
            }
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
        if(store)Lanterns();
        if(visit.Map==Visit.Place.Apothecary){
            for(int i=0;i<4;i++){
                int phase=((int)(clock*12)+i*7)%16;
                int bx=338+i*6,by=106-phase/2;
                var bubble=new Color("dbffcb").Lerp(frame.GetPixel(bx,by),phase/16f);
                frame.FillRect(new(bx,by,2,2),bubble);
            }
        }
        ShopLifeDetails();
        Person(visit.Map switch {Visit.Place.Store=>"Oswin",Visit.Place.Bakery=>"Nella",_=>"Mari"},actor,x,y+5);
        Stamp(key,x-26,y,new(x-26-dx,y-dy,52,20));
        if(visit.HandingBread){
            // Slide the first loaf onto the clear counter in front of Nella.
            Stamp(key,238,135,new(161,135,20,16));
            Stamp(key,214,138,new(238,135,20,16));
        }
        Hero();
    }

    void InteractionPrompt()
    {
        if(visit.Locked)return;
        string target=visit.Target;
        bool push=visit.Map==Visit.Place.Mill && visit.Mill.AtBar;
        if(target=="" && !push && !saveError)return;
        string hint=saveError?"Unable to save progress":push?"Left stick    Push":(target switch {
            "Mill road"=>"Path", "Stranger"=>"???", "Door"=>"Door", _=>target
        });
        Prompt(hint,Foot(249),!saveError && !push);
    }
    // A dark leather tag with a brass rim. Key adds the round action button.
    void Prompt(string text,int y,bool key=true)
    {
        if(visit.Hero.Fight is {Cleared:false})y=Math.Min(y,Foot(214));
        int width=Width(text)+(key?32:18),x=240-width/2;
        frame.Contact(241,y+18,width/2,4,.5f);
        Box(x+1,y-1,width-2,20,"0e0b18");Box(x,y,width,18,"0e0b18");
        Box(x+1,y,width-2,18,"8a5a35");Box(x+2,y,width-4,1,"e2ae68");Box(x+2,y+17,width-4,1,"55342a");
        Box(x+2,y+1,width-4,16,"2a1f30");Box(x+2,y+1,width-4,1,"150f1e");Box(x+2,y+15,width-4,2,"352739");
        foreach(int stud in new[]{x+1,x+width-3}){Box(stud,y+8,2,2,"ffd48a");Box(stud,y+10,2,1,"55342a");}
        if(key){
            Oval(x+14,y+10,7,7,"0e0b18");Oval(x+14,y+9,7,7,"a96a34");Oval(x+14,y+8,6,6,"f0bd6c");
            Label(ActKey,x+12,y+5,"dark");
        }
        Label(text,x+(key?25:9),y+5,"gold");
    }
}
