using System;

public partial class Room
{
    static readonly (int,int)[] QuarterLights={(262,126),(511,86),(311,413),(577,412)};
    void ThirdWeather(string area)
    {
        var taken=visit.Progress.Taken;
        bool tide=taken.Contains("undertow:Relic of the Tides");
        bool spring=taken.Contains("tomb:Relic of Memory");
        bool thaw=taken.Contains("glacier:Relic of Winter");
        float time=visit.Time;
        if(area is "salthaven" or "graveyard" or "quarter" or "shoals" or "undertow" or "saltroad"){
            for(int i=0;i<96;i++){
                int a=17+i*43%780,b=23+i*97%471;
                if(a>337 && a<474 || b>184 && b<360 || a>255 && a<565 && b<183 && area!="saltroad")continue;
                int w=(int)(7*Math.Sin(time*2+i));
                if(w>0)Box(a-cx,b-cy,w,1,tide?"80d6c6":"5395a0");
            }
            if(area=="shoals"){
                int x=531-cx,y=250-cy;
                for(int j=0;j<5;j++){
                    int a=x-11-j;
                    Box(a,y-69+j*15,23+2*j,2,"623940");
                    Box(a+5,y-66+j*15,2,10,"e2ad7a");
                }
                Box(x-19,y-72,39,4,"302034");Box(x-17,y-72,35,1,"f4bb76");
                for(int i=-1;i<=1;i++)Box(x+i*10,y-88,2,17,"33263a");
                if(visit.Progress.Lighthouse){
                    int ray=(int)(Math.Sin(time*2)*65);
                    Stroke(x,y-81,x+ray,y-86,1,"f5d08d");
                    Oval(x,y-81,5,5,"fffaaf");
                }
            }
            if(area=="quarter" && tide){
                // The tide line stays on the exposed decking after drainage.
                for(int i=0;i<36;i++){
                    int a=364+i*47%78,b=(i%2==0?104:357)+i*13%55;
                    Box(a-cx,b-cy,9,1,"465057");Box(a+2-cx,b+1-cy,5,1,"769084");
                }
                foreach(var (window,top) in QuarterLights){
                    int a=window-cx,b=top-cy;
                    for(int j=-1;j<=1;j++)for(int k=0;k<2;k++)
                        Box(a+j*5-2,b+1+k*9,4,6,k==0?"ffd775":"da863f");
                }
            }
            if(area=="salthaven" && tide){
                for(int i=0;i<6;i++){
                    int x=484+i*12-cx,y=125-cy;
                    Stroke(x,y,x+3,y+6+i%3,3,"96c9ba");Box(x-1,y-1,2,2,"faf2be");
                }
            }
        }
        if(area=="sunhaven"){
            int x=526-cx,y=245-cy;
            Box(x-18,y-14,36,4,"87523b");Box(x-18,y-14,36,1,"ffd183");
            for(int i=-1;i<=1;i++)Box(x+i*12-1,y-9,3,7,"915331");
            Stroke(x-8,y-42,x+3,y-23,3,"895442");Box(x-8,y-52,14,2,"805343");
            if(spring){
                for(int i=0;i<4;i++){
                    int j=(int)(time*34+i*6)%24;
                    Box(x+11+j/3,y-20+j,2,3,"c1fff0");
                }
                for(int i=0;i<10;i++){
                    int a=549+i*7-cx,b=178+i%3*3-cy;
                    Stroke(a,b,a-5,b+8,3,"27544c");Box(a-3,b+3,3,3,"83b457");
                }
            }
        }
        if(area=="greyhold" && thaw){
            int x=225-cx,y=16-cy;
            for(int i=0;i<5;i++){
                int h=(int)(time*9+i*6)%30;
                Oval(x+h/2,y-h,3+h/5,3+h/6,"91a3bb");
            }
            for(int j=0;j<3;j++){
                int h=(int)(time*37+j*9)%27;
                Box(520+j*30-cx,134+h-cy,1,3,"efffff");
            }
        }
    }
}
