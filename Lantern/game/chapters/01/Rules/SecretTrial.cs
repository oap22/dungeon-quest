using System;
using System.Numerics;
using System.Linq;

internal sealed class SecretTrial(Visit visit,string door):Trial(visit)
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
    internal override string Prompt=>!Mechanism?"":Vector2.Distance(World.Feet,Station)<30?
        Missing==""?Action:Missing:Vector2.Distance(World.Feet,Visit.Plinth)<34?"Sealed":"";
    internal override bool Use()
    {
        if(!Mechanism)return false;
        if(Prompt==Action && ++Stage==2)puzzleSolved=true;
        return true;
    }
    internal override void Start(bool cleared)
    {
        clock=0;
        if(Species=="")return;
        int count=Species==boss && door=="khepra"?3:1;
        Battle.Foes=Array.ConvertAll(Enumerable.Range(0,count).ToArray(),i=>new Foe{
            Life=cleared?0:Species==boss?3:2,Enemy=Species==boss?new Vector2(240+(i-1)*35,98):new Vector2(240,110),Attack=door=="khepra"?2.45f:1.55f+i*.12f});
    }
    internal override void Tick(StreetRun hero,Inventory gear,float dt)
    {
        clock+=dt;
        foreach(var foe in Battle.Foes){
            if(foe.Life<=0)continue;
            var delta=hero.Feet-foe.Enemy;float distance=delta.Length();
            bool bossFight=Species==boss;
            bool open=door switch {
                "crucible"=>clock%4.5f>2.8f,
                "thorncourt"=>clock%3.8f<.8f,
                "crystalabyss"=>clock%4.2f>3.0f,
                "khepra"=>foe.Attack>1.05f,
                _=>true};
            if(open && Strike(foe,bossFight?1.2f:1,door=="burrow"?3:1)){if(foe.Life<=0){World.DropHeart(foe.Enemy);continue;}}
            foe.Attack=Math.Max(0,foe.Attack-dt);
            if(foe.Attack==0){foe.Attack=door switch {"blackwake"=>1.85f,"khepra"=>2.45f,"crystalabyss"=>1.9f,"armory"=>1.65f,_=>1.35f};continue;}
            if(foe.Attack<.42f && distance<75){
                if(door=="burrow")foe.Enemy=Visit.FloorPoint(foe.Enemy+Unit(delta)*Math.Clamp(distance-24,0,48));
                if(door=="blackwake")foe.Enemy=Visit.FloorPoint(foe.Enemy-Unit(delta)*24);
                Hit(foe.Enemy,door=="crucible"?1.25f:1);
                foe.Attack=0;
            }else if(door=="khepra" && foe.Attack<.65f && distance<100){
                Hit(foe.Enemy);foe.Attack=.32f;
            }
        }
    }
}
