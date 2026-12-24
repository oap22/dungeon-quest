using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

/// <summary>One strike in the dark place. The floor shows all of it before it lands.</summary>
internal sealed class Blow
{
    internal enum Form { Lane, Disc, Ring, Cross, Still, Reach }
    internal Form Kind;
    /// <summary>Lane: where it starts and where it goes. Disc, Ring and Cross use At.</summary>
    internal Vector2 From,Aim,At;
    internal float Low,High,Length,Radius;
    internal float Warn,Time;
    /// <summary>The first guardian's own reach. The line follows the feet until just before the hand comes.</summary>
    internal LongReach Hand;
    /// <summary>Open fingers. The line shows a path that the hand will not take.</summary>
    internal bool False=>Hand?.Open==true;
    /// <summary>Two hands close on the traveller. A shield does not help.</summary>
    internal bool Grab;
    internal bool Landed;
    internal Vector2 Started;
    /// <summary>Marked ground follows the traveller at first, as it did in the guardian's own fight.</summary>
    internal Action<Blow> Follow;
    /// <summary>For this long before the blow it stands still.</summary>
    internal const float Set=.8f;
    /// <summary>Where the traveller stood when the watching began. A step this small is forgiven.</summary>
    internal Vector2? Anchor;
    internal const float Slip=6;
    /// <summary>How long a held breath looks for somebody who moves.</summary>
    internal const float Watch=1.2f;
    internal const float After=.2f;
    internal const float CrossWidth=17;
    internal bool Watching=>Kind==Form.Still && Time>=Warn && !Landed;
    internal bool Done=>Landed && Time>=(Kind==Form.Reach?ended:Warn+(Kind==Form.Still?Watch:0))+After;
    /// <summary>The time when a reach came to its end.</summary>
    internal float ended;
    internal bool Covers(Vector2 p)
    {
        switch(Kind){
            case Form.Lane:
                var d=p-From;
                float along=Vector2.Dot(d,Aim),across=Vector2.Dot(d,new(-Aim.Y,Aim.X));
                return along>=-8 && along<=Length && across>=Low && across<=High;
            case Form.Disc:return Vector2.Distance(p,At)<Radius;
            case Form.Reach:return LongReach.Gap(p,Hand.From,Hand.To)<LongReach.HalfWidth;
            // The floor closes in from the edge. Only the middle of the ring is safe.
            case Form.Ring:return Vector2.Distance(p,At)>Radius;
            case Form.Cross:return Math.Abs(p.X-At.X)<CrossWidth || Math.Abs(p.Y-At.Y)<CrossWidth;
            default:return true;
        }
    }
}

/// <summary>The last fight. It has the place where the traveller lost, what it ate, and the traveller it ate.</summary>
/// <remarks>
/// It cannot be killed. Its wounds close. The seven hearts go back to the seven, one by one, and with each heart it forgets
/// one habit and is held a little better. With the last heart it forgets the traveller and sleeps.
/// </remarks>
internal sealed class Below
{
    internal enum Part { Walk, Shapes, You, Give, Asleep }
    internal const int Count=7,ShapeCount=3;
    internal static readonly string[] Guardians={"Aldren","Sylvaran","Varkun","Nerath","Azhar","Ylvara","Caelan"};
    // Names for the places in the list above.
    internal const int Door=0,Roots=1,Heat=2,Arms=3,Names=4,Ice=5,Lock=6;
    internal static readonly Vector2 Middle=new(240,150),Entrance=new(240,790);
    internal const float FloorX=186,FloorY=96;
    internal const float HoldSeconds=2.1f,KneelSeconds=4,AsleepSeconds=13,FallSeconds=2.6f;
    internal const float YouLife=14,GiveLife=6,ShapeLife=6;
    /// <summary>No strike lands sooner than this after the floor shows it.</summary>
    internal const float LeastWarning=.7f;
    const float ReachWarning=1.1f;

    readonly Visit world;
    readonly StreetRun hero;
    readonly Inventory gear;
    internal readonly Encounter Battle;
    internal Part Now {get;private set;}
    /// <summary>Time in this part.</summary>
    internal float Time {get;private set;}
    internal bool[] Given {get;private set;}=new bool[Count];
    internal int Returned=>Given.Count(g=>g);
    /// <summary>The seven lights go out when the traveller stands between them.</summary>
    internal float LightsOut {get;private set;}
    /// <summary>The three guardians that hurt the traveller most, the worst one last.</summary>
    internal readonly int[] Worst;
    internal int ShapeIndex {get;private set;}
    /// <summary>The guardian whose shape stands on the floor, or -1.</summary>
    internal int Shape {get;private set;}=-1;
    internal Vector2 ShapeAt {get;private set;}
    /// <summary>0 while it is under the floor, 1 when it stands.</summary>
    internal float ShapeUp {get;private set;}
    internal float ShapeFall {get;private set;}
    internal Blow Blow {get;private set;}
    /// <summary>The blow comes from a shape and not from the traveller's own likeness.</summary>
    internal bool ByShape {get;private set;}
    /// <summary>The light that goes dark for the strike of the last knight.</summary>
    internal int Candle {get;private set;}=-1;
    internal float Kneel {get;private set;}
    internal bool Kneeling=>Kneel>0;
    /// <summary>Its place under the floor, from 0 (stands) to 1 (gone).</summary>
    internal float Sunk {get;private set;}
    internal float Lean {get;private set;}
    internal int Facing {get;private set;}=2;
    internal bool Stepping {get;private set;}
    internal float Swing {get;private set;}
    /// <summary>Seconds in which the traveller feels for a mask on their own face.</summary>
    internal float OwnFace {get;private set;}
    internal const float FaceSeconds=1.6f;
    /// <summary>With the rapier, the likeness waits as well. Whoever swings first gives it a blow to begin on.</summary>
    internal const float Patience=2.4f;
    float waited;
    /// <summary>The place where the traveller stands still, or -1, and how long.</summary>
    internal int Holding {get;private set;}=-1;
    internal float Held {get;private set;}
    /// <summary>The heart that just went back, and the time since then.</summary>
    internal int LastGiven {get;private set;}=-1;
    internal float SinceGiven {get;private set;}=99;
    internal string Voice {get;private set;}="";
    internal float VoiceTime {get;private set;}
    internal float Fall {get;private set;}
    internal bool Over=>Now==Part.Asleep && Time>=AsleepSeconds;

    enum Act { None, Cut, Lunge, Grab, Rise, Shape }
    Act act;
    readonly Queue<Func<Blow>> script=new();
    int scripts,voices;
    float cool,linger,sinceShape,sinceRise,hearts;
    uint dice=2463534242;
    internal Foe You=>Battle.Foes[0];
    Foe Copy=>Battle.Foes[1];

    internal Below(Visit visit,int part)
    {
        world=visit;hero=visit.Hero;gear=visit.Gear;
        Battle=new Encounter{
            Foes=new[]{new Foe{Life=YouLife,Below=true,Enemy=Middle},new Foe{Life=ShapeLife,Below=true,Enemy=Middle}},
            Boundary=Floor,Pattern=Step,
            SignatureAllowed=foe=>foe==You?YouOpen:ShapeOpen,
            Poised=_=>Blow==null,
            // Nothing comes off. There is no mask on that face.
            Bared=foe=>{if(foe==You)OwnFace=FaceSeconds;},
            // Under the floor nobody can tell where it will rise.
            Unnoticed=foe=>foe==You && Sunk>=.5f,
            LifeFloor=_=>0};
        Worst=Hardest(visit.Progress.Toll,visit.Progress.Victories);
        Stir(visit.Progress.Deaths);
        Begin(part switch{0=>Part.Walk,1=>Part.You,_=>Part.Give});
    }
    /// <summary>The part of the fight that a save keeps: 0 from the start, 1 the likeness, 2 the hearts.</summary>
    internal int Depth=>Now switch{Part.You=>1,Part.Give or Part.Asleep=>2,_=>0};
    internal static int[] Hardest(IReadOnlyDictionary<string,float> toll,string[] order)=>
        Enumerable.Range(0,Count).OrderByDescending(i=>toll.GetValueOrDefault(Guardians[i]))
            // Nobody hurt the traveller: the later guardians stay longer in the mind.
            .ThenByDescending(i=>Array.IndexOf(order,Guardians[i])).Take(ShapeCount).Reverse().ToArray();

    void Stir(int value){dice=(dice^(uint)value)*16777619;if(dice==0)dice=1;}
    float Roll(){dice^=dice<<13;dice^=dice>>17;dice^=dice<<5;return dice/4294967296f;}
    static Vector2 Unit(Vector2 d)=>d.LengthSquared()<.01f?Vector2.UnitY:Vector2.Normalize(d);
    static int Octant(Vector2 d)=>((int)MathF.Round(MathF.Atan2(d.Y,d.X)*4/MathF.PI)+8)%8;

    static Vector2 Around(int i,float x,float y)
    {
        // The last knight stands at the top, and the first guardian on his left hand.
        float a=(i+1)*MathF.Tau/Count-MathF.PI/2;
        return Middle+new Vector2(MathF.Cos(a)*x,MathF.Sin(a)*y);
    }
    /// <summary>Where a light hangs and where a statue rises.</summary>
    internal static Vector2 Station(int i)=>Around(i,FloorX+22,FloorY+18);
    /// <summary>Where the traveller stands to give a heart back.</summary>
    internal static Vector2 Place(int i)=>Around(i,FloorX-12,FloorY-10);
    internal const float PlaceSize=25;
    internal static Vector2 Round(Vector2 p)
    {
        var d=p-Middle;
        float far=MathF.Sqrt(d.X*d.X/(FloorX*FloorX)+d.Y*d.Y/(FloorY*FloorY));
        return far<=1?p:Middle+d/far*.999f;
    }
    internal Vector2 Floor(Vector2 p)=>Now==Part.Walk?Vector2.Clamp(p,new(60,60),new(420,820)):Round(p);
    internal bool YouStands=>Now is Part.You or Part.Give;
    bool YouOpen=>YouStands && Kneel<=0 && Sunk<.5f && Time>.8f;
    bool ShapeOpen=>Shape>=0 && Now==Part.Shapes && ShapeUp>=1 && ShapeFall<=0;
    /// <summary>It still holds this piece, so it still knows this habit.</summary>
    internal bool Knows(int guardian)=>!Given[guardian];
    float Pace=>Knows(Heat)?1:1.3f;
    float Cost=>Visit.BlowCost(hero.MaxHearts-StreetRun.StartHearts);

    void Begin(Part part)
    {
        Now=part;
        Time=0;Blow=null;script.Clear();act=Act.None;
        cool=1.6f;linger=0;Kneel=0;Sunk=0;Lean=0;Holding=-1;Held=0;Fall=0;Voice="";VoiceTime=0;
        Shape=-1;ShapeUp=ShapeFall=0;ShapeIndex=0;scripts=0;Candle=-1;sinceShape=sinceRise=0;
        LastGiven=-1;SinceGiven=99;LightsOut=part==Part.Walk?0:1;
        if(part!=Part.Asleep){
            Given=new bool[Count];
            hero.MaxHearts=world.EarnedHearts;
            hero.ChangeHealth(hero.MaxHearts);
        }
        hearts=hero.Hearts;
        You.Life=part==Part.Give?GiveLife:YouLife;
        You.Below=!YouStands;Copy.Below=true;Copy.Life=ShapeLife;
        You.Enemy=Middle;
        world.Progress.Depth=Depth;
    }
    /// <summary>The first step into a part, after a fall or from a save.</summary>
    internal Vector2 Start=>Now==Part.Walk?Entrance:Middle+new Vector2(0,62);

    /// <summary>Time outside the shared combat step. True once, when the same part starts again.</summary>
    internal bool Advance(float dt)
    {
        if(hero.Hearts>0 || Now==Part.Asleep)return false;
        if(Fall==0){Blow=null;script.Clear();}
        Fall+=dt;
        if(Fall<FallSeconds)return false;
        Begin(Now);
        return true;
    }

    void Step(StreetRun _,Inventory __,float dt)
    {
        Time+=dt;
        SinceGiven+=dt;
        VoiceTime=Math.Max(0,VoiceTime-dt);
        OwnFace=Math.Max(0,OwnFace-dt);
        foreach(var foe in Battle.Foes)foe.Flash=Math.Max(0,foe.Flash-dt);
        switch(Now){
            case Part.Walk:
                if(LightsOut>0 || Vector2.Distance(hero.Feet,Middle)<46)LightsOut+=dt;
                if(LightsOut>=2.6f)Begin(Part.Shapes);
                return;
            case Part.Shapes:Shapes(dt);break;
            case Part.You or Part.Give:Likeness(dt);if(Now==Part.Give)Hold(dt);break;
        }
        Speak(dt);
        hearts=hero.Hearts;
    }

    // It has the voices of people the traveller knows, and it uses them at the wrong moment.
    static readonly string[] voicesKnown={"\"You came back.\"","\"Come in, come in! Get out of the rain.\"","\"It is only a short walk.\"",
        "\"That one's for looking at.\"","\"Have we met?\"","\"There's always a room for you here.\"","\"Rest now. You've earned it.\"","\"Can we go home now?\""};
    float quiet=4;
    void Speak(float dt)
    {
        if(!Knows(Names) || Now==Part.Asleep)return;
        quiet-=dt;
        if(quiet>0)return;
        quiet=8+Roll()*4;
        Voice=voicesKnown[voices++%voicesKnown.Length];VoiceTime=2.6f;
    }

    // ---- Strikes ----
    void Cast(params Func<Blow>[] blows)
    {
        foreach(var one in blows)script.Enqueue(one);
        Draw();
    }
    void Draw()
    {
        Blow=script.TryDequeue(out var make)?make():null;
        if(Blow!=null)Blow.Started=hero.Feet;
    }
    Blow Lane(Vector2 from,Vector2 to,float low,float high,float length,float warn)=>
        new(){Kind=Blow.Form.Lane,From=from,Aim=Unit(to-from),Low=low,High=high,Length=length,Warn=warn};
    Blow Disc(Vector2 at,float radius,float warn)=>new(){Kind=Blow.Form.Disc,At=at,Radius=radius,Warn=warn};
    /// <summary>Moves the strike on. True when it has just landed.</summary>
    bool Tick(float dt,Vector2 source)
    {
        if(Blow is not {} b)return false;
        b.Time+=dt;
        if(b.Time<b.Warn-Blow.Set)b.Follow?.Invoke(b);
        bool landed=false;
        if(b.Watching){
            // Blocking and striking on the spot are not moving.
            b.Anchor??=hero.Feet;
            if(hero.Moving && Vector2.Distance(hero.Feet,b.Anchor.Value)>Blow.Slip){b.Landed=landed=true;Hurt(b,source);}
            else if(b.Time>=b.Warn+Blow.Watch)b.Landed=landed=true;
        }else if(b.Kind==Blow.Form.Reach){
            if(b.Landed)return false;
            if(b.Hand.Step(hero.Feet,dt))Hurt(b,source);
            if(b.Hand.Now!=LongReach.Stage.Landed)return false;
            b.Landed=landed=true;b.ended=b.Time;
            if(b.Hand.Stepped is {} side && MathF.Abs(side)>7)Note(Habit.DodgeSide,side/24);
        }else if(!b.Landed && b.Kind!=Blow.Form.Still && b.Time>=b.Warn){
            b.Landed=landed=true;
            if(b.Covers(hero.Feet))Hurt(b,source);
        }
        return landed;
    }
    void Hurt(Blow b,Vector2 source)
    {
        float turn=hero.Facing*MathF.PI/4;
        var toward=b.Grab?-new Vector2(MathF.Cos(turn),MathF.Sin(turn)):b.Kind==Blow.Form.Lane?-b.Aim:Unit(source-hero.Feet);
        Battle.ResolveHit(hero,gear,toward,Encounter.AttackKind.Melee,Cost,b.Grab);
    }
    float Trait(int habit)=>world.Progress.Habits[habit];
    void Note(int habit,float value)=>Habit.Note(world.Progress.Habits,habit,Math.Clamp(value,-1,1));
    /// <summary>The side, -1 west or 1 east, that it expects. One guess in four is wrong.</summary>
    int Guess(int habit)
    {
        float h=Trait(habit);
        int side=MathF.Abs(h)<.12f?Roll()<.5f?-1:1:MathF.Sign(h);
        return Roll()<.25f?-side:side;
    }

    // ---- What it has eaten ----
    void Raise(int guardian)
    {
        Shape=guardian;ShapeUp=ShapeFall=0;scripts=0;Candle=-1;
        // It comes up across the floor from the traveller.
        ShapeAt=Round(Middle-Unit(hero.Feet-Middle)*new Vector2(118,60));
        Copy.Enemy=ShapeAt;Copy.Life=ShapeLife;Copy.Below=true;
    }
    void Shapes(float dt)
    {
        if(Shape<0){
            if(Time>.7f)Raise(Worst[ShapeIndex]);
            return;
        }
        if(ShapeFall>0){
            ShapeFall+=dt;
            if(ShapeFall<1.4f)return;
            Shape=-1;ShapeFall=0;
            if(++ShapeIndex>=ShapeCount)Begin(Part.You);else Time=0;
            return;
        }
        if(ShapeUp<1){
            ShapeUp=Math.Min(1,ShapeUp+dt/1.2f);
            if(ShapeUp>=1){Copy.Below=false;cool=.3f;}
            return;
        }
        if(Battle.Strike(Copy,hero,gear,Unit(Copy.Enemy-hero.Feet)) || Copy.Flash>0){ShapeAt=Copy.Enemy=ShapeAt;}
        bool spent=scripts>=3 && Blow==null && script.Count==0;
        if(Copy.Life<=0 || spent){
            Blow=null;script.Clear();Candle=-1;Copy.Below=true;
            // Keep the shared rules from ending the whole fight.
            Copy.Life=ShapeLife;ShapeFall=.001f;
            return;
        }
        RunShape(dt);
        if(Blow!=null)return;
        cool-=dt;
        if(cool<=0 && !Battle.Unseen){Cast(Signature(Shape));scripts++;cool=1.3f;ByShape=true;}
    }
    void RunShape(float dt)
    {
        if(Blow==null)return;
        ByShape=true;
        if(Tick(dt,ShapeAt) && Shape==Lock)ShapeAt=Copy.Enemy=Round(Blow.From+Blow.Aim*Blow.Length*.75f);
        if(Blow.Done){Candle=-1;Draw();}
    }
    /// <summary>One attack of a guardian, as the traveller saw it before. Each strike looks for the traveller when its warning starts.</summary>
    Func<Blow>[] Signature(int guardian)
    {
        const float across=460;
        Blow Chase(Blow one){one.Follow=b=>b.At=hero.Feet;return one;}
        switch(guardian){
            case Door:
                // The first line comes from open fingers. The second one is the reach.
                Blow Reach()=>new(){Kind=Blow.Form.Reach,Warn=2*ReachWarning,
                    Hand=new LongReach(ShapeAt,hero.Feet,p=>Vector2.Distance(Round(p),p)<30,ReachWarning,true,Guess(Habit.DodgeSide)*18)};
                return new Func<Blow>[]{Reach};
            case Roots:
                // A wooden traveller does three hits in a row. The first one is slow.
                Blow Hit(float warn)
                {
                    var way=Unit(hero.Feet-ShapeAt);
                    ShapeAt=Copy.Enemy=Round(ShapeAt+way*Math.Clamp(Vector2.Distance(hero.Feet,ShapeAt)-30,0,64));
                    return Disc(ShapeAt+way*22,35,warn);
                }
                return new Func<Blow>[]{()=>Hit(1.25f),()=>Hit(1),()=>Hit(1)};
            case Heat:
                // The floor goes cold from the edge. Run into the ring.
                Blow Squeeze()
                {
                    var way=Unit(Middle-hero.Feet+new Vector2(Roll()-.5f,Roll()-.5f)*80);
                    return new(){Kind=Blow.Form.Ring,At=Round(hero.Feet+way*78),Radius=43,Warn=1.75f};
                }
                return new Func<Blow>[]{Squeeze,Squeeze};
            case Arms:
                // It holds its breath and looks. Then every arm comes down.
                Blow Breath()=>new(){Kind=Blow.Form.Still,Warn=1.6f};
                return new Func<Blow>[]{Breath,()=>Chase(Disc(hero.Feet,43,1.35f))};
            case Names:
                // One swing goes in at one door and comes out of another.
                Blow Doors()=>Chase(new(){Kind=Blow.Form.Cross,At=hero.Feet,Warn=1.4f});
                return new Func<Blow>[]{Doors,Doors};
            case Ice:
                // The reflection strikes first. She strikes the same place after it.
                Blow Hand()=>Chase(Disc(hero.Feet,39,1.2f));
                return new Func<Blow>[]{Hand,Hand,Hand};
            default:
                // One light goes out, and he comes from there.
                Blow Dark()
                {
                    Candle=(int)(Roll()*Count)%Count;
                    // Too close leaves no time to see him.
                    for(int i=0;i<Count && Vector2.Distance(Round(Station(Candle)),hero.Feet)<120;i++)Candle=(Candle+1)%Count;
                    var from=Round(Station(Candle));
                    ShapeAt=Copy.Enemy=from;
                    var lead=new Vector2(Guess(Habit.DodgeSide)*12,0);
                    var lane=Lane(from,hero.Feet+lead,-20,20,across,1.45f);
                    lane.Follow=b=>b.Aim=Unit(hero.Feet+lead-from);
                    return lane;
                }
                return new Func<Blow>[]{Dark};
        }
    }

    // ---- The likeness ----
    void Likeness(float dt)
    {
        var you=You;
        Stepping=false;
        Swing=Math.Max(0,Swing-dt/.35f);
        if(YouOpen)Battle.Strike(you,hero,gear,Unit(you.Enemy-hero.Feet));
        if(Kneel>0){
            Kneel-=dt;
            // The wounds close while it kneels.
            you.Life=(Now==Part.Give?GiveLife:YouLife)*Math.Clamp(1-Kneel/KneelSeconds,.05f,1);
            if(Kneel>0)return;
            Kneel=0;
            if(Now==Part.You){Begin(Part.Give);You.Enemy=Middle;cool=2.4f;}
            else {you.Life=GiveLife;cool=.7f;}
            return;
        }
        if(you.Life<=0){
            you.Life=.05f;
            Kneel=KneelSeconds;Sunk=0;Lean=0;linger=0;Release();
            return;
        }
        sinceShape+=dt;sinceRise+=dt;
        if(act==Act.Shape){CallShape(dt);return;}
        if(Blow!=null){
            Strikes(dt);
            return;
        }
        Lean=0;
        if(linger>0){linger-=dt;return;}
        var d=hero.Feet-you.Enemy;
        float far=d.Length();
        // It turns to the traveller. With the ice back it does so slowly.
        Facing=Octant(d);
        bool drank=hero.Hearts>hearts+.4f;
        cool-=dt;
        if(Battle.Unseen)return;
        if(drank && Knows(Names) && far<170 && Battle.Starts(You,"lunge")){Note(Habit.Heals,hero.Hearts/hero.MaxHearts*2-1);Lunge();return;}
        if(cool>0 || Time<1.2f){
            // It keeps the distance that the traveller likes.
            float want=Knows(Arms)?72+28*Trait(Habit.Distance):56;
            if(far>want+8)Walk(d,dt);
            return;
        }
        if(gear.Item(Inventory.WeaponSlot)=="rapier" && Knows(Arms) && far<120){
            waited+=dt;
            if(waited<Patience && hero.SwingTime<=0)return;
        }
        waited=0;
        if(Now==Part.Give && Knows(Door) && sinceShape>15 && Holding<0){
            sinceShape=0;act=Act.Shape;
            // It calls up a shape that still has a piece of it.
            var still=Enumerable.Range(0,Count).Where(i=>Knows(i) && i!=Arms).ToArray();
            Raise(still[(int)(Roll()*still.Length)%still.Length]);
            return;
        }
        Note(Habit.Distance,far/80-1);Note(Habit.Home,(hero.Feet.X-Middle.X)/60);
        if(Knows(Roots) && sinceRise>9 && Roll()<.5f && Battle.Starts(You,"rise")){sinceRise=0;Rise();return;}
        if(far<60){
            bool shield=Knows(Lock) && Trait(Habit.Guards)>.1f;
            bool grab=Roll()<(shield?.7f:.35f);
            // The Cut Name can take one of the two away. Then it uses the other.
            if(!Battle.Starts(You,grab?"grab":"cut")){
                grab=!grab;
                if(!Battle.Starts(You,grab?"grab":"cut"))return;
            }
            if(grab)Grab();else Cut();
        }else if(far<(Knows(Arms)?165:88) && Roll()<.8f && Battle.Starts(You,"lunge"))Lunge();
        else if(far<150 && Battle.Starts(You,"grab"))Grab();
        else Walk(d,dt);
    }
    void Walk(Vector2 d,float dt)
    {
        You.Enemy=Round(You.Enemy+Unit(d)*dt*(Knows(Ice)?74:52));
        Stepping=true;
    }
    void Release(){Blow=null;script.Clear();act=Act.None;Shape=-1;ShapeUp=ShapeFall=0;Copy.Below=true;Candle=-1;ByShape=false;}
    void Strikes(float dt)
    {
        ByShape=false;
        var b=Blow;
        if(act==Act.Rise)Sunk=b.Time<b.Warn-.35f?Math.Min(1,Sunk+dt*4):Math.Max(0,Sunk-dt*4);
        if(Tick(dt,You.Enemy)){
            Swing=1;
            float side=(hero.Feet.X-b.Started.X)/24;
            switch(act){
                case Act.Cut:Note(Habit.Guards,hero.Guarding(gear)?1:-1);linger=.75f;break;
                case Act.Lunge:
                    You.Enemy=Round(You.Enemy+b.Aim*Math.Min(b.Length,Vector2.Distance(b.Started,b.From)+26));
                    if(MathF.Abs(side)>.3f)Note(Habit.DodgeSide,side);
                    linger=1.3f;break;
                case Act.Grab:if(MathF.Abs(side)>.3f)Note(Habit.StepSide,side);linger=.8f;break;
                default:linger=.8f;break;
            }
        }
        if(!b.Done)return;
        Blow=null;act=Act.None;Lean=0;Sunk=0;
        cool=(.55f+.5f*Roll())*Pace;
    }
    void Cut()
    {
        act=Act.Cut;
        var way=Unit(hero.Feet-You.Enemy);
        float reach=Math.Clamp(WeaponCombat.For(gear.Item(Inventory.WeaponSlot)).Range,34,48);
        Cast(()=>Disc(You.Enemy+way*reach*.6f,reach*.82f,1.0f*Pace));
    }
    void Lunge()
    {
        act=Act.Lunge;
        var way=Unit(hero.Feet-You.Enemy);
        Facing=Octant(way);
        float low=-19,high=19;
        if(Knows(Door)){
            // It leans to the side where the traveller goes, and it strikes wide there.
            float right=-way.Y;
            int side=MathF.Abs(right)<.35f?Roll()<.5f?-1:1:Guess(Habit.DodgeSide)*MathF.Sign(right);
            (low,high)=side>0?(-13f,44f):(-44f,13f);
            Lean=side;
        }
        Cast(()=>Lane(You.Enemy,hero.Feet,low,high,Knows(Arms)?178:92,1.05f*Pace));
    }
    void Grab()
    {
        act=Act.Grab;
        float ahead=Knows(Ice)?Guess(Habit.StepSide)*15:0;
        Cast(()=>{var b=Disc(hero.Feet+new Vector2(ahead,0),36,1.1f*Pace);b.Grab=true;return b;});
    }
    // It goes under the floor and comes up beside the traveller, on the side where the traveller likes to be.
    void Rise()
    {
        act=Act.Rise;
        int side=MathF.Abs(Trait(Habit.Home))<.12f?Roll()<.5f?-1:1:MathF.Sign(Trait(Habit.Home));
        var at=Round(hero.Feet+new Vector2(side*24,0));
        You.Enemy=at;
        Cast(()=>Disc(at,41,1.2f*Pace));
    }
    void CallShape(float dt)
    {
        ShapeUp=Math.Min(1,ShapeUp+dt/.9f);
        if(ShapeUp<1)return;
        if(ShapeFall>0){
            ShapeFall+=dt;
            if(ShapeFall<1)return;
            Release();cool=.8f*Pace;sinceShape=0;
            return;
        }
        if(Blow==null && scripts==0){scripts=1;Cast(Signature(Shape));}
        else RunShape(dt);
        if(Blow==null)ShapeFall=.001f;
    }

    // ---- The hearts ----
    /// <summary>A statue takes its heart. The last lock waits for the other six.</summary>
    internal bool Ready(int i)=>!Given[i] && (i!=Lock || Returned==Count-1);
    void Hold(float dt)
    {
        int at=-1;
        for(int i=0;i<Count;i++)if(Ready(i) && Vector2.Distance(hero.Feet,Place(i))<PlaceSize)at=i;
        bool still=!hero.Moving && hero.SwingTime<=0 && !hero.GuardHeld && Battle.Impact<=0 && !hero.SpecialCharging;
        if(at<0 || at!=Holding || !still)Held=0;
        Holding=at;
        if(at<0 || !still || Time<1.5f)return;
        Held+=dt;
        if(Held<HoldSeconds)return;
        Given[at]=true;
        LastGiven=at;SinceGiven=0;Held=0;Holding=-1;
        hero.MaxHearts--;
        Release();
        Sunk=0;Lean=0;linger=1.5f;cool=.8f*Pace;
        if(at==Names){Voice="";VoiceTime=0;}
        if(Returned==Count){
            Now=Part.Asleep;Time=0;Kneel=0;
            // It turns away in the middle of the ring.
            You.Below=true;You.Enemy=Middle;Voice="";
        }
    }
}
