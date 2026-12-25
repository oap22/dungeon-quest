using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

/// <summary>Varkun, the star swallower. Nine stars that he drank still shine in him, and each one that is struck goes back to the sky.
/// Part 1: a gap in the stars dives through the room. Part 2: he lies around the heart and pulls tight. Part 3: he breathes in, and then out.</summary>
internal sealed class HeartTrial(Visit visit):Trial(visit),IBossFight
{
    // The numbers of the fight. All of them are first numbers: a playtest may change them.
    internal const int LightsPerPart=3,AllLights=9;
    /// <summary>In the last part ice covers each star. One blow of a hammer breaks it, and a sword needs two.</summary>
    const float LightLife=1,IcedLife=2;
    const float EarlyWarning=1.65f,LateWarning=1.35f,ColdWarning=1.95f,LateColdWarning=1.7f;
    /// <summary>Marked ground follows the traveller at first. For this long before the blow it stands still.</summary>
    const float DiveSet=.8f,FallSet=.72f,FollowSet=.85f;
    const float DiveLead=20,FallLead=24,ColdLead=30,FallGap=.6f;
    const float CrawlSeconds=2.3f,LeaveSeconds=.45f,Length=640,CrawlSpeed=26;
    const float TightSeconds=2.8f,LateTightSeconds=2.7f,LooseSeconds=.45f;
    const float SparkSeconds=1.15f,PullSeconds=1.9f,GapeSeconds=2.6f,LateGapeSeconds=2.1f,FreezeSeconds=.6f;
    /// <summary>After he has followed the steps he lies there for this long, with a warm star in him. Then he draws back.</summary>
    internal const float LieSeconds=2,LateLieSeconds=1.8f,BackSeconds=.45f;
    /// <summary>He lets go of a squeeze, or shuts his jaws, this soon when he is about to follow. Then nothing in him can be struck yet.</summary>
    const float LetGoSeconds=.35f;
    const float PullSpeed=72,LatePullSpeed=80;
    /// <summary>How long it is dark when he drinks a star.</summary>
    const float DarkSeconds=.7f;
    static float Ripe(float left,float length,float set)=>left>set?.75f*(length-left)/(length-set):.75f+.25f*(1-Math.Max(0,left)/set);

    internal enum Turn { Wake, Rest, Dark, Dive, Tail, Squeeze, Bite, Breathe, Freeze, Follow, Look, Quiet }
    internal Turn Now {get;private set;}
    /// <summary>Seconds until the blow. Below zero the blow has fallen.</summary>
    internal float Time {get;private set;}
    public int Part {get;private set;}=1;
    internal float Life {get;private set;}=AllLights;
    internal bool Late=>Rank>=2;
    public bool Alive=>Now!=Turn.Quiet;
    internal float Warning=>Late?LateWarning:EarlyWarning;

    /// <summary>A star that he drank. A blade can reach it only while it is warm.</summary>
    internal sealed class Light
    {
        internal readonly Foe Body=new(){Below=true};
        internal bool Warm,Gone;
        internal Vector2 At;
        /// <summary>Its place on the ring, from 0 to 1.</summary>
        internal float Turn;
    }
    internal Light[] Lights {get;private set;}=Array.Empty<Light>();
    /// <summary>Stars on their way back to the sky, with their age.</summary>
    internal readonly List<(Vector2 From,float Age)> Freed=new();
    internal int Returned {get;private set;}

    // ---- What the drawing needs
    /// <summary>The heart beats once in this time.</summary>
    internal float Beat {get;private set;}
    /// <summary>0 with all stars open, 1 with all of them shut. Never while an attack is on its way.</summary>
    internal float Dark {get;private set;}
    /// <summary>The fire in the forges.</summary>
    internal float Heat {get;private set;}=1;
    internal Vector2 From {get;private set;}
    internal Vector2 To {get;private set;}
    /// <summary>How far his head has come along the lane.</summary>
    internal float Head {get;private set;}
    internal bool Through=>Now==Turn.Dive && Time<=.2f;
    internal float DiveProgress=>Ripe(Time,Warning,DiveSet);
    /// <summary>The side that closes: 1 right, 2 bottom, 3 left.</summary>
    internal int Side {get;private set;}=1;
    internal float Shut {get;private set;}
    internal float SqueezeProgress=>Now==Turn.Squeeze && Time>0?1-Time/Warning:0;
    /// <summary>In the last part his head hangs over one corner: -1 looks west from the east corner, 1 looks east.</summary>
    internal int Corner {get;private set;}=-1;
    internal const float Tilt=.51f;
    internal static Vector2 Neck(int corner)=>new(240-corner*152,58);
    static Vector2 MouthOf(Vector2 neck,int side)=>neck+new Vector2(side*(66*MathF.Cos(Tilt)-14*MathF.Sin(Tilt)),66*MathF.Sin(Tilt)+14*MathF.Cos(Tilt));
    internal Vector2 Mouth=>MouthOf(Neck(Corner),Corner);
    internal Vector2 Aim {get;private set;}
    /// <summary>He pulls the air in, and everything with it.</summary>
    internal bool Pulling=>Now==Turn.Breathe && Time<=PullSeconds && Time>0;
    internal bool Sparks=>Now==Turn.Breathe && Time>0;
    /// <summary>His jaw stays open after he has breathed in.</summary>
    internal bool Gaping=>Now==Turn.Breathe && Time<=0;
    internal float ColdProgress=>Now!=Turn.Freeze?0:Time>0?1-Time/coldLength:1.1f;
    internal float GulpProgress=>1-Math.Max(0,Time)/(SparkSeconds+PullSeconds);
    internal const float GulpWide=46,GulpDeep=34;
    internal static bool Round(Vector2 p,Vector2 at,float wide,float deep)=>new Vector2((p.X-at.X)/wide,(p.Y-at.Y)/deep).LengthSquared()<1;
    internal bool Gulps(Vector2 p)=>Round(p,Mouth,GulpWide,GulpDeep);

    /// <summary>Something that falls on one spot: the tip of his tail in part 1, his jaws in part 2.</summary>
    internal sealed class Fall
    {
        internal Vector2 At;internal float Time,Length;internal FoeMind.Move Move;internal bool Jaws;
        internal bool Down=>Time<=0;
        internal float Progress=>Ripe(Time,Length,FallSet);
        internal float Wide=>Jaws?38:30;
        internal float Deep=>Jaws?25:18.6f;
        internal bool Covers(Vector2 p)=>Round(p,At,Wide,Deep);
    }
    internal readonly List<Fall> Falls=new();
    internal const float FallenSeconds=.55f;
    internal Fall Jaws=>Falls.Find(f=>f.Jaws);

    /// <summary>The warm steps that he follows, from the oldest to a little past the feet.</summary>
    internal List<Vector2> Steps {get;private set;}
    internal float FollowProgress=>Ripe(Time,Warning,FollowSet);
    /// <summary>How far along the steps his head has come, from 0 to 1. He draws back the same way.</summary>
    internal float Along=>Now!=Turn.Follow || Time>.2f?0:Time>0?1-Time/.2f:Math.Clamp(1-(-Time-Lie)/BackSeconds,0,1);
    /// <summary>The same object from the first warm print until he has drawn back.</summary>
    internal FoeMind.Move Trail {get;private set;}
    float Lie=>Late?LateLieSeconds:LieSeconds;
    readonly WarmSteps walked=new();

    Foe wyrm;
    int falling,last=-1,row;
    float next,coldLength=1,since=2,lightAt;
    bool struck,harmed,swinging,tapped,shown,goes;
    Action after;
    FoeMind.Move turn,lane,lead,side,pause,again;
    readonly BlowBook blows=new();

    // ---- The mind
    internal const int HeadTurn=0,HeadLane=1,HeadLead=2,HeadSide=3,HeadPause=4,HeadCorner=5,HeadAgain=6;
    /// <summary>Turn: two for each part. Lane: the way of a dive. Lead: at the feet, a step one way, or a step the other way.
    /// Side: which side of the ring closes. Pause: how long he waits, and so where in your rhythm he begins. Corner: where he hangs his head.
    /// Again: after a dive, a squeeze or a breath in that missed he shows a star at once, or he first follows the warm steps of the traveller.</summary>
    internal static readonly MindPlan Plan=new("Varkun","varkun",12,("Turn",6),("Lane",4),("Lead",3),("Side",3),("Pause",3),("Corner",2),("Again",2)){Sharp=true};
    static readonly string[] turns={"Dive","Tail","Squeeze","Bite","Breath","Cold"};
    /// <summary>The name of the follow-up, for the Cut Name.</summary>
    internal const string Following="Warm Steps";
    public FoeMind Mind {get;private set;}
    float[] Look()
    {
        var hero=World.Hero;
        var feet=hero.Feet;
        float angle=hero.Walks*MathF.PI/4;
        return new[]{(feet.X-240)/200,(feet.Y-170)/90,hero.Hearts/hero.MaxHearts*2-1,Part-2,Late?1:-1,Lights.Count(l=>!l.Gone)-2,
            hero.Moving?MathF.Cos(angle):0,hero.Moving?MathF.Sin(angle):0,Math.Clamp(since,0,4)/2-1,last/2.5f-1,
            Math.Min(1,HeartRing.Anvils.Min(a=>Vector2.Distance(a,feet))/60-1),hero.GuardHeld?1:-1};
    }

    // ---- What a simulated player reads
    public Vector2? Target=>Lights.Where(l=>l.Warm).Select(l=>(Vector2?)l.Body.Enemy).MinBy(p=>Vector2.DistanceSquared(p.Value,World.Hero.Feet));
    public Vector2 Post
    {
        get{
            if(Part==2 && Now==Turn.Squeeze && Next!=null){
                // The star runs to the side that closes, so a good player waits in front of it.
                Span<float> shut=stackalloc float[4];
                shut[Side]=1;
                var at=HeartRing.At(middles[Side],shut);
                return at+Vector2.Normalize(new Vector2(240,172)-at)*44;
            }
            if(Part<3)return new(240,178);
            if(!Sparks && Now!=Turn.Freeze)return new(240,196);
            // Behind the nearest anvil that is not in front of his teeth.
            var mouth=Mouth;
            return HeartRing.Anvils.Where(a=>Vector2.Distance(a,mouth)>80).Select(a=>a+new Vector2(0,3)+Vector2.Normalize(a-mouth)*27)
                .MinBy(p=>Vector2.DistanceSquared(p,World.Hero.Feet));
        }
    }
    /// <summary>The way to a place, or to the side of an anvil that stands between.</summary>
    public Vector2 Path(Vector2 from,Vector2 to)
    {
        if(Now==Turn.Dive && Time<=0 && Target==to){
            // He is a wall that slides. Run along him to the ground beside the star, a little ahead of it.
            var run=Vector2.Normalize(To-From);
            var across=new Vector2(-run.Y,run.X);
            float side=Vector2.Dot(from-From,across)<0?-1:1;
            var beside=to+run*4+across*side*(HeartRing.Body+.5f);
            if(MathF.Abs(Vector2.Dot(from-to,run))>6 && Floor(beside)==beside)to=beside;
        }
        foreach(var anvil in HeartRing.Anvils){
            // Seen in the measure of the anvil, its foot is a circle of size 1.
            var foot=anvil+new Vector2(0,2);
            Vector2 a=(from-foot)/AnvilSize,b=(to-foot)/AnvilSize,line=b-a;
            // Whoever wants the anvil itself walks up to it.
            if(line.LengthSquared()<.0001f || b.Length()<1.1f)continue;
            var near=a+line*Math.Clamp(-Vector2.Dot(a,line)/line.LengthSquared(),0,1);
            if(near.Length()>=1.04f)continue;
            var side=Vector2.Normalize(new Vector2(-line.Y,line.X));
            if(Vector2.Dot(side,near)<0)side=-side;
            return foot+side*2*AnvilSize;
        }
        return to;
    }
    public IEnumerable<Threat> Threats()
    {
        foreach(var fall in Falls)if(!fall.Down)yield return new(fall,fall.Covers,fall.Time);
        if(Now==Turn.Dive && Time>0)yield return new(lane,p=>HeartRing.Lane(p,From,To),Time);
        if(Now==Turn.Squeeze && Time>0)yield return new(side,p=>HeartRing.Takes(Side,p),Time);
        if(Now==Turn.Follow && Time>0){var line=Steps;yield return new(Trail,p=>WarmSteps.Covers(line,p),Time);}
        if(Sparks)yield return new(turn,Gulps,Time);
        if(Now==Turn.Freeze && !struck){var mouth=Mouth;var aim=Aim;yield return new(lead,p=>HeartRing.Cold(p,mouth,aim),Math.Max(0,Time));}
    }

    // ---- The floor
    static readonly Vector2 AnvilSize=new(21,15);
    /// <summary>Nobody walks into the sky below the heart, or through an anvil.</summary>
    internal static Vector2 Floor(Vector2 p)
    {
        p=Visit.FloorPoint(p);
        foreach(var anvil in HeartRing.Anvils){
            var size=AnvilSize;
            var d=(p-anvil-new Vector2(0,2))/size;
            if(d.LengthSquared()>=1)continue;
            p=anvil+new Vector2(0,2)+(d.LengthSquared()<.0001f?Vector2.UnitY:Vector2.Normalize(d))*1.002f*size;
        }
        var bay=new Vector2(240,8);
        const float wide=101;
        if(Vector2.DistanceSquared(p,bay)<wide*wide){
            var way=p-bay;
            if(way.Y<3)way.Y=3;
            p=Visit.FloorPoint(bay+Vector2.Normalize(way)*wide*1.001f);
        }
        return p;
    }
    /// <summary>The floor while he lies on a part of it.</summary>
    Vector2 Free(Vector2 p)
    {
        p=Floor(p);
        if(Part==2 && Shut>0){
            var middle=new Vector2(240,172);
            for(int i=0;i<60 && HeartRing.Holds(Side,Shut,p);i++)p+=Vector2.Normalize(middle-p)*3;
        }else if(Now==Turn.Follow && Time<=0 && -Time<Lie){
            return Beside(p);
        }else if(Now==Turn.Dive && Time<=0 && Head>0){
            var way=Vector2.Normalize(To-From);
            float along=Vector2.Dot(p-From,way);
            if(along>Head || along<Head-Length+80)return p;
            var across=new Vector2(-way.Y,way.X);
            float off=Vector2.Dot(p-From,across);
            if(MathF.Abs(off)>=HeartRing.Body)return p;
            float sign=off<0?-1:1;
            var out_=Floor(p+across*(sign*HeartRing.Body-off));
            if(MathF.Abs(Vector2.Dot(out_-From,across))<HeartRing.Body-1)out_=Floor(p+across*(-sign*HeartRing.Body-off));
            return out_;
        }
        return p;
    }

    /// <summary>He lies on the steps like a wall. Whoever is on them goes to the nearer free side.</summary>
    Vector2 Beside(Vector2 p)
    {
        var (at,_,off)=WarmSteps.Nearest(Steps,p);
        if(off>=HeartRing.Body)return p;
        var out_=off<.01f?Vector2.UnitX:(p-at)/off;
        foreach(float far in new[]{HeartRing.Body+.1f,HeartRing.Body+9,HeartRing.Body+24})foreach(float turn in new[]{0,.6f,-.6f,MathF.PI,1.3f,-1.3f}){
            var way=new Vector2(out_.X*MathF.Cos(turn)-out_.Y*MathF.Sin(turn),out_.X*MathF.Sin(turn)+out_.Y*MathF.Cos(turn));
            var to=at+way*far;
            if(Floor(to)==to && WarmSteps.Nearest(Steps,to).Off>=HeartRing.Body)return to;
        }
        return p;
    }

    internal override void Start(bool cleared)
    {
        Battle.Boundary=Floor;
        if(cleared){Life=0;Returned=AllLights;Now=Turn.Quiet;Part=3;return;}
        Battle.Boundary=Free;
        wyrm=new(){Enemy=HeartRing.Heart,Below=true};
        Mind=new(World,Plan,Look);
        blows.Landed=blow=>{
            Mind.Note(Habit.Stands,World.Hero.Moving?-1:1);
            Mind.Note(Habit.Swings,blow.Gap<.75f?1:-1);
        };
        Enter(1);
        Begin(Turn.Wake,1.1f);
    }
    /// <summary>A new part: three stars that he still holds.</summary>
    void Enter(int part)
    {
        Part=part;
        walked.Clear();
        last=-1;row=0;
        Lights=Enumerable.Range(0,LightsPerPart).Select(i=>new Light{Turn=.3f+i*.2f}).ToArray();
        foreach(var one in Lights){one.Body.Life=part==3?IcedLife:LightLife;one.Body.Enemy=HeartRing.Heart;one.Body.LastAttack=wyrm.LastAttack;}
        Battle.Foes=new[]{wyrm}.Concat(Lights.Select(l=>l.Body)).ToArray();
        Tally();
    }
    void Tally()
    {
        Life=(3-Part)*LightsPerPart+Lights.Sum(l=>l.Gone?0:Math.Max(0,l.Body.Life)/(Part==3?IcedLife:LightLife));
        wyrm.Life=Life;
    }
    internal override string[] Parts=>parts;
    static readonly string[] parts={"Part 1: a gap in the stars","Part 2: around the heart","Part 3: the breath"};
    internal override void SkipTo(int part)=>Skip(part+1);
    public void Skip(int part)
    {
        if(part<2)return;
        Returned=(part-1)*LightsPerPart;
        Enter(part);
        Begin(Turn.Rest,1);
    }
    internal override bool SignatureAllowed(Foe foe)=>Array.Exists(Lights,l=>l.Body==foe && l.Warm);

    /// <summary>Where he thinks the traveller is.</summary>
    Vector2 Eye=>Battle.Seen(World.Hero.Feet);
    void Begin(Turn what,float seconds){Now=what;Time=seconds;}

    internal override void Tick(StreetRun hero,Inventory gear,float dt)
    {
        Heat=Math.Clamp(Heat+(Now==Turn.Quiet || Part<3?dt*.8f:Pulling?-dt*.5f:0),0,1);
        for(int i=Freed.Count-1;i>=0;i--){
            Freed[i]=(Freed[i].From,Freed[i].Age+dt);
            if(Freed[i].Age>1.6f)Freed.RemoveAt(i);
        }
        Beat=(Beat+dt*(Part==2?.8f:.55f))%1;
        if(Now==Turn.Quiet){Dark=Math.Max(0,Dark-dt*4);return;}
        // Something other than the blade may end him. Then the whole fight stops.
        if(wyrm.Life<=0){
            if(Now!=Turn.Look)Finish();
            End();
            return;
        }
        if(dt<=0){Blades();return;}
        Time-=dt;
        since+=dt;
        if(hero.SwingTime>0 && !swinging)since=0;
        swinging=hero.SwingTime>0;
        foreach(var foe in Battle.Foes)foe.Flash=Math.Max(0,foe.Flash-dt);
        Dark=Math.Clamp(Dark+(Now==Turn.Dark?dt*5:-dt*5),0,1);
        if(Now==Turn.Look){
            Shut=Math.Max(0,Shut-dt/LooseSeconds);
            if(Time<=0)End();
            return;
        }
        // The Cut Name marks the star that was struck. The name is his.
        foreach(var one in Lights){
            one.Body.LastAttack=wyrm.LastAttack;
            if(one.Body.CutTime>wyrm.CutTime)(wyrm.Cut,wyrm.CutTime)=(one.Body.Cut,one.Body.CutTime);
        }
        Blades();
        blows.Watch(hero,gear,Battle.Foes,dt);
        if(Now==Turn.Look)return;
        walked.Add(Eye);
        StepFalls(hero,dt);
        switch(Now){
            case Turn.Wake or Turn.Rest:
                if(Time<=0)Choose();
                break;
            case Turn.Dark:
                if(Time<=0){var then=after;after=null;then();}
                break;
            case Turn.Dive:Dive(hero,dt);break;
            case Turn.Tail or Turn.Bite:
                if(falling<=0 && Falls.Count==0)EndTurn();
                break;
            case Turn.Squeeze:Squeeze(hero,dt);break;
            case Turn.Breathe:Breathe(hero,dt);break;
            case Turn.Freeze:Freeze(hero);break;
            case Turn.Follow:Follow(hero);break;
        }
    }

    // ---- The traveller's blade
    void Blades()
    {
        foreach(var one in Lights){
            if(one.Gone)continue;
            if(one.Warm)Strike(one.Body);
            // Poison works on when he is out of reach, so look at the life and not at the blow.
            if(one.Body.Life<=0)Free(one);
        }
        Tally();
        if(Lights.All(l=>l.Gone)){
            if(Part==3)Finish();
            else if(Now==Turn.Rest){int part=Part+1;Hide(()=>{Enter(part);Begin(Turn.Rest,.6f);});}
        }
    }
    /// <summary>The star goes back to the sky.</summary>
    void Free(Light one)
    {
        Freed.Add((one.Body.Enemy,0));
        one.Gone=true;one.Warm=false;one.Body.Life=0;one.Body.Below=true;
        Returned++;
        // He lets go at once. An attack that is still on its way is never cut short.
        if(Time>0)return;
        if(Now==Turn.Dive)Time=Math.Min(Time,-CrawlSeconds);
        if(Now==Turn.Squeeze)Time=Math.Min(Time,-Tight);
        if(Now==Turn.Breathe)Time=Math.Min(Time,.25f-Gape);
        if(Now==Turn.Follow)Time=Math.Min(Time,-Lie);
    }
    void Show(Light one,Vector2 at)
    {
        one.At=one.Body.Enemy=at;
        one.Body.Recoil=default;
        one.Warm=true;one.Body.Below=false;
    }
    void Cool(){foreach(var one in Lights){one.Warm=false;one.Body.Below=true;}}
    Light Next=>Array.Find(Lights,l=>!l.Gone);

    // ---- What comes next
    /// <summary>He drinks a star. For less than a second it is dark, and nothing attacks.</summary>
    void Hide(Action then)
    {
        Cool();Falls.Clear();falling=0;
        after=then;
        Begin(Turn.Dark,DarkSeconds);
    }
    void Choose()
    {
        // Nobody is there to attack.
        if(Battle.Unseen)return;
        struck=harmed=tapped=shown=goes=false;
        int first=(Part-1)*2;
        // The turn that shows a star may come twice in a row. The other one never does.
        bool Mine(int pick)=>pick/2==Part-1 && !Battle.Banned(turns[pick]);
        bool Fresh(int pick)=>Mine(pick) && (pick!=last || pick==first && row<2);
        if(!Mine(first) && !Mine(first+1))return;
        turn=Mind.Choose(HeadTurn,Fresh(first) || Fresh(first+1)?Fresh:Mine);
        Battle.Used(turns[turn.Pick]);
        row=turn.Pick==last?row+1:1;
        last=turn.Pick;
        switch(turn.Pick){
            case 0:
                lane=Mind.Choose(HeadLane);lead=Mind.Choose(HeadLead);
                (east,Head)=(Eye.X<240?-1:1,0);
                Lay();
                Begin(Turn.Dive,Warning);
                break;
            case 1:falling=Late?4:3;next=0;Begin(Turn.Tail,0);break;
            case 2:
                side=Mind.Choose(HeadSide);
                Side=side.Pick+1;
                Begin(Turn.Squeeze,Warning);
                break;
            case 3:falling=2;next=0;Begin(Turn.Bite,0);break;
            default:
                corner=Mind.Choose(HeadCorner);
                int to=corner.Pick==0?-1:1;
                if(to==Corner)Open();else Hide(()=>{Corner=to;Open();});
                break;
        }
    }
    /// <summary>The same object for one attack, with all that belongs to it.</summary>
    internal FoeMind.Move Attack=>turn;
    FoeMind.Move corner;
    int east=1;
    void Open()
    {
        if(turn.Pick==4){Begin(Turn.Breathe,SparkSeconds+PullSeconds);return;}
        lead=Mind.Choose(HeadLead);
        var to=Eye-Mouth;
        var across=Vector2.Normalize(new Vector2(-to.Y,to.X)+new Vector2(.001f,0));
        Aim=Eye+across*Lead(lead.Pick,ColdLead);
        coldLength=Late?LateColdWarning:ColdWarning;
        Begin(Turn.Freeze,coldLength);
    }
    static float Lead(int pick,float far)=>pick==0?0:pick==1?-far:far;
    void EndTurn()
    {
        Cool();
        Mind.Result(turn,harmed?1:0);
        // The wait before an attack is judged by that attack.
        Mind.Result(pause,harmed?1:0);
        turn=null;
        pause=Mind.Choose(HeadPause);
        Begin(Turn.Rest,(Part==1?.35f:.3f)+pause.Pick*.4f);
    }

    // ---- In every part: the warm steps
    /// <summary>One of the three attacks that end with an open star has missed. Does he lie open now, or does he follow first? So there is never an opening more or less.
    /// He never follows twice, because this is asked only after his own attack.</summary>
    bool Goes()
    {
        if(Battle.Unseen || Battle.Banned(Following) || !walked.Enough || Next==null)return false;
        again=Mind.Choose(HeadAgain);
        if(again.Pick==1)return true;
        Mind.Result(again,0);
        again=null;
        return false;
    }
    void Follow()
    {
        // His name was cut in the meantime, or the traveller is hidden now.
        if(Battle.Unseen || Battle.Banned(Following)){again=null;EndTurn();return;}
        Battle.Used(Following);
        struck=false;
        Trail=again;
        lead=Mind.Choose(HeadLead);
        Steps=walked.Line(Eye,Bend,Floor);
        Begin(Turn.Follow,Warning);
    }
    int Bend=>lead.Pick==0?0:lead.Pick==1?-1:1;
    void Follow(StreetRun hero)
    {
        if(Time>FollowSet)Steps=walked.Line(Eye,Bend,Floor);
        if(Time>0)return;
        if(!struck){
            struck=true;
            bool hit=WarmSteps.Covers(Steps,hero.Feet);
            if(hit){Hit(hero.Feet-Vector2.Normalize(Steps[^1]-Steps[^3])*20);harmed=true;}
            Mind.Result(lead,hit?1:0);Mind.Result(again,hit?1:0);
            lead=again=null;
            if(Next is {} star)Show(star,Bared(hero.Feet));
        }
        if(-Time>=Lie)Cool();
        if(-Time>=Lie+BackSeconds)EndTurn();
    }
    /// <summary>The warm star is where the traveller can walk up to it in a straight line, and in his neck if one such place is there.</summary>
    Vector2 Bared(Vector2 feet)
    {
        float length=WarmSteps.Length(Steps),best=float.MaxValue;
        var at=WarmSteps.Nearest(Steps,feet).At;
        for(float along=6;along<length-6;along+=5){
            var p=WarmSteps.At(Steps,along);
            var to=feet-p;
            var stand=p+(to.LengthSquared()<1?Vector2.UnitY:Vector2.Normalize(to))*(HeartRing.Body+3);
            bool open=true;
            for(int i=0;i<=8 && open;i++){
                var q=Vector2.Lerp(stand,feet,i/8f);
                // The traveller may stand on him still, and is pushed off.
                open=Floor(q)==q && (WarmSteps.Nearest(Steps,q).Off>=HeartRing.Body || i==8);
            }
            float cost=to.Length()+(along>length-NeckBack?40:0);
            if(open && cost<best){best=cost;at=p;}
        }
        return at;
    }
    /// <summary>His neck ends this far before the end of the steps, and his skull lies on the rest.</summary>
    internal const float NeckBack=64;

    // ---- Part 1: the gap
    static readonly Vector2[] lanes={new(1,0),new(.12f,1),Vector2.Normalize(new(1,.55f)),Vector2.Normalize(new(1,-.55f))};
    const float Reach=360;
    void Lay()
    {
        var way=lanes[lane.Pick];
        if(way.X>.5f)way*=east;
        var middle=Eye+new Vector2(-way.Y,way.X)*Lead(lead.Pick,DiveLead);
        From=middle-way*Reach;To=middle+way*Reach;
    }
    void Dive(StreetRun hero,float dt)
    {
        if(Time>DiveSet)Lay();
        // His head bursts out of the dark just before it reaches the middle of the lane.
        if(Time>.2f)return;
        if(Time>0){Head=Reach*(1-Time/.2f);return;}
        if(!struck){
            struck=true;
            bool hit=HeartRing.Lane(hero.Feet,From,To);
            var way=Vector2.Normalize(To-From);
            if(hit){Hit(hero.Feet-way*20);harmed=true;}
            float off=hero.Feet.X-lead.From.X;
            if(MathF.Abs(off)>10)Mind.Note(Habit.DodgeSide,off/24);
            Mind.Result(lane,hit?1:0);Mind.Result(lead,hit?1:0);
            lead=null;
            goes=!hit && Goes();
            if(!goes)Warm(hero.Feet,way);
        }
        float gone=-Time;
        if(goes){
            // He is through at once, and shows no star yet.
            Head=Reach+gone*2200;
            if(gone>LeaveSeconds){Head=0;Follow();}
            return;
        }
        if(gone<CrawlSeconds){
            // Most of him is through at once. Then he slides, and one star passes the edge of the floor.
            Head=Reach+Math.Min(gone/.2f,1)*(Length-Reach)+gone*CrawlSpeed;
            if(!tapped && gone>.5f && (Late || Lights.Count(l=>!l.Gone)==1) && !Battle.Banned("Tail")){tapped=true;Battle.Used("Tail");Drop(false);}
        }else{
            Cool();
            Head+=1700*dt;
            if(gone>CrawlSeconds+LeaveSeconds){Head=0;if(Falls.Count==0)EndTurn();}
        }
        var run=Vector2.Normalize(To-From);
        // It can be reached once he slides.
        if(gone is >.2f and <CrawlSeconds && Next is {Warm:false} star && !shown){shown=true;Show(star,From+run*(Head-lightAt));}
        foreach(var one in Lights)if(one.Warm)one.At=one.Body.Enemy=From+run*(Head-lightAt);
    }
    /// <summary>One star glows near the traveller, where they can stand beside it.</summary>
    void Warm(Vector2 feet,Vector2 way)
    {
        var across=new Vector2(-way.Y,way.X);
        float along=Vector2.Dot(feet-From,way),best=float.MaxValue,at=Reach;
        float mark=Vector2.Dot(feet-From,across)<0?-1:1;
        for(float t=60;t<Length;t+=6){
            bool Stands(float far){var p=From+way*(t+far)+across*mark*27;return Floor(p)==p;}
            if(!Stands(0) || !Stands(CrawlSpeed*CrawlSeconds))continue;
            float cost=MathF.Abs(MathF.Abs(t-along)-46);
            if(cost<best){best=cost;at=t;}
        }
        lightAt=Length-at;
    }
    void StepFalls(StreetRun hero,float dt)
    {
        next-=dt;
        if(falling>0 && next<=0 && !Battle.Unseen){falling--;next=Part==2?1.15f:FallGap;Drop(Part==2);}
        foreach(var one in Falls){
            bool before=one.Down;
            one.Time-=dt;
            if(one.Time>FallSet)one.At=FallAt(one.Move);
            if(before || !one.Down)continue;
            bool hit=one.Covers(hero.Feet);
            if(hit){Hit(one.At+new Vector2(0,-12),one.Jaws?1:2/3f);harmed=true;}
            float off=hero.Feet.X-one.At.X;
            if(MathF.Abs(off)>8)Mind.Note(Habit.StepSide,off/24);
            Mind.Note(Habit.Distance,Vector2.Distance(hero.Feet,HeartRing.Heart)/90-1.4f);
            Mind.Result(one.Move,hit?1:0);
        }
        Falls.RemoveAll(f=>f.Time<-FallenSeconds);
    }
    void Drop(bool jaws)
    {
        var move=Mind.Choose(HeadLead);
        Falls.Add(new(){Move=move,At=FallAt(move),Time=Warning,Length=Warning,Jaws=jaws});
    }
    Vector2 FallAt(FoeMind.Move move)=>Floor(Eye+new Vector2(Lead(move.Pick,FallLead),0));

    // ---- Part 2: the ring
    /// <summary>The middle of each side, as a turn on the ring.</summary>
    static readonly float[] middles={0,.25f,.5f,.75f};
    float Tight=>Late?LateTightSeconds:TightSeconds;
    void Squeeze(StreetRun hero,float dt)
    {
        var star=Next;
        // The star runs along inside him to the side that closes.
        if(star!=null){
            float goal=middles[Side]+Math.Clamp(Side==2?(240-hero.Feet.X)/900:(hero.Feet.Y-150)/700*(Side==1?1:-1),-.07f,.07f);
            if(Time>0)star.Turn+=Math.Clamp(goal-star.Turn,-dt*.55f,dt*.55f);
        }
        if(Time>0)return;
        if(!struck){
            struck=true;
            bool hit=HeartRing.Takes(Side,hero.Feet);
            if(hit){Hit(hero.Feet+Vector2.Normalize(hero.Feet-new Vector2(240,172))*20);harmed=true;}
            Mind.Note(Habit.Walls,MathF.Abs(hero.Feet.X-240)>130 || hero.Feet.Y>215?1:-1);
            Mind.Result(side,hit?1:0);
            goes=!hit && Goes();
        }
        float gone=-Time;
        bool tight=gone<(goes?LetGoSeconds:Tight);
        Shut=Math.Clamp(Shut+(tight?dt/.14f:-dt/LooseSeconds),0,1);
        if(tight && Shut==1 && star!=null && !goes){
            Span<float> shut=stackalloc float[4];
            shut[Side]=1;
            var at=HeartRing.At(star.Turn,shut);
            if(!star.Warm)Show(star,at);
            star.At=star.Body.Enemy=at;
            if(!tapped && gone>1 && Late && row==1 && !Battle.Banned("Bite")){tapped=true;Battle.Used("Bite");Drop(true);}
        }else Cool();
        if(!tight && Shut==0 && Falls.Count==0){if(goes)Follow();else EndTurn();}
    }

    // ---- Part 3: the breath
    float Gape=>Late?LateGapeSeconds:GapeSeconds;
    void Breathe(StreetRun hero,float dt)
    {
        var mouth=Mouth;
        if(Pulling && !HeartRing.Shade(hero.Feet,mouth) && Vector2.Distance(hero.Feet,mouth)>12)hero.PullTo(mouth,(Late?LatePullSpeed:PullSpeed)*dt);
        if(Time>0)return;
        if(!struck){
            struck=true;
            bool hit=Gulps(hero.Feet);
            if(hit){Hit(mouth);harmed=true;}
            Mind.Note(Habit.Distance,Vector2.Distance(hero.Feet,mouth)/80-1);
            Mind.Note(Habit.Walls,HeartRing.Shade(hero.Feet,mouth)?1:-1);
            Mind.Result(corner,hit?1:0);corner=null;
            goes=!hit && Goes();
            if(!goes && Next is {} one)Show(one,mouth);
        }
        if(goes){if(-Time>=LetGoSeconds)Follow();}
        else if(-Time>=Gape)EndTurn();
    }
    void Freeze(StreetRun hero)
    {
        if(Time>0)return;
        if(!struck && HeartRing.Cold(hero.Feet,Mouth,Aim)){struck=harmed=true;Hit(Mouth);}
        if(-Time<FreezeSeconds)return;
        Mind.Note(Habit.Walls,HeartRing.Shade(hero.Feet,Mouth)?1:-1);
        Mind.Result(lead,harmed?1:0);Mind.Result(corner,harmed?1:0);
        lead=corner=null;
        EndTurn();
    }

    void Finish()
    {
        Cool();Falls.Clear();falling=0;
        foreach(var one in Lights){one.Gone=true;one.Body.Life=0;}
        Returned=AllLights;
        Life=wyrm.Life=.1f;
        turn=lane=lead=side=corner=again=null;
        // He lets go, and lies still. Every star that he drank is back.
        Begin(Turn.Look,2.6f);
    }
    void End()
    {
        Life=0;
        foreach(var foe in Battle.Foes)foe.Life=0;
        Battle.Boundary=Floor;
        Shut=0;
        Now=Turn.Quiet;
    }
}
