public sealed partial class Visit
{
    static partial void RegisterSecond()
    {
        country.Add("crossroads",new(2,"Trade Road","mossroad","pass",South:"home"));
        country.Add("mossroad",new(2,"Mossroad","elderhollow","crossroads"));
        country.Add("elderhollow",new(2,"Elderhollow",East:"mossroad",North:"deepwood",Settlement:true));
        country.Add("deepwood",new(2,"Deepwood",North:"grove",South:"elderhollow"));
        country.Add("grove",new(2,"Silent Grove",South:"deepwood"));
        country.Add("pass",new(2,"Mountain Pass","crossroads","ironhaven"));
        country.Add("ironhaven",new(2,"Ironhaven",West:"pass",North:"mines",Settlement:true));
        country.Add("mines",new(2,"Old Mines",South:"ironhaven"));
    }
}
