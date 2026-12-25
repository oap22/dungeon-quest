using Godot;

// The places of Chapter I lie close together, and their grounds take a while to paint.
// So other threads get the next ones ready while somebody walks here.
public partial class Room
{
    int glances;
    void Neighbours()
    {
        // The story does not turn faster than this.
        if(!art.Eager || ++glances%16!=8 || visit.Under || visit.Map==Visit.Place.Country)return;
        bool mill=visit.Map==Visit.Place.Mill,river=visit.Map==Visit.Place.Riverside;
        if(!mill)(road??=new(PaintRoad)).Promise(HousesNow,art);
        if(visit.Map==Visit.Place.Dark)return;
        (roadside??=new(Roadside)).Promise(LaneNow,art);
        if(river || mill)Mill.Stock(art,visit.AldrenFallen);
        // The village shows its own changes at once, so only the others promise it.
        if(visit.Map!=Visit.Place.Green)(village??=new(Village)).Promise(TownNow,art);
        if(river || mill)return;
        string dawn=visit.Progress.Blessed?"-dawn":"";
        StockInn(dawn);
        foreach(string shop in shops)Stock("shops/"+shop+dawn);
        if(visit.Map!=Visit.Place.Green)return;
        // The two ways to the river.
        TendRiver();
        for(int k=0;k<3;k++){Begin(k);Begin(riverBands.Length-1-k);}
    }
    static readonly string[] shops={"store","apothecary","bakery"};
    /// <summary>Load a picture of Chapter I on another thread, once.</summary>
    void Stock(string key)
    {
        if(art.ContainsKey(key))return;
        string file=ProjectSettings.GlobalizePath("res://chapters/01/art/"+key+".png");
        art.Soon(()=>Load(key,file),key);
    }
}
