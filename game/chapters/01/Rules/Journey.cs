using System;
using System.IO;
using System.Collections.Generic;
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
        if(Progress.Deaths<0 || Progress.BankClears is <0 or >7 || Progress.MillVisits is <0 or >127 ||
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
        lunges.Clear();
        Encounter battle=Mill.Room switch {
            2=>Encounter.Vault(),
            3=>Encounter.ShootingGallery(),
            4=>new Encounter{Foes=new[]{
                new Foe{Life=3,Enemy=new(199,133)},new Foe{Life=3,Enemy=new(315,116)}
            }},
            5=>new Encounter(),
            6=>new Encounter{Foes=Array.Empty<Foe>(),Boundary=CacheFloor},
            _=>null
        };
        if(Mill.Room==5)Shrine=new Sanctuary(battle,AldrenFallen && !Memory);
        else if(battle!=null){
            if(Mill.Room==3)battle.FlightSeed=471;
            if(Mill.Room==4)battle.Pattern=Rootlings;
            if(Mill.Room==2?Progress.Mudbell:Mill.Room==3?Progress.GalleryClear:Progress.RootsClear)
                foreach(var foe in battle.Foes)foe.Life=0;
        }
        var start=new Vector2(Mill.X,Mill.Y);
        // Older saves could stand on the wheels.
        if(Mill.Room==6 && BehindBasins(start))start.Y=150;
        Hero.EnterEncounter(battle,start,Mill.Y<150?2:6);
    }

    internal const float LungeReach=86;
    internal Vector2 Lunge(Foe foe)=>lunges.GetValueOrDefault(foe);
    readonly System.Collections.Generic.Dictionary<Foe,Vector2> lunges=new();
    void Rootlings(StreetRun hero,Inventory gear,float dt)
    {
        var room=hero.Fight;
        foreach(var root in room.Foes){
            if(root.Life<=0)continue;
            root.Flash=Math.Max(0,root.Flash-dt);
            var d=hero.Feet-root.Enemy;
            var direction=d.LengthSquared()>.01f?Vector2.Normalize(d):Vector2.UnitX;
            if(!root.HitThisSwing && hero.Hits(-d,gear)){
                root.HitThisSwing=true;
                room.Damage(root,-direction,room.Blow(hero,gear.Item(Inventory.WeaponSlot),root),6,false);
                room.Landed(root,hero,gear.Item(Inventory.WeaponSlot),-direction,true);
                if(root.Life<=0)continue;
            }
            if(root.Attack==0){
                if(d.Length()<88 && !Array.Exists(room.Foes,f=>f.Life>0 && f.Attack>1.7f)){root.Attack=2.55f;lunges[root]=direction;}
                // Idle roots close in, so the pair fights together.
                else if(d.Length()>62 && !Array.Exists(room.Foes,f=>f!=root && f.Life>0 && Vector2.Distance(f.Enemy,root.Enemy+direction*8)<44))
                    root.Enemy=Encounter.Inside(root.Enemy+direction*dt*24);
                continue;
            }
            root.Attack=Math.Max(0,root.Attack-dt);
            if(root.Attack is >1.42f and <1.86f){
                root.Enemy=Encounter.Inside(root.Enemy+lunges[root]*dt*196);
                if(d.Length()<23){
                    room.ResolveHit(hero,gear,-direction,Encounter.AttackKind.Melee,1);
                    root.Attack=1.42f;
                }
            }
        }
    }

    void FightInMill(float dt,Vector2 input,bool attack,bool guard,Vector2 aim,bool use)
    {
        var battle=Hero.Fight;
        if(Shrine!=null)Shrine.Dust=Math.Max(0,Shrine.Dust-dt);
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
        if(Mill.Room==5)Hero.Step(input,false,dt,Gear);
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
            Progress.Deaths++;
            HoldGrudge();
            LoseDrops();
            // The vault stays empty once Mudbell is beaten. The Rootlings come back.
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
