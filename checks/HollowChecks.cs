using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text.Json.Nodes;

/// <summary>Old Hollow must be hard for a careless traveller and fair to a careful one.</summary>
static class HollowChecks
{
    static readonly bool talk=Environment.GetEnvironmentVariable("QUEST_WHY")!=null;
    static void Require(bool ok,string message){if(!ok)throw new Exception("Old Hollow check: "+message);}
    internal static Visit Crown(string weapon,bool late)
    {
        var save=BlessingChecks.Crown();
        bool rusty=weapon=="rusty-sword";
        save["Items"][20]=rusty?weapon:"sword";
        if(!rusty){
            save["Items"][21]="shield";
            save["Progress"]["Traded"]=true;
        }
        var v=Visit.Resume(save.ToJsonString());
        if(late){v.Progress.Victories=new[]{"Aldren","Varkun"};v.EnterHall();}
        // Other weapons are found in other places, so they go straight into the hand.
        if(!rusty && weapon!="sword"){v.Gear.Slots[20]=weapon;if(Inventory.TwoHanded(weapon))v.Gear.Slots[21]=null;}
        BossFair.Fill(v);
        return v;
    }
    /// <summary>The save that Playtest.command starts from: a sword, a shield and one potion at the door of the hall.</summary>
    internal static void WriteStart(string file)
    {
        var state=JsonNode.Parse(Crown("sword",false).Save());
        // The potion was bought with one of the three coins.
        state["Coins"]=2;state["Potion"]=true;
        state["Items"][Array.FindIndex(state["Items"].AsArray().ToArray(),item=>item==null)]="potion";
        string save=state.ToJsonString();
        Visit.Resume(save);
        System.IO.File.WriteAllText(file,save);
    }
    static readonly string[] attacks={"Loops","Sweep","Splinters","Copy","Thread"};
    /// <summary>The follow-up is the drawn thread. The first blow is the loop that came up last, or the one that hit. One blow cuts the stitch, and this ends the opening.
    /// The copy strikes again after a second, so the shortest warning is short. Pulls asks for the longer one of the thread.</summary>
    internal static readonly BossSuite Suite=new(new("Old Hollow",Crown,attacks,.8f){Tell=t=>((HollowTrial)t).Now.ToString()},"old-hollow",
        t=>t is HollowTrial {Drawn:{} line}?new(line,true,line.Up):t is HollowTrial {Risen:{} loop}?new(loop,false,true):null){
        Go=HollowTrial.Plan.First(HollowTrial.HeadDraw)+1,Stop=HollowTrial.Plan.First(HollowTrial.HeadDraw),Life=t=>-((HollowTrial)t).Cuts};
    static (float Seconds,float Lost,int Part) Fight(Visit v,Func<Visit,HollowTrial,Pad> player,int part=1,float limit=240)
    {
        var t=(HollowTrial)v.Challenge;
        t.Skip(part);
        float lost=0;int deepest=0;
        // When was each piece of ground first marked, and has it been marked ever since?
        var marked=new Dictionary<object,float>();
        for(int i=0;i<60*limit;i++){
            float now=i/60f,before=v.Hero.Hearts;
            var threats=t.Threats().ToArray();
            foreach(var one in threats)marked.TryAdd(one.Key,now);
            var pad=player(v,t);
            v.Step(1f/60,pad.Move,false,attack:pad.Attack,guard:pad.Guard,aim:pad.Aim);
            if(v.Hero.Hearts<before-.01f){
                lost+=before-v.Hero.Hearts;
                if(talk)Console.WriteLine($"  {now:F1}s -{before-v.Hero.Hearts:F1} at {v.Feet}, {t.Now} part {t.Part}, copy {t.Copy?.Body.Feet}");
                // Whatever hurt was drawn on the floor, for the full warning, under the feet.
                float least=t.Now==HollowTrial.Turn.Duel?.8f:1.2f;
                Require(threats.Any(one=>one.In<.1f && one.Covers(v.Feet) || one.In<.1f && one.Covers(v.Feet-v.Hero.Fight.Push*.05f)),"a blow from ground that was not marked at "+v.Feet+" during "+t.Now);
                Require(threats.Any(one=>one.In<.1f && now-marked[one.Key]>=least),"a blow without a full warning during "+t.Now);
            }
            Require(threats.Count(one=>one.In<.12f && one.Covers(v.Feet))<2,"two blows at the same moment");
            v.Hero.ChangeHealth(9);
            deepest=Math.Max(deepest,t.Part);
            if(!t.Alive)return (now,lost,deepest);
        }
        return (limit,lost,deepest);
    }
    /// <summary>However clever the net is, a careful traveller must be able to answer it, on marked ground only.</summary>
    internal static void Fair(string name,Brain brain)
    {
        foreach(bool late in new[]{false,true}){
            float total=0;
            const int fights=4;
            // The same traveller comes back, so the net and the lessons know it better each time.
            Visit before=null;
            var mind=brain.Fresh();
            for(int n=0;n<fights;n++){
                var v=Crown("sword",late);
                if(before!=null)(v.Progress.Grudges,v.Progress.Habits)=(before.Progress.Grudges,before.Progress.Habits);
                v.Progress.Deaths=n;v.EnterHall();v.Hero.ChangeHealth(9);
                ((HollowTrial)v.Challenge).Mind.Brain=mind;
                var (seconds,lost,part)=Fight(v,(w,t)=>Footwork.Careful(w,t));
                Require(part==3 && seconds<240,$"a careful traveller does not finish against {name}");
                total+=lost;before=v;
            }
            Require(total/fights<1.5f,$"a careful traveller loses {total/fights:F1} hearts to {name}, late {late}");
        }
        // Without blessings, because The Hush hides a traveller who stands still. Three times: always still, and after four fights in motion, early and late.
        int limit=Visit.CarryLimit;
        Visit.CarryLimit=0;
        try{
            for(int way=0;way<3;way++){
                Visit before=null;
                var mind=brain.Fresh();
                for(int n=0;n<5;n++){
                    var v=Crown("sword",way==2);
                    if(before!=null)(v.Progress.Grudges,v.Progress.Habits)=(before.Progress.Grudges,before.Progress.Habits);
                    v.Progress.Deaths=n;v.EnterHall();v.Hero.ChangeHealth(9);
                    ((HollowTrial)v.Challenge).Mind.Brain=mind;
                    before=v;
                    if(way>0 && n<4){Fight(v,(w,t)=>Footwork.Careful(w,t));continue;}
                    float still=Fight(v,(_,_)=>default,1,60).Lost;
                    Require(still>=5,$"standing still costs only {still:F1} against {name}, in fight {n+1} after "+(way>0?"moving":"standing still"));
                }
            }
        }finally{Visit.CarryLimit=limit;}
    }
    /// <summary>What the tree learns goes into the save, stops at the cap, and cannot be forged.</summary>
    static void Remembers()
    {
        const string name="Old Hollow";
        var v=Crown("sword",false);
        var mind=((HollowTrial)v.Challenge).Mind;
        for(int i=0;i<Grudge.LessonsPerSection*2;i++)mind.Result(mind.Choose(HollowTrial.HeadLoop),i%2);
        var grudge=v.Progress.Grudges[name];
        Require(grudge.Lessons[v.Current.Chapter]==Grudge.LessonsPerSection,"the cap on lessons");
        var shifts=Enumerable.Range(0,HollowTrial.Plan.Cells).Select(grudge.Shift).ToArray();
        Require(shifts.Any(s=>s!=0) && shifts.All(s=>Math.Abs(s)<=Grudge.ReachPerSection),"the cap on reach");
        var full=(float[])grudge.Surprise.Clone();
        mind.Result(mind.Choose(HollowTrial.HeadLoop),0);
        Require(grudge.Surprise.SequenceEqual(full),"a full chapter teaches nothing more");
        string save=v.Save();
        var again=Visit.Resume(save);
        Require(again.Progress.Grudges[name].Surprise.SequenceEqual(grudge.Surprise) && again.Progress.Habits.SequenceEqual(v.Progress.Habits),"memory survives a save");
        var old=JsonNode.Parse(save).AsObject();
        old["Progress"].AsObject().Remove("Grudges");old["Progress"].AsObject().Remove("Habits");
        Visit.Resume(old.ToJsonString());
        old=JsonNode.Parse(save).AsObject();
        old["Progress"]["Habits"]=new JsonArray(v.Progress.Habits.Take(8).Select(h=>(JsonNode)h).ToArray());
        Require(Visit.Resume(old.ToJsonString()).Progress.Habits is {Length:Habit.Count} grown && grown.Take(8).SequenceEqual(v.Progress.Habits.Take(8)) && grown.Skip(8).All(h=>h==0),"an older save keeps its habits");
        // A save from the time of the Everroot still loads, and that memory is gone.
        old=JsonNode.Parse(save).AsObject();
        old["Progress"]["Grudges"]["Everroot"]=JsonNode.Parse("{\"Counts\":[1],\"Surprise\":[1],\"Lessons\":{\"2\":1}}");
        Require(!Visit.Resume(old.ToJsonString()).Progress.Grudges.ContainsKey("Everroot"),"the Everroot is forgotten");
        // A net with a memory of its own keeps it too, and a chapter that is full adds nothing.
        MindPlan plan=HollowTrial.Plan;
        var usual=plan.Standard;
        plan.Standard=new Counter(plan.Outputs);
        try{
            v=Crown("sword",false);
            mind=((HollowTrial)v.Challenge).Mind;
            for(int i=0;i<Grudge.LessonsPerSection+30;i++)mind.Result(mind.Choose(HollowTrial.HeadLoop),0);
            again=Visit.Resume(v.Save());
            Require(again.Progress.Recalled[name][0]==Grudge.LessonsPerSection,"a net's own memory is saved, up to the cap");
            again.EnterHall();
            Require(((HollowTrial)again.Challenge).Mind.Brain.Remember()[0]==Grudge.LessonsPerSection,"a net finds its memory again");
            // Attention starts with an empty memory that grows, so its length changes from fight to fight.
            var shape=NetSchool.Plans(plan).First(p=>p.Kind=="attention").Shape;
            var past=Design.Make("attention",plan.Inputs,plan.Outputs,shape);
            plan.Standard=new NetBrain(past,NetSchool.Start("test",past,1));
            v=Crown("sword",false);
            mind=((HollowTrial)v.Challenge).Mind;
            for(int i=0;i<3;i++)mind.Result(mind.Choose(HollowTrial.HeadLoop),1);
            again=Visit.Resume(v.Save());
            again.EnterHall();
            Require(((HollowTrial)again.Challenge).Mind.Brain.Remember() is {Length:>0} grew && grew.SequenceEqual(mind.Brain.Remember()),"a memory that grows is found again");
        }finally{plan.Standard=usual;}
        foreach(string forged in new[]{"Surprise","Counts","Habits","Lessons"}){
            var bad=JsonNode.Parse(save);
            if(forged=="Surprise")bad["Progress"]["Grudges"][name]["Surprise"][0]=999;
            if(forged=="Counts")bad["Progress"]["Grudges"][name]["Counts"][0]=99;
            if(forged=="Habits")bad["Progress"]["Habits"][0]=9;
            if(forged=="Lessons")bad["Progress"]["Grudges"][name]["Lessons"]["2"]=9999;
            bool refused=false;
            try{Visit.Resume(bad.ToJsonString());}catch(System.IO.InvalidDataException){refused=true;}
            Require(refused,"a save with forged "+forged+" is refused");
        }
    }
    /// <summary>The copy does the last three blows in their order, and leaves a second between them.</summary>
    static void Copies()
    {
        var gear=new Inventory();
        var book=new BlowBook();
        Require(book.Last(gear).Length==3 && book.Last(gear).All(d=>d.Weapon=="sword" && !d.Special),"plain swings before the first blow");
        Vector2 Free(Vector2 p)=>p;
        var three=new[]{new OwnBlow("sword",false,3),new OwnBlow("axe",false,.3f),new OwnBlow("sword",false,1.5f)};
        foreach(int mistakes in new[]{0,1,2}){
            var copy=new WoodenCopy(new Foe(),gear,Free,new(200,150),3,mistakes);
            copy.Begin(three);
            var blows=new List<(float At,string Weapon)>();
            float time=0;
            for(int i=0;i<60*12 && (copy.Busy || blows.Count==0);i++){time+=1/60f;copy.Step(new(260,150),1/60f,_=>blows.Add((time,copy.Gear.Item(20))));}
            Require(blows.Select(b=>b.Weapon).SequenceEqual(new[]{"sword","axe","sword"}),"the weapons in their order");
            Require(blows[0].At>=WoodenCopy.FirstWarning-.05f && blows[1].At-blows[0].At is >.95f and <1.1f && blows[2].At-blows[1].At is >1.4f and <1.6f,"the pauses");
        }
        foreach(var weapon in WeaponCombat.All)foreach(bool special in new[]{false,true}){
            var copy=new WoodenCopy(new Foe(),gear,Free,new(200,150),3,0);
            copy.Begin(Enumerable.Repeat(new OwnBlow(weapon.Id,special,.3f),3).ToArray());
            int blows=0;
            for(int i=0;i<60*12 && copy.Busy;i++)copy.Step(new(260,150),1/60f,_=>blows++);
            Require(blows==3,"three blows with "+weapon.Id);
        }
    }
    /// <summary>A net that only counts its attacks, to check that a memory survives.</summary>
    sealed class Counter(int outputs):Brain
    {
        float count;
        internal override float[] Guess(float[] seen,bool[] allowed)=>new float[outputs];
        internal override void Ended(Outcome end)=>count++;
        internal override Brain Fresh()=>new Counter(outputs);
        internal override float[] Remember()=>new[]{count};
        internal override void Recall(float[] memory)=>count=memory[0];
    }
    /// <summary>A forbidden attack never begins, and the fight goes on without it.</summary>
    static void Forbidden()
    {
        foreach(string name in attacks)foreach(int part in new[]{1,2,3}){
            var v=Crown("sword",false);
            var t=(HollowTrial)v.Challenge;
            t.Skip(part);
            var tree=v.Hero.Fight.Foes[0];
            var used=new HashSet<string>();
            for(int i=0;i<60*50 && t.Alive;i++){
                (tree.Cut,tree.CutTime)=(name,9);
                tree.LastAttack=null;
                var pad=Footwork.Careful(v,t);
                v.Step(1f/60,pad.Move,false,guard:pad.Guard,aim:pad.Aim);
                v.Hero.ChangeHealth(9);
                if(tree.LastAttack!=null)used.Add(tree.LastAttack);
            }
            Require(!used.Contains(name) && used.Count>0,$"{name} is forbidden in part {part}, but it does "+string.Join(", ",used));
        }
    }
    /// <summary>Always gives one answer to one question, and finds all others equally good.</summary>
    sealed class Bent(int output):Brain
    {
        internal override float[] Guess(float[] seen,bool[] allowed){var guess=new float[allowed.Length];guess[output]=9;return guess;}
    }
    /// <summary>After a run of loops that all missed, the thread may be drawn once: along the step, with a full warning, on ground that stands still in time. Then the last stitch can be cut.</summary>
    static void Pulls()
    {
        int first=HollowTrial.Plan.First(HollowTrial.HeadDraw),all=0,missed=0;
        foreach(bool careless in new[]{false,true})foreach(bool late in new[]{false,true})foreach(int part in new[]{1,3})for(int answer=0;answer<2;answer++){
            var v=Crown("sword",late);
            var t=(HollowTrial)v.Challenge;
            t.Skip(part);t.Mind.Brain=new Bent(first+answer);
            HollowTrial.Thread last=null;
            int drawn=0,runs=0;float age=0,open=0;bool hurt=false,sewing=false,slack=false,up=false;
            Vector2 still=default;
            for(int i=0;i<60*90 && t.Alive;i++){
                float before=v.Hero.Hearts;
                bool sews=t.Now==HollowTrial.Turn.Sew;
                if(sews && !sewing){hurt=false;runs=0;}
                sewing=sews;
                // A careless one walks up and down, and is often hit.
                var pad=careless?new Pad(new(MathF.Sin(i/40f)>0?1:-1,0)):Footwork.Careful(v,t);
                v.Step(1f/60,pad.Move,false,guard:pad.Guard,aim:pad.Aim);
                var now=t.Drawn;
                if(now!=null && last==null){
                    drawn++;runs++;age=0;up=false;
                    Require(!hurt,"nobody who was hit in this run gets the thread");
                    Require(runs==1,"one thread for each run");
                    Require(now.Length>=(late || t.Part>1?1.25f:1.4f),$"the thread has a full warning, not {now.Length:F2} s");
                }
                bool struck=v.Hero.Hearts<before-.01f;
                hurt|=struck;
                v.Hero.ChangeHealth(9);
                if(now!=null){
                    age+=1/60f;
                    Require(t.Stuck==null && t.Copy?.Threat==null && t.Chips.Count==0 && t.Band==null,"nothing else happens while the thread is drawn");
                    if(now.Time is >0 and <=HollowTrial.ThreadSet-1/60f){
                        if(still!=default)Require(now.To+now.East==still,"the marked ground stands still before the root comes up");
                        else Require(now.Covers(v.Feet),"the thread lies under the feet when it stops, however it is aimed");
                        still=now.To+now.East;
                    }
                    if(now.Up && !up){up=true;Require(age>=now.Length-.05f,"the root waits for the whole warning");slack=!struck;if(slack)missed++;}
                }else still=default;
                if(last!=null && now==null && t.Alive){Require(up,"the thread always comes up");Require(t.Stuck!=null,"after the thread the stitch can be cut");open=1/60f;}
                else if(open>0){
                    if(t.Stuck!=null)open+=1/60f;
                    else{Require(open>=2.15f+(slack?HollowTrial.ThreadSlack:0),$"the stitch is open for {open:F2} s after a thread that "+(slack?"missed":"hit"));open=0;}
                }
                last=now;
            }
            if(!careless)Require(answer==1?drawn>0:drawn==0,$"part {part}: {drawn} threads for the answer {answer}");
            all+=drawn;
        }
        Require(missed>0,"some threads miss");
        // A save from before it had these answers keeps its lessons.
        var old=Grudge.Fresh(HollowTrial.Plan.Cells-10);
        old.Learn(2,3,1);old.Grow(HollowTrial.Plan.Cells);
        Require(old.Valid(HollowTrial.Plan.Cells) && old.Shift(3)>0,"an older memory grows and keeps its lessons");
        Console.WriteLine($"PASS {all} drawn threads, each after a run that missed, with a full warning, and then the stitch is open");
    }
    /// <summary>Splinters that he aims fall beside someone who stays. Whoever stays while the first ones fall gets the second ones at the feet, and whoever walks does not.</summary>
    static void Rains()
    {
        int first=HollowTrial.Plan.First(HollowTrial.HeadChip),rains=0,behind=0;
        foreach(bool walks in new[]{false,true})foreach(bool near in new[]{false,true})for(int answer=0;answer<3;answer++){
            var v=Crown("sword",false);
            var t=(HollowTrial)v.Challenge;
            t.Skip(2);t.Mind.Brain=new Bent(first+answer);
            var met=new HashSet<object>();
            int count=0;
            for(int i=0;i<60*60 && t.Alive && t.Part==2;i++){
                bool rain=t.Now==HollowTrial.Turn.Chips;
                if(!rain)count=0;
                var post=near?HollowTrial.Door+new Vector2(0,30):t.Post;
                // Before the splinters it goes to its place. Then it stays, or walks up and down.
                var pad=rain?new Pad(walks?new(MathF.Sin(i/15f)>0?1:-1,0):default):Vector2.Distance(v.Feet,post)>4 && t.Now==HollowTrial.Turn.Duel && t.Copy?.Threat==null?new Pad(Vector2.Normalize(post-v.Feet)):Footwork.Careful(v,t);
                v.Step(1f/60,pad.Move,false,guard:pad.Guard,aim:pad.Aim);
                v.Hero.ChangeHealth(9);
                foreach(var chip in t.Chips)if(met.Add(chip)){
                    count++;rains++;
                    Require(chip.Length>=1.25f,$"splinters have a full warning, not {chip.Length:F2} s");
                    if(count==2 && !walks)Require(chip.Move==null && chip.Covers(v.Feet),"whoever stays gets the second splinters at the feet");
                    else{
                        Require(chip.Move!=null,"splinters at the feet are only for someone who stays");
                        if(answer==0 && count==1){
                            bool there=Vector2.Distance(v.Feet,HollowTrial.Door)<44;
                            Require(chip.At.Y>v.Feet.Y==there,"these splinters fall on the way to the trunk, or behind someone who is there");
                            if(there)behind++;
                        }
                    }
                }
            }
        }
        Require(rains>=24 && behind>0,$"only {rains} splinters, {behind} of them behind the traveller");
        Console.WriteLine($"PASS {rains} splinters: beside the feet when he aims them, at the feet of whoever stays");
    }
    internal static void Run()
    {
        Copies();
        Pulls();
        Rains();
        Forbidden();
        foreach(bool late in new[]{false,true})foreach(string weapon in new[]{"rusty-sword","sword","axe","thornlash","sting"}){
            float total=0,longest=0,shortest=999,worst=0;
            const int fights=8;
            for(int n=0;n<fights;n++){
                var v=Crown(weapon,late);
                v.Progress.Deaths=n;v.EnterHall();v.Hero.ChangeHealth(9);
                var (seconds,lost,part)=Fight(v,Footwork.Careful);
                Require(part==3 && seconds<240,$"a careful traveller with {weapon} does not finish: part {part} after {seconds:F0} s");
                total+=lost;longest=Math.Max(longest,seconds);shortest=Math.Min(shortest,seconds);worst=Math.Max(worst,lost);
            }
            if(talk)Console.WriteLine($"careful, {weapon}, late {late}: {shortest:F0} to {longest:F0} s, {total/fights:F1} hearts, worst {worst:F1}");
            Require(total/fights<1.5f,$"a careful traveller with {weapon} loses {total/fights:F1} hearts, late {late}");
            Require(shortest>40,$"{weapon} wins after only {shortest:F0} s");
        }
        // Someone who walks and swings at random is hurt often, but only on marked ground.
        float wounds=0;
        foreach(bool late in new[]{false,true})for(int seed=0;seed<12;seed++){
            var random=new Random(seed);
            var way=Vector2.Zero;int wait=0;
            var v=Crown("sword",late);
            v.Progress.Deaths=seed;v.EnterHall();v.Hero.ChangeHealth(9);
            float lost=Fight(v,(_,_)=>{
                if(--wait<0){wait=random.Next(10,50);float a=random.Next(8)*MathF.PI/4;way=random.Next(4)==0?default:new(MathF.Cos(a),MathF.Sin(a));}
                return new(way,random.Next(20)==0,false,way);
            },1+seed%3,60).Lost;
            wounds+=lost/24;
        }
        if(talk)Console.WriteLine($"wandering for a minute: {wounds:F1} hearts");
        Require(wounds>=4,"wandering costs only "+wounds);
        // Standing still is the worst idea of all.
        Require(Fight(Crown("sword",false),(_,_)=>default,1,60).Lost>=8,"standing still is almost free");
        Remembers();
        Console.WriteLine("PASS Old Hollow punishes a careless traveller and spares a careful one");
    }
}
