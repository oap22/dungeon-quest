using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

/// <summary>Azhar. He is too tall for his own tomb, so he folds through its doors. Each name that he reads walks out of one of them.
/// Part 1: he reads, and only his head and his arms are in the room. Part 2: he steps out. Part 3: one name is left on the wall.</summary>
internal sealed class TombTrial(Visit visit):Trial(visit),IBossFight
{
    // The numbers of the fight. All of them are first numbers: a playtest may change them.
    const float FirstLife=19,SecondLife=24,ThirdLife=19,Whole=FirstLife+SecondLife+ThirdLife;
    static readonly float[] floors={0,SecondLife+ThirdLife,ThirdLife,0};
    const float SwingWarn=1.4f,DoorsWarn=1.5f,LateDoorsWarn=1.3f,StepWarn=1.55f,DarkWarn=1.9f;
    /// <summary>The blade shows in the door for this long before he pulls it back.</summary>
    internal const float PullSeconds=.4f;
    /// <summary>Marked ground follows the traveller at first. For this long before the blow it stands still.</summary>
    const float SwingSet=.8f,DoorsSet=.75f,StepSet=.8f;
    const float SwingLead=22,DoorsLead=24,StepLead=22,SwingGap=1.15f;
    /// <summary>He reads for this long. The dead one comes out when the name has been read.</summary>
    internal const float ReadSeconds=3.4f,RiseAt=1.7f;
    internal const float StuckSeconds=2.7f,LateStuckSeconds=2.2f,BowSeconds=3.7f;
    /// <summary>After a second blow the traveller has this long at the door, whatever the way to it was.</summary>
    internal const float StrikeSeconds=1.1f;
    /// <summary>He hides in a door for this long before his shadow comes out of another one.</summary>
    internal const float HideSeconds=.35f;
    /// <summary>The long swing cuts a band around him, half this wide on each side.</summary>
    internal const float Band=22,StepWide=25;
    internal const int LastStone=10,Most=2;
    /// <summary>After so much harm in one opening he pulls away. A fast weapon needs as many openings as a slow one.</summary>
    const float MostWounds=8;
    /// <summary>How near to a fire the Sunmirror catches its light.</summary>
    internal const float FireReach=40;
    internal static readonly int[] Fires={66,190,290,414};

    internal enum Turn { Wake, Rest, Read, Swing, Doors, Stuck, Step, Dark, Bow, Change, Look, Quiet }
    internal Turn Now {get;private set;}
    /// <summary>Seconds until the end of this turn.</summary>
    internal float Time {get;private set;}
    public int Part {get;private set;}=1;
    internal float LifeLeft=>flesh.Life/Whole;
    int Tier=>Math.Clamp(Rank-3,0,2);
    bool Late=>Tier>0;
    // Each guardian who fell before leaves less time to step away.
    float Haste=>1-.07f*Tier;
    public bool Alive=>Now!=Turn.Quiet;

    /// <summary>One piece of ground that is about to be hit.</summary>
    internal sealed class Mark
    {
        /// <summary>From is the middle of a swing or the sill of a door. To is where it ends.</summary>
        internal Vector2 From,To;
        internal float Time,Length,Set,Size;
        internal int In=-1,Out=-1;
        /// <summary>1 if the blade comes from the west.</summary>
        internal int Side;
        internal FoeMind.Move Lead,Door,Way,Hold;
        /// <summary>He goes on after this blow missed: he pulls the blade back and it comes out of another door.</summary>
        internal FoeMind.Move Again;
        /// <summary>This is the second blow. There is never a third.</summary>
        internal bool Second;
        internal bool Down=>Time<=0;
        internal float Progress=>Time>Set?.75f*(Length-Time)/(Length-Set):.75f+.25f*(1-Math.Max(0,Time)/Set);
    }
    internal Mark Swing {get;private set;}
    internal Mark Cut {get;private set;}
    internal Mark Stride {get;private set;}
    /// <summary>All doors but one. Out is the dark door.</summary>
    internal Mark Dark {get;private set;}

    /// <summary>One of his dead. The stone with its name glows for as long as it walks.</summary>
    internal sealed class Dead
    {
        internal readonly Foe Body=new(){Below=true},Name=new(){Below=true};
        internal int Stone=-1,Door;
        /// <summary>Its name glows, and it is still on its way to the door.</summary>
        internal bool Coming;
        internal bool Walks=>Body.Life>0;
        internal bool Free=>Stone<0;
        internal Vector2 At;
        /// <summary>Seconds until its arms come down, and the seconds of rest after that.</summary>
        internal float Wind,Rest;
        internal bool Struck;
        /// <summary>The seconds since it lay down.</summary>
        internal float Fallen=9;
        internal FoeMind.Move Reason,Where;
    }
    internal readonly Dead[] Court={new(),new()};
    internal const float DeadWarning=1.2f,DeadReach=25;
    const float DeadLife=2,DeadSpeed=33,DeadFar=30;

    /// <summary>What happened to each name on the wall: 0 is unread, 1 was read and is gone, 2 was broken.</summary>
    internal readonly int[] Wall=new int[TombDoors.Stones];
    /// <summary>The last stone that broke, and the seconds since then.</summary>
    internal (int Stone,float Age)? Crack {get;private set;}
    /// <summary>The light of the Sunmirror on its way to a stone.</summary>
    internal (Vector2 From,Vector2 To,float Age)? Beam {get;private set;}

    // ---- What the drawing needs
    internal Vector2 Foot {get;private set;}=TombDoors.Middle;
    internal Vector2 Head {get;private set;}=new(240,28);
    /// <summary>He is inside the walls.</summary>
    internal bool Hidden {get;private set;}
    /// <summary>His head hangs to this side of his feet.</summary>
    internal int Side {get;private set;}=1;
    internal int StuckIn=>Now==Turn.Stuck && Cut!=null?Cut.In:-1;
    internal bool Open=>!flesh.Below;
    internal Vector2 Flesh=>flesh.Enemy;
    internal bool Hurt=>flesh.Flash>0;

    readonly Foe flesh=new(){Below=true};
    int left,last=-1,row;
    float next,since=2,still,hearts,limit;
    bool harmed,swinging,west,hurried;
    FoeMind.Move turn,pause;
    readonly BlowBook blows=new();

    // ---- The mind
    internal const int HeadTurn=0,HeadDoor=1,HeadLead=2,HeadIn=3,HeadPause=4,HeadHold=5,HeadAgain=6;
    /// <summary>Turn: all five, of which each part allows some. Door: the one next to the traveller, another one, or one far away.
    /// Lead: at the feet, or a step to one side or the other. In: the arm goes in near the traveller or farther off. Pause: how long he waits.
    /// Hold: how long the blow hangs over marked ground that no longer moves. Some people step back too soon.
    /// Again: after a miss through two doors the arm sticks, or the blade comes once more from the side where the traveller went.</summary>
    internal static readonly MindPlan Plan=new("Azhar","azhar",12,("Turn",5),("Door",3),("Lead",3),("In",2),("Pause",3),("Hold",3),("Again",2)){Sharp=true};
    static readonly string[] turns={"Name","Long Swing","Two Doors","Door Step","All Doors"};
    static readonly int[][] offers={new[]{0,1},new[]{2,0,3,1},new[]{4,2,3}};
    public FoeMind Mind {get;private set;}
    float[] Look()
    {
        var hero=World.Hero;
        var feet=hero.Feet;
        float angle=hero.Walks*MathF.PI/4;
        return new[]{(feet.X-240)/200,(feet.Y-170)/90,hero.Hearts/hero.MaxHearts*2-1,Part-2,Tier-1,Court.Count(d=>d.Walks)-1,
            hero.Moving?MathF.Cos(angle):0,hero.Moving?MathF.Sin(angle):0,Math.Clamp(since,0,4)/2-1,last/2f-1,Math.Clamp(still,0,2)-1,
            Math.Clamp(Vector2.Distance(feet,TombDoors.Feet[Near(feet)[0]])/100-1,-1,1)};
    }

    // ---- What a simulated player reads
    public Vector2? Target=>Open?flesh.Enemy:Court.Where(d=>d.Walks).Select(d=>(Vector2?)d.Body.Enemy).MinBy(p=>Vector2.DistanceSquared(p.Value,World.Hero.Feet));
    public Vector2 Post=>new(240,Part==1?128:220);
    public IEnumerable<Threat> Threats()
    {
        if(Swing is {Down:false} swing)yield return new(swing,p=>Swung(swing,p),swing.Time);
        if(Cut is {Down:false} cut)yield return new(cut,p=>Split(cut,p),cut.Time);
        if(Stride is {Down:false} stride)yield return new(stride,p=>Trodden(stride,p),stride.Time);
        if(Dark is {Down:false} dark)yield return new(dark,p=>Lit(dark,p),dark.Time);
        foreach(var one in Court)if(one.Wind>0)yield return new(one.Body,p=>Clawed(one,p),one.Wind);
    }
    internal static bool Swung(Mark one,Vector2 p)=>MathF.Abs(Vector2.Distance(p,one.From)-one.Size)<Band;
    /// <summary>Half the width of the cut that comes out of a door, so far from the sill.</summary>
    internal static float Wide(float along)=>15+along*.09f;
    internal const float CutLong=330;
    static bool Split(Mark one,Vector2 p)=>TombDoors.Swing(p,one.In) || Sliced(one,p);
    internal static bool Sliced(Mark one,Vector2 p)
    {
        var way=Unit(one.To-one.From);var d=p-one.From;
        float along=Vector2.Dot(d,way);
        return along>-6 && along<CutLong && MathF.Abs(d.X*way.Y-d.Y*way.X)<Wide(Math.Max(0,along));
    }
    static bool Trodden(Mark one,Vector2 p)
    {
        var line=one.To-one.From;
        float t=Math.Clamp(Vector2.Dot(p-one.From,line)/Math.Max(1,line.LengthSquared()),0,1);
        return Vector2.Distance(p,one.From+line*t)<StepWide;
    }
    static bool Lit(Mark one,Vector2 p)=>Vector2.Distance(p,TombDoors.Feet[one.Out])>=TombDoors.Safe;
    static bool Clawed(Dead one,Vector2 p)=>Vector2.Distance(p,one.At)<DeadReach;

    // ---- The Sunmirror
    Dead Glowing=>Court.FirstOrDefault(d=>!d.Free);
    internal override string Prompt=>World.Has("Sunmirror") && Glowing!=null && Alive && Array.Exists(Fires,x=>Vector2.Distance(World.Hero.Feet,new(x,TombDoors.WallFoot+10))<FireReach)?"Sunmirror":"";
    internal override bool Use()
    {
        if(Prompt=="" || Glowing is not {} one)return false;
        Beam=(World.Hero.Feet-new Vector2(0,16),TombDoors.Stone(one.Stone),0);
        Break(one);
        return true;
    }

    internal override bool SortsFurniture=>true;
    internal override void Collected()=>World.ThirdFarewell(Species);
    internal override void Start(bool cleared)
    {
        // The back wall is higher than a person, and nobody walks up it.
        Battle.Boundary=p=>new(p.X,Math.Max(p.Y,TombDoors.WallFoot+3));
        if(cleared){Now=Turn.Quiet;Part=3;Blank();return;}
        Mind=new(World,Plan,Look);
        blows.Landed=blow=>{
            Mind.Note(Habit.Stands,World.Hero.Moving?-1:1);
            Mind.Note(Habit.Swings,blow.Gap<.75f?1:-1);
        };
        flesh.Life=Whole;flesh.Enemy=new(240,62);
        Battle.Foes=new[]{flesh}.Concat(Court.Select(d=>d.Body)).Concat(Court.Select(d=>d.Name)).ToArray();
        foreach(var one in Court)one.Body.Enemy=one.Name.Enemy=new(240,TombDoors.WallFoot+3);
        // Cloth is no wall when the only safe place is on the other side of it.
        Battle.Solid=p=>Part>1 && !Hidden && Dark==null && Now is not (Turn.Change or Turn.Look or Turn.Quiet) && new Vector2((p.X-Foot.X)/36,(p.Y-Foot.Y)/13).LengthSquared()<1;
        hearts=World.Hero.Hearts;
        Begin(Turn.Wake,1.6f);
    }
    void Blank(){for(int i=0;i<Wall.Length;i++)if(i!=LastStone && Wall[i]==0)Wall[i]=1;}
    internal override string[] Parts=>parts;
    static readonly string[] parts={"Part 1: he reads","Part 2: he folds","Part 3: the blank wall"};
    internal override void SkipTo(int part)=>Skip(part+1);
    public void Skip(int part)
    {
        if(part<2)return;
        flesh.Life=floors[part-1];
        Enter(part);
        Foot=new(240,150);Head=Seat;
        Begin(Turn.Rest,1.2f);
    }
    void Enter(int part)
    {
        Part=part;last=-1;row=0;
        // The names that he read in the part before are used up.
        if(part==2)for(int i=0,n=0;i<Wall.Length && n<5;i+=4)if(Wall[i]==0 && i!=LastStone){Wall[i]=1;n++;}
        if(part==3)Blank();
    }
    internal override bool SignatureAllowed(Foe foe)=>!foe.Below;
    internal override string Kind(Foe foe)=>foe==flesh?Species:"Mummy";

    Vector2 Eye=>Battle.Seen(World.Hero.Feet);
    void Begin(Turn what,float seconds){Now=what;Time=seconds;}
    /// <summary>The doors from near to far.</summary>
    internal static int[] Near(Vector2 p)=>Enumerable.Range(0,TombDoors.Feet.Length).OrderBy(i=>Vector2.DistanceSquared(p,TombDoors.Feet[i])).ToArray();

    internal override void Tick(StreetRun hero,Inventory gear,float dt)
    {
        if(Now==Turn.Quiet)return;
        // Something other than the blade may end him. Then the whole fight stops.
        if(flesh.Life<=0){
            if(Now!=Turn.Look)Finish();
            End();
            return;
        }
        if(dt<=0){Blades();return;}
        Time-=dt;
        since+=dt;
        if(hero.SwingTime>0 && !swinging)since=0;
        swinging=hero.SwingTime>0;
        still=hero.Moving?0:still+dt;
        foreach(var foe in Battle.Foes)foe.Flash=Math.Max(0,foe.Flash-dt);
        foreach(var one in Court)one.Fallen+=dt;
        if(Crack is {} crack)Crack=crack.Age>1?null:(crack.Stone,crack.Age+dt);
        if(Beam is {} beam)Beam=beam.Age>.5f?null:(beam.From,beam.To,beam.Age+dt);
        Stand(dt);
        if(Now==Turn.Look){
            if(Time<=0)End();
            return;
        }
        Blades();
        blows.Watch(hero,gear,Battle.Foes,dt);
        if(Now==Turn.Look)return;
        // He has learned that people drink when he rests. The warnings stay as long as before.
        if(hero.Hearts>hearts+.9f && Now==Turn.Rest && MathF.Abs(Mind.Knows(Habit.Heals))>.2f)Time=Math.Min(Time,.1f);
        hearts=hero.Hearts;
        StepDead(hero,dt);
        StepSwing(hero,dt);StepCut(hero,dt);StepStride(hero,dt);StepDark(hero,dt);
        switch(Now){
            case Turn.Wake or Turn.Rest:
                if(Time<=0)Choose();
                break;
            case Turn.Change:
                if(Time<=0)Begin(Turn.Rest,.3f);
                break;
            case Turn.Read:Read();break;
            case Turn.Swing:
                if(left<=0 && Swing==null)EndTurn();
                break;
            case Turn.Step:
                if(Stride==null)EndTurn();
                break;
            case Turn.Stuck or Turn.Bow:
                if(Time<=0){Shut();Cut=null;EndTurn();}
                break;
        }
    }

    // ---- Where he is
    /// <summary>Where his face hangs. It is low when he reads.</summary>
    Vector2 Seat
    {
        get{
            if(Part==1)return new(240,Now==Turn.Read?34:22);
            var side=new Vector2(Side,0);
            return Now switch{
                Turn.Read=>new(Foot.X+Side*88,Foot.Y-24),
                Turn.Bow=>new(Foot.X+Side*90,Foot.Y-22),
                Turn.Look=>new(Foot.X+Side*70,Foot.Y-34),
                Turn.Stuck=>new(Foot.X+Side*84,78),
                _=>new(Foot.X+Side*80,66)};
        }
    }
    void Stand(float dt)
    {
        if(Part>1){
            // At first he comes out of his own door. At the end he goes back into it.
            var goal=Now==Turn.Look?Time<1.9f?TombDoors.Middle:Foot:Foot.Y<118?new(240,148):Foot;
            var d=goal-Foot;float step=70*dt;
            Foot=d.Length()<=step?goal:Foot+Vector2.Normalize(d)*step;
        }
        var way=Seat-Head;float speed=(Now is Turn.Look?90:210)*dt;
        Head=way.Length()<=speed?Seat:Head+Vector2.Normalize(way)*speed;
        if(Now is not (Turn.Read or Turn.Bow))hurried=false;
        else if(!hurried)Bare(Head+new Vector2(0,Part==1?30:24));
    }
    void Bare(Vector2 at){if(flesh.Below)limit=flesh.Life-MostWounds;flesh.Below=false;flesh.Enemy=Battle.Constrain(at);flesh.Recoil=default;}
    void Shut(){flesh.Below=true;flesh.Poison=0;}

    // ---- The traveller's blade
    void Blades()
    {
        if(Open){
            Strike(flesh);
            if(flesh.Life<=limit && flesh.Life>0){Shut();Time=Math.Min(Time,.3f);hurried=true;}
        }
        foreach(var one in Court){
            if(!one.Name.Below)Strike(one.Name);
            if(one.Walks)Strike(one.Body,1,5);
            if(!one.Free && one.Name.Life<=0)Break(one);
            else if(!one.Free && !one.Coming && one.Body.Life<=0)Lie(one,1);
        }
        if(Part==3){
            if(flesh.Life<=0)Finish();
            return;
        }
        flesh.Life=Math.Max(flesh.Life,floors[Part]);
        // The next part begins when nothing is on its way.
        if(flesh.Life<=floors[Part] && Now is Turn.Rest or Turn.Read or Turn.Stuck && !Threats().Any()){
            Shut();Cut=null;turn=null;
            foreach(var one in Court)if(!one.Free)Lie(one,1);
            Enter(Part+1);
            Hidden=false;
            Begin(Turn.Change,2);
        }
    }

    // ---- What comes next
    void Choose()
    {
        // Nobody is there to attack. And no blow of his may fall together with one of his dead.
        if(Battle.Unseen || Array.Exists(Court,d=>d.Wind>.75f))return;
        harmed=false;
        var mine=offers[Part-1];
        // The turn that gives you a chance may come twice in a row. The others never do.
        bool Gives(int pick)=>pick is 0 or 2 or 4;
        bool Mine(int pick)=>Array.IndexOf(mine,pick)>=0 && !Battle.Banned(turns[pick]);
        bool Fresh(int pick)=>Mine(pick) && (last<0?Gives(pick):Gives(last)?pick!=last || row<2:Gives(pick));
        if(!mine.Any(Mine))return;
        turn=Mind.Choose(HeadTurn,mine.Any(Fresh)?Fresh:Mine);
        Battle.Used(turns[turn.Pick]);
        row=turn.Pick==last?row+1:1;
        last=turn.Pick;
        next=0;
        switch(turn.Pick){
            case 0:Call();break;
            case 1:left=1+Tier;Begin(Turn.Swing,0);break;
            case 2:Split();break;
            case 3:Shade();break;
            default:Dim();break;
        }
    }
    static float Lead(int pick,float far)=>pick==0?0:pick==1?-far:far;
    void EndTurn()
    {
        Mind.Result(turn,harmed?1:0);
        // The wait before an attack is judged by that attack.
        Mind.Result(pause,harmed?1:0);
        turn=null;
        pause=Mind.Choose(HeadPause);
        Begin(Turn.Rest,.3f+pause.Pick*.4f);
    }
    /// <summary>One of six doors: 0 is the nearest, 1 is another one close by and 2 is far away.</summary>
    static int DoorOf(int pick,int[] near)=>near[pick==0?0:pick==1?2:near.Length-1];
    const float HoldStep=.3f;
    /// <summary>A new piece of marked ground. A longer hold only adds time in which it stands still.</summary>
    Mark Raise(float warning,float set)
    {
        var hold=Mind.Choose(HeadHold);
        float more=hold.Pick*HoldStep,time=Clear(warning+more);
        return new(){Hold=hold,Time=time,Length=time,Set=set+more};
    }
    float Clear(float warning)
    {
        // A dead one may already be on the way with a blow.
        foreach(var one in Court)if(one.Wind>0 && MathF.Abs(one.Wind-warning)<.35f)return one.Wind+.35f;
        return warning;
    }

    // ---- The names
    void Call()
    {
        Begin(Turn.Read,ReadSeconds*(Late?.92f:1));
        Side=World.Hero.Feet.X<Foot.X?-1:1;
        // Never more than two of his dead. If both walk, he only reads their names again.
        if(Array.Find(Court,d=>d.Free) is not {} one)return;
        one.Where=Mind.Choose(HeadDoor);
        one.Door=DoorOf(one.Where.Pick,Near(World.Hero.Feet));
        float x=TombDoors.Feet[one.Door].X;
        var free=Enumerable.Range(0,Wall.Length).Where(i=>Wall[i]==0 && i!=LastStone && !Array.Exists(Court,d=>d.Stone==i)).ToArray();
        // In a very long fight he starts at the top again.
        if(free.Length==0){for(int i=0;i<Wall.Length;i++)if(Wall[i]==1)Wall[i]=0;free=Enumerable.Range(0,Wall.Length).Where(i=>Wall[i]==0 && i!=LastStone && !Array.Exists(Court,d=>d.Stone==i)).ToArray();}
        if(free.Length==0)return;
        one.Stone=free.MinBy(i=>MathF.Abs(TombDoors.Stone(i).X-x)*4+i%3);
        one.Coming=true;one.Reason=turn;turn=null;
        one.Name.Below=false;one.Name.Life=.1f;one.Name.HitThisSwing=World.Hero.SwingTime>0;
        one.Name.Enemy=new(TombDoors.Stone(one.Stone).X,TombDoors.WallFoot+3);
    }
    void Read()
    {
        float gone=ReadSeconds*(Late?.92f:1)-Time;
        if(gone>=RiseAt && Array.Find(Court,d=>d.Coming) is {} one){
            one.Coming=false;
            one.Body.Below=false;one.Body.Life=DeadLife;one.Body.Poison=0;one.Body.Flash=0;
            one.Body.Enemy=Battle.Constrain(TombDoors.Feet[one.Door]+TombDoors.Out(one.Door)*8);
            one.Wind=0;one.Rest=.7f;one.Struck=false;
        }
        if(Time<=0){Shut();EndTurn();}
    }
    /// <summary>The stone breaks, and that one lies down. The name is gone.</summary>
    void Break(Dead one)
    {
        Crack=(one.Stone,0);
        Lie(one,2);
    }
    void Lie(Dead one,int wall)
    {
        Wall[one.Stone]=wall;
        if(!one.Coming)one.Fallen=0;
        one.Stone=-1;one.Coming=false;one.Wind=0;
        one.Body.Life=one.Name.Life=0;one.Body.Below=one.Name.Below=true;
        Mind.Result(one.Reason,one.Struck?1:0);Mind.Result(one.Where,one.Struck?1:0);
        one.Reason=one.Where=null;
    }
    void StepDead(StreetRun hero,float dt)
    {
        foreach(var one in Court){
            if(!one.Walks)continue;
            var body=one.Body;
            if(one.Wind>0){
                one.Wind-=dt;
                if(one.Wind>0)continue;
                one.Wind=0;one.Rest=1.5f;
                if(Clawed(one,hero.Feet)){Hit(body.Enemy,.5f);one.Struck=true;}
                continue;
            }
            one.Rest-=dt;
            var gap=Eye-body.Enemy;
            if(one.Rest<=0 && gap.Length()<DeadFar+DeadReach-8 && Battle.Starts(body) && Quiet()){
                one.At=body.Enemy+Unit(gap)*Math.Min(DeadFar,gap.Length());
                one.Wind=DeadWarning;
                continue;
            }
            if(gap.Length()>DeadFar && !Battle.Unseen && one.Rest<.8f){
                var step=body.Enemy+Unit(gap)*DeadSpeed*(body.SlowTime>0?.5f:1)*dt;
                // The two do not walk into each other or through him.
                if(!Array.Exists(Court,d=>d!=one && d.Walks && Vector2.Distance(d.Body.Enemy,step)<30 && Vector2.Distance(d.Body.Enemy,step)<Vector2.Distance(d.Body.Enemy,body.Enemy)))
                    body.Enemy=Battle.Constrain(step);
            }
        }
        // No other blow may fall at about the same time, and nobody claws while the whole floor is lit.
        bool Quiet()=>Dark==null && !(Now==Turn.Swing && left>0) && !Threats().Any(t=>MathF.Abs(t.In-DeadWarning)<.35f);
    }

    // ---- The long swing
    Vector2 Middle=>Part==1?new(240,14):Foot-new Vector2(0,24);
    void StepSwing(StreetRun hero,float dt)
    {
        next-=dt;
        if(Now==Turn.Swing && left>0 && Swing==null && next<=0 && !Battle.Unseen){
            var lead=Mind.Choose(HeadLead);
            west=!west;
            Swing=Raise(SwingWarn*Haste,SwingSet);
            (Swing.From,Swing.Lead,Swing.Size,Swing.Side)=(Middle,lead,Round(lead),west?1:-1);
            left--;
        }
        if(Swing is not {} one)return;
        bool down=one.Down;
        one.Time-=dt;
        if(one.Time>one.Set)one.Size=Round(one.Lead);
        if(!down && one.Down){
            bool hit=Swung(one,hero.Feet);
            if(hit){Hit(hero.Feet+new Vector2(-20*one.Side,0));harmed=true;}
            Mind.Note(Habit.Distance,Vector2.Distance(hero.Feet,one.From)>one.Size?1:-1);
            Mind.Result(one.Lead,hit?1:0);Mind.Result(one.Hold,hit?1:0);
            next=SwingGap-.4f;
        }
        if(one.Time<-.4f)Swing=null;
    }
    float Round(FoeMind.Move lead)=>Math.Clamp(Vector2.Distance(Eye,Middle)+Lead(lead.Pick,SwingLead),64,345);

    // ---- One swing, two doors
    void Split()
    {
        var feet=World.Hero.Feet;
        var near=Near(feet);
        var door=Mind.Choose(HeadDoor);
        int to=DoorOf(door.Pick,near);
        var way=Mind.Choose(HeadIn);
        // The arm goes in where the traveller can still reach it in time.
        var ways=near.Where(i=>i!=to).ToArray();
        int from=way.Pick==0 || Vector2.Distance(feet,TombDoors.Feet[ways[1]])>210?ways[0]:ways[1];
        var lead=Mind.Choose(HeadLead);
        Cut=Raise((Part==3?LateDoorsWarn:DoorsWarn)*Haste,DoorsSet);
        (Cut.Door,Cut.Way,Cut.Lead,Cut.In,Cut.Out,Cut.From)=(door,way,lead,from,to,TombDoors.Feet[to]);
        Cut.To=Aim(Cut);
        Side=TombDoors.Feet[from].X<Foot.X?1:-1;
        Begin(Turn.Doors,0);
    }
    Vector2 Aim(Mark one)
    {
        var way=Unit(Eye-one.From);
        var at=Eye+new Vector2(-way.Y,way.X)*Lead(one.Lead.Pick,DoorsLead);
        way=Unit(at-one.From);
        // It comes out of the door and never along the wall.
        var front=TombDoors.Out(one.Out);
        if(Vector2.Dot(way,front)<.2f)way=Unit(way+front*(.35f-Vector2.Dot(way,front)));
        return one.From+way*Math.Max(60,Vector2.Distance(at,one.From));
    }
    void StepCut(StreetRun hero,float dt)
    {
        if(Cut is not {} one)return;
        bool down=one.Down;
        one.Time-=dt;
        if(one.Time>one.Set)one.To=Aim(one);
        if(down){if(!one.Second && one.Again!=null && one.Time<=-PullSeconds && !Battle.Unseen)Return(one);return;}
        if(!one.Down)return;
        bool hit=Split(one,hero.Feet);
        if(hit){Hit(Sliced(one,hero.Feet)?one.From:TombDoors.Feet[one.In]);harmed=true;}
        Stepped(one,hero.Feet);
        Mind.Result(one.Lead,hit?1:0);Mind.Result(one.Hold,hit?1:0);Mind.Result(one.Door,hit?1:0);Mind.Result(one.Way,hit?1:0);
        if(one.Second)Mind.Result(one.Again,hit?1:0);
        else if(!hit){
            var again=Mind.Choose(HeadAgain);
            // Then he is not open yet, but he will be after the second blow.
            if(again.Pick==1){one.Again=again;return;}
            Mind.Result(again,0);
        }
        // Now the arm is stuck in the door.
        Stick(one);
    }
    void Stick(Mark one)
    {
        Bare(TombDoors.Feet[one.In]+TombDoors.Out(one.In)*(one.In<4?10:14));
        float open=(Part==3?LateStuckSeconds:StuckSeconds)*(Late?.93f:1);
        // Who got away twice may be on the other side of the tomb. The arm sticks for as long as the walk takes, and then for a few blows.
        if(one.Second)open=Math.Max(open,Vector2.Distance(World.Hero.Feet,flesh.Enemy)/StreetRun.Speed+StrikeSeconds);
        Begin(Turn.Stuck,open);
    }
    /// <summary>The second blow. The arm stays in its door, and another door lights up on the side where the traveller went, with a warning as long as the first.</summary>
    void Return(Mark first)
    {
        var lead=Mind.Choose(HeadLead);
        int to=Beyond(first,World.Hero.Feet);
        Cut=Raise((Part==3?LateDoorsWarn:DoorsWarn)*Haste,DoorsSet);
        (Cut.Second,Cut.Again,Cut.Lead,Cut.In,Cut.Out,Cut.From)=(true,first.Again,lead,first.In,to,TombDoors.Feet[to]);
        Cut.To=Aim(Cut);
    }
    /// <summary>The nearest free door on the side of the cut where the traveller stands, or the nearest free door.</summary>
    internal static int Beyond(Mark first,Vector2 feet)
    {
        var way=Unit(first.To-first.From);
        float Side(Vector2 p){var d=p-first.From;return d.Y*way.X-d.X*way.Y;}
        var free=Near(feet).Where(i=>i!=first.In && i!=first.Out).ToArray();
        return free.Where(i=>Side(TombDoors.Feet[i])*Side(feet)>0).DefaultIfEmpty(free[0]).First();
    }
    void Stepped(Mark one,Vector2 feet)
    {
        var way=Unit(one.To-one.From);var d=feet-one.To;
        float off=d.X*-way.Y+d.Y*way.X;
        if(MathF.Abs(off)>8)Mind.Note(Habit.StepSide,off/30);
    }

    // ---- The door step
    void Shade()
    {
        var door=Mind.Choose(HeadDoor);
        var lead=Mind.Choose(HeadLead);
        int from=DoorOf(door.Pick,Near(World.Hero.Feet));
        Stride=Raise(StepWarn*Haste,StepSet);
        (Stride.Door,Stride.Lead,Stride.Out,Stride.From)=(door,lead,from,TombDoors.Feet[from]);
        Stride.To=Tread(Stride);
        Begin(Turn.Step,0);
    }
    Vector2 Tread(Mark one)
    {
        var to=Aim(one);
        var way=Unit(to-one.From);
        return one.From+way*Math.Clamp(Vector2.Distance(to,one.From)+30,120,340);
    }
    void StepStride(StreetRun hero,float dt)
    {
        if(Stride is not {} one)return;
        bool down=one.Down;
        one.Time-=dt;
        if(one.Length-one.Time>HideSeconds && !one.Down)Hidden=true;
        if(one.Time>one.Set)one.To=Tread(one);
        if(!down && one.Down){
            bool hit=Trodden(one,hero.Feet);
            if(hit){Hit(one.From);harmed=true;}
            Stepped(one,hero.Feet);
            Mind.Result(one.Lead,hit?1:0);Mind.Result(one.Hold,hit?1:0);Mind.Result(one.Door,hit?1:0);
            Hidden=false;
            Foot=Place(one.To);
            Side=Foot.X<240?1:-1;
            Head=Seat-new Vector2(Side*40,10);
        }
        if(one.Time<-.45f)Stride=null;
    }
    /// <summary>He needs room for his head and for the bend of his back.</summary>
    static Vector2 Place(Vector2 p)=>new(Math.Clamp(p.X,110,370),Math.Clamp(p.Y,122,196));

    // ---- All doors but one
    void Dim()
    {
        var near=Near(World.Hero.Feet);
        float Walk(int i)=>Math.Max(0,Vector2.Distance(World.Hero.Feet,TombDoors.Feet[i])-TombDoors.Safe+10);
        // The dark door is never far away.
        int open=Math.Max(1,near.Count(i=>Walk(i)<130));
        var door=Mind.Choose(HeadDoor,i=>i<open);
        int dark=near[door.Pick];
        float warning=Math.Max(DarkWarn*Haste,Walk(dark)/StreetRun.Speed+1);
        Dark=new(){Door=door,Out=dark,Time=warning,Length=warning,Set=.7f};
        // His head hangs on the other side, so it never hides the dark door.
        Side=TombDoors.Feet[dark].X<Foot.X?1:-1;
        Begin(Turn.Dark,0);
    }
    void StepDark(StreetRun hero,float dt)
    {
        if(Dark is not {} one)return;
        bool down=one.Down;
        one.Time-=dt;
        if(!down && one.Down){
            bool hit=Lit(one,hero.Feet);
            if(hit){Hit(Foot);harmed=true;}
            Mind.Note(Habit.Walls,hit?-1:1);
            Mind.Result(one.Door,hit?1:0);
        }
        if(one.Time>-.5f)return;
        // He bends down to read the last stone.
        Dark=null;Side=-Side;
        Begin(Turn.Bow,BowSeconds*(Late?.9f:1));
    }

    void Finish()
    {
        Shut();
        foreach(var one in Court)if(!one.Free)Lie(one,1);
        Swing=Cut=Stride=Dark=null;left=0;Hidden=false;
        flesh.Life=.1f;
        turn=pause=null;
        // He reads the last name to the end. Then he folds back into his own door.
        Begin(Turn.Look,4.2f);
    }
    void End()
    {
        foreach(var foe in Battle.Foes)foe.Life=0;
        flesh.Below=true;
        Blank();
        Now=Turn.Quiet;
    }
}
