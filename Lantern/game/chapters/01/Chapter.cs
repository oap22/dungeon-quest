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
        foreach(int lamp in new[]{178,302}){
            float t=clock*MathF.Tau/4+lamp;
            int flame=4+(int)MathF.Round(MathF.Sin(t*3)+MathF.Cos(t*5));
            Box(lamp-1,59-flame,3,flame,"fffacc");
            for(int i=0;i<24;i++){
                float phase=t+i*1.7f;
                int dx=i*17%53-26+(int)MathF.Round(4*MathF.Sin(phase));
                int dy=i*29%63-17+(int)MathF.Round(5*MathF.Cos(phase));
                float fade=1-new Vector2(dx,dy-7).Length()/32;
                if(fade<=0)continue;
                int x=lamp+dx,y=53+dy;
                var mote=frame.GetPixel(x,y).Lerp(new Color("ffe298"),fade*(.42f+.31f*MathF.Cos(phase)));
                frame.SetPixel(x,y,mote);
            }
        }
    }

    void Counter()
    {
        cx=cy=0;
        var (room,actor,x,y)=visit.Counter switch {
            "oswin"=>("store","keeper",240,123),"oswin-return"=>("store-return","keeper",240,123),
            "mari"=>("apothecary","03",214,115),_=>("bakery","05",202,133)
        };
        var key="shops/"+room+(visit.Progress.Blessed?"-dawn":"");
        if(!art.ContainsKey(key))Load(key,ProjectSettings.GlobalizePath("res://chapters/01/art/"+key+".png"));
        var plate=art[key];
        void Part(int left,int top,int width,int height,int toX,int toY)=>
            frame.BlitRect(plate,new Rect2I(left-View.Left,top-View.Top,width,height),new Vector2I(toX,toY));
        frame.BlitRect(plate,new(Vector2I.Zero,plate.GetSize()),Canvas.Window.Position);
        if(visit.Map==Visit.Place.Store){
            Lanterns();
            // The brass scale and the coins catch brief points of lantern light.
            int glint=(int)(clock*1.8f)%5;
            Box(314+glint*2,130,1,1,"fbe0a0");Box(158-glint*2,214,1,1,"fbe0a0");
        }else if(visit.Map==Visit.Place.Bakery){
            for(int i=0;i<9;i++){
                int tall=5+(int)(4*MathF.Sin(clock*(7+i%3)+i*2.1f));
                Box(110+i*4,91-tall,3,tall,"f2872f");Box(111+i*4,91-tall/2,1,tall/2,"ffd873");
            }
            for(int i=0;i<4;i++){
                float rise=(clock*.48f+i*.24f)%1f;
                Box(108+i*13+(int)(MathF.Sin(clock*1.4f+i)*2),50-(int)(rise*12),2,1,rise<.5f?"e7a35d":"b87a4a");
            }
        }else{
            for(int i=0;i<4;i++){
                int phase=((int)(clock*12)+i*7)%16;
                int bx=338+i*6,by=106-phase/2;
                frame.FillRect(new(bx,by,2,2),new Color("dbffcb").Lerp(frame.GetPixel(bx,by),phase/16f));
            }
            int beat=(int)(clock*3f)%7;
            Box(341+beat*3,100+beat%2,2,1,beat%2==0?"d6ffb1":"83d48b");
        }
        Person(visit.Map switch {Visit.Place.Store=>"Oswin",Visit.Place.Bakery=>"Nella",_=>"Mari"},actor,x,y+5);
        Part(x-26,y,52,20,x-26,y);
        if(visit.HandingBread){
            // Slide the first loaf onto the clear counter in front of Nella.
            Part(161,135,20,16,238,135);
            Part(238,135,20,16,214,138);
        }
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
        Box(240-width/2,Foot(249),width,17,"171827");
        Label(hint,248-width/2,Foot(253),"gold");
    }
}
