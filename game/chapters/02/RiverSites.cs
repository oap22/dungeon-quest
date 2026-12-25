using System;

// Set pieces that give each road of the river lands a place to remember.
internal sealed partial class RiverPaint
{
    void Pillar(int x,int y,int w,int h,int c,bool broken=false)
    {
        Slant(x,y,w,w/2,Math.Min(26,h/2));
        for(int j=0;j<h;j++){
            int cut=broken && j>h-7?(j-h+7)*w/9:0;
            Rect(x-1,y-j,w+2-cut,1,Ink);
            Rect(x,y-j,Math.Max(0,w/3-cut/2),1,Shade(c,28));Rect(x+w/3,y-j,Math.Max(0,w/3-cut/3),1,c);Rect(x+w*2/3,y-j,Math.Max(0,w-w*2/3-cut),1,Shade(c,-32));
            if(j%13==0)Rect(x,y-j,Math.Max(0,w-cut),1,Shade(c,-52));
        }
        Rect(x-3,y-5,w+6,6,Ink);Rect(x-2,y-5,w+4,5,Shade(c,-8));Rect(x-2,y-5,w+4,1,Shade(c,40));
        if(!broken){Rect(x-4,y-h-4,w+8,7,Ink);Rect(x-3,y-h-3,w+6,5,Shade(c,10));Rect(x-3,y-h-3,w+6,1,Shade(c,52));}
        for(int i=0;i<w/3;i++)Rect(x+Next(w-3),y-2-Next(h-10),4,2,Shade(0x4a6a48,Next(24)-8));
    }
    void Runes(int x,int y,int w,int h)
    {
        // Standing stone with a carved mark.
        Slant(x-w/2,y,w,7,17);
        for(int j=0;j<h;j++){
            int half=w/2-(j>h-9?(j-h+9)*w/26:0)+(j*3+x)%7/6;
            Rect(x-half-1,y-j,2*half+2,1,Ink);Rect(x-half,y-j,half,1,Shade(0x748076,j>h-6?40:14));Rect(x,y-j,half,1,Shade(0x748076,-26));
        }
        int glow=blight?0xc07ad0:0x7fe0b4;
        Rect(x-1,y-h+12,2,14,glow);Rect(x-5,y-h+15,10,2,glow);Rect(x-4,y-h+21,3,2,glow);Rect(x+2,y-h+21,3,2,glow);
        for(int i=0;i<4;i++)Rect(x-w/2+Next(w-4),y-2-Next(8),5,2,0x567650);
        Wash(x,y-h/2,22,24,glow,.2);
    }
    void Fence(int x,int y,int w)
    {
        for(int i=0;i<=w;i+=14){Dusk(x+i+3,y,8,3,.35);Rect(x+i-1,y-15,5,16,Ink);Rect(x+i,y-14,3,14,0x7d5a44);Rect(x+i,y-14,1,14,0xb58a64);}
        foreach(int b in new[]{y-12,y-6}){Rect(x-3,b-1,w+9,4,Ink);Rect(x-2,b,w+7,2,0x8a644a);Rect(x-2,b,w+7,1,0xbc9068);}
    }
    void Bench(int x,int y)
    {
        Slant(x,y,30,6,9);Rect(x+2,y-7,3,8,0x4c342e);Rect(x+25,y-7,3,8,0x4c342e);
        Beam(x-1,y-10,32,5,0x8c6146);Beam(x-1,y-20,32,5,0x7a523d);Rect(x+2,y-16,2,7,0x4c342e);Rect(x+26,y-16,2,7,0x4c342e);
    }
    void Well(int x,int y)
    {
        Slant(x-17,y+3,34,12,18);
        Disc(x,y-2,18,9,Ink);Disc(x,y-3,17,8,0x5d5a5c);Rect(x-17,y-13,35,10,0x6f6a69);
        for(int i=0;i<4;i++)Rect(x-15+i*9,y-11+i%2*4,7,3,0x8a837d);
        Disc(x,y-13,17,7,0xa39a8c);Disc(x,y-13,12,5,Ink);Disc(x+1,y-12,9,3,0x3c6478);
        foreach(int a in new[]{x-15,x+12}){Rect(a-1,y-42,5,31,Ink);Rect(a,y-41,3,29,0x7d563f);Rect(a,y-41,1,29,0xb0805a);}
        for(int j=0;j<13;j++){Rect(x-22+j,y-56+13-j,44-2*j,1,j%4==0?0x4b2f30:0x8a5140);Rect(x-22+j,y-56+13-j,3,1,0xc08460);}
        Rect(x-22,y-43,44,2,Ink);Rect(x-1,y-41,1,22,0xc6a878);Rect(x-3,y-22,6,6,0x6d4c3a);Rect(x-3,y-22,6,1,0xb18560);
    }
    void Pond(int x,int y,int w,int h)
    {
        for(int j=-h;j<=h;j++)for(int i=-w;i<=w;i++){
            float d=i*i/(float)(w*w)+j*j/(float)(h*h)+.22f*Noise(x+i,y+j,12);
            if(d>1)continue;
            float wave=Noise((x+i)*.4f,(y+j)*2,8);
            Rect(x+i,y+j,1,1,d>.88f?j<0?0x2b3436:0x6e7a62:d>.76f?0x375a5e:wave>.4f?0x6a9aa0:wave<-.4f?0x3b6470:0x487882);
        }
        for(int i=0;i<5;i++){int a=x+Next(w)-w/2,b=y+Next(h)-h/2;Disc(a,b,4,2,0x2f4f3c);Disc(a,b-1,3,1,0x6f9a56);if(i%2==0)Rect(a-1,b-3,2,2,0xf0b8c0);}
        for(int i=0;i<9;i++){int a=x-w+Next(8)+i%2*(2*w-9),b=y+Next(h*2)-h;for(int k=0;k<3;k++){int t=8+Next(9);Rect(a+k*2,b-t,1,t,0x6b8650);if(k==1)Rect(a+k*2,b-t-1,2,5,0x7d5238);}Note(a-3,b-16,12,11,a,b-5,0);}
    }
    void Tent(int x,int y)
    {
        Slant(x-25,y,50,14,18);
        for(int j=0;j<34;j++){
            int half=25*(34-j)/34+1;
            Rect(x-half-1,y-j,2*half+2,1,Ink);Rect(x-half,y-j,half,1,Shade(0xa8875e,j%9==0?-14:14));Rect(x,y-j,half,1,Shade(0xa8875e,j%9==0?-52:-34));
        }
        for(int j=0;j<21;j++){int half=7*(21-j)/21;Rect(x-half,y-j,2*half+1,1,0x241c26);}
        Rect(x-1,y-39,2,7,0x6d4a38);
    }
    void Fire(int x,int y)
    {
        Wash(x,y,46,30,0xff9a3c,.4);
        for(int i=0;i<9;i++){double a=i*.698;int u=x+(int)(Math.Cos(a)*11),v=y+(int)(Math.Sin(a)*5);Disc(u,v,3,2,Ink);Rect(u-2,v-1,4,2,0x857a7c);}
        Line(x-6,y+1,x+6,y-3,0x4b3029,3);Line(x-6,y-3,x+6,y+1,0x6a4433,3);
        for(int i=-4;i<=4;i++){int h=12-Math.Abs(i)*2+i%2*2;Rect(x+i,y-h,1,h,0xe8642c);Rect(x+i,y-h*2/3,1,h*2/3,0xffa840);if(Math.Abs(i)<3)Rect(x+i,y-h/3,1,h/3,0xfff0a8);}
    }
    void Wagon(int x,int y)
    {
        Slant(x-24,y,48,11,16);
        Beam(x-24,y-20,48,13,0x7d543e);Rect(x-24,y-24,48,5,Ink);Rect(x-23,y-23,46,3,0xa47350);
        for(int i=0;i<4;i++){Disc(x-15+i*10,y-25,6,5,Ink);Disc(x-15+i*10,y-26,5,4,i%2==0?0xa58c5c:0x8d7050);Rect(x-18+i*10,y-29,4,1,0xd9c08a);}
        foreach(int a in new[]{x-14,x+14}){Disc(a,y-5,8,8,Ink);Disc(a,y-5,7,7,0x9a6c4a);Disc(a,y-5,5,5,0x2a2029);Line(a-5,y-5,a+5,y-5,0x9a6c4a,1);Line(a,y-10,a,y,0x9a6c4a,1);Disc(a,y-5,1,1,0xd5a16c);}
        Line(x+24,y-9,x+40,y-3,Ink,3);Line(x+24,y-10,x+40,y-4,0x8a5f45,2);
    }
    void Timber(int x,int y)
    {
        Slant(x,y,46,9,14);
        for(int r=0;r<3;r++)for(int i=0;i<5-r;i++){int a=x+5+i*9+r*4,b=y-5-r*8;Disc(a,b,5,5,Ink);Disc(a,b,4,4,Shade(0xb08258,Next(17)-8));Disc(a,b,2,2,0x8a6042);Rect(a-2,b-3,3,1,0xdcb482);}
    }
    void Rails(int x,int y,int w)
    {
        // A gravel bed, sleepers with a dark right end, and two rails. Fallen stone covers both ends.
        for(int i=0;i<w*2;i++){int a=x-3+Next(w+4),b=y-4+Next(20);Rect(a,b,3,2,Shade(0x574f58,Next(26)-16));Rect(a,b,2,1,Shade(0x6e6570,Next(18)-6));}
        for(int i=2;i<w-3;i+=8){Dusk(x+i+1,y+12,6,2,.5);Rect(x+i-1,y-3,7,16,0x2a2026);Rect(x+i,y-2,5,14,0x5f4438);Rect(x+i,y-2,5,1,0x8f6a52);Rect(x+i,y-2,1,14,0x7d5a46);Rect(x+i+4,y-1,1,13,0x412f2c);}
        foreach(int b in new[]{y+1,y+8}){Dusk(x,b+2,w,1,.55);Rect(x,b,w,2,0x343844);Rect(x,b,w,1,0xa4aab2);for(int i=4;i<w;i+=8)Rect(x+i,b,1,1,0x5c6270);}
        foreach(var (a,b,r) in new[]{(x-2,y+3,6),(x+3,y+14,7),(x-6,y+11,5),(x+w+1,y+5,5),(x+w-3,y+15,7),(x+w+6,y+12,4)})Stone(a,b,r,Math.Max(3,r/2+1),Math.Max(2,r/2),a%3-1,Shade(dawn?0x8a8080:0x756b78,Next(17)-9));
    }
    /// <summary>The floor of a side bay lies in the shade of its upper and left walls.</summary>
    void Bay(int x,int y,int w,int h)
    {
        for(int b=0;b<h;b++)for(int a=0;a<w;a++){
            if(solid[Math.Clamp(y+b,0,height-1)*width+Math.Clamp(x+a,0,width-1)])continue;
            int near=Math.Min(b,a)+(int)(4*Noise(x+a,y+b,9));
            if(near<17)Dim(x+a,y+b,near<8?.5:.28);
        }
    }
    void LampPost(int x,int y,int side)
    {
        Ground(x+3,y+1,9,3,.55);Slant(x-1,y,5,5,17,.36);
        Rect(x-3,y-5,9,6,Ink);Stone(x+1,y+1,4,2,3,0,0x756b78);
        Beam(x-1,y-46,5,45,0x6d4a3a);
        Beam(side<0?x-13:x-3,y-46,19,5,0x7d5844);
        Line(x+1,y-34,x+1+side*8,y-42,Ink,3);Line(x+1,y-34,x+1+side*8,y-42,0x8a644c,1);
        Lamp(x+1+side*11,y-27);
    }
    void Garden(int x,int y,int w)
    {
        Rect(x-2,y-2,w+4,34,0x3a2c2c);Rect(x,y,w,30,0x5a4236);
        for(int j=0;j<3;j++){
            Rect(x,y+3+j*10,w,3,0x48332d);Rect(x,y+2+j*10,w,1,0x7d5c48);
            for(int i=4;i<w-3;i+=8){int c=j==1?0xc05a48:j==0?0x7aa050:0xb39650;Disc(x+i,y+4+j*10,3,3,0x2c4634);Disc(x+i,y+3+j*10,2,2,c);Rect(x+i-1,y+1+j*10,2,1,Shade(c,50));}
        }
    }

    void Landmarks(string area)
    {
        switch(area){
            case "mossroad":
                // The forest took the old north lane and the house that stood there.
                Ruin(410,182,relieved);
                foreach(var (x,w,h) in new[]{(124,40,22),(166,32,14),(200,34,26)}){Slant(x,208,w,6,12);Masonry(x,208-h,w,h,0x626e66,9);for(int i=0;i<w/6;i++){int a=x+Next(w-4);Disc(a,208-h,5,2,0x47694a);Rect(a-3,206-h,5,1,0x86a562);}}
                Fern(120,212,13);Fern(238,212,14);Mushrooms(184,212);
                Pond(410,486,44,21);Fallen(372,462,58);Fern(452,470,16);Fern(364,478,14);
                Fence(560,206,84);
                DoorTrunk((int)Visit.DoorTree.X,(int)Visit.DoorTree.Y-3);
                break;
            case "deepwood":
                // The hollow giant in the west and a cold camp in the east.
                Ruin(620,212,relieved);Ruin(214,212,relieved,-1);
                Elder(56,308);Tent(772,240);Fire(748,268);Fallen(748,310,46);Crate(728,226,14,10,0x7d5a44);
                Mushrooms(98,302);Mushrooms(20,314);Fern(104,214,17);
                break;
            case "grove":
                // Six stones stand around the last crossing. All of them face the temple.
                foreach(var (x,y,h) in new[]{(262,222,40),(254,270,46),(558,222,42),(566,270,44)})Runes(x,y,19,h);
                foreach(int x in new[]{316,504}){Mushrooms(x,196);Fern(x-20,190,16);Fern(x+22,190,16);}
                Wash(410,120,60,80,0x7ce0b8,.14);
                break;
            case "crossroads":
                Wagon(238,206);Crate(268,206,17,11,0x8a6040);Barrel(196,206,0x7d5638);
                Milestone(536,210);
                break;
            case "pass":
                // A wayside shrine fills the blind lane. The ropeway runs over the ridge.
                Pillar(384,70,10,38,0x857a80);Pillar(426,70,10,38,0x857a80);
                Rect(378,22,66,11,Ink);Rect(379,23,64,9,0x8f8488);Rect(379,23,64,2,0xc4b8b4);Rect(396,33,28,38,0x2a2432);
                Disc(410,52,8,9,0xb8854a);Disc(409,51,6,7,0xe0b468);Rect(408,45,3,14,0x80552f);Rect(403,50,13,2,0x80552f);
                Rect(396,68,28,5,0x9a8e90);foreach(int x in new[]{390,428}){Rect(x,64,4,8,0xd8ccac);Rect(x+1,60,2,4,0xffd070);}
                Wash(410,74,44,28,0xffc060,.28);
                Line(0,30,236,64,Ink,2);Line(0,29,236,63,0x8a7a78);Line(236,63,360,30,Ink,2);Line(236,62,360,29,0x8a7a78);
                Slant(222,176,22,8,26);Beam(228,58,10,118,0x6a4a40);Beam(213,60,40,8,0x8a644c);Line(230,92,216,70,Ink,5);Line(230,92,216,70,0x8a644c,3);Line(236,92,250,70,Ink,5);Line(236,92,250,70,0x8a644c,3);Lamp(246,86);
                Rect(118,49,2,14,Ink);Beam(104,62,30,18,0x7d543e);Disc(119,62,12,4,0xa0603e);
                Fence(366,436,86);Milestone(300,190);Barrel(560,206,0x7d5638);Crate(572,206,22,12,0x8a6040);
                break;
            case "ironhaven":
                Bay(556,340,160,74);Rails(570,382,54);Cart(596,393);Timber(640,402);Crate(700,398,24,14,0x7d5a44);
                Bench(300,206);Fence(366,442,86);
                break;
            case "elderhollow":
                Ground(20,263,19,4,.45);Bench(2,263);Well(58,258);Garden(20,284,68);Fence(18,330,74);
                Barrel(302,212,0x7d5638,true);Barrel(316,214,0x8a6040);Crate(324,208,18,11,0x8a6040);
                Fence(366,444,86);LostHouse();
                break;
            case "mines":
                Bay(20,190,84,122);Timber(28,238);Rails(30,262,50);Cart(56,273);Crate(40,302,26,14,0x7d5a44);
                Bay(716,190,96,122);foreach(var (x,y,r) in new[]{(740,232,13),(764,228,16),(786,236,11),(752,300,12),(780,302,14)})Boulder(x,y,r);Rails(744,262,50);Cart(768,273);
                LampPost(94,236,-1);LampPost(728,236,1);
                break;
            case "thorncourt":
                foreach(var (x,y,r) in new[]{(318,186,18),(500,186,19),(262,212,14),(560,212,15),(160,212,12),(660,212,12),(270,330,15),(552,332,15),(388,470,20),(432,472,21)})Bramble(x,y,r);
                Runes(410,488,24,46);
                break;
            case "crucible":
                Masonry(574,132,96,78,0x6a4a4a,9);Slant(574,210,96,20,24);
                for(int i=0;i<3;i++){Masonry(584+i*30,92+i*8,18,46,0x5a4248,7);Rect(581+i*30,88+i*8,24,6,Ink);Rect(582+i*30,89+i*8,22,3,0x8a6a62);}
                Rect(600,164,44,46,Ink);for(int i=0;i<20;i++){int h=10+Next(24);Rect(602+i*2,208-h,2,h,0xc84a24);Rect(602+i*2,208-h/2,2,h/2,0xffb04c);}
                Rect(596,158,52,6,0x8a6a62);Wash(622,214,80,46,0xff7a30,.42);
                Fence(366,446,86);Crate(684,212,26,14,0x6d5a5c);Barrel(556,212,0x5f4a40);
                break;
        }
    }
    void Milestone(int x,int y)
    {
        Slant(x-6,y,13,5,9);
        for(int j=0;j<18;j++){int h=j>13?(j-13):0;Rect(x-7+h,y-j,15-2*h,1,Ink);Rect(x-6+h,y-j,7-h,1,0xa59a8c);Rect(x+1,y-j,6-h,1,0x6e6664);}
        Rect(x-3,y-13,6,1,0x4c4648);Rect(x-3,y-10,6,1,0x4c4648);Rect(x-2,y-7,4,1,0x4c4648);
    }
    void Elder(int x,int y)
    {
        Ground(x+16,y+2,58,12,.55);
        raised=true;
        for(int j=0;j<92;j++){
            int flare=j<20?(20-j)*(20-j)/16:j>70?(j-70)/2:0,half=20+flare+(j/7)%2;
            for(int i=-half-1;i<=half+1;i++){
                if(x+i>99)continue;
                int c=Math.Abs(i)>half?Ink:Shade(0x6b4c3c,(i<-half/2?26:i<half/3?0:-30)+((i*3+j/9)%7==0?-22:0));
                Rect(x+i,y-j,1,1,c);
            }
        }
        for(int j=0;j<42;j++){int half=j<30?11:(int)Math.Sqrt(Math.Max(0,122-(j-30)*(j-30)));Rect(x-half-2,y-j,2*half+4,1,0x3a2824);Rect(x-half,y-j,2*half,1,0x15131f);}
        Oak(x-8,y-48,106,0,true);
        raised=false;
        Wash(x,y-12,24,22,0x5ad8b0,.42);
        for(int i=0;i<4;i++)Mushrooms(x-28+i*18,y+4);
    }
}
