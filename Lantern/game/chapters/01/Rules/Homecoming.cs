using System;
using System.Numerics;

public sealed partial class Visit
{
    internal bool GuestInBooth=>!Quest || Progress.Spring && !Progress.FirstDream;
    internal bool Unfolded {get;private set;}
    internal bool Dreaming=>Scene is Beat.FirstDream or Beat.SecondDream;

    bool HarvestConversation(string target)
    {
        if(target=="Stairs"){
            Say("Traveller","The guest rooms. Bram will know if one is free.");
            Advance();
            return true;
        }
        if(!AldrenFallen)return false;
        if(FloodConversation(target))return true;
        switch(target){
            case "Farmer":
                Say("Farmer","Hold out your hand. Look how much grain came from a single head!");
                Say("Farmer","Even the field beside the mill channel. I sent three carts to Nella this morning.");
                break;
            case "Wheat":case "Corn":
                Say("Traveller","The water runs clear. Heavy heads of grain bend under the rain.");
                break;
            case "Nella" when Map==Place.Green:
                Say("Nella","Fresh bread, traveller! I had to wake my second oven. First time in a year.");
                Say("Nella","Bram's out jumping in puddles. Don't tell him I saw.");
                break;
            case "Drawbridge":
                Say("Traveller","The winch is humming. The mill is feeding it again, but the bridge is still up.");
                if(Progress.RegionMap)Say("Traveller","Bram said it would be down by morning.");
                break;
            case "Pip":
                Say("Pip","I told him to jump the other way. Know what he did?");
                Say("Bram","I turned around, of course.");
                break;
            case "Stranger" when Progress.RegionMap:
                Say("Stranger","Keep the chart. Bram knows when the bridge will be down.");
                break;
            case "Stranger" when Progress.Spring:
                Say("Stranger","One of seven. Although I imagine the people here have long forgotten what they are.");
                Say("Traveller","The water is clear. Why is it still raining?");
                Say("Stranger","A failed harvest and a spell gathering over the kingdom. Two troubles, with different ends.");
                pages.Enqueue(()=>{Unfolded=true;Advance();});
                Say("Stranger","Seven relics will open the castle. Then you can stop the mage.");
                Say("Stranger","Across the drawbridge, the trade road forks. West to the Whispering Weald. East to the Ashen Peaks.");
                pages.Enqueue(()=>{Unfolded=false;Progress.RegionMap=true;Advance();});
                break;
            case "Bram" when !Progress.Spring:
                Say("Bram","That wheel is turning! They say a light's still burning under the mill.");
                break;
            case "Bram" when !Progress.RegionMap:
                Say("Bram","The old wheel has enough power to lower the bridge. That fellow by the window wants a word first.");
                break;
            case "Bram" when !Progress.FirstDream:
                Say("Bram","Warm stew, dry sheets. Tonight's on the house. By morning the drawbridge will be down.");
                Say("Bram","Your room's up the stairs, past the casks. Leave the lamp if you like.");
                pages.Enqueue(()=>SleepUpstairs(Beat.FirstDream,MorningAfter));
                break;
            case "Bram":
                Say("Bram","Always a room for you here. Sleep well.");
                if(Progress.Visited.Count==0)Say("Bram","If you're heading out, the drawbridge is down. East, past the market.");
                pages.Enqueue(RestTillMorning);
                break;
            default:return false;
        }
        Advance();
        return true;
    }

    internal void RestAtInn()
    {
        Hero.ChangeHealth(StreetRun.MaxHearts);
        Progress.Health=Hero.Hearts;
    }

    void FinishDream()
    {
        Progress.FirstDream=true;
        WakeUpstairs();
    }
    void MorningAfter()
    {
        Say("Bram","That thunder woke half the village. The drawbridge is down now, out east past the market.");
        if(CanTrade)Say("Bram","See Oswin before you go. He wants his rusty sword back, and he has a better one waiting.");
        Advance();
    }
}
