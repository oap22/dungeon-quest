using Godot;
using System;

public partial class BeyondTheRiver : CountryLayer
{
    internal override Image Terrain(Visit visit,Image tree,Image meadow)
    {
        var place=visit.Current;
        bool peaks=visit.Progress.Area is "pass" or "ironhaven" or "mines";
        bool forest=visit.Progress.Area!="crossroads" && !peaks;
        var image=Image.CreateEmpty(820,520,false,Image.Format.Rgba8);
        int seed=0;
        foreach(char c in place.Name)seed=unchecked(seed*31+c);
        var random=new Random(seed);
        var bounds=new Rect2I(0,0,820,520);
        void Fill(int x,int y,int w,int h,string color){
            var rect=new Rect2I(x,y,w,h).Intersection(bounds);
            if(rect.HasArea())image.FillRect(rect,new Color(color));
        }
        for(int y=0;y<520;y+=70)for(int x=0;x<820;x+=84)
            image.BlitRect(meadow,new(642+random.Next(60),184+random.Next(55),84,70),new(x,y));
        Color tint=new(peaks?"443a42":forest?"154a4a":"35413d");
        float fade=peaks?.84f:forest?.58f:.22f;
        for(int y=0;y<520;y++)for(int x=0;x<820;x++)
            image.SetPixel(x,y,image.GetPixel(x,y).Lerp(tint,fade));
        for(int y=0;y<520;y++){
            int begin=-1;
            for(int x=0;x<=820;x++){
                bool path=place.Open(new(x,y));
                if(path && begin<0)begin=x;
                if(path || begin<0)continue;
                int length=x-begin;
                Fill(begin-3,y,length+6,1,peaks?"332e39":"50673e");
                Fill(begin,y,length,1,peaks?"7b5f55":forest?"87744d":"b08c58");
                for(int j=0;j<length/6;j++)
                    Fill(begin+random.Next(length),y,random.Next(1,5),1,
                        peaks?j%2==0?"826c5c":"675253":forest?j%2==0?"79633e":"928157":j%2==0?"9c7846":"bb9c69");
                begin=-1;
            }
        }
        for(int y=27;y<586;y+=28)for(int x=12;x<858;x+=38){
            int a=x+random.Next(21)-10,b=y+random.Next(13);
            if(place.Open(new(a,b)) || place.Open(new(a,b-45)) ||
               place.Open(new(a-21,b)) || place.Open(new(a+21,b)))continue;
            if(peaks){
                int h=random.Next(18,62);
                for(int j=0;j<h;j++){
                    int span=9+j*18/h;
                    Fill(a-span,b-h+j,2*span,1,"2a2832");
                    Fill(a-span+1,b-h+j,span,1,j<5?"96847b":"655458");
                    Fill(a,b-h+j,span-2,1,j<5?"796767":"433a45");
                    if(j%13==0)Fill(a-6,b-h+j,12,1,"392d34");
                }
            }else{
                image.BlendRect(tree,new(0,0,64,80),new(a-32,b-76));
                if(forest)for(int j=0;j<3;j++){
                    int fx=a+j*6;
                    Fill(fx,b-4,2,6,"89ab8e");
                    Fill(fx-2,b-6,6,3,"2e8b87");
                    Fill(fx-1,b-7,4,2,"75f8cf");
                }
            }
        }
        if(place.Settlement){
            image.BlitRect(meadow,new(108,105,167,174),new(106,42));
            image.BlitRect(meadow,new(490,104,136,179),new(548,38));
            image.BlitRect(meadow,new(497,368,85,77),new(253,343));
        }
        if(visit.Progress.Area=="crossroads"){
            for(int y=435;y<520;y++){
                Fill(0,y,820,1,"2c515c");
                for(int j=0;j<47;j++)Fill(random.Next(820),y,random.Next(3,15),1,"426b70");
                Fill(355,y,110,1,"351e20");
                Fill(362,y,96,1,y%10==0?"51302b":y%10==1?"bb8b59":"95603b");
                if(y%17==0)for(int x=350;x<470;x+=110)Fill(x,y-5,10,14,"643e2c");
            }
        }
        return image;
    }
}
