using Godot;
using System;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System.Numerics;
using V=System.Numerics.Vector2;

// The live parts of the hall at the bottom of the mine: the stars, the heart, the forges and what moves in the air.
public partial class Room
{
    readonly record struct Star(short X,short Y,byte Size,bool Below,uint Bright,uint Dim,float Phase);
    Star[] skyStars;
    static readonly float[] openRing=new float[4];
    /// <summary>Every star in the hall. Some shine up from the floor, because the stone is worn smooth.</summary>
    /// <param name="lit">How bright each place in the sky is. Null leaves all of them on.</param>
    /// <param name="shut">1 closes every star, as an eye closes.</param>
    void StarSky(Func<V,float> lit=null,float shut=0)
    {
        if(skyStars==null){
            var pick=new Random(4711);
            var all=new Star[620];
            for(int i=0;i<all.Length;i++){
                int x=pick.Next(View.Left,View.Right),y=pick.Next(View.Top,View.Bottom),roll=pick.Next(100);
                bool below=HeartRing.Edge(new(x,y))>1;
                var (bright,dim)=(roll%5) switch{0=>("ffd8a0","8a6a50"),1=>("ffb080","7a4a3c"),2=>("ffffff","8890b8"),_=>("b4ccff","54669c")};
                all[i]=new((short)x,(short)y,(byte)(roll<4?3:roll<16?2:1),below,Canvas.Bits(bright),Canvas.Bits(dim),(float)pick.NextDouble()*6.28f);
            }
            skyStars=all;
        }
        foreach(var s in skyStars){
            float power=lit?.Invoke(new(s.X,s.Y))??1;
            if(power<.08f)continue;
            bool high=power>.45f && MathF.Sin(clock*(1.2f+s.Phase*.3f)+s.Phase*7)>-.55f;
            uint ink=high?s.Bright:s.Dim;
            if(shut>0){
                // The lid comes down over the light, and only a line is left.
                if(shut<.85f && s.Size>1){frame.FillRect(s.X-s.Size,s.Y,2*s.Size+1,1,ink);}
                continue;
            }
            if(s.Below){
                // A reflection is long and weak.
                frame.Tint(s.X,s.Y,ink,(int)((high?.5f:.28f)*256));
                if(s.Size>1){frame.Tint(s.X,s.Y+1,ink,(int)(.26f*256));frame.Tint(s.X,s.Y-1,ink,(int)(.26f*256));frame.Tint(s.X,s.Y+2,ink,(int)(.12f*256));}
                continue;
            }
            frame.FillRect(s.X,s.Y,1,1,ink);
            if(s.Size>1){uint c=s.Dim;frame.FillRect(s.X-1,s.Y,1,1,c);frame.FillRect(s.X+1,s.Y,1,1,c);frame.FillRect(s.X,s.Y-1,1,1,c);frame.FillRect(s.X,s.Y+1,1,1,c);}
            if(s.Size>2 && high){uint c=s.Dim;frame.FillRect(s.X-2,s.Y,1,1,c);frame.FillRect(s.X+2,s.Y,1,1,c);frame.FillRect(s.X,s.Y-3,1,2,c);frame.FillRect(s.X,s.Y+2,1,1,c);}
        }
    }
    static readonly (int,int,float)[] vessels={(-13,-46,4.2f),(12,52,4.6f),(-3,-14,5.4f),(7,20,3.2f),(-19,-84,2.6f),(20,92,2.8f)};
    static readonly uint vesselHot=Canvas.Bits("ffb060"),vesselLit=Canvas.Bits("8a3c48"),vesselMid=Canvas.Bits("642a40"),vesselLow=Canvas.Bits("431c34"),vesselDark=Canvas.Bits("2a1228"),flameLow=Canvas.Bits("ffd080"),flameHigh=Canvas.Bits("ff7a34");
    // From the coldest tone of the heart to the hottest, and where each one ends.
    static readonly uint[] heartTones={Canvas.Bits("4c1a1c"),Canvas.Bits("86301f"),Canvas.Bits("c25628"),Canvas.Bits("ea8638"),Canvas.Bits("fbb562"),Canvas.Bits("ffd796"),Canvas.Bits("ffecc4"),Canvas.Bits("fffaea")};
    static readonly float[] heartSteps={.08f,.22f,.36f,.5f,.64f,.8f,.95f};
    /// <summary>The heart. It is a star that beats, and it hangs from its own vessels.</summary>
    /// <param name="beat">0 at rest, 1 at the top of a beat.</param>
    /// <param name="power">How much heat is left in it.</param>
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void StarHeart(float beat,float power=1)
    {
        int cx=(int)HeartRing.Heart.X,cy=(int)HeartRing.Heart.Y;
        float r=25+2.2f*beat;
        // Vessels run up out of sight. The beat climbs them.
        foreach(var (u,bend,thick) in vessels)
            for(int j=0;j<110;j++){
                float t=j/109f,x=cx+u*(1-t*.4f)+bend*t*t+3*MathF.Sin(t*7+u),y=cy-13-t*92,w=thick*(1-t*.35f)+(MathF.Sin(t*9-clock*5+u)>.8f?1:0);
                bool pulse=((t*2-clock*.9f+u*.01f)%1+1)%1<.13f;
                for(float k=-w;k<=w;k++){
                    float q=k/w;
                    frame.FillRect((int)(x+k),(int)y,1,1,pulse&&MathF.Abs(q)<.5f?vesselHot:q<-.55f?vesselLit:q<.2f?vesselMid:q<.65f?vesselLow:vesselDark);
                }
            }
        // Light first, so that the ball sits inside it.
        frame.Glow(cx,cy,118,92,Canvas.Ink("ff9a50"),(.30f+.16f*beat)*power);
        frame.Glow(cx,cy,62,56,Canvas.Ink("ffd090"),(.5f+.25f*beat)*power);
        for(int i=0;i<26;i++){
            // Thin flames stand on the surface.
            float a=i*MathF.Tau/26+.1f*MathF.Sin(clock+i),h=(4+5*(.5f+.5f*MathF.Sin(clock*3+i*2.1f)))*power;
            for(float k=0;k<h;k+=.7f){float x=cx+(r+k)*MathF.Cos(a+k*.02f),y=cy+(r+k)*MathF.Sin(a+k*.02f);frame.Tint((int)x,(int)y,k<h*.5f?flameLow:flameHigh,(int)(Math.Clamp(.8f-.6f*k/h,0,1)*256));}
        }
        int reach=(int)r+1;
        // The ball hangs well inside the picture.
        int step=Vector<float>.Count;
        bool quick=clock<Waves.Far;
        for(int j=-reach;j<=reach;j++){
            var row=frame.Pixels.AsSpan((cy+j+frame.OffsetY)*frame.Width+cx-reach+frame.OffsetX,2*reach+1);
            int i=-reach;
            if(quick)for(;i+step<=reach+1;i+=step){
                var ink=HeartRow(i,j,r,beat,power,new(row[(i+reach)..]),out bool close);
                if(close)for(int k=0;k<step;k++)HeartDot(i+k,j,r,beat,power,ref row[i+k+reach]);
                else ink.CopyTo(row[(i+reach)..]);
            }
            for(;i<=reach;i++)HeartDot(i,j,r,beat,power,ref row[i+reach]);
        }
        // Sparks fall upward, like the ash in the rest of the mine.
        for(int i=0;i<34;i++){
            float t=(clock*(.10f+i%5*.02f)+i*.137f)%1,a=i*2.39f;
            int x=cx+(int)((r+4+i%7*7)*MathF.Cos(a)+5*MathF.Sin(clock+i)),y=cy+(int)((r*.7f)*MathF.Sin(a))+34-(int)(t*104);
            Box(x,y,1,i%4==0?2:1,t>.8f?"7a3a30":i%3==0?"ffd9a0":"ff8a48");
        }
    }
    /// <summary>One pixel of the ball.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void HeartDot(int i,int j,float r,float beat,float power,ref uint pixel)
    {
        float d=(i*i+j*j)/(r*r);
        if(d>1)return;
        float z=MathF.Sqrt(1-d),nx=i/r,ny=j/r;
        // Slow currents roll across the ball.
        float a=nx/(z+.55f)*3.1f+clock*.13f,b=ny/(z+.55f)*3.1f;
        float w=MathF.Sin(a*1.7f+MathF.Sin(b*2.1f+clock*.4f)*1.3f)+MathF.Sin(b*2.6f-a+MathF.Sin(a*3.1f)*.9f+clock*.23f);
        float vein=MathF.Abs(MathF.Sin(a*2.3f+1.4f*MathF.Sin(b*1.9f+1)))+.35f*MathF.Abs(MathF.Sin(b*4+a));
        float grain=((240+i&1)*2+(52+j&1)*3&3)*.06f;
        float heat=.34f+z*.42f+w*.12f-(nx+ny)*.13f+beat*.12f+grain-(1-power)*.45f;
        if(vein<.13f+.08f*beat)heat-=.3f;
        int tone=0;
        while(tone<heartSteps.Length && heat>heartSteps[tone])tone++;
        pixel=heartTones[tone];
    }
    /// <summary>The same sum for a strip of pixels.</summary>
    /// <param name="close">True if a pixel is too near a step between two tones to trust the quick sines.</param>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    Vector<uint> HeartRow(int i,int j,float r,float beat,float power,Vector<uint> under,out bool close)
    {
        Vector<float> X=Waves.Steps+new Vector<float>(i),one=Vector<float>.One,edge=new(5e-5f);
        Vector<float> F(float v)=>new(v);
        close=false;
        var d=(X*X+F(j*j))/F(r*r);
        var inside=Vector.LessThanOrEqual(d,one);
        if(Vector.EqualsAll(inside,Vector<int>.Zero))return under;
        var z=Vector.SquareRoot(Vector.Max(Vector<float>.Zero,one-d));
        var nx=X/F(r);float ny=j/r;
        var a=nx/(z+F(.55f))*3.1f+F(clock*.13f);var b=F(ny)/(z+F(.55f))*3.1f;
        var w=Waves.Sine(a*1.7f+Waves.Sine(b*2.1f+F(clock*.4f))*1.3f)+Waves.Sine(b*2.6f-a+Waves.Sine(a*3.1f)*.9f+F(clock*.23f));
        var vein=Vector.Abs(Waves.Sine(a*2.3f+1.4f*Waves.Sine(b*1.9f+one)))+.35f*Vector.Abs(Waves.Sine(b*4+a));
        // The pattern of a row repeats every two pixels.
        float even=((240+i&1)*2+(52+j&1)*3&3)*.06f,odd=((241+i&1)*2+(52+j&1)*3&3)*.06f;
        var half=Waves.Steps*.5f;
        var grain=Vector.ConditionalSelect(Vector.Equals(Vector.Floor(half),half),F(even),F(odd));
        var heat=F(.34f)+z*.42f+w*.12f-(nx+F(ny))*.13f+F(beat*.12f)+grain-F((1-power)*.45f);
        var dry=F(.13f+.08f*beat);
        heat-=Vector.ConditionalSelect(Vector.LessThan(vein,dry),F(.3f),Vector<float>.Zero);
        var near=Vector.LessThan(Vector.Abs(vein-dry),edge);
        var ink=new Vector<uint>(heartTones[0]);
        for(int k=0;k<heartSteps.Length;k++){
            var over=heat-F(heartSteps[k]);
            near|=Vector.LessThan(Vector.Abs(over),edge);
            ink=Vector.ConditionalSelect(Vector.AsVectorUInt32(Vector.GreaterThan(over,Vector<float>.Zero)),new(heartTones[k+1]),ink);
        }
        close=!Vector.EqualsAll(near&inside,Vector<int>.Zero);
        return Vector.ConditionalSelect(Vector.AsVectorUInt32(inside),ink,under);
    }
    // Where the floor is stone, for every pixel of the arena and one row and column more.
    static bool[] ringStone;
    const int RingWide=Arena.Right-Arena.Left+1,RingHigh=Arena.Bottom-Arena.Top+1;
    static bool[] RingStone()
    {
        if(ringStone!=null)return ringStone;
        var all=new bool[RingWide*RingHigh];
        for(int y=0;y<RingHigh;y++)for(int x=0;x<RingWide;x++)all[y*RingWide+x]=HeartRing.Edge(new(x+Arena.Left,y+Arena.Top))>=0;
        return ringStone=all;
    }
    /// <summary>Warm light on the floor that swells with the beat.</summary>
    void HeartLight(float beat,float power=1)=>frame.Glow(240,120,210,120,Canvas.Ink("e8803c"),(.26f+.14f*beat)*power);
    /// <summary>Fire in the four forges. Heat runs from 1 down to 0, when they are dead.</summary>
    void StarForges(float heat)
    {
        foreach(var p in HeartRing.Anvils){
            int x=(int)p.X,y=(int)p.Y-27-HeartRing.ForgeBack;
            for(int i=0;i<34;i++){
                int u=x-11+i*7%23,v=y-2+i*5%5;
                float glow=heat-.25f+.4f*MathF.Sin(clock*3+i*1.9f);
                Box(u,v,2,1,heat<=.02f?"2a2634":glow>.7f?"ffd27a":glow>.3f?"f0803a":glow>0?"a83c24":"4a2028");
            }
            if(heat<=.02f){for(int i=0;i<3;i++){float t=(clock*.3f+i*.33f)%1;frame.Tint(x-4+i*4+(int)(3*MathF.Sin(t*5+i)),y-4-(int)(t*20),Canvas.Ink("8a90a8"),.4f*(1-t));}continue;}
            for(int i=-9;i<=9;i++){
                float h=heat*(10-MathF.Abs(i)*.75f)*(.75f+.4f*MathF.Sin(clock*9+i*1.7f)+.2f*MathF.Sin(clock*14+i*3.1f));
                for(int j=0;j<h;j++)Box(x+i,y-1-j,1,1,j<h*.3f?"fff0b8":j<h*.6f?"ffb648":j<h*.85f?"f0702c":"b03a24");
            }
            frame.Glow(x,y+4,54,38,Canvas.Ink("ff8a3c"),.5f*heat);
            for(int i=0;i<4;i++){float t=(clock*.7f+i*.25f+x*.01f)%1;Box(x-6+i*4+(int)(3*MathF.Sin(t*6+i)),y-6-(int)(t*26),1,1,t<.5f?"ffd27a":"e0602c");}
        }
    }
    /// <summary>The path of a dive. The stars on it go out, and an amber line shows its edge.</summary>
    /// <param name="progress">0 when the first star goes out, 1 when he comes through.</param>
    void DiveWarning(V from,V to,float progress)
    {
        var way=V.Normalize(to-from);var side=new V(-way.Y,way.X);
        float length=V.Distance(from,to),half=HeartRing.Body+3,seen=length*MathF.Min(1,progress*1.8f);
        var ground=RingStone();
        uint dark=Canvas.Bits("03030a");
        for(int y=Arena.Top;y<=Arena.Bottom;y++){
            // Only a part of the row can lie in the lane.
            int x0=Arena.Left,x1=Arena.Right;
            if(MathF.Abs(side.X)>.01f){
                float middle=from.X-(y-from.Y)*side.Y/side.X,reach=half/MathF.Abs(side.X)+2;
                x0=Math.Max(x0,(int)Math.Max(x0,middle-reach));x1=Math.Min(x1,(int)Math.Min(x1,middle+reach)+1);
            }
            for(int x=x0;x<=x1;x++){
            var d=new V(x,y)-from;
            float t=V.Dot(d,way),k=V.Dot(d,side);
            if(t<0||t>seen||MathF.Abs(k)>half || !ground[(y-Arena.Top)*RingWide+x-Arena.Left])continue;
            // The floor under him loses its light as well.
            float deep=.34f+.34f*progress-(MathF.Abs(k)>half-5?.15f:0);
            if(((x&1)*2+(y&1)*3&3)*.25f<deep*1.5f)frame.Tint(x,y,dark,(int)(Math.Clamp(deep,0,1)*256));
            }
        }
        for(float t=0;t<seen;t+=1){
            if((int)(t/7)%3==2 && !Late(progress))continue;
            for(int d=-1;d<=1;d+=2){
                var p=from+way*t+side*(d*half);
                if(HeartRing.Edge(p)>0)Box((int)p.X,(int)p.Y,Late(progress)?2:1,Late(progress)?2:1,Warning(progress));
            }
        }
    }
    static float DiveDark(V p,V from,V to,float progress)
    {
        var way=to-from;
        float length=way.Length(),t=V.Dot(p-from,way)/length;
        way/=length;
        float off=MathF.Abs((p.X-from.X)*way.Y-(p.Y-from.Y)*way.X);
        return t<length*progress*1.8f && off<HeartRing.Body+7?0:1;
    }
    /// <summary>Frost on the side that closes next: 1 right, 2 bottom, 3 left. The amber line is the exact edge of the ground he will take.</summary>
    void SqueezeWarning(int side,float progress)
    {
        const int step=HeartRing.Cell,wide=HeartRing.Wide,high=HeartRing.High;
        var taken=HeartRing.Taken(side);
        uint frost=Canvas.Bits("9ed4f0");
        int weight=(int)(Math.Clamp(.10f+.22f*progress,0,1)*256);
        bool At(int a,int b)=>a<0||b<0||a>=wide||b>=high||taken[b*wide+a];
        for(int b=0;b<high;b++)for(int a=0;a<wide;a++){
            if(!taken[b*wide+a])continue;
            int x=Arena.Left+a*step,y=Arena.Top+b*step;
            if(HeartRing.Edge(new(x,y))<0)continue;
            bool rim=!At(a-1,b)||!At(a+1,b)||!At(a,b-1)||!At(a,b+1);
            if(rim){Box(x,y,Late(progress)?3:2,2,Warning(progress));continue;}
            float h=Speck(a,b+300);
            for(int j=0;j<step;j++)for(int i=0;i<step;i++)frame.Tint(x+i,y+j,frost,weight);
            if(h>progress*.13f)continue;
            // Frost flowers open on the stone.
            int arm=2+(int)(h*37%3);
            for(int k=0;k<6;k++){float t=k*MathF.Tau/6+h*9;for(int j=0;j<=arm;j++)Box(x+(int)MathF.Round(j*MathF.Cos(t)),y+(int)MathF.Round(j*.75f*MathF.Sin(t)),1,1,j==0?"ffffff":j==arm?"7fb8dc":"d4f0fc");}
        }
    }
    /// <summary>Fire, sparks and dust on their way to his mouth.</summary>
    void DrinkSparks(V mouth,float strength)
    {
        foreach(var p in HeartRing.Anvils)for(int i=0;i<22;i++){
            float t=(clock*.55f+i/22f)%1,ease=t*t;
            var from=p+new V(-10+i*7%21,-30-HeartRing.ForgeBack);
            var mid=(from+mouth)*.5f+new V(0,-26+i%5*12);
            var at=from*(1-ease)*(1-ease)+mid*2*ease*(1-ease)+mouth*ease*ease;
            var next=from*(1-ease-.05f)*(1-ease-.05f)+mid*2*(ease+.05f)*(1-ease-.05f)+mouth*(ease+.05f)*(ease+.05f);
            if(i%4<4*strength)Stroke((int)at.X,(int)at.Y,(int)next.X,(int)next.Y,1,i%3==0?"ffe6a0":i%3==1?"ff9a3c":"c8502c");
        }
        for(int i=0;i<60;i++){
            // Air bends in from every side.
            float t=1-(clock*.8f+i*.0371f)%1,a=i*2.4f+t*1.6f,far=24+t*150;
            var at=mouth+new V(MathF.Cos(a)*far,MathF.Sin(a)*far*.62f);
            var to=mouth+new V(MathF.Cos(a-.10f)*(far-9),MathF.Sin(a-.10f)*(far-9)*.62f);
            for(float k=0;k<1;k+=.12f){var p=at+(to-at)*k;frame.Tint((int)p.X,(int)p.Y,Canvas.Ink("a8c8e8"),.35f*strength*(1-t*.6f));}
        }
        frame.Glow((int)mouth.X,(int)mouth.Y,34,28,Canvas.Ink("b080ff"),.5f*strength);
    }
    /// <summary>The cold breath: first the edge of the ground it will cover, then the cold itself.</summary>
    /// <param name="progress">0 to 1 while it is a warning. Above 1 it hurts.</param>
    void ColdBreath(V mouth,V aim,float progress)
    {
        bool now=progress>1;
        var ground=RingStone();
        Color line=Canvas.Ink(now?"ffffff":Warning(progress)),pale=Canvas.Ink("cfeeff"),white=Canvas.Ink("ffffff"),light=Canvas.Ink("d4f2ff"),blue=Canvas.Ink("8cc8ec"),deep=Canvas.Ink("5a9ccc");
        System.Threading.Tasks.Parallel.For(Arena.Top,Arena.Bottom+1,[MethodImpl(MethodImplOptions.AggressiveOptimization)](y)=>{
            bool left=false,here=HeartRing.Cold(new(Arena.Left,y),mouth,aim);
            for(int x=Arena.Left;x<=Arena.Right;x++){
                var p=new V(x,y);
                bool right=HeartRing.Cold(new(x+1,y),mouth,aim),cold=here,edge=!left||!right;
                left=here;here=right;
                if(!cold)continue;
                edge|=!HeartRing.Cold(new(x,y+1),mouth,aim)||!HeartRing.Cold(new(x,y-1),mouth,aim);
                bool stone=ground[(y-Arena.Top)*RingWide+x-Arena.Left];
                if(!now){
                    if(edge && stone)frame.SetPixel(x,y,line);
                    else if(stone && (x+y*2)%5==0)frame.Tint(x,y,pale,.12f+.2f*progress);
                    continue;
                }
                if(edge && (x+y)%3<2){frame.SetPixel(x,y,line);continue;}
                var d=p-mouth;
                float far=d.Length(),a=MathF.Atan2(d.Y,d.X);
                float flow=MathF.Sin(a*23+MathF.Sin(far*.05f-clock*9)*1.4f)+MathF.Sin(a*41-far*.02f+clock*3);
                // Four flat tones, broken by an ordered pattern.
                float tone=.66f+flow*.2f+((x&1)*2+(y&1)*3&3)*.09f-far*.0013f;
                if(tone>.95f)frame.SetPixel(x,y,white);
                else if(tone>.7f)frame.Tint(x,y,light,.9f);
                else if(tone>.45f)frame.Tint(x,y,blue,.8f);
                else frame.Tint(x,y,deep,.55f);
            }
        });
        if(!now)return;
        for(int i=0;i<70;i++){
            var way=V.Normalize(aim-mouth);
            float t=(clock*1.9f+i*.0713f)%1,off=(Speck(i,3)-.5f)*2;
            var p=mouth+way*(t*330)+new V(-way.Y,way.X)*off*(14+t*330*.42f);
            if(HeartRing.Cold(p,mouth,aim))Shard(p,way*(4+i%4*2),2.6f);
        }
        frame.Glow((int)mouth.X,(int)mouth.Y,60,48,Canvas.Ink("e0f8ff"),.8f);
    }
    /// <summary>Snow that falls from the tail before it lands.</summary>
    void TailFrost(V at,float progress)
    {
        const float reach=30;
        for(int i=0;i<90;i++){
            float a=i*2.4f,r=reach*MathF.Sqrt(Speck(i,8)),t=(clock*1.1f+Speck(i,21))%1;
            int x=(int)(at.X+MathF.Cos(a)*r),y=(int)(at.Y+MathF.Sin(a)*r*.62f);
            if(i<90*progress)Box(x,y,i%4==0?2:1,1,i%3==0?"ffffff":"a8d8f0");
            if(i%2==0)Box(x+(int)(3*MathF.Sin(t*6+i)),y-(int)((1-t)*120),1,i%5==0?2:1,i%3==0?"ffffff":"bfe4f6");
        }
        for(int i=0;i<100;i++){float a=i*MathF.Tau/100;Box((int)(at.X+MathF.Cos(a)*reach),(int)(at.Y+MathF.Sin(a)*reach*.62f),Late(progress)?2:1,1,Warning(progress));}
    }
}
