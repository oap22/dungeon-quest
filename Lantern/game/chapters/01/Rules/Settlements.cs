using System;
using System.Numerics;
using System.IO;

public sealed partial class Visit
{
    internal sealed partial class Journey
    {
        public bool Lighthouse {get;set;}
        public bool InsigniaReturned {get;set;}
        public bool Historian {get;set;}
    }
    internal string Local=>Progress.Area switch{
        "salthaven"=>"Maren","sunhaven"=>"Zahra","greyhold"=>"Freya","deepwood"=>"Rowan",
        "pass"=>"Miner","library"=>"Archivist","shoals"=>"Iris","quarter"=>"Finn",_=>""};
    internal string Neighbor=>Progress.Area!="greyhold"?"":Vector2.Distance(Feet,new(312,286))<30?"Hilda":
        Vector2.Distance(Feet,new(454,211))<30?"Oren":"";
    internal string Resident=>Neighbor!=""?Neighbor:Local!="" && Vector2.Distance(Feet,new(498,285))<32?Local:"";
    internal bool BesideLocal=>Resident!="";
    void LocalStory()
    {
        switch(Resident){
            case "Hilda":
                if(Progress.InsigniaReturned)Say("Hilda","I knew all their names. I'll make sure the children know them too.");
                else if(Progress.Taken.Contains("glacier:Relic of Winter") && Progress.Taken.Contains("glacier:Frostwalker Greaves")){
                    Say("Traveller","These were under the ice. A silver wing on every one.");
                    Say("Hilda","Eirik's company. We left a place for them at every feast.");
                    Say("Hilda","Thank you for bringing them home.");
                    Progress.InsigniaReturned=true;
                }else Say("Hilda","A wing on each collar and a watch fire on the wall. That's how we knew our own.");
                break;
            case "Oren":
                Say("Oren",Progress.Taken.Contains("glacier:Relic of Winter")?
                    "I remember a vow. Could it be we swore to protect her?":"Our watch used to face away from the citadel. Strange, isn't it?");
                break;
            case "Iris":
                if(Progress.Lighthouse)Say(Local,"Even through the storm, you can see the light from the graveyard.");
                else if(Progress.Taken.Contains("grove:Ember Lantern") && Tidehook){
                    Say(Local,"Hold the hook steady. Here, a little of that embershine...");
                    Say(Local,"There! Three lights out on the bay. They're answering us!");
                    Progress.Lighthouse=true;
                }else Say(Local,"The ladder washed out with the last tide. The lamp is still up there.");
                break;
            case "Finn":
                Say(Local,Progress.Lighthouse?"Three crews came home by that light. I was on the last boat.":Progress.Taken.Contains("undertow:Relic of the Tides")?"We can walk to the bakery again. My mother is lighting the oven.":"I tied up at our upstairs window. The front door is six feet under.");
                break;
            case "Maren":Say(Local,Progress.Lighthouse?"Finn saw the beacon. He brought three boats home.":Progress.Taken.Contains("undertow:Relic of the Tides")?"I found my doorstep this morning. It was under the sea for months.":"The high mark used to be below my knee.");break;
            case "Zahra":
                if(Progress.Blessed)Say(Local,"Azhar. Our king. I can write his name again.");
                else if(Array.IndexOf(Progress.Victories,"Azhar")>=0){
                    Say(Local,"Beautiful, isn't it?");
                    Say("Traveller","King Azhar.");
                    Say(Local,"Is that his name?");
                }
                else{Say(Local,"Azhar gave that child the last water in his own flask. I've kept the records of his reign for fifty years.");Progress.Historian=true;}
                break;
            case "Freya":Say(Local,Progress.Blessed?"Hoofprints in the new snow. The herd came back.":"I found a knight frozen with his shield raised. He was facing down the mountain, away from her.");break;
            case "Rowan":Say(Local,Progress.Taken.Contains("grove:Relic of Growth")?"A leaf, right there at the tip.":"Tobin planted this himself. Nothing takes root anymore.");break;
            case "Miner":Say(Local,Progress.Taken.Contains("mines:Relic of Flame")?"The stone is cool. We're opening the lifts again.":"The water boils before it reaches the forge.");break;
            case "Archivist":Say("Inscription","Seven names. One oath. Beneath them, another name has been scraped away.");break;
        }
        Advance();
    }
}
