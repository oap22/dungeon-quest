using Godot;
using System;

public partial class FracturedLands : BeyondTheRiver
{
    internal override Image Terrain(Visit visit,Image tree,Image meadow)
        => new ThirdLandscape(visit.Progress.Area).Paint(visit.Current);
}

// Static pixels are baked on district entry. The district owns the entire walk mask.
internal sealed partial class ThirdLandscape
{
    Image canvas=Image.CreateEmpty(820,520,false,Image.Format.Rgba8);
    readonly Rect2I bounds=new(0,0,820,520);
    readonly Random rng;
    readonly string area;
    readonly bool sea,sand,cross;
    const string Ink="201e30", Oak="603837", Honey="cd8852", Brass="f0bc71", Snow="d5ecf3";
    internal ThirdLandscape(string area)
    {
        this.area=area;
        sea=area is "saltroad" or "shoals" or "quarter" or "graveyard" or "salthaven" or "undertow" or "blackwake";
        sand=area is "caravan" or "glassdunes" or "sunhaven" or "tomb" or "khepra";
        cross=area=="junction";
        int seed=17;
        foreach(char c in area)seed=unchecked(seed*31+c);
        rng=new(seed);
    }
    readonly System.Collections.Generic.Dictionary<string,Color> colors=new();
    void B(int x,int y,int w,int h,string color)
    {
        var r=new Rect2I(x,y,w,h).Intersection(bounds);
        if(!r.HasArea())return;
        if(!colors.TryGetValue(color,out var tint))colors[color]=tint=new Color(color);
        canvas.FillRect(r,tint);
    }
    void E(int x,int y,int w,int h,string color)
    {
        for(int i=-h;i<=h;i++){
            int r=(int)(w*Math.Sqrt(1-i*i/(double)(h*h)));
            B(x-r,y+i,2*r+1,1,color);
        }
    }
    void L(int x,int y,int u,int v,string color,int n=1)
    {
        int len=Math.Max(1,Math.Max(Math.Abs(u-x),Math.Abs(v-y)));
        for(int i=0;i<=len;i++)B(x+(u-x)*i/len,y+(v-y)*i/len,n,n,color);
    }
    void Blocks(int x,int y,int w,int h,int row,string joint,string body,string alt,string rim)
    {
        B(x,y,w,h,joint);
        for(int j=0;j<h;j+=row){
            for(int i=0;i<w;){
                int width=Math.Min(w-i,rng.Next(row,3*row)),height=Math.Min(row,h-j);
                int a=x+i,b=y+j;
                B(a+1,b,width-1,height-1,rng.Next(3)==0?alt:body);
                B(a+2,b,width-3,1,rim);
                B(a+2,b+2,rng.Next(1,width+1)/2,1,alt);
                if(width>7 && height>4){
                    B(a+width-4,b+height-2,3,1,joint);
                    B(a+3,b+3,1,1,rim);
                }
                i+=width;
            }
        }
    }
    internal Image Paint(Visit.District land)
    {
        canvas.Fill(new Color(sea?"12334b":sand?"9a4d39":cross?"223d43":"314967"));
        for(int i=0;i<950;i++){
            int x=rng.Next(-70,820),y=rng.Next(540),w=rng.Next(18,84);
            if(sea){
                E(x,y,w,5,i%2==0?"17435a":"1b5061");
                B(x,y-4,w/2,1,"246579");B(x+8,y-6,w/5,1,"428897");
            }else if(cross){
                E(x,y,w/2,17,i%2==0?"345449":"2c4946");
                for(int j=0;j<8;j++)B(x+rng.Next(20),y+rng.Next(12),3,2,"52704f");
            }else{
                int h=rng.Next(6,19);
                E(x,y,w,h,sand?"a3593f":"415b78");
                E(x-6,y-4,w,h,sand?"b86843":"486585");
                B(x-w/2,y-h-3,w/2,1,sand?"ce8151":"6484a1");
                for(int j=0;j<7;j++)B(x+rng.Next(w),y+rng.Next(h),rng.Next(1,6),1,sand?"c4774c":"567899");
            }
        }
        for(int y=24;y<580;y+=51)for(int x=0;x<850;x+=67){
            int a=x+rng.Next(26),b=y+rng.Next(21);
            if(a>316 && a<502 || b>202 && b<397 || a>230 && a<590 && (b>163 && b<427))continue;
            if(area=="whitewood" || cross || area=="frostroad" && rng.Next(3)>0)Fir(a,b,cross);
            else if(area=="caverns" || area=="glassdunes" && rng.Next(3)==0)Shard(a,b);
            else if(!sea || area=="saltroad" || rng.Next(6)==0)Bluff(a,b);
        }
        if(area=="whitewood" || area=="frostroad"){
            for(int i=0;i<4;i++){
                int x=i<2?298:484,y=i%2==0?176:439;
                for(int j=0;j<(area=="whitewood"?5:2);j++)Fir(x+rng.Next(49),y-rng.Next(36),false);
            }
        }
        if(area=="saltroad" || area=="glassdunes" || area=="caverns"){
            for(int s=-1;s<=1;s+=2)for(int i=0;i<4;i++){
                int x=410+s*(79+i*31);
                if(sea)Bluff(x,170+rng.Next(12));
                else if(i%2==0)Shard(x,177-rng.Next(25));
            }
        }
        Road(land);
        if(land.Settlement){
            // Continuous foundations meet the two jogs in the street.
            foreach(int x in new[]{197,541}){
                if(sea){
                    Pier(x,199,82);
                    for(int y=166;y<197;y+=7)Beam(x,y,83,7);
                }else if(sand)Plaster(x,167,83,43);
                else Stone(x,174,83,39);
            }
        }
        Landmarks();
        return canvas;
    }
    void Road(Visit.District land)
    {
        bool quay=area is "salthaven" or "quarter" or "graveyard";
        bool ice=area is "watch" or "caverns";
        var background=canvas;
        using var path=canvas=Image.CreateEmpty(820,520,false,Image.Format.Rgba8);
        if(quay){
            path.Fill(new Color("392c34"));
            for(int y=0;y<520;y+=10)for(int x=-rng.Next(60);x<820;){
                int w=rng.Next(51,97);
                B(x,y,w-1,9,rng.Next(2)==0?"795246":"724b43");
                B(x+1,y,w-3,1,"956a50");
                for(int j=0;j<6;j++)B(x+rng.Next(w-13),y+rng.Next(1,8),rng.Next(3,13),1,j%2==0?"684438":"875d4a");
                B(x+2,y+3,2,2,"43323a");B(x+w-5,y+3,2,2,"43323a");
                x+=w;
            }
        }
        else if(cross)Blocks(0,0,820,520,13,"494349","69605a","625959","887467");
        else if(sand)Blocks(0,0,820,520,18,"ac6949","cc8b56","c88755","dfa264");
        else if(sea)Blocks(0,0,820,520,14,"374653","597078","566972","778984");
        else Blocks(0,0,820,520,15,"56738d","7899b0","7291aa","95b2c4");
        if(!land.Settlement && !sea && !cross && area is not ("glacier" or "tomb"))
            path.Fill(new Color(sand?"ce8a54":ice?"6192ae":"98b3c9"));
        if(!quay && !cross){
            for(int i=0;i<2300;i++){
                int x=rng.Next(820),y=rng.Next(520);
                if(!land.Settlement && !sea && area is not ("glacier" or "tomb")){
                    E(x,y,rng.Next(10,46),rng.Next(3,13),sand?i%2==0?"d59359":"d9995e":
                        ice?i%2==0?"679ab6":"6b9eb9":i%2==0?"a4bfd0":"a9c4d2");
                }
                B(x,y,4,1,sand?"efb673":sea?"74878a":"bed8df");
                if(ice)L(x,y,x+17,y-7,"86bbcd");
            }
        }
        canvas=background;
        // Extend only live exits to the frame edge beyond the movement threshold.
        bool Open(int x,int y)=>land.Open(new(Math.Clamp(x,8,812),Math.Clamp(y,8,512)));
        for(int y=0;y<520;y++){
            for(int x=0;x<820;){
                if(!Open(x,y)){x++;continue;}
                int start=x;
                while(x<820 && Open(x,y))x++;
                B(start-7,y,x-start+14,1,sea?"68a9a6":sand?"eab36f":"a3bfce");
                B(start-5,y,x-start+10,1,sea?"253342":sand?"834236":"3a536f");
                if(y%11!=0)B(start-4,y,x-start+8,1,quay?"986049":sand?"b66d43":"607e93");
                canvas.BlitRect(path,new(start,y,x-start,1),new(start,y));

            }
        }
        for(int x=0;x<820;x++)for(int y=1;y<520;y++){
            bool open=Open(x,y);
            if(open==Open(x,y-1))continue;
            int top=open?y-6:y;
            B(x,top,1,6,sea?"253342":sand?"854232":"3a536f");
            B(x,top,1,2,quay?"bf885d":sand?"ebb36a":"a6c4ce");
            if(x%19>1)B(x,top+2,1,3,quay?"67413a":sand?"ae633f":"567387");
            if(sea && !open)B(x,top+6,1,rng.Next(1,4),"59a29e");
        }
    }
    void Bluff(int x,int y)
    {
        int h=rng.Next(13,sea?36:52);
        int span=rng.Next(10,24);
        E(x,y,span+8,6,sea?"102f43":sand?"7f4036":"2a405e");
        for(int j=0;j<h;j++){
            int r=span+j/5+(j/8)%3;
            B(x-r,y-h+j,r*2,1,sand?"64323a":"25354c");
            B(x-r+2,y-h+j,r+5,1,sand?j%9==0?"9b4936":"b05b3d":j%9==0?"37465a":"485c70");
            B(x-r+3,y-h+j,3,1,sand?"de8951":"718795");
            B(x+5+j/8,y-h+j,3,1,sand?"8a4238":"374960");
            if(j%7<4)B(x-r+6,y-h+j,rng.Next(2,8),1,sand?"bd6d44":"566d82");
        }
        E(x,y-h,span+1,6,sand?"e89a57":sea?"79958a":"aecfdf");
        E(x-3,y-h-2,span-4,3,sand?"fcc87c":sea?"9eb199":Snow);
        if(sea)B(x-19,y,38,1,"8fc9bb");
    }
    void Fir(int x,int y,bool green)
    {
        E(x,y,18,5,"1d3443");B(x-4,y-27,8,27,Ink);B(x-3,y-22,3,20,Oak);
        for(int k=0;k<4;k++)for(int i=-5+k;i<=5-k;i++){
            int a=x+i*5,b=y-22-k*13+Math.Abs(i)*2+rng.Next(4);
            L(x,y-46-k*12,a,b,"142c3d",6);
            L(x,y-47-k*12,a,b-3,green?"32604d":"467184",5);
            L(x,y-48-k*12,a,b-7,green?"578052":"a3c9da",4);
            if(i<1)L(x,y-49-k*12,a,b-9,green?"80954f":Snow,2);
        }
    }
    void Shard(int x,int y)
    {
        int tilt=rng.Next(-2,3);
        for(int i=-2;i<=2;i++){
            int h=rng.Next(32,62)-Math.Abs(i)*10;
            for(int j=0;j<h;j++){
                int a=x+8*i+(i+tilt)*(h-j)/8,b=y-h+j,w=Math.Min(7,j);
                B(a-w,b,w*2,1,"275579");B(a-w,b,w,1,"55a5bb");B(a-w,b,2,1,sand?"faebb9":"b4f6e9");
                if(j%17==0)B(a-w+2,b,w,1,"84c7c8");
                if(j<9)B(a,b,w,1,"88dedf");
            }
        }
    }
}
