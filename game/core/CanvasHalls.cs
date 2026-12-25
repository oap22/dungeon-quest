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
