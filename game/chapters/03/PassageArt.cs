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
        ThirdWeather(area);
        int t=(int)(visit.Time*50);
        if(area=="quarter" && !visit.Progress.Taken.Contains("undertow:Relic of the Tides")){
            var deep=Canvas.Ink("1d5872");
            foreach(int top in new[]{96,350}){
                // The tide runs over the boards. Its edge moves, the slowed rows stay the same.
                int drift=top==96?-t:t;
                for(int j=-3;j<72;j++){
                    int y=top+j-cy;
                    int left=(int)(3*Math.Sin(j*.21+visit.Time*1.7)+2*Math.Sin(j*.53)),right=(int)(3*Math.Sin(j*.24+2+visit.Time*1.5));
                    float depth=j is <1 or >67?.38f:.76f;
                    for(int x=359-left;x<462+right;x++)if(x-cx>=View.Left && x-cx<View.Right && (depth>.5f || (x+j)%2==0))frame.Tint(x-cx,y,deep,depth);
                    Box(359-left-cx,y,3,1,"78c3bd");Box(460+right-cx,y,2,1,"4e9da3");
                }
                for(int i=0;i<47;i++){
                    int a=363-cx+((i*71+drift)%81+81)%81,b=top-cy+i*17%68;
                    Box(a,b,i%3==0?13:7,1,i%5==0?"afe6d6":"478a9c");Box(a+5,b+1,6,1,"194b68");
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
