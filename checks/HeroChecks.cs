using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Training;

/// <summary>The training ground of the player agent: fair, repeatable, and blind to what a player cannot see.</summary>
static class HeroChecks
{
    static void Require(bool ok,string what){if(!ok)throw new Exception("Hero check: "+what);}
    static HeroBatch Batch(int count,int seed,string[] bosses=null,string[] weapons=null,int cores=0,float seconds=240,bool late=false,float discount=1,int potions=1)
        =>new(count,seed,bosses ?? Array.Empty<string>(),weapons ?? Array.Empty<string>(),4,seconds,potions,late,discount,cores);
    static void Press(HeroBatch batch,Random dice){for(int i=0;i<batch.Actions.Length;i+=2)(batch.Actions[i],batch.Actions[i+1])=(dice.Next(HeroPad.Moves),dice.Next(HeroPad.Deeds));}

    /// <summary>Fights of a script or of random presses: how each boss went.</summary>
    internal static (int Won,int Fell,int Late,float Seconds)[] Play(int each,bool script,float limit=240)
    {
        var names=HeroBatch.BossNames();
        return names.AsParallel().AsOrdered().Select(name=>{
            var batch=Batch(each,7,new[]{name},null,1,limit);
            var dice=new Random(3);
            var done=new bool[each];int won=0,fell=0,late=0;float seconds=0;
            var clock=new int[each];
            while(done.Contains(false)){
                if(script){batch.Script();batch.Scripted.CopyTo(batch.Actions,0);}else Press(batch,dice);
                batch.Step();
                for(int i=0;i<each;i++){
                    if(done[i])continue;
                    clock[i]++;
                    if(batch.Ends[i]==0)continue;
                    done[i]=true;seconds+=clock[i]*4/60f/each;
                    switch((HeroFight.End)batch.Ends[i]){case HeroFight.End.Won:won++;break;case HeroFight.End.Fell:fell++;break;default:late++;break;}
                }
            }
            return (won,fell,late,seconds);
        }).ToArray();
    }
    internal static void Run()
    {
        var names=HeroBatch.BossNames();
        Require(names.Distinct().Count()==names.Length && new[]{"Aldren","Old Hollow","Varkun","Nerath","Azhar","Ylvara","Caelan","Auren","The thing below","Mudbell"}.Concat(BoutChecks.Rooms.Select(r=>r.Name)).All(names.Contains),
            "every boss is there: "+string.Join(", ",names));
        Require(HeroSight.Names().Length==HeroSight.Size,"a name for each number");
        Repeats();Pays();Blind();Marked();Maps();
        // The careful script wins every fight with the buttons that the agent has, and random presses do not.
        var good=Play(8,true);
        string all=string.Join(", ",names.Zip(good,(n,r)=>$"{n} {r.Won}"));
        for(int i=0;i<names.Length;i++)Require(good[i].Won>=6,$"the script cannot win with these buttons: {all}");
        var wild=Play(8,false,90);
        // Some champions are so weak that a wanderer beats them. No guardian may be.
        int great=HeroBatch.Bosses().Count(f=>f.Group==PracticeRoom.Guardians);
        Require(wild.Take(great).Sum(r=>r.Won)<=great && wild.Sum(r=>r.Won)<good.Sum(r=>r.Won)/2,"random presses win: "+string.Join(", ",names.Zip(wild,(n,r)=>$"{n} {r.Won}")));
        Console.WriteLine($"PASS hero agent: {names.Length} bosses, {HeroSight.Size} numbers, script {good.Sum(r=>r.Won)}/{8*names.Length}, random {wild.Sum(r=>r.Won)}/{8*names.Length}");
    }
    /// <summary>The same seed and presses give the same numbers on one core and on many.</summary>
    static void Repeats()
    {
        ulong Trace(int seed,int cores,string only=null)
        {
            var batch=Batch(28,seed,only==null?null:new[]{only},HeroSight.Weapons,cores,20,true);
            var dice=new Random(5);
            ulong sum=14695981039346656037;
            void Mix(ReadOnlySpan<float> numbers){foreach(float x in numbers){if(!float.IsFinite(x) || Math.Abs(x)>4)throw new Exception("Hero check: a number out of bounds: "+x);sum=(sum^BitConverter.SingleToUInt32Bits(x))*1099511628211;}}
            for(int n=0;n<250;n++){Press(batch,dice);batch.Step();Mix(batch.Seen);Mix(batch.Rewards);}
            return sum;
        }
        ulong one=Trace(1,1);
        Require(one==Trace(1,1) && one==Trace(1,0),"the same seed gives the same fights");
        Require(one!=Trace(2,1),"another seed gives other fights");
        // Presses that hit the small ones of Mudbell, so that they leave coins and hearts.
        for(int seed=1;seed<7;seed++)Require(Trace(seed,0,"Mudbell")==Trace(seed,0,"Mudbell"),"the same seed gives the same coins and hearts");
    }
    /// <summary>Over a whole fight the rewards add up to the result and the worth of the start.</summary>
    static void Pays()
    {
        var batch=Batch(names.Length*2,11,null,null,0,240);
        var sums=new float[names.Length*2];
        var start=Enumerable.Range(0,sums.Length).Select(i=>Worth(batch.Fight(i))).ToArray();
        var seen=new bool[4];
        var dice=new Random(4);
        for(int n=0;n<1600;n++){
            batch.Script();
            for(int i=0;i<sums.Length;i++)if(i<names.Length){batch.Actions[i*2]=batch.Scripted[i*2];batch.Actions[i*2+1]=batch.Scripted[i*2+1];}else{batch.Actions[i*2]=dice.Next(9);batch.Actions[i*2+1]=dice.Next(6);}
            batch.Step();
            for(int i=0;i<sums.Length;i++){
                sums[i]+=batch.Rewards[i];
                int end=batch.Ends[i];
                if(end==0)continue;
                seen[end]=true;
                if(end!=(int)HeroFight.End.Late)Require(Math.Abs(sums[i]+start[i]-(end==1?1:-1))<.001f,$"a fight pays its result: {sums[i]} from {start[i]}, end {end}");
                sums[i]=0;start[i]=Worth(batch.Fight(i));
            }
        }
        Require(seen[1] && seen[2],"some fights are won and some are lost");
        // A fight that is cut off keeps its worth.
        var brief=Batch(1,1,new[]{"Aldren"},null,1,.2f);
        for(int n=0;n<9 && brief.Ends[0]==0;n++)brief.Step();
        Require(brief.Ends[0]==(int)HeroFight.End.Late && Math.Abs(brief.Rewards[0])<.9f,"a cut is not a fall");
    }
    static readonly string[] names=HeroBatch.BossNames();
    static float Worth(HeroFight f)=>.5f*(f.Game.Hero.Hearts/f.Game.Hero.MaxHearts-f.Left);
    /// <summary>What a foe has learned, its dice and the deaths of the player change nothing that the agent sees.</summary>
    static void Blind()
    {
        var a=new float[HeroSight.Size];var b=new float[HeroSight.Size];
        for(int i=0;i<names.Length;i++){
            var batch=Batch(1,i,new[]{names[i]},null,1);
            var dice=new Random(i);
            for(int n=0;n<90;n++){Press(batch,dice);batch.Step();}
            var fight=batch.Fight(0);
            HeroSight.See(fight,a);
            var p=fight.Game.Progress;
            p.Deaths+=77;
            for(int h=0;h<p.Habits.Length;h++)p.Habits[h]=.9f;
            foreach(var grudge in p.Grudges.Values.Concat(p.Rivals.Values))Array.Fill(grudge.Counts,9);
            HeroSight.See(fight,b);
            Require(a.AsSpan().SequenceEqual(b),"the agent sees the mind of "+names[i]);
        }
    }
    /// <summary>A blow of a boss only lands on ground that the agent saw as marked.</summary>
    static void Marked()
    {
        var all=names.AsParallel().AsOrdered().Select(name=>{
            var batch=Batch(8,21,new[]{name},null,1,240,true);
            var dice=new Random(9);
            int hits=0,bare=0,c=HeroSight.Side/2;
            int Fact(string fact)=>Array.IndexOf(HeroSight.Hero,fact);
            var signs=new[]{Fact("in_danger"),Fact("stand_still"),Fact("shot")};
            for(int n=0;n<900;n++){
                var was=batch.Seen.ToArray();
                var hearts=Enumerable.Range(0,8).Select(i=>batch.Fight(i).Game.Hero.Hearts).ToArray();
                if(n%4==0)Press(batch,dice);
                for(int i=0;i<8;i++)batch.Actions[i*2+1]=0;
                batch.Step();
                for(int i=0;i<8;i++){
                    // The blow that ends a fight counts too.
                    if(batch.Ends[i]==0?batch.Fight(i).Game.Hero.Hearts>=hearts[i]-.01f:batch.Ends[i]!=(int)HeroFight.End.Fell)continue;
                    hits++;
                    var row=was.AsSpan(i*HeroSight.Size,HeroSight.Size);
                    bool near=false;
                    foreach(int sign in signs)near|=row[sign]>0;
                    // A step can carry the traveller into the mark within one decision.
                    for(int y=-1;y<=1;y++)for(int x=-1;x<=1;x++)near|=row[HeroSight.Facts+(c+y)*HeroSight.Side+c+x]>0;
                    if(!near)bare++;
                }
            }
            return (Name:name,Hits:hits,Bare:bare);
        }).ToArray();
        string table=string.Join(", ",all.Select(r=>$"{r.Name} {r.Bare}/{r.Hits}"));
        Require(all.All(r=>r.Hits>3),"nothing hits a wanderer: "+table);
        Require(all.All(r=>r.Bare<=r.Hits*.1f),"blows without a mark: "+table);
    }
    /// <summary>The two maps skip what cannot matter. They must be the same as when every mark and the floor are asked for every cell.</summary>
    static void Maps()
    {
        static void Same(ReadOnlySpan<float> fast,ReadOnlySpan<float> plain,string what)
        {
            for(int i=0;i<fast.Length;i++)if(fast[i]!=plain[i])throw new Exception($"Hero check: {what} differ in row {i/HeroSight.Side}, cell {i%HeroSight.Side}: {fast[i]} and not {plain[i]}");
        }
        static void Plain(List<HeroMark> marks,Encounter battle,Vector2 feet,Span<float> blow,Span<float> wall)
        {
            blow.Clear();wall.Clear();
            for(int i=0;i<HeroSight.Cells;i++){
                var p=feet+new Vector2(i%HeroSight.Side-HeroSight.Side/2,i/HeroSight.Side-HeroSight.Side/2)*HeroSight.Cell;
                if(battle!=null && Vector2.DistanceSquared(battle.Constrain(p),p)>.25f){wall[i]=1;continue;}
                float least=float.MaxValue;
                foreach(var m in marks)if(m.In<least && m.Covers(p))least=m.In;
                if(least<float.MaxValue)blow[i]=HeroSight.Soon(least);
            }
        }
        var met=new System.Collections.Concurrent.ConcurrentDictionary<(string,int),bool>();
        names.AsParallel().ForAll(name=>{
            var batch=Batch(6,31,new[]{name},HeroSight.Weapons,1,60,true);
            var dice=new Random(7);
            var marks=new List<HeroMark>();
            float[] seen=new float[HeroSight.Size],blow=new float[HeroSight.Cells],wall=new float[HeroSight.Cells];
            for(int n=0;n<240;n++){
                if(n%3==0)Press(batch,dice);
                // Half of the travellers play well, because some blows come only late or from close by.
                batch.Script();
                for(int i=1;i<6;i+=2){batch.Actions[i*2]=batch.Scripted[i*2];batch.Actions[i*2+1]=batch.Scripted[i*2+1];}
                batch.Step();
                for(int i=n%3;i<6;i+=3){
                    var v=batch.Fight(i).Game;
                    // The edges and corners of the room too, where the traveller seldom stands.
                    var feet=n%2==0?v.Hero.Feet:new Vector2(dice.Next(-20,500)+dice.NextSingle(),dice.Next(5,285)+dice.NextSingle());
                    if(v.Boss is {} boss)foreach(var t in ThreatReader.Now(boss))met[(name,t.Kind)]=true;
                    HeroSight.Marks(v,marks);
                    Plain(marks,v.Hero.Fight,feet,blow,wall);
                    Array.Clear(seen);
                    HeroSight.Maps(v,marks,feet,seen.AsSpan(HeroSight.Facts));
                    Same(seen.AsSpan(HeroSight.Facts,HeroSight.Cells),blow,"the blows of "+name);
                    Same(seen.AsSpan(HeroSight.Facts+HeroSight.Cells),wall,"the walls of "+name);
                }
            }
        });
        // The maps know the size of each of these shapes, so a kind that never came up was never compared.
        foreach(var (name,kinds) in new[]{("Aldren",3),("Old Hollow",4),("Varkun",5),("Nerath",5),("Azhar",5),("Ylvara",4)})
            for(int kind=0;kind<kinds;kind++)Require(met.ContainsKey((name,kind)),$"the maps never saw blow {kind} of {name}");
        // Every shape of a blow, also those that no boss uses today.
        var some=new Random(12);
        float Any(float low,float high)=>low+some.NextSingle()*(high-low);
        float[] fast=new float[HeroSight.Cells],slow=new float[HeroSight.Cells],none=new float[HeroSight.Cells];
        for(int n=0;n<6000;n++){
            var marks=new List<HeroMark>();
            for(int i=n%3;i>=0;i--){
                Vector2 at=new(Any(-60,540),Any(-40,320)),to=n%7==0?at:new(Any(-60,540),Any(-40,320));
                marks.Add(some.Next(4)==0?new(at,to-at,Any(5,60),Any(-1,3)):new(new Danger{Shape=(Danger.Form)some.Next(3),At=at,To=to,Size=Any(1,140),Hollow=some.Next(3)==0?Any(1,60):0,Angle=Any(-7,7),Half=Any(.05f,3.3f),Left=Any(-1,3)}));
            }
            var feet=new Vector2(Any(0,480),Any(20,270));
            Plain(marks,null,feet,slow,none);
            Array.Clear(fast);
            HeroGround.Blows(System.Runtime.InteropServices.CollectionsMarshal.AsSpan(marks),feet,fast);
            Same(fast,slow,"the shapes of a blow");
        }
    }
}
