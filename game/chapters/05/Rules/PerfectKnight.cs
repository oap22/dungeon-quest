using System;
using System.Numerics;

/// <summary>The Perfect Knight. Your reflection steps out of the great mirror with the gear that you walked in with.</summary>
/// <remarks>It keeps that gear for the whole fight. You can change your weapon, and it can't. Each piece breaks for good.</remarks>
internal sealed class PerfectKnight(Visit visit):Bout(visit,"")
{
    internal enum Do { Glass,Step,Stand,Sing,Swung,Dash,Leap,Fade,Rest,Crack }
    /// <summary>How the copied weapon hits: in an arc, straight ahead, far like a whip, or as an arrow.</summary>
    internal enum Way { Cut,Thrust,Whip,Bow }
    /// <summary>The foot of the great mirror. The door in the north stays free.</summary>
    internal static readonly Vector2 Mirror=new(108,86);
    internal const float Whole=27,Piece=9;
    /// <summary>The weapon and the shield that the traveller walked in with.</summary>
    internal string Weapon {get;private set;}="sword";
    internal bool Shielded {get;private set;}
    internal override float FullLife=>Shielded || Past?Whole:Whole-6;
    /// <summary>Pieces that are gone: the shield, the cape, the breastplate and last the weapon.</summary>
    internal int Gone {get;private set;}
    internal float Broke {get;private set;}=9;
    internal Do State {get;private set;}
    internal float T {get;private set;}
    internal float Lasts {get;private set;}
    internal float Part=>Lasts<=0?0:Math.Clamp(T/Lasts,0,1);
    internal override (string Name,float Part) Scene=>(State.ToString(),Part);
    internal bool Walks {get;private set;}
    /// <summary>The side that the blow comes from, as the traveller sees it. The blade shines there.</summary>
    internal int Glint {get;private set;}=1;
    internal string Move {get;private set;}="";
    internal Vector2 From {get;private set;}
    Vector2 to,before;
    int lead,last=-1,again;
    Danger lane;
    WeaponCombat.Profile Arm=>WeaponCombat.For(Weapon);
    internal Way Hits=>Weapon switch{"trident" or "rapier" or "needle"=>Way.Thrust,"thornlash"=>Way.Whip,"starfall"=>Way.Bow,_=>Way.Cut};
    // It is larger than life, and so is its reach.
    internal float Reach=>Hits switch{Way.Whip=>150,Way.Bow=>620,Way.Thrust=>Arm.Range+66,_=>Arm.Range+36};
    float Warn=>Math.Clamp(.72f+Arm.SwingSeconds*.95f,.95f,1.3f);
    internal bool Guards=>Gone==0 && Shielded && State==Do.Stand;
    internal override bool Hurtable=>State is not (Do.Glass or Do.Step or Do.Fade) && !Guards;
    internal override bool Open=>State is Do.Rest or Do.Crack;
    private protected override bool Nimble=>true;
    internal override bool Lantern=>false;
    internal override bool Allows(Visit.Hall next)=>true;
    internal override bool Movable(Foe foe)=>false;
    internal override string Kind(Foe foe)=>"Perfect Knight";
    static readonly (Vector2,Vector2)[] glass={(new(Mirror.X,Mirror.Y-34),new(62,42))};
    internal override System.Collections.Generic.IReadOnlyList<(Vector2 At,Vector2 Half)> Blocks=>glass;
    void Enter(Do state,float lasts){State=state;T=0;Lasts=lasts;}
    protected override void Arrive()
    {
        string held=World.Gear.Item(Inventory.WeaponSlot);
        Weapon=held==""?"sword":held;
        Shielded=Arm.Hands==1 && World.Gear.Item(21)!="";
        Gone=Shielded?0:1;
        Me.Life=FullLife;
        Me.Enemy=Mirror+new Vector2(0,18);
        Enter(Do.Glass,2.8f);
    }
    protected override void Act(StreetRun hero,float dt)
    {
        T+=dt;Broke+=dt;Walks=false;
        if(Lose())return;
        bool over=T>=Lasts;
        switch(State){
            case Do.Glass:if(over)Enter(Do.Step,.7f);break;
            case Do.Step:if(over)Enter(Do.Stand,.6f);break;
            case Do.Stand:
                Pace(dt);
                if(Moment(over && Quiet && Sees,dt))Decide();
                break;
            case Do.Fade:
                if(!over)break;
                Me.Enemy=to;Face(Target);Swing(0,1.1f);
                break;
            case Do.Dash:
                Me.Enemy=Vector2.Lerp(From,lane.To,Part);
                if(!lane.Struck && lane.Holds(hero.Feet) && Vector2.Distance(At,hero.Feet)<26){lane.Struck=true;Wound(At);}
                if(over)Done(hero);
                break;
            case Do.Leap:if(over)Enter(Do.Swung,.2f);else Me.Enemy=Vector2.Lerp(From,to,Part);break;
            case Do.Swung:
                if(!over || !Quiet)break;
                if(again>0){again--;Glint=-Glint;Swing(Glint,Warn*.72f);}
                else Done(hero);
                break;
            case Do.Rest:case Do.Crack:if(over)Enter(Do.Stand,Gone>=3?.45f:.8f);break;
        }
    }
    /// <summary>A piece of the gear breaks when its share of the life is gone.</summary>
    bool Lose()
    {
        int gone=Shielded?Me.Life>Whole-Piece?0:Me.Life>Whole-Piece*1.5f?1:Me.Life>Piece?2:3:Me.Life>FullLife*.72f?1:Me.Life>FullLife*.42f?2:3;
        if(gone<=Gone)return false;
        Gone=gone;Broke=0;
        Blows.RemoveAll(b=>!b.Landed || b.Age<b.Live);
        last=-1;again=0;
        Enter(Do.Crack,2.1f);
        return true;
    }
    protected override void Fell(){Gone=4;Broke=0;}
    protected override void Aftermath(float dt)=>Broke+=dt;
    void Pace(float dt)
    {
        Face(Target);
        if(!Sees || Stepping)return;
        var gap=Target-At;float far=gap.Length();
        float want=Hits switch{Way.Bow=>190,Way.Whip=>112,Way.Thrust=>74,_=>54};
        if(far>want+12)Walks=!Walk(Target,58,dt);
        else if(far<want-22)Walks=!Walk(World.Ground(At-gap),44,dt);
    }
    void Decide()
    {
        float side=Wit.Habits[Habit.StepSide],far=Wit.Habits[Habit.Distance];
        float gap=Vector2.Distance(At,Target);
        var wish=new float[9];
        for(int kind=0;kind<3;kind++)for(int k=0;k<3;k++){
            float want=kind==2?.05f+.06f*far+(gap>Reach?.4f:0):gap>Reach+14?-9:kind==0?.12f:Gone>=2?.14f:.04f;
            wish[kind*3+k]=want<=-9?-9:want+(k==0?0:(k==1?-side:side)*.32f-.05f)-(kind==last?.3f:0);
        }
        int pick=Pick(wish,"Blow","Double","Gift");
        if(pick<0)return;
        last=pick/3;lead=pick%3==1?-1:pick%3==2?1:0;
        Moves++;before=World.Feet;Landed=false;again=0;From=At;
        Move="";
        if(last<2){
            if(last==1)again=Gone>=3?2:1;
            Glint=lead!=0?lead:Moves%2==0?1:-1;
            Swing(last==1 && lead==0?Glint:lead,Warn);
            return;
        }
        Gift();
    }
    /// <summary>One clean blow. The side is where it comes from, and the other side is safe sooner.</summary>
    void Swing(int side,float warn)
    {
        Face(Target);From=At;
        var way=Unit(Target-At);
        if(way==Vector2.Zero)way=new(Side,0);
        float angle=MathF.Atan2(way.Y,way.X);
        if(side!=0){
            // Turn the blow to the side of the screen that the blade shines on.
            float turn=.42f*(way.Y>=0?-side:side);
            if(Math.Abs(way.Y)<.35f)turn=.42f*side;
            if(Hits!=Way.Cut)turn=Math.Sign(turn)*6/Math.Max(30,Vector2.Distance(At,Target));
            angle+=turn;Glint=side;
        }
        var line=new Vector2(MathF.Cos(angle),MathF.Sin(angle));
        if(Hits==Way.Cut)Mark(new(){Shape=Danger.Form.Fan,At=At,Size=Reach,Angle=angle,Half=Math.Clamp(MathF.Acos(Arm.ArcCosine)+.12f,.75f,1.3f),Warn=warn,Kind="cut"});
        else Mark(new(){Shape=Danger.Form.Lane,At=At,To=Through(At,At+line*20,Reach),Size=Hits==Way.Bow?8:11,Warn=warn,Kind=Hits==Way.Bow?"arrow":"thrust"});
        Enter(Do.Sing,warn);
    }
    /// <summary>What the weapon does when it is fully charged. The copy does it too.</summary>
    void Gift()
    {
        var goal=Ahead(lead,30);
        Face(goal);Glint=goal.X>At.X?1:-1;
        switch(Weapon){
            case "crescent":
                Move="spin";
                Mark(new(){Shape=Danger.Form.Disc,At=At,Size=94,Warn=1.35f,Kind="spin"});break;
            case "thornlash":
                Move="spin";
                Mark(new(){Shape=Danger.Form.Disc,At=At,Size=126,Hollow=54,Warn=1.6f,Kind="lash"});break;
            case "winter":
                Move="wave";
                Mark(new(){Shape=Danger.Form.Lane,At=At,To=Through(At,goal,270),Size=22,Warn=1.25f,Kind="frost"});break;
            case "starfall":
                Move="volley";
                var way=Unit(goal-At);float a=MathF.Atan2(way.Y,way.X);
                for(int i=-1;i<=1;i++)Mark(new(){Shape=Danger.Form.Lane,At=At,To=Through(At,At+20*new Vector2(MathF.Cos(a+i*.36f),MathF.Sin(a+i*.36f)),620),Size=8,Warn=1.3f,Kind="arrow"});
                break;
            case "axe":case "hammer":case "maul":
                Move="slam";to=World.Ground(goal);
                Mark(new(){Shape=Danger.Form.Disc,At=to,Size=48,Warn=1.4f,Kind="slam"});break;
            case "fang":case "sting":
                Move="step";
                to=World.Ground(Target+Unit(Target-At)*52+new Vector2(lead*26,0));
                Enter(Do.Fade,.7f);return;
            default:
                Move="dash";
                var end=Through(At,goal,240);
                lane=Mark(new(){Shape=Danger.Form.Lane,At=At,To=end,Size=12,Warn=1.15f,Live=Vector2.Distance(At,end)/420+.04f,Kind="path"});
                break;
        }
        Enter(Do.Sing,Blows[^1].Warn);
    }
    protected override void Fall(Danger blow)
    {
        if(State!=Do.Sing)return;
        if(blow.Kind=="path")Enter(Do.Dash,Math.Max(.05f,blow.Live-.04f));
        else if(blow.Kind=="slam"){Me.Enemy=World.Ground(to-new Vector2(Side*24,2));Enter(Do.Swung,.35f);}
        else Enter(Do.Swung,.28f);
    }
    /// <summary>In the last part of the slam it is in the air.</summary>
    internal float High=>State==Do.Sing && Move=="slam" && T>Lasts-.45f?(T-Lasts+.45f)/.45f:0;
    internal Vector2 Place=>High<=0?At:Vector2.Lerp(From,to-new Vector2(Side*24,2),High);
    internal Vector2 Step=>to;
    void Done(StreetRun hero)
    {
        float side=Math.Clamp((hero.Feet.X-before.X)/28,-1,1);
        if(Math.Abs(side)>.2f)Wit.Note(Habit.StepSide,side);
        Wit.Note(Habit.Stands,Vector2.Distance(hero.Feet,before)<6?1:-1);
        Wit.Note(Habit.Distance,Vector2.Distance(before,At)/90-1);
        Wit.Ended(Landed?1:0);
        Enter(Do.Rest,Gone>=3?1.7f:2);
    }
}
