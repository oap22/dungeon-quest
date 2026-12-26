using System.Linq;
using System;
using System.Numerics;

static class WeaponChecks
{
    static void Check(bool ok,string label){if(!ok)throw new Exception("Weapon check: "+label);}
    static (StreetRun Hero,Inventory Gear,Foe Target) Setup(string weapon,float distance=40)
    {
        var hero=StreetRun.Dungeon();var gear=new Inventory();Array.Fill(gear.Slots,"");
        gear.Slots[Inventory.WeaponSlot]=weapon;
        var target=new Foe{Enemy=hero.Feet+new Vector2(distance,0),Life=12};
        hero.EnterEncounter(new Encounter{Foes=new[]{target},Boundary=Visit.FloorPoint},new Vector2(120,140),0);
        target.Enemy=hero.Feet+new Vector2(distance,0);
        return(hero,gear,target);
    }
    static void Tick(StreetRun h,Inventory g,int count,bool specialHeld)
    {h.SpecialHeld=specialHeld;for(int i=0;i<count;i++)h.Step(Vector2.Zero,false,1f/60,g);}

    /// <summary>A foe that stands still, with the campaign's gates around it.</summary>
    static (StreetRun Hero,Inventory Gear,Foe Target) Still(string weapon,float distance,params Foe[] others)
    {
        var(h,g,t)=Setup(weapon,distance);
        var fight=h.Fight;
        fight.Foes=[t,..others];
        fight.Pattern=(hero,gear,_)=>{foreach(var foe in fight.Foes)if(foe.Life>0)fight.Strike(foe,hero,gear,Vector2.Normalize(foe.Enemy-hero.Feet));};
        fight.SignatureAllowed=_=>true;fight.Movable=_=>true;
        return(h,g,t);
    }
    static float Near(float value)=>MathF.Round(value,3);
    static void Arms()
    {
        // Rusty sword: weak, but not against a kind that has killed you.
        var(h,g,t)=Still("rusty-sword",28);
        h.Fight.KindOf=_=>"Briarwolf";
        h.Swing(g);Tick(h,g,25,false);Check(t.Life==11.5f,"rusty cut");
        h.Grudges=new(){"Briarwolf"};
        h.Swing(g);Tick(h,g,25,false);Check(t.Life==10.25f,"a kind that killed you");

        // Fang: patience pays once.
        foreach(var (wait,hit) in new[]{(10,1f),(65,2f),(125,3f)}){
            (h,g,t)=Still("fang",28);
            Tick(h,g,wait,false);h.Swing(g);Tick(h,g,25,false);
            Check(t.Life==12-hit,"patience "+wait);
            t.Enemy=h.Feet+new Vector2(28,0);h.Swing(g);Tick(h,g,25,false);
            Check(t.Life==11-hit,"patience is spent");
        }
        (h,g,t)=Still("fang",60);
        Tick(h,g,125,false);
        for(int i=0;i<8;i++)h.Step(Vector2.UnitX,false,1f/60,g);
        Check(h.StillTime<.1f,"a step starts the wait again");

        // Thornlash: strong at the tip, weak up close.
        foreach(var (far,hit) in new[]{(28f,.325f),(45f,.65f),(80f,1.04f)}){
            (h,g,t)=Still("thornlash",far);
            h.Swing(g);Tick(h,g,30,false);
            Check(Near(12-t.Life)==hit,"whip at "+far);
        }
        (h,g,t)=Still("thornlash",80);t.Life=3;
        h.Special(g);Tick(h,g,1,false);
        Check(Vector2.Distance(t.Enemy,h.Feet)<34 && h.Tangled,"a small foe comes to you");
        h.Swing(g);Check(h.SwingTime==0,"the whip holds on");
        Tick(h,g,32,false);h.Swing(g);Check(h.SwingTime>0,"the whip lets go");
        (h,g,t)=Still("thornlash",80);h.Fight.Movable=_=>false;
        var stood=t.Enemy;h.Special(g);Tick(h,g,1,false);
        Check(t.Enemy==stood && Vector2.Distance(t.Enemy,h.Feet)<34,"you go to a big one");

        // Axe: throws, and a crash hurts both.
        var wall=new Foe{Life=6};
        (h,g,t)=Still("axe",28,wall);wall.Enemy=h.Feet+new Vector2(70,0);
        h.Swing(g);Tick(h,g,45,false);
        Check(Near(t.Life)==9.75f && wall.Life==5.5f,"a crash hurts both");
        (h,g,t)=Still("axe",28);h.Fight.KindOf=_=>"Rootling";
        h.Swing(g);Tick(h,g,45,false);
        Check(Near(t.Life)==9.375f && t.Enemy.X-h.Feet.X>65,"wood splits and flies");
        (h,g,t)=Still("axe",28);h.Fight.Movable=_=>false;
        stood=t.Enemy;h.Swing(g);Tick(h,g,45,false);
        Check(t.Life==10.25f && Vector2.Distance(t.Enemy,stood)<1,"a guardian is not thrown");

        // Hammer: on the beat it pulls, off the beat it doesn't.
        foreach(bool beat in new[]{true,false}){
            var far=new Foe{Life=6};
            (h,g,t)=Still("hammer",28,far);far.Enemy=h.Feet+new Vector2(-10,60);
            Tick(h,g,beat?60:30,false);h.Swing(g);
            Check(h.OnBeat==beat,"beat window");
            Tick(h,g,45,false);
            Check(far.Life==(beat?4:6) && t.Life==10,"pull on beat "+beat);
        }

        // Maul: full heat hurts, the burst lets it out and leaves fire.
        (h,g,t)=Still("maul",70);
        for(int i=0;i<5;i++)h.RegisterWeaponHit("maul");
        Tick(h,g,250,false);Check(h.Hearts==2.5f,"full heat burns you");
        Tick(h,g,3000,false);Check(h.Hearts==.5f,"heat never takes the last half heart");
        t.Enemy=h.Feet+new Vector2(40,0);
        t.Life=30;h.Special(g);Tick(h,g,2,false);
        Check(t.Life<=20 && t.Burnt && h.WeaponHeat==0 && h.Fight.Embers.Count==1,"heat burst");
        t.Enemy=h.Feet+new Vector2(40,0);
        float before=t.Life;Tick(h,g,60,false);Check(t.Life<before-.4f,"the ground burns");
        Tick(h,g,120,false);Check(h.Fight.Embers.Count==0,"the fire goes out");

        // Trident: a wave on the breath out, nothing on the breath in.
        foreach(bool breath in new[]{true,false}){
            (h,g,t)=Still("trident",95);
            Tick(h,g,breath?10:260,false);
            float x=t.Enemy.X;
            h.Swing(g);Tick(h,g,60,false);
            Check(t.Life==(breath?11.5f:12) && t.Enemy.X-x>25==breath,"wave on the breath "+breath);
        }

        // Crescent: the second cut comes back, also for you.
        (h,g,t)=Still("crescent",30);
        h.Swing(g);Tick(h,g,30,false);Check(t.Life==10.5f && h.Fight.Echoes.Count==1,"first cut");
        Tick(h,g,40,false);Check(t.Life==9.5f && h.Hearts==2.5f,"second cut hits both");
        (h,g,t)=Still("crescent",30);
        h.Swing(g);Tick(h,g,20,false);
        for(int i=0;i<50;i++)h.Step(-Vector2.UnitX,false,1f/60,g);
        Check(t.Life==9.5f && h.Hearts==3,"step away from your own swing");

        // Saber: the lunge finds what nothing else can touch.
        (h,g,t)=Still("saber",25);h.Fight.SignatureAllowed=_=>false;h.Fight.LungeOnly=_=>true;
        h.Special(g);Tick(h,g,1,false);Check(t.Life==11.25f,"lunge past a guard");
        (h,g,t)=Still("saber",25);g.Slots[Inventory.ShieldSlot]="greatshield";h.GuardHeld=true;
        h.Fight.ResolveHit(h,g,Vector2.UnitX,Encounter.AttackKind.Melee,1);
        Tick(h,g,4,false);t.Enemy=h.Feet+new Vector2(25,0);h.Special(g);Tick(h,g,1,false);
        Check(t.Life==10.5f,"answer after a block");

        // Sting: five letters, and it walks away.
        (h,g,t)=Still("sting",18);t.Life=60;
        for(int i=0;i<5;i++){Check(!t.Walked,"unfinished word");t.Enemy=h.Feet+new Vector2(18,0);h.Swing(g);Tick(h,g,20,false);}
        Check(t.Walked && t.Life>0 && !h.Fight.Cleared,"it stops and leaves");
        float left=t.Life;stood=t.Enemy;
        h.Swing(g);Tick(h,g,60,false);Check(t.Life==left && Vector2.Distance(t.Enemy,stood)>20,"nothing touches it");
        Tick(h,g,120,false);Check(h.Fight.Cleared,"it is gone");
        (h,g,t)=Still("sting",18);t.Life=60;h.Fight.Movable=_=>false;
        for(int i=0;i<7;i++){t.Enemy=h.Feet+new Vector2(18,0);h.Swing(g);Tick(h,g,20,false);}
        Check(!t.Walked && t.Poison==3,"a guardian only bleeds");
        Cold();
        Windows();
        Console.WriteLine("PASS what each weapon does beyond its damage");
    }

    static void Cut(StreetRun h,Inventory g,Foe t,float far=28){t.Enemy=h.Feet+new Vector2(far,0);h.Swing(g);Tick(h,g,45,false);}
    static void Cold()
    {
        var other=new Foe{Life=30};
        var(h,g,t)=Still("winter",28,other);t.Life=30;other.Enemy=h.Feet+new Vector2(-80,60);
        Cut(h,g,t);Check(t.Frost==1 && t.SlowTime>0 && t.Frozen==0,"cold slows");
        Cut(h,g,t);Cut(h,g,t);Check(t.Frozen>2 && Near(t.Life)==25.95f,"the third hit freezes");
        // Only one at a time.
        t.Enemy=h.Feet+new Vector2(150,0);
        other.Frost=2;other.SlowTime=2;t.Frozen=9;
        Cut(h,g,other);
        Check(other.Frozen==0 && other.Frost==2,"one frozen foe at a time");
        other.Enemy=h.Feet+new Vector2(-80,60);
        Cut(h,g,t);Check(t.Frozen==0 && Near(t.Life)==23.25f,"the ice breaks for double damage");
        // Any weapon breaks it, and whoever dies in the ice passes nothing on.
        t.Frozen=3;t.Life=1.5f;g.Slots[Inventory.WeaponSlot]="sword";
        Cut(h,g,t);Check(t.Life==0 && t.Dreamless,"a death without a dream");
        (h,g,t)=Still("sword",28);t.Life=1;Cut(h,g,t);Check(t.Life==0 && !t.Dreamless,"an ordinary death");
        // Left alone, it thaws and hurries.
        (h,g,t)=Still("winter",150);t.Frozen=Encounter.FreezeSeconds;
        Tick(h,g,185,false);Check(t.Frozen==0 && h.Fight.Pace(t,1)==1.5f,"a thaw makes it fast");
        Tick(h,g,100,false);Check(h.Fight.Pace(t,1)==1,"and then it calms down");
        // A guardian only slows down.
        (h,g,t)=Still("winter",28);h.Fight.Movable=_=>false;t.Life=30;
        var strike=h.Fight.Pattern;float passed=0;h.Fight.Pattern=(a,b,dt)=>{passed+=dt;strike(a,b,dt);};
        for(int i=0;i<4;i++)Cut(h,g,t);
        Check(t.Frozen==0 && t.Frost==2,"a guardian never freezes");
        passed=0;Tick(h,g,60,false);Check(Near(passed)==Encounter.GuardianPace,"a guardian slows down");

        // The wooden copy in the mill loses the thread, and the farm folk stand still too.
        var body=new Foe{Enemy=new(240,118),Life=4};
        var copy=new Mimic(body,(_,to)=>to);
        (h,g,t)=Still("winter",90,body);
        for(int i=0;i<40;i++){h.Step(Vector2.UnitX,false,1f/60,g);copy.Tick(h.Fight,h,g,1f/60);}
        body.Frozen=1;var spot=body.Enemy;
        for(int i=0;i<30;i++){h.Step(-Vector2.UnitX,false,1f/60,g);copy.Tick(h.Fight,h,g,1f/60);}
        Check(body.Enemy==spot,"a frozen copy copies nothing");
        body.Frozen=0;copy.Tick(h.Fight,h,g,1f/60);
        Check(Vector2.Distance(body.Enemy,spot)<3,"a thawed copy doesn't jump");
        // A choice that dies in the ice never reaches the brain.
        foreach(bool ice in new[]{false,true}){
            var v=Visit.Trialled("grove/1","sword");
            v.Practice=new(new WitChecks.Stub(Wit.At),false,true);v.EnterHall();
            var pack=((RiverTrial)v.Challenge).Pack.Pack;var brain=(WitChecks.Stub)v.Practice.Brain;
            for(int i=0;i<900 && !Array.Exists(pack,w=>w.Warning && w.Pick!=null);i++){v.Hero.ChangeHealth(9);v.Step(1f/60,default,false);}
            var wolf=Array.Find(pack,w=>w.Warning && w.Pick!=null);
            Check(wolf!=null,"a wolf begins");
            int heard=brain.Closed;
            if(ice)wolf.Body.Frozen=2;
            wolf.Body.Life=0;v.Step(1f/60,default,false);
            Check(brain.Closed==heard+(ice?0:1),"a death in the ice teaches nothing: "+ice);
        }
        // In every room and on every road, whoever is frozen does nothing at all.
        int held=0;
        foreach(var area in Visit.FightRooms().Concat(Visit.Haunts.Keys)){
            var v=Visit.Trialled(area,"winter");
            var fight=v.Hero.Fight;
            if(fight==null || fight.Cleared || v.Band==null && v.Challenge.Peaceful)continue;
            for(int i=0;i<50;i++)v.Step(1f/60,default,false);
            if(v.Hero.Fight!=fight)continue;
            var ice=Array.FindAll(fight.Foes,f=>f.Life>0 && !f.Below && fight.Freezes(f));
            if(ice.Length==0)continue;
            fight.Shot=null;
            foreach(var f in ice)f.Frozen=2;
            var before=ice.Select(f=>(f.Enemy,f.Attack)).ToArray();
            float hearts=v.Hero.Hearts;
            for(int i=0;i<90;i++)v.Step(1f/60,default,false);
            for(int i=0;i<ice.Length;i++)Check(Vector2.Distance(ice[i].Enemy,before[i].Enemy)<.5f && ice[i].Attack==before[i].Attack,"a frozen foe moved in "+area);
            if(ice.Length==fight.Foes.Length)Check(v.Hero.Hearts==hearts,"a frozen foe struck in "+area);
            held++;
        }
        Check(held>25,"rooms with foes that freeze: "+held);
        // A guard that holds still because somebody looks at it can freeze as well.
        var (yard,guards)=HordeChecks.Yard(null,new Statue(240,95,3));
        yard.Step(1f/60,-Vector2.UnitY,false);
        Check(!guards.Pack[0].Light && yard.Hero.Fight.Freezes(guards.Pack[0].Body),"a watched guard can freeze");
        // The guards of the Executioner drop a stab when they freeze.
        var room=Visit.FightRooms().Select(a=>Visit.Trialled(a,"winter")).First(v=>v.Challenge is GoldenExecutioner);
        var giant=(GoldenExecutioner)room.Challenge;
        giant.Body.Life=giant.FullLife/2;
        void Wait(Func<bool> done){for(int i=0;i<60*60 && !done();i++){
            // His own cuts would take them first.
            room.Hero.ChangeHealth(9);giant.Body.Life=giant.FullLife/2;
            if(giant.Called)foreach(var one in giant.Guards){one.Life=2;one.Below=false;}
            room.Step(1f/60,default,false);
        }}
        Wait(()=>giant.Stab(0)!=null || giant.Stab(1)!=null);
        int at=giant.Stab(0)!=null?0:1;var stabber=giant.Guards[at];var mark=giant.Stab(at);
        Check(mark!=null,"a guard stabs");
        stabber.Frozen=2;spot=stabber.Enemy;
        for(int i=0;i<60;i++){room.Hero.ChangeHealth(9);room.Step(1f/60,default,false);Check(stabber.Life<=0 || stabber.Enemy==spot && !giant.Blows.Contains(mark) && giant.Stab(at)==null,"a frozen guard stabs");}
        // The small ones beside Mudbell repeat nothing in the ice.
        var vault=PracticeRoom.Start(PracticeRoom.Against(new(),PracticeRoom.Find("Mill:2")));
        vault.Practice=null;
        int echoes=0;
        for(int i=0;i<60*20;i++){
            vault.Hero.ChangeHealth(9);
            foreach(var small in vault.Toad.Small)small.Frozen=i<600?2:0;
            vault.Step(1f/60,default,false);
            bool any=vault.Toad.Blows.Any(b=>!b.Landed && b.Kind.StartsWith("echo"));
            if(i<600)Check(!any,"a frozen toad rings");else if(any)echoes++;
        }
        Check(echoes>0,"a thawed toad rings again");
    }
    /// <summary>The warrior sword, the needle, the rapier and Dawnbringer against a foe that stands still.</summary>
    static void LastFour()
    {
        // Sword: cut, cut, thrust. The thrust does more, reaches farther and goes one step forward.
        var (h,g,t)=Still("sword",28);
        Cut(h,g,t);Cut(h,g,t);Check(t.Life==10,"two plain cuts");
        var stood=h.Feet;Cut(h,g,t,44);Check(t.Life==8.5f && h.Feet.X-stood.X is >8 and <20,"the third is a thrust");
        Cut(h,g,t);Check(t.Life==7.5f,"then it begins again");
        Tick(h,g,60,false);Cut(h,g,t);Cut(h,g,t);Check(t.Life==5.5f,"waiting too long begins again");
        g.Slots[Inventory.ShieldSlot]="shield";h.GuardHeld=true;Tick(h,g,90,false);h.GuardHeld=false;
        Cut(h,g,t);Check(t.Life==4,"a block does not break the three");
        (h,g,t)=Still("rusty-sword",28);Cut(h,g,t);Cut(h,g,t);stood=h.Feet;Cut(h,g,t);
        Check(h.Feet==stood,"only the warrior sword thrusts");

        // Needle: double before an attack begins, weak after. A wound makes the hand shake.
        (h,g,t)=Still("needle",50);
        Cut(h,g,t,52);Check(Near(t.Life)==10 && t.Pricked>0==false,"a clean hit");
        t.Attack=.5f;Cut(h,g,t,52);Check(Near(t.Life)==9.2f,"too late for a clean hit");
        t.Attack=0;h.Fight.ResolveHit(h,g,Vector2.UnitX,Encounter.AttackKind.Melee,.5f);
        Check(h.Shaken>2.9f,"the hand shakes");Tick(h,g,30,false);Cut(h,g,t,52);Check(Near(t.Life)==8.4f,"no clean hit with a hand that shakes");
        Tick(h,g,180,false);Cut(h,g,t,52);Check(Near(t.Life)==6.4f,"the hand is quiet again");
        t.Enemy=h.Feet+new Vector2(52,26);h.Swing(g);Tick(h,g,22,false);
        Check(Near(t.Life)==6.4f && h.Falter>0,"it is narrow, and a miss leaves you open");
        Tick(h,g,12,false);h.Swing(g);Check(h.SwingTime==0,"no swing while you are open");
        Tick(h,g,40,false);h.Swing(g);Check(h.SwingTime>0,"the opening ends");

        // Rapier: the answer grows with the blow, never answers a grab, and waiting for nothing leaves you open.
        foreach(var (hearts,back) in new[]{(.5f,2f),(1f,4f),(3f,4f)}){
            (h,g,t)=Still("rapier",30);h.Special(g);Tick(h,g,1,false);
            h.Fight.ResolveHit(h,g,Vector2.UnitX,Encounter.AttackKind.Melee,hearts);
            Check(h.Hearts==h.MaxHearts && t.Life==12-back && h.Fight.Answer==back,"answer to "+hearts);
        }
        (h,g,t)=Still("rapier",30);h.Special(g);Tick(h,g,1,false);
        h.Fight.ResolveHit(h,g,Vector2.UnitX,Encounter.AttackKind.Melee,.5f,grab:true);
        Check(h.Hearts<h.MaxHearts && t.Life==12,"no answer to a grab");
        (h,g,t)=Still("rapier",30);h.Special(g);Tick(h,g,36,false);
        Check(h.Falter>0,"it waited for nothing");
        g.Slots[Inventory.ShieldSlot]="shield";h.GuardHeld=true;Check(!h.Guarding(g),"no guard while you are open");

        // Dawnbringer: only hits give light. It shows a hidden foe for one second, and then a blow can reach it.
        (h,g,t)=Still("dawnbringer",28);
        bool hidden=true;h.Fight.LungeOnly=_=>hidden;t.Below=true;
        h.Special(g);Tick(h,g,2,false);Check(h.Dawn==0 && t.Shown==0,"no light, no look");
        Tick(h,g,240,false);h.RegisterWeaponHit("dawnbringer");Check(h.Radiance==1,"a hit saves light");
        h.Special(g);Tick(h,g,2,false);
        Check(h.Dawn>0 && t.Shown>0 && h.Radiance==0,"the light shows who hides");
        Tick(h,g,70,false);Check(h.Dawn==0 && t.Shown==0,"for one second");
        for(int i=0;i<5;i++)h.RegisterWeaponHit("dawnbringer");Check(h.Radiance==3,"three lights at most");
        h.Fight.ResolveHit(h,g,Vector2.UnitX,Encounter.AttackKind.Melee,.5f);Check(h.Radiance==0,"a wound puts the light out");
        float[] flash=new float[2];
        foreach(int lights in new[]{1,3}){
            (h,g,t)=Still("dawnbringer",28);
            for(int i=0;i<lights;i++)h.RegisterWeaponHit("dawnbringer");
            h.Special(g);Tick(h,g,2,false);flash[lights/2]=12-t.Life;
        }
        Check(MathF.Abs(flash[1]-3*flash[0])<.01f && flash[0]>0,"three lights do three times as much");
        // On a quiet street it only shows.
        var v=Visit.Trialled("market","dawnbringer");
        v.Hero.RegisterWeaponHit("dawnbringer");
        foreach(var foe in v.Hero.Fight.Foes)foe.Life=0;
        for(int i=0;i<200 && v.Hero.Fight!=null;i++)v.Step(1f/60,default,false);
        Check(v.Hero.Fight==null && v.Hero.CanLight(v.Gear),"light outlasts the fight");
        v.Hero.Special(v.Gear);v.Step(1f/60,default,false);
        Check(v.Hero.Dawn>0 && v.Hero.Radiance==0,"light on a quiet street");
    }

    static Vector2 Ahead(Visit v,float far,float side=0)
    {
        var way=new Vector2(MathF.Cos(v.Hero.Facing*MathF.PI/4),MathF.Sin(v.Hero.Facing*MathF.PI/4));
        return v.Hero.Feet+way*far+new Vector2(-way.Y,way.X)*side;
    }
    /// <summary>The rats bow to the rapier until somebody hits one of them.</summary>
    static void Rats()
    {
        var v=Visit.Trialled("burrow/1","rapier");
        for(int i=0;i<600;i++)v.Step(1f/60,default,false);
        Check(v.Challenge.Yields && v.Challenge is SecretTrial {Bow:>.99f} && v.Hero.Hearts==v.Hero.MaxHearts,"the rats bow");
        Check(new[]{v.Current.North,v.Current.South,v.Current.West,v.Current.East}.Any(id=>id!="" && v.PassageOpen(id)),"they let you pass");
        var rat=v.Hero.Fight.Foes[0];rat.Enemy=Ahead(v,24);
        for(int i=0;i<60;i++)v.Step(1f/60,default,false,attack:i==0);
        Check(v.Progress.RatsStruck && !v.Challenge.Yields,"they remember a blow");
        v=Visit.Trialled("burrow/1","sword");v.Step(1f/60,default,false);
        Check(!v.Challenge.Yields,"they bow only to the rapier");
        v=Visit.Trialled("thorncourt/1","rapier");v.Step(1f/60,default,false);
        Check(!v.Challenge.Yields,"only rats bow");
    }

    /// <summary>The needle takes a mask off, and a mask on the floor can be broken.</summary>
    static void Needle()
    {
        // The needle is tested on a guard who does not step out of its way. His trained net can.
        Poise.Brains.TryGetValue("King's Guard",out var net);
        Poise.Brains["King's Guard"]=null;
        var v=Visit.Trialled("keep/2","needle");
        if(net==null)Poise.Brains.TryRemove("King's Guard",out _);else Poise.Brains["King's Guard"]=net;
        var horde=((RoyalTrial)v.Challenge).Horde;
        var guard=(MaskedGuard)horde.Pack.Find(f=>f is MaskedGuard);var sewer=horde.Pack.Find(f=>f is MaskSewer);
        void Step(int count,bool attack=false){for(int i=0;i<count;i++){sewer.Body.Enemy=new(400,100);v.Step(1f/60,default,false,attack:attack && i==0);}}
        int coins=v.Coins;
        guard.Body.Enemy=Ahead(v,50);guard.Body.Attack=0;
        Step(20,true);
        Check(guard.Body.Life==0 && guard.Body.Sat,"a clean hit takes the mask off");
        Step(120);Check(guard.Sits>1 && v.Coins==coins && !guard.Broken,"it sits, and pays nothing");
        guard.Body.Enemy=Ahead(v,50)-new Vector2(14,5);
        Step(20,true);Check(guard.Broken,"the mask breaks");
        for(int i=0;i<900;i++){v.Hero.ChangeHealth(9);v.Step(1f/60,default,false);}
        Check(guard.Body.Life==0,"nobody can sew a broken mask on");

        v=Visit.Trialled("keep/5","sword");
        Check(!v.NeedleHangs,"nobody pulls it in a fight");
        v.Progress.Clears.Add("keep/5");foreach(var foe in v.Hero.Fight.Foes)foe.Life=0;
        v.Step(1f/60,default,false);
        Check(v.NeedleHangs,"the needle is in the wall");
        v.PullNeedle();
        Check(v.Gear.Item(Inventory.WeaponSlot)=="needle" && v.Gear.Has("sword") && v.Progress.Needle && !v.NeedleHangs,"it stays in the hand");
        var heard=((RoyalTrial)v.Challenge).Horde.Pack.OfType<MaskedGuard>().Single();
        Check(heard.Turning>2 && !v.Hero.Fight.Cleared,"one guard heard it");
        for(int i=0;i<120;i++)v.Step(1f/60,default,false);
        Check(v.Hero.Hearts==v.Hero.MaxHearts,"it turns slowly");
    }

    static void Shoot(StreetRun h,Inventory g,bool full){Check(h.Special(g),"draw");Tick(h,g,full?61:12,true);Tick(h,g,2,false);}
    static void Windows()
    {
        var(h,g,t)=Still("starfall",300);
        Shoot(h,g,false);Check(h.Fight.Holes.Count==0,"a short pull leaves nothing");
        Tick(h,g,150,false);Shoot(h,g,true);Check(h.Fight.Holes.Count==1,"a full pull leaves a window");
        var hole=h.Fight.Holes[0].At;
        t.Enemy=hole;Tick(h,g,5,false);Check(t.Life==12,"only ice breaks");
        h.Fight.Icy=true;h.Fight.Floats=_=>true;Tick(h,g,5,false);Check(t.Life==12,"wings never fall in");
        h.Fight.Floats=null;h.Fight.Movable=_=>false;Tick(h,g,5,false);Check(t.Life==12,"a guardian never falls in");
        t.Enemy=hole+new Vector2(60,0);h.Fight.Movable=_=>true;Tick(h,g,600,false);Check(h.Fight.Holes.Count==1,"it stays open");
        t.Enemy=hole;Tick(h,g,2,false);Check(t.Life==0 && h.Fight.Holes.Count==0,"a foe falls in, and the fight is over");

        // Five seconds beside it, and the ice breaks.
        (h,g,t)=Still("starfall",300);h.Fight.Icy=true;Shoot(h,g,true);hole=h.Fight.Holes[0].At;
        while(Vector2.Distance(h.Feet,hole)>30)h.Step(Vector2.UnitX,false,1f/60,g);
        Tick(h,g,280,false);Check(h.Hearts==3 && !h.Fight.Holes[0].Broken,"the stars go out first");
        Tick(h,g,40,false);Check(h.Hearts==2 && h.Fight.Holes[0].Broken && Vector2.Distance(h.Feet,hole)>32,"the ice breaks under you");
        for(int i=0;i<90;i++)h.Step(Vector2.UnitX,false,1f/60,g);
        Check(h.Feet.X<hole.X,"nobody walks into a hole");

        // The blessings count at a window too.
        (h,g,t)=Still("starfall",300,new Foe{Life=12,Enemy=new(0,0)});h.Fight.Icy=true;h.Gifts.Carried=Gift.HeldBreath;Shoot(h,g,true);
        t.Enemy=h.Fight.Holes[0].At;Tick(h,g,2,false);Check(t.Life==0 && h.Gifts.Stopped>0,"Held Breath knows a foe that falls in");
        (h,g,t)=Still("starfall",300);h.Fight.Icy=true;h.Gifts.Carried=Gift.StillHeart;Tick(h,g,(int)(Gifts.IceSeconds*60)+9,false);Shoot(h,g,true);hole=h.Fight.Holes[0].At;
        while(Vector2.Distance(h.Feet,hole)>30)h.Step(Vector2.UnitX,false,1f/60,g);
        Tick(h,g,320,false);Check(h.Fight.Holes[0].Broken && h.Hearts==3 && !h.Gifts.Ice,"Still Heart takes the cold water");

        // A hole in a shield.
        (h,g,t)=Still("starfall",60);h.Fight.SignatureAllowed=_=>false;h.Fight.Armoured=_=>true;
        h.Fight.Pattern=(_,_,_)=>{};
        Shoot(h,g,false);Check(!t.Pierced && t.Life==12,"a short pull stops at a shield");
        Tick(h,g,150,false);Shoot(h,g,true);Check(t.Pierced && t.Life==12,"the arrow opens the shield");
        Tick(h,g,150,false);Shoot(h,g,false);Check(t.Life==10.5f,"the next one goes through");

        // The troll of Frostpass drops everything to close it.
        var v=Visit.Trialled("frostpass","starfall");
        var troll=v.RoadFight.Horde.Pack.First(m=>m is Mender);
        var fight=v.Hero.Fight;
        fight.Holes.Add(new(){At=v.RoadPoint(troll.Body.Enemy+new Vector2(-60,0))});
        troll.Awake=0;troll.Body.Attack=troll.Blow.Length;v.Step(1f/60,default,false);
        Check(troll.Body.Attack==0,"the troll lets you go");
        for(int i=0;i<600 && fight.Holes.Count>0;i++)v.Step(1f/60,default,false);
        Check(fight.Holes.Count==0 && troll.Body.Life>0 && v.Hero.Hearts==v.Hero.MaxHearts,"the troll closes it");
    }

    /// <summary>Every weapon in every fight of the campaign. Nobody leaves the room, and no guardian is thrown or sent away.</summary>
    static void EveryHall()
    {
        var weak=new System.Collections.Concurrent.ConcurrentBag<string>();
        var rooms=Visit.FightRooms();
        int fights=0;
        System.Threading.Tasks.Parallel.ForEach(rooms,area=>{
            foreach(var weapon in WeaponCombat.All){
                var v=Visit.Trialled(area,weapon.Id);
                var fight=v.Hero.Fight;
                if(v.Challenge.Peaceful || fight.Cleared)continue;
                System.Threading.Interlocked.Increment(ref fights);
                float hurt=0;
                bool guardian=v.Chamber.Guardian!="";
                for(int i=0;i<900 && v.Hero.Fight==fight && !fight.Cleared && !v.Locked;i++){
                    v.Hero.ChangeHealth(9);
                    var foe=fight.Foes.Where(f=>f.Life>0 && !f.Walked).MinBy(f=>Vector2.Distance(f.Enemy,v.Feet));
                    var d=foe==null?Vector2.Zero:foe.Enemy-v.Feet;
                    float before=fight.Foes.Sum(f=>f.Life);
                    v.Hero.SpecialHeld=i%200 is >150 and <195;
                    if(i%200==151)v.Hero.Special(v.Gear);
                    v.Step(1f/60,d.Length()>24?Vector2.Normalize(d):default,i%97==0,attack:i%34==0);
                    hurt+=Math.Max(0,before-fight.Foes.Sum(f=>f.Life));
                    foreach(var f in fight.Foes){
                        Check(float.IsFinite(f.Enemy.X+f.Enemy.Y+f.Life),weapon.Id+" broke a foe in "+area);
                        Check(!guardian || f!=fight.Foes[0] || !f.Walked,weapon.Id+" sent a guardian away in "+area);
                    }
                    if(v.Progress.Area==area && !v.Transitioning)Check(v.Feet.X is >=Arena.Left and <=Arena.Right && v.Feet.Y is >=Arena.Top and <=Arena.Bottom,weapon.Id+" left the room in "+area+" at "+v.Feet);
                }
                if(hurt==0)weak.Add(area+" "+v.Chamber.Enemy+" "+weapon.Id);
            }
        });
        if(Environment.GetEnvironmentVariable("QUEST_WEAK")!=null)foreach(string line in weak.Order())Console.WriteLine(line);
        Console.WriteLine($"PASS {fights} fights, every weapon in every room");
    }

    internal static void Run()
    {
        Check(WeaponCombat.All.Count==17,"profile roster");
        foreach(var profile in WeaponCombat.All)
        {
            Check(Inventory.TwoHanded(profile.Id)==(profile.Hands==2),"hand assignment "+profile.Id);
            Check(WeaponCombat.Damage(profile.Id,3)>WeaponCombat.Damage(profile.Id,0),"upgrade damage "+profile.Id);
        }
        foreach(string id in new[]{"trident","crescent","winter","starfall"})
        {
            var(h,g,target)=Setup(id,id is "crescent" or "winter"?50:60);
            Check(h.Special(g),"charge starts "+id);
            int hold=(int)Math.Ceiling(WeaponCombat.For(id).ChargeSeconds*60);
            Tick(h,g,hold,true);Check(h.SpecialProgress>.98f&&target.Life==12,"charge fills without firing "+id);
            Tick(h,g,1,false);Check(target.Life<12,"release hits "+id);
        }
        foreach(string id in new[]{"saber","rapier","thornlash","maul","fang","sting","dawnbringer"})
        {
            float dist=id=="thornlash"?55:id=="fang"?30:id=="saber"?25:30;
            var(h,g,target)=Setup(id,dist);
            if(id=="maul"){h.RegisterWeaponHit(id);h.RegisterWeaponHit(id);}
            if(id=="dawnbringer"){h.RegisterWeaponHit(id);h.RegisterWeaponHit(id);}
            Check(h.Special(g),"tap starts "+id);
            Tick(h,g,1,false);
            if(id=="rapier")
            {
                float hearts=h.Hearts;
                float before=target.Life;
                h.Fight.ResolveHit(h,g,Vector2.UnitX,Encounter.AttackKind.Melee,1);
                Check(h.Hearts==hearts&&target.Life<before,"riposte counter");
            }
            else if(id=="sting")Check(target.Poison==1,"poison stacks");
            else Check(target.Life<12,"signature damage "+id);
        }
        // The Briar Blade: nothing on the first swing, a thorn on the second, and it flies past the blade's reach.
        var (bh,bg,bt)=Setup("briar",110);
        for(int swing=1;swing<=4;swing++){
            float before=bt.Life;
            bh.Swing(bg);
            Check(bh.Fight.Thorns.Count==(swing%2==0?1:0),"thorn on swing "+swing);
            Tick(bh,bg,45,false);
            Check(bt.Life<before==(swing%2==0),"thorn wound on swing "+swing);
            bt.Enemy=bh.Feet+new Vector2(110,0);
        }
        var (fh,fg,ft)=Setup("briar",190);
        fh.Fight.Pattern=(_,_,_)=>{}; // This foe stands still.
        fh.Swing(fg);Tick(fh,fg,40,false);fh.Swing(fg);Tick(fh,fg,90,false);
        Check(ft.Life==12 && fh.Fight.Thorns.Count==0,"a thorn has a limit");
        var (gh,gg,gt)=Setup("briar",80);
        gh.Fight.SignatureAllowed=_=>false;gh.Fight.Pattern=(_,_,_)=>{};
        gh.Swing(gg);Tick(gh,gg,40,false);gh.Swing(gg);Tick(gh,gg,40,false);
        Check(gt.Life==12,"a guarded foe stops the thorn");
        var boss=Setup("sting",20);boss.Target.Life=12;
        boss.Hero.Swing(boss.Gear);
        for(int i=0;i<5;i++)boss.Hero.Step(Vector2.Zero,false,1f/60,boss.Gear);
        Check(boss.Target.Poison>0,"normal sting builds poison");
        var gated=Setup("dawnbringer",25);gated.Hero.Fight.SignatureAllowed=_=>false;
        gated.Hero.RegisterWeaponHit("dawnbringer");Check(gated.Hero.Special(gated.Gear),"gated action starts");Tick(gated.Hero,gated.Gear,1,false);
        Check(gated.Target.Life==12,"guardian callback blocks signature damage");
        Arms();
        LastFour();
        Rats();
        Needle();
        EveryHall();
        Console.WriteLine("PASS weapon profiles, charges, signature effects, poison, riposte and upgrades");
    }
}
