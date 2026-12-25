using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;

// The eight blessings. Each guardian leaves one, and each one changes how the traveller fights.
// All their rules are here. Encounter and StreetRun only call them.
[Flags]
internal enum Gift { None=0, HeldDoor=1, Growth=2, SecondBeat=4, HeldBreath=8, CutName=16, StillHeart=32, Hush=64, KeptMemory=128 }

/// <summary>The blessings that the traveller carries, and how far each one has come.</summary>
internal sealed class Gifts(StreetRun hero)
{
    // Starting numbers. They wait for a playtest.
    internal const float GuardShare=.5f,ShotShare=1.5f,GraceSeconds=1,LastBreath=.5f,StopSeconds=1,CutSeconds=10,
        IceSeconds=8,StillSeconds=3,HushSeconds=6,HushShare=2,MemorySeconds=2.5f;
    internal const int Beat=3;

    internal Gift Carried;
    internal bool Has(Gift gift)=>(Carried & gift)!=0;

    /// <summary>Held Door: the shield is up and nothing moves the traveller.</summary>
    internal bool Planted {get;private set;}
    /// <summary>Growth: used up in this fight, and the moment after it when nothing can hurt.</summary>
    internal bool Grown {get;private set;}
    internal float Grace {get;private set;}
    /// <summary>Second Beat: hits since the last double one.</summary>
    internal int Beats {get;private set;}
    /// <summary>Held Breath: time that every enemy still stands frozen.</summary>
    internal float Stopped {get;private set;}
    /// <summary>Still Heart: time without a wound, and the ice that comes of it.</summary>
    internal float Calm {get;private set;}
    internal bool Ice {get;private set;}
    /// <summary>The Hush: time at rest, and time left unseen.</summary>
    internal float Still {get;private set;}
    internal float Unseen {get;private set;}
    /// <summary>Kept Memory: health that a quick answer brings back.</summary>
    internal float Wound {get;private set;}
    internal float WoundTime {get;private set;}
    Vector2 lastSeen;
    internal Vector2 Seen=>Unseen>0?lastSeen:hero.Feet;

    /// <summary>A new fight. Ice and the calm before it stay with the traveller.</summary>
    internal void Begin()
    {
        Planted=Grown=false;
        Beats=0;
        Grace=Stopped=Still=Unseen=Wound=WoundTime=0;
    }

    /// <summary>One moment of a fight. Returns how much time passes for the enemies.</summary>
    internal float Step(Encounter fight,Inventory gear,float dt)
    {
        bool alive=!fight.Cleared;
        if(hero.Hearts<=0){Begin();Calm=0;Ice=false;return dt;}
        Planted=Has(Gift.HeldDoor) && hero.Guarding(gear);
        Grace=Math.Max(0,Grace-dt);
        WoundTime=Math.Max(0,WoundTime-dt);
        if(WoundTime==0)Wound=0;

        if(!Has(Gift.StillHeart)){Calm=0;Ice=false;}
        else if(alive && !Ice && (Calm+=dt)>=IceSeconds){Ice=true;Calm=0;}

        if(!alive || !Has(Gift.Hush))Still=Unseen=0;
        else if(Unseen>0)Unseen=Math.Max(0,Unseen-dt);
        else if(hero.Moving || hero.SwingTime>0 || hero.SpecialCharging)Still=0;
        else if((Still+=dt)>=StillSeconds){Still=0;Unseen=HushSeconds;lastSeen=hero.Feet;}

        if(Stopped<=0)return dt;
        Stopped=alive?Math.Max(0,Stopped-dt):0;
        return 0;
    }

    /// <summary>What a blow costs once the blessings have taken their share.</summary>
    internal float Absorb(float cost)
    {
        Reveal();
        if(cost<=0)return 0;
        if(cost>=hero.Hearts && Has(Gift.Growth) && !Grown){
            Grown=true;
            Grace=GraceSeconds;
            cost=Math.Max(0,hero.Hearts-LastBreath);
        }
        if(Has(Gift.KeptMemory)){Wound=cost;WoundTime=MemorySeconds;}
        return cost;
    }
    /// <summary>The ice takes one whole blow and breaks.</summary>
    internal bool BreakIce()
    {
        Calm=0;
        if(!Ice)return false;
        Ice=false;
        Reveal();
        return true;
    }
    void Reveal()=>Still=Unseen=0;

    /// <summary>What the traveller's own hit does. Both beats land at once, so each fight counts them as one hit.</summary>
    internal float Strengthen(float damage)
    {
        if(Unseen>0){damage*=HushShare;Reveal();}
        if(Has(Gift.SecondBeat) && ++Beats==Beat){Beats=0;damage*=2;Second=true;}
        else Second=false;
        return damage;
    }
    /// <summary>The last hit landed twice.</summary>
    internal bool Second {get;private set;}
    internal void Answer()
    {
        if(Wound<=0)return;
        hero.ChangeHealth(Wound);
        Wound=WoundTime=0;
    }
    /// <summary>Put one blessing to work at once, for a picture.</summary>
    internal void Pose(Gift gift,Encounter fight)
    {
        Carried=gift;
        lastSeen=hero.Feet;
        switch(gift){
            case Gift.HeldDoor:Planted=fight.Blocked=true;fight.Impact=.25f;fight.GuardFacing=hero.Facing;break;
            case Gift.Growth:Grace=GraceSeconds;break;
            case Gift.SecondBeat:foreach(var foe in fight.Foes)foe.BeatTime=.15f;break;
            case Gift.HeldBreath:Stopped=StopSeconds;break;
            case Gift.CutName:foreach(var foe in fight.Foes)foe.CutTime=CutSeconds*.7f;break;
            case Gift.StillHeart:Ice=true;break;
            case Gift.Hush:Unseen=HushSeconds;break;
            case Gift.KeptMemory:hero.ChangeHealth(-1.5f);Wound=1.5f;WoundTime=MemorySeconds;break;
        }
    }
    internal void Stop(){if(Has(Gift.HeldBreath))Stopped=StopSeconds;}
}

public sealed partial class Encounter
{
    Gifts gifts;
    /// <summary>The Hush hides the traveller. Start no new attack, and aim at Seen.</summary>
    internal bool Unseen=>gifts?.Unseen>0;
    /// <summary>Where the enemies believe the traveller is.</summary>
    internal Vector2 Seen(Vector2 feet)=>Unseen?gifts.Seen:feet;
    internal bool Stopped=>gifts?.Stopped>0;

    /// <summary>The Cut Name holds this attack back. An attack that has already begun still lands.</summary>
    internal bool Banned(Foe foe,string attack)=>foe.CutTime>0 && foe.Cut==attack;
    internal void Used(Foe foe,string attack)=>foe.LastAttack=attack;
    /// <summary>The same two calls for a guardian, who is always the first foe.</summary>
    internal bool Banned(string attack)=>Foes.Length>0 && Banned(Foes[0],attack);
    internal void Used(string attack){if(Foes.Length>0)Used(Foes[0],attack);}
    /// <summary>For a foe with one attack: may it begin now? Ask last, because a yes also records the attack.</summary>
    internal bool Starts(Foe foe,string attack="attack")
    {
        if(Stopped || Unseen || Banned(foe,attack))return false;
        Used(foe,attack);
        return true;
    }

    float StepGifts(StreetRun hero,Inventory gear,float dt)
    {
        gifts=hero.Gifts;
        foreach(var foe in Foes){
            foe.CutTime=Math.Max(0,foe.CutTime-dt);
            foe.BeatTime=Math.Max(0,foe.BeatTime-dt);
            if(Stopped)foe.Flash=Math.Max(0,foe.Flash-dt);
        }
        return gifts.Step(this,gear,dt);
    }
    static void CutName(StreetRun hero,Foe foe)
    {
        if(!hero.Gifts.Has(Gift.CutName) || foe.Below || foe.LastAttack=="")return;
        foe.Cut=foe.LastAttack;
        foe.CutTime=Gifts.CutSeconds;
    }
    /// <summary>A hit that cannot hurt this foe now spends no blessing.</summary>
    float Bless(Foe foe,float damage)=>
        gifts==null || foe.Life<=(LifeFloor?.Invoke(foe)??0)?damage:gifts.Strengthen(damage);
    void Wounded(Foe foe,float before)
    {
        if(gifts==null || foe.Life>=before)return;
        if(gifts.Second)foe.BeatTime=BeatSeconds;
        gifts.Answer();
        if(foe.Life<=0)Fell();
    }
    internal const float BeatSeconds=.4f;
    void Fell(){if(!Cleared)gifts?.Stop();}
}

public sealed partial class Visit
{
    internal sealed partial class Journey
    {
        /// <summary>Guardians whose blessing was chosen or won last, the newest at the end.</summary>
        public List<string> Carried {get;set;}=new();
    }
    /// <param name="From">The guardian who left it.</param>
    internal sealed record Blessing(Gift Gift,string From,string Name,string Effect);
    internal static readonly Blessing[] Blessings={
        new(Gift.HeldDoor,"Aldren","Held Door","Block, and nothing pushes you back. Returned shots hit harder."),
        new(Gift.Growth,"Sylvaran","Growth","Once in each fight, a killing blow leaves you standing."),
        new(Gift.SecondBeat,"Varkun","Second Beat","Every third hit lands twice."),
        new(Gift.HeldBreath,"Nerath","Held Breath","When an enemy dies, the others stop for one second."),
        new(Gift.CutName,"Azhar","Cut Name","A full charged hit takes away an enemy's last attack for 10 s."),
        new(Gift.StillHeart,"Ylvara","Still Heart","Stay unhurt for a while, and ice takes the next hit."),
        new(Gift.Hush,"Caelan","The Hush","Stand still to turn invisible. Your next hit is stronger."),
        new(Gift.KeptMemory,"Auren","Kept Memory","Hit back soon after a wound to heal it.")};
    /// <summary>How many blessings work at once. Eight or more means all of them, and nothing to choose.
    /// QUEST_BLESSINGS=8 plays with all of them.</summary>
    static readonly int carryLimit=int.TryParse(Environment.GetEnvironmentVariable("QUEST_BLESSINGS"),out int count) && count>0?count:2;
    // A check that asks for another number gets it for its own fights only, because other checks run beside it.
    // Each thread keeps the number of the check that it works for, because every frame reads it.
    static readonly System.Threading.AsyncLocal<int?> carryOther=new(change=>carryHere=change.CurrentValue ?? carryLimit);
    [ThreadStatic] static int? carryHere;
    internal static int CarryLimit {get=>carryAsked?carryHere ?? carryLimit:carryLimit;set{carryAsked=true;carryOther.Value=value;}}
    // Nobody asks for another number outside the checks, and then no frame has to look.
    static volatile bool carryAsked;

    /// <summary>Every blessing won so far. A memory knows only those of its own time.</summary>
    internal Blessing[] Earned=>Blessings.Where(b=>Won(b)>=0).ToArray();
    /// <summary>The place of a blessing in the order of the victories, or -1 if this time does not know it.</summary>
    int Won(Blessing b)=>b.From=="Auren"?Progress.Blessed && Rank==7?7:-1:Array.IndexOf(Progress.Victories,b.From) is var won && won<Rank?won:-1;
    /// <summary>The ones that work now. The last chosen or won come first in line.</summary>
    internal Blessing[] Carrying=>Earned.OrderBy(Won)
        .OrderBy(b=>Progress.Carried.IndexOf(b.From)).TakeLast(CarryLimit).ToArray();
    internal bool ChoosesBlessings=>Earned.Length>CarryLimit;
    internal void Carry(string guardian)
    {
        Progress.Carried.Remove(guardian);
        Progress.Carried.Add(guardian);
    }
    void WearBlessings()
    {
        if(Practice?.Gifts is {} chosen){Hero.Gifts.Carried=chosen;return;}
        // This runs in every frame, and the answer changes only when one of these does.
        var now=(Progress.Victories,Rank,Progress.Blessed,CarryLimit);
        if(worn==now && chosenThen.Count==Progress.Carried.Count){
            int same=0;
            while(same<chosenThen.Count && ReferenceEquals(chosenThen[same],Progress.Carried[same]))same++;
            if(same==chosenThen.Count){Hero.Gifts.Carried=wornGifts;return;}
        }
        worn=now;chosenThen.Clear();chosenThen.AddRange(Progress.Carried);
        var gifts=Gift.None;
        // The same ones as Carrying, for a fight that has just begun: whoever has fewer than the limit above it in line.
        Span<int> line=stackalloc int[Blessings.Length];
        for(int i=0;i<line.Length;i++)line[i]=Won(Blessings[i]) is >=0 and var won?(Progress.Carried.IndexOf(Blessings[i].From)+1)*16+won:-1;
        for(int i=0;i<line.Length;i++){
            int above=0;
            foreach(int other in line)if(other>line[i])above++;
            if(line[i]>=0 && above<CarryLimit)gifts|=Blessings[i].Gift;
        }
        Hero.Gifts.Carried=wornGifts=gifts;
    }
    (string[] Victories,int Rank,bool Blessed,int Limit) worn;
    readonly List<string> chosenThen=new();
    Gift wornGifts;

    // At an inn, one page for each blessing.
    int blessingPage;
    void ChooseBlessings()
    {
        var all=Earned;
        var shown=all[blessingPage%=all.Length];
        bool worn=Carrying.Contains(shown);
        Speaker="Blessings";Line=$"{shown.Name}. {shown.Effect}";
        Selected=0;
        Options=new[]{new Reply(worn?"You carry this one":"Carry it",""),new Reply("Next",""),new Reply("Done","")};
    }
    void PickBlessing(int index)
    {
        if(index==2){Advance();return;}
        if(index==1)blessingPage++;
        else Carry(Earned[blessingPage].From);
        ChooseBlessings();
        Selected=index;
    }
    void ValidateBlessings()
    {
        if(Progress.Carried==null || Progress.Carried.Distinct().Count()!=Progress.Carried.Count ||
           Progress.Carried.Any(name=>!Earned.Any(b=>b.From==name)))
            throw new InvalidDataException("Unknown blessing");
    }
}
