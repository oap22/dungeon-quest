using System;
using System.Collections.Generic;
using System.Numerics;

/// <summary>Commander Eirik. Thawed, he goes on with the fight that he was in when he froze. His enemy is long gone.</summary>
/// <remarks>Until he has lost a third of his life he does not see the traveller. Then it becomes a real duel.</remarks>
internal sealed class CommanderEirik(Visit visit):Bout(visit,"glacier")
{
    internal enum Do { Ice,Thaw,Steps,Old,Turn,Walk,Guard,Counter,Sweep,Wave,Rest }
    internal const float Swing=80,OldReach=96;
    internal override float FullLife=>24;
    internal Do State {get;private set;}
    internal float T {get;private set;}
    internal float Lasts {get;private set;}
    internal float Part=>Lasts<=0?0:Math.Clamp(T/Lasts,0,1);
    internal override (string Name,float Part) Scene=>(State.ToString(),Part);
    /// <summary>The place that he strikes at.</summary>
    internal Vector2 Goal {get;private set;}
    /// <summary>Footprints of someone who is not there. Each has an age.</summary>
    internal readonly List<(Vector2 At,Vector2 Way,bool Left,float Born)> Prints=new();
    /// <summary>He has seen the traveller.</summary>
    internal bool Awake {get;private set;}
    /// <summary>The traveller has struck the still blade at least once.</summary>
    internal bool Countered {get;private set;}
    internal float Travel {get;private set;}
    Vector2 ghost=new(330,132),step,before;
    float stride;
    int lead,last=-1,words;
    internal override bool Hurtable=>State is not (Do.Ice or Do.Thaw or Do.Turn or Do.Guard);
    internal override bool Open=>State is Do.Steps or Do.Old or Do.Rest || Dizzy>0;
    internal override bool Lantern=>false;
    internal override bool Allows(Visit.Hall next)=>true;
    internal override void Collected()=>World.ThirdFarewell(Species);
    private protected override bool Nimble=>true;
    private protected override Vector2 Foothold(Vector2 to)=>Low(to);
    bool Hard=>Me.Life<=FullLife/3;
    void Enter(Do state,float lasts){State=state;T=0;Lasts=lasts;}
    protected override void Arrive(){Me.Enemy=new(240,112);Enter(Do.Ice,0);}

    internal override Vector2? Handy=>State==Do.Ice && !Battle.Cleared && World.Progress.Taken.Contains("grove:Ember Lantern")?At:null;
    internal override string Prompt=>Handy is {} spot && Vector2.Distance(World.Feet,spot)<58?"Ember Lantern":"";
    internal override bool Use()
    {
        if(Prompt=="")return false;
        Enter(Do.Thaw,1.5f);
        return true;
    }
    internal override void Begin(){if(State==Do.Ice)Enter(Do.Thaw,1.5f);}
    protected override void Act(StreetRun hero,float dt)
    {
        T+=dt;
        bool over=T>=Lasts;
        if(!Awake && State is Do.Steps or Do.Old && Me.Life<=FullLife*2/3){
            // The blade in his side is real. He looks round.
            Awake=true;Blows.RemoveAll(b=>!b.Landed);
            Say("You are not him.",2.2f);
            Enter(Do.Turn,2);
            return;
        }
        switch(State){
            case Do.Ice:return;
            case Do.Thaw:if(over)Walks();break;
            case Do.Steps:
                // The one who is gone walks round him. The snow shows where.
                var gap=step-ghost;
                float far=Math.Min(gap.Length(),dt*92);
                ghost+=Unit(gap)*far;stride+=far;
                if(stride>13){
                    stride=0;var way=Unit(gap);bool left=Prints.Count>0 && !Prints[^1].Left;
                    Prints.Add((ghost+new Vector2(-way.Y,way.X)*(left?4:-4),way,left,Clock));
                    if(Prints.Count>26)Prints.RemoveAt(0);
                }
                Face(ghost);
                if(Vector2.Distance(At,ghost)>66)Me.Enemy=Low(At+Unit(ghost-At)*dt*30);
                if(far>0 && gap.Length()>2)break;
                Goal=ghost;Face(Goal);
                Mark(new(){Shape=Danger.Form.Fan,At=At,Size=OldReach,Angle=MathF.Atan2(Goal.Y-At.Y,Goal.X-At.X),Half=.5f,Warn=.85f,Kind="old"});
                if(words++%3==0)Say(words%2==1?"Not past me.":"You will not reach her.",1.8f);
                Moves++;Enter(Do.Old,.85f);
                break;
            case Do.Old:
                if(T<Lasts+.75f)break;
                Walks();
                break;
            case Do.Turn:Face(Target);if(over)Enter(Do.Walk,.5f);break;
            case Do.Walk:
                Face(Target);
                var to=Target-At;
                if(Sees && !Stepping && to.Length()>58){Me.Enemy=Low(At+World.Steer(At,Target)*dt*42);Travel+=dt*42;}
                if(Moment(over && Quiet && Sees,dt))Decide();
                break;
            case Do.Guard:
                Face(Target);
                if(hero.Hits(At-hero.Feet,World.Gear)){
                    // The still blade was a question. This is the answer.
                    Countered=true;Aim(hero.Feet,.65f);
                    Enter(Do.Counter,.65f);
                    break;
                }
                // Patience is the way through. He lowers the blade first.
                if(over){Done(hero);Enter(Do.Rest,2.2f);}
                break;
            case Do.Counter:if(over){Done(hero);Enter(Do.Rest,1.3f);}break;
            case Do.Sweep:if(over){Done(hero);Enter(Do.Rest,2.1f);}break;
            case Do.Wave:if(over){Done(hero);Enter(Do.Rest,2.3f);}break;
            case Do.Rest:if(over)Enter(Do.Walk,Hard?.45f:.8f);break;
        }
        Me.Attack=State is Do.Old or Do.Counter or Do.Sweep or Do.Wave?1:0;
    }
    Vector2 Low(Vector2 p){p=World.Ground(p);return new(Math.Clamp(p.X,40,440),Math.Clamp(p.Y,Arena.Top+72,Arena.Bottom-20));}
    // The next steps of the old fight. He knows them by heart, so there is nothing to choose.
    void Walks()
    {
        float a=MathF.Atan2(ghost.Y-At.Y,ghost.X-At.X)+(Wit.Roll()<.5f?-1:1)*(1.1f+Wit.Roll()*1.2f);
        for(int i=0;i<8;i++,a+=.7f){
            step=At+new Vector2(MathF.Cos(a),MathF.Sin(a)*.8f)*62;
            if(World.Ground(step)==step && step.Y>70 && step.Y<250 && step.X is >50 and <430)break;
        }
        step=World.Ground(step);stride=9;
        Enter(Do.Steps,0);
    }
    void Aim(Vector2 at,float warn)
    {
        Goal=At+Unit(at-At)*122;Face(at);
        Mark(new(){Shape=Danger.Form.Lane,At=At,To=Goal,Size=14,Warn=warn,Kind="counter"});
    }
    static readonly string[] Kinds={"Guard","Sweep","Wave"};
    void Decide()
    {
        float side=Wit.Habits[Habit.StepSide],far=Wit.Habits[Habit.Distance],waits=Wit.Habits[Habit.Stands];
        float gap=Vector2.Distance(At,Target);
        var wish=new float[9];
        for(int kind=0;kind<3;kind++)for(int k=0;k<3;k++)
            // A still blade is one question, so it has one place on the list.
            wish[kind*3+k]=kind==0 && k>0?-9:(kind==0?.2f-.05f*waits:kind==1?gap<96?.08f:-.5f:gap>80?.1f+.08f*far:-.1f)+(k==0?0:(k==1?-side:side)*.32f-.12f)-(kind==last?.45f:0);
        int pick=Pick(wish,Kinds);
        if(pick<0)return;
        last=pick/3;lead=pick%3==1?-1:pick%3==2?1:0;
        Moves++;Landed=false;before=World.Feet;
        if(last==0){Enter(Do.Guard,1.6f);return;}
        var goal=Ahead(lead,34);
        Goal=goal;Face(goal);
        float angle=MathF.Atan2(goal.Y-At.Y,goal.X-At.X);
        if(last==1){
            Mark(new(){Shape=Danger.Form.Fan,At=At,Size=Swing,Angle=angle,Half=1.7f,Warn=1.1f,Kind="sweep"});
            Enter(Do.Sweep,1.1f);
            return;
        }
        // The point touches the snow, and the ice runs from there. Near the end it runs three ways.
        for(int i=Hard?-1:0;i<=(Hard?1:0);i++){
            float a=angle+i*.62f;
            Mark(new(){Shape=Danger.Form.Lane,At=At,To=Through(At,At+new Vector2(MathF.Cos(a),MathF.Sin(a))*20),Size=15,Warn=1.2f,Live=.45f,Kind="wave"});
        }
        Enter(Do.Wave,1.2f);
    }
    void Done(StreetRun hero)
    {
        float side=Math.Clamp((hero.Feet.X-before.X)/28,-1,1);
        if(Math.Abs(side)>.2f)Wit.Note(Habit.StepSide,side);
        Wit.Note(Habit.Stands,Vector2.Distance(hero.Feet,before)<6?1:-1);
        Wit.Note(Habit.Distance,Vector2.Distance(before,At)/90-1);
        Wit.Ended(Landed?1:0);
    }
    protected override void Fell(){Prints.Clear();Say("Is she still up there?",3);}
}
