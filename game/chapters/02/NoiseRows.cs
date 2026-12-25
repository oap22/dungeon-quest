using System;
using System.Runtime.CompilerServices;
using System.Numerics;

// The noise of the landscapes, a row at a time. See Noise in BeyondTheRiver.cs.
internal sealed partial class RiverPaint
{
    int Salt=>seed*69069;
    /// <summary>Smooth noise for rows of pixels: Noise((x+from)*scale,y,size) for every x from 0, and any y between two heights.</summary>
    /// <remarks>The lattice only changes every few rows, so its lines are mixed once, and a row is a mix of two of them.</remarks>
    sealed class Weave
    {
        readonly float[] lines;
        readonly float size;
        readonly int wide,first;
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        internal Weave(RiverPaint land,int wide,int from,float scale,float size,float top,float bottom)
        {
            this.size=size;this.wide=wide;
            first=(int)MathF.Floor(top/size);
            int count=(int)MathF.Floor(bottom/size)-first+2,lanes=Vector<float>.Count;
            lines=GC.AllocateUninitializedArray<float>(count*wide);
            var row=new Vector<int>(land.Salt);
            Vector<float> one=Vector<float>.One,two=new(2f),three=new(3f);
            int i=0;
            for(;i+lanes<=wide;i+=lanes){
                var x=Vector.ConvertToSingle(Counted+new Vector<int>(i+from))*new Vector<float>(scale)/new Vector<float>(size);
                var floor=Vector.Floor(x);
                var a=Vector.ConvertToInt32(floor);
                var u=x-floor;
                u*=u*(three-two*u);
                var left=a*374761393+row;var right=(a+Vector<int>.One)*374761393+row;
                for(int b=0;b<count;b++){
                    var down=new Vector<int>(unchecked((b+first)*668265263));
                    (Dots(left+down)*(one-u)+Dots(right+down)*u).CopyTo(lines,b*wide+i);
                }
            }
            for(;i<wide;i++){
                float x=(i+from)*scale/size;
                int a=(int)MathF.Floor(x);
                float u=x-a;
                u*=u*(3-2*u);
                for(int b=0;b<count;b++)lines[b*wide+i]=land.Lattice(a,b+first)*(1-u)+land.Lattice(a+1,b+first)*u;
            }
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Vector<float> Dots(Vector<int> key)
        {
            var h=Vector.AsVectorUInt32(key);
            h=(h^h>>>13)*1274126177;
            return Vector.ConvertToSingle(Vector.AsVectorInt32((h^h>>>16)&new Vector<uint>(1023)))/new Vector<float>(511.5f)-Vector<float>.One;
        }
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        internal void Row(Span<float> into,float y)
        {
            y/=size;
            int b=(int)MathF.Floor(y);
            float v=y-b;
            v*=v*(3-2*v);
            ReadOnlySpan<float> top=lines.AsSpan((b-first)*wide,wide),low=lines.AsSpan((b-first+1)*wide,wide);
            int i=0,lanes=Vector<float>.Count;
            Vector<float> up=new(1-v),down=new(v);
            for(;i+lanes<=into.Length;i+=lanes)(new Vector<float>(top[i..])*up+new Vector<float>(low[i..])*down).CopyTo(into[i..]);
            for(;i<into.Length;i++)into[i]=top[i]*(1-v)+low[i]*v;
        }
    }
    /// <summary>The noise of one column of pixels: Noise(x,y,size) for one x. Most steps down stay in the same square of the lattice.</summary>
    ref struct Upright(RiverPaint land,float x,float size)
    {
        int known=int.MinValue;
        float top,low;
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        internal float At(float y)
        {
            y/=size;
            int b=(int)MathF.Floor(y);
            if(b!=known){
                known=b;
                float along=x/size;
                int a=(int)MathF.Floor(along);
                float u=along-a;
                u*=u*(3-2*u);
                top=land.Lattice(a,b)*(1-u)+land.Lattice(a+1,b)*u;low=land.Lattice(a,b+1)*(1-u)+land.Lattice(a+1,b+1)*u;
            }
            float v=y-b;
            v*=v*(3-2*v);
            return top*(1-v)+low*v;
        }
    }
    static readonly Vector<int> Counted=Vector.ConvertToInt32(Waves.Steps);
    /// <summary>Noise for a whole row of whole places, a step apart: Noise(x0+i*step,y,size).</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Noise(Span<float> to,int x0,float y,float size,int step=1)
    {
        y/=size;
        int b=(int)MathF.Floor(y);
        float v=y-b;
        v*=v*(3-2*v);
        int i=0,lanes=Vector<float>.Count;
        Vector<int> high=new(unchecked(b*668265263+Salt)),low=new(unchecked((b+1)*668265263+Salt));
        Vector<float> one=Vector<float>.One,two=new(2f),three=new(3f),up=new(1-v),down=new(v);
        for(;i+lanes<=to.Length;i+=lanes){
            var x=Vector.ConvertToSingle((Counted+new Vector<int>(i))*step+new Vector<int>(x0))/new Vector<float>(size);
            var floor=Vector.Floor(x);
            var a=Vector.ConvertToInt32(floor);
            var u=x-floor;
            u*=u*(three-two*u);
            Vector<int> left=a*374761393,right=(a+Vector<int>.One)*374761393;
            var back=one-u;
            ((Weave.Dots(left+high)*back+Weave.Dots(right+high)*u)*up+(Weave.Dots(left+low)*back+Weave.Dots(right+low)*u)*down).CopyTo(to[i..]);
        }
        for(;i<to.Length;i++)to[i]=Spot(x0+i*step,b,v,size);
    }
    // One pixel of such a row.
    float Spot(int at,int b,float v,float size)
    {
        float x=at/size;
        int a=(int)MathF.Floor(x);
        float u=x-a;
        u*=u*(3-2*u);
        return (Lattice(a,b)*(1-u)+Lattice(a+1,b)*u)*(1-v)+(Lattice(a,b+1)*(1-u)+Lattice(a+1,b+1)*u)*v;
    }
    // Rect for one pixel.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void Dot(int x,int y,int c)
    {
        x+=left;y+=top;
        if((uint)x>=(uint)width || (uint)y>=(uint)height)return;
        pixels[y*width+x]=c;
        if(raised)solid[y*width+x]=true;
    }
}
