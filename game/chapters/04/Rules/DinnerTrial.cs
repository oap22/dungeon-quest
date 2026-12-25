using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

/// <summary>Sir Caelan. The tables are set, and he takes care not to touch them.
/// Part 1: all candles burn, and he fights as he always has. Part 2: he puts them out and strikes from the dark. Part 3: one light is left.</summary>
internal sealed class DinnerTrial(Visit visit):Trial(visit),IBossFight
{
    // The numbers of the fight. All of them are first numbers: a playtest may change them.
    const float FirstLife=20,SecondLife=22,ThirdLife=19,Whole=FirstLife+SecondLife+ThirdLife;
    static readonly float[] floors={0,SecondLife+ThirdLife,ThirdLife,0};
    const float ChargeWarn=1.3f,NextWarn=1.15f,SwingWarn=1.25f,DarkWarn=1.45f,WaitWarn=1.4f,HardWarn=1.65f,HushWarn=1.2f,TurnedWarn=1.35f;
    /// <summary>Marked ground follows the traveller at first. For this long before the blow it stands still.</summary>
    const float LineSet=.75f,ArcSet=.8f;
    const float HoldStep=.3f,StepLead=24;
    internal const float RestSeconds=2.3f,ReachSeconds=2.8f,LooksSeconds=2.5f,ListenSeconds=1.3f,TurnedSeconds=1.6f,HideSeconds=.55f;
    internal const float LineWide=17,CutWide=23,Swing=68,WaitSwing=86,HardSwing=88,NearCut=100,FarCut=140,FarSafe=36;
    const float Pace=92,Hurry=205;
    /// <summary>After so much harm in one opening he raises his shield. A fast weapon needs as many openings as a slow one.</summary>
    const float MostWounds=6;

    internal enum Turn { Kneel, Wake, Rest, Near, Blow, Reach, Hide, Listen, Tired, Looks, Change, Kindle, Quiet }
    internal Turn Now {get;private set;}
    /// <summary>Seconds until the end of this turn.</summary>
    internal float Time {get;private set;}
    public int Part {get;private set;}=1;
    internal float LifeLeft=>flesh.Life/Whole;
    public bool Alive=>Now!=Turn.Quiet;
    internal bool Kneeling=>Now==Turn.Kneel;

    /// <summary>The ground of one blow: a strip, or the arc of a swing.</summary>
    internal sealed class Mark
    {
        internal Vector2 From,Way;
        /// <summary>The length of a strip, or 0 for an arc.</summary>
        internal float Long;
        /// <summary>Half the width of a strip, or the reach of an arc.</summary>
        internal float Wide;
        internal float Cosine;
        internal float Time,Length,Set;
        internal FoeMind.Move Lead,Side,Hold;
        /// <summary>Ground this close to him is quiet: 0, or the inside of a far cut.</summary>
        internal float Inner;
        /// <summary>He missed, and turned on his heel.</summary>
        internal bool Turned;
        internal FoeMind.Move Again;
        internal bool Missed;
        internal bool Down=>Time<=0;
        internal float Progress=>Time>Set?.75f*(Length-Time)/Math.Max(.01f,Length-Set):.75f+.25f*(1-Math.Max(0,Time)/Set);
        internal bool Covers(Vector2 p)
        {
            var d=p-From;
            if(d.Length()<Inner)return false;
            if(Long<=0)return d.Length()<Wide && (d.Length()<18 || Vector2.Dot(Vector2.Normalize(d),Way)>Cosine);
            float along=Vector2.Dot(d,Way);
            return along>-10 && along<Long+12 && MathF.Abs(d.X*Way.Y-d.Y*Way.X)<Wide;
        }
    }
    internal Mark Stroke {get;private set;}
    internal readonly bool[] Lit={true,true,true,true,true,true};
    internal readonly bool[] Broken=new bool[SetTables.Plates.Length];
    /// <summary>The last plate that broke, and the seconds since then.</summary>
    internal (int Plate,float Age)? Noise {get;private set;}
    /// <summary>The candle that went out last, the way its smoke leans, and the seconds since then.</summary>
    internal (int Candle,int Lean,float Age)? Smoke {get;private set;}
    /// <summary>The candle that he lights for the traveller at the end.</summary>
    internal int Gift {get;private set;}=-1;
    /// <summary>The candle that he reaches for.</summary>
    internal int Candle {get;private set;}=-1;
    internal bool Lights {get;private set;}
    internal const int LastCandle=1;

    // ---- What the drawing needs
    internal Vector2 At {get;private set;}=new(240,150);
    internal int Side {get;private set;}=-1;
    internal bool Moving {get;private set;}
    /// <summary>He stands in the dark, and only the edge of his sword can be seen.</summary>
    internal bool Unseen {get;private set;}
    internal bool Hushing {get;private set;}
    internal bool Open=>!flesh.Below;
    internal Vector2 Flesh=>flesh.Enemy;
    internal bool Hurt=>flesh.Flash>0;
    internal bool Hard=>Part==3;

    readonly Foe flesh=new(){Below=true};
    int left,last=-1,row,strikes;
    float since=2,still,hearts,limit,patience;
    bool harmed,swinging;
    FoeMind.Move turn,pause,light;
    readonly BlowBook blows=new();

    // ---- The mind
    internal const int HeadTurn=0,HeadLead=1,HeadCandle=2,HeadSide=3,HeadPause=4,HeadHold=5,HeadAgain=6;
    /// <summary>Turn: all four, of which each part allows some. Lead: at the feet, or a step to one side or the other.
    /// Candle: the light next to the traveller, the second one or the one that is farthest away. Side: he waits in the west or in the east.
    /// Pause: how long he waits. Hold: how long a blow hangs over ground that no longer moves.
    /// Again: after the last blow of an attack missed he stops, or he turns on his heel with a near cut or a far cut.
    /// In the last part he uses none of this.</summary>
    internal static readonly MindPlan Plan=new("Caelan","caelan",12,("Turn",4),("Lead",3),("Candle",3),("Side",2),("Pause",3),("Hold",3),("Again",3)){Sharp=true};
    static readonly string[] turns={"Charge","Long Swing","One Candle","Waiting Sword"};
    static readonly string[] hard={"Hard Swing","Hard Cut"};
    static readonly int[][] offers={new[]{0,1},new[]{2,3,0}};
    public FoeMind Mind {get;private set;}
    float[] Look()
    {
        var hero=World.Hero;
        var feet=hero.Feet;
        float angle=hero.Walks*MathF.PI/4;
        return new[]{(feet.X-240)/200,(feet.Y-160)/90,hero.Hearts/hero.MaxHearts*2-1,Part-2,Lit.Count(l=>l)/3f-1,Math.Clamp(Vector2.Distance(feet,At)/100-1,-1,1),
            hero.Moving?MathF.Cos(angle):0,hero.Moving?MathF.Sin(angle):0,Math.Clamp(since,0,4)/2-1,last/2f-1,Math.Clamp(still,0,2)-1,
            Math.Clamp(Enumerable.Range(0,6).Where(i=>Lit[i]).Select(i=>Vector2.Distance(feet,SetTables.Candles[i])).DefaultIfEmpty(200).Min()/75-1,-1,1)};
    }

    // ---- What a simulated player reads
    public Vector2? Target=>Open?flesh.Enemy:null;
    public Vector2 Post=>new(240,170);
    public IEnumerable<Threat> Threats()
    {
        if(Stroke is {Down:false} one)yield return new(one,one.Covers,one.Time);
    }
    public Vector2 Path(Vector2 from,Vector2 to)=>SetTables.Path(from,to);

    // ---- Before the fight
    internal override string Prompt=>Kneeling?"Caelan":!Alive && !World.Progress.Armor && Vector2.Distance(World.Feet,new(155,140))<34?"Caelan's armor":"";
    internal override bool Use()
    {
        if(Kneeling){Begin();World.KnightSpeaks();return true;}
        if(Prompt=="Caelan's armor"){World.Award("armor");World.Progress.Armor=true;return true;}
        return false;
    }
    internal override bool Peaceful=>Kneeling;
    internal override void Begin(){if(Kneeling)Begin(Turn.Wake,1.4f);}
    internal override bool SignatureAllowed(Foe foe)=>!foe.Below;
    internal override void Start(bool cleared)
    {
        // Nobody walks over a dinner table.
        Battle.Boundary=p=>SetTables.Beside(new(p.X,Math.Max(p.Y,SetTables.WallFoot+3)));
        // While he turns, the traveller can slip past him to the quiet ground behind his back.
        Battle.Solid=p=>SetTables.Blocks(p) || Alive && !Unseen && Now!=Turn.Kindle && Stroke is not {Turned:true} && new Vector2((p.X-At.X)/13,(p.Y-At.Y)/7).LengthSquared()<1;
        if(cleared){Now=Turn.Quiet;Part=3;Array.Clear(Lit);return;}
        // His oath ends with a swing, never with a flame or a wave.
        Battle.LifeFloor=_=>Swinging?0:.1f;
        Mind=new(World,Plan,Look);
        blows.Landed=blow=>{
            if(Part==3)return;
            Mind.Note(Habit.Stands,World.Hero.Moving?-1:1);
            Mind.Note(Habit.Swings,blow.Gap<.75f?1:-1);
        };
        flesh.Life=Whole;flesh.Enemy=At;
        Battle.Foes=new[]{flesh};
        hearts=World.Hero.Hearts;
        Now=Turn.Kneel;
    }
    internal override string[] Parts=>parts;
    static readonly string[] parts={"Part 1: the quiet","Part 2: the candles","Part 3: the last candle"};
    internal override void SkipTo(int part)=>Skip(part+1);
    public void Skip(int part)
    {
        Begin();
        if(part<2)return;
        flesh.Life=floors[part-1];
        Enter(part);
        Settle();
        Begin(Turn.Rest,1.2f);
    }
    /// <summary>The candles that burn when a part begins.</summary>
    void Settle(){for(int i=0;i<6;i++)Lit[i]=Part==1 || (Part==2?i<4:i==LastCandle);}
    void Enter(int part){Part=part;last=-1;row=0;}

    Vector2 Eye=>Battle.Seen(World.Hero.Feet);
    void Begin(Turn what,float seconds){Now=what;Time=seconds;}
    void Face(Vector2 p){if(MathF.Abs(p.X-At.X)>4)Side=p.X<At.X?-1:1;}

    internal override void Tick(StreetRun hero,Inventory gear,float dt)
    {
        if(Now is Turn.Quiet or Turn.Kneel)return;
        if(flesh.Life<=0){
            if(Now!=Turn.Kindle)Finish();
            End();
            return;
        }
        if(dt<=0){Blades();return;}
        Time-=dt;
        since+=dt;
        if(hero.SwingTime>0 && !swinging)since=0;
        swinging=hero.SwingTime>0;
        still=hero.Moving?0:still+dt;
        flesh.Flash=Math.Max(0,flesh.Flash-dt);
        Moving=false;
        if(Noise is {} noise)Noise=noise.Age>1.6f?null:(noise.Plate,noise.Age+dt);
        if(Smoke is {} smoke)Smoke=smoke.Age>3?null:(smoke.Candle,smoke.Lean,smoke.Age+dt);
        if(Now==Turn.Kindle){Kindle(dt);return;}
        Blades();
        blows.Watch(hero,gear,Battle.Foes,dt);
        if(Now==Turn.Kindle)return;
        Plates(hero,gear);
        // He has learned that people drink when he rests. The warnings stay as long as before.
        if(hero.Hearts>hearts+.9f && Now==Turn.Rest && Part<3 && MathF.Abs(Mind.Knows(Habit.Heals))>.2f)Time=Math.Min(Time,.1f);
        hearts=hero.Hearts;
        StepStroke(hero,dt);
        switch(Now){
            case Turn.Wake or Turn.Rest:
                Face(Eye);
                if(Time<=0)Choose();
                break;
            case Turn.Near:Near(dt);break;
            case Turn.Change:
                // The candles go out one after another: the two in the south, and later all but one.
                if(Smoke is not {Age:<.3f}){
                    int next=Enumerable.Range(0,6).Where(i=>Lit[i] && (Part==2?i>=4:i!=LastCandle)).DefaultIfEmpty(-1).First();
                    if(next>=0)Snuff(next,next%2==0?1:-1);
                }
                if(Time<=0){Settle();Begin(Turn.Rest,.4f);}
                break;
            case Turn.Reach:
                if(Time<=0)Reached();
                break;
            case Turn.Hide:
                if(Time<=0)StepOut();
                break;
            case Turn.Tired or Turn.Looks or Turn.Listen:
                if(Time<=0){Shut();EndTurn();}
                break;
        }
        if(Open)flesh.Enemy=At;
    }

    // ---- How he moves
    /// <summary>One step on the way round the tables.</summary>
    void Walk(Vector2 to,float speed,float dt)
    {
        var way=SetTables.Path(At,to)-At;
        float step=speed*dt;
        if(way.Length()<.5f)return;
        Moving=true;
        Face(At+way);
        At=SetTables.Beside(way.Length()<=step?At+way:At+Vector2.Normalize(way)*step);
    }
    /// <summary>He comes near enough for the blow that he has chosen.</summary>
    void Near(float dt)
    {
        patience-=dt;
        var feet=Eye;
        float far=Vector2.Distance(At,feet);
        bool clear=!SetTables.Between(At,feet);
        if(Candle>=0){
            var spot=Spot(Candle);
            if(Vector2.Distance(At,spot)>2){Walk(spot,Pace*1.5f,dt);return;}
            Side=SetTables.Candles[Candle].X<At.X?-1:1;
            Bare();
            // There is time to come from the other end of the room.
            float walk=Vector2.Distance(World.Hero.Feet,SetTables.Path(World.Hero.Feet,At))+Vector2.Distance(SetTables.Path(World.Hero.Feet,At),At);
            Begin(Turn.Reach,Math.Max(ReachSeconds,Math.Min(5,walk/StreetRun.Speed+1.6f)));
            return;
        }
        bool strip=Hushing || (Part==3?strikes%2==1:turn?.Pick==0);
        if(strip?clear && far is >34 and <190:far<50){Raise(strip);return;}
        if(strip && clear && far<=34){
            // He takes a step back for the run.
            var back=At-Unit(feet-At)*40;
            if(!SetTables.Blocks(back) && Inside(back) && patience>0){At=Vector2.Lerp(At,back,Math.Min(1,dt*4));Moving=true;Side=feet.X<At.X?-1:1;return;}
            Raise(true);
            return;
        }
        if(patience<=0 && clear){Raise(strip);return;}
        Walk(feet,Hushing?Hurry:Pace,dt);
    }
    /// <summary>Where he stands to reach a candle.</summary>
    internal static Vector2 Spot(int candle)
    {
        var p=SetTables.Candles[candle];
        return new(p.X+(p.X<240?34:-34),p.Y<150?124:219);
    }

    /// <summary>He raised his shield, because this opening has already cost him all that one opening can.</summary>
    internal bool Spent {get;private set;}
    void Bare(){if(flesh.Below)limit=flesh.Life-MostWounds;flesh.Below=false;flesh.Enemy=At;flesh.Recoil=default;}
    void Shut(){flesh.Below=true;flesh.Poison=0;}

    // ---- The traveller's blade
    void Blades()
    {
        if(Open){
            Strike(flesh);
            if(flesh.Life<=limit && flesh.Life>0){Spent=true;Shut();Time=Math.Min(Time,.3f);}
        }
        if(Part==3){
            if(flesh.Life<=0)Finish();
            return;
        }
        flesh.Life=Math.Max(flesh.Life,floors[Part]);
        // The next part begins when nothing is on its way.
        if(flesh.Life<=floors[Part] && Now is Turn.Rest or Turn.Tired or Turn.Reach or Turn.Listen && !Threats().Any()){
            Shut();turn=light=null;Candle=-1;Hushing=false;
            Enter(Part+1);
            Begin(Turn.Change,Part==3?2.6f:1.4f);
        }
    }
    /// <summary>A plate breaks if a blade goes through it. He cannot have that.</summary>
    void Plates(StreetRun hero,Inventory gear)
    {
        for(int i=0;i<Broken.Length;i++){
            // Every blade can reach a plate from the edge of its table.
            var plate=SetTables.Plates[i];
            if(Broken[i] || !hero.Hits(new Vector2(plate.X,Math.Clamp(hero.Feet.Y,plate.Y-8,plate.Y+10))-hero.Feet,gear))continue;
            Broken[i]=true;
            Noise=(i,0);
            if(Now==Turn.Change || Hushing || Unseen || Battle.Banned("Hush"))continue;
            Battle.Used("Hush");
            // He drops whatever he was doing.
            Forget(Stroke);
            Stroke=null;Candle=-1;light=null;turn=null;left=0;harmed=false;
            Shut();
            Hushing=true;patience=5;
            Begin(Turn.Near,0);
        }
    }
    void Forget(Mark one)
    {
        if(one!=null)foreach(var move in new[]{one.Lead,one.Hold,one.Side,one.Again})Mind.Result(move,0);
    }

    // ---- What comes next
    void Choose()
    {
        // Nobody is there to attack.
        if(Battle.Unseen)return;
        harmed=false;patience=4;
        if(Part==3){
            // He no longer fights like the traveller. He has stopped looking at them.
            if(Battle.Banned(hard[strikes%2]))strikes++;
            if(Battle.Banned(hard[strikes%2]))return;
            Battle.Used(hard[strikes%2]);
            left=1;
            Begin(Turn.Near,0);
            return;
        }
        var mine=offers[Part-1];
        bool Mine(int pick)=>Array.IndexOf(mine,pick)>=0 && !Battle.Banned(turns[pick]);
        bool Gives(int pick)=>Part==1 || pick==2;
        bool Fresh(int pick)=>Mine(pick) && (last<0 || (Gives(last)?pick!=last || row<2:Gives(pick)));
        if(!mine.Any(Mine))return;
        turn=Mind.Choose(HeadTurn,mine.Any(Fresh)?Fresh:Mine);
        Battle.Used(turns[turn.Pick]);
        row=turn.Pick==last?row+1:1;
        last=turn.Pick;
        switch(turn.Pick){
            case 2:
                light=Mind.Choose(HeadCandle);
                // When only one burns he lights another one. Then he can put it out again.
                Lights=Lit.Count(l=>l)<2;
                var some=Enumerable.Range(0,6).Where(i=>Lit[i]!=Lights).OrderBy(i=>Vector2.DistanceSquared(World.Hero.Feet,SetTables.Candles[i])).ToArray();
                Candle=some[light.Pick==0?0:light.Pick==1?Math.Min(1,some.Length-1):some.Length-1];
                Begin(Turn.Near,0);
                break;
            case 3:
                Unseen=true;left=1;
                Begin(Turn.Hide,HideSeconds);
                break;
            default:
                left=2;
                Begin(Turn.Near,0);
                break;
        }
    }
    void EndTurn()
    {
        Candle=-1;Hushing=false;
        if(Part==3){Begin(Turn.Rest,.45f);return;}
        Mind.Result(turn,harmed?1:0);
        Mind.Result(light,harmed?1:0);
        // The wait before an attack is judged by that attack.
        Mind.Result(pause,harmed?1:0);
        turn=light=null;
        pause=Mind.Choose(HeadPause);
        Begin(Turn.Rest,.3f+pause.Pick*.4f);
    }

    // ---- The candles
    void Snuff(int candle,int lean){Lit[candle]=false;Smoke=(candle,lean,0);}
    void Reached()
    {
        Shut();
        int candle=Candle;
        Candle=-1;
        if(Lights){Lit[candle]=true;EndTurn();return;}
        left=1;
        // He goes out of the light. The smoke leans the way that he went.
        Unseen=true;
        waits=Waiting(out var side);
        waitSide=side;
        Snuff(candle,waits.X<SetTables.Candles[candle].X?-1:1);
        Begin(Turn.Hide,HideSeconds);
    }
    Vector2 waits;FoeMind.Move waitSide;
    /// <summary>A dark place with a clear way to the traveller, on the side that he has chosen.</summary>
    Vector2 Waiting(out FoeMind.Move side)
    {
        side=Mind.Choose(HeadSide);
        var feet=Eye;
        int d=side.Pick==0?-1:1;
        Vector2 best=At;float most=float.MinValue;
        for(int i=0;i<24;i++)foreach(float far in new[]{125f,95,65}){
            float a=i*MathF.Tau/24;
            var p=feet+new Vector2(MathF.Cos(a),MathF.Sin(a))*far;
            if(!Inside(p) || SetTables.Blocks(p) || SetTables.Between(p,feet))continue;
            float score=MathF.Cos(a)*d*60+far*.4f;
            if(score>most){most=score;best=p;}
        }
        return best;
    }
    void StepOut()
    {
        if(turn?.Pick==3){
            // He waits where this traveller likes to step, and his swing is long.
            var side=Mind.Choose(HeadSide);
            int d=side.Pick==0?-1:1;
            var feet=Eye;
            var place=feet+new Vector2(d*46,-4);
            if(!Inside(place) || SetTables.Blocks(place))place=feet+new Vector2(-d*46,-4);
            if(!Inside(place) || SetTables.Blocks(place))place=feet+new Vector2(0,feet.Y<150?46:-46);
            At=Free(place);
            Face(feet);
            Set(new(){From=At,Way=Unit(feet-At),Wide=WaitSwing,Cosine=-.15f,Side=side},WaitWarn,ArcSet);
        }else{
            At=Free(waits);
            var lead=Mind.Choose(HeadLead);
            Set(new(){From=At,Wide=LineWide,Lead=lead,Side=waitSide},DarkWarn,LineSet);
            waitSide=null;
        }
        Begin(Turn.Blow,0);
    }
    static bool InHall(Vector2 p)=>p.X>=Arena.Left && p.X<=Arena.Right && p.Y>=SetTables.WallFoot && p.Y<=Arena.Bottom;
    static bool Inside(Vector2 p)=>p.X>Arena.Left+6 && p.X<Arena.Right-6 && p.Y>SetTables.WallFoot+5 && p.Y<Arena.Bottom-5;
    static Vector2 Free(Vector2 p)
    {
        p=new(Math.Clamp(p.X,Arena.Left+8,Arena.Right-8),Math.Clamp(p.Y,SetTables.WallFoot+6,Arena.Bottom-6));
        return SetTables.Blocks(p)?new(Math.Clamp(p.X,150,330),Math.Clamp(p.Y,124,216)):p;
    }

    // ---- The blows
    void Raise(bool strip)
    {
        Face(Eye);
        if(Hushing)Set(new(){From=At,Wide=LineWide},HushWarn,HushWarn);
        else if(Part==3)Set(strip?new(){From=At,Wide=CutWide}:new(){From=At,Wide=HardSwing,Cosine=-.3f},HardWarn,1);
        else if(strip)Set(new(){From=At,Wide=LineWide,Lead=Mind.Choose(HeadLead)},left==2?ChargeWarn:NextWarn,LineSet);
        else Set(new(){From=At,Wide=Swing,Cosine=-.1f,Lead=Mind.Choose(HeadLead)},left==2?SwingWarn:NextWarn,ArcSet);
        Begin(Turn.Blow,0);
    }
    /// <summary>New marked ground. A longer hold only adds time in which it stands still.</summary>
    void Set(Mark one,float warning,float set)
    {
        float more=0;
        if(Part<3 && !Hushing){one.Hold=Mind.Choose(HeadHold);more=one.Hold.Pick*HoldStep;}
        one.Time=one.Length=warning+more;one.Set=set+more;
        Aim(one);
        Stroke=one;Spent=false;
    }
    void Aim(Mark one)
    {
        var to=Eye;
        var way=Unit(to-one.From);
        if(one.Lead is {Pick:>0} lead)way=Unit(to+new Vector2(-way.Y,way.X)*(lead.Pick==1?-StepLead:StepLead)-one.From);
        one.Way=way;
        if(one.Wide>=Swing)return;
        // The strip ends before a table, and never far behind the traveller. It goes on to the wall itself: nobody is safe with their back to it.
        float far=Vector2.Distance(to,one.From)+(Hushing?26:Part==3?46:40),run=0;
        while(run<far && InHall(one.From+way*(run+3)) && !SetTables.Blocks(one.From+way*(run+6)))run+=3;
        one.Long=Math.Max(3,run);
    }
    void StepStroke(StreetRun hero,float dt)
    {
        if(Stroke is not {} one)return;
        bool down=one.Down;
        one.Time-=dt;
        if(one.Time>one.Set)Aim(one);
        if(!down && one.Down){
            bool hit=one.Covers(hero.Feet);
            if(hit){Hit(one.From);harmed=true;}
            one.Missed=!hit;
            if(one.Turned){Mind.Result(one.Again,hit?1:0);Mind.Result(one.Hold,hit?1:0);}
            else if(Part<3 && !Hushing){
                var d=hero.Feet-one.From;
                float off=d.X*-one.Way.Y+d.Y*one.Way.X;
                if(MathF.Abs(off)>8)Mind.Note(Habit.StepSide,off/30);
                Mind.Result(one.Lead,hit?1:0);Mind.Result(one.Side,hit?1:0);Mind.Result(one.Hold,hit?1:0);
            }
            Unseen=false;
            if(one.Long>0){At=SetTables.Beside(Vector2.Clamp(one.From+one.Way*one.Long,new(Arena.Left+6,SetTables.WallFoot+5),new(Arena.Right-6,Arena.Bottom-5)));Side=one.Way.X<0?-1:1;}
        }
        if(one.Time>-.32f)return;
        Stroke=null;
        if(Hushing){Hushing=false;Bare();Begin(Turn.Listen,ListenSeconds);return;}
        if(TurnRound(one))return;
        if(--left>0){patience=1.2f;Begin(Turn.Near,0);return;}
        if(Part==3){strikes++;Bare();Begin(Turn.Looks,LooksSeconds);}
        else if(Part==1 || one.Turned){Bare();Begin(Turn.Tired,Part==1?RestSeconds:TurnedSeconds);}
        else EndTurn();
    }

    /// <summary>He missed. He hears which way the traveller stepped, turns on his heel, and his sword goes round with a full warning.
    /// A near cut is for those who stay close: the way out is behind his back, or away from him. A far cut is for those who back off: the way out is toward him.
    /// Only the last blow of an attack can lead to a turn, and nothing follows it: he is open, in both parts.</summary>
    bool TurnRound(Mark first)
    {
        var feet=Eye;
        float far=Vector2.Distance(feet,At);
        if(left>1 || Part==3 || first.Turned || !first.Missed || far>FarCut || Battle.Unseen || Battle.Banned("Turned Blade"))return false;
        var again=Mind.Choose(HeadAgain,i=>i!=1 || far<NearCut);
        if(again.Pick==0){Mind.Result(again,0);return false;}
        Battle.Used("Turned Blade");
        Face(feet);
        Set(new(){From=At,Wide=again.Pick==1?NearCut:FarCut,Inner=again.Pick==1?0:FarSafe,Cosine=-.3f,Turned=true,Again=again},TurnedWarn,ArcSet);
        return true;
    }

    // ---- The end
    void Finish()
    {
        Shut();
        Stroke=null;Unseen=Hushing=false;Candle=-1;left=0;
        flesh.Life=.1f;
        turn=pause=light=null;
        // He lights one candle for the traveller.
        Gift=Enumerable.Range(0,6).Where(i=>!Lit[i]).OrderBy(i=>Vector2.DistanceSquared(At,Spot(i))).DefaultIfEmpty(0).First();
        Begin(Turn.Kindle,8);
    }
    /// <summary>0 while he walks, 1 when the candle burns, and more when he kneels.</summary>
    internal float Kindled {get;private set;}
    void Kindle(float dt)
    {
        var spot=Spot(Gift);
        if(Kindled<=0 && Vector2.Distance(At,spot)>2 && Time>4){Walk(spot,Pace,dt);return;}
        Side=SetTables.Candles[Gift].X<At.X?-1:1;
        Kindled+=dt/1.5f;
        if(Kindled>=1)Lit[Gift]=true;
        if(Kindled>=1.9f)End();
    }
    void End()
    {
        Shut();
        flesh.Life=0;
        Now=Turn.Quiet;
        World.OathEnd();
    }
}
