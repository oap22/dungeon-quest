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
    internal bool ClosedPass=>ShutPass(Progress.Area);
    internal bool ShutPass(string area)=>area=="crossroads" && !Progress.SecondDream;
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
                Say("Pip","I'm not allowed near the water anymore.");
                Say("Pip","It called me. It knows my name.");
                Say("Bram","Pip! Come inside, now. It isn't safe out here.");
                pages.Enqueue(()=>{Progress.PipAtAwning=true;Advance();});
                break;
            case "Nella" when Map==Place.Green:
                Say("Nella","The river keeps rising. Soon I'll have nowhere dry to keep the flour.");
                break;
            case "Bram" when BothRelics && !Progress.SecondDream:
                Say("Bram","That hooded man left this morning. He asked me to give you this letter.");
                Say("Bram","There's a map inside. I haven't opened it.");
                pages.Enqueue(()=>{Unfolded=true;Advance();});
                Say("Letter","Three have fallen. The sickness spreads faster than I feared.");
                Say("Letter","Make haste, before the storm takes what remains. We shall meet beyond the mountains.");
                Say("Bram","It's late. Sleep here tonight. You can leave in the morning.");
                pages.Enqueue(()=>{Unfolded=false;Progress.Letter=true;SleepUpstairs(Beat.SecondDream,()=>{
                    Say("Bram","You were talking in your sleep. Something about a heartbeat.");
                    Say("Bram","Good news. They cleared the rockslide. Cross the drawbridge and go north to the old junction.");
                    Say("Bram","Three towns need help. Salthaven is west, by the sea. Greyhold is north, in the snow. Sunhaven is east, in the desert. Go in any order.");
                    Advance();
                });});
                break;
            default:return false;
        }
        Advance();
        return true;
    }
}
