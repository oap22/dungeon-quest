using Godot;
using System;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System.Numerics;
using V=System.Numerics.Vector2;
using Vector4=System.Numerics.Vector4;

// Varkun's body holds still for most of the time, and only the clouds and stars inside him move.
// A body that was drawn twice in the same place is kept, with both colours of every pixel that can change.
public partial class Room
{
    // Four numbers at a time do the same sums as the engine's own mix of two colours, and much faster.
    static Vector4 Paint(string hex)=>Unsafe.BitCast<Color,Vector4>(Canvas.Ink(hex));
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Vector4 Blend(Vector4 from,Vector4 to,float part)=>from+(to-from)*part;
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static uint Bits(Vector4 paint)=>Canvas.Bits(Unsafe.BitCast<Vector4,Color>(paint));
    static readonly Vector4 starInk=Paint("04040b"),starDeep=Paint("0b0f22"),starDusk=Paint("191338"),starHigh=Paint("e4f8ff"),starLow=Paint("4a86bc"),starSoft=Paint("27477c"),starFar=Paint("131d3c"),
        starDim=Paint("3c4a78"),starPlain=Paint("6d80b4"),starWhite=Paint("ffffff"),starAmber=Paint("ffd6a0"),starBlue=Paint("a8c4ff");
    static readonly Vector4[] iceTones={Paint("1a3c68"),Paint("2c6294"),Paint("4c8fbe"),Paint("8cc8e6"),Paint("d8f4ff")};
    static readonly Vector4 glowGold=Paint("ffc860"),glowRust=Paint("c05a20"),glowSand=Paint("b8a088"),glowClay=Paint("5a4038"),glowSky=Paint("7ab0f0"),glowDeep=Paint("2c4c98");
    static readonly uint icicleTop=Canvas.Bits("4a86bc"),icicle=Canvas.Bits("9fd6f2"),icicleTip=Canvas.Bits("e4f8ff");

    sealed class StarSkin
    {
        // What it was made from. All of it has to match.
        internal V[] Whole={};
        internal StarLight[] Lights={};
        internal float Rim,Ice,Taper,From;
        internal bool Cut;
        internal int Sights;
        internal long Used;
        // The line as it is traced.
        internal V[] Line,Way;
        internal float[] Run,Size;
        internal float Reach;
        // The kept picture: runs of pixels, and for every pixel its colour without and with a cloud on it.
        internal bool Baked;
        internal readonly List<(int At,int Start,int Count)> Runs=new();
        internal readonly List<(int At,uint Dim,float Speed,float Phase)> Blinks=new();
        internal readonly List<(int X,int Y,int I)> Warm=new();
        internal uint[] Clear={},Cloudy={};
        // The angles of the two clouds that drift, their sines and cosines, and the one that stands still.
        internal float[] A,SinA,CosA,B,SinB,CosB,Still,Rest;

        internal bool Is(IReadOnlyList<V> line,float rim,float ice,IReadOnlyList<StarLight> lights,float taper,float from,bool cut)
        {
            if(Rim!=rim||Ice!=ice||Taper!=taper||From!=from||Cut!=cut||Whole.Length!=line.Count||Lights.Length!=lights.Count)return false;
            for(int i=0;i<Whole.Length;i++)if(Whole[i]!=line[i])return false;
            // A flash is drawn on top and leaves the skin alone.
            for(int i=0;i<Lights.Length;i++)if(Lights[i].At!=lights[i].At||Lights[i].State!=lights[i].State)return false;
            return true;
        }
    }
    // Two pieces of him are on the screen at once. The others are room for a piece that moves.
    readonly StarSkin[] skins={new(),new(),new(),new()};
    long skinTurn;
    Canvas frostLayer;
    StarSkin SkinFor(IReadOnlyList<V> line,float rim,float ice,IReadOnlyList<StarLight> lights,float taper,float from,bool cut)
    {
        StarSkin old=skins[0];
        skinTurn++;
        foreach(var one in skins){
            if(one.Used>0 && one.Is(line,rim,ice,lights,taper,from,cut)){
                one.Used=skinTurn;one.Sights++;
                for(int i=0;i<one.Lights.Length;i++)one.Lights[i]=lights[i];
                return one;
            }
            if(one.Used<old.Used)old=one;
        }
        if(old.Whole.Length!=line.Count)old.Whole=new V[line.Count];
        for(int i=0;i<old.Whole.Length;i++)old.Whole[i]=line[i];
        if(old.Lights.Length!=lights.Count)old.Lights=new StarLight[lights.Count];
        for(int i=0;i<old.Lights.Length;i++)old.Lights[i]=lights[i];
        (old.Rim,old.Ice,old.Taper,old.From,old.Cut,old.Sights,old.Used,old.Baked)=(rim,ice,taper,from,cut,1,skinTurn,false);
        old.Line=((List<V>)Thin(old.Whole)).ToArray();
        return old;
    }
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Trace(StarSkin c)
    {
        float taper=c.Taper;
        (c.Run,c.Size,c.Way)=TraceBody(c.Line,left=>StarBodyWidth*(taper>0?MathF.Min(1,.06f+MathF.Pow(left/taper,.75f)):1));
        c.Reach=30+2*MathF.Sin(clock*7);
    }
    /// <summary>Draw a body that has not been seen before.</summary>
    void Shade(StarSkin c)
    {
        Trace(c);
        int wide=View.Width,x0=bodyX0,x1=bodyX1;
        // Rows do not touch each other, so they can be shaded side by side.
        System.Threading.Tasks.Parallel.For(bodyY0,bodyY1+1,[MethodImpl(MethodImplOptions.AggressiveOptimization)](y)=>{
            var row=frame.Pixels.AsSpan(y*wide,wide);
            for(int x=x0;x<=x1;x++){
                int at=y*wide+x;
                if(bodyNear[at]<=1 && StarPixel(c,x,y,bodyAt[at],clock,false,out var paint,out _,out _))row[x]=Bits(paint);
            }
        });
        Frost(c,frame);
    }
    /// <summary>Where a pixel lies on the body, for the parts of it that move.</summary>
    struct StarSpot { internal float S,Side,Grain,Seed; internal bool Star; }
    /// <param name="both">Do not ask the clock: paint is without the cloud and lets stars shine, and other is a cloud, or a dim star.</param>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static bool StarPixel(StarSkin c,int x,int y,int i,float clock,bool both,out Vector4 paint,out Vector4 other,out StarSpot spot)
    {
        V p=c.Line[i],way=c.Way[i];
        float r=c.Size[i],rim=c.Rim,ice=c.Ice;
        paint=other=starInk;spot=default;
        float px=x+View.Left-p.X,py=y+View.Top-p.Y;
        float along=px*way.X+py*way.Y,side=px*-way.Y+py*way.X;
        if(c.Cut && (i==0 && along<-1 || i==c.Line.Length-1 && along>1))return false;
        float s=c.From+c.Run[i]+along,edge=r-MathF.Sqrt(px*px+py*py),q=side/r;
        float nx=-way.Y*q,ny=way.X*q,l=-(nx*.62f+ny*.78f);
        float grain=((x&1)*2+(y&1)*3&3)*.25f;
        // Small stars, fixed in his body.
        int a=(int)MathF.Floor(s/8),b=(int)MathF.Floor(side/8+40);
        float seed=Speck(a,b);
        bool star=seed<.36f && (int)(s-a*8)==(int)(seed*21) && (int)(side+320-b*8)==(int)(seed*97)%8;
        spot.S=s;spot.Side=side;spot.Grain=grain;spot.Seed=seed;spot.Star=star;
        if(star){
            bool dim=!both && seed>=.2f && MathF.Sin(clock*(1.5f+seed*4)+seed*90)<-.3f;
            paint=seed<.05f?starWhite:seed<.12f?starAmber:seed<.2f?starBlue:dim?starDim:starPlain;
            other=both && seed>=.2f?starDim:paint;
        }else{
            // Overlapping scales, brightest along the lit side.
            int row=(int)MathF.Floor(side/6+50);
            float u=(s+(row&1)*4.5f)%9-4.5f,v=side-(row-50)*6-3,arc=MathF.Sqrt((u-1.5f)*(u-1.5f)+v*v*1.5f);
            if(arc>3.3f && arc<4.6f && u>-1)paint=l>.25f?starFar:starDeep;
            else if(l+grain*.4f>.72f)paint=starDeep;
            // Thin violet clouds drift inside him.
            other=both?Blend(paint,starDusk,.75f):paint;
            if(!both && Cloud(s*.043f+side*.09f,MathF.Sin(s*.021f-side*.13f+2),s*.011f,grain*.5f,clock))paint=Blend(paint,starDusk,.75f);
        }
        if(ice>0){
            // Ice grows in plates. Each plate leans its own way and keeps one tone.
            float best=1e9f,next=1e9f,face=0,seedAt=0;
            int ca=(int)MathF.Floor(s/13),cb=(int)MathF.Floor(side/11+40);
            for(int j=-1;j<=1;j++)for(int k=-1;k<=1;k++){
                float h=Speck(ca+k,cb+j+77),g=Speck(ca+k+31,cb+j);
                float ox=(ca+k+h)*13-s,oy=(cb+j+g-40)*11-side,d=ox*ox+oy*oy;
                if(d<best){next=best;best=d;face=h;seedAt=g;}else if(d<next)next=d;
            }
            float seam=MathF.Sqrt(next)-MathF.Sqrt(best);
            if(seedAt<ice*1.05f){
                float tone=l*.55f+face*.7f+(seam<1.2f?.5f:0)+grain*.12f;
                var plate=iceTones[tone>1?4:tone>.75f?3:tone>.45f?2:tone>.15f?1:0];
                float cover=tone>1?.95f:.82f;
                paint=Blend(paint,plate,cover);other=Blend(other,plate,cover);
            }
        }
        // Every star he holds lights him from inside.
        for(int k=0;k<c.Lights.Length;k++){
            var state=c.Lights[k].State;
            if(state==Swallowed.Gone)continue;
            var at=c.Lights[k].At;
            float dx=x+View.Left-at.X,dy=y+View.Top-at.Y,d=dx*dx+dy*dy;
            bool warm=state==Swallowed.Warm;
            float reach=warm?c.Reach:25;
            if(d>reach*reach)continue;
            float glow=1-MathF.Sqrt(d)/reach;
            glow=MathF.Floor(glow*6+grain)/6;
            var shine=warm?glow>.5f?glowGold:glowRust:k%3==1?glow>.5f?glowSand:glowClay:glow>.5f?glowSky:glowDeep;
            float much=MathF.Min(.92f,glow*(warm?1.25f:1.05f));
            paint=Blend(paint,shine,much);other=Blend(other,shine,much);
        }
        if(rim>0){
            float light=Math.Clamp(l*.75f+.45f,0,1);
            if(edge<4.6f+grain*2){
                var frost=edge<1.15f?Blend(starLow,starHigh,light):edge<2.3f?Blend(starSoft,starLow,light*.6f):starFar;
                float much=edge<1.15f?rim:edge<2.3f?rim*.8f:rim*.6f;
                paint=Blend(paint,frost,much);other=Blend(other,frost,much);
            }
        }
        return true;
    }
    static bool Cloud(float a,float still,float b,float grain,float clock)
    {
        float cloud=MathF.Sin(a+clock*.3f)+still+MathF.Sin(b+clock*.17f);
        return cloud+grain>1.5f;
    }
    /// <summary>Frost stands on his back, and icicles hang below. A bare gap has none.</summary>
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static void Frost(StarSkin c,Canvas onto)
    {
        var (line,way,run,size)=(c.Line,c.Way,c.Run,c.Size);
        int n=line.Length;
        if(c.Rim<=.3f)return;
        float next=9;
        for(int i=1;i<n-1;i++){
            if(run[i]<next || size[i]<7)continue;
            int id=(int)((c.From+run[i])/3);
            float h=Speck(id,5),r=size[i],up=way[i].X>0?1:-1;
            next=run[i]+9+h*9;
            var normal=new V(way[i].Y,-way[i].X)*up;
            float steep=MathF.Abs(normal.Y);
            var top=line[i]+normal*(r-1.5f);
            float tall=(5+h*8)*(.55f+.45f*steep)*c.Rim*(1+.5f*c.Ice);
            Shard(onto,top,normal*tall-way[i]*up*tall*.45f,3+h*2.2f);
            if(steep<.35f)continue;
            var under=line[i]-normal*(r-1)+way[i]*4;
            int drop=(int)((3+Speck(id,9)*12)*c.Rim*(1+.6f*c.Ice));
            for(int j=0;j<drop;j++)onto.FillRect((int)under.X,(int)under.Y+j,j<drop/3?2:1,1,j<2?icicleTop:j<drop*2/3?icicle:icicleTip);
        }
    }
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Bake(StarSkin c)
    {
        Trace(c);
        int wide=View.Width,x0=bodyX0,x1=bodyX1,y0=bodyY0,y1=bodyY1;
        frostLayer??=new();
        var frost=frostLayer.Pixels;
        Array.Clear(frost);
        Frost(c,frostLayer);
        c.Runs.Clear();c.Blinks.Clear();c.Warm.Clear();
        // Find the runs first, so that every row knows its place in the lists. Frost reaches outside the body.
        int count=0,last=c.Line.Length-1;
        for(int at=0;at<frost.Length;at++){
            int x=at%wide,y=at/wide;
            if(frost[at]==0){
                if(y<y0||y>y1||x<x0||x>x1||bodyNear[at]>1)continue;
                int i=bodyAt[at];
                if(c.Cut && (i==0||i==last)){
                    float along=(x+View.Left-c.Line[i].X)*c.Way[i].X+(y+View.Top-c.Line[i].Y)*c.Way[i].Y;
                    if(i==0?along<-1:along>1)continue;
                }
            }
            if(x>0 && c.Runs.Count>0 && c.Runs[^1] is var (from,start,many) && from+many==at)c.Runs[^1]=(from,start,many+1);
            else c.Runs.Add((at,count,1));
            count++;
        }
        if(c.Clear.Length<count){
            c.Clear=new uint[count];c.Cloudy=new uint[count];
            c.A=new float[count];c.SinA=new float[count];c.CosA=new float[count];c.B=new float[count];c.SinB=new float[count];c.CosB=new float[count];c.Still=new float[count];c.Rest=new float[count];
        }
        System.Threading.Tasks.Parallel.For(0,c.Runs.Count,[MethodImpl(MethodImplOptions.AggressiveOptimization)](k)=>{
            var (from,start,many)=c.Runs[k];
            for(int j=0;j<many;j++){
                int at=from+j,to=start+j,x=at%wide,y=at/wide;
                c.A[to]=c.SinA[to]=c.CosA[to]=c.B[to]=c.SinB[to]=c.CosB[to]=c.Still[to]=0;c.Rest[to]=-9;
                if(frost[at]!=0){c.Clear[to]=c.Cloudy[to]=frost[at];continue;}
                int i=bodyAt[at];
                StarPixel(c,x,y,i,0,true,out var clear,out var cloudy,out var spot);
                c.Clear[to]=Bits(clear);c.Cloudy[to]=Bits(cloudy);
                foreach(var one in c.Lights){
                    if(one.State!=Swallowed.Warm)continue;
                    float dx=x+View.Left-one.At.X,dy=y+View.Top-one.At.Y;
                    // Its light swells and shrinks, up to 32 pixels.
                    if(dx*dx+dy*dy<1030){lock(c.Warm)c.Warm.Add((x,y,i));break;}
                }
                if(c.Clear[to]==c.Cloudy[to])continue;
                if(spot.Star){lock(c.Blinks)c.Blinks.Add((at,c.Cloudy[to],1.5f+spot.Seed*4,spot.Seed*90));continue;}
                float s=spot.S,side=spot.Side,still=MathF.Sin(s*.021f-side*.13f+2);
                (c.SinA[to],c.CosA[to])=MathF.SinCos(c.A[to]=s*.043f+side*.09f);
                (c.SinB[to],c.CosB[to])=MathF.SinCos(c.B[to]=s*.011f);
                c.Still[to]=still;c.Rest[to]=still+spot.Grain*.5f-1.5f;
            }
        });
        c.Baked=true;
    }
    /// <summary>Lay a kept body on the picture, with the clouds where the clock has them.</summary>
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Lay(StarSkin c)
    {
        float now=clock,turnA=now*.3f,turnB=now*.17f;
        var (sinA,cosA)=MathF.SinCos(turnA);
        var (sinB,cosB)=MathF.SinCos(turnB);
        // A turned sine is a hair off. Close to the edge of a cloud the real sum decides.
        float hair=3e-5f+(400+MathF.Abs(turnA)+MathF.Abs(turnB))*1.2e-7f;
        int step=Vector<float>.Count,wide=View.Width;
        Vector<float> SA=new(sinA),CA=new(cosA),SB=new(sinB),CB=new(cosB),H=new(hair);
        var pixels=frame.Pixels;
        foreach(var (from,start,many) in c.Runs){
            int j=0;
            for(;j+step<=many;j+=step){
                int k=start+j;
                var sum=new Vector<float>(c.SinA,k)*CA+new Vector<float>(c.CosA,k)*SA+new Vector<float>(c.Rest,k)+new Vector<float>(c.SinB,k)*CB+new Vector<float>(c.CosB,k)*SB;
                Vector.ConditionalSelect(Vector.AsVectorUInt32(Vector.GreaterThan(sum,Vector<float>.Zero)),new Vector<uint>(c.Cloudy,k),new Vector<uint>(c.Clear,k)).CopyTo(pixels,from+j);
                if(Vector.LessThanAny(Vector.Abs(sum),H))for(int i=0;i<step;i++)pixels[from+j+i]=Exact(from+j+i,k+i);
            }
            for(;j<many;j++){
                int k=start+j;
                float sum=c.SinA[k]*cosA+c.CosA[k]*sinA+c.Rest[k]+c.SinB[k]*cosB+c.CosB[k]*sinB;
                pixels[from+j]=MathF.Abs(sum)<hair?Exact(from+j,k):sum>0?c.Cloudy[k]:c.Clear[k];
            }
        }
        uint Exact(int at,int k)
        {
            int x=at%wide,y=at/wide;
            return c.Rest[k]>-9 && Cloud(c.A[k],c.Still[k],c.B[k],((x&1)*2+(y&1)*3&3)*.25f*.5f,now)?c.Cloudy[k]:c.Clear[k];
        }
        foreach(var (at,dim,speed,phase) in c.Blinks)if(MathF.Sin(now*speed+phase)<-.3f)pixels[at]=dim;
        if(c.Warm.Count==0)return;
        c.Reach=30+2*MathF.Sin(now*7);
        foreach(var (x,y,i) in c.Warm){StarPixel(c,x,y,i,now,false,out var paint,out _,out _);pixels[y*wide+x]=Bits(paint);}
    }
}
