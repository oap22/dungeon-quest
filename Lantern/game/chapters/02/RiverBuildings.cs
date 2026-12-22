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
        // Grocer on the near bank. Keep the entire apron above y=341 free.
        Grocer(294,412);
        Lamp(239,379);
    }
    // Same build as the Willowbrook stalls, under the green cloth of the Weald.
    void Grocer(int x,int y)
    {
        const int half=51;
        Slant(x-half,y,half*2,18,28);
        Ground(x+2,y+1,half+5,5,.5);
        // Shelter behind the counter, with a shelf of jars.
        Rect(x-half+2,y-56,half*2-4,42,0x1d1624);
        for(int i=0;i<12;i++)Rect(x-half+4+i*8,y-52,7,32,i%2==0?0x2c2030:0x271c2b);
        Rect(x-half+4,y-42,half*2-8,2,0x5b3b30);
        for(int i=0;i<11;i++){
            int a=x-half+8+i*8,h=3+i*7%4;
            Rect(a,y-42-h,4,h,i%3==0?0x6f8a86:i%3==1?0x8a5a3c:0x7a6a4c);Rect(a,y-42-h,1,h,0xb9ae98);
        }
        // Counter: a lit ledge over upright boards.
        Rect(x-half,y-17,half*2,17,0x2b1b20);
        for(int a=x-half+1,i=0;a<x+half-1;a+=7,i++){
            int w=Math.Min(6,x+half-1-a);
            Rect(a,y-15,w,14,i%3==0?0x7a4c34:i%3==1?0x84543a:0x6f4430);Rect(a,y-15,1,14,0xa8714a);
        }
        for(int j=0;j<3;j++)Dusk(x-half+1,y-13+j,half*2-2,1,.42-j*.12);
        Rect(x-half-2,y-18,half*2+4,5,0x2b1b20);Rect(x-half-1,y-17,half*2+2,3,0xb07a4a);Rect(x-half-1,y-17,half*2+2,1,0xe8b87c);
        string[] goods={"loaf","apple","cabbage","carrot"};
        for(int k=0;k<4;k++)Goods(x-half+7+k*23,y-17,goods[k]);
        // Posts and awning come last, in front of the shelter.
        foreach(int a in new[]{x-half,x+half-4}){Rect(a-1,y-54,6,54,0x2b1b20);Rect(a,y-54,4,53,0x7a4c34);Rect(a,y-54,1,53,0xc08a55);}
        const int rows=20,folds=13;
        for(int j=0;j<rows;j++){
            int wide=half-1+j*5/rows;
            for(int i=-wide;i<=wide;i++){
                float place=(i+wide)*(float)folds/(wide*2+1);
                int stripe=(int)place;
                bool green=stripe%2==0;
                // Each stripe hangs in a small round fold.
                if(j>=rows-3 && Math.Abs(place-stripe-.5f)>.38f-(rows-1-j)*.12f)continue;
                Rect(x+i,y-70+j,1,1,j==0?0x2b1b20:j<3?green?0x5aa394:0xfff0cc:j>=rows-6?green?0x28554f:0xc9ae84:green?0x38726b:0xefd9a6);
            }
        }
        Rect(x-half,y-72,half*2,3,0x2b1b20);Rect(x-half+1,y-72,half*2-2,2,0xb07a4a);Rect(x-half+1,y-72,half*2-2,1,0xe8b87c);
        for(int j=0;j<4;j++)Dusk(x-half+4,y-50+j,half*2-8,1,.5-j*.1);
    }
    // An open crate 19 wide. The back is higher, so the goods face the street.
    void Goods(int x,int y,string goods)
    {
        Rect(x-1,y-19,20,20,0x2b1b20);Rect(x,y-18,18,2,0x96694a);Rect(x,y-16,18,12,0x3a2526);
        void Row(int step,int count,int shift,int b,Action<int,int,int> draw){for(int i=0;i<count;i++)draw(x+shift+i*step,b,i+b);}
        void Loaf(int a,int b,int i)
        {
            Disc(a,b,5,3,0x5b2f1f);Disc(a,b-1,4,2,0xc57a34);Rect(a-3,b-3,5,1,0xf0b765);
            foreach(int c in new[]{-2,1})Rect(a+c,b-2,1,2,0xf7d9a0);
        }
        void Apple(int a,int b,int i)
        {
            bool green=i%4==0;
            Disc(a,b,3,3,0x4d1420);Rect(a-2,b-1,5,3,green?0x9fae3c:0xc8322e);Rect(a-1,b-2,3,5,green?0x9fae3c:0xc8322e);
            Rect(a-1,b-2,2,2,green?0xd7dc7a:0xf07a5a);Rect(a,b-4,1,2,0x5b3b22);
        }
        void Cabbage(int a,int b,int i)
        {
            Disc(a,b,5,4,0x24432f);Disc(a,b,4,3,0x5c9a48);Rect(a-3,b-2,4,3,0xa9d06c);
            Rect(a-4,b+1,3,1,0x8cbc5c);Rect(a+2,b-1,1,3,0x3f7a3c);Rect(a-1,b-2,1,4,0xdcecae);
        }
        switch(goods){
            case "loaf":Row(8,2,5,y-14,Loaf);Row(9,2,5,y-8,Loaf);break;
            case "apple":Row(6,3,3,y-15,Apple);Row(6,2,6,y-11,Apple);Row(6,3,3,y-7,Apple);break;
            case "cabbage":Row(9,2,4,y-14,Cabbage);Row(9,2,5,y-8,Cabbage);break;
            default:
                // Bunches with their tops at the back and roots towards the street.
                for(int i=0;i<5;i++){
                    int a=x+1+i*3+i/2;
                    for(int j=0;j<4;j++)Rect(a-1+(j+i)%3,y-18+j,2,1,j%2==0?0x7fb04a:0x3f7a3c);
                    Rect(a-1,y-14,4,10,0x6d2c18);Rect(a,y-14,2,10,0xe8792c);Rect(a,y-14,1,8,0xffb05c);Rect(a+1,y-10,1,1,0xa84c1c);Rect(a+1,y-7,1,1,0xa84c1c);
                }
                break;
        }
        Rect(x-1,y-5,20,6,0x2b1b20);Rect(x,y-4,18,4,0x8a5a3c);Rect(x,y-4,18,1,0xd9a268);Rect(x+2,y-2,1,1,0x3a2526);Rect(x+15,y-2,1,1,0x3a2526);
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
