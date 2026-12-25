using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

/// <summary>Aldren holds a door shut with six long hands and never turns round.
/// Part 1: one hand fights. Part 2: two hands take turns and the door stands open a crack. Part 3: he only holds the door.</summary>
internal sealed class Sanctuary:IBossFight
{
    // Bow, Farewell, Release and Quiet are the ending. Hold is part 3, and it lasts until the traveller strikes.
    internal enum Move { Wait, Rest, Reach, Stuck, Sweep, Caught, Pull, Buried, Break, Crack, Settle, Hold, Bow, Farewell, Release, Quiet }
    internal Move Phase {get;private set;}
    internal float Time {get;private set;}
    internal static readonly Vector2[] Pillars={new(139,111),new(341,111),new(139,192),new(341,192)};
    internal static readonly Vector2 Altar=new(240,130),Body=new(240,104);
    internal const float HandLife=2;
    /// <summary>Which pillars are rubble. Rubble gives no cover and stops no steps.</summary>
    internal readonly bool[] Fallen=new bool[4];
    internal int Struck {get;private set;}
    internal const float CrashSeconds=1.3f;
    internal float CrashTime {get;private set;}
    internal const float BowSeconds=3.4f, ReleaseSeconds=3.2f;
    internal bool Ending=>Phase is Move.Bow or Move.Farewell or Move.Release;
    static readonly (string Speaker,string Text)[] lines={("Aldren","Listen. Do you hear it?")};
    internal static int Lines=>lines.Length;
    int lineIndex;
    internal (string Speaker,string Text) Farewell=>Phase!=Move.Farewell?("",""):lines[lineIndex];
    internal void NextLine()
    {
        if(Phase==Move.Farewell && ++lineIndex==lines.Length)Begin(Move.Release,ReleaseSeconds);
    }

    // The warnings. Each one shows the ground that hurts, and no other ground hurts.
    /// <summary>The line of a reach. Open fingers scrape the false one.</summary>
    internal readonly record struct Scratch(Vector2 From,Vector2 To,float HalfWidth,bool Open,float Progress);
    /// <summary>The sweep: all floor between X0 and X1, from the wall to the front.</summary>
    internal readonly record struct Swath(float X0,float X1,int Way,float Progress)
    {
        internal bool Covers(Vector2 p,float more=0)=>(p.X-X0)*Way>-more && (X1-p.X)*Way>-more;
    }
    /// <summary>The shadow of a pillar that is about to fall.</summary>
    internal readonly record struct Shade(Vector2 Center,float Radius,float Progress)
    {
        internal const float Flat=.6f;
        internal bool Covers(Vector2 p)=>new Vector2(p.X-Center.X,(p.Y-Center.Y)/Flat).Length()<Radius;
    }
    internal Scratch? Line=>Phase==Move.Reach && reach!=null?new(reach.From,reach.To,LongReach.HalfWidth,reach.Open,reach.Progress):null;
    internal Swath? Dust {get;private set;}
    internal Shade? Shadow {get;private set;}
    /// <summary>The floor that a hand from the door wipes, to cover the hand that is stuck.</summary>
    internal Swath? Ward {get;private set;}
    /// <summary>For checks: how often a hand left the door.</summary>
    internal int Wards {get;private set;}
    // What the net answered for this opening, or -1. After a covered opening the next one stays bare.
    int warden=-1;
    bool bare;
    FoeMind.Move ward;
    object wardWarning=new();
    float wardTime,wardBack;
    Vector2 wardAt;
    bool wiped;
    const float WardBack=.7f;

    public int Part=>Broken>=4?3:Broken>=2?2:1;
    int Broken=>Enumerable.Range(2,4).Count(i=>arms[i].Life<=0);
    internal bool Vulnerable=>Phase is Move.Stuck or Move.Caught or Move.Buried or Move.Hold;
    /// <summary>0 is shut, 1 is open by a crack, 2 is open by one finger.</summary>
    internal float Door {get;private set;}
    /// <summary>1 when something knocks, then it fades to 0.</summary>
    internal float Knock {get;private set;}
    /// <summary>Counts the knocks, for the sound.</summary>
    internal int Knocks {get;private set;}
    float untilKnock=1;
    const float SlowKnock=2.6f,FastKnock=.8f;

    readonly Encounter room;
    readonly float[] habits;
    readonly Random dice;
    readonly Foe[] arms=new Foe[6];
    /// <summary>The arm that acts now. The low pair fights first, then the middle pair. The top pair never leaves the door.</summary>
    internal int Fighter {get;private set;}=5;
    LongReach reach;
    Vector2 palm;
    float height;
    int way,post,last=-1,before=-1;
    // Each warning is a new thing to look at.
    object warning=new();
    bool swung;
    float torn;
    /// <summary>For checks: the moves in the order they came.</summary>
    internal Action<string> Seen;
    internal float Lean {get;private set;}

    internal static readonly Vector2[] Forearms={new(206,104),new(274,104)};
    static int Side(int arm)=>arm%2==0?-1:1;
    /// <summary>Where a hand waits between two attacks.</summary>
    static Vector2 Poise(int arm)=>Body+new Vector2(Side(arm)*46,24);
    const float Raised=26;
    internal AldrenHand[] Hands=>Enumerable.Range(0,6).Select(Hand).ToArray();
    AldrenHand Hand(int i)
    {
        var arm=arms[i];
        if(arm.Life<=0)return new(i,Body+new Vector2(Side(i)*(i<4?62:80),26),0,Grip.Broken,0,arm.Flash);
        if(i==1-Fighter%2 && (Ward!=null || wardBack>0) && Phase!=Move.Hold){
            // The free hand of the other side. It rises from the door, comes down where the wipe begins, and then follows the floor.
            var door=Body+new Vector2(Side(i)*30,8);
            if(Ward is {} w){
                float there=Math.Min(1,w.Progress*2.5f),fall=Math.Clamp((w.Progress-.4f)/.35f,0,1);
                return new(i,Vector2.Lerp(door,wardAt,there),wardTime>0?(20+there*24)*(1-fall*fall):0,Grip.Flat,w.Progress,arm.Flash,w.Way);
            }
            float back=1-Math.Min(1,wardBack/WardBack*1.6f);
            return new(i,Vector2.Lerp(wardAt,door,back),6+MathF.Sin(back*MathF.PI*.8f)*30,back<.4f?Grip.Flat:Grip.Closed,0,arm.Flash,-Side(i));
        }
        if(i<2 || !Fights(i))return new(i,Body,0,Grip.Hold,Phase==Move.Hold?1:0,arm.Flash);
        if(i!=Fighter)return new(i,Poise(i),Raised,Grip.Closed,0,arm.Flash);
        var grip=Phase switch{
            Move.Reach=>reach.Open?Grip.Open:Grip.Closed,
            Move.Stuck or Move.Caught or Move.Buried=>Grip.Stuck,
            Move.Sweep=>Grip.Flat,Move.Pull=>Grip.Pull,_=>Grip.Closed};
        float strain=Phase switch{Move.Reach=>reach.Progress,Move.Sweep=>Dust?.Progress??1,Move.Pull=>Shadow?.Progress??1,
            // A hand that was wounded once cannot be hurt again before the other hand has landed.
            Move.Stuck or Move.Caught or Move.Buried=>Wounded?1:0,_=>0};
        return new(i,palm,height,grip,strain,arm.Flash,way<0?-1:1);
    }
    bool Fights(int arm)=>Part==1?arm==Fighter && Phase!=Move.Wait:Part==2 && arm is 2 or 3 && Part==2;

    /// <summary>The body is solid: a coat that stands on the floor.</summary>
    static readonly Vector2 west=new(-28,-18),east=new(28,8);
    internal static Vector2 Flank(Vector2 p)=>Vector2.Clamp(p,Body+west,Body+east);
    /// <summary>Where a swing last glanced off, and how long the spark still shows.</summary>
    internal Vector2 GlancePoint {get;private set;}
    internal float Glance {get;private set;}
    internal const float GlanceSeconds=.3f;
    Vector2 Ground(Vector2 p)
    {
        p=Floor(p,Fallen);
        const float room=5;
        if(Phase is Move.Release or Move.Quiet)return p;
        var d=p-Flank(p);
        if(d.Length()>=room)return p;
        // The wall is behind him, so push out to a side or to the front.
        if(d==Vector2.Zero){
            float left=p.X-(Body.X+west.X),right=Body.X+east.X-p.X,front=Body.Y+east.Y-p.Y;
            return front<=Math.Min(left,right)?new(p.X,Body.Y+east.Y+room):left<right?new(Body.X+west.X-room,p.Y):new(Body.X+east.X+room,p.Y);
        }
        return Flank(p)+Vector2.Normalize(d)*room;
    }
    internal static Vector2 Floor(Vector2 p,bool[] fallen=null)
    {
        p=Encounter.Inside(p);
        for(int i=0;i<4;i++){
            var d=p-Pillars[i];
            if(fallen?[i]!=true && d.LengthSquared()<16*16)p=Pillars[i]+(d==Vector2.Zero?Vector2.UnitY:Vector2.Normalize(d))*16.01f;
        }
        return p;
    }
    bool HandPasses(Vector2 p)=>Encounter.Inside(p)==p && !Enumerable.Range(0,4).Any(i=>!Fallen[i] && Vector2.Distance(p,Pillars[i])<22);

    /// <summary>His small net. It chooses only while the door is open, among moves that are all fair. It knows one thing about the traveller: the side they step to.
    /// Turn: a plain reach, a false one, a sweep or a pillar. Cover: the second line of a false reach goes to the feet, or a step to the usual side.
    /// Side: the sweep goes to the usual side, or to the other one.
    /// Ward: a hand leaves the door and wipes the floor around the stuck one: when the traveller comes near, or when they strike. Then it comes from their usual side, or it goes to it.</summary>
    internal static readonly MindPlan Plan=new("Aldren","aldren",8,("Turn",4),("Cover",2),("Side",2),("Ward",3)){Knows=new[]{Habit.DodgeSide}};
    internal const int HeadTurn=0,HeadCover=1,HeadSide=2,HeadWard=3;
    static readonly string[] names={"Reach","False Reach","Sweep","Pillar Pull","Covering Hand"};
    const int Cover=4;
    public FoeMind Mind {get;}
    FoeMind.Move turn,cover,side;
    float[] Look()
    {
        var feet=traveller.Feet;
        float angle=traveller.TravelDirection*MathF.PI/4;
        return new[]{(feet.X-240)/160,(feet.Y-165)/50,traveller.Hearts/traveller.MaxHearts*2-1,traveller.Moving?MathF.Cos(angle):0,traveller.Moving?MathF.Sin(angle):0,
            Fallen.Count(f=>f)/2f-1,Side(Fighter),last/1.5f-1};
    }
    StreetRun traveller;
    /// <summary>One question for the net. Without a visit there is no net, and the dice answer.</summary>
    int Ask(int head,Func<int,bool> allowed,out FoeMind.Move move)
    {
        move=Mind?.Choose(head,allowed);
        if(move!=null)return move.Pick;
        var open=Enumerable.Range(0,Plan.Heads[head].Answers).Where(allowed).ToArray();
        return open[dice.Next(open.Length)];
    }
    /// <summary>The attack is over, and the net hears how it ended.</summary>
    void Learned(bool hit)
    {
        foreach(var one in new[]{turn,cover,side})if(one!=null)Mind.Result(one,hit?1:0);
        turn=cover=side=null;
    }

    // ---- What a simulated player reads
    public bool Alive=>!Ending && Phase!=Move.Quiet;
    public Vector2 Post=>new(240,178);
    public Vector2? Target=>arms.Where(a=>!a.Below).Select(a=>(Vector2?)a.Enemy).MinBy(p=>Vector2.Distance(p.Value,traveller?.Feet ?? Post));
    public IEnumerable<Threat> Threats()
    {
        if(Phase==Move.Reach && reach is {Open:false,Struck:false} r)
            yield return new(warning,p=>LongReach.Gap(p,r.Palm,r.To)<LongReach.HalfWidth+2,(1-r.Progress)*Warning+Vector2.Distance(traveller.Feet,r.Palm)/LongReach.Speed);
        if(Dust is {} d && !swung){
            float from=Time>0?d.X0:palm.X-way*Wide;
            yield return new(warning,p=>(p.X-from)*way>-2 && (d.X1-p.X)*way>-2,Time+Math.Max(0,(traveller.Feet.X-palm.X)*way-Wide)/SweepSpeed);
        }
        if(Ward is {} w && !wiped){
            float from=wardTime>0?w.X0:wardAt.X-w.Way*Wide;
            yield return new(wardWarning,p=>(p.X-from)*w.Way>-2 && (w.X1-p.X)*w.Way>-2,wardTime+Math.Max(0,(traveller.Feet.X-wardAt.X)*w.Way-Wide)/SweepSpeed);
        }
        if(Shadow is {} s)yield return new(warning,p=>new Vector2(p.X-s.Center.X,(p.Y-s.Center.Y)/Shade.Flat).Length()<s.Radius+2,Time);
    }

    internal Sanctuary(Encounter encounter,bool defeated,float[] habits=null,int seed=0,Visit visit=null)
    {
        room=encounter;
        traveller=visit?.Hero;
        if(visit!=null && !defeated)Mind=new(visit,Plan,Look);
        this.habits=habits??new float[Habit.Count];
        dice=new Random(seed*7919+17);
        for(int i=0;i<6;i++)arms[i]=new Foe{Life=defeated?0:i<2?.5f:HandLife,Enemy=Poise(i),Below=true};
        room.Foes=arms;
        room.SignatureAllowed=foe=>Vulnerable && !foe.Below;
        // A hand is marked while it fights, also before it can be hit. The four that hold the door are not.
        room.Markable=foe=>!foe.Below || !Ending && Phase is not (Move.Wait or Move.Quiet or Move.Hold) && Fights(Array.IndexOf(arms,foe));
        // No weapon takes more than one life in one opening.
        room.LifeFloor=foe=>foe==arms[Fighter] && Fighter>1 && Phase!=Move.Hold?Math.Max(0,torn-1):0;
        room.Boundary=Ground;
        room.Pattern=Step;
        palm=Poise(Fighter);height=Raised;
        Door=defeated?2:0;
        Begin(defeated?Move.Quiet:Move.Wait,1.6f);
    }
    /// <summary>For checks and art review: start later in the fight.</summary>
    public void Skip(int part)
    {
        for(int i=2;i<6;i++)if(part==3 || part==2 && i>3)arms[i].Life=0;
        if(part==2){Take(2);Begin(Move.Crack,CrackSeconds);}
        if(part==3)Begin(Move.Settle,SettleSeconds);
    }

    internal const float CrackSeconds=2.4f,SettleSeconds=2;
    float Warning=>Part==1?1.4f:1.12f;
    float Opening=>Part==1?2.55f:1.9f;
    void Begin(Move move,float duration)
    {
        Phase=move;
        Time=duration;
        torn=arms[Fighter].Life;
    }

    void Take(int arm){Fighter=arm;palm=Poise(arm);height=Raised;}
    void Choose(StreetRun hero)
    {
        var feet=hero.Feet;
        bool Can(int m)=>!arms.Any(a=>room.Banned(a,names[m])) && (m!=2 || Sweeps(feet).Any()) && (m!=3 || Nearest(feet)>=0);
        int next;
        if(Part==1){
            // Two plain reaches for each sweep, and never two sweeps in a row. The net has nothing to say yet.
            var bag=new[]{0,0,2}.Where(m=>Can(m) && (m!=2 || last!=2)).ToArray();
            // With the plain reach cut away he pulls a pillar early, so he does not stand idle.
            next=bag.Length>0?bag[dice.Next(bag.Length)]:Can(3) && last!=3?3:-1;
        }else{
            // Neither of the last two attacks comes again while there is another one. So all of them come round.
            Func<int,bool> allowed=m=>Can(m) && m!=last && m!=before;
            if(!Enumerable.Range(0,4).Any(allowed))allowed=m=>Can(m) && m!=last;
            if(!Enumerable.Range(0,4).Any(allowed))allowed=Can;
            next=Enumerable.Range(0,4).Any(allowed)?Ask(HeadTurn,allowed,out turn):-1;
        }
        // A pause counts as a turn, so after it the same attack may come again.
        if(next<0){(before,last)=(last,-1);Begin(Move.Rest,.5f);return;}
        (before,last)=(last,next);
        // Whichever hand is cut, it is his attack that loses its name.
        foreach(var arm in arms)room.Used(arm,names[next]);
        Do(next,feet);
    }
    int Nearest(Vector2 feet)=>Enumerable.Range(0,4).Where(i=>!Fallen[i] && Vector2.Distance(Pillars[i],feet)<120)
        .OrderBy(i=>Vector2.Distance(Pillars[i],feet)).DefaultIfEmpty(-1).First();
    /// <summary>The ways that a sweep can go now. The usual side of this traveller comes first.</summary>
    IEnumerable<int> Sweeps(Vector2 feet)
    {
        int first=MathF.Abs(Habitual)>.3f?Math.Sign(Habitual):Side(Fighter);
        return new[]{first,-first}.Where(to=>Fair(Swathe(to),feet.X));
    }
    /// <summary>Where a line begins: by the body, or further out when a pillar hides the traveller. So no corner is safe for ever.</summary>
    Vector2 Start(Vector2 feet)
    {
        int side=Side(Fighter);
        var near=Poise(Fighter);
        foreach(var from in new[]{near,new(240+side*20,160),new(240+side*150,150),new(240-side*150,150),new(240,205)}){
            float far=Vector2.Distance(from,feet);
            if(far<44 && from!=near)continue;
            bool clear=true;
            for(float d=0;d<far && clear;d+=4)clear=HandPasses(from+(feet-from)*(d/far));
            if(clear)return from;
        }
        return near;
    }
    float Habitual=>Part==1?0:habits[Habit.DodgeSide];
    void Do(int move,Vector2 feet)
    {
        warning=new();
        switch(move){
            case 0 or 1:
                // He goes to the side the traveller likes, more often when the habit is strong.
                Lean=move==1 && MathF.Abs(Habitual)>.1f && Ask(HeadCover,_=>true,out cover)==1?Math.Sign(Habitual)*34:0;
                reach=new(Start(feet),feet,HandPasses,Warning,move==1,Lean);
                Begin(Move.Reach,0);
                Seen?.Invoke(move==1?"false reach":"reach");
                break;
            case 2:
                var ways=Sweeps(feet).ToArray();
                way=ways[ways.Length>1 && Part==2?Ask(HeadSide,_=>true,out side):0];
                Dust=Swathe(way);swung=false;
                Begin(Move.Sweep,Warning);
                Seen?.Invoke("sweep");
                break;
            default:
                post=Nearest(feet);
                var toward=feet-Pillars[post];
                float far=Math.Min(44,toward.Length());
                Shadow=new(Pillars[post]+Vector2.Normalize(toward)*far,36,0);
                Begin(Move.Pull,Warning);
                Seen?.Invoke("pillar pull");
                break;
        }
    }
    const float SweepSpeed=230,Wide=14;
    float SweepEnd(int side)=>Stop(side)>=0?240+side*79:240+side*196;
    /// <summary>The pillar that stops a sweep to this side, or -1.</summary>
    int Stop(int side){int low=side<0?2:3;return !Fallen[low]?low:!Fallen[low-2]?low-2:-1;}
    Swath Swathe(int side)=>new(240-side*(65+Wide),SweepEnd(side)+side*Wide,side,0);
    /// <summary>A sweep must threaten someone, and there must be time to walk out of it.</summary>
    bool Fair(Swath s,float x)
    {
        float behind=(x-s.X0)*s.Way,ahead=(s.X1-x)*s.Way;
        if(behind<0 || ahead<0)return false;
        float exit=Stop(s.Way)>=0?Math.Min(behind,ahead):behind;
        return exit<StreetRun.Speed*(Warning-.3f)*.92f;
    }

    void Step(StreetRun hero,Inventory gear,float dt)
    {
        traveller=hero;
        Time=Math.Max(0,Time-dt);
        CrashTime=Math.Max(0,CrashTime-dt);
        wardBack=Math.Max(0,wardBack-dt);
        Glance=Math.Max(0,Glance-dt);
        foreach(var arm in arms)arm.Flash=Math.Max(0,arm.Flash-dt);
        StepDoor(dt);
        if(Phase==Move.Quiet)return;
        if(Ending){
            if(Time==0 && Phase==Move.Bow)Begin(Move.Farewell,0);
            else if(Time==0 && Phase==Move.Release)Begin(Move.Quiet,0);
            return;
        }
        Place();
        Swings(hero,gear);
        if(arms.All(a=>a.Life<=0)){Clear();Begin(Move.Bow,BowSeconds);return;}
        // Poison can break a hand at any moment, so look at the life and not at the blow.
        if(Phase is not (Move.Break or Move.Crack or Move.Settle or Move.Hold) && arms[Fighter].Life<=0){
            Clear();
            if(Part==3)Begin(Move.Settle,SettleSeconds);
            else if(Part==2 && Fighter>=4){Take(2);Begin(Move.Crack,CrackSeconds);}
            else Begin(Move.Break,1.5f);
            return;
        }
        if(Wounded && Ward==null)Time=Math.Min(Time,.25f);
        void Hurt(Vector2 from)
        {
            var toward=from-hero.Feet;
            room.ResolveHit(hero,gear,toward.LengthSquared()<1?-Vector2.UnitY:Vector2.Normalize(toward),Encounter.AttackKind.Melee,1);
        }
        switch(Phase){
            case Move.Wait or Move.Rest:
                Withdraw(dt);
                if(Time==0)Choose(hero);
                break;
            case Move.Break or Move.Crack:
                Withdraw(dt);
                if(Time>0)break;
                if(arms[Fighter].Life<=0)Take(Fighter^1);
                Begin(Move.Rest,.5f);
                break;
            case Move.Reach:
                bool hit=reach.Step(hero.Feet,dt);
                bool warning=reach.Now is LongReach.Stage.Lie or LongReach.Stage.Line;
                palm=warning?Glide(palm,reach.From,dt*320):reach.Palm;
                height=warning?Math.Max(reach.Open?6:0,height-dt*50):0;
                if(hit)Hurt(reach.From);
                if(reach.Now!=LongReach.Stage.Landed)break;
                // He learns from the first part on, but uses it only when the door is open.
                if(reach.Stepped is float step && Math.Abs(step)>10){
                    float usual=Math.Clamp(step/24,-1,1);
                    if(Mind!=null)Mind.Note(Habit.DodgeSide,usual);else Habit.Note(habits,Habit.DodgeSide,usual);
                }
                Learned(reach.Struck);
                Open(Move.Stuck);
                break;
            case Move.Sweep:
                Sweep(hero,dt,Hurt);
                break;
            case Move.Pull:
                var shade=Shadow.Value;
                palm=Glide(palm,Pillars[post]+new Vector2(-Side(post)*13,2),dt*260);height=Math.Min(height+dt*60,24);
                Shadow=shade with{Progress=1-Time/Warning};
                if(Time>0)break;
                bool under=shade.Covers(hero.Feet);
                if(under)Hurt(Pillars[post]);
                Learned(under);
                Fallen[post]=true;Struck=post;CrashTime=CrashSeconds;Shadow=null;
                palm=Pillars[post];height=0;
                Open(Move.Buried);
                break;
            case Move.Stuck or Move.Caught or Move.Buried:
                // The gate in front would hide a hand that is stuck behind it.
                if(Phase==Move.Stuck && Math.Abs(palm.X-240)<34 && palm.Y>194)palm=Glide(palm,new(palm.X,194),dt*200);
                Guard(hero,dt,Hurt);
                if(Time==0){
                    // Nobody came to strike, so there was nothing to cover.
                    if(ward!=null)Mind.Result(ward,0);
                    ward=null;
                    // In part 2 the two hands take turns.
                    if(Part==2 && arms[Fighter^1].Life>0)Take(Fighter^1);
                    Begin(Move.Rest,Part==1?.8f:.5f);
                }
                break;
            case Move.Settle:
                if(Time==0)Begin(Move.Hold,0);
                break;
        }
        Place();
    }
    /// <summary>One full wound in one opening. Then the hand tears itself free.</summary>
    bool Wounded=>Phase is Move.Stuck or Move.Caught or Move.Buried && arms[Fighter].Life<=torn-1;
    void Clear(){Dust=null;Shadow=null;Ward=null;reach=null;turn=cover=side=ward=null;warden=-1;}
    /// <summary>A hand is stuck and can be hurt. While the door is open a crack, he may cover it with a hand from the door, but never in two openings that follow each other.</summary>
    void Open(Move move)
    {
        Begin(move,Opening);
        warden=-1;
        bool covered=bare;
        bare=false;
        if(!Covering || Part!=2 || covered || arms.Any(a=>room.Banned(a,names[Cover])))return;
        // A last blow breaks the hand, and then there is nothing left to cover. So he does not wait for that blow.
        warden=Ask(HeadWard,i=>i==0 || arms[Fighter].Life>1 && (i==1 || MathF.Abs(Habitual)>.1f),out ward);
    }
    /// <summary>For checks: off, and he fights as he did before he had this move.</summary>
    internal static bool Covering=true;
    /// <summary>The wipe goes this far to each side, and passes between the two rows of pillars.</summary>
    const float WardNear=52,WardHalf=50,WardY=150;
    /// <summary>The wipe keeps to the floor of the room. One edge is never farther than WardFar, with floor behind it and no pillar before it, so there is always time to walk out.</summary>
    const float West=26,East=454,WardFar=64;
    bool Leaves(float middle,Vector2 feet)=>new[]{-1,1}.Any(way=>{
        float edge=middle+way*WardHalf;
        return edge is >West+16 and <East-16 && (edge-feet.X)*way<WardFar
            && !Enumerable.Range(0,4).Any(i=>!Fallen[i] && Math.Abs(Pillars[i].Y-feet.Y)<24 && (Pillars[i].X-feet.X)*way>0 && (Pillars[i].X-edge)*way<24);
    });
    /// <summary>The covering hand. It answers the traveller: it comes only for someone who comes to strike.
    /// When it misses them it drives the stuck hand deeper, and that hand stays open for one more full opening.</summary>
    void Guard(StreetRun hero,float dt,Action<Vector2> hurt)
    {
        if(Ward is {} floor){
            Time=Math.Max(Time,Opening);
            if(wardTime>0){
                wardTime=Math.Max(0,wardTime-dt);
                Ward=floor with{Progress=1-wardTime/Warning};
                return;
            }
            float end=floor.X1-floor.Way*Wide,since=wardAt.X;
            wardAt.X+=floor.Way*SweepSpeed*dt;
            if((end-wardAt.X)*floor.Way<=0)wardAt.X=end;
            if(!wiped && (hero.Feet.X-since)*floor.Way>-Wide && (hero.Feet.X-wardAt.X)*floor.Way<Wide){wiped=true;hurt(new(wardAt.X-floor.Way*30,hero.Feet.Y));}
            if(wardAt.X!=end)return;
            if(ward!=null)Mind.Result(ward,wiped?1:0);
            ward=null;Ward=null;
            wardBack=WardBack;
            // The door jumps while one hand is missing.
            Knock=1;Knocks++;untilKnock=FastKnock;
            Begin(Phase,Opening);
            return;
        }
        if(warden<0)return;
        if(Vector2.Distance(hero.Feet,palm)>WardNear || warden>0 && hero.SwingTime<=0)return;
        int usual=MathF.Abs(Habitual)>.1f?Math.Sign(Habitual):Side(Fighter),to=warden==2?usual:-usual;
        // The wipe goes over the stuck hand and the place from where it is struck.
        float middle=(palm.X+hero.Feet.X)/2;
        if(!Leaves(middle,hero.Feet))middle=hero.Feet.X;
        // No way out from here, so he waits for a better moment.
        if(!Leaves(middle,hero.Feet))return;
        Ward=new(Math.Clamp(middle-to*WardHalf,West,East),Math.Clamp(middle+to*WardHalf,West,East),to,0);
        wardAt=new(Ward.Value.X0+to*Wide,WardY);wardTime=Warning;wardWarning=new();wiped=false;
        warden=-1;bare=true;Wards++;
        foreach(var arm in arms)room.Used(arm,names[Cover]);
        Seen?.Invoke("covering hand");
    }
    void Sweep(StreetRun hero,float dt,Action<Vector2> hurt)
    {
        var swath=Dust.Value;
        int stop=Stop(way);
        // The hand lies in front of the pillar that will catch it.
        float y=stop>=0?Pillars[stop].Y+4:165;
        if(Time>0){
            palm=Glide(palm,new(240-way*65,y),dt*300);height=Math.Max(0,height-dt*50);
            Dust=swath with{Progress=1-Time/Warning};
            return;
        }
        palm=new(palm.X+way*SweepSpeed*dt,y);height=0;
        float end=SweepEnd(way);
        if((end-palm.X)*way<=0)palm=new(end,y);
        if(!swung && Math.Abs(hero.Feet.X-palm.X)<Wide){swung=true;hurt(new(palm.X-way*30,hero.Feet.Y));}
        if(palm.X!=end)return;
        Dust=null;
        Learned(swung);
        Open(Move.Caught);
    }
    void Withdraw(float dt){palm=Glide(palm,Poise(Fighter),dt*240);height=Math.Min(Raised,height+dt*70);}
    static Vector2 Glide(Vector2 a,Vector2 b,float step)=>Vector2.Distance(a,b)<=step?b:a+Vector2.Normalize(b-a)*step;
    /// <summary>Put the bodies that can be hit where the hands are drawn.</summary>
    void Place()
    {
        for(int i=0;i<6;i++){
            bool open=Phase==Move.Hold?i<2:Vulnerable && i==Fighter && !Wounded;
            arms[i].Below=!open || arms[i].Life<=0;
            arms[i].Recoil=default;
            arms[i].Enemy=i<2?Forearms[i]:i==Fighter?palm:Poise(i);
        }
    }
    const float PalmRadius=11;
    void Swings(StreetRun hero,Inventory gear)
    {
        bool Reaches(Vector2 at,float radius)
        {
            var d=at-hero.Feet;
            float length=d.Length();
            return hero.Hits(length<=radius+1?d*.5f:d*((length-radius)/length),gear);
        }
        foreach(var arm in arms){
            if(arm.Below || arm.HitThisSwing || !Reaches(arm.Enemy,PalmRadius))continue;
            arm.HitThisSwing=true;
            var away=arm.Enemy-hero.Feet;
            away=away.LengthSquared()<1?Vector2.UnitY:Vector2.Normalize(away);
            string weapon=gear.Item(Inventory.WeaponSlot);
            room.Damage(arm,away,room.Blow(hero,weapon,arm),0,false);
            room.Landed(arm,hero,weapon,away,true);
            return;
        }
        if(Glance>0 || arms.Any(a=>a.HitThisSwing))return;
        // Everything else turns the blade.
        var side=Flank(hero.Feet);
        bool hand=!Vulnerable && height<12 && Phase is Move.Reach or Move.Sweep && Reaches(palm,PalmRadius);
        if(!hand && !hero.Hits(side-hero.Feet,gear))return;
        Glance=GlanceSeconds;GlancePoint=hand?palm:side;
    }
    void StepDoor(float dt)
    {
        float wide=Phase switch{Move.Crack=>1,Move.Settle or Move.Hold or Move.Bow or Move.Farewell=>.3f,Move.Release or Move.Quiet=>2,_=>Ward!=null || wardBack>.3f?1.7f:Part==2?1:0};
        Door+=Math.Clamp(wide-Door,-dt*.8f,dt*2.5f);
        Knock=Math.Max(0,Knock-dt*4);
        if(Ending || Phase is Move.Quiet or Move.Settle or Move.Hold)return;
        untilKnock-=dt;
        if(untilKnock>0)return;
        untilKnock=Part==1?SlowKnock:FastKnock;
        Knock=1;Knocks++;
    }
}
