using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>Every design learns with the right slopes, and gives the same guesses in the game as in training.</summary>
static class DesignChecks
{
    static void Require(bool ok,string message){if(!ok)throw new Exception("Design check: "+message);}
    static readonly MindPlan Foe=HollowTrial.Plan;
    static List<NetSchool.Step> Story(int seed,int length)
    {
        var random=new Random(seed);
        float R()=>(float)random.NextDouble()*2-1;
        var steps=new List<NetSchool.Step>();
        for(int i=0;i<length;i++){
            int output=random.Next(Foe.Outputs);
            steps.Add(new(){Seen=Enumerable.Range(0,Foe.Inputs).Select(_=>R()).ToArray(),Output=output,Harm=random.Next(2)});
            var facts=Enumerable.Range(0,Foe.Outputs+Design.Facts).Select(k=>k==output?1:k<Foe.Outputs?0:R()).ToArray();
            steps.Add(new(){Facts=facts});
        }
        return steps;
    }
    internal static void Run()
    {
        int inputs=Foe.Inputs;
        foreach(var plan in NetSchool.Plans(Foe)){
            var design=Design.Make(plan.Kind,inputs,Foe.Outputs,plan.Shape);
            var weights=NetSchool.Start("test",design,5);
            // A longer story than attention looks back, so forgetting is checked too.
            var steps=Story(3,30);
            var slopes=new float[weights.Length];
            NetSchool.Study(design,weights,slopes,steps,1);
            // The slope along the slope itself is its squared length. Compare that with a small step each way.
            if(!design.Halves && plan.Kind!="council"){
                double length=slopes.Sum(s=>(double)s*s);
                float step=(float)(.002/Math.Sqrt(length));
                double Error(float way)=>NetSchool.Study(design,weights.Select((w,i)=>w+way*step*slopes[i]).ToArray(),null,steps,1).Error;
                double seen=(Error(1)-Error(-1))/(2*step);
                Require(Math.Abs(seen/length-1)<.02,$"{plan.File} has a wrong slope: {seen} for {length}");
            }
            var brain=Brain.Kinds[plan.Kind](inputs,Foe.Outputs,plan.Shape,weights).Fresh();
            Require(brain.Remember().Length==0 || brain.Remember().All(v=>v==0),plan.File+" starts without memories");
            var allowed=Enumerable.Repeat(true,Foe.Outputs).ToArray();
            var other=brain.Fresh();
            foreach(var s in steps.Where(s=>s.Facts==null).Take(6)){
                brain.Guess(s.Seen,allowed);
                brain.Ended(new(s.Output,s.Seen,s.Harm,0,false,false,new(200,140),new(220,150),false));
            }
            var probe=steps[^2].Seen;
            var guess=brain.Guess(probe,allowed);
            Require(guess.Length==Foe.Outputs && guess.All(float.IsFinite),plan.File+" guesses every choice");
            other.Recall(brain.Remember());
            Require(other.Guess(probe,allowed).SequenceEqual(guess),plan.File+" remembers across fights");
            other.Recall(new[]{float.NaN});
            other.Guess(probe,allowed);
            if(design.Remembers)Require(!brain.Fresh().Guess(probe,allowed).SequenceEqual(guess),plan.File+" uses its memory");
        }
        // Each net in the council must say what it would say alone, with the same weights. Its memory must not borrow the weights of another net.
        {
            var plan=NetSchool.Plans(Foe).First(p=>p.Kind=="council");
            int S(string size)=>plan.Shape[size];
            var council=Design.Make("council",inputs,Foe.Outputs,plan.Shape);
            var alone=new Design[]{
                new Layers(inputs,Foe.States,Foe.Outputs,S("Dense")),
                new Recurrent(inputs,Foe.States,Foe.Outputs,S("Memory"),S("Hidden")),
                new Attention(inputs,Foe.States,Foe.Outputs,S("Length"),S("Width"),S("Hidden"))};
            var weights=NetSchool.Start("test",council,5);
            List<Graph.Vec> Heard(Design design,Graph g,List<NetSchool.Step> steps)
            {
                var memory=design.Fresh(g);
                foreach(var s in steps)if(s.Facts!=null && design.Remembers)design.Observe(g,memory,s.Facts);
                return design.Voices(g,steps[^2].Seen,memory).ToList();
            }
            var steps=Story(6,40);
            var voices=Heard(council,new(weights),steps);
            int at=council.Weights-alone.Sum(d=>d.Weights);
            for(int k=0;k<alone.Length;at+=alone[k++].Weights){
                var one=Heard(alone[k],new(weights[at..(at+alone[k].Weights)]),steps)[0];
                Require(one.V.SequenceEqual(voices[k+1].V),$"the council's {alone[k].GetType().Name} net uses its own weights");
            }
        }
        // Learning must lower the error, for the designs with more than one voice too.
        foreach(var plan in NetSchool.Plans(Foe)){
            var design=Design.Make(plan.Kind,inputs,Foe.Outputs,plan.Shape);
            var weights=NetSchool.Start("test",design,5);
            var steps=Story(4,12);
            double Now()=>NetSchool.Study(design,weights,null,steps,1).Error;
            double before=Now();
            for(int i=0;i<200;i++){
                var slopes=new float[weights.Length];
                NetSchool.Study(design,weights,slopes,steps,i);
                double length=Math.Sqrt(slopes.Sum(s=>(double)s*s));
                for(int w=0;w<weights.Length;w++)weights[w]-=(float)(.02*slopes[w]/Math.Max(1,length));
            }
            Require(Now()<before*.8,$"{plan.File} does not learn: {before:F3} to {Now():F3}");
        }
        Console.WriteLine($"PASS {NetSchool.Plans(Foe).Length} designs learn, guess the same in play and training, and keep their memory");
    }
}
