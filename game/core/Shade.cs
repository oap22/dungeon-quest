using System;
using System.Numerics;
using System.Runtime.InteropServices;
using Godot;

// Light comes from the upper left everywhere. Shadows fall down and to the right.
public sealed partial class Canvas
{
    static readonly uint shade=Pack(new Color("12142b"));
    // A shadow keeps some colour of the ground and leans towards night blue.
    static uint Dim(uint pixel,float amount)=>Dim(pixel,new Dusk(amount));
    static uint Dim(uint pixel,Dusk dusk)
    {
        uint rb=(pixel&0xff00ff)*dusk.Keep>>8&0xff00ff,g=(pixel&0xff00)*dusk.Keep>>8&0xff00;
        return Mix(rb|g|pixel&0xff000000,shade,dusk.Blue);
    }
    // One strength of shadow, worked out once for many pixels.
    readonly struct Dusk(float amount)
    {
        public readonly uint Keep=(uint)(int)(256*(1-amount));
        public readonly int Blue=(int)(amount*70);
    }
    // The same for a strip. The colour's part of the sum comes ready made.
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    static Vector<uint> Dim(Vector<uint> p,Dusk dusk,Vector<uint> rb,Vector<uint> g)
    {
        Vector<uint> odd=new(0xff00ff),even=new(0xff00);
        uint rest=256-(uint)dusk.Blue;
        return ((p&odd)*dusk.Keep>>>8&odd)*rest+rb>>>8&odd|((p&even)*dusk.Keep>>>8&even)*rest+g>>>8&even|p&new Vector<uint>(0xff000000);
    }
    /// <summary>Darken the ground wherever a row of a sprite is solid.</summary>
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    static void DimRow(ReadOnlySpan<uint> body,Span<uint> ground,Dusk dusk,int solid)
    {
        uint least=(uint)solid<<24,blue=(uint)dusk.Blue;
        int i=0,wide=Vector<uint>.Count;
        Vector<uint> limit=new(least),rb=new((shade&0xff00ff)*blue),g=new((shade&0xff00)*blue);
        for(;i<=body.Length-wide;i+=wide){
            var hit=Vector.GreaterThanOrEqual(new Vector<uint>(body[i..]),limit);
            if(hit==Vector<uint>.Zero)continue;
            var p=new Vector<uint>(ground[i..]);
            Vector.ConditionalSelect(hit,Dim(p,dusk,rb,g),p).CopyTo(ground[i..]);
        }
        for(;i<body.Length;i++)if(body[i]>=least)ground[i]=Dim(ground[i],dusk);
    }

    /// <summary>Darken the ground directly under a body.</summary>
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    public void Contact(int x,int y,int rx,int ry,float amount=.42f)
    {
        Dusk near=new(amount),far=new(amount*.62f);
        int low=Math.Max(-ry,-top-y),high=Math.Min(ry,Height-1-top-y),start=Math.Max(-rx,-left-x),stop=Math.Min(rx,Width-1-left-x),wide=Vector<uint>.Count;
        if(stop<start || high<low)return;
        uint nearBlue=(uint)near.Blue,farBlue=(uint)far.Blue;
        Vector<uint> nearRb=new((shade&0xff00ff)*nearBlue),nearG=new((shade&0xff00)*nearBlue),farRb=new((shade&0xff00ff)*farBlue),farG=new((shade&0xff00)*farBlue);
        Vector<float> across=new(rx*rx+.6f),one=Vector<float>.One,half=new(.5f);
        var steps=Steps;
        for(int j=low;j<=high;j++){
            float v=j*j/(ry*ry+.6f);
            var row=pixels.AsSpan((y+j+top)*Width+x+start+left,stop-start+1);
            var down=new Vector<float>(v);
            int n=0;
            // Two flat steps keep the edge in the pixel style.
            for(;n<=row.Length-wide;n+=wide){
                var i=steps+new Vector<int>(start+n);
                var d=Vector.ConvertToSingle(i*i)/across+down;
                if(Vector.GreaterThanAll(d,one))continue;
                var p=new Vector<uint>(row[n..]);
                var dark=Vector.ConditionalSelect(Vector.AsVectorUInt32(Vector.LessThan(d,half)),Dim(p,near,nearRb,nearG),Dim(p,far,farRb,farG));
                Vector.ConditionalSelect(Vector.AsVectorUInt32(Vector.GreaterThan(d,one)),p,dark).CopyTo(row[n..]);
            }
            for(;n<row.Length;n++){
                int i=start+n;
                float d=i*i/(rx*rx+.6f)+v;
                if(d<=1)row[n]=Dim(row[n],d<.5f?near:far);
            }
        }
    }

    /// <summary>Project the outline of a sprite onto the ground.</summary>
    /// <param name="source">Sprite sheet.</param>
    /// <param name="crop">Cell in the sheet.</param>
    /// <param name="at">Top left corner of the drawn cell.</param>
    /// <param name="feet">Row of the cell that touches the ground.</param>
    /// <param name="amount">Darkness at the feet. The far end is lighter.</param>
    /// <param name="length">Shadow length as a part of the sprite height.</param>
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    public void Cast(Image source,Rect2I crop,Vector2I at,int feet,float amount=.38f,float length=.58f,int solid=128)
    {
        var sheet=Read(source);
        int width=sheet.Width,reach=(int)(feet*length);
        // Only every second row is drawn.
        for(int row=0;row<reach;row+=2){
            int from=crop.Position.Y+feet-1-(int)((row+.5f)/length);
            if(from<crop.Position.Y)break;
            int shift=(int)(row*1.15f);
            float ink=amount*(1-.45f*row/reach);
            int line=at.Y+feet-1+row/2+top,edge=at.X+shift+left;
            if((uint)line>=(uint)Height)continue;
            int first=Math.Max(0,-edge),last=Math.Min(crop.Size.X,Width-edge);
            if(last<=first)continue;
            var dusk=new Dusk(ink);
            var body=sheet.Pixels.AsSpan(from*width+crop.Position.X+first,last-first);
            var ground=pixels.AsSpan(line*Width+edge+first,last-first);
            DimRow(body,ground,dusk,solid);
        }
    }

    /// <summary>Cast the shadow of an upright block, such as a house or a wall.</summary>
    /// <param name="x">Left edge of the block.</param>
    /// <param name="y">Ground line at the front of the block.</param>
    /// <param name="width">Block width.</param>
    /// <param name="depth">Ground depth behind the front line.</param>
    /// <param name="reach">Shadow length on the ground.</param>
    /// <param name="amount">Darkness.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    public void CastBlock(int x,int y,int width,int depth,int reach,float amount=.36f)
    {
        // Union of the footprint moved along the light. The block itself stays lit.
        Dusk dark=new(amount),rim=new(amount*.6f);
        int right=Math.Min(x+width+reach,Width-left),foot=Math.Min(y+reach/2,Height-top);
        for(int j=Math.Max(y-depth,-top);j<foot;j++)for(int i=Math.Max(x,-left);i<right;i++){
            if(i<x+width && j<y)continue;
            float first=Math.Max(Math.Max(0,i-x-width+1),(j-y+1)*2),last=Math.Min(Math.Min(reach,i-x),(j-y+depth)*2);
            if(first>last)continue;
            // Break up the far edge so it does not read as a ruler line.
            float end=(reach-first)/Math.Max(1,reach*.2f)+(i*7+j*13)%5*.12f;
            int at=(j+top)*Width+i+left;
            if(end>.3f)pixels[at]=Dim(pixels[at],end<1?rim:dark);
        }
    }

    /// <summary>Add a pool of light in flat steps, brighter towards the middle.</summary>
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    public void Glow(int x,int y,int rx,int ry,Color color,float amount)
    {
        int r=(int)(color.R*255),g=(int)(color.G*255),b=(int)(color.B*255);
        int low=Math.Max(-ry,-top-y),high=Math.Min(ry,Height-1-top-y);
        int near=Math.Max(-rx,-left-x),far=Math.Min(rx,Width-1-left-x);
        // Dark or strange lights keep the plain sum. The fast one needs numbers that are not negative.
        float strong=amount*256;
        bool plain=r<0 || g<0 || b<0 || !(strong>=0 && strong<=8192) || Math.Max(r,Math.Max(g,b))>1024;
        // How far out each column lies is the same on every row.
        Span<float> outs=!plain && far-near<800?stackalloc float[Math.Max(0,far-near+1)]:default;
        for(int i=0;i<outs.Length;i++)outs[i]=(near+i)*(near+i)/(float)(rx*rx);
        plain|=outs.IsEmpty;
        for(int j=low;j<=high;j++){
            float v=j*j/(float)(ry*ry);
            if(v>=1)continue;
            int odd=(y+j&1)*3,start=near,stop=far;
            // The ellipse is narrow far from the middle. One spare pixel on each side covers the rounding.
            int half=(int)(rx*MathF.Sqrt(1-v))+2;
            start=Math.Max(start,-half);stop=Math.Min(stop,half);
            if(stop<start)continue;
            var row=pixels.AsSpan((y+j+top)*Width+x+start+left,stop-start+1);
            int n=0;
            if(!plain){
                Vector<float> down=new(v),seven=new(7f),one=Vector<float>.One,power=new(amount);
                Vector<uint> red=new((uint)r),green=new((uint)g),blue=new((uint)b),full=new(255),extra=new(24);
                Vector<float> dither=Dither(x+start,odd);
                ref uint first=ref MemoryMarshal.GetReference(row);
                ref float out0=ref MemoryMarshal.GetReference(outs[(start-near)..]);
                for(int wide=Vector<uint>.Count;n<=row.Length-wide;n+=wide){
                    var d=one-Vector.SquareRoot(Vector.LoadUnsafe(ref out0,(nuint)n)+down);
                    if(Vector.LessThanOrEqualAll(d,Vector<float>.Zero))continue;
                    var level=Vector.Floor(d*seven+dither)/seven;
                    var w=Vector.AsVectorUInt32(Vector.ConvertToInt32(Vector.Min(one,level)*power*256f)&Vector.GreaterThan(d,Vector<float>.Zero));
                    var p=Vector.LoadUnsafe(ref first,(nuint)n);
                    Vector<uint> R=p&full,G=p>>>8&full,B=p>>>16&full;
                    R=Vector.Min(full,R+((R+extra)*red*w>>>16));
                    G=Vector.Min(full,G+((G+extra)*green*w>>>16));
                    B=Vector.Min(full,B+((B+extra)*blue*w>>>16));
                    (R|G<<8|B<<16|p&new Vector<uint>(0xff000000)).StoreUnsafe(ref first,(nuint)n);
                }
            }
            for(;n<row.Length;n++){
                int i=start+n;
                float d=1-MathF.Sqrt(i*i/(float)(rx*rx)+v);
                if(d<=0)continue;
                // An ordered pattern hides the steps between the bands.
                float level=MathF.Floor(d*7+((x+i&1)*2+odd&3)*.25f)/7;
                int w=(int)(Math.Min(1,level)*amount*256);
                uint p=row[n];
                // Light multiplies the surface, so dark joints stay dark.
                int R=(int)(p&255),G=(int)(p>>8&255),B=(int)(p>>16&255);
                R=Math.Min(255,R+(R+24)*r*w/65536);G=Math.Min(255,G+(G+24)*g*w/65536);B=Math.Min(255,B+(B+24)*b*w/65536);
                row[n]=(uint)(R|G<<8|B<<16)|p&0xff000000;
            }
        }
    }
    static readonly Vector<int> Steps=Count();
    static Vector<int> Count()
    {
        Span<int> all=stackalloc int[Vector<int>.Count];
        for(int i=0;i<all.Length;i++)all[i]=i;
        return new(all);
    }
    // The pattern of one row repeats every two pixels.
    static Vector<float> Dither(int x,int odd)
    {
        Span<float> all=stackalloc float[Vector<float>.Count];
        for(int i=0;i<all.Length;i++)all[i]=((x+i&1)*2+odd&3)*.25f;
        return new(all);
    }

    /// <summary>Darken the window corners so the eye stays near the traveller.</summary>
    public void Vignette(float amount)
    {
        if(corners==null){
            corners=new byte[pixels.Length];
            for(int y=0;y<Height;y++)for(int x=0;x<Width;x++){
                float u=(x-Width/2f)/(Width/2f),v=(y-Height/2f)/(Height/2f);
                float d=Math.Clamp((u*u*.8f+v*v*.75f-.55f)/.95f,0,1);
                corners[y*Width+x]=(byte)(255*MathF.Floor(d*10+((x&1)*2+(y&1)*3&3)*.25f)/10.75f);
            }
        }
        // The corners hold a few levels of darkness. Work each one out once.
        Span<uint> keep=stackalloc uint[256],blue=stackalloc uint[256];
        for(int i=0;i<256;i++){var dusk=new Dusk(amount*i/255);keep[i]=dusk.Keep;blue[i]=(uint)dusk.Blue;}
        keep[0]=256;blue[0]=0;
        uint red=shade&0xff00ff,green=shade&0xff00;
        int wide=Vector<uint>.Count;
        Span<uint> k=stackalloc uint[wide],m=stackalloc uint[wide];
        for(int y=0;y<Height;y++){
            var row=pixels.AsSpan(y*Width,Width);
            var dark=corners.AsSpan(y*Width,Width);
            int x=0;
            for(;x<=Width-wide;x+=wide){
                var here=dark.Slice(x,wide);
                if(here.IndexOfAnyExcept((byte)0)<0)continue;
                for(int i=0;i<wide;i++){k[i]=keep[here[i]];m[i]=blue[here[i]];}
                Vector<uint> p=new(row[x..]),hold=new(k),ink=new(m),odd=new(0xff00ff),even=new(0xff00),rest=new Vector<uint>(256)-ink;
                var rb=(p&odd)*hold>>>8&odd;
                var g=(p&even)*hold>>>8&even;
                ((rb*rest+ink*red>>>8&odd)|(g*rest+ink*green>>>8&even)|p&new Vector<uint>(0xff000000)).CopyTo(row[x..]);
            }
            for(;x<Width;x++)if(dark[x]>0)row[x]=Dim(row[x],amount*dark[x]/255);
        }
    }
    byte[] corners;

    /// <summary>Sky colour for a whole scene. Multiplying keeps the contrast that a flat wash removes.</summary>
    public void Grade(float red,float green,float blue)
    {
        uint r=(uint)(red*256),g=(uint)(green*256),b=(uint)(blue*256);
        var strips=MemoryMarshal.Cast<uint,Vector<uint>>(pixels.AsSpan());
        var full=new Vector<uint>(255);
        for(int i=0;i<strips.Length;i++){
            var p=strips[i];
            strips[i]=Vector.Min(full,(p&full)*r>>>8)|Vector.Min(full,(p>>>8&full)*g>>>8)<<8|Vector.Min(full,(p>>>16&full)*b>>>8)<<16|p&new Vector<uint>(0xff000000);
        }
        for(int i=strips.Length*Vector<uint>.Count;i<pixels.Length;i++){
            uint p=pixels[i];
            uint R=Math.Min(255,(p&255)*r>>8),G=Math.Min(255,(p>>8&255)*g>>8),B=Math.Min(255,(p>>16&255)*b>>8);
            pixels[i]=R|G<<8|B<<16|p&0xff000000;
        }
    }
}
