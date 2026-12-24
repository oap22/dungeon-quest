using System;
using System.Linq;

public sealed partial class Visit
{
    static partial void RegisterSecond()
    {
        PracticeRoom.Learners.Add("Sylvaran",new("Everroot",EverrootMind.States+EverrootMind.Traits,EverrootMind.Choices,EverrootMind.Cells));
        // The wooden copies share one shape of net. They keep no Grudge, only the habits of the traveller.
        foreach(string copy in new[]{"Briarwolf","Rootling","Archer","Sporecap","Spitter"})PracticeRoom.Learners.Add(copy,new(copy,Wit.Inputs,Wit.Outputs,1));
        country.Add("crossroads",new(2,"Trade Road","mossroad","pass",South:"home"));
        country.Add("mossroad",new(2,"Mossroad","elderhollow","crossroads",Blind:"N"));
        country.Add("elderhollow",new(2,"Elderhollow",East:"mossroad",North:"deepwood",Settlement:true));
        country.Add("deepwood",new(2,"Deepwood",North:"grove",South:"elderhollow"));
        country.Add("grove",new(2,"Silent Grove",South:"deepwood",Blind:"WE"));
        Haunts.Add("mossroad",new("Sylvaran",true,v=>new WealdBand(v,("Briarwolf",186,240,3),("Briarwolf",212,284,3))));
        Haunts.Add("deepwood",new("Sylvaran",true,v=>new WealdBand(v,("Rootling",388,128,3),("Rootling",434,104,3),("Sporecap",410,78,3))));
        country.Add("pass",new(2,"Mountain Pass","crossroads","ironhaven"));
        country.Add("ironhaven",new(2,"Ironhaven",West:"pass",North:"mines",Settlement:true));
        country.Add("mines",new(2,"Old Mines",South:"ironhaven"));
        // Saves refer to rooms by their place in this list, so new rooms go to the end.
        // West holds the thorns and the knight, east the books and the gardens. No side mirrors the other.
        RegisterSite(2,"Elder Sanctum","grove",v=>new RiverTrial(v),
            new(0,0,"Silent Threshold"),
            new(0,-1,"Watch of Briars","Map","Briarwolf"),
            new(0,-2,"Hall of Offerings","Fountain",Requires:"Map"),
            new(0,-3,"Atrium","Ember Lantern"),
            new(-1,-3,"Thorn Labyrinth","Thorns","Rootling","Ember Lantern"),
            new(-2,-4,"Western Shrine","West brazier","Knight","Thorns"),
            new(1,-3,"Archive","Inscription","Archer","Ember Lantern"),
            new(2,-4,"Hanging Gardens","East brazier","Sporecap","Inscription"),
            new(0,-5,"Crown of Roots","Relic of Growth","Sylvaran","West brazier|East brazier",Guardian:"Sylvaran"),
            new(1,-1,"Drowned Cloister",Enemy:"Spitter"),
            new(-2,-3,"Root Gallery",Enemy:"Briarwolf",Requires:"Thorns"),
            new(-3,-3,"Hunter's Rest","Briar Blade",Gear:"briar",Secret:true),
            new(1,-4,"Fallen Shelves",Enemy:"Archer",Requires:"Inscription",Walls:"W"),
            new(2,-3,"Seed Vault",Walls:"W",Secret:true),
            new(0,-4,"Heart Stair",Enemy:"Archer",Requires:"West brazier|East brazier"));
        // Ovals are pillars. The rest has straight sides.
        Fitting Pillar(int x,int y)=>new("pillar",new(new(x,y),14,8));
        Fitting Slab(string kind,int x,int y,int wide,int deep)=>new(kind,new(new(x,y),wide,deep,true));
        Layouts["grove/0"]=new[]{Slab("stag",176,46,15,7),Slab("stag",304,46,15,7),Pillar(110,98),Pillar(370,98),Pillar(110,206),Pillar(370,206)};
        Layouts["grove/1"]=new[]{Pillar(116,88),Pillar(364,88),Pillar(116,206),Pillar(364,206)};
        Layouts["grove/2"]=new[]{Pillar(96,84),Pillar(384,84),Pillar(96,214),Pillar(384,214),Slab("table",176,214,30,7),Slab("table",304,214,30,7)};
        Layouts["grove/3"]=new[]{Pillar(100,92),Pillar(100,212),Pillar(380,212),Slab("bowl",178,30,10,7),Slab("bowl",302,30,10,7)};
        // The way through the labyrinth winds down, up, down and up. Two brambles must burn.
        Layouts["grove/4"]=new[]{Slab("hedge",400,60,10,140),Slab("hedge",310,230,10,142),Slab("hedge",220,60,10,140),Slab("hedge",130,230,10,142),
            Slab("bramble",220,241,10,41),Slab("bramble",130,47,10,41)};
        Layouts["grove/6"]=new[]{Slab("shelf",50,84,42,8),Slab("shelf",50,216,42,8),Slab("shelf",240,60,44,8),Slab("shelf",240,216,44,8),Slab("shelf",424,84,42,8),Slab("shelf",424,216,42,8)};
        Layouts["grove/7"]=new[]{Slab("planter",96,80,38,10),Slab("planter",96,214,38,10),Slab("planter",384,80,38,10),Slab("planter",384,214,38,10),Slab("planter",240,214,30,9)};
        Layouts["grove/9"]=new[]{Slab("pool",150,70,60,20),Slab("pool",150,222,60,20),Slab("pool",290,145,34,20),Pillar(414,58),Pillar(414,236)};
        Layouts["grove/10"]=new[]{Slab("root",120,104,92,9),Slab("root",350,196,92,9)};
        Layouts["grove/11"]=new[]{Slab("table",110,96,34,8),Slab("bed",334,216,36,11),Pillar(380,96)};
        Layouts["grove/12"]=new[]{Slab("shelf",120,96,64,8),Slab("fallen",350,96,52,13),Slab("shelf",80,206,50,8),Slab("shelf",372,206,70,8)};
        Layouts["grove/13"]=new[]{Slab("drawers",84,70,38,8),Slab("drawers",396,70,38,8),Slab("planter",110,150,36,10),Slab("planter",370,150,36,10)};
        Layouts["grove/14"]=new[]{Pillar(130,84),Pillar(350,84),Pillar(80,170),Pillar(400,170),Pillar(160,226),Pillar(320,226)};
        RegisterSite(2,"Sunken Foundry","mines",v=>new RiverTrial(v),
            new(0,0,"Mine Lift"),
            new(0,-1,"Survey Office","Map","Slime"),
            new(0,-2,"The Anvil","Stonebreaker","Miner","Map","hammer"),
            new(-1,-2,"Lower Smelter","Water release","Bat","Stonebreaker"),
            new(1,-2,"Copper Press","Heavy switch","Beetle","Stonebreaker"),
            new(0,-3,"Obsidian Bridge","Chain","Stonebound","Water release|Heavy switch"),
            new(0,-4,"Caldera","Relic of Flame","Varkun","Chain",Guardian:"Varkun"),
            // The bridge to this room has fallen. Something that falls up can raise it.
            new(1,-3,"Thirteen Beds",Walls:"S",Secret:true));
        Layouts["mines/7"]=Array.ConvertAll(new[]{84,136,188,292,344,396},x=>Slab("cot",x,52,16,20)).Concat(
            Array.ConvertAll(new[]{84,136,188,292,344,396},x=>Slab("cot",x,104,16,20))).Append(Slab("cot",240,186,16,20)).ToArray();
        PeaksSights();
    }
}
