using System;
using System.Numerics;

internal sealed partial class ThirdTrial
{
    internal enum Frost { Hesitate, Bite, Sweep, Breath, Dive, Hail, Run, Fall, Whiteout, Exhausted }
    internal Frost Move {get;private set;}
    internal int Flight {get;private set;}
    internal static readonly Vector2[] Fires={new(115,85),new(365,85),new(115,205),new(365,205)};
    internal static readonly Vector2[] Pillars={new(175,145),new(305,145)};
    internal readonly bool[] Lit=new bool[4];
    internal readonly bool[] Broken=new bool[2];
    internal Vector2 Target;
    internal int Waves;
    internal float Duration;
    int combo;
    internal float WinterLife=>8+Tier;
    internal static int NearestFire(Vector2 p)=>(p.X<240?0:1)+(p.Y<145?0:2);
    internal bool Warm(Vector2 p){
        int i=NearestFire(p);
        return Lit[i] && Vector2.Distance(Fires[i],p)<=43;
    }
    string FirePrompt {
        get {
            int i=NearestFire(World.Feet);
            return World.Has("Ember Brazier") && !Lit[i] && Vector2.Distance(World.Feet,Fires[i])<37?"Ember Brazier":"";
        }
    }
    void BeginWinter(Foe boss)
    {
        Battle.LifeFloor=f=>Move!=Frost.Exhausted?f.Life:WinterLife*(Flight==0?.65f:Flight==1?.30f:0);
        boss.Enemy=new(240,105);
        Windup(Frost.Hesitate,2.4f-.5f*Tier);
    }
    void Windup(Frost move,float duration)
    {
        if(move is Frost.Bite or Frost.Sweep or Frost.Breath or Frost.Dive or Frost.Hail or Frost.Run){
            if(Battle.Banned(move.ToString())){AfterFrost(move,Battle.Foes[0],false);return;}
            Battle.Used(move.ToString());
        }
        Move=move;Clock=0;
        // The hesitation has its own pace, and a whiteout needs time to reach a fire.
        Duration=duration*(move is Frost.Hesitate or Frost.Whiteout?1:move==Frost.Exhausted?Mercy:Haste);
        Window=move==Frost.Exhausted?Duration:0;
        Target=Battle.Seen(World.Hero.Feet);
    }
    bool BehindCover(Vector2 p,int i)
    {
        if(Broken[i])return false;
        Vector2 from=Battle.Foes[0].Enemy;
        Vector2 ray=p-from;
        float depth=Vector2.Dot(Pillars[i]-from,Unit(ray));
        return depth>0 && depth<ray.Length() && Vector2.Distance(from+Unit(ray)*depth,Pillars[i])<17;
    }
    internal bool Frozen(Vector2 p)
    {
        var origin=Battle.Foes[0].Enemy;
        var d=p-origin;
        return Move switch {
            Frost.Bite=>d.Length()<62 && Vector2.Dot(Unit(d),Unit(Target-origin))>.4f,
            Frost.Sweep=>d.Length()<84,
            Frost.Breath=>Vector2.Dot(Unit(d),Unit(Target-origin))>.90f && !BehindCover(p,0) && !BehindCover(p,1),
            Frost.Dive=>Vector2.Distance(p,Target)<42,
            Frost.Hail=>Vector2.Distance(p,Target)<28 || Math.Abs(Math.Abs(p.X-Target.X)-82)<13,
            Frost.Run=>Math.Abs(p.Y-Target.Y)<22,
            Frost.Whiteout=>!Warm(p),
            _=>false
        };
    }
    void WinterStep(Foe boss)
    {
        if(Move==Frost.Exhausted){
            Strike(boss,WeaponCombat.For(World.Gear.Item(20)).Damage/(1+Tier*.11f));
            if(Flight<2 && boss.Life<=WinterLife*(Flight==0?.65f:.30f)){
                boss.Life=WinterLife*(Flight==0?.65f:.30f);
                Flight++;combo=0;
                if(Flight==1)Windup(Frost.Dive,1.5f);
                else {Array.Clear(Lit);Windup(Frost.Fall,1.6f);}
                return;
            }
        }
        if(Clock<Duration)return;
        var feet=World.Hero.Feet;
        bool hit=Frozen(feet);
        if(hit)Hit(boss.Enemy);
        AfterFrost(Move,boss,true);
    }
    /// <summary>What follows an attack. One that the Cut Name holds back never happened.</summary>
    void AfterFrost(Frost done,Foe boss,bool struck)
    {
        var feet=World.Hero.Feet;
        switch(done){
            case Frost.Hesitate: Windup(Frost.Bite,1.15f);break;
            case Frost.Bite: Windup(Frost.Sweep,1.1f);break;
            case Frost.Sweep: Windup(Frost.Breath,1.35f);break;
            case Frost.Breath:
                for(int i=0;i<Pillars.Length && struck;i++)if(BehindCover(feet,i))Broken[i]=true;
                if(combo++<Tier)Windup(Frost.Breath,1.25f);
                else Windup(Frost.Exhausted,4.2f);
                break;
            case Frost.Dive:
                if(struck)boss.Enemy=Vector2.Clamp(Target,new(178,88),new(302,192));
                Windup(Frost.Hail,1.25f);break;
            case Frost.Hail: Windup(Frost.Run,1.1f);break;
            case Frost.Run:
                if(combo++<Tier)Windup(Frost.Dive,1.3f);
                else Windup(Frost.Exhausted,4.2f);
                break;
            case Frost.Fall:
                Waves=0; Windup(Frost.Whiteout,5);break;
            case Frost.Whiteout:
                if(++Waves<2+Tier)Windup(Frost.Whiteout,.95f);
                else Windup(Frost.Exhausted,5);
                break;
            case Frost.Exhausted:
                combo=0;Cycle++;
                if(Flight==0)Windup(Frost.Bite,1.2f);
                else if(Flight==1)Windup(Frost.Dive,1.4f);
                else {Array.Clear(Lit);Windup(Frost.Fall,1.6f);}
                break;
        }
    }
}
