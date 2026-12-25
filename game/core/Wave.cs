using System;
using System.Numerics;

/// <summary>Sines for whole rows of pixels.</summary>
static class Wave
{
    static Vector<double> D(double v)=>new(v);
    static Vector<float> F(float v)=>new(v);
    /// <summary>The same floats that MathF.Sin gives.</summary>
    /// <remarks>The sums are made in doubles, as the C library makes them, and are rounded once at the end.</remarks>
    public static Vector<float> Sin(Vector<float> x)
    {
        Vector.Widen(x,out var a,out var b);
        return Vector.Narrow(Half(a),Half(b));
    }
    static Vector<double> Half(Vector<double> x)
    {
        // This large number moves the count of quarter turns into the lowest bits.
        var n=x*D(0.63661977236758138)+D(6755399441055744);
        var q=Vector.AsVectorInt64(n);
        n-=D(6755399441055744);
        x=x-n*D(1.5707963267341256)-n*D(6.0771005065061922e-11);
        var s=x*x;var cube=x*s;var four=s*s;
        var sine=x+cube*D(-0.16666654943701084)+cube*s*(D(0.008332178146138854)+s*D(-0.00019517298981385725));
        var cosine=D(1)+s*D(-0.49999999725108224)+four*D(0.041666623324344516)+four*s*(D(-0.001388676379437604)+s*D(2.4390450703564542E-05));
        var pick=Vector.ConditionalSelect(Vector.Equals(q&new Vector<long>(1),Vector<long>.Zero),sine,cosine);
        return pick^Vector.AsVectorDouble((q&new Vector<long>(2))<<62);
    }
    /// <summary>A quick sine that is off by less than Slack.</summary>
    /// <remarks>Good for a first look. When the result decides something and lies close to the limit, ask MathF.Sin again.</remarks>
    public static Vector<float> Near(Vector<float> x)
    {
        if(!Vector.LessThanAll(Vector.Abs(x),F(8000)))return Sin(x);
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
