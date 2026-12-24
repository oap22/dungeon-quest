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
    internal bool Serpent=>Species=="Varkun";
    internal bool Alive=>!Battle.Cleared;
    /// <summary>How often the knight has grown back. Only the drawing uses it.</summary>
    internal int Regrown;
    internal bool Healing=>Species=="Knight" && Clock>5 && !Lit;
    internal float Warning=>Late?1.35f:1.65f;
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
    internal const int KnightLife=7;
    const float KnightLight=2.8f,ArrowSet=1.95f;
    readonly float[] shaken=new float[4];
    float water;
    bool warned;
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

    internal override bool SignatureAllowed(Foe foe)=>Horde!=null?Horde.Reachable(foe):!Serpent && Species!="Knight" && foe.Enemy.X>=0 && Pack?.Reachable(foe)!=false;
    internal override bool LungeOnly(Foe foe)=>Horde!=null?Horde.Lunged(foe):Pack?.Reachable(foe)==false;
    internal override bool Movable(Foe foe)=>Horde!=null?Horde.Movable(foe):Pack!=null || !Serpent && Species!="Knight";
    internal override bool Floats(Foe foe)=>Horde?.Floats(foe)==true;
    internal override string Kind(Foe foe)=>Horde!=null?Horde.KindOf(foe):Pack!=null?Array.Find(Pack.Pack,w=>w.Body==foe)?.Kind ?? Species:Species;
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
        int life=Serpent?6:Species=="Knight"?KnightLife:2;
        var boss=new Foe{Enemy=Serpent?Outlets[0]:new(240,122),Life=life};
        // Start beside the furniture, not inside it or hidden behind it.
        if(World.Furnished)boss.Enemy=new(322,104);
        Battle.Foes=new[]{boss};
        Mark=World.Feet;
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
            else for(int i=0;i<Battle.Foes.Length;i++)if(Battle.Foes[i].Life>0){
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
        if(Serpent)Wyrm(boss,dt);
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
        if(foe.Frozen>0)return;
        dt=Battle.Pace(foe,dt);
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
        return Vector2.Distance(p,Mark)<37 || Late && Math.Abs(p.Y-145)<12;
    }
    internal override bool Crowd=>Pack!=null;
    internal override string Needs=>Serpent?"hammer":"sword";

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
