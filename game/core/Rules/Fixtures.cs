using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

// Solid things that stand on a hall floor: plinths, fountains, mechanisms and chests.
public sealed partial class Visit
{
    /// <summary>An oval or square footprint. Its lower edge is where a visitor's boots stop.</summary>
    internal readonly record struct Solid(Vector2 At,float Wide,float Deep,bool Square=false)
    {
        internal Vector2 Scale(Vector2 p,float margin=0)=>(p-At)/new Vector2(Wide+margin,Deep+margin);
        static float Reach(Vector2 d,bool square)=>square?Math.Max(Math.Abs(d.X),Math.Abs(d.Y)):d.Length();
        internal bool Holds(Vector2 p,float margin=0)=>Reach(Scale(p,margin),Square)<1;
        internal Vector2 Push(Vector2 p)
        {
            var d=Scale(p);
            if(Square){
                if(!Holds(p))return p;
                // Leave by the nearest side.
                var gap=p-At;
                if(Wide-Math.Abs(gap.X)<Deep-Math.Abs(gap.Y))return new(At.X+(gap.X<0?-1:1)*(Wide+.2f),p.Y);
                return new(p.X,At.Y+(gap.Y<0?-1:1)*(Deep+.2f));
            }
            float far=d.Length();
            if(far>=1)return p;
            d=far<.01f?Vector2.UnitY:d/far;
            return At+d*1.01f*new Vector2(Wide,Deep);
        }
        /// <summary>Whether the straight line from a to b misses the footprint.</summary>
        internal bool Misses(Vector2 a,Vector2 b,float margin=0)
        {
            Vector2 from=Scale(a,margin),step=Scale(b,margin)-from;
            if(Square){
                float enter=0,leave=1;
                foreach(var (p,v) in new[]{(from.X,step.X),(from.Y,step.Y)}){
                    if(Math.Abs(v)<.0001f){if(Math.Abs(p)>=1)return true;continue;}
                    float one=(-1-p)/v,two=(1-p)/v;
                    enter=Math.Max(enter,Math.Min(one,two));leave=Math.Min(leave,Math.Max(one,two));
                }
                return enter>=leave;
            }
            float t=Math.Clamp(-Vector2.Dot(from,step)/Math.Max(.0001f,step.LengthSquared()),0,1);
            return (from+step*t).LengthSquared()>=1;
        }
    }

    /// <summary>A pillar, shelf, planter or hedge that gives a hall its shape. The lantern burns a "bramble" away.</summary>
    internal sealed record Fitting(string Kind,Solid Body);
    internal static readonly Dictionary<string,Fitting[]> Layouts=new();
    static readonly Fitting[] bare=Array.Empty<Fitting>();
    readonly HashSet<Fitting> burnt=new();
    /// <summary>What stands in this hall now.</summary>
    internal IEnumerable<Fitting> Fittings
    {
        get {
            if(Chamber==null || !Layouts.TryGetValue(Progress.Area,out var all))return bare;
            return all.Where(f=>f.Kind!="bramble" || !burnt.Contains(f) && !Has("Thorns"));
        }
    }
    internal int Burnt=>burnt.Count;
    /// <summary>Brambles across a passage that the lantern can reach from here.</summary>
    internal Fitting BrambleNear=>Chamber==null || !Has("Ember Lantern")?null:
        Fittings.FirstOrDefault(f=>f.Kind=="bramble" && f.Body.Holds(Feet,38));
    internal bool Burn(Fitting bramble)=>burnt.Add(bramble);

    const float Berth=5;
    /// <summary>Mechanisms built into the hall. The rest are offerings on a plinth that vanishes once taken.</summary>
    static float Built(string item)=>item switch{
        "Fountain"=>33,"Inscription"=>25,"West brazier" or "East brazier"=>17,
        "Water release"=>39,"Heavy switch"=>35,"Chain"=>35,_=>0};
    /// <summary>A mechanism stands from the start, except on the knight's duelling floor.</summary>
    internal bool Furnished=>Chamber!=null && Built(Chamber.Object)>0 && (Chamber.Enemy!="Knight" || Hero.Fight?.Cleared!=false);
    internal bool Brambles=>Chamber?.Object=="Thorns" && !Has("Thorns");
    /// <summary>The point that the interact radius is measured from.</summary>
    internal Vector2 Spot=>Chamber?.Object=="Thorns"?new(-6,145):Plinth;
    /// <summary>A free place to stand beside the hall's object.</summary>
    internal Vector2 Reach=>Chamber?.Object=="Thorns"?new(23,145):new(240,144);

    /// <param name="later">Include the plinth that appears after the fight.</param>
    internal List<Solid> Solids(bool later=false)
    {
        var solids=new List<Solid>(3);
        Stand(solids,later);
        return solids;
    }
    readonly List<Solid> standingNow=new();
    void Stand(List<Solid> solids,bool later)
    {
        if(Chamber==null)return;
        if(Brambles)solids.Add(new(new(Arena.Left,145),34,37));
        else if(Furnished || Available || later && Chamber.Object is not ("" or "Thorns"))
            solids.Add(new(new(240,126),Math.Max(23,Built(Chamber.Object)),12));
        if(HoardAt is Vector2 chest)solids.Add(new(chest,25,11));
        if(Layouts.ContainsKey(Progress.Area))foreach(var fitting in Fittings)solids.Add(fitting.Body);
    }
    /// <summary>Move a point off every solid.</summary>
    internal Vector2 Clear(Vector2 p,bool later=false)
    {
        p=FloorPoint(p);
        foreach(var solid in Solids(later))p=FloorPoint(solid.Push(p));
        return p;
    }
    /// <summary>The walkable floor of the current hall.</summary>
    internal Vector2 Ground(Vector2 p)
    {
        p=FloorPoint(p);
        // A plinth can rise where the hero stands after a fight. Let them walk out.
        // This is asked for many points in every frame, so it uses one list again and again.
        standingNow.Clear();
        Stand(standingNow,false);
        foreach(var solid in standingNow)if(!solid.Holds(Hero.Feet))p=FloorPoint(solid.Push(p));
        return p;
    }
    internal bool ClearWay(Vector2 a,Vector2 b)=>Solids().TrueForAll(solid=>solid.Misses(a,b));
    /// <summary>The direction to walk from one point to another, around anything solid.</summary>
    internal Vector2 Steer(Vector2 from,Vector2 goal)
    {
        if(Chamber!=null && Layouts.ContainsKey(Progress.Area))return Thread(from,goal);
        foreach(var solid in Solids()){
            if(solid.Misses(from,goal,1))continue;
            Vector2 a=solid.Scale(from,Berth),b=solid.Scale(goal,Berth);
            float far=a.Length(),angle=MathF.Atan2(a.Y,a.X);
            float side=a.X*b.Y-a.Y*b.X>=0?1:-1;
            // Aim for the tangent point on the near side. Along the edge, keep a little outward pull.
            float swing=far>1.02f?MathF.Acos(1/far):.35f;
            float turn=angle+side*swing;
            goal=solid.At+new Vector2(MathF.Cos(turn),MathF.Sin(turn))*1.05f*new Vector2(solid.Wide+Berth,solid.Deep+Berth);
            break;
        }
        var way=goal-from;
        return way.LengthSquared()<.0001f?Vector2.Zero:Vector2.Normalize(way);
    }

    // Halls with walls inside them need a real path. The floor is a grid of small squares.
    const int Cell=10,Columns=(Arena.Right-Arena.Left)/Cell+1,Rows=(Arena.Bottom-Arena.Top)/Cell+1;
    static Vector2 Middle(int k)=>new(Math.Min(Arena.Right,Arena.Left+k%Columns*Cell),Math.Min(Arena.Bottom,Arena.Top+k/Columns*Cell));
    static int Square(Vector2 p)=>Math.Clamp((int)MathF.Round((p.Y-Arena.Top)/Cell),0,Rows-1)*Columns+
        Math.Clamp((int)MathF.Round((p.X-Arena.Left)/Cell),0,Columns-1);
    Vector2 Thread(Vector2 from,Vector2 goal)
    {
        var solids=Solids();
        // Someone who already touches a side may slide along it.
        bool Free(Vector2 a,Vector2 b,float margin)=>solids.TrueForAll(s=>s.Misses(a,b,s.Holds(a,margin+.5f) || s.Holds(b,margin+.5f)?0:margin));
        Vector2 Way(Vector2 to)=>Vector2.DistanceSquared(from,to)<.0001f?Vector2.Zero:Vector2.Normalize(to-from);
        if(Free(from,goal,1))return Way(goal);
        var far=new int[Columns*Rows];
        Array.Fill(far,-1);
        var next=new Queue<int>();
        int start=Square(goal);
        far[start]=0;next.Enqueue(start);
        bool Blocked(int k)=>solids.Exists(s=>s.Holds(Middle(k),3));
        while(next.Count>0){
            int k=next.Dequeue();
            foreach(int step in new[]{-1,1,-Columns,Columns}){
                int n=k+step;
                if(n<0 || n>=far.Length || far[n]>=0 || Math.Abs(step)==1 && n/Columns!=k/Columns)continue;
                far[n]=Blocked(n)?int.MaxValue:far[k]+1;
                if(far[n]!=int.MaxValue)next.Enqueue(n);
            }
        }
        bool Known(int k)=>far[k] is >=0 and <int.MaxValue;
        int here=-1;
        for(int k=0;k<far.Length;k++)
            if(Known(k) && (here<0 || Vector2.DistanceSquared(Middle(k),from)<Vector2.DistanceSquared(Middle(here),from)))here=k;
        if(here<0 || Vector2.Distance(Middle(here),from)>40)return Way(goal);
        // Follow the squares towards the goal, and cut each corner that lies in plain sight.
        int best=here;
        for(int i=0,k=here;i<14 && far[k]>0;i++){
            int from0=k;
            foreach(int step in new[]{-1,1,-Columns,Columns}){
                int n=from0+step;
                if(n>=0 && n<far.Length && Known(n) && far[n]<far[k] && (Math.Abs(step)!=1 || n/Columns==from0/Columns))k=n;
            }
            if(k==from0)break;
            if(i==0 && Vector2.Distance(Middle(here),from)<Cell || Free(from,Middle(k),2))best=k;
        }
        return Way(far[best]==0?goal:Middle(best));
    }
}
