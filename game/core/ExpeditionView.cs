using Godot;
using System;
using V=System.Numerics.Vector2;

public partial class Room
{
    partial void PaintHall(RiverPaint paint);
    partial void RiverDetails();
    partial void ThirdDetails();
    partial void FourthDetails();
    partial void FifthDetails();
    partial void SecretDetails();
    Image hallShell;
    (string Area,int Doors,bool Claimed,bool Cleared,bool Blessed,int Burnt) hallState;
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
        int doors=0;
        foreach(string id in new[]{visit.Current.North,visit.Current.South,visit.Current.West,visit.Current.East})
            doors=doors*2+(id!="" && visit.PassageOpen(id)?1:0);
        var state=(visit.Progress.Area,doors,visit.Has(hall.Object),visit.Hero.Fight.Cleared,visit.Progress.Blessed,visit.Burnt+visit.Progress.Opened.Count*16);
        if(hallState!=state){
            hallShell?.Dispose();
            var paint=new RiverPaint(View.Width,View.Height,107+hall.X*37+hall.Y*179,-View.Left,-View.Top).Shell(visit);
            if(visit.Challenge is SecretTrial)paint.Secret(visit);
            PaintHall(paint);
            hallShell=paint.Bake();
            hallState=state;
        }
        frame.BlitRect(hallShell,new(0,0,View.Width,View.Height),Canvas.Window.Position);
        LightMasonry();
        DrawSpoils();
        if(!visit.Challenge.SortsFurniture)foreach(var (y,draw) in Furniture())Sorted(y,draw);
        RiverDetails();
        ThirdDetails();
        FourthDetails();
        FifthDetails();
        SecretDetails();
        if(visit.Leaves)WayOut();
        if(visit.heart is V h){
            int x=(int)h.X,y=(int)h.Y;
            frame.Contact(x,y,7,2,.45f);
            Heart(x-5,y-13+(int)(2*Math.Sin(clock*4)),1);
        }
        Hero();
        if(visit.Hero.Fight.Shot is Bolt bolt){
            if(hall.Enemy=="Archer")DrawArrow(bolt);else DrawShot(bolt);
        }
        DrawHealth();
        LanternCharge();
        NamePlate(hall.Name);
        DoorSign();
        GoalBanner();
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

    /// <summary>The lantern beside the hearts: the key to press, or the seconds until it is ready.</summary>
    void LanternCharge()
    {
        float wait=LanternWait();
        if(wait<0)return;
        int x=View.Left+20,y=Head(39);
        bool ready=wait<=0;
        Box(x-12,y-12,25,25,"140e1a");Box(x-11,y-11,23,23,ready?"e2ae68":"5b4a4c");Box(x-10,y-10,21,21,"241a28");
        ItemIcons.Draw(frame,"lantern",x,y);
        if(ready){
            if(clock%1.2f<.6f)frame.Glow(x,y,14,14,Canvas.Ink("ffd27a"),.35f);
            string words=visit.Target is "Burn the brambles"?"Burn":visit.Target=="Ember Lantern"?"Stun":"";
            if(words=="")return;
            int w=Width(ActKey)+Width(words)+18;
            Plaque(x+16,y-8,w,17,"b98a52");
            Label(ActKey,x+21,y-3,"gold");Label(words,x+27+Width(ActKey),y-3);
            return;
        }
        int dark=(int)MathF.Ceiling(21*Math.Min(1,wait/6));
        for(int b=0;b<dark;b++)for(int a=0;a<21;a++)frame.Tint(x-10+a,y-10+b,Canvas.Ink("0d0a14"),.72f);
        Label(((int)MathF.Ceiling(wait)).ToString(),x-2,y-4,"gold");
    }
    /// <summary>Seconds until the lantern is ready, or -1 where it has no use.</summary>
    float LanternWait()
    {
        if(visit.Challenge is SecretTrial {Lantern:true} secret && !visit.Hero.Fight.Cleared)return secret.Recharge;
        float wait=-1;
        RiverLantern(ref wait);
        return wait;
    }
    partial void RiverLantern(ref float wait);
    // The first room says where its door leads.
    void DoorSign()
    {
        if(visit.Beyond is not {Length:>0} place || visit.LockedIn || Math.Abs(visit.Feet.X-240)>90 || visit.Feet.Y<Arena.Bottom-70)return;
        string words="To "+(place.StartsWith("The ")?"the "+place[4..]:place);
        int w=Width(words)+30,x=240-w/2,y=Arena.Bottom+8;
        Plaque(x,y,w,17,"b98a52");
        for(int i=0;i<5;i++)Box(x+9+i,y+6+i,9-i*2,1,"ffd48a");
        Label(words,x+22,y+5);
    }
    // A pool of light where the relic lay. It leads back to the road.
    void WayOut()
    {
        frame.Glow(240,126,44,26,Canvas.Ink("bff5ff"),.4f+.08f*MathF.Sin(clock*3));
        for(int i=0;i<26;i++){
            float p=(clock*.5f+i/26f)%1,a=i*2.4f;
            int x=240+(int)(20*MathF.Cos(a+clock)),y=132+(int)(8*MathF.Sin(a+clock))-(int)(p*46);
            Box(x,y,p<.5f?2:1,3,p<.35f?"ffffff":p<.7f?"bff5ff":"6fb8d8");
        }
        Ring(new(240,130),24,"e6fdff");Ring(new(240,130),19,"8fd8ee");
    }
}
