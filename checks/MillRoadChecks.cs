using System;
using System.Linq;
using System.Numerics;

static class MillRoadChecks
{
    internal static string Save(float y)
    {
        var start=HallChecks.Fresh();
        start["Place"]=(int)Visit.Place.Riverside;start["X"]=Visit.RiverPoint(y).X;start["Y"]=y;
        return start.ToJsonString();
    }
    static void Need(bool ok,string what){if(!ok)throw new Exception(what);}
    static readonly (string Kind,int Y)[] road={("Strawman",2680),("Strawman",1660),("Neighbour",2290),("Corn Doll",1975),("Plough Horse",1345),("Mower",1010)};

    public static void Run()
    {
        foreach(var (kind,y) in road){
            // A careful traveller beats each band.
            var v=At(y);
            Need(v.Folk?.Band[0].Kind==kind,$"no {kind} at {y}");
            Need(v.Hero.Fight.Foes.All(f=>v.Hero.Fight.Kind(f)==kind && v.Hero.Fight.Moves(f)),$"the weapons don't know {kind}");
            float before=v.Hero.Hearts;
            MillProof.Fight(v);
            Need(v.Hero.Fight.Cleared && v.Progress.Deaths==0,$"{kind} not beaten");
            Need(before-v.Hero.Hearts<=1,$"{kind} costs a careful traveller {before-v.Hero.Hearts} hearts");
            v.Step(1f/60,Vector2.Zero,false);
            var again=Visit.Resume(v.Save());
            Need(again.Progress.BankClears==v.Progress.BankClears && v.Progress.BankClears!=0 && again.Folk?.Band[0].Kind!=kind | again.Hero.Fight.Cleared,$"{kind} came back after a reload");
            // Whoever is frozen does nothing.
            v=At(y);
            for(int i=0;i<200;i++)v.Step(1f/60,Vector2.Zero,false);
            var foes=v.Hero.Fight.Foes;
            foreach(var f in foes)f.Frozen=2;
            var held=foes.Select(f=>f.Enemy).ToArray();
            float whole=v.Hero.Hearts;
            for(int i=0;i<90;i++)v.Step(1f/60,Vector2.Zero,false);
            Need(v.Hero.Hearts==whole && foes.Zip(held).All(p=>Vector2.Distance(p.First.Enemy,p.Second)<.5f),$"a frozen {kind} moved");
            // One who stands still gets hurt.
            v=At(y);
            for(int i=0;i<1500 && v.Hero.Hearts==v.Hero.MaxHearts;i++)v.Step(1f/60,Vector2.Zero,false);
            Need(v.Hero.Hearts<v.Hero.MaxHearts,$"{kind} never hurts");
        }
        Warnings();
        Doll();
        Scythe();
        Copy();
        Habits();
        Console.WriteLine("PASS mill road: six bands, warnings, the ring, the scythe and the late copy");
    }
    // The bands add to the shared profile and act on it.
    static void Habits()
    {
        var v=At(1010);
        for(int i=0;i<900 && v.Progress.Habits[Habit.Stands]==0;i++)v.Step(1f/60,Vector2.Zero,false);
        Need(v.Progress.Habits[Habit.Stands]>0 && v.Progress.Habits[Habit.Waits]>0,"the band learns nothing");
        Need(Habit.Valid(Visit.Resume(v.Save()).Progress.Habits),"habits do not survive a save");
        foreach(int east in new[]{-1,1}){
            // A brain that wants the east side gets a cut that starts in the east.
            v=Visit.Resume(Save(1010+75));
            v.Practice=new(new WitChecks.Stub(east<0?Wit.West:Wit.East),false,false);
            v.EnterRiver();
            var one=v.Folk.Band[0];
            for(int i=0;i<900 && !one.Warning;i++)v.Step(1f/60,Vector2.Zero,false);
            // A quarter turn past the start of the cut lies on that side.
            float a=MathF.Atan2(one.Aim.Y,one.Aim.X)-MathF.PI/2*one.Side;
            Need(MathF.Cos(a)*east>0,"the scythe starts on the wrong side");
        }
    }
    static Visit At(int y)
    {
        // Come up the road from the village, as a traveller does.
        var v=Visit.Resume(Save(y+150));
        for(int i=0;i<400 && (v.Folk==null || v.Folk.Band[0].Awake<0);i++)v.Step(1f/60,Encounter.Unit(Visit.RiverPoint(v.Feet.Y-20)-v.Feet),false);
        Need(v.Folk!=null,"no band near "+y);
        return v;
    }
    // Each blow shows its warning for its whole time, and never lands before the warning ends.
    static void Warnings()
    {
        foreach(var (kind,y) in road){
            if(kind=="Corn Doll")continue;
            var v=At(y);
            float seen=0;bool any=false;
            for(int i=0;i<1500 && !any;i++){
                float hearts=v.Hero.Hearts;
                var one=v.Folk.Band.FirstOrDefault(r=>r.Warning);
                v.Step(1f/60,Vector2.Zero,false);
                if(v.Folk==null)break;
                if(one!=null)seen+=1f/60;
                if(v.Hero.Hearts<hearts){
                    any=true;
                    float warn=MillFolk.Blow(kind).Warn;
                    Need(seen>=warn-.04f,$"{kind} warned for {seen} of {warn} seconds");
                    Need(warn>=.8f,$"{kind} is too quick");
                }
            }
            Need(any,$"{kind} never landed a blow");
        }
    }
    static void Doll()
    {
        var v=At(1975);
        for(int i=0;i<600 && !v.Folk.Joined;i++)v.Step(1f/60,Vector2.Zero,false);
        for(int i=0;i<60;i++)v.Step(1f/60,Vector2.Zero,false);
        Need(v.Folk.Joined && v.Folk.RingSize<MillFolk.RingWide-8,"the ring does not close");
        v.Folk.Band[0].Body.Life=0;
        v.Step(1f/60,Vector2.Zero,false);
        Need(!v.Folk.Joined && v.Folk.RingSize==MillFolk.RingWide,"a fallen doll does not break the ring");
    }
    static void Scythe()
    {
        var one=new Reaper("Mower",new Foe{Life=5,Enemy=Vector2.Zero}){Aim=Vector2.UnitX};
        one.Body.Attack=one.Blow.After+.01f;
        Need(MillFolk.Reaches(one,new(50,0)),"the scythe misses at arm's length");
        Need(!MillFolk.Reaches(one,new(24,0)),"stepping in close is not safe");
        Need(!MillFolk.Reaches(one,new(80,0)),"the scythe is too long");
        Need(!MillFolk.Reaches(one,new(-50,0)),"the scythe cuts behind");
    }
    static void Copy()
    {
        (Mimic Copy,StreetRun Hero,Inventory Gear) Pair()
        {
            var v=Visit.Resume(Save(2680));
            var foe=new Foe{Life=5,Enemy=new(274,150)};
            var room=new Encounter{Foes=new[]{foe}};
            var copy=new Mimic(foe,(_,to)=>Encounter.Inside(to));
            room.Pattern=(hero,gear,dt)=>copy.Tick(room,hero,gear,dt);
            v.Hero.EnterEncounter(room,new(240,150),0);
            return (copy,v.Hero,v.Gear);
        }
        // It moves half a second after the traveller.
        var (copy,hero,gear)=Pair();
        float start=copy.Body.Enemy.Y;
        for(int i=0;i<20;i++)hero.Step(Vector2.UnitY,false,1f/60,gear);
        Need(Math.Abs(copy.Body.Enemy.Y-start)<4,"the copy is not late");
        for(int i=0;i<40;i++)hero.Step(Vector2.Zero,false,1f/60,gear);
        Need(copy.Body.Enemy.Y>start+12,"the copy does not follow the step");
        // A swing comes back. It misses one who steps aside and hits one who stays.
        foreach(bool aside in new[]{true,false}){
            (copy,hero,gear)=Pair();
            hero.Swing(gear);
            float hearts=hero.Hearts;
            bool warned=false;
            for(int i=0;i<70;i++){
                hero.Step(aside && i>18?Vector2.UnitY:Vector2.Zero,false,1f/60,gear);
                warned|=copy.Warning;
            }
            Need(warned,"no warning before the copied swing");
            Need(hero.Hearts<hearts!=aside,aside?"stepping aside does not help":"the copied swing never lands");
        }
    }
}
