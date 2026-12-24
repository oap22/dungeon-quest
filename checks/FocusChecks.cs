using System;
using System.Linq;
using System.Numerics;

// Lock-on: the guard button turns the traveller to one foe.
static class FocusChecks
{
    static void Need(bool ok,string what){if(!ok)throw new Exception("lock-on: "+what);}
    /// <summary>A quiet room. The foes stand still, so only the traveller turns.</summary>
    static (StreetRun Hero,Inventory Gear) Room(string weapon,bool lockOn,params Vector2[] foes)
    {
        var gear=new Inventory();
        gear.Equip(gear.Find("shield"));
        if(weapon!="sword"){gear.Add(weapon);Need(gear.Equip(gear.Find(weapon)),"equip "+weapon);}
        var hero=new StreetRun{LockOn=lockOn};
        hero.EnterEncounter(new Encounter{Boundary=p=>p,Pattern=(_,_,_)=>{},Foes=foes.Select(p=>new Foe{Enemy=Middle+p,Life=3}).ToArray()},Middle,0);
        return (hero,gear);
    }
    static readonly Vector2 Middle=new(240,150);
    static void Step((StreetRun Hero,Inventory Gear) room,bool guard,Vector2 walk=default,Vector2 aim=default,int frames=1)
    {
        for(int i=0;i<frames;i++){room.Hero.Hold(guard,aim,room.Gear);room.Hero.Step(walk,false,1f/60,room.Gear);}
    }
    static int Marked(StreetRun hero)=>Array.IndexOf(hero.Fight.Foes,hero.Mark);

    public static void Run()
    {
        // The nearest foe, from every side.
        for(int i=0;i<8;i++){
            float a=i*MathF.PI/4;
            var way=new Vector2(MathF.Cos(a),MathF.Sin(a));
            var one=Room("sword",true,way*70,-way*120);
            Step(one,true);
            Need(Marked(one.Hero)==0 && one.Hero.Facing==i && one.Hero.Guarding(one.Gear),"face the nearest "+i);
            Need(one.Hero.Blocks(way,one.Gear),"block toward it "+i);
            Step(one,false);
            Need(one.Hero.Mark==null && !one.Hero.GuardHeld,"let go "+i);
        }
        // The walk circles the foe and the eyes stay on it.
        var room=Room("sword",true,new Vector2(60,0));
        Step(room,true,Vector2.UnitY,default,40);
        Need(room.Hero.Moving && room.Hero.TravelDirection==2 && room.Hero.Walks==2 && room.Hero.Facing is 0 or 7,"circle");
        // A weapon for two hands turns too, walks a little slower and never blocks.
        room=Room("hammer",true,new Vector2(0,-60));
        Step(room,true);
        Need(room.Hero.Facing==6 && !room.Hero.GuardHeld && !room.Hero.Blocks(-Vector2.UnitY,room.Gear),"two hands");
        float from=room.Hero.Travel;Step(room,true,Vector2.UnitX,default,30);float slow=room.Hero.Travel-from;
        room=Room("hammer",true,new Vector2(0,-60));
        Step(room,false,Vector2.UnitX,default,30);
        Need(Math.Abs(slow/room.Hero.Travel-StreetRun.FocusSpeed)<.02f,"two hands walk at "+slow/room.Hero.Travel);
        // One flick, one change. The stick has to come back first.
        room=Room("sword",true,new Vector2(40,0),new Vector2(40,-50),new Vector2(40,-110),new Vector2(-60,0));
        Step(room,true);
        Step(room,true,default,-Vector2.UnitY,20);Need(Marked(room.Hero)==1,"one flick");
        Step(room,true);Step(room,true,default,-Vector2.UnitY);Need(Marked(room.Hero)==2,"the second flick");
        Step(room,true);Step(room,true,default,Vector2.UnitY);Need(Marked(room.Hero)==1,"flick back");
        // With nobody on that side the stick turns the shield by hand, and the foe gets the eyes back after it.
        room=Room("sword",true,new Vector2(60,0));
        Step(room,true);Step(room,true,default,Vector2.UnitY,10);
        Need(room.Hero.Facing==2 && Marked(room.Hero)==0,"aim by hand");
        Step(room,true,default,default,2);Need(room.Hero.Facing==0,"look back");
        // Two quick presses go round the foes. A slow one takes the nearest again.
        room=Room("sword",true,new Vector2(50,0),new Vector2(0,60),new Vector2(-70,0));
        var seen=new int[4];
        for(int i=0;i<4;i++){Step(room,true,default,default,3);seen[i]=Marked(room.Hero);Step(room,false,default,default,3);}
        Need(seen.SequenceEqual(new[]{0,1,2,0}),"press again: "+string.Join(' ',seen));
        Step(room,true);Step(room,false,default,default,60);Step(room,true);Need(Marked(room.Hero)==0,"a slow press");
        // The next one follows a fall. A foe that nobody can see or reach is never marked.
        room.Hero.Fight.Foes[0].Life=0;Step(room,true);Need(Marked(room.Hero)==1,"after a fall");
        room.Hero.Fight.Foes[1].Below=true;Step(room,true);Need(Marked(room.Hero)==2,"under the ground");
        room.Hero.Fight.Unnoticed=_=>true;Step(room,true);Need(room.Hero.Mark==null,"given away");
        room=Room("sword",true,new Vector2(StreetRun.MarkRange+9,0));Step(room,true);Need(room.Hero.Mark==null,"too far");
        // Bosses aim at the feet of a traveller who stands still. A walk with a mark counts as a walk, and a turn does not.
        room=Room("sword",true,new Vector2(60,0),new Vector2(-60,0));
        Step(room,true,default,default,30);Step(room,true,default,-Vector2.UnitX,3);
        Need(Marked(room.Hero)==1 && room.Hero.Facing==4 && room.Hero.Idle>.4f,"a turn on the spot is not a step");
        Step(room,true,Vector2.UnitY,default,20);Need(room.Hero.Mark!=null && room.Hero.Idle==0,"a walk with a mark");
        // The setting turns it off, and the guard works as before.
        room=Room("sword",false,new Vector2(0,60));
        Step(room,true);Need(room.Hero.Mark==null && room.Hero.Facing==0 && room.Hero.Guarding(room.Gear),"off");
        Step(room,true,default,-Vector2.UnitX,3);Need(room.Hero.Facing==4,"off, aim by hand");
        Road();
        Door();
        Sleepers();
        Hollow();
        Flying();
        Small();
        Arms();
        Ways();
        Console.WriteLine("PASS lock-on: nearest, circle, flick, press again, two hands, hidden foes and the setting");
    }
    static void Road()
    {
        var visit=Visit.Resume(MillRoadChecks.Save(2680+150));
        visit.Hero.LockOn=true;
        while(visit.Folk==null)visit.Step(1f/60,-Vector2.UnitY,false);
        var man=visit.Folk.Band[0];
        bool early=false,marked=false;
        Need(man.Awake<0,"the strawman woke too soon for this check");
        for(int i=0;i<900 && !marked;i++){
            bool asleep=man.Awake<0;
            visit.Step(1f/60,asleep?Encounter.Unit(man.Body.Enemy-visit.Feet):Vector2.Zero,false,0,false,true);
            early|=man.Awake<0 && visit.Hero.Mark!=null;
            marked=visit.Hero.Mark==man.Body;
        }
        Need(marked && !early,"a strawman is given away, or never marked");
        Need(!Visit.Resume(visit.Save()).Save().Contains("Mark\""),"the mark is in the save");
    }
    static void Door()
    {
        // Aldren: the hand that fights is marked, and never one that holds the door.
        var visit=MillChecks.Door();
        visit.Hero.LockOn=true;
        int seen=0;
        for(int i=0;i<900 && visit.Hero.Hearts>0;i++){
            visit.Step(1f/60,Vector2.Zero,false,0,false,true);
            if(visit.Shrine.Phase==Sanctuary.Move.Wait)Need(visit.Hero.Mark==null,"marked too early");
            if(visit.Hero.Mark is not {} hand)continue;
            seen++;
            Need(Array.IndexOf(visit.Hero.Fight.Foes,hand)==visit.Shrine.Fighter,"the wrong hand");
        }
        Need(seen>200,"no hand marked");
    }
    static void Sleepers()
    {
        // A sporecap looks like a plant until it wakes.
        var visit=Visit.Resume(HallChecks.Hall("grove/7").ToJsonString());
        visit.Hero.LockOn=true;
        var pack=((RiverTrial)visit.Challenge).Pack.Pack;
        void Look(){for(int i=0;i<20;i++)visit.Step(1f/60,Vector2.Zero,false,0,false,true);}
        // Close enough for a mark, and too far to wake it.
        pack[0].Body.Enemy=visit.Feet+new Vector2(0,-90);
        Look();
        Need(Array.TrueForAll(pack,w=>w.Asleep) && visit.Hero.Mark==null,"a sleeper is given away");
        pack[0].Asleep=false;Look();
        Need(visit.Hero.Mark==pack[0].Body,"a sporecap that woke has no mark");
    }
    static void Hollow()
    {
        // Old Hollow: a stuck stitch, the open trunk or the copy that is out, and never the shut trunk.
        foreach(int part in new[]{1,2}){
            var visit=HollowChecks.Crown("sword",false);
            visit.Hero.LockOn=true;
            var fight=(HollowTrial)visit.Challenge;
            fight.Skip(part);
            int seen=0,stale=0;
            for(int i=0;i<60*40;i++){
                visit.Hero.ChangeHealth(9);
                visit.Step(1f/60,Vector2.Zero,false,0,false,true);
                if(visit.Hero.Mark is not {} mark){stale=0;continue;}
                seen++;
                int which=Array.IndexOf(visit.Hero.Fight.Foes,mark);
                bool right=which==0?fight.TrunkOpen:which==1?fight.Copy!=null:fight.Stuck!=null;
                // The mark is chosen before the fight moves on, so it can be one frame behind.
                stale=right?0:stale+1;
                Need(stale<2,$"Old Hollow, part {part}: foe {which} is marked at the wrong time");
            }
            Need(seen>30,$"Old Hollow, part {part}: no mark in 40 seconds");
        }
    }
    static void Flying()
    {
        // The Castellan: he is marked, and an arm only while it sticks in the floor.
        var visit=Visit.Trialled("keep/6","sword");
        visit.Hero.LockOn=true;
        var fight=(Castellan)visit.Challenge;
        int him=0,arms=0,stale=0;
        for(int i=0;i<60*40;i++){
            visit.Hero.ChangeHealth(9);
            // Flick to the next foe again and again.
            visit.Step(1f/60,Vector2.Zero,false,0,false,true,i%20<4?(i/20%2==0?Vector2.UnitX:-Vector2.UnitX):default);
            if(visit.Hero.Mark is not {} mark){stale=0;continue;}
            if(mark==visit.Hero.Fight.Foes[0]){him++;stale=0;continue;}
            arms++;
            stale=Array.Exists(fight.Arms,a=>a.Body==mark && a.Hold==Castellan.Hold.Stuck)?0:stale+1;
            Need(stale<2,"an arm in the air is marked");
        }
        Need(him+arms>30,"the Castellan has no mark");
    }
    static void Small()
    {
        // The smallest Unwritten stays close and never strikes. It must not take the mark from the others.
        var visit=Visit.Trialled("keep/5","sword");
        visit.Hero.LockOn=true;
        int seen=0;
        for(int i=0;i<60*30;i++){
            visit.Hero.ChangeHealth(9);
            visit.Step(1f/60,Vector2.Zero,false,0,false,true,i%20<4?(i/20%2==0?Vector2.UnitX:-Vector2.UnitX):default);
            if(visit.Hero.Mark is not {} mark)continue;
            seen++;
            Need(((RoyalTrial)visit.Challenge).Horde.Of(mark) is not HalfForgotten {Small:true},"the smallest Unwritten is marked");
        }
        Need(seen>300,"no Unwritten marked");
    }
    /// <summary>The last six weapons go where the mark is, also for a traveller who came from another side.</summary>
    static void Arms()
    {
        foreach(string weapon in new[]{"sword","needle","rapier","dawnbringer","winter","starfall"})for(int i=0;i<8;i++){
            float a=i*MathF.PI/4;
            var way=new Vector2(MathF.Cos(a),MathF.Sin(a));
            string what=weapon+" to side "+i;
            (StreetRun Hero,Inventory Gear) Ready(float far)
            {
                var room=Room(weapon,true,way*far,-way*(far+30));
                var fight=room.Hero.Fight;
                fight.Pattern=(hero,gear,_)=>{foreach(var foe in fight.Foes)if(foe.Life>0)fight.Strike(foe,hero,gear,Vector2.Normalize(foe.Enemy-hero.Feet));};
                fight.SignatureAllowed=_=>true;
                // It walks away from the mark first, so only the mark can turn it.
                Step(room,false,-way,default,6);
                Step(room,true,default,default,3);
                Need(Marked(room.Hero)==0 && room.Hero.Facing==i,"no mark for the "+what);
                return room;
            }
            // The special, while the button is held. The sword and the needle have none.
            var one=Ready(30);
            var (target,other)=(one.Hero.Fight.Foes[0],one.Hero.Fight.Foes[1]);
            target.Life=other.Life=30;
            one.Hero.RegisterWeaponHit(weapon);
            bool special=one.Hero.Special(one.Gear);
            Need(special==weapon is not ("sword" or "needle"),"special with the "+what);
            one.Hero.SpecialHeld=weapon is "starfall" or "winter";
            Step(one,true,default,default,weapon=="rapier"?1:70);
            one.Hero.SpecialHeld=false;
            if(weapon=="rapier")one.Hero.Fight.ResolveHit(one.Hero,one.Gear,way,Encounter.AttackKind.Melee,.5f);
            Step(one,true,default,default,4);
            Need(!special || target.Life<30 && other.Life==30,$"the special misses: {what}, {target.Life} and {other.Life}");
            if(weapon=="starfall"){
                var hole=one.Hero.Fight.Holes[0].At-one.Hero.Feet;
                Need(Vector2.Dot(Vector2.Normalize(hole),way)>.98f,"the hole opens beside the mark: "+what);
                continue;
            }
            // The blows, and the step in the sword's third one.
            one=Ready(30);
            target=one.Hero.Fight.Foes[0];target.Life=30;
            for(int blow=0;blow<3;blow++){
                float life=target.Life;
                var from=one.Hero.Feet;
                target.Enemy=from+way*(blow==2 && weapon=="sword"?44:30);
                one.Hero.Swing(one.Gear);
                Step(one,true,default,default,45);
                Need(target.Life<life,$"blow {blow+1} misses: {what}");
                if(blow==2 && weapon=="sword")Need(Vector2.Dot(one.Hero.Feet-from,way)>8,"the thrust steps aside: "+what);
            }
        }
        // Dawnbringer's light gives away who hides, so that one can be marked, and only for as long as it shows.
        var room=Room("dawnbringer",true,new Vector2(50,0));
        var hidden=room.Hero.Fight.Foes[0];
        room.Hero.Fight.LungeOnly=_=>true;hidden.Below=true;
        Step(room,true);Need(room.Hero.Mark==null,"one that hides is marked");
        room.Hero.RegisterWeaponHit("dawnbringer");room.Hero.Special(room.Gear);
        Step(room,true,default,default,3);Need(room.Hero.Mark==hidden,"the light shows one that cannot be marked");
        Step(room,true,default,default,90);Need(room.Hero.Mark==null,"the mark outlasts the light");
    }
    static void Ways()
    {
        // While a foe is marked, the body faces the foe. A boss that asks where the traveller goes must read Walks.
        foreach(string file in System.IO.Directory.EnumerateFiles("game","*.cs",System.IO.SearchOption.AllDirectories)){
            string text=System.IO.File.ReadAllText(file);
            Need(!text.Contains("MindPlan") || !text.Contains("ero.Facing"),file+" reads Facing where it needs Walks");
        }
    }
    /// <summary>Two saves for Lockon.command: the mill road with a sword and a shield, and a hall of the mines with the hammer.</summary>
    internal static void WriteStart(string folder)
    {
        void Write(int slot,Visit visit)=>System.IO.File.WriteAllText(System.IO.Path.Combine(folder,$"chapter-{Visit.ChapterNumber}-{slot}.json"),Visit.Resume(visit.Save()).Save());
        var mines=Visit.Resume(HallChecks.Hall("mines/4").ToJsonString());
        Need(mines.Gear.Equip(mines.Gear.Find("hammer")) && !mines.Hero.Fight.Cleared,"no hammer or no foe in the mines");
        Write(4,mines);
        // The last one is the one that Continue opens.
        Write(0,Visit.Resume(MillRoadChecks.Save(2900)));
    }
}
