using System;
using System.Collections.Generic;
using System.Numerics;

/// <summary>The warm steps that a traveller leaves on the cold floor. Varkun can follow them. The picture and the hits read the same line.</summary>
internal sealed class WarmSteps
{
    /// <summary>He takes the ground this far to each side of the line, as in a dive.</summary>
    internal const float Half=HeartRing.Body+3;
    /// <summary>How much of the way he follows, and how far his jaws reach past the last step.</summary>
    internal const float Kept=150,Tip=44;
    /// <summary>From any place on the marked ground there is a straight way out that is no longer than this.</summary>
    internal const float WayOut=46;
    /// <summary>The traveller may take one more step after the marks stand still. There is a way out from there too.</summary>
    const float Stride=2.5f;
    /// <summary>He lays the line with a way out that is this much shorter still.</summary>
    const float Spare=3;
    const float Gap=6;
    const int Bits=6;
    /// <summary>If the bend that he chose shuts the traveller in, he bends less, and in the end the other way.</summary>
    static readonly float[] bends={1,.5f,0,-.5f,-1},straight={0,.5f,-.5f,1,-1};
    /// <summary>More steps than he follows are kept, so that a way which closed a loop still has a beginning.</summary>
    const int Known=45;
    /// <summary>Closer to an older step than this is the same place.</summary>
    const float Same=14;
    readonly List<Vector2> steps=new();

    /// <summary>The traveller goes on. A place that no walk can reach in one frame starts a new way.</summary>
    internal void Add(Vector2 feet)
    {
        if(steps.Count>0){
            float far=Vector2.Distance(steps[^1],feet);
            if(far<Gap)return;
            if(far>40)steps.Clear();
        }
        // Whoever comes back to their own steps closes a loop. He takes the short way, so his neck never lies over itself.
        int met=steps.FindIndex(p=>Vector2.DistanceSquared(p,feet)<Same*Same);
        if(met>=0 && met<steps.Count-4)steps.RemoveRange(met+1,steps.Count-met-1);
        steps.Add(feet);
        if(steps.Count>Known)steps.RemoveAt(0);
    }
    internal void Clear()=>steps.Clear();
    /// <summary>Somebody who has only just come in has left nothing to follow.</summary>
    internal bool Enough=>steps.Count>=10;

    /// <summary>The line that he takes, from the oldest step to a little past the feet. It always leaves a short way out.</summary>
    /// <param name="turn">0 goes straight on, below 0 bends to the left of the walk and above 0 to the right.</param>
    /// <param name="floor">The nearest free ground to a place.</param>
    internal List<Vector2> Line(Vector2 feet,int turn,Func<Vector2,Vector2> floor)
    {
        var line=new List<Vector2>();
        // Whoever walked in a small circle would stand in the middle of it. Then he forgets the oldest steps.
        // In a corner the end of the line can shut the traveller in too. Then he bends another way, and at last he keeps hardly any steps.
        foreach(int least in new[]{4,2})foreach(float bend in turn==0?straight:bends){
            line=Whole(feet,turn==0?bend:turn*bend);
            while(!Fair(line,feet,floor) && line.Count>Bits+least)line.RemoveAt(0);
            if(Fair(line,feet,floor))return line;
        }
        return line;
    }
    /// <summary>All the steps that he can follow, and the end that reaches past the feet.</summary>
    List<Vector2> Whole(Vector2 feet,float turn)
    {
        var line=steps.GetRange(Math.Max(0,steps.Count-(int)(Kept/Gap)),Math.Min(steps.Count,(int)(Kept/Gap)));
        while(line.Count>1 && Vector2.Distance(line[^1],feet)<Gap)line.RemoveAt(line.Count-1);
        var back=line[Math.Max(0,line.Count-4)];
        var way=Vector2.Distance(back,feet)>.1f?Vector2.Normalize(feet-back):Vector2.UnitY;
        line.Add(feet);
        for(int i=1;i<=Bits;i++){
            // The bend is round, so that a body can lie in it.
            float a=turn*1.45f*MathF.Min(1,i/3f);
            line.Add(line[^1]+new Vector2(way.X*MathF.Cos(a)-way.Y*MathF.Sin(a),way.X*MathF.Sin(a)+way.Y*MathF.Cos(a))*(Tip/Bits));
        }
        return line;
    }
    /// <summary>True if there is a way out from the feet, and from each place that is one step away.</summary>
    static bool Fair(List<Vector2> line,Vector2 feet,Func<Vector2,Vector2> floor)
    {
        if(!Leaves(line,feet,floor,16,Spare))return false;
        for(int i=0;i<8;i++){
            float a=i*MathF.Tau/8;
            if(!Leaves(line,floor(feet+new Vector2(MathF.Cos(a),MathF.Sin(a))*Stride),floor,16,Spare))return false;
        }
        return true;
    }
    /// <summary>True if a short straight walk leads off the marked ground.</summary>
    /// <param name="ways">How many directions are tried. He tries few when he lays the line, so he finds a way out less easily than the checks do.</param>
    /// <param name="spare">How much shorter than WayOut it must be.</param>
    internal static bool Leaves(List<Vector2> line,Vector2 feet,Func<Vector2,Vector2> floor,int ways=16,float spare=0)
    {
        if(!Covers(line,feet))return true;
        for(int i=0;i<ways;i++){
            float a=i*MathF.Tau/ways;
            var way=new Vector2(MathF.Cos(a),MathF.Sin(a));
            for(float far=4;far<=WayOut-spare;far+=3){
                var p=feet+way*far;
                if(Vector2.DistanceSquared(floor(p),p)>.25f)break;
                if(!Covers(line,p,3))return true;
            }
        }
        return false;
    }
    internal static bool Covers(List<Vector2> line,Vector2 p,float more=0)=>Nearest(line,p).Off<Half+more;
    /// <summary>The nearest place on the line, how far along it lies, and how far away it is.</summary>
    internal static (Vector2 At,float Along,float Off) Nearest(List<Vector2> line,Vector2 p)
    {
        float best=float.MaxValue,run=0,along=0;
        var at=line[0];
        for(int i=1;i<line.Count;i++){
            var way=line[i]-line[i-1];
            float size=way.LengthSquared(),length=MathF.Sqrt(size);
            float t=size<.0001f?0:Math.Clamp(Vector2.Dot(p-line[i-1],way)/size,0,1);
            var q=line[i-1]+way*t;
            float d=Vector2.DistanceSquared(p,q);
            if(d<best){best=d;at=q;along=run+length*t;}
            run+=length;
        }
        return (at,along,MathF.Sqrt(best));
    }
    internal static float Length(List<Vector2> line)
    {
        float run=0;
        for(int i=1;i<line.Count;i++)run+=Vector2.Distance(line[i],line[i-1]);
        return run;
    }
    /// <summary>The place that lies this far along the line.</summary>
    internal static Vector2 At(List<Vector2> line,float along)
    {
        for(int i=1;i<line.Count;i++){
            float length=Vector2.Distance(line[i],line[i-1]);
            if(along<=length || i==line.Count-1)return length<.0001f?line[i]:Vector2.Lerp(line[i-1],line[i],Math.Clamp(along/length,0,1));
            along-=length;
        }
        return line[^1];
    }
}
