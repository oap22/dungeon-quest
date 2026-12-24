using System;
using System.Linq;
using System.Numerics;

internal sealed class RiverTrial(Visit visit):Trial(visit)
{
    internal static readonly Vector2[] Outlets={new(132,99),new(348,99),new(348,197),new(132,197)};
    internal bool Late=>Rank>=2;
    internal float Clock,Opening,Light;
    internal int Cycle,Valve=-1;
    internal Vector2 Mark;
    internal bool Lit=>Light>0;
    internal bool Casting=>Opening<=0;
    internal float Span=>Late?4.8f:5.8f;
    internal float SafeX=>130+75*lane;
    internal bool Roots=>Species=="Sylvaran";
    internal bool Serpent=>Species=="Varkun";
    internal bool Alive=>!Battle.Cleared;
    /// <summary>How often the knight has grown back. Only the drawing uses it.</summary>
    internal int Regrown;
    internal bool Healing=>Species=="Knight" && Clock>5 && !Lit;
    internal float Warning=>!Roots?Late?1.35f:1.65f:Wave>0?Late?.85f:1:Late?1.25f:1.4f;
    /// <summary>The Ember Lantern holds small foes still, then needs time to gather light.</summary>
    internal const float StaggerSeconds=1.2f,RechargeSeconds=6;
    internal float Recharge {get;private set;}
    internal float RechargePart=>Recharge/RechargeSeconds;
    internal bool Lantern=>World.Temple.Door=="grove" && World.Has("Ember Lantern");
    internal bool Staggered(int index)=>Pack!=null?Pack.Pack[index].Daze>0:shaken[index]>0;
    /// <summary>The Sanctum's small foes fight as a pack.</summary>
    internal Wilds Pack {get;private set;}
    /// <summary>The creatures of the Foundry share one heartbeat.</summary>
    internal Horde Horde {get;private set;}
    /// <summary>Brambles that are burning down, with the time since they caught fire.</summary>
    internal readonly System.Collections.Generic.List<(Visit.Fitting What,float Age)> Fires=new();
    /// <summary>Where a foe looks: at the hero, or along an attack that is already set.</summary>
    internal Vector2 Aim(int index)=>Horde!=null?Horde.Pack[index].Aim:Pack!=null?Pack.Pack[index].Aim:Battle.Foes[index].Attack>1.15f?directions[index]:Unit(World.Hero.Feet-Battle.Foes[index].Enemy);
    internal const int KnightLife=7,TreeLife=20;
    const float KnightLight=2.8f,ArrowSet=1.95f;
    readonly float[] shaken=new float[4];
    float water;
    bool warned,burst,second;
    readonly Vector2[] directions=new Vector2[4];

    /// <summary>The four floor stones of the Heart Stair, in the order that wakes them: the way a tree grows.</summary>
    internal static readonly (string Name,Vector2 At)[] Stones={("Seed",new(286,196)),("Root",new(194,118)),("Leaf",new(286,118)),("Flower",new(194,196))};
    internal bool Stair=>World.Temple.Door=="grove" && World.Chamber.Name=="Heart Stair";
    /// <summary>How many stones are awake.</summary>
    internal int Woken {get;private set;}
    /// <summary>Counts down after a wrong step.</summary>
    internal float Sour {get;private set;}
    int trodden=-1;
    internal static int StoneAt(Vector2 p)=>Array.FindIndex(Stones,s=>((p-s.At)/new Vector2(21,13)).LengthSquared()<1);
    internal override bool Allows(Visit.Hall next)=>!Stair || next.Guardian=="" || Woken==Stones.Length;
    void StepStones(Vector2 feet,float dt)
    {
        Sour=Math.Max(0,Sour-dt);
        int stone=StoneAt(feet);
        bool entered=stone>=0 && stone!=trodden;
        trodden=stone;
        // A stone that is awake stays quiet, so the hero may cross it again.
        if(!entered || stone<Woken)return;
        if(stone>Woken){Woken=0;Sour=.9f;return;}
        if(++Woken<Stones.Length)return;
        World.Progress.HeartAwake=true;
        World.Rewards.Add(new("seal",1,0,"The heart wakes","Seed, root, leaf and flower. The roots let go of the last door."));
    }

    internal override bool SignatureAllowed(Foe foe)=>Horde!=null?Horde.Reachable(foe):!Serpent && (!Roots || Opening>0) && Species!="Knight" && foe.Enemy.X>=0 && Pack?.Reachable(foe)!=false;
    internal override bool LungeOnly(Foe foe)=>Horde!=null?Horde.Lunged(foe):Pack?.Reachable(foe)==false;
    internal override bool Movable(Foe foe)=>Horde!=null?Horde.Movable(foe):Pack!=null || !Serpent && Species!="Knight" && (!Roots || foe!=Battle.Foes[0]);
    internal override string Kind(Foe foe)=>Horde!=null?Horde.KindOf(foe):Pack!=null?Array.Find(Pack.Pack,w=>w.Body==foe)?.Kind ?? Species:Roots && foe!=Battle.Foes[0]?"Rootling":Species;
    /// <summary>Who waits in each hall of the Foundry.</summary>
    static Fiend[] Foundry(string hall)=>hall switch{
        "Survey Office"=>new Fiend[]{new Galaxy(322,104,2),new Galaxy(160,190,2)},
        "The Anvil"=>new Fiend[]{new Miner(322,104,3),new Miner(150,92,3)},
        "Lower Smelter"=>new Fiend[]{new StarEyed(322,104,2.5f),new StarEyed(150,196,2.5f)},
        "Copper Press"=>new Fiend[]{new HollowStar(322,104,4),new Miner(140,190,2)},
        _=>null
    };
    static readonly System.Collections.Generic.Dictionary<string,(string Kind,int X,int Y,float Life)[]> groups=new(){
        ["Watch of Briars"]=new[]{("Briarwolf",170,96,2.5f),("Briarwolf",310,96,2.5f),("Briarwolf",240,62,2.5f)},
        ["Drowned Cloister"]=new[]{("Spitter",330,60,3f),("Spitter",330,232,3f),("Rootling",240,145,3f)},
        ["Thorn Labyrinth"]=new[]{("Rootling",262,60,3f),("Rootling",172,236,3f),("Rootling",66,206,3f)},
        ["Root Gallery"]=new[]{("Briarwolf",250,60,3f),("Briarwolf",120,150,3f),("Spitter",60,60,3f)},
        ["Archive"]=new[]{("Archer",322,104,3f),("Archer",300,176,3f)},
        ["Fallen Shelves"]=new[]{("Archer",400,60,3f),("Archer",60,60,3f),("Sporecap",240,120,3f)},
        ["Hanging Gardens"]=new[]{("Sporecap",322,104,3f),("Sporecap",306,182,3f),("Sporecap",176,72,3f)},
        ["Heart Stair"]=new[]{("Briarwolf",180,80,3f),("Briarwolf",300,80,3f),("Archer",240,50,3f),("Rootling",240,120,3f)}};
    internal override void Start(bool cleared)
    {
        // Whoever has seen the Crown has already woken the stones.
        if(Stair && (World.Progress.HeartAwake || World.Progress.Visited.Contains("grove/8")))Woken=Stones.Length;
        if(cleared || Species=="")return;
        if(World.Temple.Door=="grove" && groups.TryGetValue(World.Chamber.Name,out var group)){
            var pack=group.Select(g=>new Wild(g.Kind,new Foe{Enemy=World.Clear(new(g.X,g.Y)),Life=g.Life})).ToArray();
            Battle.Foes=pack.Select(w=>w.Body).ToArray();
            Pack=new(World,Battle,pack,(_,to)=>World.Ground(to),World.Steer,World.ClearWay,Cut,p=>World.Clear(p));
            return;
        }
        if(World.Temple.Door=="mines" && Foundry(World.Chamber.Name) is {} folk){
            Horde=Horde.InHall(World,1,folk);
            return;
        }
        int life=Roots?TreeLife:Serpent?6:Species=="Knight"?KnightLife:2;
        var boss=new Foe{Enemy=Roots?new(240,77):Serpent?Outlets[0]:new(240,122),Life=life};
        // Start beside the furniture, not inside it or hidden behind it.
        if(World.Furnished)boss.Enemy=new(322,104);
        Battle.Foes=Roots?new[]{boss,new Foe(),new Foe()}:new[]{boss};
        Mark=World.Feet;
        if(Roots)Mind=new(World,this);
    }
    /// <summary>Where to stand to burn the next bramble of the labyrinth, or null when the way is open.</summary>
    internal Vector2? Maze(Vector2 from)
    {
        // Brambles lie from east to west, so the nearest one to the east door comes first.
        var next=World.Fittings.Where(f=>f.Kind=="bramble").OrderByDescending(f=>f.Body.At.X).FirstOrDefault();
        return next==null?null:next.Body.At+new Vector2(from.X>next.Body.At.X?26:-26,0);
    }
    void Cut(Foe foe)
    {
        Strike(foe,1,5);
    }

    int Nearby=>Array.FindIndex(Outlets,p=>Vector2.Distance(World.Feet,p)<38);
    internal override bool SortsFurniture=>true;
    internal override string Prompt=>World.BrambleNear!=null?"Burn the brambles":World.DryWall is {} dry?World.Marked(dry.Id)?"Three old marks":"Burn the dry roots":WestDoor?"":!Alive?"":Serpent && Nearby>=0?"Sluice":
        Lantern && Recharge<=0?"Ember Lantern":"";

    // The brambles at the west door burn before the lantern turns on a foe.
    bool WestDoor=>World.Brambles && World.AtObject;
    internal override bool Use()
    {
        if(World.BrambleNear is {} bramble){
            World.Burn(bramble);
            Fires.Add((bramble,0));
            return true;
        }
        if(World.DryWall is {} wall){
            bool across=wall.Side<2;
            Fires.Add((new("wall",new(wall.At,across?26:5,across?5:26,true)),0));
            World.OpenWall();
            return true;
        }
        if(WestDoor)return false;
        if(!Alive)return false;
        if(Serpent && Nearby>=0){Valve=Nearby;water=2;return true;}
        if(Prompt=="Ember Lantern"){
            // The knight's duel keeps its own rhythm.
            bool knight=Species=="Knight";
            Light=knight?KnightLight:StaggerSeconds;
            Recharge=RechargeSeconds;
            if(knight)Opening=2.2f;
            else if(Pack!=null)Pack.Dazzle(StaggerSeconds);
            else for(int i=Roots?1:0;i<Battle.Foes.Length;i++)if(Battle.Foes[i].Life>0){
                shaken[i]=StaggerSeconds;
                Battle.Foes[i].Attack=0;
            }
            return true;
        }
        return false;
    }

    internal override void Tick(StreetRun hero,Inventory gear,float dt)
    {
        for(int i=Fires.Count-1;i>=0;i--){
            Fires[i]=(Fires[i].What,Fires[i].Age+dt);
            if(Fires[i].Age>1.4f)Fires.RemoveAt(i);
        }
        // It runs before the end of the fight is seen, because a beaten slime breaks into two.
        Horde?.Tick(hero,gear,dt);
        if(!Alive){
            Pack?.Clouds.Clear();
            // The flash fades even when the fight ends under it.
            Light=Math.Max(0,Light-dt);
            if(Stair)StepStones(hero.Feet,dt);
            return;
        }
        Clock+=dt;
        Opening=Math.Max(0,Opening-dt);
        Light=Math.Max(0,Light-dt);
        Recharge=Math.Max(0,Recharge-dt);
        if(Horde!=null)return;
        if(Pack!=null){Pack.Tick(hero,gear,dt);return;}
        foreach(var f in Battle.Foes)f.Flash=Math.Max(0,f.Flash-dt);
        var boss=Battle.Foes[0];
        if(Roots)Everroot(boss,dt);
        else if(Serpent)Wyrm(boss,dt);
        else{
            for(int i=0;i<Battle.Foes.Length;i++)Creature(Battle.Foes[i],i,dt,Species);
            // The knight pulls new vines up every seven seconds, unless light falls on them.
            if(Clock>(Species=="Knight"?7:5)){
                if(Healing && boss.Life>0 && !boss.Burnt){
                    if(boss.Life<KnightLife)Regrown++;
                    boss.Life=Math.Min(KnightLife,boss.Life+1);
                }
                Clock=0;
            }
        }
    }

    void Creature(Foe foe,int index,float dt,string kind)
    {
        if(foe.Life<=0)return;
        var delta=World.Hero.Feet-foe.Enemy;
        var dir=Unit(delta);
        bool knight=kind=="Knight";
        bool ranged=kind is "Archer" or "Spitter";
        bool hammer=World.Gear.Item(20)=="hammer";
        if(!knight || !Healing)Strike(foe,1,knight?0:5);
        if(foe.Life<=0 || knight && (Opening>0 || Healing))return;
        if(shaken[index]>0){shaken[index]-=dt;return;}
        if(foe.Attack<=0){
            if(Battle.Unseen)return;
            // A stone in the way stops an arrow and a charge. Walk around it first.
            if(delta.Length()<(ranged?210:knight?60:85)*World.Hero.Sight(World.Gear) && World.ClearWay(foe.Enemy,World.Hero.Feet) && Battle.Starts(foe)){
                directions[index]=dir;
                foe.Attack=2.4f;
            }else{
                dir=World.Steer(foe.Enemy,World.Hero.Feet);
                foe.Enemy=World.Ground(foe.Enemy+dir*dt*(Late?50:40));
            }
            return;
        }
        float old=foe.Attack;
        foe.Attack=Math.Max(0,old-dt);
        if(ranged){
            // An archer follows the hero through the draw, then holds still for a moment.
            if(kind=="Archer" && foe.Attack>ArrowSet)directions[index]=dir;
            if(old>1.65f && foe.Attack<=1.65f){
                // An arrow leaves from the bow, not from the boots.
                var from=kind=="Archer"?World.Ground(foe.Enemy+directions[index]*14):foe.Enemy;
                Shoot(from,from+directions[index]);
            }
            if(foe.Attack<1)foe.Enemy=World.Ground(foe.Enemy+new Vector2(MathF.Sign(240-foe.Enemy.X)*dt*40,0));
        }else if(foe.Attack is <=1.65f and >1.15f){
            foe.Enemy=World.Ground(foe.Enemy+directions[index]*dt*(knight?36:176));
            if(delta.Length()<(knight?52:22)){Hit(foe.Enemy);foe.Attack=1.15f;}
        }
    }

    internal bool Threat(Vector2 p)
    {
        if(Serpent)return Vector2.Distance(p,Mark)<37 || Late && Math.Abs(p.Y-145)<12;
        return Math.Abs(p.X-SafeX)>QuietHalf && (Math.Abs(p.Y-Mark.Y)<30 ||
            Vector2.Distance(p,Mark)<54 || Late && Math.Abs(p.X-240)<25 || Phase>0 || Cycle%3==2);
    }

    /// <summary>The fight has three parts. Each third of the tree's life adds one burst of roots before the mouth opens.</summary>
    internal int Phase=>!Roots?0:Battle.Foes[0].Life>TreeLife*2/3f?0:Battle.Foes[0].Life>TreeLife/3f?1:2;
    /// <summary>Which burst of this round is on its way, counted from 0.</summary>
    internal int Wave {get;private set;}
    int waves=1,round;
    /// <summary>The tree chooses its attacks. The rules below keep every one of them fair.</summary>
    internal EverrootMind Mind {get;private set;}
    // Quiet ground moves one lane at a time, so a traveller who runs always gets there.
    int lane=1;
    EverrootMind.Move lure,spit,sprout,snatch;
    float hearts,reached,reach;
    bool returned,guarded;
    void NextLane()
    {
        lure=Mind.Choose(EverrootMind.Head.Lane,side=>side==0?lane>0:lane<3);
        lane+=lure.Pick==0?-1:1;
        reached=-1;
    }
    /// <summary>The tree spits where its mind tells it to, or keeps its mouth shut.</summary>
    void Spit(Foe tree)
    {
        spit=Mind.Choose(EverrootMind.Head.Shot);
        returned=guarded=false;
        if(spit.Pick==EverrootMind.Withhold){Mind.Result(spit,0);spit=null;return;}
        // A step to the side during the flight, never more than the hero can walk.
        float step=spit.Pick==0?0:Math.Min(34,Vector2.Distance(World.Hero.Feet,tree.Enemy)*.45f);
        Shoot(tree.Enemy,World.Hero.Feet+new Vector2(spit.Pick==1?-step:step,0));
    }
    /// <summary>Sees how the shot ended. The shot itself flies between two ticks.</summary>
    void WatchShot()
    {
        if(spit==null)return;
        if(Battle.Shot is {} shot){
            returned|=shot.Reflected;
            guarded|=World.Hero.GuardHeld;
            return;
        }
        Mind.Result(spit,World.Hero.Hearts<hearts-.01f?1:returned?-2:0,guarded:returned || guarded);
        spit=null;
    }
    internal override void Defeated()=>WatchShot();
    internal override bool Crowd=>Pack!=null;
    internal override string Needs=>Serpent?"hammer":"sword";
    static readonly string[] rootParts={"Part 1: one burst","Part 2: two bursts in a row","Part 3: three bursts in a row"};
    internal override string[] Parts=>Roots?rootParts:base.Parts;
    internal override void SkipTo(int part)
    {
        if(!Roots){base.SkipTo(part);return;}
        // The next third starts just below the line, so the first swing never decides it.
        Battle.Foes[0].Life=MathF.Floor(TreeLife*(3-part)/3f);
        waves=Phase+1;
    }
    internal const float QuietHalf=34,RootBlow=4/3f,Round=4.2f;
    /// <summary>Roots that seize the ground under a traveller who stands still at the open mouth.</summary>
    internal Vector2 Grasp {get;private set;}
    internal float Grab {get;private set;}
    internal bool Grasping=>Grab>0;
    internal const float GraspReach=24,GraspWarning=.7f,GraspRise=.25f;
    float rest;
    void Seize(float dt)
    {
        if(Grab>0){
            float old=Grab;
            Grab=Math.Max(0,Grab-dt);
            if(old>GraspRise && Grab<=GraspRise){
                bool caught=Vector2.Distance(World.Hero.Feet,Grasp)<GraspReach;
                if(caught)Hit(Grasp);
                Mind.Result(snatch,caught?1:0);
                snatch=null;
            }
            return;
        }
        rest-=dt;
        if(Phase==0 || Opening<=0 || rest>0 || Battle.Shot is {Reflected:false} ||
            // One warning at a time: the roots wait while a rootling jumps.
            Battle.Foes[1] is {Life:>0,Attack:>1.15f})return;
        snatch=Mind.Choose(EverrootMind.Head.Grasp);
        // The ring shows the ground, so a step ahead only catches a traveller who takes that step.
        Grasp=World.Ground(World.Hero.Feet+new Vector2(snatch.Pick==0?0:snatch.Pick==1?-reach:reach,0));
        Grab=GraspWarning+GraspRise;
        rest=.2f;
    }

    void Everroot(Foe tree,float dt)
    {
        tree.Enemy=new(240,77);
        reach=30;
        if(World.Hero.Hearts>hearts+.01f && hearts>0)Mind.Drank(hearts/World.Hero.MaxHearts);
        WatchShot();
        if(!warned && reached<0 && Math.Abs(World.Hero.Feet.X-SafeX)<=QuietHalf)reached=Clock;
        if(tree.Life<=0){Grab=0;foreach(var add in Battle.Foes)add.Life=0;return;}
        if(Clock<.55f)Mark=World.Hero.Feet;
        if(Clock>=Warning && !warned){
            warned=true;
            bool caught=Threat(World.Hero.Feet);
            if(caught)Hit(Mark,RootBlow);
            Mind.Result(lure,caught?1:0,quick:reached<0?-1:1-2*reached/Warning);
            lure=null;
            for(int i=1;i<Battle.Foes.Length;i++)
                if(Threat(Battle.Foes[i].Enemy))Battle.Foes[i].Life=0;
        }
        if(Wave<waves-1){
            // The next burst follows at once, and the quiet ground has moved.
            if(Clock>=Warning+.35f){Clock=0;Cycle++;Wave++;warned=false;NextLane();}
        }else{
            if(Clock>=Warning+.4f && !burst){
                burst=true;
                Opening=Late?1.6f:1.9f;
                rest=.35f;
                Spit(tree);
                // A rootling crawls out every second time the mouth opens.
                if(round%2==1){
                    sprout=Mind.Choose(EverrootMind.Head.Sprout);
                    Battle.Foes[1]=new Foe{Enemy=new(sprout.Pick==0?145:335,110),Life=1};
                }
            }
            // Nobody can see fire coming at arm's length, so the second one needs some distance.
            if(Late && Vector2.Distance(World.Hero.Feet,tree.Enemy)>60 && Clock>Warning+1.45f && !second && Battle.Shot==null && !Grasping){
                second=true;
                Spit(tree);
            }
        }
        // His own fire, sent back, holds the mouth open longer.
        if(tree.Flash>0 && Battle.Shot==null && tree.Recoil!=Vector2.Zero){
            Opening=Math.Max(Opening,2.3f);
            tree.Recoil=Vector2.Zero;
        }
        if(Opening>0)Strike(tree);
        if(tree.Life==0){Grab=0;foreach(var add in Battle.Foes)add.Life=0;return;}
        Seize(dt);
        // Each danger ends before the next round starts, so the way to the quiet ground is always open.
        if(burst && Clock>=Round && Opening<=0 && !Grasping && Battle.Shot==null){
            Clock=0;Cycle++;Wave=0;waves=Phase+1;round++;
            warned=burst=second=false;
            NextLane();
            if(sprout!=null){Mind.Result(sprout,0,cut:Battle.Foes[1].Life<=0);sprout=null;}
            // The tree pulls the small ones back in, so nothing stands in the way to the quiet ground.
            for(int i=1;i<Battle.Foes.Length;i++)Battle.Foes[i].Life=0;
        }
        float before=World.Hero.Hearts;
        Creature(Battle.Foes[1],1,dt,"Rootling");
        if(World.Hero.Hearts<before){Mind.Result(sprout,1);sprout=null;}
        hearts=World.Hero.Hearts;
    }

    internal int Outlet=>Cycle%4;
    void Wyrm(Foe wyrm,float dt)
    {
        water-=dt;
        if(water<=0)Valve=-1;
        if(Opening>0){
            if(World.Gear.Item(20)=="hammer" && Strike(wyrm)){
                Opening=0;Valve=-1;Clock=Span;
            }else return;
        }
        if(Clock>=Span){Cycle++;Clock=0;warned=false;}
        if(Clock<.55f)Mark=World.Hero.Feet;
        if(Clock>=Warning && !warned){
            warned=true;
            if(Threat(World.Hero.Feet))Hit(Mark);
        }
        wyrm.Enemy=Vector2.Lerp(Outlets[(Outlet+3)%4],Outlets[Outlet],Math.Clamp(Clock/(Span*.62f),0,1));
        if(Valve==Outlet && Vector2.Distance(wyrm.Enemy,Outlets[Outlet])<30){
            Opening=Late?2.1f:3.1f;
            water=0;
        }
    }
}
