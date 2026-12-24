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
    internal static void Run()
    {
        Careful();
        Warnings();
        Standing();
        Learns();
        Waits();
        Blades();
        Console.WriteLine("PASS Aldren: fair warnings in all parts, four moves, one habit, a door that stays held and a careful win");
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
            Sanctuary.Scratch? line=null;Sanctuary.Swath? dust=null;Sanctuary.Shade? shade=null;
            b.Shrine.Seen=m=>{moves.Add(part+m);move=m;shown=0;line=null;dust=null;shade=null;};
            var way=Vector2.Zero;
            for(int i=0;i<60*40;i++){
                if(i%40==0)way=random.Next(3)==0?Vector2.Zero:Vector2.Normalize(new Vector2(random.Next(-9,10),random.Next(-9,10))+new Vector2(.1f));
                float before=b.Hero.Hearts;
                var feet=b.Hero.Feet;
                b.Step(way);
                if(b.Shrine.Line is {} a){if(line?.Open==true && !a.Open)shown=0;line=a;}
                if(b.Shrine.Dust is {} d)dust=d;
                if(b.Shrine.Shadow is {} s)shade=s;
                shown+=Dt;
                if(b.Hero.Hearts>=before)continue;
                blows++;
                float need=(part==1?1.4f:1.12f)-Dt*3;
                Require(shown>=need,$"{move} hit after only {shown:F2} s");
                bool fair=move switch{
                    "reach" or "false reach"=>line is {Open:false} l && LongReach.Gap(feet,l.From,l.To)<l.HalfWidth+3,
                    "sweep"=>dust is {} w && (feet.X-w.X0)*(feet.X-w.X1)<=60,
                    _=>shade is {} z && new Vector2(feet.X-z.Center.X,(feet.Y-z.Center.Y)/Sanctuary.Shade.Flat).Length()<z.Radius+3};
                Require(fair,$"{move} hit outside its warning at {feet}");
                b.Hero.ChangeHealth(9);
            }
        }
        Require(blows>100,"the walkers were hardly hit: "+blows);
        Require(moves.SetEquals(new[]{"1reach","1sweep","2reach","2false reach","2sweep","2pillar pull"}),"the moves of each part: "+string.Join(", ",moves));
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
            float opened=8;bool open=false;
            for(int i=0;i<60*60 && b.Shrine.Part<3;i++){
                float life=b.Room.Foes.Skip(2).Sum(f=>f.Life);
                if(b.Shrine.Vulnerable && !open)opened=life;
                open=b.Shrine.Vulnerable;
                Require(opened-life<=1.01f,"one opening took "+(opened-life));
                var (move,swing,aim)=MillProof.Answer(b.Shrine,b.Hero);
                b.Step(move,swing,aim);b.Hero.ChangeHealth(9);
            }
        }
    }
}
