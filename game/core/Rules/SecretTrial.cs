using System;
using System.Numerics;
using System.Linq;

internal class SecretTrial(Visit visit,string door):Trial(visit)
{
    readonly string boss=door switch {"burrow"=>"Rat King","thorncourt"=>"Rosethorn","crucible"=>"Iron Colossus","blackwake"=>"Silas Blackwake","khepra"=>"Khepra","crystalabyss"=>"Astraea",_=>"Sir Veyron"};
    internal override bool Allows(Visit.Hall next)=>next.Y>=-1 && next.X==0 || World.Has("Map");
    float clock;
    bool puzzleSolved;
    string Puzzle=>door switch {"burrow"=>"Bottle","thorncourt"=>"Lantern flower","crucible"=>"Forged workpiece","blackwake"=>"Key","khepra"=>"Sun weight","crystalabyss"=>"Cut strand",_=>"Adaptation seal"};
    internal bool Mechanism=>World.Available && World.Chamber.Object==Puzzle && !puzzleSolved;
    internal int Stage {get;private set;}
    internal Vector2 Station=>new((Stage==0)==(door is "blackwake" or "khepra" or "thorncourt")?348:132,Stage==0?105:178);
    internal string Action=>door switch {
        "burrow"=>Stage==0?"Fill bottle":"Float the latch",
        "thorncourt"=>Stage==0?"Light lantern":"Open bloom",
        "crucible"=>Stage==0?"Strike billet":"Quench iron",
        "blackwake"=>Stage==0?"Attach Tidehook":"Hoist cargo",
        "khepra"=>Stage==0?"Turn Sunmirror":"Focus sunlight",
        "crystalabyss"=>Stage==0?"Freeze strand":"Snap strand",
        _=>Stage==0?"Raise standard":"Lower standard"};
    string Missing=>door switch {
        "thorncourt" when !World.Has("Root lever")=>"The roots are still tangled.",
        "thorncourt" when !World.Has("White rose")=>"An empty stem bows over the basin.",
        "crucible" when !World.Has("Reverse belt")=>"The belt runs backwards.",
        "crucible" when !World.Has("Cool iron")=>"The trough is dry.",
        "blackwake" when !World.Has("Cannon")=>"The hatch is still nailed shut.",
        "blackwake" when !World.Has("Pulley")=>"A frayed rope hangs loose.",
        "khepra" when !World.Has("Drain")=>"Venom pools beneath the disk.",
        "khepra" when !World.Has("Align disks")=>"The stars are out of line.",
        "crystalabyss" when !World.Has("Turn mirror")=>"The reflection is split.",
        "crystalabyss" when !World.Has("Melt seal")=>"Ice binds the spindle.",
        _=>""};
    internal override string Prompt=>!Mechanism?Lantern && Recharge<=0 && !Battle.Cleared?"Ember Lantern":"":Vector2.Distance(World.Feet,Station)<30?
        Missing==""?Action:Missing:Vector2.Distance(World.Feet,Visit.Plinth)<34?"Sealed":"";
    internal override bool Use()
    {
        if(Prompt=="Ember Lantern"){
            Recharge=6;
            Startle();
            return true;
        }
        if(!Mechanism)return false;
        if(Prompt==Action && ++Stage==2)puzzleSolved=true;
        return true;
    }
    /// <summary>The Ember Lantern flares.</summary>
    private protected virtual void Startle()
    {
        for(int i=0;i<dazed.Length;i++)if(Battle.Foes[i].Life>0)dazed[i]=Boss?1:1.5f;
    }
    internal override void Start(bool cleared)
    {
        clock=0;
        if(Species=="")return;
        int count=Species==boss && door=="khepra"?3:1;
        Battle.Foes=Array.ConvertAll(Enumerable.Range(0,count).ToArray(),i=>new Foe{
            Life=cleared?0:Boss?count==3?4:9:3,Enemy=Boss?new Vector2(240+(i-(count-1)*.5f)*70,98):new Vector2(240,110),Attack=Rested-.1f});
        marks=Battle.Foes.Select(f=>f.Enemy).ToArray();
        dazed=new float[count];
    }

    // One attack counts down. It aims, it holds its mark, it strikes the mark, then it rests in the open.
    internal const float Windup=2.9f,Settled=2.4f,Impact=1.75f,Rested=1.4f;
    internal bool Boss=>Species==boss;
    internal override bool Movable(Foe foe)=>!Boss;
    internal override bool Floats(Foe foe)=>Species is "Wisp" or "Shard";
    internal float Reach=>!Boss?30:Battle.Foes.Length>1?34:44;
    Vector2[] marks=Array.Empty<Vector2>();
    float[] dazed=Array.Empty<float>();
    internal Vector2 Mark(int index)=>marks[index];
    /// <summary>From 0 when an attack begins to 1 when it lands.</summary>
    internal float Warning(int index)=>Battle.Foes[index].Attack>Impact?Math.Clamp((Windup-Battle.Foes[index].Attack)/(Windup-Impact),.02f,1):0;
    internal bool Striking(int index)=>Battle.Foes[index].Attack is >Rested and <=Impact;
    internal bool Dazed(int index)=>dazed[index]>0;
    internal float Recharge {get;private protected set;}
    internal virtual bool Lantern=>World.Progress.Taken.Contains("grove:Ember Lantern");
    internal override void Tick(StreetRun hero,Inventory gear,float dt)
    {
        clock+=dt;
        Recharge=Math.Max(0,Recharge-dt);
        for(int i=0;i<Battle.Foes.Length;i++){
            var foe=Battle.Foes[i];
            foe.Flash=Math.Max(0,foe.Flash-dt);
            // In a brood, only the one that attacks is solid. The others never block the way out of a ring.
            foe.Below=foe.Walked || Battle.Foes.Length>1 && foe.Attack<=Rested;
            if(foe.Life<=0)continue;
            if(Yields){
                foe.Attack=0;
                foe.Facing=((int)MathF.Round(MathF.Atan2(hero.Feet.Y-foe.Enemy.Y,hero.Feet.X-foe.Enemy.X)*4/MathF.PI)+8)%8;
                bowed=Math.Min(1,bowed+dt*2.5f);
                // One blow on a bowed head, and all of them know it.
                if(Slash(foe) || foe.Flash>0){World.Progress.RatsStruck=true;foe.Attack=Rested-.4f;}
                if(foe.Life<=0)World.DropHeart(foe.Enemy);
                continue;
            }
            bowed=0;
            if(Slash(foe) && foe.Life<=0){World.DropHeart(foe.Enemy);continue;}
            if(dazed[i]>0){dazed[i]-=dt;foe.Attack=0;continue;}
            if(foe.Frozen>0)continue;
            float step=Battle.Pace(foe,dt);
            var delta=hero.Feet-foe.Enemy;
            if(foe.Attack<=0){
                if(Battle.Unseen)continue;
                // Another foe in the same room waits for its turn.
                bool busy=false;
                for(int j=0;j<Battle.Foes.Length;j++)busy|=j!=i && Battle.Foes[j].Life>0 && Battle.Foes[j].Attack>Rested;
                if(delta.Length()<(Boss?130:100) && !busy && Battle.Starts(foe)){foe.Attack=Windup;marks[i]=hero.Feet;}
                else foe.Enemy=Visit.FloorPoint(foe.Enemy+(delta.Length()>60?World.Steer(foe.Enemy,hero.Feet):new Vector2(-delta.Y,delta.X)/Math.Max(1,delta.Length()))*step*(Boss?62:52));
                continue;
            }
            float old=foe.Attack;
            foe.Attack=Math.Max(0,old-step);
            if(foe.Attack>Settled)marks[i]=hero.Feet;
            else if(Striking(i)){
                // Bosses land on the mark. Smaller foes stop just short of it.
                var way=marks[i]-foe.Enemy;
                float stop=Boss?6:14;
                if(way.Length()>stop)foe.Enemy=World.Ground(foe.Enemy+Unit(way)*Math.Min(way.Length()-stop,step*420));
            }
            if(old>Rested+.12f && foe.Attack<=Rested+.12f && Vector2.Distance(hero.Feet,marks[i])<Reach)
                Hit(foe.Enemy,Boss?1:.5f);
        }
    }
    /// <summary>The rats know the rapier. They bow to it, until somebody hits one that bows.</summary>
    internal override bool Yields=>Species=="Rat" && !Boss && !World.Progress.RatsStruck && World.Gear.Item(Inventory.WeaponSlot)=="rapier" && !Battle.Cleared;
    /// <summary>From 0 to 1: how low the head is.</summary>
    internal float Bow=>bowed;
    float bowed;
    bool Slash(Foe foe)=>Strike(foe,1,3);
}
