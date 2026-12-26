using System;
using System.Numerics;
using System.Collections.Generic;
using System.IO;

public sealed partial class Visit
{
    internal sealed record Prize(int Room,float X,float Y,bool Gold);
    internal sealed partial class Journey
    {
        public HashSet<int> GoldTaken {get;set;}=new();
        public bool RiverCoin {get;set;}
        public Dictionary<int,Prize> Prizes {get;set;}=new();
        public HashSet<int> FallenFoes {get;set;}=new();
    }
    /// <summary>Each later band on the mill road leaves one prize, from this number up.</summary>
    internal const int RoadLoot=100;
    internal readonly List<(Vector2 At,float Remaining,int Room)> Fragments=new();
    internal int LootRoom=>Map==Place.Riverside?-1:Mill.Room;
    void ValidateLoot()
    {
        if(Progress.Prizes==null || Progress.FallenFoes==null)throw new InvalidDataException("Missing drop history");
        if(Progress.GoldTaken==null || Progress.RiverCoin && !Progress.RiverChest)
            throw new InvalidDataException("Invalid reward history");
        foreach(int id in Progress.GoldTaken)
            if(id is 20 or 30 || !Progress.FallenFoes.Contains(id) || Progress.Prizes.ContainsKey(id))
                throw new InvalidDataException("Invalid gold source");
        foreach(int id in Progress.FallenFoes)
            if(id is not (0 or 4 or 5 or 8 or 20 or 21 or 22 or 30 or 40 or 41 or (>=RoadLoot and <RoadLoot+MillBands)))
                throw new InvalidDataException("Unknown enemy");
        foreach(var (id,p) in Progress.Prizes){
            if(p==null || p.Gold && id is 20 or 30 || !Progress.FallenFoes.Contains(id) || p.Room!=(id<10 || id>=RoadLoot?-1:id/10) ||
               !float.IsFinite(p.X) || !float.IsFinite(p.Y) ||
               (p.Room==-1?RiverBounds(new(p.X,p.Y))!=new Vector2(p.X,p.Y):Encounter.Inside(new(p.X,p.Y))!=new Vector2(p.X,p.Y)))
                throw new InvalidDataException("Invalid drop");
        }
    }
    /// <summary>A coin or a heart. In practice the seed of the fight decides, so the same fight happens again.</summary>
    bool Coin(int id)
    {
        if(Practice==null)return Random.Shared.Next(2)==0;
        uint z=(uint)Progress.Deaths*2654435761u+(uint)id;
        z=(z^z>>16)*0x21F0AAAD;
        return (z^z>>15)%2==0;
    }
    void FightWithLoot(Vector2 input,float dt,int group)
    {
        int alive=0;
        var foes=Hero.Fight.Foes;
        for(int i=0;i<foes.Length;i++)if(foes[i].Life>0)alive|=1<<i;
        Hero.Step(input,false,dt,Gear);
        // Mudbell's crabs fall with it.
        if(group==20 && (alive&1)!=0 && foes[0].Life<=0)foreach(var crab in foes)crab.Life=0;
        for(int i=Fragments.Count-1;i>=0;i--){
            var (at,time,room)=Fragments[i];
            if(time<=dt)Fragments.RemoveAt(i);
            else Fragments[i]=(at,time-dt,room);
        }
        for(int i=0;i<foes.Length;i++){
            if((alive & 1<<i)==0 || foes[i].Life>0 || foes[i].Walked)continue;
            var p=foes[i].Enemy;
            Fragments.Add((p,.48f,LootRoom));
            // A band on the mill road leaves its prize when the last of them falls.
            if(group>=RoadLoot && Array.Exists(foes,f=>f.Life>0))continue;
            int id=group>=RoadLoot?group:group+i;
            if(!Progress.FallenFoes.Add(id))continue;
            if(LootRoom==-1)p=RiverBounds(p);
            bool gold=id is not (20 or 30) && Coin(id);
            Progress.Prizes[id]=new(LootRoom,p.X,p.Y,gold);
        }
        if(Hero.Hearts<=0)return;
        foreach(var (id,p) in Progress.Prizes){
            if(p.Room!=LootRoom || Vector2.Distance(Hero.Feet,new(p.X,p.Y))>21)continue;
            if(p.Gold){Progress.GoldTaken.Add(id);GainGold(1);}
            else if(Hero.Hearts<Hero.MaxHearts)GainHeart();
            else continue;
            Progress.Prizes.Remove(id);
        }
    }
}
