public sealed partial class Visit
{
    static partial void RegisterSecond()
    {
        country.Add("crossroads",new(2,"Trade Road","mossroad","pass",South:"home"));
        country.Add("mossroad",new(2,"Mossroad","elderhollow","crossroads",Blind:"N"));
        country.Add("elderhollow",new(2,"Elderhollow",East:"mossroad",North:"deepwood",Settlement:true));
        country.Add("deepwood",new(2,"Deepwood",North:"grove",South:"elderhollow"));
        country.Add("grove",new(2,"Silent Grove",South:"deepwood",Blind:"WE"));
        Haunts.Add("mossroad",new("Sylvaran",true,v=>new WealdBand(v,("Briarwolf",186,240,2),("Briarwolf",212,284,2))));
        Haunts.Add("deepwood",new("Sylvaran",true,v=>new WealdBand(v,("Rootling",388,128,2),("Rootling",434,104,2),("Sporecap",410,78,2))));
        country.Add("pass",new(2,"Mountain Pass","crossroads","ironhaven"));
        country.Add("ironhaven",new(2,"Ironhaven",West:"pass",North:"mines",Settlement:true));
        country.Add("mines",new(2,"Old Mines",South:"ironhaven"));
        RegisterSite(2,"Elder Sanctum","grove",v=>new RiverTrial(v),
            new(0,0,"Silent Threshold"),
            new(0,-1,"Watch of Briars","Map","Briarwolf"),
            new(0,-2,"Hall of Offerings","Fountain",Requires:"Map"),
            new(0,-3,"Atrium","Ember Lantern"),
            new(-1,-3,"Thorn Labyrinth","Thorns","Rootling","Ember Lantern"),
            new(-2,-3,"Western Shrine","West brazier","Knight","Thorns"),
            new(1,-3,"Archive","Inscription","Archer","Ember Lantern"),
            new(2,-3,"Hanging Gardens","East brazier","Sporecap","Inscription"),
            new(0,-4,"Crown of Roots","Relic of Growth","Sylvaran","West brazier|East brazier",Guardian:"Sylvaran"));
        RegisterSite(2,"Sunken Foundry","mines",v=>new RiverTrial(v),
            new(0,0,"Mine Lift"),
            new(0,-1,"Survey Office","Map","Slime"),
            new(0,-2,"The Anvil","Stonebreaker","Miner","Map","hammer"),
            new(-1,-2,"Lower Smelter","Water release","Bat","Stonebreaker"),
            new(1,-2,"Copper Press","Heavy switch","Beetle","Stonebreaker"),
            new(0,-3,"Obsidian Bridge","Chain","Stonebound","Water release|Heavy switch"),
            new(0,-4,"Caldera","Relic of Flame","Varkun","Chain",Guardian:"Varkun"));
    }
}
