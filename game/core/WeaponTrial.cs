using Godot;
using System;
using System.Linq;
using Vector2=System.Numerics.Vector2;

// Play with one weapon in a row of fights, one after another, without a save. Each weapon can have its own row.
// QUEST_WEAPON names the weapon and QUEST_FIGHT the fight to start with. Use TryWeapon.command to start it.
public partial class Room
{
    static readonly (string Name,string Area)[] AllFights={
        ("wolves","mossroad"),("troll","frostpass"),("hall","glacier/1"),("ylvara","glacier/5"),
        ("supper","market"),("hound","homes"),("rats","burrow/1"),("watchmen","barracks"),
        ("ballroom","keep/5"),("guards","keep/1"),("binder","keep/2")};
    static string[] TrialRow(string weapon)=>weapon switch{
        "dawnbringer"=>new[]{"hound","supper","wolves","troll"},
        "needle"=>new[]{"ballroom","guards","binder","wolves"},
        "rapier"=>new[]{"rats","guards","watchmen","troll"},
        "sword"=>new[]{"guards","wolves","watchmen","ylvara"},
        _=>new[]{"wolves","troll","hall","ylvara"}};
    (string Name,string Area)[] trialFights;
    string trialWeapon;
    int trialFight;
    float trialRest;
    bool trialLost;
    void OpenTrial(string weapon)
    {
        if(!WeaponCombat.IsKnown(weapon))throw new ArgumentException("No weapon is called "+weapon);
        trialWeapon=weapon;
        trialFights=TrialRow(weapon).Select(name=>AllFights.First(f=>f.Name==name)).ToArray();
        string first=OS.GetEnvironment("QUEST_FIGHT");
        trialFight=Array.FindIndex(trialFights,f=>f.Name==first);
        // A fight that is not in the row of this weapon comes before it.
        if(trialFight<0 && AllFights.Any(f=>f.Name==first))trialFights=trialFights.Prepend(AllFights.First(f=>f.Name==first)).ToArray();
        trialFight=Math.Max(0,trialFight);
        rehearsal=true;
        BeginTrial();
    }
    void BeginTrial()
    {
        visit=Visit.Rehearsal(trialFights[trialFight].Area,trialWeapon);
        mill=null;lastArea=-1;trialRest=0;trialLost=false;
        GD.Print($"{trialWeapon}: {trialFights[trialFight].Name}");
    }
    /// <summary>A win brings the next fight. A fall brings the same one again.</summary>
    void WatchTrial(float dt)
    {
        if(trialWeapon==null)return;
        // After a fall the traveller wakes at an inn, where nothing is left to fight.
        trialLost|=visit.Revival>0;
        if(!trialLost && (visit.Hero.Fight is {Cleared:false} || visit.NeedleHangs))return;
        // Let the fall or the victory play out first.
        trialRest+=dt;
        if(trialRest<4 || visit.Locked)return;
        if(!trialLost)trialFight=(trialFight+1)%trialFights.Length;
        BeginTrial();
    }
    /// <summary>Checks that each fight begins, starts again after a fall, and makes way for the next after a win.</summary>
    void CheckTrial(string weapon)
    {
        OpenTrial(weapon);
        foreach(var fight in trialFights){
            if(visit.NeedleHangs)visit.PullNeedle();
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
            if(visit.NeedleHangs)visit.PullNeedle();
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
        // The needle still hangs on the wall of the ballroom, and the sword is in the hand.
        bool pull=weapon=="needle" && area=="keep/5";
        var v=Trialled(area,pull?"sword":weapon);
        if(pull){v.Progress.Clears.Add(area);foreach(var foe in v.Hero.Fight.Foes)foe.Life=0;v.Feet=NeedleWall+new Vector2(0,60);v.Hero.ChapterPose(v.Feet,6,false,0,0,v.Gear,false,default,false);}
        if(Inventory.TwoHanded(weapon))v.Gear.Slots[Inventory.ShieldSlot]="";
        // Only an armed traveller is drawn with a weapon.
        v.Progress.Traded=true;
        v.Hero.MaxHearts=6;v.Hero.ChangeHealth(6);
        v.Potion=true;v.Pack("potion");
        v.Follow(1);
        return v;
    }
}
