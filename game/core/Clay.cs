using Godot;
using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

/// <summary>Models one creature frame from rounded parts and shades them in flat tones.</summary>
/// <remarks>
/// (0,0) is the ground contact point and +x is the way the creature faces. A mirrored
/// frame is modelled again, so the light stays in the upper left. A ramp is five
/// colours from dark to light. A mark shifts the tone of a pixel from its place on the part.
/// </remarks>
[Ready]
sealed class Clay
{
    readonly int width,height,side;
    int left,top;

    // Finished pixels. Zero is empty.
    readonly uint[] paint;
    // The part in work. Outside the box of its marks every depth is -1.
    readonly float[] depth;
    readonly int[] tone;
    int x0,y0,x1,y1;
    /// <summary>A soft part melts into the older parts and keeps only its outer outline.</summary>
    public bool Soft;
    /// <summary>Enlarges every part of a grand specimen.</summary>
    public float Scale=1;
    static readonly System.Collections.Concurrent.ConcurrentDictionary<string,uint[]> ramps=new();
    // The light comes from the upper left and a little from the front.
    const float LightX=-.52f,LightY=-.66f,LightZ=.54f;

    public Clay(int width,int height,int foot,int side=1)
    {
        this.width=width;this.height=height;this.side=side;
        left=width/2;top=foot;
        paint=new uint[width*height];
        // The work space goes back when the frame is baked, so the next creature starts at once.
        (depth,tone)=space is {} had && had.Depth.Length>=width*height?had:(Blank(width*height),new int[width*height]);
        space=null;
        Unmark();
    }
    [ThreadStatic] static (float[] Depth,int[] Tone)? space;
    static float[] Blank(int size)
    {
        var all=new float[size];
        Array.Fill(all,-1);
        return all;
    }
    /// <summary>Move the origin. A weapon that is modelled around its grip goes into a hand this way.</summary>
    public void Shift(float x,float y){left+=(int)MathF.Round(x*Scale*side);top+=(int)MathF.Round(y*Scale);}
    void Unmark()=>(x0,y0,x1,y1)=(width,height,-1,-1);
    // The sixth colour is the outline.
    static uint[] Ramp(string text)
    {
        if(ramps.TryGetValue(text,out var ramp))return ramp;
        var words=text.Split(' ');
        ramp=new uint[6];
        for(int i=0;i<5;i++)ramp[i]=Canvas.Bits(new Color(words[i]));
        ramp[5]=Canvas.Bits(new Color(words[0]).Lerp(new Color("0c0a18"),.62f));
        return ramps[text]=ramp;
    }
    static readonly Vector<int> Count=Counted();
    static Vector<int> Counted()
    {
        Span<int> all=stackalloc int[Vector<int>.Count];
        for(int i=0;i<all.Length;i++)all[i]=i;
        return new(all);
    }
    static int Tone(float x,float y,float z)
    {
        float l=x*LightX+y*LightY+z*LightZ;
        return l>.9f?4:l>.66f?3:l>.24f?2:l>-.14f?1:0;
    }
    // The same for a strip. Each step that the light passes adds one, and a comparison that holds is -1.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Vector<int> Tone(Vector<float> x,Vector<float> y,Vector<float> z)
    {
        var l=x*new Vector<float>(LightX)+y*new Vector<float>(LightY)+z*new Vector<float>(LightZ);
        return -(Vector.GreaterThan(l,new Vector<float>(.9f))+Vector.GreaterThan(l,new Vector<float>(.66f))
            +Vector.GreaterThan(l,new Vector<float>(.24f))+Vector.GreaterThan(l,new Vector<float>(-.14f)));
    }
    void Mark(int x,int y,float z,int value)
    {
        int i=y*width+x;
        if(z<=depth[i])return;
        depth[i]=z;
        tone[i]=Math.Clamp(value,0,4);
        x0=Math.Min(x0,x);x1=Math.Max(x1,x);y0=Math.Min(y0,y);y1=Math.Max(y1,y);
    }
    // Lay the finished part over the older ones with its own outline.
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Set(string ramp)
    {
        if(x1<0)return;
        var ink=Ramp(ramp);
        int near=Math.Max(0,x0-1),far=Math.Min(width-1,x1+1),wide=Vector<int>.Count;
        Vector<uint> ink0=new(ink[0]),ink1=new(ink[1]),ink2=new(ink[2]),ink3=new(ink[3]),ink4=new(ink[4]),ink5=new(ink[5]),none=Vector<uint>.Zero;
        var soft=Soft?Vector<uint>.AllBitsSet:none;
        for(int y=Math.Max(0,y0-1);y<=Math.Min(height-1,y1+1);y++){
            int row=y*width,x=near;
            // The first and last columns and rows of the picture have no neighbour on one side.
            if(y==0 || y==height-1){Edge(row,near,far,y,ink);continue;}
            if(x==0){Edge(row,0,0,y,ink);x=1;}
            int end=Math.Min(far,width-2);
            for(;x+wide-1<=end;x+=wide){
                int i=row+x;
                var here=In(i);
                var under=In(i-1)|In(i-width);
                var over=In(i+1)|In(i+width);
                if((here|under|over)==none)continue;
                var had=new Vector<uint>(paint,i);
                var empty=Vector.Equals(had,none);
                var shade=new Vector<uint>(MemoryMarshal.Cast<int,uint>(tone.AsSpan(i,wide)));
                var body=Vector.ConditionalSelect(Vector.Equals(shade,none),ink0,Vector.ConditionalSelect(Vector.Equals(shade,Vector<uint>.One),ink1,
                    Vector.ConditionalSelect(Vector.Equals(shade,new(2u)),ink2,Vector.ConditionalSelect(Vector.Equals(shade,new(3u)),ink3,ink4))));
                // Only the shaded side cuts a full dark line into a neighbour.
                var line=Vector.ConditionalSelect(empty|under,ink5,ink0);
                // A soft part leaves the lit side of a neighbour alone and only darkens the other.
                var melts=Vector.AndNot(soft,empty);
                line=Vector.ConditionalSelect(melts,Vector.ConditionalSelect(under,ink1,had),line);
                Vector.ConditionalSelect(here,body,Vector.ConditionalSelect(under|over,line,had)).CopyTo(paint,i);
            }
            if(x<=far)Edge(row,x,far,y,ink);
        }
        for(int y=y0;y<=y1;y++)Array.Fill(depth,-1,y*width+x0,x1-x0+1);
        Unmark();
    }
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    Vector<uint> In(int i)=>Vector.AsVectorUInt32(Vector.GreaterThanOrEqual(new Vector<float>(depth,i),Vector<float>.Zero));
    void Edge(int row,int from,int to,int y,uint[] ink)
    {
        for(int x=from;x<=to;x++){
            int i=row+x;
            if(depth[i]>=0){paint[i]=ink[tone[i]];continue;}
            bool under=x>0 && depth[i-1]>=0 || y>0 && depth[i-width]>=0,over=x<width-1 && depth[i+1]>=0 || y<height-1 && depth[i+width]>=0;
            if(!under && !over || Soft && paint[i]!=0 && !under)continue;
            if(Soft && paint[i]!=0){paint[i]=ink[1];continue;}
            paint[i]=paint[i]==0 || under?ink[5]:ink[0];
        }
    }

    /// <summary>An ellipsoid. A cut below 1 flattens its lower side.</summary>
    public void Ball(float x,float y,float rx,float ry,string ramp,float turn=0,Func<float,float,int> mark=null,float cut=9)
    {
        x*=Scale;y*=Scale;rx*=Scale;ry*=Scale;
        float cx=left+x*side,cy=top+y,cos=MathF.Cos(turn*side),sin=MathF.Sin(turn*side);
        int reach=(int)MathF.Ceiling(Math.Max(rx,ry))+1;
        int near=Math.Max(0,(int)cx-reach),far=Math.Min(width-1,(int)cx+reach),low=Math.Max(0,(int)cy-reach),high=Math.Min(height-1,(int)cy+reach);
        if(far<near || high<low){Set(ramp);return;}
        if(width>=Vector<float>.Count){
            Strips(cx,cy,rx,ry,cos,sin,cut,near,far,low,high,mark);
            Set(ramp);
            return;
        }
        for(int j=low;j<=high;j++)
            for(int i=near;i<=far;i++){
                float dx=i-cx,dy=j-cy,a=(dx*cos+dy*sin)/rx,b=(dy*cos-dx*sin)/ry,d=a*a+b*b;
                if(d>1 || b>cut)continue;
                float z=MathF.Sqrt(1-d);
                if(z<=depth[j*width+i])continue;
                Mark(i,j,z,Tone(a*cos-b*sin,a*sin+b*cos,z)+(mark?.Invoke(a*side,b)??0));
            }
        Set(ramp);
    }
    // A ball is the first of its part, so nothing lies in front of it.
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Strips(float cx,float cy,float rx,float ry,float cos,float sin,float cut,int near,int far,int low,int high,Func<float,float,int> mark)
    {
        // A box that is a little too big does no harm. Set looks at the depth.
        (x0,x1,y0,y1)=(near,far,low,high);
        int wide=Vector<float>.Count;
        Vector<float> middle=new(cx),one=Vector<float>.One,c=new(cos),s=new(sin),across=new(rx),down=new(ry),flat=new(cut);
        var count=Count;
        Span<float> us=stackalloc float[wide],vs=stackalloc float[wide];
        for(int j=low;j<=high;j++){
            int row=j*width;
            var dy=new Vector<float>(j-cy);
            // At the edge of the picture the last strip moves back over pixels that are done, and does them again.
            for(int i=near;i<=far;i+=wide){
                int x=Math.Min(i,width-wide);
                var columns=count+new Vector<int>(x);
                var dx=Vector.ConvertToSingle(columns)-middle;
                Vector<float> a=(dx*c+dy*s)/across,b=(dy*c-dx*s)/down,d=a*a+b*b;
                // Written this way round, a ball without a size behaves as it does pixel by pixel.
                var skip=Vector.GreaterThan(d,one)|Vector.GreaterThan(b,flat);
                if(skip==Vector<int>.AllBitsSet)continue;
                var z=Vector.SquareRoot(one-d);
                var had=new Vector<float>(depth,row+x);
                if(x+wide-1>far)skip|=Vector.LessThan(columns,new(i))|Vector.GreaterThan(columns,new(far));
                var shade=Tone(a*c-b*s,a*s+b*c,z);
                if(mark!=null){
                    a.CopyTo(us);b.CopyTo(vs);
                    for(int k=0;k<wide;k++)if(skip[k]==0)shade=Vector.WithElement(shade,k,shade[k]+mark(us[k]*side,vs[k]));
                    shade=Vector.Min(Vector.Max(shade,Vector<int>.Zero),new(4));
                }
                Vector.ConditionalSelect(skip,had,z).CopyTo(depth,row+x);
                Vector.ConditionalSelect(skip,new Vector<int>(tone,row+x),shade).CopyTo(tone,row+x);
            }
        }
    }
    // One ball of a limb. A limb is a close row of them.
    record struct Bead(float X,float Y,float R,float Along,float Px,float Py);
    [ThreadStatic] static Bead[] beads;
    [ThreadStatic] static int[] nearest;
    /// <summary>A round limb through (x, y, radius) triples.</summary>
    public void Tube(string ramp,Func<float,float,int> mark,params float[] p)
    {
        int joints=p.Length/3-1,count=0;
        if(Scale!=1)p=Array.ConvertAll(p,v=>v*Scale);
        var beads=Clay.beads??=new Bead[256];
        if(nearest==null || nearest.Length<depth.Length)nearest=new int[depth.Length];
        int[] owner=nearest;
        for(int k=0;k<joints;k++){
            int n=k*3;
            float ax=left+p[n]*side,ay=top+p[n+1],bx=left+p[n+3]*side,by=top+p[n+4];
            int steps=1+(int)(1.5f*Math.Max(Math.Abs(bx-ax),Math.Abs(by-ay)));
            float length=MathF.Max(.01f,MathF.Sqrt((bx-ax)*(bx-ax)+(by-ay)*(by-ay)));
            float px=-(by-ay)/length,py=(bx-ax)/length;
            if(count+steps+1>beads.Length){Array.Resize(ref beads,Math.Max(beads.Length*2,count+steps+1));Clay.beads=beads;}
            for(int s=0;s<=steps;s++){
                float t=s/(float)steps,cx=ax+(bx-ax)*t,cy=ay+(by-ay)*t,r=p[n+2]+(p[n+5]-p[n+2])*t;
                beads[count]=new(cx,cy,r,(k+t)/joints,px,py);
                Stamp(cx,cy,r,count++,owner);
            }
        }
        if(x1>=0)Shade(owner,mark);
        Set(ramp);
    }
    // Each pixel takes its tone once, from the ball that came out on top.
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Shade(int[] owner,Func<float,float,int> mark)
    {
        var beads=Clay.beads;
        for(int j=y0;j<=y1;j++)for(int i=x0;i<=x1;i++){
            int at=j*width+i;
            if(depth[at]==-1)continue;
            ref var b=ref beads[owner[at]];
            float dx=(i-b.X)/b.R,dy=(j-b.Y)/b.R,z=MathF.Sqrt(1-(dx*dx+dy*dy));
            int shade=Tone(dx,dy,z);
            tone[at]=mark==null?shade:Math.Clamp(shade+mark(b.Along,(dx*b.Px+dy*b.Py)*side),0,4);
        }
    }
    // Raise the surface where this ball stands higher, and remember which ball it was.
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Stamp(float cx,float cy,float r,int number,int[] owner)
    {
        int near=Math.Max(0,(int)(cx-r)),far=Math.Min(width-1,(int)(cx+r+1)),low=Math.Max(0,(int)(cy-r)),high=Math.Min(height-1,(int)(cy+r+1));
        if(far<near || high<low)return;
        // A box that is a little too big does no harm. Set looks at the depth.
        x0=Math.Min(x0,near);x1=Math.Max(x1,far);y0=Math.Min(y0,low);y1=Math.Max(y1,high);
        int wide=Vector<float>.Count;
        // A ball without a size divides by zero, so it keeps to the plain loop and its own few pixels.
        bool plain=r<.01f || width<wide;
        Vector<float> middle=new(cx),radius=new(r),one=Vector<float>.One;
        Vector<int> name=new(number),count=Count;
        for(int j=low;j<=high;j++){
            float dy=(j-cy)/r;
            int row=j*width;
            if(plain){
                for(int i=near;i<=far;i++){
                    float dx=(i-cx)/r,d=dx*dx+dy*dy;
                    if(d>1)continue;
                    float z=MathF.Sqrt(1-d)*r;
                    if(z<=depth[row+i])continue;
                    depth[row+i]=z;owner[row+i]=number;
                }
                continue;
            }
            var down=new Vector<float>(dy*dy);
            // The strips may run past the ball, where nothing can change. At the edge of the picture the last one moves back.
            for(int i=near;i<=far;i+=wide){
                int x=Math.Min(i,width-wide);
                var across=(Vector.ConvertToSingle(count+new Vector<int>(x))-middle)/radius;
                var dist=across*across+down;
                var had=new Vector<float>(depth,row+x);
                var z=Vector.SquareRoot(one-dist)*radius;
                var skip=Vector.GreaterThan(dist,one)|Vector.LessThanOrEqual(z,had);
                if(skip==Vector<int>.AllBitsSet)continue;
                Vector.ConditionalSelect(skip,had,z).CopyTo(depth,row+x);
                Vector.ConditionalSelect(skip,new Vector<int>(owner,row+x),name).CopyTo(owner,row+x);
            }
        }
    }
    public void Tube(string ramp,params float[] p)=>Tube(ramp,null,p);
    /// <summary>A flat panel with a lit upper left rim. Points are x, y pairs.</summary>
    public void Plate(string ramp,int level,Func<float,float,int> mark,params float[] p)
    {
        int n=p.Length/2;
        if(Scale!=1)p=Array.ConvertAll(p,v=>v*Scale);
        float low=1e9f,high=-1e9f,near=1e9f,far=-1e9f;
        for(int i=0;i<n;i++){
            float x=left+p[i*2]*side,y=top+p[i*2+1];
            near=Math.Min(near,x);far=Math.Max(far,x);low=Math.Min(low,y);high=Math.Max(high,y);
        }
        int from=Math.Max(0,(int)near),to=Math.Min(width-1,(int)far+1),first=Math.Max(0,(int)low),end=Math.Min(height-1,(int)high+1);
        if(to<from || end<first){Set(ramp);return;}
        // Whether a pixel lies inside, for the row above, this row and the row below, with one spare pixel on each side.
        int span=to-from+3;
        Span<bool> all=span<=400?stackalloc bool[span*3]:new bool[span*3];
        Span<bool> above=all[..span],here=all.Slice(span,span),under=all.Slice(span*2,span);
        Span<float> cuts=n<=64?stackalloc float[n]:new float[n];
        Cover(above,first-1,cuts);Cover(here,first,cuts);
        for(int y=first;y<=end;y++){
            Cover(under,y+1,cuts);
            for(int x=from;x<=to;x++){
                int i=x-from+1;
                if(!here[i])continue;
                int rim=!above[i]||!here[i-1]?1:!under[i]||!here[i+1]?-1:0;
                Mark(x,y,1,level+rim+(mark?.Invoke((x-left)*side,y-top)??0));
            }
            var spare=above;above=here;here=under;under=spare;
        }
        void Cover(Span<bool> row,int y,Span<float> cuts)
        {
            row.Clear();
            int crossed=0;
            for(int i=0,j=n-1;i<n;j=i++){
                float ax=left+p[i*2]*side,ay=top+p[i*2+1],bx=left+p[j*2]*side,by=top+p[j*2+1];
                if(ay>y!=by>y)cuts[crossed++]=(bx-ax)*(y-ay)/(by-ay)+ax;
            }
            // Every edge to the right of a pixel turns it inside out.
            for(int k=0;k<crossed;k++)for(int i=0;i<row.Length && from-1+i<cuts[k];i++)row[i]=!row[i];
        }
        Set(ramp);
    }
    public void Plate(string ramp,int level,params float[] p)=>Plate(ramp,level,null,p);
    /// <summary>A tapered blade, horn or spike from a base point along an angle.</summary>
    public void Spike(string ramp,float x,float y,float angle,float length,float thick,int level=3)
    {
        float c=MathF.Cos(angle),s=MathF.Sin(angle),w=thick/2;
        Plate(ramp,level,x-s*w,y+c*w,x+c*length*.7f-s*w*.8f,y+s*length*.7f+c*w*.8f,
            x+c*length,y+s*length,x+c*length*.7f+s*w*.8f,y+s*length*.7f-c*w*.8f,x+s*w,y-c*w);
    }
    /// <summary>A pointed leaf with a lit spine.</summary>
    public void Leaf(float x,float y,float angle,float length,string ramp)
    {
        float c=MathF.Cos(angle),s=MathF.Sin(angle);
        Ball(x+c*length*.5f,y+s*length*.5f,length*.55f,Math.Max(1.6f,length*.27f),ramp,angle);
        Line(x+c,y+s,x+c*length*.8f,y+s*length*.8f,ramp.Split(' ')[4]);
    }
    /// <summary>A one pixel line without an outline.</summary>
    public void Line(float x,float y,float u,float v,string hex)
    {
        int steps=Math.Max(1,(int)MathF.Ceiling(Scale*Math.Max(Math.Abs(u-x),Math.Abs(v-y))));
        for(int i=0;i<=steps;i++)Dot(x+(u-x)*i/steps,y+(v-y)*i/steps,1,1,hex);
    }
    public void Dot(float x,float y,int w,int h,string hex)
    {
        x*=Scale;y*=Scale;
        if(w>1)w=(int)MathF.Round(w*Scale);
        if(h>1)h=(int)MathF.Round(h*Scale);
        int a=(int)MathF.Round(left+x*side)-(side<0?w-1:0),b=(int)MathF.Round(top+y);
        uint ink=Canvas.Bits(hex);
        for(int j=0;j<h;j++)for(int i=0;i<w;i++)
            if((uint)(a+i)<(uint)width && (uint)(b+j)<(uint)height)paint[(b+j)*width+a+i]=ink;
    }
    /// <summary>A slanted glowing eye in a dark socket.</summary>
    public void Eye(float x,float y,string hex,int size=3)
    {
        Dot(x-1,y-2,size+2,4,"150d1c");
        Dot(x,y-1,size,2,hex);Dot(x+size-1,y-1,1,1,"fffbe0");
    }
    /// <summary>Light the outer edge of everything drawn so far. Colours run from the lit side to the shaded side, then inward.</summary>
    /// <param name="keep">Leaves the edge alone where it returns false, so a neck can run on into a body.</param>
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public void Rime(string lit,string shade,string inner,Func<float,float,bool> keep=null)
    {
        var solid=Array.ConvertAll(paint,c=>c!=0);
        bool In(int x,int y)=>(uint)x<(uint)width && (uint)y<(uint)height && solid[y*width+x];
        uint high=Canvas.Bits(lit),low=Canvas.Bits(shade),soft=Canvas.Bits(inner);
        for(int y=0;y<height;y++)for(int x=0;x<width;x++){
            if(!solid[y*width+x] || keep!=null && !keep((x-left)*side/Scale,(y-top)/Scale))continue;
            bool above=!In(x-1,y)||!In(x,y-1),below=!In(x+1,y)||!In(x,y+1);
            if(above||below)paint[y*width+x]=above?high:low;
            else if(!In(x-1,y-1)||!In(x-2,y)||!In(x,y-2)||!In(x+1,y+1)||!In(x+2,y)||!In(x,y+2))paint[y*width+x]=soft;
        }
    }
    /// <summary>The finished frame. Nothing can be added after this.</summary>
    public Image Bake()
    {
        return Canvas.Finish(Done());
    }
    /// <summary>The same as plain pixels, which any thread can make.</summary>
    public Canvas.Sheet Done()
    {
        space=(depth,tone);
        return new(paint,width,height);
    }
    public int Crown
    {
        get {
            int first=paint.AsSpan().IndexOfAnyExcept(0u);
            return first<0?0:top-first/width;
        }
    }
}
