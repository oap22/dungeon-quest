using System;
using System.Linq;
using System.Numerics;

/// <summary>Astraea, the Crystal Weaver. Each of her threads holds a star in its place. She is not angry. She is busy.</summary>
internal sealed class Astraea(Visit visit):Bout(visit,"crystalabyss")
{
    internal enum Do { Weave,Pluck,Rise,Dust,Land,Spin,Fall,Down,Climb }
    /// <summary>A thread from a hole in the ice down to a peg in the floor.</summary>
    internal sealed class Thread(Vector2 peg,float hole){internal readonly Vector2 Peg=peg;internal readonly float Hole=hole;internal int Left=2;internal float Shake,Gone;internal bool Cut=>Left<=0;}
    internal sealed class Web{internal Vector2 At;internal float Age,Turn;internal const float Size=46,Seconds=7;}
    internal const float LightWidth=6,DropSize=42,StarSize=30,Notice=1.2f;
    internal const int Needed=3;
    internal override float FullLife=>15;
    internal Do State {get;private set;}
    internal float T {get;private set;}
    internal float Lasts {get;private set;}
    internal float Part=>Lasts<=0?0:Math.Clamp(T/Lasts,0,1);
    internal override (string Name,float Part) Scene=>(State.ToString(),Part);
    internal static readonly Vector2 Hang=new(240,88);
    internal readonly Thread[] Threads={new(new(44,122),88),new(new(436,122),392),new(new(26,226),14),new(new(454,226),466),new(new(240,258),240)};
    internal readonly System.Collections.Generic.List<Web> Webs=new();
    internal Vector2 Goal {get;private set;}
    internal int CutNow=>Threads.Count(t=>t.Cut);
    /// <summary>She is up between the threads, out of reach.</summary>
    internal bool Aloft=>State is Do.Weave or Do.Pluck or Do.Spin or Do.Rise or Do.Dust;
    internal override float Shore=>84;
    internal override bool Open=>State==Do.Down;
    internal override bool Hurtable=>!Aloft;
    bool Angry=>Me.Life<=FullLife/2;
    bool spent;
    int last=-1,pluck;
    Vector2 before,step;
    void Enter(Do state,float lasts){State=state;T=0;Lasts=lasts;}
    protected override void Arrive(){Me.Enemy=Hang;step=World.Feet;Enter(Do.Weave,1.8f);}
    internal override Vector2? Errand(Vector2 from)=>State is Do.Fall or Do.Down or Do.Climb || Beaten?null:
        Threads.Where(t=>!t.Cut).OrderBy(t=>Vector2.Distance(t.Peg,from)).Select(t=>(Vector2?)t.Peg).FirstOrDefault();
    protected override void Act(StreetRun hero,float dt)
    {
        T+=dt;
        bool over=T>=Lasts;
        Sticky(hero,dt);
        if(Snip(hero,dt))return;
        switch(State){
            case Do.Weave:if(over && Quiet && Sees)Decide(hero);break;
            case Do.Pluck:
                if(Blows.Any(b=>b.Kind=="light" && !b.Landed))break;
                Note(hero);Wit.Ended(Landed?1:0);
                // When there is less of her light left, she plucks twice.
                if(Angry && pluck++==0 && Sees){Landed=false;before=hero.Feet;Pluck(0);break;}
                Enter(Do.Weave,.7f);
                break;
            case Do.Rise:if(over){Goal=Ahead(lead,34);Mark(new(){At=Goal,Size=DropSize,Warn=Notice,Kind="drop"});Enter(Do.Dust,Notice);}break;
            case Do.Dust:
                if(!over)break;
                Me.Enemy=Goal;Note(hero);Wit.Ended(Landed?1:0);Enter(Do.Land,1.1f);
                break;
            case Do.Land:if(over)Enter(Do.Climb,.7f);break;
            case Do.Spin:
                if(!over)break;
                Wit.Ended(0);Enter(Do.Weave,.4f);
                break;
            case Do.Fall:
                Me.Enemy=Vector2.Lerp(Hang,Ground,Part*Part);
                if(over){Me.Enemy=Ground;Enter(Do.Down,Angry?4.4f:5);}
                break;
            case Do.Down:if(over)Enter(Do.Climb,1.4f);break;
            case Do.Climb:
                if(!over)break;
                // Back to work. Every thread that was cut is tied again.
                if(CutNow>=Needed)foreach(var one in Threads){one.Left=2;one.Gone=0;}
                Me.Enemy=Hang;Enter(Do.Weave,1.1f);
                break;
        }
        Me.Attack=State is Do.Pluck or Do.Dust?1:0;
    }
    internal static readonly Vector2 Ground=new(240,150);
    int lead;
    bool Snip(StreetRun hero,float dt)
    {
        if(Swung)spent=false;
        foreach(var one in Threads){
            one.Shake=Math.Max(0,one.Shake-dt);
            if(one.Cut){one.Gone+=dt;continue;}
            if(spent || State is Do.Fall or Do.Down or Do.Climb || !hero.Hits(one.Peg-hero.Feet,World.Gear))continue;
            spent=true;one.Shake=.4f;
            if(--one.Left>0)continue;
            if(CutNow>=Needed && Aloft){
                // Nothing holds her now.
                Blows.RemoveAll(b=>!b.Landed);Webs.Clear();Wit.Ended(0);Enter(Do.Fall,.55f);
                return true;
            }
            if(CutNow>=Needed && State==Do.Land){
                // She stands on the ground when the last one goes, and she has nothing left to climb.
                Webs.Clear();Enter(Do.Down,Angry?4.4f:5);
                return true;
            }
            // The star that hung on it comes down.
            Mark(new(){At=Ahead(0),Size=StarSize,Warn=1.35f,Kind="star"});
        }
        return false;
    }
    // Her web does no harm, but it holds the feet.
    void Sticky(StreetRun hero,float dt)
    {
        foreach(var web in Webs)web.Age+=dt;
        Webs.RemoveAll(w=>w.Age>Web.Seconds);
        bool stuck=false;
        foreach(var w in Webs)stuck|=w.Age>.5f && Vector2.Distance(w.At,hero.Feet)<Web.Size;
        if(stuck)hero.PullTo(step,Vector2.Distance(step,hero.Feet)*.42f);
        step=hero.Feet;
    }
    static readonly string[] Kinds={"pluck","drop","web"};
    void Decide(StreetRun hero)
    {
        float side=Wit.Habits[Habit.StepSide],far=Wit.Habits[Habit.Distance],still=Wit.Habits[Habit.Stands];
        var wish=new float[9];
        for(int kind=0;kind<3;kind++)for(int k=0;k<3;k++)
            wish[kind*3+k]=kind==2 && Webs.Count>0?-9:(kind==0?.1f*far:kind==1?.1f*still:-.12f)+(k==0?0:(k==1?-side:side)*.32f-.12f)-(kind==last?.3f:0);
        int pick=Pick(wish,Kinds);
        if(pick<0)return;
        last=pick/3;lead=pick%3==1?-1:pick%3==2?1:0;
        Moves++;Landed=false;before=hero.Feet;pluck=0;
        if(last==0){Pluck(lead);Enter(Do.Pluck,Notice+.4f);return;}
        if(last==1){Enter(Do.Rise,.6f);return;}
        // Three webs around the traveller, never one under the feet.
        float turn=Wit.Roll()*MathF.Tau;
        for(int i=0;i<3;i++){
            float a=turn+i*MathF.Tau/3;
            var at=World.Ground(Target+new Vector2(MathF.Cos(a),MathF.Sin(a))*78);
            if(Vector2.Distance(at,Target)>Web.Size+10 && at.Y>Shore+20)Webs.Add(new(){At=at,Turn=a});
        }
        Enter(Do.Spin,.9f);
    }
    /// <summary>The light runs to a crystal, and from crystal to crystal. The whole path shows first.</summary>
    void Pluck(int side)
    {
        var from=Hang;
        var way=Unit(Ahead(side,30)-from);
        if(way==default)way=Vector2.UnitY;
        for(int i=0;i<(Angry?5:4);i++){
            // How far to each wall.
            float x=way.X>0?(Arena.Right-4-from.X)/way.X:way.X<0?(Arena.Left+4-from.X)/way.X:9999,y=way.Y>0?(Arena.Bottom-3-from.Y)/way.Y:way.Y<0?(Shore-from.Y)/way.Y:9999;
            float go=Math.Max(1,Math.Min(x,y));
            var to=from+way*go;
            Mark(new(){Shape=Danger.Form.Lane,At=from,To=to,Size=LightWidth,Warn=Notice+i*.1f,Kind="light"});
            if(x<y)way.X=-way.X;else way.Y=-way.Y;
            from=to;
        }
    }
    void Note(StreetRun hero)
    {
        float side=Math.Clamp((hero.Feet.X-before.X)/28,-1,1);
        if(Math.Abs(side)>.2f)Wit.Note(Habit.StepSide,side);
        Wit.Note(Habit.Stands,Vector2.Distance(hero.Feet,before)<6?1:-1);
        Wit.Note(Habit.Distance,Vector2.Distance(before,new(240,150))/90-1);
    }
    // She is not dead. She has work to do.
    protected override void Fell(){T=0;Webs.Clear();}
    protected override void Aftermath(float dt)
    {
        if(After>4)foreach(var one in Threads){one.Left=2;one.Gone=0;}
    }
}
