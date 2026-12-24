using Godot;
using System;
using System.Collections.Generic;
using V=System.Numerics.Vector2;

/// <summary>What a warning on the ground is made of. Each foe uses its own material.</summary>
internal enum Matter {Thread,Suckers,Ink,Beak,Wheat,Frost}

/// <summary>The exact ground of a blow that is on its way. The rules own the numbers. This only draws them.</summary>
internal readonly record struct Omen
{
    internal enum Form {Spot,Band,Line,Arc}
    internal Form Shape {get;private init;}
    internal V At {get;private init;}
    /// <summary>The way of the blow. A material grows and leans along it.</summary>
    internal V Way {get;private init;}
    internal float Far {get;private init;}
    /// <summary>Half the width of a line or band, or half the angle of an arc.</summary>
    internal float Wide {get;private init;}
    /// <summary>The ground closer than this stays safe.</summary>
    internal float Near {get;private init;}
    /// <summary>How flat a spot lies: 1 is a circle.</summary>
    internal float Flat {get;private init;}

    internal static Omen Spot(V at,float radius,float flat=1)=>new(){Shape=Form.Spot,At=at,Way=V.UnitX,Far=radius,Flat=flat};
    /// <summary>A strip across the whole hall. Its ends lie at the walls, so only its long sides have an edge.</summary>
    /// <param name="way">1 if the blow goes to the right, -1 if it goes to the left.</param>
    internal static Omen Band(float y,float half,int way)=>
        new(){Shape=Form.Band,At=new(way>0?Arena.Left:Arena.Right,y),Way=new(way,0),Far=Arena.Right-Arena.Left,Wide=half,Flat=1};
    internal static Omen Line(V from,V way,float length,float half)=>new(){Shape=Form.Line,At=from,Way=way,Far=length,Wide=half,Flat=1};
    /// <param name="half">Half the angle.</param>
    internal static Omen Arc(V at,V way,float far,float half,float near=0)=>new(){Shape=Form.Arc,At=at,Way=way,Far=far,Wide=half,Near=near,Flat=1};

    V Side=>new(-Way.Y,Way.X);
    bool Straight=>Shape is Form.Band or Form.Line;
    bool Open=>Shape==Form.Arc && Wide<MathF.PI;
    internal float Heading=>MathF.Atan2(Way.Y,Way.X);
    /// <summary>The angle from the middle of the blow, from -pi to pi.</summary>
    internal float Turn(V p)=>MathF.IEEERemainder(MathF.Atan2(p.Y-At.Y,p.X-At.X)-Heading,MathF.Tau);
    /// <summary>Pixels to the edge. Above 0 the blow lands here.</summary>
    internal float Depth(V p)
    {
        var gap=p-At;
        if(Straight){
            float off=Wide-MathF.Abs(V.Dot(gap,Side)),along=V.Dot(gap,Way);
            return Shape==Form.Band?along<0 || along>Far?-9:off:Math.Min(off,Math.Min(along,Far-along));
        }
        float x=gap.X,y=gap.Y/Flat,r=MathF.Sqrt(x*x+y*y);
        if(r<.5f)return Near>0?-Near:Open?0:Far*Flat;
        float edge=(Far-r)/MathF.Sqrt(x*x/(r*r)+y*y/(r*r*Flat*Flat));
        if(Near>0)edge=Math.Min(edge,r-Near);
        if(Open){float left=Wide-MathF.Abs(Turn(p));edge=Math.Min(edge,left>1.5f?r:r*MathF.Sin(left));}
        return edge;
    }
    /// <summary>How far along the blow a place lies, from 0 where it starts to 1.</summary>
    internal float Along(V p)
    {
        var gap=p-At;
        return Straight?V.Dot(gap,Way)/Far:(new V(gap.X,gap.Y/Flat).Length()-Near)/(Far-Near);
    }
    /// <summary>The place that lies this part of the way out and this many pixels, or this angle, to the side.</summary>
    internal V Place(float along,float side)
    {
        if(Straight)return At+Way*(along*Far)+Side*side;
        float a=Heading+side,r=Near+(Far-Near)*along;
        return At+new V(MathF.Cos(a)*r,MathF.Sin(a)*r*Flat);
    }
    /// <summary>Steps along the whole edge, with the way that points into the marked ground.</summary>
    internal IEnumerable<(V At,V In)> Edge(float step)
    {
        if(Straight){
            for(float i=0;i<=Far;i+=step)foreach(int d in new[]{-1,1})yield return (At+Way*i+Side*(d*Wide),Side*-d);
            if(Shape==Form.Line)for(float k=-Wide;k<=Wide;k+=step){yield return (At+Side*k,Way);yield return (At+Way*Far+Side*k,-Way);}
            yield break;
        }
        foreach(float r in Near>0?new[]{Far,Near}:new[]{Far}){
            float half=Open?Wide:MathF.PI;
            // The steps fit, so that a closed ring has no seam.
            int count=Math.Max(3,(int)MathF.Round(2*half*r/step));
            for(int i=0;i<(Open?count+1:count);i++){
                float a=Heading-half+2*half*i/count;
                var way=new V(MathF.Cos(a),MathF.Sin(a)*Flat);
                yield return (At+way*r,(r==Far?-1:1)*V.Normalize(way));
            }
        }
        if(Open)foreach(int d in new[]{-1,1}){
            float a=Heading+d*Wide;
            var way=new V(MathF.Cos(a),MathF.Sin(a));
            for(float r=Math.Max(Near,8);r<Far;r+=step)yield return (At+way*r,new V(way.Y,-way.X)*d);
        }
    }
    /// <summary>A box around the ground, in whole pixels.</summary>
    internal (int Left,int Top,int Right,int Bottom) Box
    {
        get{
            if(!Straight)return ((int)(At.X-Far)-2,(int)(At.Y-Far*Flat)-2,(int)(At.X+Far)+3,(int)(At.Y+Far*Flat)+3);
            var to=At+Way*Far;
            return ((int)(Math.Min(At.X,to.X)-Wide)-2,(int)(Math.Min(At.Y,to.Y)-Wide)-2,(int)(Math.Max(At.X,to.X)+Wide)+3,(int)(Math.Max(At.Y,to.Y)+Wide)+3);
        }
    }
}

// One signal for every foe, in the material of that foe.
// The rim is the exact ground. It starts as amber dashes on a dark line. The gaps close while the blow comes near,
// and the closed rim turns pale and thick just before it lands. So the shape tells the time, also without colour,
// and nothing blinks. The material fills the ground inside and never crosses the rim.
public partial class Room
{
    static readonly Color omenAmber=Canvas.Ink("ffb347"),omenPale=Canvas.Ink("fff6d0"),omenDark=Canvas.Ink("0e0a12");
    /// <summary>When the rim closes, if the foe has no moment of its own.</summary>
    const float OmenCloses=.75f;

    /// <summary>Draw the ground of a blow that is on its way.</summary>
    /// <param name="ready">0 when the warning starts, 1 when the blow lands.</param>
    /// <param name="closes">The part of the warning after which the rim is closed.</param>
    void Foretell(Omen mark,Matter matter,float ready,float closes=OmenCloses)
    {
        ready=Math.Clamp(ready,0,1);
        switch(matter){
            case Matter.Thread:ThreadFill(mark,ready);break;
            case Matter.Suckers:SuckerFill(mark,ready);break;
            case Matter.Ink:InkFill(mark,ready);break;
            case Matter.Beak:BeakFill(mark,ready);break;
            case Matter.Wheat:WheatFill(mark,ready,1);break;
            case Matter.Frost:FrostFill(mark,ready);break;
        }
        OmenRim(mark,ready/closes);
    }
    /// <summary>The rim that all warnings share.</summary>
    /// <param name="closed">0 is open dashes. From 1 on it is closed.</param>
    void OmenRim(Omen mark,float closed)
    {
        bool shut=closed>=1;
        const int dash=14;
        float gap=7*(1-Math.Clamp(closed,0,1));
        // The dark line first, so that no part of it covers the light one.
        foreach(var (at,_) in mark.Edge(1))for(int v=-1;v<=1;v++)for(int u=-1;u<=1;u++)OmenDot(at+new V(u,v),omenDark,.34f);
        float walked=0;
        V? last=null;
        foreach(var (at,inward) in mark.Edge(.7f)){
            // Band and line give their two sides in turn, so their dashes follow the way and not the walk.
            walked=mark.Shape is Omen.Form.Band or Omen.Form.Line?V.Dot(at-mark.At,mark.Way):last is {} before && V.Distance(before,at)<3?walked+V.Distance(before,at):0;
            last=at;
            if(!shut && walked%dash>dash-gap)continue;
            OmenDot(at,shut?omenPale:omenAmber,1);
            if(shut)OmenDot(at+inward,omenAmber,.9f);
        }
    }
    void OmenDot(V p,Color ink,float strength)=>Ink(p,ink,strength);
    void OmenDot(V p,string ink,float strength=1)=>Ink(p,Canvas.Ink(ink),strength);
    /// <summary>A dot of the material. It stays inside the rim.</summary>
    void OmenIn(Omen mark,V p,string ink,float strength=1)
    {
        if(mark.Depth(p)>1.5f)Ink(p,Canvas.Ink(ink),strength);
    }
    void OmenStroke(Omen mark,V from,V to,string ink,float strength=1)
    {
        float far=V.Distance(from,to);
        for(float i=0;i<=far;i+=.8f)OmenIn(mark,V.Lerp(from,to,far<.1f?0:i/far),ink,strength);
    }
    /// <summary>Darken the ground where the blow has already come, so the rim and the material stand out on every floor.</summary>
    /// <param name="grown">0 to 1 for a place: below ready it is filled.</param>
    void OmenShade(Omen mark,string ink,float weak,float strong,float ready,Func<V,float> grown)
    {
        var tone=Canvas.Ink(ink);
        var (left,top,right,bottom)=mark.Box;
        for(int y=Math.Max(top,cy+View.Top);y<=Math.Min(bottom,cy+View.Bottom);y++)for(int x=Math.Max(left,cx+View.Left);x<=Math.Min(right,cx+View.Right);x++){
            var p=new V(x,y);
            if(mark.Depth(p)<=0)continue;
            // A dithered front, in the pixel style of the rest.
            float front=(ready-grown(p))*14+((x&1)*2+(y&1)*3&3)*.25f;
            Ink(p,tone,front>1?strong:front>.5f?(weak+strong)/2:weak);
        }
    }
    /// <summary>A steady random number from 0 to 1.</summary>
    static float Grain(int a,int b=0)
    {
        uint h=(uint)a*374761393u+(uint)b*668265263u;
        h=(h^h>>13)*1274126177u;
        return ((h^h>>16)&0xffff)/65535f;
    }
}
