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
        internal Vec(float[] v,bool learning){V=v;G=learning?new float[v.Length]:null;}
        internal int Length=>V.Length;
    }
    readonly float[] weights,slopes;
    readonly List<Action> tape;
    internal bool Learning=>slopes!=null;
    /// <summary>Where the weights of the current part start, for a net that is built from other nets.</summary>
    internal int Start;
    /// <summary>Slopes has one number for each weight. Leave it out in the game.</summary>
    internal Graph(float[] weights,float[] slopes=null){(this.weights,this.slopes)=(weights,slopes);tape=slopes==null?null:new();}

    internal Vec Of(params float[] v)=>new(v,Learning);
    Vec New(int size)=>new(new float[size],Learning);
    /// <summary>A full layer: a table of weights and one extra weight for each output. It uses (inputs+1)*outputs weights from the given place.</summary>
    internal Vec Layer(Vec x,int outputs,int at)
    {
        at+=Start;
        int n=x.Length;
        var y=New(outputs);
        for(int j=0;j<outputs;j++){
            int row=at+j*(n+1);
            float sum=weights[row+n];
            for(int i=0;i<n;i++)sum+=weights[row+i]*x.V[i];
            y.V[j]=sum;
        }
        tape?.Add(()=>{
            for(int j=0;j<outputs;j++){
                float d=y.G[j];
                if(d==0)continue;
                int row=at+j*(n+1);
                for(int i=0;i<n;i++){slopes[row+i]+=d*x.V[i];x.G[i]+=d*weights[row+i];}
                slopes[row+n]+=d;
            }
        });
        return y;
    }
    internal static int Size(int inputs,int outputs)=>(inputs+1)*outputs;
    internal Vec Tanh(Vec x)
    {
        var y=New(x.Length);
        for(int i=0;i<x.Length;i++)y.V[i]=MathF.Tanh(x.V[i]);
        tape?.Add(()=>{for(int i=0;i<x.Length;i++)x.G[i]+=y.G[i]*(1-y.V[i]*y.V[i]);});
        return y;
    }
    internal Vec Sigmoid(Vec x)
    {
        var y=New(x.Length);
        for(int i=0;i<x.Length;i++)y.V[i]=1/(1+MathF.Exp(-x.V[i]));
        tape?.Add(()=>{for(int i=0;i<x.Length;i++)x.G[i]+=y.G[i]*y.V[i]*(1-y.V[i]);});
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
        tape?.Add(()=>{
            float mean=0;
            for(int i=0;i<x.Length;i++)mean+=y.G[i]*y.V[i];
            for(int i=0;i<x.Length;i++)x.G[i]+=y.V[i]*(y.G[i]-mean);
        });
        return y;
    }
    internal Vec Join(Vec a,Vec b)
    {
        var y=New(a.Length+b.Length);
        a.V.CopyTo(y.V,0);b.V.CopyTo(y.V,a.Length);
        tape?.Add(()=>{
            for(int i=0;i<a.Length;i++)a.G[i]+=y.G[i];
            for(int i=0;i<b.Length;i++)b.G[i]+=y.G[a.Length+i];
        });
        return y;
    }
    /// <summary>a*x+b*y, number by number, where a and b are vectors too.</summary>
    internal Vec Blend(Vec a,Vec x,Vec b,Vec y)
    {
        var z=New(x.Length);
        for(int i=0;i<z.Length;i++)z.V[i]=a.V[i]*x.V[i]+b.V[i]*y.V[i];
        tape?.Add(()=>{
            for(int i=0;i<z.Length;i++){
                float d=z.G[i];
                a.G[i]+=d*x.V[i];x.G[i]+=d*a.V[i];b.G[i]+=d*y.V[i];y.G[i]+=d*b.V[i];
            }
        });
        return z;
    }
    internal Vec Times(Vec x,Vec y)
    {
        var z=New(x.Length);
        for(int i=0;i<z.Length;i++)z.V[i]=x.V[i]*y.V[i];
        tape?.Add(()=>{for(int i=0;i<z.Length;i++){x.G[i]+=z.G[i]*y.V[i];y.G[i]+=z.G[i]*x.V[i];}});
        return z;
    }
    /// <summary>1-x.</summary>
    internal Vec Rest(Vec x)
    {
        var y=New(x.Length);
        for(int i=0;i<y.Length;i++)y.V[i]=1-x.V[i];
        tape?.Add(()=>{for(int i=0;i<y.Length;i++)x.G[i]-=y.G[i];});
        return y;
    }
    /// <summary>The rows added up, each times its share.</summary>
    internal Vec Mix(Vec shares,IReadOnlyList<Vec> rows)
    {
        var y=New(rows[0].Length);
        for(int k=0;k<rows.Count;k++)for(int i=0;i<y.Length;i++)y.V[i]+=shares.V[k]*rows[k].V[i];
        tape?.Add(()=>{
            for(int k=0;k<rows.Count;k++)for(int i=0;i<y.Length;i++){
                shares.G[k]+=y.G[i]*rows[k].V[i];
                rows[k].G[i]+=y.G[i]*shares.V[k];
            }
        });
        return y;
    }
    /// <summary>How well one vector fits each row.</summary>
    internal Vec Match(Vec x,IReadOnlyList<Vec> rows)
    {
        float scale=1/MathF.Sqrt(x.Length);
        var y=New(rows.Count);
        for(int k=0;k<rows.Count;k++)for(int i=0;i<x.Length;i++)y.V[k]+=scale*x.V[i]*rows[k].V[i];
        tape?.Add(()=>{
            for(int k=0;k<rows.Count;k++)for(int i=0;i<x.Length;i++){
                x.G[i]+=scale*y.G[k]*rows[k].V[i];
                rows[k].G[i]+=scale*y.G[k]*x.V[i];
            }
        });
        return y;
    }
    /// <summary>Takes one weight times the age off each number. The last number is the newest.</summary>
    internal Vec Fade(Vec x,int length,int at)
    {
        at+=Start;
        var y=New(x.Length);
        float Age(int k)=>(x.Length-1-k)/(float)length;
        for(int k=0;k<x.Length;k++)y.V[k]=x.V[k]-weights[at]*Age(k);
        tape?.Add(()=>{for(int k=0;k<x.Length;k++){x.G[k]+=y.G[k];slopes[at]-=y.G[k]*Age(k);}});
        return y;
    }
    /// <summary>Sends the slopes back from the results to the weights. Set G on the results first.</summary>
    internal void Back()
    {
        for(int i=tape.Count-1;i>=0;i--)tape[i]();
        tape.Clear();
    }
}
