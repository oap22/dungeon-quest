using System;
using System.Numerics;

internal sealed class SecretTrial(Visit visit,string door):Trial(visit)
{
    readonly string boss=door switch {"burrow"=>"Rat King","thorncourt"=>"Rosethorn","crucible"=>"Iron Colossus","blackwake"=>"Silas Blackwake","khepra"=>"Khepra","crystalabyss"=>"Astraea",_=>"Sir Veyron"};
    float clock;
    internal override void Start(bool cleared)
    {
        clock=0;
        if(Species=="")return;
        Battle.Foes=new[]{new Foe{Life=cleared?0:3,Enemy=Species==boss?new(240,98):new(240,110)}};
    }
    internal override void Tick(StreetRun hero,Inventory gear,float dt)
    {
        clock+=dt;
        foreach(var foe in Battle.Foes){
            if(foe.Life<=0)continue;
            var delta=hero.Feet-foe.Enemy;float distance=delta.Length();
            if(Strike(foe,Species==boss?1.2f:1,.8f)){if(foe.Life<=0)continue;}
            foe.Attack=Math.Max(0,foe.Attack-dt);
            if(foe.Attack==0){foe.Attack=Species==boss?1.15f:1.7f;continue;}
            if(foe.Attack<.42f && distance<58){
                Hit(foe.Enemy);
                foe.Attack=.42f;
            }
        }
    }
}
