using System;
using System.Collections.Generic;
using Godot;
using V=System.Numerics.Vector2;

/// <summary>What lies under the ice. Each picture shows another part of the same body, because it is never all there.</summary>
static class BelowIce
{
    const int W=Visit.District.Width,H=Visit.District.Height;
    static float Capsule(float x,float y,float ax,float ay,float bx,float by,float r)
    {
        float dx=bx-ax,dy=by-ay,t=Math.Clamp(((x-ax)*dx+(y-ay)*dy)/(dx*dx+dy*dy),0,1);
        return MathF.Sqrt((x-ax-t*dx)*(x-ax-t*dx)+(y-ay-t*dy)*(y-ay-t*dy))-r;
    }
    static float Oval(float x,float y,float cx,float cy,float rx,float ry)=>(MathF.Sqrt((x-cx)*(x-cx)/(rx*rx)+(y-cy)*(y-cy)/(ry*ry))-1)*MathF.Min(rx,ry);
    /// <summary>How far a point is from the body, and a number above 0 where a pale line runs over it.</summary>
    static (float Far,float Line) Body(int place,float x,float y)
    {
        float far=999,line=0;
        void Add(float d)=>far=MathF.Min(far,d);
        switch(place){
            case 0:
                // A side, with ribs under the skin.
                Add(Capsule(x,y,60,330,640,196,78));
                float along=(x-60)*.974f-(y-330)*.225f,across=(x-60)*.225f+(y-330)*.974f;
                line=MathF.Abs(Mathf.PosMod(along+across*across*.006f,46)-23)<3.2f && MathF.Abs(across)<58?1:0;
                break;
            case 1:
                // A hand, laid flat against the ice from below. Six fingers.
                Add(Oval(x,y,410,40,74,86));
                for(int i=0;i<6;i++){
                    float a=(i-2.5f)*.27f,s=MathF.Sin(a),c=MathF.Cos(a),long1=112+12*(2.5f-MathF.Abs(i-2.5f)),kx=410+s*70+(i-2.5f)*7,ky=70+c*52;
                    Add(Capsule(x,y,kx,ky,kx+s*long1*.55f,ky+c*long1*.6f,11));
                    Add(Capsule(x,y,kx+s*long1*.55f,ky+c*long1*.6f,kx+s*long1*.9f,ky+c*long1*1.25f,8));
                    if(Oval(x,y,kx+s*long1*.55f,ky+c*long1*.6f,9,5)<0 || Oval(x,y,kx+s*long1*.89f,ky+c*long1*1.23f,5,8)<0)line=1;
                }
                break;
            case 2:
                // An eye. It is closed.
                Add(Oval(x,y,604,262,170,92));
                float lid=262+24*(1-(x-604)*(x-604)/(118f*118f));
                if(MathF.Abs(x-604)<118 && MathF.Abs(y-lid)<2.6f)line=1.4f;
                if(MathF.Abs(x-604)<96 && MathF.Abs(y-lid+32-(x-604)*(x-604)*.0016f)<1.6f)line=1;
                for(int i=-4;i<5;i++)if(Capsule(x,y,604+i*23,264+24*(1-i*i*.038f),604+i*29,284+24*(1-i*i*.05f),1.6f)<0)line=1;
                break;
            case 3:
                // A back. The bones go on to the south and do not end.
                Add(Capsule(x,y,410,600,404,300,56));Add(Capsule(x,y,404,300,250,236,46));Add(Capsule(x,y,250,236,40,262,34));
                for(int i=0;i<9;i++){
                    float px=i<5?407:404-(i-4)*42,py=i<5?512-i*46:290-(i-4)*15;
                    if(i<5?MathF.Abs(y-py)<5 && MathF.Abs(x-px)<30-MathF.Abs(y-py):MathF.Abs(x-px)<5 && MathF.Abs(y-py)<24)line=1;
                }
                break;
            case 4:
                // It has curled up, all the way around.
                float ring=MathF.Sqrt((x-470)*(x-470)*.42f+(y-262)*(y-262)*1.5f);
                Add(MathF.Abs(ring-118)-42);
                line=MathF.Abs(MathF.Sin(MathF.Atan2(y-262,(x-470)*.6f)*17))<.13f && MathF.Abs(ring-118)<30?1:0;
                break;
        }
        return (far,line);
    }
    static readonly Dictionary<(string,int),Image> known=new();
    /// <summary>A picture to lay over the ice. Place -1 is the empty bottom of the lake.</summary>
    internal static Image Picture(string area,bool[] ice,int place)
    {
        if(known.TryGetValue((area,place),out var image))return image;
        image=Image.CreateEmpty(W,H,false,Image.Format.Rgba8);
        var random=new Random(place*31+7);
        // How far each pixel lies from the shore. The ice is white there, and hides more.
        var shore=new int[W*H];
        for(int i=0;i<shore.Length;i++)shore[i]=!ice[i]?0:i<W || i%W==0?20:Math.Min(20,1+Math.Min(shore[i-1],shore[i-W]));
        for(int i=shore.Length-1;i>=0;i--)if(shore[i]>0)shore[i]=Math.Min(shore[i],1+Math.Min(i%W==W-1?20:shore[i+1],i>=W*(H-1)?20:shore[i+W]));
        for(int y=0;y<H;y++)for(int x=0;x<W;x++){
            int off=shore[y*W+x];
            if(off<4)continue;
            float thick=off<7?.35f:off<11?.6f:off<16?.82f:1;
            float wave=MathF.Sin(x*.045f+y*.03f)*4+MathF.Sin(x*.11f-y*.07f)*2,shade=(x+y*3)%4*.035f;
            if(place<0){
                // The bottom: stones everywhere, except where it lay.
                float bed=Capsule(x,y,60,330,660,200,72)+wave*2;
                image.SetPixel(x,y,new Color(bed<0?"2b5a72":"173e58",((bed<0?.62f:.72f)-(MathF.Abs(bed)<3?.2f:0))*thick));
                continue;
            }
            var (far,line)=Body(place,x,y);
            far+=wave;
            float dark=far<-16?.8f:far<-6?.66f:far<5?.48f:far<18?.3f:.2f;
            image.SetPixel(x,y,line>0 && far<-4?new Color("4b86a0",(line>1.2f?.75f:.5f)*thick):new Color("071c33",(dark-(far is >-24 and <24?shade:0))*thick));
        }
        if(place<0)for(int n=0;n<420;n++){
            int x=random.Next(6,W-8),y=random.Next(6,H-6),r=random.Next(1,4);
            if(Capsule(x,y,60,330,660,200,80)<0 || image.GetPixel(x,y).A<.1f || image.GetPixel(Math.Min(W-1,x+r+3),y).A<.1f)continue;
            for(int j=0;j<=r;j++)for(int i=-r-j/2;i<=r;i++)image.SetPixel(x+i,y+j,new Color(j==0?"7fb0bd":"3f7389",.8f));
        }
        return known[(area,place)]=image;
    }
}

internal sealed partial class ThirdLandscape
{
    /// <summary>A step and a mat, in front of a wall. The clean patch above them is as big as a door.</summary>
    void NoDoor()
    {
        const int x=531,y=178;
        for(int j=0;j<40;j++)for(int i=-10;i<11;i++)if((i+j)%2==0 || MathF.Abs(i)<8)canvas.Tint(x+i,y-41+j,Canvas.Ink("a9bccb"),.22f);
        B(x-17,y-1,35,8,Ink);B(x-16,y,33,6,"8fa6b8");B(x-16,y,33,2,"d5ecf3");
        B(x-11,y+8,23,8,Ink);B(x-10,y+9,21,6,"8a3f42");B(x-10,y+9,21,1,"b85f55");for(int i=0;i<21;i+=3)B(x-10+i,y+15,1,2,"b85f55");
    }
    void Signpost()
    {
        B(-3,-52,7,53,Ink);B(-2,-51,5,52,"6d4438");B(-2,-51,2,52,"a0664f");B(-4,-55,9,5,Snow);
        void Arm(int y,int side){
            for(int j=0;j<9;j++){int w=26-Math.Abs(j-4);B(side<0?-w-1:1,y+j,w+1,1,j is 0 or 8?Ink:"a87452");}
            B(side<0?-22:4,y,18,1,Snow);for(int i=0;i<4;i++)B(side<0?-20+i*4:6+i*4,y+3,2,3,"3a262a");
        }
        Arm(-47,1);Arm(-36,-1);
        // The blank arm. It points down.
        for(int j=0;j<27;j++){int w=j<20?4:(27-j)/2;B(7-w,-25+j,2*w+1,1,Ink);if(w>1)B(8-w,-25+j,2*w-1,1,j<2?Snow:"bf9168");}
        E(0,1,12,3,Snow);
    }
    void Fox()
    {
        // The block: a lit top, a front to look through and a dark side to the right. Two corners have chipped off.
        for(int j=0;j<40;j++){
            int left=j<5?-20-j:-25,right=j<5?25-(5-j)/2:25;
            if(j>33)left+=(j-33)/2+1;
            if(j<8)right-=Math.Max(0,6-j);
            B(left,-40+j,right-left+1,1,Ink);
            if(j is 0 or 39)continue;
            if(j<6){B(left+1,-40+j,right-left-1,1,j<2?"effdff":"b9e3ee");continue;}
            B(left+1,-40+j,right-left-1,1,j<16?"6fb4cd":j<29?"62a6c2":"5597b5");
            B(left+1,-40+j,1,1,"cdeef6");
            B(20,-40+j,right-20,1,j<22?"3f7ea0":"356f91");B(19,-40+j,1,1,"8fd0e2");
        }
        L(-20,-34,18,-34,"dff6fb");
        const string dark="6f3f42",body="a8604a",lit="cc7f5a",pale="d9cfc6";
        // The tail goes up behind it, to a pale tip.
        L(-14,-10,-19,-15,dark,6);L(-19,-14,-22,-22,dark,6);L(-14,-11,-18,-15,body,4);L(-19,-15,-22,-22,body,5);L(-19,-15,-22,-21,lit);
        B(-23,-26,6,5,pale);B(-22,-28,4,2,pale);B(-21,-29,2,1,pale);B(-18,-26,1,4,"a9b3b8");B(-22,-21,1,1,pale);B(-20,-21,1,1,pale);
        // Far legs, then haunch, belly and chest, then the near legs.
        foreach(int x in new[]{-5,9}){L(x,-13,x+3,-8,"54353f",2);L(x+3,-8,x+7,-3,"54353f",2);}
        L(-11,-15,6,-23,dark,8);E(-9,-13,6,6,dark);E(-9,-14,5,5,body);E(-11,-17,2,1,lit);
        L(-8,-17,6,-24,body,6);L(-6,-18,6,-25,lit,2);E(6,-20,4,5,body);E(9,-18,1,4,pale);
        foreach(int x in new[]{-11,3}){L(x,-12,x+3,-8,dark,3);L(x,-12,x+3,-8,body,2);L(x+3,-8,x+7,-4,dark,2);B(x+7,-4,4,2,dark);}
        // Neck and head, with the muzzle to the right.
        L(7,-24,11,-27,body,6);B(12,-22,5,1,dark);E(13,-26,5,4,body);E(11,-28,3,2,lit);
        L(16,-24,20,-23,pale,3);L(15,-26,19,-25,body,2);B(20,-24,1,2,Ink);
        foreach(int x in new[]{10,15}){B(x+1,-33,1,1,dark);B(x,-32,3,2,body);B(x-1,-30,4,3,body);B(x+1,-31,1,3,dark);B(x,-32,1,3,lit);}
        B(14,-27,2,1,Ink);
        // One pale band lies over all of it.
        for(int j=8;j<37;j++)for(int i=0;i<6;i++){
            int x=-1-j/2+i+(j<12?1:0);
            if(i!=4)canvas.Tint(x,-40+j,Canvas.Ink("cdeef6"),i==5?.16f:.26f);
        }
        foreach(var (x,y) in new[]{(-15,-31),(2,-31),(16,-13)}){B(x,y,2,1,"cdeef6");B(x,y+1,1,1,"cdeef6");}
        E(0,1,28,4,Snow);
    }
}

public partial class Room
{
    AudioStreamPlayer iceVoice;
    AudioStreamWav iceGroan;
    int heardPlace=-1;
    static readonly (int X,int Y)[] lakeFlags={(478,303),(534,300),(592,303),(646,299),(700,304),(752,300),(800,303)},townFlags={(26,303),(82,300),(136,304),(188,300)};
    void SmallFlag(int x,int y,bool old)
    {
        Box(x-1,y-21,3,22,"241c2c");Box(x,y-20,1,20,"b9896a");
        int wave=(int)(clock*4+x)%3;
        for(int j=0;j<7;j++)Box(x+2,y-20+j,11-j+(j%3==wave?1:0),1,old?j<2?"d8a09a":"a8646a":j<2?"ff8a6c":"cc3f45");
        Box(x-2,y,5,1,"eefcff");
    }
    void ReachStands(string area,Action<int,Action> stand)
    {
        var flags=area=="watch"?lakeFlags:area=="greyhold"?townFlags:Array.Empty<(int X,int Y)>();
        if(visit.Progress.Blessed)flags=Array.Empty<(int X,int Y)>();
        foreach(var (x,y) in flags)stand(y,()=>SmallFlag(x-cx,y-cy,area=="watch" && x<600));
        if(area=="greyhold" && visit.LakeClear && !visit.Progress.Blessed)stand(336,()=>SmallFlag(446-cx,336-cy,false));
        if(visit.OnDarkIce)foreach(var mark in visit.ShapeMarks.ToArray())stand((int)mark.Y,()=>SmallFlag((int)mark.X-cx,(int)mark.Y-cy,false));
    }
    /// <summary>The ice of the lake, before anybody stands on it.</summary>
    void DarkIce()
    {
        if(!visit.OnDarkIce || section is not FracturedLands {Ice:{} ice})return;
        string area=visit.Progress.Area;
        // There is no lake bed in the caverns, only rock.
        int place=visit.LakeClear?-1:visit.ShapePlace;
        frame.BlendRect(BelowIce.Picture(area,ice,place),new(cx+View.Left,cy+View.Top,View.Width,View.Height),new(View.Left,View.Top));
        if(heardPlace!=place){
            // The ice groans a moment after. By then it is over.
            if(heardPlace>=0 && place>=0 && !titleActive){
                if(iceVoice==null){iceVoice=new AudioStreamPlayer{Bus="Effects"};AddChild(iceVoice);iceGroan=OneShot(2.4f,Groan);}
                iceVoice.Stream=iceGroan;iceVoice.VolumeDb=-7;iceVoice.PitchScale=.85f+place*.07f;iceVoice.Play();
            }
            heardPlace=place;
        }
    }
    static void Groan(float[] s)
    {
        // A long low note that slides down, and two cracks that run away over the lake.
        float turn=0,edge=0;
        for(int i=(int)(.5f*SoundRate);i<s.Length;i++){
            float t=i/(float)SoundRate-.5f;
            turn+=(74-22*t+3*MathF.Sin(t*23))/SoundRate;
            s[i]+=.3f*MathF.Min(1,t*5)*MathF.Exp(-t*2.2f)*(MathF.Sin(turn*MathF.Tau)+.4f*MathF.Sin(turn*3.02f*MathF.Tau));
        }
        foreach(float at in new[]{.42f,.78f})for(int i=0;i<SoundRate/3;i++){
            int k=(int)(at*SoundRate)+i;
            if(k>=s.Length)break;
            float t=i/(float)SoundRate;
            edge+=(1900*MathF.Exp(-t*9)+130)/SoundRate;
            s[k]+=.11f*MathF.Exp(-t*15)*MathF.Sin(edge*MathF.Tau);
        }
    }
    /// <summary>Held over the ice, the lens takes the frost away. Snow hides the rest for a moment.</summary>
    void OverIce()
    {
        if(!visit.OnDarkIce || section is not FracturedLands {Ice:{} ice})return;
        int x=(int)visit.Feet.X-cx,y=(int)visit.Feet.Y-cy;
        if(visit.Holds(Visit.IceLens) && visit.Hero.Fight is not {Cleared:false}){
            var under=BelowIce.Picture(visit.Progress.Area,ice,visit.LakeClear?-1:visit.ShapePlace);
            for(int j=-24;j<=24;j++)for(int i=-34;i<=34;i++){
                float r=i*i/1156f+j*j/576f;
                if(r>1)continue;
                int u=x+i+cx,v=y+j+cy;
                if(u<0 || v<0 || u>=under.GetWidth() || v>=under.GetHeight())continue;
                var c=under.GetPixel(u,v);
                if(c.A<.05f)continue;
                if(r>.9f)frame.Tint(x+i,y+j,Canvas.Ink("eafcff"),.7f);
                else frame.Tint(x+i,y+j,c.B>.45f?c.Lightened(.35f):c,.78f);
            }
        }
        float snow=visit.Squall;
        if(snow<=0)return;
        var white=Canvas.Ink("dcebf4");
        for(int b=View.Top;b<View.Bottom;b++)for(int a=View.Left;a<View.Right;a++){
            float drift=MathF.Sin((a+cx)*.031f+b*.05f-clock*9)*.16f+MathF.Sin(a*.013f-b*.021f-clock*5)*.14f;
            float cover=snow*1.75f-.45f+drift;
            if(cover>.04f)frame.Tint(a,b,white,MathF.Min(cover,.98f));
        }
    }
    bool ReachOddity(string name,int x,int y)
    {
        if(name==Visit.Flags){
            frame.Contact(x,y,12,3,.5f);
            for(int i=0;i<5;i++)Stroke(x-11+i,y-2-i,x+10+i,y-4-i,1,i%2==0?"b9896a":"7a5444");
            for(int i=0;i<4;i++){Box(x-14+i*2,y-9+i*2,9,5,"241c2c");Box(x-13+i*2,y-8+i*2,7,3,i%2==0?"ff8a6c":"cc3f45");}
            Box(x+3,y-9,3,9,"241c2c");Box(x+4,y-8,1,7,"e8cfa4");
            return true;
        }
        if(name!=Visit.IceLens)return false;
        frame.Contact(x,y,9,3,.4f);
        Oval(x,y-8,9,8,"1c3a5c");Oval(x,y-8,8,7,"8fd0e2");Oval(x,y-8,6,5,"2b5a7c");Oval(x-2,y-10,3,2,"effdff");
        frame.Glow(x,y-8,20,15,Canvas.Ink("9de9ff"),.3f+.15f*MathF.Sin(clock*2));
        return true;
    }
}

internal sealed partial class ThirdHall
{
    /// <summary>A window of clear ice in the floor. They watched it from here.</summary>
    void FloorWindow()
    {
        if(room.Guardian!="")return;
        int seed=room.X*3-room.Y*5+7;
        for(int y=-62;y<=62;y++)for(int x=-88;x<=88;x++){
            float r=x*x/(88f*88)+y*y/(62f*62);
            if(r>1)continue;
            int a=240+x,b=145+y;
            if(r>.93f){sheet.Tint(a,b,Canvas.Ink("9dc6dc"),.35f);continue;}
            sheet.Tint(a,b,Canvas.Ink("0c2742"),.55f);
            if(open)continue;
            // One long curve of it goes through under each room.
            float turn=seed*.9f,along=x*MathF.Cos(turn)+y*MathF.Sin(turn),across=-x*MathF.Sin(turn)+y*MathF.Cos(turn)+10*MathF.Sin(along*.035f+seed);
            if(MathF.Abs(across)>27)continue;
            sheet.Tint(a,b,Canvas.Ink("030d1c"),MathF.Abs(across)<21?.6f:.3f);
            if(MathF.Abs(Mathf.PosMod(along+across*across*.02f,22)-11)<1.3f && MathF.Abs(across)<18)sheet.Tint(a,b,Canvas.Ink("3f7896"),.4f);
        }
    }
}
