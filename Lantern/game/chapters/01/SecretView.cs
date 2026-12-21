using Godot;
using System;

public partial class Room
{
    partial void SecretDetails()
    {
        if(visit.Challenge is not SecretTrial)return;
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
        string hue=visit.Temple.Door switch{"burrow"=>"a4644b","thorncourt"=>"ad4567","blackwake"=>"2e8876",
            "crucible"=>"d76430","armory"=>"7b88a9","khepra"=>"9369a2",_=>"4798ba"};
        if(visit.Challenge is SecretTrial {Mechanism:true} mechanism){
            int x=(int)mechanism.Station.X,y=(int)mechanism.Station.Y;
            Oval(x,y,17,6,"221831");
            Box(x-10,y-18,20,19,"382935");Box(x-8,y-16,16,15,hue);
            Box(x-12,y-20,24,5,"d19651");Box(x-9,y-19,18,2,"f9db89");
            Ring(new(x,y-10),5,"f9db89");
            Oval(x,y-24,6,4+(int)(Math.Sin(visit.Time*4)*2),"fff3aa");
        }
        foreach(var foe in visit.Hero.Fight.Foes){
            if(foe.Life<=0)continue;
            int x=(int)foe.Enemy.X,y=(int)foe.Enemy.Y;
            if(foe.Attack is >0 and <.9f)Ring(foe.Enemy,75,"ff9654");
            Sentinel(x,y,hue,foe.Flash>0,visit.Chamber.Gear!="",foe.Attack<.5f);
            if(visit.Temple.Door=="burrow"){
                Oval(x-10,y-38,5,6,"784a43");Oval(x+10,y-38,5,6,"784a43");
                Oval(x,y-27,5,3,"d89480");Box(x-2,y-28,4,2,"221921");
                Stroke(x-6,y-3,x-24,y-8,2,"c48272");
            }
        }
    }
    partial void DrawSecretEntry()
    {
        if(visit.Gear.Item(22)=="adventurer"){
            int x=(int)Math.Round(visit.Feet.X-visit.Camera.X);
            int y=(int)Math.Round(visit.Feet.Y-visit.Camera.Y);
            Box(x-5,y-28,10,13,"17395d");
            for(int i=0;i<7;i++)Box(x-3+i%4*2,y-26+i/4*4,1,1,"f2c967");
        }
        if(visit.Map==Visit.Place.Green){
            int u=530-cx,v=535-cy;
            // A stone lip and broken foam tie the outfall into the riverbank.
            for(int i=-5;i<=5;i++){
                int x=u+i*7,y=v+26+i*i/3;
                Oval(x,y,9,6,"353639");Oval(x,y-2,8,4,"66674d");
                Oval(x-2,y-4,5,2,"80814c");
            }
            for(int i=-6;i<=6;i++){
                int x=u+i*4,y=v+25+i*i/6;
                Box(x,y,4,17-i*i/3,i%2==0?"467779":"538687");
                Box(x,y+(int)(clock*17+i*i)%6,2,4,"81b4ae");
                Oval(x,v+42-i*i/7,5,2,"579495");
                Box(x-1,v+40-i*i/7+(int)(Math.Sin(clock*4+i)*2),4,1,"b4dfe0");
            }
            int a=704-cx,b=285-cy;
            Oval(a,b,21,9,"62534b");Box(a-20,b-12,40,12,"928776");
            Oval(a,b-13,21,10,"bbad96");Oval(a,b-13,15,6,visit.AldrenFallen?"56c9c5":"262237");
            for(int j=-1;j<=1;j+=2)Box(a+j*18-2,b-38,5,26,"71482f");
            Box(a-22,b-38,44,5,"633a27");Box(a,b-35,1,21,"d8b382");
        }
        if(visit.Map==Visit.Place.Country && visit.Progress.Area is "deepwood" or "graveyard" or "mines" or "glassdunes" or "glacier" or "hollow"){
            int x=410-cx,y=203-cy;
            Oval(x,y,29,8,"2a2633");
            for(int j=-4;j<=4;j++){
                int h=36-j*j;
                Box(x+j*6-3,y-h,6,h,Math.Abs(j)>2?"625860":"242132");
                Box(x+j*6-3,y-h,6,6,"998575");
            }
            Diamond(x,y-30,"f7c26d");
        }
    }
}
