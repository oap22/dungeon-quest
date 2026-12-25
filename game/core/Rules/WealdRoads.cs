using System;
using System.Collections.Generic;
using System.Numerics;

// Things that stand on a country road: the rockslide, sealed stairs, a planted oak and travellers.
public sealed partial class Visit
{
    internal readonly record struct Block(float Left,float Top,float Right,float Bottom)
    {
        internal bool Holds(Vector2 p)=>p.X>Left && p.X<Right && p.Y>Top && p.Y<Bottom;
    }
    // Feet stop below the lowest stones.
    internal const int SlideFoot=156;
    internal static readonly Vector2 Oak=new(520,320),HollowTree=new(56,290),Stair=new(322,216);
    static readonly System.Collections.Concurrent.ConcurrentDictionary<(string Area,bool Shut),Block[]> solids=new();
    static readonly Block[] nothing=Array.Empty<Block>();
    District standing,current;
    string currentArea;
    bool currentShut;
    internal District Current {
        get {
            if(Map!=Place.Country)return null;
            // Asked many times in every frame, nearly always about the same road.
            bool shut=ClosedPass;
            if(current==null || shut!=currentShut || !ReferenceEquals(currentArea,Progress.Area)){
                current=Look(Progress.Area,shut);
                (currentArea,currentShut)=(Progress.Area,shut);
            }
            return current;
        }
    }
    District Look(string area,bool shut)
    {
        var place=country[area];
        var solid=Solids(area,shut);
        if(solid.Length==0)return place;
        if(standing?.Name!=place.Name || standing.Solid!=solid)standing=place with {Solid=solid};
        return standing;
    }
    static Block[] Solids(string area,bool shut)
    {
        if(solids.TryGetValue((area,shut),out var known))return known;
        var list=new List<Block>();
        if(shut)list.Add(new(0,0,District.Width,SlideFoot));
        if(HasStair(area))list.Add(new(Stair.X-37,Stair.Y-40,Stair.X+37,Stair.Y+15));
        if(area=="deepwood")list.Add(new(Oak.X-19,Oak.Y-12,Oak.X+19,Oak.Y+9));
        foreach(var one in Wayfarers)if(one.Area==area)
            list.Add(new(one.At.X-14,one.At.Y-10,one.At.X+(one.Name=="Hesper"?34:14),one.At.Y+9));
        foreach(var one in Sights)if(one.Area==area && one.Art!="" && one.Here==null)list.Add(new(one.At.X-14,one.At.Y-10,one.At.X+14,one.At.Y+9));
        return solids[(area,shut)]=list.Count==0?nothing:list.ToArray();
    }
    // A save may stand where something solid stands now. Step to the nearest free ground.
    static Vector2 Clear(District place,Vector2 p)
    {
        if(place.Open(p) || !place.Road(p) && !place.Overgrown(p))return p;
        for(int r=2;r<240;r+=2)for(int i=0;i<16;i++){
            float a=i*MathF.PI/8;
            var next=p+new Vector2(MathF.Sin(a),MathF.Cos(a))*r;
            if(place.Open(next))return next;
        }
        return District.Center;
    }
}
