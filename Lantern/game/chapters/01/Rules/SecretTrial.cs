using System;
using System.Numerics;
using System.Linq;

internal sealed class SecretTrial(Visit visit,string door):Trial(visit)
{
    readonly string boss=door switch {"burrow"=>"Rat King","thorncourt"=>"Rosethorn","crucible"=>"Iron Colossus","blackwake"=>"Silas Blackwake","khepra"=>"Khepra","crystalabyss"=>"Astraea",_=>"Sir Veyron"};
    float clock;
    bool puzzleSolved;
    string Puzzle=>door switch {"burrow"=>"Bottle","thorncourt"=>"Lantern flower","crucible"=>"Forged workpiece","blackwake"=>"Key","khepra"=>"Sun weight","crystalabyss"=>"Cut strand",_=>"Adaptation seal"};
    internal override string Prompt=>World.Available && Vector2.Distance(World.Feet,Visit.Plinth)<34 && World.Chamber.Object==Puzzle
        ? puzzleSolved?Puzzle:CanSolve?"Inspect mechanism":MechanismHint:"";
    bool CanSolve=>door switch {
        "burrow"=>World.Bottles>0,
        "thorncourt"=>World.Progress.Taken.Contains("grove:Ember Lantern")||World.Gear.Slots.Contains("lantern"),
        "crucible"=>World.Gear.Slots.Contains("hammer"),
        "blackwake"=>World.Progress.Taken.Any(x=>x.EndsWith(":Tidehook",StringComparison.Ordinal))||World.Gear.Slots.Contains("tidehook"),
        "khepra"=>World.Gear.Slots.Contains("sunmirror"),
        "crystalabyss"=>World.Gear.Slots.Contains("greaves")||World.Progress.Taken.Any(x=>x.EndsWith(":Frostwalker Greaves",StringComparison.Ordinal)),
        _=>true};
    string MechanismHint=>door switch {"burrow"=>"A bottle fits the flooded latch.","thorncourt"=>"Light is needed to turn the bloom.","crucible"=>"The stonebreaker can reverse the belt.","blackwake"=>"A hook can pull the pulley.","khepra"=>"Only reflected sunlight turns the disk.","crystalabyss"=>"Greaves keep footing on the mirrored ice.",_=>"The trial marks must all be earned."};
    internal override bool Use()
    {
        if(World.Available && Vector2.Distance(World.Feet,Visit.Plinth)<34 && World.Chamber.Object==Puzzle && !puzzleSolved){if(CanSolve)puzzleSolved=true;return true;}
        return false;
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
