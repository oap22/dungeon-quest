using System;
using System.Collections.Generic;

/// <summary>Arithmetic on small vectors for the enemy nets. The game only runs it forward.
/// The training tool turns on Learning, and then Back sends the error to every weight. One set of code does both, so they cannot differ.</summary>
internal sealed class Graph
{
    /// <summary>A vector in the calculation, with the slope of the error at each number.</summary>
    internal sealed class Vec
    {
        internal readonly float[] V,G;
        /// <summary>Numbers from outside. Nothing before them learns, so nobody needs their slope.</summary>
        internal bool Given;
        internal Vec(float[] v,bool learning){V=v;G=learning?new float[v.Length]:null;}
        internal int Length=>V.Length;
    }
    enum Kind { Layer, Tanh, Sigmoid, Softmax, Join, Blend, Times, Rest, Mix, Match, Fade }
    /// <summary>One step that Back walks through again.</summary>
    readonly record struct Deed(Kind Kind,Vec To,Vec A,Vec B=null,Vec C=null,Vec D=null,Vec[] Rows=null,int At=0,float Scale=0);
    readonly float[] weights,slopes;
    readonly Columns columns;
    readonly List<Deed> tape;
    // Vectors that were used before and may be used again. A design asks for the same sizes in the same order each time.
    readonly List<Vec> pool;
    int used;
    internal bool Learning=>slopes!=null;
    /// <summary>Where the weights of the current part start, for a net that is built from other nets.</summary>
    internal int Start;
    /// <summary>Slopes has one number for each weight. Leave it out in the game.</summary>
    /// <param name="columns">The same weights turned round, if somebody has them already.</param>
    /// <param name="pool">Vectors of an earlier graph that is done.</param>
    internal Graph(float[] weights,float[] slopes=null,Columns columns=null,List<Vec> pool=null)
    {
        (this.weights,this.slopes)=(weights,slopes);
        this.columns=columns ?? new(weights);this.pool=pool ?? new();
        tape=slopes==null?null:new();
    }

    /// <summary>All vectors since the last call may be used again, except the ones that Keep took out.</summary>
    internal void Recycle()=>used=0;
    /// <summary>These vectors stay as they are.</summary>
    internal void Keep(List<Vec> memory)
    {
        if(memory==null)return;
        for(int i=0;i<used;i++)if(memory.Contains(pool[i]))pool[i]=null;
    }
    internal Vec Of(params float[] v)=>new(v,Learning);
    /// <summary>What a net sees.</summary>
    internal Vec Given(ReadOnlySpan<float> v)
    {
        var x=New(v.Length);
        v.CopyTo(x.V);
        x.Given=true;
        return x;
    }
    // The numbers in it can be old ones.
    Vec New(int size)
    {
        if(used==pool.Count)pool.Add(null);
        var one=pool[used];
        if(one==null || one.Length!=size || one.G!=null!=Learning)pool[used]=one=new(new float[size],Learning);
        else if(Learning)Array.Clear(one.G);
        used++;
        one.Given=false;
        return one;
    }
    readonly Vec[][] room=new Vec[2][];
    /// <summary>A place for a list of rows. Learning needs a new one each time, because Back reads it later.</summary>
    internal Span<Vec> Room(int which,int size)
    {
        if(Learning || !(room[which]?.Length>=size))room[which]=new Vec[Learning?size:Math.Max(size,64)];
        return room[which].AsSpan(0,size);
    }

    /// <summary>A full layer: a table of weights and one extra weight for each output. It uses (inputs+1)*outputs weights from the given place.</summary>
    internal Vec Layer(Vec x,int outputs,int at)
    {
        at+=Start;
        var y=New(outputs);
        Lanes.Layer(columns.Layer(at,x.Length,outputs),x.V,y.V);
        tape?.Add(new(Kind.Layer,y,x,At:at));
        return y;
    }
    internal static int Size(int inputs,int outputs)=>(inputs+1)*outputs;
    internal Vec Tanh(Vec x)
    {
        var y=New(x.Length);
        for(int i=0;i<x.Length;i++)y.V[i]=MathF.Tanh(x.V[i]);
        tape?.Add(new(Kind.Tanh,y,x));
        return y;
    }
    internal Vec Sigmoid(Vec x)
    {
        var y=New(x.Length);
        for(int i=0;i<x.Length;i++)y.V[i]=1/(1+MathF.Exp(-x.V[i]));
        tape?.Add(new(Kind.Sigmoid,y,x));
        return y;
    }
    /// <summary>Shares that add up to 1.</summary>
    internal Vec Softmax(Vec x)
    {
        var y=New(x.Length);
        float top=float.MinValue,sum=0;
        foreach(float v in x.V)top=Math.Max(top,v);
        for(int i=0;i<x.Length;i++)sum+=y.V[i]=MathF.Exp(x.V[i]-top);
        for(int i=0;i<x.Length;i++)y.V[i]/=sum;
        tape?.Add(new(Kind.Softmax,y,x));
        return y;
    }
    internal Vec Join(Vec a,Vec b)
    {
        var y=New(a.Length+b.Length);
        a.V.CopyTo(y.V,0);b.V.CopyTo(y.V,a.Length);
        tape?.Add(new(Kind.Join,y,a,b));
        return y;
    }
    /// <summary>a*x+b*y, number by number, where a and b are vectors too.</summary>
    internal Vec Blend(Vec a,Vec x,Vec b,Vec y)
    {
        var z=New(x.Length);
        for(int i=0;i<z.Length;i++)z.V[i]=a.V[i]*x.V[i]+b.V[i]*y.V[i];
        tape?.Add(new(Kind.Blend,z,a,x,b,y));
        return z;
    }
    internal Vec Times(Vec x,Vec y)
    {
        var z=New(x.Length);
        for(int i=0;i<z.Length;i++)z.V[i]=x.V[i]*y.V[i];
        tape?.Add(new(Kind.Times,z,x,y));
        return z;
    }
    /// <summary>1-x.</summary>
    internal Vec Rest(Vec x)
    {
        var y=New(x.Length);
        for(int i=0;i<y.Length;i++)y.V[i]=1-x.V[i];
        tape?.Add(new(Kind.Rest,y,x));
        return y;
    }
    /// <summary>The rows added up, each times its share.</summary>
    internal Vec Mix(Vec shares,ReadOnlySpan<Vec> rows)
    {
        var y=New(rows[0].Length);
        Array.Clear(y.V);
        for(int k=0;k<rows.Length;k++)Lanes.Add(y.V,rows[k].V,shares.V[k]);
        tape?.Add(new(Kind.Mix,y,shares,Rows:rows.ToArray()));
        return y;
    }
    /// <summary>How well one vector fits each row.</summary>
    internal Vec Match(Vec x,ReadOnlySpan<Vec> rows)
    {
        float scale=1/MathF.Sqrt(x.Length);
        var y=New(rows.Length);
        int n=x.Length,k=0;
        Span<float> part=stackalloc float[n];
        for(int i=0;i<n;i++)part[i]=scale*x.V[i];
        // Four rows side by side, because the sum of one row has to wait for each of its numbers.
        for(;k+4<=rows.Length;k+=4){
            ReadOnlySpan<float> p=rows[k].V.AsSpan(0,n),q=rows[k+1].V.AsSpan(0,n),r=rows[k+2].V.AsSpan(0,n),s=rows[k+3].V.AsSpan(0,n);
            float a=0,b=0,c=0,d=0;
            for(int i=0;i<part.Length;i++){float v=part[i];a+=v*p[i];b+=v*q[i];c+=v*r[i];d+=v*s[i];}
            (y.V[k],y.V[k+1],y.V[k+2],y.V[k+3])=(a,b,c,d);
        }
        for(;k<rows.Length;k++){
            float sum=0;
            for(int i=0;i<n;i++)sum+=part[i]*rows[k].V[i];
            y.V[k]=sum;
        }
        tape?.Add(new(Kind.Match,y,x,Rows:rows.ToArray(),Scale:scale));
        return y;
    }
    static float Age(int k,int count,float length)=>(count-1-k)/length;
    /// <summary>Takes one weight times the age off each number. The last number is the newest.</summary>
    internal Vec Fade(Vec x,int length,int at)
    {
        at+=Start;
        var y=New(x.Length);
        for(int k=0;k<x.Length;k++)y.V[k]=x.V[k]-weights[at]*Age(k,x.Length,length);
        tape?.Add(new(Kind.Fade,y,x,At:at,Scale:length));
        return y;
    }
    /// <summary>Sends the slopes back from the results to the weights. Set G on the results first.</summary>
    internal void Back()
    {
        for(int i=tape.Count-1;i>=0;i--)Back(tape[i]);
        tape.Clear();
    }
    void Back(in Deed deed)
    {
        var (y,x,b)=(deed.To,deed.A,deed.B);
        switch(deed.Kind){
            case Kind.Layer:
                int n=x.Length;
                for(int j=0;j<y.Length;j++){
                    float d=y.G[j];
                    if(d==0)continue;
                    int row=deed.At+j*(n+1);
                    Lanes.Add(slopes.AsSpan(row,n),x.V,d);
                    if(!x.Given)Lanes.Add(x.G,weights.AsSpan(row,n),d);
                    slopes[row+n]+=d;
                }
                break;
            case Kind.Tanh:for(int i=0;i<x.Length;i++)x.G[i]+=y.G[i]*(1-y.V[i]*y.V[i]);break;
            case Kind.Sigmoid:for(int i=0;i<x.Length;i++)x.G[i]+=y.G[i]*y.V[i]*(1-y.V[i]);break;
            case Kind.Softmax:
                float mean=0;
                for(int i=0;i<x.Length;i++)mean+=y.G[i]*y.V[i];
                for(int i=0;i<x.Length;i++)x.G[i]+=y.V[i]*(y.G[i]-mean);
                break;
            case Kind.Join:
                if(!x.Given)for(int i=0;i<x.Length;i++)x.G[i]+=y.G[i];
                if(!b.Given)for(int i=0;i<b.Length;i++)b.G[i]+=y.G[x.Length+i];
                break;
            case Kind.Blend:
                var (c,e)=(deed.C,deed.D);
                for(int i=0;i<y.Length;i++){
                    float d=y.G[i];
                    x.G[i]+=d*b.V[i];b.G[i]+=d*x.V[i];c.G[i]+=d*e.V[i];e.G[i]+=d*c.V[i];
                }
                break;
            case Kind.Times:for(int i=0;i<y.Length;i++){x.G[i]+=y.G[i]*b.V[i];b.G[i]+=y.G[i]*x.V[i];}break;
            case Kind.Rest:for(int i=0;i<y.Length;i++)x.G[i]-=y.G[i];break;
            case Kind.Mix:
                for(int k=0;k<deed.Rows.Length;k++){
                    var row=deed.Rows[k];
                    float sum=x.G[k];
                    for(int i=0;i<y.Length;i++)sum+=y.G[i]*row.V[i];
                    x.G[k]=sum;
                    Lanes.Add(row.G,y.G,x.V[k]);
                }
                break;
            case Kind.Match:
                for(int k=0;k<deed.Rows.Length;k++){
                    float d=deed.Scale*y.G[k];
                    Lanes.Add(x.G,deed.Rows[k].V,d);
                    Lanes.Add(deed.Rows[k].G,x.V,d);
                }
                break;
            case Kind.Fade:for(int k=0;k<x.Length;k++){x.G[k]+=y.G[k];slopes[deed.At]-=y.G[k]*Age(k,x.Length,deed.Scale);}break;
        }
    }
}
