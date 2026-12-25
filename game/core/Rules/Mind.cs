using System;
using System.Collections.Generic;

/// <summary>A small neural net. One hidden layer reads the fight. Each output is the harm that one choice should do.
/// The weights are shared and never change in play. What a foe learns in play is in its Grudge.</summary>
internal sealed class Mind
{
    internal readonly int Inputs,Hidden,Outputs;
    // Row by row, as the files have them. The sums read them column by column, and training changes only the columns.
    readonly float[] weights;
    float[] columns;
    bool ahead;
    /// <summary>Everyone who asks may write in it, so the columns are made again after that.</summary>
    internal float[] Weights
    {
        get {
            if(ahead){Turn(columns,weights,false);ahead=false;}
            columns=null;
            return weights;
        }
    }
    /// <summary>Copies all weights from rows to columns, or back. Input i of output j lies at j*(inputs+1)+i or at i*outputs+j.</summary>
    void Turn(float[] from,float[] to,bool down)
    {
        for(int layer=0,at=0;layer<2;layer++){
            int n=(layer==0?Inputs:Hidden)+1,m=layer==0?Hidden:Outputs;
            for(int j=0;j<m;j++)for(int i=0;i<n;i++){int row=at+j*n+i,column=at+i*m+j;if(down)to[column]=from[row];else to[row]=from[column];}
            at+=n*m;
        }
    }
    // Several fights can share one mind, so another thread sees the columns only when all of them are there.
    float[] Down()
    {
        if(System.Threading.Volatile.Read(ref columns) is {} ready)return ready;
        var made=new float[weights.Length];
        Turn(weights,made,true);
        System.Threading.Volatile.Write(ref columns,made);
        return made;
    }
    int Trunk=>Hidden*(Inputs+1);
    internal Mind(int inputs,int hidden,int outputs,float[] weights=null)
    {
        (Inputs,Hidden,Outputs)=(inputs,hidden,outputs);
        int size=hidden*(inputs+1)+outputs*(hidden+1);
        if(weights!=null && weights.Length!=size)throw new ArgumentException("Weights do not fit this mind");
        this.weights=weights ?? new float[size];
        if(weights!=null)return;
        var random=new Random(83);
        for(int i=0;i<Trunk;i++)this.weights[i]=(float)(random.NextDouble()*2-1)/MathF.Sqrt(inputs);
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
        var now=Weights;
        var bytes=new byte[now.Length*4];
        Buffer.BlockCopy(now,0,bytes,0,bytes.Length);
        return Convert.ToBase64String(bytes);
    }

    internal float[] Features(float[] x){var hidden=new float[Hidden];Features(x,hidden);return hidden;}
    internal void Features(ReadOnlySpan<float> x,Span<float> hidden)
    {
        Lanes.Layer(Down().AsSpan(0,Trunk),x[..Inputs],hidden[..Hidden]);
        for(int j=0;j<Hidden;j++)hidden[j]=MathF.Tanh(hidden[j]);
    }
    /// <summary>All outputs at once.</summary>
    internal void Values(ReadOnlySpan<float> hidden,Span<float> values)=>Lanes.Layer(Down().AsSpan(Trunk),hidden[..Hidden],values[..Outputs]);
    internal float Value(ReadOnlySpan<float> hidden,int output)
    {
        var table=Down();
        int at=Trunk+output;
        float sum=table[at+Hidden*Outputs];
        for(int j=0;j<Hidden;j++,at+=Outputs)sum+=table[at]*hidden[j];
        return sum;
    }
    /// <summary>One step of learning on the whole net. Only the training tool calls this.</summary>
    internal float Train(float[] x,int output,float target,float rate)
    {
        Span<float> hidden=stackalloc float[Hidden],back=stackalloc float[Hidden];
        Features(x,hidden);
        float error=Value(hidden,output)-target;
        var table=Down();
        ahead=true;
        int own=Trunk+output;
        for(int j=0;j<Hidden;j++){
            ref float weight=ref table[own+j*Outputs];
            // Adding the turned number is the same as taking it away.
            back[j]=-(rate*(error*weight*(1-hidden[j]*hidden[j])));
            weight-=rate*error*hidden[j];
        }
        for(int i=0;i<Inputs;i++)Lanes.Add(table.AsSpan(i*Hidden,Hidden),back,x[i]);
        for(int j=0;j<Hidden;j++)table[Inputs*Hidden+j]+=back[j];
        table[own+Hidden*Outputs]-=rate*error;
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
    internal void Learn(int section,int cell,float surprise)
    {
        if(!CanLearn(section))return;
        Lessons[section]=Lessons.GetValueOrDefault(section)+1;
        Counts[cell]++;
        Surprise[cell]+=Math.Clamp(surprise,-Largest,Largest);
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
