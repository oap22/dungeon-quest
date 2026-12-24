using System;
using System.Linq;
using System.Numerics;

public sealed partial class Visit
{
    internal const int RiverLength=3450;
    internal static float RiverCenter(float y)=>240+66*MathF.Sin(y/157)+25*MathF.Sin(y/79);
    internal static Vector2 RiverPoint(float y)=>new(RiverCenter(y),y);
    internal static bool Footbridge(float y)=>y is >=636 and <=752;
    // The bank curves away where the side stream meets the river.
    internal static float StreamMouth(float y)
    {
        const float radius=30;
        float inside=radius-Math.Max(636-y,y-752);
        return inside<=0 || Footbridge(y)?0:radius-MathF.Sqrt(Math.Max(0,radius*radius-inside*inside));
    }
    internal static Vector2 RiverBounds(Vector2 p)
    {
        float y=Math.Clamp(p.Y,0,RiverLength);
        float x=RiverCenter(y);
        float span=Footbridge(y)?33:105;
        float right=y is >=1174 and <=1205?RiverCenter(1190)+151:x+span-StreamMouth(y);
        var point=new Vector2(Math.Clamp(p.X,x-span,right),y);
        if(Math.Abs(y-RiverChest.Y)<12 && Math.Abs(point.X-RiverChest.X)<15)
            point.X=RiverChest.X+(point.X<RiverChest.X?-15:15);
        return point;
    }

    /// <summary>Where each band waits. The first three keep the places and the numbers of older saves.</summary>
    static readonly int[] banks={2680,1660,695,2290,1975,1345,1010};
    internal const int MillBands=7,MothBank=2;
    int riverBank=-1;
    internal Vector2? heart;
    internal static readonly Vector2 RiverChest=RiverPoint(2150)+new Vector2(-86,0);
    internal bool BesideChest=>!Progress.RiverChest && Vector2.Distance(Feet,RiverChest)<28;

    /// <summary>Puts a traveller just south of one band. The other bands are gone.</summary>
    internal void MeetBand(int bank)
    {
        Map=Place.Riverside;
        Progress.BankClears=(1<<MillBands)-1 & ~(1<<bank);
        Feet=RiverPoint(banks[bank]+96);
        EnterRiver();
    }
    readonly MillFolk[] bands=new MillFolk[MillBands];
    Foe[] moth;
    /// <summary>The band on this stretch of the mill road, or null.</summary>
    internal MillFolk Folk=>Map==Place.Riverside && riverBank>=0?bands[riverBank]:null;
    internal bool AtFalls=>Feet.X>RiverCenter(1190)+127 && Feet.Y is >=1174 and <=1205;
    internal float Spray {get;private set;}
    void EnterRiver()
    {
        riverBank=-1;
        Array.Clear(bands);
        moth=null;
        Hero.EnterEncounter(new Encounter{Foes=Array.Empty<Foe>(),Boundary=RiverBounds},Feet,
            Array.IndexOf(Directions,Facing));
        SetBank();
    }

    void SetBank()
    {
        int near=SafeWalk?-1:Array.FindIndex(banks,y=>Math.Abs(y-Feet.Y)<158);
        if(near==riverBank)return;
        // A band follows for a while. It gives up when the traveller is far enough away.
        if(!SafeWalk && riverBank>=0 && !Hero.Fight.Cleared &&
            Array.Exists(Hero.Fight.Foes,f=>f.Life>0 && Vector2.Distance(f.Enemy,Feet)<200))return;
        riverBank=near;
        var encounter=Hero.Fight;
        encounter.Foes=Array.Empty<Foe>();
        encounter.Shot=null;
        encounter.Gallery=false;
        encounter.Pattern=null;
        encounter.KindOf=null;
        encounter.Movable=null;
        if(riverBank<0 || (Progress.BankClears & 1<<riverBank)!=0)return;
        int y=banks[riverBank];
        if(riverBank==MothBank){
            encounter.Gallery=true;
            if(moth==null){
                moth=Encounter.ShootingGallery().Foes;
                moth[0].Enemy=RiverPoint(y);
                moth[0].Life=3;
            }
            encounter.Foes=moth;
            encounter.FlightOffset=RiverPoint(y)-new Vector2(310,153);
            encounter.FlightSeed=31;
            encounter.FlightTarget=0;
            encounter.PauseToAim=true;
            encounter.Glide=Vector2.Zero;
            return;
        }
        var folk=bands[riverBank]??=Gather(encounter,riverBank,y);
        encounter.Foes=folk.Foes;
        encounter.Pattern=folk.Tick;
        encounter.Unnoticed=folk.Asleep;
        encounter.KindOf=foe=>Array.Find(folk.Band,r=>r.Body==foe)?.Kind ?? "";
        encounter.Movable=_=>true;
    }
    MillFolk Gather(Encounter encounter,int bank,int y)
    {
        Vector2 At(float x,float up)=>RiverPoint(y-up)+new Vector2(x,0);
        (string,Vector2,float)[] band=bank switch{
            0=>new[]{("Strawman",At(-62,0),3f)},
            1=>new[]{("Strawman",At(-66,0),3f),("Strawman",At(58,26),3f)},
            3=>new[]{("Neighbour",At(30,20),3f)},
            4=>Enumerable.Range(0,5).Select(i=>("Corn Doll",At(-48+24*i,i%2*16),1f)).ToArray(),
            5=>new[]{("Plough Horse",At(-20,24),4f)},
            _=>new[]{("Mower",At(-46,10),4f)}
        };
        return new(encounter,HabitOf,Learn,band);
    }
    /// <summary>What the enemies know about one habit of this traveller, from -1 to 1. Every foe reads the same profile.</summary>
    internal float HabitOf(int habit)=>Progress.Habits[habit];
    internal void Learn(int habit,float value)=>Habit.Note(Progress.Habits,habit,Math.Clamp(value,-1,1));

    void RiverStep(float dt,Vector2 input,bool attack,bool guard,Vector2 aim,bool use)
    {
        SetBank();
        Spray=Math.Max(0,Spray-dt);
        if(use && AtFalls && Spray==0){
            Spray=2.5f;
            GainHeart();
        }
        Hero.Hold(guard,aim,Gear);
        if(attack)Hero.Swing(Gear);
        FightWithLoot(input,dt,riverBank>MothBank?RoadLoot+riverBank:riverBank*4);
        Feet=Hero.Feet;
        Distance=Hero.Travel;
        Moving=Hero.Moving;
        Facing=Hero.Facing switch {1 or 2 or 3=>"s",5 or 6 or 7=>"n",0=>"e",_=>"w"};
        if(riverBank>=0 && Hero.Fight.Cleared && (Progress.BankClears & 1<<riverBank)==0){
            Progress.BankClears|=1<<riverBank;
        }
        if(Hero.Hearts>0 && use && BesideChest){
            Progress.RiverChest=true;
            Progress.RiverCoin=true;
            GainGold(1);
            GainHeart();
        }
        Progress.Health=Hero.Hearts;
        Follow(1-MathF.Exp(-dt*9));
        if(Hero.Hearts<=0){
            if(Practice!=null){Practice.Fell=true;return;}
            Progress.Deaths++;
            HoldGrudge();
            LoseDrops();
            // A beaten band stays beaten. Only the one that won still waits.
            Hero.ChangeHealth(Hero.MaxHearts);
            Progress.Health=Hero.Hearts;
            Revival=4.5f;
            // The inn is shut in the famine. The traveller wakes by the lantern where the sword was.
            if(Starving)Transfer(Place.Green,new(387,122),"n");
            else Transfer(Place.Inn,new(240,312),"n");
        }else if(Feet.Y<2)Transfer(Place.Mill,new(297,227),"n");
        else if(Feet.Y>RiverLength-2)Transfer(Place.Green,new(387,64),"s");
    }
}
