using System;
using System.Linq;
using System.Numerics;

/// <summary>The bosses of the hidden dungeons that have a fight of their own.</summary>
static class BoutChecks
{
    const float Frame=1f/60;
    static void Require(bool ok,string what){if(!ok)throw new Exception("Boss check: "+what);}
    internal static readonly (string Area,string Name)[] Rooms={("burrow/6","Rat King"),("armory/7","Sir Veyron"),("thorncourt/5","Rosethorn"),("crucible/5","Iron Colossus"),("blackwake/5","Silas Blackwake"),("crystalabyss/5","Astraea"),("khepra/5","Khepra"),("undertow/2","Abyssal Lancer"),("glacier/2","Commander Eirik"),("tomb/3","Golden Executioner"),("gardens/6","Twins"),("keep/11","Perfect Knight"),("keep/6","Castellan")};
    static string Tally(string name,System.Collections.Generic.IEnumerable<(bool Won,float Time,int Hits)> all)
    {
        var list=all.ToArray();
        return $"{name}: {list.Count(r=>r.Won)}/{list.Length} won, {list.Average(r=>r.Time):F0} s, {list.Average(r=>r.Hits):F1} hits taken";
    }
    /// <summary>One fight. Without health limits it counts the blows that land.</summary>
    static (bool Won,float Time,int Hits) Play(string area,BoutPlayer player,float seconds,bool strikes,int seed,Visit v=null)
    {
        v??=Visit.Trialled(area,"sword");
        // Nobody comes so far north without the lantern.
        if(area.StartsWith("glacier"))v.Progress.Taken.Add("grove:Ember Lantern");
        for(int i=0;i<seed*7;i++)v.Step(Frame,new Vector2(seed%2==0?1:-1,seed%3-1),false);
        var bout=(Bout)v.Challenge;
        int hits=0;
        for(int i=0;i<seconds*60;i++){
            var (move,aim,attack)=player.Play(v,Frame);
            v.Hero.ChangeHealth(9);
            float before=v.Hero.Hearts;
            v.Step(Frame,move,player.Use,attack:attack && strikes,aim:aim);
            if(v.Hero.Hearts<before)hits++;
            Require(Visit.FloorPoint(bout.At)==bout.At,"boss outside the room in "+area);
            if(bout.Beaten)return (true,i*Frame,hits);
        }
        return (false,seconds,hits);
    }
    /// <summary>A visit in which the boss already fights the traveller. Eirik needs that: first he is frozen, and then he fights somebody else.</summary>
    static Visit Ready(string area)
    {
        var v=Visit.Trialled(area,"sword");
        if(v.Challenge is CommanderEirik man){man.Begin();man.Body.Life=man.FullLife/2;}
        return v;
    }
    /// <param name="only">A part of one boss name, to check only that fight while it is being made.</param>
    internal static void Run(string only="")
    {
        var Rooms=BoutChecks.Rooms.Where(r=>r.Name.Contains(only)).ToArray();
        foreach(var (area,name) in Rooms){
            // A player with quick eyes who only steps away is never hit: each blow can be avoided.
            var calm=Enumerable.Range(0,6).AsParallel().Select(i=>Play(area,new(.1f),40,false,i,i%2==0?null:Ready(area))).ToArray();
            Require(calm.All(r=>r.Hits==0),$"a dodged blow hurts: {name}, {string.Join(' ',calm.Select(r=>r.Hits))}");
            var good=Enumerable.Range(0,8).AsParallel().Select(i=>Play(area,new(.26f),240,true,i)).ToArray();
            Require(good.All(r=>r.Won),"no way to win: "+Tally(name,good));
            var idle=Enumerable.Range(0,4).AsParallel().Select(i=>Play(area,new(9),60,false,i,Ready(area))).ToArray();
            Require(idle.All(r=>r.Hits>=4),"standing still is safe: "+Tally(name,idle));
            // What it learns belongs to the save and loads again.
            var v=Visit.Trialled(area,"sword");
            if(area.StartsWith("glacier"))v=Ready(area);
            Play(area,new(.26f),30,false,1,v);
            Require(v.Progress.Rivals.TryGetValue(name,out var lessons) && lessons.Lessons.Values.Sum()>3,"no lessons for "+name);
            Cunning.Validate(v.Progress);
            Console.WriteLine($"PASS {Tally(name,good)}; standing still takes {idle.Average(r=>r.Hits):F0} hits a minute");
        }
        // The Perfect Knight copies the weapon at the door. Each copy can be avoided, and none is harmless.
        if("Perfect Knight".Contains(only))System.Threading.Tasks.Parallel.ForEach(WeaponCombat.All,arm=>{
            foreach(int seed in new[]{0,1,2}){
                var calm=Play("keep/11",new(.1f),40,false,seed,Visit.Trialled("keep/11",arm.Id));
                Require(calm.Hits==0,$"a dodged blow hurts: the copy with {arm.Id}, {calm.Hits}");
            }
            var idle=Play("keep/11",new(9),60,false,1,Visit.Trialled("keep/11",arm.Id));
            Require(idle.Hits>=4,$"standing still is safe: the copy with {arm.Id}, {idle.Hits}");
        });
        // Sir Veyron keeps what he knows to himself.
        if(only=="" || only=="Veyron"){
        var own=Visit.Trialled("armory/7","sword");
        Play("armory/7",new(.1f),40,false,1,own);
        Require(own.Progress.Habits.All(h=>h==0) && own.Progress.VeyronKnows.Any(h=>h!=0),"Sir Veyron tells the others");
        }
        // The lantern breaks every mark. Each fight goes on after it, whatever the boss was doing.
        foreach(var (area,name) in Rooms){
            System.Threading.Tasks.Parallel.For(0,60,late=>{
                var v=Ready(area);
                v.Progress.Taken.Add("grove:Ember Lantern");
                var bout=(Bout)v.Challenge;
                int moves=0,quiet=0,wait=0;
                for(int k=0;k<60*30;k++){
                    v.Hero.ChangeHealth(9);
                    // A flare a little later in each run, after a mark appears.
                    bool flare=bout.Blows.Exists(b=>!b.Landed) && ++wait%60==late && v.Challenge.Prompt=="Ember Lantern";
                    if(flare)v.Challenge.Use();
                    v.Step(Frame,default,false);
                    quiet=bout.Moves==moves?quiet+1:0;moves=bout.Moves;
                    Require(quiet<60*14,$"{name} stops after the lantern, in {bout.Scene.Name}");
                }
            });
        }
        // The Hush: a boss that cannot see the traveller begins nothing. The Cut Name: it does not use the move that it lost.
        foreach(var (area,name) in Rooms){
            System.Threading.Tasks.Parallel.For(0,8,late=>{
                var v=Ready(area);
                var bout=(Bout)v.Challenge;
                var me=bout.Body;
                for(int k=0;k<60*(4+late);k++){v.Hero.ChangeHealth(9);v.Step(Frame,default,false);}
                v.Hero.Gifts.Pose(Gift.Hush,bout.Fight);
                int moves=bout.Moves;
                for(int k=0;k<60*4 && bout.Fight.Unseen;k++){v.Hero.Gifts.Carried=Gift.Hush;v.Step(Frame,default,false);if(bout.Fight.Unseen)Require(bout.Moves==moves,name+" attacks somebody it cannot see");}
                v.Hero.Gifts.Carried=Gift.None;
                for(int k=0;k<60*20;k++){
                    v.Hero.ChangeHealth(9);
                    if(k%600==0 && me.LastAttack!=""){me.Cut=me.LastAttack;me.CutTime=9;me.LastAttack="";moves=bout.Moves;}
                    if(k%600==590)Require(bout.Moves>moves,$"{name} has nothing left without {me.Cut}");
                    v.Step(Frame,default,false);
                    Require(me.CutTime<=0 || me.LastAttack!=me.Cut,name+" uses a move without a name");
                }
            });
        }
        // Eirik holds the blade still. A strike at it is answered, and it does him no harm.
        if(only=="" || only.Contains("Eirik")){
            var v=Ready("glacier/2");
            // His net seldom holds the blade up before someone who stands still. This is about the blade, so here he picks at random.
            v.Practice=new(null,true,true);v.EnterHall();
            var man=(CommanderEirik)v.Challenge;
            man.Begin();man.Body.Life=man.FullLife/2;
            bool wary=false;
            for(int k=0;k<60*120 && !man.Countered;k++){
                v.Hero.ChangeHealth(9);
                var d=man.At-v.Hero.Feet;
                bool still=man.State==CommanderEirik.Do.Guard;
                float life=man.Life;
                v.Step(Frame,still && d.Length()>24?Vector2.Normalize(d):default,false,attack:still && d.Length()<32 && v.Hero.SwingTime<=0,aim:d);
                if(still){wary=true;Require(man.Life==life,"the still blade does not protect Eirik");}
            }
            Require(wary && man.Countered && man.State==CommanderEirik.Do.Counter,"Eirik does not answer a strike at his blade");
            // The one who is gone cannot be hurt, and the traveller is only in the way.
            v=Visit.Trialled("glacier/2","sword");man=(CommanderEirik)v.Challenge;
            for(int k=0;k<300;k++)v.Step(Frame,default,false);
            Require(man.State==CommanderEirik.Do.Ice && man.Prompt=="","Eirik thaws without a light");
        }
        // The last thread counts also while Astraea stands on the ground.
        if(only=="" || only=="Astraea"){
            var v=Visit.Trialled("crystalabyss/5","sword");
            var she=(Astraea)v.Challenge;
            she.Threads[0].Left=she.Threads[1].Left=0;she.Threads[2].Left=1;
            var peg=she.Threads[2].Peg;
            bool down=false;
            for(int k=0;k<60*90 && !down;k++){
                v.Hero.ChangeHealth(9);
                bool land=she.State==Astraea.Do.Land;
                // Wait beside the thread, and strike only while she is down there.
                var d=peg-v.Hero.Feet;
                v.Step(Frame,d.Length()>24?Vector2.Normalize(d):default,false,attack:land && d.Length()<34 && v.Hero.SwingTime<=0,aim:d);
                down=she.State==Astraea.Do.Down;
                Require(!down || she.CutNow>=3,"Astraea falls without a cut");
            }
            Require(down,"the last thread is lost while Astraea stands on the ground");
        }
        // A quick win over Silas still closes both holes in the deck.
        if(only=="" || only=="Silas Blackwake"){
            var v=Visit.Trialled("blackwake/5","sword");
            var man=(SilasBlackwake)v.Challenge;
            v.Step(Frame,default,false);
            man.Body.Life=0;
            v.Step(Frame,default,false);
            Require(SilasBlackwake.Holes.All(h=>man.Blocks.Contains(h)),"a hole in the deck that one can walk over");
        }
        if(only!="")return;
        // The king acts on what he shouts.
        int west=0,east=0;
        for(int i=0;i<30;i++){
            var v=Visit.Trialled("burrow/6","sword");
            v.Progress.Habits[Habit.StepSide]=-.9f;
            var king=(RatKing)v.Challenge;
            for(int k=0;k<i*5;k++)v.Step(Frame,Vector2.UnitY*(k%20<10?1:-1),false);
            int moves=king.Moves;
            for(int k=0;k<60*20;k++){
                v.Hero.ChangeHealth(9);v.Step(Frame,default,false);
                if(king.Moves==moves)continue;
                moves=king.Moves;if(king.Lead<0)west++;else if(king.Lead>0)east++;
            }
        }
        Require(west>east*3,$"the king does not use a habit: {west} west, {east} east");
        Console.WriteLine($"PASS the Rat King uses a habit ({west} west, {east} east), and Sir Veyron tells nobody");
    }
}
