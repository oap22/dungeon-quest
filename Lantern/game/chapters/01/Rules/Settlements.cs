using System;
using System.Numerics;
using System.IO;

public sealed partial class Visit
{
    internal sealed partial class Journey
    {
        public bool Lighthouse {get;set;}
        public bool Historian {get;set;}
    }
    internal string Local=>Progress.Area switch{
        "salthaven"=>"Maren","sunhaven"=>"Zahra","greyhold"=>"Freya","deepwood"=>"Rowan",
        "pass"=>"Miner","library"=>"Archivist","shoals"=>"Iris",_=>""};
    internal bool BesideLocal=>Local!="" && Vector2.Distance(Feet,new(498,285))<32;
    void LocalStory()
    {
        switch(Local){
            case "Iris":
                if(Progress.Lighthouse)Say(Local,"Even through the storm, you can see the light from the graveyard.");
                else if(Progress.Taken.Contains("grove:Ember Lantern") && Progress.Taken.Contains("undertow:Tidehook")){
                    Say(Local,"Hold the hook steady. Here, a little of that embershine...");
                    Say(Local,"There! Three lights out on the bay. They're answering us!");
                    Progress.Lighthouse=true;
                }else Say(Local,"The ladder washed out with the last tide. The lamp is still up there.");
                break;
            case "Maren":Say(Local,Progress.Lighthouse?"Finn saw the beacon. He brought three boats home.":Progress.Taken.Contains("undertow:Relic of the Tides")?"I found my doorstep this morning. It was under the sea for months.":"The high mark used to be below my knee.");break;
            case "Zahra":
                if(Progress.Blessed)Say(Local,"Azhar. Our king. I can write his name again.");
                else if(Array.IndexOf(Progress.Victories,"Azhar")>=0)Say(Local,"I have spent my whole life writing his history. Why can't I remember his name?");
                else{Say(Local,"Azhar gave that child the last water in his own flask. I've kept the records of his reign for fifty years.");Progress.Historian=true;}
                break;
            case "Freya":Say(Local,Progress.Blessed?"Hoofprints in the new snow. The herd came back.":"We used to count their tracks by the hundreds. Now we count the days between fires.");break;
            case "Rowan":Say(Local,Progress.Taken.Contains("grove:Relic of Growth")?"A leaf, right there at the tip.":"Tobin planted this himself. Nothing takes root anymore.");break;
            case "Miner":Say(Local,Progress.Taken.Contains("mines:Relic of Flame")?"The stone is cool. We're opening the lifts again.":"The water boils before it reaches the forge.");break;
            case "Archivist":Say("Inscription","Seven names. One oath. Beneath them, another name has been scraped away.");break;
        }
        Advance();
    }
}
