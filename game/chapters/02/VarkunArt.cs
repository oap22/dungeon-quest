using Godot;
using System;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using V=System.Numerics.Vector2;

/// <summary>What a swallowed star is doing. Only a warm one can be hit.</summary>
enum Swallowed { Cold, Warm, Gone }
readonly record struct StarLight(V At,Swallowed State,float Flash=0);

static partial class Bestiary
{
    /// <summary>What Varkun's head is doing. Add a tilt with <see cref="Room.StarHead"/>.</summary>
    internal const int Shut=0,Watching=1,Biting=2,Drinking=3,Freezing=4,Slack=5;
    internal const int HeadCell=250,Tilts=13;
    internal const float TiltStep=.17f;
    const string Glazed="12294c 234e80 3f7fb0 78b8da d4f2ff",Gap="05050d 080a18 0e1328 17203f 2b4070",GapFar="04040b 060712 0a0d1d 10172e 1c2b4e",
        Rimed="2f5f92 5f9cc8 a4d8f0 e2f7ff ffffff",Fang="4a7ca8 8fc0de cdeaf8 f4fcff ffffff";
    static void StarSwallower()=>All["Star Swallower"]=new(HeadCell,HeadCell,HeadCell/2,20,StarHead);
    /// <summary>The head of the wyrm. (0,0) is the middle of the neck, and the snout points along +x.</summary>
    static void StarHead(Clay c,Pose p)
    {
        int mode=p.Rank%8,step=(p.Rank/8+Tilts/2)%Tilts-Tilts/2;
        float tilt=step*TiltStep,cos=MathF.Cos(tilt),sin=MathF.Sin(tilt),sway=p.Step;
        string hide=mode>=Drinking?Glazed:Gap,behind=mode>=Drinking?"0c1c36 15305a 224a7a 34699c 5a98c4":GapFar;
        float jaw=mode switch{Biting=>.62f,Drinking=>.7f,Freezing=>.66f,Slack=>.34f,_=>.07f+.02f*sway};
        // The skull lifts a little as the jaw drops.
        float lift=-jaw*.22f;
        float X(float x,float y)=>x*cos-y*sin;
        float Y(float x,float y)=>x*sin+y*cos;
        (float X,float Y) Up(float x,float y){float a=MathF.Cos(lift),b=MathF.Sin(lift);x-=14;return (14+x*a-y*b,x*b+y*a);}
        (float X,float Y) Down(float x,float y){float a=MathF.Cos(jaw),b=MathF.Sin(jaw);x-=26;y-=9;return (26+x*a-y*b,9+x*b+y*a);}
        float[] Bent(Func<float,float,(float X,float Y)> at,float[] t)
        {
            var made=new float[t.Length];
            for(int i=0;i<t.Length;i+=3){var v=at(t[i],t[i+1]);made[i]=X(v.X,v.Y);made[i+1]=Y(v.X,v.Y);made[i+2]=t[i+2];}
            return made;
        }
        float[] Flat(Func<float,float,(float X,float Y)> at,params float[] t)
        {
            var made=new float[t.Length];
            for(int i=0;i<t.Length;i+=2){var v=at(t[i],t[i+1]);made[i]=X(v.X,v.Y);made[i+1]=Y(v.X,v.Y);}
            return made;
        }
        void Thorn(string ramp,Func<float,float,(float X,float Y)> at,float x,float y,float way,float length,float thick,int level,float turn)
        {
            var v=at(x,y);c.Spike(ramp,X(v.X,v.Y),Y(v.X,v.Y),way+turn+tilt,length,thick,level);
        }
        int Scales(float u,float v)
        {
            // Small overlapping plates. Only their lower edges show.
            int row=(int)MathF.Floor(v*5+40);
            float a=(u*17+(row&1)*.5f+40)%1-.5f,b=(v*5+40)%1-.5f;
            return a*a+b*b is >.16f and <.3f && a>-.1f?1:0;
        }

        // Far horn, far frill and the far side of the jaw.
        c.Tube(behind,Bent(Up,new float[]{14,-15,5.5f,3,-32,5,-13,-44,3.8f,-31,-47,2.4f,-47,-42,.8f}));
        c.Tube(behind,Bent(Up,new float[]{24,-17,3.6f,20,-34,3,8,-46,1.8f,-6,-51,.7f}));
        for(int i=0;i<4;i++)Thorn(behind,Up,4-i*3,10+i*4,2.75f-i*.2f+sway*.03f,30-i*4,9,2,lift);
        c.Rime("6fa6d0","355f92","0c1226",(x,y)=>x>-60);
        // Inside of the mouth. It is the same sky as the inside of the body.
        string gullet=mode==Freezing?"7fc8e8 b8e6f8 e6f9ff ffffff ffffff":mode==Drinking?"1a1236 3a2468 6a4aa8 b08ae0 f0d8ff":"060614 0c0c22 161336 241b50 3a2a70";
        if(jaw>.2f){
            var a=Down(80,4);var b=Down(28,8);var d=Up(84,8);var e=Up(28,4);
            c.Plate(gullet,mode is Freezing?2:1,(u,v)=>(int)(u*3+v*7+900)%13==0?1:0,X(e.X,e.Y),Y(e.X,e.Y),X(d.X,d.Y),Y(d.X,d.Y),X(a.X,a.Y),Y(a.X,a.Y),X(b.X,b.Y),Y(b.X,b.Y));
        }
        // Lower jaw with a row of long teeth and icicles for a beard.
        for(int i=0;i<6;i++){var v=Down(36+i*8,17-i*1.7f);c.Spike(Rimed,X(v.X,v.Y),Y(v.X,v.Y),1.57f+.06f*sway,8+(i*5+2)%4*3.5f,3.4f,2);}
        c.Tube(hide,Scales,Bent(Down,new float[]{20,9,12,38,12,9,58,11,6.5f,74,8,4.4f,84,5,2.4f}));
        // Upper skull, snout and nose.
        c.Soft=true;
        c.Tube(hide,Scales,Bent(Up,new float[]{0,0,21.5f,14,-3,21,30,-5,18.5f,46,-3,14.5f,62,0,11.2f,78,2,8.8f,90,4,5.6f}));
        c.Tube(hide,null,Bent(Up,new float[]{74,-4,5,84,-4,4.6f,91,1,3.6f}));
        c.Soft=false;
        // Near frill: long plates of ice behind the jaw.
        for(int i=4;i>=0;i--)Thorn(hide,Up,10-i*3.4f,12-i*6f,2.72f+i*.2f+sway*.04f,35-MathF.Abs(i-1.5f)*5,10,1+(i&1),lift);
        // Near horns sweep back over the neck.
        c.Tube(hide,(u,v)=>(int)(u*22)%2==0?1:0,Bent(Up,new float[]{18,-14,7.5f,8,-32,6.6f,-8,-46,5.2f,-28,-52,3.6f,-48,-48,2,-62,-38,.7f}));
        c.Tube(hide,(u,v)=>(int)(u*14)%2==0?1:0,Bent(Up,new float[]{32,-17,5,30,-34,4.2f,19,-49,2.8f,3,-57,.7f}));
        c.Rime("dff6ff","7db8e0","1b3058",(x,y)=>{float u=x*cos+y*sin,v=-x*sin+y*cos;return !(u<6 && MathF.Abs(v)<23);});
        // Frost has gathered on the brow, the nose and the backs of the horns.
        for(int i=0;i<7;i++){var v=Up(26+i*8.5f,-22+i*2.3f);c.Spike(Rimed,X(v.X,v.Y)-1,Y(v.X,v.Y)+2,-1.9f+tilt*.6f-(i&1)*.25f,6+(i*3+1)%4*2.6f,4,3-(i&1));}
        for(int i=0;i<4;i++){var v=Up(6-i*13,-37-i*4.6f+(i==3?3:0));c.Spike(Rimed,X(v.X,v.Y),Y(v.X,v.Y),-1.75f+tilt*.6f,5+i%2*3,3.2f,3);}
        // A heavy brow over one round, clear eye.
        c.Tube(hide,null,Bent(Up,new float[]{24,-16,4,38,-17,4.2f,50,-10,2.4f}));
        for(int i=0;i<9;i++){var v=Up(25+i*3,-20+i*.25f+(i>5?(i-5)*1.7f:0));c.Dot(X(v.X,v.Y),Y(v.X,v.Y),2,1,"5f93c0");}
        var eye=Up(38,-8);float ex=X(eye.X,eye.Y),ey=Y(eye.X,eye.Y);
        if(mode==Slack){
            c.Ball(ex,ey,6,5.6f,"050510 0a0d1c 101a34 1b2c54 3c628e");
            c.Line(ex-4,ey+1,ex+4,ey+2,"9fd4ee");c.Line(ex-3,ey+2,ex+3,ey+3,"dff6ff");
        }else{
            c.Ball(ex,ey,6.6f,6.3f,"02020a 04040c 060612 090a1a 0d1022");
            c.Ball(ex,ey,5.2f,5,mode==Watching?"9ad4f0 d8f4ff ffffff ffffff ffffff":"4f8fc0 8cc8e8 d4f2ff ffffff ffffff");
            // Watching, the pupil turns down to the traveller and shrinks.
            float px=mode==Watching?1.2f:1.8f,py=mode==Watching?2:0;
            c.Ball(ex+px,ey+py,mode==Watching?1.7f:2.5f,mode==Watching?1.9f:3.1f,"02020a 04040c 0a1024 16305c 2c5c98");
            c.Dot(ex-2,ey-3,2,2,"ffffff");
        }
        var nose=Up(84,-2);c.Ball(X(nose.X,nose.Y),Y(nose.X,nose.Y),2.2f,1.6f,"02020a 04040c 060612 090a1a 0d1022",tilt-.4f);
        // Small stars show in the skull, as they do in the body.
        for(int i=0;i<13;i++){
            var v=Up(4+i*37%70,-10+i*23%19);
            if((v.X-38)*(v.X-38)+(v.Y+8)*(v.Y+8)<90)continue;
            c.Dot(X(v.X,v.Y),Y(v.X,v.Y),1,1,(i+p.Frame)%5==0?"ffffff":i%3==0?"d8a878":"7f9ad0");
        }
        // Teeth last, so that nothing hides them.
        for(int i=0;i<8;i++){
            var v=Up(42+i*6.2f,10-i*.35f);
            c.Spike(Fang,X(v.X,v.Y),Y(v.X,v.Y)-1,1.62f+lift+tilt,(i is 1 or 6?15:i is 7?11:8+i%2*3)*(jaw>.2f?1:.72f),4.2f,3);
        }
        for(int i=0;i<7;i++){
            var v=Down(42+i*6.2f,5-i*.6f);
            if(jaw>.2f)c.Spike(Fang,X(v.X,v.Y),Y(v.X,v.Y)+1,-1.5f+jaw+tilt,i is 1 or 5?13:7+i%2*3,3.8f,2);
        }
    }
}

public partial class Room
{
    const float StarBodyWidth=HeartRing.Body;
    float[] bodyNear;int[] bodyAt;int bodyX0,bodyX1,bodyY0,bodyY1;
    static float Speck(int a,int b)
    {
        uint h=(uint)(a*374761393+b*668265263);
        h=(h^h>>13)*1274126177;
        return ((h^h>>16)&0xffff)/65536f;
    }
    /// <summary>Find the nearest point of a long body for every pixel that it covers, in bodyNear and bodyAt.</summary>
    /// <param name="thick">Half the thickness, from the distance to the thin end.</param>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    (float[] Run,float[] Size,V[] Way) TraceBody(IReadOnlyList<V> line,Func<float,float> thick)
    {
        int n=line.Count,wide=View.Width,high=View.Height;
        if(bodyNear==null){bodyNear=new float[wide*high];bodyAt=new int[wide*high];Array.Fill(bodyNear,1e9f);}
        // Only the ground under the last body has to be cleared.
        else for(int y=bodyY0;y<=bodyY1;y++)bodyNear.AsSpan(y*wide+bodyX0,bodyX1-bodyX0+1).Fill(1e9f);
        (bodyX0,bodyX1,bodyY0,bodyY1)=(wide,-1,high,-1);
        var run=new float[n];var size=new float[n];var way=new V[n];
        for(int i=0;i<n;i++){
            run[i]=i==0?0:run[i-1]+V.Distance(line[i],line[i-1]);
            var d=line[Math.Min(n-1,i+1)]-line[Math.Max(0,i-1)];
            way[i]=d.LengthSquared()>.0001f?V.Normalize(d):V.UnitX;
        }
        for(int i=0;i<n;i++)size[i]=thick(run[n-1]-run[i]);
        for(int i=0;i<n;i++){
            float r=size[i],cx=line[i].X-View.Left,cy=line[i].Y-View.Top;
            int x0=Math.Max(0,(int)(cx-r)),x1=Math.Min(wide-1,(int)(cx+r+1)),y0=Math.Max(0,(int)(cy-r)),y1=Math.Min(high-1,(int)(cy+r+1));
            if(x0>x1||y0>y1)continue;
            bodyX0=Math.Min(bodyX0,x0);bodyX1=Math.Max(bodyX1,x1);bodyY0=Math.Min(bodyY0,y0);bodyY1=Math.Max(bodyY1,y1);
            float per=1/(r*r);
            int strip=System.Numerics.Vector<float>.Count;
            var mark=new System.Numerics.Vector<int>(i);
            for(int y=y0;y<=y1;y++){
                float dy=(y-cy)*(y-cy),half=r*r-dy;
                if(half<=0)continue;
                half=MathF.Sqrt(half);
                int x=Math.Max(x0,(int)MathF.Ceiling(cx-half)),at=y*wide+x;
                var middle=new System.Numerics.Vector<float>(cx);
                for(;x+strip-1<=x1 && x+strip-1<cx+half;x+=strip,at+=strip){
                    var off=Waves.Steps+new System.Numerics.Vector<float>(x)-middle;
                    var far=(off*off+new System.Numerics.Vector<float>(dy))*per;
                    var old=new System.Numerics.Vector<float>(bodyNear,at);
                    var closer=System.Numerics.Vector.LessThan(far,old);
                    if(System.Numerics.Vector.EqualsAll(closer,System.Numerics.Vector<int>.Zero))continue;
                    System.Numerics.Vector.ConditionalSelect(closer,far,old).CopyTo(bodyNear,at);
                    System.Numerics.Vector.ConditionalSelect(closer,mark,new System.Numerics.Vector<int>(bodyAt,at)).CopyTo(bodyAt,at);
                }
                for(;x<=x1 && x<cx+half;x++,at++){
                    float far=((x-cx)*(x-cx)+dy)*per;
                    if(far<bodyNear[at]){bodyNear[at]=far;bodyAt[at]=i;}
                }
            }
        }
        return (run,size,way);
    }
    /// <summary>Varkun's body along any line: a hole in the shape of a snake, with the stars that he drank inside.</summary>
    /// <param name="line">Points a few pixels apart, from the head to the tail.</param>
    /// <param name="rim">0 is only a gap in the stars. 1 is every edge in frost.</param>
    /// <param name="ice">How much of him is covered with ice, from 0 to 1.</param>
    /// <param name="lights">The swallowed stars that lie on this line.</param>
    /// <param name="taper">Length of the thin end, in pixels.</param>
    /// <param name="from">Pixels of body before this line, so that two pieces match.</param>
    void StarBody(IReadOnlyList<V> line,float rim,float ice,IReadOnlyList<StarLight> lights,float taper=0,float from=0,bool cut=false)
    {
        var skin=SkinFor(line,rim,ice,lights,taper,from,cut);
        if(skin.Line.Length>=2){
            if(skin.Sights==2)Bake(skin);
            if(skin.Baked)Lay(skin);
            else Shade(skin);
        }else return;
        foreach(var one in skin.Lights)StarCore(one);
    }
    static readonly uint shardTip=Canvas.Bits("ffffff"),shardLit=Canvas.Bits("c4ecfc"),shardFoot=Canvas.Bits("2c5a8c"),shardDark=Canvas.Bits("5f9fcc");
    void Shard(V foot,V way,float thick)=>Shard(frame,foot,way,thick);
    static void Shard(Canvas onto,V foot,V way,float thick)
    {
        float length=way.Length();
        if(length<1)return;
        var d=way/length;var side=new V(-d.Y,d.X);
        for(float t=0;t<=length;t+=.6f){
            float half=thick*.5f*(1-t/length);
            var at=foot+d*t;
            for(float k=-half;k<=half;k+=.6f){
                var p=at+side*k;
                bool lit=side.X*k+side.Y*k<0;
                onto.FillRect((int)MathF.Round(p.X),(int)MathF.Round(p.Y),1,1,t>length-2?shardTip:lit?shardLit:t<2?shardFoot:shardDark);
            }
        }
    }
    /// <summary>The bright middle of one swallowed star. A gold ring marks one that can be hit.</summary>
    void StarCore(StarLight one)
    {
        int x=(int)MathF.Round(one.At.X),y=(int)MathF.Round(one.At.Y);
        if(one.State==Swallowed.Gone){
            // An empty place, with a crack where the star came out.
            for(int i=0;i<16;i++){float a=i*MathF.Tau/16;Box((int)MathF.Round(x+6*MathF.Cos(a)),(int)MathF.Round(y+6*MathF.Sin(a)),1,1,i%3==0?"4a86bc":"1d3560");}
            foreach(var (u,v) in new[]{(-4,-2),(-2,-1),(-1,1),(1,0),(2,2),(4,1),(-1,2),(0,4)})Box(x+u,y+v,1,1,"6fb0dc");
            return;
        }
        bool warm=one.State==Swallowed.Warm;
        float pulse=.5f+.5f*MathF.Sin(clock*(warm?7:2.2f)+x);
        int ray=warm?9+(int)(3*pulse):6+(int)(2*pulse);
        string outer=warm?"ffb03a":"5f8fe0",mid=warm?"ffe08a":"b8d8ff";
        for(int i=-ray;i<=ray;i++){string c=Math.Abs(i)>ray*2/3?outer:mid;Box(x+i,y,1,1,c);Box(x,y+i,1,1,c);}
        for(int i=-3;i<=3;i++){Box(x+i,y+i,1,1,outer);Box(x+i,y-i,1,1,outer);}
        int r=warm?5:4;
        for(int j=-r;j<=r;j++)for(int i=-r;i<=r;i++){
            int d=i*i+j*j;
            if(d<=r*r+1)Box(x+i,y+j,1,1,d<=(r-2)*(r-2)?"ffffff":d<=(r-1)*(r-1)?(warm?"fff2c0":"e8f6ff"):mid);
        }
        if(warm)for(int i=0;i<44;i++){
            float a=i*MathF.Tau/44+clock*.8f;
            if(i%11>8)continue;
            Box((int)MathF.Round(x+(13+pulse)*MathF.Cos(a)),(int)MathF.Round(y+(13+pulse)*MathF.Sin(a)),1,1,"ffd25e");
        }
        if(one.Flash>0)frame.Glow(x,y,40,32,Canvas.Ink("fff2c0"),one.Flash);
    }
    /// <summary>Varkun's head. The neck point is the first point of his body.</summary>
    /// <param name="mode">One of the head states in <see cref="Bestiary"/>, such as Bestiary.Biting.</param>
    /// <param name="tilt">Angle of the snout below level, in radians.</param>
    void StarHead(V neck,int side,float tilt,int mode)
    {
        int half=Bestiary.Tilts/2,step=Math.Clamp((int)MathF.Round(tilt/Bestiary.TiltStep),-half,half);
        const int cell=Bestiary.HeadCell;
        frame.BlendRect(Model("Star Swallower",new((int)(clock*5)&7,mode+8*((step+Bestiary.Tilts)%Bestiary.Tilts)),side).Body,new(0,0,cell,cell),new((int)neck.X-cell/2,(int)neck.Y-cell/2));
    }
    /// <summary>Where his mouth opens, for breath and sparks.</summary>
    static V StarMouth(V neck,int side,float tilt)=>neck+new V(side*(66*MathF.Cos(tilt)-14*MathF.Sin(tilt)),66*MathF.Sin(tilt)+14*MathF.Cos(tilt));
    /// <summary>A neck that leaves the ring at one turn and arches over to the head.</summary>
    static List<V> StarNeck(V head,int side,float tilt,float turn,ReadOnlySpan<float> shut)
    {
        var foot=HeartRing.At(turn,shut);
        var on=V.Normalize(HeartRing.At(turn-.004f,shut)-foot);
        // The line runs from the head back to the ring.
        var back=new V(-side*MathF.Cos(tilt),-MathF.Sin(tilt));
        float pull=MathF.Max(40,V.Distance(head,foot)*.55f);
        V a=head,b=head+back*pull,c=foot+on*pull*.8f,d=foot;
        var line=new List<V>();
        int steps=(int)(V.Distance(head,foot)/2.2f)+12;
        for(int i=0;i<steps;i++){
            float t=i/(float)steps,s=1-t;
            line.Add(a*s*s*s+b*3*s*s*t+c*3*s*t*t+d*t*t*t);
        }
        return line;
    }
    /// <summary>The whole of him around the heart, with his head over his own tail.</summary>
    void StarRing(V head,int side,float tilt,int mode,float rim,float ice,float[] shut,IReadOnlyList<StarLight> lights)
    {
        if(!ringWay.Is(head,side,tilt,shut,lights))RingWay(head,side,tilt,shut,lights);
        StarBody(ringWay.Tail,rim,ice,ringWay.TailLights,240,ringWay.Length,true);
        StarBody(ringWay.Front,rim,ice,ringWay.FrontLights,0,0,true);
        StarHead(head,side,tilt,mode);
    }
    /// <summary>The two lines of the last ring. They stay as long as his head, the closing sides and the stars do.</summary>
    sealed class Ringed
    {
        internal V Head;internal int Side;internal float Tilt,Length;
        internal float[] Shut={};internal StarLight[] Lights={};
        internal List<V> Front,Tail;internal List<StarLight> FrontLights,TailLights;
        internal bool Is(V head,int side,float tilt,float[] shut,IReadOnlyList<StarLight> lights)
        {
            if(Front==null||Head!=head||Side!=side||Tilt!=tilt||!shut.AsSpan().SequenceEqual(Shut)||Lights.Length!=lights.Count)return false;
            for(int i=0;i<Lights.Length;i++)if(Lights[i]!=lights[i])return false;
            return true;
        }
    }
    readonly Ringed ringWay=new();
    void RingWay(V head,int side,float tilt,float[] shut,IReadOnlyList<StarLight> lights)
    {
        const float neck=.2f,split=.62f;
        float start=side<0?neck:1-neck,mid=side<0?split:1-split,end=side<0?1.1f:-.1f;
        var front=StarNeck(head,side,tilt,start,shut);
        front.AddRange(HeartRing.Line(start,mid,shut));
        float length=0;
        for(int i=1;i<front.Count;i++)length+=V.Distance(front[i],front[i-1]);
        var tail=HeartRing.Line(mid,end,shut);
        var all=new StarLight[lights.Count];
        for(int i=0;i<all.Length;i++)all[i]=lights[i];
        (ringWay.Head,ringWay.Side,ringWay.Tilt,ringWay.Length,ringWay.Shut,ringWay.Lights)=(head,side,tilt,length,(float[])shut.Clone(),all);
        (ringWay.Front,ringWay.Tail,ringWay.FrontLights,ringWay.TailLights)=(front,tail,Near(lights,front),Near(lights,tail));
    }
    // A point every four pixels is enough to draw from.
    static IReadOnlyList<V> Thin(IReadOnlyList<V> line)
    {
        var some=new List<V>{line[0]};
        for(int i=1;i<line.Count-1;i++)if(V.DistanceSquared(line[i],some[^1])>=14)some.Add(line[i]);
        some.Add(line[^1]);
        return some;
    }
    static List<StarLight> Near(IReadOnlyList<StarLight> lights,List<V> line)
    {
        var some=new List<StarLight>();
        foreach(var one in lights)foreach(var p in line)if(V.DistanceSquared(p,one.At)<30){some.Add(one);break;}
        return some;
    }
}
