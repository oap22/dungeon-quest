using System.Collections.Generic;

public sealed partial class Visit
{
    /// <summary>Something the traveller just received. Kind is "coin", "heart" or an item id.</summary>
    /// <param name="Title">Set for a find: Kind is then only its icon.</param>
    internal sealed record Reward(string Kind,int Amount,float Age,string Title="",string Effect="")
    {
        internal bool Small=>Title=="" && (Kind is "coin" or "heart");
        /// <summary>A gift with words stays long enough to read.</summary>
        internal float Seconds=>Small?1.7f:2.8f;
        /// <summary>The traveller holds it up until it starts to fade.</summary>
        internal bool Raised=>!Small && Age<Seconds*.91f;
    }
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
            if(gift.Age+dt>=gift.Seconds)Rewards.RemoveAt(i);
            else Rewards[i]=gift with {Age=gift.Age+dt};
        }
    }
}
