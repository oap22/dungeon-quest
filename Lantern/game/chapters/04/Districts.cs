using System;
using Godot;

internal partial class Stonework
{
    internal static Image City(Visit visit)
    {
        var s=new Stonework(820,520,visit.Current.Name.Length*139,visit.Progress.Blessed);
        s.Roads(visit.Current,visit.Progress.Area);
        s.District(visit.Progress.Area);
        if(visit.Current.East=="keep"){
            s.Pillar(802,162,51,15);s.Pillar(802,308,52,15);
            if(!visit.Progress.CastleOpen){
                for(int y=213;y<308;y+=9){
                    s.Rect(807,y,13,9,Ink);s.Rect(809,y,7,7,Wood);
                    s.Rect(810,y,2,6,Brass);
                }
                s.Wheel(811,260,10,7,Wine);
            }
        }
        return s.Bake();
    }

    // Follow District.Open down to the shoulders at each intersection.
    internal void Roads(Visit.District place,string area)
    {
        Rect(0,0,width,height,0x172535);
        for(int i=0;i<3200;i++)Rect(R(820),R(520),3+R(19),1,R(3)==0?0x324252:0x1d3040);
        var road=new Stonework(820,520,71,false);
        int surface=area switch{
            "sewers"=>0x344957,"gardens"=>0x464f55,"market" or "homes"=>0x544652,
            "royal" or "library"=>0x585466,"keep"=>0x3e364c,_=>0x494658};
        road.Blocks(0,0,820,520,dawn?surface+0x2d2011:surface,
            area switch{"keep" or "royal"=>17,"sewers" or "market"=>9,_=>12});
        for(int y=0;y<520;y++){
            // Each walkable row is contiguous. Extend live exits to the edge of the image.
            if(!place.Open(new(410,y)) && !(y<8 && place.North!="" || y>512 && place.South!=""))continue;
            int row=Math.Clamp(y,8,512),l=410,r=411;
            while(place.Open(new(l-1,row)))l--;
            while(place.Open(new(r,row)))r++;
            if(l==8)l=0;
            if(r==813)r=820;
            Rect(l-7,y,r-l+14,1,Ink);
            Rect(l-5,y,r-l+10,y%12==0?0:1,0x716474);
            // Darken edges and mute mortar joints underfoot.
            for(int x=l;x<Math.Min(width,r);x++){
                int a=(y*width+x)*4;
                int shade=Math.Max(0,12-Math.Min(x-l,r-x));
                for(int c=0;c<3;c++)pixels[a+c]=(byte)((road.pixels[a+c]*3+50)/4-shade);
                pixels[a+3]=255;
            }
        }
        for(int j=0;j<4;j++){
            int x=j%2==0?0:548,y=j<2?0:311;
            int w=j%2==0?273:272;
            Blocks(x,y,w,209,0x323344);
            Rect(x,y+(j<2?207:0),w,2,0x867573);
            Blocks(x==0?273:465,j<2?0:348,83,174,0x343446);
        }
        if(place.North=="")Ledge(357,72,107);
        if(place.South=="")Ledge(357,441,107);
        if(place.West=="")Pillar(87,211,97);
        if(place.East=="")Pillar(733,211,97);
        for(int j=0;j<120;j++){
            int x=R(820),y=R(520);
            if(!place.Open(new(x,y)) || !place.Open(new(x+26,y)))continue;
            Rect(x,y,7+R(18),1,dawn?0x948078:0x625c67);
            Rect(x+4,y+2,6,1,dawn?0xb29a7c:0x74717f);
        }
    }

    void Roof(int x,int y,int w,int h,int inset,int tint)
    {
        for(int i=0;i<h;i+=6){
            int d=inset*(h-i)/h;
            Rect(x+d-2,y+i-1,w-2*d+4,9,Ink);
            for(int j=x+d;j<x+w-d;){
                int a=Math.Min(x+w-d-j,8+R(6)),c=tint+R(14)*0x010101;
                Rect(j,y+i,a-1,6,c);Rect(j,y+i+4,a-2,1,c+0x191719);
                Rect(j+1,y+i+1,1,3,c+0x0e0c0b);j+=a;
            }
        }
        Rect(x,y+h,w,12,0x241c2a);
        Ledge(x-3,y+h,w+6,Wood);
        for(int d=0;d<2;d++){
            int a=x+d*w,b=a+inset*(1-2*d);
            Line(a,y+h,b,y,Ink,5);Line(a,y+h,b,y,Brass,2);
        }
    }
    void House(int x,int y,int w,int h,int roof,int tint)
    {
        Blocks(x,y-h,w,h,0x856960);
        for(int j=0;j<2;j++){
            int a=x+j*(w-9);
            Rect(a,y-h,9,h,Ink);Rect(a+1,y-h,5,h,Wood);
            Line(a+3,y-9,x+w/2,y-h,0x352432,6);Line(a+3,y-10,x+w/2,y-h-1,0x905539,2);
        }
        for(int a=x+24;a<x+w-12;a+=37){
            Rect(a-13,y-46,26,34,Ink);
            Ledge(a-14,y-51,28,Wood);
            for(int k=-2;k<=2;k++)Rect(a+k*4-1,y-43,3,28,dawn?0xe7af61:Wood);
            for(int b=y-39;b<y-15;b+=17)Rect(a-11,b,22,3,Joint);
            if(!dawn)Line(a-12,y-23,a+11,y-36,0xaa734e,4);
            Ledge(a-14,y-14,28,Wood);
        }
        Roof(x-6,y-h-roof,w+12,roof,w/3,tint);
        Ledge(x,y-5,w);
    }
    void Stall(int x,int y,int w,int hue,bool broken)
    {
        for(int j=0;j<2;j++){
            int a=x+j*(w-6);
            Rect(a,y-65,7,65,Ink);Rect(a+1,y-65,3,64,0x99603c);
        }
        Rect(x-3,y-22,w+6,24,Ink);
        for(int i=0;i<4;i++){
            Rect(x,y-20+i*5,w,4,Wood);Rect(x,y-20+i*5,w,1,0x956144);
        }
        for(int i=0;i<w;i+=11){
            if(broken && i>=22 && i<44)continue;
            int a=x+i,b=y-68+(broken?i/6:0),c=i%22==0?hue:0xb28e70;
            Rect(a,b,11,27,c);Rect(a,b,2,26,c-0x1e1e22);
            Disc(a+5,b+25,5,5,c-0x201e20);Rect(a,b+20,11,2,c+0x201c19);
        }
        if(broken)Line(x+5,y-45,x+w-14,y-17,0xad724b,4);
        else for(int i=0;i<10;i++)Disc(x+8+R(w-16),y-23-R(4),3,3,i%2==0?0xc06642:0x88844a);
    }
    void Shelf(int x,int y,int w,int rows)
    {
        Rect(x-3,y-2,w+6,rows*15+4,Ink);
        int[] spines={0x853d42,0x426166,0x70474a,0x965835,0x53425a};
        for(int j=0;j<rows;j++){
            int b=y+j*15+12;
            Rect(x,b,w,3,Wood);Rect(x,b,w,1,Brass);
            for(int i=x;i<x+w-5;i+=4+R(3)){
                int h=7+R(5);
                Rect(i,b-h,4,h,spines[R(5)]);Rect(i,b-h+2,3,1,Silver);
            }
        }
    }
    void Effigy(int x,int y,bool whole)
    {
        Disc(x,y,21,6,Ink);Ledge(x-17,y-7,34);Pillar(x,y-27,22,12);
        if(!whole){Line(x+6,y-27,x-4,y-16,Ink,2);return;}
        for(int i=-12;i<=12;i++){
            int h=33-Math.Abs(i);
            Rect(x+i,y-27-h,1,h,i%4==0?Slate:i<0?Silver:0x756a74);
        }
        Disc(x,y-65,9,11,Ink);Disc(x,y-66,8,10,0x928790);
        Rect(x-6,y-69,11,3,Joint);Rect(x-2,y-75,2,15,Silver);
        Line(x-14,y-54,x+13,y-54,Ink,5);Line(x-14,y-55,x+13,y-55,Brass,2);
        Rect(x-1,y-59,3,30,Gold);
        for(int d=-1;d<=1;d+=2){
            Disc(x+d*10,y-50,6,6,Joint);Disc(x+d*10,y-51,5,4,Silver);
            Line(x+d*12,y-48,x+d*4,y-42,Slate,5);
            Line(x+d*12,y-49,x+d*4,y-43,Silver,2);
        }
    }
    void Lamp(int x,int y)
    {
        Disc(x,y,9,3,Ink);Rect(x-3,y-39,7,39,Ink);Rect(x-2,y-35,2,31,Brass);
        Rect(x-7,y-52,15,19,Ink);
        for(int j=-1;j<2;j++)Rect(x+j*4-1,y-50,3,14,j==0?0xffed9e:0xf9913c);
        for(int j=0;j<8;j++)Rect(x-j,y-60+j,j*2+1,1,j%3==0?Brass:Joint);
        Rect(x-8,y-36,17,2,Brass);Glow(x,y-43,54,0xff9838);
    }
    void District(string area)
    {
        int glass=dawn?0xffca74:0x45627b;
        switch(area){
            case "homes":
                House(36,202,111,76,90,0x573344);House(152,186,102,58,60,0x37465a);
                House(257,165,91,88,54,0x734136);House(483,163,140,59,90,0x3b4d57);
                House(620,204,157,78,66,0x653641);
                Line(328,129,408,148,Wood);Line(408,148,500,122,Wood);
                for(int i=0;i<3;i++)Rect(333+i*8,131+i*2,6,15,0xc09e86);
                Roof(60,348,277,126,46,0x563543);Roof(527,329,244,102,32,0x394256);
                break;
            case "market":
                Blocks(88,50,251,85,0x64505a);
                Roof(80,8,264,60,29,0x394650);
                Stall(116,189,66,0x385870,false);Stall(194,204,77,Wine,!dawn);
                Stall(277,167,66,0x476659,false);Stall(481,166,77,0x944039,false);
                Stall(577,193,99,0x435580,!dawn);
                Stall(151,405,110,0x704665,false);Stall(580,393,88,0x386369,false);
                break;
            case "sewers":
                Blocks(0,0,361,154,0x37444a);Blocks(458,0,362,154,0x37444a);
                for(int j=0;j<5;j++){
                    int x=98+j*154,y=j==2?10:j is 1 or 3?106:138,r=j==2?39:56;
                    Disc(x,y,r,r,Ink);Disc(x,y,r-5,r-5,0x69606a);Disc(x,y,r-12,r-12,Ink);
                    for(int i=-r+16;i<=r-16;i+=9)Rect(x+i,y-(int)Math.Sqrt((r-13)*(r-13)-i*i),4,r+32,0x444456);
                    Rect(x-r,y,2*r,70,0x1e3542);
                    for(int i=0;i<13;i++){
                        double t=i*Math.PI/12;
                        Line(x+(int)((r-12)*Math.Cos(t)),y-(int)((r-12)*Math.Sin(t)),
                            x+(int)(r*Math.Cos(t)),y-(int)(r*Math.Sin(t)),Joint,2);
                    }
                    for(int i=0;i<19;i++){
                        int u=x-r+14+R(2*r-30);
                        Rect(u,y,2,8+R(11),0x387083);Rect(u-2,y+12+R(9),7,1,0x88acb4);
                    }
                    Ledge(x-r,y+65,2*r,0x49606a);
                    for(int i=0;i<54;i++)Rect(x-r+R(2*r-12),y+R(62),2+R(10),1,0x507076);
                }
                for(int x=66;x<800;x+=218){
                    if(x is >260 and <550)continue;
                    Wheel(x,364,43,9,0x413742);
                }
                break;
            case "walls":
                Blocks(0,29,352,142,Slate);Blocks(468,52,352,130,Slate);
                for(int i=4;i<820;i+=34){
                    if(i is >332 and <462)continue;
                    int b=i<360?28:51;
                    Blocks(i,b-20,22,26,0x605967);Ledge(i,b-22,22);
                    Rect(i+8,b+33,6,28,Ink);
                }
                Pillar(318,19,154,30);Pillar(506,42,131,36);
                Banner(318,52,81,Wine);Banner(506,69,72,Wine);
                for(int x=20;x<820;x+=43)if(x<315 || x>464)Pillar(x,356,148,20);
                break;
            case "barracks":
                Blocks(44,61,297,108,Slate);Roof(33,12,320,60,17,0x3e4054);
                for(int y=122;y<160;y+=11)Ledge(60,y,268,Wood);
                for(int x=70;x<325;x+=47)Banner(x,88,67,x%2==0?Wine:0x35456a);
                for(int x=485;x<780;x+=42){
                    int b=x<550?157:191;
                    Line(x,b,x+14,b-87,Brass,3);Line(x+14,b-87,x+16,b-98,Silver,5);
                    Disc(x,b-27,20,23,Ink);Disc(x,b-28,18,21,Brass);Disc(x,b-28,16,19,Wine);
                    Rect(x-2,b-46,4,37,Brass);Rect(x-15,b-30,31,4,Brass);
                    Disc(x,b-28,7,8,Ink);Disc(x,b-29,5,6,Brass);Disc(x-1,b-31,2,2,Gold);
                }
                for(int x=148;x<800;x+=115)if(x<270 || x>550)Wheel(x,371,27,4,Wine);
                break;
            case "library":
                Blocks(38,0,742,74,0x614f58);
                for(int x=58;x<750;x+=45)Lancet(x,63,61,15,glass);
                for(int x=96;x<740;x+=95){
                    if(x is >346 and <462)continue;
                    int y=x<280 || x>565?194:161;
                    Shelf(x-7,78,89,(y-78)/15);Pillar(x-14,64,y-57);
                }
                Wheel(410,41,29,12,0x497687);
                Shelf(135,332,124,7);Shelf(565,329,153,9);
                break;
            case "hollow":
                for(int i=0;i<2;i++){
                    int u=i==0?185:638;
                    for(int j=0;j<5;j++)Ledge(u-82+j*6,388-j*8,164-j*12);
                    Pillar(u,328,34,42);Banner(u,332,29,0x513950);
                }
                for(int i=0;i<2;i++){
                    int u=i==0?46:477;
                    Blocks(u,7,291,102,0x534d62);
                    for(int j=0;j<4;j++)Pillar(u+22+j*84,0,110,14);
                    Ledge(u,101,291);
                }
                for(int i=0;i<7;i++){
                    int x=i<4?144+i*57:492+(i-4)*70;
                    Effigy(x,x<280 || x>540?196:162,i==6 || dawn);
                }
                for(int j=0;j<3;j++)Disc(410,260,80-4*j,48-3*j,j==0?Joint:j==1?0x766056:0x423c4c);
                for(int i=0;i<7;i++){
                    double a=Math.Tau*i/7;
                    Disc(410+(int)(64*Math.Sin(a)),260+(int)(36*Math.Cos(a)),4,3,Brass);
                }
                break;
            case "royal":
                for(int x=127;x<720;x+=59){
                    if(x>260 && x<569)continue;
                    Pillar(x,317,138);
                    Banner(x,341,78,0x752239);
                }
                Blocks(0,0,328,161,0x756570);Blocks(476,0,344,145,0x675463);
                for(int x=90;x<790;x+=63){
                    if(x is >330 and <490)continue;
                    Lancet(x-25,123,93,17,glass);Pillar(x,7,145,12);
                }
                Roof(23,0,302,36,18,0x35505d);
                Wheel(514,81,38,12,0x8e4a52);Banner(318,65,93,Wine);
                for(int i=0;i<3;i++)Ledge(480+i*4,145+i*7,303-i*8);
                break;
            case "gardens":
                for(int i=0;i<2;i++){
                    int u=i==0?180:640;
                    Disc(u,393,89,56,Ink);Disc(u,390,87,54,Silver);Disc(u,390,82,50,0x235365);
                    for(int j=0;j<60;j++)Rect(u-60+R(112),364+R(52),3+R(12),1,0x498790);
                    Effigy(u,398,true);
                    for(int j=0;j<26;j++)Ivy(u+R(136)-68,444+R(9),5,true);
                }
                for(int x=94;x<740;x+=66){
                    if(x is >350 and <470)continue;
                    int y=x<252 || x>568?182:156;
                    Lancet(x,y-21,114,26,0x50768a);Pillar(x-30,29,y-35);
                    Roof(x-30,0,60,42,28,0x374757);
                }
                Wheel(290,86,29,9,0x996076);Wheel(556,86,29,9,0x40788a);
                for(int i=0;i<180;i++){
                    int x=R(820);
                    if(x<275 || x>554)Ivy(x,i%2==0?194:329,4,true);
                }
                break;
            case "armory":
                for(int i=0;i<2;i++){
                    int u=i==0?193:640;
                    Blocks(u-70,351,140,100,Slate);
                    for(int j=0;j<4;j++)Banner(u-51+34*j,366,74,0x34435e);
                    Ledge(u-76,348,152);
                }
                for(int x=12;x<800;x+=66){
                    if(x is >345 and <470)continue;
                    int y=x<280 || x>540?194:161;
                    Pillar(x,0,y,25);
                    Line(x-16,y-77,x+16,y-23,Silver,4);Line(x+16,y-77,x-16,y-23,Silver,4);
                    Wheel(x,y-51,13,4,Wine);
                }
                break;
        }
        // Street furniture sits on the raised quays, outside the walkable cross.
        if(area=="royal" || area=="gardens"){
            for(int y=0;y<520;y+=14){
                if(y>=181 && y<=340)continue;
                for(int x=373;x<=447;x+=74){
                    Rect(x,y,2,14,0x867568);
                    Disc(x,y,4,3,Joint);Disc(x,y,2,2,Brass);
                }
            }
        }
        int offset=area.Length*3;
        Lamp(246-offset,206);Lamp(568+offset,206);
        Lamp(326,393);Lamp(493,393);
        if(area=="gardens" || area=="royal"){
            for(int j=0;j<44;j++){
                int x=R(2)==0?335:483;
                Ivy(x,368+R(135),4,true);Ivy(x,62+R(104),4,true);
            }
        }
        for(int i=0;i<54;i++){
            int x=R(820);
            if(x<267 || x>553)Ivy(x,i%2==0?198:324,3,dawn);
            else if(x<339 || x>481)Ivy(x,i%2==0?161:361,3,dawn);
        }
    }
}
