using System;

// Life blessings: each guardian who falls gives the traveller one more heart, and the next one hits harder.
public sealed partial class Visit
{
    /// <summary>Guardians beaten before this fight. A memory keeps the count of its own time.</summary>
    internal int Rank=>MemoryRank>=0?MemoryRank:Progress.Victories.Length;
    /// <summary>The victories decide the hearts, so a save can neither lose a blessing nor hold it twice.
    /// Only the traveller's own three are left between the last fight and the last morning.</summary>
    internal int EarnedHearts=>StreetRun.StartHearts+(Progress.Returned && Progress.Farewell<5 && !Memory?0:Rank);

    // Hearts that a big blow costs after 0 to 7 victories. A full traveller always falls to the third or fourth.
    static readonly float[] blows={1,1.5f,1.5f,2,2,2.5f,3,3.5f};
    internal static float BlowCost(int rank)=>blows[Math.Clamp(rank,0,blows.Length-1)];
    /// <summary>A guardian, Auren or the boss of a hidden dungeon. Everyone else hits as hard as ever.</summary>
    internal bool MajorFight=>Chamber is not null && (Chamber.Guardian!="" || Chamber.Enemy=="Auren" || SecretBosses.ContainsValue(Chamber.Enemy));

    const float BlessingPause=.9f;
    string blessing="";
    float blessingWait;
    void Bless(string guardian)
    {
        if(Memory)return;
        Carry(guardian);
        blessing=guardian;
        blessingWait=BlessingPause;
    }
    // The gift waits until the guardian has fallen and said goodbye.
    void StepBlessing(float dt)
    {
        if(blessing=="" || Locked || Transitioning || Shrine?.Ending==true)return;
        blessingWait-=dt;
        if(blessingWait>0)return;
        Hero.MaxHearts=EarnedHearts;
        RestAtInn();
        ShowBlessing(blessing);
        blessing="";
    }
    internal void ShowBlessing(string guardian)
    {
        if(guardian!="Auren")Rewards.Add(new(BlessingIcon(guardian),1,0,"Life Blessing",(guardian=="Sylvaran"?"Old Hollow":guardian)+" gives you one more heart."));
        if(Array.Find(Blessings,b=>b.From==guardian) is not {} gift)return;
        Rewards.Add(new(BlessingIcon(guardian),1,0,gift.Name,gift.Effect));
        if(ChoosesBlessings)Rewards.Add(new(BlessingIcon(guardian),1,0,$"You carry {CarryLimit} blessings","Change them at an inn."));
    }
    /// <summary>The stone in the heart has the color of the guardian's relic.</summary>
    internal static string BlessingIcon(string guardian)=>"life-"+guardian switch{
        "Aldren"=>"spring","Sylvaran"=>"growth","Varkun"=>"flame","Nerath"=>"tides",
        "Azhar"=>"memory","Ylvara"=>"winter",_=>"valor"};
}
