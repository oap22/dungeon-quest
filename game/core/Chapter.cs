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
            // The brass scale and the coins catch brief points of lantern light.
            int glint=(int)(clock*1.8f)%5;
            Box(314+glint*2,130,1,1,"fbe0a0");Box(158-glint*2,214,1,1,"fbe0a0");
        }
        if(visit.Map==Visit.Place.Bakery && visit.BakerLost)Apron(241,84);
        else Person(visit.Map switch {Visit.Place.Store=>"Oswin",Visit.Place.Bakery=>"Nella",_=>"Mari"},actor,x,y+5);
        Part(x-26,y,52,20,x-26,y);
        if(visit.HandingBread){
            // Slide the first loaf onto the clear counter in front of Nella.
            Part(161,135,20,16,238,135);
            Part(238,135,20,16,214,138);
        }
        // Boots went to the empty hook and back out of the door. They are the traveller's size.
        if(visit.HookEmpty)for(int i=0;i<7;i++){
            int px=250+(int)(5*MathF.Sin(i*.8f))+(i%2==0?-4:4),py=222-i*7;
            foreach(var (u,v,w,h) in new[]{(0,0,4,3),(0,4,4,2)})for(int j=0;j<h;j++)for(int k=0;k<w;k++)frame.Tint(px+u+k,py+v+j,Canvas.Ink("241a1c"),.72f);
        }
        Hero();
    }

    void InteractionPrompt()
    {
        if(visit.Locked)return;
        string target=visit.Target;
        bool push=visit.Map==Visit.Place.Mill && visit.Mill.AtBar;
        // In a fight the lantern slot already shows the key. A second sign would hide the floor.
        if(target=="Ember Lantern" && LanternWait()>=0 && visit.Hero.Fight is {Cleared:false} && !saveError)return;
        if(target=="" && !push && !saveError)return;
        string hint=saveError?"Unable to save progress":push?WalkName+"    Push":(target switch {
            "Mill road"=>"Path", "Stranger"=>"???", "Door"=>"Door", "Blue door" when visit.HouseLost=>"Garden", _=>target
        });
        Prompt(hint,Foot(249),!saveError && !push);
    }
    // A dark leather tag with a brass rim. Key adds the round action button.
    void Prompt(string text,int y,bool key=true)
    {
        string name=ActKey;
        // A long name, such as Space, makes the round button wider.
        int more=Math.Max(0,Width(name)-7);
        int width=Width(text)+(key?32+more:18),x=240-width/2;
        // The boss bar holds the middle of the bottom wall. Hang the tag beside it, off the floor.
        if(BossShown && y>=Foot(214))x=View.Right-12-width;
        frame.Contact(x+width/2+1,y+18,width/2,4,.5f);
        Box(x+1,y-1,width-2,20,"0e0b18");Box(x,y,width,18,"0e0b18");
        Box(x+1,y,width-2,18,"8a5a35");Box(x+2,y,width-4,1,"e2ae68");Box(x+2,y+17,width-4,1,"55342a");
        Box(x+2,y+1,width-4,16,"2a1f30");Box(x+2,y+1,width-4,1,"150f1e");Box(x+2,y+15,width-4,2,"352739");
        foreach(int stud in new[]{x+1,x+width-3}){Box(stud,y+8,2,2,"ffd48a");Box(stud,y+10,2,1,"55342a");}
        if(key){
            for(int a=0;a<=more;a+=Math.Max(1,Math.Min(4,more-a)))Oval(x+14+a,y+10,7,7,"0e0b18");
            for(int a=0;a<=more;a+=Math.Max(1,Math.Min(4,more-a)))Oval(x+14+a,y+9,7,7,"a96a34");
            for(int a=0;a<=more;a+=Math.Max(1,Math.Min(4,more-a)))Oval(x+14+a,y+8,6,6,"f0bd6c");
            Label(name,x+12,y+5,"dark");
        }
        Label(text,x+(key?25+more:9),y+5,"gold");
    }
}
