using Godot;

public partial class Room
{
    partial void SecretDetails()
    {
        if(visit.Temple.Door=="burrow"){
            // Stolen furniture and oversized crown give this room family a readable identity.
            for(int i=0;i<6;i++){Box(205+i*12,74,9,8,i%2==0?"76533e":"513c39");Box(207+i*12,68,5,7,"b89757");}
            if(visit.Chamber.Name.Contains("Throne")){Oval(224,84,31,20,"95654a");Box(225,51,30,12,"d5af45");}
        }else if(visit.Temple.Door=="thorncourt"){
            for(int i=0;i<8;i++){Oval(90+i*39,74+(i%2)*118,22,17,"342748");Oval(90+i*39,74+(i%2)*118,7,6,"a4e78a");}
            Box(32,226,416,3,"4a8854");
        }else if(visit.Temple.Door=="crucible"){
            for(int i=0;i<7;i++){Box(60+i*52,204,38,16,"3b3b46");Box(63+i*52,206,32,4,"db7a35");}
            Box(188,84,104,8,"c96a32");Box(203,92,74,28,"64534d");
        }else if(visit.Temple.Door=="blackwake"){
            Box(75,185,330,8,"513d37");Box(96,164,9,35,"93724b");Box(357,164,9,35,"93724b");
            for(int i=0;i<4;i++)Box(110+i*55,94,12,10,"a8c6cf");
        }else if(visit.Temple.Door=="khepra"){
            Box(142,62,196,8,"d2a55a");for(int i=0;i<6;i++)Oval(155+i*31,78,14,11,"bc8b35");
        }else if(visit.Temple.Door=="crystalabyss"){
            for(int i=0;i<8;i++){Box(72+i*42,62+(i%3)*43,11,45,"65d3db");Box(75+i*42,67+(i%3)*43,4,34,"e5ffff");}
        }else if(visit.Temple.Door=="armory"){
            for(int i=0;i<6;i++){Box(72+i*58,73,20,82,"514c55");Box(77+i*58,83,10,63,"c9b777");}
        }
    }
    partial void DrawSecretEntry()
    {
        if(visit.Map==Visit.Place.Green){
            // Waterfall and cave remain visible as a landmark; the interaction clue appears only once armed.
            Box(455,449,154,8,"625745");Box(475,417,8,34,"3f795d");Box(500,413,8,38,"56826a");
            for(int i=0;i<7;i++)Box(477+i*17,421+(i%2)*8,7,27,"86d8d2");
            Box(525,426,34,20,"171d28");
        }
        if(visit.Map==Visit.Place.Country && visit.Progress.Area=="deepwood"){
            Box(357,211,31,44,"524c47");Box(362,218,21,30,"211f28");Box(357,211,31,5,"9f9b8e");
        }
        if(visit.Map==Visit.Place.Country && visit.Progress.Area=="shoals"){
            Box(330,205,68,30,"594638");Box(344,182,7,28,"8b704e");Box(387,183,6,24,"8b704e");
        }
    }
}
