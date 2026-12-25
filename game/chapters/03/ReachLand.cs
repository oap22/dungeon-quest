using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Godot;
using System.Numerics;
using System.Threading.Tasks;
using V=System.Numerics.Vector2;
using System.Runtime.CompilerServices;

/// <summary>What lies under the ice. Each picture shows another part of the same body, because it is never all there.</summary>
static class BelowIce
{
    const int W=Visit.District.Width,H=Visit.District.Height;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static float Capsule(float x,float y,float ax,float ay,float bx,float by,float r)
    {
        float dx=bx-ax,dy=by-ay,t=Math.Clamp(((x-ax)*dx+(y-ay)*dy)/(dx*dx+dy*dy),0,1);
        return MathF.Sqrt((x-ax-t*dx)*(x-ax-t*dx)+(y-ay-t*dy)*(y-ay-t*dy))-r;
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static float Oval(float x,float y,float cx,float cy,float rx,float ry)=>(MathF.Sqrt((x-cx)*(x-cx)/(rx*rx)+(y-cy)*(y-cy)/(ry*ry))-1)*MathF.Min(rx,ry);
    /// <summary>How far a point is from the body, and a number above 0 where a pale line runs over it.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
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
    static readonly ConcurrentDictionary<(string,int),Lazy<Canvas>> known=new();
    static readonly ConcurrentDictionary<string,Lazy<int[]>> shores=new();
    internal static bool Known(string area,int place)=>known.ContainsKey((area,place));
    // The engine's own rounding of a colour.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static uint Ink(Color c)=>Byte(c.R)|Byte(c.G)<<8|Byte(c.B)<<16|Byte(c.A)<<24;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static uint Byte(float v)=>(uint)Math.Clamp(v*255.0,0,255);
    /// <summary>A picture to lay over the ice. Place -1 is the empty bottom of the lake.</summary>
    internal static Canvas Picture(string area,bool[] ice,int place)=>Promise(area,ice,place).Value;
    static Lazy<Canvas> Promise(string area,bool[] ice,int place)=>
        known.TryGetValue((area,place),out var made)?made:known.GetOrAdd((area,place),new Lazy<Canvas>(()=>Paint(shores.GetOrAdd(area,new Lazy<int[]>(()=>Shore(ice))).Value,place)));
    /// <summary>Paint a picture on another thread, before the shape moves there.</summary>
    internal static void Ahead(string area,bool[] ice,int place,Shelf shelf)
    {
        if(known.ContainsKey((area,place)))return;
        var next=Promise(area,ice,place);
        shelf.Soon(()=>_=next.Value);
    }
    /// <summary>How far each pixel lies from the shore. The ice is white there, and hides more.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static int[] Shore(bool[] ice)
    {
        var shore=new int[W*H];
        for(int i=0;i<shore.Length;i++)shore[i]=!ice[i]?0:i<W || i%W==0?20:Math.Min(20,1+Math.Min(shore[i-1],shore[i-W]));
        for(int i=shore.Length-1;i>=0;i--)if(shore[i]>0)shore[i]=Math.Min(shore[i],1+Math.Min(i%W==W-1?20:shore[i+1],i>=W*(H-1)?20:shore[i+W]));
        return shore;
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static Canvas Paint(int[] shore,int place)
    {
        var image=new Canvas(W,H);
        var to=image.Pixels;
        var random=new Random(place*31+7);
        Color lying=new("2b5a72"),empty=new("173e58"),mark=new("4b86a0"),deep=new("071c33");
        // Each row stands alone.
        Parallel.For(0,H,[MethodImpl(MethodImplOptions.AggressiveOptimization)](y)=>{for(int x=0;x<W;x++){
            int off=shore[y*W+x];
            if(off<4)continue;
            float thick=off<7?.35f:off<11?.6f:off<16?.82f:1;
            float wave=MathF.Sin(x*.045f+y*.03f)*4+MathF.Sin(x*.11f-y*.07f)*2,shade=(x+y*3)%4*.035f;
            if(place<0){
                // The bottom: stones everywhere, except where it lay.
                float bed=Capsule(x,y,60,330,660,200,72)+wave*2;
                to[y*W+x]=Ink(new Color(bed<0?lying:empty,((bed<0?.62f:.72f)-(MathF.Abs(bed)<3?.2f:0))*thick));
                continue;
            }
            var (far,line)=Body(place,x,y);
            far+=wave;
            float dark=far<-16?.8f:far<-6?.66f:far<5?.48f:far<18?.3f:.2f;
            to[y*W+x]=Ink(line>0 && far<-4?new Color(mark,(line>1.2f?.75f:.5f)*thick):new Color(deep,(dark-(far is >-24 and <24?shade:0))*thick));
        }});
        if(place<0)for(int n=0;n<420;n++){
            int x=random.Next(6,W-8),y=random.Next(6,H-6),r=random.Next(1,4);
            if(Capsule(x,y,60,330,660,200,80)<0 || (to[y*W+x]>>24)/255f<.1f || (to[y*W+Math.Min(W-1,x+r+3)]>>24)/255f<.1f)continue;
            for(int j=0;j<=r;j++)for(int i=-r-j/2;i<=r;i++)to[(y+j)*W+x+i]=Ink(new Color(j==0?"7fb0bd":"3f7389",.8f));
        }
        return image;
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
        for(int j=0;j<40;j++){int w=j<5?20+j:25;B(-w,-40+j,2*w+1,1,Ink);B(1-w,-40+j,2*w-1,1,j<3?"effdff":j%13==5?"8fd0e2":"6fb4cd");}
        L(-14,-10,8,-24,"7a3b2c",9);L(-13,-10,8,-24,"c8683c",7);E(13,-25,6,5,"c8683c");L(16,-24,21,-22,"f3dcc0",3);
        B(10,-33,3,5,"c8683c");B(15,-33,3,5,"c8683c");L(-15,-8,-22,-20,"c8683c",5);B(-23,-24,5,5,"f3e6d6");
        foreach(int x in new[]{-10,-5,4,8})L(x,-9,x+7,-3,"5a2f2a",2);
        B(14,-27,2,2,Ink);
        for(int j=0;j<34;j+=2)B(-22,-36+j,2,1,"effdff");L(6,-38,18,-28,"cdeef6",2);
        E(0,1,28,4,Snow);
    }
}

public partial class Room
{
    AudioStreamPlayer iceVoice;
    Lazy<AudioStreamWav> iceGroan;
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
    (string Area,int Place) iceAhead;
    partial void IceAhead(string area)
    {
        if(area is not ("watch" or "caverns"))return;
        int place=visit.LakeClear?-1:visit.ShapePlace;
        if(iceAhead==(area,place) || BelowIce.Known(area,place))return;
        iceAhead=(area,place);
        Lands.After(LandNow(area),land=>{if(land.Ice!=null)BelowIce.Picture(area,land.Ice,place);},art);
    }
    /// <summary>The ice of the lake, before anybody stands on it.</summary>
    void DarkIce()
    {
        if(!visit.OnDarkIce || ground.Ice is not {} ice)return;
        string area=visit.Progress.Area;
        // There is no lake bed in the caverns, only rock.
        int place=visit.LakeClear?-1:visit.ShapePlace;
        frame.BlendRect(BelowIce.Picture(area,ice,place),new(cx+View.Left,cy+View.Top,View.Width,View.Height),new(View.Left,View.Top));
        if(art.Eager && !visit.LakeClear)BelowIce.Ahead(area,ice,visit.NextShape,art);
        // Another thread mixes the sound, because the ice stays quiet at first.
        if(iceGroan==null && !visit.LakeClear){
            var mixed=iceGroan=new(()=>OneShot(2.4f,Groan));
            if(art.Eager)art.Soon(()=>_=mixed.Value);
        }
        if(heardPlace!=place){
            // The ice groans a moment after. By then it is over.
            if(heardPlace>=0 && place>=0 && !titleActive){
                if(iceVoice==null){iceVoice=new AudioStreamPlayer{Bus="Effects"};AddChild(iceVoice);}
                iceVoice.Stream=iceGroan.Value;iceVoice.VolumeDb=-7;iceVoice.PitchScale=.85f+place*.07f;iceVoice.Play();
            }
            heardPlace=place;
        }
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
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
        if(!visit.OnDarkIce || ground.Ice is not {} ice)return;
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
        var white=new Vector<uint>(Canvas.Bits("dcebf4"));
        static Vector<float> F(float v)=>new(v);
        static bool Near(Vector<float> a,float b)=>Vector.LessThanAny(Vector.Abs(a-F(b)),F(3e-6f));
        var to=frame.Pixels;
        float now=clock*9,later=clock*5,base1=snow*1.75f-.45f;
        for(int b=View.Top,row=0;b<View.Bottom;b++,row+=View.Width)for(int x1=0;x1<View.Width;x1+=Vector<float>.Count){
            var a=F(View.Left+x1)+Wave.Steps;
            Vector<float> one=(a+F(cx))*.031f+F(b*.05f)-F(now),two=a*.013f-F(b*.021f)-F(later);
            var cover=F(base1)+(Wave.Near(one)*.16f+Wave.Near(two)*.14f);
            // Close to a whole step the quick sine could fall on the wrong side.
            var part=cover*256;
            if(Near(cover,.04f) || Vector.LessThanAny(Vector.Abs(part-Vector.ConvertToSingle(Vector.ConvertToInt32(part+F(.5f)))),F(1e-3f)))
                cover=F(base1)+(Wave.Exact(one)*.16f+Wave.Exact(two)*.14f);
            var seen=Vector.GreaterThan(cover,F(.04f));
            if(seen==Vector<int>.Zero)continue;
            var weight=Vector.AsVectorUInt32(Vector.ConvertToInt32(Vector.Min(cover,F(.98f))*256)&seen);
            Canvas.Mix(new Vector<uint>(to,row+x1),white,weight).CopyTo(to,row+x1);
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
