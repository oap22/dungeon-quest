using System;
using System.Numerics;

/// <summary>The lake where Ylvara stands, in room pixels. The picture and the hits read the same places.</summary>
static class LakeIce
{
    /// <summary>The far shore. Nobody can stand above this line.</summary>
    public const int Shore=40;
    /// <summary>Where she meets the ice when nothing has moved her.</summary>
    public static readonly Vector2 Stand=new(240,86);
    /// <summary>A hand strikes this circle. It is flat, so its height is .7 of its width.</summary>
    public const float Reach=34;
    public static bool Struck(Vector2 p,Vector2 hand){var d=p-hand;d.Y/=.7f;return d.Length()<Reach;}
    /// <summary>Tall stones frozen into the lake. They stop the white wind.</summary>
    public static readonly Vector2[] Stones={new(84,112),new(396,112),new(110,212),new(370,212)};
    /// <summary>True in the shelter behind a stone. The wind blows out from her.</summary>
    public static bool Sheltered(Vector2 p,Vector2 from)
    {
        foreach(var stone in Stones){
            var way=stone-from;
            float far=way.Length();
            if(far<1)continue;
            way/=far;
            var to=p-from;
            float along=Vector2.Dot(to,way);
            if(along>far-6 && along<far+84 && MathF.Abs(to.X*way.Y-to.Y*way.X)<17)return true;
        }
        return false;
    }
}
