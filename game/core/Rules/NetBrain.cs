using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>A foe that thinks with one of the designs in Designs.cs.</summary>
internal sealed class NetBrain:Brain
{
    readonly Design design;
    readonly float[] weights;
    readonly Columns columns;
    readonly Graph graph;
    List<Graph.Vec> memory;
    int turn;
    internal NetBrain(Design design,float[] weights,Columns columns=null)
    {
        if(weights.Length!=design.Weights)throw new ArgumentException($"This net needs {design.Weights} weights, not {weights.Length}");
        (this.design,this.weights)=(design,weights);
        this.columns=columns ?? new(weights);
        graph=new(weights,null,this.columns);
        memory=design.Fresh(graph);
    }
    internal override float[] Guess(float[] seen,bool[] allowed)
    {
        graph.Recycle();
        // The next guess uses the same vectors again, so the caller gets numbers of its own.
        return (float[])design.Guess(graph,seen,memory,turn).Clone();
    }
    internal override void Chose(int output,float[] seen)=>turn++;
    internal override void Ended(Outcome end)
    {
        if(!design.Remembers)return;
        graph.Recycle();
        design.Observe(graph,memory,Facts(end,design.Outputs));
        graph.Keep(memory);
    }
    /// <summary>The end of one attack as numbers. The training tool uses the same ones.</summary>
    internal static float[] Facts(Outcome end,int outputs)
    {
        var x=new float[outputs+Design.Facts];
        x[end.Output]=1;
        var way=end.To-end.From;
        x[outputs]=end.Harm;x[outputs+1]=end.Quick;x[outputs+2]=end.Guarded?1:0;x[outputs+3]=end.Cut?1:0;
        x[outputs+4]=(end.From.X-240)/120;x[outputs+5]=(end.From.Y-145)/60;
        x[outputs+6]=Math.Clamp(way.X/24,-2,2);x[outputs+7]=Math.Clamp(way.Y/24,-2,2);
        return x;
    }
    internal override Brain Fresh()=>new NetBrain(design,weights,columns);
    internal override float[] Remember()
    {
        if(memory==null)return Array.Empty<float>();
        int all=0;
        foreach(var v in memory)all+=v.V.Length;
        var kept=new float[all];
        int at=0;
        foreach(var v in memory){v.V.CopyTo(kept,at);at+=v.V.Length;}
        return kept;
    }
    internal override void Recall(float[] kept)
    {
        memory=design.Recall(graph,kept) ?? design.Fresh(graph);
    }
}
