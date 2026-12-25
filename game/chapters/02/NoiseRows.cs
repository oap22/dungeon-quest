using System;
using System.Runtime.CompilerServices;
using System.Numerics;

// The noise of the landscapes, a row at a time. See Noise in BeyondTheRiver.cs.
internal sealed partial class RiverPaint
{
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
}
