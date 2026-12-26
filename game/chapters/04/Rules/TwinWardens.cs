using System;
using System.Numerics;

/// <summary>The Twin Wardens, Aldric and Lyra. They have one shadow between them, and they change places through it.</summary>
/// <remarks>They never strike at the same moment. Aldric does not look where he runs, so he can be led into his sister.</remarks>
internal sealed class TwinWardens(Visit visit):Bout(visit,"gardens")
{
    internal enum Do { Stand,Charge,Run,Glance,Lunge,Sweep,Swung,Crash,Rest,Thin,Cross,Mourn }
    internal const int Aldric=0,Lyra=1;
    internal const float ShieldHalf=17,SaberHalf=9,SweepFar=94,Each=6,Fade=1;
    internal override float FullLife=>Each*2;
    internal override float Life=>Battle.Foes[Aldric].Life+Battle.Foes[Lyra].Life;
    // While both live, the open one is Lyra. He has the shield.
    private protected override int Front=>Battle.Foes.Length>1 && Battle.Foes[Lyra].Life>0?Lyra:Aldric;
    internal Do State {get;private set;}
    internal float T {get;private set;}
    internal float Lasts {get;private set;}
    internal float Part=>Lasts<=0?0:Math.Clamp(T/Lasts,0,1);
    internal override (string Name,float Part) Scene=>((Alone>=0?"Alone":"")+State,Part);
    /// <summary>The one who strikes now.</summary>
    internal int Who {get;private set;}
    /// <summary>The one who is left, or -1.</summary>
    internal int Alone {get;private set;}=-1;
    internal Foe Warden(int i)=>Battle.Foes[i];
    internal readonly int[] Sides={1,-1};
    internal readonly bool[] Walks=new bool[2];
    /// <summary>How often he has run into her.</summary>
    internal int Crashes {get;private set;}
    internal int Swaps {get;private set;}
    /// <summary>0 stands on the floor, and 1 is inside the shadow.</summary>
    internal float Sunk=>State!=Do.Cross?0:Part<.5f?Part*2:2-Part*2;
    Danger lane;
    Vector2 from,before;
    int lead,last=-1,since,flurry;
    bool crossed;
    bool Bare(int i)=>i==Lyra || Alone==Aldric || State==Do.Crash || State==Do.Rest && Who==Aldric;
    internal override bool Hurtable=>State!=Do.Cross;
    internal override bool Open=>State==Do.Crash || State==Do.Rest && Who==Front;
    // Only Lyra is quick. Aldric carries the great shield.
    private protected override bool Nimble=>Front==Lyra;
    internal override bool Lantern=>false;
    internal override bool Allows(Visit.Hall next)=>true;
    internal override bool Movable(Foe foe)=>false;
    internal override string Kind(Foe foe)=>foe==Battle.Foes[Aldric]?"Aldric":"Lyra";
    internal override bool SignatureAllowed(Foe foe)=>foe.Life>0 && Hurtable && Bare(Array.IndexOf(Battle.Foes,foe));
    // Only a lunge goes past the great shield.
    internal override bool LungeOnly(Foe foe)=>foe==Battle.Foes[Aldric] && !Bare(Aldric);
    void Enter(Do state,float lasts){State=state;T=0;Lasts=lasts;}
    protected override void Arrive()
    {
        Battle.Foes=new[]{new Foe{Life=Each,Enemy=new(172,112)},new Foe{Life=Each,Enemy=new(308,112)}};
        Enter(Do.Stand,1.6f);
    }
    /// <summary>A place between the two of them. A charge at it ends in Lyra.</summary>
    internal override Vector2? Errand(Vector2 feet)
    {
        if(Alone>=0 || State is not (Do.Stand or Do.Rest))return null;
        var her=Battle.Foes[Lyra].Enemy;var gap=Battle.Foes[Aldric].Enemy-her;
        return gap.Length()<90?null:her+Unit(gap)*46;
    }
    protected override void Act(StreetRun hero,float dt)
    {
        T+=dt;
        bool over=T>=Lasts;
        var him=Battle.Foes[Aldric];
        for(int i=0;i<2;i++)if(i!=Front)Battle.Foes[i].Flash=Math.Max(0,Battle.Foes[i].Flash-dt);
        if(Front!=Aldric && him.Life>0 && (Bare(Aldric) || him.Pierced && Hurtable))Strike(him,1,0);
        Walks[0]=Walks[1]=false;
        for(int i=0;i<2;i++)if(Alone<0 && Battle.Foes[i].Life<=0){Down(i);return;}
        switch(State){
            case Do.Stand:
                Stations(dt);
                if(Moment(over && Quiet && Sees,dt))Decide();
                break;
            case Do.Run:case Do.Lunge:Dash(hero);break;
            case Do.Swung:if(over){Note(hero);Enter(Do.Rest,2.1f);}break;
            case Do.Crash:case Do.Rest:
                // The blow throws her on, so both can be reached.
                if(State==Do.Crash && T<.3f && Battle.Foes[Lyra].Life>0)Battle.Foes[Lyra].Enemy=World.Ground(Battle.Foes[Lyra].Enemy+Unit(lane.To-from)*170*dt);
                if(over)Enter(Do.Stand,Alone>=0?.55f:1.25f);
                break;
            case Do.Thin:if(over){crossed=false;Enter(Do.Cross,.9f);}break;
            case Do.Cross:
                if(!crossed && Part>=.5f)Change();
                if(over)Enter(Do.Stand,.3f);
                break;
            case Do.Mourn:if(over)Enter(Do.Stand,.4f);break;
        }
    }
    void Turn(int i,Vector2 p){if(Math.Abs(p.X-Battle.Foes[i].Enemy.X)>6)Sides[i]=p.X>Battle.Foes[i].Enemy.X?1:-1;}
    void Step(int i,Vector2 goal,float speed,float dt)
    {
        var foe=Battle.Foes[i];
        if(Vector2.Distance(foe.Enemy,goal)<8)return;
        var next=World.Ground(foe.Enemy+World.Steer(foe.Enemy,goal)*speed*dt);
        Walks[i]=Vector2.Distance(next,foe.Enemy)>.05f;foe.Enemy=next;
    }
    void Stations(float dt)
    {
        for(int i=0;i<2;i++)if(Battle.Foes[i].Life>0)Turn(i,Target);
        // They stand still before a blow, so the traveller can see the line between them.
        if(!Sees || Stepping || T>Lasts*.8f)return;
        if(Alone>=0){
            var gap=Target-At;float far=gap.Length();
            if(far>96)Step(Alone,Target,Alone==Lyra?64:44,dt);else if(far<58)Step(Alone,At-gap,40,dt);
            return;
        }
        var him=Battle.Foes[Aldric].Enemy;var her=Battle.Foes[Lyra].Enemy;
        if(Vector2.Distance(him,Target)>112)Step(Aldric,Target,34,dt);
        // She goes round to the other side.
        var way=Unit(Target-him);
        float turn=Vector2.Dot(new(-way.Y,way.X),her-Target)>=0?1:-1;
        float cos=MathF.Cos(.95f*turn),sin=MathF.Sin(.95f*turn);
        var post=World.Ground(Target+new Vector2(way.X*cos-way.Y*sin,way.X*sin+way.Y*cos)*92);
        Step(Lyra,post,96,dt);
    }
    void Decide()
    {
        float side=Wit.Habits[Habit.StepSide],far=Wit.Habits[Habit.Distance],waits=Wit.Habits[Habit.Stands];
        string[] kinds=Alone<0?new[]{"Charge","Lunge","Change"}:Alone==Aldric?new[]{"Charge","Sweep","Change"}:new[]{"Lunge","Flurry","Change"};
        float gap=Vector2.Distance(At,Target);
        var wish=new float[9];
        for(int kind=0;kind<3;kind++)for(int k=0;k<3;k++){
            float want=kind==2?k>0 || since<2?-9:.05f+.1f*waits:kind==0?.12f+.06f*far:Alone==Aldric?gap<SweepFar+10?.2f-.05f*far:-.4f:.1f-.05f*far;
            wish[kind*3+k]=want<=-9?-9:want+(kind==2 || k==0?0:(k==1?-side:side)*.32f-.12f)-(kind==last?.35f:0);
        }
        int pick=Pick(wish,kinds);
        if(pick<0)return;
        last=pick/3;lead=pick%3==1?-1:pick%3==2?1:0;
        Moves++;before=World.Feet;Landed=false;
        if(last==2){since=0;Enter(Do.Thin,Fade);return;}
        since++;flurry=0;
        if(Alone==Aldric && last==1){
            Who=Aldric;
            var goal=Ahead(lead,24);Turn(Aldric,goal);
            Mark(new(){Shape=Danger.Form.Fan,At=At,Size=SweepFar,Angle=MathF.Atan2(goal.Y-At.Y,goal.X-At.X),Half=1.15f,Warn=1.2f,Kind="sweep"});
            Enter(Do.Sweep,1.2f);
            return;
        }
        if(Alone==Lyra)flurry=last==1?2:1;
        Aim(Alone>=0?Alone:last,Alone<0 && last==Lyra?1.05f:Alone==Lyra?1:1.3f);
    }
    void Aim(int who,float warn)
    {
        Who=who;
        var foe=Battle.Foes[who];
        var goal=Ahead(lead,30);
        Turn(who,goal);from=foe.Enemy;
        if(Vector2.Distance(goal,from)<4)goal=from+Vector2.UnitY*20;
        float speed=who==Aldric?330:430;
        var to=Through(from,goal,who==Aldric?330:240);
        lane=Mark(new(){Shape=Danger.Form.Lane,At=from,To=to,Size=who==Aldric?ShieldHalf:SaberHalf,Warn=warn,Live=Vector2.Distance(from,to)/speed+.04f,Kind="path"});
        Enter(who==Aldric?Do.Charge:Do.Glance,warn);
    }
    protected override void Fall(Danger blow)
    {
        if(blow.Kind=="sweep")Enter(Do.Swung,.3f);
        else if(blow==lane)Enter(Who==Aldric?Do.Run:Do.Lunge,Math.Max(.05f,blow.Live-.04f));
    }
    void Dash(StreetRun hero)
    {
        var foe=Battle.Foes[Who];
        foe.Enemy=Vector2.Lerp(from,lane.To,Part);
        if(!lane.Struck && lane.Holds(hero.Feet) && Vector2.Distance(foe.Enemy,hero.Feet)<26){lane.Struck=true;Wound(foe.Enemy);}
        if(Who==Aldric && Alone<0 && Vector2.Distance(foe.Enemy,Battle.Foes[Lyra].Enemy)<26){
            Crashes++;
            lane.Age=lane.Live;
            Battle.Damage(Battle.Foes[Lyra],Unit(lane.To-from),3,16,true,mine:false);
            Note(hero);
            Enter(Do.Crash,3);
            return;
        }
        if(T<Lasts)return;
        if(flurry>0){
            // Alone, she does not stop after the first one.
            flurry--;lead=0;Aim(Lyra,.8f);
            return;
        }
        Note(hero);
        Enter(Do.Rest,Alone>=0?2.2f:1.3f);
    }
    void Change()
    {
        crossed=true;Swaps++;
        if(Alone<0){
            (Battle.Foes[0].Enemy,Battle.Foes[1].Enemy)=(Battle.Foes[1].Enemy,Battle.Foes[0].Enemy);
            for(int i=0;i<2;i++)Turn(i,Target);
            return;
        }
        // The shadow still ends at the one who lies there. It is still a door.
        var lies=Battle.Foes[1-Alone].Enemy;var stood=At;
        Battle.Foes[Alone].Enemy=World.Ground(Vector2.Distance(lies,stood)<70?Target+Unit(Target-stood)*80:lies+new Vector2(lies.X<240?46:-46,10));
        Turn(Alone,Target);
    }
    void Down(int i)
    {
        Alone=1-i;
        var foe=Battle.Foes[i];
        foe.Below=true;
        Blows.RemoveAll(b=>!b.Landed || b.Age<b.Live);
        World.DropHeart(World.Ground(foe.Enemy+new Vector2(0,26)));
        last=-1;since=1;
        Enter(Do.Mourn,1.9f);
    }
    protected override void Fell(){Battle.Foes[0].Below=Battle.Foes[1].Below=true;}
    void Note(StreetRun hero)
    {
        float side=Math.Clamp((hero.Feet.X-before.X)/28,-1,1);
        if(Math.Abs(side)>.2f)Wit.Note(Habit.StepSide,side);
        Wit.Note(Habit.Stands,Vector2.Distance(hero.Feet,before)<6?1:-1);
        Wit.Note(Habit.Distance,Vector2.Distance(before,At)/90-1);
        Wit.Ended(Landed?1:0);
    }
}
