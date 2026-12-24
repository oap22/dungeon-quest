using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text.Json;

/// <summary>How one attack ended, with all that the foe saw of it.</summary>
/// <param name="Harm">1 for a blow, 0 for a miss, -2 for a shot sent back.</param>
/// <param name="Quick">How early the traveller reached the quiet ground, from -1 to 1.</param>
/// <param name="From">Where the traveller stood when the attack was chosen.</param>
/// <param name="To">Where the traveller stands now.</param>
/// <param name="Withheld">The foe chose not to attack.</param>
internal readonly record struct Outcome(int Output,float[] Seen,float Harm,float Quick,bool Guarded,bool Cut,Vector2 From,Vector2 To,bool Withheld);

/// <summary>What a foe thinks with. It guesses the harm of each choice. The foe's own rules keep every choice fair,
/// and what the foe learns in play (Habit and Grudge) goes on top of the guess, whatever the kind of brain.
/// The trained weights never change in play. A brain may keep a memory of the fight.</summary>
internal abstract class Brain
{
    /// <summary>How often the foe takes a choice that looks a little worse. Null: as FoeMind says.</summary>
    internal float? Heat {get;set;}
    /// <summary>The harm that each output should do. Only outputs that are allowed can be picked now.</summary>
    internal abstract float[] Guess(float[] seen,bool[] allowed);
    internal virtual void Chose(int output,float[] seen){}
    internal virtual void Ended(Outcome end){}
    /// <summary>A brain for one fight. Brains with a memory return a new copy that shares the weights.</summary>
    internal virtual Brain Fresh()=>this;
    /// <summary>What the brain carries from one fight to the next against the same traveller.</summary>
    internal virtual float[] Remember()=>Array.Empty<float>();
    /// <summary>Takes the memory back. A memory that another kind of net wrote does not fit, and then the brain starts fresh.</summary>
    internal virtual void Recall(float[] memory){}

    /// <summary>Builds a brain from the numbers in a model file. It throws InvalidDataException or ArgumentException if they do not fit.</summary>
    internal delegate Brain Maker(int inputs,int outputs,IReadOnlyDictionary<string,int> shape,float[] weights);
    /// <summary>Every kind of net that a model file can name. A new kind needs one Brain class and one line here.</summary>
    internal static readonly Dictionary<string,Maker> Kinds=new(){
        ["dense"]=(inputs,outputs,shape,weights)=>new Dense(new Mind(inputs,shape["Hidden"],outputs,weights)),
        ["linear"]=Made("linear"),["deep"]=Made("deep"),["split"]=Made("split"),["experts"]=Made("experts"),["recurrent"]=Made("recurrent"),
        ["attention"]=Made("attention"),["ensemble"]=Made("ensemble"),["council"]=Made("council")
    };
    static Maker Made(string kind)=>(inputs,outputs,shape,weights)=>new NetBrain(Design.Make(kind,inputs,outputs,shape),weights);
}

/// <summary>The first kind: one hidden layer, no memory.</summary>
internal sealed class Dense(Mind mind):Brain
{
    internal override float[] Guess(float[] seen,bool[] allowed)
    {
        var hidden=mind.Features(seen);
        var guess=new float[mind.Outputs];
        for(int i=0;i<guess.Length;i++)if(allowed[i])guess[i]=mind.Value(hidden,i);
        return guess;
    }
}

/// <summary>A trained model with its levels of ability, from game/models/(enemy)/(model).json.</summary>
internal sealed class BrainFile
{
    /// <param name="Fights">How many practice fights it had learned from.</param>
    /// <param name="HitsPerMinute">Measured strength against practice opponents, with its standard error.</param>
    internal sealed record Level(string Name,int Fights,float? HitsPerMinute,float? Error,Brain Brain);
    sealed record Stage(string Name,int Fights,string Weights,float? HitsPerMinute=null,float? Error=null);
    sealed record Page(int Format,string Enemy,string Name,string Kind,string About,int Inputs,int Outputs,Dictionary<string,int> Shape,Stage[] Levels,float? Heat=null);

    internal string Enemy {get;private init;}
    internal string Name {get;private init;}
    internal string Kind {get;private init;}
    internal string About {get;private init;}
    internal int Inputs {get;private init;}
    internal int Outputs {get;private init;}
    /// <summary>From weak to strong. Without a measured strength for each one, the order of the file stays.</summary>
    internal Level[] Levels {get;private init;}

    internal static BrainFile Read(string json)
    {
        Page page;
        try{page=JsonSerializer.Deserialize<Page>(json);}
        catch(JsonException ex){throw new InvalidDataException("Not a model file: "+ex.Message);}
        if(page is not {Format:1})throw new InvalidDataException("Unknown model format");
        if(string.IsNullOrWhiteSpace(page.Enemy) || string.IsNullOrWhiteSpace(page.Name) || page.Inputs<1 || page.Outputs<1 ||
           page.Levels is not {Length:>0})throw new InvalidDataException("Incomplete model file");
        if(page.Heat is not (null or >=.001f and <=1))throw new InvalidDataException("Heat goes from .001 to 1");
        if(page.Kind==null || !Brain.Kinds.TryGetValue(page.Kind,out var make))throw new InvalidDataException("Unknown kind of net: "+page.Kind);
        var levels=page.Levels.Select(stage=>{
            if(stage==null || string.IsNullOrWhiteSpace(stage.Name))throw new InvalidDataException("A level without a name");
            try{
                var brain=make(page.Inputs,page.Outputs,page.Shape ?? new(),Weights(stage.Weights));
                brain.Heat=page.Heat;
                return new Level(stage.Name,stage.Fights,stage.HitsPerMinute,stage.Error,brain);
            }
            catch(Exception ex) when(ex is ArgumentException or KeyNotFoundException or FormatException or OverflowException or IndexOutOfRangeException){
                throw new InvalidDataException($"Level {stage.Name}: {ex.Message}");
            }
        });
        // The hits are measured with an error, so a barely trained level can look the strongest by chance.
        var sorted=levels.OrderBy(level=>level.Fights).ThenBy(level=>level.HitsPerMinute);
        return new(){Enemy=page.Enemy,Name=page.Name,Kind=page.Kind,About=page.About ?? "",Inputs=page.Inputs,Outputs=page.Outputs,Levels=sorted.ToArray()};
    }
    /// <summary>The folder of an enemy in game/models.</summary>
    internal static string Folder(string enemy)=>enemy.ToLowerInvariant().Replace(' ','-').Replace("'","");
    /// <summary>The net that the story uses: the most trained level of standard.json, or null when this enemy has none.</summary>
    internal static Brain Standard(string enemy,int inputs,int outputs)=>Stored(enemy) is not {} file?null:
        file.Enemy==enemy && file.Inputs==inputs && file.Outputs==outputs?file.Levels[^1].Brain:throw new InvalidDataException("The net of "+enemy+" does not fit");
    /// <summary>A model file of an enemy, or null.</summary>
    /// <param name="model">Another file of the same enemy.</param>
    internal static BrainFile Stored(string enemy,string model="standard")
    {
        using var stream=typeof(BrainFile).Assembly.GetManifestResourceStream($"models/{Folder(enemy)}/{model}.json");
        return stream==null?null:Read(new StreamReader(stream).ReadToEnd());
    }
    /// <summary>Base64 of little-endian 32-bit floats.</summary>
    static float[] Weights(string text)
    {
        var bytes=Convert.FromBase64String(text ?? "");
        if(bytes.Length==0 || bytes.Length%4!=0)throw new InvalidDataException("Broken weights");
        var weights=new float[bytes.Length/4];
        Buffer.BlockCopy(bytes,0,weights,0,bytes.Length);
        return Array.TrueForAll(weights,float.IsFinite)?weights:throw new InvalidDataException("Weights that are not numbers");
    }
}
