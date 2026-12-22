using System;
using System.IO;
using System.Linq;
using System.Numerics;

public sealed partial class Visit
{
    internal sealed partial class Journey
    {
        public bool Searching {get;set;}
        public bool Escort {get;set;}
        public bool Reunited {get;set;}
        public bool HeardKnight {get;set;}
        public bool Passage {get;set;}
        public bool SevenDream {get;set;}
        public bool Drawing {get;set;}
        public bool Still {get;set;}
        public bool CastleOpen {get;set;}
        public bool Armor {get;set;}
        public bool OriginalBlade {get;set;}
        public bool RitualSeen {get;set;}
        public int Farewell {get;set;}
        public bool Blessed {get;set;}
    }

    internal bool Gathering=>Fallen>=6 && !Progress.Blessed;
    internal bool Missing=>Gathering && !Progress.Escort && !Progress.Reunited;
    internal bool SafeWalk=>Progress.Escort || Progress.SevenDream && !Progress.CastleOpen;
    internal bool SixRelics=>Fallen>=6 && chambers.Values.Count(pair=>pair.Hall.Guardian!="" &&
        Progress.Taken.Contains(pair.Site.Door+":"+pair.Hall.Object))>=5;
    internal bool Valor=>Progress.Taken.Contains("gardens:Relic of Valor");
    internal bool BridgeGuest=>Progress.HeardKnight && !Progress.Passage || Progress.Still && !Progress.CastleOpen;
    internal bool WalkingDream=>Scene is Beat.Six or Beat.Seven;
    internal Vector2 DreamFeet {get;private set;}
    internal int DreamFocus {get;private set;}
    internal string DreamWords {get;private set;}="";
    internal bool ShowDrawing {get;private set;}
    internal static readonly Vector2 LostChild=RiverPoint(132)+new Vector2(38,0);
    // Where the stranger waits beside the drawbridge.
    internal static readonly Vector2 Crossing=new(842,312);
    internal static readonly Vector2 PassageGate=new(502,205);
    internal static readonly Vector2 FireSeat=new(108,286);

    void ValidateNight()
    {
        if(Progress.Searching && !SixRelics || Progress.Escort && (!Progress.Searching || Progress.Reunited) ||
           Progress.Reunited && !Progress.Searching || Progress.HeardKnight && !Progress.Reunited ||
           Progress.Visited.Contains("walls") && !Progress.Passage || Progress.Passage && !Progress.HeardKnight || Fallen==7 && !Progress.Passage ||
           Progress.SevenDream && !Valor || Progress.Drawing && !Progress.SevenDream ||
           Progress.Still && !Progress.Drawing || Progress.CastleOpen && !Progress.Still ||
           Progress.Armor && Fallen!=7 || Progress.Blessed!=Progress.Taken.Contains("keep:Return the relics") ||
           Progress.Farewell<0 || Progress.Farewell>(Progress.Blessed?5:0) ||
           Progress.Visited.Contains("keep") && !Progress.CastleOpen ||
           Progress.RitualSeen && !Progress.Visited.Contains("keep/15"))
            throw new InvalidDataException("Invalid return");
    }

    internal string NightTarget()
    {
        bool Near(Vector2 point)=>Vector2.Distance(Feet,point)<35;
        if(Map==Place.Country && Progress.Area=="junction" && Near(PassageGate) && country.ContainsKey("walls"))return "Northern Passage";
        if(Map==Place.Country && Progress.Area=="gardens" && Progress.SevenDream && Near(new(320,210)))return "White stag";
        if(Map==Place.Mill && Mill.Room==5 && Progress.SevenDream && Vector2.Distance(Hero.Feet,Sanctuary.Altar)<36)return "White stag";
        if(Map==Place.Riverside && Progress.Searching && Missing && Near(LostChild))return "Pip";
        if(Map==Place.Green && BridgeGuest && Near(Crossing))return "Stranger";
        if(Map==Place.Inn && Progress.Reunited && Near(FireSeat))return "Pip";
        return "";
    }

    bool NightTalk(string target)
    {
        if(target=="Northern Passage"){
            if(Progress.Passage){ToDistrict("walls",new(410,460),"n");return true;}
            Say("Traveller","A sealed gate, with six hollows in it. One is shaped like an antler. The relics must fit here.");
            Advance();return true;
        }
        if(!Gathering)return false;
        switch(target){
            case "White stag":
                if(Map==Place.Mill){
                    Mill.ReturnToRoad();
                    Hero.EnterEncounter(null,Feet,0);
                    ToDistrict("gardens",new(320,246),"s");
                }else{
                    Mill.Restore(new(5,240,160,111,72,true));
                    Transfer(Place.Mill,new(297,227),"s");
                }
                return true;
            case "Nella" when Map==Place.Green:
                Say("Nella","Have we met? Someone saved our wheat once. I can't remember who.");
                break;
            case "Oswin" when Armed:
                Say("Oswin",Fallen==7?"Do you need a weapon? I have an old sword.":"That's my mark on your sword. Did I give it to you? I can't remember.");
                Say("Traveller",Fallen==7?"You've already given me one.":"You did. You gave it to me when the mill was broken.");
                break;
            case "Bram" when Fallen==7 && Progress.Drawing && !Progress.Still:
                Say("Bram","You look tired, stranger. You can sleep here tonight.");
                pages.Enqueue(()=>SleepUpstairs(null,()=>{
                    Progress.Still=true;
                    Say("Traveller","No dreams. Even the rain has stopped.");
                    Say("Bram","There's a hooded man out by the drawbridge. He says he's waiting for you.");
                    Advance();
                }));
                break;
            case "Bram" when Fallen==7:
                Say("Bram","Come in, come in! Get out of the rain. Is this your first time in Willowbrook?");
                if(Progress.SevenDream && !Progress.Drawing)Say("Bram","There's a boy by the fire. He says he knows you.");
                break;
            case "Bram" when SixRelics && !Progress.Searching:
                Say("Bram","You came back. I knew you would.");
                Say("Bram","Pip is missing! He went up the mill road. Follow his boot prints. Please find him.");
                pages.Enqueue(()=>{Progress.Searching=true;Progress.BankClears=0;Advance();});
                break;
            case "Bram" when Progress.Escort:
                Say("Bram","Pip! You're safe! Come here.");
                Say("Pip","The traveller found me.");
                Say("Bram","He's asleep now. Thank you. You should sleep too.");
                pages.Enqueue(()=>{Progress.Escort=false;Progress.Reunited=true;SleepUpstairs(Beat.Six,null);});
                break;
            case "Bram" when Progress.Searching && !Progress.Reunited:
                Say("Bram","Pip is still out there. Go up the mill road and follow his boot prints.");
                break;
            case "Pip" when Map==Place.Riverside:
                Say("Pip","He said you'd come.");
                Say("Pip","The hooded man said so. He said there's only one relic left.");
                Say("Pip","Can we go home now?");
                pages.Enqueue(()=>{Progress.Escort=true;riverBank=-1;Hero.Fight.Foes=Array.Empty<Foe>();Hero.Fight.Shot=null;Advance();});
                break;
            case "Pip" when Map==Place.Inn && Progress.SevenDream && !Progress.Drawing:
                Say("Pip","You came back! I drew you. Look, that's your sword.");
                pages.Enqueue(()=>{ShowDrawing=true;Advance();});
                Say("Pip","I made this so I wouldn't forget.");
                pages.Enqueue(()=>{ShowDrawing=false;Progress.Drawing=true;Advance();});
                break;
            case "Pip" when Map==Place.Inn:
                Say("Pip",Progress.SevenDream?"Nobody else remembers you. I do.":"The hooded man is waiting for you. He's by the drawbridge.");
                break;
            case "Stranger" when BridgeGuest:
                if(Progress.Still){
                    Say("Traveller","Where did the storm go?");
                    Say("Stranger","Even a storm must draw breath. The crossing is ready.");
                    Say("Traveller","The castle. It stands east of the Royal District, past the northern gate.");
                    pages.Enqueue(()=>{Progress.CastleOpen=true;Advance();});
                }else{
                    Say("Traveller","They're forgetting us. What did the mage do to them?");
                    Say("Stranger","A spell can reach into a home as easily as a forest. Into a memory, too.");
                    Say("Traveller","And the guardians? What were they keeping safe?");
                    Say("Stranger","Ask the last knight, if he remembers. Six relics will answer the northern gate.");
                    Say("Traveller","The northern gate. That must be the sealed one at the old junction.");
                    pages.Enqueue(()=>{Progress.Passage=true;Advance();});
                }
                break;
            default:return false;
        }
        Advance();
        return true;
    }

    void StartWalk(bool seven)
    {
        DreamFeet=new(240,212);
        DreamFocus=0;
        DreamWords="";
        Next(seven?Beat.Seven:Beat.Six);
    }

    internal static Vector2 Effigy(int i)=>i==6?new(240,66):new(i<3?140:340,94+i%3*52);
    void WalkDream(Vector2 input,float dt,bool talk)
    {
        Time+=dt;
        if(input.LengthSquared()>.04f)DreamFeet=Vector2.Clamp(DreamFeet+Vector2.Normalize(input)*92*dt,new(99,58),new(381,224));
        if(!talk)return;
        for(int i=0;i<7;i++){
            if(Vector2.Distance(DreamFeet,Effigy(i))>35)continue;
            if(i<6){
                DreamFocus|=1<<i;
                DreamWords=Progress.Victories[i] switch{
                    "Aldren"=>"Hollow grain spills between the antlers.",
                    "Sylvaran"=>"A green shoot curls around a broken root.",
                    "Varkun"=>"Rain hisses against a glass scale.",
                    "Nerath"=>"The sea rises and falls in a shell.",
                    "Azhar"=>"I know that voice.",
                    _=>"Is she... still up there?"
                };
            }else if(DreamWords is "Turn back." or "Please come back."){
                if(Scene==Beat.Six){Progress.HeardKnight=true;WakeUpstairs();}
                else{Progress.SevenDream=true;ToDistrict("gardens",new(410,42),"s");Next(Beat.Free);}
            }else DreamWords=Scene==Beat.Six?"Turn back.":"Please come back.";
            return;
        }
    }
}
