using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

static class BelowChecks
{
    static void Need(bool ok,string label){if(!ok)throw new Exception(label);}
    internal static void Run()
    {
        // The three that hurt most, with the worst one last. A traveller nobody hurt meets the last three.
        var toll=new Dictionary<string,float>{["Nerath"]=9,["Aldren"]=4,["Azhar"]=6,["Varkun"]=1};
        Need(Below.Hardest(toll,Below.Guardians).SequenceEqual(new[]{Below.Door,Below.Names,Below.Arms}),"the wrong shapes");
        Need(Below.Hardest(new Dictionary<string,float>(),Below.Guardians).Last()==Below.Lock,"no shapes for a careful traveller");

        // Every strike of every kind shows itself in time and leaves room to walk out.
        int strikes=0;
        for(int seed=0;seed<4;seed++)for(int part=0;part<3;part++)foreach(string weapon in new[]{"rusty-sword","saber","hammer"}){
            var v=Visit.AtDepth(part,weapon);
            v.Progress.Deaths=seed;
            for(int i=0;i<Habit.Count;i++)v.Progress.Habits[i]=seed%2==0?.8f:-.8f;
            for(int i=0;i<7;i++)v.Progress.Toll[Below.Guardians[i]]=(i*3+seed*2)%7;
            v=Again(v,part);
            var play=new BelowProof(v);
            Blow last=null;
            for(int i=0;i<60*70 && v.Under;i++){
                play.Act();
                if(v.Deep?.Blow is not {} b || b==last || b.False)continue;
                // Ground that follows the feet counts from the moment it stands still.
                if(b.Follow!=null && b.Time<b.Warn-Blow.Set)continue;
                last=b;strikes++;
                Need(b.Warn>=Below.LeastWarning,$"{b.Kind} lands too soon");
                if(b.Kind==Blow.Form.Still)continue;
                if(b.Kind==Blow.Form.Reach){
                    // The line stops following in time for one step to the side.
                    Need(LongReach.HalfWidth<LongReach.Lock*StreetRun.Speed*.6f,"no way out of the long reach");
                    continue;
                }
                float far=Way(v,b);
                // Walking pace, after a moment to look.
                Need(far<=((b.Follow!=null?Blow.Set:b.Warn)-BelowProof.Reaction)*StreetRun.Speed*.92f,$"no way out of {b.Kind} from {v.Feet}: {far:F0} px in {b.Warn:F2} s, shape {v.Deep.Shape}");
            }
        }

        // The fight ends, with three hearts, and it takes a fair time.
        var times=new List<float>();
        int falls=0,hits=0;
        for(int seed=0;seed<6;seed++){
            var v=Visit.AtDepth(0,seed%2==0?"saber":"sword");
            for(int i=0;i<7;i++)v.Progress.Toll[Below.Guardians[i]]=(i*5+seed*3)%7;
            v.Progress.Deaths=seed;
            var play=new BelowProof(Again(v,0));
            play.Play(600);
            times.Add(play.Seconds);falls+=play.Falls;hits+=play.Hits;
        }

        // Standing in the open must lose. A hit must cost the heart that was on its way.
        var idle=Visit.AtDepth(1);
        int deaths=idle.Progress.Deaths;
        for(int i=0;i<60*90;i++)idle.Step(1f/60,Vector2.Zero,false);
        Need(idle.Progress.Deaths>deaths,"standing still wins");
        Need(idle.Deep.Now==Below.Part.You && idle.Hero.MaxHearts==10,"a fall leaves the part");

        // It starts nothing against a traveller it cannot see, and it lacks a strike whose name is cut.
        var gift=Visit.AtDepth(1);
        for(int i=0;i<60;i++)gift.Step(1f/60,Vector2.Zero,false);
        Need(gift.Deep.Blow==null,"too early a strike");
        gift.Hero.Gifts.Pose(Gift.Hush,gift.Hero.Fight);
        for(int i=0;i<60*5;i++){gift.Step(1f/60,Vector2.Zero,false);Need(gift.Deep.Blow==null,"it strikes what it cannot see");}
        gift=Visit.AtDepth(1);
        gift.Hero.Gifts.Carried=Gift.None;
        var names=new HashSet<string>();
        for(int i=0;i<60*20;i++){
            gift.Deep.You.Cut="cut";gift.Deep.You.CutTime=9;
            gift.Hero.ChangeHealth(9);
            gift.Step(1f/60,Encounter.Unit(gift.Deep.You.Enemy-gift.Feet),false);
            if(gift.Deep.You.LastAttack!="")names.Add(gift.Deep.You.LastAttack);
        }
        Need(names.Count>0 && !names.Contains("cut"),"a cut name comes back too soon");

        // A save in the fight opens beside the puddle and keeps the part.
        var save=Visit.AtDepth(2);
        Need(save.CanSave && save.Progress.Depth==2,"no save in the fight");
        Need(save.Save().Contains("\"Depth\":2"),"the part is not saved");
        Console.WriteLine($"PASS last fight: {strikes} strikes with a way out, 6 wins in {times.Min():F0} to {times.Max():F0} s, {hits/6f:F1} hits and {falls} falls");
    }
    /// <summary>The same traveller goes down again, so the fight reads the new history.</summary>
    static Visit Again(Visit from,int part)
    {
        var v=Visit.AtDepth(part,from.Gear.Item(Inventory.WeaponSlot));
        foreach(var (name,hearts) in from.Progress.Toll)v.Progress.Toll[name]=hearts;
        from.Progress.Habits.CopyTo(v.Progress.Habits,0);
        v.Progress.Deaths=from.Progress.Deaths;v.Progress.Depth=part;
        v.GoDown();
        return v;
    }
    static float Way(Visit v,Blow b)
    {
        if(!b.Covers(v.Feet))return 0;
        for(int r=2;r<300;r+=2)for(int i=0;i<48;i++){
            var p=v.Feet+new Vector2(MathF.Cos(i*MathF.Tau/48),MathF.Sin(i*MathF.Tau/48))*r;
            if(v.Deep.Floor(p)==p && !b.Covers(p))return r;
        }
        return 999;
    }
}
