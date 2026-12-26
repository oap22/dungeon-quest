using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

/// <summary>One creature of the Weald and what it is about to do.</summary>
internal sealed class Wild(string kind,Foe body)
{
    internal readonly string Kind=kind;
    internal readonly Foe Body=body;
    internal readonly float MaxLife=body.Life;
    /// <summary>The way it faces or strikes, and the ground it means to hit.</summary>
    internal Vector2 Aim=Vector2.UnitX,Target=body.Enemy;
    internal float Rest=.5f,Daze,Above;
    internal bool Buried=kind=="Rootling",Fell;
    /// <summary>One wolf of a pack never attacks. It only watches.</summary>
    internal bool Watcher;
    /// <summary>A sporecap lies still until somebody comes near.</summary>
    internal bool Asleep=kind=="Sporecap";
    /// <summary>A rootling that stands up copies the traveller.</summary>
    internal Mimic Copy;
    internal Wit Wit;
    /// <summary>When it strikes and when it steps away. A rootling copies the traveller instead, and a watcher does neither.</summary>
    internal Poise Poise;
    internal Wit.Choice Pick;
    /// <summary>Seconds that a late strike still holds its warning.</summary>
    internal float Hold;
    /// <summary>Where the countdown starts. A rootling gives a full second to step away.</summary>
    internal float Lead=>Kind=="Rootling"?Wilds.Strike+1.1f:Wilds.Windup;
    internal bool Warning=>Body.Attack>Wilds.Strike;
    internal bool Striking=>Body.Attack is >Wilds.Spent and <=Wilds.Strike;
}
/// <summary>Poison dust that a sporecap leaves behind.</summary>
internal sealed class Dust(Vector2 at,float radius,float seconds,Wild from=null)
{
    internal readonly Wild From=from;
    internal readonly Wit.Choice Pick=from?.Pick;
    internal bool Hurt;
    internal readonly Vector2 At=at;
    internal readonly float Radius=radius,Seconds=seconds;
    internal float Age;
    internal bool Harmful=>Age>.25f && Age<Seconds-.4f;
}

/// <summary>Pack behaviour on a road or in a hall. An attack counts down: warning, strike, then a pause to hit back.</summary>
internal sealed class Wilds
{
    internal const float Windup=2.4f,Strike=1.65f,Spent=1.15f;
    internal const float Locked=2.08f,ForgetSeconds=14;
    internal const float DeathCloud=46,PuffCloud=56,BurstReach=25;
    internal readonly Wild[] Pack;
    internal readonly List<Dust> Clouds=new();
    readonly Visit world;
    readonly Encounter battle;
    readonly Func<Vector2,Vector2,Vector2> step;
    readonly Func<Vector2,Vector2,Vector2> steer;
    readonly Func<Vector2,Vector2,bool> sight;
    readonly Action<Foe> blade;
    readonly Func<Vector2,Vector2> rise;
    float breath,hearts;
    bool begun;
    // The shot in the air and who sent it.
    Wild shooter;
    Wit.Choice loosed;
    bool returned,guarded;

    /// <param name="step">Move from one point to another as far as the ground allows.</param>
    /// <param name="blade">Test the hero's swing against one creature.</param>
    /// <param name="rise">Where a tunnel may break the floor. Without it, a rootling follows the ground above.</param>
    internal Wilds(Visit world,Encounter battle,IEnumerable<Wild> pack,Func<Vector2,Vector2,Vector2> step,
        Func<Vector2,Vector2,Vector2> steer,Func<Vector2,Vector2,bool> sight,Action<Foe> blade,Func<Vector2,Vector2> rise=null)
    {
        this.world=world;this.battle=battle;this.step=step;this.steer=steer;this.sight=sight;this.blade=blade;this.rise=rise;
        Pack=pack.ToArray();
        foreach(var one in Pack)one.Wit=one.Kind=="Rootling"?new(world,one.Kind,Wit.At,Wit.West,Wit.East):new(world,one.Kind);
        if(Pack.Count(w=>w.Kind=="Briarwolf")>1)Pack.Last(w=>w.Kind=="Briarwolf").Watcher=true;
        // A sleeper and a log have no feet for a quick step. They only choose the moment.
        foreach(var one in Pack)if(one.Kind!="Rootling" && !one.Watcher)one.Poise=new(world,one.Kind,one.Kind is "Briarwolf" or "Archer",step);
        battle.Unnoticed=foe=>Array.Exists(Pack,w=>w.Body==foe && w.Asleep);
        hearts=world.Hero.Hearts;
    }
    internal static Vector2 Unit(Vector2 v)=>Encounter.Unit(v);
    internal bool Reachable(Foe foe)=>Array.Exists(Pack,w=>w.Body==foe && !w.Buried);
    // One creature commits at a time, two in a larger pack, so every warning can be read.
    bool Taken(Wild but)=>Pack.Count(w=>w!=but && w.Body.Life>0 && (w.Copy!=null?w.Copy.Warning:w.Body.Attack>Spent))>=(Pack.Length>2?2:1);
    /// <summary>Light holds every small foe still, and drives a rootling out of the ground.</summary>
    internal void Dazzle(float seconds)
    {
        foreach(var one in Pack)if(one.Body.Life>0){
            if(one.Buried){one.Buried=false;one.Above=.8f;if(rise!=null)one.Body.Enemy=rise(one.Body.Enemy);}
            one.Daze=seconds;one.Body.Attack=0;
        }
    }

    /// <summary>Whether a blow that is on its way could land on this spot. The checks and the practice players ask.</summary>
    internal bool Threatens(Vector2 spot)
    {
        foreach(var one in Pack){
            if(one.Body.Life<=0)continue;
            if(one.Copy?.Threatens(spot)==true)return true;
            var gap=spot-one.Body.Enemy;
            if(one.Kind=="Rootling" && one.Buried && one.Warning && gap.Length()<BurstReach+10)return true;
            if(one.Kind=="Briarwolf" && (one.Warning && one.Body.Attack<Locked || one.Striking)){
                float along=Vector2.Dot(gap,one.Aim),off=Math.Abs(gap.X*one.Aim.Y-gap.Y*one.Aim.X);
                if(along>-12 && along<128 && off<27)return true;
            }
        }
        return Clouds.Exists(c=>((spot-c.At)*new Vector2(1,1.5f)).Length()<c.Radius+6);
    }
    internal void Tick(StreetRun hero,Inventory gear,float dt)
    {
        Watch(hero);
        // A drink is easy to hear. It wakes the sleepers.
        bool drank=hero.Hearts>hearts+.4f;
        hearts=hero.Hearts;
        foreach(var one in Pack){
            var f=one.Body;
            f.Below=one.Buried || f.Walked;
            f.Flash=Math.Max(0,f.Flash-dt);
            float whole=f.Life;
            if(f.Life>0 && !one.Buried)blade(f);
            one.Poise?.Look(f.Life,one.MaxLife,dt);
            if(f.Life<whole){
                one.Asleep=false;
                if(!begun){begun=true;world.Learn(Habit.Waits,-1);}
            }
            if(f.Life<=0){
                if(!one.Fell && one.Kind=="Sporecap" && !f.Walked)Clouds.Add(new(f.Enemy,DeathCloud,2));
                // A death in the ice teaches nothing.
                if(!one.Fell && one.Pick!=null && !f.Dreamless && f.Frozen<=0)one.Wit.Result(one.Pick,0);
                one.Fell=true;
                if(f.Walked)one.Aim=f.Away;
                continue;
            }
            if(one.Daze>0 || f.Frozen>0 || battle.Unseen && f.Attack<=0){
                if(one.Daze>0){one.Daze-=dt;f.Attack=0;}
                // A copy that stood still doesn't catch up on the steps that it missed.
                one.Copy?.Wake(hero.Feet);
                continue;
            }
            float pace=battle.Pace(f,dt);
            one.Rest=Math.Max(0,one.Rest-pace);
            switch(one.Kind){
                case "Briarwolf":Prowl(one,hero,gear,pace);break;
                case "Rootling":Burrow(one,hero,gear,pace,dt);break;
                case "Sporecap":Creep(one,hero,pace,drank);break;
                default:Draw(one,hero,pace);break;
            }
        }
        // Held Breath stops the clock: nobody moves, not even aside.
        if(dt>0)Spread();
        bool choking=false;
        foreach(var cloud in Clouds){
            cloud.Age+=dt;
            var gap=(hero.Feet-cloud.At)*new Vector2(1,1.5f);
            choking|=cloud.Harmful && gap.Length()<cloud.Radius;
        }
        foreach(var cloud in Clouds)if(cloud.Age>=cloud.Seconds)cloud.From?.Wit.Result(cloud.Pick,cloud.Hurt?1:0);
        Clouds.RemoveAll(c=>c.Age>=c.Seconds);
        // In the dust you forget where you are.
        if(choking)world.Forgetting=ForgetSeconds;
        // Half a second of dust is a warning. More than that hurts.
        breath=choking?breath+dt:Math.Max(0,breath-dt*2);
        if(breath>.5f && battle.Impact<=0){
            var from=Clouds.Where(c=>c.Harmful).MinBy(c=>Vector2.DistanceSquared(c.At,hero.Feet));
            if(from!=null){from.Hurt=true;float had=hero.Hearts;battle.ResolveHit(hero,gear,Unit(from.At-hero.Feet),Encounter.AttackKind.Melee,.5f);if(hero.Hearts<had)from.From?.Poise?.Hit();}
            breath=0;
        }
    }
    void Bite(Wild one,StreetRun hero,Inventory gear)
    {
        float had=hero.Hearts;
        battle.ResolveHit(hero,gear,Unit(one.Body.Enemy-hero.Feet),Encounter.AttackKind.Melee,.5f);
        if(hero.Hearts<had)one.Poise?.Hit();
    }
    /// <summary>It may strike now. Does it?</summary>
    bool Moment(Wild one,bool can,float dt)=>one.Poise.Between(one.Body,can,one.Body.Life/one.MaxLife,dt) && battle.Starts(one.Body);
    void Walk(Wild one,Vector2 way,float far)=>one.Body.Enemy=step(one.Body.Enemy,one.Body.Enemy+way*far);

    /// <summary>Begin an attack: choose how, and note what the traveller shows.</summary>
    void Begin(Wild one,StreetRun hero)
    {
        one.Pick=one.Wit.Choose(one.Body,one.Body.Life/one.MaxLife);
        one.Hold=one.Pick.Late?Wit.Hold:0;
        one.Target=hero.Feet;
        one.Body.Attack=one.Lead;
        if(!begun){begun=true;world.Learn(Habit.Waits,1);}
        world.Learn(Habit.Distance,Vector2.Distance(hero.Feet,one.Body.Enemy)/80-1);
    }
    /// <summary>Count down. A late strike stops for a moment at the end of its warning, with the warning still in sight.</summary>
    float Count(Wild one,float dt)
    {
        var f=one.Body;
        float old=f.Attack;
        if(one.Hold>0 && old-dt<=Strike+.02f && old>Strike){one.Hold-=dt;return old;}
        f.Attack=Math.Max(0,old-dt);
        return old;
    }
    void Missed(Wild one,StreetRun hero)
    {
        world.Learn(Habit.DodgeSide,Vector2.Dot(hero.Feet-one.Target,Wit.Across(one.Aim))/24);
        world.Learn(Habit.Stands,Vector2.Distance(hero.Feet,one.Target)<6?1:-1);
        one.Wit.Result(one.Pick,0);
    }

    // Wolves circle at a distance, spring in a straight line and stand still for a moment after.
    // They keep the distance that this traveller does not like. One of them only watches.
    void Prowl(Wild one,StreetRun hero,Inventory gear,float dt)
    {
        var f=one.Body;
        var gap=hero.Feet-f.Enemy;
        float far=gap.Length();
        if(f.Attack<=0){
            if(far>190*hero.Sight(gear))return;
            one.Aim=Unit(gap);
            int turn=Array.IndexOf(Pack,one)%2==0?1:-1;
            var side=new Vector2(one.Aim.Y,-one.Aim.X)*turn;
            bool seen=sight(f.Enemy,hero.Feet);
            if(!one.Watcher){
                if(Moment(one,one.Rest<=0 && far<104 && seen && !Taken(one),dt)){Begin(one,hero);return;}
                if(one.Poise.Stepping>0)return;
            }
            // Nobody circles behind a wall. It comes around first.
            if(!seen){Walk(one,steer(f.Enemy,hero.Feet),dt*(one.Watcher?50:66));return;}
            if(one.Watcher){
                // It sits at the edge of the fight. Alone, it lets you come.
                bool last=!Array.Exists(Pack,w=>w!=one && w.Kind==one.Kind && w.Body.Life>0);
                if(!last && far<96)Walk(one,Unit(-one.Aim+side*.5f),dt*58);
                else if(!last && far>140)Walk(one,steer(f.Enemy,hero.Feet),dt*50);
                return;
            }
            float shift=-14*world.HabitOf(Habit.Distance);
            var way=far>92+shift?steer(f.Enemy,hero.Feet):far<62+shift?-one.Aim:Vector2.Zero;
            Walk(one,Unit(way+side*(far>120?.35f:.9f)),dt*66);
            return;
        }
        float old=Count(one,dt);
        if(f.Attack>Locked){
            one.Target=hero.Feet;
            one.Aim=Unit(Wit.Spot(one.Pick,f.Enemy,battle.Seen(hero.Feet))-f.Enemy);
        }else if(one.Striking){
            Walk(one,one.Aim,dt*215);
            if(Vector2.Distance(hero.Feet,f.Enemy)<22){one.Wit.Result(one.Pick,1);Bite(one,hero,gear);f.Attack=Spent;}
        }
        if(old>Spent && f.Attack<=Spent && !one.Pick.Done)Missed(one,hero);
        if(f.Attack<=0)one.Rest=.9f;
    }

    // A rootling tunnels to the hero's feet and knocks. Then it stands up as a late copy of the traveller.
    void Burrow(Wild one,StreetRun hero,Inventory gear,float dt,float clock)
    {
        var f=one.Body;
        if(one.Copy!=null){
            bool free=!Array.Exists(Pack,w=>w!=one && w.Body.Life>0 && w.Copy?.Warning==true);
            one.Copy.Tick(battle,hero,gear,clock,()=>{
                one.Pick=one.Wit.Choose(f,f.Life/one.MaxLife);
                return one.Pick.Output==Wit.West?-1:one.Pick.Output==Wit.East?1:0;
            },free);
            one.Aim=f.Attack>0?one.Copy.Aim:Unit(hero.Feet-f.Enemy);
            if(one.Copy.Ended is not {} end)return;
            one.Copy.Ended=null;
            one.Wit.Result(one.Pick,end.Hit?1:0);
            if(!end.Hit)world.Learn(Habit.StepSide,end.East/24);
            return;
        }
        var gap=hero.Feet-f.Enemy;
        float far=gap.Length();
        one.Aim=Unit(gap);
        if(f.Attack>0){
            float old=f.Attack;
            f.Attack=Math.Max(0,old-dt);
            if(old>Strike && f.Attack<=Strike){
                one.Buried=false;
                one.Above=.8f;
                if(rise!=null)f.Enemy=rise(f.Enemy);
                if(Vector2.Distance(hero.Feet,f.Enemy)<BurstReach)Bite(one,hero,gear);
            }
            return;
        }
        if(!one.Buried){
            // It has climbed out. Give the traveller a moment to see who stands there.
            one.Above-=dt;
            if(one.Above>0)return;
            one.Copy=new(f,step,steer,sight);
            one.Copy.Wake(hero.Feet);
            return;
        }
        if(far>150*hero.Sight(gear))return;
        if(far<18 && one.Rest<=0 && !Taken(one) && battle.Starts(f)){one.Target=f.Enemy;f.Attack=one.Lead;}
        else if(far>=14){
            // Under a hall it digs straight on, below hedges and walls.
            if(rise!=null)f.Enemy=Visit.FloorPoint(f.Enemy+one.Aim*dt*74);
            else Walk(one,steer(f.Enemy,hero.Feet),dt*74);
        }
    }

    // A sporecap sleeps. Awake, it shuffles close, its chest opens and dust comes out. More comes out when it dies.
    void Creep(Wild one,StreetRun hero,float dt,bool drank)
    {
        var f=one.Body;
        var gap=hero.Feet-f.Enemy;
        float far=gap.Length();
        // It learns when this traveller heals, and hears the bottle from farther away.
        bool hears=drank && far<70+50*Math.Max(0,world.HabitOf(Habit.Heals));
        if(one.Asleep && (far<58 || hears))one.Asleep=false;
        if(one.Asleep)return;
        one.Aim=Unit(gap);
        if(f.Attack>0){
            float old=Count(one,dt);
            if(old>Strike && f.Attack<=Strike)Clouds.Add(new(step(f.Enemy,f.Enemy+Drift(one)),PuffCloud,2.4f,one));
            if(f.Attack<=0)one.Rest=1.1f;
        }else if(Moment(one,(far<50 || hears) && one.Rest<=0 && !Taken(one),dt))Begin(one,hero);
        else if(far is <170 and >30)Walk(one,steer(f.Enemy,hero.Feet),dt*30);
    }
    /// <summary>Dust that is let out to one side lands a step away from the sleeper.</summary>
    internal static Vector2 Drift(Wild one)=>one.Pick?.Output is Wit.West or Wit.East?
        Wit.Across(one.Aim)*(one.Pick.Output==Wit.West?-Wit.Lead:Wit.Lead):Vector2.Zero;

    // An archer follows the hero through the draw, holds still and shoots. It is very good at waiting.
    // A spitter is a log. It calls the hero closer and spits teeth.
    void Draw(Wild one,StreetRun hero,float dt)
    {
        var f=one.Body;
        var gap=hero.Feet-f.Enemy;
        float far=gap.Length();
        bool archer=one.Kind=="Archer";
        if(f.Attack<=0){
            one.Aim=Unit(gap);
            if(Moment(one,far<(archer?230:178) && one.Rest<=0 && battle.Shot==null && shooter==null && !Taken(one) && sight(f.Enemy,hero.Feet),dt)){
                Begin(one,hero);
                // An archer that waits holds its arrow until the shield goes down, but not forever.
                if(one.Pick.Late && archer)one.Hold=1.9f;
                return;
            }
            if(one.Poise.Stepping>0)return;
            int turn=Array.IndexOf(Pack,one)%2==0?1:-1;
            var side=new Vector2(one.Aim.Y,-one.Aim.X)*turn;
            if(archer && !sight(f.Enemy,hero.Feet))Walk(one,steer(f.Enemy,hero.Feet),dt*42);
            else if(archer){
                var way=far<88?-one.Aim:far>170?steer(f.Enemy,hero.Feet):Vector2.Zero;
                Walk(one,Unit(way+side*.6f),dt*42);
            }else if(world.HabitOf(Habit.Guards)>.3f && one.Rest>.2f)Walk(one,side,dt*70); // It hops away from a shot that comes back.
            return;
        }
        if(one.Pick.Late && archer && one.Hold is >0 and <1.5f && !hero.GuardHeld)one.Hold=0;
        float old=Count(one,dt);
        if(f.Attack>Locked || one.Hold>.3f && one.Pick.Late && archer)one.Aim=Unit(Wit.Spot(one.Pick,f.Enemy,battle.Seen(hero.Feet))-f.Enemy);
        if(old>Strike && f.Attack<=Strike && battle.Shot==null){
            battle.Shot=new Bolt{Position=step(f.Enemy,f.Enemy+one.Aim*14),Direction=one.Aim};
            one.Target=hero.Feet;
            (shooter,loosed,returned,guarded)=(one,one.Pick,false,false);
        }
        if(f.Attack<=0)one.Rest=.7f;
    }
    // The shot flies between two ticks, so its end is seen here.
    void Watch(StreetRun hero)
    {
        if(shooter==null)return;
        if(battle.Shot is {} shot){
            returned|=shot.Reflected;
            guarded|=hero.GuardHeld;
            return;
        }
        bool hit=!returned && hero.Hearts<hearts-.01f;
        if(hit)shooter.Poise?.Hit();
        shooter.Wit.Result(loosed,hit?1:returned?-2:0,returned || guarded);
        world.Learn(Habit.Guards,returned || guarded?1:-1);
        if(!hit && !returned && !guarded)world.Learn(Habit.DodgeSide,Vector2.Dot(hero.Feet-shooter.Target,Wit.Across(shooter.Aim))/24);
        shooter=null;
    }

    void Spread()
    {
        for(int i=0;i<Pack.Length;i++)for(int j=0;j<i;j++){
            var a=Pack[i];var b=Pack[j];
            if(a.Body.Life<=0 || b.Body.Life<=0 || a.Striking || b.Striking || a.Asleep || b.Asleep)continue;
            var gap=a.Body.Enemy-b.Body.Enemy;
            float room=a.Kind=="Briarwolf"?42:28;
            if(gap.Length()>=room)continue;
            var push=Unit(gap)*Math.Min(2,room-gap.Length())*.5f;
            a.Body.Enemy=step(a.Body.Enemy,a.Body.Enemy+push);
            b.Body.Enemy=step(b.Body.Enemy,b.Body.Enemy-push);
        }
    }
}

/// <summary>The creatures on Mossroad and in the Deepwood.</summary>
internal sealed class WealdBand:RoadBand
{
    internal readonly Wilds Wilds;
    internal WealdBand(Visit visit,params (string Kind,int X,int Y,float Life)[] pack)
    {
        var wild=pack.Select(p=>new Wild(p.Kind,new Foe{Enemy=new(p.X,p.Y),Life=p.Life})).ToArray();
        Battle=new Encounter{Boundary=visit.RoadPoint,Foes=wild.Select(w=>w.Body).ToArray()};
        Wilds=new(visit,Battle,wild,visit.RoadStep,visit.RoadSteer,visit.RoadSight,
            foe=>Battle.Strike(foe,visit.Hero,visit.Gear,Wilds.Unit(foe.Enemy-visit.Hero.Feet)));
        Battle.Pattern=Wilds.Tick;
        Battle.SignatureAllowed=Wilds.Reachable;
        Battle.LungeOnly=foe=>!Wilds.Reachable(foe);
        Battle.Movable=_=>true;
        Battle.KindOf=foe=>Array.Find(wild,w=>w.Body==foe)?.Kind ?? "";
    }
}
