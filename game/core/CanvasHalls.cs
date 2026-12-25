using System;
using System.Runtime.CompilerServices;
using System.Numerics;
using System.Runtime.InteropServices;
using Godot;

// Finished layers go from the painters to the frame without a trip through the engine.
internal sealed partial class RiverPaint
{
    /// <summary>The finished picture for the engine. The canvas keeps its own copy, so nobody has to read it back.</summary>
    Image BakeOnce()
    {
        var all=new uint[pixels.Length];
        Finish(all);
        return Canvas.Made(new(all,width,height));
    }
    /// <summary>Smooth noise for a row of pixels: Noise((x+from)*scale,y,size) for every x from 0.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void NoiseRow(Span<float> into,int from,float scale,float y,float size)
    {
        y/=size;
        int b=(int)MathF.Floor(y);
        float v=y-b;
        v*=v*(3-2*v);
        int lanes=Vector<float>.Count,i=0,low=b*668265263+seed*69069,high=(b+1)*668265263+seed*69069;
        Vector<float> one=Vector<float>.One,two=new(2f),three=new(3f),up=new(1-v),down=new(v);
        for(;i+lanes<=into.Length;i+=lanes){
            var x=Vector.ConvertToSingle(Counted+new Vector<int>(i+from))*new Vector<float>(scale)/new Vector<float>(size);
            var floor=Vector.Floor(x);
            var a=Vector.ConvertToInt32(floor);
            var u=x-floor;
            u*=u*(three-two*u);
            var left=a*374761393;var right=(a+Vector<int>.One)*374761393;
            var top=Dots(left+new Vector<int>(low))*(one-u)+Dots(right+new Vector<int>(low))*u;
            var foot=Dots(left+new Vector<int>(high))*(one-u)+Dots(right+new Vector<int>(high))*u;
            (top*up+foot*down).CopyTo(into[i..]);
        }
        for(;i<into.Length;i++)into[i]=Smooth((i+from)*scale,size,b,v);
        static Vector<float> Dots(Vector<int> key)
        {
            var h=Vector.AsVectorUInt32(key);
            h=(h^h>>>13)*1274126177;
            return Vector.ConvertToSingle(Vector.AsVectorInt32((h^h>>>16)&new Vector<uint>(1023)))/new Vector<float>(511.5f)-Vector<float>.One;
        }
    }
    // The end of a row, with the height worked out already.
    float Smooth(float x,float size,int b,float v)
    {
        x/=size;
        int a=(int)MathF.Floor(x);
        float u=x-a;
        u*=u*(3-2*u);
        float top=Lattice(a,b)*(1-u)+Lattice(a+1,b)*u,low=Lattice(a,b+1)*(1-u)+Lattice(a+1,b+1)*u;
        return top*(1-v)+low*v;
    }
    static readonly Vector<int> Counted=Vector.ConvertToInt32(Waves.Steps);
    /// <summary>Put the finished picture on a canvas of the same size.</summary>
    internal void Finish(Canvas target)=>Finish(target.Pixels);
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Finish(uint[] target)
    {
        // Painters keep red in the high byte. Pixels keep it in the low one.
        var from=MemoryMarshal.Cast<int,Vector<uint>>(pixels.AsSpan());
        var to=MemoryMarshal.Cast<uint,Vector<uint>>(target.AsSpan(0,pixels.Length));
        Vector<uint> low=new(255),middle=new(0xff00),solid=new(0xff000000);
        for(int i=0;i<from.Length;i++){var c=from[i];to[i]=c>>>16&low|c&middle|(c&low)<<16|solid;}
        for(int i=from.Length*Vector<uint>.Count;i<pixels.Length;i++){uint c=(uint)pixels[i];target[i]=c>>16&255|c&0xff00|(c&255)<<16|0xff000000;}
    }
}
public sealed partial class Canvas
{
    /// <summary>An engine picture whose pixels are known already.</summary>
    internal static Image Made(Sheet sheet)
    {
        var image=Image.CreateFromData(sheet.Width,sheet.Height,false,Image.Format.Rgba8,MemoryMarshal.AsBytes<uint>(sheet.Pixels));
        sheets.Add(image,sheet);
        return image;
    }
    /// <summary>A pixel after one trip through a Color and back, which some pictures rely on.</summary>
    internal static uint Trip(uint p)=>trips[p&255]|trips[p>>8&255]<<8|trips[p>>16&255]<<16|trips[p>>24]<<24;
}
/// <summary>Sines for many pixels at once.</summary>
/// <remarks>They are a hair off the real ones, by less than Hair. Where a picture steps from one tone to the next, ask MathF.</remarks>
static class Waves
{
    internal const float Hair=1e-6f;
    /// <summary>Beyond this angle the sum gets coarse.</summary>
    internal const float Far=20000;
    internal static Vector<float> Sine(Vector<float> x)
    {
        // Take off whole half turns, in two parts so that nothing is lost.
        var turns=Vector.Floor(x*new Vector<float>(1/MathF.PI)+new Vector<float>(.5f));
        var r=x-turns*new Vector<float>(3.140625f)-turns*new Vector<float>(9.67653589793e-4f);
        var sign=Vector.AsVectorSingle(Vector.ShiftLeft(Vector.ConvertToInt32(turns),31));
        var q=r*r;
        var sum=((((new Vector<float>(-2.3889859e-8f)*q+new Vector<float>(2.7525562e-6f))*q-new Vector<float>(1.9840874e-4f))*q+new Vector<float>(8.3333310e-3f))*q-new Vector<float>(.16666667f))*q*r+r;
        return Vector.AsVectorSingle(Vector.AsVectorInt32(sum)^Vector.AsVectorInt32(sign));
    }
    internal static readonly Vector<float> Steps=Count();
    static Vector<float> Count()
    {
        Span<float> all=stackalloc float[Vector<float>.Count];
        for(int i=0;i<all.Length;i++)all[i]=i;
        return new(all);
    }
}
