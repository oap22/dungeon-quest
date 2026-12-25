using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

/// <summary>Auren. Each great attack costs him a memory, and a picture of it burns. What has burned he can never do again.
/// Part 1: he pays. Part 2: the castle turns, and a wall becomes the floor. Part 3: younger kings step out of the last frames.</summary>
internal sealed class MemoryTrial(Visit visit):Trial(visit),IBossFight
{
    // The numbers of the fight. All of them are first numbers: a playtest may change them.
    const float FirstLife=16,SecondLife=16,ThirdLife=13,Whole=FirstLife+SecondLife+ThirdLife,YoungLife=5;
    static readonly float[] floors={0,SecondLife+ThirdLife,ThirdLife,0};
    const float BlowWarn=1.65f,BeamWarn=1.3f,ChairWarn=1.3f,TurnWarn=2,YoungWarn=1.35f;
    /// <summary>Marked ground follows the traveller at first. For this long before the blow it stands still.</summary>
    const float BlowSet=1.05f,BeamSet=.75f,YoungSet=.85f;
    /// <summary>Two younger kings never strike closer together than this.</summary>
    internal const float Apart=1;
    const float BeamApart=.85f;
    /// <summary>The light that he takes back. Its warning is longer than that of the first one, and it always ends in an opening.
    /// That opening is an extra one, so it lets fewer wounds through than the others.</summary>
    internal const float BackWarn=1.5f,BackSet=.85f,BackWait=.35f,StrokeApart=1,LostSeconds=3,LostWounds=3;
    /// <summary>How far the light swings, in radians. The first stroke ends past the traveller, so the short way out is back over the old line.
    /// Who already ran farther than LongestWay from that line gets a short way out ahead of the light. Lengths are in room pixels.</summary>
    internal const float LeastSwing=.42f,MostSwing=1.25f,OtherSwing=1.2f,FarPast=60,NearPast=36,LongestWay=50;
    const float HoldStep=.3f,StepLead=24;
    internal const float PaySeconds=2.8f,SeekSeconds=3,TurnSeconds=1.8f,ClingSeconds=4.2f,ForgetSeconds=3.8f,StepSeconds=1.7f,CalmTime=3,MeadowSeconds=12;
    internal const float CrashWide=34,StepWide=12,FallWide=40,Flat=.74f;
    const float Glide=165;
    /// <summary>After so much harm in one opening he pulls his robe shut. A fast weapon needs as many openings as a slow one.</summary>
    const float MostWounds=6;
    /// <summary>What a full opening costs him when he judges an attack, in blows that hit. Without it he only counts blows, and he gives his life away for them.</summary>
    const float OpeningCost=.15f;
    /// <summary>How often the room turns after one attack instead of two, in his second part. 0 is off: then the turn is nearly always the third attack,
    /// and a player can count to it. QUEST_EARLY=33 turns early in 33 of 100. It waits for a playtest.</summary>
    internal static float EarlyTurn=int.TryParse(Environment.GetEnvironmentVariable("QUEST_EARLY"),out int early)?Math.Clamp(early,0,100)/100f:0;
    /// <summary>How many times he turned the room after one attack, and after two.</summary>
    internal int TurnedSoon {get;private set;}
    internal int TurnedLate {get;private set;}

    internal enum Turn { Stranger, Wake, Rest, Go, Pay, Seek, Strike, Tip, Turning, Cling, Meadow, Ages, Forget, Child, Quiet }
    internal Turn Now {get;private set;}
    /// <summary>Seconds until the end of this turn, and how long it takes.</summary>
    internal float Time {get;private set;}
    internal float Length {get;private set;}=1;
    internal float Progress=>Math.Clamp(1-Time/Math.Max(.01f,Length),0,1);
    public int Part {get;private set;}=1;
    internal float LifeLeft=>flesh.Life/Whole;
    public bool Alive=>Now!=Turn.Quiet;
    /// <summary>He fell a moment ago, and not on an earlier visit.</summary>
    internal bool Ended {get;private set;}

    // ---- The pictures
    internal static readonly Memory[] Wall={Memory.Mother,Memory.Blow,Memory.Armour,Memory.Turn,Memory.Turn,Memory.Red,Memory.Blow,Memory.Child};
    /// <summary>How far each picture has burned. At 1 it is white, and he does not know what was on it.</summary>
    internal readonly float[] Burn=new float[Wall.Length];
    /// <summary>The picture that he looks at, or -1.</summary>
    internal int Picture {get;private set;}=-1;
    /// <summary>The floor that they stand on: 0 as it was built, 1 a side wall, 2 the ceiling.</summary>
    internal int Floor {get;private set;}

    internal enum What { Blow, Beam, Chair, Crash, Step, Fall, Back }
    /// <summary>One blow with its marked ground.</summary>
    internal sealed class Mark
    {
        internal What Kind;
        internal Vector2 At,Way;
        internal float Long,Time,Length,Set;
        /// <summary>The younger king who strikes, or -1.</summary>
        internal int By=-1;
        internal FoeMind.Move Aim,First,Hold;
        /// <summary>His choice to take a missed light back. Only the last stroke carries it, and nothing follows on that one.</summary>
        internal FoeMind.Move Again;
        /// <summary>For the light that swings: from Way to this angle. Above 0 it turns clockwise on the screen.</summary>
        internal float Swing;
        /// <summary>The light has swung once, and this is the way back, over the other side of the old line.</summary>
        internal Mark Before;
        internal bool Hit;
        internal bool Shown=>Time<=Length;
        internal bool Down=>Time<=0;
        internal float Progress=>Time>Set?.75f*(Length-Time)/Math.Max(.01f,Length-Set):.75f+.25f*(1-Math.Max(0,Time)/Math.Max(.01f,Set));
        internal bool Covers(Vector2 p)
        {
            var d=p-At;
            bool Round(float r)=>new Vector2(d.X,d.Y/Flat).Length()<r;
            switch(Kind){
                case What.Blow:return Round(MemoryRoom.Blow);
                case What.Chair:return Round(MemoryRoom.Chair);
                case What.Fall:return Round(FallWide);
                case What.Beam:return MemoryRoom.InBeam(p,At,Way);
                case What.Crash:return p.X>Arena.Right-CrashWide;
                case What.Back:
                    float turned=Bearing(Way,d)*MathF.Sign(Swing);
                    return turned>=0 && turned<=MathF.Abs(Swing);
                default:
                    float along=Vector2.Dot(d,Way);
                    return along>-8 && along<Long+10 && MathF.Abs(d.X*Way.Y-d.Y*Way.X)<StepWide;
            }
        }
    }
    internal readonly List<Mark> Marks=new();

    // ---- The younger kings
    internal sealed class Age
    {
        internal string Name;
        internal int Picture,Side=-1;
        internal Vector2 At,Out;
        internal Foe Body;
        /// <summary>0 is paint, and 1 stands on the floor.</summary>
        internal float Step;
        internal float Rest,Fallen;
        internal bool Moving,Gone;
        internal bool Alive=>Body.Life>0;
    }
    internal readonly Age[] Ages={
        new(){Name="Auren Bright",Picture=2,Out=new(110,128),Side=1},
        new(){Name="Auren Red",Picture=5,Out=new(376,128)}};
    internal const int Bright=0,Red=1;
    bool Young=>Array.Exists(Ages,a=>a.Alive);
    /// <summary>The youngest one. It does not fight, and nothing can hurt it.</summary>
    internal float ChildStep {get;private set;}
    internal static readonly Vector2 ChildAt=new(424,204);

    // ---- What the drawing needs
    internal Vector2 At {get;private set;}=new(240,102);
    internal int Side {get;private set;}=-1;
    internal bool Moving {get;private set;}
    internal bool Open=>!flesh.Below;
    internal bool Hurt=>flesh.Flash>0;
    /// <summary>He has taken all the wounds that this opening lets through.</summary>
    internal bool Spent=>flesh.Life<=limit;
    /// <summary>Where his hand is when the light comes out of it.</summary>
    internal Vector2 Hand=>At+new Vector2(44*Side,-34);
    /// <summary>Seconds that he still stands and thinks. He got something back.</summary>
    internal float Calm {get;private set;}
    internal static readonly Vector2 Drawing=new(286,166);
    static readonly Vector2 Seat=new(238,142);

    readonly Foe flesh=new(){Below=true};
    int last=-1,row;
    float since=2,limit,beat,lowSide;
    /// <summary>Blows that hit in this attack, and his life when it began.</summary>
    int struck;float whole;
    bool harmed,swinging,paidLast;
    Vector2 goal,stood;Turn then;float thenTime;
    FoeMind.Move turn,pause,place;
    readonly BlowBook blows=new();
    readonly HashSet<string> returned=new();
    uint dice=2463534242;
    /// <summary>A roll that also depends on where the traveller stands. The other rolls are the same in every fight after the same number of deaths, and somebody could learn those.</summary>
    float Unseen()
    {
        foreach(float where in new[]{Eye.X,Eye.Y})dice=(dice^(uint)BitConverter.SingleToInt32Bits(where))*16777619;
        if(dice==0)dice=1;
        Roll();
        return Roll();
    }
    float Roll(){dice^=dice<<13;dice^=dice>>17;dice^=dice<<5;return dice/(float)uint.MaxValue;}

    // ---- The mind
    internal const int HeadTurn=0,HeadLead=1,HeadPlace=2,HeadFirst=3,HeadPause=4,HeadHold=5,HeadAgain=6;
    /// <summary>Turn: all four, of which each part allows some. Lead: at the feet, or a step to one side or the other.
    /// Place: chairs fall round the traveller, between the two of them, or where the traveller is going.
    /// First: which of the younger kings strikes first. Pause: how long he waits. Hold: how long a blow hangs over ground that no longer moves.
    /// Again: when the last light of an attack misses, he lets it go, or he takes it back. Then it swings to where the traveller went, once, or there and back.</summary>
    internal static readonly MindPlan Plan=new("Auren","auren",12,("Turn",4),("Lead",3),("Place",3),("First",2),("Pause",3),("Hold",3),("Again",3));
    static readonly string[] turns={"Great Blow","Hand of Light","Falling Chairs","The Turn"};
    static readonly int[][] offers={new[]{0,1},new[]{1,2,3},new[]{0,1}};
    public FoeMind Mind {get;private set;}
    float[] Look()
    {
        var hero=World.Hero;
        var feet=hero.Feet;
        float angle=hero.Walks*MathF.PI/4;
        return new[]{(feet.X-240)/240,(feet.Y-160)/110,hero.Hearts/hero.MaxHearts*2-1,Part-2,Burn.Count(b=>b>=1)/4f-1,Math.Clamp(Vector2.Distance(feet,At)/110-1,-1,1),
            hero.Moving?MathF.Cos(angle):0,hero.Moving?MathF.Sin(angle):0,Math.Clamp(since,0,4)/2-1,last/1.5f-1,
            // What this traveller does when they are nearly beaten.
            hero.Hearts<=3?1:-1,Math.Clamp(lowSide,-1,1)};
    }

    // ---- What a simulated player reads
    public Vector2? Target=>Open?flesh.Enemy:Now==Turn.Ages?Ages.Where(a=>a.Alive).Select(a=>(Vector2?)a.At).MinBy(p=>Vector2.Distance(p.Value,World.Hero.Feet)):null;
    public Vector2 Post=>Now==Turn.Meadow?Drawing:Now==Turn.Go && then is Turn.Pay or Turn.Seek?goal+new Vector2(0,34):new(240,186);
    public IEnumerable<Threat> Threats()
    {
        foreach(var one in Marks)if(one.Shown && !one.Down)yield return new(one,one.Covers,one.Time);
    }

    // ---- Talking, the drawing, and the memories that somebody gives back
    string Keepsake=>Now is Turn.Stranger or Turn.Meadow or Turn.Turning or Turn.Tip or Turn.Quiet || Calm>0 || Vector2.Distance(World.Feet,At)>62?"":
        Visit.GivenAway.Select(k=>k.Name).FirstOrDefault(name=>World.Holds(name) && !returned.Contains(name))??"";
    const string GiveBack="Give back the ";
    internal override string Prompt=>!Alive?"":Now==Turn.Stranger?"Stranger":Now==Turn.Meadow?Vector2.Distance(World.Feet,Drawing)<36?"Show drawing":"":Keepsake is {Length:>0} gift?GiveBack+gift:"";
    internal override bool Use()
    {
        if(Prompt=="")return false;
        if(Now==Turn.Stranger){Begin();World.Reveal();return true;}
        if(Now==Turn.Meadow){
            Wakes();
            World.SpeakAtSeal("Pip","What drawing?");
            return true;
        }
        var gift=Keepsake;
        returned.Add(gift);
        Drop();
        Calm=CalmTime;
        Bare();
        World.SpeakAtSeal("Auren",Array.Find(Visit.GivenAway,k=>k.Name==gift).Words);
        return true;
    }
    internal override bool Peaceful=>Now is Turn.Stranger or Turn.Meadow;
    internal override bool Allows(Visit.Hall next)=>Now is Turn.Stranger or Turn.Quiet;
    internal override bool SignatureAllowed(Foe foe)=>!foe.Below;
    internal override void Collected()=>World.Release();
    internal override void Begin(){if(Now==Turn.Stranger)Begin(Turn.Wake,1.3f);}
    internal override void Start(bool cleared)
    {
        Battle.Boundary=p=>new(p.X,Math.Max(p.Y,MemoryRoom.WallFoot+3));
        Battle.Solid=p=>Alive && Now is not (Turn.Meadow or Turn.Turning) && !Moving && new Vector2((p.X-At.X)/19,(p.Y-At.Y)/9).LengthSquared()<1;
        if(cleared){Now=Turn.Quiet;Part=3;Array.Fill(Burn,1);Burn[7]=0;return;}
        // He falls to a swing, never to a flame or a wave.
        Battle.LifeFloor=foe=>foe!=flesh || Swinging?0:.1f;
        dice^=(uint)(World.Progress.Deaths+1)*2654435761;if(dice==0)dice=1;
        Mind=new(World,Plan,Look);
        blows.Landed=blow=>{
            Mind.Note(Habit.Stands,World.Hero.Moving?-1:1);
            Mind.Note(Habit.Swings,blow.Gap<.75f?1:-1);
        };
        flesh.Life=Whole;flesh.Enemy=At;
        foreach(var a in Ages){a.Body=new(){Below=true,Enemy=a.At=a.Out};a.Step=0;}
        Battle.Foes=new[]{flesh,Ages[0].Body,Ages[1].Body};
        Now=Turn.Stranger;
    }
    internal override string[] Parts=>parts;
    static readonly string[] parts={"Part 1: he pays","Part 2: the castle turns","Part 3: all his ages"};
    internal override void SkipTo(int part)=>Skip(part+1);
    public void Skip(int part)
    {
        Begin();
        if(part<2)return;
        flesh.Life=floors[part-1];
        Burn[1]=Burn[6]=1;
        if(part==3)Burn[3]=Burn[4]=1;
        Enter(part);
        if(part==2)Tip();else StepOut();
    }
    void Enter(int part){Part=part;last=-1;row=0;turn=place=null;}
    Vector2 Eye=>Battle.Seen(World.Hero.Feet);
    void Begin(Turn what,float seconds){Now=what;Time=Length=seconds;}
    void Face(Vector2 p){if(MathF.Abs(p.X-At.X)>4)Side=p.X<At.X?-1:1;}

    internal override void Tick(StreetRun hero,Inventory gear,float dt)
    {
        if(Now is Turn.Quiet or Turn.Stranger)return;
        if(flesh.Life<=0){End();return;}
        if(dt<=0){Blades();return;}
        flesh.Flash=Math.Max(0,flesh.Flash-dt);
        foreach(var a in Ages){a.Body.Flash=Math.Max(0,a.Body.Flash-dt);if(!a.Alive && a.Step>0)a.Fallen+=dt;a.Moving=false;}
        since+=dt;
        if(hero.SwingTime>0 && !swinging)since=0;
        swinging=hero.SwingTime>0;
        if(dt>0 && hero.Hearts<=3)lowSide+=Math.Clamp((hero.Feet.X-stood.X)/(StreetRun.Speed*dt)*dt*2,-dt*2,dt*2)-lowSide*dt*.3f;
        stood=hero.Feet;
        Moving=false;
        Blades();
        if(Now==Turn.Quiet)return;
        blows.Watch(hero,gear,Battle.Foes,dt);
        // He got something back. Nothing moves while he thinks about it.
        if(Calm>0){Calm=Math.Max(0,Calm-dt);flesh.Enemy=At;if(Calm==0)After();return;}
        Time-=dt;
        StepMarks(hero,dt);
        switch(Now){
            case Turn.Wake or Turn.Rest:
                Face(Eye);
                if(Time<=0)Choose();
                break;
            case Turn.Go:
                var way=goal-At;
                float step=Glide*dt;
                Moving=true;Face(goal);
                At=way.Length()<=step?goal:At+Vector2.Normalize(way)*step;
                if(At!=goal)break;
                Bare();
                Begin(then,thenTime+Math.Clamp((Vector2.Distance(hero.Feet,At)-60)/StreetRun.Speed,0,1.6f));
                break;
            case Turn.Pay:
                Burn[Picture]=Math.Min(.99f,Progress);
                if(Time<=0){Burn[Picture]=1;Shut();Blow();}
                break;
            case Turn.Seek:
                // The frame is empty, and he does not know what he wanted.
                if(Time<=0){Shut();EndTurn();}
                break;
            case Turn.Strike:
                if(!Marks.Exists(m=>m.Kind is What.Beam or What.Back && !m.Down))Face(Eye);
                if(!Marks.TrueForAll(m=>m.Down))break;
                // It cost him the last moment. He stands there, and he does not know what he was doing.
                if(Marks.Exists(m=>m.Kind==What.Back)){Bare(LostWounds);Begin(Turn.Forget,LostSeconds);}
                else EndTurn();
                break;
            case Turn.Tip:
                if(Picture>=0)Burn[Picture]=Math.Min(.99f,Progress);
                if(Time<=0){if(Picture>=0)Burn[Picture]=1;Picture=-1;Begin(Turn.Turning,TurnSeconds);}
                break;
            case Turn.Turning:
                // Everything slides to the wall that is about to be the floor.
                hero.Dash(Vector2.UnitX,62*MathF.Sin(MathF.PI*Progress)*dt);
                At=Vector2.Lerp(At,Seat,Math.Min(1,dt*3));
                if(Time<=0)Landed();
                break;
            case Turn.Cling or Turn.Forget:
                if(Time<=0){Shut();After();}
                break;
            case Turn.Meadow:
                if(Time<=0)Wakes();
                break;
            case Turn.Ages:
                At=Vector2.Lerp(At,new(240,112),Math.Min(1,dt*2));
                foreach(var a in Ages)if(a.Alive && a.Step<1){a.Step=Math.Min(1,a.Step+dt/StepSeconds);Burn[a.Picture]=a.Step;if(a.Step>=1)a.Body.Below=false;}
                if(Ages.Any(a=>a.Alive && a.Step<1))break;
                Together(dt);
                break;
            case Turn.Child:
                ChildStep=Math.Min(1,ChildStep+dt/StepSeconds);
                if(Time<=0){ChildStep=1;World.SpeakAtSeal("Smallest page","Has my mother come?");Begin(Turn.Rest,.8f);}
                break;
        }
        if(Now==Turn.Forget)foreach(var a in Ages)if(a.Alive){Walk(a,dt);}
        flesh.Enemy=At;
        foreach(var a in Ages)a.Body.Enemy=a.At;
    }

    // ---- The traveller's blade
    void Bare(float most=MostWounds){if(flesh.Below)limit=flesh.Life-most;flesh.Below=false;flesh.Enemy=At;flesh.Recoil=default;}
    void Shut(){flesh.Below=true;flesh.Poison=0;}
    void Blades()
    {
        foreach(var a in Ages){
            if(a.Gone || a.Body.Below)continue;
            Strike(a.Body);
            a.Body.Enemy=a.At;
            // Poison can end it as well.
            if(a.Alive)continue;
            a.Gone=true;
            // A younger one falls. The old one stops, and he cannot say what is missing.
            Marks.RemoveAll(m=>{if(m.By!=Array.IndexOf(Ages,a))return false;Forget(m);return true;});
            a.Body.Below=true;
            Bare();
            Begin(Turn.Forget,ForgetSeconds);
        }
        if(Open){
            Strike(flesh);
            if(flesh.Life<=limit && flesh.Life>0){Shut();if(Calm>0)Calm=Math.Min(Calm,.2f);else if(Now is Turn.Cling or Turn.Forget or Turn.Seek)Time=Math.Min(Time,.3f);}
        }
        if(Part==3){
            // He cannot fall while one of his own ages still stands, or before the youngest has asked.
            if(ChildStep<1)flesh.Life=Math.Max(flesh.Life,2);
            if(flesh.Life<=0)End();
            return;
        }
        flesh.Life=Math.Max(flesh.Life,floors[Part]);
        if(flesh.Life>floors[Part] || Now is not (Turn.Rest or Turn.Cling or Turn.Seek or Turn.Forget) || Calm>0 || Marks.Any(m=>!m.Down))return;
        Shut();Drop();
        Enter(Part+1);
        if(Part==2){
            // For a moment everything is as it should be.
            Begin(Turn.Meadow,MeadowSeconds);
            World.SpeakAtSeal("Bram","Stay. Everything's perfect now.");
        }else{
            World.SpeakAtSeal("Auren","No. It's too early.");
            Begin(Turn.Turning,TurnSeconds);
        }
    }
    void Wakes(){Tip();}

    // ---- What comes next
    void Choose()
    {
        // Nobody is there to attack.
        if(Battle.Unseen)return;
        harmed=false;struck=0;whole=flesh.Life;
        var mine=offers[Part-1];
        bool Mine(int pick)=>Array.IndexOf(mine,pick)>=0 && !Battle.Banned(turns[pick]);
        static bool Gives(int pick)=>pick is 0 or 3;
        bool Fresh(int pick)=>Mine(pick) && (last<0?pick!=3:Gives(last)?!Gives(pick):Part==2 && row<2 || Gives(pick));
        // The last thing that he can pay with.
        if(Part==3 && !paidLast && Mine(0)){paidLast=true;turn=null;last=0;row=1;Battle.Used(turns[0]);Pay(0);return;}
        if(!mine.Any(Mine))return;
        // Chance and not the net: it would rather wait, because the turn opens him and hardly ever hits.
        bool soon=EarlyTurn>0 && Part==2 && last>=0 && !Gives(last) && row==1 && Mine(3) && Unseen()<EarlyTurn;
        turn=Mind.Choose(HeadTurn,soon?pick=>pick==3:mine.Any(Fresh)?Fresh:Mine);
        int now=turn.Pick;
        if(Part==2 && now==3 && last>=0 && !Gives(last)){if(row==1)TurnedSoon++;else TurnedLate++;}
        Battle.Used(turns[now]);
        row=last>=0 && Gives(last)==Gives(now)?row+1:1;
        last=now;
        switch(now){
            case 0:
                int whole=Array.FindIndex(Wall,m=>m==Memory.Blow);
                if(Burn[whole]>=1)whole=Array.FindLastIndex(Wall,m=>m==Memory.Blow);
                Pay(whole);
                break;
            case 1:Begin(Turn.Strike,0);Beams(3);break;
            case 2:Chairs(7);Begin(Turn.Strike,0);break;
            default:
                if(Array.FindIndex(Wall,m=>m==Memory.Turn) is int k && Burn[k]>=1 && Burn[k+1]>=1)Pay(k+(Roll()<.5f?0:1));
                else Tip();
                break;
        }
    }
    void EndTurn()
    {
        Picture=-1;
        Mind.Result(turn,struck-OpeningCost*Math.Max(0,whole-flesh.Life)/MostWounds);
        Mind.Result(place,harmed?1:0);
        // The wait before an attack is judged by that attack.
        Mind.Result(pause,harmed?1:0);
        turn=place=null;
        pause=Mind.Choose(HeadPause);
        Begin(Turn.Rest,.4f+pause.Pick*.4f);
    }
    /// <summary>What he does when an opening is over.</summary>
    void After()
    {
        Shut();
        if(Part==3 && ChildStep<1){
            if(Young){Begin(Turn.Ages,1);beat=.8f;}
            else Begin(Turn.Child,StepSeconds);
            return;
        }
        EndTurn();
    }
    /// <summary>All that is under way ends, and nobody learns from it.</summary>
    void Drop()
    {
        foreach(var one in Marks)Forget(one);
        Marks.Clear();
        // A picture that burns goes on to the end. It was paid for.
        if(Picture>=0 && Burn[Picture]>0)Burn[Picture]=1;
        Picture=-1;
    }
    void Forget(Mark one){Mind.Result(one.Aim,0);Mind.Result(one.First,0);Mind.Result(one.Hold,0);Mind.Result(one.Again,0);}

    // ---- He pays
    /// <summary>He goes to a picture. If it is white, he looks for something that is not there.</summary>
    void Pay(int picture)
    {
        Picture=picture;
        goal=new(Math.Clamp(MemoryRoom.Picture(picture).X+44,56,424),118);
        bool white=Burn[picture]>=1;
        (then,thenTime)=white?(Turn.Seek,SeekSeconds):(Turn.Pay,PaySeconds);
        Begin(Turn.Go,0);
    }
    void Blow()
    {
        Picture=-1;
        Add(new(){Kind=What.Blow,Aim=Mind.Choose(HeadLead)},BlowWarn,BlowSet);
        // His other hand is still free.
        if(!Battle.Banned(turns[1]))Beams(1,Marks[^1].Length-BeamWarn+Apart);
        Begin(Turn.Strike,0);
    }
    void Beams(int count,float wait=0)
    {
        for(int i=0;i<count;i++){
            Add(new(){Kind=What.Beam,Aim=Mind.Choose(HeadLead)},BeamWarn,BeamSet,wait);
            wait+=Marks[^1].Length-BeamWarn+BeamApart;
        }
    }

    /// <summary>The last light of an attack missed. He can pay with the moment itself: the light has not gone out, and it swings
    /// to the side where the traveller went. The way out is back over the line that has already burned. It may swing back over the other side too.</summary>
    void TakeBack(Mark missed)
    {
        if(Now!=Turn.Strike || Battle.Unseen || Battle.Banned(turns[1]) || !Marks.TrueForAll(m=>m.Down))return;
        var again=Mind.Choose(HeadAgain);
        if(again.Pick==0){Mind.Result(again,0);return;}
        var one=new Mark{Kind=What.Back,At=missed.At,Way=missed.Way};
        Add(one,BackWarn,BackSet,BackWait);
        if(again.Pick==1){one.Again=again;return;}
        // Like a lamp on its chain. The second ground shows when the first one already stands still, and it never moves.
        var two=new Mark{Kind=What.Back,At=missed.At,Way=missed.Way,Before=one,Again=again,Time=one.Time+StrokeApart,Length=BackWarn,Set=BackWarn};
        Aim(two);
        Marks.Add(two);
    }
    /// <summary>The angle from one way to another, in radians. Above 0 is clockwise on the screen.</summary>
    internal static float Bearing(Vector2 from,Vector2 to)=>MathF.Atan2(from.X*to.Y-from.Y*to.X,Vector2.Dot(from,to));

    // ---- The castle turns
    void Tip()
    {
        Shut();
        int k=Array.FindIndex(Wall,m=>m==Memory.Turn);
        if(Burn[k]>=1)k++;
        Picture=k;
        if(last<0)last=3;
        row=1;
        if(Battle.Banned(turns[3])){Picture=-1;Begin(Turn.Rest,.5f);return;}
        Battle.Used(turns[3]);
        Add(new(){Kind=What.Crash},TurnWarn,TurnWarn);
        Begin(Turn.Tip,TurnWarn);
    }
    void Landed()
    {
        Floor=(Floor+1)%MemoryRoom.Turns;
        At=Seat;
        if(Part==3){
            if(Floor!=0){Begin(Turn.Turning,TurnSeconds);return;}
            StepOut();
            return;
        }
        // He holds on to his throne, and the furniture comes after him.
        Bare();
        Begin(Turn.Cling,ClingSeconds);
        if(!Battle.Banned(turns[2]))Chairs(3);
    }
    void Chairs(int count)
    {
        place=Mind.Choose(HeadPlace);
        var feet=Eye;
        var to=place.Pick switch{1=>(feet+At)/2,2=>feet+(World.Hero.Moving?Vector2.Normalize(Direction(World.Hero.Walks))*46:Vector2.Zero),_=>feet};
        var taken=new List<Vector2>();
        for(int tries=0;tries<60 && taken.Count<count;tries++){
            float a=Roll()*MathF.Tau,far=taken.Count==0?0:34+Roll()*(20+tries*2);
            var p=to+new Vector2(MathF.Cos(a),MathF.Sin(a)*Flat)*far;
            if(p.X<Arena.Left+12 || p.X>Arena.Right-12 || p.Y<MemoryRoom.WallFoot+16 || p.Y>Arena.Bottom-8)continue;
            if(taken.Exists(q=>Vector2.Distance(p,q)<38))continue;
            taken.Add(p);
            float wait=(taken.Count-1)*.3f;
            Marks.Add(new(){Kind=What.Chair,At=p,Time=ChairWarn+wait,Length=ChairWarn,Set=ChairWarn});
        }
    }
    static Vector2 Direction(int facing)=>new(MathF.Cos(facing*MathF.PI/4),MathF.Sin(facing*MathF.PI/4));

    // ---- All his ages
    void StepOut()
    {
        foreach(var a in Ages){a.Body.Life=YoungLife;a.Body.Below=true;a.At=a.Out;a.Step=0;a.Rest=0;}
        beat=.7f;
        Begin(Turn.Ages,1);
    }
    /// <summary>They walk up to the traveller.</summary>
    void Walk(Age a,float dt)
    {
        var way=Eye-a.At;
        a.Rest-=dt;
        if(a.Rest>0 || Marks.Exists(m=>m.Shown && m.By>=0 && Ages[m.By]==a))return;
        if(MathF.Abs(way.X)>4)a.Side=way.X<0?-1:1;
        // They come from two sides.
        var spot=Eye+new Vector2(a==Ages[Bright]?-52:52,0);
        way=spot-a.At;
        if(way.Length()<6)return;
        a.Moving=true;
        a.At=Battle.Constrain(a.At+Vector2.Normalize(way)*Math.Min(way.Length(),58*dt));
    }
    /// <summary>One strikes, and then the other. When only one is left, the old king joins in with his hand.</summary>
    void Together(float dt)
    {
        foreach(var a in Ages)if(a.Alive)Walk(a,dt);
        if(Marks.Count>0 || Battle.Unseen)return;
        beat-=dt;
        if(beat>0)return;
        if(pause!=null)Mind.Result(pause,harmed?1:0);
        harmed=false;
        pause=Mind.Choose(HeadPause);
        beat=.5f+pause.Pick*.3f;
        bool both=Ages.All(a=>a.Alive);
        var first=Mind.Choose(HeadFirst);
        float wait=0;
        foreach(int n in new[]{first.Pick,1-first.Pick}){
            bool his=!Ages[n].Alive;
            string name=his?turns[1]:n==Red?"Red Step":"Bright Fall";
            if(Battle.Banned(name))continue;
            Battle.Used(name);
            var one=his?new Mark{Kind=What.Beam}:new(){Kind=n==Red?What.Step:What.Fall,By=n};
            one.Aim=Mind.Choose(HeadLead);
            if(wait==0)one.First=first;
            Add(one,his?BeamWarn:YoungWarn,his?BeamSet:YoungSet,wait);
            // The next one falls a full second later, also if the first one hangs.
            wait+=one.Length-YoungWarn+Apart;
        }
        if(wait==0)Mind.Result(first,0);
    }

    // ---- The blows
    /// <summary>New marked ground. A longer hold only adds time in which it stands still.</summary>
    void Add(Mark one,float warning,float set,float wait=0)
    {
        float more=0;
        if(one.Kind!=What.Crash){one.Hold=Mind.Choose(HeadHold);more=one.Hold.Pick*HoldStep;}
        one.Length=warning+more;one.Time=one.Length+wait;one.Set=set+more;
        Aim(one);
        Marks.Add(one);
    }
    void Aim(Mark one)
    {
        var to=Eye;
        var from=one.By>=0?Ages[one.By].At:one.Kind==What.Beam?Hand:At;
        var way=Unit(to-from);
        if(one.Aim is {Pick:>0} lead)to+=new Vector2(-way.Y,way.X)*(lead.Pick==1?-StepLead:StepLead);
        switch(one.Kind){
            case What.Blow:one.At=Battle.Constrain(to);break;
            case What.Beam:one.At=from;one.Way=Unit(to-from);break;
            case What.Back:
                if(one.Before!=null){one.Swing=-MathF.Sign(one.Before.Swing)*OtherSwing;break;}
                // The light starts where it was, and it follows the traveller to either side until it stands still.
                float at=Bearing(one.Way,Eye-one.At);
                float range=Math.Max(30,Vector2.Distance(Eye,one.At)),walk=MathF.Abs(at)<MathF.PI/2?range*MathF.Sin(MathF.Abs(at)):float.MaxValue;
                one.Swing=(at<0?-1:1)*Math.Clamp(MathF.Abs(at)+(walk<=LongestWay?FarPast:NearPast)/range,LeastSwing,MostSwing);
                break;
            case What.Fall:
                var d=to-from;
                one.At=Battle.Constrain(d.Length()>150?from+Vector2.Normalize(d)*150:to);
                break;
            case What.Step:
                one.At=from;one.Way=Unit(to-from);
                float far=Math.Clamp(Vector2.Distance(to,from)+40,70,190),run=0;
                while(run<far && Vector2.Distance(Battle.Constrain(from+one.Way*(run+4)),from+one.Way*(run+4))<.5f)run+=4;
                one.Long=run;
                break;
        }
    }
    void StepMarks(StreetRun hero,float dt)
    {
        foreach(var one in Marks.ToArray()){
            bool down=one.Down;
            one.Time-=dt;
            if(one.Before is {Down:false} || one.Time>one.Set && one.Kind is not (What.Crash or What.Chair))Aim(one);
            if(down || !one.Down)continue;
            bool hit=one.Hit=one.Covers(hero.Feet);
            if(hit){Hit(one.Kind is What.Blow or What.Fall or What.Chair?one.At:one.Kind==What.Crash?hero.Feet+new Vector2(20,0):one.At);harmed=true;struck++;}
            if(one.Aim!=null){
                var way=Unit(one.At-At);
                float side=one.Kind is What.Beam or What.Step?(hero.Feet-one.At).X*-one.Way.Y+(hero.Feet-one.At).Y*one.Way.X:Vector2.Dot(hero.Feet-one.At,new(-way.Y,way.X));
                if(MathF.Abs(side)>8)Mind.Note(Habit.StepSide,side/30);
            }
            Mind.Result(one.Aim,hit?1:0);Mind.Result(one.First,hit?1:0);Mind.Result(one.Hold,hit?1:0);Mind.Result(one.Again,hit || one.Before is {Hit:true}?1:0);
            if(one.Kind==What.Beam && !hit)TakeBack(one);
            if(one.By<0)continue;
            var a=Ages[one.By];
            a.Rest=1.1f;
            a.At=Battle.Constrain(one.Kind==What.Step?one.At+one.Way*one.Long:one.At+new Vector2(-14*a.Side,-3));
        }
        Marks.RemoveAll(m=>m.Time<=(m.Kind==What.Chair?-.8f:-.5f));
    }

    // ---- The end
    void End()
    {
        Shut();Drop();
        flesh.Life=0;
        foreach(var a in Ages)a.Body.Life=0;
        Floor=0;Ended=true;
        Now=Turn.Quiet;
        World.LastChoice();
    }
}
