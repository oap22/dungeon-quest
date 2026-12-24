using System;
using System.Linq;
using System.Numerics;

/// <summary>Mudbell stays easy and fair: each blow can be avoided, a full throat can be broken, and standing still costs hearts.</summary>
static class ToadChecks
{
    static void Require(bool ok,string what){if(!ok)throw new Exception("Mudbell check: "+what);}
    static Visit Fresh()
    {
        var v=PracticeRoom.Start(PracticeRoom.Against(new(),PracticeRoom.Find("Mill:2")));
        v.Practice=null;
        return v;
    }
    static (bool Won,float Time,int Hits,int Broken) Play(int seed,bool moves,bool strikes,float seconds)
    {
        var v=Fresh();
        var toad=v.Toad;
        int hits=0,broken=0;
        for(int i=0;i<seed*9;i++)v.Step(1f/60,new(seed%2==0?1:-1,seed%3-1),false);
        for(int i=0;i<seconds*60;i++){
            v.Hero.ChangeHealth(9);
            float before=v.Hero.Hearts;
            var state=toad.State;
            var (move,swing,aim)=MillProof.Answer(toad,v,strikes);
            v.Step(1f/60,moves?move:default,false,0,swing && strikes,false,aim);
            if(v.Hero.Hearts<before)hits++;
            if(state!=toad.State && toad.State==BellToad.Do.Choke)broken++;
            if(v.Hero.Fight.Cleared)return (true,i/60f,hits,broken);
        }
        return (false,seconds,hits,broken);
    }
    internal static void Run()
    {
        var calm=Enumerable.Range(0,8).AsParallel().Select(i=>Play(i,true,false,50)).ToArray();
        Require(calm.All(r=>r.Hits==0),"a dodged blow hurts: "+string.Join(' ',calm.Select(r=>r.Hits)));
        var good=Enumerable.Range(0,8).AsParallel().Select(i=>Play(i,true,true,120)).ToArray();
        Require(good.All(r=>r.Won),"no way to win");
        Require(good.Sum(r=>r.Broken)>4,"a hit on the full throat stops the ring");
        var idle=Enumerable.Range(0,4).AsParallel().Select(i=>Play(i,false,false,60)).ToArray();
        Require(idle.All(r=>r.Hits>=4),"standing still is safe: "+string.Join(' ',idle.Select(r=>r.Hits)));
        // Nothing begins while the traveller is unseen.
        for(int late=0;late<6;late++){
            var v=Fresh();
            var toad=v.Toad;
            var fight=v.Hero.Fight;
            for(int k=0;k<40*late;k++){v.Hero.ChangeHealth(9);v.Step(1f/60,default,false);}
            v.Hero.Gifts.Pose(Gift.Hush,fight);
            int moves=toad.Moves;
            for(int k=0;k<240 && fight.Unseen;k++){v.Hero.Gifts.Carried=Gift.Hush;v.Step(1f/60,default,false);if(fight.Unseen)Require(toad.Moves==moves,"Mudbell attacks someone it cannot see");}
            v.Hero.Gifts.Carried=Gift.None;
            // The Cut Name takes one move away. The others go on.
            var me=toad.Body;
            for(int k=0;k<60*20;k++){
                v.Hero.ChangeHealth(9);
                if(k%600==0 && me.LastAttack!=""){me.Cut=me.LastAttack;me.CutTime=9;me.LastAttack="";moves=toad.Moves;}
                if(k%600==590)Require(toad.Moves>moves,"nothing left without "+me.Cut);
                v.Step(1f/60,default,false);
                Require(me.CutTime<=0 || me.LastAttack!=me.Cut,"a move without a name");
            }
        }
        Console.WriteLine($"PASS Mudbell: {good.Length}/{good.Length} won, {good.Average(r=>r.Time):F0} s, {good.Average(r=>r.Hits):F1} hits taken, throat broken {good.Average(r=>r.Broken):F1} times; standing still takes {idle.Average(r=>r.Hits):F0} hits a minute");
    }
}
