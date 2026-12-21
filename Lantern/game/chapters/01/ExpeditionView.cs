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
                Oval(240,y,8,11,"7d4b39");
                Oval(240,y-2,6,9,wood?"54efbc":"ffa32e");
                Oval(239,y-4,3,5,"fffedf");
            }
        }
        if(visit.heart is V h){
            int x=(int)h.X,y=(int)h.Y-10;
            Oval(x-3,y,4,4,"fa4c52");Oval(x+3,y,4,4,"fa4c52");
            for(int j=0;j<7;j++)Box(x-6+j,y+j,13-2*j,1,"ee4349");
        }
        Hero();
        if(visit.Hero.Fight.Shot is Bolt bolt){
            int a=(int)bolt.Position.X,b=(int)bolt.Position.Y-19;
            Oval(a,b,9,9,"47253c");Oval(a,b,7,7,bolt.Reflected?"63efff":"ff9c43");Oval(a,b,4,4,"fff9cd");
        }
        DrawHealth();
        int width=Width(hall.Name);
        Box(234-width/2,Head(6),width+12,15,"191423");
        Label(hall.Name,240-width/2,Head(10),"gold");
    }
}
