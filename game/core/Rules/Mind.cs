using System;
using System.Collections.Generic;

/// <summary>A small neural net. One hidden layer reads the fight. Each output is the harm that one choice should do.
/// The weights are shared and never change in play. A foe keeps its own drift on the last layer.</summary>
internal sealed class Mind
{
    internal readonly int Inputs,Hidden,Outputs;
    internal readonly float[] Weights;
    int Trunk=>Hidden*(Inputs+1);
    internal int LastLayer=>Outputs*(Hidden+1);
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
    internal float Value(float[] hidden,int output,float[] drift=null)
    {
        int row=output*(Hidden+1);
        float W(int i)=>Weights[Trunk+row+i]+(drift==null?0:drift[row+i]);
        float sum=W(Hidden);
        for(int j=0;j<Hidden;j++)sum+=W(j)*hidden[j];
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
    /// <summary>One lesson in play. It moves only the drift, and the drift never gets longer than the reach.</summary>
    internal void Learn(float[] hidden,int output,float target,float[] drift,float rate,float reach)
    {
        float error=Value(hidden,output,drift)-target;
        int row=output*(Hidden+1);
        for(int j=0;j<Hidden;j++)drift[row+j]-=rate*error*hidden[j];
        drift[row+Hidden]-=rate*error;
        float length=0;
        foreach(float d in drift)length+=d*d;
        length=MathF.Sqrt(length);
        if(length>reach)for(int i=0;i<drift.Length;i++)drift[i]*=reach/length;
    }
}

/// <summary>How this traveller fights. Every foe with a mind reads the same profile, and every one adds to it.
/// Each habit runs from -1 to 1, starts at 0 and follows the last few fights.</summary>
internal static class Habit
{
    internal const int DodgeSide=0,Guards=1,StepSide=2,Quick=3,Home=4,Cuts=5,Distance=6,Heals=7,Count=8;
    const float Memory=.3f;
    internal static void Note(float[] habits,int one,float value)=>
        habits[one]=Math.Clamp(habits[one]+Memory*(value-habits[one]),-1,1);
    internal static bool Valid(float[] habits)=>habits is {Length:Count} && Array.TrueForAll(habits,h=>h is >=-1 and <=1);
}

/// <summary>What one foe has learned from its own attacks. It belongs to the save.</summary>
internal sealed class Grudge
{
    /// <summary>A foe takes at most this many lessons in one chapter. After that it stays as it is.</summary>
    internal const int LessonsPerSection=120;
    internal const float ReachPerSection=.6f;
    public float[] Drift {get;set;}=Array.Empty<float>();
    /// <summary>Lessons taken, by chapter.</summary>
    public Dictionary<int,int> Lessons {get;set;}=new();
    internal bool CanLearn(int section)=>Lessons.GetValueOrDefault(section)<LessonsPerSection;
    internal float Reach=>ReachPerSection*Lessons.Count;
    internal bool Valid(int drift)
    {
        if(Drift==null || Lessons==null || Drift.Length!=drift)return false;
        foreach(var (section,count) in Lessons)if(section is <1 or >5 || count is <1 or >LessonsPerSection)return false;
        float length=0;
        foreach(float d in Drift)length+=d*d;
        return float.IsFinite(length) && MathF.Sqrt(length)<=Reach+.001f;
    }
}
