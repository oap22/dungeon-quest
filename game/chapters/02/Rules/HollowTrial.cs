using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

/// <summary>Old Hollow sews the tear shut with one long root.
/// Part 1: it sews and sweeps. Part 2: its trunk opens and a wooden copy of the traveller steps out. Part 3: the last copy has no mistakes.</summary>
internal sealed class HollowTrial(Visit visit):Trial(visit),IBossFight
{
    // The numbers of the fight. All of them are first numbers: a playtest may change them.
    internal const int StitchLife=4,TrunkLife=10,LastCopyLife=6,CopyLife=3,TreeLife=StitchLife+TrunkLife+LastCopyLife;
    /// <summary>The trunk takes this much while it stands open. Then it snaps shut.</summary>
    const float PerOpening=5;
    const float EarlyWarning=1.4f,LateWarning=1.25f,Follow=.55f,RiseSeconds=.35f,SweepSeconds=.6f,LookSeconds=2.8f;
    internal const float ChipRadius=24,BandHalf=27;
    const int Rounds=3;
    /// <summary>Marked ground follows the traveller at first. For this long before the blow it stands still.</summary>
    const float LoopSet=.55f,StripSet=.8f,ChipSet=.6f;
    /// <summary>The splinters: how flat their ground is, how near the trunk they fall behind the traveller, and how far a step must go to count.</summary>
    const float ChipFlat=.6f,ChipNear=44,ChipStay=6;
    /// <summary>How far a warning has come. From .75 on, where its edge starts to flash, the ground stands still.</summary>
    static float Ripe(float left,float length,float set)=>left>set?.75f*(length-left)/(length-set):.75f+.25f*(1-Math.Max(0,left)/set);
    const float LoopLead=22,StripLead=22,ChipLead=26,CopyLead=20;

    internal enum Turn { Wake, Rest, Sew, Sweep, Carve, Duel, Chips, Shut, Look, Quiet }
    internal Turn Now {get;private set;}
    internal float Time {get;private set;}
    public int Part=>Life>StitchTotal?1:Life>LastCopyLife?2:3;
    const float StitchTotal=TrunkLife+LastCopyLife;
    internal float Life {get;private set;}=TreeLife;
    internal bool Late=>Rank>=2;
    public bool Alive=>Now!=Turn.Quiet;
    internal float Warning=>Late || Part>1?LateWarning:EarlyWarning;

    // What the drawing needs.
    internal static readonly Vector2 Trunk=new(240,84),Door=new(236,88),BranchRest=new(74,62);
    /// <summary>The trunk: 0 shut, 1 open.</summary>
    internal float Open {get;private set;}
    /// <summary>The tear: 0 a dark line, 1 wide enough to fall into.</summary>
    internal float Tear {get;private set;}=.05f;
    internal Vector2 Needle {get;private set;}=HollowSeam.At(.8f);
    internal float Height {get;private set;}=34;
    internal Vector2 Branch {get;private set;}=BranchRest;
    internal float Swing {get;private set;}
    /// <summary>The sweep: all floor between two heights, from wall to wall.</summary>
    internal readonly record struct Strip(float Y,float Half,float Progress){ internal bool Covers(Vector2 p)=>MathF.Abs(p.Y-Y)<Half; }
    internal Strip? Band {get;private set;}
    internal bool Sweeping=>Now==Turn.Sweep && Time<=0;
    internal sealed class Chip { internal Vector2 At,Lead;internal float Time,Length;internal FoeMind.Move Move;internal bool Down=>Time<=0;internal float Progress=>Ripe(Time,Length,ChipSet);
        internal bool Covers(Vector2 p)=>new Vector2(p.X-At.X,(p.Y-At.Y)/ChipFlat).Length()<ChipRadius; }
    internal readonly List<Chip> Chips=new();
    internal WoodenCopy Copy {get;private set;}
    /// <summary>0 to 1 while the copy steps out of the trunk.</summary>
    internal float Shown {get;private set;}=1;
    internal IReadOnlyList<HollowLoop> Loops=>seam.Concat(stray).Select(one=>{
        return new HollowLoop(one.At,one.State,one.State switch{Stitch.Dust=>Ripe(one.Time,one.Length,LoopSet),Stitch.Rise=>1-one.Time/RiseSeconds,Stitch.Stuck=>1-one.Time/one.Length,_=>0},one.Flash);
    }).ToArray();
    /// <summary>Loops away from the seam. A line of dust runs out to them.</summary>
    internal IEnumerable<HollowLoop> Runs=>Loops.Skip(Slots);
    /// <summary>The stitch that can be cut now.</summary>
    internal Vector2? Stuck=>stuck>=0?Slot(stuck):null;

    internal const int Slots=9;
    internal static Vector2 Slot(int i)=>HollowSeam.At((i+.5f)/Slots);
    static bool Caught(Vector2 loop,Vector2 p)=>new Vector2(p.X-loop.X,(p.Y-loop.Y)/.6f).Length()<HollowSeam.Reach;
    sealed class Knot { internal Stitch State=Stitch.Sewn;internal float Time,Length=1,Flash;internal FoeMind.Move Move;internal Vector2 At; }
    readonly Knot[] seam=Enumerable.Range(0,Slots).Select(i=>new Knot{At=Slot(i)}).ToArray();
    /// <summary>The root also comes up under the traveller. Only the last loop of a run goes through the seam.</summary>
    readonly List<Knot> stray=new();
    int left,stuck=-1,last=-1,row,sews,rounds,openings,falling;
    float next,openedAt,ajar;
    /// <summary>The copy without mistakes is out. Its life is the life of the tree.</summary>
    bool final;
    bool struck,harmed,dueled;
    Foe tree,wood,stitch;
    FoeMind.Move turn,strip,aim;
    readonly BlowBook deeds=new();

    // ---- The drawn thread
    /// <summary>After a run of loops that all missed, the tree may pull its thread tight. The root lies under the floor from the hole of the last loop, below the
    /// traveller who stepped away from it, to the wall. A second line crosses the first one
    /// under the feet, so the two make a cross-stitch. Both snap up at once, and the four corners between them are safe. The last stitch goes tight with them, and then it can be cut.</summary>
    internal sealed class Thread
    {
        internal Vector2 From,To,West,East;internal float Time,Length;internal FoeMind.Move Draw,Cross;
        internal bool Up=>Time<=0;
        internal float Progress=>Ripe(Time,Length,ThreadSet);
        internal bool Covers(Vector2 p)=>Near(p,From,To) || Near(p,West,East);
        static bool Near(Vector2 p,Vector2 a,Vector2 b)
        {
            var way=b-a;
            float along=Math.Clamp(Vector2.Dot(p-a,way)/Math.Max(1,way.LengthSquared()),0,1);
            return Vector2.Distance(p,a+way*along)<ThreadHalf;
        }
    }
    /// <summary>Half as wide as each line, and how far beside the feet the first one can lie. The feet are always covered, but one way out is shorter.</summary>
    internal const float ThreadHalf=14,ThreadLead=9;
    internal const float ThreadSet=.6f,ThreadUp=.4f;
    /// <summary>A thread that catches nobody hangs slack for a moment, and the last stitch can be cut for this much longer.</summary>
    internal const float ThreadSlack=.7f;
    internal Thread Drawn {get;private set;}
    /// <summary>The hole of the last loop that missed in this run.</summary>
    Vector2? hole;
    /// <summary>For the checks: the loop that came up last in this run, or the first one that hit, until the last stitch is stuck.</summary>
    internal object Risen {get;private set;}
    /// <summary>For the checks: how many stitches were cut in this fight.</summary>
    internal int Cuts {get;private set;}

    // ---- The mind
    internal const int HeadTurn=0,HeadLoop=1,HeadSweep=2,HeadChip=3,HeadCopy=4,HeadDraw=5,HeadCross=6;
    /// <summary>Turn: sew, sweep or drop splinters. Loop, Sweep and Copy aim at the feet, a step one way, or a step the other way.
    /// Splinters: on the way to the open trunk, or a step to the west or the east. A shield turns nearly all that fall at the feet, so that is no choice.
    /// Draw: after a run of loops that missed, let the stitch go or pull the thread tight. Cross: the first line lies under the middle of the feet, or more to the north or the south.</summary>
    internal static readonly MindPlan Plan=new("Old Hollow","old-hollow",12,("Turn",3),("Loop",3),("Sweep",3),("Splinters",3),("Copy",3),("Draw",2),("Cross",3));
    public FoeMind Mind {get;private set;}
    float[] Look()
    {
        var hero=World.Hero;
        var feet=hero.Feet;
        float angle=hero.Walks*MathF.PI/4;
        var copy=Copy is {Wood.Life:>0} c?c.Body.Feet-feet:default;
        return new[]{(feet.X-240)/200,(feet.Y-170)/90,hero.Hearts/hero.MaxHearts*2-1,Part-2,Late?1:-1,Vector2.Distance(feet,Trunk)/100-1,
            hero.Moving?MathF.Cos(angle):0,hero.Moving?MathF.Sin(angle):0,Math.Clamp(copy.X/100,-1,1),Math.Clamp(copy.Y/100,-1,1),Copy==null?-1:Copy.Blow-1,hero.GuardHeld?1:-1};
    }

    // ---- What a simulated player reads
    public Vector2? Target=>Stuck ?? (Copy?.Open==true?Copy.Body.Feet:TrunkOpen?Door:null);
    public Vector2 Post=>new(240,172);
    public IEnumerable<Threat> Threats()
    {
        foreach(var one in seam.Concat(stray))if(one.State==Stitch.Dust){var at=one.At;yield return new(one,p=>Caught(at,p),one.Time);}
        if(Band is {} band && !struck)yield return new(strip,band.Covers,Math.Max(0,Time));
        if(Drawn is {Up:false} line)yield return new(line,line.Covers,line.Time);
        foreach(var chip in Chips)if(!chip.Down)yield return new(chip,chip.Covers,chip.Time,true);
        if(Copy?.Threat is {} arc)yield return new(aim,arc.Covers,Copy.Left);
    }

    // ---- The floor
    /// <summary>The trunk is solid and nobody gets behind it.</summary>
    internal static Vector2 Floor(Vector2 p)
    {
        p=Visit.FloorPoint(new(p.X,Math.Max(p.Y,82)));
        var size=new Vector2(44,16);
        var d=(p-Trunk)/size;
        if(d.LengthSquared()>=1)return p;
        if(d.Y<.05f)d.Y=.05f;
        p=Trunk+Vector2.Normalize(d)*1.002f*size;
        return new(p.X,Math.Max(p.Y,82));
    }

    internal override void Start(bool cleared)
    {
        Battle.Boundary=Floor;
        if(cleared){Life=0;Now=Turn.Quiet;Tear=.75f;foreach(var one in seam)one.State=Stitch.Cut;return;}
        tree=new(){Enemy=Door,Life=TreeLife,Below=true};
        wood=new(){Enemy=Door};
        stitch=new(){Enemy=Slot(4)};
        Battle.Foes=new[]{tree,wood,stitch};
        Battle.LifeFloor=f=>f==tree?Math.Max(LastCopyLife,openedAt-PerOpening):f==wood?Copy?.LifeFloor ?? 0:0;
        // A mark only while a blow would land: the open trunk, the copy that is out, or the stuck stitch.
        Battle.Markable=f=>f==tree?TrunkOpen:f==wood?Copy!=null && Shown>=1:stuck>=0;
        Mind=new(World,Plan,Look);
        deeds.Landed=deed=>{
            Mind.Note(Habit.Stands,World.Hero.Moving?-1:1);
            Mind.Note(Habit.Swings,deed.Gap<.75f?1:-1);
        };
        Begin(Turn.Wake,1.1f);
    }
    /// <summary>For checks and playtests: start later in the fight.</summary>
    internal override string[] Parts=>parts;
    static readonly string[] parts={"Part 1: he sews","Part 2: the trunk opens","Part 3: the last copy"};
    internal override void SkipTo(int part)=>Skip(part+1);
    public void Skip(int part)
    {
        if(part<2)return;
        tree.Life=Life=part==2?StitchTotal:LastCopyLife;
        for(int i=0;i<StitchLife;i++)seam[i*2+1].State=Stitch.Cut;
        Carve();
    }
    internal override bool SignatureAllowed(Foe foe)=>foe==tree?TrunkOpen:foe==wood?Copy?.Open==true:foe==stitch && stuck>=0;
    internal bool TrunkOpen=>!final && Open>.6f && Now is Turn.Duel or Turn.Chips && !Spent;
    bool Spent=>tree.Life<=Math.Max(LastCopyLife,openedAt-PerOpening);

    /// <summary>Where it thinks the traveller is.</summary>
    Vector2 Eye=>Battle.Seen(World.Hero.Feet);
    void Begin(Turn what,float seconds){Now=what;Time=seconds;}

    internal override void Tick(StreetRun hero,Inventory gear,float dt)
    {
        Tear+=Math.Clamp((Now==Turn.Quiet?.75f:.05f+.5f*(1-Life/TreeLife))-Tear,-dt*.2f,dt*.2f);
        if(Now==Turn.Quiet){Open=Math.Max(0,Open-dt);return;}
        // Something other than the blade may end the tree. Then the whole fight stops.
        if(tree.Life<=0){
            if(Now!=Turn.Look)Finish();
            End();
            return;
        }
        if(dt<=0){Blades(hero,gear);return;}
        Time-=dt;
        foreach(var one in seam)one.Flash=Math.Max(0,one.Flash-dt);
        tree.Flash=Math.Max(0,tree.Flash-dt);
        // A blow pushes a body to free ground. These two are rooted.
        tree.Enemy=Door;
        tree.Recoil=stitch.Recoil=default;
        if(Now==Turn.Look){
            Settle(dt);
            if(Time>0)return;
            End();
            return;
        }
        Blades(hero,gear);
        deeds.Watch(hero,gear,Battle.Foes,dt);
        Copy?.Step(Eye,dt,Blow,Now is Turn.Duel?null:Perch);
        if(final){
            Life=tree.Life=wood.Life;
            if(Life<=0){Finish();return;}
        }
        StepSeam(hero,dt);
        StepChips(hero,dt);
        Settle(dt);
        switch(Now){
            case Turn.Wake or Turn.Rest:
                if(Time<=0)Choose();
                break;
            case Turn.Sew:
                if(left>0 || stuck>=0 || stray.Count>0 || seam.Any(k=>k.State is Stitch.Dust or Stitch.Rise))break;
                EndTurn();
                break;
            case Turn.Sweep:
                Sweep(hero,dt);
                break;
            case Turn.Chips:
                if(falling>0 || Chips.Any(c=>!c.Down))break;
                if(final)EndTurn();else Duel();
                break;
            case Turn.Carve:
                Shown=Math.Clamp(1-Time/.9f,0,1);
                if(Time<=0){Shown=1;rounds=0;Duel();}
                break;
            case Turn.Duel:
                Fight(dt);
                break;
            case Turn.Shut:
                if(Time<=0)Begin(Turn.Rest,.5f);
                break;
        }
    }
    /// <summary>Where the copy waits while the tree attacks: beside the door, on the side where the traveller is not.</summary>
    Vector2 Perch
    {
        get{
            // It changes sides only when the traveller is clearly on the other one.
            float side=World.Hero.Feet.X-240;
            if(perch==0 || MathF.Abs(side)>24)perch=side<0?1:-1;
            return new(240+56*perch,124);
        }
    }
    int perch;

    // ---- The traveller's blade
    void Blades(StreetRun hero,Inventory gear)
    {
        if(TrunkOpen)Strike(tree);
        if(Copy?.Open==true)Strike(Copy.Wood);
        else if(Copy is {Wood:{Life:>0,HitThisSwing:false}} solid && hero.Hits(solid.Body.Feet-hero.Feet,gear))solid.Turn();
        if(stuck>=0)Strike(stitch);
        // Poison and thorns can do it too, so look at the life and not at the blow.
        if(stuck>=0 && stitch.Life<=0)Cut();
        if(!final)Life=tree.Life;
        if(!final && Spent && Now is Turn.Duel or Turn.Chips)Shut(true);
    }
    void Cut()
    {
        var one=seam[stuck];
        one.State=Stitch.Cut;one.Flash=.16f;
        stuck=-1;Cuts++;
        if(final){Copy.Knock(1.7f);return;}
        bool first=Part==1;
        // Only blows inside the trunk lead to the last part.
        Life=tree.Life=Math.Min(Life,Math.Max(LastCopyLife+1,Life-1));
        tree.Flash=.16f;
        // The last stitch of part 1 opens the trunk at once.
        if(first && Part==2)sews=2;
    }

    // ---- What comes next
    static readonly string[] turns={"Loops","Sweep","Splinters"};
    void Choose()
    {
        // Nobody is there to attack.
        if(Battle.Unseen)return;
        struck=harmed=false;
        bool copies=!Battle.Banned("Copy");
        if(copies && (Part==2 && sews>=2 || Part==3 && !final)){Carve();return;}
        // In the last part the copy and the tree take turns.
        if(copies && final && !dueled){dueled=true;Duel();return;}
        dueled=false;
        // Sewing comes twice in a row at most, and the other two never do.
        bool Free(int pick)=>(pick<2 || final) && !Battle.Banned(turns[pick]);
        bool Fresh(int pick)=>Free(pick) && (pick!=last || pick==0 && row<2);
        // With one of them forbidden, it may have to repeat itself.
        turn=Mind.Choose(HeadTurn,Enumerable.Range(0,3).Any(Fresh)?Fresh:Free);
        Battle.Used(turns[turn.Pick]);
        row=turn.Pick==last?row+1:1;
        last=turn.Pick;
        if(turn.Pick==0){sews++;left=Part==1?2:3;if(Late)left++;next=0;hole=null;Risen=null;Begin(Turn.Sew,0);}
        else if(turn.Pick==1){
            strip=Mind.Choose(HeadSweep);
            Band=new(StripAt(Eye.Y),BandHalf,0);
            Begin(Turn.Sweep,Warning);
        }else Rain();
    }
    float StripAt(float feet)=>Math.Clamp(feet+(strip.Pick==0?0:strip.Pick==1?-StripLead:StripLead),112,Arena.Bottom-BandHalf);
    void EndTurn()
    {
        Mind.Result(turn,harmed?1:0);
        turn=null;
        Begin(Turn.Rest,Part==1?.8f:.55f);
    }

    // ---- Sewing
    void StepSeam(StreetRun hero,float dt)
    {
        StepThread(hero,dt);
        next-=dt;
        if(Now==Turn.Sew && left>0 && next<=0 && !Battle.Unseen){
            left--;next=Follow;
            Knot one;
            if(left>0)stray.Add(one=new(){Move=Mind.Choose(HeadLoop)});
            else{
                // The last loop goes through the seam, near the traveller, and gets stuck there.
                one=seam[Enumerable.Range(0,Slots).MinBy(i=>MathF.Abs(Slot(i).X-Eye.X))];
                one.Move=null;
            }
            one.State=Stitch.Dust;one.Time=one.Length=Warning;
            if(one.Move!=null)one.At=LoopAt(one.Move,Eye);
        }
        foreach(var one in seam.Concat(stray).ToArray()){
            if(one.State is Stitch.Sewn or Stitch.Cut)continue;
            one.Time-=dt;
            if(one.State==Stitch.Dust && one.Move!=null && one.Time>LoopSet)one.At=LoopAt(one.Move,Eye);
            if(one.Time>0)continue;
            switch(one.State){
                case Stitch.Dust:
                    bool hit=Caught(one.At,hero.Feet);
                    if(!harmed || Risen==null)Risen=new();
                    if(hit){Hit(one.At);harmed=true;}
                    else if(stray.Contains(one))hole=one.At;
                    if(one.Move is {} move){
                        float side=hero.Feet.X-one.At.X+(move.Pick==0?0:move.Pick==1?-LoopLead:LoopLead);
                        if(MathF.Abs(side)>8)Mind.Note(Habit.StepSide,side/24);
                        Mind.Note(Habit.Distance,Vector2.Distance(move.From,Trunk)/80-1);
                        Mind.Result(move,hit?1:0);
                        one.Move=null;
                    }
                    one.State=Stitch.Rise;one.Time=RiseSeconds;
                    break;
                case Stitch.Rise:
                    // A loop away from the seam slips back under the floor.
                    if(stray.Remove(one))break;
                    // While the thread is drawn, the last loop stands and waits.
                    if(Drawn==null && !harmed && hole is {} from)Draw(from);
                    if(Drawn is {Time:>-ThreadUp}){one.Time=0;break;}
                    one.State=Stitch.Stuck;one.Time=one.Length=(Part==1 && !Late?2.7f:2.2f)+(Drawn!=null && !harmed?ThreadSlack:0);
                    Drawn=null;hole=null;Risen=null;
                    stuck=Array.IndexOf(seam,one);
                    stitch.Life=1;stitch.Poison=0;stitch.Enemy=one.At;stitch.HitThisSwing=false;
                    break;
                case Stitch.Stuck:
                    one.State=Stitch.Sewn;stuck=-1;stitch.Life=0;
                    break;
            }
        }
    }
    // ---- The drawn thread
    void Draw(Vector2 from)
    {
        // Once for each run.
        hole=null;
        if(Battle.Unseen || Battle.Banned("Thread"))return;
        var draw=Mind.Choose(HeadDraw);
        if(draw.Pick==0){Mind.Result(draw,0);return;}
        Battle.Used("Thread");
        Drawn=new(){From=from,Time=Warning,Length=Warning,Draw=draw,Cross=Mind.Choose(HeadCross)};
        Lay(Drawn,Eye);
    }
    /// <summary>One line from the hole through the feet, or close beside them, and one across it. Both go as far as the floor.</summary>
    static void Lay(Thread one,Vector2 feet)
    {
        var way=feet-one.From;
        // Whoever stands on the hole has no side. Then the line keeps the way it had.
        if(way.Length()<6)way=one.To!=default?one.To-one.From:new(one.From.X<240?1:-1,0);
        way=Vector2.Normalize(way);
        var beside=new Vector2(-way.Y,way.X);
        // Beside the line means north of it for the second answer and south of it for the third. For a line that runs north, that is west and east.
        if(beside.Y<0 || beside.Y==0 && beside.X<0)beside=-beside;
        var aim=feet+beside*(one.Cross.Pick==0?0:one.Cross.Pick==1?-ThreadLead:ThreadLead);
        if(Vector2.Distance(aim,one.From)>12)way=Vector2.Normalize(aim-one.From);
        beside=new(-way.Y,way.X);
        // East is the end on the right hand of the picture.
        if(beside.X<0 || beside.X==0 && beside.Y<0)beside=-beside;
        (one.To,one.East,one.West)=(End(aim,way),End(aim,beside),End(aim,-beside));
        static Vector2 End(Vector2 at,Vector2 way)
        {
            for(float far=0;far<460;far+=4){var p=at+way*far;if(Vector2.DistanceSquared(Floor(p),p)>1)return p;}
            return at+way*460;
        }
    }
    void StepThread(StreetRun hero,float dt)
    {
        if(Drawn is not {} one)return;
        bool up=one.Up;
        one.Time-=dt;
        if(one.Time>ThreadSet)Lay(one,Eye);
        if(up || !one.Up)return;
        bool hit=one.Covers(hero.Feet);
        if(hit){Hit(one.From);harmed=true;}
        Mind.Result(one.Cross,hit?1:0);
        Mind.Result(one.Draw,hit?1:0);
    }
    static Vector2 LoopAt(FoeMind.Move move,Vector2 feet)=>Floor(feet+new Vector2(move.Pick==0?0:move.Pick==1?-LoopLead:LoopLead,0));

    // ---- The branch
    void Sweep(StreetRun hero,float dt)
    {
        var band=Band.Value;
        if(Time>0){Band=new(Time>StripSet?StripAt(Eye.Y):band.Y,BandHalf,Ripe(Time,Warning,StripSet));return;}
        float x=-10+500*Math.Clamp(-Time/SweepSeconds,0,1);
        Branch=new(x,band.Y);
        if(!struck && MathF.Abs(hero.Feet.X-x)<14){
            struck=true;
            if(band.Covers(hero.Feet)){Hit(new(x-30,hero.Feet.Y));harmed=true;}
        }
        if(Time>-SweepSeconds)return;
        Mind.Note(Habit.Home,(strip.From.X-240)/100);
        Mind.Result(strip,harmed?1:0);
        strip=null;Band=null;
        EndTurn();
    }

    // ---- The copy
    void Carve()
    {
        sews=0;openings++;
        openedAt=tree.Life;
        Shown=0;
        final=Part==3;
        ajar=1.8f;
        int mistakes=final?0:openings==1?2:1;
        Copy=new(wood,World.Gear,Floor,Door+new Vector2(2,24),final?LastCopyLife:CopyLife,mistakes);
        Begin(Turn.Carve,1.5f);
    }
    void Duel()
    {
        if(Battle.Banned("Copy")){if(final)Begin(Turn.Rest,.25f);else Shut(false);return;}
        Battle.Used("Copy");
        Copy.Begin(deeds.Last(World.Gear));
        harmed=false;
        Aim();
        Begin(Turn.Duel,0);
    }
    void Aim()
    {
        aim=Mind.Choose(HeadCopy);
        Copy.Lead=aim.Pick==0?0:aim.Pick==1?-CopyLead:CopyLead;
    }
    void Blow(WoodenCopy.Arc arc)
    {
        bool hit=arc.Covers(World.Hero.Feet);
        // A lighter blow than the tree's own, because there are three of them.
        if(hit){Hit(arc.At,2/3f);harmed=true;}
        float side=World.Hero.Feet.X-aim.From.X;
        if(MathF.Abs(side)>10)Mind.Note(Habit.DodgeSide,side/24);
        Mind.Note(Habit.Waits,hit?0:World.Hero.SwingTime>0?-1:1);
        Mind.Result(aim,hit?1:0,guarded:Battle.Blocked && hit);
        aim=null;
        if(Copy.Busy)Aim();
    }
    void Fight(float dt)
    {
        if(Copy.Busy)return;
        if(Copy.Wood.Life<=0){
            // Without its guard, the trunk stays open for a moment.
            ajar-=dt;
            if(ajar<=0)Shut(false);
            return;
        }
        if(Copy.Bare>0)return;
        if(final)Begin(Turn.Rest,.25f);
        else if(++rounds>=Rounds)Shut(false);
        else if(Battle.Banned("Splinters"))Duel();
        else{Battle.Used("Splinters");Rain();}
    }
    /// <summary>The trunk closes and the copy falls apart.</summary>
    void Shut(bool hurt)
    {
        Copy?.Stop();
        wood.Life=0;Copy=null;aim=null;
        Chips.RemoveAll(c=>!c.Down);falling=0;
        if(hurt)tree.Flash=.16f;
        openedAt=0;
        Begin(Turn.Shut,1.1f);
    }

    // ---- Splinters
    /// <summary>How far from the feet it falls: a step to the west, a step to the east, or on the way to the open trunk. Whoever is already there gets it behind them.
    /// None of these falls on someone who stays where they are. Without a move it falls at the feet.</summary>
    static Vector2 ChipBeside(FoeMind.Move move,Vector2 feet)
    {
        if(move==null)return default;
        if(move.Pick>0)return new(move.Pick==1?-ChipLead:ChipLead,0);
        // The marked ground is flatter than it is wide.
        var way=Door-feet;way.Y/=ChipFlat;
        way=way.Length()<1?Vector2.UnitY:Vector2.Normalize(way);
        if(Vector2.Distance(feet,Door)<ChipNear)way=-way;
        return new Vector2(way.X,way.Y*ChipFlat)*ChipLead;
    }
    /// <summary>Where the traveller stood when the last splinters came loose, and how far they went from there since.</summary>
    Vector2 rained;
    float strayed;
    void Rain(){falling=2;next=0;Begin(Turn.Chips,0);}
    void StepChips(StreetRun hero,float dt)
    {
        strayed=Math.Max(strayed,Vector2.Distance(hero.Feet,rained));
        if(Now==Turn.Chips && falling>0 && next<=0 && !Battle.Unseen){
            // Whoever stands still while the first splinters fall gets the next ones at the feet. That is a rule and not a choice, so it teaches him nothing.
            var move=falling==1 && strayed<ChipStay?null:Mind.Choose(HeadChip);
            var beside=ChipBeside(move,Eye);
            Chips.Add(new(){At=Floor(Eye+beside),Lead=beside,Time=Warning,Length=Warning,Move=move});
            rained=hero.Feet;strayed=0;falling--;next=.6f;
        }
        foreach(var chip in Chips){
            bool before=chip.Down;
            chip.Time-=dt;
            if(chip.Time>ChipSet)chip.At=Floor(Eye+chip.Lead);
            if(before || !chip.Down)continue;
            bool hit=chip.Covers(hero.Feet),turned=hit && hero.Guarding(World.Gear);
            // A raised shield throws the splinters at the copy.
            if(turned)Copy?.Knock(1.6f);
            else if(hit){Hit(chip.At+new Vector2(0,-20),2/3f);harmed=true;}
            Mind.Note(Habit.Guards,hero.GuardHeld?1:-1);
            Mind.Result(chip.Move,turned?-2:hit?1:0,guarded:turned);
            chip.Move=null;
        }
        Chips.RemoveAll(c=>c.Time<-.7f);
    }

    void End()
    {
        Life=tree.Life=wood.Life=stitch.Life=0;
        foreach(var one in seam)one.State=Stitch.Cut;
        Drawn=null;
        Now=Turn.Quiet;
    }
    void Finish()
    {
        Life=.4f;tree.Life=.4f;
        Copy?.Stop();
        wood.Life=0;stitch.Life=0;stuck=-1;left=0;
        Chips.Clear();Band=null;aim=null;
        stray.Clear();Drawn=null;Risen=null;
        foreach(var one in seam)if(one.State!=Stitch.Cut)one.State=Stitch.Sewn;
        // The tree stops its work to look at what is left of the copy.
        Begin(Turn.Look,LookSeconds);
    }
    /// <summary>Moves the root, the branch and the trunk to where they work.</summary>
    void Settle(float dt)
    {
        bool open=Now is Turn.Carve || !final && Now is Turn.Duel or Turn.Chips;
        Open=Math.Clamp(Open+(open?dt*2.2f:-dt*3),0,1);
        var due=stuck>=0?seam[stuck]:seam.Concat(stray).Where(k=>k.State is Stitch.Dust or Stitch.Rise).MinBy(k=>k.Time+(k.State==Stitch.Rise?-1:0));
        // While it pulls, the needle leans on the last loop.
        var goal=due?.At ?? HollowSeam.At(.8f);
        float high=due==null?34:due.State==Stitch.Stuck?-6:due.State==Stitch.Rise?6:10+30*Math.Clamp(due.Time/.6f,0,1);
        var way=goal-Needle;
        Needle=way.Length()<=dt*420?goal:Needle+Vector2.Normalize(way)*dt*420;
        Height+=Math.Clamp(high-Height,-dt*170,dt*170);
        if(Sweeping){Swing=1;return;}
        float bend=Now==Turn.Sweep?-Math.Clamp(1.6f*(Band?.Progress ?? 0),0,1):0;
        Swing+=Math.Clamp(bend-Swing,-dt*4,dt*4);
        var rest=Now==Turn.Sweep?new Vector2(44,Band.Value.Y):BranchRest;
        Branch=Vector2.Distance(Branch,rest)<=dt*300?rest:Branch+Vector2.Normalize(rest-Branch)*dt*300;
    }
}
