using System;
using System.Collections.Generic;
using System.Numerics;

/// <summary>Where Varkun lies around the heart, in room pixels. The picture and the hits read the same line.</summary>
internal static class HeartRing
{
    /// <summary>The heart hangs in the open sky behind the broken edge.</summary>
    public static readonly Vector2 Heart=new(240,52);
    /// <summary>Half the thickness of his body.</summary>
    public const float Body=21;
    /// <summary>How far a side comes in when it is shut: top, right, bottom, left.</summary>
    static readonly float[] reach={20,118,74,118};
    /// <summary>A point on the ring.</summary>
    /// <param name="turn">0 at the top, then clockwise. 1 is the top again.</param>
    /// <param name="shut">How far each side has closed, from 0 to 1, in the order top, right, bottom, left.</param>
    public static Vector2 At(float turn,ReadOnlySpan<float> shut)
    {
        // A rounded rectangle just outside the floor.
        float a=turn*MathF.Tau,s=MathF.Sin(a),c=-MathF.Cos(a);
        float wide=1/MathF.Pow(MathF.Pow(MathF.Abs(s),3.6f)+MathF.Pow(MathF.Abs(c),3.6f),1/3.6f);
        var p=new Vector2(240+283*s*wide,146+160*c*wide);
        for(int i=0;i<shut.Length;i++){
            if(shut[i]<=0)continue;
            float away=MathF.Abs(turn-i*.25f)%1;
            away=MathF.Min(away,1-away)/.17f;
            float bulge=shut[i]*reach[i]*MathF.Exp(-away*away*away*away*.8f);
            p+=i switch{0=>new(0,bulge),1=>new(-bulge,0),2=>new(0,-bulge),_=>new(bulge,0)};
        }
        return p;
    }
    /// <summary>The line of his body from one turn to another, a point every few pixels.</summary>
    public static List<Vector2> Line(float from,float to,ReadOnlySpan<float> shut)
    {
        var line=new List<Vector2>();
        int steps=(int)MathF.Ceiling(MathF.Abs(to-from)*420);
        for(int i=0;i<=steps;i++)line.Add(At(from+(to-from)*i/steps,shut));
        return line;
    }
    /// <summary>True where his body covers the ground.</summary>
    public static bool Covers(Vector2 p,ReadOnlySpan<float> shut)
    {
        for(int i=0;i<210;i++)if(Vector2.DistanceSquared(p,At(i/210f,shut))<Body*Body)return true;
        return false;
    }

    // The same ground as a grid, because the rules ask for it many times in a frame.
    public const int Cell=3,Wide=(Arena.Right-Arena.Left)/Cell+1,High=(Arena.Bottom-Arena.Top)/Cell+1;
    const int Levels=10;
    static readonly bool[][] held=new bool[4*(Levels+1)][],taken=new bool[4][];
    static bool[] Held(int side,int level)
    {
        if(held[side*(Levels+1)+level] is {} known)return known;
        var grid=new bool[Wide*High];
        Span<float> shut=stackalloc float[4];
        shut[side]=level/(float)Levels;
        for(int i=0;i<420;i++){
            var p=At(i/420f,shut)-new Vector2(Arena.Left,Arena.Top);
            for(int b=Math.Max(0,(int)((p.Y-Body)/Cell));b<High && b*Cell<=p.Y+Body;b++)for(int a=Math.Max(0,(int)((p.X-Body)/Cell));a<Wide && a*Cell<=p.X+Body;a++)
                if(Vector2.DistanceSquared(new(a*Cell,b*Cell),p)<Body*Body)grid[b*Wide+a]=true;
        }
        return held[side*(Levels+1)+level]=grid;
    }
    /// <summary>All ground that one closing side sweeps over: 0 top, 1 right, 2 bottom, 3 left.</summary>
    public static bool[] Taken(int side)
    {
        if(taken[side] is {} known)return known;
        var grid=new bool[Wide*High];
        for(int level=0;level<=Levels;level++){var one=Held(side,level);for(int i=0;i<grid.Length;i++)grid[i]|=one[i];}
        return taken[side]=grid;
    }
    static bool On(bool[] grid,Vector2 p)
    {
        int a=(int)MathF.Round((p.X-Arena.Left)/Cell),b=(int)MathF.Round((p.Y-Arena.Top)/Cell);
        return a>=0 && b>=0 && a<Wide && b<High && grid[b*Wide+a];
    }
    /// <summary>True on the ground that this side is about to take.</summary>
    public static bool Takes(int side,Vector2 p)=>On(Taken(side),p);
    /// <summary>True where his body lies while this side is shut that far.</summary>
    public static bool Holds(int side,float shut,Vector2 p)=>shut>0 && On(Held(side,(int)MathF.Round(Math.Clamp(shut,0,1)*Levels)),p);
    /// <summary>The same for many places: a bit in each row for each column where his body lies.</summary>
    internal static void Holds(int side,float shut,ReadOnlySpan<float> xs,ReadOnlySpan<float> ys,Span<uint> rows)
    {
        rows.Clear();
        if(!(shut>0))return;
        var grid=Held(side,(int)MathF.Round(Math.Clamp(shut,0,1)*Levels));
        Span<int> columns=stackalloc int[xs.Length];
        for(int c=0;c<xs.Length;c++)columns[c]=(int)MathF.Round((xs[c]-Arena.Left)/Cell);
        for(int r=0;r<ys.Length;r++){
            int b=(int)MathF.Round((ys[r]-Arena.Top)/Cell);
            if(b<0 || b>=High)continue;
            for(int c=0;c<xs.Length;c++){int a=columns[c];if(a>=0 && a<Wide && grid[b*Wide+a])rows[r]|=1u<<c;}
        }
    }

    const float NotchWide=88,NotchDeep=88;
    /// <summary>True over the bay that has fallen out of the floor below the heart. Nobody can stand there.</summary>
    public static bool Open(Vector2 p)=>p.Y<8+NotchDeep && Edge(p)<0;
    /// <summary>Distance to the broken edge of the floor in pixels, roughly. Negative over the sky.</summary>
    public static float Edge(Vector2 p)
    {
        float jag=2.6f*MathF.Sin(p.X*.21f+p.Y*.13f)+1.8f*MathF.Sin(p.X*.09f-p.Y*.31f+2)+1.2f*MathF.Sin(p.X*.47f+p.Y*.39f);
        float side=MathF.Min(p.X+21,501-p.X),end=MathF.Min(p.Y-6,283-p.Y);
        // The bridge that leads in from the south.
        if(p.Y>270 && MathF.Abs(p.X-240)<30)end=30-MathF.Abs(p.X-240)+jag*.3f;
        float x=(p.X-240)/NotchWide,y=(p.Y-8)/NotchDeep;
        float bay=p.Y<8?p.Y-8:(MathF.Sqrt(x*x+y*y)-1)*NotchDeep+jag*1.5f;
        return MathF.Min(MathF.Min(side,end)+jag,bay);
    }
    /// <summary>The four anvils that a traveller can hold on to. They stop the pull and the cold.</summary>
    public static readonly Vector2[] Anvils={new(72,96),new(408,96),new(104,216),new(376,216)};

    /// <summary>The forges stand this far behind the anvils.</summary>
    public const int ForgeBack=11;

    /// <summary>True on the lane of a dive.</summary>
    public static bool Lane(Vector2 p,Vector2 from,Vector2 to)
    {
        var way=to-from;
        float t=Math.Clamp(Vector2.Dot(p-from,way)/way.LengthSquared(),0,1);
        return Vector2.Distance(p,from+way*t)<Body+3;
    }
    /// <summary>True in the cold breath. An anvil between the mouth and the ground keeps a strip clear.</summary>
    public static bool Cold(Vector2 p,Vector2 mouth,Vector2 aim)
    {
        var way=Vector2.Normalize(aim-mouth);
        var to=p-mouth;
        float along=Vector2.Dot(to,way),off=MathF.Abs(to.X*way.Y-to.Y*way.X);
        if(along<0 || off>14+along*.42f)return false;
        return !Shade(p,mouth);
    }
    /// <summary>True behind an anvil, seen from his mouth.</summary>
    public static bool Shade(Vector2 p,Vector2 mouth)
    {
        var to=p-mouth;
        foreach(var anvil in Anvils){
            var a=anvil-mouth;
            float far=a.Length();
            if(to.LengthSquared()<far*far)continue;
            a/=far;
            if(MathF.Abs(to.X*a.Y-to.Y*a.X)<19 && Vector2.Dot(to,a)>0)return true;
        }
        return false;
    }
}
