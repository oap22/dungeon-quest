using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.InteropServices;

// Faster ways to lay the same pixels, for the later chapters.
public sealed partial class Canvas
{
    /// <summary>A finished layer that is laid down many times. It knows where it is solid and where it is empty.</summary>
    public sealed class Decal
    {
        public readonly Canvas Art;
        // Start, length, and 1 for solid or 0 for see-through. Empty runs are left out.
        internal readonly (int Start,int Length,bool Solid)[] Runs;
        public Decal(Canvas art)
        {
            Art=art;
            var runs=new List<(int,int,bool)>(2048);
            const int Least=16; // Shorter runs cost more than they save.
            for(int y=0;y<art.Height;y++){
                int row=y*art.Width,from=0,x=0;
                while(x<art.Width){
                    uint a=art.pixels[row+x]>>24;
                    int end=x+1;
                    while(end<art.Width && art.pixels[row+end]>>24==a)end++;
                    if((a==0 || a==255) && end-x>=Least){
                        if(x>from)runs.Add((row+from,x-from,false));
                        if(a==255)runs.Add((row+x,end-x,true));
                        from=end;
                    }
                    x=end;
                }
                if(art.Width>from)runs.Add((row+from,art.Width-from,false));
            }
            // Solid rows that follow each other are one copy.
            for(int i=1;i<runs.Count;i++)
                if(runs[i].Item3 && runs[i-1].Item3 && runs[i-1].Item1+runs[i-1].Item2==runs[i].Item1){
                    runs[i]=(runs[i-1].Item1,runs[i-1].Item2+runs[i].Item2,true);
                    runs[i-1]=(0,0,true);
                }
            runs.RemoveAll(r=>r.Item2==0);
            Runs=runs.ToArray();
        }
    }
    /// <summary>The same as Blend for a layer of the same shape.</summary>
    public void Blend(Decal layer)
    {
        var art=layer.Art;
        if(art.Width!=Width || art.Height!=Height || art.left!=left || art.top!=top){Blend(art);return;}
        foreach(var (start,length,solid) in layer.Runs){
            if(solid)art.pixels.AsSpan(start,length).CopyTo(pixels.AsSpan(start,length));
            else{
                int x=start%Width-left,y=start/Width-top;
                Copy(art.pixels,Width,Height,new(start%Width,start/Width,length,1),new(x,y),true);
            }
        }
    }
    /// <summary>Lay a small picture over this one with its origin on a point.</summary>
    public void Blend(Canvas art,int x,int y)=>Copy(art.pixels,art.Width,art.Height,new(0,0,art.Width,art.Height),new(x-art.left,y-art.top),true);
    /// <summary>Move a rectangle towards one colour. The weight goes from 0 to 256.</summary>
    public void Veil(int x,int y,int width,int height,uint color,int weight)
    {
        int right=Math.Min(Width,x+width+left),bottom=Math.Min(Height,y+height+top);
        x=Math.Max(0,x+left);y=Math.Max(0,y+top);
        if(right>x)for(;y<bottom;y++)Mix(pixels.AsSpan(y*Width+x,right-x),color,weight);
    }
    /// <summary>A pixel after its trip through a Color and back. A few bytes lose one on the way, and that is part of the pictures.</summary>
    public static uint Trip(uint p)=>trips[p&255]|trips[p>>8&255]<<8|trips[p>>16&255]<<16|trips[p>>24]<<24;
    /// <summary>A colour like 0x7a707c as one pixel, with the rounding of Color8 and back.</summary>
    public static uint Dye(int rgb)=>trips[rgb>>16&255]|trips[rgb>>8&255]<<8|trips[rgb&255]<<16|0xff000000;
    /// <summary>Move each pixel towards one colour and then towards another, with a weight for each pixel.</summary>
    /// <param name="weights">The first weight in the low byte and the second in the next byte. Both are below 256.</param>
    public static void Mix(Span<uint> row,uint first,uint second,ReadOnlySpan<uint> weights)
    {
        int i=0,wide=Vector<uint>.Count;
        Vector<uint> odd=new(0xff00ff),top=new(0xff000000),low=new(255),both=new(0x10001);
        Vector<ushort> all=new(256),
            rb1=Vector.AsVectorUInt16(new Vector<uint>(first&0xff00ff)),g1=Vector.AsVectorUInt16(new Vector<uint>(first>>8&255)),
            rb2=Vector.AsVectorUInt16(new Vector<uint>(second&0xff00ff)),g2=Vector.AsVectorUInt16(new Vector<uint>(second>>8&255));
        for(;i<=row.Length-wide;i+=wide){
            var a=new Vector<uint>(row[i..]);
            var m=new Vector<uint>(weights[i..]);
            // A byte times at most 256 fits 16 bits, so one multiplication serves two channels.
            var w=Vector.AsVectorUInt16((m&low)*both);
            var rb=Vector.AsVectorUInt16(a&odd);var g=Vector.AsVectorUInt16(a>>>8&odd);
            rb=rb*(all-w)+rb1*w>>>8;g=g*(all-w)+g1*w>>>8;
            w=Vector.AsVectorUInt16((m>>>8&low)*both);
            rb=rb*(all-w)+rb2*w>>>8;g=g*(all-w)+g2*w>>>8;
            ((a&top)|Vector.AsVectorUInt32(rb)|(Vector.AsVectorUInt32(g)&low)<<8).CopyTo(row[i..]);
        }
        for(;i<row.Length;i++)row[i]=Mix(Mix(row[i],first,(int)(weights[i]&255)),second,(int)(weights[i]>>8&255));
    }
}
