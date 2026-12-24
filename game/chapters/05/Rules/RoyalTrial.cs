using System;
using System.Linq;
using System.Numerics;

internal sealed partial class RoyalTrial(Visit visit):Trial(visit)
{
    /// <summary>The regular enemies of this hall.</summary>
    internal Horde Horde {get;private set;}
    internal bool Circuit=>Species is "Hammer" or "Mirror" or "Stars" or "Pedestals";
    internal int Index;
    internal readonly Vector2[] Stations=Enumerable.Range(0,7).Select(i=>
        new Vector2(240+128*MathF.Sin(i*MathF.Tau/7),146-67*MathF.Cos(i*MathF.Tau/7))).ToArray();
    internal int Count=>Species=="Pedestals"?7:3;
    internal Vector2 Focus=>Stations[Index*7/Count%7];
    internal bool Active=>!Battle.Cleared && Circuit;
    internal override string Prompt=>!Active || Vector2.Distance(World.Feet,Focus)>=36?"":Species switch{
        "Pedestals"=>World.Progress.Victories[Index],"Hammer"=>"Forge hammer","Mirror"=>"Sunmirror",_=>"Align lens"};
    internal override bool Use()
    {
        if(Prompt=="")return false;
        if(Species=="Hammer" && World.Gear.Item(20) is not ("hammer" or "maul")){
            World.SpeakAtSeal("Traveller","Tempered iron. I remember the weight of the foundry hammer.");
            return true;
        }
        if(++Index==Count)Battle.Foes[0].Life=0;
        return true;
    }

    internal override bool Peaceful=>Circuit;
    internal override bool SignatureAllowed(Foe foe)=>Horde!=null?Horde.Reachable(foe):!Circuit;
    internal override bool LungeOnly(Foe foe)=>Horde!=null && Horde.Lunged(foe);
    internal override bool Movable(Foe foe)=>Horde!=null && Horde.Movable(foe);
    internal override void Collected()
    {
        if(World.Chamber.Object!="Rest at the seal")return;
        World.RestAtInn();
        World.SpeakAtSeal("Traveller","The heartbeat. Beyond this door, there's no turning back.");
    }
    internal override void Start(bool cleared)
    {
        if(cleared || Species=="")return;
        if(MaskFolk.Hall(World.Chamber.Name) is {} folk){Horde=Horde.InHall(World,1,folk);return;}
        if(Circuit){Battle.Foes=new[]{new Foe{Life=1,Enemy=new(-200,-200)}};return;}
    }
    internal override void Tick(StreetRun hero,Inventory gear,float dt)
    {
        Quiet=Math.Max(0,Quiet-dt);
        if(Horde==null || Battle.Cleared)return;
        Horde.Tick(hero,gear,dt);
        if(Battle.Cleared)World.DropHeart(Battle.Foes[0].Enemy);
    }
}
