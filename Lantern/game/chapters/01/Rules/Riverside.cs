using System;
using System.Numerics;

public sealed partial class Visit
{
    internal const int RiverLength=3450;
    internal static float RiverCenter(float y)=>240+66*MathF.Sin(y/157)+25*MathF.Sin(y/79);
    internal static Vector2 RiverPoint(float y)=>new(RiverCenter(y),y);
    internal static bool Footbridge(float y)=>y is >=636 and <=752;
    internal static Vector2 RiverBounds(Vector2 p)
    {
        float y=Math.Clamp(p.Y,0,RiverLength);
        float x=RiverCenter(y);
        float span=Footbridge(y)?33:105;
        return new(Math.Clamp(p.X,x-span,x+span),y);
    }

    static readonly int[] banks={2680,1660,695};
    int riverBank=-1;
    internal Vector2? heart;
    internal static readonly Vector2 RiverChest=RiverPoint(2150)+new Vector2(-86,0);
    internal bool BesideChest=>!Progress.RiverChest && Vector2.Distance(Feet,RiverChest)<28;

    void EnterRiver()
    {
        riverBank=-1;
        Hero.EnterEncounter(new Encounter{Foes=Array.Empty<Foe>(),Boundary=RiverBounds},Feet,
            Array.IndexOf(Directions,Facing));
        SetBank();
    }

    void SetBank()
    {
        int near=SafeWalk?-1:Array.FindIndex(banks,y=>Math.Abs(y-Feet.Y)<240);
        if(near==riverBank)return;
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
    }

    void RiverStep(float dt,Vector2 input,bool attack,bool guard,Vector2 aim,bool use)
    {
        SetBank();
        Hero.GuardHeld=guard;
        Hero.AimGuard(aim,Gear);
        if(attack)Hero.Swing(Gear);
        Hero.Step(input,false,dt,Gear);
        Feet=Hero.Feet;
        Distance=Hero.Travel;
        Moving=Hero.Moving;
        Facing=Hero.Facing switch {1 or 2 or 3=>"s",5 or 6 or 7=>"n",0=>"e",_=>"w"};
        if(riverBank>=0 && Hero.Fight.Cleared && (Progress.BankClears & 1<<riverBank)==0){
            Progress.BankClears|=1<<riverBank;
            heart=Hero.Fight.Foes[0].Enemy;
        }
        if(Hero.Hearts>0 && heart is Vector2 drop && Vector2.Distance(drop,Feet)<24 && Hero.Hearts<StreetRun.MaxHearts){
            Hero.ChangeHealth(1);
            heart=null;
        }
        if(Hero.Hearts>0 && Hero.Hearts<StreetRun.MaxHearts && use && BesideChest){
            Progress.RiverChest=true;
            Hero.ChangeHealth(1);
        }
        Progress.Health=Hero.Hearts;
        Follow(1-MathF.Exp(-dt*9));
        if(Hero.Hearts<=0){
            Progress.Deaths++;
            Progress.BankClears=0;
            heart=null;
            Hero.ChangeHealth(StreetRun.MaxHearts);
            Progress.Health=Hero.Hearts;
            Revival=3;
            Transfer(Place.Inn,new(240,312),"n");
        }else if(Feet.Y<2)Transfer(Place.Mill,new(297,227),"n");
        else if(Feet.Y>RiverLength-2)Transfer(Place.Green,new(387,64),"s");
    }
}
