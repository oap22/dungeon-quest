using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

/// <summary>Mudbell, a toad as large as a cart, in the mud below the mill. Its throat rings like a church bell.
/// Two small ones repeat it a moment later, a little wrong.</summary>
/// <remarks>The first miniboss, so it stays easy: one attack at a time, and each one shows its ground first.</remarks>
internal sealed class BellToad
{
    internal enum Do { Rest,Swell,Ring,Crouch,Air,Land,Gape,Lick,Choke }
    internal const float RingSize=78,EchoSize=34,JumpSize=40,TongueWidth=9,FullFrom=.3f;
    internal Do State {get;private set;}=Do.Rest;
    internal float T {get;private set;}
    internal float Lasts {get;private set;}=1.2f;
    internal float Part=>Lasts<=0?0:Math.Clamp(T/Lasts,0,1);
    /// <summary>Seconds since it fell.</summary>
    internal float After {get;private set;}
    internal bool Past {get;}
    internal int Moves {get;private set;}
    internal readonly List<Danger> Blows=new();
    internal Foe Body=>battle.Foes[0];
    internal ReadOnlySpan<Foe> Small=>battle.Foes.AsSpan(1);
    static readonly string[] echoes={"echo1","echo2"};
    readonly List<Danger> standing=new();
    /// <summary>Where a jump began and where it ends, or the far end of the tongue.</summary>
    internal Vector2 From {get;private set;}
    internal Vector2 Goal {get;private set;}
    /// <summary>For each small one: the way of its hop, and how far the hop is.</summary>
    internal readonly (Vector2 From,Vector2 To,float T)[] Hops=new (Vector2,Vector2,float)[2];
    internal bool Open=>State==Do.Choke;
    /// <summary>The throat is full: a hit now breaks the ring.</summary>
    internal bool Full=>State==Do.Swell && Part>FullFrom;
    readonly Encounter battle;
    readonly Visit world;
    readonly Wit wit;
    /// <summary>For the training tool.</summary>
    internal Wit Mind=>wit;
    Wit.Choice choice;
    int last=-1,before=-1;
    float life;
    bool landed;
    Vector2 stood;

    internal BellToad(Visit visit,Encounter fight)
    {
        world=visit;battle=fight;
        Past=visit.Progress.Mudbell;
        Body.Enemy=new(326,140);life=Body.Life;
        battle.Foes[1].Enemy=new(238,104);battle.Foes[2].Enemy=new(408,190);
        wit=new(visit,"Mudbell",Wit.At,Wit.West,Wit.East);
    }
    /// <summary>The nearest part of the body, which is far wider than a point.</summary>
    internal Vector2 Near(Vector2 p)
    {
        var d=(p-Center)/new Vector2(40,14);
        return d.Length()<=1?p:Center+Vector2.Normalize(d)*new Vector2(40,14);
    }
    Vector2 Center=>Body.Enemy+new Vector2(0,-12);
    internal bool Covers(Vector2 p)=>Body.Life>0 && State!=Do.Air && ((p-Center)/new Vector2(56,24)).LengthSquared()<1;
    internal bool Reachable(Foe foe)=>foe.Life>0 && (foe!=Body || State!=Do.Air);
    internal bool Threat(Vector2 p,float margin=6)=>Blows.Any(b=>!b.Landed && b.Holds(p,margin));
    void Enter(Do state,float lasts){State=state;T=0;Lasts=lasts;}
    Danger Mark(Danger blow){blow.Left=blow.Warn;Blows.Add(blow);return blow;}

    internal void Tick(StreetRun hero,Inventory gear,float dt)
    {
        foreach(var foe in battle.Foes)foe.Flash=Math.Max(0,foe.Flash-dt);
        foreach(var blow in Blows)if(blow.Landed)blow.Age+=dt;
        Blows.RemoveAll(b=>b.Landed && b.Age>.8f);
        if(Body.Life<=0){Blows.RemoveAll(b=>!b.Landed);After+=dt;return;}
        foreach(var foe in Small)if(foe.Life>0)battle.Strike(foe,hero,gear,Encounter.Unit(foe.Enemy-hero.Feet));
        if(State!=Do.Air){
            // A weapon reaches the nearest side of the body. Its skin is thick: only a broken throat takes the whole blow.
            var home=Body.Enemy;
            Body.Enemy=Near(hero.Feet);
            float hurt=Body.Life;
            if(battle.Strike(Body,hero,gear,Encounter.Unit(Body.Enemy-hero.Feet)) && !Open)Body.Life+=(hurt-Body.Life)*.5f;
            Body.Enemy=home;Body.Recoil=default;
        }
        bool wounded=Body.Life<life;
        life=Body.Life;
        if(life<=0 || dt<=0)return;
        float step=battle.Pace(Body,dt);
        T+=step;
        // A small one in the ice repeats nothing.
        for(int i=1;i<battle.Foes.Length;i++)if(battle.Foes[i].Frozen>0)Hush(echoes[i-1]);
        // The one rule of this fight: strike the bell before it rings.
        if(wounded && Full){
            Blows.RemoveAll(b=>!b.Landed);
            Enter(Do.Choke,2.3f);
            return;
        }
        standing.Clear();standing.AddRange(Blows);
        foreach(var blow in standing){
            if(blow.Landed)continue;
            blow.Left-=step;
            if(blow.Left>0)continue;
            blow.Landed=true;
            if(!blow.Holds(hero.Feet))continue;
            float health=hero.Hearts;
            battle.ResolveHit(hero,gear,Encounter.Unit((blow.Shape==Danger.Form.Disc?blow.At:Body.Enemy)-hero.Feet+new Vector2(0,.01f)),Encounter.AttackKind.Melee,blow.Damage);
            if(hero.Hearts<health && !blow.Kind.StartsWith("echo"))landed=true;
        }
        // Nobody is pinned between the ring and a small one.
        foreach(var foe in Small)foe.Below=State is Do.Swell or Do.Ring;
        Hop(step);
        bool over=T>=Lasts;
        switch(State){
            case Do.Rest:if(over && !battle.Unseen && !Blows.Exists(b=>!b.Landed))Decide(hero);break;
            case Do.Swell:if(over){Repeat("ring");Enter(Do.Ring,.9f);}break;
            case Do.Ring:if(over)Rest(1.1f);break;
            case Do.Crouch:if(over){
                From=Body.Enemy;stood=hero.Feet;
                // The shadow follows the choice, not the traveller's later steps.
                Goal=Vector2.Clamp(Wit.Spot(choice,Body.Enemy,battle.Seen(hero.Feet)),new(150,122),new(330,206));
                Mark(new(){At=Goal,Size=JumpSize,Warn=1.15f,Kind="jump"});
                Enter(Do.Air,1.15f);
            }break;
            case Do.Air:
                Body.Below=true;
                Body.Enemy=Vector2.Lerp(From,Goal,Part);
                if(!over)break;
                Body.Below=false;Body.Enemy=Goal;
                Learned(hero);Repeat("jump");Enter(Do.Land,1.5f);
                break;
            case Do.Gape:if(over){Learned(hero);Enter(Do.Lick,.8f);}break;
            case Do.Land:case Do.Lick:case Do.Choke:if(over)Rest(State==Do.Choke?.5f:.8f);break;
        }
    }
    void Rest(float lasts)=>Enter(Do.Rest,lasts);
    void Learned(StreetRun hero)
    {
        wit.Result(choice,landed?1:0);
        if(!landed)world.Learn(Habit.StepSide,(hero.Feet.X-stood.X)/28);
    }
    void Decide(StreetRun hero)
    {
        var feet=battle.Seen(hero.Feet);
        float far=Vector2.Distance(feet,Body.Enemy);
        // The bell comes first, so that the player learns it. Then never the same move twice, and the bell at least every third time.
        int move=last<0?0:last!=0 && before!=0?0:last==0?(far is >60 and <165?2:1):last==1?(far<110?0:2):(far<100?0:1);
        string[] names={"ring","jump","tongue"};
        for(int i=0;i<3 && battle.Banned(names[move]);i++)move=(move+1)%3;
        if(!battle.Starts(Body,names[move]))return;
        before=last;last=move;Moves++;landed=false;stood=hero.Feet;
        if(move==0){
            Enter(Do.Swell,1.75f);
            Mark(new(){At=Body.Enemy,Size=RingSize,Warn=1.75f,Kind="ring"});
            return;
        }
        choice=wit.Choose(Body,Body.Life/Encounter.BossLife);
        if(move==1){Enter(Do.Crouch,.55f);return;}
        var aim=Wit.Spot(choice,Body.Enemy,feet);
        Goal=Encounter.Inside(Body.Enemy+Encounter.Unit(aim-Body.Enemy)*Math.Clamp(Vector2.Distance(aim,Body.Enemy)+34,90,178));
        Mark(new(){Shape=Danger.Form.Lane,At=Body.Enemy,To=Goal,Size=TongueWidth,Warn=1.1f,Kind="tongue"});
        Enter(Do.Gape,1.1f);
    }
    /// <summary>The small ones heard it. They do the same, too late and not quite right.</summary>
    void Repeat(string kind)
    {
        int i=0;
        foreach(var foe in Small){
            i++;
            if(foe.Life<=0 || foe.Frozen>0)continue;
            Mark(new(){At=Hops[i-1].T>0?Hops[i-1].To:foe.Enemy,Size=kind=="ring"?EchoSize:EchoSize-8,Warn=.65f+i*.32f,Damage=.5f,Kind=echoes[i-1]});
        }
    }
    void Hush(string echo)=>Blows.RemoveAll(b=>!b.Landed && b.Kind==echo);
    /// <summary>This small one has marked ground that it did not hit yet.</summary>
    bool Echoes(string echo)
    {
        foreach(var b in Blows)if(b.Kind==echo && !b.Landed)return true;
        return false;
    }
    void Hop(float dt)
    {
        int i=-1;
        foreach(var foe in Small){
            i++;
            if(foe.Life<=0 || foe.Frozen>0)continue;
            var hop=Hops[i];
            if(hop.T>0){
                hop.T=Math.Max(0,hop.T-battle.Pace(foe,dt)*2.1f);
                foe.Enemy=Encounter.Inside(Vector2.Lerp(hop.To,hop.From,hop.T));
                Hops[i]=hop;
                continue;
            }
            // They keep to its sides, and they never attack by themselves.
            if(Echoes(echoes[i]) || foe.Flash>0 || State is not (Do.Rest or Do.Gape))continue;
            var home=Encounter.Inside((State==Do.Air?Goal:Body.Enemy)+new Vector2(i==0?-88:88,i==0?22:14));
            if(home.X<44 || home.X>436)home=Encounter.Inside(Body.Enemy+new Vector2(i==0?-30:30,62));
            var gap=home-foe.Enemy;
            if(gap.Length()<14)continue;
            var to=foe.Enemy+Vector2.Normalize(gap)*Math.Min(gap.Length(),32);
            if(Vector2.Distance(to,world.Hero.Feet)<26)continue;
            Hops[i]=(foe.Enemy,to,1);
        }
    }
}
