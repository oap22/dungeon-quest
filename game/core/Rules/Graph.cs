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
    internal enum Kind { Layer, Tanh, Sigmoid, Softmax, Join, Blend, Times, Rest, Mix, Match, Fade }
    /// <summary>One step that Back walks through again. Its rows are the ones from First on, Count of them.</summary>
    internal record struct Deed(Kind Kind,Vec To,Vec A,Vec B,Vec C,Vec D,int First,int Count,int At,float Scale);
    /// <summary>Room for the vectors and the steps of a calculation. The next graph of the same thread can use it again, when this one is done.</summary>
    internal sealed class Store
    {
        // One shelf for each size, because the steps of two opponents ask for the same few sizes in another order.
        internal Vec[][] Shelves=new Vec[8][];
        internal int[] Sizes=new int[8],Used=new int[8];
        internal int Kinds;
        internal Deed[] Tape=Array.Empty<Deed>();
        internal Vec[] Rows=Array.Empty<Vec>();
        internal readonly Vec[][] Room=new Vec[2][];
        /// <summary>The shelf of this size.</summary>
        internal int Shelf(int size)
        {
            for(int i=0;i<Kinds;i++)if(Sizes[i]==size)return i;
            if(Kinds==Sizes.Length){Array.Resize(ref Shelves,2*Kinds);Array.Resize(ref Sizes,2*Kinds);Array.Resize(ref Used,2*Kinds);}
            Sizes[Kinds]=size;Used[Kinds]=0;Shelves[Kinds]=new Vec[4];
            return Kinds++;
        }
        internal void Clear()=>Array.Clear(Used,0,Kinds);
    }
    readonly float[] weights,slopes;
    readonly Columns columns;
    readonly Store store;
    int deeds,rows;
    internal bool Learning=>slopes!=null;
    /// <summary>Where the weights of the current part start, for a net that is built from other nets.</summary>
    internal int Start;
    /// <summary>Slopes has one number for each weight. Leave it out in the game.</summary>
    /// <param name="columns">The same weights turned round, if somebody has them already.</param>
    /// <param name="store">The room of an earlier graph that is done.</param>
    internal Graph(float[] weights,float[] slopes=null,Columns columns=null,Store store=null)
    {
        (this.weights,this.slopes)=(weights,slopes);
        this.columns=columns ?? new(weights);this.store=store ?? new();
        this.store.Clear();
    }

    /// <summary>All vectors since the last call may be used again, except the ones that Keep took out.</summary>
    internal void Recycle()=>store.Clear();
    /// <summary>These vectors stay as they are.</summary>
    internal void Keep(List<Vec> memory)
    {
        if(memory==null)return;
        for(int k=0;k<store.Kinds;k++){
            var shelf=store.Shelves[k];
            for(int i=0;i<store.Used[k];i++)if(memory.Contains(shelf[i]))shelf[i]=null;
        }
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
        int k=store.Shelf(size),used=store.Used[k]++;
        var shelf=store.Shelves[k];
        if(used==shelf.Length){Array.Resize(ref shelf,2*used);store.Shelves[k]=shelf;}
        ref var place=ref shelf[used];
        var one=place;
        // The same room can serve a graph that learns after one that does not.
        if(one==null || one.G==null && Learning)place=one=new(new float[size],Learning);
        else if(Learning)one.G.AsSpan().Clear();
        one.Given=false;
        return one;
    }
    /// <summary>A place for a list of rows, until somebody asks for the same place again.</summary>
    internal Span<Vec> Room(int which,int size)
    {
        ref var room=ref store.Room[which];
        if(!(room?.Length>=size))room=new Vec[Math.Max(size,64)];
        return room.AsSpan(0,size);
    }
    /// <summary>Writes a step down for Back. Only learning needs it.</summary>
    void Note(Kind kind,Vec to,Vec a,Vec b=null,Vec c=null,Vec d=null,ReadOnlySpan<Vec> list=default,int at=0,float scale=0)
    {
        if(!Learning)return;
        if(deeds==store.Tape.Length)Array.Resize(ref store.Tape,Math.Max(256,2*deeds));
        if(rows+list.Length>store.Rows.Length)Array.Resize(ref store.Rows,Math.Max(256,2*(rows+list.Length)));
        store.Tape[deeds++]=new(kind,to,a,b,c,d,rows,list.Length,at,scale);
        list.CopyTo(store.Rows.AsSpan(rows));
        rows+=list.Length;
    }

    /// <summary>A full layer: a table of weights and one extra weight for each output. It uses (inputs+1)*outputs weights from the given place.</summary>
    internal Vec Layer(Vec x,int outputs,int at)
    {
        at+=Start;
        var y=New(outputs);
        Lanes.Layer(columns.Layer(at,x.Length,outputs),x.V,y.V);
        Note(Kind.Layer,y,x,at:at);
        return y;
    }
    internal static int Size(int inputs,int outputs)=>(inputs+1)*outputs;
    internal Vec Tanh(Vec x)
    {
        var y=New(x.Length);
        for(int i=0;i<x.Length;i++)y.V[i]=MathF.Tanh(x.V[i]);
        Note(Kind.Tanh,y,x);
        return y;
    }
    internal Vec Sigmoid(Vec x)
    {
        var y=New(x.Length);
        for(int i=0;i<x.Length;i++)y.V[i]=1/(1+MathF.Exp(-x.V[i]));
        Note(Kind.Sigmoid,y,x);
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
        Note(Kind.Softmax,y,x);
        return y;
    }
    internal Vec Join(Vec a,Vec b)
    {
        var y=New(a.Length+b.Length);
        a.V.CopyTo(y.V,0);b.V.CopyTo(y.V,a.Length);
        Note(Kind.Join,y,a,b);
        return y;
    }
    /// <summary>a*x+b*y, number by number, where a and b are vectors too.</summary>
    internal Vec Blend(Vec a,Vec x,Vec b,Vec y)
    {
        var z=New(x.Length);
        for(int i=0;i<z.Length;i++)z.V[i]=a.V[i]*x.V[i]+b.V[i]*y.V[i];
        Note(Kind.Blend,z,a,x,b,y);
        return z;
    }
    internal Vec Times(Vec x,Vec y)
    {
        var z=New(x.Length);
        for(int i=0;i<z.Length;i++)z.V[i]=x.V[i]*y.V[i];
        Note(Kind.Times,z,x,y);
        return z;
    }
    /// <summary>1-x.</summary>
    internal Vec Rest(Vec x)
    {
        var y=New(x.Length);
        for(int i=0;i<y.Length;i++)y.V[i]=1-x.V[i];
        Note(Kind.Rest,y,x);
        return y;
    }
    /// <summary>The rows added up, each times its share.</summary>
    internal Vec Mix(Vec shares,ReadOnlySpan<Vec> rows)
    {
        var y=New(rows[0].Length);
        Array.Clear(y.V);
        for(int k=0;k<rows.Length;k++)Lanes.Add(y.V,rows[k].V,shares.V[k]);
        Note(Kind.Mix,y,shares,list:rows);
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
        Note(Kind.Match,y,x,list:rows,scale:scale);
        return y;
    }
    static float Age(int k,int count,float length)=>(count-1-k)/length;
    /// <summary>Takes one weight times the age off each number. The last number is the newest.</summary>
    internal Vec Fade(Vec x,int length,int at)
    {
        at+=Start;
        var y=New(x.Length);
        for(int k=0;k<x.Length;k++)y.V[k]=x.V[k]-weights[at]*Age(k,x.Length,length);
        Note(Kind.Fade,y,x,at:at,scale:length);
        return y;
    }
    /// <summary>Sends the slopes back from the results to the weights. Set G on the results first.</summary>
    internal void Back()
    {
        for(int i=deeds-1;i>=0;i--)Back(store.Tape[i]);
        deeds=rows=0;
    }
    void Back(in Deed deed)
    {
        var (y,x,b)=(deed.To,deed.A,deed.B);
        switch(deed.Kind){
            case Kind.Layer:
                Lanes.Back(weights.AsSpan(deed.At),slopes.AsSpan(deed.At),x.V,x.Given?default:x.G,y.G);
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
                var mixed=store.Rows.AsSpan(deed.First,deed.Count);
                for(int k=0;k<mixed.Length;k++){
                    var row=mixed[k];
                    float sum=x.G[k];
                    for(int i=0;i<y.Length;i++)sum+=y.G[i]*row.V[i];
                    x.G[k]=sum;
                    Lanes.Add(row.G,y.G,x.V[k]);
                }
                break;
            case Kind.Match:
                var matched=store.Rows.AsSpan(deed.First,deed.Count);
                for(int k=0;k<matched.Length;k++){
                    float d=deed.Scale*y.G[k];
                    Lanes.Add(x.G,matched[k].V,d);
                    Lanes.Add(matched[k].G,x.V,d);
                }
                break;
            case Kind.Fade:for(int k=0;k<x.Length;k++){x.G[k]+=y.G[k];slopes[deed.At]-=y.G[k]*Age(k,x.Length,deed.Scale);}break;
        }
    }
}
