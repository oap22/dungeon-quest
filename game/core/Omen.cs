using Godot;
using System;
using System.Collections.Generic;
using V=System.Numerics.Vector2;

/// <summary>What a warning on the ground is made of. Each foe uses its own material.</summary>
internal enum Matter
{
    Thread,Suckers,Ink,Beak,Wheat,Frost,
    Gouge,Stone,Night,Stars,Rime,Glyphs,Ice,Wax,Paper,Iron,Sea,Thorns,Steel,Gold,Glass,Sand,Gnaw,Mud,Earth,Straw,Shadow
}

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

/// <summary>The numbers of one mark for each of its pixels. They stay the same while the mark stands still, so they are worked out once.</summary>
internal sealed class OmenGround
{
    /// <summary>The mark, or for ground of any other shape the simple mark that is most like it.</summary>
    internal readonly Omen Mark;
    /// <summary>What this ground is remembered by.</summary>
    internal readonly object Key;
    internal readonly int Left,Top,Wide,High;
    /// <summary>Pixels to the edge, and how far along the blow, for each pixel.</summary>
    internal readonly float[] Depth,Along;
    float[] turn,cross,sweep;
    /// <summary>The dark line under the rim.</summary>
    internal readonly (int X,int Y,float Strength)[] Dark;
    /// <summary>The rim itself, with the pixel inside it and the way walked, for the dashes.</summary>
    internal readonly (V At,V Inner,float Walked)[] Rim;

    internal OmenGround(Omen mark)
    {
        Mark=mark;Key=mark;
        var (left,top,right,bottom)=mark.Box;
        Left=left;Top=top;Wide=right-left+1;High=bottom-top+1;
        Depth=new float[Wide*High];Along=new float[Wide*High];
        if(mark.Shape==Omen.Form.Band)
            // A band is level, so each column has one Along and each row has one Depth.
            for(int x=0;x<Wide;x++){
                float along=mark.Along(Pixel(x));
                for(int y=0;y<High;y++){Along[y*Wide+x]=along;Depth[y*Wide+x]=along is <0 or >1?-9:mark.Wide-MathF.Abs(top+y-mark.At.Y);}
            }
        else for(int i=0;i<Depth.Length;i++){
            var p=Pixel(i);
            Depth[i]=mark.Depth(p);
            if(Depth[i]>0)Along[i]=mark.Along(p);
        }
        Dark=Under(mark.Edge(1));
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
    /// <summary>Ground of any shape. The rule that hurts says which places belong to it, so the picture can't be wrong.</summary>
    /// <param name="key">Two marks with the same key are the same ground.</param>
    /// <param name="like">A simple mark that lies in the same way. The material follows it.</param>
    /// <param name="box">Left, top, right, bottom. There is no rim where the ground runs into the side of the box, because a wall is there.</param>
    /// <param name="along">0 where the blow starts, 1 where it ends. Left out, it comes from the simple mark.</param>
    internal OmenGround(object key,Omen like,(int Left,int Top,int Right,int Bottom) box,Func<V,bool> holds,Func<V,float> along=null)
    {
        Mark=like;Key=key;
        Left=box.Left;Top=box.Top;Wide=Math.Max(1,box.Right-box.Left+1);High=Math.Max(1,box.Bottom-box.Top+1);
        float[] depth=Depth=new float[Wide*High],way=Along=new float[Wide*High];
        System.Threading.Tasks.Parallel.For(0,High,y=>{
            for(int i=y*Wide;i<(y+1)*Wide;i++){
                var p=Pixel(i);
                if(!holds(p)){depth[i]=-9;continue;}
                depth[i]=999;way[i]=Math.Clamp(along==null?like.Along(p):along(p),0,1);
            }
        });
        var edge=new List<int>();
        for(int i=0;i<depth.Length;i++){
            if(depth[i]<0)continue;
            int x=i%Wide,y=i/Wide;
            if(x>0 && depth[i-1]<0 || x<Wide-1 && depth[i+1]<0 || y>0 && depth[i-Wide]<0 || y<High-1 && depth[i+Wide]<0){edge.Add(i);depth[i]=.5f;}
        }
        // Two walks over the ground give every pixel its way to the edge.
        const float slant=1.41f;
        for(int y=0;y<High;y++)for(int x=0;x<Wide;x++)Nearer(x,y,-1);
        for(int y=High-1;y>=0;y--)for(int x=Wide-1;x>=0;x--)Nearer(x,y,1);
        void Nearer(int x,int y,int d)
        {
            int i=y*Wide+x;
            if(depth[i]<1)return;
            float best=depth[i];
            if(x+d>=0 && x+d<Wide)best=Look(i+d,1,best);
            if(y+d>=0 && y+d<High){
                best=Look(i+d*Wide,1,best);
                if(x>0)best=Look(i+d*Wide-1,slant,best);
                if(x<Wide-1)best=Look(i+d*Wide+1,slant,best);
            }
            depth[i]=best;
        }
        float Look(int i,float step,float best)=>depth[i]>0 && depth[i]+step<best?depth[i]+step:best;
        var around=new List<V>();
        foreach(int i in edge)around.Add(Pixel(i));
        Dark=Under(System.Linq.Enumerable.Select(around,p=>(p,p)));
        Rim=Walk(edge);
    }
    /// <summary>Follow the edge pixel by pixel, so that the dashes run around it.</summary>
    (V,V,float)[] Walk(List<int> edge)
    {
        // -1: this pixel waits for the walk. -2: it is not at the edge.
        var walked=new float[Wide*High];
        Array.Fill(walked,-2);
        foreach(int i in edge)walked[i]=-1;
        var rim=new List<(V,V,float)>();
        (int X,int Y)[] ways={(1,0),(0,1),(-1,0),(0,-1),(1,1),(-1,1),(-1,-1),(1,-1)};
        int Beside(int i,int k){int x=i%Wide+ways[k].X,y=i/Wide+ways[k].Y;return x<0 || y<0 || x>=Wide || y>=High?-1:y*Wide+x;}
        foreach(int first in edge){
            if(walked[first]>=0)continue;
            // A pixel that the walk passed by goes on from its neighbour.
            float far=0;
            for(int k=0;k<8;k++)if(Beside(first,k) is >=0 and var to && walked[to]>=0){far=walked[to];break;}
            for(int at=first;at>=0;){
                walked[at]=far;
                V inward=default;int next=-1;
                for(int k=7;k>=0;k--){
                    int to=Beside(at,k);
                    if(to<0)continue;
                    if(Depth[to]>1)inward+=new V(ways[k].X,ways[k].Y);
                    if(walked[to]==-1){next=to;far=walked[at]+(k<4?1:1.41f);}
                }
                var p=Pixel(at);
                rim.Add((p,inward==default?p:p+V.Normalize(inward),walked[at]));
                at=next;
            }
        }
        return rim.ToArray();
    }
    /// <summary>Every step of the edge darkens nine pixels. Here each pixel keeps the sum.</summary>
    (int,int,float)[] Under(IEnumerable<(V At,V In)> edge)
    {
        var light=new float[Wide*High];
        Array.Fill(light,1);
        foreach(var (at,_) in edge)for(int v=-1;v<=1;v++)for(int u=-1;u<=1;u++){
            int x=(int)MathF.Round(at.X+u)-Left,y=(int)MathF.Round(at.Y+v)-Top;
            if(x>=0 && y>=0 && x<Wide && y<High)light[y*Wide+x]*=.66f;
        }
        var under=new List<(int,int,float)>();
        for(int i=0;i<light.Length;i++)if(light[i]<1)under.Add((Left+i%Wide,Top+i/Wide,1-light[i]));
        return under.ToArray();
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
    /// <summary>For each pixel, the pixels to the side of a line, or the pixels from the middle of a ring.</summary>
    internal float[] Cross
    {
        get{
            if(cross!=null)return cross;
            cross=new float[Depth.Length];
            bool line=Mark.Shape is Omen.Form.Line or Omen.Form.Band;
            for(int i=0;i<cross.Length;i++){
                if(Depth[i]<=0)continue;
                var gap=Pixel(i)-Mark.At;
                cross[i]=line?gap.Y*Mark.Way.X-gap.X*Mark.Way.Y:new V(gap.X,gap.Y/Mark.Flat).Length();
            }
            return cross;
        }
    }
    /// <summary>The way that a blade goes, from 0 to 1: along a line, and from one side to the other in an arc.</summary>
    internal float[] Sweep
    {
        get{
            if(sweep!=null)return sweep;
            if(Mark.Shape!=Omen.Form.Arc)return sweep=Mark.Shape==Omen.Form.Spot?Array.ConvertAll(Turn,a=>(a/MathF.PI+1)/2):Along;
            return sweep=Array.ConvertAll(Turn,a=>(a/Mark.Wide+1)/2);
        }
    }
    /// <summary>Places that lie loosely over the ground. They belong to the floor, so they stay where they are while the mark moves.</summary>
    internal IEnumerable<(V At,int I,int Id)> Loose(int step,float clear=2)
    {
        for(int b=(int)MathF.Floor(Top/(float)step);b*step<Top+High;b++)for(int a=(int)MathF.Floor(Left/(float)step);a*step<Left+Wide;a++){
            int id=a*131+b*7919+step;
            int x=(int)((a+.15f+.7f*Room.Grain(id,1))*step)-Left,y=(int)((b+.15f+.7f*Room.Grain(id,2))*step)-Top;
            if(x<0 || y<0 || x>=Wide || y>=High || Depth[y*Wide+x]<clear)continue;
            yield return (new(x+Left,y+Top),y*Wide+x,id);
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
    static readonly Color omenAmber=Canvas.Ink("ffb347"),omenPale=Canvas.Ink("fff6d0"),omenDark=Canvas.Ink("0e0a12"),omenFalse=Canvas.Ink("9aa4b8");
    /// <summary>When the rim closes, if the foe has no moment of its own.</summary>
    const float OmenCloses=.75f;

    /// <summary>Draw the ground of a blow that is on its way.</summary>
    /// <param name="ready">0 when the warning starts, 1 when the blow lands.</param>
    /// <param name="closes">The part of the warning after which the rim is closed.</param>
    void Foretell(Omen mark,Matter matter,float ready,float closes=OmenCloses)=>Foretell(Study(mark),matter,ready,closes);
    void Foretell(OmenGround on,Matter matter,float ready,float closes=OmenCloses)
    {
        ready=Math.Clamp(ready,0,1);
        var mark=on.Mark;
        switch(matter){
            case Matter.Thread:ThreadFill(mark,ready);break;
            case Matter.Suckers:SuckerFill(mark,ready);break;
            case Matter.Ink:InkFill(mark,ready);break;
            case Matter.Beak:BeakFill(mark,ready);break;
            case Matter.Wheat:WheatFill(mark,ready,1);break;
            case Matter.Frost:FrostFill(mark,ready);break;
            default:OmenFill(on,matter,ready);break;
        }
        OmenRim(on,ready/closes);
    }
    void OmenRim(Omen mark,float closed)=>OmenRim(Study(mark),closed);
    /// <summary>The rim that all warnings share.</summary>
    /// <param name="closed">0 is open dashes. From 1 on it is closed.</param>
    /// <param name="feint">A blow that will not land. Its rim stays pale and thin.</param>
    void OmenRim(OmenGround on,float closed,bool feint=false)
    {
        bool shut=closed>=1;
        const int dash=14;
        float gap=7*(1-Math.Clamp(closed,0,1));
        // The dark line first, so that no part of it covers the light one.
        foreach(var (x,y,strength) in on.Dark)frame.Tint(x-cx,y-cy,omenDark,strength);
        foreach(var (at,inner,walked) in on.Rim){
            if(!shut && walked%dash>dash-gap)continue;
            OmenDot(at,feint?omenFalse:shut?omenPale:omenAmber,feint?.8f:1);
            if(shut)OmenDot(inner,omenAmber,.9f);
        }
    }
    readonly List<OmenGround> omenGrounds=new();
    /// <summary>The ground of a mark. The last few are kept.</summary>
    OmenGround Study(Omen mark)
    {
        for(int i=omenGrounds.Count-1;i>=0;i--)if(omenGrounds[i].Key is Omen known && known==mark)return omenGrounds[i];
        if(omenGrounds.Count>=24)omenGrounds.RemoveAt(0);
        var one=new OmenGround(mark);
        omenGrounds.Add(one);
        return one;
    }
    /// <summary>The ground of any other shape. It is worked out only when the key is new.</summary>
    OmenGround Study(object key,Func<OmenGround> make)
    {
        for(int i=omenGrounds.Count-1;i>=0;i--)if(omenGrounds[i].Key.Equals(key))return omenGrounds[i];
        if(omenGrounds.Count>=24)omenGrounds.RemoveAt(0);
        var one=make();
        omenGrounds.Add(one);
        return one;
    }
    void OmenDot(V p,Color ink,float strength)=>Ink(p,ink,strength);
    void OmenDot(V p,string ink,float strength=1)=>Ink(p,Canvas.Ink(ink),strength);
    /// <summary>A dot of the material. It stays inside the rim.</summary>
    void OmenIn(OmenGround on,V p,string ink,float strength=1)
    {
        if(on.Clear(p))Ink(p,Canvas.Ink(ink),strength*omenThin);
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
    internal static float Grain(int a,int b=0)
    {
        uint h=(uint)a*374761393u+(uint)b*668265263u;
        h=(h^h>>13)*1274126177u;
        return ((h^h>>16)&0xffff)/65535f;
    }
}
