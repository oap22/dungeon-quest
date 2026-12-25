using System;
using System.Numerics;

/// <summary>The tables, plates and candles in Caelan's hall, in room pixels. The picture and the fight read the same places.</summary>
static class SetTables
{
    /// <summary>The back wall comes down to here. Nobody can stand above this line.</summary>
    public const int WallFoot=36;
    /// <summary>Four tables as left, top, width and height of the ground that they cover.</summary>
    public static readonly (int X,int Y,int Wide,int High)[] Tables={(-4,70,178,34),(306,70,178,34),(-4,224,132,34),(352,224,132,34)};
    /// <summary>Six candles: two on each table at the back, one on each at the front.</summary>
    public static readonly Vector2[] Candles={new(38,76),new(126,76),new(354,76),new(442,76),new(62,230),new(418,230)};
    /// <summary>The plates. A broken one makes a noise that he comes to stop.</summary>
    public static readonly Vector2[] Plates={new(16,86),new(60,86),new(104,86),new(150,86),new(330,86),new(376,86),new(420,86),new(464,86),new(26,240),new(98,240),new(382,240),new(454,240)};
    public static bool OnTable(Vector2 p)
    {
        foreach(var t in Tables)if(p.X>t.X && p.X<t.X+t.Wide && p.Y>t.Y && p.Y<t.Y+t.High)return true;
        return false;
    }
    /// <summary>Ground that nobody walks on: a table with its cloth, and the narrow places behind it.</summary>
    public static bool Blocks(Vector2 p)
    {
        foreach(ref readonly var g in grounds.AsSpan())if(p.X>g.West && p.X<g.East && p.Y>g.North && p.Y<g.South)return true;
        return false;
    }
    // Asked many times in every frame, so it is worked out once.
    static readonly (float West,float North,float East,float South)[] grounds=Array.ConvertAll(Tables,Ground);
    static (float West,float North,float East,float South) Ground((int X,int Y,int Wide,int High) t)
    {
        return (t.X<240?Arena.Left-9:t.X-5,t.Y-1,t.X<240?t.X+t.Wide+5:Arena.Right+9,t.Y>150?Arena.Bottom+9:t.Y+t.High+12);
    }
    /// <summary>The nearest ground beside a table, for someone who was pushed or who jumped onto it.</summary>
    public static Vector2 Beside(Vector2 p)
    {
        foreach(ref readonly var g in grounds.AsSpan()){
            if(p.X<=g.West || p.X>=g.East || p.Y<=g.North || p.Y>=g.South)continue;
            var (west,north,east,south)=g;
            float inner=west<0?east:west,side=MathF.Abs(inner-p.X),up=p.Y-north,down=south>Arena.Bottom?999:south-p.Y;
            return side<up && side<down?new(inner,p.Y):new(p.X,up<down?north:south);
        }
        return p;
    }
    /// <summary>A table stands between two places.</summary>
    public static bool Between(Vector2 a,Vector2 b)
    {
        // Most tables lie well away from the line. One pixel more on each side leaves room for rounding.
        Vector2 low=Vector2.Min(a,b)-Vector2.One,high=Vector2.Max(a,b)+Vector2.One;
        float far=Vector2.Distance(a,b);
        foreach(ref readonly var g in grounds.AsSpan()){
            if(high.X<=g.West || low.X>=g.East || high.Y<=g.North || low.Y>=g.South)continue;
            for(float d=0;d<far;d+=4){
                var p=Vector2.Lerp(a,b,d/far);
                if(p.X>g.West && p.X<g.East && p.Y>g.North && p.Y<g.South)return true;
            }
            if(b.X>g.West && b.X<g.East && b.Y>g.North && b.Y<g.South)return true;
        }
        return false;
    }
    /// <summary>The next place to walk to on the way round the tables. The middle of the room is always free.</summary>
    public static Vector2 Path(Vector2 from,Vector2 to)
    {
        if(!Between(from,to))return to;
        const float west=188,east=292;
        if(from.X<west-1)return new(west,from.Y);
        if(from.X>east+1)return new(east,from.Y);
        return MathF.Abs(from.Y-to.Y)>2?new(from.X,to.Y):to;
    }
    /// <summary>How far the light of one candle reaches. Its height is .72 of its width.</summary>
    public const float Light=104;
}
