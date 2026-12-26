using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text.Json.Nodes;

/// <summary>The same questions for every boss that can be read through IBossFight: hard for a careless traveller, fair to a careful one.</summary>
/// <param name="Name">For the messages.</param>
/// <param name="Door">A visit that stands in the hall, with this weapon, early or late in the story.</param>
/// <param name="Attacks">The names that the Cut Name can take away.</param>
/// <param name="Least">The shortest warning, in seconds.</param>
sealed record BossFair(string Name,Func<string,bool,Visit> Door,string[] Attacks,float Least=1.2f)
{
    static readonly bool talk=Environment.GetEnvironmentVariable("QUEST_WHY")!=null;
    internal string[] Weapons {get;init;}=new[]{"rusty-sword","sword","axe","thornlash","sting"};
    internal float Shortest {get;init;}=35;
    internal float Careful {get;init;}=1.5f;
    internal float Wander {get;init;}=4;
    /// <summary>What the boss is doing, for the messages.</summary>
    internal Func<IBossFight,string> Tell {get;init;}=_=>"";
    void Require(bool ok,string message){if(!ok)throw new Exception(Name+" check: "+message);}

    /// <summary>A save at the door of a hall. The hand holds this weapon.</summary>
    internal static Visit Open(JsonNode save,string weapon,params string[] victories)
    {
        bool rusty=weapon=="rusty-sword";
        if(!rusty){
            save["Items"][20]="sword";save["Items"][21]="shield";
            save["Progress"]["Traded"]=true;
        }
        return Open(save.ToJsonString(),weapon,victories);
    }
    static readonly ConcurrentDictionary<(Func<JsonNode> Save,bool Rusty),string> doors=new();
    /// <summary>The same for a save that never changes. Hundreds of fights start from it, so its text is written once.</summary>
    internal static Visit Open(Func<JsonNode> save,string weapon,params string[] victories)=>
        Open(doors.GetOrAdd((save,weapon=="rusty-sword"),key=>{
            var made=key.Save();
            if(!key.Rusty){made["Items"][20]="sword";made["Items"][21]="shield";made["Progress"]["Traded"]=true;}
            return made.ToJsonString();
        }),weapon,victories);
    static Visit Open(string save,string weapon,string[] victories)
    {
        bool rusty=weapon=="rusty-sword";
        var v=Visit.Resume(save);
        if(victories.Length>0){v.Progress.Victories=victories;v.EnterHall();}
        // Other weapons are found in other places, so they go straight into the hand.
        if(!rusty && weapon!="sword"){v.Gear.Slots[20]=weapon;if(Inventory.TwoHanded(weapon))v.Gear.Slots[21]=null;}
        Fill(v);
        return v;
    }
    /// <summary>Full hearts, and as many as the victories give. The victories above came without their fights, so nobody handed out the life blessings,
    /// and the blows already cost what they cost at that point of the story.</summary>
    internal static void Fill(Visit v)
    {
        v.Hero.MaxHearts=v.EarnedHearts;
        v.Hero.ChangeHealth(v.Hero.MaxHearts);
    }
    /// <summary>The start of a playtest: the real sword and shield, and one potion.</summary>
    internal static void WriteStart(JsonNode save,string file)
    {
        // The potion was bought with one of the three coins.
        save["Coins"]=2;save["Potion"]=true;
        save["Items"][20]="sword";save["Items"][21]="shield";save["Progress"]["Traded"]=true;
        save["Items"][Array.FindIndex(save["Items"].AsArray().ToArray(),item=>item==null)]="potion";
        string text=save.ToJsonString();
        Visit.Resume(text);
        System.IO.File.WriteAllText(file,text);
    }
    internal (float Seconds,float Lost,int Part) Fight(Visit v,Func<Visit,IBossFight,Pad> player,int part=1,float limit=240)
    {
        var t=(IBossFight)v.Challenge;
        t.Skip(part);
        float lost=0;int deepest=0;var ends=new float[5];
        // When was each piece of ground first marked?
        var marked=new Dictionary<object,float>();
        var threats=new List<Threat>();
        // The keys of the last frame. Most ground stays marked for many frames, and then nobody has to look it up.
        var known=new List<object>();
        for(int i=0;i<60*limit;i++){
            // Somebody says something in the middle of the fight.
            if(v.Line!="" && t.Alive){v.Step(1f/60,default,true);continue;}
            float now=i/60f,before=v.Hero.Hearts;
            threats.Clear();t.Threats(threats);
            var ground=CollectionsMarshal.AsSpan(threats);
            for(int k=0;k<ground.Length;k++){
                object key=ground[k].Key;
                if(k==known.Count)known.Add(null);else if(ReferenceEquals(known[k],key))continue;
                marked.TryAdd(known[k]=key,now);
            }
            // Two blows at once are fine when one step leaves both. They are not when the ground of both is everywhere.
            var pad=player(v,t);
            var feet=v.Feet;
            v.Step(1f/60,pad.Move,false,attack:pad.Attack,guard:pad.Guard,aim:pad.Aim);
            if(v.Hero.Hearts<before-.01f){
                lost+=before-v.Hero.Hearts;
                if(talk)Console.WriteLine($"  {now:F1}s -{before-v.Hero.Hearts:F1} at {v.Feet}, {Tell(t)} part {t.Part}");
                Warned(v,t,threats,marked,feet,now);
            }
            int falling=0;
            foreach(ref readonly var one in CollectionsMarshal.AsSpan(threats))if(one.In is >0 and <.12f && one.Covers(v.Feet))falling++;
            if(falling>=2)Require(false,"two blows at the same moment during "+Tell(t));
            v.Hero.ChangeHealth(9);
            if(t.Part>deepest)ends[t.Part]=now;
            deepest=Math.Max(deepest,t.Part);
            if(!t.Alive){if(talk && limit>200)Console.WriteLine($"    parts take {ends[2]:F0}, {ends[3]-ends[2]:F0} and {now-ends[3]:F0} s");return (now,lost,deepest);}
        }
        return (limit,lost,deepest);
    }
    /// <summary>Whatever hurt was drawn on the floor, for the full warning, under the feet.</summary>
    void Warned(Visit v,IBossFight t,List<Threat> threats,Dictionary<object,float> marked,Vector2 feet,float now)
    {
        var blow=threats.Where(one=>one.In<.1f && (one.Covers(feet) || one.Covers(v.Feet))).ToArray();
        Require(blow.Length>0,"a blow from ground that was not marked at "+feet+" during "+Tell(t));
        Require(blow.Any(one=>now-marked[one.Key]>=Least),"a blow without a full warning during "+Tell(t));
    }
    /// <summary>A forbidden attack never begins, and the fight goes on without it.</summary>
    void Forbidden()
    {
        Split(Attacks.Length*3,n=>{
            string name=Attacks[n/3];int part=n%3+1;
            var v=Door("sword",true);
            var t=(IBossFight)v.Challenge;
            t.Skip(part);
            var used=new HashSet<string>();
            for(int i=0;i<60*40 && t.Alive;i++){
                var first=v.Hero.Fight.Foes[0];
                (first.Cut,first.CutTime)=(name,9);
                first.LastAttack="";
                var pad=Footwork.Careful(v,t);
                v.Step(1f/60,pad.Move,false,guard:pad.Guard,aim:pad.Aim);
                v.Hero.ChangeHealth(9);
                if(first.LastAttack!="")used.Add(first.LastAttack);
            }
            Require(!used.Contains(name) && used.Count>0,$"{name} is forbidden in part {part}, but it does "+string.Join(", ",used));
            return true;
        });
    }
    /// <summary>However clever a net is, a careful traveller must be able to answer it, and standing still must not be safe from it.</summary>
    internal void Level(string name,Brain brain)
    {
        foreach(float lost in Split(2,n=>{
            float total=0;
            const int fights=4;
            // The same traveller comes back, so the net and the lessons know it better each time.
            Visit before=null;
            var mind=brain.Fresh();
            for(int i=0;i<fights;i++){
                var v=Door("sword",n==1);
                if(before!=null)(v.Progress.Grudges,v.Progress.Habits)=(before.Progress.Grudges,before.Progress.Habits);
                v.Progress.Deaths=i;v.EnterHall();v.Hero.ChangeHealth(9);
                ((IBossFight)v.Challenge).Mind.Brain=mind;
                var (seconds,one,part)=Fight(v,Footwork.Careful);
                Require(part==3 && seconds<240,$"a careful traveller does not finish against {name}");
                total+=one;before=v;
            }
            return total/fights;
        }))Require(lost<Careful,$"a careful traveller loses {lost:F1} hearts to {name}");
        // Without blessings, because The Hush hides a traveller who stands still.
        int limit=Visit.CarryLimit;
        Visit.CarryLimit=0;
        try{
            // Six travellers move for four fights and then stop. Three stand still in all five.
            Split(9,n=>{
                bool moves=n<6;
                int part=n%3+1;
                Visit before=null;
                var mind=brain.Fresh();
                for(int i=0;i<5;i++){
                    var v=Door("sword",moves && n%2==1);
                    if(before!=null)(v.Progress.Grudges,v.Progress.Habits)=(before.Progress.Grudges,before.Progress.Habits);
                    v.Progress.Deaths=i;v.EnterHall();v.Hero.ChangeHealth(9);
                    ((IBossFight)v.Challenge).Mind.Brain=mind;
                    before=v;
                    if(moves && i<4){Fight(v,Footwork.Careful);continue;}
                    float still=Fight(v,(_,_)=>default,part,60).Lost;
                    Require(still>=5,$"standing still in part {part} costs only {still:F1} against {name}, in fight {i+1} after "+(moves?"moving":"standing still"));
                }
                return true;
            });
        }finally{Visit.CarryLimit=limit;}
    }
    /// <summary>What it learns goes into the save and stops at the cap.</summary>
    void Remembers()
    {
        var v=Door("sword",false);
        var mind=((IBossFight)v.Challenge).Mind;
        for(int i=0;i<Grudge.LessonsPerSection*2;i++)mind.Result(mind.Choose(i%mind.Plan.Heads.Length),i%2);
        var grudge=v.Progress.Grudges[mind.Plan.Name];
        Require(grudge.Lessons[v.Current.Chapter]==Grudge.LessonsPerSection,"the cap on lessons");
        var shifts=Enumerable.Range(0,mind.Plan.Cells).Select(grudge.Shift).ToArray();
        Require(shifts.Any(s=>s!=0) && shifts.All(s=>Math.Abs(s)<=Grudge.ReachPerSection),"the cap on reach");
        // The other victories were given without their dungeons, and no save may hold that.
        v.Progress.Victories=v.Progress.Victories.Take(1).ToArray();
        Require(Visit.Resume(v.Save()).Progress.Grudges[mind.Plan.Name].Surprise.SequenceEqual(grudge.Surprise),"memory survives a save");
    }
    /// <summary>A boss full of lessons that say "aim beside this one" still finds a traveller who stands still. One who walks gets the lessons.</summary>
    void Finds()
    {
        for(int part=1;part<=2;part++){
            int Beside(bool walks,out int all)
            {
                var v=Door("sword",false);
                var mind=((IBossFight)v.Challenge).Mind;
                int lead=Array.FindIndex(mind.Plan.Heads,h=>h.Name=="Lead");
                all=0;
                if(lead<0)return 0;
                mind.Grudge.Lessons[v.Current.Chapter]=Grudge.LessonsPerSection;
                for(int i=1;i<mind.Plan.Heads[lead].Answers;i++)for(int half=0;half<2;half++){
                    int cell=(mind.Plan.First(lead)+i)*2+half;
                    (mind.Grudge.Counts[cell],mind.Grudge.Surprise[cell])=(20,20);
                }
                int aimed=0,beside=0;
                // The first few were chosen before anyone could know that the traveller stands still.
                mind.Sink=(move,_)=>{if(move.Head==lead && ++aimed>6 && move.Pick>0)beside++;};
                Fight(v,walks?Footwork.Careful:(_,_)=>default,part,60);
                all=aimed;
                return beside;
            }
            int missed=Beside(false,out int still);
            Require(missed==0,$"part {part}: {missed} of {still} attacks go beside a traveller who stands still");
            Require(Beside(true,out int walked)>0 || walked<=6,$"part {part}: the lessons do nothing against a traveller who walks");
        }
    }
    /// <summary>Plays several fights at the same time, one on each core. Each fight has a visit of its own.</summary>
    static T[] Split<T>(int count,Func<int,T> fight)
    {
        var ends=new T[count];
        Together.Run(Enumerable.Range(0,count).Select(n=>(Action)(()=>ends[n]=fight(n))).ToArray());
        return ends;
    }
    internal void Run()
    {
        Forbidden();
        foreach(bool late in new[]{false,true})foreach(string weapon in Weapons){
            float total=0,longest=0,shortest=999,worst=0;
            const int fights=8;
            foreach(var (seconds,lost,part) in Split(fights,n=>{
                var v=Door(weapon,late);
                v.Progress.Deaths=n;v.EnterHall();v.Hero.ChangeHealth(9);
                return Fight(v,Footwork.Careful);
            })){
                Require(part==3 && seconds<240,$"a careful traveller with {weapon} does not finish: part {part} after {seconds:F0} s, late {late}");
                total+=lost;longest=Math.Max(longest,seconds);shortest=Math.Min(shortest,seconds);worst=Math.Max(worst,lost);
            }
            if(talk)Console.WriteLine($"careful, {weapon}, late {late}: {shortest:F0} to {longest:F0} s, {total/fights:F1} hearts, worst {worst:F1}");
            Require(total/fights<Careful,$"a careful traveller with {weapon} loses {total/fights:F1} hearts, late {late}");
            Require(shortest>Shortest,$"{weapon} wins after only {shortest:F0} s");
        }
        // Someone who walks and swings at random is hurt often, but only on marked ground.
        float wounds=Split(24,n=>{
            bool late=n>=12;int seed=n%12;
            var random=new Random(seed);
            var way=Vector2.Zero;int wait=0;
            var v=Door("sword",late);
            v.Progress.Deaths=seed;v.EnterHall();v.Hero.ChangeHealth(9);
            float lost=Fight(v,(_,_)=>{
                if(--wait<0){wait=random.Next(10,50);float a=random.Next(8)*MathF.PI/4;way=random.Next(4)==0?default:new(MathF.Cos(a),MathF.Sin(a));}
                return new(way,random.Next(20)==0,false,way);
            },1+seed%3,60).Lost;
            return lost/24;
        }).Sum();
        if(talk)Console.WriteLine($"wandering for a minute: {wounds:F1} hearts");
        Require(wounds>=Wander,"wandering costs only "+wounds);
        // Standing still is the worst idea of all.
        for(int part=1;part<=3;part++){
            float still=Fight(Door("sword",false),(_,_)=>default,part,60).Lost;
            if(talk)Console.WriteLine($"standing still for a minute, part {part}: {still:F1} hearts");
            Require(still>=5,$"standing still in part {part} costs only {still:F1}");
        }
        Remembers();
        Finds();
        Console.WriteLine($"PASS {Name} punishes a careless traveller and spares a careful one");
    }
}
