using System;
using System.IO;
using System.Numerics;

public sealed partial class Visit
{
    internal sealed class Journey
    {
        public float Health {get;set;}=StreetRun.MaxHearts;
        public int Deaths {get;set;}
        public bool Mudbell {get;set;}
        public bool VaultClear {get;set;}
        public bool GalleryClear {get;set;}
    }

    internal Journey Progress {get;private set;}=new();
    internal float Revival {get;private set;}

    void ValidateProgress()
    {
        if(Progress.Health is <=0 or >StreetRun.MaxHearts || Progress.Deaths<0 ||
           Progress.VaultClear && !Progress.Mudbell ||
           !Mill.Map && (Progress.Mudbell || Progress.GalleryClear))
            throw new InvalidDataException("Invalid journey");
    }

    void EnterMillRoom()
    {
        Encounter battle=Mill.Room switch {
            2=>Encounter.Vault(),
            3=>Encounter.ShootingGallery(),
            _=>null
        };
        if(battle!=null){
            if(Mill.Room==2 && Progress.Mudbell)battle.Foes[0].Life=0;
            if(Mill.Room==3)battle.FlightSeed=471;
            if(Mill.Room==2?Progress.VaultClear:Progress.GalleryClear)
                foreach(var foe in battle.Foes)foe.Life=0;
        }
        Hero.EnterEncounter(battle,new(Mill.X,Mill.Y),Mill.Y<150?2:6);
    }

    void FightInMill(float dt,Vector2 input,bool attack,bool guard,Vector2 aim)
    {
        var battle=Hero.Fight;
        Hero.GuardHeld=guard;
        Hero.AimGuard(aim,Gear);
        if(attack)Hero.Swing(Gear);
        Hero.Step(input,false,dt,Gear);
        if(Mill.Room==2){
            Progress.Mudbell=battle.Foes[0].Life==0;
            Progress.VaultClear=battle.Cleared;
        }else Progress.GalleryClear=battle.Cleared;
        Progress.Health=Hero.Hearts;
        if(Hero.Hearts==0){
            Progress.Deaths++;
            Progress.VaultClear=Progress.GalleryClear=false;
            Hero.ChangeHealth(StreetRun.MaxHearts);
            Progress.Health=Hero.Hearts;
            Revival=3;
            Mill.Respawn();
        }else Mill.TrackFight(Hero.Feet,input,battle.Cleared);
        if(Mill.ChangingRoom)Transfer(Map,Feet,Facing);
    }
}
