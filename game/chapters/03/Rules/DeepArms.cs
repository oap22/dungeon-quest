using System;
using System.Collections.Generic;
using System.Numerics;

/// <summary>Where Nerath's arms and the grey chest are, in room pixels. The picture and the hits read the same places.</summary>
static class DeepArms
{
    /// <summary>The chest has pushed up through the floor. It is low enough to walk on.</summary>
    public static readonly Vector2 Chest=new(240,140);
    public const float ChestWide=136,ChestHigh=47;
    /// <summary>Six arms: left and right in turn, from the back to the front.</summary>
    public static readonly Vector2[] Roots={new(-96,28),new(576,28),new(-104,122),new(584,122),new(-98,236),new(578,236)};
    /// <summary>Where each arm presses on the chest when nothing disturbs it.</summary>
    public static readonly Vector2[] Rests={new(176,112),new(304,112),new(150,143),new(330,143),new(178,172),new(302,172)};
    /// <summary>A pressing arm hits this circle.</summary>
    public const float Press=38;
    /// <summary>A sweeping arm covers this much ground above and below its line.</summary>
    public const float Sweep=23;
    /// <summary>The beak bites this circle below the face.</summary>
    public const float Beak=46;
    /// <summary>Points along an arm, from the shoulder to the tip.</summary>
    /// <param name="lift">0 lies flat on the ground at the tip. 1 is raised high over the same place.</param>
    /// <param name="clock">Moves the slack part a little.</param>
    public static List<Vector2> Line(int arm,Vector2 tip,float lift,float clock)
    {
        var root=Roots[arm];
        float d=arm%2==0?1:-1,reach=MathF.Abs(tip.X-root.X),sway=3*MathF.Sin(clock*1.3f+arm*1.9f);
        float top=MathF.Min(root.Y,tip.Y)-34-reach*.16f-lift*34+sway;
        float up=lift*lift*(3-2*lift);
        Vector2[] p={
            root+new Vector2(-d*40,20),root,
            new(root.X+d*reach*.34f,top+14+sway),
            new(root.X+d*reach*.62f+sway,top+10-up*10),
            new(tip.X-d*(46-up*14),tip.Y-44-up*62),
            new(tip.X-d*(28-up*30),tip.Y-9-up*92),
            new(tip.X-d*(6-up*26),tip.Y-1-up*112),
            // A raised tip curls back over the arm.
            new(tip.X+d*(14-up*8),tip.Y+1-up*124),new(tip.X+d*(20-up*30),tip.Y+1-up*120)};
        return Curve(p);
    }
    /// <summary>An arm that shoots across the whole room, low over the ground.</summary>
    /// <param name="reach">0 is drawn back into the wall. 1 is all the way across.</param>
    public static List<Vector2> Across(int side,float y,float reach,float clock)
    {
        var p=new Vector2[10];
        for(int i=0;i<10;i++){
            float t=i/9f,x=-190+t*(70+reach*650);
            p[i]=new(side>0?480-x:x,y+(6+5*(1-t))*MathF.Sin(t*7-clock*9)*MathF.Min(1,reach*1.5f));
        }
        return Curve(p);
    }
    public static List<Vector2> Curve(Vector2[] p)
    {
        var line=new List<Vector2>();
        for(int k=1;k<p.Length-2;k++){
            int steps=Math.Max(2,(int)(Vector2.Distance(p[k],p[k+1])/3));
            for(int i=0;i<steps;i++)line.Add(Point(p[k-1],p[k],p[k+1],p[k+2],i/(float)steps));
        }
        line.Add(p[^2]);
        return line;
    }
    static Vector2 Point(Vector2 a,Vector2 b,Vector2 c,Vector2 d,float t)=>
        .5f*(2*b+(c-a)*t+(2*a-5*b+4*c-d)*t*t+(3*b-a-3*c+d)*t*t*t);
}
