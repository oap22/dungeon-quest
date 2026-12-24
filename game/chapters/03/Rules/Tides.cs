using System;
using System.Numerics;

internal sealed partial class ThirdTrial
{
    internal enum Tide { Slam, Sweep, Grip, Exposed, Hook, Grapple, Head, Rising, Flood }
    internal Tide Sea {get;private set;}
    internal static readonly Vector2[] Posts={new(105,92),new(375,92),new(105,200),new(375,200)};
    static readonly Vector2[] Edges={new(240,80),new(341,144),new(240,204),new(139,144)};
    internal readonly Foe Arm=new();
    internal int Arms=>Tier+2;
    internal int OpenArm=>Cycle%Arms;
    internal bool HighWater;
    bool anchored;
    int salvo;
    internal Vector2 Tip(int index)
    {
        float angle=2*MathF.PI*(index/(float)Arms+Cycle*.13f);
        return new(240+84*MathF.Cos(angle),144+44*MathF.Sin(angle));
    }
    internal int Post=>NearestFire(World.Hero.Feet);
    internal bool OnPost=>Vector2.Distance(World.Hero.Feet,Posts[Post])<39;
    internal bool Wet(Vector2 p)=>Vector2.Distance(p,Posts[NearestFire(p)])>=39;
    string HookPrompt=>!World.Tidehook?"":Sea==Tide.Hook?"Grapple":
        (Sea is Tide.Rising or Tide.Flood) && OnPost && !anchored?"Anchor":"";
    bool Hook()
    {
        if(HookPrompt=="Grapple"){TidePhase(Tide.Grapple,.52f);return true;}
        if(HookPrompt=="Anchor"){anchored=true;return true;}
        return false;
    }
    void BeginTide(Foe head)
    {
        Battle.Foes=new[]{head,Arm};
        Battle.LifeFloor=f=>f==Arm?0:Sea!=Tide.Head?f.Life:HighWater?0:(8+Tier)*.5f;
        Surface(head);
    }
    void Surface(Foe head)
    {
        head.Enemy=Edges[Cycle%4];salvo=0;
        TidePhase(Tide.Slam,1.55f*Haste);
    }
    void TidePhase(Tide stage,float duration)
    {
        if(stage is Tide.Slam or Tide.Sweep or Tide.Grip){
            if(Battle.Banned(stage.ToString())){AfterTide(stage,Battle.Foes[0]);return;}
            Battle.Used(stage.ToString());
        }
        Sea=stage;Duration=duration;Clock=0;Window=stage==Tide.Head?duration:0;
        Target=Battle.Seen(World.Hero.Feet);
        Arm.Life=0;Arm.Poison=0;
        if(stage==Tide.Exposed){
            Arm.Life=1;Arm.Enemy=Tip(OpenArm);Arm.HitThisSwing=false;
        }
    }
    internal bool UnderArm(Vector2 p)
    {
        return Sea switch {
            Tide.Slam=>Vector2.Distance(p,Target)<38+Tier*3,
            Tide.Sweep=>Math.Abs(p.Y-Target.Y)<23+Tier*2,
            Tide.Grip=>Vector2.Distance(p,Target)<32,
            Tide.Flood=>Wet(p),
            _=>false
        };
    }
    void TideStep(Foe head,float dt)
    {
        var hero=World.Hero;
        if(Sea==Tide.Grapple){
            var goal=head.Enemy+Unit(new Vector2(240,144)-head.Enemy)*26;
            hero.PullTo(goal,760*dt);
        }
        if(Sea==Tide.Head){
            Strike(head,WeaponCombat.For(World.Gear.Item(20)).Damage);
            if(!HighWater && head.Life<=(8+Tier)*.5f){
                HighWater=true;anchored=false;Battle.Shot=null;
                TidePhase(Tide.Rising,3.7f);
            }
        }
        if(Sea==Tide.Exposed){
            if(Arm.Life<=0 || Strike(Arm,1)){
                TidePhase(Tide.Hook,3);return;
            }
        }
        if(Sea==Tide.Flood && !anchored)hero.PullTo(new(240,145),(40+Tier*12)*dt);
        if(Sea==Tide.Slam && salvo==0 && Clock>.25f && Cycle%(3-Tier)==0){
            Shoot(head.Enemy,Target);salvo++;
        }
        if(Clock<Duration)return;
        if(UnderArm(hero.Feet)){
            if(Sea==Tide.Grip)hero.PullTo(head.Enemy,46);
            Hit(head.Enemy);
        }
        AfterTide(Sea,head);
    }
    /// <summary>What follows an attack. The Cut Name skips one that it holds back.</summary>
    void AfterTide(Tide done,Foe head)
    {
        switch(done){
            case Tide.Slam:TidePhase(Tide.Sweep,1.35f*Haste);break;
            case Tide.Sweep:TidePhase(Tide.Grip,1.2f*Haste);break;
            case Tide.Grip:TidePhase(Tide.Exposed,5*Mercy);break;
            case Tide.Grapple:TidePhase(Tide.Head,3.1f*Mercy);break;
            case Tide.Rising:TidePhase(Tide.Flood,1.7f+Tier*.45f);break;
            case Tide.Head when HighWater:
                anchored=false;TidePhase(Tide.Rising,3.7f);break;
            default:Cycle++;Surface(head);break;
        }
    }
}
