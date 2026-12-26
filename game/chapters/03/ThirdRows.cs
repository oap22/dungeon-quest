using System;
using System.Buffers;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using System.Numerics;
using System.Runtime.InteropServices;

// Whole rows of the land at once. The sums are the plain ones, so the ground stays the same to the last pixel.
[Ready]
internal sealed partial class ThirdLandscape
{
    static Vector<float> F(float v)=>new(v);
    // Room beside each row, so that a look to the side needs no test.
    const int Side=32,Wide=W+2*Side;
    /// <summary>The next marked place in a row, or the end.</summary>
    static int Next(ReadOnlySpan<byte> marks,int x)
    {
        if(x>=marks.Length)return marks.Length;
        int n=marks[x..].IndexOfAnyExcept((byte)0);
        return n<0?marks.Length:x+n;
    }
    /// <summary>1 where the ground is this high. The first and the last pixel of a row go on past the picture.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    byte[] High(int step)
    {
        var plane=BorrowBytes();
        var least=new Vector<byte>((byte)step);
        for(int y=0;y<H;y++){
            var from=level.AsSpan(y*W,W);var to=plane.AsSpan(y*Wide,Wide);
            for(int x=0;x<W;x+=Vector<byte>.Count){
                int at=Math.Min(x,W-Vector<byte>.Count);
                (Vector.GreaterThanOrEqual(new Vector<byte>(from[at..]),least)&Vector<byte>.One).CopyTo(to[(Side+at)..]);
            }
            to[..Side].Fill(to[Side]);to[(Side+W)..].Fill(to[Side+W-1]);
        }
        return plane;
    }
    /// <summary>The number of the nearest step to the upper left that is marked, or 0. A row at a time.</summary>
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static void Shade(byte[] plane,int y,int last,int rise,bool clamp,Span<byte> to)
    {
        to.Clear();
        var own=plane.AsSpan(y*Wide+Side);
        // The nearest one comes last and wins.
        for(int k=last;k>=2;k-=2){
            int row=y-k/2-rise;
            if(row<0){if(!clamp)continue;row=0;}
            var from=plane.AsSpan(row*Wide+Side-k);
            var mark=new Vector<byte>((byte)k);
            for(int x=0;x<W;x+=Vector<byte>.Count){
                int at=Math.Min(x,W-Vector<byte>.Count);
                Vector.ConditionalSelect(Vector.Equals(new Vector<byte>(from[at..]),Vector<byte>.Zero),new Vector<byte>(to[at..]),mark).CopyTo(to[at..]);
            }
        }
        for(int x=0;x<W;x+=Vector<byte>.Count){
            int at=Math.Min(x,W-Vector<byte>.Count);
            (new Vector<byte>(to[at..])&Vector.Equals(new Vector<byte>(own[at..]),Vector<byte>.Zero)).CopyTo(to[at..]);
        }
    }
    /// <summary>Random numbers on a wide lattice, and the smooth ground between them.</summary>
    // A land is painted once in a while, so these loops have to be fast the first time they run.
    sealed class Cloth
    {
        readonly int cw,ch,columns;
        readonly float[] knots,blend=new float[W];
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        internal Cloth(Random rng,int cw,int ch)
        {
            this.cw=cw;this.ch=ch;columns=W/cw+3;
            knots=new float[columns*(H/ch+3)];
            for(int i=0;i<knots.Length;i++)knots[i]=rng.NextSingle();
            for(int x=0;x<W;x++)blend[x]=x<cw?Ease(x/(float)cw):blend[x-cw];
        }
        static float Ease(float t)=>t*t*(3-2*t);
        /// <summary>Every knot of a row, as wide as its square.</summary>
        void Spread(int row,Span<float> to)
        {
            for(int k=0,x=0;k<columns && x<to.Length;k++,x+=cw)to.Slice(x,Math.Min(cw,to.Length-x)).Fill(knots[row*columns+k]);
        }
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        internal void Fill(float[] field,int y0,int y1)
        {
            // Whole vectors, so that the last one of a row needs no care.
            int size=Vector<float>.Count,known=-1,far=(W+cw+size-1)/size*size;
            Span<float> top=stackalloc float[far],low=stackalloc float[far],line=stackalloc float[far];
            ref float a=ref MemoryMarshal.GetReference(top),b=ref MemoryMarshal.GetReference(low),c=ref MemoryMarshal.GetReference(line),part=ref blend[0];
            for(int y=y0;y<y1;y++){
                if(y/ch!=known){known=y/ch;Spread(known,top);Spread(known+1,low);}
                var t=F(Ease(y%ch/(float)ch));
                for(nuint x=0;x<(nuint)far;x+=(nuint)size){
                    var from=Vector.LoadUnsafe(ref a,x);
                    (from+(Vector.LoadUnsafe(ref b,x)-from)*t).StoreUnsafe(ref c,x);
                }
                ref float to=ref field.AsSpan(y*W,W)[0];
                for(int x=0;x<W;x+=size){
                    var at=(nuint)Math.Min(x,W-size);
                    var from=Vector.LoadUnsafe(ref c,at);
                    (from+(Vector.LoadUnsafe(ref c,at+(nuint)cw)-from)*Vector.LoadUnsafe(ref part,at)).StoreUnsafe(ref to,at);
                }
            }
        }
    }
    // Large numbers of buffers come and go with each land, so they are borrowed.
    readonly List<float[]> fields=new();
    readonly List<byte[]> planes=new();
    float[] Borrow(){var all=ArrayPool<float>.Shared.Rent(W*H);fields.Add(all);return all;}
    byte[] BorrowBytes(){var all=ArrayPool<byte>.Shared.Rent(Wide*H);planes.Add(all);return all;}
    void GiveBack()
    {
        foreach(var all in fields)ArrayPool<float>.Shared.Return(all);
        foreach(var all in planes)ArrayPool<byte>.Shared.Return(all);
        fields.Clear();planes.Clear();
    }
    /// <summary>Do some rows on each free core. The work must stay in its own rows.</summary>
    static void Rows(Action<int,int> work)
    {
        const int parts=8;
        Parallel.For(0,parts,n=>work(H*n/parts,H*(n+1)/parts));
    }
    /// <summary>The same for columns. Every part but the last is a whole number of vectors wide.</summary>
    static void Columns(Action<int,int> work)
    {
        const int parts=8,wide=W/parts/32*32;
        Parallel.For(0,parts,n=>work(wide*n,n==parts-1?W:wide*(n+1)));
    }
    /// <summary>One of a few colours for each tone. Tones past the end get the last one.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Vector<uint> Pick(uint[] ink,int count,Vector<int> tone)
    {
        var hue=new Vector<uint>(ink[0]);
        for(int n=1;n<count;n++)hue=Vector.ConditionalSelect(Vector.AsVectorUInt32(Vector.GreaterThanOrEqual(tone,new Vector<int>(n))),new Vector<uint>(ink[n]),hue);
        return hue;
    }
    /// <summary>Most of the 15 pixels around each one decide, first along the rows and then along the columns.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static void Across(byte[] from,byte[] to,byte step,int y0,int y1)
    {
        int size=Vector<byte>.Count;
        var least=new Vector<byte>(step);
        Span<byte> ones=stackalloc byte[Wide+2*size],two=stackalloc byte[Wide+2*size],four=stackalloc byte[Wide+2*size],eight=stackalloc byte[Wide+2*size];
        for(int y=y0;y<y1;y++){
            var row=from.AsSpan(y*W,W);
            var line=to.AsSpan(y*W,W);
            if(row.IndexOfAnyExcept((byte)0)<0){line.Clear();continue;}
            ones.Clear();
            for(int x=0;x<W;x+=size){
                int at=Math.Min(x,W-size);
                (Vector.GreaterThanOrEqual(new Vector<byte>(row[at..]),least)&Vector<byte>.One).CopyTo(ones[(Side+at)..]);
            }
            for(int x=0;x<Wide;x+=size)(new Vector<byte>(ones[x..])+new Vector<byte>(ones[(x+1)..])).CopyTo(two[x..]);
            for(int x=0;x<Wide;x+=size)(new Vector<byte>(two[x..])+new Vector<byte>(two[(x+2)..])).CopyTo(four[x..]);
            for(int x=0;x<Wide;x+=size)(new Vector<byte>(four[x..])+new Vector<byte>(four[(x+4)..])).CopyTo(eight[x..]);
            for(int x=0;x<W;x+=size){
                int at=Math.Min(x,W-size),i=Side+at-7;
                var sum=new Vector<byte>(eight[i..])+new Vector<byte>(eight[(i+8)..])-new Vector<byte>(ones[(i+15)..]);
                (Vector.GreaterThan(sum,new Vector<byte>(7))&Vector<byte>.One).CopyTo(line[at..]);
            }
            // The ends of a row see less of it.
            for(int x=0;x<W;x=x==6?W-7:x+1){
                int i=Side+x-7;
                line[x]=(byte)(eight[i]+eight[i+8]-ones[i+15]>4?1:0);
            }
        }
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static void Down(byte[] from,byte[] to,int x0,int x1)
    {
        int size=Vector<byte>.Count,whole=x0+(x1-x0)/size*size;
        var sums=new byte[W];
        for(int y=-7;y<H;y++){
            for(int x=x0;x<whole;x+=size){
                var sum=new Vector<byte>(sums,x);
                if(y+7<H)sum+=new Vector<byte>(from,(y+7)*W+x);
                if(y>=8)sum-=new Vector<byte>(from,(y-8)*W+x);
                sum.CopyTo(sums,x);
            }
            for(int x=whole;x<x1;x++){
                if(y+7<H)sums[x]+=from[(y+7)*W+x];
                if(y>=8)sums[x]-=from[(y-8)*W+x];
            }
            if(y<0)continue;
            var limit=new Vector<byte>((byte)(y<7 || y>H-8?4:7));
            for(int x=x0;x<x1;x+=size){
                int at=Math.Min(x,x1-size);
                (Vector.GreaterThan(new Vector<byte>(sums,at),limit)&Vector<byte>.One).CopyTo(to,y*W+at);
            }
        }
    }
    /// <summary>Mark the places where two rows of a mask differ, and find the first.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static int Unlike(bool[] mask,int a,int b,byte[] marks)
    {
        ReadOnlySpan<byte> one=Bytes(mask).Slice(a,marks.Length),two=Bytes(mask).Slice(b,marks.Length);
        for(int x=0;x<marks.Length;x+=Vector<byte>.Count){
            int at=Math.Min(x,marks.Length-Vector<byte>.Count);
            (new Vector<byte>(one[at..])^new Vector<byte>(two[at..])).CopyTo(marks,at);
        }
        return Next(marks,0);
    }
    uint Hue(string color)=>Canvas.Bits(dry?Dried(color):color);
    static Span<byte> Bytes(bool[] marks)=>MemoryMarshal.AsBytes<bool>(marks);
    // Every prop is painted on the same sheet. Only its own part is cleared and read.
    const int Half=70,Tall=150;
    readonly Canvas bench=new(2*Half+1,Tall+9,Half,Tall);
    Canvas Clean(int half,int tall)
    {
        if(half>Half || tall>Tall)return new(2*half+1,tall+9,half,tall);
        bench.FillRect(-half,-tall,2*half+1,tall+9,0);
        return bench;
    }
}
