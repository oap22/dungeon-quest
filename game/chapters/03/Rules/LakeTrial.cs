using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

/// <summary>Ylvara. Above the ice only the snow on her can be seen. Under the ice is all of her, and her reflection strikes first.
/// Part 1: a storm. Part 2: her blows break the ice, and broken ice shows nothing. Part 3: the snow falls off, and only the reflection is left.</summary>
internal sealed class LakeTrial(Visit visit):Trial(visit),IBossFight
{
    // The numbers of the fight. All of them are first numbers: a playtest may change them.
    const float FirstLife=17,SecondLife=19,ThirdLife=17,Whole=FirstLife+SecondLife+ThirdLife;
    static readonly float[] floors={0,SecondLife+ThirdLife,ThirdLife,0};
    /// <summary>The real hand falls so long after the hand below. In the last part it is faster.</summary>
    const float Beat=1.2f,LateBeat=1.1f,LineWarn=1.45f,WindWarn=2.3f,TrailBeat=1.15f;
    /// <summary>The hand below looks for its place for this long. It marks nothing yet.</summary>
    internal const float SeekSeconds=.45f;
    const float StepLead=25,LineLead=17,HoldStep=.3f;
    internal const float StaySeconds=3,MendSeconds=4.2f,AirSeconds=3.6f,TrailSeconds=3.4f,WindSeconds=.5f;
    /// <summary>Half the width of a line of spikes, and the size of the ice that comes out of one footstep.</summary>
    internal const float LineWide=11,StepWide=15,HoleWide=40;
    internal const int MostHoles=5;
    /// <summary>Half the width of the ground that a sliding hand takes, how far it goes on behind the traveller, and how wide it curls.</summary>
    internal const float SlideWide=24;
    const float SlideOn=72,CurlWide=64;
    /// <summary>After a slide her arm always lies open, also over the broken ice, where a reach alone gives no opening.</summary>
    internal const float SlidSeconds=2.8f;
    /// <summary>After so much harm in one opening she pulls away. A fast weapon needs as many openings as a slow one.</summary>
    const float MostWounds=7;
    /// <summary>A fire at a stone keeps this much ground warm.</summary>
    internal const float WarmReach=43,FireReach=37;
    /// <summary>The three places where she stands.</summary>
    internal static readonly Vector2[] Places={new(150,92),LakeIce.Stand,new(330,92)};

    internal enum Turn { Wake, Rest, Reach, Spikes, Wind, Two, Trail, Stay, Mend, Air, Slide, Change, Look, Quiet }
    internal Turn Now {get;private set;}
    /// <summary>Seconds until the end of this turn.</summary>
    internal float Time {get;private set;}
    public int Part {get;private set;}=1;
    internal float LifeLeft=>flesh.Life/Whole;
    int Tier=>Math.Clamp(Rank-3,0,2);
    // Each guardian who fell before leaves less time to step away.
    float Haste=>1-.07f*Tier;
    public bool Alive=>Now!=Turn.Quiet;

    /// <summary>One blow of a hand. The hand below strikes when Seek ends, and the real hand when Time ends.</summary>
    internal sealed class Blow
    {
        internal Vector2 At;
        internal int Hand;
        internal float Seek=SeekSeconds,Time,Length;
        internal FoeMind.Move Lead,Hold,Gap;
        internal bool Shown=>Seek<=0;
        internal bool Down=>Shown && Time<=0;
        internal bool Hit;
        internal float Progress=>Shown?1-Math.Max(0,Time)/Length:0;
    }
    internal readonly List<Blow> Blows=new();
    /// <summary>The hand did not lift after a miss. It slides on under the ice, and the real hand comes after it on the same way.</summary>
    internal sealed class Slip
    {
        /// <summary>The way of the hand, from the place of the miss.</summary>
        internal Vector2[] Path;
        internal Blow From;
        internal bool Curls;
        /// <summary>The hand is already under the ice, so it finds its way sooner than a new one.</summary>
        internal float Seek=.25f,Time,Length;
        internal FoeMind.Move After,Hold;
        internal bool Shown=>Seek<=0;
        internal bool Down=>Shown && Time<=0;
        internal float Progress=>Shown?1-Math.Max(0,Time)/Length:0;
        /// <summary>The place so far along the way, from 0 to 1.</summary>
        internal Vector2 Along(float part)
        {
            float all=0;
            for(int i=1;i<Path.Length;i++)all+=Vector2.Distance(Path[i-1],Path[i]);
            float left=all*Math.Clamp(part,0,1);
            for(int i=1;i<Path.Length;i++){
                float one=Vector2.Distance(Path[i-1],Path[i]);
                if(left<=one && one>0)return Vector2.Lerp(Path[i-1],Path[i],left/one);
                left-=one;
            }
            return Path[^1];
        }
    }
    internal Slip Slide {get;private set;}
    /// <summary>One line of spikes, from her to the edge of the lake.</summary>
    internal sealed class Line
    {
        internal Vector2[] Path;
        internal float Time,Length;
        internal FoeMind.Move Lead,Hold;
        internal bool Down=>Time<=0;
        internal float Progress=>Down?1-Time/.7f:1-Time/Length;
    }
    internal readonly List<Line> Lines=new();
    /// <summary>Frost in one of the traveller's own footsteps.</summary>
    internal sealed class Step
    {
        internal Vector2 At;
        internal float Time,Length;
        internal bool Down=>Time<=0;
    }
    internal readonly List<Step> Trail=new();
    internal sealed class Hole
    {
        internal Vector2 At;
        internal Blow From;
        /// <summary>0 is open and 1 is closed again.</summary>
        internal float Mend;
    }
    internal readonly List<Hole> Holes=new();
    /// <summary>The white wind. Above 0 it is still on its way, and below 0 it blows.</summary>
    internal float? Gale {get;private set;}
    float galeLength;
    internal float GaleProgress=>Gale is not {} g?0:g>0?1-g/galeLength:1.01f-g;
    /// <summary>The fires at the four stones.</summary>
    internal readonly bool[] Lit=new bool[4];

    // ---- What the drawing needs
    internal Vector2 Stand {get;private set;}=LakeIce.Stand;
    /// <summary>1 while the snow hangs still in the air.</summary>
    internal float Still {get;private set;}
    /// <summary>1 is covered with snow. 0 is bare.</summary>
    internal float Snow {get;private set;}=1;
    internal float Bend {get;private set;}
    internal bool Open=>!flesh.Below;
    /// <summary>The traveller has done all the harm that one opening or one part allows, so she pulled away early.</summary>
    internal bool Driven {get;private set;}
    internal Vector2 Flesh=>flesh.Enemy;
    internal bool Hurt=>flesh.Flash>0;
    /// <summary>The traveller has found out where to strike in the last part.</summary>
    internal bool Felt {get;private set;}

    readonly Foe flesh=new(){Below=true};
    int left,last=-1,row;
    float next,since=2,still,hearts,limit,length;
    Vector2 goal=LakeIce.Stand,footstep;
    bool harmed,swinging;
    FoeMind.Move turn,pause,place,galeHold,trailHold;
    readonly BlowBook blows=new();

    // ---- The mind
    internal const int HeadTurn=0,HeadLead=1,HeadGap=2,HeadPlace=3,HeadPause=4,HeadHold=5,HeadAfter=6;
    /// <summary>Turn: all five, of which each part allows some. Lead: at the feet, a step to the west, a step to the east, or a step ahead.
    /// Gap: how soon the next blow of the same turn begins. Place: where she stands, near the traveller or far away.
    /// Pause: how long she waits. Hold: how long the blow hangs over ground that is already marked. Some people step back too soon.
    /// After: when the last hand of a turn has missed, it rests, or it slides on straight through the traveller, or it curls and crosses their way.
    /// Whoever runs on is caught by the first, and whoever turns aside by the second.</summary>
    internal static readonly MindPlan Plan=new("Ylvara","ylvara",12,("Turn",5),("Lead",4),("Gap",3),("Place",3),("Pause",3),("Hold",3),("After",3));
    static readonly string[] turns={"Reach","Ice Spikes","White Wind","Two Hands","Own Steps"};
    static readonly int[][] offers={new[]{0,1},new[]{0,2,1},new[]{3,4}};
    public FoeMind Mind {get;private set;}
    float[] Look()
    {
        var hero=World.Hero;
        var feet=hero.Feet;
        float angle=hero.Walks*MathF.PI/4;
        return new[]{(feet.X-240)/200,(feet.Y-160)/90,hero.Hearts/hero.MaxHearts*2-1,Part-2,Tier-1,Holes.Count/2.5f-1,
            hero.Moving?MathF.Cos(angle):0,hero.Moving?MathF.Sin(angle):0,Math.Clamp(since,0,4)/2-1,last/2f-1,Math.Clamp(still,0,2)-1,
            Math.Clamp(LakeIce.Stones.Min(s=>Vector2.Distance(feet,s))/75-1,-1,1)};
    }

    // ---- What a simulated player reads
    public Vector2? Target=>Open?flesh.Enemy:null;
    public Vector2 Post=>new(240,168);
    public IEnumerable<Threat> Threats()
    {
        foreach(var one in Blows)if(one.Shown && !one.Down)yield return new(one,p=>LakeIce.Struck(p,one.At),one.Time);
        foreach(var one in Lines)if(!one.Down)yield return new(one,p=>Spiked(one,p),one.Time);
        foreach(var one in Trail)if(!one.Down)yield return new(one,p=>Frosted(one,p),one.Time);
        if(Slide is {Shown:true,Down:false} slide)yield return new(slide,p=>Raked(slide,p),slide.Time);
        if(Gale is >0 and var gale)yield return new(Lit,Blown,gale);
    }
    internal static bool Spiked(Line one,Vector2 p)=>Near(one.Path,p,LineWide);
    static bool Near(Vector2[] path,Vector2 p,float wide)=>Beside(path,p)<wide;
    /// <summary>How far this place is from a way.</summary>
    internal static float Beside(Vector2[] path,Vector2 p)
    {
        float least=float.MaxValue;
        for(int i=1;i<path.Length;i++){
            var a=path[i-1];var line=path[i]-a;
            // At the edge of the lake two places of a way can be the same.
            float far=line.LengthSquared();
            least=Math.Min(least,Vector2.Distance(p,far<.01f?a:a+line*Math.Clamp(Vector2.Dot(p-a,line)/far,0,1)));
        }
        return least;
    }
    /// <summary>The ground of a sliding hand. Broken ice shows nothing, so the hand can't come up there.</summary>
    internal bool Raked(Slip one,Vector2 p)=>p.Y>LakeIce.Shore && Near(one.Path,p,SlideWide) && !Holes.Exists(h=>h.From!=one.From && Broken(h,p));
    internal static bool Frosted(Step one,Vector2 p){var d=p-one.At;d.Y/=.7f;return d.Length()<StepWide;}
    /// <summary>Where the wind comes from. She is there before it blows, and the shelter does not move.</summary>
    internal Vector2 Source=>goal;
    internal bool Blown(Vector2 p)=>!LakeIce.Sheltered(p,goal) && !Warm(p);
    internal bool Warm(Vector2 p){for(int i=0;i<Lit.Length;i++)if(Lit[i] && Vector2.Distance(p,LakeIce.Stones[i])<WarmReach)return true;return false;}

    // ---- The Ember Brazier
    int NearStone()=>Array.FindIndex(LakeIce.Stones,s=>Vector2.Distance(World.Hero.Feet,s)<FireReach);
    internal override string Prompt=>World.Has("Ember Brazier") && Alive && Now!=Turn.Look && NearStone() is >=0 and var i && !Lit[i]?"Ember Brazier":"";
    internal override bool Use()
    {
        if(Prompt=="")return false;
        Lit[NearStone()]=true;
        return true;
    }

    internal override void Collected()=>World.ThirdFarewell(Species);
    internal override void Start(bool cleared)
    {
        // The lake ends at the far shore.
        Battle.Boundary=p=>new(p.X,Math.Max(p.Y,LakeIce.Shore+4));
        Battle.Solid=p=>Array.Exists(LakeIce.Stones,s=>new Vector2((p.X-s.X)/12,(p.Y-s.Y)/6).LengthSquared()<1);
        if(cleared){Now=Turn.Quiet;Part=3;Snow=0;return;}
        Mind=new(World,Plan,Look);
        blows.Landed=blow=>{
            Mind.Note(Habit.Stands,World.Hero.Moving?-1:1);
            Mind.Note(Habit.Swings,blow.Gap<.75f?1:-1);
        };
        flesh.Life=Whole;flesh.Enemy=Stand;
        Battle.Foes=new[]{flesh};
        hearts=World.Hero.Hearts;
        Begin(Turn.Wake,1.6f);
    }
    internal override string[] Parts=>parts;
    static readonly string[] parts={"Part 1: the storm","Part 2: the broken ice","Part 3: the wind stops"};
    internal override void SkipTo(int part)=>Skip(part+1);
    public void Skip(int part)
    {
        if(part<2)return;
        flesh.Life=floors[part-1];
        Enter(part);
        Snow=part==3?0:1;
        Begin(Turn.Rest,1.2f);
    }
    void Enter(int part){Part=part;last=-1;row=0;}
    internal override bool SignatureAllowed(Foe foe)=>!foe.Below;
    internal override string Kind(Foe foe)=>Species;

    Vector2 Eye=>Battle.Seen(World.Hero.Feet);
    void Begin(Turn what,float seconds){Now=what;Time=length=seconds;}

    internal override void Tick(StreetRun hero,Inventory gear,float dt)
    {
        if(Now==Turn.Quiet)return;
        // Something other than the blade may end her. Then the whole fight stops.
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
        flesh.Flash=Math.Max(0,flesh.Flash-dt);
        Settle(dt);
        if(Now==Turn.Look){
            if(Time<=0)End();
            return;
        }
        Blades();
        blows.Watch(hero,gear,Battle.Foes,dt);
        if(Now==Turn.Look)return;
        // She has learned that people drink when she rests. The warnings stay as long as before.
        if(hero.Hearts>hearts+.9f && Now==Turn.Rest && MathF.Abs(Mind.Knows(Habit.Heals))>.2f)Time=Math.Min(Time,.1f);
        hearts=hero.Hearts;
        StepBlows(hero,dt);StepLines(hero,dt);StepTrail(hero,dt);StepSlide(hero,dt);StepGale(hero,dt);
        switch(Now){
            case Turn.Wake or Turn.Rest:
                if(Time<=0)Choose();
                break;
            case Turn.Change:
                foreach(var hole in Holes)hole.Mend=Math.Min(1,hole.Mend+dt/1.6f);
                Holes.RemoveAll(h=>h.Mend>=1);
                if(Time<=0){Holes.Clear();Begin(Turn.Rest,.3f);}
                break;
            case Turn.Reach or Turn.Two:Reach(dt);break;
            case Turn.Slide:break;
            case Turn.Spikes:Spikes(dt);break;
            case Turn.Trail:Follow(dt);break;
            case Turn.Mend:
                foreach(var hole in Holes)hole.Mend=Math.Max(hole.Mend,1-Math.Max(0,Time)/length);
                if(Time<=0){Holes.Clear();Shut();EndTurn();}
                break;
            case Turn.Stay or Turn.Air:
                if(Time<=0){Shut();Blows.Clear();Slide=null;EndTurn();}
                break;
        }
    }
    /// <summary>Slow changes: where she stands, the snow on her and the way she bends.</summary>
    void Settle(float dt)
    {
        var way=goal-Stand;float step=130*dt;
        Stand=way.Length()<=step?goal:Stand+Vector2.Normalize(way)*step;
        Bend=Toward(Bend,Now==Turn.Mend && Time>.35f?1:0,dt*2.6f);
        Still=Toward(Still,Gale>0?1:0,dt*2.5f);
        Snow=Toward(Snow,Part==3 || Now==Turn.Look?0:1,dt*.7f);
        if(Open && Now==Turn.Mend)flesh.Enemy=Bent;
        if(Open && Now==Turn.Air)flesh.Enemy=Heart;
        static float Toward(float from,float to,float by)=>from<to?Math.Min(to,from+by):Math.Max(to,from-by);
    }
    /// <summary>Where her head hangs when she bends down to the ice.</summary>
    Vector2 Bent=>Stand+new Vector2(-32,-6);
    /// <summary>The empty air above the reflection.</summary>
    Vector2 Heart=>Stand;
    void Bare(Vector2 at){if(flesh.Below){limit=flesh.Life-MostWounds;Driven=false;}flesh.Below=false;flesh.Enemy=Battle.Constrain(at);flesh.Recoil=default;}
    void Shut(){flesh.Below=true;flesh.Poison=0;}

    // ---- The traveller's blade
    void Blades()
    {
        if(Open){
            float before=flesh.Life;
            Strike(flesh);
            if(flesh.Life<before && Part==3)Felt=true;
            if(flesh.Life<=limit && flesh.Life>0){Driven=true;Shut();Time=Math.Min(Time,.35f);}
        }
        if(Part==3){
            if(flesh.Life<=0)Finish();
            return;
        }
        flesh.Life=Math.Max(flesh.Life,floors[Part]);
        // The next part begins when nothing is on its way.
        if(flesh.Life<=floors[Part] && Now is Turn.Rest or Turn.Stay or Turn.Mend && !Threats().Any()){
            if(Open)Driven=true;
            Shut();Blows.Clear();Slide=null;turn=null;
            Enter(Part+1);
            goal=LakeIce.Stand;
            Begin(Turn.Change,Part==3?2.4f:1.6f);
        }
    }

    // ---- What comes next
    void Choose()
    {
        // Nobody is there to attack.
        if(Battle.Unseen)return;
        harmed=false;
        var mine=offers[Part-1];
        // She sees through the ice. Where it is broken, only the wind finds the traveller.
        bool blind=Part==2 && Holes.Exists(h=>Broken(h,World.Hero.Feet));
        bool Mine(int pick)=>Array.IndexOf(mine,pick)>=0 && !Battle.Banned(turns[pick]) && (pick!=2 || Holes.Count>1 || blind);
        bool Gives(int pick)=>pick is 0 or 2 or 3;
        bool Fresh(int pick)=>Mine(pick) && (last<0?Gives(pick):Gives(last)?pick!=last || row<2:Gives(pick));
        if(!mine.Any(Mine)){if(Holes.Count>1)Mending();return;}
        if(blind && Mine(2))turn=Mind.Choose(HeadTurn,p=>p==2);
        else if(Part==2 && Holes.Count>=MostHoles-Tier && Mine(2) && last!=2)turn=Mind.Choose(HeadTurn,p=>p==2);
        else turn=Mind.Choose(HeadTurn,mine.Any(Fresh)?Fresh:Mine);
        Battle.Used(turns[turn.Pick]);
        row=turn.Pick==last?row+1:1;
        last=turn.Pick;
        next=0;
        switch(turn.Pick){
            case 0:left=Part==1?2:2+Tier/2;Begin(Turn.Reach,0);break;
            case 1:left=2;Begin(Turn.Spikes,0);break;
            case 2:Whiten();break;
            case 3:left=2+Tier/2;Move();Begin(Turn.Two,0);break;
            default:
                trailHold=Mind.Choose(HeadHold);footstep=new(-99,-99);Begin(Turn.Trail,TrailSeconds);break;
        }
    }
    void EndTurn()
    {
        Mind.Result(turn,harmed?1:0);
        // The wait before an attack is judged by that attack.
        Mind.Result(pause,harmed?1:0);
        Mind.Result(place,harmed?1:0);
        turn=place=null;
        pause=Mind.Choose(HeadPause);
        Begin(Turn.Rest,.3f+pause.Pick*.4f);
    }
    static float GapTime(FoeMind.Move gap)=>.5f+gap.Pick*.3f;
    /// <summary>She goes to one of her three places: near the traveller, the second one, or far away.</summary>
    void Move()
    {
        place=Mind.Choose(HeadPlace);
        goal=Places.OrderBy(p=>Vector2.DistanceSquared(p,World.Hero.Feet)).ElementAt(place.Pick);
    }
    /// <summary>The place beside the traveller that she aims at.</summary>
    Vector2 Beside(FoeMind.Move lead,float far)
    {
        float angle=World.Hero.TravelDirection*MathF.PI/4;
        return Eye+(lead.Pick switch{1=>new(-far,0),2=>new(far,0),3=>new Vector2(MathF.Cos(angle),MathF.Sin(angle)*.7f)*far*1.2f,_=>Vector2.Zero});
    }
    static bool Broken(Hole hole,Vector2 p){var d=p-hole.At;d.Y/=.7f;return d.Length()<HoleWide*(1-.75f*hole.Mend);}

    // ---- The hands
    void Reach(float dt)
    {
        next-=dt;
        if(left>0 && next<=0 && !Battle.Unseen){
            var one=new Blow{Lead=Mind.Choose(HeadLead),Hold=Mind.Choose(HeadHold),Gap=Mind.Choose(HeadGap)};
            one.At=World.Hero.Feet;
            bool west=one.At.X<Stand.X;
            int hand=west?0:1;
            if(Blows.Exists(b=>b.Hand==hand && b.Time>-.2f))hand=hand+2;
            if(Blows.Exists(b=>b.Hand==hand && b.Time>-.2f))hand=(hand+1)%4;
            one.Hand=hand;
            one.Time=one.Length=(Part==3?LateBeat:Beat)*Haste+one.Hold.Pick*HoldStep;
            one.At=Mark(one);
            Blows.Add(one);
            left--;
            next=SeekSeconds+GapTime(one.Gap);
        }
        if(left>0 || Blows.Exists(b=>!b.Down) || GoesOn())return;
        if(Part==1){
            // Her arm stays on the ice.
            var arm=Blows[^1];
            Blows.RemoveAll(b=>b!=arm);
            Bare(arm.At);
            Begin(Turn.Stay,StaySeconds);
        }else if(Part==3){
            float far=Vector2.Distance(World.Hero.Feet,Heart);
            Bare(Heart);
            Begin(Turn.Air,Math.Max(AirSeconds,far/StreetRun.Speed+1.8f));
        }else if(Holes.Count>=MostHoles)Mending();
        else{Blows.Clear();EndTurn();}
    }
    /// <summary>The last hand has missed. It may slide on. There is never a third blow.</summary>
    bool GoesOn()
    {
        var last=Blows[^1];
        if(last.Hit || Battle.Unseen)return false;
        // A hand that lies far away or under the traveller has no way through them.
        var straight=Way(last.At,false);var curl=Way(last.At,true);
        bool Room(Vector2[] way)=>way!=null && Near(way,World.Hero.Feet,SlideWide) && !Holes.Exists(h=>h.From!=last && Broken(h,World.Hero.Feet));
        if(!Room(straight) && !Room(curl))return false;
        var after=Mind.Choose(HeadAfter,i=>i==0 || Room(i==1?straight:curl));
        if(after.Pick==0){Mind.Result(after,0);return false;}
        Slide=new(){From=last,Curls=after.Pick==2,After=after,Hold=Mind.Choose(HeadHold),Path=after.Pick==2?curl:straight};
        Slide.Time=Slide.Length=(Part==3?LateBeat:Beat)*Haste+Slide.Hold.Pick*HoldStep;
        Blows.RemoveAll(b=>b!=last);
        // The hand is still under the ice there. It breaks through at the end of its way.
        Holes.RemoveAll(h=>h.From==last);
        Begin(Turn.Slide,0);
        return true;
    }
    /// <summary>From the place of the miss through the traveller: straight on, or first to one side and then across.</summary>
    Vector2[] Way(Vector2 from,bool curls)
    {
        var feet=Eye;
        var gap=feet-from;
        if(gap.Length() is <12 or >150)return null;
        var on=Unit(gap);
        if(!curls)return new[]{from,Inside(feet),Inside(feet+on*SlideOn)};
        // The curl begins on the side with more ice, so that it has room.
        var side=new Vector2(-on.Y,on.X);
        if(Vector2.Distance(feet+side*CurlWide,Inside(feet+side*CurlWide))>Vector2.Distance(feet-side*CurlWide,Inside(feet-side*CurlWide)))side=-side;
        return new[]{from,Inside(from+side*CurlWide*.8f+gap*.25f),Inside(feet+side*CurlWide*.75f),Inside(feet),Inside(feet-side*CurlWide)};
    }
    static Vector2 Inside(Vector2 p)=>new(Math.Clamp(p.X,Arena.Left+8,Arena.Right-8),Math.Clamp(p.Y,LakeIce.Shore+10,Arena.Bottom-4));
    void StepSlide(StreetRun hero,float dt)
    {
        if(Slide is not {} one)return;
        if(!one.Shown){
            one.Seek-=dt;
            if(Way(one.From.At,one.Curls) is {} way)one.Path=way;
            return;
        }
        bool down=one.Down;
        one.Time-=dt;
        if(down || !one.Down)return;
        bool hit=Raked(one,hero.Feet);
        if(hit){Hit(hero.Feet-new Vector2(0,20));harmed=true;}
        Mind.Result(one.After,hit?1:0);Mind.Result(one.Hold,hit?1:0);
        // She reached too far. Now the arm lies there.
        if(Part==3){Bare(Heart);Begin(Turn.Air,Math.Max(AirSeconds,Vector2.Distance(hero.Feet,Heart)/StreetRun.Speed+1.8f));return;}
        var end=one.Path[^1];
        if(Part==2 && Holes.Count<MostHoles && !Holes.Exists(h=>Vector2.Distance(h.At,end)<HoleWide))Holes.Add(new(){At=end,From=one.From});
        Bare(end);
        Begin(Turn.Stay,Math.Max(Part==2?SlidSeconds:StaySeconds,Vector2.Distance(hero.Feet,end)/StreetRun.Speed+1.8f));
    }
    /// <summary>She never strikes from ice that shows nothing.</summary>
    Vector2 Mark(Blow one)
    {
        var at=Beside(one.Lead,StepLead);
        foreach(var hole in Holes){
            var d=at-hole.At;d.Y/=.7f;
            float need=HoleWide+8;
            if(d.Length()>=need)continue;
            d=d.Length()<1?Vector2.UnitY*need:Vector2.Normalize(d)*need;
            at=hole.At+new Vector2(d.X,d.Y*.7f);
        }
        return new(Math.Clamp(at.X,Arena.Left+18,Arena.Right-18),Math.Clamp(at.Y,LakeIce.Shore+18,Arena.Bottom-6));
    }
    void StepBlows(StreetRun hero,float dt)
    {
        foreach(var one in Blows){
            if(!one.Shown){
                one.Seek-=dt;
                one.At=Mark(one);
                continue;
            }
            bool down=one.Down;
            one.Time-=dt;
            if(down || !one.Down)continue;
            bool hit=one.Hit=LakeIce.Struck(hero.Feet,one.At);
            if(hit){Hit(one.At-new Vector2(0,20));harmed=true;}
            Mind.Note(Habit.StepSide,Math.Clamp((hero.Feet.X-one.At.X)/40,-1,1));
            Mind.Result(one.Lead,hit?1:0);Mind.Result(one.Hold,hit?1:0);Mind.Result(one.Gap,hit?1:0);
            if(Part==2 && Holes.Count<MostHoles)Holes.Add(new(){At=one.At,From=one});
        }
        if(Now is not (Turn.Reach or Turn.Two or Turn.Slide or Turn.Stay or Turn.Air))Blows.RemoveAll(b=>b.Time<-.4f);
    }

    // ---- The spikes
    void Spikes(float dt)
    {
        next-=dt;
        if(left>0 && next<=0 && !Battle.Unseen){
            var one=new Line{Lead=Mind.Choose(HeadLead),Hold=Mind.Choose(HeadHold)};
            one.Time=one.Length=LineWarn*Haste+one.Hold.Pick*HoldStep;
            one.Path=Path(Beside(one.Lead,LineLead),left%2==0?1:-1);
            Lines.Add(one);
            left--;
            next=.75f;
        }
        if(left<=0 && Lines.Count==0)EndTurn();
    }
    /// <summary>A crooked line from her through one place, and on to the edge of the lake.</summary>
    Vector2[] Path(Vector2 through,int bend)
    {
        var from=Stand+new Vector2(0,10);
        var way=Unit(through-from);
        if(way.Y<.08f)way=Unit(new(way.X,.08f));
        var side=new Vector2(-way.Y,way.X);
        float far=Vector2.Distance(from,through);
        var path=new List<Vector2>{from};
        for(float d=34;d<560;d+=34){
            // It runs exactly through the place that she aims at.
            var p=from+way*d+side*bend*12*MathF.Sin((d-far)*.045f);
            path.Add(p);
            if(p.X<Arena.Left || p.X>Arena.Right || p.Y>Arena.Bottom)break;
        }
        return path.ToArray();
    }
    void StepLines(StreetRun hero,float dt)
    {
        foreach(var one in Lines){
            bool down=one.Down;
            one.Time-=dt;
            if(down || !one.Down)continue;
            bool hit=Spiked(one,hero.Feet);
            if(hit){Hit(hero.Feet+new Vector2(0,10));harmed=true;}
            Mind.Result(one.Lead,hit?1:0);Mind.Result(one.Hold,hit?1:0);
        }
        Lines.RemoveAll(l=>l.Time<-.7f);
    }

    // ---- The traveller's own steps
    void Follow(float dt)
    {
        var feet=Eye;
        next-=dt;
        // A step leaves frost behind it. Whoever stands still gets it under the feet.
        if(Time>0 && !Battle.Unseen && (Vector2.Distance(feet,footstep)>21 || next<=0)){
            float wait=TrailBeat*Haste+trailHold.Pick*HoldStep;
            Trail.Add(new(){At=feet,Time=wait,Length=wait});
            footstep=feet;next=.45f;
        }
        if(Time<=0 && !Trail.Exists(s=>!s.Down)){Mind.Result(trailHold,harmed?1:0);trailHold=null;EndTurn();}
    }
    void StepTrail(StreetRun hero,float dt)
    {
        bool struck=false;
        foreach(var one in Trail){
            bool down=one.Down;
            one.Time-=dt;
            if(down || !one.Down || struck || !Frosted(one,hero.Feet))continue;
            struck=true;harmed=true;
            Hit(one.At);
        }
        Trail.RemoveAll(s=>s.Time<-.5f);
    }

    // ---- The white wind
    void Whiten()
    {
        Move();
        galeHold=Mind.Choose(HeadHold);
        // There is always time to reach one shelter, wherever she goes.
        float walk=float.MaxValue;
        foreach(var stone in LakeIce.Stones){
            var behind=stone+Unit(stone-goal)*30;
            if(behind.X<Arena.Left || behind.X>Arena.Right || behind.Y>Arena.Bottom)continue;
            walk=Math.Min(walk,Vector2.Distance(World.Hero.Feet,behind));
        }
        galeLength=Math.Max(WindWarn*Haste,walk/StreetRun.Speed+1.1f)+Vector2.Distance(goal,Stand)/130+galeHold.Pick*HoldStep;
        Gale=galeLength;
        Begin(Turn.Wind,0);
    }
    void StepGale(StreetRun hero,float dt)
    {
        if(Gale is not {} gale)return;
        float later=gale-dt;
        Gale=later;
        if(gale>0 && later<=0){
            bool hit=Blown(hero.Feet);
            if(hit){Hit(Stand);harmed=true;}
            Mind.Note(Habit.Walls,hit?-1:1);
            Mind.Result(place,hit?1:0);Mind.Result(galeHold,hit?1:0);
            place=galeHold=null;
        }
        if(later>-WindSeconds)return;
        Gale=null;
        // The fires have burned down.
        Array.Clear(Lit);
        Mending();
    }
    /// <summary>She bends down to close the cracks.</summary>
    void Mending()
    {
        Blows.Clear();
        Bare(Bent);
        Begin(Turn.Mend,Math.Max(MendSeconds,Vector2.Distance(World.Hero.Feet,Bent)/StreetRun.Speed+1.8f));
    }

    void Finish()
    {
        Shut();
        Driven=true;
        Blows.Clear();Slide=null;Lines.Clear();Trail.Clear();Gale=null;left=0;
        flesh.Life=.1f;
        turn=pause=place=null;
        // Nothing is there. The reflection stays for one more second.
        Begin(Turn.Look,2.6f);
    }
    void End()
    {
        flesh.Life=0;flesh.Below=true;
        Now=Turn.Quiet;
    }
}
