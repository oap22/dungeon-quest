using System;

internal sealed partial class RiverPaint
{
    void Window(int x,int y,int w,int h,bool lit)
    {
        Beam(x-3,y-3,w+6,h+7,0x573835);
        Rect(x,y,w,h,Ink);
        for(int a=1;a<w-3;a+=6)for(int b=1;b<h-3;b+=9){
            Rect(x+a,y+b,5,8,lit?0xe98a4b:0x47505d);
            Rect(x+a,y+b+3,5,5,lit?0xffcf79:0x60737b);
            Rect(x+a,y+b,5,1,lit?0xad5140:0x313746);
        }
        Beam(x-5,y+h,w+10,5,0x865744);
        if(lit)Wash(x+w/2,y+h/2,w+12,h+16,Gold,.24);
    }

    // Split shakes overlap in courses, with damp seams and broken lower edges.
    void Shakes(int x,int y,int w,int rows,int inset,int color)
    {
        for(int i=0;i<rows;i++){
            int off=i*inset,b=y-i*8;
            for(int a=x+off;a<x+w-off;){
                int len=Math.Min(8+Next(8),x+w-off-a);
                int c=Shade(color,Next(27)-14+i*2);
                int lip=Next(3);
                Rect(a,b,len,12+lip,Ink);
                Rect(a+1,b,len-1,10+lip,c);
                Rect(a+1,b+9+lip,len-2,1,Shade(c,40));
                Rect(a+2,b+3,1,6,Shade(c,20));
                if(Next(4)==0)Rect(a+1,b+4,2,7,0x66824a);
                a+=len;
            }
        }
        Beam(x-2+rows*inset,y-rows*8+4,w+4-2*rows*inset,7,0x784e39);
    }
    void Gable(int x,int y,int w,int h)
    {
        for(int j=0;j<h;j++){
            int r=w*j/h;
            Rect(x-r,y+j,r*2,1,j%7==0?Ink:j%7==1?0xa1704c:0x704533);
        }
        for(int d=-1;d<=1;d+=2){
            Line(x-5,y,x+d*w-5,y+h,Ink,10);
            Line(x-4,y,x+d*w-4,y+h,0x88533b,7);
            Line(x-3,y,x+d*w-3,y+h,0xd8995c,2);
            Line(x,y+h-16,x+d*25,y+h,Ink,4);
        }
        Beam(x-4,y-4,9,h+10,0x583234);
        Beam(x-w-6,y+h,2*w+12,8,0x744535);
    }
    void Elderhollow()
    {
        // Inn with a projecting gable and a sheltered timber gallery.
        Slant(118,214,162,34,38);
        Masonry(122,144,154,70,0x585154);
        for(int j=0;j<9;j++)Beam(124,121+j*9,150,10,0x674138);
        for(int x=128;x<280;x+=46)Beam(x,125,9,82,0x53312b);
        Window(144,163,24,18,true);Window(190,163,24,18,true);
        for(int i=0;i<3;i++)Beam(120-i*3,198+i*6,160+i*6,7,0x845443);
        Beam(231,153,34,50,0x3f2a2f);
        for(int j=0;j<4;j++)Beam(235+j*7,158,8,44,0x78503c);
        Rect(254,182,3,3,Gold);
        for(int j=0;j<3;j++)Beam(227-j*2,203+j*5,42+j*4,6,0x936849);
        Masonry(142,28,25,64,0x524649,8);Beam(139,23,31,9,0x685954);
        Shakes(109,119,178,10,4,0x684539);
        Shakes(112,144,169,3,4,0x4c5343);
        Gable(247,65,42,80);Window(238,113,18,18,true);
        for(int x=122;x<280;x+=52){
            Beam(x,151,9,53,0x563434);
            Line(x+3,169,x+16,155,Ink,4);Line(x+3,169,x+16,155,0x955b3d,2);
        }
        Lamp(221,173);Lamp(273,173);
        // Apothecary with a low extension that fits the shared bottle shelf.
        Slant(459,216,68,14,24);Slant(545,213,144,34,38);
        for(int i=0;i<10;i++)Beam(548,124+8*i,138,9,0x614239);
        Beam(545,201,144,12,0x534646);
        Window(563,161,36,27,true);Window(627,164,42,18,relieved);
        Shakes(530,133,170,9,6,0x3a5550);
        Gable(618,41,49,100);Window(606,103,24,18,true);
        Beam(459,157,9,59,0x754632);Beam(527,157,9,59,0x754632);
        Shakes(450,153,109,4,4,0x87583c);
        Lamp(540,180);
        for(int i=0;i<13;i++)Fern(556+i*10,214,6+Next(7));
        if(relieved){
            for(int i=0;i<16;i++){
                int x=551+i*9,y=198-Next(6);
                Disc(x,y,3,3,0xa34f53);Rect(x-1,y-2,3,2,0xffce79);
            }
        }
        // Basket market on the near bank. Keep the entire apron above y=341 free.
        Slant(243,412,102,34,28);
        Beam(244,357,9,56,0x754433);Beam(335,357,9,56,0x754433);
        Beam(243,389,102,23,0x744836);
        for(int i=0;i<4;i++){
            int x=257+i*24;
            Disc(x,390,11,7,0xb27a43);Disc(x,388,10,5,Ink);
            for(int j=0;j<11;j++)Disc(x+Next(15)-7,384+Next(7),2,2,Shade(i%2==0?0xb64436:0x95b24b,Next(41)-20));
        }
        for(int i=0;i<10;i++){
            int x=234+i*12,y=343+(int)(5*Math.Sin(i*.35));
            Beam(x,y,13,24,i%2==0?0x38726b:0xc29860);
            Disc(x+6,y+23,6,4,i%2==0?0x39665d:0xa3764b);
        }
        Lamp(239,379);
    }

    void Ironhaven()
    {
        // Stone bunkhouse with a flat, iron-bound parapet and inset porch.
        Slant(122,212,234,34,36);
        Masonry(122,111,154,100,0x64545a);
        Masonry(277,100,78,80,0x544655);
        for(int j=0;j<5;j++)Beam(114,75+j*11,167,12,0x414154);
        for(int i=0;i<6;i++)Beam(119+i*31,71,7,64,0x615561);
        Beam(111,129,173,11,0x453239);
        Masonry(131,58,32,62,0x53434a);Beam(128,54,38,9,0x302937);
        Window(147,155,42,18,true);Window(299,130,30,18,true);
        Beam(211,143,54,66,0x403440);
        for(int j=0;j<5;j++)Beam(218+j*8,151,9,57,0x744436);
        for(int j=0;j<2;j++)Beam(217,165+j*27,43,6,0x433238);
        for(int j=0;j<3;j++)Beam(211-j*3,203+j*4,54+j*6,5,0x736368);
        Lamp(202,166);Lamp(271,166);
        // Forge. Staggered stacks feed a stepped furnace over the smith's anvil.
        Slant(464,181,92,20,26);Slant(542,216,162,36,38);
        Masonry(542,116,162,100,0x56414a);
        for(int j=0;j<3;j++){
            int x=551+j*49,y=34+j*21;
            Masonry(x,y,35,120-j*20,0x594147,8);
            for(int i=0;i<3;i++)Beam(x-3,y+24*i,41,7,0x3a3441);
            Beam(x-5,y-6,45,9,0x66525a);Rect(x,y-5,35,3,Ink);
        }
        Beam(534,139,174,11,0x443648);
        for(int i=0;i<4;i++)Masonry(468+i*6,133-i*10,73-i*12,10,0x634850);
        Masonry(464,141,92,40,0x59434a);
        Beam(475,146,51,32,0x351f2a);
        for(int j=0;j<21;j++){
            int h=4+Next(16);
            Rect(480+j*2,174-h,2,h,0xef5424);
            Rect(480+j*2,174-h/2,2,h/2,Gold);
        }
        Wash(500,175,64,44,0xff6423,.48);
        for(int i=0;i<2;i++){
            int x=565+i*67;
            Window(x,165,42,18,relieved);
            for(int j=0;j<4;j++)Beam(x+j*12,199,14,10,0x59606a);
        }
        if(relieved){
            Beam(548,198,134,12,0x513c36);
            for(int i=0;i<8;i++){
                int x=554+i*15;
                Beam(x,193,15,8,0x925d3e);Beam(x+4,188,10,7,0xbb8058);
            }
        }
        // Ore weighing station, open truss and chain sling.
        Masonry(233,346,124,80,0x39343d);
        Beam(240,353,110,10,0x594145);
        for(int d=-1;d<=1;d+=2){
            Beam(290+d*45,348,11,69,0x56404a);
            Line(294+d*44,385,294+d*18,360,Ink,6);
            Line(294+d*44,385,294+d*18,360,0x986045,3);
            Line(294,357,294+d*24,393,Ink,2);
        }
        for(int i=0;i<17;i++)Disc(278+Next(34),393-Next(10),5,4,Shade(0x965546,Next(57)-28));
        for(int i=0;i<3;i++)Beam(267+3*i,391+6*i,55-6*i,7,0x514653);
        Lamp(344,372);
    }
}
