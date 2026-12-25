using Godot;
using System;
using System.Collections.Generic;
using V=System.Numerics.Vector2;

/// <summary>What a warning on the ground is made of. Each foe uses its own material.</summary>
internal enum Matter {Thread,Suckers,Ink,Beak,Wheat,Frost}

/// <summary>The exact ground of a blow that is on its way. The rules own the numbers. This only draws them.</summary>
internal readonly record struct Omen
{
    internal enum Form {Spot,Band,Line,Arc,Cross}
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

    /// <summary>Where the second line of a cross starts, and where it goes.</summary>
    V Other {get;init;}
    V Over {get;init;}
    float Beyond {get;init;}
    /// <summary>Two lines with round ends that cross. Their edge is one: neither line has an edge inside the other, and none on the walls.</summary>
    internal static Omen Cross(V from,V to,V otherFrom,V otherTo,float half)
    {
        V way=to-from,over=otherTo-otherFrom;
        float far=way.Length(),beyond=over.Length();
        return new(){Shape=Form.Cross,At=from,Way=far>0?way/far:V.UnitX,Far=far,Other=otherFrom,Over=beyond>0?over/beyond:V.UnitY,Beyond=beyond,Wide=half,Flat=1};
    }

    V Side=>new(-Way.Y,Way.X);
    bool Straight=>Shape is Form.Band or Form.Line;
    bool Open=>Shape==Form.Arc && Wide<MathF.PI;
    internal float Heading=>MathF.Atan2(Way.Y,Way.X);
    /// <summary>The angle from the middle of the blow, from -pi to pi.</summary>
    internal float Turn(V p)=>MathF.IEEERemainder(MathF.Atan2(p.Y-At.Y,p.X-At.X)-Heading,MathF.Tau);
    /// <summary>Pixels to the edge. Above 0 the blow lands here.</summary>
    internal float Depth(V p)
    {
        if(Shape==Form.Cross)return OnFloor(p)?Math.Max(Inside(p,At,Way,Far),Inside(p,Other,Over,Beyond)):-9;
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
    static bool OnFloor(V p)=>p.X>=Arena.Left-2 && p.X<=Arena.Right && p.Y>=84 && p.Y<=Arena.Bottom+2;
    /// <summary>Pixels to the edge of one line with round ends.</summary>
    float Inside(V p,V from,V way,float far)=>Wide-V.Distance(p,from+way*Math.Clamp(V.Dot(p-from,way),0,far));
    /// <summary>How far along the blow a place lies, from 0 where it starts to 1.</summary>
    internal float Along(V p)
    {
        if(Shape==Form.Cross)return Inside(p,At,Way,Far)>=Inside(p,Other,Over,Beyond)?Reach(p,At,Way,Far):Reach(p,Other,Over,Beyond);
        static float Reach(V p,V from,V way,float far)=>far<=0?0:Math.Clamp(V.Dot(p-from,way)/far,0,1);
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
        if(Shape==Form.Cross){
            foreach(var one in Round(At,Way,Far,step))if(OnFloor(one.At) && Inside(one.At,Other,Over,Beyond)<=0)yield return one;
            foreach(var one in Round(Other,Over,Beyond,step))if(OnFloor(one.At) && Inside(one.At,At,Way,Far)<=0)yield return one;
            yield break;
        }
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
    /// <summary>For one row of pixels: from where to where the two lines of a cross can lie. Their box is wide and mostly empty, so only this part is worked out.</summary>
    internal IEnumerable<(float From,float To)> Row(float y)
    {
        foreach(var (from,way,far) in new[]{(At,Way,Far),(Other,Over,Beyond)}){
            float left=Math.Min(from.X,from.X+way.X*far)-Wide,right=Math.Max(from.X,from.X+way.X*far)+Wide;
            if(MathF.Abs(way.Y)>.01f){
                float middle=from.X+(y-from.Y)*way.X/way.Y,reach=Wide/MathF.Abs(way.Y);
                (left,right)=(Math.Max(left,middle-reach),Math.Min(right,middle+reach));
            }
            if(left<=right)yield return (left,right);
        }
    }
    /// <summary>Once around a line with round ends.</summary>
    IEnumerable<(V At,V In)> Round(V from,V way,float far,float step)
    {
        float wide=Wide;
        var side=new V(-way.Y,way.X);
        for(float i=0;i<far;i+=step)yield return (from+way*i-side*wide,side);
        for(float a=0;a<MathF.PI;a+=step/wide){var to=way*MathF.Sin(a)-side*MathF.Cos(a);yield return (from+way*far+to*wide,-to);}
        for(float i=far;i>0;i-=step)yield return (from+way*i+side*wide,-side);
        for(float a=0;a<MathF.PI;a+=step/wide){var to=side*MathF.Cos(a)-way*MathF.Sin(a);yield return (from+to*wide,-to);}
    }
    /// <summary>A box around the ground, in whole pixels.</summary>
    internal (int Left,int Top,int Right,int Bottom) Box
    {
        get{
            if(Shape==Form.Cross){
                V low=V.Min(V.Min(At,At+Way*Far),V.Min(Other,Other+Over*Beyond)),high=V.Max(V.Max(At,At+Way*Far),V.Max(Other,Other+Over*Beyond));
                return ((int)(low.X-Wide)-2,(int)(low.Y-Wide)-2,(int)(high.X+Wide)+3,(int)(high.Y+Wide)+3);
            }
            if(!Straight)return ((int)(At.X-Far)-2,(int)(At.Y-Far*Flat)-2,(int)(At.X+Far)+3,(int)(At.Y+Far*Flat)+3);
            var to=At+Way*Far;
            return ((int)(Math.Min(At.X,to.X)-Wide)-2,(int)(Math.Min(At.Y,to.Y)-Wide)-2,(int)(Math.Max(At.X,to.X)+Wide)+3,(int)(Math.Max(At.Y,to.Y)+Wide)+3);
        }
    }
}

/// <summary>The numbers of one mark for each of its pixels. They stay the same while the mark stands still, so they are worked out once.</summary>
internal sealed class OmenGround
{
    internal readonly Omen Mark;
    internal readonly int Left,Top,Wide,High;
    /// <summary>Pixels to the edge, and how far along the blow, for each pixel.</summary>
    internal readonly float[] Depth,Along;
    float[] turn;
    /// <summary>The dark line under the rim.</summary>
    internal readonly (int X,int Y,float Strength)[] Dark;
    /// <summary>The rim itself, with the pixel inside it and the way walked, for the dashes.</summary>
    internal readonly (V At,V Inner,float Walked)[] Rim;

    internal OmenGround(Omen mark)
    {
        Mark=mark;
        var (left,top,right,bottom)=mark.Box;
        Left=left;Top=top;Wide=right-left+1;High=bottom-top+1;
        Depth=new float[Wide*High];Along=new float[Wide*High];
        if(mark.Shape==Omen.Form.Band)
            // A band is level, so each column has one Along and each row has one Depth.
            for(int x=0;x<Wide;x++){
                float along=mark.Along(Pixel(x));
                for(int y=0;y<High;y++){Along[y*Wide+x]=along;Depth[y*Wide+x]=along is <0 or >1?-9:mark.Wide-MathF.Abs(top+y-mark.At.Y);}
            }
        else if(mark.Shape==Omen.Form.Cross){
            Array.Fill(Depth,-9);
            for(int y=0;y<High;y++)foreach(var (from,to) in mark.Row(top+y))
                for(int x=Math.Max(0,(int)from-left);x<=Math.Min(Wide-1,(int)to+1-left);x++){
                    int i=y*Wide+x;
                    // The other line may have been here already.
                    if(Depth[i]>-9)continue;
                    var p=new V(left+x,top+y);
                    if((Depth[i]=mark.Depth(p))>0)Along[i]=mark.Along(p);
                }
        }
        else for(int i=0;i<Depth.Length;i++){
            var p=Pixel(i);
            Depth[i]=mark.Depth(p);
            if(Depth[i]>0)Along[i]=mark.Along(p);
        }
        // Every step of the edge darkens nine pixels. Here each pixel keeps the sum.
        var light=new float[Depth.Length];
        Array.Fill(light,1);
        foreach(var (at,_) in mark.Edge(1))for(int v=-1;v<=1;v++)for(int u=-1;u<=1;u++){
            int x=(int)MathF.Round(at.X+u)-left,y=(int)MathF.Round(at.Y+v)-top;
            if(x>=0 && y>=0 && x<Wide && y<High)light[y*Wide+x]*=.66f;
        }
        var under=new List<(int,int,float)>();
        for(int i=0;i<light.Length;i++)if(light[i]<1)under.Add((left+i%Wide,top+i/Wide,1-light[i]));
        Dark=under.ToArray();
        var rim=new List<(V,V,float)>();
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
            turn=new float[Depth.Length];
            for(int i=0;i<turn.Length;i++)if(Depth[i]>0)turn[i]=Mark.Turn(Pixel(i));
            return turn;
        }
    }
    /// <summary>Is this place inside, clear of the rim?</summary>
    internal bool Clear(V p)
    {
        int x=(int)MathF.Round(p.X)-Left,y=(int)MathF.Round(p.Y)-Top;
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
    /// <param name="hidden">Places where the rim is left out, so that marks of one blow share one outline.</param>
    void Foretell(Omen mark,Matter matter,float ready,float closes=OmenCloses,Func<V,bool> hidden=null)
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
        OmenRim(mark,ready/closes,hidden);
    }
    /// <summary>The rim that all warnings share.</summary>
    /// <param name="closed">0 is open dashes. From 1 on it is closed.</param>
    void OmenRim(Omen mark,float closed,Func<V,bool> hidden=null)
    {
        bool shut=closed>=1;
        const int dash=14;
        float gap=7*(1-Math.Clamp(closed,0,1));
        var on=Study(mark);
        // The dark line first, so that no part of it covers the light one.
        foreach(var (x,y,strength) in on.Dark)if(hidden==null || !hidden(new(x,y)))frame.Tint(x-cx,y-cy,omenDark,strength);
        foreach(var (at,inner,walked) in on.Rim){
            if(!shut && walked%dash>dash-gap)continue;
            if(hidden!=null && hidden(at))continue;
            OmenDot(at,shut?omenPale:omenAmber,1);
            if(shut)OmenDot(inner,omenAmber,.9f);
        }
    }
    readonly List<OmenGround> omenGrounds=new();
    /// <summary>The ground of a mark. The last few are kept.</summary>
    OmenGround Study(Omen mark)
    {
        for(int i=omenGrounds.Count-1;i>=0;i--)if(omenGrounds[i].Mark==mark)return omenGrounds[i];
        if(omenGrounds.Count>=24)omenGrounds.RemoveAt(0);
        var one=new OmenGround(mark);
        omenGrounds.Add(one);
        return one;
    }
    void OmenDot(V p,Color ink,float strength)=>Ink(p,ink,strength);
    void OmenDot(V p,string ink,float strength=1)=>Ink(p,Canvas.Ink(ink),strength);
    /// <summary>A dot of the material. It stays inside the rim.</summary>
    void OmenIn(OmenGround on,V p,string ink,float strength=1)
    {
        if(on.Clear(p))Ink(p,Canvas.Ink(ink),strength);
    }
    void OmenStroke(OmenGround on,V from,V to,string ink,float strength=1)
    {
        float far=V.Distance(from,to);
        for(float i=0;i<=far;i+=.8f)OmenIn(on,V.Lerp(from,to,far<.1f?0:i/far),ink,strength);
    }
    /// <summary>Darken the ground where the blow has already come, so the rim and the material stand out on every floor.</summary>
    /// <param name="grown">0 to 1 for a pixel of the ground: below ready it is filled.</param>
    void OmenShade(OmenGround on,string ink,float weak,float strong,float ready,Func<int,float> grown)
    {
        var tone=Canvas.Ink(ink);
        int left=Math.Max(on.Left,cx+View.Left),right=Math.Min(on.Left+on.Wide-1,cx+View.Right);
        for(int y=Math.Max(on.Top,cy+View.Top);y<=Math.Min(on.Top+on.High-1,cy+View.Bottom);y++)for(int x=left;x<=right;x++){
            int i=(y-on.Top)*on.Wide+x-on.Left;
            if(on.Depth[i]<=0)continue;
            // A dithered front, in the pixel style of the rest.
            float front=(ready-grown(i))*14+((x&1)*2+(y&1)*3&3)*.25f;
            frame.Tint(x-cx,y-cy,tone,front>1?strong:front>.5f?(weak+strong)/2:weak);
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
