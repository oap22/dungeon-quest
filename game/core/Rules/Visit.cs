using System;
using System.Collections.Generic;
using System.Numerics;

public sealed partial class Visit
{
    public Visit()
    {
        Mill.ChangedRoom+=EnterMillRoom;
    }

    public enum Place { Bridge, Green, Inn, Mill, Store, Bakery, Apothecary, Riverside, Country }
    public enum Beat { Arrival, Splash, NellaApproach, Greeting, Part, Free, Wave, Approach, Look, Hold, Return, Depart, FirstDream, SecondDream, Six, Seven, Sleep, Lowering }
    public Place Map { get; private set; }
    public Beat Scene { get; private set; }
    public Vector2 Feet { get; private set; }=new(53,235);
    public Vector2 Camera { get; private set; }=View.Hold(new(0,38),0,0,720,360);
    public string Facing { get; private set; }="e";
    public float Distance { get; private set; }
    public bool Moving { get; private set; }
    public float Time { get; private set; }
    internal float ChartReveal {get;private set;}
    public bool Locked => Shrine?.Ending==true || ChartReveal>0 || Credits || Transitioning || Scene!=Beat.Free || Line.Length>0;
    bool entered;
    public bool InShop=>Map is Place.Store or Place.Bakery or Place.Apothecary;
    partial void SecretTarget(ref string target);
    partial void SecretUse(ref bool handled);
    public string Target {
        get {
            if(Locked)return "";
            if(AtForge)return "Forge";
            if(Chamber!=null)return RoomPrompt;
            if(LastTarget() is {Length:>0} end)return end;
            string night=NightTarget();
            if(night!="")return night;
            if(BesideLocal)return Resident;
            string hidden="";
            SecretTarget(ref hidden);
            if(hidden!="")return hidden;
            bool Near(float x,float y,float r=35)=>Vector2.Distance(Feet,new(x,y))<=r;
            if(Progress.Area=="elderhollow" && Near(497,225))return "Elowen";
            if(Current?.Settlement==true && Vector2.Distance(Feet,InnGate(Progress.Area))<17)return "Inn";
            if(InShop){
                if(Feet.Y>=211 && Math.Abs(Feet.X-240)<27)return "Door";
                if(Map==Place.Store && Near(240,StoreFront,25))return "Oswin";
                if(Map==Place.Bakery && Near(202,BakeryFront,24))return "Nella";
                if(Map==Place.Apothecary && Near(214,MariFront,26))return "Mari";
            }
            if(Map==Place.Bridge){
                if(Near(544,201,48))return "Tavern";
                if(!Gathering && (Flooded?Near(491,212):Near(491,254)))return "Pip";
            }
            if(Map==Place.Green){
                if(Near(208,510,41))return "General store";
                if(Near(585,273,36))return "Apothecary";
                if(Near(190,272,26))return "Bakery";
                if(Near(387,34,44))return "Mill road";
                if(Near(340,110,29))return "Corn";
                if(Near(385,104))return "Farmer";
                if(Near(431,122,31))return "Wheat";
                if(!Progress.BridgeDown && Near(876,345,40))return "Drawbridge";
            }
            if(Map==Place.Inn){
                if(Progress.Farewell==5 && Near(600,132,39))return "Memories";
                if(GuestInBooth && Near(600,132,39))return "Stranger";
                if(Near(240,130))return "Bram";
                if(Near(StairFoot.X,StairFoot.Y,26))return "Stairs";
                if(Near(240,349,37))return "Door";
            }
            return "";
        }
    }
    void Next(Beat beat){Scene=beat;Time=0;}
    public bool Transitioning => travelTime>0;
    const float FadeOut=.42f, FadeIn=.82f, Hold=.12f;
    const float Duration=FadeOut+Hold+FadeIn;
    public float Darkness=>Math.Max(SleepShade,Ease(Math.Min((Duration-travelTime)/FadeOut,travelTime/FadeIn)));
    float travelTime;
    bool arrived;
    Place destination;
    Vector2 landing;
    string direction;
    void Transfer(Place map,Vector2 where,string facing)
    {
        destination=map;landing=where;direction=facing;
        arrived=false;travelTime=Duration;
        Moving=false;
    }
    void Arrive()
    {
        arrived=true;
        if(Mill.ChangingRoom){Mill.Arrive();return;}
        if(Mill.Leaving)Mill.ReturnToRoad();
        if(Map==Place.Riverside || Map==Place.Country && destination!=Place.Country)Hero.EnterEncounter(null,landing,Array.IndexOf(Directions,direction));
        Map=destination;Feet=landing;Facing=direction;
        if(Map==Place.Country)EnterDistrict();else Progress.Area="";
        if(Map is Place.Inn or Place.Bridge or Place.Green)Progress.LastInn="home";
        if(Map==Place.Riverside)EnterRiver();
        if(Map==Place.Mill && Mill.Room==5)EnterMillRoom();
        // Frame both the door and the bar under black. The fade finishes
        // before the wave clock starts, so Bram's hand is visible throughout.
        if(Map==Place.Inn && !entered && !Quest){
            Camera=WaveCamera;
            Next(Beat.Wave);
            return;
        }
        Next(Beat.Free);
        Follow(1);
    }
    void LeaveShop(){
        Vector2 outside=Map switch {
            Place.Store=>new(209,525),Place.Bakery=>new(193,294),_=>new(586,288)
        };
        Transfer(Place.Green,outside,"s");
    }
    // Bram can be approached from either side. Return to the actual dialogue frame.
    Vector2 barCamera;
    internal static readonly Vector2 WaveCamera=InnCamera(new(240,138)),WindowCamera=InnCamera(new(672,102));
    static Vector2 InnCamera(Vector2 feet)=>View.Hold(feet-new Vector2(240,138),-216,0,672,390);
    void Enter()=>Transfer(Place.Inn,new(240,254),"n");
    void Exit()=>Transfer(Place.Bridge,new(544,226),"s");
    static float Ease(float t){t=Math.Clamp(t,0,1);return t*t*(3-2*t);}
    public Vector2 StrangerFeet=>Glide(Time);
    internal static Vector2 Glide(float t)
    {
        // Lift from the seat, clear the table's left edge, then arc into the aisle.
        if(t<.5f)return new(600,103-9*Ease(t/.5f));
        // Match the speed into and out of each bend so the hem keeps drifting.
        if(t<1.1f){
            float u=(t-.5f)/.6f;
            return new(600-42*u*u*(2-u),94);
        }
        if(t<1.37f){
            float a=(t-1.1f)*MathF.PI/.54f;
            return new(558-12*MathF.Sin(a),106-12*MathF.Cos(a));
        }
        if(t<1.58f)return new(546,106+15*(t-1.37f)/.21f);
        if(t<1.89f){
            float a=(t-1.58f)*MathF.PI/.62f;
            return new(530+16*MathF.Cos(a),121+16*MathF.Sin(a));
        }
        if(t<4.9f)return new(530-266*(t-1.89f)/3.01f,137);
        if(t<5.3f){
            float a=(t-4.9f)*MathF.PI/.8f;
            return new(264-24*MathF.Sin(a),161-24*MathF.Cos(a));
        }
        return new(240,161+(t-5.3f)*100);
    }
    // Nella steps between Bram and the puddle and stops facing the traveller.
    static readonly Vector2 Delivery=new(580,222),GreetingSpot=new(444,235);
    public Vector2 NellaFeet {
        get {
            if(Scene==Beat.Greeting)return GreetingSpot;
            if(Scene==Beat.Part){
                float d=Math.Max(0,Time-.16f)*105;
                return GreetingSpot+new Vector2(d,-5*Ease(d/45));
            }
            if(Scene!=Beat.NellaApproach)return Delivery;
            float u=Math.Clamp((Time-.12f)/1.52f,0,1);
            // Ease the first and last stride, keeping a steady pace between them.
            float progress=u<.1f?5*u*u:u>.9f?.9f-5*(1-u)*(1-u):u-.05f;
            float dx=(Delivery.X-GreetingSpot.X)*progress/.9f;
            return new(Delivery.X-dx,Delivery.Y+8*Ease(dx/38)+5*Ease((dx-95)/41));
        }
    }
    void Follow(float weight)
    {
        Vector2 target=Map switch {
            Place.Store or Place.Apothecary or Place.Bakery=>Vector2.Zero,
            Place.Country when Chamber!=null=>Vector2.Zero,
            Place.Country=>View.Hold(Feet-new Vector2(240,146),0,0,820,520),
            Place.Riverside=>Feet-new Vector2(240,148),
            Place.Inn=>InnCamera(Feet),
            Place.Green=>View.Hold(Feet-new Vector2(240,150),0,0,GreenWidth,640),
            _=>View.Hold(Feet-new Vector2(195,168),0,0,720,360)
        };
        Camera=Vector2.Lerp(Camera,target,weight);
    }
    public StreetRun Hero { get; } = new();
    internal static readonly string[] Directions="e se s sw w nw n ne".Split();
    int travelDirection;
    internal void RestHero()
    {
        travelDirection=Array.IndexOf(Directions,Map==Place.Mill?Mill.Facing:Facing);
        Hero.Rest(ChartReveal>0?2:travelDirection);
    }

    public void Step(float dt,Vector2 input,bool talk,int select=0,
        bool attack=false,bool guard=false,Vector2 aim=default)
    {
        AgeRewards(dt);
        StepBlessing(dt);
        if(Map==Place.Mill && Shrine?.Ending==true){
            if(Shrine.Phase!=Sanctuary.Move.Farewell)
                FightInMill(dt,Vector2.Zero,false,false,default,false);
            else if(talk)Shrine.NextLine();
            (Speaker,Line)=Shrine.Farewell;
            return;
        }
        if(ChartReveal>0){
            ChartReveal=Math.Max(0,ChartReveal-dt);
            return;
        }
        if(Credits){
            CreditTime+=dt;
            if(CreditTime>22 || talk && CreditTime>4){Credits=false;Progress.Farewell=5;}
            return;
        }
        if(!Locked && talk && AtForge){Forge();return;}
        Hero.Upgrade=Progress.Temper.GetValueOrDefault(Gear.Item(20));
        Revival=Math.Max(0,Revival-dt);
        if(WalkingDream){WalkDream(input,dt,talk);return;}
        if(!Locked && talk && NightTarget() is {Length:>0} target && NightTalk(target))return;
        if(!Locked && Chamber!=null){StepHall(dt,input,talk,attack,guard,aim);return;}
        if(!Locked && Map==Place.Riverside){
            RiverStep(dt,input,attack,guard,aim,talk);
            return;
        }
        if(!Locked && Map==Place.Mill && Hero.Fight!=null){
            FightInMill(dt,input,attack,guard,aim,talk);
            return;
        }
        bool busy=Locked || !Armed || (Map==Place.Mill && Mill.PushPose>=0);
        Hero.GuardHeld=guard && !busy;
        bool patrol=!busy && Map==Place.Country && Hero.Fight!=null;
        if(patrol){
            if(!Hero.AdvanceImpact(dt))return;
            Feet=Hero.Feet;
            if(Hero.Fight.PushTime>0)input=Vector2.Zero;
        }
        Explore(dt,input,talk,select,Hero.Braced(Gear)?StreetRun.GuardSpeed:1);
        bool mill=Map==Place.Mill;
        if(Scene==Beat.Sleep && Moving){
            Hero.ChapterPose(Feet,Array.IndexOf(Directions,Facing),true,Distance,dt,Gear,false,default,false);
            return;
        }
        if(busy || Locked || (mill && Mill.PushPose>=0)){RestHero();return;}
        // Centering both sticks after aiming retains the last facing.
        if(input.LengthSquared()<.04f)travelDirection=Hero.Facing;
        else if(mill)travelDirection=Array.IndexOf(Directions,Mill.Facing);
        else if(input.LengthSquared()>=.04f){
            float angle=MathF.Atan2(input.Y,input.X)*4/MathF.PI;
            if(!Hero.Moving || Math.Abs(Math.IEEERemainder(angle-travelDirection,8))>.58)
                travelDirection=((int)MathF.Round(angle)+8)%8;
        }
        Hero.ChapterPose(mill?new(Mill.X,Mill.Y):Feet,travelDirection,mill?Mill.Moving:Moving,
            mill?(float)Mill.Distance:Distance,dt,Gear,guard,aim,attack);
        if(patrol)StepPatrol(dt);
    }

    partial void RoadSurface(float dt,ref Vector2 delta);
    void Explore(float dt,Vector2 input,bool talk,int select,float pace)
    {
        if(Transitioning){
            travelTime=Math.Max(0,travelTime-dt);
            if(!arrived && travelTime<=FadeIn+Hold/2)Arrive();
            return;
        }
        if(Map==Place.Mill){
            bool owned=Mill.Map;
            Mill.Update(dt,input,pace);
            if(!owned && Mill.Map){ChartReveal=1.35f;Hero.Rest(2);}
            if(Mill.ChangingRoom)Transfer(Map,Feet,Facing);
            else if(Mill.Leaving){
                Transfer(Place.Riverside,RiverPoint(28),"s");
            }
            return;
        }
        if(Map==Place.Inn){
            float next=(ServiceTime+dt)%7;
            if(!Contact(Feet,new(324,ServerAt(next))))ServiceTime=next;
        }
        Moving=false;
        if(Line.Length>0){
            if(Options.Length>0)Selected=(Selected+select+Options.Length)%Options.Length;
            if(talk){if(Options.Length>0)ReplyTo(Selected);else Advance();}
            return;
        }
        Time+=dt;
        float blend=1-MathF.Exp(-dt*8);
        switch(Scene){
            case Beat.SecondDream:
                if(Time>=8.5f || talk && Time>1.5f){
                    Progress.SecondDream=true;
                    WakeUpstairs();
                }
                return;
            case Beat.FirstDream:
                if(Time>=7.5f || talk && Time>1.5f)FinishDream();
                return;
            case Beat.Sleep:StepSleep(dt,talk);return;
            case Beat.Lowering:LowerBridge(dt,talk);return;
            case Beat.Arrival:
                Move(new(Math.Min(406,Feet.X+dt*83),235));
                Follow(blend);
                if(Feet.X>=406){Follow(1);Moving=false;Outside();}
                return;
            case Beat.Splash:
                if(Time>=1.2f){Next(Beat.Free);Advance();}
                return;
            case Beat.NellaApproach:
                Camera=View.Hold(new(211-26*Ease(Time/1.7f),67),0,0,720,360);
                if(Time>=1.78f){Next(Beat.Greeting);Advance();}
                return;
            case Beat.Part:
                Camera=View.Hold(new(185+26*Ease(Time/1.5f),67),0,0,720,360);
                if(NellaFeet.X>=716)Next(Beat.Free);
                return;
            case Beat.Wave:
                if(Time>=1.2f)Next(Beat.Approach);
                return;
            case Beat.Approach:
                Move(new(240,Math.Max(138,Feet.Y-dt*65)));
                if(Feet.Y<=138){Moving=false;Next(Beat.Free);entered=true;Facing="n";Welcome();}
                return;
            case Beat.Look:
                Camera=Vector2.Lerp(barCamera,WindowCamera,Ease(Time/1.35f));
                if(Time>=1.35f)Next(Beat.Hold);
                return;
            case Beat.Hold:
                if(Time>=1.7f)Next(Beat.Return);
                return;
            case Beat.Return:
                Camera=Vector2.Lerp(WindowCamera,barCamera,Ease(Time/1.35f));
                if(Time>=1.35f)Next(Beat.Free);
                return;
            case Beat.Depart:
                Camera=Vector2.Lerp(Camera,InnCamera(Time<8.2f?StrangerFeet:Feet),blend);
                if(Time>=9.05f){Next(Beat.Free);Quest=true;}
                return;
        }
        if(talk){
            bool handled=false;
            SecretUse(ref handled);
            if(handled)return;
        }
        if(Target=="Inn" && (talk || input.Y<-.5f && Math.Abs(input.X)<.5f && Feet.Y<=InnGate(Progress.Area).Y && Math.Abs(Feet.X-InnGate(Progress.Area).X)<13)){
            AskRest();
            return;
        }
        if(BridgeReady){Next(Beat.Lowering);return;}
        if(talk && Target!=""){Speak();return;}
        var delta=Vector2.Zero;
        if(input.LengthSquared()>=.04f){
            // Keep the current axis near a diagonal instead of flipping every frame.
            float ax=Math.Abs(input.X),ay=Math.Abs(input.Y);
            bool horizontal=Facing is "e" or "w" ? ax*1.18f>ay : ax>ay*1.18f;
            Facing=horizontal?input.X>0?"e":"w":input.Y>0?"s":"n";
            delta=Vector2.Normalize(input)*(dt*92*pace);
        }
        if(Map==Place.Country)RoadSurface(dt,ref delta);
        if(delta!=Vector2.Zero){
            var previous=Feet;
            Move(new(Feet.X+delta.X,Feet.Y));
            Move(new(Feet.X,Feet.Y+delta.Y));
            Distance+=Vector2.Distance(previous,Feet);
        }
        if(Map==Place.Country){RoadExit();Follow(blend);}
        else if(Map==Place.Green && Progress.BridgeDown && Feet.X>=GreenWidth-14 && HasCrossroads)
            ToDistrict("crossroads",new(410,480),"n");
        else if(Map==Place.Bridge && Feet.X<=27 && input.X<0){
            Feet=new(40,Feet.Y);
            Say("Traveller",Progress.FirstDream?"This is the road I came in on. The drawbridge is the other way, east of the market.":"This is the road I came in on. I'm not done here.");
            Advance();
        }
        else if(InShop && Feet.Y>=225 && Math.Abs(Feet.X-240)<27)LeaveShop();
        else if(Map==Place.Green && Feet.Y<=32 && Armed)GoUpstream();
        else if(Map==Place.Bridge && Feet.X>=708)Transfer(Place.Green,new(22,340),"e");
        else if(Map==Place.Green && Feet.X<=10)Transfer(Place.Bridge,new(692,236),"w");
        else if(Map==Place.Inn && Feet.Y>=357 && Math.Abs(Feet.X-240)<29)Exit();
        else Follow(blend);
    }
    // Footprints are smaller than the range for starting a conversation.
    static readonly Vector2[] residents={new(385,104),new(442,322),new(543,465)};
    static readonly Vector2[] patrons={new(185,130),new(277,130),new(77,238),new(124,238),new(386,245),new(431,245)};
    static bool Contact(Vector2 a,Vector2 b)=>Vector2.DistanceSquared(a,b)<18*18;
    public float ServiceTime { get; private set; }
    static int ServerAt(float t)=>120+(int)(94*(Math.Clamp(t/2,0,1)-Math.Clamp((t-3)/2,0,1)));
    public int ServerY=>ServerAt(ServiceTime);

    // Feet are the contact point. Leave space for boots at ledges and solid sides.
    internal static ReadOnlySpan<Vector2> Trees=>treeBases;
    static readonly Vector2[] treeBases={new(61,265),new(309,238),new(681,211),
        new(55,531),new(330,479),new(761,479),new(843,470),
        // The far bank, on both sides of the trade road.
        new(1066,292),new(1137,300),new(1074,456),new(1139,448)};
    // The market road crosses the river on a deck that runs due east.
    internal const int GreenWidth=1160,BridgeWest=896,BridgeEast=1030,BridgeTop=318,BridgeBottom=372;
    /// <summary>Last step before the bar of the raised bridge.</summary>
    internal const float BridgeStop=864;
    internal static readonly Vector2 TownBank=new(850,345);
    static readonly Vector2[] bank={new(0,625),new(116,596),new(296,548),
        new(352,536),new(400,533),new(450,538),new(520,553),new(650,589),new(800,623),new(GreenWidth,636)};

    static bool OnShore(Vector2 p)
    {
        if(p.Y<=533)return true;
        // The deck joins two narrow fingers. No crossing the gap below the deck.
        if(p.X>=119 && p.X<=289)
            return p.Y<=560 || (p.Y<=608 &&
                (p.X>=142 && p.X<=165 || p.X>=250 && p.X<=272));
        for(int i=1;i<bank.Length;i++){
            var a=bank[i-1];var b=bank[i];
            if(p.X<=b.X)return p.Y<=a.Y+(p.X-a.X)*(b.Y-a.Y)/(b.X-a.X);
        }
        return false;
    }

    // First clear foot pivot below each counter, including the traveller's shadow.
    const int StoreFront=168, BakeryFront=180, MariFront=161;

    internal static bool Walkable(Place map,Vector2 p)
    {
        bool In(int left,int top,int right,int bottom)=>
            p.X>=left && p.X<=right && p.Y>=top && p.Y<=bottom;
        switch(map){
            case Place.Riverside:return RiverBounds(p)==p;
            case Place.Bridge:
                // Above the parapet, keep to the dry side of each willow.
                if(p.Y<198){
                    if(!In(24,76,95,198) && !In(360,76,431,198))return false;
                    if(In(87,178,380,198) || In(60,155,106,182) || In(344,153,390,180))return false;
                    return true;
                }
                if(!In(24,198,716,296))return false;
                if(In(87,198,380,296))return In(87,213,380,250);
                return !In(432,198,651,207) || In(526,198,562,207);
            case Place.Green:
                if(!In(7,30,GreenWidth-6,625) || !OnShore(p))return false;
                // River, deck, gate posts and the far road between its verges.
                if(p.X>870)return p.X<=BridgeEast+12?p.Y>=BridgeTop+7 && p.Y<=BridgeBottom-5:p.Y>=317 && p.Y<=373;
                if(p.X<=12 && Math.Abs(p.Y-340)>30)return false;
                // Irrigation channel, banks, fences and the plank crossing.
                if(In(0,0,351,85) || In(257,62,289,171) || In(429,0,870,139))return false;
                if(In(266,134,870,175) && !In(372,134,402,175))return false;
                // Bakery and bread stand, apothecary, riverside shop.
                if(In(103,101,276,278) || In(107,272,165,301) ||
                   In(487,104,626,272) || In(124,339,296,511))return false;
                foreach(var tree in Trees)
                    if(Math.Abs(p.X-tree.X)<=13 && Math.Abs(p.Y-tree.Y+5)<=9)return false;
                // Both market stalls and the handcart.
                return !In(491,366,582,442) && !In(650,352,742,429) && !In(660,476,726,522);
            case Place.Store: return In(195,StoreFront,312,229) || In(165,173,315,211);
            case Place.Bakery: return In(146,BakeryFront,318,229);
            case Place.Apothecary: return In(138,MariFront,342,229);
            case Place.Inn:
                if(!In(-175,133,650,362))return false;
                if(p.X < -60 && !In(-175,233,-60,254) && !In(-175,133,-162,254) && !In(-175,133,-60,162))return false;
                if(In(-175,311,-20,362) || In(173,326,205,362) || In(275,326,307,362))return false;
                if(In(5,150,177,242) || In(330,165,480,249))return false;
                if(In(492,219,532,265) || In(616,219,658,265))return false;
                return !In(11,219,55,266) && !In(142,219,186,266)
                    && !In(303,219,347,266) && !In(425,219,469,266);
            default:return false;
        }
    }

    void Move(Vector2 p)
    {
        if(Map==Place.Country?!Current.Open(p):!Walkable(Map,p))return;
        if(Map==Place.Country){
            // Allow a traveller saved inside an older non-solid resident to step away.
            bool Blocks(Vector2 npc)=>Contact(p,npc) && Vector2.DistanceSquared(p,npc)<Vector2.DistanceSquared(Feet,npc);
            if(Local!="" && Blocks(new(498,285)))return;
            if(Progress.Area=="greyhold" && (Blocks(new(312,286)) || Blocks(new(454,211))))return;
        }
        if(Map==Place.Green && AldrenFallen){
            bool Cart(int x,int y)=>Math.Abs(p.X-x)<29 && Math.Abs(p.Y-y)<13 &&
                Vector2.DistanceSquared(p,new(x,y))<Vector2.DistanceSquared(Feet,new(x,y));
            if(Cart(326,111) || Cart(475,308))return;
        }
        if(Map==Place.Green && !Progress.BridgeDown && p.X>BridgeStop && p.X>Feet.X)return;
        if(Map==Place.Green && Math.Abs(p.X-704)<23 && Math.Abs(p.Y-285)<13 &&
           Vector2.DistanceSquared(p,new(704,285))<Vector2.DistanceSquared(Feet,new(704,285)))return;
        if(Map==Place.Inn){
            foreach(var guest in patrons)if(Contact(p,guest))return;
            if(Contact(p,new(324,ServerY)))return;
        }else if(Map==Place.Bridge){
            if(Flooded?!Gathering && Contact(p,new(491,212)):Contact(p,new(491,254)) || AldrenFallen && Contact(p,new(453,254)))return;
        }else if(Map==Place.Green){
            if(p.X>=240 && p.X<=282 && p.Y>=550)return;
            foreach(var resident in residents)if(Contact(p,resident))return;
        }
        if(Scene is Beat.Arrival or Beat.Approach)Distance+=Vector2.Distance(Feet,p);
        Moving|=Feet!=p;
        Feet=p;
    }
}
