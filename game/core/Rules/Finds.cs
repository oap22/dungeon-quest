using System;
using System.Collections.Generic;
using System.Linq;

public sealed partial class Visit
{
    internal enum FindKind { Act, Item, Boon }
    /// <summary>What a hall object is called, and what using it does. Icon is an ItemIcons id.</summary>
    /// <param name="Prompt">Shown beside the object. Empty keeps the object's own name.</param>
    internal sealed record Find(string Title,string Effect,string Icon,FindKind Kind=FindKind.Act,string Prompt="");

    // An entry with a door name wins over a plain one.
    static readonly Dictionary<string,Find> finds=new(){
        ["Map"]=new("Dungeon chart","Shows every room on the map page.","map"),
        // Elder Sanctum
        ["grove:Map"]=new("Sanctum chart","Shows every room on the map page.","map",Prompt:"Take the chart"),
        ["Fountain"]=new("Fountain","Hearts restored.","heart",Prompt:"Drink from the fountain"),
        ["Ember Lantern"]=new("Ember Lantern","Burns red brambles. In a fight, stuns foes. Ready again in 6 s.","lantern",FindKind.Item),
        ["Thorns"]=new("Brambles burned","The west passage is open.","flame",Prompt:"Burn the brambles"),
        ["West brazier"]=new("Western brazier","","flame",Prompt:"Light the brazier"),
        ["East brazier"]=new("Garden brazier","","flame",Prompt:"Light the brazier"),
        ["Inscription"]=new("Carved stone","The way north, to the gardens, is open.","seal",Prompt:"Read the stone"),
        ["Briar Blade"]=new("Briar Blade","A new weapon.","briar",FindKind.Item),
        ["Relic of Growth"]=new("Relic of Growth","Boon: fallen foes drop hearts almost twice as often.","relic-growth",FindKind.Boon),
        // Sunken Foundry
        ["mines:Map"]=new("Foundry chart","Shows every room on the map page.","map",Prompt:"Take the chart"),
        ["Stonebreaker"]=new("Stonebreaker","Hammer. Breaks cracked stone and beetle shells.","hammer",FindKind.Item),
        ["Water release"]=new("Water release","","gear",Prompt:"Open the valves"),
        ["Heavy switch"]=new("Heavy switch","","gear",Prompt:"Strike with Stonebreaker"),
        ["Chain"]=new("Bridge chain","The Caldera is open. A spare bottle hung here.","gear",Prompt:"Wind the chain"),
        ["Relic of Flame"]=new("Relic of Flame","Boon: fire shots in dungeons cost half as much.","relic-flame",FindKind.Boon),
        // Drowned cathedral
        ["Tidehook"]=new("Tidehook","Pulls chains, rafts and shields from afar.","hook",FindKind.Item),
        ["Star Chart"]=new("Star Chart","Half of the way below the altar.","map"),
        ["Flood Valve"]=new("Flood Valve","Nerath's Deep is open.","gear"),
        ["Crypt chain"]=new("Crypt chain","The way to Anchor Court is open.","gear"),
        ["Choir bridge"]=new("Choir bridge","The way to the Starwell is open.","gear"),
        ["Relic of the Tides"]=new("Relic of the Tides","The sea draws back from the coast.","relic-tides",FindKind.Boon),
        // Tomb
        ["Sunmirror"]=new("Sunmirror","Shield. Turns beams of light.","sunmirror",FindKind.Item),
        ["Open Cistern"]=new("Cistern","Water runs to the Royal Passage.","gear"),
        ["Glyph of Seven"]=new("Glyph of Seven","Azhar's Rest is open.","seal"),
        ["Relic of Memory"]=new("Relic of Memory","It holds the name of King Azhar.","relic-memory",FindKind.Boon),
        // Glacier
        ["Frostwalker Greaves"]=new("Frostwalker Greaves","You no longer slip or fall through ice.","greaves",FindKind.Item),
        ["Ember Brazier"]=new("Ember Brazier","The watch room is warm again.","flame"),
        ["Four Braziers"]=new("Four Braziers","Ylvara's Aerie is open.","flame"),
        ["Relic of Winter"]=new("Relic of Winter","The storm on the mountain ends.","relic-winter",FindKind.Boon),
        // Cathedral of the Oath
        ["Force"]=new("Trial of Force","Passed. The Grand Cathedral needs three trials.","seal"),
        ["Wisdom"]=new("Trial of Wisdom","Passed. The Grand Cathedral needs three trials.","seal"),
        ["Resolve"]=new("Trial of Resolve","Passed. The Grand Cathedral needs three trials.","seal"),
        ["Wardens' arms"]=new("Wardens' arms","A saber and a greatshield. The chapel is open.","seal"),
        ["Vigil"]=new("Vigil kept","The Hall of Heroes is open.","flame"),
        ["Rest"]=new("A quiet rest","Hearts restored.","heart"),
        ["Relic of Valor"]=new("Relic of Valor","The last of the seven relics.","relic-valor",FindKind.Boon),
        // Castle of the Veil
        ["West key"]=new("West key","One of two keys to the Ballroom.","key"),
        ["East key"]=new("East key","One of two keys to the Ballroom.","key"),
        ["Dance"]=new("The last dance","The Empty Throne is open.","star"),
        ["Seal"]=new("Broken seal","The archives and three circuits are open.","seal"),
        ["Iron circuit"]=new("Iron circuit","One of three circuits to the Laboratory.","star"),
        ["Glass circuit"]=new("Glass circuit","One of three circuits to the Laboratory.","star"),
        ["Star circuit"]=new("Star circuit","One of three circuits to the Laboratory.","star"),
        ["Reflection"]=new("Reflection","The Primordial Bridge is open.","star"),
        ["Crossing"]=new("Crossing","The Hall of the Seven is open.","star"),
        ["Seven lights"]=new("Seven lights","The Final Descent is open.","star"),
        ["Rest at the seal"]=new("Rest at the seal","Hearts restored. The Dream Chamber is open.","heart"),
        ["Return the relics"]=new("Relics returned","The seven are free.","star"),
        // Forgotten Burrow
        ["Bottle"]=new("Spare bottle","You can carry one more potion.","potion"),
        ["Nella's rolling pin"]=new("Nella's rolling pin","So that is where it went.","seal"),
        ["Glowcap"]=new("Glowcap","It lights the grotto.","star"),
        ["Broken bridge"]=new("Broken bridge","The planks hold again.","gear"),
        ["Rat King's Rapier"]=new("Rat King's Rapier","A new weapon.","rapier",FindKind.Item),
        // The lost ballroom
        ["King's Needle"]=new("King's Needle","A new weapon.","needle",FindKind.Item),
        // Court of Thorns
        ["Lantern flower"]=new("Lantern flower","It opens the Briar Court.","star"),
        ["Root lever"]=new("Root lever","The roots let go of the lantern flower.","gear"),
        ["White rose"]=new("White rose","It belongs in the empty stem by the basin.","star"),
        ["Thornlash"]=new("Thornlash","A new weapon.","thornlash",FindKind.Item),
        // Crucible
        ["Reverse belt"]=new("Conveyor","The belt runs the right way.","gear"),
        ["Cool iron"]=new("Cooling trough","The trough is full of water.","gear"),
        ["Forged workpiece"]=new("Forged workpiece","It opens the Furnace Heart.","seal"),
        ["Furnace Maul"]=new("Furnace Maul","A new weapon.","maul",FindKind.Item),
        // Blackwake
        ["Cannon"]=new("Cannon","The nailed hatch is open.","gear"),
        ["Pulley"]=new("Pulley","The hoist has a sound rope.","gear"),
        ["Key"]=new("Captain's key","It opens the way to the Broken Mast.","key"),
        ["Corsair's Fang"]=new("Corsair's Fang","A new weapon.","fang",FindKind.Item),
        // Scorpion God's Den
        ["Drain"]=new("Drain","The venom runs off.","gear"),
        ["Align disks"]=new("Star disks","The stars are in line.","star"),
        ["Sun weight"]=new("Sun weight","It opens the King's Sepulchre.","seal"),
        ["Sting of Khepra"]=new("Sting of Khepra","A new weapon.","sting",FindKind.Item),
        // Crystal Abyss
        ["Turn mirror"]=new("Lake mirror","The reflection is whole.","star"),
        ["Melt seal"]=new("Ice seal","The spindle is free.","flame"),
        ["Cut strand"]=new("Cut strand","The Weaver's Vault is open.","seal"),
        ["Starfall"]=new("Starfall","A new weapon.","starfall",FindKind.Item),
        // Forgotten Armory
        ["Precision seal"]=new("Precision seal","One of five seals to Sir Veyron.","seal"),
        ["Defense seal"]=new("Defense seal","One of five seals to Sir Veyron.","seal"),
        ["Mobility seal"]=new("Mobility seal","One of five seals to Sir Veyron.","seal"),
        ["Endurance seal"]=new("Endurance seal","One of five seals to Sir Veyron.","seal"),
        ["Adaptation seal"]=new("Adaptation seal","One of five seals to Sir Veyron.","seal"),
        ["Dawnbringer"]=new("Dawnbringer","A new weapon.","dawnbringer",FindKind.Item)
    };
    static Find FindFor(string door,string item)=>
        finds.TryGetValue(door+":"+item,out var own)?own:finds.GetValueOrDefault(item);
    internal static IEnumerable<Find> Finds()=>finds.Values;
    internal Find Here=>Chamber is {Object.Length:>0} hall?FindFor(Temple.Door,hall.Object):null;

    /// <summary>The pair of devices that opens one door, and the name of that door.</summary>
    static string Pair(string item)=>item switch{
        "West brazier"=>"East brazier|lit|The great door in the Atrium is open.","East brazier"=>"West brazier|lit|The great door in the Atrium is open.",
        "Water release"=>"Heavy switch|open|The Obsidian Bridge is open.","Heavy switch"=>"Water release|open|The Obsidian Bridge is open.",
        _=>""};
    /// <summary>Hold a find overhead with its name and its effect.</summary>
    internal bool Announce(string door,string item)
    {
        if(FindFor(door,item) is not Find find)return false;
        string effect=find.Effect;
        if(Pair(item) is {Length:>0} pair){
            var part=pair.Split('|');
            effect=Progress.Taken.Contains(door+":"+part[0])?part[2]:"1 of 2 "+part[1]+".";
        }
        Rewards.Add(new(find.Icon,1,0,find.Title,effect));
        return true;
    }

    /// <summary>Tools and relics that never take a bag slot.</summary>
    internal Find[] Keepsakes()
    {
        var kept=new List<Find>();
        if(Progress.Spring)kept.Add(new("Relic of Spring","Boon: each room you clear gives one heart back.","relic-spring",FindKind.Boon));
        foreach(string key in new[]{"grove:Ember Lantern","mines:Stonebreaker","undertow:Tidehook","glacier:Frostwalker Greaves",
            "grove:Relic of Growth","mines:Relic of Flame","undertow:Relic of the Tides","tomb:Relic of Memory","glacier:Relic of Winter","gardens:Relic of Valor"}){
            var part=key.Split(':');
            if(Progress.Taken.Contains(key) || part[1]=="Tidehook" && Tidehook)kept.Add(FindFor(part[0],part[1]));
        }
        return kept.OrderBy(f=>f.Kind).ToArray();
    }

    /// <summary>Every hall object must say what it is.</summary>
    internal static string[] UnnamedObjects()=>chambers.Values.Where(pair=>pair.Hall.Object!="" &&
        (FindFor(pair.Site.Door,pair.Hall.Object) is not Find find || find.Title=="" || find.Icon=="" ||
         find.Effect=="" && Pair(pair.Hall.Object)=="")).Select(pair=>pair.Site.Door+":"+pair.Hall.Object).ToArray();
}
