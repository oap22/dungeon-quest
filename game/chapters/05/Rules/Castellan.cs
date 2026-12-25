using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

/// <summary>The Castellan. A tall coat with a small black star above its collar. Three weapons go round the star.</summary>
/// <remarks>Each weapon sticks in the floor after its blow. Break all three there. Then the star has nothing left to hold, and it pulls at you.</remarks>
internal sealed class Castellan(Visit visit):Bout(visit,"")
{
    internal enum Do { Stand,Spear,Axe,Shield,Line,Draw,Mend }
    internal enum Hold { Orbit,Aim,Fly,Stuck,Back,Broken }
    internal sealed class Arm
    {
        internal string Name="";
        internal Foe Body;
        internal Hold Hold;
        /// <summary>The point on the floor below its middle, the way that its point looks, and its height.</summary>
        internal Vector2 At,From,To;
        internal float Angle,High,T,Lasts;
        internal float Part=>Lasts<=0?1:Math.Clamp(T/Lasts,0,1);
        internal bool Whole=>Hold!=Hold.Broken;
    }
    internal const float Wide=104,Deep=40,Up=94,Hard=3,LineHalf=13;
    internal override float FullLife=>20;
    internal readonly Arm[] Arms={new(){Name="spear"},new(){Name="axe"},new(){Name="shield"}};
    internal Do State {get;private set;}
    internal float T {get;private set;}
    internal float Lasts {get;private set;}
    internal float Part=>Lasts<=0?Path?.Progress??0:Math.Clamp(T/Lasts,0,1);
    internal override (string Name,float Part) Scene=>(State.ToString(),Part);
    /// <summary>How far the ring has turned.</summary>
    internal float Turn {get;private set;}
    internal int Lines {get;private set;}
    /// <summary>The strikes of this line-up that already began.</summary>
    internal int Struck {get;private set;}
    internal Danger Path {get;private set;}
    static readonly Vector2[] places={new(240,150),new(160,176),new(322,176)};
    // The throne and the empty rack.
    static readonly (Vector2,Vector2)[] scenery={(new(148,22),new(40,32)),(new(332,18),new(48,30))};
    Vector2 before,home;
    int last=-1,since;
    float pulse;
    bool called;
    internal override bool Hurtable=>State==Do.Draw;
    internal override bool Open=>State==Do.Draw;
    internal override bool Lantern=>false;
    internal override bool Allows(Visit.Hall next)=>true;
    internal override bool Movable(Foe foe)=>false;
    internal override string Kind(Foe foe)=>"Castellan";
    internal override bool SignatureAllowed(Foe foe)=>foe.Life>0 && (foe==Battle.Foes[0]?Hurtable:Arms.Any(a=>a.Body==foe && a.Hold==Hold.Stuck));
    internal override IReadOnlyList<(Vector2 At,Vector2 Half)> Blocks
    {
        get{
            if(Arms[2].Hold!=Hold.Stuck)return scenery;
            if(withArm==null || withArm[^1].Item1!=Arms[2].At)withArm=[..scenery,(Arms[2].At,new(19,8))];
            return withArm;
        }
    }
    (Vector2,Vector2)[] withArm;
    void Enter(Do state,float lasts){State=state;T=0;Lasts=lasts;}
    protected override void Arrive()
    {
        home=places[0];Me.Enemy=home;
        Battle.Foes=new[]{Me}.Concat(Arms.Select(_=>new Foe{Life=Hard,Enemy=home})).ToArray();
        for(int i=0;i<3;i++){Arms[i].Body=Battle.Foes[i+1];Place(i,true);}
        // An arm in the air cannot be hit, so it gets no lock-on mark.
        Battle.Markable=f=>f==Me?!f.Below:Array.Exists(Arms,a=>a.Body==f && a.Hold==Hold.Stuck);
        Enter(Do.Stand,1.8f);
    }
    /// <summary>A weapon that sticks in the floor can be broken now.</summary>
    internal override Vector2? Errand(Vector2 feet)
        =>Arms.Where(a=>a.Hold==Hold.Stuck).OrderBy(a=>Vector2.Distance(a.At,feet)).FirstOrDefault()?.At;
    (Vector2 At,float Angle) Ring(int i)
    {
        float a=Turn+i*MathF.Tau/3;
        return (At+new Vector2(Wide*MathF.Cos(a),Deep*MathF.Sin(a)),i==2?.12f*MathF.Sin(a):i==1?-1.4f:1.3f);
    }
    void Place(int i,bool now)
    {
        var (at,angle)=Ring(i);var arm=Arms[i];
        if(now){arm.Hold=Hold.Orbit;arm.At=at;arm.Angle=angle;arm.High=Up;return;}
        float k=arm.Part*arm.Part*(3-2*arm.Part);
        arm.At=Vector2.Lerp(arm.From,at,k);arm.High=2+(Up-2)*k;arm.Angle+=MathF.IEEERemainder(angle-arm.Angle,MathF.Tau)*k*.3f;
        if(arm.T>=arm.Lasts)arm.Hold=Hold.Orbit;
    }
    static void Go(Arm arm,Hold hold,float lasts){arm.Hold=hold;arm.T=0;arm.Lasts=lasts;arm.From=arm.At;}
    protected override void Act(StreetRun hero,float dt)
    {
        T+=dt;
        bool over=T>=Lasts;
        Turn+=dt*(State==Do.Line?.3f:.85f);
        for(int i=0;i<3;i++)Hang(i,dt);
        if(State!=Do.Draw && State!=Do.Mend && Arms.All(a=>!a.Whole)){
            Blows.RemoveAll(b=>!b.Landed || b.Age<b.Live);
            pulse=2.4f;Enter(Do.Draw,9);
            return;
        }
        switch(State){
            case Do.Stand:
                Face(Target);
                Me.Enemy+=(home-Me.Enemy)*Math.Min(1,dt*1.6f);
                if(over && Quiet && Sees && Arms.Any(a=>a.Hold==Hold.Orbit))Decide();
                break;
            case Do.Spear:case Do.Axe:case Do.Shield:
                Carry(hero,Arms[(int)State-1]);
                break;
            case Do.Line:Line(hero);break;
            case Do.Draw:Pull(hero,dt);
                // At half its life the star calls the weapons back at once.
                if(!called && Me.Life<=FullLife/2){called=true;Blows.RemoveAll(b=>!b.Landed);Enter(Do.Mend,1.7f);break;}
                if(over && Quiet)Enter(Do.Mend,1.7f);break;
            case Do.Mend:
                if(!over)break;
                for(int i=0;i<3;i++){Arms[i].Body.Life=Hard-1;Go(Arms[i],Hold.Back,.9f);}
                home=places[(Array.IndexOf(places,home)+1)%places.Length];
                // The line-up is the first thing that they do together again.
                last=-1;since=3;
                Enter(Do.Stand,1.6f);
                break;
        }
    }
    void Hang(int i,float dt)
    {
        var arm=Arms[i];
        arm.T+=dt;
        arm.Body.Flash=Math.Max(0,arm.Body.Flash-dt);
        arm.Body.Enemy=arm.At;
        switch(arm.Hold){
            case Hold.Orbit:
                if(State!=Do.Line){Place(i,true);break;}
                // The ones that wait already stand in the line with the star.
                var way=Unit(Path.To-Path.At);
                float slow=Math.Min(1,dt*7),look=i==2?0:MathF.Atan2(way.Y,way.X);
                arm.At=Vector2.Lerp(arm.At,At+way*(48+38*i),slow);
                arm.High+=(44-arm.High)*slow;arm.Angle+=MathF.IEEERemainder(look-arm.Angle,MathF.Tau)*slow;
                break;
            case Hold.Back:Place(i,false);break;
            case Hold.Stuck:
                Strike(arm.Body,1,0);
                if(arm.Body.Life<=0)Go(arm,Hold.Broken,.5f);
                else if(arm.T>=arm.Lasts)Go(arm,Hold.Back,.8f);
                break;
        }
    }
    void Decide()
    {
        float side=Wit.Habits[Habit.StepSide],far=Wit.Habits[Habit.Distance];
        var whole=Arms.Count(a=>a.Hold==Hold.Orbit);
        before=World.Feet;Landed=false;
        if(since>=3 && whole>1 && whole==Arms.Count(a=>a.Whole) && !Battle.Banned("Line") && Battle.Starts(Me,"Line")){
            since=0;Lines++;Struck=0;Moves++;last=-1;
            Enter(Do.Line,0);
            Next(1.5f);
            return;
        }
        var wish=new float[9];
        for(int kind=0;kind<3;kind++)for(int k=0;k<3;k++){
            if(Arms[kind].Hold!=Hold.Orbit){wish[kind*3+k]=-9;continue;}
            // The axe comes from the side against someone who steps to the side, and from the north against someone who doesn't.
            float hunch=kind==1?k==0?.12f-.2f*Math.Abs(side):.2f*Math.Abs(side):k==0?0:(k==1?-side:side)*.32f-.1f;
            wish[kind*3+k]=.1f+hunch+(kind==0?.05f*far:0)-(kind==last?.35f:0);
        }
        int pick=Pick(wish,"Spear","Axe","Shield");
        if(pick<0)return;
        last=pick/3;int lead=pick%3==1?-1:pick%3==2?1:0;
        since++;Moves++;
        var arm=Arms[last];
        switch(last){
            case 0:
                arm.At=World.Ground(arm.At);
                Send(arm,arm.At,Through(arm.At,Ahead(lead,34),320),9,1.2f,560);
                Enter(Do.Spear,0);break;
            case 1:
                var mid=Ahead(lead,30);
                Vector2 a=lead==0?new(mid.X,mid.Y-88):new(mid.X-lead*104,mid.Y),b=lead==0?new(mid.X,mid.Y+88):new(mid.X+lead*104,mid.Y);
                a=World.Ground(a);b=World.Ground(b);
                Send(arm,a,b,16,1.35f,330);
                Enter(Do.Axe,0);break;
            default:
                var goal=World.Ground(Ahead(lead,36));
                arm.To=goal;Go(arm,Hold.Aim,1.2f);
                Path=Mark(new(){Shape=Danger.Form.Disc,At=goal,Size=30,Warn=1.2f,Kind="shield"});
                Enter(Do.Shield,0);break;
        }
    }
    void Send(Arm arm,Vector2 from,Vector2 to,float half,float warn,float speed)
    {
        Go(arm,Hold.Aim,warn);arm.To=to;
        Path=Mark(new(){Shape=Danger.Form.Lane,At=from,To=to,Size=half,Warn=warn,Live=Vector2.Distance(from,to)/speed+.04f,Kind="path"});
    }
    /// <summary>Move the weapon of the blow: it takes its place, it flies, and it sticks in the floor.</summary>
    bool Drive(StreetRun hero,Arm arm)
    {
        bool flat=arm.Name=="axe",shield=arm.Name=="shield";
        var way=Path.To-Path.At;
        if(arm.Hold==Hold.Aim){
            float k=Math.Min(1,arm.Part*2.2f);k=k*k*(3-2*k);
            if(Path.Kind=="shield"){arm.At=Vector2.Lerp(arm.From,Path.At,k);arm.High=arm.Part>.8f?Up*(1-(arm.Part-.8f)*5):Up+10*k;arm.Angle*=.9f;}
            else{
                arm.At=Vector2.Lerp(arm.From,Path.At,k);
                arm.High=Up+((shield?26:flat?18:30)-Up)*k;
                float look=MathF.Atan2(way.Y,way.X);
                // The axe leans back first. Then it falls forward.
                if(flat)look+=arm.Part<.7f?-.9f*k:-.9f+3*(arm.Part-.7f);
                arm.Angle+=MathF.IEEERemainder((shield?0:look)-arm.Angle,MathF.Tau)*.2f;
            }
            return false;
        }
        if(arm.Hold==Hold.Fly){
            arm.At=Vector2.Lerp(Path.At,Path.To,arm.Part);
            if(flat)arm.Angle+=.34f;
            if(!Path.Struck && Path.Holds(hero.Feet) && Vector2.Distance(arm.At,hero.Feet)<26){Path.Struck=true;Wound(arm.At);}
            if(arm.T<arm.Lasts)return false;
            arm.High=0;Go(arm,Hold.Stuck,State==Do.Line?5.5f:3);
        }
        return arm.Hold is Hold.Stuck or Hold.Broken or Hold.Back;
    }
    void Carry(StreetRun hero,Arm arm)
    {
        if(!Drive(hero,arm))return;
        Learn(hero);
        Enter(Do.Stand,1.9f);
    }
    protected override void Fall(Danger blow)
    {
        if(blow!=Path)return;
        var arm=Array.Find(Arms,a=>a.Hold==Hold.Aim);
        if(arm==null)return;
        if(blow.Kind=="shield"){arm.At=blow.At;arm.Angle=0;arm.High=0;Go(arm,Hold.Stuck,4.2f);}
        else Go(arm,Hold.Fly,Math.Max(.05f,blow.Live-.04f));
    }
    void Next(float warn)
    {
        var arm=Array.Find(Arms,a=>a.Hold==Hold.Orbit || a.Hold==Hold.Back);
        if(arm==null)return;
        Struck++;
        var from=World.Ground(At+new Vector2(0,4));
        // Each one goes a little less far, so that they don't all stick in one hole.
        Send(arm,from,Through(from,Ahead(0),330-56*(Struck-1)),LineHalf,warn,470);
    }
    void Line(StreetRun hero)
    {
        var arm=Array.Find(Arms,a=>a.Hold is Hold.Aim or Hold.Fly);
        if(arm!=null && !Drive(hero,arm))return;
        if(Arms.Any(a=>a.Hold==Hold.Orbit)){if(Quiet)Next(1);return;}
        Learn(hero);
        Enter(Do.Stand,3.4f);
    }
    void Pull(StreetRun hero,float dt)
    {
        var gap=At-hero.Feet;
        // It holds its breath before the wave, so there is time to get away.
        if(gap.Length()>24 && Quiet){Battle.Push=Unit(gap)*26;Battle.PushTime=.06f;}
        pulse-=dt;
        // The star breathes out. Get away from the coat, and come back after it.
        if(pulse<=0 && T<Lasts-1.8f && !Battle.Banned("Star")){
            Battle.Used("Star");
            pulse=3.4f;Moves++;
            Mark(new(){Shape=Danger.Form.Disc,At=At,Size=58,Warn=1.5f,Kind="star"});
        }
    }
    void Learn(StreetRun hero)
    {
        float side=Math.Clamp((hero.Feet.X-before.X)/28,-1,1);
        if(Math.Abs(side)>.2f)Wit.Note(Habit.StepSide,side);
        Wit.Note(Habit.Stands,Vector2.Distance(hero.Feet,before)<6?1:-1);
        Wit.Note(Habit.Distance,Vector2.Distance(before,At)/90-1);
        Wit.Ended(Landed?1:0);
    }
    protected override void Fell(){foreach(var arm in Arms)arm.Body.Life=0;}
}
