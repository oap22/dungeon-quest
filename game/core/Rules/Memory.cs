using System;
using System.Linq;
using System.Numerics;

public sealed partial class Visit
{
    internal Visit Waking {get;private set;}
    internal bool Memory=>Waking!=null;
    internal bool Awakened {get;private set;}
    internal int MemoryRank=-1;
    internal bool Recall {get;private set;}
    int memoryIndex;
    internal string[] Memories=>new[]{"Aldren"}.Concat(chambers.Where(c=>Progress.Clears.Contains(c.Key) &&
        (c.Value.Hall.Guardian!="" || c.Value.Hall.Enemy is "Auren" or "Perfect Knight" or "Twins" or "Castellan"
         || SecretBosses.ContainsValue(c.Value.Hall.Enemy))).Select(c=>c.Value.Hall.Enemy)).ToArray();
    void Album()
    {
        Speaker="Memory";Line=Memories[memoryIndex];
        Options=new[]{new Reply("Remember",""),new Reply("Awaken",""),new Reply("Next",""),new Reply("Close","")};
    }
    void PickMemory(int index)
    {
        if(index==2){memoryIndex=(memoryIndex+1)%Memories.Length;Album();return;}
        Advance();
        if(index<2){Recall=true;Awakened=index==1;}
    }
    internal Visit BeginMemory()
    {
        string name=Memories[memoryIndex];
        Recall=false;
        var copy=Resume(Save());
        copy.Awakened=Awakened;
        Awakened=false;
        copy.Waking=this;
        copy.MemoryRank=Array.IndexOf(Progress.Victories,name);
        // The traveller remembers the fight with the hearts of that day.
        copy.Hero.MaxHearts=copy.EarnedHearts;
        copy.RestAtInn();
        if(name=="Aldren"){
            copy.Map=Place.Mill;
            copy.Mill.Restore(new(5,240,211,111,72,true));
            copy.EnterMillRoom();
        }else{
            copy.Map=Place.Country;
            copy.Progress.Area=chambers.First(c=>c.Value.Hall.Enemy==name && Progress.Clears.Contains(c.Key)).Key;
            copy.Progress.Clears.Remove(copy.Progress.Area);
            copy.Feet=new(240,211);
            copy.Facing="n";
            copy.EnterHall();
        }
        return copy;
    }
    float echoTime;
    internal Vector2 EchoMark;
    internal bool EchoWarning=>Awakened && Memory && echoTime>=EchoStarts;
    internal const float EchoReach=42,EchoStarts=2,EchoLands=3.15f;
    /// <summary>0 when the mark appears, 1 when the echo lands.</summary>
    internal float EchoReady=>(echoTime-EchoStarts)/(EchoLands-EchoStarts);
    internal Visit FollowMemory(float dt)
    {
        if(Recall)return BeginMemory();
        if(!Memory)return this;
        if(Transitioning || Hero.Hearts<=0 || Hero.Fight==null || Hero.Fight.Cleared)return Waking;
        if(Awakened && !Locked){
            if(echoTime<EchoStarts)EchoMark=Hero.Feet;
            echoTime+=dt;
            if(echoTime>=EchoLands){
                if(Vector2.Distance(EchoMark,Hero.Feet)<EchoReach && Hero.Gifts.Grace<=0)Hero.ChangeHealth(Hero.Gifts.BreakIce()?0:-Hero.Gifts.Absorb(BlowCost(Rank)));
                echoTime=0;
                if(Hero.Hearts<=0)return Waking;
            }
        }
        return this;
    }
}
