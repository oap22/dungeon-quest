using System;
using System.Collections.Generic;
using System.Numerics;

public sealed partial class Visit
{
    internal sealed partial class Journey
    {
        /// <summary>Hearts that each guardian took from the traveller. The last fight brings back the worst ones.</summary>
        public Dictionary<string,float> Toll {get;set;}=new();
        /// <summary>The first jump is over, and the reflection stood still.</summary>
        public bool Rippled {get;set;}
        /// <summary>How far the traveller came in the last fight: 0 the start, 1 the likeness, 2 the hearts.</summary>
        public int Depth {get;set;}
        /// <summary>The seven hearts are back where they belong.</summary>
        public bool Returned {get;set;}
    }
    /// <summary>The last chapter is part of this build.</summary>
    internal static bool HasDepths {get;private set;}
    static partial void RegisterSixth();
    partial void Descend();
    partial void StepDepths(float dt,Vector2 input,bool attack,bool guard,Vector2 aim);
    partial void ValidateDepths();
    /// <summary>For the story proof: plays the last fight to its end.</summary>
    static partial void PlayLastFight(Visit visit,Action<Visit,string> capture);
    internal static void PlayDepths(Visit visit,Action<Visit,string> capture)=>PlayLastFight(visit,capture);
    /// <summary>The traveller is under the puddle.</summary>
    internal bool Under {get;private set;}
    /// <summary>Everything that was eaten is home again. Older saves that saw the credits count too.</summary>
    internal bool Returned=>Progress.Returned || Progress.Farewell==5;
    /// <summary>Note the hearts that a guardian just took.</summary>
    void Mark(string guardian,float before)
    {
        if(Memory || guardian=="" || Hero.Hearts>=before)return;
        Progress.Toll[guardian]=Progress.Toll.GetValueOrDefault(guardian)+before-Hero.Hearts;
    }

    internal bool Credits {get;private set;}
    internal float CreditTime {get;private set;}
    internal static readonly Vector2 Puddle=new(472,253);
    internal const float RippleSeconds=8.2f,SinkSeconds=2.4f;
    // The last scene: the drawing, the look past the traveller, then the dark.
    internal const float DrawingFrom=1.8f,DrawingTo=10,WordsAt=DrawingTo+1.7f,DarkAt=WordsAt+.4f,DarkSeconds=2.8f;
    /// <summary>The story is over. The title comes next.</summary>
    internal bool Ended {get;private set;}
    internal bool SecondDrawing=>Scene==Beat.Last && Time is >=DrawingFrom and <DrawingTo;
    internal bool LastDark=>Scene==Beat.Last && Time>=DarkAt || Ended;
    internal string LastTarget()
    {
        if(!Progress.Blessed || Map!=Place.Bridge)return "";
        bool Near(float x,float y)=>Vector2.Distance(Feet,new(x,y))<31;
        return Progress.Farewell switch{
            0 when Near(453,254)=>"Bram",
            2 when Near(567,238)=>"Bucket",
            3 when Near(472,253)=>"Pour",
            4 when Near(472,253)=>Progress.Rippled && !Progress.Returned?"Puddle":"Jump",
            _=>""};
    }
    bool FarewellTalk(string target)
    {
        if(!Progress.Blessed)return false;
        switch(target){
            case "Bram":
                Say("Bram","You're back! Pip is waiting for you.");
                if(Progress.Farewell==0)Progress.Farewell=1;
                if(Map==Place.Inn)pages.Enqueue(RestTillMorning);else RestAtInn();
                break;
            case "Pip":
                if(Progress.Returned && Progress.Farewell<5)Say("Pip","It went wrong the last time. Can we do it again?");
                else if(Progress.Farewell<=1){
                    Say("Pip","You kept it?");
                    Say("Pip","I wanted to jump in the puddle with you. But the rain stopped, and it dried up.");
                    Progress.Farewell=2;
                }else if(Progress.Rippled && !Progress.Returned)Say("Pip","You didn't move. The one in the puddle.");
                else Say("Pip","A picture of the day Willowbrook saved you.");
                break;
            case "Bucket":Progress.Farewell=3;return true;
            case "Pour":Progress.Farewell=4;if(Progress.Returned)return true;Say("Bram","Pip! My good boots!");break;
            case "Jump":
                Feet=Puddle;Facing="s";
                if(HasDepths && !Progress.Returned){Next(Beat.Ripple);return true;}
                Credits=true;CreditTime=0;return true;
            case "Puddle":Feet=Puddle;Facing="s";Next(Beat.Sink);return true;
            case "Nella" when Map==Place.Green:Say("Nella","Fresh bread! We have more than enough now.");break;
            case "Farmer":Say("Farmer","Look at the wheat. Every stalk is full.");break;
            case "Oswin":
                Say("Oswin","I remember now. I did sell you that sword. You came in out of the rain, and you bought it.");
                Say("Traveller",Progress.OriginalBlade?"And that sword finished it.":"It got me up the river.");
                AskForTheRustyOne();break;
            default:return false;
        }
        Advance();return true;
    }
    /// <summary>The jump that goes wrong, the way down and the last scene.</summary>
    bool FarewellBeat(bool talk)
    {
        switch(Scene){
            case Beat.Ripple:
                if(Time>=RippleSeconds){Progress.Rippled=true;Next(Beat.Free);}
                return true;
            case Beat.Sink:
                if(Time>=SinkSeconds)Descend();
                return true;
            case Beat.Last:
                if(talk && Time is >DrawingFrom+2.5f and <DrawingTo)Time=DrawingTo;
                if(Time>=WordsAt && !cameBack){
                    cameBack=true;
                    Say("Pip","You came back.");
                    Advance();
                }
                if(Time>=DarkAt+DarkSeconds){Next(Beat.Free);Feet=Puddle-new Vector2(0,23);Facing="s";Ended=true;}
                return true;
        }
        return false;
    }
    bool cameBack;
    void EndCredits()
    {
        Credits=false;
        bool first=Progress.Returned;
        Progress.Farewell=5;
        // The seven leave their gifts. Nothing of the thing below is in them now.
        Hero.MaxHearts=EarnedHearts;
        RestAtInn();
        if(!first)return;
        Map=Place.Bridge;Feet=new(436,257);Facing="e";
        cameBack=false;
        Next(Beat.Last);
        Follow(1);
    }
}
