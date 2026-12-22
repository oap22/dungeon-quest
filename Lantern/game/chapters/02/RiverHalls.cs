using Godot;
using System;

public partial class Room
{
    // The fittings are part of the baked hall. Only water and sparks move.
    void RiverMotion(bool wood)
    {
        var hall=visit.Chamber;
        if(hall.Object=="Water release" && visit.Has(hall.Object)){
            for(int i=0;i<24;i++){
                int x=i%2==0?Arena.Left+6:Arena.Right-9;
                int y=(i*11+(int)(clock*43))%98;
                Box(x+i*7%4,y<50?y+36:y+146,2,4,"b9f0ea");
            }
        }
        if(hall.Object=="Fountain"){
            for(int i=0;i<12;i++){
                float p=(clock*1.4f+i/12f)%1;
                Box(240+(int)((i%2==0?-26:26)*p),122-(int)(53*p*(1-p)),2,2,"97d9d2");
            }
        }
        for(int i=0;i<18;i++){
            int x=(i%2==0?Arena.Left+8:Arena.Right-46)+i*31%38,y=246-(int)(clock*14+i*37)%212;
            Box(x,y,1,2,wood?"90ae6f":"d88449");
        }
    }
}

internal sealed partial class RiverPaint
{
    void Wheel(int x,int y,int r,int metal)
    {
        for(int i=0;i<16;i++){
            double angle=i*Math.PI/8;
            int a=x+(int)(Math.Cos(angle)*r),b=y+(int)(Math.Sin(angle)*r);
            Beam(a-3,b-3,7,7,metal);
        }
        Disc(x,y,r,r,Ink);Disc(x,y-1,r-2,r-2,metal);Disc(x,y,r-5,r-5,Ink);
        for(int i=0;i<8;i++){
            double angle=i*Math.PI/4;
            Line(x,y,x+(int)(Math.Cos(angle)*(r-3)),y+(int)(Math.Sin(angle)*(r-3)),metal,2);
        }
        Disc(x,y,6,6,Ink);Disc(x,y,4,4,Shade(metal,36));Disc(x,y,2,2,Ink);
    }
    void Ivy(int x,int y,int h)
    {
        for(int i=0;i<h;i++){
            int a=x+(int)(4*Math.Sin(i*.17)),b=y+i;
            Rect(a,b,2,1,0x666443);
            if(i%3!=0)continue;
            int u=a+Next(9)-5;
            Rect(u,b,4,4,0x192930);Rect(u,b,3,3,Next(2)==0?0x52703e:0x375540);
            Rect(u,b,2,1,0x91a451);
        }
    }
    void Deck(int c)
    {
        // Loose boards laid over the stone, inside the inset course.
        int x0=L+34,x1=R-34,y0=T+38,y1=B-30;
        Rect(x0-2,y0-1,x1-x0+4,y1-y0+4,Shade(c,-84));Rect(x0,y0,x1-x0,y1-y0,Shade(c,-40));
        for(int y=y0;y<y1;y+=10)for(int x=x0-Next(60);x<x1;){
            int len=64+Next(72),a=Math.Max(x,x0),q=Math.Min(x+len,x1)-a-1,h=Math.Min(9,y1-y),t=Shade(c,Next(13)-6);
            x+=len;
            if(q<2)continue;
            Rect(a,y,q,h,t);Rect(a,y,q,1,Shade(t,15));Rect(a,y+h-1,q,1,Shade(t,-16));
            for(int j=0;j<2;j++)Rect(a+Next(Math.Max(1,q-15)),y+3+j*3,7+Next(8),1,Shade(t,-10));
            Rect(a+2,y+4,2,2,Shade(t,-40));Rect(a+q-4,y+4,2,2,Shade(t,-40));
        }
        Dusk(x0,y0,x1-x0,2,.4);Dusk(x0,y0,2,y1-y0,.3);
    }
    void Niche(int x,int glow)
    {
        for(int j=0;j<30;j++){int w=j<9?(int)Math.Sqrt(196-(9-j)*(9-j)*2):14;Rect(x-w-2,T-34+j,2*w+4,1,0x8a7f62);Rect(x-w,T-34+j,2*w,1,0x17202a);}
        Rect(x-17,T-5,34,5,0x9a8c6a);Rect(x-17,T-5,34,1,0xc9bb8f);Rect(x-17,T-1,34,2,0x3c3a38);
        for(int j=0;j<12;j++){int w=(j<4?j:11-j)/2+1;Rect(x-w,T-21+j,w,1,Shade(glow,46));Rect(x,T-21+j,w,1,Shade(glow,-18));}
        Beam(x-6,T-10,12,5,0xa8824a);
        foreach(int a in new[]{x-13,x+11}){Rect(a,T-11,3,6,0xd8cba6);Rect(a+1,T-14,1,3,0xffd98a);}
        Wash(x,T+3,34,30,glow,.26);
    }
    void Fern(int x,int y,int h)
    {
        Ground(x+1,y,h/2+2,3);
        for(int i=-4;i<=4;i++)for(int j=0;j<h;j++){
            double t=j/(double)h;
            int a=x+(int)(i*3*t),b=y-(int)(h*t*(1.25-t*.6)*(1-Math.Abs(i)*.1));
            Rect(a-(j%3==0?2:0),b,j%3==0?4:2,1,Shade(i<0?0x5d8a56:0x3f6a4a,(int)(t*20)-8));
        }
    }
    void Cart(int x,int y)
    {
        Slant(x-17,y,34,8,13);
        for(int j=0;j<16;j++){int w=17-j/4;Rect(x-w-1,y-19+j,2*w+2,1,Ink);Rect(x-w,y-19+j,2*w,1,Shade(0x5b5f6c,j<2?44:j<9?4:-20));}
        for(int i=0;i<13;i++){int a=x-13+Next(24);Disc(a,y-19-Next(4),4,3,Shade(0xa0603e,Next(50)-30));}
        Rect(x-12,y-17,2,12,0x2d303a);Rect(x+10,y-17,2,12,0x2d303a);
        foreach(int a in new[]{x-9,x+9}){Disc(a,y-2,4,4,Ink);Disc(a,y-2,3,3,0x767c88);Disc(a,y-2,1,1,Ink);}
    }
    void Anvil(int x,int y)
    {
        Slant(x-9,y,18,6,12);
        Rect(x-9,y-10,18,10,Ink);Rect(x-8,y-9,16,9,0x6d4632);Rect(x-8,y-9,16,2,0x9a6a48);
        Rect(x-6,y-15,12,6,Ink);Rect(x-5,y-15,10,5,0x414552);
        Rect(x-15,y-22,30,8,Ink);Rect(x-14,y-21,28,6,0x565c6b);Rect(x-14,y-21,28,2,0xc3cad0);Rect(x+9,y-19,5,3,0x3d414e);
    }
    void Board(int x,int kind)
    {
        // Survey charts and pinned notices.
        Dusk(x-23,T-34,52,32,.3);Beam(x-26,T-37,52,33,0x6d4836);Rect(x-23,T-34,46,27,0xb59a6c);Rect(x-23,T-34,46,1,0xd9c08e);
        for(int j=0;j<4;j++){int a=x-20+j*10;Line(a,T-13-j*2,a+7,T-24-(j+kind)%3*3,0x7a5a44);Line(a+7,T-24-(j+kind)%3*3,a+12,T-15-j,0x7a5a44);}
        Line(x-16,T-29,x+15,T-11,0x9a4334,2);Rect(x+14,T-13,4,4,0xc5533e);
    }

    internal void Interior(Visit visit)
    {
        var hall=visit.Chamber;
        string room=hall.Name;
        bool wood=visit.Temple.Door=="grove",active=visit.Has(hall.Object),still=visit.Hero.Fight.Cleared;
        var s=HallStone.For(visit.Temple.Door);
        if(room is "Mine Lift" or "Survey Office" or "Archive" or "Silent Threshold")Deck(wood?0x4f463b:0x54433f);
        if(room is "Atrium" or "Hall of Offerings" or "Western Shrine" or "Caldera" or "Crown of Roots"){
            for(int i=0;i<720;i++){
                double a=i*Math.PI/360;
                int x=240+(int)(Math.Cos(a)*88),y=145+(int)(Math.Sin(a)*62);
                Rect(x-2,y-1,5,3,Shade(s.Floor,-22));
            }
            for(int i=0;i<720;i++){
                double a=i*Math.PI/360;
                Rect(240+(int)(Math.Cos(a)*88),145+(int)(Math.Sin(a)*62),2,1,Shade(s.Trim,-26));
            }
            for(int i=0;i<12;i++){
                double a=i*Math.PI/6;
                int x=240+(int)(Math.Cos(a)*88),y=145+(int)(Math.Sin(a)*62);
                Disc(x,y,4,3,Shade(s.Floor,-34));Disc(x,y,3,2,Shade(s.Trim,-14));Rect(x-1,y-1,2,1,Shade(s.Trim,36));
            }
        }
        switch(room){
            case "Silent Threshold":
                foreach(int x in Bays)Niche(x,x is 43 or 437?0x86c8a0:0xe0b86a);
                Fern(3,T+22,18);Fern(476,T+22,18);Fern(0,B-5,16);Fern(478,B-6,18);Fern(20,B-3,11);
                break;
            case "Watch of Briars":
                foreach(int x in Bays)Rack(x,0x8a9a90);
                Bramble(0,T+24,15,false);Bramble(478,T+25,16,false);Bramble(6,B-6,17,false);Bramble(470,B-5,19,false);
                Crate(83,T+13,25,11,0x71563f);Barrel(396,T+15,0x6b5038);
                break;
            case "Hall of Offerings":
                foreach(int x in Bays)Niche(x,0x6fd0a4);
                foreach(int x in new[]{85,394})for(int i=0;i<4;i++){int a=x+i*6-9,b=T+9+i%2*4;Ground(a+1,b,4,2);Rect(a-1,b-5-i%3*2,3,6+i%3*2,0xd9ccaa);Rect(a,b-8-i%3*2,1,3,0xffdc90);}
                foreach(int x in new[]{85,394})Wash(x,T+12,30,18,0xffc26a,.24);
                Fern(0,B-5,17);Fern(478,B-5,17);
                break;
            case "Atrium":
                foreach(int x in Bays)Light(x);
                foreach(int x in new[]{8,472})foreach(int y in new[]{T+22,B-8}){Planter(x,y);}
                Wash(240,145,150,100,0xd9f0b8,.12);
                break;
            case "Thorn Labyrinth":
                foreach(var (x,y,r) in new[]{(5,T+24,24),(52,T+13,16),(92,T+9,11),(118,T+11,13),(362,T+11,14),(396,T+9,11),(430,T+13,17),(474,T+25,24),(5,B-5,23),(47,B-3,13),(436,B-3,14),(473,B-6,24)})Bramble(x,y,r,false);
                foreach(int x in new[]{160,322})for(int i=0;i<4;i++)Root(x+i*7-10,T+3+i*3,i%2==0?1:-1,18,0x6b5240);
                break;
            case "Western Shrine":
                foreach(int x in new[]{43,437})Light(x);
                foreach(int x in new[]{125,355})Niche(x,active?0xffc060:0x6fa08e);
                if(visit.Current.North==""){
                    Niche(240,0x9be08a);
                    foreach(int x in new[]{212,268}){Slant(x-5,T+9,10,4,8);Beam(x-5,T-9,10,18,0x7a6a50);Rect(x-7,T-11,14,3,0xa5946c);if(active)Lamp(x,T-14);}
                }
                Fern(2,B-5,17);Fern(476,B-5,17);
                break;
            case "Archive":
                foreach(int x in Bays)Shelf(x);
                foreach(var (x,y) in new[]{(4,T+26),(474,T+26),(8,B-8),(471,B-7)}){
                    Slant(x-9,y,18,6,10);
                    for(int i=0;i<4;i++){int w=17-i*2,a=x-w/2+i%2*2;Rect(a-1,y-5-i*5,w+2,6,Ink);Rect(a,y-4-i*5,w,4,new[]{0x7d4540,0x4d6a5a,0x9a7a48,0x5a4a70}[(i+x)%4]);Rect(a,y-4-i*5,w,1,0xe3d5ac);}
                }
                Slant(82,T+15,24,7,10);Beam(81,T-2,26,9,0x7a5540);Rect(84,T+7,3,8,0x4e3830);Rect(101,T+7,3,8,0x4e3830);
                Rect(86,T-3,14,5,0xe0d2a8);Rect(93,T-3,1,5,0x9a8a66);Lamp(103,T-6);
                break;
            case "Hanging Gardens":
                foreach(int x in Bays)for(int i=-1;i<=1;i++){
                    int a=x+i*19,b=T-15+Math.Abs(i)*-7;
                    Rect(a,Crown,1,b-Crown-3,0xa57c4c);Dusk(a-5,b+3,16,9,.3);
                    Disc(a,b,8,6,Ink);Disc(a,b,7,5,0x93583f);Rect(a-8,b-5,17,4,0xb57a50);Rect(a-8,b-5,17,1,0xdcaa78);
                    for(int k=0;k<9;k++){int u=a+Next(17)-8,v=b-5-Next(6);Disc(u,v,2,2,k%3==0?0xe8a860:Shade(0x4f7a4c,Next(26)-10));}
                    Ivy(a-5,b-2,12+Next(9));Ivy(a+6,b-2,9+Next(8));
                }
                foreach(int x in new[]{10,470})foreach(int y in new[]{T+22,B-8})Planter(x,y);
                Fern(88,T+11,13);Fern(394,T+11,13);
                break;
            case "Crown of Roots":
                foreach(int d in new[]{-1,1}){
                    for(int i=0;i<7;i++)Root(d<0?L:R,T+6+i*17+(i>3?66:0),-d,52-i*4+Next(12),0x6b4c38);
                    Fern(240+d*236,T+34,19);Fern(240+d*234,B-6,20);Fern(240+d*210,B-3,12);
                }
                foreach(int x in new[]{43,437})Light(x);
                Wash(240,60,170,64,0xb9e08a,.14);
                break;
            case "Mine Lift":
                foreach(int x in Bays){Dusk(x-16,T-32,44,34,.25);Wheel(x,T-18,17,0x96603f);Rect(x-1,Crown,2,9,0xb7a184);}
                Cart(8,T+27);Cart(471,B-7);Crate(448,T+19,33,15,0x7a573f);Crate(454,T-2,18,9,0x6b4d3c);Barrel(89,T+13,0x75513a);
                for(int i=0;i<3;i++){Disc(12,B-8-i*2,14-i*2,5,Ink);Disc(12,B-9-i*2,13-i*2,4,Shade(0xa08050,i*9-12));}
                break;
            case "Survey Office":
                for(int i=0;i<4;i++)Board(Bays[i],i);
                foreach(int x in new[]{4,452}){Slant(x,T+27,34,8,12);Beam(x-1,T+8,36,10,0x7d5740);Rect(x+2,T+18,4,9,0x4b352e);Rect(x+28,T+18,4,9,0x4b352e);Rect(x+4,T+6,18,8,0xdcc898);Rect(x+7,T+9,9,1,0x8a6a50);Rect(x+25,T+4,4,7,0xa7afb6);}
                Barrel(88,T+13,0x75513a);for(int i=0;i<4;i++){Rect(83+i*3,T-20+i%2*3,2,15,0xd8c08e);Rect(83+i*3,T-20+i%2*3,2,1,0xfff0c4);}
                Crate(4,B-8,29,13,0x755340);Crate(450,B-8,33,15,0x755340);
                break;
            case "The Anvil":
                foreach(int x in new[]{43,437})Hearth(x,0xe8622c);
                foreach(int x in new[]{125,355})Rack(x,0x99a1a8);
                Anvil(87,T+21);Anvil(394,T+21);Barrel(5,T+32,0x5f4a40,true);Barrel(475,T+32,0x5f4a40,true);
                Crate(2,B-8,32,13,0x6b5050);Crate(449,B-8,34,14,0x6b5050);for(int i=0;i<4;i++)Rect(7+i*6,B-27,4,3,Shade(0xa76a48,i*9));
                break;
            case "Lower Smelter":
                foreach(int x in Bays)Hearth(x,active?0x4b9fb4:0xe8622c,active);
                Channels(active?0x4a93a8:0xe06a2c);
                Barrel(88,T+13,0x5f4a40,true);Barrel(394,T+13,0x5f4a40,true);Crate(23,B-6,28,12,0x6b5050);
                break;
            case "Copper Press":
                foreach(int x in Bays){Dusk(x-18,T-30,46,34,.25);Wheel(x,T-15,x is 43 or 437?21:14,0xa06645);}
                foreach(int x in new[]{4,476}){
                    Slant(x-14,T+32,28,10,16);Beam(x-15,T+18,30,14,0x5b5360);Beam(x-12,T-26,7,46,0x6b5f66);Beam(x+5,T-26,7,46,0x6b5f66);
                    Beam(x-15,T-32,30,11,0x74503f);Beam(x-9,active?T+7:T-9,18,11,0xb0704a);Rect(x-2,T-21,4,active?28:13,0xc0b8b4);
                }
                Crate(4,B-8,30,12,0x8a5c42);Crate(449,B-8,33,13,0x8a5c42);
                for(int i=0;i<5;i++)Rect(8+i*5,B-26-i%2,4,3,Shade(0xc0794c,i*7-10));
                break;
            case "Obsidian Bridge":
                foreach(int x in new[]{43,125,355,437}){Dusk(x-14,T-30,38,32,.25);Wheel(x,T-18,15,0x8d5b42);for(int j=0;j<6;j++)Beam(x+15,Crown+2+j*6,5,6,0x7a6f76);}
                foreach(int x in new[]{L+1,R-24}){
                    // Iron grating carries the walkway over the melt.
                    foreach(var (a,b) in new[]{(T+18,104),(186,B-6)}){
                        Rect(x-1,a-1,25,b-a+2,Ink);
                        for(int y=a;y<b;y++){double w=Math.Sin(y*.21+x)*5;Rect(x,y,23,1,0x8a2c22);Rect(x+4+(int)w,y,12,1,0xd9552a);Rect(x+8+(int)w,y,4,1,0xffb04c);}
                        for(int y=a;y<b;y+=7){Rect(x,y,23,3,0x2b2632);Rect(x,y,23,1,0x6d6470);}
                        for(int i=0;i<23;i+=11){Rect(x+i,a,2,b-a,0x332d3a);Rect(x+i,a,1,b-a,0x776d78);}
                        Wash(x+11,(a+b)/2,40,(b-a)/2+14,0xff6a2a,.3);
                    }
                }
                break;
            case "Caldera":
                foreach(int x in Bays)Hearth(x,still?0x4b9fb4:0xf0602a,still);
                Channels(still?0x4a93a8:0xf0702c);
                // Old heat has split the floor near the walls.
                foreach(var (x,y,d) in new[]{(30,T+44,1),(452,T+40,-1),(28,B-40,1),(450,B-36,-1)}){
                    int u=x,v=y;
                    for(int i=0;i<34;i++){Rect(u,v,3,2,Shade(s.Floor,-60));Rect(u,v,2,1,still?0x3f5f70:0xe0602c);u+=d;if(i%3==0)v+=Next(3)-1;}
                }
                break;
        }
        // Lamps hang on the piers and light the wall and the floor below them.
        foreach(int x in new[]{L+12,86,394,R-12})if(room!="Hanging Gardens" || x is 86 or 394){Lamp(x,Crown+19);Wash(x,T+10,30,16,Gold,.13);}
        // Recessed fittings around the pickup. Shared code draws the item last.
        if(hall.Object!="" && still){
            Ground(243,134,39,14,.4);
            Disc(240,132,36,13,Shade(s.Floor,-50));Disc(240,130,35,12,Shade(s.Trim,-24));Disc(240,129,34,11,Shade(s.Trim,8));Disc(240,130,31,10,Shade(s.Floor,-16));
            switch(hall.Object){
                case "Heavy switch":
                    Beam(208,123,64,15,0x614145);
                    Beam(211,active?124:113,58,12,active?0x4a8878:0xaf703f);
                    break;
                case "Chain":
                    for(int i=0;i<8;i++)Beam(208+i*8,121+i%2*3,10,8,0x746571);
                    break;
                case "Water release":
                    Wheel(215,120,14,0xa76e45);Wheel(265,120,14,0xa76e45);
                    Beam(219,130,42,8,active?0x478787:0x694249);break;
                case "Fountain":
                    Disc(240,124,28,10,0x488494);Disc(240,121,22,7,0x63b0ad);break;
                case "Thorns":
                    if(!active)for(int i=0;i<8;i++)Ivy(210+Next(60),108,25);
                    break;
                case "Inscription":
                    Masonry(209,101,62,30,0x5c5654);
                    for(int i=0;i<5;i++)Rect(213,106+i*5,54,1,0xc9a66f);
                    break;
                case "West brazier":case "East brazier":
                    for(int d=-1;d<=1;d+=2){
                        Beam(235+d*26,111,10,22,0x765448);
                        if(active)Lamp(240+d*26,104);
                    }
                    break;
            }
            Wash(240,125,60,40,wood?0x67e2a9:0xffa948,.15);
        }
    }
    void Light(int x)
    {
        // Tall window with a pool of day under it.
        Dusk(x-9,T-34,28,32,.3);Rect(x-12,T-37,24,33,Ink);Rect(x-11,T-36,22,31,0x7d7456);Rect(x-11,T-36,22,1,0xc4b98a);Rect(x-8,T-33,16,26,0x20343a);
        for(int i=0;i<2;i++)for(int j=0;j<3;j++){Rect(x-7+i*8,T-32+j*8,7,7,Shade(0x9cc48e,14-j*14));Rect(x-7+i*8,T-32+j*8,7,1,0xe2f2b8);}
        Rect(x-14,T-5,28,3,0xa79a70);Rect(x-14,T-2,28,1,0x3c3a30);
        Wash(x+13,T+32,30,24,0xd6f0a8,.22);
    }
    void Planter(int x,int y)
    {
        for(int i=0;i<11;i++){int a=x+Next(30)-15,b=y-13-Next(11);Disc(a,b,6,5,0x1c2f2d);Disc(a,b-1,5,4,Shade(0x46714c,Next(24)-10));Rect(a-2,b-4,4,1,0x86ab62);if(i%4==0)Rect(a,b-3,3,3,0xf0b46c);}
        Slant(x-16,y,33,7,12);Rect(x-17,y-12,35,13,Ink);Rect(x-16,y-11,33,11,0x5f6254);Rect(x-16,y-11,33,3,0x8d8f70);Rect(x-16,y-2,33,2,0x3c4240);
        for(int i=-9;i<16;i+=11)Rect(x+i,y-8,1,6,0x41463f);
    }
    void Shelf(int x)
    {
        Dusk(x+27,T-34,6,38,.4);Rect(x-29,T-39,58,43,Ink);Rect(x-28,T-38,56,41,0x4b3330);
        for(int j=0;j<3;j++){
            int y=T-27+j*13;
            for(int a=x-26;a<x+22;){
                int w=3+Next(3),h=7+Next(4),c=new[]{0x8a4640,0x4b6c5c,0xa07c46,0x54507a,0x6b4a3a}[Next(5)];
                if(Next(9)==0){a+=5;continue;}
                Rect(a,y-h,w,h,c);Rect(a,y-h,1,h,Shade(c,30));Rect(a+w-1,y-h,1,h,Shade(c,-34));Rect(a+1,y-h+2,w-2,1,0xd8b878);
                a+=w;
            }
            Rect(x-28,y,56,3,0x8a6046);Rect(x-28,y,56,1,0xb98a62);Dusk(x-27,y+3,54,2,.5);
        }
        Rect(x-29,T-40,58,3,0x94684c);Rect(x-29,T-40,58,1,0xc89a70);Rect(x-29,T-38,3,42,0x7d563f);Rect(x+26,T-38,3,42,0x5a3d30);
        Dusk(x-28,T+4,60,5,.45);
    }
}
