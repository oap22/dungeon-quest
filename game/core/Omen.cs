using Godot;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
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

    /// <summary>Ground of the same size, in another place or turned another way.</summary>
    internal bool Like(Omen other)=>(this with{At=other.At,Way=other.Way})==other;
    V Side=>new(-Way.Y,Way.X);
    bool Straight=>Shape is Form.Band or Form.Line;
    bool Open=>Shape==Form.Arc && Wide<MathF.PI;
    internal float Heading=>MathF.Atan2(Way.Y,Way.X);
    /// <summary>The angle from the middle of the blow, from -pi to pi.</summary>
    internal float Turn(V p)=>MathF.IEEERemainder(MathF.Atan2(p.Y-At.Y,p.X-At.X)-Heading,MathF.Tau);
    /// <summary>Pixels to the edge. Above 0 the blow lands here. Any other number only says that it does not.</summary>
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
        // The angle costs the most, and nobody asks how far outside a place lies.
        if(edge<=0)return edge;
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

/// <summary>The numbers of one mark for each of its pixels. They stay the same while the mark stands still, so they are worked out once.</summary>
[Ready]
internal sealed class OmenGround
{
    internal readonly Omen Mark;
    internal readonly int Left,Top,Wide,High;
    /// <summary>Pixels to the edge, and how far along the blow, for each of the Size pixels. The lists can be longer than that.</summary>
    internal readonly float[] Depth,Along;
    internal int Size=>Wide*High;
    /// <summary>The clock when it was last drawn.</summary>
    internal float Drawn;
    float[] turn;
    // Work space for the two lines. Only the game's own thread studies the ground.
    static float[] light=[];
    static readonly List<(int,int,float)> under=new();
    static readonly List<(V,V,float)> rim=new();
    /// <summary>The dark line under the rim.</summary>
    internal readonly (int X,int Y,float Strength)[] Dark;
    /// <summary>The rim itself, with the pixel inside it and the way walked, for the dashes.</summary>
    internal readonly (V At,V Inner,float Walked)[] Rim;

    /// <param name="spent">The ground of a mark that is gone. Its lists serve again.</param>
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
    internal OmenGround(Omen mark,OmenGround spent=null)
    {
        Mark=mark;
        var (left,top,right,bottom)=mark.Box;
        Left=left;Top=top;Wide=right-left+1;High=bottom-top+1;
        int size=Size;
        if(spent!=null && spent.Depth.Length>=size){Depth=spent.Depth;Along=spent.Along;}
        // A strip that moves can be one row higher in the next frame.
        else{Depth=new float[size+Wide];Along=new float[size+Wide];}
        if(mark.Shape==Omen.Form.Band){
            // A band is level, so each column has one Along and each row has one Depth.
            var first=Along.AsSpan(0,Wide);
            for(int x=0;x<Wide;x++)first[x]=mark.Along(Pixel(x));
            // The columns between the two ends lie together.
            int from=0,to=Wide;
            while(from<to && first[from] is <0 or >1)from++;
            while(to>from && first[to-1] is <0 or >1)to--;
            for(int y=0;y<High;y++){
                if(y>0)first.CopyTo(Along.AsSpan(y*Wide));
                var row=Depth.AsSpan(y*Wide,Wide);
                row[..from].Fill(-9);row[to..].Fill(-9);
                row[from..to].Fill(mark.Wide-MathF.Abs(top+y-mark.At.Y));
            }
        }
        else for(int i=0;i<size;i++){
            var p=Pixel(i);
            Depth[i]=mark.Depth(p);
            Along[i]=Depth[i]>0?mark.Along(p):0;
        }
        // Every step of the edge darkens nine pixels. Here each pixel keeps the sum.
        if(light.Length<size)light=new float[size];
        Array.Fill(light,1,0,size);
        foreach(var (at,_) in mark.Edge(1))for(int v=-1;v<=1;v++)for(int u=-1;u<=1;u++){
            int x=(int)MathF.Round(at.X+u)-left,y=(int)MathF.Round(at.Y+v)-top;
            if(x>=0 && y>=0 && x<Wide && y<High)light[y*Wide+x]*=.66f;
        }
        under.Clear();
        for(int i=0;i<size;i++)if(light[i]<1)under.Add((left+i%Wide,top+i/Wide,1-light[i]));
        Dark=under.ToArray();
        rim.Clear();
        float walked=0;
        V? last=null;
        foreach(var (at,inward) in mark.Edge(.7f)){
            // Band and line give their two sides in turn, so their dashes follow the way and not the walk.
            walked=mark.Shape is Omen.Form.Band or Omen.Form.Line?V.Dot(at-mark.At,mark.Way):last is {} before && V.Distance(before,at)<3?walked+V.Distance(before,at):0;
            last=at;
            rim.Add((at,at+inward,walked));
        }
        Rim=rim.ToArray();
    }
    V Pixel(int i)=>new(Left+i%Wide,Top+i/Wide);
    /// <summary>The angle from the middle of the blow, for each pixel of the ground.</summary>
    internal float[] Turn
    {
        get{
            if(turn!=null)return turn;
            turn=new float[Size];
            for(int i=0;i<turn.Length;i++)if(Depth[i]>0)turn[i]=Mark.Turn(Pixel(i));
            return turn;
        }
    }
    /// <summary>Is this place inside, clear of the rim?</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal bool Clear(int x,int y)
    {
        x-=Left;y-=Top;
        return x>=0 && y>=0 && x<Wide && y<High && Depth[y*Wide+x]>1.5f;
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
        var on=Study(mark);
        // The dark line first, so that no part of it covers the light one.
        foreach(var (x,y,strength) in on.Dark)frame.Tint(x-cx,y-cy,omenDark,strength);
        foreach(var (at,inner,walked) in on.Rim){
            if(!shut && walked%dash>dash-gap)continue;
            OmenDot(at,shut?omenPale:omenAmber,1);
            if(shut)OmenDot(inner,omenAmber,.9f);
        }
    }
    readonly List<OmenGround> omenGrounds=new();
    /// <summary>The ground of a mark. The last few are kept.</summary>
    OmenGround Study(Omen mark)
    {
        // A mark that follows somebody is new in every frame. It takes the lists of the nearest mark of that size that is gone.
        int spent=-1;
        for(int i=omenGrounds.Count-1;i>=0;i--){
            var one=omenGrounds[i];
            if(one.Mark==mark){one.Drawn=clock;return one;}
            if(one.Drawn!=clock && one.Mark.Like(mark) && (spent<0 || V.DistanceSquared(one.Mark.At,mark.At)<V.DistanceSquared(omenGrounds[spent].Mark.At,mark.At)))spent=i;
        }
        if(spent<0 && omenGrounds.Count>=24)spent=0;
        var fresh=new OmenGround(mark,spent<0 || omenGrounds[spent].Drawn==clock?null:omenGrounds[spent]){Drawn=clock};
        if(spent>=0)omenGrounds.RemoveAt(spent);
        omenGrounds.Add(fresh);
        return fresh;
    }
    void OmenDot(V p,Color ink,float strength)=>Ink(p,ink,strength);
    void OmenDot(V p,string ink,float strength=1)=>OmenDot(p,Canvas.Bits(ink),Canvas.Weight(strength));
    void OmenDot(V p,uint ink,int weight)=>frame.Tint((int)MathF.Round(p.X)-cx,(int)MathF.Round(p.Y)-cy,ink,weight);
    /// <summary>A dot of the material. It stays inside the rim.</summary>
    void OmenIn(OmenGround on,V p,string ink,float strength=1)=>OmenIn(on,p,Canvas.Bits(ink),Canvas.Weight(strength));
    /// <summary>The same with a finished colour, for long loops.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void OmenIn(OmenGround on,V p,uint ink,int weight)
    {
        int x=(int)MathF.Round(p.X),y=(int)MathF.Round(p.Y);
        if(on.Clear(x,y))frame.Tint(x-cx,y-cy,ink,weight);
    }
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void OmenStroke(OmenGround on,V from,V to,string ink,float strength=1)
    {
        uint paint=Canvas.Bits(ink);
        int weight=Canvas.Weight(strength);
        float far=V.Distance(from,to);
        for(float i=0;i<=far;i+=.8f)OmenIn(on,V.Lerp(from,to,far<.1f?0:i/far),paint,weight);
    }
    /// <summary>Darken the ground where the blow has already come, so the rim and the material stand out on every floor.</summary>
    /// <param name="grown">0 to 1 for each pixel of the ground: below ready it is filled.</param>
    /// <param name="side">1 or -1 if grown is an angle: then the ground fills from one side of the arc to the other.</param>
    /// <param name="back">Fill from the end to the start.</param>
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void OmenShade(OmenGround on,string ink,float weak,float strong,float ready,float[] grown,int side=0,bool back=false)
    {
        int left=Math.Max(on.Left,cx+View.Left),right=Math.Min(on.Left+on.Wide,cx+View.Left+View.Width);
        if(left>=right)return;
        Span<float> part=stackalloc float[right-left];
        uint tone=Canvas.Bits(ink);
        int low=Canvas.Weight(weak),middle=Canvas.Weight((weak+strong)/2),high=Canvas.Weight(strong);
        for(int y=Math.Max(on.Top,cy+View.Top);y<Math.Min(on.Top+on.High,cy+View.Top+View.Height);y++){
            int from=(y-on.Top)*on.Wide+left-on.Left;
            var way=grown.AsSpan(from,part.Length);
            if(side!=0)for(int i=0;i<part.Length;i++)part[i]=(way[i]*side/on.Mark.Wide+1)/2;
            else if(back)for(int i=0;i<part.Length;i++)part[i]=1-way[i];
            else way.CopyTo(part);
            frame.Shade(left-cx,y-cy,(left&1,y),on.Depth.AsSpan(from,part.Length),part,ready,tone,low,middle,high);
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

public sealed partial class Canvas
{
    /// <summary>One row of the ground of a blow: every pixel with some depth moves towards the tone, more where the blow has come.</summary>
    /// <param name="odd">Is the first column odd, and which row is it. The front has a pattern of four pixels.</param>
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
    internal void Shade(int x,int y,(int X,int Y) odd,ReadOnlySpan<float> depth,ReadOnlySpan<float> grown,float ready,uint tone,int low,int middle,int high)
    {
        var row=pixels.AsSpan((y+top)*Width+x+left,depth.Length);
        Span<float> steps=stackalloc float[Vector<float>.Count];
        for(int k=0;k<steps.Length;k++)steps[k]=Dither(k);
        var dots=new Vector<float>(steps);
        Vector<uint> rb=new(tone&0xff00ff),g=new(tone&0xff00),wide=new(0xff00ff),even=new(0xff00),whole=new(256);
        int i=0;
        for(;i<=row.Length-Vector<uint>.Count;i+=Vector<uint>.Count){
            var inside=Vector.GreaterThan(new Vector<float>(depth[i..]),Vector<float>.Zero);
            if(Vector.EqualsAll(inside,Vector<int>.Zero))continue;
            // A dithered front, in the pixel style of the rest.
            var front=(new Vector<float>(ready)-new Vector<float>(grown[i..]))*14f+dots;
            var weight=Vector.ConditionalSelect(Vector.GreaterThan(front,Vector<float>.One),new Vector<int>(high),
                Vector.ConditionalSelect(Vector.GreaterThan(front,new Vector<float>(.5f)),new Vector<int>(middle),new Vector<int>(low)));
            var w=Vector.AsVectorUInt32(weight&inside);
            var a=new Vector<uint>(row[i..]);
            var v=whole-w;
            (((a&wide)*v+rb*w>>>8&wide)|((a&even)*v+g*w>>>8&even)|a&new Vector<uint>(0xff000000)).CopyTo(row[i..]);
        }
        for(;i<row.Length;i++){
            if(!(depth[i]>0))continue;
            float front=(ready-grown[i])*14+Dither(i);
            row[i]=Mix(row[i],tone,front>1?high:front>.5f?middle:low);
        }
        float Dither(int k)=>((k+odd.X&1)*2+(odd.Y&1)*3&3)*.25f;
    }
}
