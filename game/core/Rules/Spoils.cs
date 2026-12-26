using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;

// Hearts and coins from hall foes, and the gold chest of each Chapter II dungeon.
public sealed partial class Visit
{
    internal sealed record Spoil(string Hall,float X,float Y,bool Gold);
    internal sealed partial class Journey
    {
        /// <summary>Drops still on the floor. A coin uses its foe's id. A heart adds "h".</summary>
        public Dictionary<string,Spoil> Spoils {get;set;}=new();
        /// <summary>Foes whose single coin has been picked up.</summary>
        public HashSet<string> Purse {get;set;}=new();
        /// <summary>Halls whose gold chest is open.</summary>
        public HashSet<string> Hoards {get;set;}=new();
        /// <summary>Hall foes beaten so far. It drives the heart roll, so a reload changes nothing.</summary>
        public int Falls {get;set;}
        /// <summary>The chosen relic. Empty means the newest one.</summary>
        public string Boon {get;set;}="";
    }
    internal const int HoardGold=3,MostFoes=10;
    static readonly Dictionary<string,Vector2> hoards=new(){["grove/3"]=new(372,108),["mines/2"]=new(372,108),
        ["grove/9"]=new(420,120),["grove/13"]=new(240,112),["mines/7"]=new(420,206)};
    internal Vector2? HoardAt=>Chamber is {} hall?Facts(hall).Hoard:null;
    internal bool HoardOpen=>Progress.Hoards.Contains(Progress.Area);
    internal bool AtHoard=>HoardAt is Vector2 at && !HoardOpen && Hero.Fight.Cleared && Vector2.Distance(Feet,at)<38;
    void OpenHoard()
    {
        if(!Progress.Hoards.Add(Progress.Area))return;
        GainGold(HoardGold);
        GainHeart();
        Progress.Health=Hero.Hearts;
    }

    internal bool Growth=>Boon=="Relic of Growth";
    internal bool Flame=>Boon=="Relic of Flame";
    internal bool SpringBoon=>Boon=="Relic of Spring";
    /// <summary>Relics with a power. Only one works at a time.</summary>
    internal string[] Boons()
    {
        var owned=new List<string>();
        if(Progress.Spring)owned.Add("Relic of Spring");
        if(Progress.Taken.Contains("grove:Relic of Growth"))owned.Add("Relic of Growth");
        if(Progress.Taken.Contains("mines:Relic of Flame"))owned.Add("Relic of Flame");
        return owned.ToArray();
    }
    /// <summary>The relic in use: the one the traveller chose, or else the newest.</summary>
    internal string Boon
    {
        get {
            // The same order as Boons, without a list, because every frame asks.
            string newest="";
            bool Mine(string relic){newest=relic;return relic==Progress.Boon;}
            if(Progress.Spring && Mine("Relic of Spring") || Progress.Taken.Contains("grove:Relic of Growth") && Mine("Relic of Growth") ||
               Progress.Taken.Contains("mines:Relic of Flame") && Mine("Relic of Flame"))return Progress.Boon;
            return newest;
        }
    }
    internal bool Choose(string relic)
    {
        if(Array.IndexOf(Boons(),relic)<0)return false;
        Progress.Boon=relic;
        if(Chamber is not null && Hero.Fight!=null)Hero.Fight.ShotHearts=ShotCost;
        return true;
    }
    float ShotCost=>(Flame && Chamber.Enemy!="Archer"?.5f:1)*(MajorFight?BlowCost(Rank):1);
    /// <summary>Chance in 100 that a fallen foe drops a heart.</summary>
    internal int HeartOdds=>(Hero.Low?75:34)+(Growth?25:0);
    /// <summary>Two foes in five carry one coin. The id decides, so nothing is gained by entering again.</summary>
    internal static bool CarriesCoin(string foe)
    {
        uint mix=17;
        foreach(char letter in foe)mix=unchecked(mix*31+letter);
        return mix%5<2;
    }
    // An even spread over 0..99 without a stored seed.
    static int Roll(int fall)=>(int)(unchecked((uint)fall*2654435761u)>>8)%100;

    internal void DropSpoils(int index,Vector2 at)
    {
        string foe=Progress.Area+":"+index;
        at=Clear(at,true);
        bool hurt=Roll(++Progress.Falls)<HeartOdds;
        if(hurt)Progress.Spoils[foe+"h"]=new(Progress.Area,at.X,at.Y,false);
        if(CarriesCoin(foe) && !Progress.Purse.Contains(foe)){
            if(hurt)at=Clear(at+new Vector2(at.X<240?16:-16,0),true);
            Progress.Spoils[foe]=new(Progress.Area,at.X,at.Y,true);
        }
    }
    /// <summary>Step the hall fight and turn each regular foe that falls into loot.</summary>
    void FightInHall(float dt,Vector2 input)
    {
        var foes=Hero.Fight.Foes;
        bool regular=Chamber.Guardian=="" && !Memory;
        Span<bool> standing=foes.Length<=64?stackalloc bool[foes.Length]:new bool[foes.Length];
        for(int i=0;i<foes.Length;i++)standing[i]=foes[i].Life>0;
        Hero.Step(input,false,dt,Gear);
        // A beaten miniboss takes its minions along.
        if(Led && foes.Length>1 && standing[0] && foes[0].Life<=0)foreach(var minion in foes)minion.Life=0;
        // Some fights leave a sure heart of their own.
        if(!regular || heart!=null)return;
        for(int i=0;i<Math.Min(foes.Length,MostFoes);i++)
            if(standing[i] && foes[i].Life<=0 && !foes[i].Walked && !foes[i].Sat && foes[i].Enemy.X>=Arena.Left)DropSpoils(i,foes[i].Enemy);
    }
    void GatherSpoils()
    {
        if(Hero.Hearts<=0 || Progress.Spoils.Count==0)return;
        bool any=false;
        foreach(var (_,drop) in Progress.Spoils)any|=drop.Hall==Progress.Area && !(Vector2.Distance(Feet,new(drop.X,drop.Y))>27);
        if(!any)return;
        foreach(var (foe,drop) in Progress.Spoils.ToArray()){
            if(drop.Hall!=Progress.Area || Vector2.Distance(Feet,new(drop.X,drop.Y))>27)continue;
            if(drop.Gold){Progress.Purse.Add(foe);GainGold(1);}
            else if(Hero.Hearts<Hero.MaxHearts)GainHeart();
            else continue;
            Progress.Spoils.Remove(foe);
        }
    }
    void SweepHearts()
    {
        // The foes are back, so the old hearts go. An unclaimed coin stays.
        foreach(var (foe,drop) in Progress.Spoils.ToArray())
            if(!drop.Gold && drop.Hall==Progress.Area)Progress.Spoils.Remove(foe);
    }

    void ValidateSpoils()
    {
        if(Progress.Spoils==null || Progress.Purse==null || Progress.Hoards==null || Progress.Falls<0 || Progress.Visited==null)
            throw new InvalidDataException("Missing hall loot");
        if(Progress.Boon==null || Progress.Boon!="" && Array.IndexOf(Boons(),Progress.Boon)<0)throw new InvalidDataException("Invalid boon");
        bool Known(string foe,out string hall)
        {
            var part=foe.Split(':');
            hall=part[0];
            return part.Length==2 && int.TryParse(part[1],out int index) && index is >=0 and <MostFoes && part[1]==index.ToString() &&
                chambers.TryGetValue(hall,out var room) && room.Hall.Enemy!="" && room.Hall.Guardian=="" && Progress.Visited.Contains(hall);
        }
        foreach(string foe in Progress.Purse)
            if(!Known(foe,out _) || !CarriesCoin(foe) || Progress.Spoils.ContainsKey(foe))throw new InvalidDataException("Invalid hall coin");
        foreach(var (id,drop) in Progress.Spoils){
            string foe=drop?.Gold==false && id.EndsWith('h')?id[..^1]:id;
            if(drop==null || drop.Gold==(foe!=id) || !Known(foe,out string hall) || hall!=drop.Hall || drop.Gold && !CarriesCoin(foe) ||
               !float.IsFinite(drop.X) || !float.IsFinite(drop.Y) || FloorPoint(new(drop.X,drop.Y))!=new Vector2(drop.X,drop.Y))
                throw new InvalidDataException("Invalid hall drop");
        }
        foreach(string hall in Progress.Hoards)
            if(hall==null || !hoards.ContainsKey(hall) || !Progress.Visited.Contains(hall))throw new InvalidDataException("Invalid gold chest");
    }
}
