using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

/// <summary>An enemy that chooses its moment stays fair: it sees late, steps rarely and never breaks an opening.</summary>
static class PoiseChecks
{
    static void Need(bool ok,string what){if(!ok)throw new Exception("Poise check: "+what);}
    internal static void Run()
    {
        int kinds=0;
        foreach(string kind in TimingSchool.Kinds){string n=Steps(kind);kinds++;if(Environment.GetEnvironmentVariable("QUEST_WHY")=="1")Console.WriteLine($"  {kind}: {n}");}
        Late();
        Trained();
        Console.WriteLine($"PASS {kinds} kinds choose their moment: a step at most every {Poise.Rests:F0} s, none in a blow or an opening, on free ground, and a blade is seen {Poise.Reaction:F1} s late");
    }
    static readonly string[] quick={"Briarwolf","Archer","Mad Sailor","Scarab","Star Eye","Watchman","King's Guard","Rat King","Sir Veyron","Commander Eirik","Twins","Perfect Knight"};
    static string Steps(string kind)
    {
        // Every decision is random, so all that a net could ever do comes up.
        int all=0,strikes=0;
        for(int seed=0;seed<4;seed++){
            var player=new Fencer(seed);
            var ring=TimingSchool.Enter(kind,player.Weapon,seed);
            var v=ring.Visit;
            player.Arm(v);
            var pack=ring.Pack;
            Need(pack.Length>0,kind+" chooses nothing");
            foreach(var one in pack){one.Poise.Curiosity=1;one.Poise.Shake(seed);}
            var last=new float[pack.Length];Array.Fill(last,-9);
            var count=new int[pack.Length];
            for(int i=0;i<60*40 && !ring.Over();i++){
                var busy=Array.ConvertAll(pack,f=>f.Busy());
                v.Hero.ChangeHealth(9);
                ring.Play(player);
                for(int k=0;k<pack.Length;k++){
                    var one=pack[k];
                    if(one.Poise.Steps>count[k]){
                        Need(Array.IndexOf(quick,kind)>=0,kind+" steps away, but it is not one of those who can");
                        Need(!busy[k],kind+" steps away during its blow or its opening");
                        Need(i/60f-last[k]>=Poise.Rests-.02f,kind+" steps again too soon");
                        last[k]=i/60f;count[k]=one.Poise.Steps;all++;
                    }
                    if(one.Poise.Stepping>0)Need(!one.Busy() && Vector2.Distance(v.Hero.Fight.Constrain(one.At()),one.At())<.1f,kind+" steps into something solid");
                }
            }
            strikes+=pack.Sum(f=>f.Poise.Strikes);
        }
        Need(strikes>0,kind+" never strikes");
        Need(all>0==Array.IndexOf(quick,kind)>=0,$"{kind} took {all} steps");
        // Without a net nothing is new.
        Poise.Brains.TryGetValue(kind,out var net);
        Poise.Brains[kind]=null;
        var plain=TimingSchool.Enter(kind,"sword",1);
        var still=new Fencer(1);
        for(int i=0;i<600 && !plain.Over();i++)plain.Play(still);
        Need(plain.Pack.All(f=>f.Poise.Steps==0),kind+" steps without a net");
        if(net==null)Poise.Brains.TryRemove(kind,out _);else Poise.Brains[kind]=net;
        return $"{all} steps, {strikes} strikes";
    }
    /// <summary>The nets in the game fight in the practice room, and the menu can put each foe back to the way it was.</summary>
    static void Trained()
    {
        foreach(string kind in TimingSchool.Kinds.Where(Poise.Has)){
            var foe=PracticeRoom.Foes.FirstOrDefault(f=>f.Net?.Name==kind);
            Need(foe!=null,kind+" has a trained net, but no practice fight offers it");
            foreach(bool timing in new[]{true,false}){
                var v=PracticeRoom.Start(PracticeRoom.Against(new(),foe) with {Timing=timing});
                Need(v.Practice.Rushes!=timing,kind+" ignores the menu");
            }
            // The same fight with the old way: no step, however long it lasts.
            var plain=TimingSchool.Enter(kind,"sword",1,true);
            var still=new Fencer(1);
            for(int i=0;i<1200 && !plain.Over();i++)plain.Play(still);
            Need(plain.Pack.All(f=>f.Poise.Steps==0) && plain.Pack.Sum(f=>f.Poise.Strikes)>0,kind+" does not go back to its old way");
        }
    }
    static void Late()
    {
        var (v,horde)=HordeChecks.Yard(new PracticeFight(null,false,true),new MaskedGuard(240,95,3));
        var one=horde.Pack[0];
        one.Poise.Curiosity=1;
        float now=0,swung=-1,first=-1;
        one.Poise.Sink=d=>{if(swung>=0 && first<0 && d.Seen[5]>0)first=now;};
        for(int i=0;i<60*20 && first<0;i++,now+=1f/60){
            bool near=Vector2.Distance(v.Hero.Feet,one.Body.Enemy)<90 && one.Body.Attack<=0;
            // One swing at a time, aimed away, so that only its sight is tested.
            bool swing=near && now-Math.Max(0,swung)>1.5f;
            v.Step(1f/60,default,false,attack:swing,aim:-(one.Body.Enemy-v.Hero.Feet));
            if(swing)swung=now;
        }
        Need(first>=0,"a guard never sees a swing");
        Need(first-swung>=Poise.Reaction-.02f,$"a guard sees a swing after {first-swung:F2} s");
    }
}
