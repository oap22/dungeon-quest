using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

/// <summary>The regular enemies from the Peaks on, each alone in an open hall.</summary>
static class HordeChecks
{
    /// <summary>Every kind, so that a new one needs one line here.</summary>
    internal static readonly Dictionary<string,Func<Fiend>> Kinds=new(){
        ["Miner"]=()=>new Miner(240,95,3),["Slime"]=()=>new Galaxy(240,95,3),
        ["Hollow Star"]=()=>new HollowStar(240,95,3),["Star Eye"]=()=>new StarEyed(240,95,3),
        ["Mad Sailor"]=()=>new MadSailor(240,95,2.5f,MadSailor.Part.Cutlass),
        ["Mad Sailor hook"]=()=>new MadSailor(240,95,2.5f,MadSailor.Part.Hook),
        ["Mad Sailor net"]=()=>new MadSailor(240,95,2.5f,MadSailor.Part.Net),
        ["Tidebound"]=()=>new Tidewalker(240,95,4),["Eel"]=()=>new FogSwimmer(240,95,3),["Siren"]=()=>new Songstress(240,150,3),
        ["Mummy"]=()=>new NamedDead(240,95,5),["Sand Wraith"]=()=>new SandMason(240,95,5),["Tall One"]=()=>new Doorway(240,95,6),
        ["Scarab"]=()=>new Scraper(240,95,1),["Great Scarab"]=()=>new GreatScraper(240,95,4),
        ["Frost Guard"]=()=>new Statue(240,95,3),["Burrower"]=()=>new Tunneler(240,95,3),["Troll"]=()=>new Mender(240,95,5),["Wisp"]=()=>new UnderIce(240,95,2),
        ["Watchman"]=()=>new Watchman(240,180,3),["Hound"]=()=>new UnseenHound(240,135,3),["King's Guard"]=()=>new MaskedGuard(240,95,3),
        ["Binder"]=()=>new MaskSewer(240,95,4),["Unwritten"]=()=>new HalfForgotten(240,95,3,0),["Horror"]=()=>new BehindPaper(240,4)
    };
    static void Need(bool ok,string what){if(!ok)throw new Exception("Horde check: "+what);}
    static readonly string hall=HallChecks.Hall("mines/1").ToJsonString();
    /// <summary>An open hall with only these enemies in it.</summary>
    internal static (Visit Visit,Horde Horde) Yard(PracticeFight practice,params Fiend[] pack)
    {
        var v=Visit.Resume(hall);
        v.Practice=practice;
        var horde=Horde.InHall(v,1,pack);
        v.Hero.Fight.Pattern=horde.Tick;
        v.Hero.Fight.SignatureAllowed=horde.Reachable;
        v.Hero.Fight.LungeOnly=horde.Lunged;
        v.Hero.Fight.Movable=horde.Movable;
        v.Hero.Fight.KindOf=horde.KindOf;
        Hearts(v);
        Yards.Add(v,horde);
        return (v,horde);
    }
    internal static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Visit,Horde> Yards=new();
    static float Hearts(Visit v){float hearts=v.Hero.Hearts;v.Hero.ChangeHealth(9);return v.Hero.MaxHearts-hearts;}
    internal static void Run()
    {
        foreach(var (kind,make) in Kinds){Fair(kind,make);Shown(kind,make);Blessed(kind,make);Cold(kind,make);}
        Habits();
        Console.WriteLine($"PASS {Kinds.Count} kinds warn, hit who stands still and miss who leaves the marked ground; tide, song, names, sand, ice, light, bell, chair, prints and masks keep their rules; ice holds them all");
    }
    static bool Blocks(Vector2 gap,Vector2 way)
    {
        float along=Vector2.Dot(gap,way);
        return along>0 && along<60 && (gap-way*along).Length()<21;
    }
    // Two ways to compute the same spot can differ in the last digit, and more so in a release build.
    static bool Floor(Visit v,Vector2 spot)=>Vector2.Distance(v.Ground(spot),spot)<.1f;
    /// <summary>Walk off the ground that a blow is about to cover.</summary>
    static Vector2 Leave(Visit v,Horde horde)
    {
        var feet=v.Feet;
        if(!horde.Threatens(feet)){
            // Back to the open floor, away from the walls and corners.
            var home=new Vector2(240,170)-feet;
            return home.Length()>30 && !horde.Threatens(feet+Vector2.Normalize(home)*10)?Vector2.Normalize(home):Vector2.Zero;
        }
        for(int far=8;far<=96;far+=8)for(int i=0;i<24;i++){
            float a=i*MathF.Tau/24;
            var way=new Vector2(MathF.Cos(a),MathF.Sin(a));
            // Bodies are solid. Someone who walks into a creature stands still, so take a way past it.
            if(horde.Pack.Exists(f=>Blocks(f.Body.Enemy-feet,way)))continue;
            if(!horde.Threatens(feet+way*far) && Floor(v,feet+way*far) && Floor(v,feet+way*(far*.5f)))return way;
        }
        return Vector2.Zero;
    }
    static void Fair(string kind,Func<Fiend> make)
    {
        var (still,horde)=Yard(null,make());
        float harm=0,warned=0,shortest=9;
        for(int i=0;i<60*40;i++){
            still.Step(1f/60,Vector2.Zero,false);
            harm+=Hearts(still);
            var one=horde.Pack[0];
            if(one.Warning)warned+=1f/60;else{if(warned>0)shortest=Math.Min(shortest,warned);warned=0;}
        }
        // The frozen guard never strikes someone who looks at it.
        if(kind=="Frost Guard"){Need(harm==0,"a frozen guard strikes while it is seen");return;}
        Need(harm>0,kind+" never hits someone who stands still");
        Need(shortest is >.55f and <9,$"{kind} warned for {shortest:F2} s");
        // Someone who watches the ground is safe nearly every time, wherever they stand first.
        for(int start=0;start<60;start+=5){
            var (quick,pack)=Yard(null,make());
            float turn=start*2.4f;
            for(int i=0;i<start*3;i++){quick.Step(1f/60,new Vector2(MathF.Cos(turn),MathF.Sin(turn)),false);Hearts(quick);}
            int hits=0,blows=0;
            bool before=false;
            for(int i=0;i<60*60;i++){
                quick.Step(1f/60,Leave(quick,pack),false);
                if(Hearts(quick)>0)hits++;
                bool now=pack.Pack.Exists(f=>f.Striking);
                if(now && !before)blows++;
                before=now;
            }
            Need(hits<=Math.Max(1,blows/10),$"{kind} hits a careful traveller {hits} times in {blows} blows, start {start}");
        }
    }
    /// <summary>The mark on the floor holds every spot that the blow can hit, and it does not move while the blow lasts.</summary>
    static void Shown(string kind,Func<Fiend> make)
    {
        var (v,h)=Yard(null,make());
        var one=h.Pack[0];
        int seen=0;
        (Vector2 From,Ground Ground)? before=null;
        for(int i=0;i<60*30;i++){
            // It looks away now and then, for the one that only comes unseen.
            v.Step(1f/60,kind=="Frost Guard"?Vector2.UnitY:Vector2.Zero,false);Hearts(v);
            if(!one.Striking){before=null;continue;}
            var mark=one.Marked;
            if(before is {} old)Need(Vector2.Distance(old.From,mark.From)<.01f && old.Ground.Shape==mark.Ground.Shape && Math.Abs(old.Ground.Far-mark.Ground.Far)<.01f,kind+" moves its mark during the blow");
            before=mark;
            // One that runs into a wall slides along it, off its line. The mark shows the line.
            var off=one.Body.Enemy-one.From;
            if(Math.Abs(off.X*one.Aim.Y-off.Y*one.Aim.X)>1)continue;
            for(int y=Arena.Top;y<=Arena.Bottom;y+=5)for(int x=Arena.Left;x<=Arena.Right;x+=5){
                var spot=new Vector2(x,y);
                if(!one.Covers(spot))continue;
                seen++;
                Need(one is Galaxy star?Vector2.Distance(spot,one.Body.Enemy)<star.Reach:one.Within(mark.From,mark.Ground,spot,.6f),$"{kind} hits {spot}, outside its mark: {one.Body.Enemy}, from {one.From} to {one.Aim}");
            }
        }
        Need(seen>0 || one.Harm==0,kind+" was never seen to strike");
    }
    /// <summary>Ice holds every kind, also in the middle of a blow, and a death in it teaches nothing.</summary>
    static void Cold(string kind,Func<Fiend> make)
    {
        foreach(bool ice in new[]{false,true}){
            var stub=new WitChecks.Stub(Wit.At);
            var (v,h)=Yard(new(stub,false,true),make());
            // The frozen guard only comes for someone who looks away.
            if(kind=="Frost Guard")v.Step(1f/60,Vector2.UnitY,false);
            for(int i=0;i<1200 && !h.Pack[0].Warning;i++){v.Step(1f/60,Vector2.Zero,false);Hearts(v);}
            var foe=h.Pack[0].Body;
            Need(h.Pack[0].Warning,kind+" never begins a blow");
            if(ice){
                foe.Frozen=2;
                var (at,blow)=(foe.Enemy,foe.Attack);
                for(int i=0;i<90;i++)v.Step(1f/60,Vector2.Zero,false);
                Need(foe.Enemy==at && foe.Attack==blow && Hearts(v)==0,kind+" fights on in the ice");
            }
            int heard=stub.Closed;
            foe.Life=0;
            v.Step(1f/60,Vector2.Zero,false);
            Need(stub.Closed==heard+(ice || h.Pack[0].Pick==null?0:1),kind+" learns the wrong thing from its death");
        }
    }
    /// <summary>The blessings and the sting work on every kind.</summary>
    static void Blessed(string kind,Func<Fiend> make)
    {
        foreach(var gift in new[]{Gift.Hush,Gift.HeldBreath,Gift.CutName}){
            var (v,h)=Yard(null,make());
            for(int i=0;i<60;i++)v.Step(1f/60,Vector2.Zero,false);
            // Let a blow that has begun run out.
            for(int i=0;i<600 && h.Pack[0].Body.Attack>0;i++)v.Step(1f/60,Vector2.Zero,false);
            Hearts(v);
            var foe=h.Pack[0].Body;
            if(gift==Gift.CutName)foe.Cut="attack";
            string from=Visit.Blessings.First(b=>b.Gift==gift).From;
            v.Progress.Victories=v.Progress.Victories.Append(from).Distinct().ToArray();
            v.Progress.Carried=new(){from};
            v.Hero.Gifts.Pose(gift,v.Hero.Fight);
            var at=foe.Enemy;
            float seconds=gift switch{Gift.Hush=>Gifts.HushSeconds,Gift.CutName=>Gifts.CutSeconds*.7f,_=>.9f};
            for(float t=0;t<seconds-.2f;t+=1f/60){
                v.Step(1f/60,Vector2.Zero,false);
                Need(foe.Attack<=0 && Hearts(v)==0,$"{kind} begins a blow under {gift}");
                Need(gift!=Gift.HeldBreath || foe.Enemy==at,kind+" moves while the breath is held");
            }
        }
        var (w,horde)=Yard(null,make());
        var one=horde.Pack[0];
        Need(kind.StartsWith(w.Hero.Fight.Kind(one.Body)),kind+" has no name for the weapons");
        Need(w.Hero.Fight.Moves(one.Body)==one.Light,kind+" does not say if it can be thrown");
        one.Body.Walked=true;one.Body.Away=Vector2.UnitX;one.Body.WalkTime=1;
        for(int i=0;i<90;i++){w.Step(1f/60,Vector2.Zero,false);Need(one.Body.Attack<=0 && horde.Pack.Count==1,kind+" fights on while it walks away");}
        Need(one.Body.Life<=0 && w.Hero.Fight.Cleared,kind+" never leaves");
    }
    static void Habits()
    {
        void Run(Visit v,float seconds,Action each=null){for(int i=0;i<seconds*60;i++){v.Step(1f/60,Vector2.Zero,false);Hearts(v);each?.Invoke();}}
        // The Tidebound stands still for as long as the sea is out.
        var (v,h)=Yard(null,new Tidewalker(240,40,4));
        Vector2 at=default;
        Run(v,24,()=>{
            var one=(Tidewalker)h.Pack[0];
            if(!one.Flows && one.Body.Attack<=0){if(at!=default)Need(Vector2.Distance(at,one.Body.Enemy)<.01f,"the Tidebound walks on dry ground");at=one.Body.Enemy;}else at=default;
        });
        // The frozen guard moves only behind a back.
        (v,h)=Yard(null,new Statue(240,95,3));
        v.Step(1f/60,-Vector2.UnitY,false);
        var guard=(Statue)h.Pack[0];
        var from=guard.Body.Enemy;
        Run(v,5,()=>Need(!guard.Watched || guard.Body.Attack>0 || Vector2.Distance(guard.Body.Enemy,from)<.01f,"a frozen guard moves while it is seen"));
        bool struck=false;
        for(int i=0;i<60*20;i++){v.Step(1f/60,i%60==0?Vector2.UnitY:Vector2.Zero,false);struck|=Hearts(v)>0;}
        Need(struck,"a frozen guard never strikes from behind");
        // Each name that falls makes the dead one worse, and the last one makes it wild.
        (v,h)=Yard(null,new NamedDead(240,95,5));
        var dead=(NamedDead)h.Pack[0];
        Need(dead.Names==4 && !dead.Wild,"a new mummy is wild");
        dead.Body.Life=1;
        Need(dead.Names==0 && dead.Wild && dead.Blow.Warn>.6f,"a mummy without names is calm");
        // Watchmen sleep until somebody comes near, and then all of them turn. The third ring wakes them too.
        (v,h)=Yard(null,new Watchman(100,60,3),new Watchman(380,60,3));
        Run(v,5,()=>Need(h.Pack.TrueForAll(f=>f.Awake<0),"a watchman turns for nobody"));
        h.Pack[0].Body.Enemy=v.Feet-new Vector2(0,50);
        Run(v,1);
        Need(h.Pack.TrueForAll(f=>f.Awake>=0),"one watchman turns alone");
        (v,h)=Yard(null,new BellRinger(240,120,3),new Watchman(100,60,3));
        var ringer=(BellRinger)h.Pack[0];
        Run(v,20,()=>Need(ringer.Rings>=3 || h.Pack[1].Awake<0,"a watchman hears the first ring"));
        Need(ringer.Rings==3 && h.Pack[1].Awake>=0,"nobody hears the bell");
        // The butler hears only noise. He brings the chair, and then the watchmen come.
        (v,h)=Yard(null,new Butler(240,60,5));
        Run(v,15,()=>Need(h.Pack[0].Body.Attack<=0,"the butler finds someone who is quiet"));
        bool sat=false;
        for(int i=0;i<60*20 && !sat;i++){v.Step(1f/60,i/20%2==0?Vector2.UnitX:-Vector2.UnitX,false);Hearts(v);sat=((Butler)h.Pack[0]).Seated>0;}
        Need(sat && h.Pack.Exists(f=>f is Watchman),"the butler does not hear a noisy traveller");
        // The hound leaves prints, and nobody can hit it between two jumps.
        (v,h)=Yard(null,new UnseenHound(240,135,3));
        bool prints=false;
        Run(v,15,()=>{var hound=(UnseenHound)h.Pack[0];prints|=hound.Prints.Count>2;Need(hound.Bare==(hound.Striking || hound.Open),"the hound can be hit while it hides");});
        Need(prints,"no prints");
        // The binder gives a guard a new mask. Without a binder a guard stays down.
        (v,h)=Yard(null,new MaskSewer(240,95,4),new MaskedGuard(170,130,2));
        h.Pack[1].Body.Life=0;
        bool again=false;
        Run(v,15,()=>again|=h.Pack[1].Body.Life>0);
        Need(again,"the binder leaves a guard without a mask");
        // Nobody can hit the forgotten ones before they strike, and the smallest one leaves with the others.
        (v,h)=Yard(null,new HalfForgotten(200,95,3,0),new HalfForgotten(280,95,2,2));
        Run(v,15,()=>Need(h.Pack[1].Body.Attack<=0 && !h.Pack[1].Bare && h.Pack[0].Bare==(h.Pack[0].Striking || h.Pack[0].Open),"a forgotten one breaks its rule"));
        h.Pack[0].Body.Life=0;
        Run(v,.2f);
        Need(h.Pack[1].Body.Life<=0,"the smallest one stays alone");
        // The sand leaves a wall behind the traveller.
        (v,h)=Yard(null,new SandMason(240,190,5));
        bool wall=false;
        Run(v,12,()=>wall|=h.Traces.Exists(t=>t.Kind=="wall" && Vector2.Dot(t.At-h.Pack[0].Body.Enemy,h.Pack[0].Aim)>0));
        Need(wall,"no wall of sand");
        // The Tall One shows a hand before it stands up.
        (v,h)=Yard(null,new Doorway(240,95,6));
        var tall=h.Pack[0];
        Run(v,1,()=>Need(tall.Hidden && tall.Body.Attack<=0,"the Tall One strikes from its door"));
        Run(v,1.5f);
        Need(!tall.Hidden,"the Tall One stays in its door");
    }
}
