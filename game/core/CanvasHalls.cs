using System;
using System.Numerics;
using System.Runtime.InteropServices;
using Godot;

// Finished layers go from the painters to the frame without a trip through the engine.
internal sealed partial class RiverPaint
{
    /// <summary>Put the finished picture on a canvas of the same size.</summary>
    internal void Finish(Canvas target)=>Finish(target.Pixels);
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
