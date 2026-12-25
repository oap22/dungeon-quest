using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

// Aldren holds a door with six hands. Every warning must show the exact ground that hurts, and leave time to walk off it.
internal static class AldrenChecks
{
    const float Dt=1f/60;
    static void Require(bool ok,string what){if(!ok)throw new Exception("Aldren check: "+what);}
    sealed class Bout
    {
        internal readonly Encounter Room=new(){Foes=Array.Empty<Foe>()};
        internal readonly StreetRun Hero=new();
        internal readonly Sanctuary Shrine;
        internal readonly Inventory Gear=new(){Slots=new string[Inventory.SlotCount]};
        internal readonly float[] Habits;
        internal Bout(int seed,Vector2 feet,string weapon="rusty-sword",float[] habits=null,int part=1)
        {
            Habits=habits??new float[Habit.Count];
            Shrine=new(Room,false,Habits,seed);
            Gear.Slots[Inventory.WeaponSlot]=weapon;
            Hero.EnterEncounter(Room,feet,6);
            if(part>1)Shrine.Skip(part);
        }
        internal void Step(Vector2 move,bool swing=false,Vector2 aim=default)
        {
            Hero.AimGuard(aim,Gear);
            if(swing)Hero.Swing(Gear);
            Hero.Step(move,false,Dt,Gear);
        }
    }
    /// <summary>QUEST_ONLY=aldren-wins: real fights with one potion, untrained, before and with the covering hand, against the same players.
    /// Players who stop at some moment are counted apart, because they fall far more often. QUEST_FIRST picks other players, QUEST_PEOPLE how many.</summary>
    internal static void Wins()
    {
        int Number(string name,int fallback)=>int.TryParse(Environment.GetEnvironmentVariable(name),out int n)?n:fallback;
        int from=Number("QUEST_FIRST",960_000_000),people=Number("QUEST_PEOPLE",2000);
        static double Error(IEnumerable<double> all){var d=all.ToArray();double mean=d.Average();return Math.Sqrt(d.Sum(x=>(x-mean)*(x-mean))/(d.Length-1)/d.Length);}
        foreach(float skill in new[]{0f,1f}){
            (double Won,int Hits,double Minutes)[] Meet(bool covering)
            {
                Sanctuary.Covering=covering;
                try{return BossFair.Together(people,k=>{
                    // The first fight is for learning.
                    var three=BossSchool.Meet(BossSchool.Pupils["aldren"],Sanctuary.Plan.Standard,from+k,4,_=>{},parts:false,skill:skill,real:true)[1..];
                    return (three.Average(b=>b.Won?100.0:0),three.Sum(b=>b.Hits),three.Sum(b=>b.Seconds/60.0));
                });}finally{Sanctuary.Covering=true;}
            }
            var old=Meet(false);var now=Meet(true);
            foreach(bool stops in new[]{false,true}){
                var some=Enumerable.Range(0,people).Where(k=>new BossSpar(from+k,skill:skill).Stops==stops).ToArray();
                // Nobody skilled stops for long.
                if(some.Length==0)continue;
                double Pace((double Won,int Hits,double Minutes)[] all)=>some.Sum(k=>(double)all[k].Hits)/some.Sum(k=>all[k].Minutes);
                double Pull((double Won,int Hits,double Minutes)[] all,double pace,double mean,int k)=>(all[k].Hits-pace*all[k].Minutes)/mean;
                double a=Pace(old),b=Pace(now),ma=some.Average(k=>old[k].Minutes),mb=some.Average(k=>now[k].Minutes);
                Console.WriteLine($"{(skill==0?"ordinary":"skilled")}, {(stops?"stop":"move")} ({some.Length}): wins {some.Average(k=>old[k].Won):F1} to {some.Average(k=>now[k].Won):F1} in 100, change +- {Error(some.Select(k=>now[k].Won-old[k].Won)):F1}. Hits a minute {a:F2} to {b:F2}, change +- {Error(some.Select(k=>Pull(now,b,mb,k)-Pull(old,a,ma,k))):F2}");
            }
        }
    }
    /// <summary>His move answers a strike and not a miss, and he stands in the mill and not in a hall. So he brings his own fairness checks.</summary>
    internal static readonly BossSuite Suite=new(new("Aldren",(_,_)=>MillChecks.Door(),new[]{"Reach","False Reach","Sweep","Pillar Pull","Covering Hand"},1.12f),"aldren",_=>null){
        Go=Sanctuary.Plan.First(Sanctuary.HeadWard),Stop=Sanctuary.Plan.First(Sanctuary.HeadWard),Parts=new[]{2},Fairly=Fairly,Switch=on=>Sanctuary.Covering=on};
    static void Fairly()
    {
        Covers();
        Sparring();
        Lingers();
        Stubborn();
        Console.WriteLine("PASS Aldren: the covering hand is fair to every kind of player, and no stubborn choice beats a careful one. He and his door stay in their place, so nothing walks around obstacles");
    }
    /// <summary>Players with habits, delays and mistakes. The hand comes only in part 2, only for a strike, never in two openings that follow each other, and hurts only on its shadow.</summary>
    static void Sparring()
    {
        var rows=BossFair.Together(240,n=>{
            var v=MillChecks.Door();
            v.Progress.Deaths=n;v.MeetAgain();
            var shrine=v.Shrine;
            var spar=new BossSpar(n+1,skill:n%3/2f);
            Sanctuary.Swath? old=null;
            var phase=shrine.Phase;
            float shown=0;
            int openings=0,last=-9,wards=0,hits=0;
            bool struck=false;
            for(int i=0;i<60*150 && shrine.Alive;i++){
                float before=v.Hero.Hearts;
                var feet=v.Hero.Feet;
                spar.Step(v,shrine);
                bool hurt=v.Hero.Hearts<before-.01f;
                v.Hero.ChangeHealth(9);
                if(shrine.Vulnerable && phase!=shrine.Phase)openings++;
                phase=shrine.Phase;
                if(shrine.Ward is {} now){
                    Require(shrine.Part==2,"the hand leaves the door in part "+shrine.Part);
                    if(old==null){
                        Require(Leaves(now,feet,shrine.Fallen),"no way out of the floor of the hand from "+feet);
                        Require(openings-last>1,"two covered openings follow each other");
                        Require(Vector2.Distance(shrine.Hands[shrine.Fighter].At,v.Hero.Feet)<56,"the hand comes for someone who is far away");
                        last=openings;shown=0;wards++;struck=false;
                    }else Require((now.X0,now.X1)==(old.Value.X0,old.Value.X1),"the floor of the hand moves");
                    shown+=Dt;
                }
                if((shrine.Ward ?? old) is {} floor && hurt){
                    Require(shown>=1.12f-Dt*3,$"the hand hurts after only {shown:F2} s");
                    Require(floor.Covers(feet,1),"the hand hurts outside its floor");
                    Require(!struck,"one wipe hurts twice");
                    struck=true;hits++;
                }
                old=shrine.Ward;
            }
            return (Wards:wards,Hits:hits);
        });
        int wards=rows.Sum(r=>r.Wards),hits=rows.Sum(r=>r.Hits);
        Require(wards>=240,"simulated players hardly meet the hand: "+wards);
        Require(hits>0 && hits<wards*.6f,$"the hand hits {hits} of {wards} times");
        // Without the move there is nothing to see. The strength test needs that to be the boss of before.
        Sanctuary.Covering=false;
        try{
            Require(BossFair.Together(6,n=>{
                var v=MillChecks.Door();
                var spar=new BossSpar(n+1);
                v.Shrine.Skip(2);
                for(int i=0;i<60*60 && v.Shrine.Alive;i++){spar.Step(v,v.Shrine);v.Hero.ChangeHealth(9);}
                return v.Shrine.Wards;
            }).Sum()==0,"the switch does not stop the hand");
        }finally{Sanctuary.Covering=true;}
        Console.WriteLine($"PASS {wards} covering hands against simulated players, {hits} of them hit");
    }
    /// <summary>From here an edge is at most 66 pixels away, which is 0.63 s of the 1.12 s. There is floor behind it, and no pillar stands before it.</summary>
    static bool Leaves(Sanctuary.Swath floor,Vector2 feet,bool[] fallen)=>new[]{floor.X0,floor.X1}.Any(x=>{
        int way=Math.Sign(x-feet.X);
        for(float at=feet.X;(x+way*8-at)*way>0;at+=way*2)if(Sanctuary.Floor(new(at,feet.Y),fallen)!=new Vector2(at,feet.Y))return false;
        return Math.Abs(x-feet.X)<=66;
    });
    /// <summary>Someone who comes near and never strikes again sees the whole opening after the hand has landed.</summary>
    static void Lingers()
    {
        int seen=0;
        for(int n=0;n<12;n++){
            var v=MillChecks.Door();
            v.Progress.Deaths=n;v.MeetAgain();
            var shrine=v.Shrine;
            shrine.Skip(2);shrine.Mind.Brain=new Bent(Sanctuary.Plan.First(Sanctuary.HeadWard));
            int wards=0;float open=-1;bool covered=false;
            for(int i=0;i<60*60 && shrine.Part==2;i++){
                var pad=Footwork.Careful(v,shrine);
                v.Step(Dt,pad.Move,false,aim:pad.Aim);
                v.Hero.ChangeHealth(9);
                if(covered && shrine.Ward==null)open=0;
                covered=shrine.Ward!=null;
                if(open<0)continue;
                if(shrine.Target!=null){open+=Dt;continue;}
                Require(open>=1.5f,$"only {open:F2} s to strike after the hand has landed");
                open=-1;wards++;
            }
            seen+=wards;
        }
        Require(seen>12,"hardly any covering hands: "+seen);
    }
    /// <summary>A careful traveller can answer him when he has fallen in love with any one answer.</summary>
    static void Stubborn()
    {
        int answers=Sanctuary.Plan.Outputs;
        var lost=BossFair.Together(answers*4,n=>{
            var v=MillChecks.Door();
            v.Progress.Deaths=n%4;v.MeetAgain();
            Array.Fill(v.Progress.Habits,n%2==0?.8f:-.8f);
            v.Shrine.Mind.Brain=new Bent(n/4);
            float all=0;
            for(int i=0;i<60*240 && v.Shrine.Alive;i++){
                float before=v.Hero.Hearts;
                var pad=Footwork.Careful(v,v.Shrine);
                v.Step(Dt,pad.Move,false,attack:pad.Attack,aim:pad.Aim);
                all+=Math.Max(0,before-v.Hero.Hearts);
                v.Hero.ChangeHealth(9);
            }
            Require(!v.Shrine.Alive,$"a careful traveller does not win when he always gives answer {n/4}");
            return all;
        });
        for(int k=0;k<answers;k++)Require(lost[(k*4)..(k*4+4)].Sum()==0,$"a careful traveller loses hearts when he always gives answer {k}");
    }
    internal static void Run()
    {
        Careful();
        Warnings();
        Standing();
        Learns();
        Waits();
        Blades();
        Thinks();
        Console.WriteLine("PASS Aldren: fair warnings in all parts, five moves, one habit, a door that stays held and a careful win");
    }
    /// <summary>A careful player wins with either sword and loses no heart.</summary>
    static void Careful()
    {
        foreach(string weapon in new[]{"rusty-sword","sword"})for(int seed=0;seed<40;seed++){
            var b=new Bout(seed,new(240,200),weapon);
            float lost=0;int i=0;
            string last="";
            b.Shrine.Seen=m=>last=m;
            for(;i<60*240 && !b.Shrine.Ending;i++){
                var (move,swing,aim)=MillProof.Answer(b.Shrine,b.Hero);
                float before=b.Hero.Hearts;
                b.Step(move,swing,aim);
                if(b.Hero.Hearts<before){lost+=before-b.Hero.Hearts;if(Environment.GetEnvironmentVariable("QUEST_WHY")!=null)Console.WriteLine($"{weapon} {seed} {i/60f:F1}s {last} part {b.Shrine.Part} at {b.Hero.Feet}");}
                b.Hero.ChangeHealth(9);
            }
            Require(b.Shrine.Ending,$"no win with {weapon}, seed {seed}: {b.Shrine.Phase} part {b.Shrine.Part} at {b.Hero.Feet}, hands {string.Join(" ",b.Room.Foes.Select(f=>f.Life))}");
            Require(lost==0,$"a careful player lost {lost} hearts with {weapon}, seed {seed}");
            if(Environment.GetEnvironmentVariable("QUEST_WHY")!=null && seed<4)Console.WriteLine($"{weapon} {seed}: {i/60f:F0} s");
            Require(i>60*25,"the fight is over too soon");
        }
    }
    /// <summary>Random walkers are hurt only on the ground that was shown, and each warning lasts its full time.</summary>
    static void Warnings()
    {
        var moves=new HashSet<string>();
        var random=new Random(5);
        int blows=0;
        for(int seed=0;seed<60;seed++)foreach(int part in new[]{1,2}){
            var b=new Bout(seed,new(80+random.Next(320),130+random.Next(85)),"sword",null,part);
            string move="";
            float shown=0;
            Sanctuary.Scratch? line=null;Sanctuary.Swath? dust=null;Sanctuary.Shade? shade=null;Sanctuary.Swath? wiped=null;
            b.Shrine.Seen=m=>{moves.Add(part+m);move=m;shown=0;line=null;dust=null;shade=null;wiped=null;};
            var way=Vector2.Zero;
            for(int i=0;i<60*40;i++){
                if(i%40==0)way=random.Next(3)==0?Vector2.Zero:Vector2.Normalize(new Vector2(random.Next(-9,10),random.Next(-9,10))+new Vector2(.1f));
                float before=b.Hero.Hearts;
                var feet=b.Hero.Feet;
                b.Step(way);
                if(b.Shrine.Line is {} a){if(line?.Open==true && !a.Open)shown=0;line=a;}
                if(b.Shrine.Dust is {} d)dust=d;
                if(b.Shrine.Shadow is {} s)shade=s;
                if(b.Shrine.Ward is {} f)wiped=f;
                shown+=Dt;
                if(b.Hero.Hearts>=before)continue;
                blows++;
                float need=(part==1?1.4f:1.12f)-Dt*3;
                Require(shown>=need,$"{move} hit after only {shown:F2} s");
                bool fair=move switch{
                    "reach" or "false reach"=>line is {Open:false} l && LongReach.Gap(feet,l.From,l.To)<l.HalfWidth+3,
                    "sweep"=>dust is {} w && (feet.X-w.X0)*(feet.X-w.X1)<=60,
                    "covering hand"=>wiped is {} g && g.Covers(feet,1),
                    _=>shade is {} z && new Vector2(feet.X-z.Center.X,(feet.Y-z.Center.Y)/Sanctuary.Shade.Flat).Length()<z.Radius+3};
                Require(fair,$"{move} hit outside its warning at {feet}");
                b.Hero.ChangeHealth(9);
            }
        }
        Require(blows>100,"the walkers were hardly hit: "+blows);
        Require(moves.SetEquals(new[]{"1reach","1sweep","2reach","2false reach","2sweep","2pillar pull","2covering hand"}),"the moves of each part: "+string.Join(", ",moves));
    }
    /// <summary>Someone who never moves is hit, and every hand can be reached when it is open.</summary>
    static void Standing()
    {
        foreach(int part in new[]{1,2}){
            var b=new Bout(3,new(240,180),"sword",null,part);
            int blows=0;
            for(int i=0;i<60*60;i++){
                float before=b.Hero.Hearts;
                b.Step(Vector2.Zero);
                if(b.Hero.Hearts<before)blows++;
                b.Hero.ChangeHealth(9);
                foreach(var foe in b.Room.Foes)if(!foe.Below)Require(Encounter.Inside(foe.Enemy)==foe.Enemy,"a hand outside the room at "+foe.Enemy);
            }
            Require(blows>=6,$"standing still is safe in part {part}: {blows} blows");
        }
    }
    /// <summary>He learns the side that the traveller steps to in every part, and uses it only when the door is open.</summary>
    static void Learns()
    {
        foreach(int side in new[]{-1,1}){
            var b=new Bout(1,new(240,190));
            for(int i=0;i<60*60;i++){
                bool late=b.Shrine.Line is {Open:false,Progress:>.68f};
                b.Step(late?new(side,0):b.Shrine.Phase==Sanctuary.Move.Rest?Toward(b.Hero.Feet,new(240,190)):default);
                b.Hero.ChangeHealth(9);
                Require(b.Shrine.Lean==0,"he leans before the door opens");
            }
            Require(b.Habits[Habit.DodgeSide]*side>.5f,$"the side {side} is not learned: {b.Habits[Habit.DodgeSide]}");
            Require(b.Habits.Skip(1).All(h=>h==0),"he learns only one habit");
            b=new Bout(1,new(240,190),"sword",b.Habits,2);
            int leaned=0,wrong=0;
            b.Shrine.Seen=m=>{if(m=="false reach" && b.Shrine.Lean*side>0)leaned++;if(b.Shrine.Lean*side<0)wrong++;};
            for(int i=0;i<60*60;i++){b.Step(default);b.Hero.ChangeHealth(9);}
            Require(leaned>0 && wrong==0,"he does not use the side he learned");
        }
    }
    static Vector2 Toward(Vector2 from,Vector2 to)=>Vector2.Distance(from,to)<3?default:Vector2.Normalize(to-from);
    /// <summary>Always gives one answer to one question, and finds all others equally good.</summary>
    sealed class Bent(int output):Brain
    {
        internal override float[] Guess(float[] seen,bool[] allowed){var guess=new float[allowed.Length];guess[output]=9;return guess;}
    }
    /// <summary>A hand from the door covers the stuck one. It comes only for someone who comes to strike, with a full warning, and a miss gives one more full opening.</summary>
    static void Covers()
    {
        int first=Sanctuary.Plan.First(Sanctuary.HeadWard),all=0,struck=0,stayed=0;
        for(int answer=0;answer<3;answer++)foreach(bool greedy in new[]{false,true})for(int n=0;n<6;n++){
            var v=MillChecks.Door();
            v.Progress.Deaths=n;v.MeetAgain();
            var shrine=v.Shrine;
            Array.Fill(v.Progress.Habits,.8f);
            shrine.Skip(2);shrine.Mind.Brain=new Bent(first+answer);
            Sanctuary.Swath? old=null;
            float shown=0;
            int wards=0,openings=0,last=-9;
            bool hit=false;
            var phase=shrine.Phase;
            for(int i=0;i<60*120 && shrine.Part==2;i++){
                float before=v.Hero.Hearts;
                var feet=v.Hero.Feet;
                var pad=Footwork.Careful(v,shrine);
                // The greedy one never leaves the hand.
                if(greedy && shrine.Vulnerable && shrine.Target is {} there){var d=there-feet;pad=new(d.Length()>30?Vector2.Normalize(d):default,d.Length()<40 && v.Hero.SwingTime<=0,false,d);}
                else if(greedy && old!=null)pad=default;
                v.Step(Dt,pad.Move,false,attack:pad.Attack,aim:pad.Aim);
                bool hurt=v.Hero.Hearts<before-.01f;
                v.Hero.ChangeHealth(9);
                if(shrine.Vulnerable && phase!=shrine.Phase)openings++;
                phase=shrine.Phase;
                if(shrine.Ward is {} now){
                    if(old==null){
                        wards++;
                        Require(Vector2.Distance(shrine.Hands[shrine.Fighter].At,v.Hero.Feet)<56,"the hand comes for someone who is far away");
                        Require(answer==0 || v.Hero.SwingTime>0 || v.Hero.Fight.Foes[shrine.Fighter].Life<=1,"the hand comes before the blow");
                        Require(openings-last>1,"two covered openings follow each other");
                        last=openings;shown=0;hit=false;
                    }else Require((now.X0,now.X1)==(old.Value.X0,old.Value.X1),"the floor of the hand moves");
                    shown+=Dt;
                    // A blow pushes the traveller, so look at the place where it fell.
                    Require(!hurt || shown>=1.12f-Dt*3 && now.Covers(feet,1),$"the hand hurts after {shown:F2} s at {feet}");
                }
                hit|=hurt;
                Require(greedy || !hurt || shrine.Ward==null && old==null,"a careful traveller cannot leave the floor of the hand");
                if(shrine.Ward==null && old is {} gone && shrine.Vulnerable){
                    Require(shown>=1.12f-Dt*3,$"the hand is done after only {shown:F2} s");
                    // Others may walk back in behind the hand.
                    Require(hit || !greedy || !gone.Covers(feet),"the hand misses someone who stays on its floor");
                    if(greedy){stayed++;if(hit)struck++;}
                    // The stuck hand is free to be hurt again, for a whole opening.
                    Require(shrine.Target!=null && shrine.Time>1.8f,"no opening after the hand has landed");
                }
                old=shrine.Ward;
            }
            Require(shrine.Part==3 || greedy,$"the fight does not end: answer {answer}");
            Require(wards>0,$"no covering hand for answer {answer}");
            all+=wards;
        }
        Require(stayed>10 && struck>=stayed*.8f,$"staying beside the hand is safe: {struck} of {stayed}");
        Console.WriteLine($"PASS {all} covering hands: each with a full warning, on marked ground, and with an opening after it");
    }
    /// <summary>In part 3 he never strikes. He holds the door until the traveller ends it.</summary>
    static void Waits()
    {
        var b=new Bout(1,new(240,180),"rusty-sword",null,3);
        int knocks=b.Shrine.Knocks;
        for(int i=0;i<60*60;i++)b.Step(Vector2.Zero);
        Require(b.Shrine.Phase==Sanctuary.Move.Hold && b.Hero.Hearts==b.Hero.MaxHearts && b.Shrine.Knocks==knocks,"he still fights in part 3");
        for(int hand=0;hand<2;hand++){
            Require(b.Shrine.Phase==Sanctuary.Move.Hold,"one blow must free one hand");
            for(int i=0;i<600 && b.Room.Foes[hand].Life>0;i++){
                var d=b.Room.Foes[hand].Enemy-b.Hero.Feet;
                b.Step(d.Length()>30?Vector2.Normalize(d):default,d.Length()<38 && b.Hero.SwingTime==0,Vector2.Normalize(d));
            }
            Require(b.Room.Foes[hand].Life==0,"forearm "+hand+" is out of reach from "+b.Hero.Feet);
        }
        b.Step(default);
        Require(b.Shrine.Ending,"the last hand ends the fight");
    }
    /// <summary>The body turns the blade and cannot be walked through. One opening costs a hand at most one life.</summary>
    static void Blades()
    {
        var b=new Bout(1,new(240,180),"sword");
        for(int i=0;i<80;i++)b.Step(-Vector2.UnitY);
        Require(b.Hero.Feet.Y>Sanctuary.Body.Y+8,"the traveller walks into the body: "+b.Hero.Feet);
        bool glanced=false;
        b=new Bout(1,new(240,122),"sword");
        for(int i=0;i<60;i++){b.Step(default,b.Hero.SwingTime==0,-Vector2.UnitY);glanced|=b.Shrine.Glance>0;}
        Require(glanced && b.Room.Foes.Sum(f=>f.Life)==9,"the body must turn the blade");
        foreach(string weapon in new[]{"sword","saber"}){
            b=new Bout(2,new(240,190),weapon);
            float opened=8;bool open=false,covered=false;
            for(int i=0;i<60*60 && b.Shrine.Part<3;i++){
                float life=b.Room.Foes.Skip(2).Sum(f=>f.Life);
                // A covering hand drives the stuck one deeper, and that is a new opening.
                if(b.Shrine.Vulnerable && !open || covered && b.Shrine.Ward==null)opened=life;
                covered=b.Shrine.Ward!=null;
                open=b.Shrine.Vulnerable;
                Require(opened-life<=1.01f,"one opening took "+(opened-life));
                var (move,swing,aim)=MillProof.Answer(b.Shrine,b.Hero);
                b.Step(move,swing,aim);b.Hero.ChangeHealth(9);
            }
        }
    }
    /// <summary>His net chooses only while the door is open. It sees one habit, it learns a little, and a cut name stays quiet.</summary>
    static void Thinks()
    {
        var harm=new List<(int Head,float Harm)>();
        var used=new HashSet<string>();
        float longest=0;
        for(int n=0;n<12;n++){
            var v=MillChecks.Door();
            v.Progress.Deaths=n;v.MeetAgain();
            var shrine=v.Shrine;
            Array.Fill(v.Progress.Habits,.8f);
            shrine.Mind.Sink=(move,hit)=>{
                Require(shrine.Part==2,"the net chooses in part "+shrine.Part);
                Require(move.Seen[(Sanctuary.Plan.States+1)..].All(h=>h==0) && move.Seen[Sanctuary.Plan.States]!=0,"he sees more than one habit");
                harm.Add((move.Head,hit));
            };
            shrine.Seen=m=>{if(shrine.Part==2)used.Add(m);};
            float lost=0;int i=0;
            for(;i<60*240 && shrine.Alive;i++){
                float before=v.Hero.Hearts;
                var pad=Footwork.Careful(v,shrine);
                v.Step(Dt,pad.Move,false,attack:pad.Attack,aim:pad.Aim);
                if(v.Hero.Hearts<before){lost+=before-v.Hero.Hearts;if(Environment.GetEnvironmentVariable("QUEST_WHY")!=null)Console.WriteLine($"  net {n} {i/60f:F1}s part {shrine.Part} {shrine.Phase} at {v.Hero.Feet}");}
                v.Hero.ChangeHealth(9);
            }
            longest=Math.Max(longest,i/60f);
            Require(!shrine.Alive,$"a careful player does not win against the net: {shrine.Phase} part {shrine.Part} at {v.Hero.Feet}");
            Require(lost==0,$"a careful player lost {lost} hearts against the net, fight {n}");
            Require(v.Progress.Grudges["Aldren"].Lessons[1]>0,"he keeps no lessons");
            for(int k=0;k<60*30 && v.Locked;k++)v.Step(Dt,default,k%20==0);
            Require(Visit.Resume(v.Save()).Progress.Grudges["Aldren"].Counts.SequenceEqual(v.Progress.Grudges["Aldren"].Counts),"his lessons survive a save");
        }
        if(Environment.GetEnvironmentVariable("QUEST_WHY")!=null)Console.WriteLine($"net: longest careful fight {longest:F0} s, choices per head {string.Join(" ",harm.GroupBy(h=>h.Head).OrderBy(g=>g.Key).Select(g=>g.Count()))}");
        Require(used.Count==5,"all five moves come up: "+string.Join(", ",used));
        // A careful player stands where only one sweep is fair. Others walk about, so they meet every answer.
        var picks=new HashSet<int>();
        for(int k=0;k<12;k++)BossSchool.Meet(BossSchool.Pupils["aldren"],Sanctuary.Plan.Standard,700_000_000+k,2,m=>m.Curiosity=1,(move,_)=>picks.Add(move.Output));
        Require(picks.Count==Sanctuary.Plan.Outputs,"the net never gives some answers: "+string.Join(" ",picks.Order()));
        foreach(var (name,move) in new[]{("Reach","reach"),("False Reach","false reach"),("Sweep","sweep"),("Pillar Pull","pillar pull"),("Covering Hand","covering hand")})foreach(int part in new[]{1,2}){
            var b=new Bout(4,new(240,190),"sword",null,part);
            int others=0;
            b.Shrine.Seen=m=>{Require(m!=move,name+" comes back after it was cut");others++;};
            for(int i=0;i<60*40;i++){foreach(var arm in b.Room.Foes)(arm.Cut,arm.CutTime)=(name,9);b.Step(default);b.Hero.ChangeHealth(9);}
            Require(others>3,"he does nothing without his "+name);
        }
    }
}
