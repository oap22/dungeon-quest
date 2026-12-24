using System;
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

    static readonly int[] banks={2680,1660,695};
    int riverBank=-1;
    internal Vector2? heart;
    internal static readonly Vector2 RiverChest=RiverPoint(2150)+new Vector2(-86,0);
    internal bool BesideChest=>!Progress.RiverChest && Vector2.Distance(Feet,RiverChest)<28;

    readonly Foe[][] roaming=new Foe[3][];
    internal bool AtFalls=>Feet.X>RiverCenter(1190)+127 && Feet.Y is >=1174 and <=1205;
    internal float Spray {get;private set;}
    void EnterRiver()
    {
        riverBank=-1;
        Array.Clear(roaming);
        Hero.EnterEncounter(new Encounter{Foes=Array.Empty<Foe>(),Boundary=RiverBounds},Feet,
            Array.IndexOf(Directions,Facing));
        SetBank();
    }

    void SetBank()
    {
        int near=SafeWalk?-1:Array.FindIndex(banks,y=>Math.Abs(y-Feet.Y)<240);
        if(near==riverBank)return;
        if(!SafeWalk && riverBank>=0 && !Hero.Fight.Cleared){
            if(near<0 && Array.Exists(Hero.Fight.Foes,f=>f.Life>0 && Vector2.Distance(f.Enemy,Feet)<270))return;
            roaming[riverBank]=Hero.Fight.Foes;
        }
        riverBank=near;
        var encounter=Hero.Fight;
        encounter.Foes=Array.Empty<Foe>();
        encounter.Shot=null;
        encounter.Gallery=false;
        if(riverBank<0 || (Progress.BankClears & 1<<riverBank)!=0)return;
        int y=banks[riverBank];
        if(riverBank==2){
            var wing=Encounter.ShootingGallery();
            encounter.Gallery=true;
            encounter.Foes=wing.Foes;
            encounter.Foes[0].Enemy=RiverPoint(y);
            encounter.Foes[0].Life=3;
            encounter.FlightOffset=RiverPoint(y)-new Vector2(310,153);
            encounter.FlightSeed=31;
            encounter.FlightTarget=0;
            encounter.PauseToAim=true;
            encounter.Glide=Vector2.Zero;
        }else{
            encounter.Foes=new Foe[riverBank+1];
            for(int i=0;i<=riverBank;i++)encounter.Foes[i]=new Foe{
                Life=Encounter.SmallLife,Enemy=RiverPoint(y-i*34)+new Vector2(i*44-18,0)
            };
        }
        if(roaming[riverBank]!=null)encounter.Foes=roaming[riverBank];
    }

    void RiverStep(float dt,Vector2 input,bool attack,bool guard,Vector2 aim,bool use)
    {
        SetBank();
        Spray=Math.Max(0,Spray-dt);
        if(use && AtFalls && Spray==0){
            Spray=2.5f;
            GainHeart();
        }
        Hero.GuardHeld=guard;
        Hero.AimGuard(aim,Gear);
        if(attack)Hero.Swing(Gear);
        FightWithLoot(input,dt,riverBank*4);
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
            Progress.Deaths++;
            HoldGrudge();
            LoseDrops();
            Progress.BankClears=0;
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
