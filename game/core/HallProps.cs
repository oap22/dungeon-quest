using System;

// Furniture for the hall shell. Every piece stands on the floor by its lower edge.
internal sealed partial class RiverPaint
{
    // Four wide bays lie between the wall piers. A door may take the middle.
    static readonly int[] Bays={43,125,355,437};

    void Crate(int x,int y,int w,int h,int c)
    {
        Slant(x,y,w,7,11);Rect(x-1,y-h-8,w+2,h+9,Ink);
        Rect(x,y-h-7,w,7,Shade(c,26));Rect(x,y-h-7,w,1,Shade(c,52));Rect(x,y-h,w,h,Shade(c,-10));
        for(int i=6;i<w;i+=7)Rect(x+i,y-h-6,1,h+5,Shade(c,-34));
        Rect(x,y-h,w,3,Shade(c,8));Rect(x,y-4,w,3,Shade(c,-24));Rect(x,y-h,3,h,Shade(c,5));Rect(x+w-3,y-h,3,h,Shade(c,-30));
        Rect(x,y-1,w,1,Shade(c,-60));
    }
    void Barrel(int x,int y,int c,bool full=false)
    {
        Slant(x-7,y,15,5,10);
        for(int j=0;j<20;j++){
            int w=j is <3 or >16?6:7,b=y-19+j;
            Rect(x-w-1,b,2*w+3,1,Ink);
            for(int i=-w;i<=w;i++)Rect(x+i,b,1,1,Shade(c,i<-3?20:i<3?0:-28));
            if(j is 5 or 14){Rect(x-w,b,2*w+1,1,0x5d6270);Rect(x-w,b,4,1,0xa4a9b0);}
        }
        Disc(x,y-19,7,3,Ink);Disc(x,y-19,6,2,Shade(c,34));Disc(x,y-19,4,1,full?0x4f8890:Shade(c,-40));
    }
    void Jar(int x,int y,int h,int c,int band)
    {
        Ground(x+2,y,8,3);
        for(int j=0;j<h;j++){
            double t=j/(double)h;
            int w=(int)(3+5*Math.Sin(Math.PI*(1-t*.86)));
            for(int i=-w;i<=w;i++)Rect(x+i,y-j,1,1,i==-w||i==w?Shade(c,-58):Shade(c,i<-w/3?24:i<w/3?0:-26));
            if(j==h/2 || j==h/2+2)Rect(x-w+1,y-j,2*w-1,1,band);
        }
        Rect(x-4,y-h-1,9,2,Shade(c,30));Rect(x-4,y-h+1,9,1,Shade(c,-50));
    }
    void Statue(int x,int y,int c,int gold)
    {
        Slant(x-11,y,22,8,16);
        Rect(x-12,y-12,24,12,Ink);Rect(x-11,y-11,22,11,Shade(c,-12));Rect(x-11,y-11,22,3,Shade(c,28));
        // A seated jackal in three planes.
        for(int j=0;j<31;j++){
            int w=j<8?8:j<20?6:4;
            Rect(x-w-1,y-12-j,2*w+2,1,Ink);Rect(x-w,y-12-j,w,1,Shade(c,22));Rect(x,y-12-j,w,1,Shade(c,-16));
        }
        Rect(x-5,y-49,3,9,Shade(c,26));Rect(x+2,y-49,3,9,Shade(c,-10));Rect(x-7,y-40,6,3,Shade(c,20));
        Rect(x-3,y-39,2,1,gold);Rect(x-6,y-31,12,2,gold);Rect(x-6,y-28,12,1,Shade(gold,-30));
    }
    void Hearth(int x,int hot,bool flooded=false)
    {
        // Set into the wall. Coals light the floor in front.
        Dusk(x+22,T-34,6,36,.4);
        Rect(x-22,T-38,44,38,Ink);Rect(x-21,T-37,42,37,0x4d4049);Rect(x-21,T-37,42,2,0x8c7470);
        for(int j=0;j<3;j++)foreach(int a in new[]{x-21,x+15}){Rect(a,T-28+j*9,6,1,0x2c232b);Rect(a,T-27+j*9,1,8,a<x?0x7a6668:0x5b4a50);}
        Rect(x+15,T-35,6,35,0x3a2f38);
        Rect(x-15,T-27,30,27,0x1d0f18);Rect(x-15,T-27,2,27,0x120910);
        if(flooded){
            Rect(x-15,T-14,30,14,Shade(hot,-44));Rect(x-15,T-14,30,2,Shade(hot,40));
            for(int i=0;i<6;i++)Rect(x-13+Next(20),T-11+i*2,6,1,Shade(hot,i%2*30-12));
            Rect(x-3,T-27,6,14,Shade(hot,-14));Rect(x-2,T-27,2,14,Shade(hot,58));Rect(x-7,T-14,14,2,0xd8f6f0);
        }else HearthFlame.Draw(x,T,x&3,(a,b,w,h,c)=>Rect(a,b,w,h,Tone(c,hot)));
        for(int i=-12;i<=12;i+=6)Rect(x+i,T-13,2,13,0x231821);
        Rect(x-18,T-30,36,3,0x6d5a5c);Rect(x-18,T-30,36,1,0x9a7a68);Rect(x-18,T-2,36,5,0x5b4a50);Rect(x-18,T-2,36,1,0x9a7a68);
        Wash(x,T+4,58,38,hot,.36);
        static int Tone(int step,int hot)=>step switch{0=>Shade(hot,-52),1=>hot,2=>Shade(hot,44),_=>Shade(hot,-78)};
    }
    // A channel runs beside each side wall and stops at the doors.
    void Channels(int hot)
    {
        foreach(int x in new[]{L+3,R-11})foreach(var (a,b) in new[]{(T+22,92),(192,B-34)}){
            Dusk(x+10,a+2,4,b-a,.4);
            Rect(x-3,a-2,14,b-a+4,Ink);Rect(x-3,a-2,13,b-a+3,0x5b4a50);Rect(x-3,a-2,13,1,0x9a7a68);Rect(x-3,a-2,1,b-a+3,0x8a6a66);
            for(int y=a+12;y<b;y+=17){Rect(x-3,y,2,1,Ink);Rect(x+8,y,2,1,Ink);}
            Rect(x-1,a,10,b-a,Ink);Rect(x,a+1,8,b-a-2,Shade(hot,-48));Rect(x+1,a+2,6,b-a-4,hot);
            // Crust floats on it and leaves bright gaps.
            for(int y=a+3,i=0;y<b-7;y+=9,i++){Rect(x+1+i%2,y,5,6,Shade(hot,-72));Rect(x+1+i%2,y,5,1,Shade(hot,-44));}
            Wash(x+4,(a+b)/2,24,(b-a)/2+8,hot,.26);
        }
    }
    void Rack(int x,int blade)
    {
        Dusk(x-22,T-34,50,34,.3);
        Beam(x-26,T-31,52,5,0x6e4d38);Beam(x-26,T-9,52,6,0x5d4031);
        for(int i=-2;i<=2;i++){
            int a=x+i*10;
            Rect(a-2,T-35,4,29,Ink);Rect(a-1,T-34,2,20,blade);Rect(a-1,T-34,1,20,Shade(blade,44));
            Rect(a-4,T-14,8,2,0xc59a55);Rect(a-1,T-12,2,6,0x5b3a30);
        }
    }
    void Porthole(int x,int y,bool calm)
    {
        Disc(x+2,y+2,15,15,Shade(0x57453d,-60));Disc(x,y,14,14,0x4b4035);Disc(x-1,y-1,13,13,0xa58d5e);Disc(x,y,11,11,Ink);
        Disc(x,y,10,10,calm?0x5f93a4:0x24435a);
        for(int j=1;j<9;j+=3){int w=(int)Math.Sqrt(98-j*j);Rect(x-w,y+j,w*2,2,calm?0x3f7f8c:0x1c3347);Rect(x-w/2,y+j,w,1,0x79b2b8);}
        for(int i=0;i<8;i++)Rect(x-1+(int)(12.5*Math.Cos(i*.785)),y-1+(int)(12.5*Math.Sin(i*.785)),2,2,0xe1ca8c);
        Wash(x+5,y+42,24,22,0x6cc0cc,.16);
    }
    void Cannon(int x,int y,int d)
    {
        Slant(x-16,y,32,8,13);
        Beam(x-15,y-13,31,10,0x6b4634);
        foreach(int a in new[]{x-9,x+9}){Disc(a,y-3,5,5,Ink);Disc(a,y-3,4,4,0x7d5a40);Disc(a,y-3,1,1,0xd1a868);}
        for(int j=0;j<11;j++){int c=Shade(0x454b59,j<3?42:j<7?6:-22);Rect(x-19+(d<0?-3:3),y-23+j,38,1,c);}
        Rect(x+(d<0?-25:19),y-24,6,13,Ink);Rect(x+(d<0?-24:20),y-23,4,11,0x656c7b);Rect(x+(d<0?-24:20),y-23,4,2,0xa7adb6);
        Rect(x-6,y-23,2,11,0xa5834f);Rect(x+7,y-23,2,11,0xa5834f);
    }
    void Bramble(int x,int y,int r,bool roses=true)
    {
        Ground(x+4,y+2,r+4,r/3+2,.55);
        for(int i=0;i<r;i++){
            int a=x+Next(r*2)-r,b=y-Next(r)-Math.Max(0,(r-Math.Abs(a-x))/2);
            Disc(a,b,7,5,0x1a2a2a);Disc(a,b-1,6,4,Shade(0x3d5c44,Next(16)-8));Rect(a-3,b-4,5,1,0x6b8c58);
        }
        for(int i=0;roses && i<r/2;i++){
            int a=x+Next(r*2-6)-r+3,b=y-3-Next(r);
            Disc(a,b,3,3,0x6e2b48);Disc(a,b-1,2,2,0xbb4f6d);Rect(a-1,b-2,2,1,0xf2a0aa);
        }
    }

    internal RiverPaint Secret(Visit visit)
    {
        string door=visit.Temple.Door;
        bool last=visit.Chamber.Gear!="",calm=visit.Hero.Fight.Cleared;
        var s=HallStone.For(door);
        switch(door){
            case "burrow":
                // Everything the Rat King could carry off.
                Crate(12,T+16,30,17,0x8a6040);Crate(17,T-7,20,11,0x7a5a48);Barrel(56,T+15,0x7d5638);
                Crate(436,T+15,34,15,0x7d5a44);Barrel(424,T+17,0x8a6040,true);Barrel(478,T+19,0x6d5140);
                Jar(118,T+12,18,0x7d6a86,0xd5b266);Jar(134,T+15,14,0x9a5f45,0xe0c07a);
                Crate(344,T+13,24,12,0x6f5647);
                Barrel(4,B-10,0x7a5338);Crate(462,B-8,27,15,0x80593f);
                if(last){
                    Ground(240,T+16,54,14,.5);
                    for(int i=0;i<70;i++)Rect(192+Next(96),T+7+Next(18),6+Next(8),1,Shade(0xa8854c,Next(50)-34));
                    Beam(214,T-31,52,43,0x74492f);Beam(208,T-6,11,22,0x8a5c39);Beam(261,T-6,11,22,0x8a5c39);
                    Rect(222,T-24,36,28,0x64304a);Rect(222,T-24,36,2,0x9a5068);Beam(216,T+3,48,9,0x8d3e4c);
                    for(int i=0;i<5;i++){Rect(217+i*11,T-39-i%2*4,5,9+i%2*4,0xd7a94f);Rect(217+i*11,T-39-i%2*4,5,1,0xffe7a0);}
                }
                break;
            case "thorncourt":
                foreach(int x in Bays)if(x is 125 or 355){Rect(x-24,T-34,48,30,0x26333a);for(int i=0;i<4;i++){Rect(x-22+i*12,T-32,9,26,0x6f8f86);Rect(x-22+i*12,T-32,9,1,0xb8d8b8);Rect(x-22+i*12,T-20,9,1,0x3a4c4c);}Wash(x+10,T+22,34,24,0xcfe7a8,.16);}
                Bramble(18,T+19,21);Bramble(462,T+20,22);Bramble(12,B-8,19);Bramble(470,B-7,20);
                Bramble(92,T+9,11);Bramble(392,T+9,11);
                if(last){Bramble(240,T+10,34);}
                break;
            case "crucible":
                foreach(int x in Bays)Hearth(x,0xe8622c);
                Crate(6,B-9,30,12,0x6a5a5c);Barrel(50,B-7,0x6b4a3c,true);Crate(446,B-9,34,13,0x5f5358);
                for(int i=0;i<3;i++)Rect(12+i*7,B-29,5,3,i==1?0xff9d48:0x9a7c78);
                Channels(0xf07a30);
                break;
            case "blackwake":
                foreach(int x in Bays)Porthole(x,T-20,calm);
                for(int x=L+34;x<R;x+=94)if(Math.Abs(x-240)>40){Rect(x,T,7,B-T,Shade(s.Floor,-30));Rect(x+1,T,4,B-T,Shade(s.Floor,-8));Rect(x+1,T,1,B-T,Shade(s.Floor,20));}
                Cannon(8,T+19,-1);Cannon(472,T+19,1);Cannon(12,B-19,-1);Cannon(468,B-19,1);
                Barrel(84,T+13,0x74513a);Barrel(98,T+17,0x80593c,true);Crate(384,T+15,26,14,0x7a5a44);
                for(int i=0;i<3;i++){Disc(168,B-9-i*2,13-i*2,5,Ink);Disc(168,B-10-i*2,12-i*2,4,Shade(0xa68658,i*9-12));}
                Disc(168,B-15,4,1,Ink);
                break;
            case "khepra":
                foreach(int x in Bays){
                    Dusk(x-23,T-34,50,30,.34);Disc(x,T-19,15,13,0x3f2c42);Disc(x,T-20,14,12,0xb28440);Disc(x-1,T-21,12,10,0xd2a24e);
                    Rect(x-1,T-31,2,22,0x7a5230);Rect(x-9,T-25,18,2,0x7a5230);Disc(x,T-29,4,3,0x3d8a88);Rect(x-2,T-31,3,1,0xa8e0c8);
                    for(int d=-1;d<=1;d+=2){Line(x+d*13,T-24,x+d*21,T-31,0xd2a24e,2);Line(x+d*13,T-15,x+d*21,T-9,0xa87a3c,2);}
                }
                Statue(8,T+20,0x4b3f58,0xe7bd5e);Statue(473,T+20,0x4b3f58,0xe7bd5e);
                Jar(84,T+14,21,0x9c6240,0xe7c070);Jar(100,T+18,15,0x3f7276,0xe7c070);Jar(396,T+16,20,0x3f7276,0xe7c070);
                Jar(10,B-11,18,0x9c6240,0xe7c070);Jar(466,B-10,22,0x9c6240,0xe7c070);Jar(481,B-7,14,0x57406a,0xe7c070);
                break;
            case "crystalabyss":
                foreach(int x in Bays){
                    Rect(x-20,T-35,40,33,Ink);Rect(x-19,T-34,38,31,0x5f86ac);Rect(x-17,T-32,34,28,0x9fd2e4);
                    for(int j=0;j<28;j++)Rect(x-17+Math.Max(0,20-j),T-32+j,9,1,0xd9f6ff);
                    Rect(x-17,T-10,34,6,0x6fa3c4);Wash(x+6,T+20,32,22,0x9fe4ff,.2);
                }
                foreach(var (x,y,h) in new[]{(9,T+17,38),(-5,T+25,24),(470,T+17,41),(486,T+26,26),(10,B-9,34),(28,B-6,20),(468,B-9,37),(449,B-5,18)})
                    Crystal(x,y,h,h%2==0?0x6cc6dc:0x8086dc);
                break;
            case "armory":
                foreach(int x in Bays)Rack(x,0x98a4b2);
                Crate(4,B-9,32,14,0x6d5a4c);Crate(446,B-9,34,14,0x6d5a4c);
                break;
        }
        return this;
    }
}

/// <summary>The fire behind a grate. The painted hall and the moving picture share its shape.</summary>
static class HearthFlame
{
    /// <summary>Put gets a box and a step: 0 dark red, 1 body, 2 core, 3 embers.</summary>
    internal static void Draw(int x,int floor,int step,Action<int,int,int,int,int> put)
    {
        for(int i=0;i<3;i++){
            int beat=(step*3+i*5)%4,high=(i==1?17:12)+beat switch{0=>0,1=>4,2=>6,_=>2},lean=beat switch{0=>-2,1=>0,2=>3,_=>1},cx=x-9+i*9;
            for(int layer=0;layer<3;layer++){
                int h=high*(layer==0?100:layer==1?72:40)/100,wide=6-layer*2;
                for(int j=0;j<h;j++){
                    float t=j/(float)h;
                    int w=(int)MathF.Round(wide*(1-t*t)),a=cx+(int)(lean*t*t);
                    if(w>0)put(Math.Max(x-15,a-w),floor-1-j,Math.Min(x+15,a+w)-Math.Max(x-15,a-w),1,layer);
                }
            }
            // The tip breaks off.
            if(beat>1)put(cx+lean+1,floor-high-3-beat%2*2,1,2,1);
        }
        for(int i=0;i<7;i++)put(x-14+i*4,floor-3-(i*5+step)%2,4,3,(i+step)%3==0?1:3);
    }
}
