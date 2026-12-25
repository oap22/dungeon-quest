using System;
using System.Numerics;

/// <summary>Sir Veyron, the Unbroken. He is kind and awake, and this is only practice.
/// He is not part of the one mind: what he knows about the traveller, he learned himself.</summary>
internal sealed class SirVeyron(Visit visit):Bout(visit,"armory")
{
    internal enum Arm { Sword,Spear,Greatsword,Staff,Hands }
    internal enum Do { Greet,Close,Wind,Swing,Rest,Return,Change,Kneel }
    internal override float FullLife=>24;
    internal Arm Weapon {get;private set;}
    /// <summary>The weapon that he takes next.</summary>
    internal Arm Next {get;private set;}
    internal Do State {get;private set;}
    internal float T {get;private set;}
    internal float Lasts {get;private set;}
    internal float Part=>Lasts<=0?0:Math.Clamp(T/Lasts,0,1);
    internal override (string Name,float Part) Scene=>(State is Do.Wind or Do.Swing or Do.Rest?$"{State}{Weapon}":State.ToString(),Part);
    internal float Travel {get;private set;}
    /// <summary>Counts the blows of one series.</summary>
    internal int Stroke {get;private set;}
    /// <summary>The direction of the blow.</summary>
    internal float Aim {get;private set;}
    /// <summary>Two stands to the west of the pale wall and three to the east.</summary>
    internal static Vector2 Stand(Arm arm)=>new(arm switch{Arm.Sword=>86,Arm.Spear=>138,Arm.Greatsword=>342,Arm.Staff=>392,_=>436},Arena.Top+34);
    internal override bool Open=>State is Do.Rest or Do.Change || Dizzy>0;
    // The shield covers him until he has struck.
    internal bool Guarded=>Weapon==Arm.Sword && (State is Do.Close or Do.Wind) && Dizzy<=0;
    internal override bool Hurtable=>!Guarded;
    private protected override bool Nimble=>true;
    internal float Rang {get;private set;}
    readonly bool[] used=new bool[5];
    int lead,series;
    Vector2 before;

    static int Strokes(Arm arm)=>arm switch{Arm.Greatsword=>1,Arm.Hands=>3,_=>2};
    static float Range(Arm arm)=>arm switch{Arm.Sword=>42,Arm.Spear=>96,Arm.Greatsword=>62,Arm.Staff=>48,_=>58};
    static float Warning(Arm arm)=>arm switch{Arm.Sword=>.66f,Arm.Spear=>.64f,Arm.Greatsword=>1.15f,Arm.Staff=>.8f,_=>.55f};
    static float Opening(Arm arm)=>arm switch{Arm.Greatsword=>1.7f,Arm.Spear=>1.15f,Arm.Hands=>1.25f,_=>1.2f};
    void Enter(Do state,float lasts){State=state;T=0;Lasts=lasts;}
    protected override void Arrive()
    {
        Enter(Do.Greet,2.4f);used[0]=true;
        Say(World.Gear.Item(Inventory.WeaponSlot)=="rapier"?"She always let me go first.":World.Gear.Item(Inventory.ClothingSlot)=="armor"?"I remember when that armor was far too large for him.":
            World.Progress.Rivals.TryGetValue("Sir Veyron",out var old) && old.Lessons.Count>0?"Again.":"Good. You came to practice.",2.4f);
    }
    protected override void Wounded()
    {
        float lost=FullLife-Me.Life;
        if((int)(lost/7)>(int)((lost-1)/7))Say(lost>14?"Yes. Like that.":"Good.");
    }
    void Learn()=>Wit.Ended(Landed?1:0);
    protected override void Act(StreetRun hero,float dt)
    {
        T+=dt;Rang=Math.Max(0,Rang-dt);
        bool over=T>=Lasts;
        // Steel on a raised shield rings and does no harm.
        if(Guarded && Swung)rung=false;
        if(Guarded && !rung && hero.Hits(At-hero.Feet,World.Gear)){rung=true;Rang=.25f;}
        switch(State){
            case Do.Greet:Face(Target);if(over)Plan(hero);break;
            case Do.Close:
                Face(Target);
                float range=Range(Weapon),gap=Vector2.Distance(At,Target);
                if(gap>range && !Stepping){Walk(Target,Weapon==Arm.Hands?104:78,dt,range);Travel+=dt*78;}
                if(Moment((gap<=range+4 && T>.35f || over) && Sees,dt))Strike(hero);
                break;
            case Do.Wind:if(over)Enter(Do.Swing,Weapon==Arm.Hands?.2f:.26f);break;
            case Do.Swing:
                if(Weapon==Arm.Hands){Walk(reach,300,dt);Travel+=dt*160;}
                if(!over)break;
                if(++Stroke<Strokes(Weapon)){Strike(hero);break;}
                Note(hero);
                Learn();
                if(Landed)Say("Again.",1.2f);
                Enter(Do.Rest,Opening(Weapon));
                break;
            case Do.Rest:
                if(!over)break;
                // One weapon serves for two series. Then he puts it down.
                if(++series<2)Plan(hero);
                else{Swap();Enter(Do.Return,4);}
                break;
            case Do.Return:
                // He walks backwards to the stands. He never turns to the wall.
                Travel-=dt*96;
                if(Walk(Stand(Weapon)+new Vector2(0,17),96,dt) || over)Enter(Do.Change,1.6f);
                break;
            case Do.Change:
                if(Part>.5f && Weapon!=Next){Weapon=Next;series=0;}
                if(over)Plan(hero);
                break;
        }
        Me.Attack=State is Do.Rest or Do.Greet?0:1;
    }
    bool rung;
    Vector2 reach;
    float[] Wishes()
    {
        var wish=new float[15];
        float side=Wit.Habits[Habit.StepSide],far=Wit.Habits[Habit.Distance];
        for(int arm=0;arm<5;arm++)for(int k=0;k<3;k++)
            wish[arm*3+k]=(arm==1?.15f*far:arm is 0 or 3?-.1f*far:0)+(k==0?0:(k==1?-side:side)*.32f-.12f);
        return wish;
    }
    // The next weapon is one that he has not used in this round.
    void Swap()
    {
        if(Array.TrueForAll(used,u=>u))Array.Clear(used);
        used[(int)Weapon]=true;
        if(Array.TrueForAll(used,u=>u)){Array.Clear(used);used[(int)Weapon]=true;}
        var wish=Wishes();
        for(int i=0;i<15;i++)if(used[i/3])wish[i]=-9;
        int next=Pick(wish,Kinds);
        // Without a name for it he cannot lift it. Any other weapon will do.
        if(next<0){wish=Wishes();for(int i=0;i<15;i++)if(i/3==(int)Weapon)wish[i]=-9;next=Pick(wish,Kinds);}
        Next=(Arm)(next/3);
        used[(int)Next]=true;
    }
    static readonly string[] Kinds={"cut","thrust","slam","sweep","palm"};
    void Plan(StreetRun hero)
    {
        if(!Sees)return;
        var wish=Wishes();
        var gap=Target-At;
        bool across=Math.Abs(gap.Y)>Math.Abs(gap.X)*.7f;
        for(int i=0;i<15;i++)if(i/3!=(int)Weapon || i%3>0 && !across)wish[i]=-9;
        int pick=Pick(wish,Kinds);
        if(pick<0){Swap();Enter(Do.Return,4);return;}
        pick%=3;
        lead=pick==1?-1:pick==2?1:0;
        Moves++;Stroke=0;Landed=false;
        Enter(Do.Close,2.6f);
    }
    void Strike(StreetRun hero)
    {
        before=hero.Feet;
        var goal=Ahead(Stroke==0?lead:0,30);
        Face(goal);
        // The second half of the staff's circle covers the side that was safe before.
        Aim=Weapon==Arm.Staff && Stroke>0?Aim+MathF.PI:MathF.Atan2(goal.Y-At.Y,goal.X-At.X);
        var way=new Vector2(MathF.Cos(Aim),MathF.Sin(Aim));
        float warn=Warning(Weapon)*(Stroke>0?Weapon==Arm.Hands?.85f:.95f:1);
        switch(Weapon){
            case Arm.Sword:Mark(new(){Shape=Danger.Form.Fan,At=At,Angle=Aim,Half=.85f,Size=56,Warn=warn,Kind="cut"});break;
            case Arm.Spear:Mark(new(){Shape=Danger.Form.Lane,At=At,To=At+way*132,Size=9,Warn=warn,Kind="thrust"});break;
            case Arm.Greatsword:
                var point=At+way*Math.Min(66,Math.Max(34,Vector2.Distance(goal,At)));
                Mark(new(){At=point,Size=44,Warn=warn,Kind="slam"});break;
            case Arm.Staff:Mark(new(){Shape=Danger.Form.Fan,At=At,Angle=Aim,Half=MathF.PI/2,Size=64,Warn=warn,Kind="sweep"});break;
            default:
                reach=Visit.FloorPoint(At+way*62);
                Mark(new(){Shape=Danger.Form.Lane,At=At,To=reach,Size=15,Warn=warn,Kind="palm"});break;
        }
        Enter(Do.Wind,warn);
    }
    void Note(StreetRun hero)
    {
        float side=Math.Clamp((hero.Feet.X-before.X)/24,-1,1);
        if(Math.Abs(side)>.2f)Wit.Note(Habit.StepSide,side);
        Wit.Note(Habit.Stands,Vector2.Distance(hero.Feet,before)<6?1:-1);
        Wit.Note(Habit.Distance,Vector2.Distance(before,At)/90-1);
    }
    protected override void Fell(){Enter(Do.Kneel,3);Say("The boy was right about you.",3.4f);}
    // He laughs, and he does not look at the wall behind him.
    protected override void Aftermath(float dt)
    {
        T+=dt;
        if(After>3.8f && After-dt<=3.8f)Say("Ha! Take it. Light it when you feel alone.",3);
        if(After>7 && After-dt<=7)Say("You won't like it.",2.6f);
    }
}
