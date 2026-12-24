using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;

/// <summary>Creatures that hold one road. Each chapter brings its own kinds.</summary>
internal abstract class RoadBand
{
    internal Encounter Battle {get;private protected set;}
}

public sealed partial class Visit
{
    internal sealed partial class Journey
    {
        public HashSet<string> SafeRoads {get;set;}=new();
    }
    /// <param name="Guardian">The road is quiet for good once this guardian falls.</param>
    /// <param name="Returns">The band comes back after the traveller dies.</param>
    internal sealed record Haunt(string Guardian,bool Returns,Func<Visit,RoadBand> Create);
    internal static readonly Dictionary<string,Haunt> Haunts=new();
    internal RoadBand Band {get;private set;}

    internal void EnterPatrol()
    {
        Band=null;
        if(Hero.Fight!=null)Hero.EnterEncounter(null,Feet,Array.IndexOf(Directions,Facing));
        if(SafeWalk || Progress.SafeRoads.Contains(Progress.Area) ||
           !Haunts.TryGetValue(Progress.Area,out var haunt) ||
           Progress.Victories.Contains(haunt.Guardian))return;
        Band=haunt.Create(this);
        Hero.EnterEncounter(Band.Battle,Feet,Array.IndexOf(Directions,Facing));
    }

    void StepPatrol(float dt)
    {
        Hero.Fight.Step(Hero,Gear,dt);
        Feet=Hero.Feet;
        Progress.Health=Hero.Hearts;
        if(Hero.Hearts<=0){
            if(Practice!=null){Practice.Fell=true;return;}
            Progress.Deaths++;
            HoldGrudge();
            LoseDrops();
            RestAtInn();
            Revival=3;
            if(Progress.LastInn=="home")Transfer(Place.Inn,new(240,312),"n");
            else ToDistrict(Progress.LastInn,District.Center,"s");
        }else if(Hero.Fight.Cleared){
            Progress.SafeRoads.Add(Progress.Area);
            Hero.EnterEncounter(null,Feet,Hero.Facing);
            Band=null;
        }
    }

    /// <summary>The nearest free ground on this road. A blow can never throw a creature through a tree.</summary>
    internal Vector2 RoadPoint(Vector2 p)
    {
        if(Current.Open(p))return p;
        for(int r=2;r<120;r+=2)for(int i=0;i<16;i++){
            float a=i*MathF.PI/8;
            var next=p+new Vector2(MathF.Cos(a),MathF.Sin(a))*r;
            if(Current.Open(next))return next;
        }
        return Hero.Feet;
    }

    void ValidateHaunts()
    {
        if(Progress.SafeRoads==null || Progress.SafeRoads.Any(key=>key==null || !Progress.Visited.Contains(key) || !Haunts.ContainsKey(key)))
            throw new InvalidDataException("Unknown road encounter");
    }
}
