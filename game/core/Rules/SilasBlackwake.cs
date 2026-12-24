using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

/// <summary>Captain Silas Blackwake. He waits. The longer he stands still, the harder his next cut.</summary>
internal sealed class SilasBlackwake(Visit visit):Bout(visit,"blackwake")
{
    internal enum Do { Stand,Walk,Still,Draw,Cut,Sunk,Rattle,Stuck,Drag,Guns,Break }
    internal const float FirstStep=1,SecondStep=2,HookWidth=8,GunHalf=25;
    static readonly float[] Waits={.55f,1.35f,2.35f},Length={112,160,226},Wide={13,19,27},Rest={1.1f,1.7f,2.4f};
    internal override float FullLife=>17;
    internal Do State {get;private set;}
    internal float T {get;private set;}
    internal float Lasts {get;private set;}
    internal float Part=>Lasts<=0?0:Math.Clamp(T/Lasts,0,1);
    internal override (string Name,float Part) Scene=>(State.ToString(),Part);
    /// <summary>How long he has stood still: 0, 1 or 2 steps.</summary>
    internal int Depth {get;private set;}
    internal float Travel {get;private set;}
    internal Vector2 Goal {get;private set;}
    internal Vector2 From {get;private set;}
    /// <summary>The mast that holds the hook now.</summary>
    internal Vector2? Caught {get;private set;}
    /// <summary>The hook holds the traveller.</summary>
    internal bool Pulls {get;private set;}
    internal static readonly Vector2[] Masts={new(128,132),new(352,132)};
    internal static readonly float[] Ports={36,138,240,342,444};
    /// <summary>Holes in the deck. They stay far from the masts and from the middle, so nobody gets stuck.</summary>
    internal static readonly (Vector2 At,Vector2 Half)[] Holes={(new(92,226),new(44,20)),(new(392,224),new(46,21))};
    internal int Broken {get;private set;}
    readonly List<(Vector2,Vector2)> blocks=new(Masts.Select(m=>(m,new Vector2(12,8))));
    internal override IReadOnlyList<(Vector2 At,Vector2 Half)> Blocks=>blocks;
    float patience;
    int lead,last=-1;
    Vector2 before;
    internal override bool Open=>State is Do.Sunk or Do.Stuck || Dizzy>0;
    bool Angry=>Me.Life<=FullLife/2;
    void Enter(Do state,float lasts){State=state;T=0;Lasts=lasts;}
    protected override void Arrive(){Me.Enemy=new(240,104);Enter(Do.Stand,1.8f);}
    protected override void Wounded()
    {
        // A blow on his blade spoils the wait. He cuts at once, and too early.
        if(State==Do.Still && Me.Life>0){Depth=0;Early=true;Begin(.5f);}
    }
    internal bool Early {get;private set;}
    protected override void Act(StreetRun hero,float dt)
    {
        T+=dt;
        bool over=T>=Lasts;
        switch(State){
            case Do.Stand:Face(Target);if(over)Next();break;
            case Do.Break:if(over){blocks.Add(Holes[Broken-1]);Next();}break;
            case Do.Walk:
                Face(Target);
                var gap=Target-At;
                // He drifts to the distance that he likes, and he takes his time.
                var way=gap.Length()>112?Route(Target):gap.Length()<70?-Unit(gap):new Vector2(-gap.Y,gap.X)/Math.Max(1,gap.Length())*.6f;
                Me.Enemy=Low(Beside(At+way*dt*40));
                Travel+=dt*40;
                if(Moment(over && Quiet && Sees,dt))Decide();
                break;
            case Do.Still:
                Face(Target);
                Depth=T>=SecondStep?2:T>=FirstStep?1:0;
                if(over && Sees)Begin(.62f);
                break;
            case Do.Draw:
                if(!over)break;
                From=At;Enter(Do.Cut,.2f);
                break;
            case Do.Cut:
                Me.Enemy=Low(Vector2.Lerp(From,Goal,Part));
                if(!over)break;
                Note(hero);Wit.Ended(Landed?1:0);
                // The harder the cut, the deeper the blade sits in the planks.
                Enter(Do.Sunk,Early?2.2f:Rest[Depth]);Early=false;
                break;
            case Do.Rattle:
                if(Blows.Any(b=>b.Kind=="hook" && !b.Landed))break;
                if(Landed){Pulls=true;Enter(Do.Drag,.42f);From=hero.Feet;}
                else if(Caught!=null)Enter(Do.Stuck,2.6f);
                else Enter(Do.Drag,.8f);
                Note(hero);Wit.Ended(Landed?1:0);
                break;
            case Do.Drag:
                if(Pulls && Vector2.Distance(hero.Feet,At)>36)hero.PullTo(At,dt*420);
                if(!over)break;
                Pulls=false;Next();
                break;
            case Do.Stuck:if(over){Caught=null;Next();}break;
            case Do.Guns:
                Face(Target);
                if(Blows.Any(b=>b.Kind=="guns" && !b.Landed))break;
                Note(hero);Wit.Ended(Landed?1:0);Next();
                break;
            case Do.Sunk:if(over)Next();break;
        }
        Me.Attack=State is Do.Draw or Do.Cut or Do.Rattle or Do.Guns?1:0;
    }
    // Close to the upper wall there is no room for his hat.
    Vector2 Low(Vector2 p){p=World.Ground(p);return new(p.X,Math.Max(p.Y,Arena.Top+84));}
    void Next()
    {
        // The deck breaks twice. Under it there is no sea.
        int due=Me.Life<=FullLife*.34f?2:Me.Life<=FullLife*.67f?1:0;
        if(due>Broken && Quiet){
            var hole=Holes[Broken++];
            Mark(new(){Shape=Danger.Form.Disc,At=hole.At,Size=hole.Half.X+4,Warn=1.5f,Kind="deck"});
            Enter(Do.Break,1.5f);
            return;
        }
        Enter(Do.Walk,Angry?.7f:1.1f);
    }
    // The way of the cut is marked before he moves.
    void Begin(float warn)
    {
        var goal=Ahead(lead,30);
        Face(goal);
        before=World.Feet;
        Goal=Through(At,goal==At?At+Vector2.UnitY:goal,Length[Depth]);
        Mark(new(){Shape=Danger.Form.Lane,At=At,To=Goal,Size=Wide[Depth],Warn=warn,Damage=Depth==2?1.5f:1,Kind="cut"});
        Enter(Do.Draw,warn);
    }
    static readonly string[] Kinds={"quick","long","longest","hook","guns"};
    void Decide()
    {
        float side=Wit.Habits[Habit.StepSide],far=Wit.Habits[Habit.Distance],waits=Wit.Habits[Habit.Stands];
        var wish=new float[15];
        for(int kind=0;kind<5;kind++)for(int k=0;k<3;k++)
            wish[kind*3+k]=(kind==0?-.05f*far:kind==1?.05f:kind==2?.12f*waits:kind==3?.14f*far:0)+(k==0?0:kind==4?-.05f:(k==1?-side:side)*.32f-.12f)-(kind==last?.4f:0);
        int pick=Pick(wish,Kinds);
        if(pick<0)return;
        last=pick/3;lead=pick%3==1?-1:pick%3==2?1:0;
        Moves++;Landed=false;Depth=0;before=World.Feet;
        if(last<3){patience=Waits[last];Enter(Do.Still,patience);return;}
        if(last==3){
            var goal=Ahead(lead,30);
            Face(goal);
            Goal=Through(At,goal,330);Caught=null;
            // A mast in the way catches the hook.
            foreach(var mast in Masts.OrderBy(m=>Vector2.Distance(m,At))){
                float along=Vector2.Dot(mast-At,Unit(Goal-At));
                var near=At+Unit(Goal-At)*along;
                if(along<30 || along>Vector2.Distance(At,Goal) || Vector2.Distance(near,mast)>20)continue;
                Goal=mast;Caught=mast;break;
            }
            Mark(new(){Shape=Danger.Form.Lane,At=At,To=Goal,Size=HookWidth,Warn=.95f,Damage=.5f,Kind="hook"});
            Enter(Do.Rattle,.95f);
            return;
        }
        // The guns fire one after another: from the left, from the right, or from the middle outward.
        for(int i=0;i<5;i++){
            int turn=lead==0?Math.Abs(i-2):lead<0?i:4-i;
            Mark(new(){Shape=Danger.Form.Lane,At=new(Ports[i],Arena.Top+GunHalf-6),To=new(Ports[i],Arena.Bottom-8),Size=GunHalf,Warn=1.05f+turn*(lead==0?.42f:.28f),Kind="guns"});
        }
        Enter(Do.Guns,1.05f);
    }
    // The breaking deck throws the traveller off, but it does no harm.
    protected override void Fall(Danger blow){if(blow.Kind=="deck")blow.Struck=true;}
    void Note(StreetRun hero)
    {
        float side=Math.Clamp((hero.Feet.X-before.X)/28,-1,1);
        if(Math.Abs(side)>.2f)Wit.Note(Habit.StepSide,side);
        Wit.Note(Habit.Stands,Vector2.Distance(hero.Feet,before)<6?1:-1);
        Wit.Note(Habit.Distance,Vector2.Distance(before,At)/90-1);
    }
    protected override void Fell(){T=0;Caught=null;Pulls=false;Broken=Holes.Length;foreach(var hole in Holes)if(!blocks.Contains(hole))blocks.Add(hole);}
}
