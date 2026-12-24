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
    /// <summary>Where the countdown starts. A rootling gives a full second to step away.</summary>
    internal float Lead=>Kind=="Rootling"?Wilds.Strike+1.1f:Wilds.Windup;
    internal bool Warning=>Body.Attack>Wilds.Strike;
    internal bool Striking=>Body.Attack is >Wilds.Spent and <=Wilds.Strike;
}
/// <summary>Poison dust that a sporecap leaves behind.</summary>
internal sealed class Dust(Vector2 at,float radius,float seconds)
{
    internal readonly Vector2 At=at;
    internal readonly float Radius=radius,Seconds=seconds;
    internal float Age;
    internal bool Harmful=>Age>.25f && Age<Seconds-.4f;
}

/// <summary>Pack behaviour on a road or in a hall. An attack counts down: warning, strike, then a pause to hit back.</summary>
internal sealed class Wilds
{
    internal const float Windup=2.4f,Strike=1.65f,Spent=1.15f;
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
    float breath;

    /// <param name="step">Move from one point to another as far as the ground allows.</param>
    /// <param name="blade">Test the hero's swing against one creature.</param>
    /// <param name="rise">Where a tunnel may break the floor. Without it, a rootling follows the ground above.</param>
    internal Wilds(Visit world,Encounter battle,IEnumerable<Wild> pack,Func<Vector2,Vector2,Vector2> step,
        Func<Vector2,Vector2,Vector2> steer,Func<Vector2,Vector2,bool> sight,Action<Foe> blade,Func<Vector2,Vector2> rise=null)
    {
        this.world=world;this.battle=battle;this.step=step;this.steer=steer;this.sight=sight;this.blade=blade;this.rise=rise;
        Pack=pack.ToArray();
    }
    internal static Vector2 Unit(Vector2 v)=>v.LengthSquared()>.001f?Vector2.Normalize(v):Vector2.UnitX;
    internal bool Reachable(Foe foe)=>Array.Exists(Pack,w=>w.Body==foe && !w.Buried);
    // One creature commits at a time, two in a larger pack, so every warning can be read.
    bool Taken(Wild but)=>Pack.Count(w=>w!=but && w.Body.Life>0 && w.Body.Attack>Spent)>=(Pack.Length>2?2:1);
    /// <summary>Light holds every small foe still, and drives a rootling out of the ground.</summary>
    internal void Dazzle(float seconds)
    {
        foreach(var one in Pack)if(one.Body.Life>0){
            if(one.Buried){one.Buried=false;one.Above=.8f;if(rise!=null)one.Body.Enemy=rise(one.Body.Enemy);}
            one.Daze=seconds;one.Body.Attack=0;
        }
    }

    internal void Tick(StreetRun hero,Inventory gear,float dt)
    {
        foreach(var one in Pack){
            var f=one.Body;
            f.Below=one.Buried || f.Walked;
            f.Flash=Math.Max(0,f.Flash-dt);
            f.SlowTime=Math.Max(0,f.SlowTime-dt);
            if(f.Life>0 && !one.Buried)blade(f);
            if(f.Life<=0){
                if(!one.Fell && one.Kind=="Sporecap" && !f.Walked)Clouds.Add(new(f.Enemy,DeathCloud,2));
                one.Fell=true;
                if(f.Walked)one.Aim=f.Away;
                continue;
            }
            if(one.Daze>0){one.Daze-=dt;f.Attack=0;continue;}
            if(battle.Unseen && f.Attack<=0)continue;
            float pace=dt*(f.SlowTime>0?.5f:1);
            one.Rest=Math.Max(0,one.Rest-pace);
            switch(one.Kind){
                case "Briarwolf":Prowl(one,hero,gear,pace);break;
                case "Rootling":Burrow(one,hero,gear,pace);break;
                case "Sporecap":Creep(one,hero,pace);break;
                default:Draw(one,hero,pace);break;
            }
        }
        Spread();
        bool choking=false;
        foreach(var cloud in Clouds){
            cloud.Age+=dt;
            var gap=(hero.Feet-cloud.At)*new Vector2(1,1.5f);
            choking|=cloud.Harmful && gap.Length()<cloud.Radius;
        }
        Clouds.RemoveAll(c=>c.Age>=c.Seconds);
        // Half a second of dust is a warning. More than that hurts.
        breath=choking?breath+dt:Math.Max(0,breath-dt*2);
        if(breath>.5f && battle.Impact<=0){
            var from=Clouds.Where(c=>c.Harmful).MinBy(c=>Vector2.DistanceSquared(c.At,hero.Feet));
            if(from!=null)battle.ResolveHit(hero,gear,Unit(from.At-hero.Feet),Encounter.AttackKind.Melee,.5f);
            breath=0;
        }
    }
    void Bite(Wild one,StreetRun hero,Inventory gear)=>
        battle.ResolveHit(hero,gear,Unit(one.Body.Enemy-hero.Feet),Encounter.AttackKind.Melee,.5f);
    void Walk(Wild one,Vector2 way,float far)=>one.Body.Enemy=step(one.Body.Enemy,one.Body.Enemy+way*far);

    // Wolves circle at a distance, spring in a straight line and stand still for a moment after.
    void Prowl(Wild one,StreetRun hero,Inventory gear,float dt)
    {
        var f=one.Body;
        var gap=hero.Feet-f.Enemy;
        float far=gap.Length();
        if(f.Attack<=0){
            if(far>190*hero.Sight(gear))return;
            one.Aim=Unit(gap);
            if(one.Rest<=0 && far<104 && !Taken(one) && sight(f.Enemy,hero.Feet) && battle.Starts(f)){f.Attack=Windup;return;}
            int turn=Array.IndexOf(Pack,one)%2==0?1:-1;
            var side=new Vector2(one.Aim.Y,-one.Aim.X)*turn;
            var way=far>92?steer(f.Enemy,hero.Feet):far<62?-one.Aim:Vector2.Zero;
            Walk(one,Unit(way+side*(far>120?.35f:.9f)),dt*66);
            return;
        }
        float old=f.Attack;
        f.Attack=Math.Max(0,old-dt);
        if(f.Attack>1.95f)one.Aim=Unit(gap);
        else if(one.Striking){
            Walk(one,one.Aim,dt*215);
            if(Vector2.Distance(hero.Feet,f.Enemy)<22){Bite(one,hero,gear);f.Attack=Spent;}
        }
        if(f.Attack<=0)one.Rest=.9f;
    }

    // A rootling tunnels to the hero's feet. The ground cracks before it breaks out.
    void Burrow(Wild one,StreetRun hero,Inventory gear,float dt)
    {
        var f=one.Body;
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
        if(one.Buried){
            if(far>150*hero.Sight(gear))return;
            if(far<18 && one.Rest<=0 && !Taken(one) && battle.Starts(f)){one.Target=f.Enemy;f.Attack=one.Lead;}
            else if(far>=14){
                // Under a hall it digs straight on, below hedges and walls.
                if(rise!=null)f.Enemy=Visit.FloorPoint(f.Enemy+one.Aim*dt*74);
                else Walk(one,steer(f.Enemy,hero.Feet),dt*74);
            }
            return;
        }
        // Above ground it is slow. Now is the time to hit it.
        one.Above-=dt;
        if(one.Above<=0){one.Buried=true;one.Rest=.8f;}
        else if(far>24)Walk(one,one.Aim,dt*20);
    }

    // A sporecap shuffles close, swells and lets out dust. It lets out more when it dies.
    void Creep(Wild one,StreetRun hero,float dt)
    {
        var f=one.Body;
        var gap=hero.Feet-f.Enemy;
        float far=gap.Length(),old=f.Attack;
        one.Aim=Unit(gap);
        if(old>0){
            f.Attack=Math.Max(0,old-dt);
            if(old>Strike && f.Attack<=Strike)Clouds.Add(new(f.Enemy,PuffCloud,2.4f));
            if(f.Attack<=0)one.Rest=1.1f;
        }else if(far<50 && one.Rest<=0 && !Taken(one) && battle.Starts(f))f.Attack=Windup;
        else if(far is <170 and >30)Walk(one,steer(f.Enemy,hero.Feet),dt*30);
    }

    // An archer follows the hero through the draw, holds still, shoots and changes its place.
    void Draw(Wild one,StreetRun hero,float dt)
    {
        var f=one.Body;
        var gap=hero.Feet-f.Enemy;
        float far=gap.Length(),old=f.Attack;
        if(old<=0){
            one.Aim=Unit(gap);
            if(far<230 && one.Rest<=0 && battle.Shot==null && !Taken(one) && sight(f.Enemy,hero.Feet) && battle.Starts(f)){f.Attack=Windup;return;}
            int turn=Array.IndexOf(Pack,one)%2==0?1:-1;
            var way=far<88?-one.Aim:far>170?steer(f.Enemy,hero.Feet):Vector2.Zero;
            Walk(one,Unit(way+new Vector2(one.Aim.Y,-one.Aim.X)*turn*.6f),dt*42);
            return;
        }
        f.Attack=Math.Max(0,old-dt);
        if(f.Attack>1.95f)one.Aim=Unit(gap);
        if(old>Strike && f.Attack<=Strike && battle.Shot==null)
            battle.Shot=new Bolt{Position=step(f.Enemy,f.Enemy+one.Aim*14),Direction=one.Aim};
        if(f.Attack<=0)one.Rest=.7f;
    }

    void Spread()
    {
        for(int i=0;i<Pack.Length;i++)for(int j=0;j<i;j++){
            var a=Pack[i];var b=Pack[j];
            if(a.Body.Life<=0 || b.Body.Life<=0 || a.Striking || b.Striking)continue;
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
        Vector2 Step(Vector2 from,Vector2 to)=>visit.Current.Open(to)?to:visit.Current.Open(new(to.X,from.Y))?new(to.X,from.Y):
            visit.Current.Open(new(from.X,to.Y))?new(from.X,to.Y):from;
        Battle=new Encounter{Boundary=visit.RoadPoint,Foes=wild.Select(w=>w.Body).ToArray()};
        Wilds=new(visit,Battle,wild,Step,(from,goal)=>Wilds.Unit(goal-from),(_,_)=>true,
            foe=>Battle.Strike(foe,visit.Hero,visit.Gear,Wilds.Unit(foe.Enemy-visit.Hero.Feet)));
        Battle.Pattern=Wilds.Tick;
        Battle.SignatureAllowed=Wilds.Reachable;
        Battle.LungeOnly=foe=>!Wilds.Reachable(foe);
        Battle.Movable=_=>true;
        Battle.KindOf=foe=>Array.Find(wild,w=>w.Body==foe)?.Kind ?? "";
    }
}
