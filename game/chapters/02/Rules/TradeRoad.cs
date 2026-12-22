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
        // Ovals are pillars. The rest has straight sides.
        Fitting Pillar(int x,int y)=>new("pillar",new(new(x,y),14,8));
        Fitting Slab(string kind,int x,int y,int wide,int deep)=>new(kind,new(new(x,y),wide,deep,true));
        Layouts["grove/0"]=new[]{Pillar(110,98),Pillar(370,98),Pillar(110,206),Pillar(370,206)};
        Layouts["grove/1"]=new[]{Pillar(116,88),Pillar(364,88),Pillar(116,206),Pillar(364,206)};
        Layouts["grove/2"]=new[]{Pillar(96,84),Pillar(384,84),Pillar(96,214),Pillar(384,214),Slab("table",176,214,30,7),Slab("table",304,214,30,7)};
        Layouts["grove/3"]=new[]{Pillar(100,92),Pillar(100,212),Pillar(380,212),Slab("bowl",178,30,10,7),Slab("bowl",302,30,10,7)};
        // The way through the labyrinth winds down, up, down and up. Two brambles must burn.
        Layouts["grove/4"]=new[]{Slab("hedge",400,60,10,140),Slab("hedge",310,230,10,142),Slab("hedge",220,60,10,140),Slab("hedge",130,230,10,142),
            Slab("bramble",220,241,10,41),Slab("bramble",130,47,10,41)};
        Layouts["grove/6"]=new[]{Slab("shelf",50,84,42,8),Slab("shelf",50,216,42,8),Slab("shelf",240,60,44,8),Slab("shelf",240,216,44,8),Slab("shelf",424,84,42,8),Slab("shelf",424,216,42,8)};
        Layouts["grove/7"]=new[]{Slab("planter",96,80,38,10),Slab("planter",96,214,38,10),Slab("planter",384,80,38,10),Slab("planter",384,214,38,10),Slab("planter",240,214,30,9)};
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
