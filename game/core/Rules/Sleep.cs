using System;
using System.Numerics;

// A night at an inn. Upstairs nights show the stairs, the room and the bed.
// Shorter rests fade to a card with the day and end outside the door.
public sealed partial class Visit
{
    internal sealed partial class Journey
    {
        public int Day {get;set;}=1;
        public bool BridgeDown {get;set;}
    }

    internal enum Nap { None, Stairs, Enter, Bed, Lamp, Dark, Wake, Rise, Bar, Out, Card, Door }
    internal Nap Night {get;private set;}
    internal float NightTime {get;private set;}
    internal bool Upstairs=>Scene==Beat.Sleep && Night is >=Nap.Enter and <=Nap.Rise;
    internal bool InBed=>Night is Nap.Bed or Nap.Lamp or Nap.Dark or Nap.Wake;
    internal bool LampLit=>Night is Nap.Enter or Nap.Bed || Night==Nap.Lamp && NightTime<.35f;
    internal Vector2 RoomFeet {get;private set;}
    internal string RoomFacing {get;private set;}="e";
    internal string DayCard=>$"Day {Progress.Day}, morning";
    /// <summary>Opacity of the card with the day.</summary>
    internal float CardShade=>Scene!=Beat.Sleep?0:Night switch {
        Nap.Card=>Ease(Math.Min(NightTime/.3f,(Length(Nap.Card)-NightTime)/.3f)),
        Nap.Wake=>Ease(Math.Min((NightTime-.5f)/.4f,(Length(Nap.Wake)-NightTime)/.3f)),_=>0};

    // Stairwell in the back wall of the Willow & Wheat, between the casks and the booth.
    internal static readonly Vector2 StairFoot=new(514,133);
    static readonly Vector2 RoomDoor=new(150,176),Bedside=new(252,176);
    /// <summary>The night of the last tavern bed, when even the rain stops.</summary>
    internal bool StillMorning=>Fallen==7 && Progress.Drawing;
    Beat? dream;
    Action morning;

    static float Length(Nap nap)=>nap switch {
        Nap.Stairs=>6,Nap.Enter=>2,Nap.Bed=>1.1f,Nap.Lamp=>1,Nap.Dark=>2.1f,
        Nap.Wake=>3.2f,Nap.Rise=>1.7f,Nap.Bar=>.6f,Nap.Out=>.6f,Nap.Card=>2,Nap.Door=>.8f,_=>0};
    internal float SleepShade
    {
        get {
            // A dream comes up slowly out of the dark.
            if(Dreaming || WalkingDream)return 1-Ease(Time/2);
            if(Scene!=Beat.Sleep)return 0;
            float t=NightTime,left=Length(Night)-t;
            return Night switch {
                Nap.Stairs=>Ease((133-Feet.Y)/18),
                Nap.Enter=>1-Ease(t/.6f),
                Nap.Lamp=>.34f*Ease((t-.35f)/.3f),
                Nap.Dark=>.34f+.66f*Ease(t/1.7f),
                Nap.Wake=>1-Ease(t/1),
                Nap.Rise=>1-Ease(left/.5f),
                Nap.Bar or Nap.Door=>1-Ease(t/Length(Night)),
                Nap.Out=>Ease(t/.5f),
                Nap.Card=>1,_=>0};
        }
    }

    void Enter(Nap nap)
    {
        Next(Beat.Sleep);
        Night=nap;NightTime=0;Moving=false;
        if(nap==Nap.Enter){RoomFeet=RoomDoor;RoomFacing="e";}
        if(nap==Nap.Rise){RoomFeet=Bedside;RoomFacing="w";}
    }
    /// <summary>Climb to the room, sleep through an optional dream and come back to the bar.</summary>
    void SleepUpstairs(Beat? through,Action then)
    {
        dream=through;morning=then;
        Enter(Nap.Stairs);
    }
    /// <summary>Rest behind a dark screen. The traveller steps out of the inn afterwards.</summary>
    void RestTillMorning()
    {
        dream=null;morning=null;
        Enter(Nap.Out);
    }
    void NightPasses(){RestAtInn();Progress.Day++;}
    void WakeUpstairs()=>Enter(Nap.Wake);

    // One step in front of the door, clear of the sign.
    static Vector2 InnDoor(string area)=>area switch {
        "elderhollow"=>new(250,241),"ironhaven"=>new(238,241),_=>new(322,246)};
    /// <summary>The doorstep. Walk north from here to go in.</summary>
    internal static Vector2 InnGate(string area)=>area switch {
        "elderhollow"=>new(248,221),"ironhaven"=>new(238,221),_=>new(322,190)};
    void AskRest()
    {
        Speaker="Innkeeper";
        Line="Come in, out of the rain! I have a bed for you. Do you want to sleep until morning?";
        Options=new[]{new Reply("Yes, please.",""),new Reply("Not now.","")};
        if(ChoosesBlessings)Options=new[]{Options[0],Options[1],new Reply("Let me think about my blessings.","")};
    }
    void AnswerInn(int index)
    {
        Advance();
        if(index==2){ChooseBlessings();return;}
        if(index==0)RestTillMorning();
        else{Feet=InnGate(Progress.Area)+new Vector2(0,9);Facing="s";}
    }
    void LeaveInn()
    {
        if(Map==Place.Inn){Map=Place.Bridge;Feet=new(544,226);}
        else{
            Feet=InnDoor(Progress.Area);
            Hero.EnterEncounter(null,Feet,2);
        }
        Facing="s";
        Follow(1);
    }

    bool Stride(ref Vector2 at,Vector2 to,float step)
    {
        var d=to-at;
        if(d.Length()<=step){at=to;return true;}
        at+=Vector2.Normalize(d)*step;
        Distance+=step;Moving=true;
        return false;
    }
    void StepSleep(float dt,bool talk)
    {
        NightTime+=dt;
        Moving=false;
        bool done=NightTime>=Length(Night) || talk && NightTime>.2f;
        switch(Night){
            case Nap.Stairs:
                // Step back from the stools, cross behind the tables, then climb.
                var feet=Feet;
                Vector2 goal=feet.X<StairFoot.X-1?new(feet.Y<150?feet.X:StairFoot.X,152):new(StairFoot.X,113);
                Facing=goal.Y<feet.Y?"n":goal.X>feet.X+1?"e":"s";
                bool top=Stride(ref feet,goal,dt*132) && goal.Y==113;
                Feet=feet;
                Camera=Vector2.Lerp(Camera,InnCamera(Feet),1-MathF.Exp(-dt*8));
                if(done || top)Enter(Nap.Enter);
                break;
            case Nap.Enter:
                if(NightTime>.35f){var p=RoomFeet;Stride(ref p,Bedside,dt*92);RoomFeet=p;}
                if(done)Enter(Nap.Bed);
                break;
            case Nap.Bed:if(done)Enter(talk?Nap.Dark:Nap.Lamp);break;
            case Nap.Lamp:if(done)Enter(Nap.Dark);break;
            case Nap.Dark:
                if(!done)break;
                NightPasses();
                Night=Nap.None;
                if(dream is Beat.Six)StartWalk(false);
                else if(dream is Beat beat)Next(beat);
                else WakeUpstairs();
                break;
            case Nap.Wake:if(done)Enter(Nap.Rise);break;
            case Nap.Rise:
                if(NightTime>.2f){var q=RoomFeet;Stride(ref q,RoomDoor,dt*92);RoomFeet=q;}
                if(!done)break;
                Feet=new(240,138);Facing="n";Follow(1);
                Enter(Nap.Bar);
                break;
            case Nap.Out:
                if(!done)break;
                NightPasses();LeaveInn();
                Enter(Nap.Card);
                break;
            case Nap.Card:if(done)Enter(Nap.Door);break;
            case Nap.Bar:case Nap.Door:
                if(!done)break;
                Night=Nap.None;Next(Beat.Free);
                var then=morning;morning=null;
                then?.Invoke();
                break;
        }
    }

    // The leaf of the drawbridge comes down once, when the traveller first walks up to it.
    internal const float BridgeSeconds=3.2f;
    internal const float BridgeUp=1.27f;
    /// <summary>Angle of the leaf above the water, in radians.</summary>
    internal float BridgeAngle
    {
        get {
            if(Progress.BridgeDown)return 0;
            if(Scene!=Beat.Lowering)return BridgeUp;
            float t=Math.Clamp((Time-.5f)/2.1f,0,1);
            // The winch pays out, then the leaf gains speed. It rocks once on the far bank.
            float bounce=t<1?0:.05f*MathF.Max(0,MathF.Sin((Time-2.6f)*9))*Math.Max(0,1-(Time-2.6f)/.35f);
            return BridgeUp*(1-MathF.Pow(t,1.7f))+bounce;
        }
    }
    bool BridgeReady=>Map==Place.Green && Progress.FirstDream && !Progress.BridgeDown && Feet.X>758;
    void LowerBridge(float dt,bool talk)
    {
        Facing="e";
        Camera=Vector2.Lerp(Camera,View.Hold(new(Math.Max(Feet.X,900)-240,Feet.Y-150),0,0,GreenWidth,640),1-MathF.Exp(-dt*3));
        if(Time<BridgeSeconds && !(talk && Time>.4f))return;
        Progress.BridgeDown=true;
        Next(Beat.Free);
    }
    /// <summary>Older saves have no day or bridge record, and may stand where the river runs now.</summary>
    void ValidateNights()
    {
        if(Progress.Day<1)throw new System.IO.InvalidDataException("Invalid day");
        if(Progress.Visited.Count>0)Progress.BridgeDown=true;
        if(!Progress.FirstDream)Progress.BridgeDown=false;
        if(Map==Place.Green && !Progress.BridgeDown && Feet.X>BridgeStop)Feet=TownBank;
    }
}
