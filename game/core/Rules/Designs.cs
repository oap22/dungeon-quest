using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>One way to build an enemy net. It says how many weights it needs and how they turn a view of the fight into the harm that each choice should do.
/// The first States inputs describe the fight. The rest are the habit profile. A design with its own memory reads what happened after each attack instead of the profile.</summary>
internal abstract class Design
{
    internal readonly int Inputs,States,Outputs;
    /// <summary>The numbers that describe how one attack ended: which choice, then six facts, where the traveller stood and which way they went.</summary>
    internal const int Facts=8;
    internal int Event=>Outputs+Facts;
    protected Design(int inputs,int states,int outputs){(Inputs,States,Outputs)=(inputs,states,outputs);}
    internal abstract int Weights {get;}
    internal virtual bool Remembers=>false;
    /// <summary>What the net remembers of this traveller. Null for a design without memory.</summary>
    internal virtual List<Graph.Vec> Fresh(Graph g)=>null;
    internal virtual void Observe(Graph g,List<Graph.Vec> memory,float[] what){}
    /// <summary>The memory from the numbers that were kept, or null when they do not fit.</summary>
    internal virtual List<Graph.Vec> Recall(Graph g,float[] kept)=>null;
    protected static List<Graph.Vec> Cut(Graph g,float[] kept,int size)=>kept.Chunk(size).Select(part=>g.Of(part)).ToList();
    internal abstract Graph.Vec Values(Graph g,float[] seen,List<Graph.Vec> memory);
    /// <summary>The answers that training corrects. Most designs have one. A design made of several nets teaches each of them.</summary>
    internal virtual Graph.Vec[] Voices(Graph g,float[] seen,List<Graph.Vec> memory)=>new[]{Values(g,seen,memory)};
    /// <summary>True when each net in the design should see its own half of the lessons, so that they learn to disagree.</summary>
    internal virtual bool Halves=>false;
    /// <summary>The guess to choose by. Turn counts the choices of this fight.</summary>
    internal virtual float[] Guess(Graph g,float[] seen,List<Graph.Vec> memory,int turn)=>Values(g,seen,memory).V;

    /// <summary>Shape holds the sizes. States is how many inputs describe the fight. Split also needs Group1, Group2 and so on: the number of choices in each kind of attack.</summary>
    internal static Design Make(string kind,int inputs,int outputs,IReadOnlyDictionary<string,int> shape)
    {
        int S(string name,int least,int most)=>shape!=null && shape.TryGetValue(name,out int v) && v>=least && v<=most?v:
            throw new ArgumentException($"{kind} needs {name} from {least} to {most}");
        // Linear, dense and deep read all inputs alike, so they do not need to know.
        int states=kind is "experts" or "recurrent" or "attention" or "council"?S("States",1,inputs-1):inputs;
        int[] Groups()
        {
            var sizes=Enumerable.Range(1,16).TakeWhile(k=>shape.ContainsKey("Group"+k)).Select(k=>S("Group"+k,1,outputs)).ToArray();
            return sizes.Sum()==outputs?sizes:throw new ArgumentException("The groups do not cover the choices");
        }
        return kind switch{
            "linear"=>new Linear(inputs,states,outputs),
            "dense"=>new Layers(inputs,states,outputs,S("Hidden",1,512)),
            "deep"=>new Layers(inputs,states,outputs,S("Hidden",1,512),S("Second",1,512)),
            "split"=>new Split(inputs,states,Groups(),S("Hidden",1,128)),
            "ensemble"=>new Ensemble(inputs,states,outputs,S("Members",2,16),S("Hidden",1,128)),
            "council"=>new Council(inputs,states,outputs,S("Dense",1,128),S("Memory",1,128),S("Length",1,64),S("Width",1,64),S("Hidden",1,128)),
            "experts"=>new Experts(inputs,states,outputs,S("Experts",2,16),S("Hidden",1,128)),
            "recurrent"=>new Recurrent(inputs,states,outputs,S("Memory",1,128),S("Hidden",1,128)),
            "attention"=>new Attention(inputs,states,outputs,S("Length",1,64),S("Width",1,64),S("Hidden",1,128)),
            _=>throw new ArgumentException("No design is called "+kind)};
    }
}

/// <summary>Weighs each input and adds them up. The plainest net there is.</summary>
internal sealed class Linear(int inputs,int states,int outputs):Design(inputs,states,outputs)
{
    internal override int Weights=>Graph.Size(Inputs,Outputs);
    internal override Graph.Vec Values(Graph g,float[] seen,List<Graph.Vec> memory)=>g.Layer(g.Given(seen),Outputs,0);
}

/// <summary>One or more hidden layers. With one layer its weights lie in the same order as in Mind.</summary>
internal sealed class Layers(int inputs,int states,int outputs,params int[] hidden):Design(inputs,states,outputs)
{
    internal override int Weights
    {
        get{
            int sum=0,from=Inputs;
            foreach(int size in hidden.Append(Outputs)){sum+=Graph.Size(from,size);from=size;}
            return sum;
        }
    }
    internal override Graph.Vec Values(Graph g,float[] seen,List<Graph.Vec> memory)
    {
        var x=g.Given(seen);
        int at=0;
        foreach(int size in hidden){
            int next=at+Graph.Size(x.Length,size);
            x=g.Tanh(g.Layer(x,size,at));
            at=next;
        }
        return g.Layer(x,Outputs,at);
    }
}

/// <summary>Several small nets. A gate reads the habits, guesses the type of traveller, and gives each net its share.</summary>
internal sealed class Experts(int inputs,int states,int outputs,int experts,int hidden):Design(inputs,states,outputs)
{
    int One=>Graph.Size(Inputs,hidden)+Graph.Size(hidden,Outputs);
    internal override int Weights=>Graph.Size(Inputs-States,experts)+experts*One;
    internal override Graph.Vec Values(Graph g,float[] seen,List<Graph.Vec> memory)
    {
        var x=g.Given(seen);
        var shares=g.Softmax(g.Layer(g.Given(seen.AsSpan(States)),experts,0));
        int at=Graph.Size(Inputs-States,experts);
        var all=g.Room(0,experts);
        for(int k=0;k<experts;k++,at+=One)
            all[k]=g.Layer(g.Tanh(g.Layer(x,hidden,at)),Outputs,at+Graph.Size(Inputs,hidden));
        return g.Mix(shares,all);
    }
}

/// <summary>Keeps its own memory of the traveller (a GRU). It never sees the habit profile.</summary>
internal sealed class Recurrent(int inputs,int states,int outputs,int memory,int hidden):Design(inputs,states,outputs)
{
    int Gate=>Graph.Size(Event+memory,memory);
    internal override bool Remembers=>true;
    internal override int Weights=>3*Gate+Graph.Size(States+memory,hidden)+Graph.Size(hidden,Outputs);
    internal override List<Graph.Vec> Fresh(Graph g)=>new(){g.Of(new float[memory])};
    internal int Kept=>memory;
    internal override List<Graph.Vec> Recall(Graph g,float[] kept)=>kept.Length==memory && Array.TrueForAll(kept,v=>Math.Abs(v)<=1)?Cut(g,kept,memory):null;
    internal override void Observe(Graph g,List<Graph.Vec> kept,float[] what)
    {
        var old=kept[0];
        var x=g.Given(what);
        var both=g.Join(x,old);
        var renew=g.Sigmoid(g.Layer(both,memory,0));
        var look=g.Sigmoid(g.Layer(both,memory,Gate));
        var fresh=g.Tanh(g.Layer(g.Join(x,g.Times(look,old)),memory,2*Gate));
        kept[0]=g.Blend(renew,fresh,g.Rest(renew),old);
    }
    internal override Graph.Vec Values(Graph g,float[] seen,List<Graph.Vec> kept)
    {
        var x=g.Join(g.Given(seen.AsSpan(0,States)),kept[0]);
        return g.Layer(g.Tanh(g.Layer(x,hidden,3*Gate)),Outputs,3*Gate+Graph.Size(States+memory,hidden));
    }
}

/// <summary>Looks back over its last attacks, finds the ones that matter now, and weighs how they ended. It never sees the habit profile.</summary>
internal sealed class Attention(int inputs,int states,int outputs,int length,int width,int hidden):Design(inputs,states,outputs)
{
    internal override bool Remembers=>true;
    // Each past attack becomes a label to find it by and a note of what it taught. The memory holds them in turn.
    int Label=>Graph.Size(Event,width);
    int Ask=>Graph.Size(States,width);
    // The one weight after the question says how fast old attacks fade.
    internal override int Weights=>2*Label+Ask+1+Graph.Size(States+width,hidden)+Graph.Size(hidden,Outputs);
    internal override List<Graph.Vec> Fresh(Graph g)=>g.Learning?new(Most+2):new();
    /// <summary>How many vectors the memory holds in training before the old ones go.</summary>
    internal int Most=>8*length;
    internal override List<Graph.Vec> Recall(Graph g,float[] kept)=>
        kept.Length%(2*width)==0 && kept.Length<=2*length*width && Array.TrueForAll(kept,v=>Math.Abs(v)<=1)?Cut(g,kept,width):null;
    internal override void Observe(Graph g,List<Graph.Vec> kept,float[] what)=>Observe(g,kept,what,0);
    /// <param name="first">Where its part of the memory starts, in a net that is built from other nets.</param>
    internal void Observe(Graph g,List<Graph.Vec> kept,float[] what,int first)
    {
        var x=g.Given(what);
        kept.Add(g.Tanh(g.Layer(x,width,0)));
        kept.Add(g.Tanh(g.Layer(x,width,Label)));
        // Learning moves the list seldom, because that takes longer than the sums. Nobody else reads it there.
        if(kept.Count-first>(g.Learning?Most:2*length))kept.RemoveRange(first,kept.Count-first-2*length);
    }
    internal override Graph.Vec Values(Graph g,float[] seen,List<Graph.Vec> kept)=>Values(g,seen,kept,0);
    internal Graph.Vec Values(Graph g,float[] seen,List<Graph.Vec> kept,int first)
    {
        first=Math.Max(first,kept.Count-2*length);
        var now=g.Given(seen.AsSpan(0,States));
        Graph.Vec found;
        if(kept.Count==first)found=g.Of(new float[width]);
        else{
            var labels=g.Room(0,(kept.Count-first)/2);
            var notes=g.Room(1,labels.Length);
            for(int k=0;k<labels.Length;k++)(labels[k],notes[k])=(kept[first+2*k],kept[first+2*k+1]);
            found=g.Mix(g.Softmax(g.Fade(g.Match(g.Layer(now,width,2*Label),labels),length,2*Label+Ask)),notes);
        }
        int at=2*Label+Ask+1;
        return g.Layer(g.Tanh(g.Layer(g.Join(now,found),hidden,at)),Outputs,at+Graph.Size(States+width,hidden));
    }
}

/// <summary>A separate small net for each kind of attack.</summary>
internal sealed class Split(int inputs,int states,int[] groups,int hidden):Design(inputs,states,groups.Sum())
{
    internal override int Weights=>groups.Sum(size=>Graph.Size(Inputs,hidden)+Graph.Size(hidden,size));
    internal override Graph.Vec Values(Graph g,float[] seen,List<Graph.Vec> memory)
    {
        var x=g.Given(seen);
        Graph.Vec all=null;
        int at=0;
        foreach(int size in groups){
            var one=g.Layer(g.Tanh(g.Layer(x,hidden,at)),size,at+Graph.Size(Inputs,hidden));
            all=all==null?one:g.Join(all,one);
            at+=Graph.Size(Inputs,hidden)+Graph.Size(hidden,size);
        }
        return all;
    }
}

/// <summary>Several nets that each saw other lessons, and take turns to choose.</summary>
internal sealed class Ensemble(int inputs,int states,int outputs,int members,int hidden):Design(inputs,states,outputs)
{
    int One=>Graph.Size(Inputs,hidden)+Graph.Size(hidden,Outputs);
    internal override int Weights=>members*One;
    internal override bool Halves=>true;
    internal override Graph.Vec[] Voices(Graph g,float[] seen,List<Graph.Vec> memory)
    {
        var x=g.Given(seen);
        var all=new Graph.Vec[members];
        for(int k=0;k<members;k++)all[k]=Voice(g,x,k);
        return all;
    }
    Graph.Vec Voice(Graph g,Graph.Vec x,int k)=>g.Layer(g.Tanh(g.Layer(x,hidden,k*One)),Outputs,k*One+Graph.Size(Inputs,hidden));
    internal override Graph.Vec Values(Graph g,float[] seen,List<Graph.Vec> memory)=>
        g.Mix(g.Of(Enumerable.Repeat(1f/members,members).ToArray()),Voices(g,seen,memory));
    /// <summary>One net decides each time, and the next one takes the next choice. Where they disagree the foe tries different things.</summary>
    internal override float[] Guess(Graph g,float[] seen,List<Graph.Vec> memory,int turn)=>Voice(g,g.Given(seen),turn%members).V;
}

/// <summary>Three different kinds of net give their opinion: dense, recurrent and attention. A gate looks at the moment and gives each one a probability.</summary>
internal sealed class Council:Design
{
    readonly Layers dense;
    readonly Recurrent recurrent;
    readonly Attention attention;
    internal Council(int inputs,int states,int outputs,int first,int memory,int length,int width,int hidden):base(inputs,states,outputs)
    {
        dense=new(inputs,states,outputs,first);
        recurrent=new(inputs,states,outputs,memory,hidden);
        attention=new(inputs,states,outputs,length,width,hidden);
    }
    int Gate=>Graph.Size(Inputs,3);
    internal override int Weights=>Gate+dense.Weights+recurrent.Weights+attention.Weights;
    internal override bool Remembers=>true;
    // The first part of the memory belongs to the recurrent net and the rest to attention.
    internal override List<Graph.Vec> Fresh(Graph g)
    {
        var own=recurrent.Fresh(g);
        if(g.Learning)own.EnsureCapacity(attention.Most+3);
        return own;
    }
    internal override List<Graph.Vec> Recall(Graph g,float[] kept)
    {
        if(kept.Length<recurrent.Kept || recurrent.Recall(g,kept[..recurrent.Kept]) is not {} own || attention.Recall(g,kept[recurrent.Kept..]) is not {} past)return null;
        own.AddRange(past);
        return own;
    }
    internal override void Observe(Graph g,List<Graph.Vec> memory,float[] what)
    {
        int start=g.Start;
        g.Start=start+Gate+dense.Weights;
        recurrent.Observe(g,memory,what);
        g.Start=start;
        attention.Observe(g,memory,what,1);
    }
    /// <summary>The probability that the gate gives to each net now.</summary>
    internal Graph.Vec Shares(Graph g,float[] seen)=>g.Softmax(g.Layer(g.Given(seen),3,0));
    internal override Graph.Vec[] Voices(Graph g,float[] seen,List<Graph.Vec> memory)
    {
        int start=g.Start;
        var shares=Shares(g,seen);
        g.Start=start+Gate;
        var a=dense.Values(g,seen,memory);
        g.Start+=dense.Weights;
        var b=recurrent.Values(g,seen,memory);
        g.Start+=recurrent.Weights;
        var c=attention.Values(g,seen,memory,1);
        g.Start=start;
        return new[]{g.Mix(shares,new[]{a,b,c}),a,b,c};
    }
    internal override Graph.Vec Values(Graph g,float[] seen,List<Graph.Vec> memory)=>Voices(g,seen,memory)[0];
}
