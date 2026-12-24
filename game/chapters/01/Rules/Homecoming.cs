using System;
using System.Numerics;

public sealed partial class Visit
{
    internal bool GuestInBooth=>Progress.Spring && !Progress.FirstDream;
    internal bool Unfolded {get;private set;}
    internal bool Dreaming=>Scene is Beat.FirstDream or Beat.SecondDream;

    bool HarvestConversation(string target)
    {
        if(target=="Stairs"){
            if(ChoosesBlessings){ChooseBlessings();return true;}
            Say("Traveller","The guest rooms. Bram will know if one is free.");
            Advance();
            return true;
        }
        if(!AldrenFallen)return false;
        if(FloodConversation(target))return true;
        switch(target){
            case "Farmer":
                Say("Farmer","Look at all this grain! Every head is full.");
                Say("Farmer","I sent three carts to Nella this morning. Thank you.");
                break;
            case "Wheat":case "Corn":
                Say("Traveller","The heads are heavy. They are full of grain.");
                break;
            case "Nella" when Map==Place.Green:
                Say("Nella","Fresh bread, traveller! We have plenty now.");
                Say("Nella","Bram is so happy, he's jumping in puddles. Go and talk to him.");
                break;
            case "Drawbridge":
                Say("Traveller","The mill is powering the winch again, but the bridge is still up.");
                if(Progress.RegionMap)Say("Traveller","Bram said it comes down in the morning. I should sleep at the inn.");
                break;
            case "Pip":
                Say("Pip","I told him to jump the other way!");
                Say("Bram","I turned around, of course.");
                break;
            case "Stranger" when Progress.RegionMap:
                Say("Stranger","Keep the chart. Bram knows when the bridge will be down.");
                break;
            case "Stranger" when Progress.Spring:
                Say("Stranger","One of seven. Although I imagine the people here have long forgotten what they are.");
                Say("Traveller","The wheat is full again. Why is it still raining?");
                Say("Stranger","A failed harvest and a spell gathering over the kingdom. Two troubles, with different ends.");
                pages.Enqueue(()=>{Unfolded=true;Advance();});
                Say("Stranger","Seven relics will open the castle. Then you can stop the mage.");
                Say("Stranger","Across the drawbridge, the trade road forks. West to the Whispering Weald. East to the Ashen Peaks.");
                pages.Enqueue(()=>{Unfolded=false;Progress.RegionMap=true;Advance();});
                break;
            case "Bram" when !Progress.Spring:
                Say("Bram","The wheel is turning! But something is still glowing under the mill. Go back down and get it.");
                break;
            case "Bram" when !Progress.RegionMap:
                Say("Bram","You did it! That hooded man is back. He's by the window, and he wants to talk to you.");
                break;
            case "Bram" when !Progress.FirstDream:
                Say("Bram","It's late. Sleep here tonight, for free. The drawbridge will be down in the morning.");
                Say("Bram","Your room is up the stairs. Good night.");
                pages.Enqueue(()=>SleepUpstairs(Beat.FirstDream,MorningAfter));
                break;
            case "Bram":
                if(Goal.Speech is {Length:>0} way)Say("Bram",way);
                Say("Bram","Get some sleep first. There's always a room for you here.");
                pages.Enqueue(RestTillMorning);
                break;
            default:return false;
        }
        Advance();
        return true;
    }

    internal void RestAtInn()
    {
        Hero.ChangeHealth(Hero.MaxHearts);
        Progress.Health=Hero.Hearts;
    }

    void FinishDream()
    {
        Progress.FirstDream=true;
        WakeUpstairs();
    }
    void MorningAfter()
    {
        Say("Bram","Good morning! The drawbridge is down now. It's at the east end of the market road.");
        if(CanTrade)Say("Bram","See Oswin before you go. He has a better sword and shield for you.");
        if(Progress.Visited.Count==0)Say("Bram","Past the bridge, the road splits. West is the Weald. East is Ironhaven. They both need help. Pick either one.");
        Advance();
    }
}
