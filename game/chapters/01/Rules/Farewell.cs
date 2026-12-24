using System.Numerics;

public sealed partial class Visit
{
    internal bool Credits {get;private set;}
    internal float CreditTime {get;private set;}
    internal string LastTarget()
    {
        if(!Progress.Blessed || Map!=Place.Bridge)return "";
        bool Near(float x,float y)=>Vector2.Distance(Feet,new(x,y))<31;
        return Progress.Farewell switch{
            0 when Near(453,254)=>"Bram",
            2 when Near(567,238)=>"Bucket",
            3 when Near(472,253)=>"Pour",
            4 when Near(472,253)=>"Jump",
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
                if(Progress.Farewell<=1){
                    Say("Pip","You kept it?");
                    Say("Pip","I wanted to jump in the puddle with you. But the rain stopped, and it dried up.");
                    Progress.Farewell=2;
                }else Say("Pip","A picture of the day Willowbrook saved you.");
                break;
            case "Bucket":Progress.Farewell=3;return true;
            case "Pour":Progress.Farewell=4;Say("Bram","Pip! My good boots!");break;
            case "Jump":Credits=true;CreditTime=0;return true;
            case "Nella" when Map==Place.Green:Say("Nella","Fresh bread! We have more than enough now.");break;
            case "Farmer":Say("Farmer","Look at the wheat. Every stalk is full.");break;
            case "Oswin":
                Say("Oswin","I remember now. I did sell you that sword. You came in out of the rain, and you bought it.");
                Say("Traveller",Progress.OriginalBlade?"And that sword finished it.":"It got me up the river.");break;
            default:return false;
        }
        Advance();return true;
    }
}
