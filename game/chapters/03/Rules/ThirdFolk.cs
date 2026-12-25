using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

public sealed partial class Visit
{
    /// <summary>The creatures that hold this road, or null.</summary>
    internal RoadHorde RoadFight=>Band as RoadHorde;
    static void RegisterPatrols()
    {
        foreach(var (area,group) in ThirdFolk.Routes)Haunts.Add(area,new(group.Guardian,false,v=>new RoadHorde(v,group.Together,group.Pack())));
    }
}

/// <summary>Who waits on the roads and in the halls of the Coast, the Desert and the North.</summary>
internal static class ThirdFolk
{
    /// <param name="Together">How many may strike at the same time.</param>
    internal sealed record Group(string Guardian,int Together,Func<Fiend[]> Pack);
    internal static readonly Dictionary<string,Group> Routes=new(){
        ["saltroad"]=new("Nerath",1,()=>new Fiend[]{new MadSailor(365,230,2.5f,MadSailor.Part.Cutlass),new MadSailor(425,292,2.5f,MadSailor.Part.Hook)}),
        ["quarter"]=new("Nerath",1,()=>new Fiend[]{new FogSwimmer(421,320,2.5f),new MadSailor(390,210,2.5f,MadSailor.Part.Cutlass)}),
        ["shoals"]=new("Nerath",1,()=>new Fiend[]{new Songstress(383,239,3),new FogSwimmer(426,166,2)}),
        ["graveyard"]=new("Nerath",2,()=>new Fiend[]{new MadSailor(345,250,2.5f,MadSailor.Part.Cutlass),new MadSailor(445,283,2.5f,MadSailor.Part.Net),new MadSailor(410,200,2.5f,MadSailor.Part.Hook)}),
        ["caravan"]=new("Azhar",2,()=>new Fiend[]{new Scraper(400,240,1),new Scraper(436,276,1),new Scraper(470,238,1)}),
        ["glassdunes"]=new("Azhar",2,()=>new Fiend[]{new GreatScraper(410,210,4),new Scraper(380,250,1),new Scraper(444,250,1)}),
        ["frostroad"]=new("Ylvara",1,()=>new Fiend[]{new UnderIce(430,201,2)}),
        ["whitewood"]=new("Ylvara",1,()=>new Fiend[]{new Statue(383,313,3),new Statue(440,226,3)}),
        ["watch"]=new("Ylvara",1,()=>new Fiend[]{new Tunneler(502,245,3),new UnderIce(420,270,1.5f)}),
        ["frostpass"]=new("Ylvara",1,()=>new Fiend[]{new Mender(407,227,5)}),
        ["tower"]=new("Ylvara",1,()=>new Fiend[]{new Statue(394,242,3),new Statue(470,280,3)}),
        ["caverns"]=new("Ylvara",1,()=>new Fiend[]{new UnderIce(396,313,2),new Tunneler(437,214,3)}),
        ["glacier"]=new("Ylvara",1,()=>new Fiend[]{new Mender(421,275,5),new Statue(400,200,3)})
    };
    internal static Fiend[] Hall(string hall)=>hall switch{
        "Pilgrim's Hall"=>new Fiend[]{new Tidewalker(240,105,5)},
        "Beneath the Altar"=>new Fiend[]{new Tidewalker(180,100,4),new Tidewalker(300,100,4)},
        "Starwell"=>new Fiend[]{new FogSwimmer(240,105,3),new FogSwimmer(330,190,3)},
        "Caravan Ledger"=>new Fiend[]{new SandMason(240,105,5)},
        "Hall of Mirrors"=>new Fiend[]{new NamedDead(240,105,5)},
        "Royal Passage"=>new Fiend[]{new Doorway(240,90,6),new SandMason(330,180,3)},
        "Frozen Guardhouse"=>new Fiend[]{new Statue(170,105,3),new Statue(310,105,3)},
        "Warm Watch"=>new Fiend[]{new Statue(170,190,3),new Statue(310,105,3)},
        _=>null
    };
    /// <summary>The sea comes in for four seconds and goes out for four, because something breathes.</summary>
    internal const float Breath=8;
    internal static bool SeaComesIn(float clock)=>clock%Breath<Breath/2;
}

/// <summary>They counted the breaths for too long. Now they laugh.</summary>
internal sealed class MadSailor(float x,float y,float life,MadSailor.Part part):Fiend("Mad Sailor",x,y,life)
{
    internal enum Part {Cutlass,Hook,Net}
    internal readonly Part Role=part;
    /// <summary>Seconds that a net still holds, and where it lies.</summary>
    internal float Held;
    internal Vector2 Net;
    internal override string Art=>Role switch{Part.Hook=>"Sailor Harpoon",Part.Net=>"Sailor Net",_=>"Sailor"};
    internal override Timing Blow=>Role switch{Part.Hook=>new(.9f,.14f,.95f),Part.Net=>new(1.05f,.1f,1.2f),_=>new(.75f,.16f,.7f)};
    internal override Ground Cover=>Role switch{Part.Hook=>new(global::Cover.Line,104,9),Part.Net=>new(global::Cover.Spot,27),_=>new(global::Cover.Arc,46,.95f)};
    internal override bool Wants(float far)=>Role switch{Part.Hook=>far<98,Part.Net=>far<140,_=>far<42};
    // When the sea breathes in, they all run.
    internal bool Running=>!ThirdFolk.SeaComesIn(Horde.Clock);
    internal override void Wander(float far,float dt)
    {
        float speed=Running?94:50,keep=Role==Part.Cutlass?28:Role==Part.Hook?70:96;
        if(Role!=Part.Cutlass && Running)keep=34;
        if(far>keep)Approach(speed,dt);
        else if(far<keep-24)Walk(-Aim,44,dt);
    }
    internal override void Landed(bool guarded)
    {
        if(guarded)return;
        if(Role==Part.Hook)Hero.PullTo(Body.Enemy,Math.Max(0,Gap.Length()-30));
        if(Role==Part.Net){Held=.9f;Net=Target;}
    }
    internal override void Tick(float dt)
    {
        if(Held<=0)return;
        Held-=dt;
        Hero.PullTo(Net,72*dt);
    }
}

/// <summary>It moves only when the water moves.</summary>
internal sealed class Tidewalker(float x,float y,float life):Fiend("Tidebound",x,y,life)
{
    internal bool Flows=>ThirdFolk.SeaComesIn(Horde.Clock);
    internal override float Harm=>1;
    internal override Timing Blow=>new(.95f,.18f,1.1f);
    internal override Ground Cover=>new(global::Cover.Arc,54,1.15f);
    internal override bool Still=>!Flows || Awake<0;
    internal override bool Moves=>Flows;
    // It only begins a blow that can end before the water turns.
    internal override bool Wants(float far)=>Flows && far<48 && Horde.Clock%ThirdFolk.Breath<ThirdFolk.Breath/2-1.2f;
    internal override void Wander(float far,float dt){if(Flows && far>32)Approach(66,dt);}
}

/// <summary>The sea is gone, so it swims in the fog. The fog parts in a line before it comes.</summary>
internal sealed class FogSwimmer(float x,float y,float life):Fiend("Eel",x,y,life)
{
    internal override Timing Blow=>new(1,.42f,1.15f);
    internal override Ground Cover=>new(global::Cover.Line,150,15);
    internal override bool Hidden=>Body.Attack<=0 || Warning;
    internal override bool Wants(float far)=>far<136;
    internal override void Wander(float far,float dt)
    {
        if(far<62)Walk(-Aim,74,dt);
        else if(far>120)Approach(70,dt);
        else Walk(new(-Aim.Y,Aim.X),58,dt);
    }
    internal override void Lunge(float dt)=>Walk(Aim,150/Blow.Strike,dt);
    internal override bool Covers(Vector2 spot,float spare=0)=>base.Covers(spot,spare) && (spare>0 || Vector2.Distance(spot,Body.Enemy)<21);
    internal override (Vector2,Ground) Marked=>Charged(21);
}

/// <summary>She sings to the deep. The voice is one that the town forgot. A shield stops it.</summary>
internal sealed class Songstress(float x,float y,float life):Fiend("Siren",x,y,life)
{
    internal const float Hears=112;
    internal override int[] Choices=>new[]{Wit.At,Wit.Late};
    internal override bool Magic=>true;
    // A wall does not stop a song.
    internal override bool Through=>true;
    internal override bool Moves=>false;
    internal override Timing Blow=>new(1.1f,1.3f,1.3f);
    internal override Ground Cover=>new(global::Cover.Ring,34);
    internal override float Sight=>150;
    internal override bool Wants(float far)=>far<Hears;
    internal override void Wander(float far,float dt){}
    internal bool Shielded=>Hero.Blocks(Body.Enemy-Hero.Feet,World.Gear);
    internal override void Lunge(float dt)
    {
        // The pull is weaker than a traveller who walks away.
        if(Gap.Length()<Hears && Gap.Length()>22 && !Shielded)Hero.PullTo(Body.Enemy,78*dt);
    }
    internal override bool Threatens(Vector2 spot)=>(Warning || Striking) && Vector2.Distance(spot,Body.Enemy)<62;
}

/// <summary>Wrapped in names, to hold a shape that is not its own. Each hit tears one off. After the last one it goes wild.</summary>
internal sealed class NamedDead(float x,float y,float life):Fiend("Mummy",x,y,life)
{
    internal int Names=>(int)MathF.Ceiling(Body.Life)-1;
    internal bool Wild=>Body.Life<=1;
    internal override int Rank=>Wild?1:0;
    internal override float Harm=>Wild?1:.5f;
    internal override Timing Blow=>Wild?new(.72f,.14f,.5f):new(1,.16f,.9f);
    internal override Ground Cover=>Wild?new(global::Cover.Arc,50,1.3f):new(global::Cover.Arc,44,.9f);
    internal override float Pause=>Wild?.2f:.6f;
    internal override bool Wants(float far)=>far<(Wild?46:40);
    internal override void Wander(float far,float dt){if(far>28)Approach(Wild?78:38,dt);}
}

/// <summary>Too many arms, and it is still building the city. It puts up a wall behind you, then it swings.</summary>
internal sealed class SandMason(float x,float y,float life):Fiend("Sand Wraith",x,y,life)
{
    bool built;
    internal override Timing Blow=>new(1.2f,.16f,1);
    internal override Ground Cover=>new(global::Cover.Arc,58,.8f);
    internal override bool Wants(float far)=>far<54;
    internal override void Wander(float far,float dt){if(far>34)Approach(48,dt);}
    internal override void Tick(float dt)
    {
        if(!Warning){built=false;return;}
        if(built || Ready<Follows)return;
        built=true;
        Horde.Traces.Add(new("wall",Hero.Feet+Aim*38,new(-Aim.Y,Aim.X),88,7,.45f,2.4f));
    }
}

/// <summary>The doors are too tall and too thin for people. They fit this. A hand comes first.</summary>
internal sealed class Doorway(float x,float y,float life):Fiend("Tall One",x,y,life)
{
    internal const float Unfolds=1.5f,Arm=42;
    internal bool Unfolding=>Awake<Unfolds;
    internal override float Harm=>1;
    internal override float Sight=>140;
    internal override int Rank=>Unfolding?1:0;
    internal override bool Hidden=>Unfolding;
    internal override Timing Blow=>new(1.15f,.16f,1.3f);
    internal override Ground Cover=>new(global::Cover.Spot,29);
    internal override bool Wants(float far)=>!Unfolding && far<62;
    internal override void Wander(float far,float dt){if(!Unfolding && far>40)Approach(52,dt);}
    internal override Vector2 Seek()=>Body.Enemy+Encounter.Unit(base.Seek()-Body.Enemy)*Arm;
}

/// <summary>A blue and gold beetle that takes names off the walls. Now and then it stops to eat.</summary>
internal sealed class Scraper(float x,float y,float life):Fiend("Scarab",x,y,life)
{
    readonly float hunger=x*.37f%3.4f;
    internal bool Eating=>(Horde.Clock+hunger)%3.4f<.9f;
    internal override Timing Blow=>new(.6f,.14f,.75f);
    internal override Ground Cover=>new(global::Cover.Arc,29,1);
    internal override bool Wants(float far)=>far<26 && !Eating;
    internal override void Wander(float far,float dt){if(far>20 && !Eating)Approach(66,dt);}
}

/// <summary>The big one rolls the stolen names into a ball, and rolls the ball at you.</summary>
internal sealed class GreatScraper(float x,float y,float life):Fiend("Great Scarab",x,y,life)
{
    internal const float Ball=19;
    internal override float Harm=>1;
    internal override Timing Blow=>new(1.15f,.95f,1.1f);
    internal override Ground Cover=>new(global::Cover.Line,196,17);
    internal override bool Wants(float far)=>far is >46 and <170;
    internal override void Wander(float far,float dt)
    {
        if(far<78)Walk(-Aim,40,dt);else if(far>140)Approach(40,dt);
    }
    /// <summary>Where the ball is now.</summary>
    internal Vector2 Rolls=>Body.Enemy+Aim*(32+(Cover.Far-32)*(Striking?Swept:0));
    internal override bool Covers(Vector2 spot,float spare=0)=>base.Covers(spot,spare) && (spare>0 || Vector2.Distance(spot,Rolls)<Ball+4);
    // The ball starts in front of it.
    internal override (Vector2,Ground) Marked=>(Body.Enemy+Aim*17,Cover with {Far=Cover.Far-17});
}

/// <summary>It stands frozen while you look at it. The ice creaks each time it moves.</summary>
internal sealed class Statue(float x,float y,float life):Fiend("Frost Guard",x,y,life)
{
    internal bool Watched
    {
        get{
            float a=Hero.Facing*MathF.PI/4;
            return Vector2.Dot(new(MathF.Cos(a),MathF.Sin(a)),-Encounter.Unit(Gap))>.4f && Gap.Length()<190;
        }
    }
    // It has one plan: your back.
    internal override int[] Choices=>Array.Empty<int>();
    internal override Timing Blow=>new(1,.16f,.9f);
    internal override Ground Cover=>new(global::Cover.Arc,50,.95f);
    internal override bool Still=>Watched;
    internal override bool Moves=>!Watched;
    internal override bool Wants(float far)=>!Watched && far<44;
    internal override void Wander(float far,float dt){if(!Watched && far>32)Approach(66+18*Math.Max(0,Knows(Habit.Turns)),dt);}
}

/// <summary>It follows the shape under the ice, never you. You are only in the way.</summary>
internal sealed class Tunneler(float x,float y,float life):Fiend("Burrower",x,y,life)
{
    const float Run=210;
    internal override float Harm=>1;
    internal override Timing Blow=>new(1.15f,.85f,1.3f);
    internal override Ground Cover=>new(global::Cover.Line,Run,15);
    internal override bool Hidden=>Body.Attack<=0 || Warning;
    internal override bool Wants(float far)=>far is >50 and <165;
    internal override void Wander(float far,float dt)
    {
        if(far<66)Walk(-Aim,62,dt);else if(far>140)Approach(62,dt);else Walk(new(Aim.Y,-Aim.X),40,dt);
    }
    internal override void Lunge(float dt)=>Walk(Aim,Run/Blow.Strike,dt);
    internal override bool Covers(Vector2 spot,float spare=0)=>base.Covers(spot,spare) && (spare>0 || Vector2.Distance(spot,Body.Enemy)<24);
    internal override (Vector2,Ground) Marked=>Charged(24);
}

/// <summary>It carries ice back to close the holes, because it is afraid of what is below.</summary>
internal sealed class Mender(float x,float y,float life):Fiend("Troll",x,y,life)
{
    /// <summary>It throws the block at someone far away, and swings at someone close.</summary>
    internal bool Throws;
    internal override float Harm=>1;
    internal override Timing Blow=>new(1.2f,.2f,1.35f);
    internal override Ground Cover=>Throws?new(global::Cover.Spot,31):new(global::Cover.Arc,54,1.15f);
    internal override bool Wants(float far)
    {
        Throws=far>60-10*Knows(Habit.Distance);
        return Window==null && (far<46 || far is >72 and <150);
    }
    /// <summary>The nearest window that somebody shot into the ice.</summary>
    Encounter.Hole Window=>Horde.Battle.Holes.MinBy(h=>Vector2.Distance(h.At,Body.Enemy));
    // It knows what is below, so it never falls in.
    internal override bool Floats=>true;
    // An open hole is worse than a traveller. It drops everything.
    internal override void Tick(float dt){if(Window!=null)Body.Attack=0;}
    internal override void Wander(float far,float dt)
    {
        if(Window is not {} hole){if(far>36)Approach(38,dt);return;}
        if(Vector2.Distance(hole.At,Body.Enemy)>26)Walk(Horde.Steer(Body.Enemy,hole.At),74,dt);
        else if((hole.Shut+=dt/Encounter.ShutSeconds)>=1)Horde.Battle.Holes.Remove(hole);
    }
}

/// <summary>A light under the ice. It follows below your feet, and comes up when you stop.</summary>
internal sealed class UnderIce(float x,float y,float life):Fiend("Wisp",x,y,life)
{
    float stopped;
    internal override Timing Blow=>new(.95f,.18f,1.25f);
    internal override Ground Cover=>new(global::Cover.Spot,28);
    internal override bool Hidden=>Body.Attack<=0 || Warning;
    internal override bool Magic=>true;
    // It lives down there.
    internal override bool Floats=>true;
    internal override void Tick(float dt)
    {
        stopped=Hero.Moving?0:stopped+dt;
        if(Warning)Walk(Encounter.Unit(Target-Body.Enemy),Math.Min(120,Vector2.Distance(Target,Body.Enemy)*8),dt);
    }
    internal override bool Wants(float far)=>far<40 && (stopped>.4f || Awake>5);
    internal override void Wander(float far,float dt){if(far>5)Approach(Math.Min(82,far*4),dt);}
    internal override void Over()=>Awake=0;
}
