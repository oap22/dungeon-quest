using System;
using System.Numerics;

internal sealed partial class ThirdTrial
{
    internal enum Stance { Ice, Thrust, Sweep, Throw, Embedded, Wave, Dive, Frenzy, Parry, Counter, Rest }
    internal bool Lancer=>Species=="Abyssal Lancer";
    internal bool Duel=>Lancer || Species=="Commander Eirik";
    internal Stance Pose;
    internal bool Disarmed;
    internal Vector2 Spear;
    internal bool Open=>Pose is Stance.Rest or Stance.Frenzy or Stance.Embedded;
    string DuelPrompt=>Pose==Stance.Ice && World.Progress.Taken.Contains("grove:Ember Lantern") &&
        Vector2.Distance(World.Feet,Battle.Foes[0].Enemy)<54?"Ember Lantern":
        Pose==Stance.Embedded && World.Tidehook && Vector2.Distance(World.Feet,Spear)<75?"Hook trident":"";
    void BeginDuel(Foe foe)
    {
        Battle.LifeFloor=f=>Open?0:f.Life;
        if(Lancer)Stand(Stance.Thrust,1.55f);
        else Stand(Stance.Ice,0);
    }
    bool DuelUse()
    {
        if(DuelPrompt=="Ember Lantern"){Stand(Stance.Parry,1.45f);return true;}
        if(DuelPrompt!="Hook trident")return false;
        Disarmed=true;
        Stand(Stance.Frenzy,4.5f);
        return true;
    }
    void Stand(Stance next,float seconds)
    {
        if(next is Stance.Thrust or Stance.Sweep or Stance.Throw or Stance.Wave or Stance.Dive){
            if(Battle.Banned(next.ToString())){AfterStance(next,Battle.Foes[0],false);return;}
            Battle.Used(next.ToString());
        }
        Pose=next;Clock=0;Duration=seconds;
        Target=Battle.Seen(World.Hero.Feet);
        if(next==Stance.Throw)Spear=Vector2.Clamp(Target,new(94,89),new(386,204));
    }
    internal bool DuelDanger(Vector2 p)
    {
        var from=Battle.Foes[0].Enemy;
        var d=p-from;
        Vector2 axis=Unit(Target-from);
        return Pose switch {
            Stance.Sweep=>d.Length()<78,
            Stance.Wave=>Math.Abs(p.Y-Target.Y)<20,
            Stance.Dive=>Vector2.Distance(p,Target)<42,
            Stance.Counter or Stance.Thrust or Stance.Throw=>Vector2.Dot(d,axis)>0 &&
                Math.Abs(d.X*axis.Y-d.Y*axis.X)<15 && d.Length()<(Pose==Stance.Throw?320:117),
            _=>false
        };
    }
    void DuelStep(Foe f,float dt)
    {
        if(Pose==Stance.Ice)return;
        var feet=World.Hero.Feet;
        if(Pose==Stance.Parry && World.Hero.Hits(f.Enemy-feet,World.Gear)){
            Stand(Stance.Counter,.65f);
            return;
        }
        if(Open){
            Strike(f,WeaponCombat.For(World.Gear.Item(20)).Damage*(Pose==Stance.Frenzy?1.6f:1));
            if(f.Life<=0)return;
            if(Pose==Stance.Frenzy){
                float d=Vector2.Distance(feet,f.Enemy);
                if(d>32)f.Enemy=Visit.FloorPoint(f.Enemy+Unit(feet-f.Enemy)*dt*62);
                if(Clock%1.45f>1.35f && d<38)Hit(f.Enemy,.5f);
            }
        }
        if(Clock<Duration)return;
        if(DuelDanger(feet))Hit(f.Enemy);
        AfterStance(Pose,f,true);
    }
    /// <summary>What follows an attack. One that the Cut Name holds back never happened.</summary>
    void AfterStance(Stance done,Foe f,bool struck)
    {
        switch(done){
            case Stance.Thrust: Stand(Stance.Sweep,1.2f);break;
            case Stance.Sweep:Stand(Lancer?Stance.Throw:Stance.Wave,1.35f);break;
            case Stance.Throw:if(struck)Stand(Stance.Embedded,2.8f);else Stand(Stance.Wave,1.15f);break;
            case Stance.Embedded:Stand(Stance.Wave,1.15f);break;
            case Stance.Wave:Stand(Lancer?Stance.Dive:Stance.Rest,Lancer?1.15f:3.5f);break;
            case Stance.Dive:
                if(struck)f.Enemy=Vector2.Clamp(Target,new(135,88),new(345,195));
                Stand(Stance.Rest,3.5f);break;
            case Stance.Parry:
            case Stance.Counter:Stand(Stance.Sweep,1.15f);break;
            default:Stand(Lancer?Stance.Thrust:Stance.Parry,1.4f);break;
        }
    }
}
