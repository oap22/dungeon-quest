using System;
using System.Linq;
using System.Numerics;

/// <summary>The bosses of the hidden dungeons that have a fight of their own.</summary>
static class BoutChecks
{
    const float Frame=1f/60;
    static void Require(bool ok,string what){if(!ok)throw new Exception("Boss check: "+what);}
    internal static readonly (string Area,string Name)[] Rooms={("burrow/6","Rat King"),("armory/7","Sir Veyron"),("thorncourt/5","Rosethorn"),("crucible/5","Iron Colossus"),("blackwake/5","Silas Blackwake"),("crystalabyss/5","Astraea"),("khepra/5","Khepra")};
    static string Tally(string name,System.Collections.Generic.IEnumerable<(bool Won,float Time,int Hits)> all)
    {
        var list=all.ToArray();
        return $"{name}: {list.Count(r=>r.Won)}/{list.Length} won, {list.Average(r=>r.Time):F0} s, {list.Average(r=>r.Hits):F1} hits taken";
    }
    /// <summary>One fight. Without health limits it counts the blows that land.</summary>
    static (bool Won,float Time,int Hits) Play(string area,BoutPlayer player,float seconds,bool strikes,int seed,Visit v=null)
    {
        v??=Visit.Trialled(area,"sword");
        for(int i=0;i<seed*7;i++)v.Step(Frame,new Vector2(seed%2==0?1:-1,seed%3-1),false);
        var bout=(Bout)v.Challenge;
        int hits=0;
        for(int i=0;i<seconds*60;i++){
            var (move,aim,attack)=player.Play(v,Frame);
            v.Hero.ChangeHealth(9);
            float before=v.Hero.Hearts;
            v.Step(Frame,move,false,attack:attack && strikes,aim:aim);
            if(v.Hero.Hearts<before)hits++;
            Require(Visit.FloorPoint(bout.At)==bout.At,"boss outside the room in "+area);
            if(bout.Beaten)return (true,i*Frame,hits);
        }
        return (false,seconds,hits);
    }
    /// <param name="only">A part of one boss name, to check only that fight while it is being made.</param>
    internal static void Run(string only="")
    {
        var Rooms=BoutChecks.Rooms.Where(r=>r.Name.Contains(only)).ToArray();
        foreach(var (area,name) in Rooms){
            // A player with quick eyes who only steps away is never hit: each blow can be avoided.
            var calm=Enumerable.Range(0,6).AsParallel().Select(i=>Play(area,new(.1f),40,false,i)).ToArray();
            Require(calm.All(r=>r.Hits==0),$"a dodged blow hurts: {name}, {string.Join(' ',calm.Select(r=>r.Hits))}");
            var good=Enumerable.Range(0,8).AsParallel().Select(i=>Play(area,new(.26f),240,true,i)).ToArray();
            Require(good.All(r=>r.Won),"no way to win: "+Tally(name,good));
            var idle=Enumerable.Range(0,4).AsParallel().Select(i=>Play(area,new(9),60,false,i)).ToArray();
            Require(idle.All(r=>r.Hits>=4),"standing still is safe: "+Tally(name,idle));
            // What it learns belongs to the save and loads again.
            var v=Visit.Trialled(area,"sword");
            Play(area,new(.26f),30,false,1,v);
            Require(v.Progress.Rivals.TryGetValue(name,out var lessons) && lessons.Lessons.Values.Sum()>3,"no lessons for "+name);
            Cunning.Validate(v.Progress);
            Console.WriteLine($"PASS {Tally(name,good)}; standing still takes {idle.Average(r=>r.Hits):F0} hits a minute");
        }
        // Sir Veyron keeps what he knows to himself.
        if(only=="" || only=="Veyron"){
        var own=Visit.Trialled("armory/7","sword");
        Play("armory/7",new(.1f),40,false,1,own);
        Require(own.Progress.Habits.All(h=>h==0) && own.Progress.VeyronKnows.Any(h=>h!=0),"Sir Veyron tells the others");
        }
        // The lantern breaks every mark. Each fight goes on after it, whatever the boss was doing.
        foreach(var (area,name) in Rooms){
            System.Threading.Tasks.Parallel.For(0,60,late=>{
                var v=Visit.Trialled(area,"sword");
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
                var v=Visit.Trialled(area,"sword");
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
