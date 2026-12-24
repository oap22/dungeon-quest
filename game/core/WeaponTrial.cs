using Godot;
using System;
using System.Linq;

// Play with one weapon in four fights, one after another, without a save.
// QUEST_WEAPON names the weapon and QUEST_FIGHT the fight to start with. Use TryWeapon.command to start it.
public partial class Room
{
    static readonly (string Name,string Area)[] TrialFights={
        ("wolves","whitewood"),("troll","frostpass"),("hall","glacier/1"),("ylvara","glacier/5")};
    string trialWeapon;
    int trialFight;
    float trialRest;
    bool trialLost;
    void OpenTrial(string weapon)
    {
        if(!WeaponCombat.IsKnown(weapon))throw new ArgumentException("No weapon is called "+weapon);
        trialWeapon=weapon;
        trialFight=Math.Max(0,Array.FindIndex(TrialFights,f=>f.Name==OS.GetEnvironment("QUEST_FIGHT")));
        rehearsal=true;
        BeginTrial();
    }
    void BeginTrial()
    {
        visit=Visit.Rehearsal(TrialFights[trialFight].Area,trialWeapon);
        mill=null;lastArea=-1;trialRest=0;trialLost=false;
        GD.Print($"{trialWeapon}: {TrialFights[trialFight].Name}");
    }
    /// <summary>A win brings the next fight. A fall brings the same one again.</summary>
    void WatchTrial(float dt)
    {
        if(trialWeapon==null)return;
        // After a fall the traveller wakes at an inn, where nothing is left to fight.
        trialLost|=visit.Revival>0;
        if(!trialLost && visit.Hero.Fight is {Cleared:false})return;
        // Let the fall or the victory play out first.
        trialRest+=dt;
        if(trialRest<4 || visit.Locked)return;
        if(!trialLost)trialFight=(trialFight+1)%TrialFights.Length;
        BeginTrial();
    }
    /// <summary>Checks that each fight begins, starts again after a fall, and makes way for the next after a win.</summary>
    void CheckTrial(string weapon)
    {
        OpenTrial(weapon);
        foreach(var fight in TrialFights){
            if(visit.Progress.Area!=fight.Area || visit.Gear.Item(Inventory.WeaponSlot)!=weapon || visit.Hero.Fight?.Foes.Any(f=>f.Life>0)!=true)
                throw new Exception("No fight at "+fight.Name);
            void Run(Func<bool> done)
            {
                for(int i=0;i<60*30 && !done();i++){StepPlayer(1f/60,System.Numerics.Vector2.Zero,System.Numerics.Vector2.Zero);WatchTrial(1f/60);}
                if(!done())throw new Exception("The trial stops at "+fight.Name);
            }
            var before=visit;
            visit.Hero.ChangeHealth(-99);
            Run(()=>visit!=before);
            if(visit.Progress.Area!=fight.Area || visit.Hero.Hearts<visit.Hero.MaxHearts)throw new Exception("A fall changes the fight");
            before=visit;
            foreach(var foe in visit.Hero.Fight.Foes)foe.Life=0;
            Run(()=>visit!=before);
        }
        if(trialFight!=0)throw new Exception("The trial does not come round");
        GD.Print("PASS weapon trial with "+weapon);
    }
}

public sealed partial class Visit
{
    /// <summary>One fight for a traveller with this weapon, six hearts and a bottle.</summary>
    internal static Visit Rehearsal(string area,string weapon)
    {
        var v=Trialled(area,weapon);
        if(Inventory.TwoHanded(weapon))v.Gear.Slots[Inventory.ShieldSlot]="";
        v.Hero.MaxHearts=6;v.Hero.ChangeHealth(6);
        v.Potion=true;v.Pack("potion");
        v.Follow(1);
        return v;
    }
}
