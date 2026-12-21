using System;

public sealed partial class Visit
{
    internal int Bottles=>1+(Progress.ElowenBottle?1:0)+(Progress.Taken.Contains("mines:Chain")?1:0)
        +(Progress.Taken.Contains("burrow:Bottle")?1:0);
    internal int Filled=>(Potion?1:0)+Progress.ExtraFills;

    internal void Drink()
    {
        if(Locked || !Potion || Hero.Hearts<=0 || Hero.Hearts>=StreetRun.MaxHearts)return;
        float before=Hero.Hearts;
        Hero.Heal(Gear,2);
        if(Hero.Hearts==before)return;
        Progress.Health=Hero.Hearts;
        if(Progress.ExtraFills>0)Progress.ExtraFills--;
        else Potion=false;
        Progress.Drunk++;
    }

    void Elowen()
    {
        Speaker="Elowen";
        Line="The spores have reached our wells. I boil the water twice. Even then I taste the wood.";
        Options=new[]{
            new Reply("Fill a bottle (1 coin)","Cork it tight. Two hearts in there."),
            new Reply(Progress.ElowenBottle?"How are the patients?":"A spare bottle (1 coin)",Progress.ElowenBottle?
                "Two children walked home today. They shared a pair of shoes.":"This one belonged to a glassblower. She used it for violets."),
            new Reply("Goodbye.","Keep warm.")
        };
    }

    void TradeBottle(int index)
    {
        bool buy=index==1 && !Progress.ElowenBottle;
        string answer=Options[index].Answer;
        Options=Array.Empty<Reply>();
        if(index==0 || buy){
            if(Coins<1)answer="Come back when you have a coin.";
            else if(buy){Progress.ElowenBottle=true;Coins--;}
            else if(Filled>=Bottles)answer="They're full already.";
            else if(!Pack("potion"))answer="No space in your pack.";
            else{
                Coins--;
                if(Potion)Progress.ExtraFills++;
                Potion=true;
            }
        }
        Line=answer;
    }
}
