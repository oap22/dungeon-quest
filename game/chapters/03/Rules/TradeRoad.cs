using System;

public sealed partial class Visit
{
    internal void ThirdFarewell(string name)
    {
        switch(name){
            case "Tidebound" when Chamber.Object=="Map":
                Say("Traveller","A map, and a hook on a rope. I can use this to pull things from far away.");
                break;
            case "Commander Eirik":
                Say("Eirik","My shield... turn it outwards. Nothing must reach her.");
                Say("Traveller","The same silver wing on every collar.");
                break;
            case "Nerath":
                Say("Nerath","I held back the sea for so long. Then I slept, and all her tides came in at once.");
                Say("Nerath","Take this. The shore belongs to them again.");
                break;
            case "Azhar":
                Say("Azhar","Even now, they kneel.");
                Say("Azhar","Rise, my friends. I have kept you waiting long enough.");
                Say("Azhar","Let the water flow. Leave the crown.");
                break;
            case "Ylvara":
                Say("Traveller","There are others up there. Flying in the lights.");
                Say("Traveller","She's going home.");
                break;
            default:return;
        }
        Advance();
    }
    /// <summary>A hall of the third chapter. Its minibosses have a fight of their own.</summary>
    static Trial ThirdHall(Visit v)=>v.Chamber.Enemy switch{"Abyssal Lancer"=>new AbyssalLancer(v),"Commander Eirik"=>new CommanderEirik(v),"Golden Executioner"=>new GoldenExecutioner(v),"Nerath"=>new DeepTrial(v),"Azhar"=>new TombTrial(v),"Ylvara"=>new LakeTrial(v),_=>new ThirdTrial(v)};
    static partial void RegisterThird()
    {
        PracticeRoom.Teach("Mad Sailor","Tidebound","Eel","Siren","Mummy","Sand Wraith","Tall One","Scarab","Great Scarab","Burrower","Troll","Wisp");
        DeepTrial.Plan.Register("Nerath");
        TombTrial.Plan.Register("Azhar");
        LakeTrial.Plan.Register("Ylvara");
        RegisterPatrols();
        CoastSights();
        ExpanseSights();
        ReachSights();
        country["crossroads"]=country["crossroads"] with {North="junction"};
        country.Add("junction",new(3,"Sevenfold Junction",West:"saltroad",East:"caravan",North:"frostroad",South:"crossroads"));
        country.Add("saltroad",new(3,"Windward Cliffs",East:"junction",West:"salthaven"));
        country.Add("salthaven",new(3,"Salthaven",East:"saltroad",North:"quarter",Settlement:true));
        country.Add("quarter",new(3,"Flooded Quarter",North:"shoals",South:"salthaven"));
        country.Add("shoals",new(3,"Pilgrim's Causeway",East:"graveyard",North:"undertow",South:"quarter"));
        country.Add("graveyard",new(3,"Shipwreck Graveyard",West:"shoals"));
        country.Add("undertow",new(3,"Drowned Coast",South:"shoals"));
        country.Add("caravan",new(3,"Caravan Road",West:"junction",East:"sunhaven"));
        country.Add("glassdunes",new(3,"Glass Dunes",North:"tomb",South:"sunhaven"));
        country.Add("sunhaven",new(3,"Sunhaven",West:"caravan",North:"glassdunes",Settlement:true));
        country.Add("tomb",new(3,"Tomb of Kings",South:"glassdunes"));
        country.Add("frostroad",new(3,"Northern Road",South:"junction",North:"whitewood"));
        country.Add("whitewood",new(3,"Whitewood",South:"frostroad",North:"greyhold"));
        country.Add("greyhold",new(3,"Greyhold",South:"whitewood",West:"watch",Settlement:true));
        country.Add("watch",new(3,"Mirror Lake",East:"greyhold",North:"frostpass"));
        country.Add("frostpass",new(3,"Frostpass",South:"watch",North:"caverns",East:"tower"));
        country.Add("tower",new(3,"Abandoned Watchtower",West:"frostpass"));
        country.Add("caverns",new(3,"Glacial Caverns",South:"frostpass",North:"glacier"));
        country.Add("glacier",new(3,"Dragon's Ascent",South:"caverns"));
        RegisterSite(3,"Sunken Cathedral","undertow",ThirdHall,
            new(0,0,"Tide Gate"),new(0,-1,"Pilgrim's Hall","Map","Tidebound"),
            new(-2,-2,"Anchor Court","Tidehook","Abyssal Lancer","Map",Gear:"trident"),new(2,-2,"Starwell","Star Chart","Eel","Map"),
            new(0,-3,"Beneath the Altar","Flood Valve","Tidebound","Tidehook|Star Chart"),
            new(0,-4,"Nerath's Deep","Relic of the Tides","Nerath","Flood Valve",Guardian:"Nerath"),
            // Append new rooms so existing v2 save keys still identify the same encounters.
            new(0,-2,"Grand Nave",Requires:"Map"),
            new(-1,-2,"Drowned Crypt","Crypt chain","Bronze Sentinel","Map"),
            new(1,-2,"Choir Balcony","Choir bridge",Requires:"Map"));
        RegisterSite(3,"Tomb of Kings","tomb",ThirdHall,
            new(0,0,"Tomb Gate"),new(0,-1,"Caravan Ledger","Map","Sand Wraith"),
            new(-1,-1,"Hall of Mirrors","Sunmirror","Mummy","Map",Gear:"sunmirror"),new(1,-1,"Cistern","Open Cistern","Golden Executioner","Map",Gear:"crescent"),
            new(0,-2,"Royal Passage","Glyph of Seven","Tall One","Sunmirror|Open Cistern"),
            new(0,-3,"Azhar's Rest","Relic of Memory","Azhar","Glyph of Seven",Guardian:"Azhar"),
            // The wall in front of this room has lost its name. Cut it again and it is a door.
            new(1,-2,"The Older City",Walls:"NSE",Secret:true));
        RegisterSite(3,"Frozen Citadel","glacier",ThirdHall,
            new(0,0,"Ice Gate"),new(0,-1,"Frozen Guardhouse","Map","Frost Guard"),
            new(-1,-1,"Broken Causeway","Frostwalker Greaves","Commander Eirik","Map",Gear:"winter"),new(1,-1,"Warm Watch","Ember Brazier","Frost Guard","Map"),
            new(0,-2,"Storm Stair","Four Braziers","Winter Knight","Frostwalker Greaves|Ember Brazier"),
            new(0,-3,"Ylvara's Aerie","Relic of Winter","Ylvara","Four Braziers",Guardian:"Ylvara"));
    }
}
