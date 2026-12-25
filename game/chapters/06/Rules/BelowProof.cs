using System;
using System.Linq;
using System.Numerics;

public sealed partial class Visit
{
    static partial void PlayLastFight(Visit visit,Action<Visit,string> capture)=>new BelowProof(visit,capture).Play();
    /// <summary>Three full bottles for a rehearsal.</summary>
    internal void FillBottles(){Potion=true;Progress.ExtraFills=2;for(int i=0;i<3;i++)Pack("potion");}
    /// <summary>The puddle is poured. The first time it is wrong, the second time it is right.</summary>
    internal static Visit AtPuddle(bool again)
    {
        var v=AtDepth(0);
        v.Deep=null;v.Under=false;v.Map=Place.Bridge;v.Feet=Puddle+new Vector2(-14,6);
        v.Hero.EnterEncounter(null,v.Feet,2);
        v.Progress.Rippled=v.Progress.Returned=again;
        v.Hero.MaxHearts=v.EarnedHearts;
        v.Camera=View.Hold(v.Feet-new Vector2(195,168),0,0,720,360);
        return v;
    }
    /// <summary>A traveller beside the last puddle, for checks and pictures. The story is not played.</summary>
    internal static Visit AtDepth(int part,string weapon="saber",string shield="greatshield",int graces=7)
    {
        var v=new Visit{Map=Place.Bridge,Feet=Puddle,Facing="s"};
        v.Quest=true;v.Scene=Beat.Free;v.EquipLoan(true);
        v.Gear.Slots[Inventory.WeaponSlot]=weapon;
        v.Gear.Slots[Inventory.ShieldSlot]=Inventory.TwoHanded(weapon)?"":shield;
        v.Progress.Victories=Below.Guardians[..graces];
        v.Progress.Blessed=v.Progress.Rippled=true;
        v.Progress.Farewell=4;v.Progress.Depth=part;v.Progress.Splashed=v.entered=true;
        v.Descend();
        return v;
    }
}

/// <summary>Plays the last fight with the same actions as a player.</summary>
/// <remarks>It sees only what the floor shows, reacts late and walks at the traveller's pace.</remarks>
internal sealed class BelowProof(Visit visit,Action<Visit,string> capture=null)
{
    const float Tick=1f/60;
    internal const float Reaction=.3f;
    internal readonly Visit V=visit;
    internal float Seconds;
    internal int Falls,Hits,Blows;
    internal readonly float[] Lost=new float[Below.Count];
    float before;
    /// <summary>It only says what it would do in "Asked". Somebody else plays, and drinks.</summary>
    internal bool Plans {get;init;}
    internal Pad Asked {get;private set;}
    Blow seen;
    void Need(bool ok,string label)
    {
        if(!ok)throw new Exception($"{label}: {V.Deep?.Now} {V.Feet} hearts {V.Hero.Hearts}/{V.Hero.MaxHearts} given {V.Deep?.Returned} after {Seconds:F0} s");
    }
    static readonly Vector2[] ways=Enumerable.Range(0,16).Select(i=>new Vector2(MathF.Cos(i*MathF.Tau/16),MathF.Sin(i*MathF.Tau/16))).ToArray();
    /// <summary>The nearest floor outside the strike.</summary>
    Vector2 Safe(Blow b)
    {
        for(int r=6;r<230;r+=6){
            Vector2? best=null;float low=float.MaxValue;
            foreach(var way in ways){
                var p=V.Feet+way*r;
                if(V.Deep.Floor(p)!=p || b.Covers(p) || b.Covers(p+way*5))continue;
                float near=Vector2.Distance(p,Below.Middle);
                if(near<low){low=near;best=p;}
            }
            if(best is Vector2 found)return found;
        }
        return V.Feet;
    }
    void Step(Vector2 move,bool attack=false,bool guard=false,Vector2 aim=default)
    {
        if(Plans){Asked=new(move,attack,guard,aim);return;}
        V.Step(Tick,move,false,attack:attack,guard:guard,aim:aim);
        Seconds+=Tick;
        if(V.Deep==null)return;
        if(V.Hero.Hearts<before-.01f)Hits++;
        before=V.Hero.Hearts;
    }
    /// <summary>One decision and one step.</summary>
    internal void Act(bool careful=true)
    {
        var deep=V.Deep;
        var hero=V.Hero;
        if(deep.Blow!=seen){seen=deep.Blow;if(seen is {False:false})Blows++;}
        var b=deep.Blow;
        if(hero.Hearts<=0){Step(default);return;}
        if(careful && !Plans && hero.Hearts<hero.MaxHearts*.4f)V.Drink();
        if(deep.Now==Below.Part.Walk){
            var to=Below.Middle-V.Feet;
            Step(to.Length()>30?Vector2.Normalize(to):default);
            return;
        }
        // A person needs a moment to read the floor.
        if(careful && b is {False:false} && b.Time>=Reaction && !b.Landed){
            if(b.Kind==Blow.Form.Still){if(b.Time>b.Warn-.25f){Step(default);return;}}
            else if(b.Covers(V.Feet)){
                var off=Safe(b)-V.Feet;
                Step(off.LengthSquared()>.5f?Vector2.Normalize(off):default);
                return;
            }else if(b.Kind is Blow.Form.Ring or Blow.Form.Cross){Step(default);return;}
        }
        // Put it on its knees, then use the time. A long way off is good enough too.
        if(deep.Now==Below.Part.Give && (deep.Kneeling || deep.Held>0 || deep.SinceGiven<1 || Vector2.Distance(deep.You.Enemy,V.Feet)>130)){
            int next=Enumerable.Range(0,Below.Count).Where(deep.Ready).OrderBy(i=>Vector2.Distance(V.Feet,Below.Place(i))).First();
            var way=Below.Place(next)-V.Feet;
            if(way.Length()<8){Step(default);return;}
            var step=Vector2.Normalize(way);
            // Walk round the likeness.
            var body=deep.You.Enemy-V.Feet;
            if(body.Length()<34 && Vector2.Dot(body,step)>0)step=Vector2.Normalize(step+new Vector2(-body.Y,body.X)/body.Length()*1.4f);
            Step(step);
            return;
        }
        var foe=deep.Shape>=0 && deep.Now==Below.Part.Shapes?deep.ShapeAt:deep.You.Enemy;
        var d=foe-V.Feet;
        bool open=deep.Now==Below.Part.Shapes?deep.Shape>=0 && deep.ShapeUp>=1 && deep.ShapeFall<=0:!deep.Kneeling && deep.YouStands;
        float reach=WeaponCombat.For(V.Gear.Item(Inventory.WeaponSlot)).Range-6;
        if(!open || d.Length()<1){Step(default);return;}
        if(b!=null && careful && !b.Landed && b.Kind!=Blow.Form.Still && b.Covers(V.Feet+Vector2.Normalize(d)*4)){Step(default);return;}
        if(d.Length()>reach)Step(Vector2.Normalize(d));
        else Step(Vector2.Normalize(d)*.3f,attack:hero.SwingTime==0);
    }
    internal void Play(float limit=1200)
    {
        Need(V.Under && V.Deep!=null,"not under the puddle");
        before=V.Hero.Hearts;
        var part=(Below.Part)(-1);int shape=-1,given=0;bool warned=false,held=false;
        while(V.Under){
            Need(Seconds<limit,"no end");
            var deep=V.Deep;
            if(deep.Now!=part){part=deep.Now;if(part!=Below.Part.Walk)capture?.Invoke(V,"below-"+part);warned=false;}
            if(deep.Now==Below.Part.Shapes && deep.Blow is {False:false} b && b.Time>.5f && shape!=deep.Shape){shape=deep.Shape;capture?.Invoke(V,"below-shape-"+Below.Guardians[shape]);}
            if(deep.Now is Below.Part.You && deep.Blow is {Time:>.5f} && !warned){warned=true;capture?.Invoke(V,"below-warning");}
            if(deep.Now==Below.Part.Give && deep.Held>1.4f && !held){held=true;capture?.Invoke(V,"below-hold");}
            if(deep.Returned>given){given=deep.Returned;Need(V.Hero.MaxHearts==10-given,"a heart stays");if(given is 1 or 4 or 7)capture?.Invoke(V,"below-given-"+given);}
            if(deep.Returned<given){given=0;Falls++;}
            if(deep.Now is Below.Part.Asleep){Step(default);continue;}
            // A save in the fight always opens beside the puddle.
            Act();
        }
        Need(V.Progress.Returned && V.Hero.MaxHearts==3,"three hearts");
    }
}
