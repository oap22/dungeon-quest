using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

// The training ground of an agent that plays the traveller. Every fight runs in the rules of the game, through the
// practice room. Python steps many of them at once: see tools/hero_env.py and docs/handoffs/hero-agent.md.

/// <summary>What the agent may press. One decision holds for several frames.</summary>
internal static class HeroPad
{
    /// <summary>0 stands still. 1 to 8 are the eight directions, clockwise from east.</summary>
    internal const int Moves=9;
    internal enum Deed { None,Attack,Guard,Special,Heal,Use }
    internal const int Deeds=6;
    internal static Vector2 Way(int move)=>move==0?default:StreetRun.Way(move-1);
    /// <summary>The nearest of the eight directions. The tiny steps with which a scripted player only turns count as none.</summary>
    internal static int Toward(Vector2 way)=>way.LengthSquared()<StreetRun.StickDeadZoneSquared?0:((int)MathF.Round(MathF.Atan2(way.Y,way.X)*4/MathF.PI)+8)%8+1;
}

/// <summary>What the agent may see: only what the screen shows a player. Nets, habits, lessons, dice and the number of beaten
/// guardians stay out. Places are relative to the feet.</summary>
internal static class HeroSight
{
    /// <summary>The floor around the feet: how soon a blow lands on each cell, and where nobody can walk.</summary>
    internal const int Side=17,Cells=Side*Side;
    internal const float Cell=12,Ahead=2;
    internal const int Foes=8,PerFoe=7;
    internal static readonly string[] Weapons=WeaponCombat.All.Select(w=>w.Id).ToArray();
    internal static readonly string[] Hero=new[]{
        "hearts","hearts_full","potions","x","y","facing_x","facing_y","walks","way_x","way_y",
        "swing_left","swing_part","stroke_1","stroke_2","special_wait","special_charge","charging","guards","shield","two_hands",
        "falters","tangled","shaken","pushed","frozen_frame","light","reach","damage",
        "part","part_2","part_3","boss_left","prompt","stand_still","in_danger","danger_soon","shield_helps",
        "target","target_x","target_y","target_far","thing","thing_x","thing_y","thing_far","shot","shot_x","shot_y","shot_way_x","shot_way_y","shot_back"}
        .Concat(Weapons.Select(w=>"weapon_"+w)).ToArray();
    internal static readonly int Facts=Hero.Length+Foes*PerFoe;
    internal static readonly int Size=Facts+2*Cells;
    internal static string[] Names()=>Hero
        .Concat(Enumerable.Range(0,Foes).SelectMany(i=>new[]{"here","x","y","far","life","in_reach","flash"}.Select(n=>$"foe{i}_{n}")))
        .Concat(Enumerable.Range(0,Cells).Select(i=>$"blow_{i/Side}_{i%Side}"))
        .Concat(Enumerable.Range(0,Cells).Select(i=>$"wall_{i/Side}_{i%Side}")).ToArray();

    /// <returns>True if the traveller must not move at all.</returns>
    internal static bool Marks(Visit v,List<HeroMark> marks)
    {
        marks.Clear();
        if(v.Boss is {} boss)foreach(ref readonly var t in CollectionsMarshal.AsSpan(ThreatReader.Now(boss)))marks.Add(new(t));
        else if(v.Challenge is Bout bout){Add(bout.Blows,marks);if(bout is IronColossus eye)marks.Add(new(eye));}
        else if(v.Challenge is RiverTrial or OathTrial or ThirdTrial)Plain(v,marks);
        else if(v.Map==Visit.Place.Mill && v.Toad is {} toad)Add(toad.Blows,marks);
        else if(v.Deep?.Blow is {Landed:false,False:false} blow){
            if(blow.Kind==Blow.Form.Still)return blow.Time>blow.Warn-.4f;
            marks.Add(new(blow));
        }
        return false;
    }
    static void Add(List<Danger> blows,List<HeroMark> marks)
    {
        foreach(var b in blows)if(!b.Landed || b.Age<b.Live)marks.Add(new(b));
    }
    /// <summary>The five older champions keep no list of blows. A player reads theirs from the raised arm, the line or the
    /// anchor, so the ground that the blow will cross is worked out here from the same numbers.</summary>
    static void Plain(Visit v,List<HeroMark> marks)
    {
        void Path(Vector2 from,Vector2 way,float wide,float soon)=>marks.Add(new(from,way,wide,soon));
        var foes=v.Hero.Fight.Foes;
        for(int i=0;i<foes.Length;i++){
            var foe=foes[i];
            if(foe.Life<=0)continue;
            float left=foe.Attack;
            if(v.Challenge is RiverTrial river && left>1.15f){
                bool knight=river.Kind(foe)=="Knight";
                Path(foe.Enemy,river.Aim(i)*(knight?36:176)*(Math.Min(left,1.65f)-1.15f),knight?52:22,left-1.65f);
            }else if(v.Challenge is OathTrial oath && left>1.28f){
                bool heavy=i==0 && oath.Kind(foe)=="Sentinel";
                Path(foe.Enemy,oath.Intent[i]*(heavy?232:96)*(Math.Min(left,1.65f)-1.28f),heavy?30:40,left-1.65f);
            }else if(v.Challenge is ThirdTrial third){
                if(third.Sentinel){if(third.Clock is >0 and <3.05f)Path(foe.Enemy,third.Target-foe.Enemy,16,1.35f-third.Clock);}
                else if(left>.65f)Path(foe.Enemy,default,48,left-.72f);
            }
        }
    }
    /// <summary>The nearest foe of an older champion that a blade can hurt now.</summary>
    static Vector2? Bare(Visit v)
    {
        if(v.Challenge is RiverTrial {Healing:true} or ThirdTrial {Sentinel:true,ShieldGone:false})return null;
        Vector2? best=null;float least=0;
        var foes=v.Hero.Fight.Foes;var feet=v.Hero.Feet;
        for(int i=0;i<foes.Length;i++){
            var f=foes[i];
            if(f.Life<=0 || i==0 && f.Attack<=0 && !f.Pierced && v.Challenge is OathTrial oath && oath.Kind(f)=="Sentinel" && v.Gear.Item(Inventory.WeaponSlot)!="hammer")continue;
            float far=Vector2.DistanceSquared(f.Enemy,feet);
            if(best==null || far<least)(best,least)=(f.Enemy,far);
        }
        return best;
    }
    /// <summary>A person sees a shape that fills, not a clock: eight steps, 1 for ground that hurts now.</summary>
    internal static float Soon(float seconds)=>MathF.Ceiling((1-Math.Min(seconds/Ahead,.99f))*8)/8;
    /// <summary>A place to walk to for something other than a strike at a body: a light, a thread, a hook.</summary>
    static Vector2? Thing(Visit v)
    {
        if(v.Challenge is Bout bout)return bout.Handy ?? bout.Errand(v.Hero.Feet);
        if(v.Deep is {} deep){
            if(deep.Now==Below.Part.Walk)return Below.Middle;
            if(deep.Now==Below.Part.Give){
                Vector2? best=null;float least=0;
                for(int i=0;i<Below.Count;i++)if(deep.Ready(i)){
                    var place=Below.Place(i);
                    float far=Vector2.DistanceSquared(place,v.Hero.Feet);
                    if(best==null || far<least)(best,least)=(place,far);
                }
                return best;
            }
        }
        return null;
    }
    internal static Vector2? Target(Visit v)=>v.Boss!=null?v.Boss.Target:v.Challenge is RiverTrial or OathTrial or ThirdTrial?Bare(v):v.Challenge is Bout bout?bout.Open && bout.Hurtable?bout.At:null:
        v.Map==Visit.Place.Mill && v.Toad is {Open:true} or {Full:true}?v.Toad.Near(v.Hero.Feet):v.Deep is {} deep?deep.Shape>=0 && deep.ShapeUp>=1 && deep.ShapeFall<=0?deep.ShapeAt:deep.YouStands && !deep.Kneeling?deep.You.Enemy:null:null;

    static readonly Vector2[] eight=Array.ConvertAll(Enumerable.Range(0,8).ToArray(),i=>{float a=i*MathF.PI/4;return new Vector2(MathF.Cos(a),MathF.Sin(a));});
    /// <returns>True if the use button does something now.</returns>
    internal static bool See(HeroFight fight,Span<float> to)
    {
        var v=fight.Game;var hero=v.Hero;var battle=hero.Fight;var feet=hero.Feet;
        to.Clear();
        int at=0;
        string weapon=v.Gear.Item(Inventory.WeaponSlot);
        var profile=WeaponCombat.For(weapon);
        var marks=fight.Marks;
        bool still=Marks(v,marks);
        float soonest=float.MaxValue;bool shield=false;
        foreach(var m in marks)if(m.In<soonest && m.Covers(feet)){soonest=m.In;shield=m.Shield;}
        void Put(Span<float> s,float value)=>s[at++]=value;
        void Look(Span<float> s,int angle){var way=StreetRun.Way(angle);Put(s,way.X);Put(s,way.Y);}
        void Point(Span<float> s,Vector2? place)
        {
            if(place is not {} p){at+=4;return;}
            var d=p-feet;
            Put(s,1);Put(s,Math.Clamp(d.X/240,-1,1));Put(s,Math.Clamp(d.Y/240,-1,1));Put(s,Math.Min(1,d.Length()/240));
        }
        Put(to,hero.Hearts/hero.MaxHearts);Put(to,hero.MaxHearts/10f);Put(to,v.Filled/3f);
        Put(to,Math.Clamp((feet.X-240)/240,-1,1));Put(to,Math.Clamp((feet.Y-150)/150,-1,1));
        Look(to,hero.Facing);Put(to,hero.Moving?1:0);Look(to,hero.TravelDirection);
        Put(to,hero.SwingTime);Put(to,hero.SwingTime>0?hero.SwingProgress:0);
        Put(to,hero.ThrustNext(weapon)?1:0);Put(to,hero.Thrusts(weapon)?1:0);
        Put(to,hero.SpecialCooldown);Put(to,hero.SpecialCharge);Put(to,hero.SpecialCharging?1:0);
        Put(to,hero.Guarding(v.Gear)?1:0);Put(to,v.Gear.Item(Inventory.ShieldSlot)!=""?1:0);Put(to,profile.Hands-1);
        Put(to,hero.Falter);Put(to,hero.Tangled?1:0);Put(to,hero.Shaken/StreetRun.ShakeSeconds);
        Put(to,battle?.PushTime>0?1:0);Put(to,battle?.HitStop>0?1:0);Put(to,hero.Radiance/3f);Put(to,profile.Range/100);Put(to,profile.Damage/2);
        int part=fight.Part;bool prompt=fight.Prompt;
        Put(to,part==1?1:0);Put(to,part==2?1:0);Put(to,part==3?1:0);Put(to,fight.Left);
        Put(to,prompt?1:0);Put(to,still?1:0);
        Put(to,soonest<float.MaxValue?1:0);Put(to,soonest<float.MaxValue?Soon(soonest):0);Put(to,shield?1:0);
        Point(to,Target(v));Point(to,Thing(v));
        if(battle?.Shot is {} shot){
            var d=(shot.Position-feet)/240;
            Put(to,1);Put(to,Math.Clamp(d.X,-1,1));Put(to,Math.Clamp(d.Y,-1,1));Put(to,shot.Direction.X);Put(to,shot.Direction.Y);Put(to,shot.Reflected?1:0);
        }else at+=6;
        int own=Array.IndexOf(Weapons,weapon);
        if(own>=0)to[at+own]=1;
        at+=Weapons.Length;
        if(battle!=null){
            // The nearest first. A foe that cannot be marked with the guard button is hidden.
            int n=0;
            Span<(float Far,int Foe)> near=stackalloc (float,int)[Foes];
            for(int i=0;i<battle.Foes.Length;i++){
                if(!battle.CanMark(battle.Foes[i]))continue;
                float far=Vector2.DistanceSquared(battle.Foes[i].Enemy,feet);
                if(n==Foes && near[n-1].Far<=far)continue;
                int k=n<Foes?n++:n-1;
                for(;k>0 && near[k-1].Far>far;k--)near[k]=near[k-1];
                near[k]=(far,i);
            }
            for(int i=0;i<n;i++){
                var foe=battle.Foes[near[i].Foe];
                var s=to.Slice(at+PerFoe*i,PerFoe);
                var d=foe.Enemy-feet;
                s[0]=1;s[1]=Math.Clamp(d.X/240,-1,1);s[2]=Math.Clamp(d.Y/240,-1,1);s[3]=Math.Min(1,d.Length()/240);
                s[4]=Math.Min(1,foe.Life/10);s[5]=d.Length()<=profile.Range?1:0;s[6]=foe.Flash>0?1:0;
            }
        }
        at+=Foes*PerFoe;
        Maps(v,marks,feet,to[at..]);
        return prompt;
    }
    internal static void Maps(Visit v,List<HeroMark> marks,Vector2 feet,Span<float> to)
    {
        var blow=to[..Cells];
        if(marks.Count>0)HeroGround.Blows(CollectionsMarshal.AsSpan(marks),feet,blow);
        Span<uint> shut=stackalloc uint[Side];
        HeroGround.Walls(v,feet,shut);
        HeroGround.Fill(shut,to.Slice(Cells,Cells),blow);
    }
}

/// <summary>One fight after another for one agent.</summary>
internal sealed class HeroFight
{
    internal const float Frame=1f/60;
    internal enum End { None,Won,Fell,Late }
    readonly HeroPlan plan;
    readonly Random dice;
    internal readonly List<HeroMark> Marks=new();
    internal Visit Game {get;private set;}
    internal PracticeFoe Foe {get;private set;}
    internal int Task {get;private set;}
    internal int Frames {get;private set;}
    /// <summary>The seed of the current fight. The foe rolls its dice with it.</summary>
    internal int Seed {get;private set;}
    HeroPad.Deed last;
    float whole;
    /// <summary>What is left of the boss, 1 to 0, as its bar shows it. It never grows, so a boss that heals pays nothing twice.</summary>
    internal float Left {get;private set;}=1;
    (Visit.Place Map,string Area) door;
    HeroGuide guide;

    /// <param name="task">Its boss, for good. So every boss gets the same number of decisions, however long its fights are.</param>
    internal HeroFight(HeroPlan plan,int seed,int task){this.plan=plan;dice=new(seed);Task=task;Begin();}

    internal void Begin()
    {
        Foe=plan.Foes[Task];
        var setup=PracticeRoom.Against(new(),Foe) with {Part=plan.LateStarts?dice.Next(Foe.Parts.Length):0,Potions=plan.Potions};
        int pick=dice.Next(Math.Max(1,plan.Weapons.Length));
        // A few foes fall only to their own weapon.
        if(plan.Weapons.Length>0 && Foe.Weapon=="sword")setup=setup with {Weapon=plan.Weapons[pick]};
        Seed=dice.Next(1_000_000);
        // A new memory each time: the foe learns inside a fight and forgets it afterwards.
        Game=PracticeRoom.Start(setup,null,new PracticeMemory{Fights=Seed});
        Game.Hero.LockOn=true;
        door=(Game.Map,Game.Progress.Area);
        whole=Life();Left=1;last=HeroPad.Deed.None;Frames=0;guide=null;
        if(plan.Seconds<=0)return;
        // Up to half a second of walking, so no two fights begin on the same spot.
        var way=HeroPad.Way(dice.Next(HeroPad.Moves));
        for(int i=dice.Next(31);i>0;i--)Tick(way,false,false);
        Measure();
    }
    float Life()
    {
        double sum=0;
        if(Game.Hero.Fight is {} battle)foreach(var foe in battle.Foes)sum+=foe.Life;
        return (float)sum;
    }
    internal int Part=>Game.Boss?.Part ?? (Game.Deep is {} deep?Math.Clamp((int)deep.Now,1,3):Left>2/3f?1:Left>1/3f?2:3);
    internal bool Prompt=>Game.Chamber is not null && Game.Challenge!=null && Game.RoomPrompt!="";
    internal bool Won=>Game.PracticeWon || Game.Hero.Hearts>0 && !Gone && (Game.Boss is {Alive:false} || Game.Challenge is Bout {Beaten:true});
    bool Gone=>Game.Hero.Fight==null || Game.Transitioning || (Game.Map,Game.Progress.Area)!=door;
    void Measure()
    {
        float now=Won?0:Gone?Left:(Game.Boss,Game.Challenge,Game.Deep) switch{
            (HollowTrial t,_,_)=>t.Life/HollowTrial.TreeLife,(HeartTrial t,_,_)=>t.Life/HeartTrial.AllLights,(DeepTrial t,_,_)=>t.LifeLeft,(TombTrial t,_,_)=>t.LifeLeft,
            (LakeTrial t,_,_)=>t.LifeLeft,(DinnerTrial t,_,_)=>t.LifeLeft,(MemoryTrial t,_,_)=>t.LifeLeft,
            (_,Bout b,_)=>b.Life/b.FullLife,
            // It cannot be killed. Three shapes fall, then the likeness, then seven hearts go back.
            (_,_,{} d)=>d.Now switch{Below.Part.Walk=>1,Below.Part.Shapes=>.95f-.1f*d.ShapeIndex,Below.Part.You=>.65f-.15f*(1-d.You.Life/Below.YouLife),_=>.5f*(1-d.Returned/(float)Below.Count)},
            _=>whole<=0?1:Life()/whole};
        Left=Math.Clamp(Math.Min(Left,now),0,1);
    }
    void Tick(Vector2 move,bool attack,bool guard,bool use=false)
    {
        // Words in a fight go on by themselves.
        Game.Step(Frame,move,use || Game.Line!="",0,attack,guard);
        Frames++;
    }
    internal bool Allows(HeroPad.Deed deed)
    {
        var hero=Game.Hero;
        string weapon=Game.Gear.Item(Inventory.WeaponSlot);
        return deed switch{
            HeroPad.Deed.Attack=>!hero.Tangled && hero.Falter<=0 && hero.SwingTime<=.1f && (weapon!="starfall" || hero.SpecialCooldown<=0),
            HeroPad.Deed.Guard=>Game.Gear.Item(Inventory.ShieldSlot)!="",
            HeroPad.Deed.Special=>hero.SpecialCharging || WeaponCombat.For(weapon).SpecialSeconds>0 && hero.SpecialCooldown<=0 && !hero.Tangled && hero.Falter<=0,
            HeroPad.Deed.Heal=>Game.Filled>0 && hero.Hearts<hero.MaxHearts,
            HeroPad.Deed.Use=>Prompt,
            _=>true};
    }
    /// <summary>1 for each deed that does something now.</summary>
    /// <param name="prompt">What Prompt says now.</param>
    internal void Allowed(Span<byte> deeds,bool prompt)
    {
        var hero=Game.Hero;
        string weapon=Game.Gear.Item(Inventory.WeaponSlot);
        // Two deeds ask the same of the arms.
        bool free=!hero.Tangled && hero.Falter<=0;
        static byte One(bool yes)=>yes?(byte)1:(byte)0;
        deeds[(int)HeroPad.Deed.None]=1;
        deeds[(int)HeroPad.Deed.Attack]=One(free && hero.SwingTime<=.1f && (hero.SpecialCooldown<=0 || weapon!="starfall"));
        deeds[(int)HeroPad.Deed.Guard]=One(Allows(HeroPad.Deed.Guard));
        deeds[(int)HeroPad.Deed.Special]=One(hero.SpecialCharging || free && hero.SpecialCooldown<=0 && WeaponCombat.For(weapon).SpecialSeconds>0);
        deeds[(int)HeroPad.Deed.Heal]=One(Allows(HeroPad.Deed.Heal));
        deeds[(int)HeroPad.Deed.Use]=One(prompt);
    }
    /// <summary>One decision. A press counts once, on the first frame. Guard and special stay down for all of them.</summary>
    /// <returns>How the fight ended, if it did.</returns>
    internal End Act(int move,HeroPad.Deed deed)
    {
        if(!Allows(deed))deed=HeroPad.Deed.None;
        var hero=Game.Hero;
        var way=HeroPad.Way(move);
        hero.SpecialHeld=deed==HeroPad.Deed.Special;
        if(deed==HeroPad.Deed.Special && (last!=deed || !hero.SpecialCharging))hero.Special(Game.Gear);
        if(deed==HeroPad.Deed.Heal)Game.Drink();
        last=deed;
        for(int i=0;i<plan.Repeat;i++){
            Tick(way,deed==HeroPad.Deed.Attack && i==0,deed==HeroPad.Deed.Guard,deed==HeroPad.Deed.Use && i==0);
            if(Game.Practice.Fell || Game.Hero.Hearts<=0)return End.Fell;
            if(Won){Measure();return End.Won;}
            // Whoever walks out has not won.
            if(Gone)return End.Fell;
        }
        Measure();
        return Frames>=plan.Seconds*60?End.Late:End.None;
    }
    /// <summary>What the careful scripted player would press now, for a first teacher and as a measure. It reads exact warnings.</summary>
    internal (int Move,HeroPad.Deed Deed) Script()=>(guide??=new(Game)).Play(plan.Repeat*Frame);
}

/// <summary>The scripted players of the checks, behind the buttons of the agent.</summary>
internal sealed class HeroGuide(Visit v)
{
    readonly BoutPlayer bout=new(0);
    readonly System.Collections.Generic.List<HeroMark> marks=new();
    BelowProof below;
    internal (int,HeroPad.Deed) Play(float dt)
    {
        Vector2 move=default,aim=default;bool attack=false,guard=false,use=false;
        var hero=v.Hero;
        if(hero.Hearts<=2 && hero.Hearts<hero.MaxHearts-1 && v.Filled>0)return (0,HeroPad.Deed.Heal);
        if(v.Boss is {} boss)(move,attack,guard,aim)=Footwork.Careful(v,boss);
        else if(v.Challenge is Bout){(move,aim,attack)=bout.Play(v,dt);use=bout.Use;}
        else if(v.Challenge is RiverTrial or OathTrial or ThirdTrial){v.HoldFloor();(move,attack,aim,use)=Plain();v.LetFloor();}
        else if(v.Map==Visit.Place.Mill && v.Toad is {} toad)(move,attack,aim)=MillProof.Answer(toad,v);
        else if(v.Deep!=null){below??=new(v){Plans=true};below.Act();(move,attack,guard,aim)=below.Asked;}
        // The agent has no stick for the aim, so it turns to a foe before it strikes.
        if(attack && aim!=default && !Encounter.InArc(aim,hero.Facing,WeaponCombat.For(v.Gear.Item(Inventory.WeaponSlot)).ArcCosine))return (HeroPad.Toward(Vector2.Normalize(aim)),HeroPad.Deed.None);
        return (HeroPad.Toward(attack?default:move),use?HeroPad.Deed.Use:attack?HeroPad.Deed.Attack:guard?HeroPad.Deed.Guard:HeroPad.Deed.None);
    }
    /// <summary>Leave marked ground by the shortest way. Otherwise go to a foe that can be hurt, and strike it.</summary>
    (Vector2,bool,Vector2,bool) Plain()
    {
        var hero=v.Hero;var feet=hero.Feet;
        HeroSight.Marks(v,marks);
        bool Hot(Vector2 p)=>marks.Exists(m=>m.Covers(p) || m.Covers(p+new Vector2(8,0)) || m.Covers(p-new Vector2(8,0)) || m.Covers(p+new Vector2(0,8)) || m.Covers(p-new Vector2(0,8)));
        var foe=feet;float least=float.MaxValue;
        foreach(var f in hero.Fight.Foes)if(f.Life>0 && Vector2.DistanceSquared(f.Enemy,feet) is var gap2 && gap2<least)(foe,least)=(f.Enemy,gap2);
        bool Free(Vector2 p)=>!Hot(p) && Vector2.Distance(hero.Fight.Constrain(p),p)<1;
        // The free direction whose end is closest to a place, if it is closer than this. Of two equal ones the first.
        Vector2 Closest(Vector2 to,float far,float near)
        {
            Vector2 best=default;
            for(int i=1;i<HeroPad.Moves;i++){
                var p=feet+HeroPad.Way(i)*far;
                float d=Vector2.Distance(p,to);
                if(d<near && Free(p))(best,near)=(HeroPad.Way(i),d);
            }
            return best;
        }
        // The shortest way out, and of two the one that stays closer to the foe.
        if(Hot(feet))for(int far=8;far<=160;far+=8)if(Closest(foe,far,float.MaxValue) is var way && way!=default)return (way,false,default,false);
        Vector2 Near(Vector2 to)=>Closest(to,12,Vector2.Distance(feet,to)-2);
        if(v.Challenge is ThirdTrial {Sentinel:true,ShieldGone:false} shield)return shield.Prompt!=""?(default,false,default,true):(Near(foe),false,default,false);
        if(HeroSight.Target(v) is not {} goal)return default;
        var gap=goal-feet;
        var toward=gap.Length()<1?Vector2.UnitY:Vector2.Normalize(gap);
        if(gap.Length()<WeaponCombat.For(v.Gear.Item(Inventory.WeaponSlot)).Range-3)return (default,true,toward,false);
        return (Near(goal),false,default,false);
    }
}

/// <param name="Repeat">Frames of the game for one decision. 4 is 15 decisions a second.</param>
/// <param name="Seconds">A fight that lasts longer is cut off.</param>
/// <param name="LateStarts">Fights also start in their later parts.</param>
/// <param name="Discount">Of the learner. The reward for progress needs it, or it would change what the best play is.</param>
internal sealed record HeroPlan(PracticeFoe[] Foes,string[] Weapons,int Repeat,float Seconds,int Potions,bool LateStarts,float Discount);

// Python finds a class only in a namespace.
namespace Training
{
/// <summary>Many fights at once, for one learner. Python reads and writes the arrays in place.</summary>
public sealed class HeroBatch
{
    readonly HeroPlan plan;
    readonly HeroFight[] fights;
    readonly ParallelOptions threads;
    readonly float[] seen,last,reward,progress;
    readonly int[] actions,ends,tasks,frames,script;
    readonly byte[] allowed;
    readonly float[] before;
    /// <summary>A fight that ended stays over: it costs nothing more, and "ends" keeps how it went. For a measurement of one fight each.</summary>
    public bool Once {get;set;}
    static T[] Pinned<T>(int size)=>GC.AllocateArray<T>(size,true);

    /// <summary>Every boss of the practice room: the guardians and the champions.</summary>
    internal static PracticeFoe[] Bosses()=>PracticeRoom.Foes.Where(f=>f.Group is PracticeRoom.Guardians or PracticeRoom.Champions).ToArray();
    /// <summary>The name of each boss, in the order that a batch without a list of its own uses.</summary>
    public static string[] BossNames()=>Array.ConvertAll(Bosses(),f=>f.Name);
    public static string[] WeaponNames()=>HeroSight.Weapons;
    public static string[] SightNames()=>HeroSight.Names();
    public static int SightSize=>HeroSight.Size;
    public static int GridSide=>HeroSight.Side;
    public static int Moves=>HeroPad.Moves;
    public static int Deeds=>HeroPad.Deeds;

    /// <param name="bosses">Names from BossNames. None means all. The fights take them in turn, and a fight keeps its boss.</param>
    /// <param name="weapons">Each fight takes one of these. None means the sword.</param>
    public HeroBatch(int count,int seed,string[] bosses,string[] weapons,int repeat,float seconds,int potions,bool lateStarts,float discount,int cores)
    {
        if(count<1 || repeat<1 || seconds<=0 || discount is <=0 or >1)throw new ArgumentException("A batch needs fights, frames, seconds, and a discount up to 1");
        var all=Bosses();
        plan=new(bosses.Length==0?all:Array.ConvertAll(bosses,name=>Array.Find(all,f=>f.Name==name) ?? throw new ArgumentException($"No boss is called {name}. There are: "+string.Join(", ",BossNames()))),
            Array.ConvertAll(weapons,w=>HeroSight.Weapons.Contains(w)?w:throw new ArgumentException($"No weapon is called {w}. There are: "+string.Join(", ",HeroSight.Weapons))),
            repeat,seconds,potions,lateStarts,discount);
        threads=new(){MaxDegreeOfParallelism=cores>0?cores:Environment.ProcessorCount};
        fights=new HeroFight[count];before=new float[count];
        seen=Pinned<float>(count*HeroSight.Size);last=Pinned<float>(count*HeroSight.Size);reward=Pinned<float>(count);progress=Pinned<float>(count);
        actions=Pinned<int>(count*2);script=Pinned<int>(count*2);ends=Pinned<int>(count);tasks=Pinned<int>(count);frames=Pinned<int>(count);
        allowed=Pinned<byte>(count*(HeroPad.Moves+HeroPad.Deeds));
        Reset(seed);
    }
    /// <summary>Where Python finds an array. The batch must live as long as anyone uses it.</summary>
    public long Address(string name)=>(name switch{
        "seen"=>At(seen),"last"=>At(last),"reward"=>At(reward),"actions"=>At(actions),"script"=>At(script),
        "ends"=>At(ends),"tasks"=>At(tasks),"frames"=>At(frames),"progress"=>At(progress),"allowed"=>At(allowed),_=>throw new ArgumentException(name)}).ToInt64();
    static IntPtr At<T>(T[] array)=>Marshal.UnsafeAddrOfPinnedArrayElement(array,0);

    /// <summary>The same seed always gives the same fights for the same actions, on any number of cores.</summary>
    public void Reset(int seed)
    {
        Parallel.For(0,fights.Length,threads,i=>{
            fights[i]=new(plan,unchecked((int)(((uint)seed*2654435761u)^((uint)i*2246822519u))),i%plan.Foes.Length);
            before[i]=Worth(fights[i]);tasks[i]=fights[i].Task;ends[i]=frames[i]=0;reward[i]=0;progress[i]=0;
            Show(i);
        });
    }
    /// <summary>How well a fight stands, from -.5 to .5.</summary>
    static float Worth(HeroFight f)=>.5f*(f.Game.Hero.Hearts/f.Game.Hero.MaxHearts-f.Left);
    Span<float> Row(float[] from,int i)=>from.AsSpan(i*HeroSight.Size,HeroSight.Size);
    void Show(int i)
    {
        bool prompt=HeroSight.See(fights[i],Row(seen,i));
        var row=allowed.AsSpan(i*(HeroPad.Moves+HeroPad.Deeds),HeroPad.Moves+HeroPad.Deeds);
        row.Fill(1);
        fights[i].Allowed(row[HeroPad.Moves..],prompt);
    }
    /// <summary>One decision in every fight. A fight that ends starts again at once: "seen" shows the new one and "last" the end of the old one.
    /// "frames" and "progress" are those of the fight that the action went to.</summary>
    public void Step()=>Parallel.For(0,fights.Length,threads,i=>{
        if(Once && ends[i]!=0)return;
        var f=fights[i];
        int move=actions[i*2],deed=actions[i*2+1];
        if(move is <0 or >=HeroPad.Moves || deed is <0 or >=HeroPad.Deeds)throw new ArgumentException($"Fight {i} has no action {move}, {deed}");
        var end=f.Act(move,(HeroPad.Deed)deed);
        // A win is 1 and a fall is -1. The rest only pays early for progress, and comes to nothing over a whole fight.
        // A fight that is cut off is not over: the learner adds what it still expects.
        float now=end is HeroFight.End.Won or HeroFight.End.Fell?0:Worth(f);
        reward[i]=(end==HeroFight.End.Won?1:end==HeroFight.End.Fell?-1:0)+plan.Discount*now-before[i];
        ends[i]=(int)end;tasks[i]=f.Task;frames[i]=f.Frames;progress[i]=1-f.Left;
        if(end!=HeroFight.End.None){
            HeroSight.See(f,Row(last,i));
            if(Once)return;
            f.Begin();now=Worth(f);
        }
        before[i]=now;
        Show(i);
    });
    /// <summary>Fills "script" with what the careful scripted player would press now.</summary>
    public void Script()=>Parallel.For(0,fights.Length,threads,i=>{if(Once && ends[i]!=0)return;var (move,deed)=fights[i].Script();script[i*2]=move;script[i*2+1]=(int)deed;});
    internal HeroFight Fight(int i)=>fights[i];
    internal ReadOnlySpan<float> Seen=>seen;
    internal ReadOnlySpan<float> Rewards=>reward;
    internal ReadOnlySpan<int> Ends=>ends;
    internal ReadOnlySpan<int> Tasks=>tasks;
    internal int[] Actions=>actions;
    internal int[] Scripted=>script;
}
}
