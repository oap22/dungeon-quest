using System;
using System.IO;
using System.Linq;

public sealed partial class Visit
{
    internal sealed partial class Journey
    {
        public bool Letter {get;set;}
        public bool SecondDream {get;set;}
        public bool PipAtAwning {get;set;}
    }

    internal int Fallen=>Progress.Victories.Length;
    internal bool Flooded=>Fallen>=3 && !Progress.Blessed;
    internal bool BothRelics=>Progress.Taken.Contains("grove:Relic of Growth") &&
        Progress.Taken.Contains("mines:Relic of Flame");
    internal bool ClosedPass=>Progress.Area=="crossroads" && !Progress.SecondDream;
    void ValidateChronicle()
    {
        if(Progress.Letter && !BothRelics || Progress.SecondDream && !Progress.Letter ||
           Progress.PipAtAwning && Fallen<3 || !Progress.SecondDream && Progress.Visited.Contains("junction"))
            throw new InvalidDataException("Invalid homecoming");
        for(int i=1;i<Fallen;i++){
            bool valid=i switch{
                1 or 2=>Progress.FirstDream && Progress.Victories[i] is "Sylvaran" or "Varkun",
                3 or 4 or 5=>Progress.SecondDream && Progress.Victories[i] is "Nerath" or "Azhar" or "Ylvara",
                6=>Progress.Victories[i]=="Caelan",
                _=>false
            };
            if(!valid)throw new InvalidDataException("Invalid order");
        }
    }

    bool FloodConversation(string target)
    {
        if(!Flooded)return false;
        switch(target){
            case "Pip":
                Say("Pip","Mum says I'm not supposed to go near the water anymore.");
                Say("Pip","I think it knows my name.");
                Say("Bram","Pip! Inside now. Come help me count spoons.");
                pages.Enqueue(()=>{Progress.PipAtAwning=true;Advance();});
                break;
            case "Nella" when Map==Place.Green:
                Say("Nella","All that fine flour, and nowhere dry to store it. The river's up another stair.");
                break;
            case "Bram" when BothRelics && !Progress.SecondDream:
                Say("Bram","Your friend left at dawn. First thing he ever paid for was a bit of sealing wax.");
                Say("Bram","He left a map folded inside this letter. Here, the seal's still good.");
                pages.Enqueue(()=>{Unfolded=true;Advance();});
                Say("Letter","Three have fallen. The sickness spreads faster than I feared.");
                Say("Letter","Make haste, before the storm takes what remains. We shall meet beyond the mountains.");
                Say("Bram","I'll leave the fire burning for you tonight.");
                pages.Enqueue(()=>{Unfolded=false;Progress.Letter=true;SleepUpstairs(Beat.SecondDream,()=>{
                    Say("Bram","You were talking in your sleep. Something about a heartbeat.");
                    Advance();
                });});
                break;
            default:return false;
        }
        Advance();
        return true;
    }
}
