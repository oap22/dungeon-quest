using Godot;
using System;

public partial class BeyondTheRiver : CountryLayer
{
    internal override Image Terrain(Visit visit,Image tree,Image meadow)
    {
        int seed=0;
        foreach(char c in visit.Current.Name)seed=unchecked(seed*31+c);
        return new RiverPaint(Visit.District.Width,Visit.District.Height,seed).Landscape(visit);
    }
}

internal sealed partial class RiverPaint
{
    bool relieved,blight;
    internal Image Landscape(Visit visit)
    {
        string area=visit.Progress.Area;
        bool rock=area is "pass" or "ironhaven" or "mines";
        bool town=visit.Current.Settlement;
        bool road=area is "crossroads" or "junction";
        relieved=visit.Progress.Blessed || Array.Exists(visit.Progress.Victories,v=>v==(rock?"Varkun":"Sylvaran"));
        blight=!visit.Progress.Blessed && visit.Progress.Victories.Length>=2;
        int earth=rock?0x37303e:road?0x364b40:0x183638;
        Rect(0,0,width,height,earth);
        for(int i=0;i<8000;i++)
            Disc(Next(width),Next(height),2+Next(12),1+Next(6),Shade(earth,Next(23)-11));

        // Use the exact collision mask for both the paving and the verge.
        int stone=rock?0x655962:road?0x85735e:0x626153;
        if(town || area is "mines" or "grove" or "junction")
            Masonry(0,0,width,height,stone,rock?14:11);
        for(int y=0;y<height;y++)for(int x=0;x<width;x++){
            bool open=visit.Current.Open(new(x,y));
            if(!open){
                if(town || area is "mines" or "grove" or "junction")pixels[y*width+x]=Shade(earth,Next(13)-6);
                continue;
            }
            int k=y*width+x;
            if(!town && area is not ("mines" or "grove" or "junction"))
                pixels[k]=Shade(stone,(int)(5*Math.Sin(x*.04+y*.08)+4*Math.Cos(y*.17-x*.02)));
            else if(pixels[k]==Ink)pixels[k]=Shade(stone,-25);
            if(!visit.Current.Open(new(x,y-3)))pixels[k]=Shade(stone,-29);
            if(!visit.Current.Open(new(x,y+2)))pixels[k]=Shade(stone,18);
            if(!visit.Current.Open(new(x-2,y)) || !visit.Current.Open(new(x+2,y)))pixels[k]=Shade(stone,-19);
        }
        for(int i=0;i<4000;i++){
            int x=Next(width),y=Next(height);
            if(!visit.Current.Open(new(x,y)))continue;
            Rect(x,y,1+Next(6),1,Shade(stone,Next(32)-16));
            if(i%23==0){
                Disc(x,y,4+Next(6),2,Shade(stone,-17));
                Rect(x-3,y-1,5,1,Shade(stone,13));
            }
        }
        for(int i=0;i<38;i++){
            int x=Next(width),y=Next(height);
            if(!visit.Current.Open(new(x,y)))continue;
            Wash(x,y,52,13,0x7195b1,.26);
            for(int j=0;j<13;j++)Rect(x+Next(32)-16,y+Next(9)-4,3+Next(12),1,j%3==0?0x949b99:0x59646a);
        }
        var paving=(int[])pixels.Clone();
        for(int y=5;y<590;y+=36)for(int x=0;x<860;x+=48){
            int a=x+Next(30)-15,b=y+Next(20);
            if(a>331 && a<490 || b>210 && b<365 || a>245 && a<575 && b>179 && b<395)continue;
            if(rock || road && a>490)Crag(a,b,26+Next(35));
            else Cedar(a,b,45+Next(40),area=="deepwood");
        }
        // Low material at the near edge keeps feet visible along the entire lane.
        for(int i=0;i<2900;i++){
            int x=Next(width),y=Next(height);
            if(visit.Current.Open(new(x,y)))continue;
            if(rock || road && x>460){
                if(i%4!=0)continue;
                Disc(x,y,3+Next(4),2,0x302939);Rect(x-2,y-2,4,2,0x71636a);
            }else Frond(x,y,Next(5)+2);
        }
        if(area=="deepwood"){
            Cedar(285,176,144,true);Cedar(537,170,153,true);
            for(int i=0;i<11;i++)Mushrooms(120+Next(190),120+Next(58));
        }
        if(area=="grove")foreach(int x in new[]{306,514})Cedar(x,165,138,true);
        for(int y=0;y<height;y++)for(int x=0;x<width;x++){
            if(visit.Current.Open(new(x,y)))pixels[y*width+x]=paving[y*width+x];
            else if(visit.Current.Open(new(x,y+1)) && Next(7)==0){
                if(!rock && !road)Frond(x,y,3+Next(7));
                else Rect(x,y-1,4,2,0x80736d);
            }
        }
        switch(area){
            case "elderhollow": Elderhollow();break;
            case "ironhaven": Ironhaven();break;
            case "crossroads": Bridge();break;
            case "grove": Gate(false);break;
            case "mines": Gate(true);break;
            case "mossroad":
                for(int i=0;i<5;i++)Masonry(30+i*50,185-Next(14),43,27,0x495955,9);
                for(int i=0;i<7;i++)Mushrooms(64+Next(195),194+Next(19));
                break;
            case "pass":
                for(int x=39;x<270;x+=58)Crag(x,177,100+Next(40));
                for(int i=0;i<2;i++)Line(0,53+i*5,820,135+i*5,Ink,2);
                Beam(217,61,12,134,0x61443e);Beam(204,66,38,8,0x86614c);Lamp(235,88);
                break;
        }
        // A ragged contact shadow softens the square corners of the road.
        if(!town){
            for(int i=0;i<16000;i++){
                int x=Next(width),y=Next(height);
                if(!visit.Current.Open(new(x,y)))continue;
                if(visit.Current.Open(new(x+8,y+8)) && visit.Current.Open(new(x-8,y-8)))continue;
                if(x<12 || x>808 || y<12 || y>508)continue;
                int c=Shade(stone,Next(27)-32);
                Rect(x,y,Next(5)+1,2,c);Rect(x,y,2,1,Shade(c,23));
            }
        }
        for(int i=0;i<16;i++)Wash(Next(width),Next(height),120,65,0x101326,.19);
        if(blight)Wash(400,230,610,420,0x4e204e,.16);
        return Bake();
    }

    void Crag(int x,int y,int h)
    {
        // Faults step across the face. Give adjoining outcrops different bedding
        // angles and broken crowns rather than repeating a triangular peak.
        int slope=Next(27)-13,lip=7+Next(14),offset=Next(12);
        int face=Shade(0x615564,Next(21)-10);
        int fault=Next(5)-2;
        for(int j=0;j<h;j++){
            int w=lip+j*(34-lip)/h;
            int a=x+slope*(h-j)/h,b=y-h+j;
            int split=a+(int)(Math.Sin(j*.15+offset)*3);
            int left=a-w+(j+offset)/9%3*2,right=a+w-j/8%3;
            Rect(left,b,right-left,1,Ink);
            for(int u=left+1;u<right-1;u++){
                int layer=(j+offset+(u-a)*fault/7+10)%21;
                int shade=u<split?0:u<right-6?-28:-38;
                if(u<left+4)shade+=17;
                if(u>split-5 && u<split-2)shade-=12;
                if(layer<2)shade-=17;
                if(layer==2)shade+=16;
                if(j<3+(right-u)/6)shade=u<split?32:8;
                Rect(u,b,1,1,Shade(face,shade));
            }
            if(j>h/2 && h%3==0)Rect(split+2,b,2,1,blight?0xb16298:0xc37a52);
        }
        for(int i=0;i<5;i++){
            int a=x+slope-lip+Next(lip*2),b=y-h-Next(5);
            Rect(a,b,6,6,Shade(face,10));Rect(a,b,6,1,Shade(face,49));
        }
    }
    void Frond(int x,int y,int h)
    {
        int c=blight && x%5==0?0x814866:relieved?0x629450:0x466d50;
        for(int d=-1;d<=1;d++){
            Line(x,y,x+3*d,y-h,0x152735,2);
            Line(x,y-1,x+3*d,y-h-1,Shade(c,Next(30)-16));
        }
    }
    void Mushrooms(int x,int y)
    {
        for(int i=0;i<3;i++){
            int a=x+Next(14),b=y-Next(7);
            Rect(a,b,2,5,0x95b3a1);Disc(a,b,4,2,0x277673);Rect(a-2,b-2,5,2,0x87e9bd);
        }
        Wash(x+7,y,19,14,0x4becc5,.21);
    }
    void Cedar(int x,int y,int h,bool old)
    {
        int w=h/7;
        Disc(x,y,w*2,6,0x13232a);
        for(int j=-3;j<=3;j++){
            int a=x+j*w/4,b=x+j*w/2;
            Line(a,y-h/2,b,y-6,Ink,7);
            Line(a,y-h/2,b,y-6,0x583c36,5);
            Line(a,y-h/2,b,y-6,0x936249);
        }
        for(int i=0;i<44;i++){
            int a=x+Next(h)-h/2,b=y-h/3-i*h/75+Math.Abs(a-x)/3;
            int c=Shade(old?0x23534a:0x31594a,Next(22)-12+i/3);
            Disc(a,b,16,10,0x112732);Disc(a,b-3,15,10,c);
            for(int j=0;j<15;j++){
                int u=a+Next(24)-12,v=b-Next(13);
                Rect(u,v,4,2,Shade(c,j%2==0?19:-13));Rect(u,v-1,2,1,Shade(c,35));
            }
        }
        if(old || relieved)Mushrooms(x+w,y-5);
    }
    void Bridge()
    {
        Rect(0,441,820,79,0x284359);
        for(int i=0;i<1400;i++)Rect(Next(820),441+Next(79),Next(17),1,i%4==0?0x558192:0x33566c);
        for(int i=0;i<10;i++)Beam(357,434+i*10,106,11,Shade(0x835541,Next(16)));
        foreach(int x in new[]{345,460}){
            Beam(x,427,14,103,0x483337);
            for(int y=431;y<540;y+=37){Beam(x-2,y-9,18,22,0x6c4740);Beam(x-3,y-12,20,9,0x986646);}
            Lamp(x+7,416);
        }
    }
    void Gate(bool iron)
    {
        for(int d=-1;d<=1;d+=2){
            int x=410+76*d;
            if(iron){
                Masonry(x-25,21,50,150,0x504454);
                Beam(x-13,4,26,168,0x5b3d39);
                for(int j=0;j<4;j++)Beam(x-16,26+j*40,32,9,0x424456);
                Line(x,75,x+d*69,148,Ink,12);Line(x,75,x+d*69,148,0x866053,8);
            }else{

                Masonry(x-19,52,38,120,0x526461);
                for(int j=0;j<3;j++)Beam(x-24,44+j*55,48,10,0x76604a);
                Mushrooms(x-8,170);
            }
            Lamp(x,119);
        }
        Wash(410,0,77,122,Ink,.84);
    }
}
