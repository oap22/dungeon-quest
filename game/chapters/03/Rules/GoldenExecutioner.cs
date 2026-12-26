using System;
using System.Linq;
using System.Numerics;

/// <summary>The Golden Executioner. Each cut leaves a line of gold, and half a second later it runs back along that line.</summary>
/// <remarks>The way back hits everyone who stands there: his guards, and himself. He follows the traveller, so he can be led into his own line.</remarks>
internal sealed class GoldenExecutioner(Visit visit):Bout(visit,"tomb")
{
    internal enum Do { Stride,Drag,Cut,Struck,Rest }
    internal enum Blow { Wide,Spin,Long }
    internal const float Near=44,Far=100,Back=.5f,Follow=54,GuardReach=26;
    internal override float FullLife=>18;
    internal Do State {get;private set;}
    internal Blow Now {get;private set;}
    internal float T {get;private set;}
    internal float Lasts {get;private set;}
    internal float Part=>Lasts<=0?0:Math.Clamp(T/Lasts,0,1);
    internal override (string Name,float Part) Scene=>(State==Do.Drag?Now.ToString():State.ToString(),Part);
    internal Vector2 Goal {get;private set;}
    internal float Travel {get;private set;}
    /// <summary>How often his own cut has hit him, and how many guards it took.</summary>
    internal int OwnCuts {get;private set;}
    internal int GuardsCut {get;private set;}
    /// <summary>The guards came out of the wall.</summary>
    internal bool Called {get;private set;}
    internal Foe[] Guards {get;private set;}=Array.Empty<Foe>();
    /// <summary>Seconds since each guard fell, for the picture.</summary>
    internal readonly float[] Sand={9,9};
    readonly Danger[] stabs=new Danger[2];
    readonly float[] rest={1.6f,3.1f};
    int lead,last=-1;
    bool told;
    Vector2 before;
    internal override bool Open=>State is Do.Struck or Do.Rest || Dizzy>0;
    internal override bool Lantern=>false;
    internal override bool Allows(Visit.Hall next)=>true;
    internal override void Collected()=>World.ThirdFarewell(Species);
    internal override bool Movable(Foe foe)=>foe!=Me;
    internal override bool SignatureAllowed(Foe foe)=>foe.Life>0;
    internal override string Kind(Foe foe)=>foe==Me?Species:"Soldier";
    void Enter(Do state,float lasts){State=state;T=0;Lasts=lasts;}
    protected override void Arrive()
    {
        Me.Enemy=new(240,112);
        Guards=new[]{new Foe(),new Foe()};
        Battle.Foes=new[]{Me,Guards[0],Guards[1]};
        Enter(Do.Stride,1.3f);
    }
    protected override void Act(StreetRun hero,float dt)
    {
        T+=dt;
        bool over=T>=Lasts;
        Watch(hero,dt);
        switch(State){
            case Do.Stride:
                Face(Target);
                if(Sees && Vector2.Distance(At,Target)>64){Me.Enemy=Low(At+World.Steer(At,Target)*dt*36);Travel+=dt*36;}
                // The long axe is no good at close range, so he makes room.
                else if(Sees && Vector2.Distance(At,Target)<56){Me.Enemy=Low(At-Unit(Target-At)*dt*30);Travel+=dt*30;}
                if(!Called && Me.Life<=FullLife/2 && Quiet){Call();break;}
                if(Moment(over && Quiet && Sees,dt))Decide();
                break;
            case Do.Drag:
                if(!over)break;
                // The same ground once more, and the same edges.
                var first=Blows.Last(b=>b.Kind=="cut");
                Mark(new(){Shape=first.Shape,At=first.At,To=first.To,Size=first.Size,Hollow=first.Hollow,Angle=first.Angle,Half=first.Half,Warn=Back,Kind="back"});
                Enter(Do.Cut,Back);
                break;
            case Do.Cut:
                // He goes after the traveller, and he does not look where his line is.
                if(Sees && T<Back*.8f){
                    var gap=Target-At;
                    if(gap.Length()>30){Me.Enemy=Low(At+Unit(gap)*dt*Follow/(Back*.8f));Travel+=dt*60;}
                }
                break;
            case Do.Struck:case Do.Rest:
                if(told){told=false;Note(hero);}
                if(over)Enter(Do.Stride,Me.Life<=FullLife/2?.5f:.9f);break;
        }
        Me.Attack=State is Do.Drag or Do.Cut?1:0;
    }
    protected override void Fall(Danger blow)
    {
        if(blow.Kind!="back")return;
        told=true;
        foreach(var guard in Guards)if(guard.Life>0 && blow.Holds(guard.Enemy,3)){
            guard.Life=0;guard.Flash=.2f;GuardsCut++;Drop(guard);
        }
        if(!blow.Holds(At,3)){Enter(Do.Rest,1.7f);return;}
        // The cut comes home.
        OwnCuts++;
        Me.Life=Math.Max(.5f,Me.Life-3);Me.Flash=.2f;Me.HeavyHit=true;
        Enter(Do.Struck,3);
    }
    void Note(StreetRun hero)
    {
        float side=Math.Clamp((hero.Feet.X-before.X)/28,-1,1);
        if(Math.Abs(side)>.2f)Wit.Note(Habit.StepSide,side);
        Wit.Note(Habit.Stands,Vector2.Distance(hero.Feet,before)<6?1:-1);
        Wit.Note(Habit.Distance,Vector2.Distance(before,At)/90-1);
        Wit.Ended(Landed?1:0);
    }
    Vector2 Low(Vector2 p){p=World.Ground(p);return new(Math.Clamp(p.X,40,440),Math.Clamp(p.Y,Arena.Top+82,Arena.Bottom-20));}
    static readonly string[] Kinds={"Wide","Spin","Long"};
    void Decide()
    {
        float side=Wit.Habits[Habit.StepSide],far=Wit.Habits[Habit.Distance],waits=Wit.Habits[Habit.Stands];
        float gap=Vector2.Distance(At,Target);
        var wish=new float[9];
        for(int kind=0;kind<3;kind++)for(int k=0;k<3;k++)
            // The spin goes all the way round, so it has one place on the list.
            wish[kind*3+k]=kind==1 && k>0?-9:(gap<Near+4?kind==2?.4f:-.4f:kind==0?.12f:kind==1?gap<Far?.16f-.06f*far:-.4f:gap>70?.1f*far+.06f*waits:-.2f)+(k==0?0:(k==1?-side:side)*.32f-.12f)-(kind==last?.4f:0);
        int pick=Pick(wish,Kinds);
        if(pick<0)return;
        last=pick/3;lead=pick%3==1?-1:pick%3==2?1:0;
        Moves++;Landed=false;before=World.Feet;Now=(Blow)last;
        Goal=Ahead(lead,32);Face(Goal);
        float angle=MathF.Atan2(Goal.Y-At.Y,Goal.X-At.X);
        float warn=Now==Blow.Long?1.3f:1.55f;
        Mark(Now switch{
            Blow.Wide=>new(){Shape=Danger.Form.Fan,At=At,Size=Far,Hollow=Near,Angle=angle,Half=1.25f,Warn=warn,Kind="cut"},
            Blow.Spin=>new(){Shape=Danger.Form.Disc,At=At,Size=Far-6,Hollow=Near,Warn=warn,Kind="cut"},
            // The long cut starts in front of his feet and runs on to the wall.
            _=>new(){Shape=Danger.Form.Lane,At=At+Unit(Goal-At)*Math.Min(36,gap*.5f),To=Through(At,Goal,250),Size=15,Warn=warn,Kind="cut"}
        });
        Enter(Do.Drag,warn);
    }

    // The guards take turns with their master. Two marks never lie on the floor at the same time.
    void Call()
    {
        Called=true;
        for(int i=0;i<2;i++){Guards[i].Life=2;Guards[i].Enemy=new(i==0?92:388,96);Guards[i].Below=false;}
        Enter(Do.Stride,1.5f);
    }
    void Drop(Foe guard)
    {
        int i=Array.IndexOf(Guards,guard);
        guard.Below=true;Sand[i]=0;
        if(stabs[i]!=null)Blows.Remove(stabs[i]);
        stabs[i]=null;
        World.DropHeart(guard.Enemy);
    }
    internal Danger Stab(int i)=>stabs[i];
    void Watch(StreetRun hero,float dt)
    {
        for(int i=0;i<2;i++){
            var guard=Guards[i];
            guard.Flash=Math.Max(0,guard.Flash-dt);Sand[i]+=dt;
            if(guard.Life<=0)continue;
            if(Strike(guard,1,4) && guard.Life<=0){Drop(guard);continue;}
            // In the ice he drops the blow that he had marked.
            if(guard.Frozen>0){if(stabs[i]!=null)Blows.Remove(stabs[i]);stabs[i]=null;continue;}
            float pace=Battle.Pace(guard,dt);
            if(stabs[i] is {} stab){if(stab.Landed){stabs[i]=null;rest[i]=2.4f+i*.7f;}continue;}
            rest[i]-=pace;
            if(!Sees)continue;
            var gap=Target-guard.Enemy;
            // One stands on each side of the traveller. That is where the line will be.
            var post=Target+new Vector2(i==0?-40:40,-8);
            if(Vector2.Distance(guard.Enemy,post)>6)guard.Enemy=Visit.FloorPoint(guard.Enemy+Unit(post-guard.Enemy)*pace*38);
            if(rest[i]>0 || gap.Length()>62 || !Quiet || State is not (Do.Stride or Do.Rest) || !Battle.Starts(guard,"Stab"))continue;
            stabs[i]=Mark(new(){Shape=Danger.Form.Lane,At=guard.Enemy,To=guard.Enemy+Unit(gap)*62,Size=8,Warn=.9f,Damage=.5f,Kind="stab"});
        }
    }
    private protected override void Startle(){base.Startle();stabs[0]=stabs[1]=null;}
    protected override void Fell(){foreach(var guard in Guards){guard.Life=0;guard.Below=true;}}
}
