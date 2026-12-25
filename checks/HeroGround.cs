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

    /// <summary>A box around all that it covers, or a larger one. Everything for a shape that is not known here.</summary>
    internal (Vector2 Low,Vector2 High) Box()
    {
        const float all=1e9f;
        // One pixel more leaves room for rounding.
        static (Vector2,Vector2) Round(Vector2 at,float x,float y)=>(at-new Vector2(x+1,y+1),at+new Vector2(x+1,y+1));
        static (Vector2,Vector2) Along(Vector2 a,Vector2 b,float wide)=>(Vector2.Min(a,b)-new Vector2(wide+1),Vector2.Max(a,b)+new Vector2(wide+1));
        static (Vector2,Vector2) Row(float y,float half)=>(new(-all,y-half-1),new(all,y+half+1));
        switch(form){
            case Form.Danger:
                var d=(Danger)of;
                return d.Shape==Danger.Form.Lane?Along(d.At,d.To,d.Size):Round(d.At,d.Size,d.Size);
            // Where a blow marks the ground, the eye adds nothing.
            case Form.Gaze:return Round(((IronColossus)of).Eye,IronColossus.BurnSize+26,IronColossus.BurnSize+26);
            case Form.Path:return Along(from,from+way,wide);
            case Form.Threat:
                switch(threat.Fight){
                    case HollowTrial:
                        if(threat.Kind==0)return Round(threat.A,HollowSeam.Reach,HollowSeam.Reach*.6f);
                        if(threat.Kind==1)return Row(threat.A.X,threat.A.Y);
                        if(threat.Kind==2)return Round(((HollowTrial.Chip)threat.Key).At,HollowTrial.ChipRadius,HollowTrial.ChipRadius*.6f);
                        return Round(threat.A,threat.C,threat.C);
                    case HeartTrial heart:
                        if(threat.Kind==0){var fall=(HeartTrial.Fall)threat.Key;return Round(fall.At,fall.Wide,fall.Deep);}
                        if(threat.Kind==1)return Along(heart.From,heart.To,HeartRing.Body+3);
                        if(threat.Kind==3)return Round(heart.Mouth,HeartTrial.GulpWide,HeartTrial.GulpDeep);
                        break;
                    case LakeTrial:
                        if(threat.Kind==0)return Round(((LakeTrial.Blow)threat.Key).At,LakeIce.Reach,LakeIce.Reach*.7f);
                        if(threat.Kind==1){
                            var path=((LakeTrial.Line)threat.Key).Path;
                            Vector2 low=path[0],high=low;
                            foreach(var p in path){low=Vector2.Min(low,p);high=Vector2.Max(high,p);}
                            return Along(low,high,LakeTrial.LineWide);
                        }
                        if(threat.Kind==2)return Round(((LakeTrial.Step)threat.Key).At,LakeTrial.StepWide,LakeTrial.StepWide*.7f);
                        break;
                    case TombTrial:
                        if(threat.Kind==0){var swing=(TombTrial.Mark)threat.Key;return Round(swing.From,swing.Size+TombTrial.Band,swing.Size+TombTrial.Band);}
                        if(threat.Kind==2){var step=(TombTrial.Mark)threat.Key;return Along(step.From,step.To,TombTrial.StepWide);}
                        break;
                    case DeepTrial:
                        if(threat.Kind==4)break;
                        var mark=(DeepTrial.Mark)threat.Key;
                        return threat.Kind switch{0=>Round(mark.At,DeepArms.Press,DeepArms.Press),1=>Row(mark.At.Y,DeepArms.Sweep),2=>Round(mark.At,mark.Size,mark.Size*.7f),_=>Round(mark.At,DeepArms.Beak,DeepArms.Beak*.8f)};
                    case DinnerTrial:
                        var cut=(DinnerTrial.Mark)threat.Key;
                        return cut.Long<=0?Round(cut.From,cut.Wide,cut.Wide):Along(cut.From-cut.Way*10,cut.From+cut.Way*(cut.Long+12),cut.Wide);
                    case MemoryTrial:
                        var blow=(MemoryTrial.Mark)threat.Key;
                        const float flat=MemoryTrial.Flat;
                        switch(blow.Kind){
                            case MemoryTrial.What.Blow:return Round(blow.At,MemoryRoom.Blow,MemoryRoom.Blow*flat);
                            case MemoryTrial.What.Chair:return Round(blow.At,MemoryRoom.Chair,MemoryRoom.Chair*flat);
                            case MemoryTrial.What.Fall:return Round(blow.At,MemoryTrial.FallWide,MemoryTrial.FallWide*flat);
                            case MemoryTrial.What.Step:return Along(blow.At-blow.Way*8,blow.At+blow.Way*(blow.Long+10),MemoryTrial.StepWide);
                        }
                        break;
                }
                break;
        }
        return (new(-all),new(all));
    }
    /// <summary>The blow of a bout, or null.</summary>
    internal Danger Blow=>form==Form.Danger?(Danger)of:null;
}

/// <summary>The cells around the feet, and how to fill the two maps.</summary>
internal static class HeroGround
{
    const int Side=HeroSight.Side,Half=Side/2;
    const uint Whole=(1u<<Side)-1;

    /// <summary>The cells of one axis that lie between two numbers, first and last. None if last is less.</summary>
    static (int First,int Last) Between(float feet,float low,float high)=>
        (Math.Max(0,(int)MathF.Ceiling(Math.Clamp((low-feet)/HeroSight.Cell,-99,99)-.01f)+Half),Math.Min(Side-1,(int)MathF.Floor(Math.Clamp((high-feet)/HeroSight.Cell,-99,99)+.01f)+Half));
    static uint Bits(int first,int last)=>last<first?0:(uint)((1L<<(last+1))-(1L<<first));

    /// <summary>How soon a blow lands on each cell. A cell with two blows shows the first one, which is the fullest shape.</summary>
    internal static void Blows(ReadOnlySpan<HeroMark> marks,Vector2 feet,Span<float> blow)
    {
        // The row is a little longer than the map, so that whole vectors fit.
        Span<float> xs=stackalloc float[Long];
        for(int c=0;c<Long;c++)xs[c]=feet.X+(c-Half)*HeroSight.Cell;
        foreach(ref readonly var m in marks){
            float soon=HeroSight.Soon(m.In);
            var (low,high)=m.Box();
            var (left,right)=Between(feet.X,low.X,high.X);
            var (top,bottom)=Between(feet.Y,low.Y,high.Y);
            if(right<left)continue;
            if(m.Blow is {} one){
                if(one.Shape==Danger.Form.Lane && one.Hollow<=0)Lane(one,feet,xs,top,bottom,soon,blow);
                else if(one.Shape==Danger.Form.Disc && one.Hollow<=0)Disc(one,feet,xs,top,bottom,soon,blow);
                else if(one.Shape==Danger.Form.Fan)Fan(one,feet,xs,(left,right),(top,bottom),soon,blow);
                else goto each;
                continue;
            }
            each:
            for(int r=top;r<=bottom;r++){
                var row=blow.Slice(r*Side,Side);
                float y=feet.Y+(r-Half)*HeroSight.Cell;
                for(int c=left;c<=right;c++)if(row[c]<soon && m.Covers(new(xs[c],y)))row[c]=soon;
            }
        }
    }

    static readonly int Wide=Vector<float>.Count,Long=(Side+Wide-1)/Wide*Wide;
    /// <summary>Raises the cells of a row that lie nearer than this to some place.</summary>
    static void Raise(Span<float> row,int at,Vector<float> far,float size,Vector<float> soon)
    {
        var hit=Vector.LessThan(far,new Vector<float>(size));
        if(!Vector.LessThanAny(far,new Vector<float>(size)))return;
        if(at+Wide<=Side){
            var to=row.Slice(at,Wide);
            var old=new Vector<float>(to);
            Vector.ConditionalSelect(hit,Vector.Max(old,soon),old).CopyTo(to);
        }else for(int i=0;at+i<Side;i++)if(hit[i]!=0 && row[at+i]<soon[0])row[at+i]=soon[0];
    }
    // The sums of Danger.Holds in the same order, for several cells at once.
    static void Disc(Danger one,Vector2 feet,ReadOnlySpan<float> xs,int top,int bottom,float soon,Span<float> blow)
    {
        var full=new Vector<float>(soon);var middle=new Vector<float>(one.At.X);
        for(int r=top;r<=bottom;r++){
            float y=feet.Y+(r-Half)*HeroSight.Cell-one.At.Y;
            var up=new Vector<float>(y*y);
            for(int c=0;c<Side;c+=Wide){
                var x=new Vector<float>(xs.Slice(c,Wide))-middle;
                Raise(blow.Slice(r*Side,Side),c,Vector.SquareRoot(x*x+up),one.Size,full);
            }
        }
    }
    static void Lane(Danger one,Vector2 feet,ReadOnlySpan<float> xs,int top,int bottom,float soon,Span<float> blow)
    {
        var way=one.To-one.At;
        var full=new Vector<float>(soon);var long2=new Vector<float>(Math.Max(.01f,way.LengthSquared()));
        Vector<float> atX=new(one.At.X),atY=new(one.At.Y),wayX=new(way.X),wayY=new(way.Y);
        for(int r=top;r<=bottom;r++){
            float y=feet.Y+(r-Half)*HeroSight.Cell;
            Vector<float> ys=new(y),along=new((y-one.At.Y)*way.Y);
            for(int c=0;c<Side;c+=Wide){
                var x=new Vector<float>(xs.Slice(c,Wide));
                var t=Vector.Min(Vector.Max(((x-atX)*wayX+along)/long2,Vector<float>.Zero),Vector<float>.One);
                Vector<float> aside=x-(atX+wayX*t),down=ys-(atY+wayY*t);
                Raise(blow.Slice(r*Side,Side),c,Vector.SquareRoot(aside*aside+down*down),one.Size,full);
            }
        }
    }
    /// <summary>The angle of a cell costs much, so only cells close to the cone ask for it.</summary>
    static void Fan(Danger one,Vector2 feet,ReadOnlySpan<float> xs,(int First,int Last) cells,(int First,int Last) rows,float soon,Span<float> blow)
    {
        var way=new Vector2(MathF.Cos(one.Angle),MathF.Sin(one.Angle));
        float least=one.Half>3?-2:MathF.Cos(one.Half+.02f);
        for(int r=rows.First;r<=rows.Last;r++){
            var row=blow.Slice(r*Side,Side);
            float y=feet.Y+(r-Half)*HeroSight.Cell;
            for(int c=cells.First;c<=cells.Last;c++){
                if(row[c]>=soon)continue;
                var p=new Vector2(xs[c],y);
                var d=p-one.At;
                float far=d.Length();
                if(far<=one.Size && Vector2.Dot(d,way)>=far*least-2 && one.Holds(p))row[c]=soon;
            }
        }
    }

    /// <summary>The floor of a fight as far as it is known here: a box, and boxes around the solid things on it.</summary>
    ref struct Floor
    {
        internal Vector2 Low,High;
        readonly Vector2 feet;
        readonly Span<uint> ask;
        readonly Span<float> xs,ys;
        internal Floor(Vector2 feet,Vector2 low,Vector2 high,Span<float> xs,Span<float> ys,Span<uint> ask){this.feet=feet;Low=low;High=high;this.xs=xs;this.ys=ys;this.ask=ask;}
        /// <summary>The cells near a solid thing must ask the fight. So must those outside the floor whose nearest place on it is near one.</summary>
        internal void Near(Vector2 at,Vector2 half)=>Within(at-half-new Vector2(.5f),at+half+new Vector2(.5f));
        internal void Within(Vector2 low,Vector2 high)
        {
            uint cells=0;
            for(int c=0;c<Side;c++){float x=xs[c],on=Math.Clamp(x,Low.X,High.X);if(Math.Max(x,on)>low.X && Math.Min(x,on)<high.X)cells|=1u<<c;}
            if(cells==0)return;
            for(int r=0;r<Side;r++){float y=ys[r],on=Math.Clamp(y,Low.Y,High.Y);if(Math.Max(y,on)>low.Y && Math.Min(y,on)<high.Y)ask[r]|=cells;}
        }
    }

    /// <summary>1 where nobody can walk.</summary>
    internal static void Walls(Visit v,Vector2 feet,Span<float> wall)
    {
        if(v.Hero.Fight is not {} battle)return;
        Span<float> xs=stackalloc float[Side],ys=stackalloc float[Side];
        Span<uint> ask=stackalloc uint[Side];
        ask.Clear();
        for(int c=0;c<Side;c++){xs[c]=feet.X+(c-Half)*HeroSight.Cell;ys[c]=feet.Y+(c-Half)*HeroSight.Cell;}
        var floor=new Floor(feet,new(Arena.Left,Arena.Top),new(Arena.Right,Arena.Bottom),xs,ys,ask);
        bool known=true,bay=false;
        if(v.Boss is Sanctuary){
            floor.Low=Encounter.Inside(new(-999));floor.High=Encounter.Inside(new(999));
            foreach(var pillar in Sanctuary.Pillars)floor.Near(pillar,new(16));
            Vector2 west=Sanctuary.Flank(new(-999)),east=Sanctuary.Flank(new(999));
            floor.Near((west+east)/2,(east-west)/2+new Vector2(5));
        }else if(battle.Boundary==null){floor.Low=Encounter.Inside(new(-999));floor.High=Encounter.Inside(new(999));}
        else if(v.Deep is {Now:not Below.Part.Walk}){
            for(int i=0;i<HeroSight.Cells;i++){var p=new Vector2(xs[i%Side],ys[i/Side]);if(Vector2.DistanceSquared(Below.Round(p),p)>.25f)wall[i]=1;}
            return;
        }else if(v.Chamber!=null){
            switch(v.Challenge){
                case Bout bout:
                    floor.Low.Y=Math.Max(floor.Low.Y,bout.Shore);
                    var blocks=bout.Blocks;
                    for(int i=0;i<blocks.Length;i++)floor.Near(blocks[i].At,blocks[i].Half);
                    if(bout.Bulk is {} body)floor.Near(body.At,body.Half);
                    break;
                case DinnerTrial:
                    floor.Low.Y=SetTables.WallFoot+3;
                    // A table stands at a side wall, and those in front also close the ground below them.
                    foreach(var (x,y,wide,high) in SetTables.Tables)floor.Within(new(x<240?-99:x-6,y-2),new(x<240?x+wide+6:599,y>150?399:y+high+13));
                    break;
                case HeartTrial heart:
                    foreach(var anvil in HeartRing.Anvils)floor.Near(anvil+new Vector2(0,2),new(21,15));
                    floor.Near(new(240,8),new(101));
                    // Where his body lies, it is solid too.
                    if(heart.Part==2 && heart.Shut>0 || heart.Now==HeartTrial.Turn.Dive && heart.Time<=0 && heart.Head>0)known=false;
                    else bay=true;
                    break;
                case HollowTrial:floor.Low.Y=82;floor.Near(HollowTrial.Trunk,new(44,16));break;
                case LakeTrial:floor.Low.Y=LakeIce.Shore+4;break;
                case TombTrial:floor.Low.Y=TombDoors.WallFoot+3;break;
                case MemoryTrial:floor.Low.Y=MemoryRoom.WallFoot+3;break;
                case DeepTrial or RiverTrial or OathTrial:break;
                case ThirdTrial third when third.HallName is not ("Grand Nave" or "Choir Balcony"):break;
                default:known=false;break;
            }
            if(known)foreach(var solid in v.Solids())floor.Near(solid.At,new(solid.Wide,solid.Deep));
        }else known=false;
        if(!known)ask.Fill(Whole);

        // Off the solid things a wall is only the edge of the floor.
        Span<float> aside=stackalloc float[Side];
        uint out_=0;
        for(int c=0;c<Side;c++){float d=Math.Clamp(xs[c],floor.Low.X,floor.High.X)-xs[c];aside[c]=d*d;if(d*d>.25f)out_|=1u<<c;}
        bool held=false;
        for(int r=0;r<Side;r++){
            float d=Math.Clamp(ys[r],floor.Low.Y,floor.High.Y)-ys[r];d*=d;
            uint shut=out_;
            if(d>.25f)shut=Whole;
            else if(d>0)for(int c=0;c<Side;c++)if(aside[c]+d>.25f)shut|=1u<<c;
            shut&=~ask[r];
            for(uint left=ask[r];left!=0;left&=left-1){
                if(!held){v.HoldFloor();held=true;}
                int c=BitOperations.TrailingZeroCount(left);
                var p=new Vector2(xs[c],ys[r]);
                // Far inside the bay below the heart there is only sky.
                if(bay && Vector2.DistanceSquared(p,new(240,8))<98*98 || Vector2.DistanceSquared(battle.Constrain(p),p)>.25f)shut|=1u<<c;
            }
            for(;shut!=0;shut&=shut-1)wall[r*Side+BitOperations.TrailingZeroCount(shut)]=1;
        }
        if(held)v.LetFloor();
    }
}
