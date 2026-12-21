using Godot;
using System;

public partial class FracturedLands : BeyondTheRiver
{
    internal override Image Terrain(Visit visit,Image tree,Image meadow)
    {
        string area=visit.Progress.Area;
        if(area=="junction")return base.Terrain(visit,tree,meadow);
        bool sea=area is "saltroad" or "shoals" or "quarter" or "graveyard" or "salthaven" or "undertow" or "blackwake";
        bool sand=area is "caravan" or "glassdunes" or "sunhaven" or "tomb" or "khepra";
        var place=visit.Current;
        var image=Image.CreateEmpty(820,520,false,Image.Format.Rgba8);
        int seed=17;
        foreach(char c in area)seed=unchecked(seed*31+c);
        var rng=new Random(seed);
        var bounds=new Rect2I(0,0,820,520);
        void Bar(int x,int y,int w,int h,string color){
            var r=new Rect2I(x,y,w,h).Intersection(bounds);
            if(r.HasArea())image.FillRect(r,new Color(color));
        }
        string dark=sea?"174256":sand?"a75537":"466681";
        string mid=sea?"28677b":sand?"c17540":"6385a3";
        string light=sea?"62b1b2":sand?"efae64":"a3cad8";
        string route=sea?"c49866":sand?"efbc72":"c6dfe1";
        image.Fill(new Color(dark));
        for(int i=0;i<370;i++){
            int x=rng.Next(-70,820),y=rng.Next(-40,520),w=rng.Next(24,94);
            for(int j=0;j<w/2;j++){
                int rise=(int)(Math.Sin(j*6.28/w)*w*.27);
                Bar(x+j,y-rise,w-j*2,sea?3:rise+2,mid);
                if(j%4==0)Bar(x+j,y-rise,5,1,light);
            }
        }
        for(int y=0;y<520;y++){
            int start=-1;
            for(int x=0;x<=820;x++){
                if(x<820 && place.Open(new(x,y))){if(start<0)start=x;continue;}
                if(start<0)continue;
                int len=x-start;
                Bar(start-4,y,len+8,1,light);
                Bar(start-2,y,len+4,1,sea?"71534b":sand?"8d513b":"38546b");
                Bar(start,y,len,1,route);
                for(int n=0;n<len/12;n++)Bar(start+rng.Next(len),y,3,1,sea?"b58959":sand?"dba05e":"aac8d2");
                start=-1;
            }
        }
        for(int y=36;y<550;y+=43)for(int x=12;x<845;x+=54){
            int a=x+rng.Next(20),b=y+rng.Next(20);
            if(place.Open(new(a,b)) || place.Open(new(a,b-55)) || place.Open(new(a+24,b)) || place.Open(new(a-24,b)))continue;
            if(sea && rng.Next(4)!=0){Bar(a,b,13,1,"89d6c9");Bar(a+6,b+2,12,1,light);continue;}
            int height=sea?rng.Next(8,28):rng.Next(18,61);
            for(int j=0;j<height;j++){
                int w=2+j*18/height;
                Bar(a-w,b-height+j,w*2,1,sea?"193c4a":sand?"693841":"294663");
                Bar(a-w+1,b-height+j,w,1,sea?"598284":sand?"ac5e39":j<height/3?"eefbff":"799eb7");
                if(j%9==0)Bar(a-w,b-height+j,w,1,light);
            }
            if(sea)Bar(a-19,b,38,2,"b5eee1");
        }
        if(area=="whitewood"){
            for(int y=31;y<570;y+=34)for(int x=15;x<820;x+=37){
                int a=x+rng.Next(13),b=y+rng.Next(10);
                if(a>250 && a<570 || b>211 && b<375)continue;
                Bar(a-3,b-26,6,26,"322937");
                for(int k=0;k<3;k++)for(int j=0;j<25;j++){
                    int w=j*(5-k)/6,h=b-36-k*14+j;
                    Bar(a-w,h,2*w+1,1,"122e41");
                    Bar(a-w,h,w+2,1,j<17?"b1d6e5":"427181");
                    if(j<10)Bar(a-w,h,2*w+1,1,"eafbff");
                }
            }
        }
        if(area=="graveyard" || area=="quarter"){
            foreach(var (a,b) in new[]{(260,163),(570,152),(255,426),(563,421)}){
                if(area=="quarter"){
                    Bar(a-47,b-28,94,28,"563847");
                    for(int j=-1;j<=1;j++){
                        Bar(a+j*28-8,b-22,16,19,"261f35");
                        Bar(a+j*28-6,b-21,5,14,"ac774d");
                    }
                    for(int j=0;j<39;j++){
                        Bar(a-13-j,b-67+j,26+j*2,1,j%5<2?"652f39":"b05341");
                        Bar(a-13-j,b-67+j,18+j,1,j%5<2?"9f4533":"ce7651");
                    }
                }else{
                    for(int j=0;j<92;j++){
                        int x=a+j/6;
                        Bar(x,b-20-j,6,1,"402637");
                        Bar(x+1,b-20-j,2,1,"ad6f42");
                        if(j>36 && j<80 && j%13>1)Bar(x+6,b-20-j,10+(80-j)/2,1,"dcc08d");
                    }
                    for(int j=0;j<26;j++){
                        Bar(a-51+j,b-26+j,102-2*j,1,j%6==0?"251e2e":"794038");
                        Bar(a-48+j,b-25+j,32-j,1,j%6==0?"432532":"a35f3b");
                    }
                    for(int j=-2;j<=2;j++)Bar(a+14*j,b-20,6,6,"231d30");
                }
                for(int j=0;j<18;j++)Bar(a-56+rng.Next(96),b+rng.Next(6),15,1,j%2==0?"80dcdb":"23506c");
            }
        }
        if(area=="tower"){
            Bar(478,106,79,76,"27374c");
            for(int j=0;j<9;j++)for(int k=0;k<4;k++)
                Bar(479+k*19+j%2*4,107+j*8,18,7,k>1?"48617b":"7895a8");
            for(int j=0;j<5;j++){
                Bar(474+j*19,91,13,18,"344660");
                Bar(474+j*19,89,14,5,"d8fbff");
            }
            Bar(505,145,22,37,"192335");
            Bar(508,146,16,35,"684337");
            for(int j=0;j<3;j++)Bar(490+23*j,117,6,16,"172439");
        }
        if(area=="caverns"){
            for(int i=0;i<135;i++){
                int x=rng.Next(820),y=rng.Next(520),height=rng.Next(16,82);
                if(x>259 && x<561 || y>213 && y<390)continue;
                for(int j=0;j<height;j++){
                    int w=2+j/6;
                    Bar(x-w,y-height+j,w*2,1,"284b80");
                    Bar(x-w,y-height+j,w,1,"5dbed4");
                    Bar(x-w,y-height+j,2,1,"dcffff");
                }
            }
        }
        if(place.Settlement){
            image.BlitRect(meadow,new(108,105,167,174),new(106,42));
            image.BlitRect(meadow,new(490,104,136,179),new(548,38));
        }
        return image;
    }
}
