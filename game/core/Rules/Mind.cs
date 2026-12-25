using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>A small neural net. One hidden layer reads the fight. Each output is the harm that one choice should do.
/// The weights are shared and never change in play. What a foe learns in play is in its Grudge.</summary>
internal sealed class Mind
{
    internal readonly int Inputs,Hidden,Outputs;
    internal readonly float[] Weights;
    int Trunk=>Hidden*(Inputs+1);
    internal Mind(int inputs,int hidden,int outputs,float[] weights=null)
    {
        (Inputs,Hidden,Outputs)=(inputs,hidden,outputs);
        int size=hidden*(inputs+1)+outputs*(hidden+1);
        if(weights!=null && weights.Length!=size)throw new ArgumentException("Weights do not fit this mind");
        Weights=weights ?? new float[size];
        if(weights!=null)return;
        var random=new Random(83);
        for(int i=0;i<Trunk;i++)Weights[i]=(float)(random.NextDouble()*2-1)/MathF.Sqrt(inputs);
    }
    internal static Mind Read(int inputs,int hidden,int outputs,string text)
    {
        if(text=="")return new(inputs,hidden,outputs);
        var bytes=Convert.FromBase64String(text);
        var weights=new float[bytes.Length/4];
        Buffer.BlockCopy(bytes,0,weights,0,weights.Length*4);
        return new(inputs,hidden,outputs,weights);
    }
    internal string Write()
    {
        var bytes=new byte[Weights.Length*4];
        Buffer.BlockCopy(Weights,0,bytes,0,bytes.Length);
        return Convert.ToBase64String(bytes);
    }

    internal float[] Features(float[] x)
    {
        var hidden=new float[Hidden];
        for(int j=0;j<Hidden;j++){
            int row=j*(Inputs+1);
            float sum=Weights[row+Inputs];
            for(int i=0;i<Inputs;i++)sum+=Weights[row+i]*x[i];
            hidden[j]=MathF.Tanh(sum);
        }
        return hidden;
    }
    internal float Value(float[] hidden,int output)
    {
        int row=Trunk+output*(Hidden+1);
        float sum=Weights[row+Hidden];
        for(int j=0;j<Hidden;j++)sum+=Weights[row+j]*hidden[j];
        return sum;
    }
    /// <summary>One step of learning on the whole net. Only the training tool calls this.</summary>
    internal float Train(float[] x,int output,float target,float rate)
    {
        var hidden=Features(x);
        float error=Value(hidden,output)-target;
        int row=Trunk+output*(Hidden+1);
        for(int j=0;j<Hidden;j++){
            float back=error*Weights[row+j]*(1-hidden[j]*hidden[j]);
            Weights[row+j]-=rate*error*hidden[j];
            for(int i=0;i<Inputs;i++)Weights[j*(Inputs+1)+i]-=rate*back*x[i];
            Weights[j*(Inputs+1)+Inputs]-=rate*back;
        }
        Weights[row+Hidden]-=rate*error;
        return error*error;
    }
}

/// <summary>How this traveller fights. Every foe with a mind reads the same profile, and every one adds to it.
/// Each habit runs from -1 to 1, starts at 0 and follows the last few fights.</summary>
internal static class Habit
{
    internal const int DodgeSide=0,Guards=1,StepSide=2,Quick=3,Home=4,Cuts=5,Distance=6,Heals=7,
        // A trained net reads the habits by position, so new ones go at the end.
        // Hits first or waits, keeps to the open floor or to a wall, keeps moving or stands still before a hit,
        // swings once or many times in a row, faces enemies or turns away from them.
        Waits=8,Walls=9,Stands=10,Swings=11,Turns=12,Count=13;
    const float Memory=.3f;
    internal static void Note(float[] habits,int one,float value)=>
        habits[one]=Math.Clamp(habits[one]+Memory*(value-habits[one]),-1,1);
    /// <summary>An older save knows fewer habits. The new ones start at 0.</summary>
    internal static float[] Grown(float[] habits)
    {
        if(habits is {Length:8})Array.Resize(ref habits,Count);
        return habits;
    }
    internal static bool Valid(float[] habits)=>habits is {Length:Count} && Array.TrueForAll(habits,h=>h is >=-1 and <=1);
}

/// <summary>What one foe has learned from its own attacks. It belongs to the save.
/// For each choice in each situation it counts how much more harm was done than the net expected.
/// One surprise moves the foe a little. The same surprise many times moves it far.</summary>
internal sealed class Grudge
{
    /// <summary>A foe takes at most this many lessons in one chapter. After that it stays as it is.</summary>
    internal const int LessonsPerSection=120;
    /// <summary>How far the lessons of one chapter can move the expected harm of a choice.</summary>
    internal const float ReachPerSection=.4f;
    /// <summary>The net's own guess counts as this many lessons. The training tool measures other values.</summary>
    internal static float Trust=4;
    // No attack does more harm than 1 or less than -2, so one surprise is never larger than this.
    const float Largest=3;
    public int[] Counts {get;set;}=Array.Empty<int>();
    public float[] Surprise {get;set;}=Array.Empty<float>();
    /// <summary>Lessons taken, by chapter.</summary>
    public Dictionary<int,int> Lessons {get;set;}=new();
    internal static Grudge Fresh(int cells)=>new(){Counts=new int[cells],Surprise=new float[cells]};
    internal bool CanLearn(int section)=>Lessons.GetValueOrDefault(section)<LessonsPerSection;
    internal float Reach=>ReachPerSection*Lessons.Count;
    /// <summary>What the lessons add to the net's guess.</summary>
    internal float Shift(int cell)=>Math.Clamp(Surprise[cell]/(Counts[cell]+Trust),-Reach,Reach);
    /// <summary>The same for one answer of a question whose cells go from first to last, against the other lessons about that question.
    /// Someone who is hit less often than the net thinks makes every answer that is tried disappoint. That says how good this traveller is, not which answer is bad.
    /// Without the comparison the foe runs from its best answers to those it never tried.</summary>
    internal float Compared(int cell,int first,int last)
    {
        float sum=0,count=Trust;
        for(int i=first;i<last;i++){sum+=Surprise[i];count+=Counts[i];}
        return Math.Clamp((Surprise[cell]-Counts[cell]*sum/count)/(Counts[cell]+Trust),-Reach,Reach);
    }
    internal void Learn(int section,int cell,float surprise)
    {
        if(!CanLearn(section))return;
        Lessons[section]=Lessons.GetValueOrDefault(section)+1;
        Counts[cell]++;
        Surprise[cell]+=Math.Clamp(surprise,-Largest,Largest);
    }
    /// <summary>A foe can get new answers. They go at the end of its plan, so an older memory only grows, and the new ones start without lessons.</summary>
    internal void Grow(int cells)
    {
        if(Counts==null || Surprise==null || Counts.Length!=Surprise.Length || Counts.Length>=cells)return;
        (Counts,Surprise)=(Counts.Concat(new int[cells-Counts.Length]).ToArray(),Surprise.Concat(new float[cells-Surprise.Length]).ToArray());
    }
    internal bool Valid(int cells)
    {
        if(Counts==null || Surprise==null || Lessons==null || Counts.Length!=cells || Surprise.Length!=cells)return false;
        int taken=0,counted=0;
        foreach(var (section,count) in Lessons){
            if(section is <1 or >5 || count is <1 or >LessonsPerSection)return false;
            taken+=count;
        }
        for(int i=0;i<cells;i++){
            if(Counts[i]<0 || Counts[i]>taken || !(Math.Abs(Surprise[i])<=Counts[i]*Largest+.001f))return false;
            counted+=Counts[i];
        }
        return counted==taken;
    }
}
