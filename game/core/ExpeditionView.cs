using Godot;
using System;
using System.Runtime.CompilerServices;
using V=System.Numerics.Vector2;

public partial class Room
{
    partial void PaintHall(RiverPaint paint);
    partial void RiverDetails();
    partial void ThirdDetails();
    partial void WealdShot(Bolt shot,ref bool drawn);
    partial void FourthDetails();
    partial void FifthDetails();
    partial void SecretDetails();
    // The painted hall, and the same hall with its light on it. The second one is what the player sees.
    Canvas hallShell,hallLit;
    (string Area,int Doors,bool Claimed,bool Cleared,bool Blessed,int Burnt) hallState;
    Canvas hallLight;
    string lightSource;
    void LightMasonry()
    {
        frame.Blend(Shaft());
        Motes();
    }
    /// <summary>One shaft falls from the upper left in three flat steps.</summary>
    Canvas Shaft()
    {
        string door=visit.Temple.Door;
        if(lightSource==door)return hallLight;
        lightSource=door;
        hallLight??=new();
        var tint=new Color((uint)HallStone.For(door).Light<<8);
        // The strength is always one of a few steps.
        var inks=new uint[7];
        for(int i=0;i<inks.Length;i++)inks[i]=Canvas.Bits(new Color(tint,.15f*Math.Min(1,i/5f)));
        var pixels=hallLight.Pixels;
        Array.Clear(pixels);
        Beam(pixels,inks);
        return hallLight;
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static void Beam(uint[] pixels,uint[] inks)
    {
        // Below 250 rows the light is gone, and outside the beam there is nothing to lay.
        for(int y=View.Top;y<Math.Min(View.Bottom,View.Top+250);y++){
            int from=Math.Max(View.Left,(int)(y*.55f+38)),to=Math.Min(View.Right,(int)(y*.55f+134));
            float fade=Math.Max(0,1-(y-View.Top)/250f);
            // Two grains take turns along a row.
            float even=(y&1)*3*.25f,odd=(2+(y&1)*3&3)*.25f;
            for(int x=from;x<to;x++){
                float beam=(x-y*.55f-86)/46,strength=Math.Max(0,1-beam*beam)*fade;
                // The sum is never below zero, so the whole part is the floor.
                int step=(int)(strength*5+((x&1)==0?even:odd));
                if(step>0)pixels[(y-View.Top)*View.Width+x-View.Left]=inks[step];
            }
        }
    }
    void Motes()
    {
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
            var paint=new RiverPaint(View.Width,View.Height,107+hall.X*37+hall.Y*179,-View.Left,-View.Top).Shell(visit);
            if(visit.Challenge is SecretTrial)paint.Secret(visit);
            PaintHall(paint);
            paint.Finish(hallShell??=new());
            hallLit??=new();
            hallLit.Blit(hallShell);hallLit.Blend(Shaft());
            hallState=state;
        }
        frame.Blit(hallLit);
        Motes();
        DrawSpoils();
        DrawWindows();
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
            bool drawn=false;
            WealdShot(bolt,ref drawn);
            if(drawn){}else if(hall.Enemy=="Archer")DrawArrow(bolt);else DrawShot(bolt);
        }
        DrawHealth();
        NamePlate(hall.Name);
    }
    /// <summary>Seconds until the lantern is ready, or -1 where it has no use.</summary>
    float LanternWait()
    {
        // The last hall's challenge stays in memory on the road.
        if(visit.Map!=Visit.Place.Country || visit.Chamber==null)return -1;
        if(visit.Challenge is SecretTrial {Lantern:true} secret && !visit.Hero.Fight.Cleared)return secret.Recharge;
        float wait=-1;
        RiverLantern(ref wait);
        return wait;
    }
    partial void RiverLantern(ref float wait);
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
