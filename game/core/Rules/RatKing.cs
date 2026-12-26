using System;
using System.Numerics;

/// <summary>His Majesty, the Rat King. He shouts out what he has learned, and then he really acts on it.</summary>
internal sealed class RatKing(Visit visit):Bout(visit,"burrow")
{
    internal enum Do { Stroll,Tuck,Roll,Crash,Bow,Charge,Stuck,Look,Throw,Search,Fetch,Eat }
    internal sealed class Cheese(Vector2 at){internal readonly Vector2 At=at;internal float Left=2,Shake;}
    internal const float RollWidth=21,ForkWidth=11,PlateSize=17,EatSeconds=2.4f;
    // Moves in the order of the save: roll, fork and plates, each straight, west or east. Then the cheese.
    const int Food=9;
    internal override float FullLife=>18;
    internal Do State {get;private set;}
    /// <summary>Seconds in this state, and how long it lasts.</summary>
    internal float T {get;private set;}
    internal float Lasts {get;private set;}
    internal float Part=>Lasts<=0?0:Math.Clamp(T/Lasts,0,1);
    /// <summary>How far he has rolled or run, for the drawing.</summary>
    internal override (string Name,float Part) Scene=>(State.ToString(),Part);
    internal float Travel {get;private set;}
    internal Vector2 Goal {get;private set;}
    internal readonly Cheese[] Cheeses={new(new(52,84)),new(new(428,84)),new(new(60,226))};
    /// <summary>The hole that he leaves through. It is much too small.</summary>
    internal static readonly Vector2 Hole=new(372,Arena.Top+4);
    internal int Lead {get;private set;}
    /// <summary>So close to the upper wall there is no room for his head.</summary>
    internal const float Front=Arena.Top+68;
    int plates;
    bool spent;
    bool eaten;
    Vector2 from;
    Cheese meal;

    internal override bool Open=>State is Do.Crash or Do.Stuck or Do.Search or Do.Eat || Dizzy>0;
    internal override bool Hurtable=>State!=Do.Roll;
    private protected override bool Nimble=>true;
    bool Angry=>Me.Life<=FullLife/2;
    void Enter(Do state,float lasts){State=state;T=0;Lasts=lasts;}
    protected override void Arrive()
    {
        Enter(Do.Stroll,1.5f);
        Say("Who let you into my pantry?",2.2f);
    }
    protected override void Wounded()
    {
        if(State==Do.Eat){Say("Not while I am eating!");eaten=true;Enter(Do.Search,.6f);}
    }
    protected override void Act(StreetRun hero,float dt)
    {
        T+=dt;
        NibbleCheck(hero,dt);
        bool over=T>=Lasts;
        switch(State){
            case Do.Stroll:
                Face(Target);
                var gap=Target-At;
                // He waddles around the traveller and keeps a table's length away.
                var way=gap.Length()>120?World.Steer(At,Target):gap.Length()<70?-Unit(gap):new Vector2(-gap.Y,gap.X)/Math.Max(1,gap.Length());
                if(!Stepping){Me.Enemy=World.Ground(At+way*dt*46);Travel+=dt*46;}
                if(Moment(over && Sees,dt))Decide(hero);
                break;
            case Do.Tuck:if(over){Enter(Do.Roll,9);from=At;Landed=false;}break;
            case Do.Bow:if(over){Enter(Do.Charge,9);from=At;Landed=false;}break;
            case Do.Roll:Run(hero,dt,250,RollWidth,Do.Crash);break;
            case Do.Charge:Run(hero,dt,350,ForkWidth+4,Do.Stuck);break;
            case Do.Look:if(over){plates=Angry?5:3;Enter(Do.Throw,.34f);Landed=false;Toss(hero);}break;
            case Do.Throw:
                Face(hero.Feet);
                if(over && plates>0){T=0;Toss(hero);}
                else if(over && Blows.TrueForAll(b=>b.Landed)){Learn();Say(Landed?"Ha! That was my best plate!":"Those were my best plates!");Enter(Do.Search,1.5f);}
                break;
            case Do.Fetch:
                Face(meal.At);
                Travel+=dt*92;
                if(meal.Left<=0){Learn();Say("My cheese!");Enter(Do.Search,1.8f);}
                else if(Walk(meal.At+new Vector2(meal.At.X<240?34:-34,8),92,dt) || T>4){Enter(Do.Eat,EatSeconds);Say("Mine. All mine.");}
                break;
            case Do.Eat:
                if(meal.Left<=0){Learn();Say("My cheese!");Enter(Do.Search,2);break;}
                float bite=dt/EatSeconds;
                Me.Life=Math.Min(FullLife,Me.Life+bite*3);
                if(over){eaten=true;meal.Left=0;Learn();Enter(Do.Stroll,1);}
                break;
            default:
                // He bounces off the upper wall, back into the light.
                if(State is Do.Crash or Do.Stuck && At.Y<Front)Me.Enemy=World.Ground(At+new Vector2(0,dt*260));
                if(over)Enter(Do.Stroll,Angry?.55f:.95f);
                break;
        }
        Me.Attack=State is Do.Stroll or Do.Crash or Do.Stuck or Do.Search?0:1;
    }
    void Learn()=>Wit.Ended(Landed?1:0);
    // A wheel of cheese breaks under two blows. Then it feeds nobody.
    void NibbleCheck(StreetRun hero,float dt)
    {
        if(Swung)spent=false;
        foreach(var one in Cheeses){
            one.Shake=Math.Max(0,one.Shake-dt);
            if(one.Left<=0 || spent || !hero.Hits(one.At-hero.Feet,World.Gear))continue;
            spent=true;one.Shake=.35f;
            if(--one.Left<=0 && State is not (Do.Eat or Do.Fetch))Say("Not the cheese!");
        }
    }
    void Decide(StreetRun hero)
    {
        float side=Wit.Habits[Habit.StepSide],far=Wit.Habits[Habit.Distance];
        var gap=hero.Feet-At;
        // A step west or east only leaves a path that runs north and south.
        bool across=Math.Abs(gap.Y)>Math.Abs(gap.X)*.7f;
        var wish=new float[10];
        for(int kind=0;kind<3;kind++)for(int lead=0;lead<3;lead++)
            wish[kind*3+lead]=(kind==2?.12f*far:kind==0?-.08f*far:0)+(lead==0?0:kind<2 && !across?-9:(lead==1?-side:side)*.32f-.12f);
        // The same trick twice in a row is dull.
        if(last>=0)for(int i=0;i<3;i++)if(wish[last*3+i]>-9)wish[last*3+i]-=.3f;
        meal=null;
        foreach(var one in Cheeses)if(one.Left>0 && (meal==null || Vector2.Distance(one.At,At)<Vector2.Distance(meal.At,At)))meal=one;
        wish[Food]=meal==null || eaten || Me.Life>FullLife-4?-9:.25f;
        eaten=false;
        for(int i=0;i<Food;i++)if(Battle.Banned(Kinds[i/3]))wish[i]=-9;
        if(Array.TrueForAll(wish,w=>w<=-9))return;
        int pick=Wit.Choose(At,Me.Life/FullLife,wish);
        if(pick<Food)Battle.Used(Kinds[pick/3]);
        Moves++;
        if(pick==Food){last=-1;Landed=false;Say("I need a small snack.");Enter(Do.Fetch,9);return;}
        last=pick/3;Lead=pick%3==1?-1:pick%3==2?1:0;
        Shout(side,far);
        Goal=Ahead(Lead);
        Face(Goal);
        if(last==2){Enter(Do.Look,.75f);return;}
        bool roll=last==0;
        float warn=roll?Angry?.72f:.86f:Angry?.66f:.78f;
        Path(roll?RollWidth:ForkWidth,warn);
        Enter(roll?Do.Tuck:Do.Bow,warn);
    }
    static readonly string[] Kinds={"roll","bow","plates"};
    int last=-1;
    void Path(float half,float warn)=>
        Mark(new(){Shape=Danger.Form.Lane,At=At,To=Through(At,Goal),Size=half,Warn=warn,Live=9,Kind="path"});
    // He says what he knows, and it is true. A clever traveller does the other thing.
    void Shout(float side,float far)
    {
        if(Lead!=0 && Math.Abs(side)>.12f)Say(Lead<0?"You always go left!":"You always go right!");
        else if(Lead!=0)Say(Lead<0?"I bet you go left!":"I bet you go right!");
        else if(last==2 && far>.3f)Say("You always stay far away!");
        else if(last==0 && far<-.3f)Say("You always stand too close!");
        else if(Wit.Habits[Habit.Stands]>.3f)Say("You always stand still!");
        else if(last==1)Say("Allow me to bow.");
    }
    void Toss(StreetRun hero)
    {
        plates--;
        int lead=plates%2==0?Lead:0;
        Mark(new(){At=Ahead(lead,30),Size=PlateSize,Warn=.92f,Kind="plate"});
    }
    void Run(StreetRun hero,float dt,float speed,float width,Do end)
    {
        var path=Blows.Find(b=>b.Kind=="path");
        var to=path?.To ?? At;
        var gap=to-At;
        float step=Math.Min(gap.Length(),speed*dt);
        Travel+=step;
        if(step>0){Me.Enemy=World.Ground(At+Unit(gap)*step);Face(to);}
        if(!Landed && Vector2.Distance(At,hero.Feet)<width)Wound(At-Unit(gap)*8);
        if(gap.Length()>6 && T<3)return;
        if(path!=null)Blows.Remove(path);
        float side=Math.Clamp((hero.Feet.X-Before.X)/30,-1,1);
        if(Math.Abs(side)>.2f)Wit.Note(Habit.StepSide,side);
        Wit.Note(Habit.Stands,Math.Abs(side)<.2f?1:-1);
        Wit.Note(Habit.Distance,Vector2.Distance(from,Before)/90-1);
        Learn();
        // An angry king rolls twice before he looks where he is going.
        if(end==Do.Crash && Angry && !second && !Landed && Sees){
            second=true;Lead=0;Goal=Target;Face(Goal);Path(RollWidth,.8f);Enter(Do.Tuck,.8f);return;
        }
        second=false;
        bool fooled=Lead!=0 && !Landed;
        if(fooled)Say(Lead<0?"You were supposed to go left!":"You were supposed to go right!");
        else if(Landed)Say("Ha! A royal hit!");
        else if(end==Do.Stuck)Say("Who put a wall there?");
        Enter(end,fooled?2.5f:Landed?1.1f:1.8f);
    }
    bool second;
    Vector2 Before=>Goal-new Vector2(Lead*38,0);

    protected override void Fell()=>Say("You win! But nobody wins twice!",2.4f);
    protected override void Aftermath(float dt)
    {
        T+=dt;
        if(After is >1.3f and <4){Face(Hole);Travel+=dt*120;Walk(Hole+new Vector2(0,10),150,dt,2);}
        if(After>4 && After-dt<=4)Say("I am not stuck.",1.8f);
        if(After>6 && After-dt<=6)Say("I am a little stuck.",1.6f);
    }
    /// <summary>From 0 to 1 while he squeezes through the wall. Above 1 he is gone.</summary>
    internal float Squeeze=>Past?2:Math.Max(0,(After-3.6f)/4.2f);
}
