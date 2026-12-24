using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

/// <summary>Every foe that walks finds its way around the things that stand in its hall or on its road.</summary>
static class PathChecks
{
    /// <summary>Foes that stay where they are, or that wait for the traveller to come out.</summary>
    static readonly string[] waits={"Spitter","Siren","Hound","Aldren","Caelan"};
    static readonly Vector2[] sides={new(3,0),new(-3,0),new(0,3),new(0,-3)};
    static bool Open(Encounter fight,Vector2 p)=>Vector2.Distance(fight.Constrain(p),p)<.01f;
    /// <summary>Whether something solid lies on the straight line.</summary>
    static bool Blocked(Encounter fight,Vector2 a,Vector2 b)
    {
        float far=Vector2.Distance(a,b);
        for(float t=0;t<far;t+=3){var p=Vector2.Lerp(a,b,t/far);if(Vector2.Distance(fight.Constrain(p),p)>1)return true;}
        return false;
    }
    /// <summary>Whether a walk joins the two places at all. A fresh labyrinth has walls that only fire opens.</summary>
    static bool Joined(Encounter fight,Vector2 a,Vector2 b)
    {
        var seen=new HashSet<(int,int)>{(0,0)};
        var next=new Queue<(int X,int Y)>();next.Enqueue((0,0));
        while(next.Count>0){
            var k=next.Dequeue();
            if(Vector2.Distance(a+new Vector2(k.X,k.Y)*6,b)<7)return true;
            foreach(var n in new[]{(k.X+1,k.Y),(k.X-1,k.Y),(k.X,k.Y+1),(k.X,k.Y-1)}){
                var to=a+new Vector2(n.Item1,n.Item2)*6;
                if(Vector2.Distance(to,a)<400 && seen.Add(n) && sides.All(d=>Open(fight,to+d)))next.Enqueue(n);
            }
        }
        return false;
    }
    /// <summary>Pairs of free places near each other, with or without something solid in between.</summary>
    static List<(Vector2 Foe,Vector2 Hero)> Places(Visit v,int most,bool blocked)
    {
        var fight=v.Hero.Fight;
        var random=new Random(7);
        var found=new List<(Vector2,Vector2)>();
        var middle=v.Hero.Feet;
        for(int i=0;i<6000 && found.Count<most;i++){
            Vector2 Spot()=>v.Map==Visit.Place.Mill?new(40+random.Next(400),90+random.Next(130)):
                v.Chamber==null?middle+new Vector2(random.Next(-200,201),random.Next(-160,161)):
                new(Arena.Left+12+random.Next(Arena.Right-Arena.Left-24),Arena.Top+12+random.Next(Arena.Bottom-Arena.Top-24));
            Vector2 a=Spot(),b=Spot();
            if(Vector2.Distance(a,b) is <50 or >140 || !Open(fight,a) || !Open(fight,b) || Blocked(fight,a,b)!=blocked || blocked && !Joined(fight,a,b))continue;
            found.Add((a,b));
        }
        return found;
    }
    static Wilds Pack(Visit v)=>(v.Band as WealdBand)?.Wilds ?? (v.Challenge as RiverTrial)?.Pack;
    /// <summary>Whether the foe comes near or begins a blow with nothing in between, in 16 seconds.</summary>
    /// <param name="inside">Frames that it spent inside something solid.</param>
    static bool Arrives(PracticeFoe foe,int index,Vector2 at,Vector2 feet,bool copy,ref int inside,List<string> trail=null)
    {
        var v=PracticeRoom.Start(PracticeRoom.Against(new(),foe) with {Learns=false,Blessing=""});
        var fight=v.Hero.Fight;
        for(int i=0;i<fight.Foes.Length;i++)if(i!=index)fight.Foes[i].Life=0;
        // The traveller looks away, because a frozen guard walks only behind a back.
        v.Hero.EnterEncounter(fight,feet,((int)MathF.Round(MathF.Atan2(feet.Y-at.Y,feet.X-at.X)*4/MathF.PI)+8)%8);
        var one=fight.Foes[index];
        one.Enemy=at;one.Flash=.1f;
        if(Pack(v) is {} pack){
            var wild=pack.Pack[index];
            wild.Asleep=wild.Watcher=false;
            if(copy){wild.Buried=false;wild.Above=0;}
        }
        // The butler only hears steps.
        bool noise=fight.KindOf?.Invoke(one) is "Butler" or "Hound" or "Frost Guard";
        for(int i=0;i<60*16;i++){
            v.Hero.ChangeHealth(9);
            float hearts=v.Hero.Hearts;
            v.Step(1f/60,noise && i%40<20?new Vector2(i%80<40?1:-1,0):default,false);
            if(trail!=null && i%30==0)trail.Add($"{one.Enemy.X:F0},{one.Enemy.Y:F0}");
            if(!one.Below && one.Life>0 && Vector2.Distance(fight.Constrain(one.Enemy),one.Enemy)>1.5f)inside++;
            if(v.Hero.Hearts<hearts || (one.Attack>0 || Vector2.Distance(one.Enemy,v.Hero.Feet)<34) && !Blocked(fight,one.Enemy,v.Hero.Feet))return true;
        }
        return false;
    }
    /// <param name="Kind">The name of a regular enemy, or of the boss.</param>
    internal sealed record Row(string Id,string Name,string Kind,int Stuck,int Of,int Clear,int Open,int Inside,string[] Trails);
    static List<Row> Try(PracticeFoe foe,int most,bool trails)
    {
        var rows=new List<Row>();
        var v=PracticeRoom.Start(PracticeRoom.Against(new(),foe));
        var hard=Places(v,most,true);
        if(hard.Count==0)return rows;
        var easy=Places(v,12,false);
        for(int k=0;k<v.Hero.Fight.Foes.Length;k++)foreach(bool copy in Pack(v)?.Pack[k].Kind=="Rootling"?new[]{false,true}:new[]{false}){
            string kind=v.Hero.Fight.KindOf?.Invoke(v.Hero.Fight.Foes[k]) is {Length:>0} name?name:foe.Name;
            if(copy)kind+=" copy";
            if(rows.Any(r=>r.Kind==kind))continue;
            int inside=0,skip=0;
            var fails=hard.Where(p=>!Arrives(foe,k,p.Foe,p.Hero,copy,ref inside)).ToList();
            int clear=easy.Count(p=>!Arrives(foe,k,p.Foe,p.Hero,copy,ref skip));
            rows.Add(new(foe.Id,foe.Name,kind,fails.Count,hard.Count,clear,easy.Count,inside,!trails?Array.Empty<string>():fails.Take(4).Select(p=>{
                var trail=new List<string>();Arrives(foe,k,p.Foe,p.Hero,copy,ref skip,trail);
                return $"{p.Foe} -> {p.Hero}: {string.Join(' ',trail)}";}).ToArray()));
        }
        return rows;
    }
    static Row[] All(int most,string only="")=>PracticeRoom.Foes.Where(f=>f.Id!="Below" && (only=="" || f.Id==only)).ToArray()
        .AsParallel().AsOrdered().SelectMany(f=>Try(f,most,only!="")).ToArray();
    /// <summary>QUEST_PATHS=1 prints how often each foe is stuck. QUEST_ONLY=grove/4 also prints where.</summary>
    internal static void Measure()
    {
        foreach(var r in All(30,Environment.GetEnvironmentVariable("QUEST_ONLY") ?? "")){
            Console.WriteLine($"{r.Id,-15} {r.Kind,-20} stuck {r.Stuck,2} of {r.Of}, on open floor {r.Clear} of {r.Open}, frames inside something {r.Inside}");
            foreach(string trail in r.Trails)Console.WriteLine("    "+trail);
        }
    }
    /// <summary>How far a foe walks around something in 40 frames, from its first step on.</summary>
    static float Walks(PracticeFoe foe,Vector2 at,Vector2 feet,float slow,float frozen)
    {
        var v=PracticeRoom.Start(PracticeRoom.Against(new(),foe) with {Learns=false,Blessing=""});
        var fight=v.Hero.Fight;
        for(int i=1;i<fight.Foes.Length;i++)fight.Foes[i].Life=0;
        v.Hero.EnterEncounter(fight,feet,((int)MathF.Round(MathF.Atan2(feet.Y-at.Y,feet.X-at.X)*4/MathF.PI)+8)%8);
        var one=fight.Foes[0];
        one.Enemy=at;one.Flash=.1f;
        if(Pack(v) is {} pack)pack.Pack[0].Asleep=pack.Pack[0].Watcher=false;
        float far=0;
        for(int i=0;i<40;i++){
            v.Hero.ChangeHealth(9);
            (one.SlowTime,one.Frozen)=(slow,frozen);
            var was=one.Enemy;
            v.Step(1f/60,default,false);
            far+=Vector2.Distance(was,one.Enemy);
        }
        return far;
    }
    /// <summary>The cold holds on the way around a wall too.</summary>
    static int Cold()
    {
        int kinds=0;
        foreach(var foe in PracticeRoom.Foes.Where(f=>f.Id!="Below")){
            var v=PracticeRoom.Start(PracticeRoom.Against(new(),foe));
            var fight=v.Hero.Fight;
            if(!fight.Freezes(fight.Foes[0]))continue;
            string kind=fight.KindOf?.Invoke(fight.Foes[0]) ?? "";
            foreach(var (at,feet) in Places(v,3,true)){
                float free=Walks(foe,at,feet,0,0);
                if(free<8)continue;
                float slow=Walks(foe,at,feet,2,0),ice=Walks(foe,at,feet,0,2);
                if(Environment.GetEnvironmentVariable("QUEST_WHY")!=null)Console.WriteLine($"cold {foe.Id} {kind}: {free:F1}, slow {slow:F1}, ice {ice:F1}");
                if(ice>.01f)throw new Exception($"Path check: {kind} in {foe.Id} walks in the ice");
                if(slow>free*.7f)throw new Exception($"Path check: {kind} in {foe.Id} forgets the cold: {slow} of {free}");
                kinds++;
                break;
            }
        }
        return kinds;
    }
    /// <summary>One boss and everyone at its side: nobody gets stuck or walks into something solid. A boss that stays in its place has nothing to show here.</summary>
    internal static int Boss(string name)
    {
        var rows=All(20,Array.Find(PracticeRoom.Foes,f=>f.Name==name)?.Id ?? throw new Exception("Path check: no fight with "+name));
        foreach(var r in rows.Where(r=>!waits.Contains(r.Kind))){
            if(r.Stuck>0)throw new Exception($"Path check: {r.Kind} is stuck {r.Stuck} times in {r.Of}");
            if(r.Inside>0)throw new Exception($"Path check: {r.Kind} spends {r.Inside} frames inside something solid");
        }
        return rows.Sum(r=>r.Of);
    }
    internal static void Run()
    {
        void Need(bool ok,string what){if(!ok)throw new Exception("Path check: "+what);}
        var rows=All(10);
        foreach(var r in rows.Where(r=>!waits.Contains(r.Kind)))
            Need(r.Stuck==0,$"{r.Kind} in {r.Id} is stuck {r.Stuck} times in {r.Of}");
        foreach(string kind in new[]{"Rootling copy","Briarwolf","Archer","Mad Sailor","Watchman","Silas Blackwake"})Need(rows.Any(r=>r.Kind==kind),kind+" was not tried");
        // A foe comes as near as it can when no way leads to the traveller.
        var maze=PracticeRoom.Start(PracticeRoom.Against(new(),PracticeRoom.Find("grove/4")));
        var at=new Vector2(275,250);
        for(int i=0;i<600;i++)at=maze.Ground(at+maze.Chase(at,new(175,60)));
        Need(at.X is >230 and <245 && at.Y<90 && maze.Chase(at,new(175,60))==Vector2.Zero,"nobody waits at the bramble: "+at);
        // The room that a body has, in a hall and on a road.
        float room=maze.Room(new(275,150),-Vector2.UnitX,96);
        Need(room is >40 and <47 && maze.Room(new(275,150),Vector2.UnitY,20)==20,"room beside a hedge: "+room);
        var road=PracticeRoom.Start(PracticeRoom.Against(new(),PracticeRoom.Find("deepwood")));
        room=road.Room(new(520,280),Vector2.UnitY,96);
        Need(room is >24 and <30,"room above the young oak: "+room);
        int cold=Cold();
        Need(cold>10,"too few foes in the cold: "+cold);
        Console.WriteLine($"PASS {rows.Length} kinds of foe walk around what stands in their way, and the cold holds {cold} of them on it");
    }
}
