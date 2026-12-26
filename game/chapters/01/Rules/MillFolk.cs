using System;
using System.Linq;
using System.Numerics;

/// <summary>One creature of the mill road and what it is about to do.</summary>
internal sealed class Reaper(string kind,Foe body)
{
    /// <param name="Warn">Seconds of warning before the blow.</param>
    /// <param name="Strike">Seconds in which the blow can land.</param>
    /// <param name="After">Seconds in which it stands open.</param>
    internal readonly record struct Move(float Warn,float Strike,float After){internal float Length=>Warn+Strike+After;}
    internal readonly string Kind=kind;
    internal readonly Foe Body=body;
    internal readonly float MaxLife=body.Life;
    internal readonly Move Blow=MillFolk.Blow(kind);
    /// <summary>The way it means to strike, and the ground it means to hit.</summary>
    internal Vector2 Aim=Vector2.UnitY,Target=body.Enemy;
    /// <summary>Where a charge began.</summary>
    internal Vector2 From=body.Enemy;
    internal float Rest=.4f;
    /// <summary>Seconds since it noticed the traveller. Below zero it has not.</summary>
    internal float Awake=-1;
    /// <summary>The side from which a scythe starts: -1 or 1.</summary>
    internal int Side=1;
    internal bool Struck,Again,Noted;
    internal Wit Wit;
    /// <summary>When it strikes. All of them are slow, so none steps away.</summary>
    internal Poise Poise;
    internal Wit.Choice Pick;
    /// <summary>Seconds that a late strike still holds its warning.</summary>
    internal float Hold;
    internal bool Warning=>Body.Attack>Blow.Strike+Blow.After;
    internal bool Striking=>Body.Attack>Blow.After && !Warning;
    internal bool Open=>Body.Attack>0 && Body.Attack<=Blow.After;
    /// <summary>How far the warning has come, from 0 to 1.</summary>
    internal float Ready=>Warning?1-(Body.Attack-Blow.Strike-Blow.After)/Blow.Warn:0;
    /// <summary>How far the blow has come, from 0 to 1.</summary>
    internal float Swept=>Striking?1-(Body.Attack-Blow.After)/Blow.Strike:Open?1:0;
}

/// <summary>A band on the mill road: strawmen, the neighbour, corn dolls, a plough horse or the mower.</summary>
internal sealed class MillFolk
{
    internal const float ArmReach=46,LongArm=112,ArmWidth=13,ScytheNear=29,ScytheFar=66,ScytheHalf=1.75f,
        ChargeWidth=19,ChargeSpeed=265,RingWide=74,RingTight=27,RingSeconds=3.6f;
    internal static Reaper.Move Blow(string kind)=>kind switch{
        "Strawman"=>new(.8f,.16f,.75f),
        "Neighbour"=>new(1.05f,.14f,1),
        "Plough Horse"=>new(1.1f,.75f,1.15f),
        "Mower"=>new(.95f,.34f,.8f),
        _=>new(0,0,0)
    };
    internal readonly Reaper[] Band;
    readonly Encounter battle;
    readonly Visit world;
    // The dolls share one ring. Its middle follows the traveller slowly.
    internal Vector2 Ring {get;private set;}
    internal float RingSize {get;private set;}=RingWide;
    /// <summary>Seconds until the hands join again after a doll has fallen or the ring has closed.</summary>
    internal float Loose {get;private set;}=1.2f;
    internal bool Joined=>Loose<=0 && Band[0].Kind=="Corn Doll" && Band[0].Awake>=0;
    // Whether somebody has struck yet in this fight.
    bool begun;
    int dolls;
    float turn,hearts;

    internal MillFolk(Visit world,Encounter battle,params (string Kind,Vector2 At,float Life)[] band)
    {
        this.world=world;this.battle=battle;
        Band=band.Select(b=>new Reaper(b.Kind,new Foe{Enemy=b.At,Life=b.Life})).ToArray();
        // The dolls have one way to fight, so they choose nothing.
        foreach(var one in Band)if(one.Kind!="Corn Doll"){one.Wit=new(world,one.Kind);one.Poise=new(world,one.Kind,false,(_,to)=>battle.Constrain(to));}
        dolls=Band.Length;
        Ring=Band[0].Body.Enemy;
    }
    /// <summary>A strawman looks like any other until it turns its head.</summary>
    internal bool Asleep(Foe foe)=>Array.Exists(Band,r=>r.Body==foe && r.Awake<0);
    internal Foe[] Foes=>Band.Select(r=>r.Body).ToArray();
    // One of them strikes at a time, so each warning can be read.
    bool Taken(Reaper but)=>Array.Exists(Band,r=>r!=but && r.Body.Life>0 && r.Body.Attack>r.Blow.After);

    internal void Tick(StreetRun hero,Inventory gear,float dt)
    {
        foreach(var one in Band){
            var f=one.Body;
            f.Flash=Math.Max(0,f.Flash-dt);
            if(f.Life<=0)continue;
            if(battle.Strike(f,hero,gear,Encounter.Unit(f.Enemy-hero.Feet)) && !begun){begun=true;world.Learn(Habit.Waits,-1);}
            one.Poise?.Look(f.Life,one.MaxLife,dt);
            if(f.Life<=0 || f.Frozen>0)continue;
            var gap=hero.Feet-f.Enemy;
            if(one.Awake<0){
                if((battle.Unseen || gap.Length()>Sight(one.Kind)) && f.Flash<=0)continue;
                // One that wakes wakes the others.
                foreach(var other in Band)other.Awake=Math.Max(0,other.Awake);
            }
            float pace=battle.Pace(f,dt);
            one.Awake+=dt;
            one.Rest=Math.Max(0,one.Rest-pace);
            if(one.Kind=="Corn Doll")continue;
            if(f.Attack>0)Act(one,hero,gear,pace);
            else Wander(one,gap,pace);
        }
        // Held Breath stops the clock: nobody moves, not even aside.
        if(dt<=0){}
        else if(Band[0].Kind=="Corn Doll")Dance(hero,gear,dt);
        else Spread();
        hearts=hero.Hearts;
    }
    static float Sight(string kind)=>kind switch{"Strawman"=>104,"Neighbour"=>150,"Plough Horse"=>138,"Mower"=>140,_=>100};
    void Walk(Reaper one,Vector2 way,float far)=>one.Body.Enemy=battle.Constrain(one.Body.Enemy+way*far);
    void Begin(Reaper one,Vector2 at)
    {
        one.Struck=one.Noted=false;
        one.Pick=one.Wit.Choose(one.Body,one.Body.Life/one.MaxLife);
        one.Hold=one.Pick.Late?Wit.Hold:0;
        one.Target=at;
        one.From=one.Body.Enemy;
        one.Aim=Encounter.Unit(at-one.Body.Enemy);
        if(one.Kind=="Mower"){
            // Its choice is the side where the cut starts. Without one, it changes sides.
            float east=Wit.Across(one.Aim).X*-one.Aim.Y+Wit.Across(one.Aim).Y*one.Aim.X;
            one.Side=one.Pick.Output==Wit.East?-Math.Sign(east):one.Pick.Output==Wit.West?Math.Sign(east):-one.Side;
        }
        one.Body.Attack=one.Blow.Length;
        if(!begun){begun=true;world.Learn(Habit.Waits,1);}
        world.Learn(Habit.Distance,Vector2.Distance(at,one.From)/80-1);
    }

    void Wander(Reaper one,Vector2 gap,float dt)
    {
        var f=one.Body;
        if(battle.Unseen)return;
        float far=gap.Length();
        one.Aim=Encounter.Unit(gap);
        var at=f.Enemy+gap;
        bool Moment(bool near)=>one.Poise.Between(f,near && one.Rest<=0 && !Taken(one),f.Life/one.MaxLife,dt) && battle.Starts(f);
        switch(one.Kind){
            case "Strawman":
                // The head turns first. Then it walks.
                if(one.Awake<.8f)return;
                // It learns how close this traveller stands, and starts its swing from there.
                if(Moment(far<34+8*Math.Max(0,world.HabitOf(Habit.Distance))))Begin(one,at);
                else if(far>31)Walk(one,one.Aim,dt*47);
                break;
            case "Neighbour":
                if(one.Awake<.9f)return;
                if(Moment(far<LongArm-12)){Begin(one,at);one.Again=world.HabitOf(Habit.Waits)>.3f;}
                // It lets a quick traveller come, and backs away.
                else if(world.HabitOf(Habit.Waits)<-.3f && far<52)Walk(one,-one.Aim,dt*38);
                else if(far>74)Walk(one,one.Aim,dt*36);
                break;
            case "Plough Horse":
                float start=112+26*world.HabitOf(Habit.Distance);
                if(one.Awake<.6f)return;
                if(Moment(far<start+36))Begin(one,at);
                else if(far<start-34)Walk(one,-one.Aim,dt*42);
                else if(far>start)Walk(one,one.Aim,dt*52);
                break;
            case "Mower":
                if(one.Awake<.7f)return;
                if(Moment(far<ScytheFar-10))Begin(one,at);
                else if(far>38)Walk(one,one.Aim,dt*41);
                break;
        }
    }

    void Act(Reaper one,StreetRun hero,Inventory gear,float dt)
    {
        var f=one.Body;
        var gap=hero.Feet-f.Enemy;
        // The aim follows for the first part of the warning. Then it is fixed, so a step aside works.
        if(one.Warning && one.Ready<(one.Kind=="Neighbour"?.6f:.5f)){
            one.Target=battle.Seen(hero.Feet);
            one.Aim=Encounter.Unit((one.Kind=="Mower"?one.Target:Wit.Spot(one.Pick,f.Enemy,one.Target))-f.Enemy);
        }
        f.Facing=((int)MathF.Round(MathF.Atan2(one.Aim.Y,one.Aim.X)*4/MathF.PI)+8)%8;
        // A late strike stops for a moment at the end of its warning, with the warning still in sight.
        if(one.Hold>0 && one.Warning && f.Attack-dt<=one.Blow.Strike+one.Blow.After+.02f){one.Hold-=dt;return;}
        f.Attack=Math.Max(0,f.Attack-dt);
        if(one.Striking){
            if(one.Kind=="Plough Horse"){
                var before=f.Enemy;
                Walk(one,one.Aim,dt*ChargeSpeed);
                // It digs in when the ground ends.
                if(Vector2.Distance(before,f.Enemy)<dt*ChargeSpeed*.4f)f.Attack=one.Blow.After;
            }
            if(!one.Struck && Reaches(one,hero.Feet)){
                one.Struck=true;
                one.Wit.Result(one.Pick,1);
                float had=hero.Hearts;
                battle.ResolveHit(hero,gear,Encounter.Unit(f.Enemy-hero.Feet),Encounter.AttackKind.Melee,Harm(one.Kind));
                if(hero.Hearts<had)one.Poise.Hit();
            }
        }
        if(one.Open && !one.Noted){
            // The aim was fixed at the target, so the way from there is the dodge.
            one.Noted=true;
            world.Learn(Habit.Stands,one.Struck || Vector2.Distance(hero.Feet,one.Target)<6?1:-1);
            one.Wit.Result(one.Pick,0);
            if(!one.Struck)world.Learn(Habit.DodgeSide,Vector2.Dot(hero.Feet-one.Target,Wit.Across(one.Aim))/24);
        }
        if(f.Attack>0)return;
        one.Rest=one.Kind=="Plough Horse"?.7f:.45f;
        // It waves a second time at a traveller who waits.
        if(one.Again && gap.Length()<LongArm-12 && battle.Starts(f)){one.Again=false;Begin(one,hero.Feet);}
    }
    /// <summary>Whether a blow that is on its way could land on this spot. The checks and the practice players ask.</summary>
    internal bool Threatens(Vector2 spot)
    {
        foreach(var one in Band){
            if(one.Body.Life<=0)continue;
            if(one.Kind=="Corn Doll"){
                if(Joined && RingSize<48 && Vector2.Distance(spot,Ring)<34)return true;
                continue;
            }
            if(!one.Warning && !one.Striking || one.Warning && one.Ready<.45f)continue;
            var gap=spot-one.Body.Enemy;
            float far=gap.Length(),along=Vector2.Dot(gap,one.Aim),off=Math.Abs(gap.X*one.Aim.Y-gap.Y*one.Aim.X);
            if(one.Kind switch{
                "Strawman"=>far<ArmReach+5 && along>far*.45f,
                "Neighbour"=>along>-14 && along<LongArm+8 && off<ArmWidth+7,
                "Plough Horse"=>along>-20 && off<34,
                _=>far>ScytheNear-3 && far<ScytheFar+7
            })return true;
        }
        return false;
    }
    static float Harm(string kind)=>kind is "Mower" or "Plough Horse"?1:.5f;

    /// <summary>Whether a point is inside the blow at this moment.</summary>
    internal static bool Reaches(Reaper one,Vector2 point)
    {
        var gap=point-one.Body.Enemy;
        float far=gap.Length(),along=Vector2.Dot(gap,one.Aim),off=Math.Abs(gap.X*one.Aim.Y-gap.Y*one.Aim.X);
        switch(one.Kind){
            case "Strawman":return far<ArmReach && along>far*.62f;
            case "Neighbour":return along>-6 && along<LongArm && off<ArmWidth;
            case "Plough Horse":return far<26 && off<ChargeWidth && along>-8;
            case "Mower":
                // Step in under the blade, or stay out of its reach.
                if(far<ScytheNear || far>ScytheFar)return false;
                float angle=MathF.Atan2(gap.Y*one.Aim.X-gap.X*one.Aim.Y,along)*one.Side;
                return angle<ScytheHalf && angle>-ScytheHalf && angle<=Blade(one);
        }
        return false;
    }
    /// <summary>The angle of the scythe from the aim, on its own side. It runs from one end of the cut to the other.</summary>
    internal static float Blade(Reaper one)=>-ScytheHalf+2*ScytheHalf*one.Swept;

    // The dolls hold hands around the traveller and close in. A fallen doll breaks the ring for a while.
    void Dance(StreetRun hero,Inventory gear,float dt)
    {
        var up=Band.Where(r=>r.Body.Life>0).ToArray();
        if(up.Length==0 || Band.All(r=>r.Awake<0))return;
        if(up.Length<dolls){
            dolls=up.Length;
            Loose=1.7f;RingSize=RingWide;
        }
        // It learns when this traveller heals. The ring closes faster in that moment.
        float hurry=hearts>0 && hero.Hearts>hearts && world.HabitOf(Habit.Heals)>.2f?RingSize*.25f*world.HabitOf(Habit.Heals):0;
        var feet=battle.Seen(hero.Feet);
        // They let go when they cannot see the traveller.
        if(battle.Unseen)Loose=Math.Max(Loose,.5f);
        if(Loose>0){
            Loose=Math.Max(0,Loose-dt);
            Ring=feet;
            RingSize=RingWide;
        }else{
            var drift=feet-Ring;
            Ring+=Encounter.Unit(drift)*Math.Min(drift.Length(),dt*58);
            // The ring closes only while the traveller is inside it.
            if(drift.Length()<RingSize)RingSize=Math.Max(RingTight,RingSize-dt*(RingWide-RingTight)/RingSeconds-hurry);
            else RingSize=Math.Min(RingWide,RingSize+dt*40);
        }
        turn+=dt*.35f;
        for(int i=0;i<up.Length;i++){
            var f=up[i].Body;
            float angle=turn+i*MathF.Tau/up.Length;
            var place=Ring+new Vector2(MathF.Cos(angle),MathF.Sin(angle)*.86f)*RingSize;
            var way=place-f.Enemy;
            float speed=(Loose>0?46:92)*battle.Pace(f,1);
            f.Enemy=battle.Constrain(f.Enemy+Encounter.Unit(way)*Math.Min(way.Length(),dt*speed));
            up[i].Aim=Encounter.Unit(feet-f.Enemy);
        }
        // Hands that are frozen can't close the ring.
        if(Array.Exists(up,r=>r.Body.Frozen>0) || Loose>0 || RingSize>RingTight || up.Min(r=>Vector2.Distance(r.Body.Enemy,hero.Feet))>36)return;
        var near=up.MinBy(r=>Vector2.Distance(r.Body.Enemy,hero.Feet));
        Loose=1.7f;
        if(battle.Starts(near.Body))battle.ResolveHit(hero,gear,near.Aim*-1,Encounter.AttackKind.Melee,.5f);
    }

    void Spread()
    {
        for(int i=0;i<Band.Length;i++)for(int j=0;j<i;j++){
            var a=Band[i];var b=Band[j];
            if(a.Body.Life<=0 || b.Body.Life<=0 || a.Striking || b.Striking || a.Body.Frozen>0 || b.Body.Frozen>0)continue;
            var gap=a.Body.Enemy-b.Body.Enemy;
            if(gap.Length()>=40)continue;
            var push=Encounter.Unit(gap)*Math.Min(2,40-gap.Length())*.5f;
            a.Body.Enemy=battle.Constrain(a.Body.Enemy+push);
            b.Body.Enemy=battle.Constrain(b.Body.Enemy-push);
        }
    }
}
