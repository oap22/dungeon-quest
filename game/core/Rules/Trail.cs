using System;
using System.Numerics;

/// <summary>The way around solid things, for anyone who walks. The floor is a grid of small squares.</summary>
/// <param name="blocked">Whether something solid covers the middle of a square.</param>
/// <param name="free">Whether a straight walk between two points keeps this distance from everything solid.</param>
internal sealed class Trail(Vector2 low,Vector2 high,Func<Vector2,bool> blocked,Func<Vector2,Vector2,float,bool> free)
{
    const int Cell=10;
    // The grid has a wall of one square all around, so that nobody has to look for its ends.
    readonly int columns=(int)(high.X-low.X)/Cell+1,rows=(int)(high.Y-low.Y)/Cell+1,wide=(int)(high.X-low.X)/Cell+3;
    // Steps from each square to the goal. -1 is not known, and a wall stays at the largest number.
    int[] far;
    // The same before anyone has walked, and -2 until somebody first asks for the square. After that the answer stays while this trail lives.
    int[] bare;
    Vector2[] middles;
    int aim=-1,sight;
    int[] pending;

    int Square(Vector2 p)=>(Math.Clamp((int)MathF.Round((p.Y-low.Y)/Cell),0,rows-1)+1)*wide+Math.Clamp((int)MathF.Round((p.X-low.X)/Cell),0,columns-1)+1;
    bool Known(int k)=>far[k] is >=0 and <int.MaxValue;
    void Survey()
    {
        int all=wide*(rows+2);
        (far,bare,middles,pending)=(new int[all],new int[all],new Vector2[all],new int[all]);
        Array.Fill(bare,int.MaxValue);
        for(int y=0;y<rows;y++)for(int x=0;x<columns;x++){
            int k=(y+1)*wide+x+1;
            middles[k]=new(Math.Min(high.X,low.X+x*Cell),Math.Min(high.Y,low.Y+y*Cell));
            bare[k]=-2;
        }
    }
    bool Open(int k)
    {
        if(bare[k]==-2)bare[k]=blocked(middles[k])?int.MaxValue:-1;
        return bare[k]<0;
    }
    // Two goals in one square can have other squares in sight. A trail that is asked again must answer like a new one.
    Vector2 exact;
    int call,flooded;
    /// <summary>The next question comes from somebody else, who may only use the steps to the same point.</summary>
    internal void Again()=>call++;
    void Flood(Vector2 goal)
    {
        int start=Square(goal);
        if(aim==start && (flooded==call || goal==exact)){flooded=call;return;}
        if(far==null)Survey();
        exact=goal;flooded=call;
        // Someone can stand in a gap that is narrower than a square. Start from every square that they can see close by.
        int seen=0,column=start%wide,row=start/wide;
        for(int y=-2,bit=0;y<=2;y++)for(int x=-2;x<=2;x++,bit++){
            if((x|y)==0 || column+x<1 || column+x>columns || row+y<1 || row+y>rows)continue;
            int n=start+y*wide+x;
            if(Open(n) && free(middles[n],goal,0))seen|=1<<bit;
        }
        // The steps come only from the square of the goal and from the squares in its sight.
        if(aim==start && sight==seen)return;
        aim=start;sight=seen;
        Array.Copy(bare,far,far.Length);
        int[] next=pending,steps=far;
        int first=0,last=0;
        steps[start]=0;next[last++]=start;
        for(int y=-2,bit=0;y<=2;y++)for(int x=-2;x<=2;x++,bit++)if((seen>>bit&1)!=0){
            int n=start+y*wide+x;
            steps[n]=Math.Abs(x)+Math.Abs(y);next[last++]=n;
        }
        while(first<last){
            int k=next[first++],then=steps[k]+1;
            if(steps[k-1]<0)Enter(k-1);
            if(steps[k+1]<0)Enter(k+1);
            if(steps[k-wide]<0)Enter(k-wide);
            if(steps[k+wide]<0)Enter(k+wide);
            void Enter(int n)
            {
                if(steps[n]==-2 && !Open(n)){steps[n]=int.MaxValue;return;}
                steps[n]=then;next[last++]=n;
            }
        }
    }
    /// <summary>The direction to walk now. Straight on when nothing is in between, and null when there is no way.</summary>
    internal Vector2? Way(Vector2 from,Vector2 goal)
    {
        Vector2 To(Vector2 to)=>Vector2.DistanceSquared(from,to)<.0001f?Vector2.Zero:Vector2.Normalize(to-from);
        if(free(from,goal,1))return To(goal);
        Flood(goal);
        // The nearest square that leads there, but not one behind a wall. Of two that are as near, the first one.
        int here=-1,at=Square(from),column=at%wide,row=at/wide,count=0;
        Span<(float Gap,int Square)> near=stackalloc (float,int)[81];
        for(int y=Math.Max(-4,1-row);y<=Math.Min(4,rows-row);y++)for(int x=Math.Max(-4,1-column);x<=Math.Min(4,columns-column);x++){
            int k=at+y*wide+x;
            if(!Known(k))continue;
            float gap=Vector2.DistanceSquared(middles[k],from);
            if(gap<=1600)near[count++]=(gap,k);
        }
        while(count>0){
            int nearest=0;
            for(int i=1;i<count;i++)if(near[i].Gap<near[nearest].Gap)nearest=i;
            if(free(from,middles[near[nearest].Square],0)){here=near[nearest].Square;break;}
            near[(nearest+1)..count].CopyTo(near[nearest..]);
            count--;
        }
        if(here<0)return null;
        // Follow the squares towards the goal, and cut each corner that lies in plain sight.
        int best=here;
        ReadOnlySpan<int> steps=stackalloc[]{-1,1,-wide,wide};
        for(int i=0,k=here;i<14 && far[k]>0;i++){
            int from0=k;
            foreach(int step in steps){
                int n=from0+step;
                if(Known(n) && far[n]<far[k])k=n;
            }
            if(k==from0)break;
            if(i==0 && Vector2.Distance(middles[here],from)<Cell || free(from,middles[k],2))best=k;
        }
        // The last square lies beside the goal, in plain sight of it.
        return To(far[best]==0 && Vector2.Distance(middles[best],from)<4?goal:middles[best]);
    }

    /// <summary>The way that a foe walks. When walls close every way, it comes as near as it can and waits there.</summary>
    internal Vector2 Chase(Vector2 from,Vector2 goal)
    {
        if(Way(from,goal) is {} way)return way;
        Flood(from);
        int near=-1;
        float least=0;
        for(int k=0;k<far.Length;k++){
            if(!Known(k) || !Open(k))continue;
            float gap=Vector2.DistanceSquared(middles[k],goal);
            if(near<0 || gap<least)(near,least)=(k,gap);
        }
        return near<0 || Vector2.Distance(middles[near],from)<6?Vector2.Zero:Way(from,middles[near]) ?? Vector2.Zero;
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
