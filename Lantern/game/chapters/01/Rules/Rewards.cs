using System.Collections.Generic;

public sealed partial class Visit
{
    /// <summary>Something the traveller just received. Kind is "coin", "heart" or an item id.</summary>
    internal sealed record Reward(string Kind,int Amount,float Age);
    internal const float RewardSeconds=1.7f;
    internal readonly List<Reward> Rewards=new();
    internal void Gain(string kind,int amount=1)=>Rewards.Add(new(kind,amount,0));
    internal void GainGold(int amount){Coins+=amount;Gain("coin",amount);}
    /// <summary>Heal one heart. A full traveller receives nothing, so nothing is shown.</summary>
    internal void GainHeart()
    {
        float before=Hero.Hearts;
        Hero.ChangeHealth(1);
        if(Hero.Hearts>before)Gain("heart");
    }
    void AgeRewards(float dt)
    {
        for(int i=Rewards.Count-1;i>=0;i--){
            var gift=Rewards[i];
            if(gift.Age+dt>=RewardSeconds)Rewards.RemoveAt(i);
            else Rewards[i]=gift with {Age=gift.Age+dt};
        }
    }
}
