using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;

public sealed partial class Visit
{
    internal sealed record District(int Chapter,string Name,string West="",string East="",
        string North="",string South="",bool Settlement=false,string Blind="")
    {
        internal const int Width=820,Height=520;
        internal static readonly Vector2 Center=new(410,260);
        internal Block[] Solid {get;init;}=Array.Empty<Block>();
        internal bool Open(Vector2 p)
        {
            foreach(var block in Solid)if(block.Holds(p))return false;
            return Road(p);
        }
        /// <summary>An arm of the crossing that leads nowhere is left to the forest.</summary>
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        internal bool Overgrown(Vector2 p)=>Blind!="" && (p.Y<183 && Blind.Contains('N') || p.Y>340 && Blind.Contains('S') ||
            p.X<280 && Blind.Contains('W') || p.X>540 && Blind.Contains('E'));
        /// <summary>The shape of the roads, without the things that stand on them.</summary>
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
        internal bool Road(Vector2 p)
        {
            if(p.X<8 || p.Y<8 || p.X>Width-8 || p.Y>Height-8)return false;
            bool middle=Math.Abs(p.Y-260)<44, vertical=Math.Abs(p.X-410)<48;
            if(Overgrown(p))return false;
            if(p.X<100)return West!="" && middle;
            if(p.X>720)return East!="" && middle;
            if(p.Y<80)return North!="" && vertical;
            if(p.Y>440)return South!="" && vertical;
            return middle || vertical || p.X>=280 && p.X<=540 && p.Y>=183 && p.Y<=340;
        }
    }

    static readonly Dictionary<string,District> country=new();
    static Visit(){Sanctuary.Plan.Register("Aldren");RegisterSecond();RegisterThird();RegisterFourth();RegisterFifth();RegisterSixth();RegisterSecrets();}
    static partial void RegisterThird();
    static partial void RegisterFourth();
    static partial void RegisterFifth();
    static partial void RegisterSecrets();
    static partial void RegisterSecond();
    internal static bool HasCrossroads=>country.ContainsKey("crossroads");
    string destinationArea;
    internal static District Country(string area)=>country[area];
    /// <summary>The land or hall that the fade leads to. Empty when nobody travels, and after the arrival.</summary>
    internal string Bound=>Transitioning && !arrived && destination==Place.Country?destinationArea:"";

    void ToDistrict(string area,Vector2 point,string facing)
    {
        destinationArea=area;
        Transfer(Place.Country,point,facing);
    }

    void EnterDistrict()
    {
        Progress.Area=destinationArea;
        if(Current.Settlement)Progress.LastInn=Progress.Area;
        if(!Progress.Visited.Contains(Progress.Area))Progress.Visited.Add(Progress.Area);
        if(Chamber is not null)EnterHall();
        else {
            Hero.EnterEncounter(null,Feet,Array.IndexOf(Directions,Facing));
            EnterPatrol();
        }
    }

    void RoadExit()
    {
        var place=Current;
        if(Feet.X<=11 && place.West!="")ToDistrict(place.West,new(785,260),"w");
        else if(Feet.X>=809 && place.East!="" && (place.East!="keep" || Progress.CastleOpen))ToDistrict(place.East,new(35,260),"e");
        else if(Feet.Y<=11 && !ClosedPass && place.North!="")ToDistrict(place.North,sites.ContainsKey(Progress.Area)?new(240,Arena.Bottom-23):new(410,485),"n");
        else if(Feet.Y>=509 && place.South!=""){
            if(place.South=="home")Transfer(Place.Green,new(856,345),"w");
            else ToDistrict(place.South,Progress.Area=="walls"?new(486,242):new(410,35),"s");
        }
    }

    void ValidateRoads()
    {
        ValidateWeald();
        ValidateMinds();
        ValidateHaunts();
        if(Map==Place.Country && Progress.Area!=null && country.ContainsKey(Progress.Area) && Chamber is null)Feet=Clear(Current,Feet);
        if(Progress.Area==null || Progress.Visited==null || Progress.Visited.Count>country.Count ||
           Progress.Visited.Exists(a=>a==null || !country.ContainsKey(a)) ||
           new HashSet<string>(Progress.Visited).Count!=Progress.Visited.Count ||
           Progress.LastInn==null || Progress.LastInn!="home" &&
               (!Progress.Visited.Contains(Progress.LastInn) || !country[Progress.LastInn].Settlement) ||
           !Progress.FirstDream && Progress.Visited.Count!=0 ||
           Map==Place.Country && (!country.ContainsKey(Progress.Area) || !Progress.FirstDream || !Progress.Visited.Contains(Progress.Area) || (Chamber is not null?FloorPoint(Feet)!=Feet:!Current.Open(Feet))) ||
           Map!=Place.Country && Progress.Area!="")
            throw new System.IO.InvalidDataException("Invalid road or settlement");
        if(Progress.ElowenBottle && !Progress.Visited.Contains("elderhollow"))throw new System.IO.InvalidDataException("Invalid bottle");
        if(Progress.InsigniaReturned && (!Progress.Visited.Contains("greyhold") ||
            !Progress.Taken.Contains("glacier:Relic of Winter") || !Progress.Taken.Contains("glacier:Frostwalker Greaves")))
            throw new System.IO.InvalidDataException("Invalid insignia return");
        if(Progress.Historian && !Progress.Visited.Contains("sunhaven") ||
           Progress.Lighthouse && (!Progress.Visited.Contains("shoals") || !Tidehook))
            throw new System.IO.InvalidDataException("Invalid regional history");
        ValidateTemples();
    }
}
