using System;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Threading;

/// <summary>The sums of the nets, several outputs at a time. Each output still adds its own numbers one after another,
/// so every bit is the same as in the plain loop.</summary>
internal static class Lanes
{
    static int Wide=>Vector<float>.Count;
    /// <summary>One full layer. Columns holds the weights of input 0 for all outputs, then those of input 1, and the extra weights at the end.</summary>
    internal static void Layer(ReadOnlySpan<float> columns,ReadOnlySpan<float> x,Span<float> y)
    {
        int m=y.Length,n=x.Length,j=0;
        if(columns.Length<(n+1)*m)throw new ArgumentException("Too few weights for this layer");
        ref float table=ref MemoryMarshal.GetReference(columns),to=ref MemoryMarshal.GetReference(y);
        ref float own=ref System.Runtime.CompilerServices.Unsafe.Add(ref table,n*m);
        Vector<float> At(ref float from,int k)=>Vector.LoadUnsafe(ref from,(nuint)k);
        for(;j+3*Wide<=m;j+=3*Wide){
            Vector<float> a=At(ref own,j),b=At(ref own,j+Wide),c=At(ref own,j+2*Wide);
            for(int i=0,k=j;i<n;i++,k+=m){
                var v=new Vector<float>(x[i]);
                a+=At(ref table,k)*v;b+=At(ref table,k+Wide)*v;c+=At(ref table,k+2*Wide)*v;
            }
            a.StoreUnsafe(ref to,(nuint)j);b.StoreUnsafe(ref to,(nuint)(j+Wide));c.StoreUnsafe(ref to,(nuint)(j+2*Wide));
        }
        for(;j<m && m>=Wide;j+=Wide){
            // The last lane can cover some outputs twice. They get the same numbers again.
            if(j+Wide>m)j=m-Wide;
            var a=At(ref own,j);
            for(int i=0,k=j;i<n;i++,k+=m)a+=At(ref table,k)*new Vector<float>(x[i]);
            a.StoreUnsafe(ref to,(nuint)j);
        }
        for(;j<m;j++){
            float sum=columns[n*m+j];
            for(int i=0,k=j;i<n;i++,k+=m)sum+=columns[k]*x[i];
            y[j]=sum;
        }
    }
    /// <summary>to+=times*from, number by number.</summary>
    internal static void Add(Span<float> to,ReadOnlySpan<float> from,float times)
    {
        int i=0;
        from=from[..to.Length];
        if(to.Length>=Wide){
            ref float a=ref MemoryMarshal.GetReference(to),b=ref MemoryMarshal.GetReference(from);
            var all=new Vector<float>(times);
            for(;i+Wide<=to.Length;i+=Wide)(Vector.LoadUnsafe(ref a,(nuint)i)+all*Vector.LoadUnsafe(ref b,(nuint)i)).StoreUnsafe(ref a,(nuint)i);
        }
        for(;i<to.Length;i++)to[i]+=times*from[i];
    }
}

/// <summary>The weights of a net once more, column by column as Lanes reads them. Each layer is turned when it is first used, and nets that share weights share this too.</summary>
internal sealed class Columns(float[] weights)
{
    // The shape belongs to the key, because two layers can read the same weights as tables of different shapes.
    sealed record Table(int At,int Inputs,int Outputs,float[] Turned);
    Table[] tables=Array.Empty<Table>();
    internal ReadOnlySpan<float> Layer(int at,int inputs,int outputs)
    {
        foreach(var one in Volatile.Read(ref tables))if(one.At==at && one.Inputs==inputs && one.Outputs==outputs)return one.Turned;
        var turned=new float[(inputs+1)*outputs];
        for(int j=0;j<outputs;j++)for(int i=0;i<=inputs;i++)turned[i*outputs+j]=weights[at+j*(inputs+1)+i];
        // Two threads may turn the same layer. One of the two lists wins, and both are right.
        Volatile.Write(ref tables,[..tables,new(at,inputs,outputs,turned)]);
        return turned;
    }
}
