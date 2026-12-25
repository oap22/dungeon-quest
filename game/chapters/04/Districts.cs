using System;
using Godot;

internal partial class Stonework
{
    Image tree;
    internal static Image City(Visit visit,Image tree)
    {
        var area=visit.Progress.Area;
        var s=new Stonework(new(820,520),visit.Current.Name.Length*139,visit.Progress.Blessed){tree=tree,place=area,street=true,dark=visit.CandlesOut && visit.Current.Chapter==4};
        s.Roads(visit.Current,area);
        foreach(var table in Visit.Suppers)if(table.Area==area)s.Dais((int)table.At.X,(int)table.At.Y,table.Seats*17+4);
        if(area=="hollow")s.Dais((int)Visit.LongTable.At.X,(int)Visit.LongTable.At.Y,Visit.LongTable.Seats*17+4);
        s.District(area);
        if(visit.Current.East=="keep")s.CastleGate(visit.Progress.CastleOpen);
        return s.Sunrise();
    }
    // The first clear morning warms every stone.
    Image Sunrise()
    {
        if(dawn)for(int y=0;y<520;y++)for(int x=0;x<820;x++){
            var p=c.GetPixel(x,y);
            float r=p.R*1.24f+.02f,g=p.G*1.16f+.01f,b=p.B,top=Math.Max(r,Math.Max(g,b));
            // What is already bright keeps its hue. Cut off one by one, amber would turn into lemon.
            // The more light there is to spare, the less it is warmed.
            if(top>1){
                float most=Math.Max(p.R,Math.Max(p.G,p.B)),own=Math.Min(1,(top-1)*7);
                r=r/top*(1-own)+p.R/most*own;g=g/top*(1-own)+p.G/most*own;b=b/top*(1-own)+p.B/most*own;
            }
            c.SetPixel(x,y,new(r,g,b,1));
        }
        living=stirring.ToArray();
        return c.Image;
    }
    internal static bool Roofed(string area)=>area is "library" or "sewers" or "keep";

    // Quays fill the four corners of District.Open. A live exit keeps its road clear.
    internal void Roads(Visit.District place,string area)
    {
        int stone=area switch{
            "sewers"=>0x55686c,"gardens"=>0x7c7a70,"market" or "homes"=>0x7d6e6c,"royal"=>0x837a80,
            "library"=>0x7a5c4c,"keep"=>0x655f7a,"armory"=>0x686f74,_=>0x747079};
        bool polished=area is "keep" or "library";
        Slabs(0,0,820,520,stone,polished?17:area is "sewers" or "market" or "homes"?13:16,polished);
        if(polished)Inlay(area);else Wear(stone);
        void Quay(int x,int y,int w,int h)
        {
            if(area is "gardens" or "royal" or "armory")Lawn(x,y,w,h);
            else if(polished)Slabs(x,y,w,h,Tone(stone,-14),12,true);
            else Cobbles(x,y,w,h,area switch{"sewers"=>0x43545a,"market" or "homes"=>0x665c5e,_=>0x605c69});
        }
        Quay(0,0,280,210);Quay(280,0,80,176);Quay(540,0,280,210);Quay(460,0,80,176);
        Quay(0,308,280,212);Quay(280,344,80,176);Quay(540,308,280,212);Quay(460,344,80,176);
        if(place.West=="")Quay(0,200,96,114);
        if(place.East=="")Quay(724,200,96,114);
        if(place.North=="")Quay(350,0,120,74);
        if(place.South=="")Quay(350,446,120,74);
        int left=place.West==""?100:0,right=place.East==""?720:820;
        int top=place.North==""?80:0,bottom=place.South==""?440:520;
        bool green=area is "gardens" or "royal" or "armory";
        Kerb(left-8,280,204,green);Kerb(540,right+8,204,green);Kerb(272,362,170,green);Kerb(458,548,170,green);
        KerbSide(272,183,217);KerbSide(540,183,217);KerbSide(354,top,180);KerbSide(458,top,180);
        KerbSide(272,304,341);KerbSide(540,304,341);KerbSide(354,341,bottom);KerbSide(458,341,bottom);
        if(place.West=="")KerbSide(92,204,316);
        if(place.East=="")KerbSide(720,204,316);
        if(place.North=="")Kerb(354,466,67,green);
        Kerb(left-8,280,304,green);Kerb(540,right+8,304,green);Kerb(272,362,341,green);Kerb(458,548,341,green);
        if(place.South=="")Kerb(354,466,441,green);
        foreach(int x in new[]{276,544}){Post(x,216,22);Post(x,317,9);}
        foreach(int x in new[]{358,462}){Post(x,183,22);Post(x,354,9);}
    }
    // Feet have polished the middle of each street. Rain collects beside it.
    void Wear(int stone)
    {
        for(int i=0;i<150;i++){
            bool across=R(5)<3;
            int x=across?R(820):384+R(44),y=across?238+R(38):R(520),w=9+R(22);
            Rect(x,y,w,1,Tone(stone,17));Rect(x+3,y+1,w/2,1,Tone(stone,11));
        }
        for(int i=0;i<34;i++){
            int x=R(820),y=218+R(84);
            if(i%2==0){x=364+R(84);y=R(520);}
            Rect(x,y,4,2,Tone(Leaf,-22));Rect(x+1,y-1,2,2,Tone(Leaf,2));
        }
        if(!dawn){
            // Rain finds the low places, and they are not the same in any two districts.
            int seed=7;foreach(char letter in place)seed=seed*31+letter;
            var low=new Random(seed);
            for(int i=0;i<7;i++){
                int r=17+low.Next(13),x,y;
                if(i<4){x=60+i*190+low.Next(130);y=(i+seed)%2==0?208+low.Next(16):280+low.Next(16);}
                else{x=378+low.Next(64);y=new[]{120,392,470}[i-4]+low.Next(34)-17;r=Math.Min(r,20);}
                if(place=="hollow" && Math.Abs(x-410)<110+r && Math.Abs(y-260)<56)x=x<410?300-r-low.Next(30):536+r+low.Next(40);
                Puddle(x,y,r,stone);
            }
        }
        else for(int i=0;i<70;i++){
            int x=R(820),y=218+R(84);
            Rect(x,y,2,1,new[]{0xe9a3a0,0xf4dca6,0xd77f86}[R(3)]);
        }
    }
    void Puddle(int x,int y,int r,int stone)
    {
        // Two or three hollows that have run together
        void Water(int d,int hue){Disc(x,y,r+d,r/4+d,hue);Disc(x+r/2,y+r/7,r/2+d,r/6+d,hue);Disc(x-r*3/5,y-r/9,r/3+d,r/8+d,hue);}
        Water(1,Tone(stone,-26));Water(0,0x46566d);
        Disc(x+r/3,y+r/6,r/2,r/8+1,0x3c4a62);Disc(x-r/3,y-r/9,r/3,1,0x8197ab);Rect(x-r/2,y-r/6,r/2,1,0xb4c4cb);
        Stirs(Stir.Puddle,x-r*2/3,y-r/8,r*4/3,r/4);
    }
    void Inlay(string area)
    {
        if(area=="library"){
            // Boards run along the walk, under a long worn rug.
            for(int y=0;y<520;y+=8)for(int x=-R(60);x<820;){
                int w=46+R(40),face=Tone(0x7b5540,Patch(x,y,50,4)+R(3)*4-4);
                Rect(x,y,w-1,7,face);Rect(x,y,w-1,1,Tone(face,12));Rect(x,y+7,w,1,Tone(face,-30));Rect(x+w-1,y,1,8,Tone(face,-30));
                Rect(x+4+R(w-14),y+3,9,1,Tone(face,-9));
                x+=w;
            }
            Rug(100,234,720,286,0x7f3444);
            return;
        }
        for(int x=0;x<820;x+=34)foreach(int y in new[]{221,297}){Rect(x,y,33,1,Tone(0x655f7a,-28));Rect(x,y+1,33,1,Tone(0x655f7a,16));}
        Rug(0,238,410,282,0x82304a);Carpet(384,0,436,440,0x82304a);
    }
    void Rug(int x,int y,int right,int bottom,int hue)
    {
        Rect(x-1,y-1,right-x+2,bottom-y+3,Tone(hue,-60));
        for(int j=y;j<bottom;j++)for(int i=x;i<right;i+=6)
            Rect(i,j,Math.Min(6,right-i),1,Tone(hue,Patch(i,j*2,64,5)+(Cloud(i,j,150)>.62?10:0)-(j%4==0?5:0)));
        foreach(int j in new[]{y+3,bottom-5}){
            Rect(x,j,right-x,2,Tone(hue,22));
            for(int i=x+6;i<right-6;i+=12){Rect(i,j-1,3,4,Tone(hue,44));Rect(i+1,j-1,1,1,Tone(hue,70));}
        }
        for(int i=x+30;i<right-20;i+=52)for(int k=-6;k<=6;k++)
            Rect(i-6+Math.Abs(k),(y+bottom)/2+k,13-2*Math.Abs(k),1,Tone(hue,Math.Abs(k)>4?34:Math.Abs(k)<3?-26:16));
        for(int j=y;j<bottom;j+=2){Rect(x-4,j,4,1,Tone(hue,32));Rect(right,j,4,1,Tone(hue,8));}
    }
    void Carpet(int x,int y,int right,int bottom,int hue)
    {
        Rect(x-1,y,right-x+4,bottom-y,Tone(hue,-60));
        // Four rows make one step of the weave: a dark one and three light ones.
        for(int j=y;j<bottom;){
            bool dark=j%4==0;
            int next=Math.Min(bottom,j+4-j%4);
            for(int i=x;i<right;i+=6){
                int w=Math.Min(6,right-i),worn=Math.Abs(i+3-(x+right)/2)<13 && Cloud(i,j,34)>.36?9:0,tone=Patch(i*2,j,64,4)+worn;
                Rect(i,j,w,next-j,Tone(hue,tone));
                if(dark)Rect(i,j,w,1,Tone(hue,tone-5));
            }
            j=next;
        }
        foreach(int i in new[]{x+3,right-5}){
            Rect(i,y,2,bottom-y,Tone(hue,22));
            for(int j=y+6;j<bottom-4;j+=12){Rect(i-1,j,4,3,Tone(hue,44));Rect(i-1,j,1,2,Tone(hue,70));}
        }
    }

    void CastleGate(bool open)
    {
        foreach(int foot in new[]{216,360}){
            c.CastBlock(784,foot,36,20,20,.34f);
            Wall(784,foot-92,36,92,0x7d7382,11);Rect(783,foot-92,1,92,Ink);
            Shade(784,foot-6,36,6,.35);Ledge(780,foot-96,40);
            for(int x=782;x<820;x+=13){Rect(x-1,foot-108,10,13,Ink);Rect(x,foot-107,8,11,Tone(Stone,10));Rect(x,foot-107,8,2,Tone(Stone,46));}
            Banner(802,foot-80,56,Wine);
        }
        if(open)return;
        for(int y=213;y<308;y+=9){
            Rect(805,y,15,10,Ink);Rect(807,y,9,8,Wood);Rect(807,y,9,2,Tone(Wood,44));Rect(809,y,2,8,Brass);
        }
        Wheel(811,260,10,7,Wine);
    }

    void Facade(int x,int y,int w,int h,int color)
    {
        c.CastBlock(x,y,w,20,36,.36f);
        Rect(x-1,y-h,w+2,h+1,Ink);Wall(x,y-h,w,h,color,11);
        Ledge(x-2,y-14,w+4,Tone(color,4));Shade(x,y-6,w,6,.34);
    }
    void Battlement(int x,int y,int w,int color)
    {
        Rect(x-2,y-2,w+4,12,Ink);Rect(x-1,y-1,w+2,6,Tone(color,26));Rect(x-1,y-1,w+2,1,Tone(color,52));Rect(x-1,y+5,w+2,4,Tone(color,-22));
        for(int i=x;i<x+w-10;i+=25){
            Rect(i-1,y-19,17,20,Ink);Rect(i,y-18,15,6,Tone(color,32));Rect(i,y-18,15,1,Tone(color,60));
            Rect(i,y-12,15,11,Tone(color,2));Rect(i,y-12,2,11,Tone(color,18));Rect(i+12,y-12,3,11,Tone(color,-20));
            Shade(i+16,y-6,5,6,.34);
        }
        Shade(x,y+10,w,5,.38);
    }
    void Tower(int x,int foot,int h,int r,int color)
    {
        c.CastBlock(x-r,foot,2*r,r,52,.38f);
        for(int j=foot-h;j<foot;j+=10){
            int row=(j-foot+h)/10;
            for(int i=-r;i<r;){
                double at=Math.Asin(Math.Clamp((i+.5)/r,-1,1));
                int n=Math.Max(2,(int)(15*Math.Cos(at)))+(row+i&1),tone=i<-r*.75?-2:i<-r*.2?22:i<r*.25?6:i<r*.65?-16:-34;
                n=Math.Min(n,r-i);
                int face=Tone(color,tone+R(3)*3-3);
                Rect(x+i,j,n,Math.Min(10,foot-j),Tone(color,-40));
                Rect(x+i,j,Math.Max(1,n-1),Math.Min(9,foot-j),face);Rect(x+i,j,Math.Max(1,n-1),1,Tone(face,14));
                i+=n;
            }
        }
        Rect(x-r-1,foot-h,1,h,Ink);Rect(x+r,foot-h,1,h,Ink);
        Shade(x-r,foot-7,2*r,7,.34);
        for(int k=0;k<2;k++){
            int y=foot-h+34+k*46;
            if(y>foot-24)continue;
            Rect(x-4,y,8,21,Tone(color,30));Rect(x-3,y+1,6,20,Ink);if(dawn)Rect(x-2,y+6,3,14,0xf0b05c);
        }
        Battlement(x-r-3,foot-h,2*r+6,color);
    }

    void District(string area)
    {
        switch(area){
            case "homes": Homes();break;
            case "market": Market();break;
            case "sewers": Sewers();break;
            case "walls": Walls();break;
            case "barracks": Barracks();break;
            case "library": Library();break;
            case "hollow": Square();break;
            case "royal": Royal();break;
            case "gardens": Gardens();break;
            case "armory": Memorial();break;
        }
        if(area=="library")return;
        // Lamps stand before piers so no window or waterfall is hidden.
        var (west,east)=area switch{"homes"=>(236,584),"sewers"=>(142,678),"royal"=>(199,623),"walls"=>(203,615),"armory"=>(200,620),_=>(262,557)};
        Lamp(west,199);Lamp(east,199);
        Lamp(area=="hollow"?338:324,380);Lamp(494,380);
    }

    void Homes()
    {
        House(-24,196,104,92,56,0x7a4a58);House(98,196,102,84,60,0x4c6076,1);
        House(258,163,88,84,46,0x8a4c3e,0);House(474,163,72,86,44,0x4c6470,0);
        House(604,196,116,88,62,0x7a4350,1);House(738,196,100,96,58,0x556080);
        // Washing left out in the rain
        Line(200,132,257,118,Tone(Wood,20));
        for(int i=0;i<4;i++){
            int x=207+i*12,y=132-i*3,hue=new[]{0xcdb898,0x8a4c55,0xb9a890,0x55708a}[i];
            Rect(x-1,y,10,18-i%2*4,Ink);Rect(x,y,8,16-i%2*4,hue);Rect(x,y,3,16-i%2*4,Tone(hue,22));Rect(x+6,y+2,2,14-i%2*4,Tone(hue,-22));Rect(x+4,y+6,1,9-i%2*4,Tone(hue,-12));Rect(x+1,y-1,2,2,Tone(Wood,60));
            Stirs(Stir.Wash,x-1,y+2,10,16-i%2*4);
        }
        Crate(212,198,13);Barrel(577,196);Sack(560,199);Pot(86,199,0xc65264);Pot(727,199,0xe0a252);
        House(32,474,130,80,58,0x74485a,1);House(648,482,126,82,60,0x4c5c72,1);
        Tree(tree,222,420);Tree(tree,596,410);Tree(tree,12,392);
        // Kitchen gardens behind picket fences
        foreach(int x in new[]{176,532}){
            for(int j=0;j<3;j++){
                Rect(x,446+j*17,74,10,0x3a2d30);Rect(x,446+j*17,74,2,0x5c4640);
                for(int i=5;i<74;i+=10)Bush(x+i,447+j*17,4,4,j==1?0xc8553f:0,false);
            }
            Fence(x-6,500,88);
        }
        Barrel(300,398);Crate(480,470);Bench(290,430,40);
        End("west");End("north");End("south");
    }
    void Fence(int x,int y,int w)
    {
        Shade(x+4,y+1,w,4,.3);
        foreach(int d in new[]{-13,-6}){Rect(x-1,y+d-1,w+2,4,Ink);Rect(x,y+d,w,2,Tone(Wood,28));}
        for(int i=x;i<x+w;i+=8){Rect(i-1,y-19,6,20,Ink);Rect(i,y-18,4,18,Tone(Wood,14));Rect(i,y-18,1,18,Tone(Wood,46));Rect(i+1,y-19,2,1,Tone(Wood,46));}
    }
    // A road that ends still ends at something.
    void End(string side)
    {
        switch(side){
            case "west": case "east":
                int x=side=="west"?44:776;
                Tree(tree,x-8,276);Bench(x-26,302,52);Pot(x+30,298,0xc65264);
                break;
            case "north":
                Facade(366,62,88,62,0x786c78);Lancet(389,44,34,9,Glass);Lancet(431,44,34,9,Glass);
                Banner(410,6,38,0x3d4d73);
                break;
            default:
                Fountain(410,488,44,20);
                break;
        }
    }

    void Market()
    {
        Facade(0,146,268,146,0x7b6a6c);Facade(552,150,268,150,0x75686f);
        Roof(-12,0,292,52,20,0x4c5d70);Roof(544,0,290,56,20,0x7a4752);
        for(int i=0;i<6;i++){
            int x=(i<3?46:600)+i%3*84;
            Lancet(x,122,48,15,i==1||i==4?Lamplight:Glass);
        }
        foreach(int x in new[]{4,88,172,256,560,644,728,812})Column(x,148,86,8);
        Stall(30,198,72,0x44688c,false);Stall(150,196,82,0xa03f52,!dawn);
        Stall(284,162,58,0x4d7d66,false);Stall(478,162,60,0xb0533e,false);
        Stall(590,197,90,0x4d5f94,!dawn);Stall(716,197,80,0xa06a38,false);
        Crate(110,197,14);Crate(117,185,12);Barrel(134,199);Sack(248,200);Crate(566,199,14);Barrel(700,199);Sack(576,184);
        Stall(152,420,100,0x7a5080,false);Stall(20,446,92,0x9a4844,!dawn);
        Stall(566,420,92,0x43747a,false);Stall(700,450,94,0x8e6a3c,false);
        Crate(262,424);Crate(270,410,12);Barrel(128,424);Sack(116,380);Sack(136,452);
        Crate(674,424,16);Barrel(548,426);Sack(690,398);Barrel(300,440);Barrel(314,447);
        Cart(202,502);Cart(612,506);Crate(480,452);Sack(504,456);
        Tree(tree,40,512);Tree(tree,784,516);
    }
    void Cart(int x,int y)
    {
        c.CastBlock(x-34,y,68,10,22,.34f);
        Rect(x-36,y-28,72,17,Ink);Rect(x-35,y-27,70,5,Tone(Wood,44));Rect(x-35,y-22,70,9,Tone(Wood,2));
        for(int i=-34;i<34;i+=12)Rect(x+i,y-27,2,14,Tone(Wood,-30));
        for(int i=0;i<11;i++){int u=x-28+R(56);Disc(u,y-29-R(4),4,3,Ink);Disc(u,y-30,3,2,i%2==0?0xc87a3c:0x96a04e);}
        foreach(int d in new[]{-20,20}){Disc(x+d,y-8,10,10,Ink);Disc(x+d,y-8,8,8,Tone(Wood,20));Disc(x+d,y-8,6,6,Tone(Wood,-34));
            Line(x+d-6,y-8,x+d+6,y-8,Wood,2);Line(x+d,y-14,x+d,y-2,Wood,2);Disc(x+d,y-8,2,2,Brass);}
        Line(x+35,y-20,x+56,y-3,Ink,4);Line(x+35,y-21,x+56,y-4,Tone(Wood,24),2);
    }

    void Sewers()
    {
        Wall(0,0,820,150,0x5a686c,12);Wall(0,150,356,36,0x4e5c62,12);Wall(464,150,356,36,0x4e5c62,12);
        Cobbles(0,186,272,18,0x43545a);Cobbles(548,186,272,18,0x43545a);
        Cobbles(280,152,74,18,0x43545a);Cobbles(466,152,74,18,0x43545a);
        for(int j=0;j<5;j++){
            int x=52+j*179,y=j==2?46:86,r=j==2?38:54,floor=j==2?66:200;
            if(x is >300 and <360)x-=30;
            // Brick ring around a dark barrel vault
            for(int i=0;i<=20;i++){
                double t=Math.PI*i/20;
                int u=x-(int)(r*Math.Cos(t)),v=y-(int)(r*Math.Sin(t));
                Disc(u,v,6,6,Ink);Disc(u,v,5,5,Tone(0x7e7a76,(i%2)*8+(10-i)*2));
            }
            Rect(x-r-5,y,11,floor-y,Ink);Rect(x-r-4,y,9,floor-y,Tone(0x7e7a76,14));Rect(x+r-5,y,11,floor-y,Ink);Rect(x+r-4,y,9,floor-y,Tone(0x7e7a76,-22));
            Disc(x,y,r-6,r-6,0x10141f);Rect(x-r+6,y,2*r-12,floor-y,0x10141f);
            Disc(x+4,y+6,r-14,r-14,0x19222e);
            for(int i=-r+15;i<r-8;i+=10){
                int h=(int)Math.Sqrt((r-8)*(r-8)-i*i)-1;
                Rect(x+i,y-h,4,h+(j==2?14:42),Ink);Rect(x+i,y-h,2,h+(j==2?14:42),Slate);Rect(x+i,y-h,1,h+(j==2?14:42),0x7d8088);
            }
            if(j==2)continue;
            Fall(x-r+7,y+14,2*r-14,floor-y-14,19);
            // A stone basin catches the fall before the walk.
            Rect(x-r-9,floor-18,2*r+18,20,Ink);Pool(x-r-5,floor-16,2*r+10,14,0x2c6470);
            Ledge(x-r-9,floor-3,2*r+18,0x6e7c7c);
            for(int i=0;i<16;i++){int u=x-r+8+R(2*r-20);Disc(u,floor-14+R(4),4,2,0xa9cfcb);Rect(u-2,floor-14,3,1,0xe3f3ea);}
        }
        // The lower channel, bridged by old pipes
        foreach(var (x,w) in new[]{(0,266),(554,266)}){
            Wall(x,330,w,18,0x4e5c62,9);Pool(x,348,w,96,0x23545f);Shade(x,348,w,9,.45);
            Ledge(x,444,w,0x66757a);Rect(x,451,w,10,Tone(0x4e5c62,-20));
            for(int i=0;i<9;i++){int u=x+R(w-30),v=360+R(76);Disc(u,v,8+R(8),3,0x3c5f45);Disc(u-2,v-1,5,1,0x6a8a55);}
            Rect(x,386,w,17,Ink);Rect(x,387,w,4,0x8d8378);Rect(x,391,w,6,0x6a6066);Rect(x,397,w,5,0x453f4c);
            for(int i=x+20;i<x+w;i+=58){Rect(i-1,383,11,23,Ink);Rect(i,384,9,6,0xa79a88);Rect(i,390,9,8,0x7a6e70);Rect(i,398,9,7,0x504858);Rect(i+2,386,2,2,Joint);}
            Shade(x,404,w,7,.4);
        }
        KerbSide(262,346,462);KerbSide(550,346,462);
        Barrel(30,502);Crate(60,506);Rubble(140,494,8);Barrel(716,500);Rubble(640,496,9);Crate(760,508,17);
        foreach(int y in new[]{206,312})for(int i=0;i<14;i++){int x=R(820);if(x is <268 or >552)Rect(x,y,5+R(8),2,Tone(Leaf,-8));}
        Facade(366,62,88,62,0x5a686c);Disc(410,34,20,20,Ink);Disc(410,34,17,17,0x10141f);
        for(int i=-12;i<=12;i+=8)Rect(408+i,18,3,32,Slate);
        Pool(368,468,86,52,0x23545f);Ledge(364,460,94,0x66757a);
        Facade(740,296,80,88,0x5a686c);Disc(780,262,22,22,Ink);Rect(758,262,45,32,Ink);Fall(762,262,37,28);
    }
    /// <summary>Falling water in narrow threads. They run together into darker and lighter sheets.</summary>
    void Fall(int x,int y,int w,int h,int covered=0)
    {
        int[] deep={0x24505f,0x2f6271,0x3a7480,0x4f8d94,0x6aa7a8};
        for(int i=0;i<w;i+=3){
            int n=Math.Min(3,w-i),edge=Math.Min(i,w-n-i);
            int k=edge<3?0:edge<6?1:Math.Clamp((int)(Cloud((x+i)*5,y,34)*5),0,4);
            Rect(x+i,y+(edge*7+i)%3,n,h-R(4),deep[k]);
            Rect(x+i+n-1,y+3,1,h-6,Tone(deep[k],-12));
            for(int v=y+4+R(18);v<y+h-9;v+=15+R(34)){
                int len=Math.Min(4+R(11),y+h-6-v);
                Rect(x+i+R(2),v,1,len,k==4?0xe3f3ea:k>1?0x9cccc9:0x5f98a0);
                if(k==4 && R(3)==0)Rect(x+i,v+2,2,Math.Max(1,len-4),0xc4e4dd);
            }
        }
        // The lip bends over the stone and catches the light.
        for(int i=1;i<w-1;i+=5){Rect(x+i,y+R(2),4,2,0xa9cfcb);Rect(x+i,y,3,1,0xe3f3ea);}
        Stirs(Stir.Fall,x,y,w,h-covered);
    }

    /// <summary>Light in an arrow slit: orange at the top and lighter at the foot, behind the thickness of the wall.</summary>
    void Slit(int u)
    {
        Rect(u-2,104,4,6,Kindle(false,0,0));Rect(u-2,110,4,10,Kindle(false,1,0));Rect(u-2,120,4,8,Kindle(false,2,0));
        Rect(u-2,104,1,24,Kindle(true,0,-1));
        Glow(u,118,16,24,Glass,.24,(a,b)=>a>=u-3 && a<u+4 && b>=93 && b<130 || b is >=106 and <111 && a>=u-8 && a<u+8);
    }
    void Walls()
    {
        // The outer curtain and its two gate towers
        Facade(0,196,276,152,0x787280);Facade(544,196,276,152,0x787280);
        Rect(0,0,362,44,0x3b3a4c);Rect(458,0,362,44,0x3b3a4c);
        foreach(int x in new[]{0,544}){
            Slabs(x,14,276,32,0x6d6873,11);Battlement(x,44,276,0x807885);
            for(int i=0;i<4;i++){
                int u=x+38+i*66;
                Rect(u-5,92,10,38,Tone(Stone,34));Rect(u-3,93,7,37,Ink);Rect(u-8,106,16,5,Ink);if(dawn)Slit(u);
                Column(u+33,196,132,8,0x7d7684,false);
            }
            for(int i=0;i<7;i++){int u=x+R(270);Rect(u,150+R(30),2,10+R(16),0x5b5663);}
            Ivy(x+30+R(180),180,6,dawn);Ivy(x+200,90,5,dawn);
        }
        foreach(int x in new[]{318,502}){Tower(x,170,146,34,0x827a88);Banner(x,66,78,Wine,12);}
        // The moat lies below the southern parapet.
        foreach(var (x,w) in new[]{(0,268),(552,268)}){
            Rect(x,322,w,28,0x3e3b48);Wall(x,330,w,26,0x5b5766,9);Pool(x,356,w,110,0x284e63);Shade(x,356,w,10,.45);
            Lawn(x,470,w,50);Verge(x,470,w,5);
            for(int i=0;i<13;i++){
                int u=x+8+R(w-16);
                for(int k=0;k<4;k++){int h=10+R(13);Line(u+k*3,470+R(4),u+k*3+R(5)-2,470-h,Tone(Leaf,k%2*18-6));if(k==1)Rect(u+k*3-1,468-h,2,5,0x7a4f3a);}
            }
            for(int i=0;i<6;i++){int u=x+20+R(w-40),v=376+R(74);Disc(u,v,7,3,Tone(Leaf,-20));Disc(u-1,v-1,5,2,Tone(Leaf,18));}
        }
        Spikes(40,512);Spikes(150,506);Spikes(620,508);Spikes(738,514);
        Rubble(230,498,8);Rubble(690,494,8);
        Crate(290,410);Barrel(318,418);Crate(478,470,17);Sack(506,470);Rubble(316,480,8);
        KerbSide(262,348,520);KerbSide(550,348,520);
        foreach(int x in new[]{16,756}){Tree(tree,x+30,248);Rack(x,306,50);}
    }
    void Spikes(int x,int y)
    {
        c.CastBlock(x,y,70,6,14,.32f);
        Line(x,y-12,x+72,y-12,Ink,7);
        for(int i=4;i<72;i+=13){Line(x+i-7,y,x+i+7,y-27,Ink,5);Line(x+i-7,y-1,x+i+7,y-26,Tone(Wood,28),3);Line(x+i+8,y,x+i-4,y-24,Ink,5);Line(x+i+8,y-1,x+i-4,y-23,Tone(Wood,-8),3);}
        Line(x,y-13,x+72,y-13,Tone(Wood,14),4);Line(x,y-15,x+72,y-15,Tone(Wood,46));
    }

    void Barracks()
    {
        Facade(20,190,248,128,0x767080);Roof(8,6,272,58,30,0x4b5470);
        for(int i=0;i<4;i++){
            int x=52+i*62;
            Lancet(x,150,54,13,i%2==0?Lamplight:Glass);
            if(i<3)Banner(x+31,86,64,i%2==0?Wine:0x41578a);
        }
        // The mess door stands open on a lit passage.
        Disc(145,152,18,15,Ink);Rect(127,152,37,38,Ink);Disc(145,153,16,13,Tone(Stone,30));Rect(129,153,33,37,Tone(Stone,10));
        Disc(145,155,12,11,0x2a2030);Rect(133,155,25,35,0x2a2030);
        for(int j=0;j<14;j++)Rect(140-j/3,176+j,9+j*2/3,1,j<5?0x7c4f35:0xb0743f);
        Rect(154,154,5,36,Tone(Wood,-8));Rect(154,154,1,36,Tone(Wood,40));Rect(154,164,5,2,Brass);Rect(154,180,5,2,Brass);
        Facade(286,160,58,110,0x767080);Banner(314,64,66,0x41578a,13);
        // Training yard, trodden down to bare earth
        for(int j=0;j<150;j++)for(int side=0;side<2;side++){
            int half=(int)(118*Math.Sqrt(1-Math.Pow((j-75)/76.0,2)))+(int)(Cloud(side*500,j*3,20)*12);
            int y=side==0?48+j:352+j,x=side==0?676:140;
            for(int i=-half;i<half;i+=5)Rect(x+i,y,5,1,Tone(0x86705a,Patch(x+i,y*2,40,5)));
        }
        Facade(470,120,350,120,0x6c6676);Battlement(470,20,350,0x7d7684);
        for(int i=0;i<4;i++)Shield(510+i*84,78,19,i%2==0?Wine:0x41578a);
        for(int i=0;i<4;i++)Column(552+i*84,122,88,8);
        Rack(478,164,64);Dummy(620,176);Dummy(672,186);Dummy(724,176);Target(786,192);Target(752,150);
        Tent(56,418,84,62,0x9a4450);Tent(228,428,78,58,0x4a6090);Tent(140,500,86,64,0x9a4450);
        Rack(150,404,54);Crate(16,470);Barrel(44,480);Crate(262,470,17);
        CampFire(196,462);
        Facade(566,510,240,110,0x70697a);Roof(556,366,262,46,28,0x7a4350);
        for(int i=0;i<4;i++)Lancet(598+i*58,474,42,11,i==1?Lamplight:Glass);
        Rack(566,360,44);Barrel(300,400);Crate(480,400);Dummy(318,470);Target(500,492);
        End("west");End("north");End("south");
    }

    void CampFire(int x,int y)
    {
        Damp(x,y+1,26,10,.4);
        Disc(x,y,14,6,Ink);Disc(x,y-1,12,4,0x2a2028);
        for(int i=0;i<11;i++){
            double a=i*Math.Tau/11;
            int u=x+(int)(13*Math.Cos(a)),v=y-1+(int)(5*Math.Sin(a));
            Rect(u-3,v-3,6,5,Ink);Rect(u-2,v-2,4,3,Tone(Stone,i>5?-10:8));Rect(u-2,v-2,4,1,Tone(Stone,i>5?14:44));
        }
        Line(x-8,y,x+6,y-6,Ink,5);Line(x-8,y-1,x+6,y-7,Tone(Wood,-10),3);Line(x+8,y,x-6,y-6,Ink,5);Line(x+8,y-1,x-6,y-7,Tone(Wood,14),3);
        for(int i=0;i<7;i++)Rect(x-6+i*2,y-3-i%3,2,1,i%2==0?0xf6a23f:0xc8502c);
        if(dark)return;
        // A low fire. The tall flames are drawn live over it.
        for(int i=0;i<7;i++){int h=3+(3-Math.Abs(i-3))*3;Rect(x-6+i*2,y-4-h,2,h,i%2==0?0xe06a2c:0xf6a23f);if(h>5)Rect(x-6+i*2,y-3-h/2,2,h/2,0xffdf82);}
        Glow(x,y-10,64,44,0xff9440,.8);
        Stirs(Stir.Fire,x,y-4);
    }

    void Library()
    {
        // Two storeys of windows above the shelves, under a carved cornice
        foreach(var (x,w,foot) in new[]{(0,272,196),(280,72,164),(468,72,164),(548,272,196)}){
            Rect(x,0,w,foot,Ink);Wall(x,0,w,foot,0x75616a,11);
            Ledge(x,4,w,0x8b6a52);Ledge(x,82,w,0x8b6a52);
            Rect(x,foot-9,w,9,Tone(Wood,-20));Rect(x,foot-9,w,1,Tone(Wood,40));
            c.CastBlock(x,foot,w,6,24,.3f);
        }
        foreach(int x in new[]{34,98,162,226,316,504,592,656,720,784}){
            int foot=x is >280 and <540?164:196,rows=foot==164?4:6;
            Lancet(x,78,64,16,Glass);
            Shelf(x-24,foot-rows*15-10,48,rows);
        }
        foreach(int x in new[]{2,66,130,194,258,560,624,688,752,816})Column(x,198,196,7,0x8a6f66);
        foreach(int x in new[]{286,348,474,534})Column(x,166,164,6,0x8a6f66);
        // Rolling ladders
        foreach(var (x,y) in new[]{(110,196),(664,196)}){
            foreach(int d in new[]{0,13}){Line(x+d,y+3,x+d+9,y-84,Ink,4);Line(x+d,y+2,x+d+9,y-83,Tone(Wood,52),2);}
            for(int j=8;j<84;j+=10)Rect(x+j/10+1,y-j,13,2,Tone(Wood,24));
        }
        Desk(196,203,46);Desk(576,203,46);
        // Lower reading room
        foreach(int x in new[]{24,152,560,690})Shelf(x,336,96,4,true);
        foreach(int x in new[]{24,152,560,690})Shelf(x,432,96,4,true);
        Desk(290,404,52);Desk(478,404,52);Globe(312,468);Globe(506,468);
        for(int i=0;i<16;i++){
            int x=(i%2==0?20:560)+R(230),y=418+R(8);
            for(int k=0;k<1+R(4);k++){Rect(x-1+k%2,y-k*4,12,4,Ink);Rect(x+k%2,y-k*4,10,3,new[]{0x9a4748,0x4b7480,0x7d5486,0xaa6a3f}[R(4)]);}
        }
        foreach(int x in new[]{136,262,673,803})Candle(x,358);
        Facade(366,62,88,62,0x75616a);Wheel(410,30,21,8,dawn?0xffc570:0x5a83a0);
        Shelf(368,470,84,2,true);
        Rect(724,206,96,96,0x75616a);Wall(724,206,96,40,0x75616a,11);Shelf(740,226,64,4);Candle(734,292);Candle(812,292);
        // Window light crosses the walk.
        foreach(int x in new[]{98,226,316,592,720})Shaft(x-12,216,34,64,dawn?0xffc878:0x86a9d0,dawn?.2:.15);
    }
    void Globe(int x,int y)
    {
        c.CastBlock(x-9,y,18,5,16,.34f);
        Line(x-8,y,x,y-12,Ink,4);Line(x+8,y,x,y-12,Ink,4);Line(x-8,y-1,x,y-13,Tone(Wood,30),2);Line(x+8,y-1,x,y-13,Wood,2);
        Disc(x,y-24,13,13,Brass);Disc(x,y-24,11,11,Ink);Disc(x,y-24,10,10,0x356a80);Disc(x-3,y-27,5,5,0x5b97a4);
        Rect(x-6,y-26,6,5,0x9b9a5c);Rect(x+1,y-22,6,6,0x7c8450);Rect(x-1,y-31,5,3,0xb7b272);
    }
    /// <summary>One flat patch of sun, crossed by the lead of its window. It falls to the lower right, like every shadow.</summary>
    /// <param name="x">Left edge at the end that is nearest to the window.</param>
    /// <param name="right">The floor ends here.</param>
    void Shaft(int x,int y,int w,int h,int color,double amount,int right=820)
    {
        for(int j=0;j<h;j++){
            int inset=j<w/2?(int)(w/2*Math.Pow(1-j*2.0/w,2)*.8):0;
            for(int i=inset;i<w-inset;i++){
                int u=x+i+(h-1-j)*3/5;
                if(Math.Abs(i-w/2)<1 || j%18==17 || u>=right)continue;
                c.Tint(u,y+h-1-j,Hue(color),(float)(amount*(j<h/3?1:j<h*2/3?.8:.6)));
            }
        }
    }

    void Square()
    {
        // Colonnades close the north side of the square.
        foreach(var (x,w) in new[]{(0,270),(550,270)}){
            Facade(x,132,w,132,0x746d7c);Rect(x,24,w,76,Tone(0x746d7c,-34));
            for(int i=0;i<4;i++)Lancet(x+34+i*67,98,64,18,Glass);
            Ledge(x,14,w);for(int i=0;i<5;i++)Column(x+2+i*67,134,118,8);
            Ledge(x-2,8,w+4,Tone(Stone,12));
        }
        foreach(int x in new[]{282,470}){Facade(x,128,68,128,0x746d7c);Lancet(x+34,92,70,20,Glass);}
        for(int i=0;i<7;i++){
            int x=i<4?i<3?52+i*78:316:i==4?504:596+(i-5)*110;
            Statue(x,x is >280 and <540?164:200,i==6 || dawn);
        }
        // Royal steps to two empty thrones
        for(int i=0;i<2;i++){
            int x=i==0?140:680;
            EmptyThrone(x,i==0?0x5c3a66:Wine);
            foreach(int d in new[]{-72,72})Tree(tree,x+d+(d<0?-14:14),482);
            Pot(x-40,470,0xc65264);Pot(x+40,470,0xe0a252);
        }
        Tree(tree,306,470);Tree(tree,514,470);Bench(286,504,44);Bench(494,504,44);
        // The seven part mosaic
        Disc(411,262,82,50,Tone(Stone,-52));Disc(410,260,81,49,Tone(Brass,-20));Disc(410,260,78,47,0x5b5268);Disc(410,260,74,44,0x6d6377);
        for(int j=-43;j<44;j++)for(int i=-73;i<74;i++){
            double d=Math.Sqrt(i*i/5476.0+j*j/1936.0),a=(Math.Atan2(i,j)/Math.Tau+1)*7%1;
            if(d>.98)continue;
            if(d>.8){if((int)(a*4)%2==0)Rect(410+i,260+j,1,1,Tone(0x6d6377,-16));}
            else if(d<.22)Rect(410+i,260+j,1,1,d<.12?0xb58a58:0x4d4560);
            else if(Math.Abs(a-.5)<(.8-d)*.75)Rect(410+i,260+j,1,1,a<.5?0x8f8492:0x4f4762);
        }
        int[] lights={0xe0ac54,0x71ba89,0xe67244,0x4faedb,0xffd47a,0xbde5ee,0xca9ae6};
        for(int i=0;i<7;i++){
            double a=Math.Tau*(i+.5)/7;
            int x=410+(int)(65*Math.Sin(a)),y=260+(int)(39*Math.Cos(a));
            Disc(x,y,6,4,Ink);Disc(x,y,5,3,Brass);Disc(x,y,3,2,Tone(lights[i],dawn?0:-46));
        }
    }
    /// <summary>Five royal steps and a seat that nobody has used for centuries.</summary>
    void EmptyThrone(int x,int cloth)
    {
        for(int j=0;j<5;j++){
            int w=184-j*22,y=452-j*13,left=x-w/2;
            c.CastBlock(left,y,w,12,j==0?14:9,.34f);
            Rect(left-1,y-13,w+2,14,Ink);
            Rect(left,y-12,w,8,Tone(Stone,10+j*4));
            // Treads of several stones, worn hollow where kings went up
            for(int i=0,k=0;i<w;k++){int n=Math.Min(19+R(13),w-i);if(w-i-n<8)n=w-i;Rect(left+i,y-11,n-1,7,Tone(Stone,8+j*4+R(3)*4-4));if(i>0)Rect(left+i-1,y-11,1,7,Tone(Stone,-24));i+=n;}
            Rect(x-24,y-10,48,5,Tone(Stone,20+j*3));Rect(x-17,y-9,33,2,Tone(Stone,30+j*3));
            Rect(left,y-12,w,1,Tone(Stone,54));Rect(left,y-12,1,8,Tone(Stone,40));Rect(left+w-1,y-11,1,7,Tone(Stone,-18));
            Rect(left,y-5,w,1,Tone(Stone,38));Rect(x-20,y-5,40,1,Tone(Stone,20));
            Rect(left,y-4,w,4,Tone(Stone,-26));Rect(left,y-1,w,1,Tone(Stone,-44));
            for(int i=8+R(12);i<w-6;i+=16+R(14)){Rect(left+i,y-4,1,3,Tone(Stone,-52));if(R(3)==0){Rect(left+i-2,y-6,4,2,Tone(Stone,-30));Rect(left+i-2,y-7,4,1,Tone(Stone,12));}}
        }
        // The seat, on the top step
        c.CastBlock(x-18,400,37,12,20,.36f);
        for(int j=0;j<60;j++){
            // Two carved shoulders below a pointed crest
            int half=j<4?3+j*2:j<8?10:j<11?12+(j-8):14;
            Rect(x-half-1,340+j,2*half+2,1,Ink);if(j==59)continue;
            Rect(x-half,340+j,2*half,1,Tone(Stone,-2));Rect(x-half,340+j,3,1,Tone(Stone,40));Rect(x-half+3,340+j,2,1,Tone(Stone,18));Rect(x+half-5,340+j,2,1,Tone(Stone,-18));Rect(x+half-3,340+j,3,1,Tone(Stone,-34));
        }
        foreach(int d in new[]{-12,9}){Rect(x+d-1,345,6,6,Ink);Rect(x+d,346,4,4,Tone(Stone,d<0?50:8));Rect(x+d+1,347,2,2,Tone(Stone,-24));}
        // Padded back, buttoned once
        Rect(x-9,350,18,32,Ink);Rect(x-8,351,16,30,cloth);Rect(x-8,351,4,30,Tone(cloth,24));Rect(x+5,351,3,30,Tone(cloth,-28));Rect(x-8,351,16,1,Tone(cloth,44));
        foreach(var (a,b) in new[]{(-3,359),(3,359),(0,366),(-3,373),(3,373)}){Rect(x+a-1,b,2,2,Tone(cloth,-44));Rect(x+a-1,b-1,2,1,Tone(cloth,34));}
        // Cushion with one deep fold, and the arms
        Rect(x-13,379,26,10,Ink);Rect(x-12,380,24,5,Tone(cloth,20));Rect(x-12,380,24,1,Tone(cloth,46));Rect(x-12,385,24,3,Tone(cloth,-20));Line(x-5,381,x+3,384,Tone(cloth,-14));Rect(x+4,384,4,1,Tone(cloth,-14));
        Rect(x-12,389,24,10,Tone(Stone,-16));Rect(x-9,391,18,6,Tone(Stone,-32));Rect(x-9,396,18,1,Tone(Stone,10));
        foreach(int s in new[]{-1,1}){
            int u=s<0?x-18:x+12;
            Rect(u-1,374,9,26,Ink);Rect(u,375,7,4,Tone(Stone,s<0?46:26));Rect(u,375,7,1,Tone(Stone,64));Rect(u,379,7,20,Tone(Stone,s<0?12:-26));Rect(u,379,2,20,Tone(Stone,s<0?34:-8));
            Disc(u+3,381,3,3,Tone(Stone,-40));Disc(u+2,380,2,2,Tone(Stone,s<0?40:10));
        }
        Diamond(x,337,Gold);
    }
    void Diamond(int x,int y,int color)
    {
        for(int i=-5;i<=5;i++)Rect(x-5+Math.Abs(i),y+i,11-2*Math.Abs(i),1,Ink);
        for(int i=-4;i<=4;i++){
            int half=4-Math.Abs(i);
            Rect(x-half,y+i,2*half+1,1,i<0?Tone(color,30):color);
            if(i>=0)Rect(x,y+i,half+1,1,Tone(color,-30));
        }
    }

    void Royal()
    {
        // The palace front
        foreach(var (x,w) in new[]{(0,264),(556,264)}){
            Facade(x,166,w,140,0x8a7a82);Roof(x-8,0,w+16,44,24,0x4a6478);
            for(int i=0;i<4;i++){
                int u=x+34+i*66;
                Lancet(u,140,72,16,i%2==1?Lamplight:Glass);
                Column(u+33,168,116,7,0x8a7f88);
            }
            Ledge(x-2,52,w+4,0x9a8a88);
            for(int i=0;i<2;i++)Ledge(x-2-i*2,166+i*7,w+4+i*4,0x857b84);
        }
        foreach(int x in new[]{282,468}){Tower(x+36,150,138,32,0x8a7a82);Banner(x+36,54,84,0x8c2f58,13);}
        Hedge(0,202,92,16,0xd8788a);Hedge(120,202,96,16,0xd8788a);Hedge(604,202,88,16,0xd8788a);Hedge(716,202,104,16,0xd8788a);
        Hedge(288,168,60,14);Hedge(470,168,62,14);
        // Formal lawns either side of the south walk
        foreach(int x in new[]{0,560}){
            foreach(int d in x==0?new[]{38,84,246}:new[]{38,130,222})Flag(x+d,372);
            Hedge(x+6,404,250,15,0xe8c0a0);Pool(x+42,438,176,46,0x2a6076);
            Ledge(x+38,484,184);Rect(x+36,434,4,54,Tone(Stone,30));Rect(x+218,434,4,54,Tone(Stone,-24));Ledge(x+38,431,184);
            for(int i=0;i<8;i++){int u=x+54+R(150),v=446+R(30);Disc(u,v,6,2,Tone(Leaf,10));if(i%2==0){Rect(u-1,v-3,3,3,0xf0b8c0);Rect(u,v-3,1,1,0xfff1e4);}}
            Cypress(x+20,486,56);Cypress(x+240,486,56);Hedge(x+6,516,250,16);
        }
        Tree(tree,308,450);Tree(tree,512,450);Tree(tree,304,512);Tree(tree,516,512);Bush(340,480,9,7,0xd8788a);Bush(480,480,9,7,0xd8788a);
        Statue(48,284,true);Bush(16,292,12,10,0xd8788a);Bush(80,294,10,8,0xd8788a);
        void Flag(int x,int y){
            c.CastBlock(x-3,y,6,3,34,.32f);Disc(x,y-2,8,4,Ink);Disc(x,y-3,7,3,Tone(Stone,12));
            Rect(x-2,y-60,4,58,Ink);Rect(x-1,y-59,1,56,Tone(Brass,40));Rect(x,y-59,1,56,Tone(Brass,-20));Banner(x,y-56,42,0x8c2f48,8);Diamond(x,y-62,Gold);
        }
    }

    void Gardens()
    {
        // The west front of the Cathedral of the Oath
        foreach(int s in new[]{-1,1}){
            int x=s<0?0:556;
            Facade(x,150,264,150,0x868092);
            for(int i=0;i<3;i++)Lancet(x+48+i*84,118,96,24,i==1?(dawn?0xffd98c:0x5c8aa8):Glass);
            for(int i=0;i<4;i++){Column(x+6+i*84,154,154,10,0x8a8494);}
            Ledge(x-2,124,268,0x948c98);
            int u=410+s*92;
            Tower(u,152,150,38,0x8c8496);Wheel(u,62,25,9,s<0?0xb06a80:0x5490a8);
            Lancet(u,136,34,11,Lamplight);
        }
        for(int i=0;i<4;i++){Rect(364,8+i*9,92,8,Tone(Stone,24-i*6));Rect(364,8+i*9,92,1,Tone(Stone,60-i*6));Rect(364,15+i*9,92,2,Tone(Stone,-44));}
        foreach(int x in new[]{0,560}){
            Hedge(x+4,200,110,17,0xc65264);Hedge(x+140,200,108,17,0xc65264);Pot(x+127,202,0xf0b8c0);
            Fountain(x+128,416,82,44);
            foreach(int d in new[]{16,240}){Cypress(x+d,382,54);Cypress(x+d,484,58);}
            Bed(x+52,492);Bed(x+128,506);Bed(x+204,492);Bed(x+58,352);Bed(x+198,352);
        }
        Hedge(286,168,60,13,0xf0b8c0);Hedge(472,168,60,13,0xf0b8c0);
        foreach(int x in new[]{310,512}){Tree(tree,x,440);Bush(x-16,486,11,9,0xc65264);Bush(x+18,498,12,9,0xf0b8c0);}
        End("west");Statue(782,284,true);Bush(748,290,12,10,0xc65264);Bush(812,294,11,9,0xf0b8c0);
        void Bed(int x,int y){
            Disc(x,y+2,31,9,Tone(Stone,-40));Disc(x,y,30,8,Tone(Stone,14));Disc(x,y,27,6,0x3b2c30);
            for(int i=0;i<9;i++)Bush(x-22+i*5+R(3),y-3+i%3*2,5,5,new[]{0xd8586a,0xf0c070,0xb48ae0,0xf4d8d0}[(i/2+x/60)%4],false);
        }
    }

    void Memorial()
    {
        foreach(var (x,w) in new[]{(0,268),(552,268)}){
            Facade(x,168,w,168,0x747a82);
            for(int i=0;i<4;i++){
                int u=x+34+i*66;
                Rect(u-21,38,42,88,Ink);Rect(u-19,40,38,84,Tone(0x747a82,-40));
                Line(u-15,112,u+15,52,Ink,6);Line(u+15,112,u-15,52,Ink,6);Line(u-15,111,u+15,52,Tone(Silver,20),3);Line(u+15,111,u-15,52,Silver,3);
                Shield(u,82,18,i%2==0?Wine:0x41578a);
            }
            for(int i=0;i<5;i++)Column(x+2+i*66,170,160,9,0x7f858c);
            Ledge(x-2,10,w+4,0x868c90);Verge(x,172,w,6);Ivy(x+60,150,5);Ivy(x+196,30,6);
        }
        foreach(int x in new[]{318,502}){Tower(x,164,140,33,0x7c828a);Shield(x,96,20,Wine);}
        foreach(int x in new[]{0,560}){
            for(int j=0;j<2;j++)for(int i=0;i<3;i++)Grave(x+44+i*84,388+j*62,(i+j*2+x/140)%4);
            Tree(tree,x+10,470);Tree(tree,x+250,440);Rubble(x+90,502,7);Rubble(x+214,508,6);
        }
        Tree(tree,306,460);Tree(tree,516,470);Rubble(330,500,7);
        foreach(int x in new[]{44,776}){Statue(x,288,true);Verge(x-30,290,60,5);}
        Fountain(410,488,44,20);
        void Grave(int x,int y,int kind){
            int stone=kind==1?0x6e7668:kind==2?0x7c747c:Stone;
            // One has sunk on its right side.
            int Sink(int i)=>kind==0?(i+26)/13:0;
            c.CastBlock(x-26,y,52,30,14,.34f);
            for(int i=-27;i<27;i++){
                int d=Sink(i);
                Rect(x+i,y-32+d,1,33-d/2,Ink);
                if(i is -27 or 26)continue;
                Rect(x+i,y-31+d,1,24,Tone(stone,i<-23?26:i>22?-6:12));Rect(x+i,y-31+d,1,1,Tone(stone,52));
                Rect(x+i,y-7+d,1,7-d/2,Tone(stone,-28));Rect(x+i,y-7+d,1,1,Tone(stone,-10));
                if(i is >-21 and <20){Rect(x+i,y-27+d,1,16,Tone(stone,-14));Rect(x+i,y-27+d,1,1,Tone(stone,-30));Rect(x+i,y-12+d,1,1,Tone(stone,26));}
            }
            // His sword lies on the lid, in old brass and grey steel.
            for(int i=-15;i<8;i++){int d=Sink(i);if(kind==2 && i is >-5 and <1)continue;Rect(x+i,y-21+d,1,4,Ink);Rect(x+i,y-20+d,1,1,Tone(Silver,30));Rect(x+i,y-19+d,1,1,Tone(Silver,-16));}
            {int d=Sink(9);Rect(x+7,y-25+d,4,12,Ink);Rect(x+8,y-24+d,2,10,Tone(Brass,-24));Rect(x+8,y-24+d,1,10,Tone(Brass,8));Rect(x+11,y-20+d,5,2,Tone(Wood,-10));Rect(x+16,y-21+d,3,4,Ink);Rect(x+16,y-20+d,2,2,Tone(Brass,-10));}
            if(kind==1)for(int i=0;i<16;i++){int u=x-26+(i%4<3?R(20):30+R(18)),v=y-31+R(27);Rect(u,v,3+R(4),2,Tone(Leaf,-20));Rect(u,v,2+R(3),1,Tone(Leaf,dawn?26:12));}
            if(kind==2){int u=x-9;for(int v=y-32;v<y;v++){u+=R(3)-(v%3==0?0:1)+(v%4==0?1:0);u=Math.Clamp(u,x-12,x+3);Rect(u,v,2,1,Ink);Rect(u+2,v,1,1,Tone(stone,30));}Rubble(x+20,y+4,2);}
            if(kind==3){
                // Somebody still brings a wreath.
                for(int i=0;i<18;i++){double a=i*Math.Tau/18;int u=x-13+(int)Math.Round(8*Math.Cos(a)),v=y-6+(int)Math.Round(6*Math.Sin(a));Rect(u-1,v-1,3,3,Tone(Leaf,-36));Rect(u-1,v-1,2,2,Tone(Leaf,i>8?22:-4));if(i%5==0)Rect(u,v,2,2,0xd8b0b8);}
            }
            Verge(x-30,y+3,60,3+kind);if(kind is 1 or 0){Tuft(x-28,y+1,7);Tuft(x+25,y+2,5);}
        }
    }
}
