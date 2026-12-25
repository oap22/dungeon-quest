using System;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using Godot;

// Whole picture passes and short strokes for the outdoor scenes.
public sealed partial class Canvas
{
    /// <summary>The weight for Tint and Mix that stands for a part from 0 to 1.</summary>
    public static int Part(float amount)=>(int)(Math.Clamp(amount,0,1)*256);
    /// <summary>Move a short horizontal stroke towards a finished colour.</summary>
    public void TintRow(int x,int y,int width,uint color,int weight)
    {
        x+=left;y+=top;
        if((uint)y>=(uint)Height)return;
        int from=Math.Max(0,x),count=Math.Min(Width,x+width)-from;
        if(count>0)Mix(pixels.AsSpan(y*Width+from,count),color,weight);
    }

    // Some scenes mix colours as fractions, not in whole steps. These give the same rounding as Unpack, Color.Lerp and Bits.
    public static Vector128<float> Quad(Color c)=>Vector128.Create(c.R,c.G,c.B,c.A);
    static Vector128<float> Quad(uint p)=>
        Vector128.ConvertToSingle(Vector128.Create((int)(p&255),(int)(p>>8&255),(int)(p>>16&255),(int)(p>>24)))/Vector128.Create(255f);
    static uint Whole(Vector128<float> v)
    {
        var whole=Vector128.ConvertToInt32(Vector128.Min(Vector128.Max(v*255f,Vector128<float>.Zero),Vector128.Create(255f))).AsUInt32();
        return whole.GetElement(0)|whole.GetElement(1)<<8|whole.GetElement(2)<<16|whole.GetElement(3)<<24;
    }
    /// <summary>Unpack(p).Lerp(color,amount) as a pixel.</summary>
    public static uint Fade(uint p,Vector128<float> color,float amount)
    {
        var from=Quad(p);
        return Whole(from+(color-from)*amount);
    }
    /// <summary>Lerp one pixel of the picture towards a colour.</summary>
    public void Fade(int x,int y,Vector128<float> color,float amount)
    {
        int i=At(x,y);
        if(i>=0)pixels[i]=Fade(pixels[i],color,amount);
    }
    /// <summary>Unpack(p).Darkened(amount) as a pixel.</summary>
    public static uint Darken(uint p,float amount)
    {
        float keep=1-amount;
        return Whole(Quad(p)*Vector128.Create(keep,keep,keep,1));
    }
    public void Darken(int x,int y,float amount)
    {
        int i=At(x,y);
        if(i>=0)pixels[i]=Darken(pixels[i],amount);
    }

    /// <summary>Set one pixel to a finished colour.</summary>
    public void Dot(int x,int y,uint color)
    {
        int i=At(x,y);
        if(i>=0)pixels[i]=color;
    }
    static Vector<uint> Trip(Vector<uint> bytes,Vector<float> keep)=>Vector.AsVectorUInt32(Vector.ConvertToInt32(
        Vector.ConvertToSingle(Vector.AsVectorInt32(bytes))/new Vector<float>(255f)*keep*new Vector<float>(255f)));
    /// <summary>Darken a run of pixels with the rounding of Color.Darkened. The amount goes from 0 to 1.</summary>
    public void DarkenRow(int x,int y,int width,float amount)
    {
        x+=left;y+=top;
        if((uint)y>=(uint)Height)return;
        int from=Math.Max(0,x),count=Math.Min(Width,x+width)-from,n=0;
        if(count<=0)return;
        var row=pixels.AsSpan(y*Width+from,count);
        var low=new Vector<uint>(255);var keep=new Vector<float>(1-amount);
        for(int wide=Vector<uint>.Count;n<=count-wide;n+=wide){
            var p=new Vector<uint>(row[n..]);
            (Trip(p&low,keep)|Trip(p>>>8&low,keep)<<8|Trip(p>>>16&low,keep)<<16|Trip(p>>>24,Vector<float>.One)<<24).CopyTo(row[n..]);
        }
        for(;n<count;n++)row[n]=Darken(row[n],amount);
    }
    static Vector<uint> Meet(Vector<uint> under,Vector<uint> over,Vector<float> amount)
    {
        var full=new Vector<float>(255f);
        Vector<float> a=Vector.ConvertToSingle(Vector.AsVectorInt32(under))/full,b=Vector.ConvertToSingle(Vector.AsVectorInt32(over))/full;
        return Vector.AsVectorUInt32(Vector.ConvertToInt32((a+(b-a)*amount)*full));
    }
    /// <summary>Lerp a run of pixels towards another run, each by its own part from 0 to 1. A part of 0 leaves the pixel alone.</summary>
    public void FadeRow(int x,int y,ReadOnlySpan<uint> over,ReadOnlySpan<float> parts)
    {
        x+=left;y+=top;
        if((uint)y>=(uint)Height || x<0 || x+over.Length>Width)return;
        var row=pixels.AsSpan(y*Width+x,over.Length);
        var low=new Vector<uint>(255);
        int n=0;
        for(int wide=Vector<uint>.Count;n<=row.Length-wide;n+=wide){
            Vector<uint> p=new(row[n..]),q=new(over[n..]);var part=new Vector<float>(parts[n..]);
            var made=Meet(p&low,q&low,part)|Meet(p>>>8&low,q>>>8&low,part)<<8|Meet(p>>>16&low,q>>>16&low,part)<<16|Meet(p>>>24,q>>>24,part)<<24;
            Vector.ConditionalSelect(Vector.AsVectorUInt32(Vector.GreaterThan(part,Vector<float>.Zero)),made,p).CopyTo(row[n..]);
        }
        for(;n<row.Length;n++)if(parts[n]>0)row[n]=Fade(row[n],Quad(over[n]),parts[n]);
    }

    // How dark each window corner is for one amount: the lost light in the low byte, the night blue in the high byte.
    ushort[] rim;
    byte[] rimLevel;
    // The middle of each row stays clear from the first number to the second.
    (int From,int To)[] clear;
    float rimAmount=-1;
    void Rim(float amount)
    {
        if(rimAmount==amount)return;
        rimAmount=amount;
        if(rim==null){
            rim=new ushort[pixels.Length];rimLevel=new byte[pixels.Length];clear=new (int,int)[Height];
            for(int y=0;y<Height;y++){
                for(int x=0;x<Width;x++){
                    float u=(x-Width/2f)/(Width/2f),v=(y-Height/2f)/(Height/2f);
                    float d=Math.Clamp((u*u*.8f+v*v*.75f-.55f)/.95f,0,1);
                    rimLevel[y*Width+x]=(byte)(255*MathF.Floor(d*10+((x&1)*2+(y&1)*3&3)*.25f)/10.75f);
                }
                var row=rimLevel.AsSpan(y*Width,Width);
                int from=Width/2,to=from;
                while(from>0 && row[from-1]==0)from--;
                while(to<Width && row[to]==0)to++;
                clear[y]=(from,to);
            }
        }
        Span<ushort> part=stackalloc ushort[256];
        for(int i=1;i<256;i++){var dusk=new Dusk(amount*i/255);part[i]=(ushort)(256-dusk.Keep|(uint)dusk.Blue<<8);}
        part[0]=0;
        for(int y=0;y<Height;y++){
            var (from,to)=clear[y];
            int at=y*Width;
            for(int i=at;i<at+from;i++)rim[i]=part[rimLevel[i]];
            for(int i=at+to;i<at+Width;i++)rim[i]=part[rimLevel[i]];
        }
    }
    /// <summary>Grade and then Vignette in one walk over the picture. An amount of 0 leaves the corners alone.</summary>
    public void Evening(float red,float green,float blue,float corners)
    {
        uint r=(uint)(red*256),g=(uint)(green*256),b=(uint)(blue*256);
        // Sixteen bits hold every sum up to here. Stranger lights take the plain way.
        if(Math.Max(r,Math.Max(g,b))>=512 || corners is <0 or >.99f || float.IsNaN(corners)){
            Grade(red,green,blue);
            if(corners!=0)Vignette(corners);
            return;
        }
        if(corners>0)Rim(corners);
        for(int y=0;y<Height;y++){
            var row=pixels.AsSpan(y*Width,Width);
            var (from,to)=corners>0?clear[y]:(0,Width);
            if(from>0)Tone(row[..from],rim.AsSpan(y*Width,from),r,g,b);
            Tone(row[from..to],default,r,g,b);
            if(to<Width)Tone(row[to..],rim.AsSpan(y*Width+to,Width-to),r,g,b);
        }
    }
    /// <summary>Vignette for an amount that stays the same for many frames.</summary>
    public void Corners(float amount)
    {
        if(amount is <=0 or >.99f || float.IsNaN(amount)){Vignette(amount);return;}
        Rim(amount);
        for(int y=0;y<Height;y++){
            var row=pixels.AsSpan(y*Width,Width);
            var (from,to)=clear[y];
            if(from>0)Night(row[..from],rim.AsSpan(y*Width,from));
            if(to<Width)Night(row[to..],rim.AsSpan(y*Width+to,Width-to));
        }
    }
    // Two channels share each step: red and blue, then green alone. Every product fits in 16 bits.
    static void Tone(Span<uint> row,ReadOnlySpan<ushort> dark,uint r,uint g,uint b)
    {
        int n=0,wide=Vector<uint>.Count;
        // A light above 1 adds its surplus, because the whole product would not fit.
        uint r0=Math.Min(r,256),g0=Math.Min(g,256),b0=Math.Min(b,256);
        Vector<ushort> baseRb=Vector.AsVectorUInt16(new Vector<uint>(r0|b0<<16)),moreRb=Vector.AsVectorUInt16(new Vector<uint>(r-r0|b-b0<<16)),
            baseG=Vector.AsVectorUInt16(new Vector<uint>(g0)),moreG=Vector.AsVectorUInt16(new Vector<uint>(g-g0)),full=new(255);
        bool more=r>256 || g>256 || b>256;
        var odd=new Vector<uint>(0xff00ff);var low=new Vector<uint>(255);var top=new Vector<uint>(0xff000000);
        ref uint start=ref MemoryMarshal.GetReference(row);
        if(dark.IsEmpty){
            for(;n<=row.Length-wide;n+=wide){
                var p=Vector.LoadUnsafe(ref start,(nuint)n);
                var rb=Vector.AsVectorUInt16(p&odd);var green=Vector.AsVectorUInt16(p>>>8&low);
                var lit=rb*baseRb>>>8;var leaf=green*baseG>>>8;
                if(more){lit=Vector.Min(full,lit+(rb*moreRb>>>8));leaf=Vector.Min(full,leaf+(green*moreG>>>8));}
                (Vector.AsVectorUInt32(lit)|Vector.AsVectorUInt32(leaf)<<8|p&top).StoreUnsafe(ref start,(nuint)n);
            }
        }else{
            ref ushort rims=ref MemoryMarshal.GetReference(dark);
            Vector<ushort> whole=new(256),nightRb=Vector.AsVectorUInt16(new Vector<uint>(shade&0xff00ff)),nightG=Vector.AsVectorUInt16(new Vector<uint>(shade>>8&255));
            for(;n<=row.Length-wide*2;n+=wide){
                var p=Vector.LoadUnsafe(ref start,(nuint)n);
                var m=Vector.WidenLower(Vector.LoadUnsafe(ref rims,(nuint)n));
                var rb=Vector.AsVectorUInt16(p&odd);var green=Vector.AsVectorUInt16(p>>>8&low);
                var lit=rb*baseRb>>>8;var leaf=green*baseG>>>8;
                if(more){lit=Vector.Min(full,lit+(rb*moreRb>>>8));leaf=Vector.Min(full,leaf+(green*moreG>>>8));}
                var lost=m&low;var ink=m>>>8;
                var keep=whole-Vector.AsVectorUInt16(lost|lost<<16);var blue=Vector.AsVectorUInt16(ink|ink<<16);var rest=whole-blue;
                lit=(lit*keep>>>8)*rest+nightRb*blue>>>8;
                leaf=(leaf*keep>>>8)*rest+nightG*blue>>>8;
                (Vector.AsVectorUInt32(lit)|Vector.AsVectorUInt32(leaf)<<8|p&top).StoreUnsafe(ref start,(nuint)n);
            }
        }
        for(;n<row.Length;n++){
            uint p=row[n];
            uint R=Math.Min(255,(p&255)*r>>8),G=Math.Min(255,(p>>8&255)*g>>8),B=Math.Min(255,(p>>16&255)*b>>8);
            p=R|G<<8|B<<16|p&0xff000000;
            row[n]=dark.IsEmpty?p:Night(p,dark[n]);
        }
    }
    static uint Night(uint p,uint m)
    {
        if(m==0)return p;
        uint keep=256-(m&255);
        return Mix((p&0xff00ff)*keep>>8&0xff00ff|(p&0xff00)*keep>>8&0xff00|p&0xff000000,shade,(int)(m>>8));
    }
    static void Night(Span<uint> row,ReadOnlySpan<ushort> dark)
    {
        int n=0,wide=Vector<uint>.Count;
        var odd=new Vector<uint>(0xff00ff);var low=new Vector<uint>(255);var top=new Vector<uint>(0xff000000);
        Vector<ushort> whole=new(256),nightRb=Vector.AsVectorUInt16(new Vector<uint>(shade&0xff00ff)),nightG=Vector.AsVectorUInt16(new Vector<uint>(shade>>8&255));
        ref uint start=ref MemoryMarshal.GetReference(row);
        ref ushort rims=ref MemoryMarshal.GetReference(dark);
        for(;n<=row.Length-wide*2;n+=wide){
            var p=Vector.LoadUnsafe(ref start,(nuint)n);
            var m=Vector.WidenLower(Vector.LoadUnsafe(ref rims,(nuint)n));
            var lost=m&low;var ink=m>>>8;
            var keep=whole-Vector.AsVectorUInt16(lost|lost<<16);var blue=Vector.AsVectorUInt16(ink|ink<<16);var rest=whole-blue;
            var rb=(Vector.AsVectorUInt16(p&odd)*keep>>>8)*rest+nightRb*blue>>>8;
            var g=(Vector.AsVectorUInt16(p>>>8&low)*keep>>>8)*rest+nightG*blue>>>8;
            (Vector.AsVectorUInt32(rb)|Vector.AsVectorUInt32(g)<<8|p&top).StoreUnsafe(ref start,(nuint)n);
        }
        for(;n<row.Length;n++)row[n]=Night(row[n],dark[n]);
    }
}
