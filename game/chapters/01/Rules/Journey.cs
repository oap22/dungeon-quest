using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

public sealed partial class Visit
{
    internal sealed partial class Journey
    {
        public System.Collections.Generic.List<string> Chest {get;set;}=new();
        public System.Collections.Generic.HashSet<string> Taken {get;set;}=new();
        public System.Collections.Generic.HashSet<string> Clears {get;set;}=new();
        public int Drunk {get;set;}
        public int ExtraFills {get;set;}
        public bool ElowenBottle {get;set;}
        public string Area {get;set;}="";
        public string LastInn {get;set;}="home";
        public System.Collections.Generic.List<string> Visited {get;set;}=new();
        public float Health {get;set;}=StreetRun.StartHearts;
        public int BankClears {get;set;}
        public bool RiverChest {get;set;}
        public int Sluices {get;set;}
        public bool Cache {get;set;}
        public int MillVisits {get;set;}
        public int Deaths {get;set;}
        /// <summary>What guardians have learned about this traveller, by name.</summary>
        public System.Collections.Generic.Dictionary<string,Grudge> Grudges {get;set;}=new();
        /// <summary>What a net with a memory of its own keeps between fights, by foe.</summary>
        public System.Collections.Generic.Dictionary<string,float[]> Recalled {get;set;}=new();
        /// <summary>How the traveller fights. All foes share it. See Habit.</summary>
        public float[] Habits {get=>habits;set=>habits=Habit.Grown(value);}
        float[] habits=new float[Habit.Count];
        public bool RootsClear {get;set;}
        public string[] Victories {get;set;}=Array.Empty<string>();
        public bool RegionMap {get;set;}
        public bool FirstDream {get;set;}
        public bool Spring {get;set;}
        public bool Mudbell {get;set;}
        public bool VaultClear {get;set;}
        public bool GalleryClear {get;set;}
        public bool AdventurerCloak {get;set;}
        public bool SevenWellClaimed {get;set;}
    }

    internal Journey Progress {get;private set;}=new();
    internal Sanctuary Shrine {get;private set;}
    internal bool AldrenFallen=>Progress.Victories.Length>0;
    internal bool NearSpring=>Shrine?.Phase==Sanctuary.Move.Quiet && AldrenFallen &&
        !Progress.Spring && Vector2.Distance(Hero.Feet,Sanctuary.Altar)<32;
    internal float Revival {get;private set;}

    void ValidateProgress()
    {
        if(Progress.Deaths<0 || Progress.BankClears is <0 or >=1<<MillBands || Progress.MillVisits is <0 or >127 ||
           Progress.Sluices is <0 or >7 || Progress.Cache && Progress.Sluices!=7 ||
           (Progress.Sluices!=0 || Mill.Room==6) && !Mill.Map ||
           Progress.Victories==null || Progress.Victories.Length>7 || Progress.Health<=0 || Progress.Health>EarnedHearts ||
           AldrenFallen && (Progress.Victories[0]!="Aldren" || !Mill.Map) ||
           Progress.FirstDream && !Progress.RegionMap || Progress.RegionMap && !Progress.Spring ||
           Progress.Spring && !AldrenFallen ||
           Progress.VaultClear && !Progress.Mudbell ||
           !Mill.Map && (Progress.Mudbell || Progress.GalleryClear))
            throw new InvalidDataException("Invalid journey");
    }

    void EnterMillRoom()
    {
        if(Mill.Room>=0)Progress.MillVisits|=Mill.Room==6?64:(1<<(Mill.Room+1))-1;
        Shrine=null;
        Lowering=0;
        Encounter battle=Mill.Room switch {
            2=>Encounter.Vault(),
            3=>Encounter.ShootingGallery(),
            4=>new Encounter{Foes=new[]{new Foe{Life=4,Enemy=new(240,118)}}},
            5=>new Encounter(),
            6=>new Encounter{Foes=Array.Empty<Foe>(),Boundary=CacheFloor},
            _=>null
        };
        if(Mill.Room==5)Shrine=new Sanctuary(battle,AldrenFallen && !Memory,Progress.Habits,Progress.Deaths,this);
        if(Shrine is {} shrine)battle.Poised=_=>!shrine.Threats().Any();
        else if(battle!=null){
            if(Mill.Room==3)battle.FlightSeed=471;
            Copy=null;Toad=null;
            if(Mill.Room==2){Toad=new(this,battle);battle.Pattern=Toad.Tick;battle.SignatureAllowed=Toad.Reachable;battle.Solid=Toad.Covers;}
            if(Mill.Room==4){
                Copy=new(battle.Foes[0],(_,to)=>Encounter.Inside(to));
                copyWit=new(this,"Rootling",Wit.At,Wit.West,Wit.East);
                battle.Pattern=CopyFight;
                battle.KindOf=_=>"Rootling";
                battle.Movable=_=>true;
            }
            if(Mill.Room==2?Progress.Mudbell:Mill.Room==3?Progress.GalleryClear:Progress.RootsClear)
                foreach(var foe in battle.Foes)foe.Life=0;
        }
        var start=new Vector2(Mill.X,Mill.Y);
        // Older saves could stand on the wheels.
        if(Mill.Room==6 && BehindBasins(start))start.Y=150;
        Hero.EnterEncounter(battle,start,Mill.Y<150?2:6);
    }

    /// <summary>Mudbell and the two that repeat it.</summary>
    internal BellToad Toad {get;private set;}
    /// <summary>The one Rootling in the mill. It came before its forest.</summary>
    internal Mimic Copy {get;private set;}
    Wit copyWit;
    Wit.Choice copied;
    void CopyFight(StreetRun hero,Inventory gear,float dt)
    {
        var body=Copy.Body;
        body.Flash=Math.Max(0,body.Flash-dt);
        if(body.Life<=0)return;
        hero.Fight.Strike(body,hero,gear,Encounter.Unit(body.Enemy-hero.Feet));
        if(body.Life<=0)return;
        Copy.Tick(hero.Fight,hero,gear,dt,()=>{
            copied=copyWit.Choose(body,body.Life/4);
            return copied.Output==Wit.West?-1:copied.Output==Wit.East?1:0;
        });
        if(Copy.Ended is not {} end)return;
        Copy.Ended=null;
        copyWit.Result(copied,end.Hit?1:0);
        if(!end.Hit)Learn(Habit.StepSide,end.East/24);
    }

    void FightInMill(float dt,Vector2 input,bool attack,bool guard,Vector2 aim,bool use)
    {
        var battle=Hero.Fight;
        if(Mill.Room==6){
            Lowering=Math.Max(0,Lowering-dt);
            if(use)OperateSluice();
            Hero.Step(input,false,dt,Gear);
            Mill.TrackFight(Hero.Feet,input,true);
            if(Mill.ChangingRoom)Transfer(Map,Feet,Facing);
            return;
        }
        if(use && AtLift){Mill.Lift();Transfer(Map,Feet,Facing);return;}
        if(use && NearSpring)Progress.Spring=true;
        Hero.GuardHeld=guard;
        Hero.AimGuard(aim,Gear);
        if(attack)Hero.Swing(Gear);
        float whole=Hero.Hearts;
        if(Mill.Room==5){Hero.Step(input,false,dt,Gear);Mark("Aldren",whole);}
        else FightWithLoot(input,dt,Mill.Room*10);
        if(Mill.Room==2){
            Progress.Mudbell=battle.Foes[0].Life==0;
            Progress.VaultClear=battle.Cleared;
        }else if(Mill.Room==3)Progress.GalleryClear=battle.Cleared;
        else if(Mill.Room==4)Progress.RootsClear=battle.Cleared;
        else if(battle.Cleared && !AldrenFallen){
            Progress.Victories=new[]{"Aldren"};
            Bless("Aldren");
            Hero.ChangeHealth(Hero.MaxHearts);
        }
        Progress.Health=Hero.Hearts;
        if(Hero.Hearts==0){
            if(Practice!=null){Practice.Fell=true;return;}
            Progress.Deaths++;
            HoldGrudge();
            LoseDrops();
            // The vault stays empty once Mudbell is beaten. The Rootling comes back.
            Progress.VaultClear=Progress.Mudbell;
            Progress.RootsClear=false;
            Hero.ChangeHealth(Hero.MaxHearts);
            Progress.Health=Hero.Hearts;
            Revival=4.5f;
            Mill.Respawn();
        }else Mill.TrackFight(Hero.Feet,input,battle.Cleared && (Shrine==null || Shrine.Phase==Sanctuary.Move.Quiet));
        if(Mill.ChangingRoom)Transfer(Map,Feet,Facing);
    }
}
