using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

public sealed partial class Visit
{
    internal Patrol RoadFight {get;private set;}
    partial void EnterPatrol()
    {
        RoadFight=null;
        if(SafeWalk || Progress.SafeRoads.Contains(Progress.Area) ||
           !Patrol.Routes.TryGetValue(Progress.Area,out var group) ||
           Progress.Remembered(group.Guardian))return;
        RoadFight=new Patrol(this,group.Members);
        Hero.EnterEncounter(RoadFight.Battle,Feet,Array.IndexOf(Directions,Facing));
    }

    partial void StepPatrol(float dt)
    {
        Hero.Fight.Step(Hero,Gear,dt);
        Feet=Hero.Feet;
        Progress.Health=Hero.Hearts;
        if(Hero.Hearts<=0){
            Progress.Deaths++;
            LoseDrops();
            RestAtInn();
            Revival=3;
            if(Progress.LastInn=="home")Transfer(Place.Inn,new(240,312),"n");
            else ToDistrict(Progress.LastInn,District.Center,"s");
        }else if(Hero.Fight.Cleared){
            Progress.SafeRoads.Add(Progress.Area);
            Hero.EnterEncounter(null,Feet,Hero.Facing);
            RoadFight=null;
        }
    }
}

internal sealed class Patrol
{
    internal enum Kind {Brineclaw,Sailor,Gull,Eel,Siren,Fang,Burrower,Bat,Knight,Troll,Wisp,Drake}
    internal sealed class Member(Kind kind,int x,int y,float health)
    {
        internal readonly Kind Type=kind;
        internal readonly float MaxLife=health;
        internal readonly Foe Body=new(){Enemy=new(x,y),Life=health};
        internal Vector2 Target,Origin;
        internal float Warning,Recovery,Submerged;
        internal bool Dived;
        internal bool Airborne=>Type is Kind.Gull or Kind.Bat or Kind.Drake;
        internal bool Hidden=>Submerged>0;
        internal bool Plunge=>Airborne || Type==Kind.Burrower;
        internal bool Magic=>Type is Kind.Wisp or Kind.Eel or Kind.Siren;
        internal float Radius=>Type switch {Kind.Troll=>49,Kind.Drake=>37,Kind.Wisp=>25,Kind.Siren=>53,_=>28};
        internal float Range=>Plunge || Magic?135:Type is Kind.Troll or Kind.Knight?43:33;
    }
    internal record Group(string Guardian,Func<Member[]> Members);
    internal static readonly Dictionary<string,Group> Routes=new(){
        ["saltroad"]=new("Nerath",()=>[new(Kind.Brineclaw,365,230,2),new(Kind.Brineclaw,425,292,2),new(Kind.Gull,487,242,1)]),
        ["quarter"]=new("Nerath",()=>[new(Kind.Eel,421,381,2),new(Kind.Sailor,390,210,3)]),
        ["shoals"]=new("Nerath",()=>[new(Kind.Siren,383,239,2),new(Kind.Gull,426,166,1)]),
        ["graveyard"]=new("Nerath",()=>[new(Kind.Sailor,345,250,3),new(Kind.Siren,445,283,2)]),
        ["frostroad"]=new("Ylvara",()=>[new(Kind.Wisp,430,201,1)]),
        ["whitewood"]=new("Ylvara",()=>[new(Kind.Fang,383,313,2),new(Kind.Fang,446,274,2),new(Kind.Fang,410,210,2)]),
        ["watch"]=new("Ylvara",()=>[new(Kind.Burrower,502,245,2)]),
        ["frostpass"]=new("Ylvara",()=>[new(Kind.Troll,407,227,4)]),
        ["tower"]=new("Ylvara",()=>[new(Kind.Knight,394,242,4)]),
        ["caverns"]=new("Ylvara",()=>[new(Kind.Bat,396,313,1),new(Kind.Bat,437,214,1),new(Kind.Wisp,378,185,1)]),
        ["glacier"]=new("Ylvara",()=>[new(Kind.Drake,421,275,4)])
    };
    internal readonly Member[] Pack;
    internal readonly Encounter Battle;
    readonly Visit visit;
    internal Patrol(Visit visit,Func<Member[]> create)
    {
        this.visit=visit;
        Pack=create();
        Battle=new Encounter{
            Boundary=p=>visit.Current.Open(p)?p:visit.Hero.Feet,
            Foes=Pack.Select(m=>m.Body).ToArray(),Pattern=Update,
            SignatureAllowed=foe=>Array.Exists(Pack,m=>m.Body==foe && !m.Hidden)
        };
    }
    static Vector2 Unit(Vector2 v)=>v.LengthSquared()>.001f?Vector2.Normalize(v):Vector2.UnitX;
    void Travel(Member m,Vector2 to,float step)
    {
        var p=m.Body.Enemy;
        var delta=to-p;
        var next=p+Unit(delta)*Math.Min(step,delta.Length());
        if(visit.Current.Open(next))m.Body.Enemy=next;
        else if(visit.Current.Open(new(next.X,p.Y)))m.Body.Enemy=new(next.X,p.Y);
        else if(visit.Current.Open(new(p.X,next.Y)))m.Body.Enemy=new(p.X,next.Y);
    }
    internal static bool Pool(Vector2 p)=>p.X is >362 and <458 && p.Y is >96 and <165 or >350 and <419;
    void Impact(Member m,StreetRun hero,Inventory gear)
    {
        var f=m.Body;
        var from=Unit(f.Enemy-hero.Feet);
        bool hit=Vector2.Distance(hero.Feet,m.Target)<=m.Radius;
        if(m.Type==Kind.Eel)hit=Pool(hero.Feet) && Pool(f.Enemy);
        if(m.Plunge)f.Enemy=m.Target;
        if(!hit || Battle.Impact>0)return;
        bool guarded=Battle.ResolveHit(hero,gear,from,m.Magic?Encounter.AttackKind.Projectile:Encounter.AttackKind.Melee,
            m.Type is Kind.Troll or Kind.Drake?1:.5f);
        if(!guarded && m.Type is Kind.Brineclaw or Kind.Siren)
            Battle.Push=from*(m.Type==Kind.Siren?65:24);
    }
    void Update(StreetRun hero,Inventory gear,float dt)
    {
        for(int i=0;i<Pack.Length;i++){
            var m=Pack[i];
            var f=m.Body;
            if(f.Life<=0)continue;
            f.Flash=Math.Max(0,f.Flash-dt);
            f.SlowTime=Math.Max(0,f.SlowTime-dt);
            var delta=hero.Feet-f.Enemy;
            if(m.Hidden){
                m.Submerged=Math.Max(0,m.Submerged-dt);
                Travel(m,m.Target,dt*110);
                continue;
            }
            Battle.Strike(f,hero,gear,Unit(-delta));
            if(f.Life<=0)continue;
            if(m.Type==Kind.Sailor && !m.Dived && f.Life<m.MaxLife){
                m.Dived=true;m.Submerged=1;m.Warning=0;
                var behind=hero.Feet+Unit(delta)*35;
                m.Target=visit.Current.Open(behind)?behind:hero.Feet;
                continue;
            }
            if(m.Warning>0){
                m.Warning=Math.Max(0,m.Warning-dt);
                if(m.Plunge && m.Warning<.19f)Travel(m,m.Target,dt*750);
                if(m.Warning==0){
                    Impact(m,hero,gear);
                    m.Recovery=m.Type is Kind.Troll or Kind.Drake?1.6f:1;
                }
                continue;
            }
            m.Recovery=Math.Max(0,m.Recovery-dt);
            if(m.Recovery>0 || delta.Length()>182)continue;
            if(m.Type==Kind.Eel && !Pool(hero.Feet))continue;
            if(delta.Length()<=m.Range || m.Type==Kind.Eel){
                m.Warning=(m.Plunge?.86f:m.Type==Kind.Troll?1.1f:.68f)-.03f*(visit.Fallen-3);
                m.Target=hero.Feet;
                m.Origin=f.Enemy;
                continue;
            }
            var target=hero.Feet;
            if(delta.Length()>61 && m.Type is Kind.Fang or Kind.Brineclaw){
                var side=new Vector2(-delta.Y,delta.X);
                target+=Unit(side)*(i%2==0?34:-34);
            }
            float speed=m.Type switch {Kind.Fang=>87,Kind.Troll=>36,Kind.Knight=>66,_=>57};
            Travel(m,target,dt*(speed+3*(visit.Fallen-3))*(f.SlowTime>0?.5f:1));
        }
    }
}
