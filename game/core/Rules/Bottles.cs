using System;

public sealed partial class Visit
{
    internal int Bottles=>1+(Progress.ElowenBottle?1:0)+(Progress.Taken.Contains("mines:Chain")?1:0)
        +(Progress.Taken.Contains("burrow:Bottle")?1:0);
    internal int Filled=>(Potion?1:0)+Progress.ExtraFills;

    /// <summary>The hearts that one potion gives back. The practice opponents read it too.</summary>
    internal const int PotionHearts=2;
    internal void Drink()
    {
        if(Locked || Hero.Hearts<=0 || Hero.Hearts>=Hero.MaxHearts)return;
        // A small wound takes bread. Keep the potion for a deep one.
        if((!Potion || Hero.MaxHearts-Hero.Hearts<=1) && Eat() || !Potion)return;
        Swallow();
    }
    /// <summary>The player picks this food or potion in the pack.</summary>
    internal bool Consume(string id)
    {
        if(Locked || Hero.Hearts<=0 || Hero.Hearts>=Hero.MaxHearts)return false;
        if(id=="bread")return Eat();
        return id=="potion" && Potion && Swallow();
    }
    bool Swallow()
    {
        float before=Hero.Hearts;
        Hero.Heal(Gear,PotionHearts);
        if(Hero.Hearts==before)return false;
        if(Folk!=null)Learn(Habit.Heals,before/Hero.MaxHearts*2-1);
        Progress.Health=Hero.Hearts;
        if(Progress.ExtraFills>0)Progress.ExtraFills--;
        else Potion=false;
        Progress.Drunk++;
        return true;
    }

    void Elowen()
    {
        Speaker="Elowen";
        Line=GroveFreed?"The water is clean again, and people are getting better. Do you need a potion?":
            "Something in the Silent Grove is poisoning our water. It's north, past the Deepwood. Do you need a potion?";
        Options=new[]{
            new Reply("Fill a bottle (1 coin)","Here. It heals two hearts."),
            new Reply(Progress.ElowenBottle?"How are the patients?":"A spare bottle (1 coin)",Progress.ElowenBottle?
                "Better. Two children went home today.":"Now you can carry one more potion. This bottle is empty, so fill it first."),
            new Reply("Goodbye.","Stay safe.")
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
            else{
                Coins--;
                Pack("potion");
                if(Potion)Progress.ExtraFills++;
                Potion=true;
            }
        }
        Line=answer;
    }
}
