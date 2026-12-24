using System;
using System.Numerics;

/// <summary>The Abyssal Lancer: a drowned diver on a line. He is the bait. Something else holds the line.</summary>
/// <remarks>He strikes only while the sea breathes out. When it breathes in, the line goes slack and he sags.</remarks>
internal sealed class AbyssalLancer(Visit visit):Bout(visit,"undertow")
{
    internal enum Do { Hang,Aim,Stab,Throw,Stuck,Empty,Tight,Gone,Slack }
    internal const float Stretch=124,Wide=14,Far=320,DropSize=40;
    internal override float FullLife=>24;
    internal Do State {get;private set;}
    internal float T {get;private set;}
    internal float Lasts {get;private set;}
    internal float Part=>Lasts<=0?0:Math.Clamp(T/Lasts,0,1);
    internal override (string Name,float Part) Scene=>(State.ToString(),Part);
    /// <summary>The place that he points at.</summary>
    internal Vector2 Goal {get;private set;}
    /// <summary>Where the trident stands in the floor.</summary>
    internal Vector2 Spear {get;private set;}
    internal bool Armed=>State is not (Do.Stuck or Do.Empty);
    /// <summary>The traveller has pulled the trident away at least once.</summary>
    internal bool Disarmed {get;private set;}
    /// <summary>How tight the line is, for the drawing.</summary>
    internal bool Taut=>State is Do.Tight or Do.Gone || State==Do.Empty;
    internal static readonly Vector2[] Chairs={new(54,122),new(22,176),new(450,86),new(462,234),new(28,250)};
    static readonly (Vector2,Vector2)[] blocks=Array.ConvertAll(Chairs,c=>(c+new Vector2(0,-3),new Vector2(12,7)));
    internal override System.Collections.Generic.IReadOnlyList<(Vector2 At,Vector2 Half)> Blocks=>blocks;
    int thrust,lead,last=-1;
    bool spent;
    Vector2 before;
    internal override bool Hurtable=>State!=Do.Gone;
    internal override bool Open=>State is Do.Slack or Do.Stuck or Do.Empty || Dizzy>0;
    internal override bool Lantern=>false;
    internal override bool Allows(Visit.Hall next)=>true;
    internal override void Collected()=>World.ThirdFarewell(Species);
    bool Hungry=>Me.Life<=FullLife/2;
    void Enter(Do state,float lasts){State=state;T=0;Lasts=lasts;}
    protected override void Arrive(){Me.Enemy=new(240,104);Enter(Do.Hang,1.4f);}

    internal override Vector2? Handy=>State==Do.Stuck && World.Tidehook?Spear:null;
    internal override string Prompt=>Handy is {} spot && Vector2.Distance(World.Feet,spot)<75?"Hook trident":"";
    internal override bool Use()
    {
        if(Prompt=="")return false;
        Disarmed=true;
        Enter(Do.Empty,3.4f);
        return true;
    }
    protected override void Act(StreetRun hero,float dt)
    {
        T+=dt;
        bool over=T>=Lasts;
        switch(State){
            case Do.Hang:
                Face(Target);
                var gap=Target-At;
                // The line drags him along. His feet do nothing.
                if(Sees && gap.Length()>84)Me.Enemy=Low(Beside(At+Route(Target)*dt*34));
                if(!hero.BreathOut){spent=false;break;}
                // He waits for a breath out that is long enough for a whole move.
                if(Moment(over && !spent && Quiet && Sees && hero.BreathLeft>(Hungry?3.4f:2.4f),dt))Decide();
                break;
            case Do.Aim:
                if(!over)break;
                Enter(Do.Stab,.24f);
                break;
            case Do.Stab:
                if(!over)break;
                if(++thrust<(Hungry?2:3)){Aim(.62f);break;}
                Done(hero);
                // Later the line pulls him up in the same breath, before anyone can answer.
                if(Hungry)Rise();else Enter(Do.Slack,2.3f);
                break;
            case Do.Throw:
                if(!over)break;
                Done(hero);Spear=Goal;Enter(Do.Stuck,3.4f);
                break;
            case Do.Stuck:if(over)Enter(Do.Hang,.7f);break;
            // With empty hands he is no good as bait. He goes up, and he comes down again.
            case Do.Empty:if(over)Rise();break;
            case Do.Tight:
                if(!over)break;
                Goal=Low(Ahead(lead,34));
                Mark(new(){Shape=Danger.Form.Disc,At=Goal,Size=DropSize,Warn=1.15f,Kind="drop"});
                Me.Below=true;
                Enter(Do.Gone,1.15f);
                break;
            case Do.Gone:
                if(Blows.Exists(b=>b.Kind=="drop" && !b.Landed))break;
                Me.Below=false;Me.Enemy=Goal;
                Done(hero);Enter(Do.Slack,2.3f);
                break;
            case Do.Slack:if(over)Enter(Do.Hang,.3f);break;
        }
        Me.Attack=State is Do.Aim or Do.Throw or Do.Gone?1:0;
    }
    // His helmet needs room below the fog.
    Vector2 Low(Vector2 p){p=World.Ground(p);return new(Math.Clamp(p.X,34,446),Math.Clamp(p.Y,Arena.Top+76,Arena.Bottom-22));}
    void Rise(){before=World.Feet;Landed=false;Enter(Do.Tight,.8f);}
    void Aim(float warn)
    {
        var goal=thrust==0?Ahead(lead,30):Target;
        Face(goal);
        // A short step with each thrust. The line lets him go no further.
        if(thrust>0)Me.Enemy=Low(At+Unit(goal-At)*Math.Clamp(Vector2.Distance(goal,At)-70,0,22));
        Goal=At+Unit(goal-At)*Stretch;
        Mark(new(){Shape=Danger.Form.Lane,At=At,To=Goal,Size=Wide,Warn=warn,Kind="thrust"});
        Enter(Do.Aim,warn);
    }
    static readonly string[] Kinds={"Thrust","Throw","Drop"};
    void Decide()
    {
        float side=Wit.Habits[Habit.StepSide],far=Wit.Habits[Habit.Distance],waits=Wit.Habits[Habit.Stands];
        float gap=Vector2.Distance(At,Target);
        var wish=new float[9];
        for(int kind=0;kind<3;kind++)for(int k=0;k<3;k++)
            wish[kind*3+k]=(kind==0?gap<130?.1f-.06f*far:-.4f:kind==1?.1f*far:.08f*waits)+(k==0?0:(k==1?-side:side)*.32f-.12f)-(kind==last?.35f:0);
        int pick=Pick(wish,Kinds);
        if(pick<0)return;
        last=pick/3;lead=pick%3==1?-1:pick%3==2?1:0;
        spent=true;
        Moves++;Landed=false;before=World.Feet;
        if(last==0){thrust=0;Aim(.95f);return;}
        if(last==2){Rise();return;}
        var goal=Ahead(lead,34);
        Face(goal);
        // It must land where the traveller can reach it.
        Goal=Vector2.Clamp(goal,new(60,62),new(420,236));
        if(Vector2.Distance(Goal,At)<30)Goal=At+Unit(Goal-At)*30;
        Mark(new(){Shape=Danger.Form.Lane,At=At,To=Goal,Size=Wide,Warn=1.3f,Kind="throw"});
        Enter(Do.Throw,1.3f);
    }
    void Done(StreetRun hero)
    {
        float side=Math.Clamp((hero.Feet.X-before.X)/28,-1,1);
        if(Math.Abs(side)>.2f)Wit.Note(Habit.StepSide,side);
        Wit.Note(Habit.Stands,Vector2.Distance(hero.Feet,before)<6?1:-1);
        Wit.Note(Habit.Distance,Vector2.Distance(before,At)/90-1);
        // The drop after empty hands was not a choice.
        Wit.Ended(Landed?1:0);
    }
}
