using System;
using System.Linq;
using System.Numerics;

/// <summary>The shared choices of the regular enemies, and the five wooden copies of the Weald.</summary>
static class WitChecks
{
    static void Need(bool ok,string what){if(!ok)throw new Exception("Wit check: "+what);}
    /// <summary>A brain that always wants one choice.</summary>
    internal sealed class Stub(int want):Brain
    {
        internal int Asked,Closed;
        internal override float[] Guess(float[] seen,bool[] allowed)
        {
            Asked++;
            if(seen.Length!=Wit.Inputs || seen.Any(x=>!float.IsFinite(x)))throw new Exception("Wit check: broken input");
            return allowed.Select((_,i)=>i==want?5f:0).ToArray();
        }
        internal override void Ended(Outcome end)=>Closed++;
    }
    static (Visit Visit,RiverTrial Trial) Hall(string area,int want=-1,bool learns=true)
    {
        var v=Visit.Resume(HallChecks.Hall(area).ToJsonString());
        if(want>=0){v.Practice=new(new Stub(want),false,learns);v.EnterHall();}
        return (v,(RiverTrial)v.Challenge);
    }
    internal static void Run()
    {
        Dice();
        Aims();
        Shapes();
        // Every kind asks its brain, and every attack comes to an end that the brain hears of.
        foreach(var (kind,area) in new[]{("Briarwolf","grove/1"),("Archer","grove/6"),("Sporecap","grove/7"),("Rootling","grove/4")})foreach(int want in new[]{Wit.At,Wit.West,Wit.East,Wit.Late}){
            var (v,t)=Hall(area,want);
            foreach(var one in t.Pack.Pack)one.Asleep=false;
            var seen=t.Pack.Pack[0];
            var stub=(Stub)v.Practice.Brain;
            for(int i=0;i<60*20;i++){v.Hero.ChangeHealth(9);v.Step(1f/60,Vector2.Zero,false,attack:kind=="Rootling" && i%80==0);}
            Need(stub.Asked>0 && stub.Closed>0 && stub.Asked-stub.Closed<=t.Pack.Pack.Length+1,$"{kind} asked {stub.Asked} times and heard {stub.Closed} ends");
            bool open=kind!="Rootling" || want!=Wit.Late;
            Need(!open || t.Pack.Pack.Where(w=>w.Pick!=null).All(w=>w.Pick.Output==want),kind+" does not follow its brain");
        }
        var (still,_)=Hall("grove/1",Wit.At,false);
        for(int i=0;i<600;i++){still.Hero.ChangeHealth(9);still.Step(1f/60,Vector2.Zero,false);}
        Need(still.Progress.Habits.All(h=>h==0),"a practice fight without lessons changes the habits");
        Console.WriteLine("PASS regular enemies choose through one net shape, a side step aim misses a still hero, late strikes warn longer, one wolf only watches, dust blanks the map");
    }
    // With no reason to prefer a choice, every choice is as likely, for small and for large seeds.
    static void Dice()
    {
        var (v,t)=Hall("grove/1",Wit.Outputs);
        var foe=t.Pack.Pack[0].Body;
        foreach(int from in new[]{0,279_000_000}){
            var count=new int[Wit.Outputs];
            for(int seed=0;seed<4000;seed++){
                var wit=new Wit(v,"Briarwolf",new[]{Wit.At,Wit.West,Wit.East,Wit.Late});
                wit.Shake(from+seed);
                count[wit.Choose(foe,1).Output]++;
            }
            Need(count.All(n=>n is >880 and <1120),$"uneven choices from seed {from}: "+string.Join(" ",count));
        }
    }
    // A strike to the side misses a hero who stands still. A strike at the hero hits.
    static void Aims()
    {
        foreach(int want in new[]{Wit.At,Wit.West,Wit.East,Wit.Late}){
            var (v,t)=Hall("grove/1",want);
            var wolf=t.Pack.Pack[0];
            foreach(var other in t.Pack.Pack.Skip(1))other.Body.Life=0;
            wolf.Watcher=false;
            int warned=0;
            float hearts=3;
            for(int i=0;i<900;i++){
                if(wolf.Warning)warned++;
                float before=v.Hero.Hearts;
                v.Step(1f/60,Vector2.Zero,false);
                hearts=Math.Min(hearts,v.Hero.Hearts);
                if(wolf.Body.Attack is >0 and <=Wilds.Spent)break;
            }
            Need(hearts<3==(want is Wit.At or Wit.Late),$"choice {want} of a wolf: {hearts} hearts left");
            Need(warned/60f>=.72f+(want==Wit.Late?Wit.Hold-.03f:0),$"choice {want} warned for {warned/60f:F2} s");
        }
    }
    static void Shapes()
    {
        var (v,t)=Hall("grove/1");
        var watcher=t.Pack.Pack.Single(w=>w.Watcher);
        for(int i=0;i<60*20;i++){v.Hero.ChangeHealth(9);v.Step(1f/60,Vector2.Zero,false);Need(watcher.Body.Attack==0,"the watcher attacks");}
        (v,t)=Hall("grove/7");
        for(int i=0;i<300;i++)v.Step(1f/60,Vector2.Zero,false);
        Need(t.Pack.Pack.All(w=>w.Asleep),"a sleeper wakes alone");
        t.Pack.Clouds.Add(new(v.Feet,Wilds.PuffCloud,2));
        for(int i=0;i<40;i++)v.Step(1f/60,Vector2.Zero,false);
        Need(v.Forgetting>0,"dust does not blank the map");
    }
}
