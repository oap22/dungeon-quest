using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

/// <summary>Ground that is about to be hit. The shape that is drawn is the shape that hurts.</summary>
internal sealed class Danger
{
    internal enum Form { Disc,Lane,Fan }
    internal Form Shape;
    internal Vector2 At,To;
    /// <summary>Radius of a disc or a fan, half the width of a lane.</summary>
    internal float Size;
    /// <summary>A disc or a fan can have a safe middle: nothing is hit nearer than this.</summary>
    internal float Hollow;
    /// <summary>Middle and half opening of a fan.</summary>
    internal float Angle,Half;
    /// <summary>The whole warning, and what is left of it.</summary>
    internal float Warn,Left;
    /// <summary>After the warning the ground stays dangerous for this time.</summary>
    internal float Live;
    internal float Damage=1;
    /// <summary>The boss gives it a meaning, such as the plate that falls here.</summary>
    internal string Kind="";
    internal bool Landed,Struck;
    internal float Age;
    internal float Progress=>Warn<=0?1:Math.Clamp(1-Left/Warn,0,1);
    internal bool Holds(Vector2 p,float margin=0)
    {
        var d=p-At;
        if(Hollow>0 && d.Length()<Hollow-margin)return false;
        switch(Shape){
            case Form.Disc:return d.Length()<Size+margin;
            case Form.Fan:return d.Length()<Size+margin && (d.Length()<margin+1 || Math.Abs(MathF.IEEERemainder(MathF.Atan2(d.Y,d.X)-Angle,MathF.Tau))<Half+margin/Math.Max(12,d.Length()));
            default:
                var way=To-At;
                float t=Math.Clamp(Vector2.Dot(d,way)/Math.Max(.01f,way.LengthSquared()),0,1);
                return Vector2.Distance(p,At+way*t)<Size+margin;
        }
    }
}

/// <summary>The boss of a hidden dungeon with a fight of its own.</summary>
/// <remarks>A boss plans blows. Each blow marks its exact ground first. Then the boss rests in the open.</remarks>
internal abstract class Bout(Visit visit,string door):SecretTrial(visit,door)
{
    internal static Bout For(Visit v,string door)=>v.Chamber.Enemy switch{
        "Rat King"=>new RatKing(v),"Sir Veyron"=>new SirVeyron(v),
        "Rosethorn"=>new Rosethorn(v),"Iron Colossus"=>new IronColossus(v),"Silas Blackwake"=>new SilasBlackwake(v),"Astraea"=>new Astraea(v),"Khepra"=>new Khepra(v),_=>null};

    /// <summary>The foe that the fight is about now. A pair changes it when one of them falls.</summary>
    private protected virtual int Front=>0;
    protected Foe Me=>Battle.Foes[Front];
    /// <summary>The body, for the drawing.</summary>
    internal Encounter Fight=>Battle;
    internal Foe Body=>Battle.Foes[Front];
    internal Vector2 At=>Me.Enemy;
    internal abstract float FullLife {get;}
    internal virtual float Life=>Me.Life;
    internal bool Beaten=>Me.Life<=0;
    /// <summary>Seconds of this fight, and seconds since its end.</summary>
    internal float Clock {get;private set;}
    internal float After {get;private set;}
    /// <summary>The room was already won when the traveller came in.</summary>
    internal bool Past {get;private set;}
    /// <summary>Moves begun. The checks read it.</summary>
    internal int Moves {get;private protected set;}
    internal readonly List<Danger> Blows=new();
    /// <summary>The safe time to strike.</summary>
    internal abstract bool Open {get;}
    /// <summary>What it does now and how far along it is. The look tool waits for it.</summary>
    internal abstract (string Name,float Part) Scene {get;}
    internal string Cry {get;private set;}="";
    internal float CryAge {get;private set;}
    internal float CryFor {get;private set;}
    internal float Dizzy {get;private set;}
    /// <summary>No blow throws a boss, and no ice holds it.</summary>
    internal override bool Movable(Foe foe)=>false;
    /// <summary>1 when the boss faces east.</summary>
    internal int Side {get;private protected set;}=1;
    private protected Cunning Wit;
    /// <summary>For the training tool.</summary>
    internal Cunning Mind=>Wit;
    /// <summary>When it begins a move, and when it steps away from a blade.</summary>
    internal Poise Poise {get;private set;}
    /// <summary>Whether it is quick enough for a step to the side. Great, rooted and slow ones are not.</summary>
    private protected virtual bool Nimble=>false;
    /// <summary>The place where its feet end up when it moves there.</summary>
    private protected virtual Vector2 Foothold(Vector2 to)=>World.Ground(Beside(to));
    /// <summary>It may begin a move now. Does it? Ask in each frame in which it walks freely.</summary>
    private protected bool Moment(bool can,float dt)=>Poise.Between(Me,can,Life/FullLife,dt,Nimble && Hurtable);
    /// <summary>It is in the middle of a step, so it does not walk.</summary>
    private protected bool Stepping=>Poise.Stepping>0;
    /// <summary>The last move hit the traveller.</summary>
    private protected bool Landed;
    float swing;
    /// <summary>A new swing began this frame.</summary>
    private protected bool Swung {get;private set;}

    /// <summary>True if a blow that is already marked will hit this place.</summary>
    internal virtual bool Threat(Vector2 p,float margin=6)=>Blows.Any(b=>(!b.Landed || b.Age<b.Live) && b.Holds(p,margin));
    /// <summary>The nearest free place without a mark. The practice players step there.</summary>
    internal Vector2 Refuge(Vector2 from)
    {
        if(!Threat(from))return from;
        Vector2 best=from;
        float near=float.MaxValue;
        for(int ring=1;ring<=14;ring++)for(int i=0;i<16;i++){
            float a=i*MathF.Tau/16;
            var p=from+new Vector2(MathF.Cos(a),MathF.Sin(a))*ring*9;
            if(Battle.Constrain(p)!=p || Threat(p) || Vector2.Distance(p,Me.Enemy)<22 || Crosses(from,p))continue;
            float cost=ring*9+(p.X<8 || p.X>472 || p.Y<34 || p.Y>262?14:0)+Vector2.Distance(p,Me.Enemy)*.15f+(Around(Vector2.Lerp(from,p,.5f))!=Vector2.Lerp(from,p,.5f)?60:0);
            if(cost<near){near=cost;best=p;}
        }
        return best;
    }

    /// <summary>The next place on the shortest walk to safe ground, around everything solid. Null when there is none.</summary>
    internal Vector2? Escape(Vector2 from)
    {
        const float step=8;
        var came=new Dictionary<(int,int),(int,int)>{[(0,0)]=(0,0)};
        var next=new Queue<(int X,int Y)>();next.Enqueue((0,0));
        while(next.Count>0 && came.Count<900){
            var k=next.Dequeue();
            var p=from+new Vector2(k.X,k.Y)*step;
            if(k!=(0,0) && !Threat(p)){
                while(came[k]!=(0,0))k=came[k];
                return from+new Vector2(k.X,k.Y)*step;
            }
            foreach(var (x,y) in new[]{(1,0),(-1,0),(0,1),(0,-1),(1,1),(1,-1),(-1,1),(-1,-1)}){
                var n=(k.X+x,k.Y+y);
                var to=from+new Vector2(n.Item1,n.Item2)*step;
                // The whole step must be free, not only its end: the traveller walks in much smaller ones.
                bool Free(float t){var q=Vector2.Lerp(p,to,t);return Vector2.Distance(Battle.Constrain(q),q)<=.01f && Vector2.Distance(Around(q),q)<=.01f && Battle.Clear(q,p);}
                if(came.ContainsKey(n) || !Free(.15f) || !Free(.4f) || !Free(.7f) || !Free(1) || Crosses(p,to))continue;
                came[n]=k;next.Enqueue(n);
            }
        }
        return null;
    }
    // Ground that burns now is a wall. A mark that still counts down is not.
    bool Crosses(Vector2 from,Vector2 to)
    {
        foreach(var b in Blows){
            if(!b.Landed || b.Age>=b.Live || b.Holds(from,4))continue;
            for(float t=.1f;t<1;t+=.1f)if(b.Holds(Vector2.Lerp(from,to,t),2))return true;
        }
        return false;
    }
    /// <summary>No mark counts down and no ground burns.</summary>
    private protected bool Quiet=>Blows.All(b=>b.Landed && b.Age>=b.Live);

    internal override bool SignatureAllowed(Foe foe)=>foe.Life>0 && Hurtable;
    /// <summary>Something else to strike now, such as a thread or a claw. The practice players go there.</summary>
    internal virtual Vector2? Errand(Vector2 from)=>null;
    /// <summary>A place where a tool of the traveller helps now. The prompt shows near it.</summary>
    internal virtual Vector2? Handy=>null;
    /// <summary>False while a weapon would only glance off.</summary>
    internal virtual bool Hurtable=>true;
    /// <summary>The ground that a great body covers, as an ellipse. The traveller walks around it.</summary>
    internal virtual (Vector2 At,Vector2 Half)? Bulk=>null;
    /// <summary>Behind this line stands scenery. Nobody walks there.</summary>
    internal virtual float Shore=>Arena.Top;
    /// <summary>More places where nobody walks: a mast, a hole.</summary>
    internal virtual IReadOnlyList<(Vector2 At,Vector2 Half)> Blocks=>Array.Empty<(Vector2,Vector2)>();
    Vector2 Around(Vector2 p)
    {
        foreach(var block in Blocks)p=Outside(p,block);
        p.Y=Math.Max(p.Y,Shore);
        return World.Ground(Bulk is {} body?Outside(p,body):p);
    }
    static Vector2 Outside(Vector2 p,(Vector2 At,Vector2 Half) body)
    {
        var d=(p-body.At)/body.Half;
        if(d.LengthSquared()<1)p=body.At+(d.Length()<.05f?Vector2.UnitY:Vector2.Normalize(d))*body.Half*1.001f;
        return p;
    }
    protected abstract void Arrive();
    protected abstract void Act(StreetRun hero,float dt);
    protected virtual void Wounded(){}
    protected virtual void Fell(){}
    protected virtual void Aftermath(float dt){}

    internal override void Start(bool cleared)
    {
        Past=cleared;
        Battle.Boundary=Around;
        Battle.Foes=new[]{new Foe{Life=cleared?0:FullLife,Enemy=new(240,96)}};
        if(cleared){After=99;return;}
        Wit=new(World,Species);
        Poise=new(World,Species,true,(_,to)=>Foothold(to),Wit.Habits);
        Arrive();
    }
    private protected override void Startle()
    {
        if(Beaten)return;
        Blows.RemoveAll(b=>!b.Landed);
        Dizzy=Math.Max(Dizzy,1);
    }
    private protected void Say(string line,float seconds=1.9f){Cry=line;CryAge=0;CryFor=seconds;}
    private protected Danger Mark(Danger blow){blow.Left=blow.Warn;Blows.Add(blow);return blow;}

    internal override void Tick(StreetRun hero,Inventory gear,float dt)
    {
        Swung=hero.SwingTime>swing;
        swing=hero.SwingTime;
        CryAge+=dt;
        Me.Flash=Math.Max(0,Me.Flash-dt);
        Recharge=Math.Max(0,Recharge-dt);
        foreach(var blow in Blows)if(blow.Landed)blow.Age+=dt;
        Blows.RemoveAll(b=>b.Landed && b.Age>Math.Max(b.Live,.5f));
        if(Beaten){
            if(After==0){Blows.RemoveAll(b=>!b.Landed);Me.Below=true;Fell();}
            After+=dt;Aftermath(dt);
            return;
        }
        Clock+=dt;
        if(Hurtable){
            float before=Me.Life;
            // A strike outside an opening does half the harm.
            if(Strike(Me,Open?1:.5f,1))Wounded();
            else if(Me.Life<before)Wounded();
            if(Beaten){Poise.Look(0,FullLife,dt);return;}
        }
        Poise.Look(Life,FullLife,dt);
        // While its breath is held it stands like a statue, and only blades reach it.
        if(dt<=0)return;
        float step=Battle.Pace(Me,dt);
        if(Dizzy>0){Dizzy-=dt;return;}
        foreach(var blow in Blows.ToArray()){
            if(!blow.Landed){
                blow.Left-=step;
                if(blow.Left>0)continue;
                blow.Landed=true;
                Fall(blow);
            }
            // A blow hits once, when it lands or while its ground still burns.
            if(blow.Struck || blow.Age>blow.Live || blow.Kind=="path" || !blow.Holds(hero.Feet))continue;
            blow.Struck=true;
            Wound(blow.Shape==Danger.Form.Disc && Vector2.Distance(blow.At,hero.Feet)>4?blow.At:Me.Enemy,blow.Damage,blow.Kind=="claw");
        }
        Act(hero,step);
    }
    protected virtual void Fall(Danger blow){}
    private protected void Wound(Vector2 source,float damage=1,bool grab=false)
    {
        float before=World.Hero.Hearts;
        Hit(source,damage,grab);
        if(World.Hero.Hearts<before){Landed=true;Poise.Hit();}
    }
    /// <summary>Where the boss believes the traveller is. The Hush can hide the true place.</summary>
    private protected Vector2 Target=>Battle.Seen(World.Hero.Feet);
    /// <summary>A new blow may begin: the traveller can be seen.</summary>
    private protected bool Sees=>!Battle.Unseen;
    /// <summary>The next move, or -1 if none is allowed now. A cut name takes a whole kind away for a while.</summary>
    /// <param name="kinds">The name of each kind of blow. Each kind has the same number of choices in the list.</param>
    private protected int Pick(float[] wish,params string[] kinds)
    {
        int each=wish.Length/kinds.Length;
        for(int i=0;i<wish.Length;i++)if(Battle.Banned(kinds[i/each]))wish[i]=-9;
        if(Array.TrueForAll(wish,w=>w<=-9))return -1;
        int pick=Wit.Choose(At,Me.Life/FullLife,wish);
        Battle.Used(kinds[pick/each]);
        return pick;
    }
    /// <summary>Where the traveller will be if the habit holds. Lead is -1 for a step west, 1 for east, 0 to stay.</summary>
    private protected Vector2 Ahead(int lead,float far=38)=>World.Ground(Target+new Vector2(lead*far,0));
    private protected void Face(Vector2 p){if(Math.Abs(p.X-Me.Enemy.X)>6)Side=p.X>Me.Enemy.X?1:-1;}
    private protected bool Walk(Vector2 goal,float speed,float dt,float stop=4)
    {
        var gap=goal-Me.Enemy;
        if(gap.Length()<=stop)return true;
        Me.Enemy=World.Ground(Beside(Me.Enemy+Route(goal)*Math.Min(gap.Length(),speed*dt)));
        return false;
    }
    Trail route;
    int solid;
    /// <summary>The way that the boss walks to a place: around a mast or a mirror, not through it.</summary>
    private protected Vector2 Route(Vector2 goal)
    {
        if(Blocks.Count==0)return World.Steer(At,goal);
        if(route==null || solid!=Blocks.Count){
            solid=Blocks.Count;
            bool Open(Vector2 p,float room)=>Visit.FloorPoint(p)==p && Blocks.All(b=>((p-b.At)/(b.Half+new Vector2(room))).LengthSquared()>=1);
            route=new(new(Arena.Left,Arena.Top),new(Arena.Right,Arena.Bottom),p=>!Open(p,3),
                (a,b,margin)=>{float room=Open(a,margin+.5f) && Open(b,margin+.5f)?margin:0;return Trail.Free(p=>Open(p,room),a,b,0);});
        }
        return route.Way(At,goal) ?? World.Steer(At,goal);
    }
    /// <summary>A step ends beside a mast or a mirror. A leap may still land behind it, and the boss walks out from there.</summary>
    private protected Vector2 Beside(Vector2 p)
    {
        foreach(var block in Blocks)if(((At-block.At)/block.Half).LengthSquared()>=1)p=Outside(p,block);
        return p;
    }
    /// <summary>The far end of a straight run from one place through another, to the wall.</summary>
    private protected static Vector2 Through(Vector2 from,Vector2 over,float longest=600)
    {
        var way=Unit(over-from);
        var p=from;
        for(float t=0;t<longest;t+=4){var next=from+way*t;if(Visit.FloorPoint(next)!=next)break;p=next;}
        return p;
    }
}
