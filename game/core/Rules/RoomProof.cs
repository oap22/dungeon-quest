using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

// Visits every dungeon room and checks the lock, the drops and the returning foes.
public sealed partial class Visit
{
    internal static (int Fights,int Puzzles) ProveRooms(string save)
    {
        void Need(bool ok,string what){if(!ok)throw new Exception("Room rule: "+what);}
        Visit At(string area)
        {
            var v=Resume(save);
            var site=chambers[area].Site;
            v.Map=Place.Country;
            // Every lock but the fight itself is open.
            foreach(var hall in site.Rooms){
                v.Progress.Visited.Add(Key(site,hall));
                if(hall.Object!="")v.Progress.Taken.Add(site.Door+":"+hall.Object);
            }
            v.Progress.Area=area;v.Feet=new(240,200);v.Facing="n";
            v.Hero.EnterEncounter(null,v.Feet,6);
            v.EnterHall();
            return v;
        }
        string[] Doors(Visit v)=>new[]{v.Current.North,v.Current.South,v.Current.West,v.Current.East}.Where(id=>id!="").ToArray();
        int fights=0,puzzles=0;
        foreach(var (area,(site,hall)) in chambers){
            var v=At(area);
            if(hall.Enemy=="" || v.Hero.Fight.Cleared){
                Need(!v.LockedIn && Doors(v).Any(v.PassageOpen),"no way out of quiet "+area);
                continue;
            }
            if(v.Challenge.Peaceful){puzzles++;Need(Doors(v).Any(v.PassageOpen),"trapped with a puzzle in "+area);continue;}
            fights++;
            Need(v.LockedIn && !Doors(v).Any(v.PassageOpen),"open door in "+area);
            // Walking into the way back does nothing.
            if(v.Current.South!=""){
                v.Feet=new(240,Arena.Bottom-2);v.Hero.EnterEncounter(v.Hero.Fight,v.Feet,2);
                for(int i=0;i<30;i++){v.Hero.ChangeHealth(3);v.Step(1f/60,Vector2.UnitY,false);}
                Need(v.Progress.Area==area && !v.Transitioning,"walked out of "+area);
            }
            foreach(var foe in v.Hero.Fight.Foes)foe.Life=0;
            Need(!v.LockedIn && Doors(v).Any(v.PassageOpen),"still locked after "+area);
        }
        // A death: drops go, regular foes return, minibosses and guardians stay beaten.
        foreach(string door in sites.Keys){
            var site=sites[door];
            var fought=site.Rooms.Where(h=>h.Enemy!="" && h.Guardian=="").ToArray();
            var room=fought.FirstOrDefault(h=>!At(Key(site,h)).Challenge.Peaceful && !Miniboss(site,h));
            if(room==null)continue;
            var v=At(Key(site,room));
            foreach(var h in fought)v.Progress.Clears.Add(Key(site,h));
            v.EnterHall();
            v.Progress.Clears.Remove(v.Progress.Area);v.EnterHall();
            v.Progress.Spoils["x"]=new(v.Progress.Area,150,200,true);v.Progress.Spoils["y"]=new(v.Progress.Area,160,200,false);
            v.heart=new(200,200);
            v.Progress.FallenFoes.Add(21);v.Progress.Prizes[21]=new(2,240,150,true);
            v.Hero.Fight.Pattern=(hero,_,_)=>hero.ChangeHealth(-9);
            v.StepHall(1f/60,default,false,false,false,default);
            Need(v.Progress.Deaths==1 && v.Progress.Spoils.Count==0 && v.Progress.Prizes.Count==0 && v.heart==null && !v.Progress.FallenFoes.Contains(21),"drops survive a death in "+door);
            foreach(var h in fought)Need(v.Progress.Clears.Contains(Key(site,h))==Miniboss(site,h),(Miniboss(site,h)?"a miniboss returns in ":"foes stay gone in ")+Key(site,h));
        }
        // The leader takes the minions along.
        int led=0;
        foreach(var (area,(site,hall)) in chambers){
            var v=At(area);
            if(hall.Enemy=="" || !v.Led || v.Hero.Fight.Foes.Length<2 || v.Challenge.Peaceful)continue;
            led++;
            var boss=v.Hero.Fight.Foes[0];
            var gear=v.Gear;
            v.Hero.Fight.Pattern=(_,_,_)=>boss.Life=0;
            v.StepHall(1f/60,default,false,false,false,default);
            Need(v.Hero.Fight.Cleared,"minions outlive "+hall.Enemy);
        }
        Need(led>=2,"no led rooms");
        var vault=Resume(save);
        vault.Map=Place.Mill;vault.Mill.Restore(new(2,240,200,111,72,true));vault.EnterMillRoom();
        Need(vault.Hero.Fight.Foes.Count(f=>f.Life>0)==3,"vault foes");
        var mudbell=vault.Hero.Fight.Foes[0];
        mudbell.Life=.01f;mudbell.Poison=1;mudbell.PoisonTime=1;
        vault.FightInMill(1f/60,default,false,false,default,false);
        Need(vault.Hero.Fight.Cleared && vault.Progress.VaultClear,"crabs outlive Mudbell");
        vault.EnterMillRoom();
        Need(vault.Hero.Fight.Cleared,"the vault fills again");
        return (fights,puzzles);
    }

    /// <summary>Every room of the hidden dungeons.</summary>
    internal static string[] SecretRooms()=>chambers.Where(pair=>SecretDoors.Contains(pair.Value.Site.Door)).Select(pair=>pair.Key).ToArray();
    /// <summary>Every room with a fight, on all roads and in all dungeons.</summary>
    internal static string[] FightRooms()=>chambers.Where(pair=>pair.Value.Hall.Enemy!="").Select(pair=>pair.Key).ToArray();
    /// <summary>A traveller in the middle of one room, with its fight just begun.</summary>
    internal static Visit Trialled(string area,string weapon)
    {
        var v=new Visit{Map=Place.Country,Feet=new(240,215),Facing="n"};
        v.Quest=true;v.Scene=Beat.Free;v.EquipLoan(true);
        v.Gear.Slots[Inventory.WeaponSlot]=weapon;
        v.Progress.Area=area;v.Progress.Visited.Add(area);
        if(Haunts.ContainsKey(area)){
            v.Feet=District.Center;v.Progress.Traded=true;
            v.EnterPatrol();
        }else v.EnterHall();
        return v;
    }
}
