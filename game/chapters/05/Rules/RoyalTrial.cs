using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

internal sealed class RoyalTrial(Visit visit):Trial(visit)
{
    /// <summary>The regular enemies of this hall.</summary>
    internal Horde Horde {get;private set;}
    internal bool King=>Species=="Auren";
    internal bool Circuit=>Species is "Hammer" or "Mirror" or "Stars" or "Pedestals";
    internal int Phase,Index;
    internal float Time,Warning;
    internal Vector2 Mark;
    /// <summary>Time to leave a mark, and time from one mark to the next.</summary>
    internal const float Lead=1.1f,Pace=2.2f,CalmTime=3;
    internal string Copy="";
    internal bool Broken;
    internal readonly Vector2[] Aim=new Vector2[4];
    internal readonly Vector2[] Stations=Enumerable.Range(0,7).Select(i=>
        new Vector2(240+128*MathF.Sin(i*MathF.Tau/7),146-67*MathF.Cos(i*MathF.Tau/7))).ToArray();
    internal int Count=>Species=="Pedestals" || Phase==4?7:Phase==3?4:3;
    internal Vector2 Focus=>King && Phase==2 && !Broken?new(286,166):Stations[Index*7/Count%7];
    bool Near=>Vector2.Distance(World.Feet,Focus)<36;
    internal bool Active=>!Battle.Cleared && (Circuit || King && Phase is 2 or 3 or 4 && Index<Count);
    readonly HashSet<string> returned=new();
    /// <summary>Seconds that he still stands and thinks. He got something back.</summary>
    internal float Calm;
    /// <summary>A memory that the traveller can hand to him from here.</summary>
    string Keepsake=>!King || Phase==0 || Active || Phase==2 && !Broken || Calm>0 || Vector2.Distance(World.Feet,Battle.Foes[0].Enemy)>62?"":
        Visit.GivenAway.Select(k=>k.Name).FirstOrDefault(name=>World.Holds(name) && !returned.Contains(name))??"";
    const string GiveBack="Give back the ";
    internal override string Prompt=>Battle.Cleared?"":King && Phase==0?"Stranger":Keepsake is {Length:>0} gift?GiveBack+gift:!Active || !Near?"":Species switch{
        "Pedestals"=>World.Progress.Victories[Index],"Hammer"=>"Forge hammer","Mirror"=>"Sunmirror","Stars"=>"Align lens",
        _=>Phase==2?!Broken?"Show drawing":"Sunmirror":Phase==3?"Shatter pylon":"Redirect light"};
    internal override bool Use()
    {
        if(Prompt=="")return false;
        if(King && Phase==0){Phase=1;World.Reveal();return true;}
        if(Keepsake is {Length:>0} gift){
            returned.Add(gift);
            Calm=CalmTime;Warning=Time=0;Battle.Shot=null;
            World.SpeakAtSeal("Auren",Array.Find(Visit.GivenAway,k=>k.Name==gift).Words);
            return true;
        }
        if(Phase==2 && !Broken){
            Broken=true;
            World.SpeakAtSeal("Pip","What drawing?");
            return true;
        }
        if((Species=="Hammer" || Phase==3) && World.Gear.Item(20) is not ("hammer" or "maul")){
            World.SpeakAtSeal("Traveller","Tempered iron. I remember the weight of the foundry hammer.");
            return true;
        }
        if(++Index==Count && Circuit)Battle.Foes[0].Life=0;
        return true;
    }

    internal override bool Peaceful=>Circuit || King && Phase==0;
    // The last fight breaks pylons with a hammer, and its parts are tied to the story.
    internal override string Needs=>King?"hammer":"sword";
    internal override string[] Parts=>King?PracticeRoom.Thirds[..1]:base.Parts;
    internal override void Begin(){if(King)Phase=1;}
    internal override bool Allows(Visit.Hall next)=>!King || Phase==0 || Battle.Cleared;
    internal override bool SignatureAllowed(Foe foe)=>Horde!=null?Horde.Reachable(foe):King?Phase>0 && !Active && (Phase!=2 || Broken):!Circuit && (Species!="Castellan" || foe!=Battle.Foes[0] || Battle.Foes.Skip(1).All(f=>f.Life<=0));
    internal override bool LungeOnly(Foe foe)=>Horde!=null?Horde.Lunged(foe):Species=="Castellan" && foe==Battle.Foes[0];
    internal override bool Movable(Foe foe)=>Horde!=null?Horde.Movable(foe):!King && !Circuit && Copy=="" && (Species!="Castellan" || foe!=Battle.Foes[0]);
    /// <summary>A copy borrows the reach of the weapon, but it can't use the whole length of a whip.</summary>
    internal float CopyReach=>Math.Clamp(WeaponCombat.For(Copy).Range,36,64);
    internal override void Collected()
    {
        if(King)World.Release();
        if(World.Chamber.Object=="Rest at the seal"){
            World.RestAtInn();
            World.SpeakAtSeal("Traveller","The heartbeat. Beyond this door, there's no turning back.");
        }
    }
    internal override void Start(bool cleared)
    {
        if(cleared || Species=="")return;
        if(MaskFolk.Hall(World.Chamber.Name) is {} folk){Horde=Horde.InHall(World,1,folk);return;}
        if(Circuit){Battle.Foes=new[]{new Foe{Life=1,Enemy=new(-200,-200)}};return;}
        if(King)Battle.LifeFloor=_=>Swinging?0:.1f;
        if(Species=="Perfect Knight")Copy=World.Gear.Item(20);
        int n=Species switch{"Castellan"=>4,_=>1};
        Battle.Foes=Enumerable.Range(0,n).Select(i=>new Foe{Enemy=i switch{
            0=>new(240,102),1=>new(153,143),2=>new(327,143),_=>new(240,171)},
            Life=King?20:Copy!=""?6:Species=="Castellan" && i==0?4:2}).ToArray();
    }
    internal override void Tick(StreetRun hero,Inventory gear,float dt)
    {
        if(Circuit || Battle.Cleared || King && Phase==0)return;
        Time+=dt;
        if(Horde!=null){
            Horde.Tick(hero,gear,dt);
            if(Battle.Cleared)World.DropHeart(Battle.Foes[0].Enemy);
            return;
        }
        if(King){Ritual(hero,gear,dt);return;}
        for(int i=0;i<Battle.Foes.Length;i++){
            var f=Battle.Foes[i];
            if(f.Life<=0)continue;
            f.Flash=Math.Max(0,f.Flash-dt);
            if(SignatureAllowed(f))Strike(f,1,4);
            if(f.Life==0){
                if(i==0)World.DropHeart(f.Enemy);
                continue;
            }
            var d=hero.Feet-f.Enemy;
            float reach=Copy!=""?CopyReach:i==1?72:i==2?55:41;
            if(f.Attack<=0){
                if(Battle.Unseen)continue;
                if(d.Length()<reach+22 && Battle.Starts(f)){
                    Aim[i]=Unit(d);f.Attack=2.7f;
                }else if(d.Length()>30)f.Enemy=Visit.FloorPoint(f.Enemy+Unit(d)*dt*46);
            }else{
                float last=f.Attack;
                f.Attack=Math.Max(0,f.Attack-dt);
                if(last>1.65f && f.Attack<=1.65f){
                    if(Copy=="starfall")Shoot(f.Enemy,hero.Feet);
                    else{
                        f.Enemy=Visit.FloorPoint(f.Enemy+Aim[i]*24);
                        if(Vector2.Distance(hero.Feet,f.Enemy)<reach)Hit(f.Enemy);
                    }
                }
            }
        }
    }
    void Ritual(StreetRun hero,Inventory gear,float dt)
    {
        var king=Battle.Foes[0];
        king.Flash=Math.Max(0,king.Flash-dt);
        if(Phase==2 && !Broken)return;
        if(!Active && Strike(king)){
            float threshold=Phase switch{1=>15,2=>10,3=>4,_=>0};
            if(king.Life<=threshold){
                king.Life=threshold;
                Time=Warning=Index=0;
                Battle.Shot=null;
                if(++Phase==2)World.SpeakAtSeal("Bram","Stay. Everything's perfect now.");
                else if(Phase==3)World.SpeakAtSeal("Auren","No. It's too early.");
                else if(Phase==4)World.SpeakAtSeal("Auren","Seven bonds. One last breath.");
                else World.LastChoice();
                return;
            }
        }
        if(Phase==4 && !Active){
            // The last light ends any attack in progress. A frozen warning would stay on the floor.
            Warning=0;
            return;
        }
        if(Calm>0){Calm=Math.Max(0,Calm-dt);Time=0;return;}
        if(Phase==3 && Time%4>3){
            Battle.Push=Unit(king.Enemy-hero.Feet)*22;
            Battle.PushTime=.06f;
        }
        if(Warning>0){
            Warning=Math.Max(0,Warning-dt);
            if(Warning==0 && Threat(hero.Feet))Hit(king.Enemy);
        }else if(Time>Pace && !Battle.Banned(Shape)){
            Battle.Used(Shape);
            Mark=Battle.Seen(hero.Feet);Warning=Lead;Time=0;
        }
    }
    /// <summary>The name of the mark that Threat measures.</summary>
    string Shape=>"mark "+(Phase<4?Phase:4+Index%3);
    internal bool Threat(Vector2 point)
    {
        var d=point-Mark;
        return Phase switch{1=>Math.Abs(d.X)<18,2=>d.Length()<30,
            3=>d.Length()<44 || Math.Abs(d.Y)<11,
            _=>(Index%3) switch{0=>Math.Abs(d.Y)<21,1=>d.Length()<43,_=>Math.Abs(d.X)<21}};
    }
}
