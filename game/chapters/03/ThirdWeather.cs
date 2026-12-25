using System;

public partial class Room
{
    static readonly (int,int)[] QuarterLights={(262,126),(511,86),(311,413),(577,412)};
    void ThirdWeather(string area)
    {
        area=ThirdLandscape.Region(area);
        var taken=visit.Progress.Taken;
        bool tide=taken.Contains("undertow:Relic of the Tides");
        bool spring=taken.Contains("tomb:Relic of Memory");
        bool thaw=taken.Contains("glacier:Relic of Winter");
        float time=visit.Time;
        if(area is "salthaven" or "graveyard" or "quarter" or "shoals" or "undertow" or "saltroad"){
            var open=((FracturedLands)section).Glints;
            for(int i=0;i<open.Length;i+=3){
                var p=open[i];
                // A glint slides along with the swell while it lives.
                float turn=time*1.6f+i*.7f;
                int w=(int)(8*MathF.Sin(turn));
                if(w>0)Box(p.X-cx+(int)(5*(turn%MathF.Tau)/MathF.PI),p.Y-cy,w,1,w>6?"a5e2d3":tide?"64b4ae":"3f8492");
            }
            if(area=="shoals"){
                int x=531-cx,y=250-cy;
                bool burning=visit.Progress.Lighthouse;
                // Whitewashed bands around a round tower. The right side turns away from the light.
                string[] pale="f6e6bf dcc59c b0977d 77666a".Split(' '),red="e0745a b9493f 8b3440 5c2839".Split(' ');
                for(int j=0;j<72;j++){
                    int half=10+j/10;
                    var hue=j/15%2==0?pale:red;
                    Box(x-half-1,y-70+j,half*2+3,1,"2b2033");
                    Box(x-half,y-70+j,half*2+1,1,hue[1]);
                    Box(x-half+1,y-70+j,half/2,1,hue[0]);
                    Box(x+half/4,y-70+j,half-half/4+1,1,hue[2]);
                    Box(x+half*3/4,y-70+j,half-half*3/4+1,1,hue[3]);
                    if(j%15==14)Box(x-half,y-70+j,half*2+1,1,"6b3a40");
                }
                Box(x-3,y-14,8,16,"2b2033");Box(x-2,y-12,6,14,"8a4e3c");Box(x-2,y-12,2,14,"c98352");
                foreach(int j in new[]{-54,-34}){Box(x-3,y+j,5,8,"2b2033");Box(x-2,y+j+1,3,6,burning?"ffc864":"4c6474");}
                Oval(x,y+2,18,3,"3d4957");Box(x-17,y+1,30,1,"8fa3a4");
                Box(x-16,y-73,33,5,"2b2033");Box(x-15,y-73,30,2,"f0bc71");Box(x-15,y-71,30,2,"8a4e3c");
                Box(x-9,y-89,19,16,"2b2033");Box(x-8,y-88,17,14,burning?"ffd36c":"48606e");
                Box(x-7,y-88,5,13,burning?"fff3b4":"86a3a6");
                foreach(int j in new[]{-8,-1,6,9})Box(x+j,y-89,1,16,"2b2033");
                for(int j=0;j<16;j++){
                    Box(x-j*3/4-1,y-105+j,j*3/2+3,1,"2b2033");
                    Box(x-j*3/4,y-105+j,j*3/4+1,1,"d8664e");Box(x+1,y-105+j,j*3/4,1,"8b3440");
                }
                Box(x-1,y-110,3,6,"f0bc71");
                if(burning){
                    frame.Glow(x,y-80,54,40,Canvas.Ink("ffc864"),.55f);
                    // One slow lamp sweeps the bay in stepped light.
                    double turn=Math.Sin(time*.9);
                    for(int side=-1;side<=1;side+=2)for(int k=14;k<150;k+=2){
                        int a=x+(int)(side*k*turn),b=y-81-(int)(k*.18),r=1+k/14;
                        for(int v=-r;v<=r;v++)if((a+v&1)==0)frame.Tint(a,b+v,Canvas.Ink("ffe9a6"),.26f*(1-k/160f));
                    }
                    Oval(x,y-81,4,4,"fffbd6");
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
            // The king kneels to share his flask with a child.
            Oval(x,y+4,31,8,"6e3c36");Oval(x,y+3,30,7,"dba066");Oval(x,y+4,26,5,spring?"2b7f91":"9a5d44");
            if(spring){Oval(x-2,y+3,21,3,"4fb3b4");Box(x-14,y+2,11,1,"b9f0e2");}
            Box(x-17,y-13,35,16,"6e3c36");Box(x-16,y-12,33,14,"b8764c");Box(x-16,y-12,22,13,"d9a064");
            Box(x-18,y-15,37,4,"6e3c36");Box(x-17,y-15,34,2,"ffd495");
            for(int i=-1;i<=1;i++)Box(x+i*11-2,y-8,5,6,"8f5240");
            for(int j=0;j<30;j++){
                int half=6+j/4;
                Box(x-4-half,y-44+j,half*2+1,1,"5a3437");
                Box(x-3-half,y-44+j,half*2-1,1,j%8==6?"a87452":"cfa06e");
                Box(x-3-half,y-44+j,half*2/3,1,"f3d49c");Box(x-4+half/2,y-44+j,half/2,1,"94614b");
            }
            Oval(x-4,y-51,8,9,"5a3437");Oval(x-4,y-51,7,8,"cfa06e");Oval(x-6,y-53,4,5,"f3d49c");
            Box(x-11,y-59,15,3,"e0b25e");Box(x-11,y-61,2,3,"ffe08f");Box(x-5,y-62,3,4,"ffe08f");Box(x+1,y-61,2,3,"c08b45");
            Box(x-4,y-51,2,2,"5a3437");Box(x+1,y-51,2,2,"5a3437");Box(x-3,y-47,4,1,"8f5a48");
            Stroke(x-1,y-39,x+11,y-31,6,"5a3437");Stroke(x-1,y-40,x+11,y-32,4,"e6bd84");
            Oval(x+14,y-31,4,4,"5a3437");Oval(x+13,y-32,3,3,"e0b25e");
            Box(x+9,y-22,10,9,"5a3437");Box(x+10,y-22,8,8,"b98558");Box(x+10,y-22,3,8,"e6bd84");
            Oval(x+14,y-25,4,4,"5a3437");Oval(x+14,y-25,3,3,"cfa06e");Box(x+12,y-27,3,2,"f3d49c");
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
