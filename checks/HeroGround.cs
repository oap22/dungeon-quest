using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.InteropServices;

// The two maps of the agent. Each blow is laid over the cells that it can reach, and only cells next to something solid ask the
// fight whether anyone can walk there. HeroChecks.Maps asks everything for every cell, and both must agree.

/// <summary>Marked ground of any fight in one form. It holds the shape of the rules and no copy of it.</summary>
internal readonly struct HeroMark
{
    enum Form : byte { Threat,Danger,Gaze,Path,Blow }
    readonly Form form;
    readonly object of;
    readonly Threat threat;
    readonly Vector2 from,way;
    readonly float wide;
    /// <summary>Seconds until it hurts. 0 hurts now.</summary>
    internal readonly float In;
    internal readonly bool Shield;
    internal HeroMark(in Threat one):this(){form=Form.Threat;threat=one;In=Math.Max(0,one.In);Shield=one.Shield;}
    internal HeroMark(Danger one):this(){form=Form.Danger;of=one;In=one.Landed?0:Math.Max(0,one.Left);}
    /// <summary>The eye of the Colossus burns without a mark of its own.</summary>
    internal HeroMark(IronColossus one):this(){form=Form.Gaze;of=one;In=.5f;}
    /// <summary>All ground within so many pixels of a straight walk.</summary>
    internal HeroMark(Vector2 from,Vector2 way,float wide,float soon):this(){form=Form.Path;this.from=from;this.way=way;this.wide=wide;In=Math.Max(0,soon);}
    internal HeroMark(Blow one):this(){form=Form.Blow;of=one;In=Math.Max(0,one.Warn-one.Time);Shield=!one.Grab;}

    internal bool Covers(Vector2 p)
    {
        switch(form){
            case Form.Threat:return threat.Fight.Covers(threat,p);
            case Form.Danger:return ((Danger)of).Holds(p);
            case Form.Blow:return ((Blow)of).Covers(p);
            case Form.Path:
                float long2=way.LengthSquared(),part=long2<1?0:Math.Clamp(Vector2.Dot(p-from,way)/long2,0,1);
                return Vector2.Distance(p,from+way*part)<wide;
            default:
                var eye=(IronColossus)of;
                if(!eye.Threat(p,0))return false;
                foreach(var b in eye.Blows)if(b.Holds(p))return false;
                return true;
        }
    }

    /// <summary>Lays its shape over the map. The sizes here only have to be right to a hundredth of a pixel: a cell at the rim asks the rule.</summary>
    internal void Lay(in Sheet map)
    {
        switch(form){
            case Form.Danger:
                var d=(Danger)of;
                if(d.Shape==Danger.Form.Lane)Whole(map,new Strip(d.At,d.To-d.At,d.Size),d);
                else if(d.Shape==Danger.Form.Disc)Whole(map,new Oval(d.At,d.Size,d.Size),d);
                else Whole(map,new Cone(d.At,new(MathF.Cos(d.Angle),MathF.Sin(d.Angle)),d.Size,d.Half>=MathF.PI?-1:MathF.Cos(d.Half),1),d);
                return;
            // Where a blow marks the ground, the eye adds nothing.
            case Form.Gaze:
                var eye=(IronColossus)of;
                if(eye.Burns)map.Lay(this,new Oval(eye.Eye,IronColossus.BurnSize+26,IronColossus.BurnSize+26),false);
                return;
            case Form.Path:map.Lay(this,new Strip(from,way.LengthSquared()<1?default:way,wide));return;
            case Form.Blow:
                var one=(Blow)of;
                switch(one.Kind){
                    case global::Blow.Form.Lane:map.Lay(this,new Beam(one.From,one.Aim,-8,one.Length,one.Low,one.High,false));return;
                    case global::Blow.Form.Disc:map.Lay(this,new Oval(one.At,one.Radius,one.Radius));return;
                    case global::Blow.Form.Ring:map.Lay(this,new Beyond(one.At,one.Radius));return;
                    case global::Blow.Form.Cross:
                        map.Lay(this,new Upright(one.At.X-global::Blow.CrossWidth,one.At.X+global::Blow.CrossWidth));map.Lay(this,new Level(one.At.Y,global::Blow.CrossWidth));
                        return;
                    case global::Blow.Form.Reach:map.Lay(this,new Strip(one.Hand.From,one.Hand.To-one.Hand.From,LongReach.HalfWidth));return;
                }
                break;
            case Form.Threat:
                switch(threat.Fight){
                    case Sanctuary room:
                        if(threat.Kind==0){if(threat.Of is LongReach r)map.Lay(this,new Strip(r.Palm,r.To-r.Palm,LongReach.HalfWidth+2));return;}
                        if(threat.Kind==1){map.Lay(this,room.Way>0?new Upright(threat.A.X-2,threat.A.Y+2):new Upright(threat.A.Y-2,threat.A.X+2));return;}
                        map.Lay(this,new Oval(threat.A,threat.C+2,(threat.C+2)*Sanctuary.Shade.Flat));return;
                    case HollowTrial:
                        if(threat.Kind==0)map.Lay(this,new Oval(threat.A,HollowSeam.Reach,HollowSeam.Reach*.6f));
                        else if(threat.Kind==1)map.Lay(this,new Level(threat.A.X,threat.A.Y));
                        else if(threat.Kind==2)map.Lay(this,new Oval(((HollowTrial.Chip)threat.Key).At,HollowTrial.ChipRadius,HollowTrial.ChipRadius*.6f));
                        else map.Lay(this,new Cone(threat.A,threat.B,threat.C,threat.D,0));
                        return;
                    case HeartTrial heart:
                        if(threat.Kind==0){var fall=(HeartTrial.Fall)threat.Key;map.Lay(this,new Oval(fall.At,fall.Wide,fall.Deep));return;}
                        if(threat.Kind==1 && heart.From!=heart.To){map.Lay(this,new Strip(heart.From,heart.To-heart.From,HeartRing.Body+3));return;}
                        if(threat.Kind==3){map.Lay(this,new Oval(heart.Mouth,HeartTrial.GulpWide,HeartTrial.GulpDeep));return;}
                        break;
                    case LakeTrial:
                        if(threat.Kind==0){map.Lay(this,new Oval(((LakeTrial.Blow)threat.Key).At,LakeIce.Reach,LakeIce.Reach*.7f));return;}
                        if(threat.Kind==1){
                            var path=((LakeTrial.Line)threat.Key).Path;
                            for(int i=1;i<path.Length;i++)if(path[i]!=path[i-1])map.Lay(this,new Strip(path[i-1],path[i]-path[i-1],LakeTrial.LineWide));
                            return;
                        }
                        if(threat.Kind==2){map.Lay(this,new Oval(((LakeTrial.Step)threat.Key).At,LakeTrial.StepWide,LakeTrial.StepWide*.7f));return;}
                        break;
                    case TombTrial tomb:
                        if(threat.Kind>=4){map.Lay(this,new Oval(tomb.Court[threat.Kind-4].At,TombTrial.DeadReach,TombTrial.DeadReach));return;}
                        var cut=(TombTrial.Mark)threat.Key;
                        if(threat.Kind==0){map.Lay(this,new Ring(cut.From,cut.Size,TombTrial.Band));return;}
                        if(threat.Kind==2){map.Lay(this,new Strip(cut.From,cut.To-cut.From,TombTrial.StepWide,1));return;}
                        if(threat.Kind==3){map.Lay(this,new Beyond(TombDoors.Feet[cut.Out],TombDoors.Safe));return;}
                        break;
                    case DeepTrial:
                        if(threat.Kind==4){map.Lay(this,new Beyond(threat.A,DeepTrial.Slip));return;}
                        var mark=(DeepTrial.Mark)threat.Key;
                        if(threat.Kind==1)map.Lay(this,new Level(mark.At.Y,DeepArms.Sweep));
                        else map.Lay(this,threat.Kind switch{0=>new Oval(mark.At,DeepArms.Press,DeepArms.Press),2=>new(mark.At,mark.Size,mark.Size*.7f),_=>new(mark.At,DeepArms.Beak,DeepArms.Beak*.8f)});
                        return;
                    case DinnerTrial:
                        var stroke=(DinnerTrial.Mark)threat.Key;
                        if(stroke.Long<=0)map.Lay(this,new Cone(stroke.From,stroke.Way,stroke.Wide,stroke.Cosine,18));
                        else map.Lay(this,new Beam(stroke.From,stroke.Way,-10,stroke.Long+12,-stroke.Wide,stroke.Wide));
                        return;
                    case MemoryTrial:
                        var blow=(MemoryTrial.Mark)threat.Key;
                        const float flat=MemoryTrial.Flat;
                        switch(blow.Kind){
                            case MemoryTrial.What.Blow:map.Lay(this,new Oval(blow.At,MemoryRoom.Blow,MemoryRoom.Blow*flat));return;
                            case MemoryTrial.What.Chair:map.Lay(this,new Oval(blow.At,MemoryRoom.Chair,MemoryRoom.Chair*flat));return;
                            case MemoryTrial.What.Fall:map.Lay(this,new Oval(blow.At,MemoryTrial.FallWide,MemoryTrial.FallWide*flat));return;
                            case MemoryTrial.What.Step:map.Lay(this,new Beam(blow.At,blow.Way,-8,blow.Long+10,-MemoryTrial.StepWide,MemoryTrial.StepWide));return;
                            case MemoryTrial.What.Beam:map.Lay(this,new Beam(blow.At,blow.Way,0,9999,-MemoryRoom.Beam,MemoryRoom.Beam,false));return;
                            case MemoryTrial.What.Crash:map.Lay(this,new Upright(Arena.Right-MemoryTrial.CrashWide,9999));return;
                        }
                        break;
                }
                break;
        }
        // Any other shape asks for every cell.
        map.Lay(this,new Upright(-9999,9999),false);
    }
    void Whole<T>(in Sheet map,in T shape,Danger one) where T:struct,IShape
    {
        if(one.Hollow>0)map.Lay(this,new Hollow<T>(shape,one.At,one.Hollow));else map.Lay(this,shape);
    }
}

/// <summary>A shape on the floor, asked for a row of places at once.</summary>
internal interface IShape
{
    /// <summary>A box around it.</summary>
    (Vector2 Low,Vector2 High) Box {get;}
    /// <summary>About how many pixels each place lies outside. Below 0 it lies inside. Only the sign and the places near 0 count.</summary>
    Vector<float> Off(Vector<float> x,Vector<float> y);
}
internal readonly struct Oval(Vector2 at,float wide,float deep):IShape
{
    public (Vector2,Vector2) Box=>(at-new Vector2(wide,deep),at+new Vector2(wide,deep));
    public Vector<float> Off(Vector<float> x,Vector<float> y)
    {
        x-=new Vector<float>(at.X);y=(y-new Vector<float>(at.Y))*(wide/deep);
        return Vector.SquareRoot(x*x+y*y)-new Vector<float>(wide);
    }
}
/// <summary>All that is farther away than this.</summary>
internal readonly struct Beyond(Vector2 at,float size):IShape
{
    public (Vector2,Vector2) Box=>(new(-9999),new(9999));
    public Vector<float> Off(Vector<float> x,Vector<float> y)
    {
        x-=new Vector<float>(at.X);y-=new Vector<float>(at.Y);
        return new Vector<float>(size)-Vector.SquareRoot(x*x+y*y);
    }
}
internal readonly struct Ring(Vector2 at,float size,float band):IShape
{
    public (Vector2,Vector2) Box=>(at-new Vector2(size+band),at+new Vector2(size+band));
    public Vector<float> Off(Vector<float> x,Vector<float> y)
    {
        x-=new Vector<float>(at.X);y-=new Vector<float>(at.Y);
        return Vector.Abs(Vector.SquareRoot(x*x+y*y)-new Vector<float>(size))-new Vector<float>(band);
    }
}
/// <summary>All that is this close to a straight walk.</summary>
/// <param name="least">The rule divides by at least this much.</param>
internal readonly struct Strip(Vector2 from,Vector2 way,float wide,float least=.01f):IShape
{
    public (Vector2,Vector2) Box=>(Vector2.Min(from,from+way)-new Vector2(wide),Vector2.Max(from,from+way)+new Vector2(wide));
    public Vector<float> Off(Vector<float> x,Vector<float> y)
    {
        Vector<float> wayX=new(way.X),wayY=new(way.Y);
        x-=new Vector<float>(from.X);y-=new Vector<float>(from.Y);
        var t=Vector.Min(Vector.Max((x*wayX+y*wayY)*(1/Math.Max(least,way.LengthSquared())),Vector<float>.Zero),Vector<float>.One);
        x-=wayX*t;y-=wayY*t;
        return Vector.SquareRoot(x*x+y*y)-new Vector<float>(wide);
    }
}
internal readonly struct Level(float middle,float half):IShape
{
    public (Vector2,Vector2) Box=>(new(-9999,middle-half),new(9999,middle+half));
    public Vector<float> Off(Vector<float> x,Vector<float> y)=>Vector.Abs(y-new Vector<float>(middle))-new Vector<float>(half);
}
internal readonly struct Upright(float low,float high):IShape
{
    public (Vector2,Vector2) Box=>(new(low,-9999),new(high,9999));
    public Vector<float> Off(Vector<float> x,Vector<float> y)=>Vector.Max(new Vector<float>(low)-x,x-new Vector<float>(high));
}
/// <summary>A straight piece of ground, measured along a direction and across it.</summary>
/// <param name="known">False if it is too long for a box, or if the direction may have any length.</param>
internal readonly struct Beam(Vector2 from,Vector2 way,float first,float last,float low,float high,bool known=true):IShape
{
    public (Vector2,Vector2) Box
    {
        get {
            if(!known)return (new(-9999),new(9999));
            Vector2 a=from+way*first,b=from+way*last;
            var wide=new Vector2(Math.Max(-low,high));
            return (Vector2.Min(a,b)-wide,Vector2.Max(a,b)+wide);
        }
    }
    public Vector<float> Off(Vector<float> x,Vector<float> y)
    {
        Vector<float> wayX=new(way.X),wayY=new(way.Y);
        x-=new Vector<float>(from.X);y-=new Vector<float>(from.Y);
        Vector<float> along=x*wayX+y*wayY,across=y*wayX-x*wayY;
        return Vector.Max(Vector.Max(new Vector<float>(first)-along,along-new Vector<float>(last)),Vector.Max(new Vector<float>(low)-across,across-new Vector<float>(high)));
    }
}
/// <param name="cosine">Of the half opening.</param>
/// <param name="core">Nearer than this every direction counts.</param>
internal readonly struct Cone(Vector2 at,Vector2 way,float size,float cosine,float core):IShape
{
    public (Vector2,Vector2) Box=>(at-new Vector2(size),at+new Vector2(size));
    public Vector<float> Off(Vector<float> x,Vector<float> y)
    {
        x-=new Vector<float>(at.X);y-=new Vector<float>(at.Y);
        var far=Vector.SquareRoot(x*x+y*y);
        var aside=far*cosine-(x*way.X+y*way.Y);
        return Vector.Max(far-new Vector<float>(size),Vector.Min(aside,far-new Vector<float>(core)));
    }
}
/// <summary>A shape with a safe middle.</summary>
internal readonly struct Hollow<T>(T whole,Vector2 at,float size):IShape where T:struct,IShape
{
    public (Vector2,Vector2) Box=>whole.Box;
    public Vector<float> Off(Vector<float> x,Vector<float> y)=>Vector.Max(whole.Off(x,y),new Beyond(at,size).Off(x,y));
}

/// <summary>A map that is being filled. Its rows are a little longer than those of the agent, so that whole vectors fit.</summary>
internal ref struct Sheet
{
    const int Side=HeroSight.Side,Half=Side/2;
    static readonly int Wide=Vector<float>.Count;
    internal static readonly int Long=(Side+Wide-1)/Wide*Wide;
    readonly Vector2 feet;
    readonly Span<float> xs,cells;
    /// <summary>How full the shape is that is laid now.</summary>
    internal float Soon;
    /// <param name="cells">Empty rows.</param>
    internal Sheet(Vector2 feet,Span<float> xs,Span<float> cells)
    {
        this.feet=feet;this.xs=xs;this.cells=cells;
        for(int c=0;c<Long;c++)xs[c]=feet.X+(c-Half)*HeroSight.Cell;
    }
    /// <summary>A bit in each row for each cell that the shape may cover.</summary>
    internal static void Near<T>(in T shape,ReadOnlySpan<float> xs,ReadOnlySpan<float> ys,Span<uint> rows) where T:struct,IShape
    {
        Span<float> wide=stackalloc float[Long],off=stackalloc float[Long];
        wide.Fill(float.NaN);xs.CopyTo(wide);
        for(int r=0;r<ys.Length;r++){
            var y=new Vector<float>(ys[r]);
            for(int c=0;c<Long;c+=Wide)shape.Off(new Vector<float>(wide[c..]),y).CopyTo(off[c..]);
            for(int c=0;c<xs.Length;c++)if(off[c]<Rim)rows[r]|=1u<<c;
        }
    }
    /// <summary>Raises each cell that the shape covers. A cell closer to the rim than this many pixels asks the rule itself.</summary>
    const float Rim=.02f;
    /// <param name="whole">False if the shape is only larger than the mark. Then every cell in it asks.</param>
    internal readonly void Lay<T>(in HeroMark mark,in T shape,bool whole=true) where T:struct,IShape
    {
        var (low,high)=shape.Box;
        var (left,right)=HeroGround.Between(feet.X,low.X-1,high.X+1);
        var (top,bottom)=HeroGround.Between(feet.Y,low.Y-1,high.Y+1);
        if(right<left)return;
        Vector<float> soon=new(Soon),near=new(Rim),sure=new(whole?-Rim:float.NegativeInfinity);
        for(int r=top;r<=bottom;r++){
            float y=feet.Y+(r-Half)*HeroSight.Cell;
            for(int c=left/Wide*Wide;c<=right;c+=Wide){
                var off=shape.Off(new Vector<float>(xs[c..]),new Vector<float>(y));
                if(!Vector.LessThanAny(off,near))continue;
                var to=cells.Slice(r*Long+c,Wide);
                var old=new Vector<float>(to);
                var hit=Vector.LessThan(off,sure);
                Vector.ConditionalSelect(hit,Vector.Max(old,soon),old).CopyTo(to);
                var ask=Vector.AndNot(Vector.LessThan(off,near),hit)&Vector.LessThan(old,soon);
                if(Vector.EqualsAll(ask,Vector<int>.Zero))continue;
                for(int i=0;i<Wide && c+i<Side;i++)if(ask[i]!=0 && mark.Covers(new(xs[c+i],y)))to[i]=Soon;
            }
        }
    }
}

/// <summary>The cells around the feet, and how to fill the two maps.</summary>
internal static class HeroGround
{
    const int Side=HeroSight.Side,Half=Side/2;
    const uint Whole=(1u<<Side)-1;

    /// <summary>The cells of one axis that lie between two numbers, first and last. None if last is less.</summary>
    internal static (int First,int Last) Between(float feet,float low,float high)=>
        (Math.Max(0,(int)MathF.Ceiling(Math.Clamp((low-feet)/HeroSight.Cell,-99,99)-.01f)+Half),Math.Min(Side-1,(int)MathF.Floor(Math.Clamp((high-feet)/HeroSight.Cell,-99,99)+.01f)+Half));
    static uint Bits((int First,int Last) cells)=>cells.Last<cells.First?0:(2u<<cells.Last)-(1u<<cells.First);

    /// <summary>How soon a blow lands on each cell. A cell with two blows shows the first one, which is the fullest shape.</summary>
    internal static void Blows(ReadOnlySpan<HeroMark> marks,Vector2 feet,Span<float> blow)
    {
        Span<float> cells=stackalloc float[Side*Sheet.Long];
        cells.Clear();
        var map=new Sheet(feet,stackalloc float[Sheet.Long],cells);
        foreach(ref readonly var m in marks){map.Soon=HeroSight.Soon(m.In);m.Lay(map);}
        for(int r=0;r<Side;r++)cells.Slice(r*Sheet.Long,Side).CopyTo(blow[(r*Side)..]);
    }

    static readonly int[] places=Array.ConvertAll(System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Range(0,Sheet.Long)),c=>1<<c);
    /// <summary>Writes 1 for each cell of these rows that is marked, and empties it in the other map.</summary>
    internal static void Fill(ReadOnlySpan<uint> rows,Span<float> wall,Span<float> blow)
    {
        int wide=Vector<float>.Count;
        for(int r=0;r<Side;r++){
            uint row=rows[r];
            if(row==0)continue;
            var bits=new Vector<int>((int)row);
            int c=0;
            for(;c+wide<=Side;c+=wide){
                var place=new Vector<int>(places,c);
                var shut=Vector.Equals(bits&place,place);
                Vector.ConditionalSelect(shut,Vector<float>.One,Vector<float>.Zero).CopyTo(wall.Slice(r*Side+c,wide));
                var to=blow.Slice(r*Side+c,wide);
                Vector.ConditionalSelect(shut,Vector<float>.Zero,new Vector<float>(to)).CopyTo(to);
            }
            for(;c<Side;c++)if((row>>c&1)!=0){wall[r*Side+c]=1;blow[r*Side+c]=0;}
        }
    }

    /// <summary>The cells near something solid. They ask the fight. Everywhere else a wall is only the edge of the floor.</summary>
    /// <remarks>Whoever is pushed ends at the rim of a solid thing, or on the edge of the floor. So a cell off the floor and away from every rim is shut,
    /// and a cell on the floor that nothing touches is free.</remarks>
    readonly ref struct Solids
    {
        readonly Vector2 feet;
        readonly Span<uint> ask;
        internal Solids(Vector2 feet,Span<uint> ask){this.feet=feet;this.ask=ask;}
        // The push ends a hundredth past the rim, and half a pixel does not count as a push.
        const float More=1.5f;
        /// <summary>An oval.</summary>
        internal void Near(Vector2 at,Vector2 half)=>Oval(at,half+new Vector2(More),ask,true);
        internal void Oval(Vector2 at,Vector2 half,Span<uint> rows,bool add)
        {
            var (top,bottom)=Between(feet.Y,at.Y-half.Y,at.Y+half.Y);
            for(int r=top;r<=bottom;r++){
                float up=(feet.Y+(r-Half)*HeroSight.Cell-at.Y)/half.Y,wide=half.X*MathF.Sqrt(Math.Max(0,1-up*up));
                uint cells=Bits(Between(feet.X,at.X-wide,at.X+wide));
                if(add)rows[r]|=cells;else rows[r]&=~cells;
            }
        }
        internal void Box(Vector2 low,Vector2 high)=>Box(feet,low,high,ask);
        internal static void Box(Vector2 feet,Vector2 low,Vector2 high,Span<uint> rows)
        {
            var (top,bottom)=Between(feet.Y,low.Y,high.Y);
            uint cells=Bits(Between(feet.X,low.X,high.X));
            for(int r=top;r<=bottom;r++)rows[r]|=cells;
        }
    }

    /// <summary>The cells where nobody can walk, one bit each.</summary>
    internal static void Walls(Visit v,Vector2 feet,Span<uint> shut)
    {
        shut.Clear();
        if(v.Hero.Fight is not {} battle)return;
        Span<float> xs=stackalloc float[Side],ys=stackalloc float[Side];
        for(int c=0;c<Side;c++){xs[c]=feet.X+(c-Half)*HeroSight.Cell;ys[c]=feet.Y+(c-Half)*HeroSight.Cell;}
        Span<uint> ask=stackalloc uint[Side];
        ask.Clear();
        var solids=new Solids(feet,ask);
        // The floor, and the box that nobody is ever pushed out of.
        Vector2 low=new(Arena.Left,Arena.Top),high=new(Arena.Right,Arena.Bottom),least=low,most=high;
        bool known=true;
        // Where a long body lies, and whether it pushes everybody off that place for sure.
        Span<uint> body=stackalloc uint[Side];
        body.Clear();
        bool lies=false,pushes=false;
        // Cells deep in here are shut for sure.
        Span<uint> deep=stackalloc uint[Side];
        deep.Clear();
        if(v.Boss is Sanctuary room){
            low=Encounter.Inside(new(-999));high=Encounter.Inside(new(999));
            // His coat is close to the wall, and it may push past the edge.
            least=low-new Vector2(9);most=high+new Vector2(9);
            foreach(var pillar in Sanctuary.Pillars)solids.Near(pillar,new(16));
            Vector2 west=Sanctuary.Flank(new(-999)),east=Sanctuary.Flank(new(999));
            solids.Box(west-new Vector2(6),east+new Vector2(6));
            // Whoever stands closer to him than this is pushed for more than half a pixel, unless he is gone.
            const float push=4.2f;
            if(room.Phase is not (Sanctuary.Move.Release or Sanctuary.Move.Quiet)){
                float north=Math.Max(low.Y,west.Y),south=Math.Min(high.Y,east.Y);
                Solids.Box(feet,new(west.X-push,north),new(east.X+push,south),deep);
                Solids.Box(feet,new(west.X,Math.Max(low.Y,west.Y-push)),new(east.X,Math.Min(high.Y,east.Y+push)),deep);
                foreach(var pillar in Sanctuary.Pillars)solids.Oval(pillar,new(18),deep,false);
            }
        }else if(v.Deep is {Now:Below.Part.Walk}){low=least=new(60,60);high=most=new(420,820);}
        else if(battle.Boundary==null){low=Encounter.Inside(new(-999));high=Encounter.Inside(new(999));}
        else if(v.Deep!=null){
            // One round floor. Only its edge asks.
            var half=new Vector2(Below.FloorX,Below.FloorY);
            shut.Fill(Whole);
            // Even where the oval is narrowest, half a pixel is less than this much of it.
            solids.Oval(Below.Middle,half*1.006f,shut,false);
            solids.Oval(Below.Middle,half*1.006f,ask,true);
            solids.Oval(Below.Middle,half*.998f,ask,false);
            for(int r=0;r<Side;r++)for(uint left=ask[r];left!=0;left&=left-1){
                int c=BitOperations.TrailingZeroCount(left);
                var p=new Vector2(xs[c],ys[r]);
                if(Vector2.DistanceSquared(Below.Round(p),p)>.25f)shut[r]|=1u<<c;
            }
            return;
        }else if(v.Chamber!=null){
            var standing=v.Standing;
            switch(v.Challenge){
                case Bout bout:
                    low.Y=Math.Max(low.Y,bout.Shore);
                    var blocks=bout.Blocks;
                    for(int i=0;i<blocks.Length;i++)solids.Near(blocks[i].At,blocks[i].Half);
                    if(bout.Bulk is {} bulk)solids.Near(bulk.At,bulk.Half);
                    break;
                case DinnerTrial:
                    low.Y=SetTables.WallFoot+3;
                    // A table stands at a side wall, and those in front also close the ground below them.
                    foreach(var (x,y,wide,tall) in SetTables.Tables){
                        Vector2 from=new(x<240?-99:x-7,y-3),to=new(x<240?x+wide+7:599,y>150?399:y+tall+14);
                        solids.Box(from,to);
                        if(standing.Count>0)continue;
                        from+=new Vector2(4);to-=new Vector2(4);
                        Solids.Box(feet,from,to,deep);
                    }
                    break;
                case HeartTrial heart:
                    foreach(var anvil in HeartRing.Anvils)solids.Near(anvil+new Vector2(0,2),new(21,15));
                    solids.Near(new(240,8),new(101));
                    // Where his body lies, it is solid too. When a side comes in, it may push back over the sky.
                    lies=heart.Lying;pushes=heart.Closing;
                    if(pushes)HeartRing.Holds(heart.Side,heart.Shut,xs,ys,body);
                    else if(lies)Sheet.Near(new Beam(heart.From,Vector2.Normalize(heart.To-heart.From),heart.Tail,heart.Head,-HeartRing.Body,HeartRing.Body),xs,ys,body);
                    if(!heart.Closing)solids.Oval(new(240,8),new(97),deep,true);
                    break;
                case HollowTrial:low.Y=82;solids.Near(HollowTrial.Trunk,new(44,16));break;
                case LakeTrial:low.Y=LakeIce.Shore+4;break;
                case TombTrial:low.Y=TombDoors.WallFoot+3;break;
                case MemoryTrial:low.Y=MemoryRoom.WallFoot+3;break;
                case DeepTrial or RiverTrial or OathTrial:break;
                case ThirdTrial third when third.HallName is not ("Grand Nave" or "Choir Balcony"):break;
                default:known=false;break;
            }
            foreach(ref readonly var solid in CollectionsMarshal.AsSpan(standing)){
                var half=new Vector2(solid.Wide,solid.Deep);
                if(solid.Square)solids.Box(solid.At-half-new Vector2(1.5f),solid.At+half+new Vector2(1.5f));else solids.Near(solid.At,half);
            }
        }else known=false;

        // The columns off the floor, and those that nobody is pushed to.
        uint out_=0,never=0;
        if(xs[0]<low.X || xs[Side-1]>high.X)for(int c=0;c<Side;c++){
            float x=xs[c],d=Math.Clamp(x,low.X,high.X)-x;
            if(d*d>.25f){out_|=1u<<c;if(x<least.X-.5f || x>most.X+.5f)never|=1u<<c;}
        }
        bool held=false;
        for(int r=0;r<Side;r++){
            float y=ys[r],d=Math.Clamp(y,low.Y,high.Y)-y;d*=d;
            uint row=out_;
            if(d>.25f)row=Whole;
            else if(d>0)for(int c=0;c<Side;c++){float aside=Math.Clamp(xs[c],low.X,high.X)-xs[c];if(aside*aside+d>.25f)row|=1u<<c;}
            uint left=known?y<least.Y-.5f || y>most.Y+.5f?0:ask[r]&~never:Whole;
            if(lies){
                uint on=0;
                if(d==0)for(int c=0;c<Side;c++)if(xs[c]>=low.X && xs[c]<=high.X)on|=1u<<c;
                // He pushes in long steps to the middle. Only close to it a step may lead back.
                if(pushes && MathF.Abs(y-172)>9)row|=body[r]&on&~left;
                left|=Whole&~row&(body[r]|~on);
            }
            row|=deep[r];
            left&=~deep[r];
            row&=~left;
            for(;left!=0;left&=left-1){
                if(!held){v.HoldFloor();held=true;}
                int c=BitOperations.TrailingZeroCount(left);
                var p=new Vector2(xs[c],y);
                if(Vector2.DistanceSquared(battle.Constrain(p),p)>.25f)row|=1u<<c;
            }
            shut[r]=row;
        }
        if(held)v.LetFloor();
    }
}
