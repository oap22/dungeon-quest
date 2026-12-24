using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text.Json.Nodes;

/// <summary>Finds, solid objects, the Ember Lantern, drops, chests, the trade and stacks.</summary>
static class HallChecks
{
    const float Frame=1f/60;
    static void Require(bool ok,string message){if(!ok)throw new Exception("Hall check: "+message);}
    static string Root()
    {
        var folder=new DirectoryInfo(AppContext.BaseDirectory);
        while(!File.Exists(Path.Combine(folder.FullName,"Play.command")))folder=folder.Parent;
        return folder.FullName;
    }
    /// <summary>A save with Aldren beaten and the rusty loan in hand, moved to the given place.</summary>
    static JsonNode Start()=>JsonNode.Parse("""
        {"Version":2,"Place":2,"X":240,"Y":254,"Facing":"n","Entered":true,"Known":0,"Quest":true,"Armed":true,
         "Coins":3,"Bread":0,"Potion":false,"Mill":{"Room":0,"X":240,"Y":208,"Weight":111,"Drain":72,"Map":true},"Heard":[],"MetPip":true,
         "Items":[null,null,null,null,null,null,null,null,null,null,null,null,null,null,null,null,null,null,null,null,"rusty-sword","rusty-shield","cloak"],
         "Progress":{"Victories":["Aldren"],"Spring":true,"RegionMap":true,"FirstDream":true}}
        """);
    /// <summary>The same traveller before Aldren, with the borrowed sword and shield.</summary>
    internal static JsonNode Fresh(){var save=Start();save["Progress"]=new JsonObject();return save;}
    static readonly Dictionary<string,string> needs=new(){
        ["grove/2"]="Map",["grove/4"]="Ember Lantern",["grove/5"]="Thorns",["grove/6"]="Ember Lantern",["grove/7"]="Inscription",["grove/8"]="West brazier",
        ["mines/2"]="Map",["mines/3"]="Stonebreaker",["mines/4"]="Stonebreaker",["mines/5"]="Heavy switch",["mines/6"]="Chain"};
    /// <summary>What a visitor must hold before they can stand in the hall.</summary>
    static string[] Earned(string area)=>area switch{
        "grove/0" or "grove/1" or "mines/0" or "mines/1"=>Array.Empty<string>(),
        "grove/2" or "mines/2"=>new[]{"Map"},"grove/3"=>new[]{"Map","Fountain"},
        "grove/4" or "grove/6"=>new[]{"Map","Fountain","Ember Lantern"},"grove/5"=>new[]{"Map","Fountain","Ember Lantern","Thorns"},
        "grove/7"=>new[]{"Map","Fountain","Ember Lantern","Inscription"},
        "mines/5"=>new[]{"Map","Stonebreaker","Water release","Heavy switch"},_=>new[]{"Map","Stonebreaker"}};
    internal static JsonNode Hall(string area)
    {
        var taken=Earned(area);
        var save=Start();
        save["Place"]=(int)Visit.Place.Country;save["X"]=240;save["Y"]=230;
        var progress=save["Progress"];
        progress["Area"]=area;
        string door=area.Split('/')[0];
        progress["Visited"]=new JsonArray(Enumerable.Range(0,door=="grove"?9:7).Select(i=>$"{door}/{i}")
            .Where(id=>!needs.TryGetValue(id,out string need) || taken.Contains(need)).Select(id=>(JsonNode)id).ToArray());
        progress["Taken"]=new JsonArray(taken.Select(id=>(JsonNode)(door+":"+id)).ToArray());
        if(taken.Contains("Stonebreaker"))save["Items"][0]="hammer";
        return save;
    }
    static Visit Open(JsonNode save)=>Visit.Resume(save.ToJsonString());
    static void Refuse(JsonNode save,string message)
    {
        try{Open(save);}catch(InvalidDataException){return;}
        throw new Exception("Hall check: accepted "+message);
    }
    static void Tick(Visit v,Vector2 move=default,bool talk=false,int frames=1)
    {
        for(int i=0;i<frames;i++)v.Step(Frame,move,talk && i==0);
    }
    static void Walk(Visit v,Vector2 goal)
    {
        for(int i=0;i<600 && Vector2.Distance(v.Feet,goal)>1.2f;i++)Tick(v,v.Steer(v.Feet,goal));
        Require(Vector2.Distance(v.Feet,goal)<=1.2f,"walk to "+goal+" stopped at "+v.Feet);
    }

    internal static void Run()
    {
        Require(Visit.UnnamedObjects().Length==0,"silent objects "+string.Join(", ",Visit.UnnamedObjects()));
        Trade();Stacks();Lantern();Arrows();Drops();Chests();Solids();Shapes();Fair();Relics();
        Console.WriteLine("PASS named finds, trade, stacks, lantern recharge, drops, gold chests and solid hall objects");
        var (fights,puzzles)=Visit.ProveRooms(Start().ToJsonString());
        Console.WriteLine($"PASS {fights} fights lock their doors, {puzzles} puzzles stay open, deaths clear drops, only minibosses stay beaten");
    }

    static void Trade()
    {
        foreach(string place in new[]{"hands","bag","chest","full bag"}){
            var save=Start();
            var progress=save["Progress"];
            progress["Temper"]=new JsonObject{["rusty-sword"]=1};
            var items=save["Items"].AsArray();
            if(place!="hands"){items[20]=null;items[21]=null;}
            if(place=="bag"){items[4]="rusty-sword";items[7]="rusty-shield";}
            if(place is "chest" or "full bag")progress["Chest"]=new JsonArray("rusty-sword","rusty-shield");
            var v=Open(save);
            Require(v.CanTrade && v.Armed && !v.Progress.Traded,"old save offers the trade");
            if(place=="full bag")Array.Fill(v.Gear.Slots,"apple",0,Inventory.BagSize);
            v.Trade();v.Trade();
            Require(v.Progress.Traded && v.Armed && !v.CanTrade,"traded from "+place);
            Require(v.Progress.Temper.Count==1 && v.Progress.Temper["sword"]==1,"temper from "+place);
            var all=v.Gear.Slots.Concat(v.Progress.Chest).ToArray();
            Require(all.Count(id=>id=="sword")==1 && all.Count(id=>id=="shield")==1 && !all.Any(id=>id?.StartsWith("rusty")==true),"one pair from "+place);
            Require((v.Gear.Item(20)=="sword")==(place=="hands") && (v.Gear.Item(21)=="shield")==(place=="hands"),"hands after "+place);
            if(place=="bag")Require(v.Gear.Item(4)=="sword" && v.Gear.Item(7)=="shield","same bag cells");
            if(place=="chest")Require(v.Progress.Chest.Count==0 && v.Gear.Item(0)=="sword","chest pair reaches the bag");
            if(place=="full bag"){Require(v.Progress.Chest.Count==2,"full bag keeps the pair in the chest");continue;}
            v=Visit.Resume(v.Save());
            Require(v.Progress.Traded && v.Armed && v.Progress.Temper["sword"]==1,"trade reload from "+place);
            var forged=JsonNode.Parse(v.Save());
            forged["Progress"]["Traded"]=false;
            Refuse(forged,"a warrior pair without the trade");
        }
        var early=Start();
        early["Progress"]=new JsonObject();
        Require(!Open(early).CanTrade,"no trade before Aldren");
        early["Progress"]["Traded"]=true;
        early["Items"][20]="sword";early["Items"][21]="shield";
        Refuse(early,"a trade before Aldren");
        Require(Inventory.Description("rusty-sword").StartsWith("Damage 1.") && Inventory.Description("sword").StartsWith("Damage 2."),"damage texts");
        Require(WeaponCombat.For("sword").Damage==1 && WeaponCombat.For("rusty-sword").Damage==.5f,"engine damage");
    }

    static void Stacks()
    {
        var bag=new Inventory{Slots=new string[Inventory.SlotCount]};
        bag.Slots[3]=bag.Slots[6]=bag.Slots[9]="potion";
        Require(bag.StackHead("potion")==3 && bag.Count("potion")==3,"first potion shows the stack");
        Require(bag.StackHead("potion",9)==9 && bag.StackHead("potion",4)==3,"a moved stack stays where it was put");
        Require(bag.ConsumePotion() && bag.Count("potion")==2 && bag.StackHead("potion",3)==6,"drinking shrinks the stack");
        Require(bag.StackHead("bread")==-1 && !Inventory.Stacks("sword"),"only equal food and potions stack");
    }

    static void Lantern()
    {
        foreach(string area in new[]{"grove/4","grove/7"}){
            var save=Hall(area);
            // Clear of the brambles, which answer the same button.
            if(area=="grove/4"){save["X"]=280;save["Y"]=110;}
            var v=Open(save);
            var trial=(RiverTrial)v.Challenge;
            var foe=v.Hero.Fight.Foes[0];
            // Shield the check from the foe's blows, but let it act.
            bool copies=area=="grove/4";
            // Sleepers have to be woken first.
            foreach(var one in trial.Pack.Pack)one.Asleep=false;
            // A rootling only does what the hero does, so there the hero swings now and then.
            int beat=0;
            void Step(bool talk=false){v.Hero.ChangeHealth(3);v.Step(Frame,default,talk,attack:copies && ++beat%70==0);}
            Require(v.Target=="Ember Lantern","lantern prompt "+area);
            Step(true);
            Require(trial.Staggered(0) && trial.Recharge>5.9f && v.Target!="Ember Lantern","light staggers "+area);
            Step(true);
            Require(trial.Recharge<6,"no second flash");
            int still=0,longest=0,uses=1;
            bool struck=false;
            for(int i=0;i<60*14;i++){
                var before=foe.Enemy;
                float charge=trial.Recharge;
                Step(true);
                if(trial.Recharge>charge)uses++;
                bool idle=foe.Attack<=0 && Vector2.Dot(foe.Enemy-before,v.Feet-before)<=0;
                still=idle?still+1:0;
                longest=Math.Max(longest,still);
                struck|=foe.Attack>0;
            }
            Require(struck,"foe attacks again "+area);
            Require(copies || longest<=90,$"foe idle for {longest} frames in {area}");
            Require(uses is 2 or 3,"recharge allows one flash in six seconds, saw "+uses);
        }
        var duel=Open(Hall("grove/5"));
        Tick(duel,talk:true);
        var knight=(RiverTrial)duel.Challenge;
        Require(knight.Opening>2 && !knight.Staggered(0),"lantern still opens the knight");
    }

    static void Arrows()
    {
        foreach(var (way,facing) in new[]{(new Vector2(70,0),0),(new Vector2(0,60),2),(new Vector2(-70,0),4),(new Vector2(0,-60),6)}){
            var v=Open(Hall("grove/6"));
            Walk(v,new(120,150));
            var archer=v.Hero.Fight.Foes[0];
            archer.Enemy=v.Feet+way;archer.Attack=0;
            v.Hero.Fight.Shot=null;
            float life=archer.Life;
            bool shot=false,back=false;
            // One archer at a time makes the arrow easy to follow.
            foreach(var other in v.Hero.Fight.Foes.Skip(1))other.Life=0;
            for(int i=0;i<900 && archer.Life==life;i++){
                v.Step(Frame,default,false,guard:true,aim:way);
                var bolt=v.Hero.Fight.Shot;
                if(bolt!=null){shot=true;back|=bolt.Reflected;}
                if(archer.Attack>0){
                    // Body, bow and arrow share one direction, and it points at the hero.
                    var aim=((RiverTrial)v.Challenge).Aim(0);
                    // It may aim one step to the side of the hero, never farther.
                    var gap=v.Feet-archer.Enemy;
                    Require(Vector2.Dot(aim,gap)>0 && Math.Abs(aim.X*gap.Y-aim.Y*gap.X)<=Wit.Lead+1,"archer looks away, facing "+facing);
                }
            }
            Require(shot && back && archer.Life<life && v.Hero.Hearts==3,"shield returns the arrow, facing "+facing);
        }
        foreach(var (relic,area,cost) in new[]{(false,"mines/2",1f),(true,"mines/2",.5f),(true,"grove/6",1f)}){
            var v=Open(Hall(area));
            if(relic){v.Progress.Taken.Add("mines:Relic of Flame");v.EnterHall();}
            v.Hero.Fight.Foes[0].Life=0;
            v.Hero.Fight.Shot=null;
            Require(v.Hero.Fight.ShotHearts==cost,"shot cost in "+area);
            v.Hero.Fight.ResolveHit(v.Hero,v.Gear,Vector2.UnitX,Encounter.AttackKind.Projectile,v.Hero.Fight.ShotHearts);
            Require(v.Hero.Hearts==3-cost,"Relic of Flame in "+area);
        }
    }

    static void Drops()
    {
        var v=Open(Hall("grove/1"));
        int hearts=0,coins=0;
        const int rounds=300;
        for(int round=0;round<rounds;round++){
            v.Progress.Spoils.Clear();
            v.DropSpoils(0,new(240,126));
            foreach(var drop in v.Progress.Spoils.Values){
                if(drop.Gold)coins++;else hearts++;
                Require(v.Clear(new(drop.X,drop.Y),true)==new Vector2(drop.X,drop.Y),"drop inside the plinth");
            }
        }
        Require(hearts is >80 and <125,"about one heart in three, saw "+hearts);
        int normal=v.HeartOdds;
        v.Hero.ChangeHealth(-2);
        int hurt=v.HeartOdds;
        v.Progress.Taken.Add("grove:Relic of Growth");
        Require(normal==34 && hurt>=70 && v.HeartOdds>hurt,"heart odds");

        // Every hall that carries a coin pays it once, across reloads and new visits.
        int payers=0;
        foreach(string area in new[]{"grove/1","grove/4","grove/6","grove/7","mines/1","mines/2","mines/3","mines/4","mines/5"}){
            if(!Visit.CarriesCoin(area+":0"))continue;
            payers++;
            var room=Open(Hall(area));
            int purse=room.Coins;
            var foe=room.Hero.Fight.Foes[0];
            room.Hero.Fight.Foes[0].Life=.01f;
            foe.Enemy=new(150,200);
            room.DropSpoils(0,foe.Enemy);
            foreach(var other in room.Hero.Fight.Foes)other.Life=0;
            Require(room.Progress.Spoils.ContainsKey(area+":0"),"coin on the floor "+area);
            room=Visit.Resume(room.Save());
            Require(room.Progress.Spoils.ContainsKey(area+":0") && room.Coins==purse,"coin survives a reload");
            foreach(var other in room.Hero.Fight.Foes)other.Life=0;
            var drop=room.Progress.Spoils[area+":0"];
            if(area=="grove/4")ClearMaze(room);
            Walk(room,new(drop.X,drop.Y));
            Require(room.Coins==purse+1 && room.Progress.Purse.Contains(area+":0"),"coin gathered "+area);
            room=Visit.Resume(room.Save());
            room.DropSpoils(0,new(150,200));
            Require(!room.Progress.Spoils.ContainsKey(area+":0"),"coin farmed "+area);
            var forged=JsonNode.Parse(room.Save());
            forged["Coins"]=purse+2;
            Refuse(forged,"an unearned coin");
        }
        Require(payers>=3,"too few coins in Chapter II, "+payers);
        var bad=Hall("grove/1");
        bad["Progress"]["Spoils"]=new JsonObject{["grove/8:0"]=new JsonObject{["Hall"]="grove/8",["X"]=200,["Y"]=200,["Gold"]=true}};
        Refuse(bad,"a coin from a guardian");
    }

    static void Chests()
    {
        foreach(string area in new[]{"grove/3","mines/2"}){
            var save=Hall(area);
            save["Progress"]["Clears"]=new JsonArray(area);
            var v=Open(save);
            var chest=v.HoardAt.Value;
            int purse=v.Coins;
            Walk(v,chest+new Vector2(-30,6));
            Require(v.Target=="Open chest" && v.Ground(chest)!=chest,"solid chest "+area);
            Tick(v,talk:true);
            Require(v.Coins==purse+Visit.HoardGold && v.HoardOpen,"chest pays "+area);
            Tick(v,talk:true);
            v=Visit.Resume(v.Save());
            Tick(v,talk:true);
            Require(v.Coins==purse+Visit.HoardGold && v.Target!="Open chest","chest opens once "+area);
        }
        var early=Hall("mines/2");
        var guarded=Open(early);
        Require(!guarded.AtHoard,"chest waits for the fight");
    }

    // A rootling digs below the hedges, so nothing on the floor stops it there.
    static bool Under(Visit v)=>((RiverTrial)v.Challenge).Pack?.Pack[0].Buried==true;
    static int ClearMaze(Visit v)
    {
        int burnt=0;
        while(((RiverTrial)v.Challenge).Maze(v.Feet) is Vector2 stand){
            Walk(v,stand);
            Require(v.Target=="Burn the brambles","bramble prompt at "+v.Feet);
            Tick(v,talk:true);
            Require(v.Burnt==++burnt,"bramble burns");
        }
        return burnt;
    }

    /// <summary>Reports from the playtest of 2026-12-21: foes that could not be beaten, dodged or escaped.</summary>
    static void Fair()
    {
        // Every hidden dungeon: a warned player can step off each mark, and a sword can win.
        int rooms=0;
        foreach(string area in Visit.SecretRooms()){
            var dodge=Visit.Trialled(area,"sword");
            // The bosses fight in their own way. BoutChecks plays them.
            if(dodge.Challenge is Bout){rooms++;continue;}
            var trial=(SecretTrial)dodge.Challenge;
            var foes=dodge.Hero.Fight.Foes;
            if(foes.Length==0)continue;
            rooms++;
            var way=Vector2.Zero;
            for(int i=0;i<60*25;i++){
                int k=Array.FindIndex(foes,f=>f.Life>0 && f.Attack>SecretTrial.Rested);
                // Pick one side when the mark settles, and keep to it until the blow lands.
                if(k<0 || foes[k].Attack>SecretTrial.Settled)way=Vector2.Zero;
                else if(way==Vector2.Zero){
                    var line=Vector2.Normalize(foes[k].Enemy-dodge.Feet+new Vector2(.01f,0));
                    way=new(-line.Y,line.X);
                    if(Vector2.Dot(way,new Vector2(240,145)-dodge.Feet)<0)way=-way;
                }
                float before=dodge.Hero.Hearts;
                Tick(dodge,way);
                Require(dodge.Hero.Hearts>=before,$"a dodged blow hurts in {area}, {Vector2.Distance(dodge.Feet,trial.Mark(Math.Max(0,k))):F0} px from the mark, reach {trial.Reach}, frame {i}");
            }
            Require(dodge.Hero.Hearts==3,"a dodged blow still hurts in "+area);
            var win=Visit.Trialled(area,"sword");
            trial=(SecretTrial)win.Challenge;foes=win.Hero.Fight.Foes;
            for(int i=0;i<60*60 && !win.Hero.Fight.Cleared;i++){
                win.Hero.ChangeHealth(3);
                var foe=foes.Where(f=>f.Life>0).MinBy(f=>Vector2.Distance(f.Enemy,win.Feet));
                var gap=foe.Enemy-win.Feet;
                win.Step(Frame,gap.Length()>24?Vector2.Normalize(gap):default,false,attack:gap.Length()<38 && win.Hero.SwingTime<=0,aim:gap);
            }
            Require(win.Hero.Fight.Cleared,"no way to win in "+area);
        }
        Require(rooms>=30,"hidden rooms checked, "+rooms);
        // The Ember Lantern works in there too.
        var court=Visit.Trialled("thorncourt/1","sword");
        court.Progress.Taken.Add("grove:Ember Lantern");
        Require(court.Target=="Ember Lantern","lantern in the Court of Thorns");
        Tick(court,talk:true);
        Require(((SecretTrial)court.Challenge).Dazed(0) && court.Target=="","lantern stuns there");

        // A rootling at the hero's feet never holds them. A second is enough to leave the ring.
        var maze=Hall("grove/4");
        maze["X"]=453;maze["Y"]=180;
        var v=Open(maze);
        foreach(var way in new[]{Vector2.UnitX,-Vector2.UnitX,Vector2.UnitY,-Vector2.UnitY}){
            v=Open(maze);
            var root=((RiverTrial)v.Challenge).Pack.Pack[0];
            foreach(var other in v.Hero.Fight.Foes.Skip(1))other.Life=0;
            root.Body.Enemy=v.Feet;root.Rest=0;
            Tick(v);Tick(v);
            Require(root.Warning,"rootling warns");
            int frames=0;
            for(;root.Warning && frames<120;frames++)Tick(v,frames<21?default:way);
            Require(frames>=60 && v.Hero.Hearts==3 && Vector2.Distance(v.Feet,root.Body.Enemy)>Wilds.BurstReach,$"pinned by a rootling, {frames} frames, way {way}");
        }

        // The number on the lantern is true in every room, the knight's as well.
        foreach(string area in new[]{"grove/5","grove/6"}){
            v=Open(Hall(area));
            var trial=(RiverTrial)v.Challenge;
            Tick(v,talk:true);
            int wait=0;
            while(trial.Recharge>0 && wait<900){v.Hero.ChangeHealth(3);v.Hero.Fight.HitStop=0;Tick(v);wait++;}
            Require(wait is >=355 and <=370,$"lantern took {wait/60f:F1} s in {area}");
        }
        // The last brambles burn from a few steps away, even before the fight is over.
        maze["X"]=60;maze["Y"]=145;
        v=Open(maze);
        Require(v.Target=="Burn the brambles","last brambles out of reach");
        Tick(v,talk:true);
        Require(v.Has("Thorns") && v.LockedIn,"last brambles burn in the fight");
        Console.WriteLine($"PASS {rooms} hidden fights can be dodged and won, rootlings let go, lantern takes 6 seconds");
    }

    static void Relics()
    {
        var save=Hall("grove/1");
        save["Progress"]["Taken"]=new JsonArray("grove:Map");
        var v=Open(save);
        Require(v.Boon=="Relic of Spring" && !v.Choose("Relic of Growth"),"only owned relics");
        v.Hero.ChangeHealth(-2);
        foreach(var foe in v.Hero.Fight.Foes)foe.Life=0;
        Tick(v);
        Require(v.Hero.Hearts==2,"Relic of Spring heals a cleared room");
        v.Progress.Taken.Add("grove:Relic of Growth");v.Progress.Taken.Add("mines:Relic of Flame");
        Require(v.Boon=="Relic of Flame" && v.Flame && !v.Growth && !v.SpringBoon,"the newest relic works first");
        foreach(string relic in v.Boons()){
            Require(v.Choose(relic) && v.Boon==relic,"choose "+relic);
            Require(new[]{v.Flame,v.Growth,v.SpringBoon}.Count(on=>on)==1,"one relic at a time");
        }
        var bad=Hall("grove/1");
        bad["Progress"]["Boon"]="Relic of Flame";
        Refuse(bad,"a relic that was never found");
        Console.WriteLine("PASS one relic at a time, Spring heals, saves keep the choice");
    }

    /// <summary>A hall, or one of the side rooms behind it.</summary>
    internal static JsonNode Side(string area)
    {
        var room=Hall(area);
        if(int.Parse(area.Split('/')[1])>8){
            room["Items"][0]=null;
            var progress=room["Progress"].AsObject();
            progress["Visited"].AsArray().Add(area);
            progress["Opened"]=new JsonArray("grove/11","grove/13");
            progress["Taken"]=new JsonArray(new[]{"Map","Fountain","Ember Lantern","Thorns","West brazier","Inscription","East brazier"}.Select(id=>(JsonNode)("grove:"+id)).ToArray());
            foreach(string more in new[]{"grove/2","grove/4","grove/5","grove/6","grove/7"})if(!progress["Visited"].AsArray().Any(n=>(string)n==more))progress["Visited"].AsArray().Add(more);
        }
        return room;
    }

    static void Shapes()
    {
        // The labyrinth: nobody passes the brambles without the fire, and every hedge holds.
        var save=Hall("grove/4");
        save["X"]=472;save["Y"]=145;
        save["Progress"]["Clears"]=new JsonArray("grove/4");
        var maze=Open(save);
        for(int i=0;i<900;i++)Tick(maze,maze.Steer(maze.Feet,new(8,145)));
        Require(maze.Feet.X>220,"slipped through the thorns to "+maze.Feet);
        for(int i=0;i<500;i++)Tick(maze,-Vector2.UnitX);
        Require(maze.Feet.X>220,"pushed through the thorns to "+maze.Feet);
        Require(ClearMaze(maze)==2,"two brambles");
        Walk(maze,maze.Reach);
        Tick(maze,talk:true);
        Require(maze.Has("Thorns"),"the west door burns free");
        // After that the path stays open for good.
        maze=Visit.Resume(maze.Save());
        Walk(maze,new(472,145));Walk(maze,new(8,145));
        Require(((RiverTrial)maze.Challenge).Maze(maze.Feet)==null,"brambles grow back");

        // Every shape leaves the doors, the object and the drops free.
        foreach(string area in Visit.Layouts.Keys){
            var room=Side(area);
            if(area=="mines/7"){room["Progress"]["Visited"].AsArray().Add(area);room["Progress"]["Opened"]=new JsonArray(area);}
            room["Progress"]["Clears"]=new JsonArray(area);
            var v=Open(room);
            if(v.Challenge is RiverTrial)ClearMaze(v);
            // Nobody can come in from the west while its brambles stand.
            if(v.Brambles)v.Progress.Taken.Add("grove:Thorns");
            foreach(var door in new Vector2[]{new(240,Arena.Bottom-22),new(240,Arena.Top+23),new(Arena.Right-24,145),new(Arena.Left+24,145)})
                Require(v.Clear(door,true)==door,"arrival blocked in "+area+" at "+door);
            for(int x=Arena.Left+4;x<Arena.Right;x+=16)for(int y=Arena.Top+4;y<Arena.Bottom;y+=16){
                var free=v.Clear(new(x,y),true);
                Require(v.Solids(true).All(s=>!s.Holds(free)),$"no free ground beside {x},{y} in {area}");
            }
        }
        // Shelves stop arrows.
        var hall=Open(Hall("grove/6"));
        foreach(var foe in hall.Hero.Fight.Foes)foe.Enemy=new(470,250);
        hall.Hero.Fight.Shot=new Bolt{Position=new(240,30),Direction=Vector2.UnitY};
        for(int i=0;i<30;i++)hall.Hero.Fight.Shot?.Advance(hall.Hero.Fight,hall.Hero,hall.Gear,Frame);
        Require(hall.Hero.Fight.Shot==null,"arrow flies through a shelf");
        Stones();
        // Bigger groups fight in the Sanctum. The Foundry and the knight stay as they were.
        foreach(var (area,count) in new[]{("grove/1",3),("grove/4",3),("grove/5",1),("grove/6",2),("grove/7",3),("mines/2",1)})
            Require(Open(Hall(area)).Hero.Fight.Foes.Length==count,"group in "+area);
        Console.WriteLine("PASS Sanctum shapes, thorn labyrinth, shelves as cover and enemy groups");
    }

    static void Stones()
    {
        Visit Stair(bool crown){
            var save=Hall("grove/1");
            var progress=save["Progress"].AsObject();
            save["X"]=240;save["Y"]=157;
            progress["Area"]="grove/14";
            progress["Visited"]=new JsonArray(Enumerable.Range(0,15).Where(i=>i is not (11 or 13) && (i!=8 || crown)).Select(i=>(JsonNode)("grove/"+i)).ToArray());
            progress["Taken"]=new JsonArray(new[]{"Map","Fountain","Ember Lantern","Thorns","West brazier","Inscription","East brazier"}.Select(id=>(JsonNode)("grove:"+id)).ToArray());
            progress["Clears"]=new JsonArray("grove/14");
            return Open(save);
        }
        // Every order but one keeps the door shut.
        int opened=0;
        for(int code=0;code<256;code++){
            var order=new[]{code&3,code>>2&3,code>>4&3,code>>6&3};
            if(order.Distinct().Count()<4)continue;
            var v=Stair(false);
            foreach(int stone in order){Walk(v,new(240,157));Walk(v,RiverTrial.Stones[stone].At);}
            if(!v.PassageOpen("grove/8"))continue;
            opened++;
            Require(Visit.Resume(v.Save()).PassageOpen("grove/8"),"a solved puzzle stays solved after a reload");
            Require(order.SequenceEqual(new[]{0,1,2,3}),"wrong order opens the last door");
        }
        Require(opened==1,"the right order opens the last door");
        Require(Stair(true).PassageOpen("grove/8"),"the last door stays open after the Crown");
        // The way in and out never touches a stone.
        for(int y=Arena.Top;y<=Arena.Bottom;y++)Require(RiverTrial.StoneAt(new(240,y))<0,"stone on the straight path");
        foreach(var (name,at) in RiverTrial.Stones)Require(Stair(false).Clear(at)==at,"no room to stand on "+name);
        // During the fight the stones sleep.
        var fight=Hall("grove/1");
        fight["Progress"]["Area"]="grove/14";
        fight["Progress"]["Visited"]=new JsonArray(Enumerable.Range(0,15).Where(i=>i is not (8 or 11 or 13)).Select(i=>(JsonNode)("grove/"+i)).ToArray());
        fight["Progress"]["Taken"]=new JsonArray(new[]{"Map","Fountain","Ember Lantern","Thorns","West brazier","Inscription","East brazier"}.Select(id=>(JsonNode)("grove:"+id)).ToArray());
        fight["X"]=286;fight["Y"]=196;
        var busy=Open(fight);
        Tick(busy);
        Require(busy.LockedIn && ((RiverTrial)busy.Challenge).Woken==0,"a stone wakes during the fight");
        Console.WriteLine("PASS four stones of the Heart Stair open the last door in one order only");
    }

    static void Solids()
    {
        foreach(string area in new[]{"grove/1","grove/2","grove/3","grove/4","grove/5","grove/6","grove/7","mines/1","mines/2","mines/3","mines/4","mines/5"}){
            // Only a mechanism or a chest stands during a fight.
            bool fight=area is "grove/4" or "grove/6" or "grove/7" or "mines/2" or "mines/3" or "mines/4" or "mines/5";
            var save=Hall(area);
            // Stand in the middle of the object, as an older save could.
            save["X"]=240;save["Y"]=126;
            var cleared=save.DeepClone();
            cleared["Progress"]["Clears"]=new JsonArray(area);
            var v=Open(cleared);
            Require(v.Solids().All(s=>!s.Holds(v.Feet)) && v.Ground(v.Feet)==v.Feet,"save left inside "+area);
            Require(v.Ground(v.Spot)!=v.Spot,"object is not solid in "+area);
            // Every door side and the interact spot can be reached on foot.
            ClearMaze(v);
            foreach(var goal in new Vector2[]{new(240,Arena.Top+8),new(Arena.Right-8,145),new(240,Arena.Bottom-8),v.Brambles?new(24,145):new(Arena.Left+8,145),v.Reach})
                Walk(v,goal);
            Require(Vector2.Distance(v.Feet,v.Spot)<34 && v.Target!="","no reach in "+area);
            if(!fight)continue;
            v=Open(save);
            var foes=v.Hero.Fight.Foes;
            foreach(var foe in foes)Require(v.Clear(foe.Enemy)==foe.Enemy,"foe starts inside "+area);
            // Put the object between the hero and the foe. The foe must come around it.
            foreach(var start in new Vector2[]{new(240,150),new(290,126)}){
                v=Open(save);
                var lead=v.Hero.Fight.Foes[0];
                // One foe alone, so no other can push the hero away.
                foreach(var other in v.Hero.Fight.Foes.Skip(1))other.Life=0;
                if(v.Challenge is RiverTrial {Pack:{} pack})pack.Pack[0].Asleep=false;
                Walk(v,start);
                lead.Enemy=v.Ground(start.Y>140?new(240,60):new(170,126));
                bool blocked=!v.ClearWay(lead.Enemy,v.Feet),acted=false;
                for(int i=0;i<60*9;i++){
                    v.Hero.ChangeHealth(3);
                    Tick(v);
                    Require(Under(v) || v.Solids().All(s=>!s.Holds(lead.Enemy)),"foe walked into the object in "+area);
                    // Dust drifts around things. Every other attack needs a clear line.
                    acted|=lead.Attack>0 && (area=="grove/7" || v.ClearWay(lead.Enemy,v.Feet));
                }
                Require(acted,$"foe is stuck behind the object in {area}, blocked {blocked}, at {lead.Enemy}, hero {v.Feet}");
            }
        }
        Require(!Open(Hall("grove/5")).Furnished,"the knight's floor stays open");
    }
}
