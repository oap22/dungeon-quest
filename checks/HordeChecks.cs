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
        ["Hollow Star"]=()=>new HollowStar(240,95,3),["Star Eye"]=()=>new StarEyed(240,95,3)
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
        foreach(var (kind,make) in Kinds){Fair(kind,make);Blessed(kind,make);Cold(kind,make);}
        Console.WriteLine($"PASS {Kinds.Count} kinds warn, hit who stands still and miss who leaves the marked ground; blessings and ice hold them all");
    }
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
            // Nobody runs through the creature itself.
            if(horde.Pack.Exists(f=>Vector2.Distance(feet,f.Body.Enemy)<60 && Vector2.Dot(way,Vector2.Normalize(f.Body.Enemy-feet+new Vector2(.01f,0)))>.35f))continue;
            if(!horde.Threatens(feet+way*far) && v.Ground(feet+way*far)==feet+way*far && v.Ground(feet+way*far/2)==feet+way*far/2)return way;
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
        Need(harm>0,kind+" never hits someone who stands still");
        Need(shortest is >.55f and <9,$"{kind} warned for {shortest:F2} s");
        // Someone who watches the ground is safe nearly every time.
        var (quick,pack)=Yard(null,make());
        int hits=0,blows=0;
        bool before=false;
        for(int i=0;i<60*60;i++){
            quick.Step(1f/60,Leave(quick,pack),false);
            if(Hearts(quick)>0)hits++;
            bool now=pack.Pack.Exists(f=>f.Striking);
            if(now && !before)blows++;
            before=now;
        }
        Need(hits<=Math.Max(1,blows/10),$"{kind} hits a careful traveller {hits} times in {blows} blows");
    }
    /// <summary>Ice holds every kind, also in the middle of a blow, and a death in it teaches nothing.</summary>
    static void Cold(string kind,Func<Fiend> make)
    {
        foreach(bool ice in new[]{false,true}){
            var stub=new WitChecks.Stub(Wit.At);
            var (v,h)=Yard(new(stub,false,true),make());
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
}
