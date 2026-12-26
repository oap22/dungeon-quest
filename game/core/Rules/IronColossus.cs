using System;
using System.Linq;
using System.Numerics;

/// <summary>The Iron Colossus. The machine builds itself around a small sun, and the sun is alive. It looks around.</summary>
internal sealed class IronColossus(Visit visit):Bout(visit,"crucible")
{
    internal enum Do { Wake,Wait,Open,Look,Blink,Hammer,Claw,Lose }
    /// <summary>An arm that fell off. It does not mind.</summary>
    internal sealed class Crawler{internal Vector2 At;internal float Fresh=1.2f,Rear,Rest=1.4f,Turned,Travel;internal int Side=1;}
    /// <summary>The gaze moves slower than a walking traveller.</summary>
    internal const float Gaze=52,Awake=1.2f,BurnSize=15,HammerSize=44;
    internal override float FullLife=>13;
    internal Do State {get;private set;}
    internal float T {get;private set;}
    internal float Lasts {get;private set;}
    internal float Part=>Lasts<=0?0:Math.Clamp(T/Lasts,0,1);
    internal override (string Name,float Part) Scene=>(State.ToString(),Part);
    /// <summary>The place that the sun looks at.</summary>
    internal Vector2 Eye {get;private set;}=new(240,160);
    /// <summary>Where the hammer or the claw goes.</summary>
    internal Vector2 Goal {get;private set;}
    internal Crawler Arm {get;private set;}
    internal static readonly Vector2 Foot=new(240,86),Front=new(240,96);
    int left,last=-1;
    Vector2 before,burned;
    internal override (Vector2 At,Vector2 Half)? Bulk=>(new(240,46),new(66,44));
    internal override float Shore=>82;
    internal override bool Open=>State is Do.Blink || Dizzy>0;
    bool Angry=>Me.Life<=FullLife/2;
    internal bool Burns=>State==Do.Look || State==Do.Open && Part>.4f;
    /// <summary>The gaze itself is a threat too: whoever stays near it burns next.</summary>
    internal override bool Threat(Vector2 p,float margin=6)=>base.Threat(p,margin) ||
        Burns && Vector2.Distance(p,Eye)<BurnSize+26;
    void Enter(Do state,float lasts){State=state;T=0;Lasts=lasts;}
    protected override void Arrive(){Me.Enemy=Front;left=1;Enter(Do.Wake,1.6f);}
    protected override void Wounded()
    {
        // At half of its life the claw drops off. It goes on alone.
        if(Arm==null && Angry && Me.Life>0){Arm=new(){At=new(312,104)};Blows.RemoveAll(b=>b.Kind=="claw" && !b.Landed);Enter(Do.Lose,1.3f);}
    }
    protected override void Act(StreetRun hero,float dt)
    {
        T+=dt;
        Me.Enemy=Front;
        Crawl(hero,dt);
        bool over=T>=Lasts;
        if(State is not (Do.Look or Do.Open or Do.Blink))Eye+=(Target-Eye)*Math.Min(1,dt*3);
        switch(State){
            case Do.Wake:case Do.Lose:if(over)Enter(Do.Wait,.3f);break;
            case Do.Wait:if(over && Quiet && Sees)Decide(hero);break;
            case Do.Open:if(over){Enter(Do.Look,Angry?2.6f:2.1f);burned=Eye;}break;
            case Do.Look:
                var gap=Target-Eye;
                Eye=Visit.FloorPoint(Eye+Unit(gap)*Math.Min(gap.Length(),dt*Gaze));
                if(Vector2.Distance(Eye,burned)>9 || Blows.All(b=>b.Kind!="burn" || b.Age>.6f)){
                    burned=Eye;
                    Mark(new(){At=Eye,Size=BurnSize,Warn=.36f,Live=.55f,Kind="burn"});
                }
                if(!over)break;
                Note(hero);Wit.Ended(Landed?1:0);
                left=Angry?2:1;Enter(Do.Blink,Angry?3:3.4f);
                break;
            case Do.Blink:if(over)Enter(Do.Wait,.25f);break;
            case Do.Hammer:
                if(Blows.Any(b=>b.Kind=="hammer" && b.Age<.45f))break;
                Note(hero);Wit.Ended(Landed?1:0);Enter(Do.Wait,.35f);
                break;
            case Do.Claw:
                if(Blows.Any(b=>b.Kind=="claw" && b.Age<.45f))break;
                Note(hero);Wit.Ended(Landed?1:0);Enter(Do.Wait,.35f);
                break;
        }
        Me.Attack=State is Do.Look or Do.Hammer or Do.Claw?1:0;
    }
    static readonly string[] Kinds={"look","hammer","claw"};
    void Decide(StreetRun hero)
    {
        float side=Wit.Habits[Habit.StepSide],far=Wit.Habits[Habit.Distance];
        var wish=new float[9];
        // One or two blows, then the look. After the look the sun has to blink.
        bool look=left<=0 && !Battle.Banned("look");
        for(int kind=0;kind<3;kind++)for(int lead=0;lead<3;lead++)
            wish[kind*3+lead]=(kind==0)!=look || kind==2 && Arm!=null?-9:(kind==1?-.08f*far:.1f*far)+(lead==0?0:(lead==1?-side:side)*.32f-.12f)-(kind==last && !look?.35f:0);
        int pick=Pick(wish,Kinds);
        if(pick<0)return;
        int step=pick%3==1?-1:pick%3==2?1:0;
        last=pick/3;left--;Moves++;Landed=false;before=hero.Feet;
        if(last==0){
            // The lid opens slowly, and the place where the look begins is marked all the time.
            Eye=Ahead(step,30);
            Mark(new(){At=Eye,Size=BurnSize,Warn=Awake,Live=1,Kind="burn"});
            Enter(Do.Open,Awake);
        }else if(last==1){
            Goal=Ahead(step,34);
            float warn=Angry?.98f:1.12f;
            Mark(new(){At=Goal,Size=HammerSize,Warn=warn,Kind="hammer"});
            Enter(Do.Hammer,warn);
        }else{
            var from=new Vector2(300,92);
            Goal=Through(from,Ahead(step,30),250);
            Mark(new(){Shape=Danger.Form.Lane,At=from,To=Goal,Size=13,Warn=1.05f,Kind="claw"});
            Enter(Do.Claw,1.05f);
        }
    }
    bool spent;
    void Crawl(StreetRun hero,float dt)
    {
        if(Arm is not {} arm)return;
        arm.Fresh=Math.Max(0,arm.Fresh-dt);
        if(arm.Turned>0){arm.Turned-=dt;return;}
        // A good kick turns it on its back.
        if(Swung)spent=false;
        if(!spent && arm.Fresh<=0 && hero.Hits(arm.At-hero.Feet,World.Gear)){
            spent=true;arm.Turned=4.5f;arm.Rear=0;arm.Rest=1;
            Blows.RemoveAll(b=>b.Kind=="slap" && !b.Landed);
            return;
        }
        if(arm.Rear>0){arm.Rear-=dt;return;}
        arm.Rest-=dt;
        var gap=Target-arm.At;
        if(Math.Abs(gap.X)>4)arm.Side=gap.X>0?1:-1;
        // It never strikes while the big one does. It waits for its turn.
        if(gap.Length()<34 && arm.Rest<=0 && Quiet && Sees && State is (Do.Wait or Do.Blink)){
            arm.Rear=1;arm.Rest=2.4f;
            Mark(new(){At=World.Ground(arm.At+Unit(gap)*20),Size=19,Warn=.85f,Kind="slap"});
        }else if(gap.Length()>26){arm.At=World.Ground(arm.At+Unit(gap)*dt*34);arm.Travel+=dt*34;}
    }
    void Note(StreetRun hero)
    {
        float side=Math.Clamp((hero.Feet.X-before.X)/28,-1,1);
        if(Math.Abs(side)>.2f)Wit.Note(Habit.StepSide,side);
        Wit.Note(Habit.Stands,Vector2.Distance(hero.Feet,before)<6?1:-1);
        Wit.Note(Habit.Distance,Vector2.Distance(before,At)/90-1);
    }
    protected override void Fell()=>T=0;
    protected override void Aftermath(float dt)
    {
        T+=dt;
        // The sun goes on looking. It does not burn now.
        Eye+=(World.Hero.Feet-Eye)*Math.Min(1,dt*4);
        if(Arm is {} arm && After<9 && !Past){arm.At=World.Ground(arm.At+new Vector2(dt*26,dt*3));arm.Side=1;arm.Travel+=dt*26;arm.Turned=0;}
    }
}
