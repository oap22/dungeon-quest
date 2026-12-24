using System;

public partial class Room
{
    partial void DrawPassage()
    {
        var area=visit.Progress.Area;
        if(visit.Current.Chapter!=3){
            if(visit.RoadFight is {} street)DrawHorde(street.Horde,Sorted);
            return;
        }
        DarkIce();
        ThirdWeather(area);
        int t=(int)(visit.Time*50);
        CoastLife(area);
        ExpanseLife(area);
        if(area=="watch"){
            for(int i=0;i<Visit.ThinSpots.Length;i++){
                var p=Visit.ThinSpots[i];
                int x=(int)p.X-cx,y=(int)p.Y-cy;
                bool weak=visit.WeakIce==i;
                Oval(x,y+1,20,19,"436888");Oval(x-1,y,19,18,"b7e3ec");
                Oval(x,y,19,18,weak?"5196ae":"92bccb");
                for(int j=0;j<7;j++){
                    int a=(int)(17*Math.Sin(j*.9)),b=(int)(17*Math.Cos(j*.9));
                    int u=x+a/2+3,v=y+b/2-2;
                    Stroke(x,y,u,v,1,"385675");Stroke(u,v,x+a,y+b,1,"385675");
                    Stroke(u+1,v,x+a+1,y+b,1,"eefcff");
                }
                if(weak)Oval(x,y,1+(int)(visit.Fracture*24),1+(int)(visit.Fracture*17),"163352");
            }
        }
        OverIce();
        if(area=="frostpass"){
            foreach(int y in Visit.Shelters){
                int x=341-cx,b=y-cy;
                Box(x,b-50,4,24,"452a36");Box(x+1,b-49,1,22,"a0664f");
                for(int k=0;k<8+(int)(visit.Gale*12);k++){
                    int v=b-48+(int)(Math.Sin(k*.5-visit.Time*9)*1.6f);
                    Box(x+3+k,v,1,7-k/5,"8b3340");Box(x+3+k,v,1,4,k%7<3?"d8604f":"b84a45");
                }
            }
            for(int i=0;i<visit.Gale*65;i++){
                int y=i*79%520;
                if(!Array.Exists(Visit.Shelters,b=>Math.Abs(y-b)<21))
                    Box(260+(i*43+t*3)%280-cx,y-cy,18,1,"f5ffff");
            }
        }
        if(visit.HasPrints){
            int side=3;
            foreach(var p in visit.Prints){
                Box((int)p.X-cx+side,(int)p.Y-cy,3,4,"839db5");
                side=-side;
            }
        }
        if(visit.RoadFight is {} road)DrawHorde(road.Horde,Sorted);
    }
}
