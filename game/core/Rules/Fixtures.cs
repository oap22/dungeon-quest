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
            // Most points lie past one of the sides, and then they are off the oval too.
            if(Math.Abs(p.X-At.X)>=Wide || Math.Abs(p.Y-At.Y)>=Deep)return p;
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
        /// <summary>Both points lie well past the same side, so the line between them misses the footprint for sure. False says nothing.</summary>
        internal bool Beside(Vector2 a,Vector2 b,float margin)
        {
            float wide=(Wide+margin)*1.01f,deep=(Deep+margin)*1.01f;
            return a.X-At.X>wide && b.X-At.X>wide || At.X-a.X>wide && At.X-b.X>wide || a.Y-At.Y>deep && b.Y-At.Y>deep || At.Y-a.Y>deep && At.Y-b.Y>deep;
        }
        /// <summary>Whether the straight line from a to b misses the footprint.</summary>
        internal bool Misses(Vector2 a,Vector2 b,float margin=0)
        {
            Vector2 from=Scale(a,margin),step=Scale(b,margin)-from;
            if(Square){
                float enter=0,leave=1;
                for(int axis=0;axis<2;axis++){
                    var (p,v)=axis==0?(from.X,step.X):(from.Y,step.Y);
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
    /// <summary>What never changes about a hall. Every step on its floor asks for it.</summary>
    internal sealed record HallFacts(Hall Hall,float Built,bool Thorns,Vector2? Hoard,Fitting[] Fittings)
    {
        /// <summary>Nothing ever stands here except the plinth of a find.</summary>
        internal bool Plain {get;}=Built<=0 && !Thorns && Hoard==null && Fittings==null;
    }
    HallFacts facts;
    HallFacts Facts(Hall hall)=>ReferenceEquals(facts?.Hall,hall)?facts:
        facts=new(hall,Built(hall.Object),hall.Object=="Thorns",hoards.TryGetValue(Progress.Area,out var at)?at:null,Layouts.GetValueOrDefault(Progress.Area));
    /// <summary>What stands in this hall now.</summary>
    internal IEnumerable<Fitting> Fittings
    {
        get {
            if(Chamber is null || !Layouts.TryGetValue(Progress.Area,out var all))return bare;
            return all.Where(f=>f.Kind!="bramble" || !burnt.Contains(f) && !Has("Thorns"));
        }
    }
    internal int Burnt=>burnt.Count;
    /// <summary>One bit for each fitting of this hall that has burned away, in the order of its layout.</summary>
    internal ulong BurnedAway
    {
        get {
            if(Chamber is null || Facts(Chamber).Fittings is not {} all)return 0;
            ulong cut=0;
            bool gone=Has("Thorns");
            for(int i=0;i<all.Length;i++)if(all[i].Kind=="bramble" && (gone || burnt.Contains(all[i])))cut|=1ul<<i;
            return cut;
        }
    }
    /// <summary>Brambles across a passage that the lantern can reach from here.</summary>
    internal Fitting BrambleNear=>Chamber is null || !Has("Ember Lantern")?null:
        Fittings.FirstOrDefault(f=>f.Kind=="bramble" && f.Body.Holds(Feet,38));
    internal bool Burn(Fitting bramble)=>burnt.Add(bramble);

    const float Berth=5;
    /// <summary>Mechanisms built into the hall. The rest are offerings on a plinth that vanishes once taken.</summary>
    static float Built(string item)=>item switch{
        "Fountain"=>33,"Inscription"=>25,"West brazier" or "East brazier"=>17,
        "Water release"=>39,"Heavy switch"=>35,"Chain"=>35,_=>0};
    /// <summary>A mechanism stands from the start, except on the knight's duelling floor.</summary>
    internal bool Furnished=>Chamber is {} hall && Facts(hall).Built>0 && (hall.Enemy!="Knight" || Hero.Fight?.Cleared!=false);
    internal bool Brambles=>Chamber is {} hall && Facts(hall).Thorns && !Has("Thorns");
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
    /// <summary>The same as Solids, in a list that is used again.</summary>
    internal List<Solid> Standing{get{Stand();return standingNow;}}
    // The hall and the state of its things that the list was made for.
    Hall standingIn;
    int standingAs;
    /// <summary>Fills standingNow. The things on a floor seldom change, so the list is made again only then.</summary>
    void Stand()
    {
        if(Chamber is not {} hall){standingNow.Clear();standingIn=null;return;}
        var known=Facts(hall);
        bool thorns=known.Thorns && !Has("Thorns");
        bool plinth=!thorns && (Furnished || Available);
        bool cut=known.Fittings!=null && Has("Thorns");
        int now=(thorns?1:0)|(plinth?2:0)|(cut?4:0)|burnt.Count<<3;
        if(now==standingAs && ReferenceEquals(hall,standingIn))return;
        standingNow.Clear();
        Stand(standingNow,false);
        standingIn=hall;standingAs=now;clearFor=new(float.NaN);
    }
    // The solids that push: all of them but those that the feet are in.
    readonly List<Solid> pushing=new();
    Vector2 clearFor=new(float.NaN);
    void Stand(List<Solid> solids,bool later)
    {
        if(Chamber is not {} hall)return;
        var known=Facts(hall);
        if(Brambles)solids.Add(new(new(Arena.Left,145),34,37));
        else if(Furnished || Available || later && hall.Object is not ("" or "Thorns"))
            solids.Add(new(new(240,126),Math.Max(23,known.Built),12));
        if(known.Hoard is Vector2 chest)solids.Add(new(chest,25,11));
        if(known.Fittings==null)return;
        bool cut=Has("Thorns");
        foreach(var fitting in known.Fittings)if(fitting.Kind!="bramble" || !cut && !burnt.Contains(fitting))solids.Add(fitting.Body);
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
        if(!floorHeld){
            if(Chamber is not {} hall || Facts(hall).Plain && (hall.Object=="" || !Calm || !Available))return p;
            Stand();
        }
        if(standingNow.Count==0)return p;
        var feet=Hero.Feet;
        if(feet!=clearFor){
            pushing.Clear();
            foreach(var solid in standingNow)if(!solid.Holds(feet))pushing.Add(solid);
            clearFor=feet;
        }
        foreach(ref readonly var solid in System.Runtime.InteropServices.CollectionsMarshal.AsSpan(pushing))p=FloorPoint(solid.Push(p));
        return p;
    }
    bool floorHeld;
    /// <summary>Until LetFloor, nothing on this floor changes, so Ground looks at its solids only once. For someone who asks about many points and does nothing else.</summary>
    internal void HoldFloor(){Stand();floorHeld=true;}
    internal void LetFloor()=>floorHeld=false;
    internal bool ClearWay(Vector2 a,Vector2 b)
    {
        Stand();
        foreach(var solid in standingNow)if(!solid.Misses(a,b))return false;
        return true;
    }
    /// <summary>The direction to walk from one point to another, around anything solid.</summary>
    internal Vector2 Steer(Vector2 from,Vector2 goal)
    {
        if(Chamber is {} hall && Facts(hall).Fittings!=null)return Maze().Way(from,goal) ?? Encounter.Unit(goal-from);
        Stand();
        foreach(var solid in standingNow){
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

    // Halls with walls inside them need a real path.
    /// <summary>The way that a foe walks. When walls close every way, it comes as near as it can.</summary>
    internal Vector2 Chase(Vector2 from,Vector2 goal)=>Chamber is {} hall && Facts(hall).Fittings!=null?Maze().Chase(from,goal):Steer(from,goal);
    Trail Maze()
    {
        // The map stays while the same things stand here. Several foes walk to the same place in one frame.
        mazeNow.Clear();
        Stand(mazeNow,false);
        if(maze!=null && System.Runtime.InteropServices.CollectionsMarshal.AsSpan(mazeNow).SequenceEqual(mazeFor)){maze.Again();return maze;}
        var solids=mazeFor=mazeNow.ToArray();
        // Someone who already touches a side may slide along it.
        bool Free(Vector2 a,Vector2 b,float margin)
        {
            foreach(ref readonly var s in solids.AsSpan())if(!s.Beside(a,b,margin) && !s.Misses(a,b,s.Holds(a,margin+.5f) || s.Holds(b,margin+.5f)?0:margin))return false;
            return true;
        }
        return maze=new Trail(new(Arena.Left,Arena.Top),new(Arena.Right,Arena.Bottom),p=>Array.Exists(solids,s=>s.Holds(p,3)),Free);
    }
    Trail maze;
    Solid[] mazeFor;
    readonly List<Solid> mazeNow=new();
}
