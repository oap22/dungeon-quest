using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

/// <summary>Nerath. Six arms press on something grey that breathes. He looks at it the whole time, and at you only when it holds its breath.
/// Part 1: arms in the fog. Part 2: the face comes down. Part 3: two arms are left, and the breaths are no longer even.</summary>
internal sealed class DeepTrial(Visit visit):Trial(visit),IBossFight
{
    // The numbers of the fight. All of them are first numbers: a playtest may change them.
    internal const int Arms=6,CutPerPart=2;
    const float ArmLife=7,HeldLife=10,FaceLife=17,Whole=2*ArmLife+2*HeldLife+FaceLife;
    const float PressWarning=1.55f,SweepWarning=1.35f,InkWarning=1.5f,BeakWarning=1.45f;
    /// <summary>Marked ground follows the traveller at first. For this long before the blow it stands still.</summary>
    const float PressSet=.75f,SweepSet=.75f,InkSet=.75f,BeakSet=.8f;
    const float PressLead=26,SweepLead=20,InkLead=34,BeakLead=24;
    const float PressGap=1.05f,SweepGap=1.1f,InkGap=.45f;
    internal const float SpentSeconds=1.8f,SweptSeconds=.5f,InkSeconds=1.5f,BittenSeconds=2.2f;
    /// <summary>The chest fills, then the sound stops, and only then does he count.</summary>
    internal const float FillSeconds=.9f,SilenceSeconds=.7f;
    internal const float OutSeconds=2.8f,LateOutSeconds=2.6f;
    static readonly float[] even={1.5f,1.8f,2.15f,2.5f},uneven={.9f,1.6f,2.3f,3};
    /// <summary>A long breath that nobody disturbs costs him: his arms lie open for longer, and the score of that choice goes down.</summary>
    internal const float TiredSeconds=.5f,TiredScore=.25f;
    /// <summary>Who stood through a whole breath has shown him a place. His arms can fall there and close every side but one.</summary>
    internal const float GraspWarning=1.45f,GraspStep=50,GraspCorner=38;
    /// <summary>The arms need this long to get back from there to the chest.</summary>
    internal const float DragSeconds=.4f;
    /// <summary>After arms that closed on nothing he lies open for longer, and the score of that choice goes down.</summary>
    internal const float EmptySeconds=.4f,EmptyScore=.2f;
    /// <summary>A step this small is forgiven while the breath is held.</summary>
    internal const float Slip=6;
    const float HookSpeed=620;

    internal enum Turn { Wake, Rest, Press, Sweep, Held, Grasp, Out, Ink, Beak, Change, Look, Quiet }
    internal Turn Now {get;private set;}
    /// <summary>Seconds until the end of this turn, or until the count of a held breath begins.</summary>
    internal float Time {get;private set;}
    public int Part {get;private set;}=1;
    internal float Life {get;private set;}=Whole;
    internal float LifeLeft=>Life/Whole;
    int Tier=>Math.Clamp(Rank-3,0,2);
    bool Late=>Tier>0;
    // Each guardian who fell before leaves less time to step away.
    float Haste=>1-.07f*Tier;
    public bool Alive=>Now!=Turn.Quiet;

    internal enum Pose { Rest, Raised, Down, Across, Gone }
    internal sealed class Arm(int index)
    {
        internal readonly int Index=index;
        internal readonly Foe Body=new(){Below=true};
        internal Pose Pose;
        internal Vector2 Tip=DeepArms.Rests[index];
        /// <summary>1 is raised. 0 is pressed down.</summary>
        internal float Lift;
        /// <summary>A blade can wound it now.</summary>
        internal bool Open;
        internal bool Left=>Index%2==0;
    }
    internal readonly Arm[] All=Enumerable.Range(0,Arms).Select(i=>new Arm(i)).ToArray();
    IEnumerable<Arm> Whole6=>All.Where(a=>a.Pose!=Pose.Gone);

    /// <summary>One piece of ground that is about to be hit.</summary>
    internal sealed class Mark
    {
        internal Vector2 At;internal float Time,Length,Set,Size;internal Arm Arm;internal FoeMind.Move Lead,Side;internal bool Struck;
        internal bool Down=>Time<=0;
        /// <summary>Slow at first. The last quarter is the time in which the ground stands still.</summary>
        internal float Progress=>Time>Set?.75f*(Length-Time)/(Length-Set):.75f+.25f*(1-Math.Max(0,Time)/Set);
    }
    internal readonly List<Mark> Presses=new(),Sweeps=new(),Pools=new();
    internal Mark Bite {get;private set;}
    /// <summary>All the arms that are left, on their way to the place where the traveller held still. It never follows anybody.</summary>
    internal sealed class Clutch
    {
        /// <summary>Where the arms fall: on the place where the traveller stood, and on each side that they close.</summary>
        internal Vector2[] Falls;
        /// <summary>All the ground that they hit: the falls, and the corner between two closed sides.</summary>
        internal Vector2[] Spots;
        internal Arm[] Arms;internal float Time,Length;internal FoeMind.Move Try,Gap;
        internal bool Down=>Time<=0;
        internal float Progress=>1-Math.Max(0,Time)/Length;
        internal bool Covers(Vector2 p)=>Array.Exists(Spots,s=>Vector2.Distance(p,s)<DeepArms.Press);
    }
    internal Clutch Grip {get;private set;}
    /// <summary>The key of the held breath in Threats, while it lasts.</summary>
    internal object Watched=>Now==Turn.Held?turn:null;
    /// <summary>The side that the grasp leaves free: west, east, north or south.</summary>
    internal int GapSide=>Grip?.Gap.Pick ?? -1;

    // ---- What the drawing needs
    /// <summary>The grey chest: 0 is empty, 1 is full.</summary>
    internal float Breath {get;private set;}
    /// <summary>1 is out, -1 is in, 0 is held.</summary>
    internal float Flow {get;private set;}
    internal bool Holding=>Now==Turn.Held && Time<=SilenceSeconds;
    internal bool Counting=>Now==Turn.Held && Time<=0;
    /// <summary>How far the silence has come, from 0 to 1.</summary>
    internal float Silence=>Now==Turn.Held?Math.Clamp((SilenceSeconds-Time)/SilenceSeconds,0,1):0;
    /// <summary>Where the traveller must stay while he looks.</summary>
    internal Vector2 Anchor {get;private set;}
    /// <summary>The place that an arm hit when something moved, and the seconds since then.</summary>
    internal (Vector2 At,float Age)? Slam {get;private set;}
    /// <summary>The point between his eyes. In part 1 only the fog knows.</summary>
    internal Vector2 Face {get;private set;}=new(240,-90);
    internal const float FaceReach=78,BeakFace=92;
    internal bool FaceOpen {get;private set;}
    /// <summary>His small eyes are shut before the ink comes.</summary>
    internal bool Blind=>Now==Turn.Ink && Pools.Exists(p=>!p.Down);
    internal bool Reeling=>Now==Turn.Look;
    internal float FaceFlash=>face.Flash;

    readonly Foe head=new(){Below=true},face=new(){Below=true};
    int left,last=-1,row;
    float next,since=2,still,clock,hold,walked,lastHold;
    bool harmed,swinging,hooked;
    Vector2 before;
    FoeMind.Move turn,pause,length;
    float spent;
    readonly BlowBook blows=new();

    // ---- The mind
    internal const int HeadTurn=0,HeadLead=1,HeadSide=2,HeadHold=3,HeadPause=4,HeadGrasp=5,HeadGap=6;
    /// <summary>Turn: all five, of which each part allows some. Lead: at the feet, a step one way, or a step the other way.
    /// Side: an arm from the left or from the right. Hold: how long the breath is held. Pause: how long he waits.
    /// Grasp: after a breath that nobody disturbed his arms press on the chest, or on the place where the traveller stood.
    /// Gap: the side that the arms leave free, west, east, north or south.</summary>
    internal static readonly MindPlan Plan=new("Nerath","nerath",12,("Turn",5),("Lead",3),("Side",2),("Hold",4),("Pause",3),("Grasp",2),("Gap",4));
    static readonly string[] turns={"Press","Sweep","Held Breath","Ink","Beak"};
    static readonly int[][] offers={new[]{0,1},new[]{2,3,1},new[]{2,4,1}};
    public FoeMind Mind {get;private set;}
    float[] Look()
    {
        var hero=World.Hero;
        var feet=hero.Feet;
        float angle=hero.Walks*MathF.PI/4;
        return new[]{(feet.X-240)/200,(feet.Y-170)/90,hero.Hearts/hero.MaxHearts*2-1,Part-2,Tier-1,Whole6.Count()/3f-1,
            hero.Moving?MathF.Cos(angle):0,hero.Moving?MathF.Sin(angle):0,Math.Clamp(since,0,4)/2-1,last/2f-1,Math.Clamp(still,0,2)-1,lastHold/1.5f-1};
    }

    // ---- What a simulated player reads
    public Vector2? Target=>FaceOpen?face.Enemy:Whole6.Where(a=>a.Open).Select(a=>(Vector2?)a.Body.Enemy).MinBy(p=>Vector2.DistanceSquared(p.Value,World.Hero.Feet));
    public Vector2 Post=>new(240,Part==1?206:214);
    public IEnumerable<Threat> Threats()
    {
        foreach(var one in Presses)if(!one.Down)yield return new(one,p=>Pressed(one,p),one.Time);
        foreach(var one in Sweeps)if(!one.Down)yield return new(one,p=>Swept(one,p),one.Time);
        foreach(var one in Pools)if(one.Time>-InkSeconds)yield return new(one,p=>Inked(one,p),Math.Max(0,one.Time));
        if(Bite is {Down:false} bite)yield return new(bite,p=>Bitten(bite,p),bite.Time);
        if(Grip is {Down:false} grip)yield return new(grip,grip.Covers,grip.Time);
        if(Now==Turn.Held){var at=Counting?Anchor:World.Hero.Feet;yield return new(turn,p=>Vector2.Distance(p,at)>Slip,Math.Max(0,Time));}
    }
    static bool Pressed(Mark one,Vector2 p)=>Vector2.Distance(p,one.At)<DeepArms.Press;
    static bool Swept(Mark one,Vector2 p)=>MathF.Abs(p.Y-one.At.Y)<DeepArms.Sweep;
    static bool Oval(Vector2 p,Vector2 at,float wide,float deep)=>new Vector2((p.X-at.X)/wide,(p.Y-at.Y)/deep).LengthSquared()<1;
    static bool Inked(Mark one,Vector2 p)=>Oval(p,one.At,one.Size,one.Size*.7f);
    static bool Bitten(Mark one,Vector2 p)=>Oval(p,one.At,DeepArms.Beak,DeepArms.Beak*.8f);

    // ---- The hook
    internal override string Prompt=>World.Tidehook && !hooked && Now!=Turn.Held && Target is {} at && Vector2.Distance(at,World.Hero.Feet)>62 && !Threats().Any()?"Grapple":"";
    /// <summary>The rope of the Tidehook, while it pulls.</summary>
    internal Vector2? Rope=>hooked?Target:null;
    internal override bool Use()
    {
        if(Prompt=="")return false;
        return hooked=true;
    }

    internal override bool SortsFurniture=>true;
    internal override void Collected()=>World.ThirdFarewell(Species);
    internal override void Start(bool cleared)
    {
        if(cleared){Life=0;Now=Turn.Quiet;Part=3;Face=new(240,-90);return;}
        Mind=new(World,Plan,Look);
        blows.Landed=blow=>{
            Mind.Note(Habit.Stands,World.Hero.Moving?-1:1);
            Mind.Note(Habit.Swings,blow.Gap<.75f?1:-1);
        };
        head.Enemy=face.Enemy=new(240,60);
        face.Life=FaceLife;
        foreach(var arm in All){arm.Body.Life=ArmLife;arm.Body.Enemy=arm.Tip;}
        Battle.Foes=new[]{head,face}.Concat(All.Select(a=>a.Body)).ToArray();
        before=World.Hero.Feet;
        Tally();
        Begin(Turn.Wake,1.6f);
    }
    void Tally()
    {
        // Only the arms that must still go in this part count, the weakest first.
        float arms=Part==3?0:All.Select(a=>Math.Max(0,a.Body.Life)).OrderBy(l=>l).Take(CutPerPart*Part).Sum();
        Life=arms+(Part==1?2*HeldLife:0)+Math.Max(0,face.Life);
        head.Life=Life;
    }
    internal override string[] Parts=>parts;
    static readonly string[] parts={"Part 1: arms in the fog","Part 2: the face","Part 3: the breath breaks"};
    internal override void SkipTo(int part)=>Skip(part+1);
    public void Skip(int part)
    {
        if(part<2)return;
        foreach(int i in part==2?new[]{0,1}:new[]{0,1,2,3}){All[i].Pose=Pose.Gone;All[i].Body.Life=0;}
        Enter(part);
        Face=Seat;
        Begin(Turn.Rest,1.2f);
    }
    void Enter(int part)
    {
        Part=part;last=-1;row=0;
        // The arms that are left hold on harder.
        foreach(var arm in Whole6)arm.Body.Life=HeldLife;
        Tally();
    }
    internal override bool SignatureAllowed(Foe foe)=>foe==face?FaceOpen:Array.Exists(All,a=>a.Body==foe && a.Open);
    internal override string Kind(Foe foe)=>Species;

    Vector2 Eye=>Battle.Seen(World.Hero.Feet);
    void Begin(Turn what,float seconds){Now=what;Time=seconds;}

    internal override void Tick(StreetRun hero,Inventory gear,float dt)
    {
        clock+=dt;
        if(Now==Turn.Quiet){Breathe(dt);return;}
        // Something other than the blade may end him. Then the whole fight stops.
        if(head.Life<=0){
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
        if(Slam is {} slam)Slam=slam.Age>.9f?null:(slam.At,slam.Age+dt);
        Breathe(dt);
        Lean(dt);
        if(Now==Turn.Look){
            if(Time<=0)End();
            return;
        }
        // The Cut Name marks what was struck. The name is his.
        foreach(var foe in Battle.Foes){
            if(foe==head)continue;
            foe.LastAttack=head.LastAttack;
            if(foe.CutTime>head.CutTime)(head.Cut,head.CutTime)=(foe.Cut,foe.CutTime);
        }
        Blades();
        blows.Watch(hero,gear,Battle.Foes,dt);
        if(Now==Turn.Look)return;
        if(hooked){
            if(Target is {} at && Vector2.Distance(at,hero.Feet)>30)hero.PullTo(at,HookSpeed*dt);
            else hooked=false;
        }
        StepPresses(hero,dt);StepSweeps(hero,dt);StepPools(hero,dt);StepBite(hero,dt);
        switch(Now){
            case Turn.Wake or Turn.Rest:
                if(Time<=0)Choose();
                break;
            case Turn.Change:
                if(Time<=0)Begin(Turn.Rest,.3f);
                break;
            case Turn.Press:
                if(left<=0 && Presses.Count==0)EndTurn();
                break;
            case Turn.Sweep:
                if(left<=0 && Sweeps.Count==0)EndTurn();
                break;
            case Turn.Ink:
                if(left<=0 && Pools.Count==0)EndTurn();
                break;
            case Turn.Beak:
                if(Bite==null)EndTurn();
                break;
            case Turn.Held:Hold(hero);break;
            case Turn.Grasp:StepGrasp(hero,dt);break;
            case Turn.Out:
                if(Time<=0){Close();EndTurn();}
                break;
        }
        before=hero.Feet;
    }

    // ---- The chest and the face
    void Breathe(float dt)
    {
        float goal=.5f-.5f*MathF.Cos(clock*(Part==3?1.9f+.8f*MathF.Sin(clock*.7f):1.7f)),speed=1.6f;
        if(Now==Turn.Press && Presses.Find(p=>!p.Down) is {} one)(goal,speed)=one.Time>.18f?(one.Progress,2):(0,6);
        else if(Now==Turn.Held)(goal,speed)=(1,1.4f);
        else if(Now is Turn.Grasp or Turn.Out)(goal,speed)=(0,1.3f);
        else if(Now==Turn.Look)(goal,speed)=(1,.8f);
        float was=Breath;
        Breath+=Math.Clamp(goal-Breath,-speed*dt,speed*dt);
        float way=dt>0?(Breath-was)/dt:0;
        Flow=Holding || Now==Turn.Look?0:MathF.Abs(way)<.05f?0:-Math.Clamp(way,-1,1);
    }
    /// <summary>Where his face hangs when he does nothing.</summary>
    Vector2 Seat=>Now is Turn.Look or Turn.Quiet?new(240,20):Part==1?new(240,-90):Part==2?new(240,Now==Turn.Out?4:30):new(240,62);
    void Lean(float dt)
    {
        var goal=Seat;float speed=Part==3?130:75;
        if(Bite is {} bite){
            var low=bite.At-new Vector2(0,BeakFace);
            // He draws back while the feelers spread. Then the whole head comes down.
            if(!bite.Down)(goal,speed)=bite.Time<.14f?(low,1400):(low-new Vector2(0,24),160);
            else if(bite.Time>-BittenSeconds)(goal,speed)=(low,1400);
        }
        var d=goal-Face;
        Face=d.Length()<=speed*dt?goal:Face+Vector2.Normalize(d)*speed*dt;
    }
    void OpenFace(bool open)
    {
        FaceOpen=open;
        face.Below=!open;face.Recoil=default;
        face.Enemy=Face+new Vector2(0,FaceReach);
    }

    // ---- The traveller's blade
    void Blades()
    {
        foreach(var arm in All){
            if(arm.Pose==Pose.Gone)continue;
            if(arm.Open){arm.Body.Enemy=arm.Tip;arm.Body.Recoil=default;Strike(arm.Body);}
            // Poison works on when he is out of reach, so look at the life and not at the blow.
            if(arm.Body.Life<=0 && Part<3)Cut(arm);
        }
        if(FaceOpen){face.Enemy=Face+new Vector2(0,FaceReach);face.Recoil=default;Strike(face);}
        Tally();
        if(face.Life<=0){Finish();return;}
        // The next part begins when nothing is on its way.
        if(Part<3 && Whole6.Count()<=Arms-CutPerPart*Part && Now is Turn.Rest or Turn.Out && !Threats().Any()){
            Close();
            Presses.Clear();Sweeps.Clear();Pools.Clear();left=0;
            turn=null;
            Enter(Part+1);
            Begin(Turn.Change,1.5f);
        }
    }
    /// <summary>The arm lets go of the chest and is drawn back into the wall.</summary>
    void Cut(Arm arm)
    {
        // The last two arms do not leave before their part comes.
        if(Whole6.Count()<=Arms-CutPerPart*Part){arm.Body.Life=.1f;Shut(arm);return;}
        arm.Pose=Pose.Gone;arm.Open=false;arm.Body.Life=0;arm.Body.Below=true;
        Presses.RemoveAll(p=>p.Arm==arm && p.Down);
    }
    void Shut(Arm arm){arm.Open=false;arm.Body.Below=true;arm.Body.Poison=0;}
    void Close()
    {
        foreach(var arm in Whole6){Shut(arm);if(arm.Pose==Pose.Down)Settle(arm);}
        if(FaceOpen)OpenFace(false);
        Grip=null;
    }
    void Settle(Arm arm){arm.Pose=Pose.Rest;arm.Tip=DeepArms.Rests[arm.Index];arm.Lift=0;}
    void Expose(Arm arm){arm.Pose=Pose.Down;arm.Lift=0;arm.Open=true;arm.Body.Below=false;arm.Body.Enemy=arm.Tip;}

    // ---- What comes next
    void Choose()
    {
        // Nobody is there to attack.
        if(Battle.Unseen)return;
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
            case 0:left=2;Begin(Turn.Press,0);break;
            case 1:left=Tier+1;Begin(Turn.Sweep,0);break;
            case 2:
                length=Mind.Choose(HeadHold);
                hold=(Part==3?uneven:even)[length.Pick];
                walked=0;
                Begin(Turn.Held,FillSeconds+SilenceSeconds);
                break;
            case 3:left=4+Tier;Begin(Turn.Ink,0);break;
            default:
                var lead=Mind.Choose(HeadLead);
                Bite=new(){Lead=lead,Time=BeakWarning*Haste,Length=BeakWarning*Haste,Set=BeakSet,At=BiteAt(lead)};
                Begin(Turn.Beak,0);
                break;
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
    /// <summary>A free arm on the side that he chose, as near to the traveller as its root allows.</summary>
    Arm Free(int side)=>Whole6.Where(a=>a.Pose==Pose.Rest).OrderBy(a=>a.Left==(side==0)?0:1).ThenBy(a=>MathF.Abs(DeepArms.Roots[a.Index].Y-Eye.Y)).FirstOrDefault();

    // ---- The arms
    void StepPresses(StreetRun hero,float dt)
    {
        next-=dt;
        if(Now==Turn.Press && left>0 && next<=0 && !Battle.Unseen){
            var side=Mind.Choose(HeadSide);
            if(Free(side.Pick) is {} arm){
                var lead=Mind.Choose(HeadLead);
                float warning=PressWarning*Haste;
                arm.Pose=Pose.Raised;
                Presses.Add(new(){Arm=arm,Side=side,Lead=lead,Time=warning,Length=warning,Set=PressSet,At=PressAt(lead)});
                left--;next=PressGap;
            }
        }
        foreach(var one in Presses){
            bool down=one.Down;
            one.Time-=dt;
            if(one.Time>PressSet)one.At=PressAt(one.Lead);
            if(!one.Down){
                // Up on a breath in, down on the breath out.
                one.Arm.Lift=one.Time<.14f?one.Time/.14f:Math.Min(1,(one.Length-one.Time)/.45f);
                one.Arm.Tip=Vector2.Lerp(DeepArms.Rests[one.Arm.Index],one.At,Math.Min(1,(one.Length-one.Time)/.5f));
                continue;
            }
            if(!down){
                bool hit=Pressed(one,hero.Feet);
                if(hit){Hit(one.At+new Vector2(0,-12));harmed=true;}
                Stepped(one,hero.Feet);
                Mind.Note(Habit.Distance,Vector2.Distance(hero.Feet,DeepArms.Chest)/80-1);
                Mind.Result(one.Lead,hit?1:0);Mind.Result(one.Side,hit?1:0);
                one.Arm.Tip=one.At;
                Expose(one.Arm);
            }
        }
        foreach(var one in Presses)if(one.Time<-SpentSeconds){Shut(one.Arm);Settle(one.Arm);}
        Presses.RemoveAll(p=>p.Time<-SpentSeconds);
    }
    Vector2 PressAt(FoeMind.Move lead)=>Visit.FloorPoint(Eye+new Vector2(Lead(lead.Pick,PressLead),0));
    void Stepped(Mark one,Vector2 feet){float off=feet.X-one.At.X;if(MathF.Abs(off)>8)Mind.Note(Habit.StepSide,off/24);}
    void StepSweeps(StreetRun hero,float dt)
    {
        if(Now==Turn.Sweep && left>0 && next<=0 && !Battle.Unseen){
            var side=Mind.Choose(HeadSide);
            if(Free(side.Pick) is {} arm){
                var lead=Mind.Choose(HeadLead);
                float warning=SweepWarning*Haste;
                arm.Pose=Pose.Across;
                Sweeps.Add(new(){Arm=arm,Side=side,Lead=lead,Time=warning,Length=warning,Set=SweepSet,At=SweepAt(lead)});
                left--;next=SweepGap;
            }
        }
        foreach(var one in Sweeps){
            bool down=one.Down;
            one.Time-=dt;
            if(one.Time>SweepSet)one.At=SweepAt(one.Lead);
            if(down || !one.Down)continue;
            bool hit=Swept(one,hero.Feet);
            if(hit){Hit(hero.Feet+new Vector2(one.Arm.Left?-20:20,0));harmed=true;}
            Mind.Note(Habit.Quick,MathF.Abs(hero.Feet.Y-one.At.Y)>DeepArms.Sweep+14?1:-1);
            Mind.Result(one.Lead,hit?1:0);Mind.Result(one.Side,hit?1:0);
        }
        foreach(var one in Sweeps)if(one.Time<-SweptSeconds && one.Arm.Pose==Pose.Across)Settle(one.Arm);
        Sweeps.RemoveAll(s=>s.Time<-SweptSeconds);
    }
    Vector2 SweepAt(FoeMind.Move lead)=>new(240,Math.Clamp(Eye.Y+Lead(lead.Pick,SweepLead),Arena.Top+DeepArms.Sweep+4,Arena.Bottom-DeepArms.Sweep-4));

    // ---- The held breath
    void Hold(StreetRun hero)
    {
        if(Time>0){Anchor=hero.Feet;return;}
        // Turning, blocking and striking on the spot are not moving. A step is, and being pushed is not.
        if(hero.Moving)walked+=Vector2.Distance(hero.Feet,before);
        bool moved=walked>0 && Vector2.Distance(hero.Feet,Anchor)>Slip && !Battle.Unseen;
        if(moved){
            Slam=(hero.Feet,0);
            Hit(hero.Feet+new Vector2(0,-12));
            harmed=true;
        }else if(-Time<hold)return;
        lastHold=hold;
        Mind.Note(Habit.Waits,moved?-1:1);
        float tired=moved?0:hold-uneven[0];
        Mind.Result(length,moved?1:-TiredScore*tired);length=null;
        // The breath comes out. All the arms that are left must press.
        spent=(Late?LateOutSeconds:OutSeconds)+TiredSeconds*tired;
        foreach(var arm in Whole6)Settle(arm);
        if(!moved && Reach())return;
        LetGo(spent);
    }
    void LetGo(float seconds)
    {
        Begin(Turn.Out,seconds);
        if(Part==2)foreach(var arm in Whole6)Expose(arm);
        if(Part==3)OpenFace(true);
    }

    // ---- The grasp
    static readonly Vector2[] sides={new(-1,0),new(1,0),new(0,-1),new(0,1)};
    /// <summary>True if this side leads out from between the arms, over ground that a traveller can walk on.</summary>
    bool Leads(Vector2 from,int side)
    {
        for(float far=6;far<=DeepArms.Press+16;far+=6){
            var p=from+sides[side]*far;
            if(!Battle.Clear(p,from) || Vector2.Distance(Battle.Constrain(p),p)>.5f)return false;
        }
        return true;
    }
    /// <summary>He knows where the traveller stood all this time. Now he may reach for that place.</summary>
    bool Reach()
    {
        if(Battle.Unseen || !Enumerable.Range(0,4).Any(i=>Leads(Anchor,i)))return false;
        var pick=Mind.Choose(HeadGrasp);
        if(pick.Pick==0){Mind.Result(pick,0);return false;}
        var gap=Mind.Choose(HeadGap,i=>Leads(Anchor,i));
        int back=gap.Pick^1,across=gap.Pick<2?2:0;
        var arms=Whole6.OrderBy(a=>DeepArms.Roots[a.Index].X).ToArray();
        // The side across from the gap is closed first, in case few arms are left.
        var closed=new[]{back,across,across+1}.Take(arms.Length-1).ToArray();
        // Arms from the west take the places in the west, so they do not cross.
        var falls=closed.Select(i=>sides[i]*GraspStep).Append(default).Select(d=>Visit.FloorPoint(Anchor+d)).OrderBy(p=>p.X).ToArray();
        var corners=closed.Skip(1).Select(i=>Visit.FloorPoint(Anchor+(sides[back]+sides[i])*GraspCorner));
        float warning=GraspWarning*Haste;
        Grip=new(){Falls=falls,Spots=falls.Concat(corners).ToArray(),Arms=arms,Try=pick,Gap=gap,Time=warning,Length=warning};
        foreach(var arm in arms)arm.Pose=Pose.Raised;
        Begin(Turn.Grasp,warning);
        return true;
    }
    void StepGrasp(StreetRun hero,float dt)
    {
        var grip=Grip;
        bool down=grip.Down;
        grip.Time-=dt;
        for(int i=0;i<grip.Arms.Length;i++){
            var arm=grip.Arms[i];
            if(arm.Pose==Pose.Gone)continue;
            arm.Lift=Math.Clamp(Math.Min(grip.Time/.14f,(grip.Length-grip.Time)/.45f),0,1);
            // Down on the traveller's place, a moment of rest, and back to the chest.
            float reach=grip.Down?(DragSeconds+grip.Time)/(DragSeconds-.15f):(grip.Length-grip.Time)/.5f;
            arm.Tip=Vector2.Lerp(DeepArms.Rests[arm.Index],grip.Falls[i],Math.Clamp(reach,0,1));
        }
        if(!grip.Down)return;
        if(!down){
            bool hit=grip.Covers(hero.Feet);
            if(hit){Hit(hero.Feet+new Vector2(0,-12));harmed=true;}
            else spent+=EmptySeconds;
            float off=hero.Feet.X-Anchor.X;
            if(MathF.Abs(off)>8)Mind.Note(Habit.StepSide,off/24);
            Mind.Result(grip.Gap,hit?1:0);
            Mind.Result(grip.Try,hit?1:-EmptyScore);
            foreach(var arm in Whole6)arm.Pose=Pose.Down;
        }
        if(grip.Time>-DragSeconds)return;
        // The chest needs its breath out. He presses, as after every breath, and it is the same chance as always. After a miss it is a better one.
        foreach(var arm in Whole6)Settle(arm);
        Grip=null;
        LetGo(spent);
    }

    // ---- The ink
    void StepPools(StreetRun hero,float dt)
    {
        if(Now==Turn.Ink && left>0 && next<=0 && !Battle.Unseen){
            var lead=Mind.Choose(HeadLead);
            float warning=InkWarning*Haste;
            Pools.Add(new(){Lead=lead,Time=warning,Length=warning,Set=InkSet,Size=left%2==0?44:36,At=InkAt(lead)});
            left--;next=InkGap;
        }
        foreach(var one in Pools){
            bool down=one.Down;
            one.Time-=dt;
            if(one.Time>InkSet)one.At=InkAt(one.Lead);
            if(!one.Down)continue;
            bool hit=!one.Struck && Inked(one,hero.Feet) && one.Time>-InkSeconds;
            if(hit){one.Struck=true;Hit(one.At,2/3f);harmed=true;}
            if(!down){Stepped(one,hero.Feet);Mind.Result(one.Lead,hit?1:0);}
        }
        Pools.RemoveAll(p=>p.Time<-InkSeconds-.35f);
    }
    Vector2 InkAt(FoeMind.Move lead)=>Visit.FloorPoint(Eye+new Vector2(Lead(lead.Pick,InkLead),0));

    // ---- The beak
    void StepBite(StreetRun hero,float dt)
    {
        if(Bite is not {} bite)return;
        bool down=bite.Down;
        bite.Time-=dt;
        if(bite.Time>BeakSet)bite.At=BiteAt(bite.Lead);
        if(!bite.Down)return;
        if(!down){
            bool hit=Bitten(bite,hero.Feet);
            if(hit){Hit(bite.At+new Vector2(0,-16));harmed=true;}
            Stepped(bite,hero.Feet);
            Mind.Result(bite.Lead,hit?1:0);
            Face=bite.At-new Vector2(0,BeakFace);
            OpenFace(true);
        }
        if(bite.Time<-BittenSeconds*(Late?.85f:1)){OpenFace(false);Bite=null;}
    }
    Vector2 BiteAt(FoeMind.Move lead)
    {
        var p=Eye+new Vector2(Lead(lead.Pick,BeakLead),0);
        return new(Math.Clamp(p.X,70,410),Math.Clamp(p.Y,130,Arena.Bottom-30));
    }

    void Finish()
    {
        Close();
        Presses.Clear();Sweeps.Clear();Pools.Clear();Bite=null;Grip=null;left=0;hooked=false;
        foreach(var arm in Whole6)Settle(arm);
        Life=head.Life=.1f;
        turn=pause=length=null;
        // His eyes close. The chest fills, and nothing presses on it any more.
        Begin(Turn.Look,3);
    }
    void End()
    {
        Life=0;
        foreach(var foe in Battle.Foes)foe.Life=0;
        Now=Turn.Quiet;
    }
}
