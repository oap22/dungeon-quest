using Godot;
using System;
using V=System.Numerics.Vector2;

public partial class Room
{
    partial void RiverDetails();
    partial void ThirdDetails();
    partial void FourthDetails();
    partial void FifthDetails();
    partial void SecretDetails();
    Image hallShell;
    (string Area,int Doors,bool Claimed,bool Cleared,bool Blessed) hallState;
    Canvas hallLight;
    string lightSource;
    void LightMasonry()
    {
        string door=visit.Temple.Door;
        if(lightSource!=door){
            lightSource=door;
            hallLight??=new();
            var tint=new Color((uint)HallStone.For(door).Light<<8);
            for(int y=View.Top;y<View.Bottom;y++)for(int x=View.Left;x<View.Right;x++){
                // One shaft falls from the upper left in three flat steps.
                float beam=(x-y*.55f-86)/46,strength=Math.Max(0,1-beam*beam)*Math.Max(0,1-(y-View.Top)/250f);
                float step=MathF.Floor(strength*5+((x&1)*2+(y&1)*3&3)*.25f)/5;
                hallLight.SetPixel(x,y,new Color(tint,.15f*Math.Min(1,step)));
            }
        }
        frame.Blend(hallLight);
        for(int i=0;i<18;i++){
            int y=48+(i*37+(int)(clock*4))%103;
            if(Math.Sin(clock+i)>.2)Box(78+y*11/20+(i*17)%43,y,1,1,"b39b76");
        }
    }

    void DrawHall()
    {
        var hall=visit.Chamber;
        bool wood=visit.Temple.Door=="grove";
        int doors=0;
        foreach(string id in new[]{visit.Current.North,visit.Current.South,visit.Current.West,visit.Current.East})
            doors=doors*2+(id!="" && visit.PassageOpen(id)?1:0);
        var state=(visit.Progress.Area,doors,visit.Has(hall.Object),visit.Hero.Fight.Cleared,visit.Progress.Blessed);
        if(hallState!=state){
            hallShell?.Dispose();
            var paint=new RiverPaint(View.Width,View.Height,107+hall.X*37+hall.Y*179,-View.Left,-View.Top).Shell(visit);
            if(visit.Challenge is SecretTrial)paint.Secret(visit);
            if(visit.Challenge is RiverTrial)paint.Interior(visit);
            hallShell=paint.Bake();
            hallState=state;
        }
        frame.BlitRect(hallShell,new(0,0,View.Width,View.Height),Canvas.Window.Position);
        LightMasonry();
        RiverDetails();
        ThirdDetails();
        FourthDetails();
        FifthDetails();
        SecretDetails();
        if(visit.Available){
            // Low plinth: a lit slab on a shaded drum, with a pool of light around it.
            if(!wood)frame.Glow(240,130,58,30,Canvas.Ink("ffcf8a"),.2f);
            frame.Contact(243,132,25,8,.5f);
            Oval(240,129,20,7,"241c2b");Box(222,117,37,12,"5a4a50");Box(222,117,9,12,"7a6664");Box(249,117,10,12,"40343f");
            Oval(240,128,18,5,"4a3d47");Box(222,127,37,2,"3a2f3a");
            Oval(240,117,20,7,"2f2430");Oval(240,116,19,6,"a98a66");Oval(239,115,16,4,"c9aa7c");
            int y=100+(int)(Math.Sin(clock*3)*2);
            if(hall.Gear!="")ItemIcons.Draw(frame,hall.Gear,240,y);
            else if(hall.Object=="Map")ItemIcons.Draw(frame,"map",240,y);
            else{
                // A cut stone with four faces. The upper left face catches the light.
                string[] cut=wood?new[]{"173f3d","2c9c80","54efbc","c9ffe6"}:new[]{"5a2a2a","c9692a","ffae3e","ffeaa6"};
                frame.Glow(240,y,24,22,Canvas.Ink(cut[2]),.35f);
                for(int j=-12;j<=12;j++){
                    int half=j<-3?(j+12)*8/9:(12-j)*8/15;
                    Box(240-half-1,y+j,half*2+3,1,"1a1322");
                    if(Math.Abs(j)==12)continue;
                    Box(240-half,y+j,half+1,1,cut[j<-3?3:2]);Box(241,y+j,half,1,cut[j<-3?2:1]);
                }
                Box(233,y-3,15,1,cut[3]);Box(240,y-2,1,12,cut[3]);Box(237,y-7,1,3,"ffffff");
            }
        }
        if(visit.heart is V h){
            int x=(int)h.X,y=(int)h.Y;
            frame.Contact(x,y,7,2,.45f);
            Heart(x-5,y-13+(int)(2*Math.Sin(clock*4)),1);
        }
        Hero();
        if(visit.Hero.Fight.Shot is Bolt bolt)DrawShot(bolt);
        DrawHealth();
        NamePlate(hall.Name);
    }
    // A carved board with brass pins names the place.
    // The board hangs in the corner. In the middle it would hide a hero who comes in from the north.
    void NamePlate(string name)
    {
        int width=Width(name)+22,x=View.Right-8-width,y=Head(6);
        frame.Contact(x+width/2+2,y+18,width/2,3,.4f);
        Box(x+1,y-1,width-2,18,"140e1a");Box(x,y,width,16,"140e1a");
        Box(x+1,y,width-2,16,"6e4530");Box(x+1,y,width-2,1,"c98f5c");Box(x+1,y+15,width-2,1,"3f2528");
        Box(x+3,y+2,width-6,12,"33212a");Box(x+3,y+2,width-6,1,"1a121e");Box(x+3,y+13,width-6,1,"8a5a3c");
        foreach(int a in new[]{x+4,x+width-6}){Box(a,y+7,2,2,"ffd48a");Box(a,y+9,2,1,"5a3428");}
        Label(name,x+11,y+4,"gold");
    }
}
