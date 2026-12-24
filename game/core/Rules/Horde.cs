using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

/// <summary>The ground that a blow covers.</summary>
internal enum Cover {None,Line,Arc,Ring,Spot}

/// <param name="Far">The length of a line, or the radius of an arc, a ring or a spot.</param>
/// <param name="Wide">Half the width of a line, or half the angle of an arc.</param>
/// <param name="Near">The ground closer than this stays safe in an arc or a ring.</param>
internal readonly record struct Ground(Cover Shape,float Far=0,float Wide=0,float Near=0);

/// <param name="Warn">Seconds of warning before the blow.</param>
/// <param name="Strike">Seconds in which the blow can land.</param>
/// <param name="After">Seconds in which the enemy stands open.</param>
internal readonly record struct Timing(float Warn,float Strike,float After)
{
    internal float Length=>Warn+Strike+After;
}

/// <summary>A regular enemy. A kind says how it moves, what its blow covers and how long it warns.
/// The horde runs the clock, keeps the warnings fair, and carries what the enemies learn.</summary>
internal abstract class Fiend
{
    internal readonly string Kind;
    internal readonly Foe Body;
    internal readonly float MaxLife;
    protected Fiend(string kind,float x,float y,float life)
    {
        Kind=kind;MaxLife=life;
        Body=new(){Enemy=new(x,y),Life=life};
    }
    internal Horde Horde;
    internal Wit Wit;
    /// <summary>When it strikes and when it steps away. Only a kind with choices has one.</summary>
    internal Poise Poise;
    internal Wit.Choice Pick;
    /// <summary>The way it means to strike, and the spot it aims at.</summary>
    internal Vector2 Aim=Vector2.UnitY,Target;
    /// <summary>Where the blow began.</summary>
    internal Vector2 From;
    internal float Rest=.5f,Hold,Awake=-1;
    internal bool Struck,Noted,Fell;

    internal abstract Timing Blow {get;}
    internal abstract Ground Cover {get;}
    /// <summary>The choices that this kind can use. None for a kind with only one way to fight.</summary>
    internal virtual int[] Choices=>new[]{Wit.At,Wit.West,Wit.East,Wit.Late};
    internal virtual float Sight=>165;
    internal virtual float Harm=>.5f;
    /// <summary>The part of the warning in which the aim still follows.</summary>
    internal virtual float Follows=>.5f;
    /// <summary>A shield stops all of it.</summary>
    internal virtual bool Magic=>false;
    /// <summary>Nobody can hit it now, and nobody bumps into it.</summary>
    internal virtual bool Hidden=>false;
    /// <summary>A blade can hurt it now.</summary>
    internal virtual bool Bare=>!Hidden;
    /// <summary>It never strikes, so lock-on leaves it alone.</summary>
    internal virtual bool Harmless=>false;
    /// <summary>It walks around things that stand in its way.</summary>
    internal virtual bool Moves=>true;
    /// <summary>It can step away from a blade.</summary>
    internal virtual bool Steps=>false;
    /// <summary>A strong blow or a whip can push and pull it.</summary>
    internal virtual bool Light=>Moves;
    /// <summary>It can strike past things that stand in the way.</summary>
    internal virtual bool Through=>false;
    /// <summary>It needs no turn, because its blow does not depend on the others.</summary>
    internal virtual bool Alone=>false;
    internal virtual float LateBy=>Wit.Hold;
    internal virtual float Pause=>.5f;
    /// <summary>The drawing. An art name may differ from the kind.</summary>
    internal virtual string Art=>Kind;
    internal virtual int Rank=>0;
    internal virtual int Lift=>0;
    /// <summary>It never falls into a hole in the ice.</summary>
    internal virtual bool Floats=>Lift>0;
    /// <summary>It holds one frame, because it does not move at all.</summary>
    internal virtual bool Still=>Awake<0;

    internal bool Warning=>Body.Attack>Blow.Strike+Blow.After;
    internal bool Striking=>Body.Attack>Blow.After && !Warning;
    internal bool Open=>Body.Attack>0 && Body.Attack<=Blow.After;
    internal float Ready=>Warning?1-(Body.Attack-Blow.Strike-Blow.After)/Blow.Warn:0;
    internal float Swept=>Striking?1-(Body.Attack-Blow.After)/Blow.Strike:Open?1:0;

    protected Visit World=>Horde.World;
    protected StreetRun Hero=>Horde.World.Hero;
    protected float Knows(int habit)=>Horde.World.HabitOf(habit);
    /// <summary>Where it believes the traveller is.</summary>
    protected Vector2 Feet=>Horde.Eyes;
    protected Vector2 Gap=>Feet-Body.Enemy;
    protected void Walk(Vector2 way,float speed,float dt)=>Body.Enemy=Horde.Step(Body.Enemy,Body.Enemy+way*speed*dt);
    protected void Approach(float speed,float dt)=>Walk(Horde.Steer(Body.Enemy,Feet),speed,dt);

    /// <summary>Whether it wants to strike from here.</summary>
    internal abstract bool Wants(float far);
    /// <summary>One moment without a blow.</summary>
    internal abstract void Wander(float far,float dt);
    /// <summary>One moment of the blow itself.</summary>
    internal virtual void Lunge(float dt){}
    /// <summary>The blow has landed on the traveller.</summary>
    internal virtual void Landed(bool guarded){}
    /// <summary>The blow is over and it may move again.</summary>
    internal virtual void Over(){}
    /// <summary>Every moment, also while it strikes.</summary>
    internal virtual void Tick(float dt){}
    /// <summary>A clean hit of the needle.</summary>
    internal virtual void Bared(){}
    /// <summary>Every moment after its fight.</summary>
    internal virtual void Lie(StreetRun hero,Inventory gear,float dt){}
    /// <summary>It has just been beaten.</summary>
    internal virtual void Beaten(){}
    /// <summary>The spot that a new blow aims at.</summary>
    internal virtual Vector2 Seek()=>Wit.Spot(Pick,Body.Enemy,Feet);

    /// <summary>Whether the blow covers this spot, with some room to spare.</summary>
    internal virtual bool Covers(Vector2 spot,float spare=0)
    {
        var gap=spot-Body.Enemy;
        float far=gap.Length();
        switch(Cover.Shape){
            case global::Cover.Line:
                float along=Vector2.Dot(gap,Aim),off=Math.Abs(gap.X*Aim.Y-gap.Y*Aim.X);
                return along>-8-spare && along<Cover.Far+spare && off<Cover.Wide+spare;
            case global::Cover.Arc:
                if(far<Cover.Near-spare || far>Cover.Far+spare)return false;
                return far<1 || Vector2.Dot(gap,Aim)>=far*MathF.Cos(Math.Min(MathF.PI,Cover.Wide+spare/40));
            case global::Cover.Ring:return far<Cover.Far+spare && far>Cover.Near-spare;
            case global::Cover.Spot:return Vector2.Distance(spot,Target)<Cover.Far+spare;
        }
        return false;
    }
    /// <summary>Whether a blow that is on its way could land on this spot. The checks and the practice players ask.</summary>
    internal virtual bool Threatens(Vector2 spot)=>(Warning && Ready>=Follows*.9f || Striking) && Covers(spot,8);
}

/// <summary>Something that a creature leaves on the ground: a wall of sand, a net, a burning line.</summary>
internal sealed class Trace(string kind,Vector2 at,Vector2 way,float length,float wide,float warn,float seconds)
{
    internal readonly string Kind=kind;
    internal Vector2 At=at;
    internal readonly Vector2 Way=way;
    internal readonly float Length=length,Wide=wide,Warn=warn,Seconds=seconds;
    internal float Age;
    internal bool Harmful=>Age>Warn && Age<Seconds;
    internal bool Holds(Vector2 p,float spare=0)
    {
        var gap=p-At;
        return Math.Abs(Vector2.Dot(gap,Way))<Length/2+spare && Math.Abs(gap.X*Way.Y-gap.Y*Way.X)<Wide+spare;
    }
}

/// <summary>A group of regular enemies in a hall or on a road.</summary>
internal sealed class Horde
{
    internal readonly List<Fiend> Pack=new();
    internal readonly List<Trace> Traces=new();
    internal readonly Visit World;
    internal readonly Encounter Battle;
    internal readonly Func<Vector2,Vector2,Vector2> Step,Steer;
    readonly Func<Vector2,Vector2,bool> sight;
    readonly int together;
    /// <summary>Seconds since the fight began. Everything with a rhythm follows it.</summary>
    internal float Clock {get;private set;}
    /// <summary>The distance that a creature takes for true while something solid hides the traveller.</summary>
    const float Behind=400;
    bool begun;
    float swing,lull,facing;
    int chain;

    /// <param name="step">Move from one point to another as far as the ground allows.</param>
    /// <param name="together">How many may strike at the same time.</param>
    internal Horde(Visit world,Encounter battle,Func<Vector2,Vector2,Vector2> step,Func<Vector2,Vector2,Vector2> steer,
        Func<Vector2,Vector2,bool> sight,int together,params Fiend[] pack)
    {
        (World,Battle,Step,Steer,this.sight,this.together)=(world,battle,step,steer,sight,together);
        battle.Unnoticed=foe=>Of(foe)?.Harmless==true;
        foreach(var one in pack)Add(one);
        // The cold takes them all, also one that nothing can push.
        battle.Mortal=foe=>Of(foe)!=null;
        battle.Bared=foe=>Of(foe)?.Bared();
    }
    internal void Add(Fiend one)
    {
        one.Horde=this;
        if(one.Choices.Length>0){one.Wit=new(World,one.Kind,one.Choices);one.Poise=new(World,one.Kind,one.Steps,(from,to)=>Step(from,to));}
        Pack.Add(one);
        Battle.Foes=Pack.Select(f=>f.Body).ToArray();
    }
    internal Fiend Of(Foe foe)=>Pack.Find(f=>f.Body==foe);
    internal bool Reachable(Foe foe)=>Of(foe)?.Bare==true;
    /// <summary>A lunge reaches one that a blade cannot.</summary>
    internal bool Lunged(Foe foe)=>Of(foe)?.Bare==false;
    internal bool Movable(Foe foe)=>Of(foe)?.Light==true;
    internal bool Floats(Foe foe)=>Of(foe)?.Floats==true;
    internal string KindOf(Foe foe)=>Of(foe)?.Kind ?? "";
    internal Vector2 Eyes=>Battle.Seen(World.Hero.Feet);
    internal bool Threatens(Vector2 spot)=>Pack.Exists(f=>f.Body.Life>0 && f.Threatens(spot)) || Traces.Exists(t=>t.Age<t.Seconds && t.Holds(spot,7));
    bool Taken(Fiend but)=>!but.Alone && Pack.Count(f=>f!=but && !f.Alone && f.Body.Life>0 && f.Body.Attack>f.Blow.After)>=together;
    /// <summary>Whether something solid is within a step of this spot.</summary>
    internal bool Walled(Vector2 p)
    {
        for(int i=0;i<4;i++){
            var to=p+new Vector2(i==0?26:i==1?-26:0,i==2?26:i==3?-26:0);
            if(Vector2.Distance(Step(p,to),to)>3)return true;
        }
        return false;
    }

    internal void Tick(StreetRun hero,Inventory gear,float dt)
    {
        Clock+=dt;
        Watch(hero,dt);
        bool wary=Wary(hero,gear);
        for(int i=0;i<Pack.Count;i++){
            var one=Pack[i];
            var f=one.Body;
            f.Below=one.Hidden || f.Walked;
            f.Flash=Math.Max(0,f.Flash-dt);
            if(f.Life>0 && (one.Bare || f.Pierced && !one.Hidden || f.Shown>0) && Battle.Strike(f,hero,gear,Encounter.Unit(f.Enemy-hero.Feet)) && !begun){begun=true;World.Learn(Habit.Waits,-1);}
            one.Poise?.Look(f.Life,one.MaxLife,dt);
            if(f.Life<=0){
                if(f.Walked)one.Aim=f.Away;
                one.Lie(hero,gear,dt);
                if(one.Fell)continue;
                one.Fell=true;
                // A death in the ice teaches nothing.
                if(!f.Dreamless && f.Frozen<=0)one.Wit?.Result(one.Pick,0);
                // One that walks away leaves nothing behind.
                if(!f.Walked && !f.Sat)one.Beaten();
                continue;
            }
            // Held Breath stops them all where they are. Ice stops one.
            if(dt<=0 || f.Frozen>0)continue;
            var feet=Eyes;
            float far=Vector2.Distance(feet,f.Enemy);
            if(one.Awake<0){
                if((Battle.Unseen || far>one.Sight*hero.Sight(gear)) && f.Flash<=0)continue;
                one.Awake=0;
            }
            float pace=Battle.Pace(f,dt);
            one.Awake+=dt;
            one.Rest=Math.Max(0,one.Rest-pace);
            // They wait for one they cannot see.
            if(Battle.Unseen && f.Attack<=0)continue;
            one.Tick(pace);
            if(f.Attack>0)Act(one,hero,gear,pace);
            else if(Ready(one,far,feet) is var can && (one.Poise?.Between(f,can,f.Life/one.MaxLife,pace) ?? can) && Battle.Starts(f))Begin(one,hero,gear);
            else if(one.Poise?.Stepping>0)one.Aim=Encounter.Unit(feet-f.Enemy);
            else{
                one.Aim=Encounter.Unit(feet-f.Enemy);
                // They have seen the third swing too often, so they are already gone.
                if(wary && one.Moves && !one.Hidden && far<62){f.Enemy=Step(f.Enemy,f.Enemy-one.Aim*95*pace);continue;}
                // Something solid in between stops every blow. Walk around it first.
                // It walks as it does towards someone far away, so each kind keeps its own pace.
                one.Wander(one.Moves && far>12 && !sight(f.Enemy,feet)?Math.Max(far,Behind):far,pace);
            }
        }
        if(dt<=0)return;
        foreach(var trace in Traces){
            trace.Age+=dt;
            if(trace.Harmful && trace.Holds(hero.Feet) && Battle.Impact<=0)
                Battle.ResolveHit(hero,gear,Encounter.Unit(trace.At-hero.Feet),Encounter.AttackKind.Melee,.5f);
        }
        Traces.RemoveAll(t=>t.Age>t.Seconds+.4f);
        Spread();
    }
    bool Ready(Fiend one,float far,Vector2 feet)=>one.Rest<=0 && one.Wants(far) && !Taken(one) && (one.Through || sight(one.Body.Enemy,feet));
    int begins;
    /// <summary>With the warrior sword, one who always ends with the thrust teaches them to step back from it.</summary>
    internal bool Wary(StreetRun hero,Inventory gear)=>gear.Item(Inventory.WeaponSlot)=="sword" && hero.ThrustComes && World.HabitOf(Habit.Swings)>.15f;
    void Begin(Fiend one,StreetRun hero,Inventory gear)
    {
        one.Struck=one.Noted=false;
        one.Pick=one.Wit?.Choose(one.Body,one.Body.Life/one.MaxLife);
        one.Hold=one.Pick?.Late==true?one.LateBy:0;
        // One who always waits with the rapier up gets every second blow late.
        if(gear.Item(Inventory.WeaponSlot)=="rapier" && World.HabitOf(Habit.Waits)>.3f && begins++%2==0)one.Hold=Math.Max(one.Hold,one.LateBy);
        one.From=one.Body.Enemy;
        one.Target=one.Seek();
        one.Aim=Encounter.Unit(one.Target-one.Body.Enemy);
        one.Body.Attack=one.Blow.Length;
        facing=hero.Facing*MathF.PI/4;
        World.Learn(Habit.Turns,Vector2.Dot(new(MathF.Cos(facing),MathF.Sin(facing)),-one.Aim)<-.2f?1:-1);
        World.Learn(Habit.Distance,Vector2.Distance(hero.Feet,one.Body.Enemy)/80-1);
        World.Learn(Habit.Walls,Walled(hero.Feet)?1:-1);
        if(!begun){begun=true;World.Learn(Habit.Waits,1);}
    }
    void Act(Fiend one,StreetRun hero,Inventory gear,float dt)
    {
        var f=one.Body;
        if(one.Warning && one.Ready<one.Follows){
            one.Target=one.Seek();
            one.Aim=Encounter.Unit(one.Target-f.Enemy);
            stood[one]=hero.Feet;
        }
        f.Facing=((int)MathF.Round(MathF.Atan2(one.Aim.Y,one.Aim.X)*4/MathF.PI)+8)%8;
        // A late strike stops for a moment at the end of its warning, with the warning still in sight.
        if(one.Hold>0 && one.Warning && f.Attack-dt<=one.Blow.Strike+one.Blow.After+.02f){one.Hold-=dt;return;}
        f.Attack=Math.Max(0,f.Attack-dt);
        if(one.Striking){
            one.Lunge(dt);
            if(!one.Struck && one.Harm>0 && one.Covers(hero.Feet)){
                one.Struck=true;
                one.Wit?.Result(one.Pick,1);
                float hearts=hero.Hearts;
                bool guarded=Battle.ResolveHit(hero,gear,Encounter.Unit(f.Enemy-hero.Feet),
                    one.Magic?Encounter.AttackKind.Projectile:Encounter.AttackKind.Melee,one.Harm);
                if(hero.Hearts<hearts)one.Poise?.Hit();
                World.Learn(Habit.Guards,guarded?1:-1);
                one.Landed(guarded);
            }
        }
        if(!one.Warning && !one.Striking && !one.Noted){
            one.Noted=true;
            one.Wit?.Result(one.Pick,0);
            var from=stood.GetValueOrDefault(one,one.Target);
            if(!one.Struck)World.Learn(Habit.DodgeSide,Vector2.Dot(hero.Feet-from,Wit.Across(one.Aim))/24);
            World.Learn(Habit.Stands,one.Struck || Vector2.Distance(hero.Feet,from)<6?1:-1);
        }
        if(f.Attack>0)return;
        one.Rest=one.Pause;
        one.Over();
    }
    // Where the traveller stood when each aim was fixed.
    readonly Dictionary<Fiend,Vector2> stood=new();
    // How many swings this traveller makes in a row.
    void Watch(StreetRun hero,float dt)
    {
        if(hero.SwingTime>swing){chain++;lull=0;}
        swing=hero.SwingTime;
        lull+=dt;
        if(chain==0 || lull<.75f)return;
        World.Learn(Habit.Swings,Math.Min(chain,4)/1.5f-1.667f);
        chain=0;
    }
    void Spread()
    {
        for(int i=0;i<Pack.Count;i++)for(int j=0;j<i;j++){
            var a=Pack[i];var b=Pack[j];
            if(a.Body.Life<=0 || b.Body.Life<=0 || a.Hidden || b.Hidden || a.Body.Attack>0 && b.Body.Attack>0 || a.Body.Frozen>0 || b.Body.Frozen>0)continue;
            var gap=a.Body.Enemy-b.Body.Enemy;
            if(gap.Length()>=36)continue;
            var push=Encounter.Unit(gap)*Math.Min(2,36-gap.Length())*.5f;
            // One that strikes stands still, and the other makes room, so nobody hides a warning.
            if(a.Body.Attack<=0)a.Body.Enemy=Step(a.Body.Enemy,a.Body.Enemy+push);
            if(b.Body.Attack<=0)b.Body.Enemy=Step(b.Body.Enemy,b.Body.Enemy-push);
        }
    }

    /// <summary>A horde in a hall. The furniture of the hall stops its steps.</summary>
    internal static Horde InHall(Visit world,int together,params Fiend[] pack)
    {
        foreach(var one in pack)one.Body.Enemy=world.Clear(one.Body.Enemy);
        return new(world,world.Hero.Fight,(_,to)=>world.Ground(to),world.Chase,world.ClearWay,together,pack);
    }
}

/// <summary>A horde that holds one road.</summary>
internal sealed class RoadHorde:RoadBand
{
    internal readonly Horde Horde;
    internal RoadHorde(Visit visit,int together,params Fiend[] pack)
    {
        Battle=new Encounter{Boundary=visit.RoadPoint,Foes=Array.Empty<Foe>()};
        foreach(var one in pack)one.Body.Enemy=visit.RoadPoint(one.Body.Enemy);
        Horde=new(visit,Battle,visit.RoadStep,visit.RoadSteer,visit.RoadSight,together,pack);
        Battle.Pattern=Horde.Tick;
        Battle.SignatureAllowed=Horde.Reachable;
        Battle.LungeOnly=Horde.Lunged;
        Battle.Movable=Horde.Movable;
        Battle.KindOf=Horde.KindOf;
        Battle.Floats=Horde.Floats;
        Battle.Armoured=Horde.Lunged;
        Battle.Icy=visit.Progress.Area is "frostroad" or "whitewood" or "watch" or "frostpass" or "caverns" or "glacier";
    }
}
