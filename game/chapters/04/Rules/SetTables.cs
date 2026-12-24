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
    /// <summary>How far the light of one candle reaches. Its height is .72 of its width.</summary>
    public const float Light=104;
}
