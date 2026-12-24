using System;
using System.Linq;
using System.Numerics;

/// <summary>Rosethorn, the Briar Queen. She is only a mask. The flower that wears it is the queen.</summary>
internal sealed class Rosethorn(Visit visit):Bout(visit,"thorncourt")
{
    internal enum Do { Rise,Wait,Storm,Close,Wall,Tired,Sink,Travel }
    /// <summary>One flower. The first is the great rose, which nobody can close.</summary>
    internal sealed class Flower(Vector2 at){internal readonly Vector2 At=at;internal float Shut;internal bool Open=>Shut<=0;}
    internal const float ShutSeconds=7;
    // Three attacks, each straight at the traveller, west or east.
    internal override float FullLife=>13;
    internal readonly Flower[] Flowers={new(new(240,84)),new(new(84,116)),new(new(396,116)),new(new(132,226)),new(new(348,226))};
    /// <summary>The grave without a name, where she rests at the end.</summary>
    internal static readonly Vector2 Grave=new(240,168);
    internal Do State {get;private set;}
    internal float T {get;private set;}
    internal float Lasts {get;private set;}
    internal float Part=>Lasts<=0?0:Math.Clamp(T/Lasts,0,1);
    internal override (string Name,float Part) Scene=>(State.ToString(),Part);
    /// <summary>The flower that wears the mask, and the one before it.</summary>
    internal int Now {get;private set;}
    internal int From {get;private set;}
    int left;
    Vector2 before;

    internal override (Vector2 At,Vector2 Half)? Bulk=>(new(240,40),new(74,40));
    internal bool Up=>State is not (Do.Sink or Do.Travel) && !(State==Do.Rise && Part<.5f);
    internal override bool Hurtable=>Up;
    internal override bool Open=>State==Do.Tired || Dizzy>0;
    bool Angry=>Me.Life<=FullLife/2;
    void Enter(Do state,float lasts){State=state;T=0;Lasts=lasts;}
    protected override void Arrive()
    {
        Me.Enemy=Flowers[0].At;
        Enter(Do.Wait,1.8f);left=1;
    }
    /// <summary>The way under the ground from the great rose to a flower.</summary>
    internal static Vector2 Root(Vector2 flower,float t)
    {
        Vector2 a=new(240+Math.Sign(flower.X-240)*52,70),b=new((a.X+flower.X)/2,flower.Y+(flower.Y>170?-60:26));
        return Vector2.Lerp(Vector2.Lerp(a,b,t),Vector2.Lerp(b,flower,t),t);
    }
    /// <summary>The bump in the ground while the mask travels. It shows where she goes.</summary>
    internal Vector2 Bump
    {
        get {
            float t=Part*2;
            if(From==0)return Root(Flowers[Now].At,Part);
            if(Now==0)return Root(Flowers[From].At,1-Part);
            return t<1?Root(Flowers[From].At,1-t):Root(Flowers[Now].At,t-1);
        }
    }
    // The flame of the lantern closes the nearest flower. It forgets the night for a while.
    private protected override void Startle()
    {
        if(Beaten)return;
        int near=Enumerable.Range(1,4).OrderBy(i=>Vector2.Distance(Flowers[i].At,World.Feet)).First();
        // The rose stays open, so one place is always left.
        Flowers[near].Shut=ShutSeconds;
        if(near==Now && Up)base.Startle();
        if(near==Now && State==Do.Travel)Leave();
    }
    void Leave()
    {
        int old=Now;
        var open=Enumerable.Range(0,5).Where(i=>i!=old && Flowers[i].Open).ToArray();
        // She likes to come up far from a traveller who comes close, and near one who stays away.
        float far=Wit.Habits[Habit.Distance];
        Now=open.OrderByDescending(i=>-far*Vector2.Distance(Flowers[i].At,Target)/200+Wit.Roll()).First();
        From=old;
        Enter(Do.Travel,From==0||Now==0?.75f:1.05f);
    }
    protected override void Act(StreetRun hero,float dt)
    {
        T+=dt;
        foreach(var one in Flowers)one.Shut=Math.Max(0,one.Shut-dt);
        Face(Target);
        bool over=T>=Lasts;
        if(State!=Do.Travel && State!=Do.Sink && !Flowers[Now].Open)Enter(Do.Sink,.35f);
        switch(State){
            case Do.Wait:if(Moment(over && Quiet && Sees,dt))Decide(hero);break;
            case Do.Storm:case Do.Close:case Do.Wall:
                if(Blows.Any(b=>!b.Landed))break;
                Note(hero);
                Wit.Ended(Landed?1:0);
                if(--left>0){Enter(Do.Wait,.35f);break;}
                Enter(Do.Tired,Angry?1.7f:2f);
                break;
            case Do.Tired:if(over)Enter(Do.Sink,.45f);break;
            case Do.Sink:if(over)Leave();break;
            case Do.Travel:
                Me.Enemy=Visit.FloorPoint(Bump);
                if(over){Me.Enemy=Flowers[Now].At;Enter(Do.Rise,.55f);}
                break;
            case Do.Rise:if(over){left=Angry?3:2;Enter(Do.Wait,.3f);}break;
        }
        Me.Attack=State is Do.Storm or Do.Close or Do.Wall?1:0;
    }
    static readonly string[] Kinds={"petals","flower","thorns"};
    int last=-1;
    void Decide(StreetRun hero)
    {
        float side=Wit.Habits[Habit.StepSide],far=Wit.Habits[Habit.Distance],still=Wit.Habits[Habit.Stands];
        var wish=new float[9];
        for(int kind=0;kind<3;kind++)for(int lead=0;lead<3;lead++)
            wish[kind*3+lead]=(kind==0?.1f*far:kind==1?.14f*still:-.05f*far)+(lead==0?0:(lead==1?-side:side)*.32f-.12f)-(kind==last?.35f:0);
        int pick=Pick(wish,Kinds);
        if(pick<0)return;
        int step=pick%3==1?-1:pick%3==2?1:0;
        last=pick/3;Moves++;Landed=false;before=hero.Feet;
        if(last==0){
            // The petals fly in three gusts, or in five. Between two gusts the air is still.
            var way=Ahead(step)-At;
            float aim=MathF.Atan2(way.Y,way.X);
            int wings=Angry?2:1;
            for(int k=-wings;k<=wings;k++)
                Mark(new(){Shape=Danger.Form.Fan,At=At,Angle=aim+k*.66f,Half=.17f,Size=300,Warn=1.05f,Kind="petals"});
            Enter(Do.Storm,1.05f);
        }else if(last==1){
            Mark(new(){At=Ahead(step,30),Size=35,Warn=.95f,Kind="flower"});
            if(Angry)Mark(new(){At=Ahead(-step,64),Size=35,Warn=1.35f,Kind="flower"});
            Enter(Do.Close,1);
        }else{
            // The wall crosses the way of the traveller and stands for a moment.
            var goal=Ahead(step,34);
            var way=Unit(goal-At);
            var cross=new Vector2(-way.Y,way.X);
            Thorns(goal-cross*120,goal+cross*120);
            if(Angry)Thorns(At+way*20,goal+way*90);
            Enter(Do.Wall,.95f);
        }
        void Thorns(Vector2 a,Vector2 b)=>
            Mark(new(){Shape=Danger.Form.Lane,At=Visit.FloorPoint(a),To=Visit.FloorPoint(b),Size=8,Warn=.95f,Live=1.7f,Kind="thorns"});
    }
    void Note(StreetRun hero)
    {
        float side=Math.Clamp((hero.Feet.X-before.X)/28,-1,1);
        if(Math.Abs(side)>.2f)Wit.Note(Habit.StepSide,side);
        Wit.Note(Habit.Stands,Vector2.Distance(hero.Feet,before)<6?1:-1);
        Wit.Note(Habit.Distance,Vector2.Distance(before,At)/90-1);
    }
    protected override void Fell(){T=0;Me.Enemy=Flowers[Now].At;}
    /// <summary>From 0 to 1 while the mask floats down to the grave.</summary>
    internal float Float=>Past?1:Math.Clamp((After-1.2f)/2.4f,0,1);
}
