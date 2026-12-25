using System;
using System.Collections.Generic;
using System.Numerics;

/// <summary>The way around solid things, for anyone who walks. The floor is a grid of small squares.</summary>
/// <param name="blocked">Whether something solid covers the middle of a square.</param>
/// <param name="free">Whether a straight walk between two points keeps this distance from everything solid.</param>
internal sealed class Trail(Vector2 low,Vector2 high,Func<Vector2,bool> blocked,Func<Vector2,Vector2,float,bool> free)
{
    const int Cell=10;
    readonly int columns=(int)(high.X-low.X)/Cell+1,rows=(int)(high.Y-low.Y)/Cell+1;
    // Steps from each square to the goal. 0 is not known yet, and a wall stays at the largest number.
    int[] far;
    int aim=-1;
    readonly Queue<int> pending=new();
    // Whether a square is solid does not change while this trail lives.
    sbyte[] solid;

    Vector2 Middle(int k)=>new(Math.Min(high.X,low.X+k%columns*Cell),Math.Min(high.Y,low.Y+k/columns*Cell));
    int Square(Vector2 p)=>Math.Clamp((int)MathF.Round((p.Y-low.Y)/Cell),0,rows-1)*columns+Math.Clamp((int)MathF.Round((p.X-low.X)/Cell),0,columns-1);
    bool Blocked(int k)
    {
        solid??=new sbyte[columns*rows];
        if(solid[k]==0)solid[k]=(sbyte)(blocked(Middle(k))?1:-1);
        return solid[k]>0;
    }
    bool Known(int k)=>far[k] is >=0 and <int.MaxValue;
    // Two goals in one square can have other squares in sight. A trail that is asked again must answer like a new one.
    Vector2 exact;
    int call,flooded;
    /// <summary>The next question comes from somebody else, who may only use the steps to the same point.</summary>
    internal void Again()=>call++;
    void Flood(Vector2 goal)
    {
        int start=Square(goal);
        if(aim==start && (flooded==call || goal==exact)){flooded=call;return;}
        aim=start;exact=goal;flooded=call;
        far??=new int[columns*rows];
        Array.Fill(far,-1);
        var next=pending;
        next.Clear();
        far[start]=0;next.Enqueue(start);
        // Someone can stand in a gap that is narrower than a square. Start from every square that they can see close by.
        for(int y=-2;y<=2;y++)for(int x=-2;x<=2;x++){
            int n=start+y*columns+x;
            if(n<0 || n>=far.Length || far[n]>=0 || Math.Abs(n%columns-start%columns)>2 || Blocked(n) || !free(Middle(n),goal,0))continue;
            far[n]=Math.Abs(x)+Math.Abs(y);next.Enqueue(n);
        }
        ReadOnlySpan<int> steps=stackalloc[]{-1,1,-columns,columns};
        while(next.Count>0){
            int k=next.Dequeue();
            foreach(int step in steps){
                int n=k+step;
                if(n<0 || n>=far.Length || far[n]>=0 || Math.Abs(step)==1 && n/columns!=k/columns)continue;
                far[n]=Blocked(n)?int.MaxValue:far[k]+1;
                if(far[n]!=int.MaxValue)next.Enqueue(n);
            }
        }
    }
    /// <summary>The direction to walk now. Straight on when nothing is in between, and null when there is no way.</summary>
    internal Vector2? Way(Vector2 from,Vector2 goal)
    {
        Vector2 To(Vector2 to)=>Vector2.DistanceSquared(from,to)<.0001f?Vector2.Zero:Vector2.Normalize(to-from);
        if(free(from,goal,1))return To(goal);
        Flood(goal);
        // The nearest square that leads there, but not one behind a wall.
        int here=-1,at=Square(from);
        float nearest=0;
        for(int y=-4;y<=4;y++)for(int x=-4;x<=4;x++){
            int k=at+y*columns+x;
            if(k<0 || k>=far.Length || Math.Abs(k%columns-at%columns)>4 || !Known(k))continue;
            float gap=Vector2.DistanceSquared(Middle(k),from);
            if(gap<=1600 && (here<0 || gap<nearest) && free(from,Middle(k),0))(here,nearest)=(k,gap);
        }
        if(here<0)return null;
        // Follow the squares towards the goal, and cut each corner that lies in plain sight.
        int best=here;
        ReadOnlySpan<int> steps=stackalloc[]{-1,1,-columns,columns};
        for(int i=0,k=here;i<14 && far[k]>0;i++){
            int from0=k;
            foreach(int step in steps){
                int n=from0+step;
                if(n>=0 && n<far.Length && Known(n) && far[n]<far[k] && (Math.Abs(step)!=1 || n/columns==from0/columns))k=n;
            }
            if(k==from0)break;
            if(i==0 && Vector2.Distance(Middle(here),from)<Cell || free(from,Middle(k),2))best=k;
        }
        // The last square lies beside the goal, in plain sight of it.
        return To(far[best]==0 && Vector2.Distance(Middle(best),from)<4?goal:Middle(best));
    }

    /// <summary>The way that a foe walks. When walls close every way, it comes as near as it can and waits there.</summary>
    internal Vector2 Chase(Vector2 from,Vector2 goal)
    {
        if(Way(from,goal) is {} way)return way;
        Flood(from);
        int near=-1;
        float least=0;
        for(int k=0;k<far.Length;k++){
            if(!Known(k) || Blocked(k))continue;
            float gap=Vector2.DistanceSquared(Middle(k),goal);
            if(near<0 || gap<least)(near,least)=(k,gap);
        }
        return near<0 || Vector2.Distance(Middle(near),from)<6?Vector2.Zero:Way(from,Middle(near)) ?? Vector2.Zero;
    }

    /// <summary>A straight walk over ground that only knows whether a point is open.</summary>
    internal static bool Free(Func<Vector2,bool> open,Vector2 a,Vector2 b,float margin)
    {
        float far=Vector2.Distance(a,b);
        if(far<.01f)return true;
        var way=(b-a)/far;
        var side=new Vector2(-way.Y,way.X)*margin;
        for(float t=1;t<far;t+=2){
            var p=a+way*t;
            if(!open(p))return false;
            if(margin>0 && (!open(p+side) || !open(p-side)))return false;
        }
        return true;
    }
}

public sealed partial class Visit
{
    Trail road;
    District roadFor;
    Trail Road
    {
        get {
            var place=Current;
            if(!ReferenceEquals(place,roadFor)){
                roadFor=place;
                // Three pixels of room on each side, so that nobody scrapes along a corner.
                bool Wide(Vector2 p,float room)=>place.Open(p) && place.Open(p+new Vector2(room,0)) && place.Open(p-new Vector2(room,0)) &&
                    place.Open(p+new Vector2(0,room)) && place.Open(p-new Vector2(0,room));
                road=new(new(10,10),new(District.Width-10,District.Height-10),p=>!Wide(p,3),
                    // Someone who already touches a side may slide along it.
                    (a,b,margin)=>Trail.Free(place.Open,a,b,margin>0 && Wide(a,margin+.5f) && Wide(b,margin+.5f)?margin:0));
            }
            return road;
        }
    }
    /// <summary>The direction to walk on a country road, around corners and everything that stands there.</summary>
    internal Vector2 RoadSteer(Vector2 from,Vector2 goal)=>Road.Chase(from,goal);
    /// <summary>Nothing solid lies on the straight line between two places on the road.</summary>
    internal bool RoadSight(Vector2 a,Vector2 b)=>Trail.Free(Current.Open,a,b,0);
    /// <summary>One step on the road. Someone who meets a side slides along it.</summary>
    internal Vector2 RoadStep(Vector2 from,Vector2 to)=>Current.Open(to)?to:Current.Open(new(to.X,from.Y))?new(to.X,from.Y):
        Current.Open(new(from.X,to.Y))?new(from.X,to.Y):from;
    /// <summary>How far a body can move in this direction before something solid stops it. For halls, roads and the mill.</summary>
    internal float Room(Vector2 from,Vector2 way,float most)
    {
        if(Hero.Fight is not {} fight || way.LengthSquared()<.0001f)return 0;
        way=Vector2.Normalize(way);
        float far=0;
        while(far<most){
            float next=Math.Min(most,far+2);
            var p=from+way*next;
            if(Vector2.DistanceSquared(fight.Constrain(p),p)>.01f)break;
            far=next;
        }
        return far;
    }
}
