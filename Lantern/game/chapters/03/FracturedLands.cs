using Godot;
using System;

public partial class FracturedLands : BeyondTheRiver
{
    internal override Image Terrain(Visit visit,Image tree,Image meadow)
    {
        string area=visit.Progress.Area;
        if(area=="junction")return base.Terrain(visit,tree,meadow);
        bool sea=area is "saltroad" or "shoals" or "salthaven" or "undertow" or "blackwake";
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
        if(place.Settlement){
            image.BlitRect(meadow,new(108,105,167,174),new(106,42));
            image.BlitRect(meadow,new(490,104,136,179),new(548,38));
        }
        return image;
    }
}
