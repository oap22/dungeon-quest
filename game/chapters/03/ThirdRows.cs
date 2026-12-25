using System;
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
        var plane=new byte[Wide*H];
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
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static void Mix(float[] line,float[] blend,int cw,Span<float> to)
    {
        for(int k=0,x=0;x<W;k++){
            int end=Math.Min(W,x+cw);
            float a=line[k],b=line[k+1]-line[k];
            for(;x<=end-Vector<float>.Count;x+=Vector<float>.Count)(F(a)+b*new Vector<float>(blend,x)).CopyTo(to[x..]);
            for(;x<end;x++)to[x]=a+b*blend[x];
        }
    }
    /// <summary>Most of the 15 pixels around each one decide.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static byte[] Smooth(byte[] from,int step,bool across)
    {
        int size=Vector<byte>.Count;
        var to=new byte[W*H];
        var least=new Vector<byte>((byte)step);
        if(across){
            Span<byte> ones=stackalloc byte[Wide+2*size],two=stackalloc byte[Wide+2*size],four=stackalloc byte[Wide+2*size],eight=stackalloc byte[Wide+2*size];
            for(int y=0;y<H;y++){
                ones.Clear();
                var row=from.AsSpan(y*W,W);
                if(row.IndexOfAnyExcept((byte)0)<0)continue;
                for(int x=0;x<W;x+=size){
                    int at=Math.Min(x,W-size);
                    (Vector.GreaterThanOrEqual(new Vector<byte>(row[at..]),least)&Vector<byte>.One).CopyTo(ones[(Side+at)..]);
                }
                for(int x=0;x<Wide;x+=size)(new Vector<byte>(ones[x..])+new Vector<byte>(ones[(x+1)..])).CopyTo(two[x..]);
                for(int x=0;x<Wide;x+=size)(new Vector<byte>(two[x..])+new Vector<byte>(two[(x+2)..])).CopyTo(four[x..]);
                for(int x=0;x<Wide;x+=size)(new Vector<byte>(four[x..])+new Vector<byte>(four[(x+4)..])).CopyTo(eight[x..]);
                var line=to.AsSpan(y*W,W);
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
            return to;
        }
        var sums=new byte[W];
        for(int y=-7;y<H;y++){
            for(int x=0;x<W;x+=size){
                int at=Math.Min(x,W-size);
                // The last group overlaps the one before, so it is done alone below.
                if(at<x)break;
                var sum=new Vector<byte>(sums,at);
                if(y+7<H)sum+=Vector.Min(new Vector<byte>(from,(y+7)*W+at),Vector<byte>.One);
                if(y>=8)sum-=Vector.Min(new Vector<byte>(from,(y-8)*W+at),Vector<byte>.One);
                sum.CopyTo(sums,at);
            }
            for(int x=W/size*size;x<W;x++){
                if(y+7<H && from[(y+7)*W+x]>0)sums[x]++;
                if(y>=8 && from[(y-8)*W+x]>0)sums[x]--;
            }
            if(y<0)continue;
            var limit=new Vector<byte>((byte)(y<7 || y>H-8?4:7));
            for(int x=0;x<W;x+=size){
                int at=Math.Min(x,W-size);
                (Vector.GreaterThan(new Vector<byte>(sums,at),limit)&Vector<byte>.One).CopyTo(to,y*W+at);
            }
        }
        return to;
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
