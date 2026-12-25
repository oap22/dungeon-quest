using Godot;

// The places of Chapter I lie close together, and their grounds take a while to paint.
// So other threads get the next ones ready while somebody walks here.
public partial class Room
{
    int glances;
    void Neighbours()
    {
        if(!art.Eager || visit.Under)return;
        // The fade is the last chance.
        if(visit.Bound is {Length:>0} next){
            if(Visit.Indoors(next)){ThirdAhead(next);FourthAhead(next);}else Toward(next);
        }
        // The story does not turn faster than this.
        if(++glances%16!=8)return;
        if(visit.Map==Visit.Place.Country){Roads();return;}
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
        if(visit.Progress.BridgeDown && Visit.HasCrossroads && visit.Feet.X>Visit.BridgeWest)Lands.Promise(LandNow("crossroads"),art);
        // The two ways to the river.
        TendRiver();
        for(int k=0;k<3;k++){Begin(k);Begin(riverBands.Length-1-k);}
    }
    /// <summary>The land at the end of the road, once somebody has taken that road.</summary>
    void Roads()
    {
        var here=visit.Current;
        var feet=visit.Feet;
        if(visit.Chamber!=null){
            // The first room of a site lets out into the open.
            if(here.South==visit.Temple.Door && feet.Y>150 || visit.Leaves)Toward(visit.Outside);
            return;
        }
        if(feet.X<250)Toward(here.West);
        if(feet.X>570)Toward(here.East);
        if(feet.Y<150)Toward(here.North);
        if(feet.Y>370)Toward(here.South);
    }
    void Toward(string area)
    {
        if(area is "home" or "green")(village??=new(Village)).Promise(TownNow,art);
        else if(area!="" && !Visit.Indoors(area)){Lands.Promise(LandNow(area),art);IceAhead(area);}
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
