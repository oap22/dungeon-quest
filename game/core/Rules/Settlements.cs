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
    internal string Resident=>Neighbor!=""?Neighbor:Wayside() is {Length:>0} near?near:Local!="" && Vector2.Distance(Feet,new(498,285))<32?Local:"";
    internal bool BesideLocal=>Resident!="";
    void LocalStory()
    {
        if(WealdStory(Resident)){Advance();return;}
        switch(Resident){
            case "Hilda":
                if(Progress.InsigniaReturned)Say("Hilda","I knew all their names. Now the children will know them too.");
                else if(Progress.Taken.Contains("glacier:Relic of Winter") && Progress.Taken.Contains("glacier:Frostwalker Greaves")){
                    Say("Traveller","I found these under the ice, in the citadel. Each one has a silver wing.");
                    Say("Hilda","Those belonged to Eirik's soldiers. They never came home.");
                    Say("Hilda","Thank you for bringing them home.");
                    Progress.InsigniaReturned=true;
                }else Say("Hilda","Eirik's soldiers went up to the Frozen Citadel. They wore silver wings. If you find any, bring them to me.");
                break;
            case "Oren":
                Say("Oren",Progress.Taken.Contains("glacier:Relic of Winter")?
                    "I remember now. We made a promise. I think we swore to protect the dragon.":"Our old guards stood with their backs to the citadel. They looked out, not in. Strange, isn't it?");
                break;
            case "Iris":
                if(Progress.Lighthouse)Say(Local,"I count from up here, every night. It has not stopped yet. It just goes on.");
                else if(Progress.Taken.Contains("grove:Ember Lantern") && Tidehook){
                    Say(Local,"You have a hook and a flame! Pull me up, and I'll light the lamp.");
                    Say(Local,"Look! Three boats in the bay. They can see us!");
                    if(!Progress.Taken.Contains("undertow:Relic of the Tides"))Say(Local,"The wind is going out. A hundred and ninety-nine. Two hundred. Two hundred and one. ...It isn't stopping.");
                    Say("Traveller","Far out, past the boats, something turns to the light.");
                    Progress.Lighthouse=true;
                }else Say(Local,"They put this lamp out, and took the ladder away. Nobody in town will say why. But boats are lost out there! With a hook I could climb, and with a flame I could light it. The cathedral is north of here.");
                break;
            case "Finn":
                Say(Local,Progress.Lighthouse?"Three crews saw your light and came home. I was one of them. Thank you.":Progress.Taken.Contains("undertow:Relic of the Tides")?"The water stays where it is now! We can walk to the bakery again, any time we like.":"Hear the bell? Get on a roof! The sea comes in all at once, up to the upstairs windows. It comes from the old cathedral. Wait until it goes out, then go north.");
                break;
            case "Maren":
                if(Holds("name plates"))Say(Local,"My name, on a chair? No. I have never been down there. ...I do dream about it. I sit very still, and look out.");
                Say(Local,Progress.Lighthouse?"Finn came home, with three boats. I know I should be happy. Father walks around the house at night, and closes the curtains.":Progress.Taken.Contains("undertow:Relic of the Tides")?"The sea went back down. I can see my front door again!":"Father put the lamp out. He said, do not let it see the house. Now the sea goes out too far, and comes in all at once. It started when the old cathedral sank. Go north, through the Flooded Quarter.");break;
            case "Zahra":
                if(Progress.Blessed)Say(Local,"King Azhar. I remember him now. I can write his name again.");
                else if(Array.IndexOf(Progress.Victories,"Azhar")>=0){
                    Say(Local,"Beautiful, isn't it?");
                    Say("Traveller","King Azhar.");
                    Say(Local,"Is that his name?");
                }
                else{Say(Local,"That's King Azhar. He gave a child his last water. Now his tomb is open, and our wells are dry. It's north, across the Glass Dunes.");
                    Say(Local,"He cut my name into the gate when I was born. All of our names. He said a name that is cut in stone can't be eaten. Odd word, isn't it? Eaten.");Progress.Historian=true;}
                break;
            case "Freya":Say(Local,Progress.Blessed?"The storm is over. The herd came back!":"The storm comes from the dragon in the Frozen Citadel. Go west to Mirror Lake, then north up the mountain.");break;
            case "Miner":Say(Local,Progress.Taken.Contains("mines:Relic of Flame")?"The fire is out. We're going back to work in the mines!":"Something in the Old Mines is on fire, and it's getting worse. Ironhaven is east of here. The mines are just north of it.");break;
            case "Archivist":Say("Inscription","Seven names. One oath. Beneath them, another name has been scraped away.");break;
        }
        Advance();
    }
}
