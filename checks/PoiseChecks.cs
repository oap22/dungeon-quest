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
        foreach(string kind in TimingSchool.Kinds){Steps(kind);kinds++;}
        Late();
        Console.WriteLine($"PASS {kinds} kinds choose their moment: a step at most every {Poise.Rests:F0} s, none in a blow or an opening, on free ground, and a blade is seen {Poise.Reaction:F1} s late");
    }
    static void Steps(string kind)
    {
        // Every decision is random, so all that a net could ever do comes up.
        for(int seed=0;seed<4;seed++){
            var v=FoeSchool.Rooms[kind](new PracticeFight(null,false,true));
            Need(HordeChecks.Yards.TryGetValue(v,out var horde),kind+" has no yard");
            foreach(var one in horde.Pack)if(one.Poise!=null){one.Poise.Curiosity=1;one.Poise.Shake(seed);}
            var player=new Fencer(seed);
            var last=new Dictionary<Fiend,float>();
            var count=new Dictionary<Fiend,int>();
            for(int i=0;i<60*30 && !v.Hero.Fight.Cleared;i++){
                var before=horde.Pack.ToDictionary(f=>f,f=>(f.Body.Attack,f.Body.Enemy));
                if(v.Hero.Hearts<2)v.Hero.ChangeHealth(9);
                player.Step(v,horde.Threatens,foe=>horde.Of(foe)?.Open==true);
                foreach(var one in horde.Pack.Where(f=>f.Poise!=null && before.ContainsKey(f))){
                    int steps=one.Poise.Steps-count.GetValueOrDefault(one);
                    count[one]=one.Poise.Steps;
                    if(steps>0){
                        Need(one.Steps,kind+" steps away, but it is not one of those who can");
                        Need(before[one].Attack<=0,kind+" steps away during its blow or its opening");
                        Need(!last.TryGetValue(one,out float then) || i/60f-then>=Poise.Rests-.02f,kind+" steps again too soon");
                        last[one]=i/60f;
                    }
                    if(one.Poise.Stepping>0)Need(one.Body.Attack<=0 && Vector2.Distance(v.Ground(one.Body.Enemy),one.Body.Enemy)<.1f,kind+" steps into something solid");
                }
            }
            if(kind=="King's Guard")Need(count.Values.Sum()>0,"a guard never steps");
        }
        // Without a net nothing is new.
        Poise.Brains.TryGetValue(kind,out var net);
        Poise.Brains[kind]=null;
        var plain=FoeSchool.Rooms[kind](new PracticeFight(null,false,true));
        HordeChecks.Yards.TryGetValue(plain,out var old);
        for(int i=0;i<600;i++)plain.Step(1f/60,default,false);
        Need(old.Pack.TrueForAll(f=>f.Poise==null || f.Poise.Steps==0),kind+" steps without a net");
        Poise.Brains[kind]=net;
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
