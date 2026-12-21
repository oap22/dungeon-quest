using System;

public partial class Room
{
    partial void DrawPassage()
    {
        var area=visit.Progress.Area;
        if(visit.Current.Chapter!=3)return;
        ThirdWeather(area);
        int t=(int)(visit.Time*50);
        if(area=="quarter" && !visit.Progress.Taken.Contains("undertow:Relic of the Tides")){
            foreach(int top in new[]{96,350}){
                int x=363-cx,y=top-cy;
                Box(x,y,95,69,"236279");
                for(int i=0;i<47;i++){
                    int a=x+(i*71+(top==96?-t:t)%81+81)%81,b=y+i*17%68;
                    Box(a,b,13,1,i%5==0?"afe6d6":"478a9c");Box(a+5,b+1,6,1,"194b68");
                }
            }
        }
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
        if(area=="frostpass"){
            foreach(int y in Visit.Shelters){
                int x=351-cx,b=y-cy;
                Box(x-13,b-27,22,50,"223448");
                Box(x-9,b-27,16,43,"606f80");
                for(int i=0;i<4;i++)Box(x-12,b-26+i*12,21,3,"e7fcff");
                for(int j=0;j<4;j++){
                    int a=b-23+j*12;
                    Box(x-10,a,4,8,"8ca3b2");Box(x+3,a,4,8,"3f4e64");
                    Box(x-6+j%2*6,a,1,8,"37445c");
                    Box(x-9,a+1,8,1,"a7c2cd");
                }
                Box(x-3,b-38,4,23,"452a36");Box(x+1,b-37,8+(int)(visit.Gale*12),6,"ad4941");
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
        if(visit.RoadFight is Patrol patrol)DrawPatrol(patrol);
    }
}
