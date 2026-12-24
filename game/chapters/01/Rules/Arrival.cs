using System;
using System.Numerics;

// The walk into a starving village: the road, the shut doors, the offer, the bread and the sword in the mud.
public sealed partial class Visit
{
    internal sealed partial class Journey
    {
        /// <summary>Times the forest road led back to the same bridge.</summary>
        public int Loops {get;set;}
        /// <summary>Pip sits at the puddle again after the road turned back.</summary>
        public bool PipOut {get;set;}
        /// <summary>Loaves that Nella gave for nothing.</summary>
        public int Loaves {get;set;}
        public int Eaten {get;set;}
        /// <summary>Pip has soaked the customers on the first return.</summary>
        public bool Splashed {get;set;}
    }
    /// <summary>Until Aldren falls the wheat is empty and the doors stay shut.</summary>
    internal bool Starving=>!AldrenFallen;

    const int ForestEdge=420;
    internal const int RoadWidth=1560;
    internal static readonly Vector2 RoadStart=new(44,232),FieldEdge=new(738,207);
    /// <summary>Doorsteps on the forest road. The house by the bridge has the blue door.</summary>
    internal static readonly Vector2 BlueDoor=new(1439,203),NextDoor=new(1209,203);
    internal static readonly Vector2 PipSeat=new(516,256),InnStep=new(545,209);
    internal static readonly Vector2 Offering=new(385,322),BakeryStep=new(193,292);
    /// <summary>The leaning post from the title. The mill road starts here.</summary>
    internal static readonly Vector2 Post=new(361,110);
    const string Murmur="...something you once held.";
    internal bool Murmuring=>Line==Murmur;

    internal bool PipWaits=>Map==Place.Bridge && Starving && (!MetPip || Progress.PipOut);
    internal bool StrangerWaits=>Map==Place.Green && Starving;
    internal bool SwordInMud=>Starving && !Armed;
    internal bool PuddleJoke=>AldrenFallen && !entered && !Progress.Splashed;
    /// <summary>The road west of the fields goes dark, and then it is the road into the village again.</summary>
    /// <summary>It stays light while the traveller first walks in.</summary>
    internal float Gloom=>Map==Place.Road && leaving?Ease((340-Feet.X)/270):0;
    /// <summary>The neighbour's door: 0 stands ajar, 1 is shut. It shuts as the traveller passes.</summary>
    internal float NextDoorShut {get;private set;}
    bool greeted,leaving,metFarmer;

    /// <summary>Bram's place between the inn door and the puddle while he fetches Pip.</summary>
    internal Vector2 BramFeet
    {
        get {
            var beside=PipSeat+new Vector2(17,-9);
            return Scene switch{
                Beat.Fetch=>Vector2.Lerp(InnStep,beside,Ease(Time/FetchSeconds)),
                Beat.Indoors=>Vector2.Lerp(beside,InnStep,Math.Clamp(Time/IndoorSeconds,0,1)),
                _=>beside};
        }
    }
    internal Vector2 PipFeet=>Scene==Beat.Indoors?
        Vector2.Lerp(PipSeat,InnStep,Math.Clamp((Time-.3f)/IndoorSeconds,0,1)):PipSeat;
    internal const float FetchSeconds=.8f,IndoorSeconds=1.1f;
    /// <summary>Bram has come out for Pip and the inn door stands open.</summary>
    internal bool Fetching {get;private set;}

    Vector2 meeting;
    float nellaHome;
    internal bool NellaOut=>Map==Place.Green && (Scene==Beat.Bread || giving || nellaHome>0);
    bool giving;
    float NellaWalk=>Vector2.Distance(BakeryStep,meeting)/98;
    internal bool NellaWalking=>Scene==Beat.Bread || nellaHome>0;
    internal bool NellaReturning=>nellaHome>0;
    internal Vector2 NellaFeet=>nellaHome>0?Vector2.Lerp(BakeryStep,meeting,nellaHome/NellaWalk):
        Scene==Beat.Bread?Vector2.Lerp(BakeryStep,meeting,Math.Clamp(Time/NellaWalk,0,1)):meeting;

    string ArrivalTarget()
    {
        bool Near(Vector2 point,float r)=>Vector2.Distance(Feet,point)<=r;
        if(Map==Place.Road){
            if(Starving && Near(FieldEdge,34))return "Farmer";
            if(Near(BlueDoor,27))return "Blue door";
            if(Near(NextDoor,27))return "Neighbour";
        }
        if(PipWaits && Near(PipSeat,35))return "Pip";
        if(StrangerWaits && Near(Offering,38))return "Stranger";
        if(Map==Place.Green && SwordInMud && Near(Post+new Vector2(6,8),32))return "Rusty sword";
        return VillageTarget();
    }
    /// <summary>What a shut or empty village says. False leaves the words to the later story.</summary>
    bool ArrivalTalk(string target)
    {
        if(VillageTalk(target))return true;
        if(target is "Blue door" or "Neighbour"){
            if(Starving)Say("Voice inside","We have nothing left. Please.");
            else if(Restored)Say("Voice inside","You again? We have plenty now. Thank you.");
            else Say("Traveller","Nobody is home. They must be out in the fields.");
            Advance();
            return true;
        }
        if(!Starving)return false;
        switch(target){
            case "Tavern":Say("Bram","I'd feed you if I could. There's plenty of wheat out there. There's nothing in it.");break;
            case "Bakery" or "Apothecary":Say("Voice inside","We have nothing left. Please.");break;
            case "Farmer" when metFarmer:
                Say("Farmer","I set the scarecrows to face the road. Every morning I set them again.");
                break;
            case "Farmer":
                metFarmer=true;
                Say("Farmer","Best year I ever grew.");
                pages.Enqueue(()=>Next(Beat.Husk));
                Say("Farmer","Best year I ever grew.");
                break;
            case "Wheat":Say("Traveller","It looks ripe. There is nothing inside it.");break;
            case "Pip":Say("Pip","You came back.");break;
            case "Stranger":
                Look(Offering);
                if(Quest)Say("Stranger","It is only a short walk.");else {Offer();return true;}
                break;
            case "Rusty sword":
                EquipLoan();
                Facing="s";
                RestHero();
                Gain("rusty-sword");
                return true;
            case "Mill road" when !Armed:Say("Traveller","The mill is up this road. I have nothing to fight with.");break;
            case "Oswin" when Armed && !heard.Contains(Lead.Chart):
                Facing="n";
                Say("Oswin","I know that sword. I sold it to you.");
                Say("Traveller","We've never met.");
                Say("Oswin","No. No, of course not. When was that?");
                pages.Enqueue(()=>Next(Beat.Hush));
                Say(Lead.Chart);
                break;
            default:return false;
        }
        Advance();
        return true;
    }
    void Look(Vector2 at)
    {
        var d=at-Feet;
        Facing=Math.Abs(d.X)>Math.Abs(d.Y)?d.X>0?"e":"w":d.Y>0?"s":"n";
    }
    void Offer()
    {
        Say("Stranger","They have shut every door on you. I have something better.");
        Say("Stranger","I can offer you power beyond your wildest dreams...");
        Say("Stranger",Murmur);
        // He stops, as if he did not mean to say that.
        pages.Enqueue(()=>Next(Beat.Hush));
        pages.Enqueue(()=>{
            Speaker="Stranger";Line="...";
            Options=new Reply[]{
                new("When did I hold it?","Did I say that?"),
                new("What happened to the wheat?","It grew tall and gold. There is just nothing inside it."),
                new("Who are you?","Someone who also came in out of the rain.")
            };
        });
        Say(Lead.Mill);
        Say("Stranger","Take what it has, and the power is yours. These people might even eat.");
        pages.Enqueue(()=>Next(Beat.Upstream));
        Advance();
    }
    /// <summary>Story that starts when the traveller comes close. True when a scene began.</summary>
    bool ArrivalScene()
    {
        if(PipWaits && !greeted && Vector2.Distance(Feet,PipSeat)<72){
            greeted=true;
            Look(PipSeat);
            Say("Pip","You came back.");
            if(!MetPip)pages.Enqueue(()=>{Fetching=true;Next(Beat.Fetch);});
            Advance();
            return true;
        }
        if(Map==Place.Bridge && PuddleJoke && Math.Abs(Feet.X-500)<150){
            Say("Bram","Pip! Jump the other way. You're soaking my customers.");
            pages.Enqueue(()=>Next(Beat.Splash));
            Advance();
            return true;
        }
        if(Map!=Place.Green || !Starving)return false;
        // The way north leads past him, so nobody reaches the mill road without the offer.
        if(!Quest && (Vector2.Distance(Feet,Offering)<62 || Feet.Y<196)){
            Look(Offering);
            Offer();
            return true;
        }
        if(Quest && Progress.Loaves==0 && Bread<2 && Feet.Y is >180 and <270 && Math.Abs(Feet.X-370)<150 &&
           Array.Exists(Gear.Slots[..Inventory.BagSize],string.IsNullOrEmpty)){
            meeting=Feet+new Vector2(Feet.X>BakeryStep.X?-25:25,1);
            Look(BakeryStep);
            Next(Beat.Bread);
            return true;
        }
        return false;
    }
    void TakeBread()
    {
        giving=true;
        Look(meeting);
        Say("Nella","Take it. It's the last of what I have.");
        pages.Enqueue(()=>{Pack("bread");Bread++;Progress.Loaves++;Gain("bread");Advance();});
        Say("Nella","I'm Nella. Come back when the wheat is good again. I'll bake you a whole loaf.");
        pages.Enqueue(()=>{giving=false;nellaHome=NellaWalk;Advance();});
        Advance();
    }
    /// <summary>Scenes of the arrival that run on the clock. True while one holds the traveller.</summary>
    bool ArrivalBeat()
    {
        void After(float seconds,Action then){if(Time>=seconds){Next(Beat.Free);then();}}
        switch(Scene){
            case Beat.Arrival:
                Move(new(Feet.X+StepSeconds*83,Feet.Y));
                Follow(1);
                if(Feet.X>=190)Next(Beat.Free);
                return true;
            case Beat.Husk:After(1.9f,Advance);return true;
            case Beat.Hush:After(1.3f,Advance);return true;
            case Beat.Fetch:After(FetchSeconds,()=>{
                Say("Bram","Inside, Pip. Now.");
                Say("Bram","Don't mind him. He's just a child.");
                pages.Enqueue(()=>Next(Beat.Indoors));
                Advance();});return true;
            case Beat.Indoors:After(IndoorSeconds+.75f,()=>{Fetching=false;MetPip=true;});return true;
            case Beat.Upstream:After(1.7f,()=>Quest=true);return true;
            case Beat.Bread:After(NellaWalk,TakeBread);return true;
            case Beat.Splash:After(1.2f,()=>{Progress.Splashed=true;Advance();});return true;
        }
        return false;
    }
    float StepSeconds;
    void AgeArrival(float dt)
    {
        StepSeconds=dt;
        AgeWheat(dt);
        nellaHome=Math.Max(0,nellaHome-dt);
        if(Map!=Place.Road)return;
        leaving|=Feet.X>ForestEdge;
        bool passed=Feet.X>NextDoor.X-74 || Facing=="w";
        NextDoorShut=Math.Clamp(NextDoorShut+(passed?dt*4.5f:0),0,1);
    }
    /// <summary>The two ends of the forest road. True when the traveller left it.</summary>
    bool RoadEnds(Vector2 input)
    {
        if(Map==Place.Road && Feet.X>=RoadWidth-14){Transfer(Place.Bridge,new(36,232),"e");return true;}
        if(Map==Place.Road && Feet.X<=24 && input.X<0){
            // The trees open on the same bridge. Nobody ever talks about it.
            Progress.Loops++;
            Progress.PipOut=Starving && MetPip;
            greeted=false;
            Transfer(Place.Bridge,new(128,232),"e");
            return true;
        }
        if(Map!=Place.Bridge || Feet.X>27 || input.X>=0)return false;
        if(Progress.Blessed && !Restored || Gathering){
            Feet=new(40,Feet.Y);
            Say("Traveller","This is the road I came in on. The drawbridge is the other way, east of the market.");
            Advance();
            return true;
        }
        Transfer(Place.Road,new(RoadWidth-40,232),"w");
        return true;
    }
    void Welcome()
    {
        Say("Bram","Come in, come in! Get out of the rain. I'm Bram. Welcome to Willowbrook.");
        Say("Bram","I'm sorry about the door. We had nothing to give you.");
        if(GuestInBooth){
            Say("Bram","That hooded man is here. He's by the window, and he wants to talk to you.");
            pages.Enqueue(()=>{barCamera=Camera;Next(Beat.Look);});
        }else Say("Bram","The wheel is turning! But something is still glowing under the mill. Go back down and get it.");
        Advance();
    }
    /// <summary>Bread is small: it heals one heart.</summary>
    bool Eat()
    {
        int slot=Array.IndexOf(Gear.Slots,"bread",0,Inventory.BagSize);
        if(slot<0 || Bread==0)return false;
        Gear.Slots[slot]=null;
        Bread--;
        Progress.Eaten++;
        GainHeart();
        Progress.Health=Hero.Hearts;
        return true;
    }
}
