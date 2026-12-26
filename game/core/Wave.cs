using System;
using System.Numerics;
using System.Runtime.CompilerServices;

/// <summary>Sines for whole rows of pixels.</summary>
static class Wave
{
    static Vector<float> F(float v)=>new(v);
    /// <summary>MathF.Sin itself, one lane after the other. For the few groups where a quick sine will not do.</summary>
    public static Vector<float> Exact(Vector<float> x)
    {
        Span<float> all=stackalloc float[Vector<float>.Count];
        x.CopyTo(all);
        for(int i=0;i<all.Length;i++)all[i]=MathF.Sin(all[i]);
        return new(all);
    }
    /// <summary>A quick sine that is off by less than Slack.</summary>
    /// <remarks>Good for a first look. When the result decides something and lies close to the limit, ask Exact again.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector<float> Near(Vector<float> x)
    {
        if(!Vector.LessThanAll(Vector.Abs(x),F(50000)))return Exact(x);
        var n=x*F(0.636619772f)+F(12582912);
        var q=Vector.AsVectorInt32(n);
        n-=F(12582912);
        x=x-n*F(1.5703125f)-n*F(4.83751296997e-4f)-n*F(7.54978995489e-8f);
        var s=x*x;
        var sine=x+x*s*(F(-1.6666654611e-1f)+s*(F(8.3321608736e-3f)+s*F(-1.9515295891e-4f)));
        var cosine=F(1)+s*(F(-.5f)+s*(F(4.166664568298827e-2f)+s*(F(-1.388731625493765e-3f)+s*F(2.443315711809948e-5f))));
        var pick=Vector.ConditionalSelect(Vector.Equals(q&Vector<int>.One,Vector<int>.Zero),sine,cosine);
        return pick^Vector.AsVectorSingle((q&new Vector<int>(2))<<30);
    }
    public const float Slack=4e-6f;
    /// <summary>0, 1, 2 and so on, one number for each lane.</summary>
    public static readonly Vector<float> Steps=Count();
    static Vector<float> Count()
    {
        Span<float> all=stackalloc float[Vector<float>.Count];
        for(int i=0;i<all.Length;i++)all[i]=i;
        return new(all);
    }
}
