using System;
using System.Collections.Generic;

// What makes one room of a hidden dungeon different from the next.
// The shell stays the same. Every piece hangs on the back wall or hugs the outer edge of the floor.
internal sealed partial class RiverPaint
{
    internal enum Alive { Fall, Coal, Melt, Porthole, Drip, Petal, Leaf, Sand, Glint, Tail, Belt, Spore, Lamp, Pool, Water, Thread, Star }
    /// <summary>Places that move after the bake. Wide and High say how far.</summary>
    internal readonly List<(Alive Kind,int X,int Y,int Wide,int High)> Lively=new();
    void Lives(Alive kind,int x,int y,int wide=0,int high=0)=>Lively.Add((kind,x,y,wide,high));

    internal RiverPaint Dressed(Visit visit)
    {
        string room=visit.Chamber.Name;
        var d=visit.Current;
        var s=HallStone.For(visit.Temple.Door);
        switch(visit.Temple.Door){
            case "burrow":Trodden(d);BurrowRoom(room);break;
            case "thorncourt":ThornRoom(room);break;
            case "crucible":CrucibleRoom(room);break;
            case "blackwake":ShipRoom(room,s,visit.Hero.Fight.Cleared);break;
            case "khepra":SunRoom(room);break;
            case "crystalabyss":IceRoom(room,s);break;
        }
        return this;
    }

    /// <summary>A block with a lit top and left edge, a mid face and a dark foot.</summary>
    void Block(int x,int y,int w,int h,int c)
    {
        Rect(x-1,y-1,w+2,h+2,Ink);Rect(x,y,w,h,c);
        Rect(x,y,w,1,Shade(c,38));Rect(x,y+1,1,h-1,Shade(c,20));
        Rect(x+w-1,y+1,1,h-1,Shade(c,-28));Rect(x,y+h-1,w,1,Shade(c,-36));
    }
    /// <summary>A round thing in four tones, lit from the upper left.</summary>
    void Knob(int x,int y,int r,int c)
    {
        Disc(x,y,r+1,r+1,Ink);Disc(x,y,r,r,Shade(c,-26));Disc(x-1,y-1,Math.Max(1,r-1),Math.Max(1,r-1),c);
        if(r>2)Disc(x-r/3,y-r/3,Math.Max(1,r/2),Math.Max(1,r/2),Shade(c,24));
        Rect(x-r/2,y-r/2,Math.Max(1,r/3),1,Shade(c,62));
    }
    /// <summary>Paint new floor, but leave what already grows there.</summary>
    void Repave(int x,int y,int c)
    {
        int u=x+left,v=y+top;
        if((uint)u>=(uint)width || (uint)v>=(uint)height)return;
        int old=pixels[v*width+u],red=old>>16&255,green=old>>8&255,blue=old&255;
        if(Math.Abs(red-green)<=13 && green-blue<8 || blue-green is >8 and <42 && blue<0x86)pixels[v*width+u]=c;
    }
    /// <summary>Lay a piece of the same floor from another place over this one.</summary>
    void Mend(int x,int y,int w,int h,int fromX,int fromY)
    {
        for(int b=0;b<h;b++)for(int a=0;a<w;a++)Rect(x+a,y+b,1,1,pixels[(fromY+b+top)*width+fromX+a+left]);
    }
    /// <summary>Move one baked pixel a few tones.</summary>
    void Nudge(int x,int y,int d)
    {
        x+=left;y+=top;
        if((uint)x>=(uint)width || (uint)y>=(uint)height)return;
        // Neighbours mostly have the same tone, so the last answer often fits again.
        ref int c=ref pixels[y*width+x];
        if(c!=nudged.From || d!=nudged.By)nudged=(c,d,Shade(c,d));
        c=nudged.To;
    }
    (int From,int By,int To) nudged=(-1,0,0);

    // ---- The Forgotten Burrow
    // Feet have packed the earth between the doors that are really there.
    void Trodden(Visit.District d)
    {
        double turn=Next(100)*.1;
        // Broad patches first, all within a few tones.
        for(int i=0;i<9;i++){
            int x=L+50+Next(R-L-100),y=T+45+Next(B-T-80),w=38+Next(46),h=11+Next(12),tone=i%3==0?5:-5;
            var across=new double[2*w+1];var sin=new double[2*w+1];var cos=new double[2*w+1];
            for(int a=-w;a<=w;a++){across[a+w]=a*a/(double)(w*w)+.13*Math.Sin(a*.19+i);sin[a+w]=.1*Math.Sin(a*.07);cos[a+w]=.1*Math.Cos(a*.07);}
            for(int b=-h;b<=h;b++){
                double down=b*b/(double)(h*h),sb=Math.Sin(b*.5),cb=Math.Cos(b*.5);
                for(int a=0;a<=2*w;a++)if(across[a]+down+sb*cos[a]+cb*sin[a]<.86)Nudge(x+a-w,y+b,tone);
            }
        }
        var ways=new List<(int X,int Y)>();
        if(d.North!="")ways.Add((240,T+2));
        if(d.South!="")ways.Add((240,B));
        if(d.West!="")ways.Add((L+4,147));
        if(d.East!="")ways.Add((R-4,147));
        // How far each spot is from the nearest path. Only a band along each path is worked out.
        var near=new float[(R+1-L)*(B+1-T)];
        Array.Fill(near,99f);
        foreach(var (u,v) in ways){
            double lx=u-240,ly=v-150;bool down=lx==0;
            int from=down?T+7:L+2,to=down?B:R;
            for(int along=from;along<=to;along++){
                double t=Math.Clamp((down?along-150:along-240)/(down?ly:lx),0,1),bend=9*Math.Sin(t*Math.PI)*Math.Sin(t*5+turn+u);
                int mid=(int)((down?240+lx*t:150+ly*t)+bend);
                for(int k=mid-32;k<=mid+32;k++){
                    int x=down?k:along,y=down?along:k;
                    if(x<L+2 || x>R || y<T+7 || y>B)continue;
                    double px=x-240-lx*t-(down?bend:0),py=y-150-ly*t-(down?0:bend);
                    ref float at=ref near[(y-T)*(R+1-L)+x-L];
                    at=Math.Min(at,(float)Math.Sqrt(px*px+py*py*1.7));
                }
            }
        }
        double[] Table(int n,int from,double k,bool cos){var q=new double[n];for(int i=0;i<n;i++)q[i]=cos?Math.Cos((from+i)*k):Math.Sin((from+i)*k);return q;}
        int across0=R+1-L,down0=B+1-T;
        double[] ax=Table(across0,L,.13,false),bx=Table(across0,L,.13,true),cx=Table(across0,L,.31,false),dx=Table(across0,L,.31,true),
            ay=Table(down0,T,.09,false),by=Table(down0,T,.09,true),cy=Table(down0,T,.27,false),dy=Table(down0,T,.27,true);
        for(int y=T+7;y<=B;y++)for(int x=L+2;x<=R;x++){
            float at=near[(y-T)*(R+1-L)+x-L];
            if(at>28.4f)continue;
            // Only the edge of the path is uneven.
            double e=at<10.7f?0:at+2.6*(ax[x-L]*by[y-T]+bx[x-L]*ay[y-T])+1.7*(cx[x-L]*dy[y-T]-dx[x-L]*cy[y-T]);
            if(e<24)Nudge(x,y,e<15?8:e<21?4:-6);
        }
    }
    void Fall(int x,int w)
    {
        // Wet rock on both sides of the gap that the water found.
        int foot=T+5;
        for(int y=Crown-3;y<foot;y++){
            int k=(int)(3*Math.Sin(y*.31)+2*Math.Sin(y*.77+1)),q=(int)(3*Math.Sin(y*.37+2)+2*Math.Sin(y*.6));
            Rect(x-6+k,y,w+12+q-k,1,Ink);
            Rect(x-5+k,y,5-k,1,y%7<2?0x5d665c:0x47524e);Rect(x-5+k,y,1,1,0x8a9484);
            Rect(x+w,y,5+q,1,y%9<3?0x343c40:0x2a3138);
            Rect(x,y,w,1,0x16303e);
        }
        for(int i=0;i<w;i++){
            int lane=(int)(Math.Sin(i*.55)*2.2+Math.Sin(i*.23+1)*2),c=new[]{0x1d4457,0x2f6a80,0x4f97a8,0x8ccbd0}[Math.Clamp(lane+1,0,3)];
            Rect(x+i,Crown+Math.Abs(i-w/2)/9,1,foot-Crown-Math.Abs(i-w/2)/9,c);
        }
        // The lip above it, and moss that likes the spray.
        for(int i=-7;i<w+7;i+=6){int h=4+Next(4);Block(x+i,Crown-4,6,h,Shade(0x5b625a,Next(16)-8));}
        for(int i=0;i<9;i++)Moss(i%2==0?x-5:x+w+5,Crown+3+i*4,0x4f7a4c);
        // A shallow dish of water at the foot. It is wet floor, not a pit.
        int m=x+w/2;
        for(int j=0;j<11;j++){int r=(int)((w/2+9)*Math.Sqrt(1-j*j/121.0));Rect(m-r,foot+j,2*r,1,j<4?0x2f6a80:j<8?0x27586c:0x37596a);}
        for(int i=0;i<8;i++)Rect(m-w/2+Next(w),foot+3+Next(6),4+Next(7),1,0x8ccbd0);
        for(int i=-1;i<w+1;i+=5)Disc(x+i,foot,4,2,0xb9e2e0);
        for(int i=0;i<w;i+=7)Rect(x+i,foot-1,4,1,0xf0fbf6);
        Wash(m,T+18,w,34,0x7cc4d4,.2);
        Lives(Alive.Fall,x,Crown+4,w,foot-Crown-4);
    }
    // The bed of a stream that no longer runs. It comes out of the drain, turns to the wall and follows it down.
    void DryBed(int drain)
    {
        double Way(int y){double t=Math.Clamp((y-T-4)/58.0,0,1);return 1-t*t*(3-2*t);}
        int Near(int y){double k=Way(y);return k<=0?L:(int)(L+(drain-6-L)*k);}
        int Far(int y){double k=Way(y);return (int)(L+17+5*Math.Sin(y*.043+1)+3*Math.Sin(y*.11)+(y>B-34?(y-B+34)*.2:0)+(drain-L-9)*k);}
        int lip=Shade(0x574337,30),bank=0x33282a;
        int[] silt={0x443632,0x4e3f38,0x5a493f};
        for(int y=T+3;y<=B;y++){
            int a=Near(y),b=Far(y);
            for(int x=a;x<b;x++){
                double at=(x-a)/(double)(b-a),low=Math.Sin(y*.05+at*3)+.7*Math.Sin(y*.021+at*5+2);
                Rect(x,y,1,1,x<a+2 || x>=b-2?bank:silt[low>.75?2:low>-.55?1:0]);
            }
            Rect(b,y,1,1,lip);if(a>L)Rect(a-1,y,1,1,Shade(0x574337,-14));
            if(y<T+13)Dusk(a,y,b-a,1,.35);
        }
        // Three long lines show which way it went.
        for(int k=0;k<3;k++)for(int y=T+8;y<B-4;y++){
            if((y+k*37)%83>58-k*9)continue;
            int a=Near(y),b=Far(y),x=a+3+(int)((b-a-7)*(.2+.3*k)+1.4*Math.Sin(y*.07+k));
            Rect(x,y,1,1,k==1?0x75614f:0x695547);
        }
        void Cobble(int x,int y,int r,int c)
        {
            // Half of it is under the silt.
            int h=r*2/3+1;
            for(int j=-h;j<=h/2;j++){
                int w=(int)(r*Math.Sqrt(1-j*j/(double)(h*h+1)));
                Rect(x-w-1,y+j,2*w+3,1,0x2c2427);Rect(x-w,y+j,2*w+1,1,j<-h/3?Shade(c,16):j<h/4?c:Shade(c,-24));
                if(j<0)Rect(x+w/2,y+j,w-w/2+1,1,Shade(c,j<-h/3?0:-14));
            }
            Rect(x-r/2,y-h,Math.Max(1,r-1),1,Shade(c,40));Rect(x-r,y+h/2+1,2*r+2,1,0x5a493f);
        }
        // The stream left them where it slowed down: two together, one alone, and a fan that ran on past a bigger one.
        foreach(var (y,at,r,tone) in new[]{(T+27,.55,5,0),(T+60,.0,4,0),(T+71,1,3,1),(T+113,.0,4,2),(T+115,1,2,1),(T+119,.62,2,0),(T+124,.98,2,2),(T+127,.3,2,1),(T+131,.75,1,0),(T+209,.95,6,0)}){
            int a=Near(y),b=Far(y);
            Cobble(a+3+r+(int)(Math.Max(0,b-a-2*r-6)*at),y,r,new[]{0x74655a,0x7d6c5c,0x65584f}[tone]);
        }
    }
    void Grate(int x,int y,int r,int iron,int inside=0x0d0d16)
    {
        Disc(x,y,r+4,r+4,Ink);Disc(x,y,r+3,r+3,Shade(iron,-18));Disc(x-1,y-1,r+2,r+2,Shade(iron,22));Disc(x,y,r+1,r+1,Ink);Disc(x,y,r,r,inside);
        for(int i=-r+2;i<r;i+=4){int h=(int)Math.Sqrt(r*r-i*i);Rect(x+i,y-h,2,2*h,Shade(iron,-34));Rect(x+i,y-h,1,2*h,Shade(iron,6));}
    }
    void Picket(int x,int foot,int h,int lean,int c,bool snapped)
    {
        for(int j=0;j<h;j++){
            int a=x+lean*j/h,w=!snapped && j>h-5?Math.Max(1,(h-j)*7/5):7,cut=snapped && j>h-4?j%2*3:0;
            Rect(a-w/2-1,foot-j,w+2-cut,1,Ink);Rect(a-w/2,foot-j,w-cut,1,c);Rect(a-w/2,foot-j,1,1,Shade(c,36));Rect(a+w/2-1-cut,foot-j,1,1,Shade(c,-30));
            if(j%9==4)Rect(a-1,foot-j,3,1,Shade(c,-24));
        }
        Rect(x+lean*h*2/3/h-1,foot-h*2/3,2,2,0x332a2c);
    }
    void Shelf(int x,int w,int seed)
    {
        Dusk(x+4,Crown+6,w,34,.35);
        foreach(int a in new[]{x,x+w-3})Block(a,Crown+5,3,31,0x6d4630);
        for(int k=0;k<2;k++){
            int y=Crown+20+k*15;
            Rect(x+3,y-14,w-6,13,0x2c1d20);
            Block(x-1,y-1,w+2,3,0x8a5c3c);
            for(int a=x+7,i=seed+k*3;a<x+w-7;i++){
                // Pans, plates, cushions and a sign: all of it has an owner in the village.
                switch(i%6){
                    case 0:Disc(a+2,y-7,6,6,Ink);Disc(a+2,y-7,5,5,0x56505a);Disc(a+1,y-8,3,3,0x8a8088);Rect(a+1,y-10,2,1,0xc8bcb4);Line(a+7,y-8,a+11,y-11,0x6b625f,2);a+=16;break;
                    case 1:Rect(a-3,y-8,13,7,Ink);Rect(a-2,y-7,11,5,0x8f3444);Rect(a-2,y-7,11,1,0xc66a62);Rect(a-2,y-3,11,1,0x602538);Rect(a-3,y-8,1,1,0xe8b45c);a+=14;break;
                    case 2:for(int j=0;j<4;j++){Rect(a-4,y-3-j*2,10,2,Ink);Rect(a-3,y-3-j*2,8,1,j%2==0?0xd8ccb8:0xa9a8b8);}a+=12;break;
                    case 3:Rect(a-2,y-10,8,9,Ink);Rect(a-1,y-9,6,8,0x3f7276);Rect(a-1,y-9,2,8,0x66a09a);Rect(a,y-12,4,3,Ink);Rect(a+1,y-11,2,2,0x8cc0ae);a+=10;break;
                    case 4:Rect(a-3,y-8,13,7,Ink);Rect(a-2,y-7,11,5,0x41578a);Rect(a-2,y-7,11,1,0x7f98c4);Rect(a-2,y-3,11,1,0x2a3763);a+=14;break;
                    default:Rect(a-3,y-11,15,10,Ink);Rect(a-2,y-10,13,8,0x9a6b40);Rect(a-2,y-10,13,1,0xcf9c62);Rect(a,y-7,9,1,0x5f3d2c);Disc(a+4,y-5,3,1,0xd9b27a);a+=17;break;
                }
            }
        }
    }
    void Shroom(int x,int y,int size,int c)
    {
        // Size 1 to 3. The cap is a dome with a pale rim and dark gills.
        int w=3+size*3,h=2+size*2,stem=2+size*3;
        Ground(x+2,y,w,1+size);
        Rect(x-size/2-2,y-stem,size+4,stem+1,Ink);Rect(x-size/2-1,y-stem,size+2,stem,0xb8aa94);Rect(x-size/2-1,y-stem,1,stem,0xe6dcc2);Rect(x+size/2+1,y-stem,1,stem,0x7c6c70);
        for(int j=0;j<=h;j++){
            int r=(int)(w*Math.Sqrt(1-Math.Pow((h-j)/(h+.6),2))),b=y-stem-h+j;
            Rect(x-r-1,b,2*r+3,1,Ink);Rect(x-r,b,2*r+1,1,c);
            Rect(x-r,b,Math.Max(1,r*2/3),1,Shade(c,j<h/2?46:24));Rect(x+r/2,b,r-r/2+1,1,Shade(c,-30));
        }
        Rect(x-w,y-stem+1,2*w+1,1,0x2c3a4a);Rect(x-w+1,y-stem+1,w,1,0xa8e0d0);
        if(size>1)foreach(var (a,b) in new[]{(-w/3,-h/2),(w/4,-h/2-1),(1,-h+1)})Rect(x+a,y-stem+b,2,1,0xd4f4e4);
    }
    void Mushrooms(int x,int y,int d,int c)
    {
        Wash(x+d*8,y-4,46,30,0x8fe0d0,.26);
        Moss(x+d*6,y+3,0x4a6a58);Moss(x+d*26,y+2,0x4a6a58);
        Shroom(x+d*20,y-5,2,Shade(c,-14));Shroom(x,y,3,c);Shroom(x+d*32,y+1,1,Shade(c,14));Shroom(x+d*13,y+6,1,c);Shroom(x-d*9,y+7,1,Shade(c,10));
        Lives(Alive.Spore,x+d*8,y-14,26,0);
    }
    void Chair(int x,int y,int c,bool upside)
    {
        // Seen from the front. Upside down it stands on its seat.
        int d=upside?-1:1,seat=y-(upside?14:11);
        foreach(int a in new[]{x-6,x+5}){Rect(a-1,y-26,4,26,Ink);Rect(a,y-25,2,25,a<x?Shade(c,12):Shade(c,-20));}
        for(int j=0;j<2;j++){int b=upside?y-6+j*4-3:y-24+j*5;Rect(x-5,b-1,11,4,Ink);Rect(x-5,b,11,2,Shade(c,j*-8));Rect(x-5,b,11,1,Shade(c,34));}
        Block(x-8,seat-1,16,4,Shade(c,8*d));
    }
    void Wardrobe(int x,int foot,int c)
    {
        int h=foot-Crown+2,y=foot-h;
        Dusk(x+44,y+6,9,h-4,.45);
        Block(x,y,44,h,Shade(c,-12));Block(x-3,y-3,50,6,Shade(c,14));
        foreach(int a in new[]{x+3,x+23}){
            Block(a,y+6,18,h-13,c);Rect(a+3,y+9,12,h-20,Shade(c,-26));Rect(a+4,y+10,11,h-21,Shade(c,-8));Rect(a+4,y+10,11,1,Shade(c,-40));Rect(a+4,y+h-12,11,1,Shade(c,26));
        }
        Rect(x+18,y+h/2,2,3,0xc9a066);Rect(x+24,y+h/2,2,3,0xc9a066);
        Rect(x,foot-5,44,4,Shade(c,-34));
    }
    void Drawers(int x,int foot,int w,int h,int c)
    {
        Dusk(x+w,foot-h+5,7,h-4,.4);Block(x,foot-h,w,h,Shade(c,-10));Block(x-2,foot-h-3,w+4,4,Shade(c,20));
        for(int j=0;j<h/9;j++){int y=foot-h+3+j*9;Block(x+2,y,w-4,6,c);Rect(x+w/2-2,y+2,4,2,0xb8925c);}
    }
    void RatHole(int x,bool tail=true)
    {
        // Gnawed out of the foot course. Below it the floor goes on.
        for(int j=0;j<9;j++){int w=(int)(8*Math.Sqrt(1-j*j/85.0));Rect(x-w-1,T-1-j,2*w+3,1,j%3==0?0x8a6a4c:0x6a4e3a);Rect(x-w+1,T-1-j,2*w,1,0x120c14);}
        for(int j=0;j<9;j++){int w=(int)(8*Math.Sqrt(1-j*j/85.0));Rect(x+w,T-1-j,2,1,0x4a3428);}
        Rect(x-4,T-10,8,1,0xa8845c);Dusk(x-7,T,15,3,.4);
        foreach(int a in new[]{-9,-3,6})Rect(x+a,T+1,2,1,0x8a6a4c);
        if(tail)Lives(Alive.Tail,x,T-2);
    }
    void BurrowRoom(string room)
    {
        switch(room){
            case "Waterfall Hollow":
                Fall(14,56);
                Barrel(446,T+12,0x7d5638,true);Barrel(462,T+17,0x6d5140);Jar(428,T+11,14,0x9a5f45,0xc9a878);
                Moss(100,T+7,0x4f7a4c);Moss(116,T+4,0x4f7a4c);Puddle(104,T+17,12);
                RatHole(356);Crate(470,B-6,20,12,0x80593f);
                Lives(Alive.Drip,104,T+17,12);
                break;
            case "Streambed":
                Grate(40,-10,13,0x6a655e);
                for(int y=T-6;y<T+8;y++)Rect(35+(int)(2*Math.Sin(y)),y,10,1,y%4==0?0x3c3432:0x4a3e39);
                DryBed(40);
                for(int i=0;i<16;i++){int x=344+i*7%27,q=x+(x-357)/2,h=16+Next(13);Line(x+1,T+3,q+1,T+2-h,0x33291f,1);Line(x,T+3,q,T+2-h,Shade(0x7a6d48,Next(30)-18),1);if(i%4==0){Rect(q-1,T-h-3,3,6,0x3a2820);Rect(q-1,T-h-3,1,6,0x7a5a3c);}}
                Jar(456,T+10,18,0x7d6a86,0xc9b088);Barrel(472,T+15,0x7a5338);
                RatHole(130);
                break;
            case "Fence Bridge":
                for(int i=0;i<6;i++)Picket(102+i*10,T+3+i%2,26+i*5%9,i*7%9-3,i%3==0?0x9a7c5c:0x84664a,i is 2 or 5);
                Beam(97,T-16,54,4,0x7a5a40);
                for(int i=0;i<5;i++)Picket(330+i*11,T+3+i%2,24+i*7%11,5-i*5%9,i%2==0?0x8c6e52:0x74573f,i is 1 or 3);
                Beam(326,T-13,40,4,0x6a4c38);
                // Planks that never became a bridge.
                for(int i=0;i<3;i++)Block(6+i*2,T+1+i*4,58-i*5,3,Shade(0x8a6a4a,-i*8));
                Crate(440,T+11,26,14,0x7d5a44);Barrel(476,T+16,0x7a5338);RatHole(424);
                break;
            case "Stolen Goods":
                Shelf(8,62,0);Shelf(98,54,2);Shelf(182,56,4);Shelf(244,58,1);Shelf(328,54,3);Shelf(404,64,5);
                Crate(6,B-8,30,15,0x8a6040);Crate(11,B-31,18,9,0x7a5a48);Barrel(47,B-7,0x7d5638);
                Jar(478,B-7,17,0x9a5f45,0xc9a878);Crate(440,B-6,24,12,0x6f5647);
                break;
            case "Mushroom Grotto":
                Mushrooms(14,T+15,1,0x5f7f9c);Mushrooms(466,T+15,-1,0x7a6a9c);
                foreach(int x in new[]{112,124,138})Shroom(x,T+2,1+(x&1),0x5f7f9c);
                foreach(int x in new[]{342,356})Shroom(x,T+3,1+x/4%2,0x7a6a9c);
                Mushrooms(4,B-9,1,0x7a6a9c);
                // Shelves of fungus on the wet earth.
                foreach(var (x,y) in new[]{(104,-10),(144,-16),(334,-13),(374,-6)}){Disc(x+1,y+2,8,2,0x2a1e22);Disc(x,y,8,2,0x8a9c94);Rect(x-6,y-1,8,1,0xcfe4d2);}
                break;
            case "Furniture Maze":
                Wardrobe(184,T+4,0x7a4c34);Drawers(246,T+5,30,24,0x8a6044);
                Chair(110,T+7,0x9a6c48,false);Chair(134,T+7,0x84583e,false);Chair(122,T-13,0x8f6444,true);
                // A table on its side shows its legs.
                Dusk(330,T+2,54,8,.4);Block(328,T-20,48,22,0x74503a);Rect(332,T-16,40,14,0x5f3f30);foreach(int a in new[]{334,366}){Rect(a-1,T-29,5,12,Ink);Rect(a,T-28,3,11,0x9a6c48);Rect(a,T-28,1,11,0xc49468);}
                Drawers(14,T+5,38,28,0x6a4a3c);Jar(32,T-26,8,0x7d6a86,0xc9b088);
                Drawers(424,T+5,24,18,0x7d5638);Chair(462,T+8,0x9a6c48,false);
                RatHole(300);Chair(478,B-7,0x7a5038,false);
                break;
        }
    }

    // ---- Court of Thorns
    void Pane(int x)
    {
        Rect(x-24,T-34,48,30,0x26333a);
        for(int i=0;i<4;i++){Rect(x-22+i*12,T-32,9,26,0x6f8f86);Rect(x-22+i*12,T-32,9,1,0xb8d8b8);Rect(x-22+i*12,T-20,9,1,0x3a4c4c);for(int j=0;j<7;j++)Rect(x-21+i*12+Math.Max(0,5-j),T-30+j,2,1,0x9ab8a4);}
        Wash(x+10,T+22,34,24,0xcfe7a8,.16);
    }
    // An old panel in the wall. Whatever stood on it has worn away.
    void Panel(int x,int w,int c,int seed)
    {
        int y=Crown+8,h=T-y-4;
        Dusk(x+w/2+1,y+4,5,h-3,.42);
        for(int j=0;j<h;j++){
            int cut=j<8?(int)(w/2-Math.Sqrt(Math.Max(0,1-Math.Pow((8-j)/8.0,2)))*w/2*.45-w*.275):0;
            Rect(x-w/2-1+cut,y+j,w+2-2*cut,1,Ink);Rect(x-w/2+cut,y+j,w-2*cut,1,j<h/3?Shade(c,10):j<h*2/3?c:Shade(c,-10));
            Rect(x-w/2+cut,y+j,2,1,Shade(c,36));Rect(x+w/2-2-cut,y+j,2,1,Shade(c,-30));
            if(j is >5 && j<h-4){Rect(x-w/2+4,y+j,1,1,Shade(c,-26));Rect(x+w/2-5,y+j,1,1,Shade(c,20));}
        }
        Rect(x-w/2+4,y+6,w-8,1,Shade(c,-26));Rect(x-w/2+4,y+h-5,w-8,1,Shade(c,20));
        for(int i=0;i<5;i++){int a=x-w/2+6+(seed*7+i*11)%Math.Max(1,w-16),b=y+9+(seed*3+i*5)%Math.Max(1,h-16);Rect(a,b,3+(i+seed)%4,2,Shade(c,-8));Rect(a,b,3,1,Shade(c,12));}
        int u=x-3+seed%7;for(int j=9;j<h-3;j++){if((j+seed)%3==0)u+=(j*seed)%3-1;Rect(u,y+j,1,1,Shade(c,-38));Rect(u+1,y+j,1,1,Shade(c,18));}
        Block(x-w/2-3,T-7,w+6,4,Shade(c,-6));
        for(int i=0;i<3;i++)Moss(x-w/2+(seed*5+i*9)%w,T-6,0x4c6146);
    }
    void Bud(int x,int y,int h)
    {
        // Closed for now. Two cool tones of light, and no more.
        int a=x+(h%3-1)*2;
        Line(x,y,a,y-h,0x1a2a2a,3);Line(x,y,a,y-h,0x5c8a5a,1);
        Rect(x+1,y-h/2,5,2,0x1a2a2a);Rect(x+1,y-h/2,4,1,0x6b9c62);
        for(int j=0;j<10;j++){int w=j<3?j/2+1:j<7?3:2;Rect(a-w-1,y-h-j-0,2*w+3,1,0x24443c);}
        for(int j=0;j<10;j++){int w=9-j<3?(9-j)/2+1:j<4?3:2;Rect(a-w,y-h-j,2*w+1,1,0x9cc890);Rect(a-w,y-h-j,w,1,0xd6f0b8);Rect(a+w,y-h-j,1,1,0x5f9470);}
        Rect(a,y-h-8,1,7,0x5f9470);Rect(a-1,y-h-7,1,4,0xf4ffdc);
    }
    void BudBed(int x,int y,int r,int count)
    {
        Bramble(x,y,r,false);
        for(int i=0;i<count;i++)Bud(x-r+5+i*(2*r-10)/Math.Max(1,count-1),y-3-i*5%7,9+i*7%9);
        Wash(x,y-14,r+16,30,0xbfe8a0,.24);Wash(x,y-14,r+2,18,0xbfe8a0,.18);
        Lives(Alive.Spore,x,y-18,r,1);
    }
    void Pilaster(int x,int foot,int h,int c)
    {
        Dusk(x+7,foot-h+4,6,h-3,.42);
        Rect(x-7,foot-h,14,h,Ink);
        for(int i=-6;i<6;i++)Rect(x+i,foot-h,1,h,Shade(c,new[]{10,30,14,-6,20,8,-12,6,-8,-26,-14,-34}[i+6]));
        for(int j=5;j<h-6;j+=13)Line(x-4,foot-h+j,x+3,foot-h+j+6,Shade(c,-22));
        Block(x-9,foot-h-1,18,4,Shade(c,16));Block(x-9,foot-5,18,5,c);
    }
    void MarbleCourse(int c,int depth)
    {
        // Pale slabs run round the room and leave the grey middle alone.
        void Slab(int x,int y,int w,int h)
        {
            int t=Shade(c,Next(9)-4);
            for(int b0=0;b0<h;b0++)for(int a0=0;a0<w;a0++)Repave(x+a0,y+b0,b0==h-1||a0==w-1?Shade(c,-30):b0==0?Shade(t,16):a0==0?Shade(t,9):b0==h-2?Shade(t,-9):t);
            int a=x+3+Next(Math.Max(1,w-10)),b=y+1;
            for(int i=0;i<Math.Max(w,h) && a<x+w-2 && b<y+h-2 && a>x;i++){Repave(a,b,Shade(t,-18));if(w>h)a++;else b++;if(Next(3)==0){if(w>h)b++;else a+=Next(3)-1;}}
        }
        for(int x=L;x<=R;x+=33){int w=Math.Min(33,R+1-x);if(w<6)continue;Slab(x,T+2,w,depth);Slab(x,B-depth+1,w,depth);}
        for(int y=T+2+depth;y<B-depth;y+=29){int h=Math.Min(29,B-depth+1-y);if(h<4)continue;Slab(L,y,depth,h);Slab(R-depth+1,y,depth,h);}
        for(int x=L;x<=R;x++)for(int y=T+2;y<T+18;y++)if(y<T+2+depth)Dim(x,y,y<T+4?.6:y<T+13?.38:.16);
        for(int y=T+2+depth;y<=B;y++)for(int x=L;x<L+15;x++)Dim(x,y,x<L+2?.5:x<L+11?.32:.14);
    }
    void Basin(int x,int w,int c)
    {
        int y=Crown+9,h=T-y+3;
        // A deep niche, a lit rim of stone and black water that keeps the light in three tones.
        Rect(x-w/2-2,y-2,w+4,h,Ink);Rect(x-w/2,y,w,h-12,0x1c2529);
        for(int i=0;i<w;i+=13)for(int j=0;j<2;j++)Rect(x-w/2+i+j*5,y+1+j*8,Math.Min(11,w-i-j*5),6,j==0?0x2c3834:0x232e2d);
        Rect(x-w/2,T-18,w,17,0x0b1220);
        Rect(x-w/2,T-18,w,2,0x05080f);
        for(int k=-1;k<=1;k+=2){int u=x+k*w/4;for(int j=0;j<10;j++){int r=9-j/2+j%3;Rect(u-r,T-14+j,2*r,1,j%3==0?0x36584e:j%3==1?0x1d3438:0x13232c);}}
        Rect(x-w/2+5,T-12,w/3,1,0x6f9a86);Rect(x+4,T-7,w/4,1,0x4a7468);
        Block(x-w/2-6,T-4,w+12,7,Shade(c,6));Rect(x-w/2-6,T-4,w+12,2,Shade(c,44));
        for(int a=x-w/2+8;a<x+w/2;a+=21)Rect(a,T-3,1,5,Shade(c,-36));
        Dusk(x-w/2-4,T+4,w+16,4,.4);
        Moss(x-w/2+4,T+1,0x4c6146);Moss(x+w/2-14,T,0x4c6146);
        Lives(Alive.Pool,x,T-10,w-10);
    }
    void Trellis(int x,int w,int c)
    {
        for(int i=0;i<w+26;i+=9){
            for(int j=0;j<27;j++){int a=x-w/2+i-j;if(a>=x-w/2 && a<x+w/2){Rect(a,Crown+8+j,2,1,Ink);Rect(a,Crown+7+j,2,1,c);}}
            for(int j=0;j<27;j++){int a=x-w/2+i-26+j;if(a>=x-w/2 && a<x+w/2){Rect(a,Crown+8+j,2,1,Ink);Rect(a,Crown+7+j,2,1,Shade(c,-20));}}
        }
        Beam(x-w/2-2,Crown+5,w+4,4,Shade(c,10));
    }
    void ThornRoom(string room)
    {
        switch(room){
            case "Memorial Steps":
                Panel(40,44,0x7c8074,3);Panel(124,40,0x747a70,5);Panel(354,40,0x7c8074,8);Panel(438,44,0x70766c,13);
                Bramble(6,T+16,15);Bramble(486,T+17,15);Bramble(6,B-7,17);Bramble(480,B-7,14);
                foreach(int x in new[]{40,124,354,438})for(int i=0;i<3;i++){int a=x-16+i*8+Next(12),b=T+3+Next(6);Rect(a,b+1,3,1,0x6e2b48);Rect(a,b,2,1,0xb9647c);}
                break;
            case "Garden Map":
                Pane(124);Pane(354);Trellis(40,54,0x74584a);Trellis(438,54,0x74584a);
                Ivy(24,Crown+4,27);Ivy(48,Crown+4,22);Ivy(424,Crown+4,24);Ivy(452,Crown+4,28);
                Bramble(18,T+17,20);Bramble(462,T+18,21);Bramble(12,B-8,16);
                for(int i=0;i<4;i++)Jar(424+i*14,B-6,11,0x8a5a4a,0xa87a64);
                for(int i=0;i<4;i++){Moss(424+i*14,B-20,0x4c6146);Disc(425+i*14,B-23,2,2,0xbb4f6d);}
                break;
            case "Luminous Blooms":
                Pane(124);Ivy(330,Crown+3,30);Ivy(372,Crown+3,25);
                BudBed(14,T+17,21,4);BudBed(466,T+17,22,5);BudBed(8,B-7,17,3);BudBed(474,B-7,18,3);BudBed(354,T+5,15,3);
                break;
            case "Marble Walk":
                MarbleCourse(0x74717a,23);
                // The marble covers a root of the shell, so its last tip goes too.
                Mend(L+23,101,12,7,L+23,111);
                foreach(int x in new[]{184,212,240,268,296})Pilaster(x,T+4,35,0x9a969c);
                Panel(40,40,0x8c888e,4);Panel(438,40,0x8c888e,9);
                Bramble(124,T+5,13);Bramble(354,T+5,12);Bramble(2,B-6,13);Bramble(488,B-6,12);
                break;
            case "Black Pool":
                Basin(240,118,0x7c8074);
                Pane(40);Pane(438);
                Bramble(124,T+8,20,false);Bramble(356,T+8,19,false);Bramble(8,B-7,17);Bramble(476,B-7,19);
                // One pale rose bush looks at its own picture.
                for(int i=0;i<5;i++){int a=112+i*6,b=T-4-i%3*4;Disc(a,b,3,3,0x6a7470);Disc(a,b-1,2,2,0xd9dccb);Rect(a-1,b-2,2,1,0xffffff);}
                break;
        }
        foreach(int x in new[]{92,168,312,392})Lives(Alive.Leaf,x,Crown+16);
        Lives(Alive.Petal,room.Length*17%90,T+2);Lives(Alive.Petal,380+room.Length*7%80,T+2);
    }

    // ---- The Crucible
    void Furnace(int x,int hot)
    {
        Rect(x-22,T-38,44,38,Ink);Rect(x-21,T-37,42,37,0x4d4049);Rect(x-21,T-37,42,2,0x8c7470);Rect(x-21,T-35,2,33,0x6a565a);Rect(x+18,T-35,3,33,0x382d38);
        Rect(x-15,T-27,30,27,0x1d0f18);
        Disc(x,T-1,14,8,0x5a1f1c);Rect(x-15,T-1,30,9,Shade(0x453a41,-20));
        for(int i=-12;i<=12;i+=5)Disc(x+i,T-3,3,2,i%2==0?0xa83a20:0x7c2a1e);
        for(int i=-12;i<=12;i+=6)Rect(x+i,T-13,2,13,0x231821);
        Rect(x-18,T-30,36,3,0x6d5a5c);Rect(x-18,T-30,36,1,0x9a8480);Rect(x-18,T-2,36,5,0x5b4a50);Rect(x-18,T-2,36,1,0x9a7a68);
        Wash(x,T+4,58,38,hot,.36);
        Lives(Alive.Coal,x,T-3);
    }
    // A sunk iron channel. Cold ones hold only ash.
    void Channel(int x,int a,int b,bool hot)
    {
        Rect(x-3,a-2,14,b-a+4,Ink);Rect(x-2,a-1,2,b-a+2,0x8a6a66);Rect(x+8,a-1,2,b-a+2,0x4a3a42);Rect(x-2,a-1,12,1,0xa08078);
        Rect(x,a,8,b-a,0x1a1016);
        if(hot){Rect(x+1,a+2,7,b-a-3,0x4a1614);Rect(x+2,a+3,5,b-a-5,0x86261a);for(int y=a+5;y<b-5;y+=9)Rect(x+2+Next(3),y,3,4,0xb23c1e);Wash(x+4,(a+b)/2,22,(b-a)/2+8,0xd8481e,.24);Lives(Alive.Melt,x+2,a+3,5,b-a-6);}
        else for(int y=a+3;y<b-3;y+=4)Rect(x+1+Next(3),y,2+Next(3),2,Shade(0x4a4048,Next(18)-9));
        for(int y=a+8;y<b-3;y+=12){Rect(x-1,y,10,2,0x3a3038);Rect(x-1,y,10,1,0x6d5a5e);Rect(x,y+2,8,1,0x120b12);}
    }
    void Chainfall(int x,int y,int n)
    {
        for(int i=0;i<n;i++){int b=y+i*4;if(i%2==0){Rect(x-1,b,4,5,Ink);Rect(x,b,2,4,0x8c8288);Rect(x,b,1,4,0xc4b8b4);}else{Rect(x,b,2,5,Ink);Rect(x,b,1,4,0x6a6068);}}
    }
    void Pulley(int x)
    {
        Dusk(x-22,Crown+12,50,25,.24);
        Beam(x-28,Crown+5,56,6,0x5d4438);
        for(int d=-1;d<=1;d+=2){Line(x+d*26,Crown+22,x+d*12,Crown+9,Ink,4);Line(x+d*26,Crown+22,x+d*12,Crown+9,0x74584a,2);}
        Disc(x,Crown+15,8,8,Ink);Disc(x,Crown+15,7,7,0x4a434c);Disc(x-1,Crown+14,6,6,0x7a6e74);Disc(x,Crown+15,4,4,0x3c343e);Disc(x,Crown+15,1,1,0xc4b8b4);
        Chainfall(x-7,Crown+16,5);Chainfall(x+6,Crown+16,4);
        // The hook and its counterweight.
        Line(x-6,Crown+36,x-10,Crown+39,Ink,3);Line(x-6,Crown+36,x-10,Crown+39,0x9a9096,1);
        Block(x+1,Crown+31,11,8,0x5a525c);
    }
    void OrderBoard(int x,int w)
    {
        Dusk(x+4,Crown+10,w,29,.4);
        Block(x,Crown+7,w,27,0x6e4a38);
        for(int j=1;j<4;j++)Rect(x,Crown+7+j*7,w,1,0x4a3028);
        for(int i=0;i<w/13;i++){int a=x+4+i*13,b=Crown+10+i*5%7,h=11+i*3%6;Rect(a+1,b+1,10,h,0x3a2624);Rect(a,b,9,h,0xc9b796);Rect(a,b,9,1,0xeadbb6);Rect(a+7,b+h-2,2,2,0xa08c70);Rect(a+4,b,1,2,0x8f3444);}
    }
    void Jig(int x,int piece)
    {
        Beam(x-28,Crown+4,56,5,0x4e464f);
        foreach(int a in new[]{x-18,x+16})Chainfall(a,Crown+8,3);
        int y=Crown+20,c=0x71686e;
        if(piece==0){
            // A forearm and a hand of iron.
            Knob(x-18,y,5,c);Block(x-13,y-4,22,8,c);Rect(x-6,y-4,2,8,0x3c343e);Knob(x+12,y,5,Shade(c,-8));
            for(int i=0;i<3;i++)Block(x+16,y-5+i*4,8,2,Shade(c,8-i*10));
        }else if(piece==1){
            // A leg with its broad foot.
            Knob(x-18,y,6,c);Block(x-12,y-5,20,10,Shade(c,-4));Knob(x+10,y,5,c);Block(x+14,y-3,9,13,Shade(c,-10));
        }else{
            // A breastplate, still open in the middle.
            Block(x-16,y-8,32,20,c);Disc(x,y+2,7,7,Ink);Disc(x,y+2,6,6,0x241a22);for(int i=0;i<6;i++)Rect(x-13+i*5,y-6,2,2,i%2==0?0xb4a8a6:0x4a424a);
        }
    }
    void Tank(int x,int w)
    {
        // A wide mouth full of melt, with a spout that keeps it full.
        Rect(x-w/2-2,T-38,w+4,38,Ink);Rect(x-w/2-1,T-37,w+2,37,0x4d4049);Rect(x-w/2-1,T-37,w+2,2,0x8c7470);Rect(x-w/2-1,T-35,2,34,0x6a565a);
        Rect(x-w/2+5,T-29,w-10,29,0x1d0f18);
        Rect(x-w/2+5,T-14,w-10,14,0x7c2418);Rect(x-w/2+5,T-14,w-10,2,0xe0602c);
        for(int i=0;i<w/6;i++)Rect(x-w/2+6+Next(w-20),T-11+Next(9),7,1,i%2==0?0xb23c1e:0x541a16);
        for(int d=-1;d<=1;d+=2){int u=x+d*w/4;Block(u-6,T-32,12,6,0x5d5058);Rect(u-3,T-26,6,12,0xb23c1e);Rect(u-2,T-26,2,12,0xf08a48);Lives(Alive.Coal,u,T-13,1);}
        Rect(x-w/2+1,T-2,w-2,5,0x5b4a50);Rect(x-w/2+1,T-2,w-2,1,0x9a7a68);
        Wash(x,T+6,w,38,0xe8562a,.32);
    }
    void Pipe(int x,int y,int w,int c)
    {
        Rect(x,y-1,w,8,Ink);Rect(x,y,w,6,c);Rect(x,y,w,1,Shade(c,20));Rect(x,y+1,w,1,Shade(c,46));Rect(x,y+4,w,2,Shade(c,-28));
        for(int a=x+8;a<x+w-3;a+=26)Block(a,y-2,4,10,Shade(c,8));
    }
    void Conveyor(int x,int w)
    {
        int y=T-14;
        Dusk(x,y+10,w,12,.4);
        for(int a=x+10;a<x+w;a+=36){Block(a,y+8,5,10,0x4a4048);Rect(a-2,T+2,9,2,0x2c242c);}
        Block(x,y-2,w,11,0x3e353d);Rect(x+2,y,w-4,3,0x2a2229);
        for(int a=x+7;a<x+w-4;a+=12)Knob(a,y+6,2,0x8a7c80);
        Rect(x,y-3,w,2,0x8c7470);
        Knob(x+1,y+3,6,0x6d6068);Knob(x+w-1,y+3,6,0x6d6068);
        Lives(Alive.Belt,x+8,y,w-16);
    }
    void CrucibleRoom(string room)
    {
        const int hot=0xe8622c;
        switch(room){
            case "Workshop Lift":
                Furnace(40,hot);Furnace(438,hot);Pulley(124);Pulley(354);
                Channel(L+3,T+22,92,false);Channel(R-11,T+22,92,false);
                Crate(6,B-9,30,12,0x6a5a5c);Barrel(50,B-7,0x6b4a3c,true);
                for(int i=0;i<3;i++){Disc(474,B-8-i*3,13-i*2,5,Ink);Disc(473,B-9-i*3,12-i*2,4,Shade(0x7a7078,i*10-10));}Disc(473,B-15,3,1,Ink);
                break;
            case "Work Order":
                OrderBoard(8,64);Furnace(124,hot);Furnace(354,hot);OrderBoard(406,42);
                Channel(L+3,T+22,92,true);Channel(R-11,192,B-34,false);
                Crate(446,B-9,34,13,0x5f5358);Crate(452,B-30,18,8,0x6a5a5c);
                break;
            case "Conveyor Hall":
                Furnace(40,hot);Furnace(438,hot);Conveyor(100,280);
                foreach(int x in new[]{186,288}){Block(x-12,Crown+5,24,17,0x5d5058);Rect(x-8,Crown+9,16,9,0x2a2229);Chainfall(x,Crown+20,1);}
                foreach(int x in new[]{136,224,322})Rubble(x,T+8,0x5a5058);
                Channel(L+3,T+22,92,false);Channel(R-11,T+22,92,true);
                Barrel(2,B-7,0x6b4a3c);Barrel(18,B-5,0x5d4a48,true);Crate(446,B-9,34,13,0x5f5358);
                break;
            case "Molten Channel":
                Tank(40,66);Tank(438,66);
                Pipe(76,T-24,326,0x6a5c62);
                Block(222,Crown+4,36,24,0x5d5058);Disc(240,Crown+16,9,9,Ink);Disc(240,Crown+16,8,8,0x8a7c80);Disc(240,Crown+16,5,5,0x3c343e);for(int i=0;i<4;i++)Line(240,Crown+16,240+(int)(7*Math.Cos(i*1.571+.4)),Crown+16+(int)(7*Math.Sin(i*1.571+.4)),0xb4a8a6,2);
                foreach(int x in new[]{L+3,R-11}){Channel(x,T+22,92,true);Channel(x,192,B-8,true);}
                break;
            case "Assembly Floor":
                Jig(40,0);Jig(124,1);Jig(354,2);Furnace(438,hot);
                Channel(R-11,192,B-34,true);Channel(L+3,192,B-34,false);
                Crate(446,B-9,34,13,0x5f5358);
                // Parts that wait for the next order.
                Knob(2,B-9,7,0x6d6068);Knob(18,B-7,5,0x7a6e74);Block(28,B-10,20,6,0x5d5058);
                break;
        }
    }

    // ---- The Blackwake
    void Lookout(int x,int y,bool calm){Porthole(x,y,calm);Lives(Alive.Porthole,x,y,calm?1:0);}
    void RopeLadder(int x)
    {
        for(int j=0;j<40;j++){int a=(int)(1.6*Math.Sin(j*.3));foreach(int d in new[]{-9,9}){Rect(x+d+a+1,Crown+j+1,2,1,0x2c211f);Rect(x+d+a,Crown+j,2,1,j%3==0?0x7d6240:0xc0a06c);}}
        for(int j=4;j<40;j+=8){Rect(x-10,Crown+j+2,22,1,0x2c211f);Rect(x-10,Crown+j,22,2,0x8a6846);Rect(x-10,Crown+j,22,1,0xb8946a);}
    }
    void Rail(int x,int w)
    {
        for(int a=x+5;a<x+w-2;a+=10){Rect(a-1,T-19,5,18,Ink);Rect(a,T-18,3,17,0x7a5a44);Rect(a,T-18,1,17,0xa88464);Rect(a-1,T-11,5,4,0x8f6c50);}
        Block(x,T-22,w,4,0x97765a);Block(x,T-4,w,3,0x6b4c3c);
    }
    void Net(int x,int w,int h)
    {
        // A diamond mesh that hangs in shallow swags between its pegs.
        for(int i=0;i<=w;i++){
            int swag=(int)(5*Math.Sin(i%28*Math.PI/28)),drop=h-6+swag;
            for(int j=0;j<=drop;j++){
                bool cord=(i+j-swag/2+80)%9==0 || (i-j+swag/2+90)%9==0,hem=j==drop || j==0;
                if(!cord && !hem)continue;
                Rect(x+i+1,Crown+8+j,1,1,0x2c211f);Rect(x+i,Crown+7+j,1,hem?2:1,hem?0xb8946a:(i+j)%18<9?0xa88c62:0x82694a);
            }
        }
        for(int a=x-2;a<=x+w+2;a+=14)Knob(a,Crown+6,1,0xc89c5c);
    }
    void GunPort(int x)
    {
        // The lid is up. Outside there is only night, and the barrel points at it.
        Block(x-17,Crown+5,34,5,0x6b4c3c);Rect(x-15,Crown+10,30,20,Ink);Rect(x-14,Crown+11,28,18,0x101a30);
        foreach(var (a,b) in new[]{(-10,14),(6,13),(11,20),(-6,19)})Rect(x+a,Crown+b,1,1,0x8ea6d0);
        Rect(x-16,Crown+29,32,3,0x97765a);Rect(x-16,Crown+29,32,1,0xc0a07c);
        // Seen from behind: breech, trunnions and carriage.
        int y=T+9;
        Slant(x-13,y,26,7,12);
        for(int j=0;j<18;j++){int w=5+j/6;Rect(x-w-1,Crown+17+j,2*w+3,1,Ink);Rect(x-w,Crown+17+j,2*w+1,1,0x3c4250);Rect(x-w,Crown+17+j,3,1,0x6a7284);Rect(x+w-2,Crown+17+j,3,1,0x272b38);}
        Rect(x-8,T-12,17,2,0x8a7350);
        Block(x-13,T-6,26,11,0x6b4634);Rect(x-13,T-1,26,1,0x4a2e26);
        Knob(x,T-6,7,0x4a5060);Knob(x,T-6,2,0x7a8294);
        foreach(int a in new[]{x-12,x+12}){Knob(a,y-3,4,0x7d5a40);Rect(a,y-3,1,1,0xd1a868);}
    }
    void Damp(HallStone s,int high)
    {
        // The water stood this high once, and left its line.
        for(int x=L;x<=R;x++){
            int line=T-high+(int)(2*Math.Sin(x*.05)+Math.Sin(x*.17));
            for(int y=line;y<T;y++)Dim(x,y,y<line+2?.5:.24);
            if((x/5*7)%3!=0)Rect(x,line-1,1,1,0x857c68);
        }
        for(int y=T;y<=B;y++){for(int x=L-6;x<L;x++)Dim(x,y,.3);for(int x=R+1;x<R+7;x++)Dim(x,y,.3);}
    }
    void Stern(int x,int w)
    {
        int y=Crown+6;
        Block(x-w/2-3,y-2,w+6,31,0x7a5a44);Rect(x-w/2,y+1,w,25,Ink);
        for(int i=0;i<4;i++){
            int a=x-w/2+1+i*w/4,q=w/4-2;
            for(int j=0;j<24;j++)Rect(a,y+1+j,q,1,j<7?0x1b2c4c:j<14?0x24435a:j<18?0x2f6a74:0x1c3347);
            Rect(a,y+15,q,1,0x79b2b8);Rect(a+1,y+2,3,1,0x5f93a4);Rect(a+1+i%3,y+5+i%2*3,1,1,0xd4e6e4);
            Rect(a+q,y+1,2,24,0x97765a);Rect(a+q,y+1,1,24,0xc0a07c);
        }
        Rect(x-w/2,y+11,w,2,0x97765a);Rect(x-w/2,y+11,w,1,0xc0a07c);
        Block(x-w/2-5,y+28,w+10,4,0x8f6c50);
        Wash(x+8,T+24,w*3/4,26,0x6cc0cc,.2);
        Lives(Alive.Water,x-w/2+1,y+16,w-2);
    }
    void Charts(int x,int w)
    {
        Dusk(x+4,Crown+9,w,30,.4);
        Block(x,Crown+6,w,31,0x6b4c3c);
        for(int k=0;k<2;k++){
            int y=Crown+9+k*14;Rect(x+3,y,w-6,11,0x261b22);
            if(k==0)for(int i=0;i<(w-10)/7;i++){Knob(x+8+i*7,y+7,2,i%3==1?0xb09a78:0xd4c4a0);if(i%2==0)Knob(x+8+i*7,y+3,1,0xc4b08c);}
            else for(int i=0,a=x+5;a<x+w-9;i++){int q=3+i*5%3,h=7+i*3%4;Rect(a,y+11-h,q,h,new[]{0x6d3a44,0x3f6272,0x7a6a44,0x4c4a6c}[i%4]);Rect(a,y+11-h,1,h,Shade(new[]{0x6d3a44,0x3f6272,0x7a6a44,0x4c4a6c}[i%4],34));a+=q+(i%4==3?4:1);}
        }
    }
    void Timbers(HallStone s)
    {
        for(int x=L+34;x<R;x+=94)if(Math.Abs(x-240)>40){Rect(x,T,7,B-T,Shade(s.Floor,-30));Rect(x+1,T,4,B-T,Shade(s.Floor,-8));Rect(x+1,T,1,B-T,Shade(s.Floor,20));}
    }
    void Coil(int x,int y)
    {
        Ground(x+3,y+1,15,5);
        for(int i=0;i<3;i++){Disc(x,y-i*2,13-i*2,5,Ink);Disc(x,y-1-i*2,12-i*2,4,Shade(0xa68658,i*9-12));for(int a=-8;a<9;a+=4)Rect(x+a,y+2-i*2,1,1,0x6a5236);}
        Disc(x,y-6,4,1,Ink);
    }
    // Two equal puddles of the shell lie above each other here. The planks go on over the upper one, and a small one is left behind the beam.
    void OnePuddle()
    {
        for(int y=48;y<=59;y++)for(int x=L+4;x<L+54;x++){
            Rect(x,y,1,1,pixels[(y+top)*width+x+100+left]);
            int reach=11+(y/8*5+y/21*3)%4;
            if(x<L+reach+5)Dim(x,y,x<L+reach?.36:.16);
        }
        Puddle(35,53,12);
    }
    void ShipRoom(string room,HallStone s,bool calm)
    {
        if(room=="Cargo Manifest")OnePuddle();
        Timbers(s);
        switch(room){
            case "Ghost Gangplank":
                Lookout(40,T-20,calm);Lookout(438,T-20,calm);
                Rail(119,36);Rail(325,58);RopeLadder(105);
                // The plank itself is drawn in and lies along the wall.
                Block(326,T+2,54,5,0x8a6a50);for(int a=334;a<378;a+=10)Rect(a,T+2,2,5,0x5a4234);
                Coil(18,B-8);Barrel(472,B-7,0x74513a);
                break;
            case "Cargo Manifest":
                Lookout(124,T-20,calm);
                Net(10,60,26);Net(326,54,26);
                Crate(14,T+10,28,17,0x7a5a44);Crate(46,T+11,20,12,0x8a6846);Crate(20,T-14,18,9,0x6d5140);
                Crate(330,T+10,24,15,0x8a6846);Crate(358,T+11,20,11,0x74543f);
                Barrel(424,T+12,0x74513a);Barrel(440,T+15,0x80593c,true);Barrel(456,T+12,0x6d5140);
                Crate(4,B-8,30,15,0x74543f);Crate(446,B-8,34,14,0x7a5a44);Crate(454,B-30,18,9,0x8a6846);
                break;
            case "Cannon Deck":
                foreach(int x in Bays)GunPort(x);
                Rail(182,116);
                foreach(int x in new[]{94,382}){for(int i=0;i<3;i++)Knob(x-6+i*6,T+7,2,0x4a5060);for(int i=0;i<2;i++)Knob(x-3+i*6,T+3,2,0x4a5060);}
                Coil(16,B-8);Barrel(474,B-7,0x74513a,true);
                break;
            case "Flooded Hold":
                Damp(s,15);Lookout(124,T-22,calm);Lookout(354,T-22,calm);
                foreach(var (x,y,w) in new[]{(14,T+20,22),(40,B-10,25),(96,B-7,15),(440,T+19,24),(462,B-12,25),(404,B-7,14),(192,T+13,17),(300,T+14,13)}){Puddle(x,y,w);if(w>16)Lives(Alive.Drip,x,y,w);}
                // Planks have sprung, and one barrel floated until it did not.
                for(int i=0;i<3;i++){int y=Crown+9+i*8,c=Shade(0x7a5f4a,-i*9);Block(196+i*5%9,y,84-i*7,5,c);foreach(int a in new[]{202,266-i*4}){Rect(a,y+2,2,2,0x2c211f);Rect(a,y+2,1,1,0xa4a9b0);}}
                foreach(int a in new[]{212,247,261})for(int j=0;j<13;j++)Rect(a+j%3/2,T-9+j,1,1,j%4==0?0x9cc6c6:0x4f7c86);
                Barrel(478,T+13,0x5d5548);Crate(8,T+7,24,12,0x5f5646);
                break;
            case "Captain's Quarters":
                Lookout(40,T-20,calm);Charts(96,56);Stern(354,60);
                Drawers(410,T+5,40,20,0x6b4c3c);Knob(420,T-22,4,0x5f93a4);Rect(432,T-20,10,2,0xd4c4a0);
                Line(284,Crown+3,284,Crown+9,0x2c211f);Lives(Alive.Lamp,284,Crown+9);
                Wash(284,T+4,46,30,0xffb45c,.22);
                Crate(4,B-8,32,14,0x6b4634);Rect(4,B-16,32,2,0xa5834f);Rect(17,B-18,6,6,0xa5834f);
                Coil(470,B-9);
                break;
        }
    }

    // ---- The Scorpion God's Den
    void Scarab(int x)
    {
        Dusk(x-23,T-34,50,30,.34);Disc(x,T-19,15,13,0x3f2c42);Disc(x,T-20,14,12,0xb28440);Disc(x-1,T-21,12,10,0xd2a24e);Disc(x-3,T-23,7,5,0xe6bd68);
        Rect(x-1,T-31,2,22,0x7a5230);Rect(x-9,T-25,18,2,0x7a5230);Disc(x,T-29,4,3,0x3d8a88);Rect(x-2,T-31,3,1,0xa8e0c8);
        for(int d=-1;d<=1;d+=2){Line(x+d*13,T-24,x+d*21,T-31,0xd2a24e,2);Line(x+d*13,T-15,x+d*21,T-9,0xa87a3c,2);}
    }
    void Heavens(int x,int w,int seed)
    {
        int y=Crown+7,h=26;
        Block(x-2,y-2,w+4,h+4,0x9a7a48);Rect(x,y,w,h,0x141a38);
        for(int j=0;j<h;j++)for(int i=0;i<w;i+=2)if((i/2+j)%2==0 && Math.Abs(j-h*.5-5*Math.Sin(i*.05+seed))<3)Rect(x+i,y+j,2,1,0x1f2b54);
        for(int i=0;i<w/3;i++)Rect(x+2+Next(w-4),y+2+Next(h-4),1,1,0x5f74a8);
        // A few larger lights in a loose arc. No line joins them.
        for(int i=0;i<w/11;i++){int a=x+7+i*11,b=y+h/2+(int)(7*Math.Sin(i*1.1+seed));Rect(a-1,b,3,1,0xb8c8e4);Rect(a,b-1,1,3,0xb8c8e4);Rect(a,b,1,1,0xffffff);if((i+seed)%3==1)Lives(Alive.Star,a,b,seed);}
    }
    void VenomDrain(int x)
    {
        // A mouth in the wall. The stain is old and dry on the floor.
        for(int j=0;j<17;j++){
            int w=(int)(11*Math.Sqrt(1-j*j/300.0)+1.6*Math.Sin(j*.9+x));
            for(int i=-w;i<=w;i++)Nudge(x+i,T+j,-14);
            Rect(x-w+2,T+j,2*w-4,1,j<4?0x536b38:j<11?0x4a5a38:0x4c5139);if(j<9)Rect(x-w+4,T+j,w-j/2,1,j<3?0x8aa850:0x617a3e);
        }
        Block(x-16,T-19,32,17,0x6a5678);Rect(x-11,T-15,22,14,Ink);Rect(x-10,T-14,20,12,0x141a14);
        for(int i=-8;i<10;i+=5){Rect(x+i,T-15,2,13,0x574460);Rect(x+i,T-15,1,13,0x8c76a0);}
        Rect(x-10,T-4,20,3,0x6f8c3e);Rect(x-8,T-4,8,1,0xb4cc74);
        for(int i=0;i<4;i++)Rect(x-9+i*6,T-2,2,3+i*5%4,0x7c9c48);
    }
    void Dial(int x,int y,int r,double tilt)
    {
        for(int k=0;k<3;k++){
            int c=k==0?0x3f2c42:k==1?0x9a7238:0xcf9f52;double q=k==0?r+2:k==1?r:r-1;int dx=k==0?2:k==1?0:-1;
            for(int j=-r-3;j<=r+3;j++)for(int i=-r-3;i<=r+3;i++){double a=i*Math.Cos(tilt)+j*Math.Sin(tilt),b=(j*Math.Cos(tilt)-i*Math.Sin(tilt))*1.5;if(a*a+b*b<=q*q)Rect(x+i+dx,y+j+dx,1,1,c);}
        }
        for(int i=0;i<12;i++){double a=i*Math.PI/6,u=(r-3)*Math.Cos(a),v=(r-3)*Math.Sin(a)/1.5;Rect(x+(int)(u*Math.Cos(tilt)-v*Math.Sin(tilt)),y+(int)(u*Math.Sin(tilt)+v*Math.Cos(tilt)),1,1,0x7a5230);}
        double hand=tilt*2+x;Line(x,y,x+(int)((r-5)*Math.Cos(hand)),y+(int)((r-5)*Math.Sin(hand)/1.5),0x5a3a2c,2);
        Disc(x,y,3,2,0x3d8a88);Rect(x-1,y-1,2,1,0xa8e0c8);
    }
    void Hollowed(int x,int y,int r)
    {
        Disc(x+1,y+1,r+3,r+2,0x32263c);Disc(x-1,y-1,r+2,r+1,0x7a648a);Disc(x,y,r+1,r,0x3a2c46);Disc(x+1,y+1,r-1,Math.Max(1,r-2),0x100c18);
        for(int i=0;i<5;i++)Rect(x-r+i*r/2,y+r-1+i%2,3,2,0xb58a58);
    }
    void Husk(int x,int y,int n,int c,int d)
    {
        // A shed skin: thin, pale and empty.
        Ground(x+3,y,n*4,3,.4);
        for(int i=0;i<n;i++){int a=x+d*i*6,r=5-i/2;Disc(a,y-4,r+1,r,Ink);Disc(a,y-4,r,Math.Max(1,r-1),c);Rect(a-r+1,y-3-r/2-1,r,1,Shade(c,34));Rect(a,y-3,r-1,2,Shade(c,-42));}
        for(int i=0;i<3;i++)Line(x+i*d*5,y-2,x+i*d*5-3,y+2,Shade(c,-20));
        Line(x+d*(n*6-4),y-5,x+d*(n*6+2),y-12,Shade(c,-10),2);Line(x+d*(n*6+2),y-12,x+d*(n*6-3),y-15,c,2);
    }
    // Sand has come in along the walls. It lies highest in the corners, and it runs out before each door.
    void Sandbanks()
    {
        int Old(int i,int middle,int reach)=>Math.Abs(i-middle)<44?0:(int)(3+3*Math.Sin(i*.061+seed)+2*Math.Sin(i*.17)+Math.Max(0,Math.Abs(i-middle)-reach)*.2);
        // 0 is the back wall, 1 the near wall, 2 the left wall and 3 the right wall.
        const int Reach=30,Plain=19;
        var banks=new int[4][];
        for(int wall=0;wall<4;wall++){
            bool flat=wall<2;
            int from=flat?L:T,to=flat?R:B,shift=wall==0?0:wall==1?91:31,middle=wall==0?240:wall==1?331:176,reach=wall==0?170:wall==1?180:60;
            var high=banks[wall]=new int[to-from+1];
            for(int i=from;i<=to;i++){
                int far=Math.Abs(i+shift-middle);
                double swell=2.2+3.4*Math.Sin(i*.043+seed*1.7+wall*2)+1.6*Math.Sin(i*.109+wall),corner=Math.Max(0,far-reach)*.2,door=Math.Clamp((far-46)/26.0,0,1);
                // A heap in a corner has slid a little, here and there.
                if(corner>1)corner=corner*Math.Sqrt(corner/15)+1.4*Math.Sin(i*.13+wall);
                high[i-from]=Math.Min(Reach-8,(int)((swell+corner)*door));
            }
            (int X,int Y) Spot(int i,int k)=>wall==0?(i,T+k):wall==1?(i,B-k):wall==2?(L+k,i):(R-k,i);
            int Get(int i,int k){var (x,y)=Spot(i,k);return pixels[(y+top)*width+x+left];}
            for(int i=from;i<=to;i++){
                int was=Old(i+shift,middle,reach)+2;
                if(was>2)for(int k=0;k<was;k++){
                    // The floor is mirrored outward. Where that would reach the inlay and its studs, the same course goes on from nearer the middle.
                    int at=i,mirror=2*was;
                    while(mirror-k>Plain && at+shift!=middle){
                        at+=Math.Sign(middle-at-shift)*Math.Min(Math.Abs(middle-at-shift),flat?40:54);
                        mirror=2*(Old(at+shift,middle,reach)+2);
                        if(k>=mirror/2)mirror=2*k;
                    }
                    var (x,y)=Spot(i,k);Rect(x,y,1,1,Get(at,mirror-k));
                }
                for(int k=0;k<2;k++){var (x,y)=Spot(i,k);Dim(x,y,.4);}
            }
        }
        // All four banks are one body of sand, so a corner has no seam. Above 0 is sand, and the number says how deep it lies.
        int wide=R+1-L,tall=B+1-T;
        var depth=new float[wide*tall];
        for(int y=0;y<tall;y++)for(int x=0;x<wide;x++){
            int up=y,down=tall-1-y,near=x,away=wide-1-x;
            if(up>=Reach && down>=Reach && near>=Reach && away>=Reach){x=wide-Reach-1;continue;}
            float a=Math.Max(up<Reach && banks[0][x]>0?banks[0][x]-up:-99,down<Reach && banks[1][x]>0?banks[1][x]-down:-99),
                q=Math.Max(near<Reach && banks[2][y]>0?banks[2][y]-near:-99,away<Reach && banks[3][y]>0?banks[3][y]-away:-99);
            float most=Math.Max(a,q),both=Math.Max(0,12-Math.Abs(a-q));
            depth[y*wide+x]=most<-12?-99:most+both*both/48;
        }
        const int body=0xb58a58;
        int[] tones={Shade(body,-46),Shade(body,-31),Shade(body,-17),Shade(body,-4),Shade(body,20)};
        for(int y=0;y<tall;y++)for(int x=0;x<wide;x++){
            if(y>=Reach && tall-1-y>=Reach && x>=Reach && wide-1-x>=Reach){x=wide-Reach-1;continue;}
            float d=depth[y*wide+x];
            if(d<=0){
                // The banks at the back and on the left throw a thin shadow on the floor.
                if(x>0 && depth[y*wide+x-1]>0 || y>0 && depth[(y-1)*wide+x]>0)Dim(L+x,T+y,.3);
                continue;
            }
            float Deep(int i,int j)=>Math.Max(-3,depth[Math.Clamp(y+j,0,tall-1)*wide+Math.Clamp(x+i,0,wide-1)]);
            // Shade lies only at the foot of the back wall and of the left wall. Everywhere else the heap has one tone.
            int wall=Math.Min(x,y),shade=6+(int)(1.6*Math.Sin((x+y)*.13));
            int tone=wall<3?0:wall<shade?1:2;
            if(d<=3){
                float gx=Deep(2,0)-Deep(-2,0),gy=Deep(0,2)-Deep(0,-2),face=gx+gy;
                // The slope that looks to the upper left is lit, and the one that looks away is not.
                if(face>1.5f)tone=d<=1?4:3;else if(face<-1.5f && d<=2)tone=Math.Min(tone,1);
            }else{
                int run=x+y*3;
                if(tone==2 && ((int)d==5 && run%67<13 || (int)d==9 && (run+31)%73<11))tone=1;
            }
            Rect(L+x,T+y,1,1,tones[tone]);
        }
        // A few grains have gone farther.
        for(int wall=0;wall<4;wall++){
            int from=wall<2?L:T;var high=banks[wall];
            for(int i=6;i<high.Length-6;i++){
                if(high[i]!=1 || high[i-1]==1 && high[i+1]==1)continue;
                int d=high[i-1]>1?1:-1;
                for(int n=0;n<4;n++){
                    int at=from+Math.Clamp(i+d*(2+n*3+Next(3)),0,high.Length-1),k=1+Next(4);
                    Rect(wall==2?L+k:wall==3?R-k:at,wall==0?T+k:wall==1?B-k:at,1,1,tones[n%2==0?3:1]);
                }
            }
        }
    }
    void SunRoom(string room)
    {
        Sandbanks();
        // Each room has its own leaks in the roof. Under the painted stars there are none.
        switch(room){
            case "Sun Door":Lives(Alive.Sand,175,Crown+3,0,T-Crown);Lives(Alive.Sand,304,Crown+3,2,T-Crown);break;
            case "Poison Walk":Lives(Alive.Sand,73,Crown+3,3,T-Crown);Lives(Alive.Sand,330,Crown+3,0,T-Crown);break;
            case "Dormant Nest":Lives(Alive.Sand,292,Crown+3,4,T-Crown);break;
        }
        switch(room){
            case "Sun Door":
                foreach(int x in Bays)Scarab(x-3);
                Statue(4,T+16,0x4b3f58,0xe7bd5e);Statue(477,T+16,0x4b3f58,0xe7bd5e);
                Jar(10,B-9,18,0x9c6240,0xe7c070);Jar(474,B-8,18,0x9c6240,0xe7c070);
                break;
            case "Star Map":
                Heavens(6,68,1);Heavens(96,58,3);Heavens(325,58,5);Heavens(404,68,7);
                Jar(474,T+13,20,0x3f7276,0xe7c070);Jar(8,B-9,22,0x3f7276,0xe7c070);Jar(23,B-6,14,0x57406a,0xe7c070);
                break;
            case "Poison Walk":
                foreach(int x in new[]{40,124,354,438})VenomDrain(x);
                Scarab(240);
                Jar(200,T+8,17,0x57406a,0xe7c070);Jar(284,T+8,20,0x57406a,0xe7c070);
                Statue(478,B-6,0x4b3f58,0xe7bd5e);Jar(6,B-8,16,0x6f8058,0xc9b06a);
                break;
            case "Constellation Hall":
                Dial(188,T-19,18,-.5);Dial(240,T-20,18,.15);Dial(292,T-19,18,.6);
                Heavens(326,56,2);Heavens(98,56,6);
                Statue(4,T+16,0x4b3f58,0xe7bd5e);Statue(477,T+16,0x4b3f58,0xe7bd5e);
                Jar(476,B-8,18,0x3f7276,0xe7c070);
                break;
            case "Dormant Nest":
                foreach(var (x,y,r) in new[]{(24,-8,8),(56,-14,6),(112,-10,9),(140,-17,5),(340,-15,6),(366,-7,9),(414,-12,7),(446,-6,9)})Hollowed(x,y,r);
                Husk(12,T+15,5,0x9a8468,1);Husk(470,T+14,5,0xa89478,-1);Husk(466,B-9,4,0x9a8468,-1);
                for(int i=0;i<4;i++){Disc(4+i*9,B-7-i%2*4,4,5,Ink);Disc(4+i*9,B-7-i%2*4,3,4,0xb8a88c);Rect(2+i*9,B-10-i%2*4,2,2,0xeadcc0);}
                break;
        }
    }

    // ---- The Crystal Abyss
    void IcePane(int x,int w,bool mirrored=false)
    {
        int y=T-35,h=33;
        Rect(x-w/2-1,y,w+2,h,Ink);Rect(x-w/2,y+1,w,h-2,0x5f86ac);Rect(x-w/2,y+1,w,1,0xc4e6f4);Rect(x-w/2,y+1,1,h-2,0x9cc4dc);
        Rect(x-w/2+2,y+3,w-4,h-6,0x86bcd4);
        for(int j=0;j<h-6;j++){
            int depth=j<9?0x9fd2e4:j<18?0x86bcd4:0x6fa3c4;Rect(x-w/2+2,y+3+j,w-4,1,depth);
            for(int k=0;k*46<w+30;k++)foreach(var (off,q) in new[]{(20,7),(31,2)}){
                int a=mirrored?x+w/2-3-off-q+j*2/3-k*46+14:x-w/2+2+off-j*2/3+k*46;
                int from=Math.Max(a,x-w/2+2),to=Math.Min(a+q,x+w/2-2);
                if(to>from)Rect(from,y+3+j,to-from,1,0xd9f6ff);
            }
        }
        Rect(x-w/2+2,y+h-5,w-4,2,0x4f7ea4);
        Wash(x+6,T+20,w*3/4,22,0x9fe4ff,.2);
    }
    void Lens(int x,int r)
    {
        int y=T-19;
        Dusk(x-r+4,y-r+8,2*r+4,2*r-4,.35);
        foreach(int d in new[]{-1,1}){Line(x+d*4,y+r-2,x+d*(r-2),T+3,Ink,4);Line(x+d*4,y+r-2,x+d*(r-2),T+3,d<0?0xa8844c:0x7a5c38,2);}
        Disc(x,y,r+4,r+4,Ink);Disc(x,y,r+3,r+3,0x7a5c38);Disc(x-1,y-1,r+2,r+2,0xc9a462);Disc(x,y,r,r,Ink);Disc(x,y,r-1,r-1,0x5f93b8);
        Disc(x+1,y+2,r-3,r-4,0x86bcd4);Disc(x+2,y+4,r/2,r/2,0xb4e2f0);
        for(int j=0;j<r;j++)Rect(x-r/2+(r-j)/2,y-r+3+j,2,1,0xe4fbff);
        for(int i=0;i<8;i++)Rect(x-1+(int)((r+2)*Math.Cos(i*.785)),y-1+(int)((r+2)*Math.Sin(i*.785)),2,2,0xf0d89a);
        Wash(x+16,T+30,30,26,0xbfeaff,.24);
    }
    void Gloss(HallStone s,int depth)
    {
        // Ice so smooth that the wall lies in it. It is still floor.
        int c=Shade(s.Floor,16);
        int foot=Shade(c,-22),low=Shade(c,-6),lit=Shade(c,6),wide=R+1-L;
        // Nothing on the floor is as blue as the crystals that grow out of it, so they stay whole.
        var grown=new bool[wide*(B+1-T)];
        for(int y=T+2;y<=B;y++)for(int x=L;x<=R;x++){
            int across=Math.Min(x-L,R-x),e=Math.Min(across,Math.Min(y-T-2,B-y));
            // The middle of the floor stays as it is.
            if(e>=depth+5){x=R-depth-5;continue;}
            ref int at=ref pixels[(y+top)*width+x+left];
            int cell=(y-T)*wide+x-L;
            if((at&255)>=0x8c){grown[cell]=true;continue;}
            if(e>=depth-5){
                double wave=depth+3*Math.Sin(x*.05+y*.04)+2*Math.Sin(x*.13-y*.09);
                if(e>=wave)continue;
                at=e>=wave-1?0x7396b4:0;
            }else at=0;
            int k=(x+y*2+800)%120;
            if(at==0)at=k<5?0x5f83a6:k is >8 and <11?0x557698:e<6?foot:e<13?low:lit;
            // A crystal keeps its foot dark on the new ice.
            if(y>T+3 && (grown[cell-wide] || x>L+1 && grown[cell-wide-2]))Dim(x,y,.42);
        }
        for(int x=L;x<=R;x++)for(int y=T+2;y<T+14;y++)if(!grown[(y-T)*wide+x-L])Dim(x,y,y<T+5?.45:.24);
    }
    void Thread(int x,int y,int a,int b,int sag)
    {
        int n=Math.Max(Math.Abs(a-x),Math.Abs(b-y));
        for(int i=0;i<=n;i++){double t=i/(double)n;int u=x+(int)Math.Round((a-x)*t),v=y+(int)Math.Round((b-y)*t+4*t*(1-t)*sag);Rect(u,v+1,1,1,0x24304e);Rect(u,v,1,1,i%9==0?0xffffff:0xb4cce8);}
    }
    void Spindle(int x,int y,int h)
    {
        for(int j=0;j<h;j++){int w=1+(int)(5*Math.Sin(j*Math.PI/h));Rect(x-w-1,y+j,2*w+3,1,Ink);Rect(x-w,y+j,2*w+1,1,j%3==0?0x8ea6d4:0xb4cce8);Rect(x-w,y+j,Math.Max(1,w/2+1),1,0xe4f2ff);Rect(x+w-1,y+j,2,1,0x6a80b4);}
        Rect(x-1,y-5,3,6,Ink);Rect(x,y-5,1,5,0xc9a462);Rect(x-1,y+h,3,5,Ink);Rect(x,y+h,1,4,0xc9a462);
    }
    void Cluster(int x,int y,int h,int c){Crystal(x,y,h,c);Lives(Alive.Glint,x,y-h,3,h);}
    void IceRoom(string room,HallStone s)
    {
        const int cyan=0x6cc6dc,violet=0x8086dc;
        switch(room){
            case "Glacial Mirror":
                IcePane(79,140);
                foreach(int x in new[]{40,118}){Rect(x-1,T-33,2,28,0x4f7ea4);Rect(x-1,T-33,1,28,0xc4e6f4);}
                Cluster(-4,T+19,30,cyan);Cluster(336,T+9,34,violet);Cluster(352,T+13,26,cyan);Cluster(368,T+9,19,violet);
                Cluster(470,T+17,40,violet);Cluster(486,T+25,25,cyan);Cluster(8,B-8,30,cyan);Cluster(474,B-9,24,violet);
                break;
            case "Survey Lens":
                Lens(124,16);IcePane(354,40);
                for(int i=0;i<4;i++){Block(18+i*13,T-20+i%2*3,9,17-i%2*3,0x5f7ea4);Rect(20+i*13,T-15,5,1,0xb4d4e8);}
                Block(14,T-3,56,4,0xa8844c);
                Cluster(470,T+17,36,violet);Cluster(452,T+12,19,cyan);Cluster(12,B-9,34,cyan);Cluster(30,B-6,20,cyan);
                break;
            case "Reflecting Lake":
                Gloss(s,25);IcePane(240,122);
                for(int i=0;i<13;i++){int x=184+i*9,h=8+i*7%11;for(int j=0;j<h;j++)Rect(x+j/5,T-34+j,Math.Max(1,4-j/3),1,j%4==0?0xe4fbff:0xb4e2f0);}
                Cluster(12,T+16,34,cyan);Cluster(28,T+11,20,violet);Cluster(478,T+16,30,violet);
                Lives(Alive.Water,L+30,B-9,120);Lives(Alive.Water,330,B-11,130);
                break;
            case "Paired Reflections":
                foreach(int m in new[]{40,124,240,354,438}){IcePane(m-16,24);IcePane(m+16,24,true);Rect(m-2,T-37,4,36,Ink);Rect(m-1,T-36,2,34,0x9cc4dc);}
                foreach(int d in new[]{-1,1}){Cluster(240+d*236,T+19,34,d<0?cyan:violet);Cluster(240+d*232,B-9,36,d<0?cyan:violet);Cluster(240+d*214,B-6,20,d<0?cyan:violet);}
                break;
            case "Threaded Grotto":
                Spindle(40,T-28,19);Spindle(124,T-27,17);Spindle(354,T-28,19);Spindle(438,T-26,16);
                Thread(L+2,Crown+6,40,T-20,3);Thread(40,T-20,124,T-19,7);Thread(L+2,T-5,124,T-23,5);Thread(124,T-22,203,Crown+5,4);
                Thread(277,Crown+5,354,T-20,4);Thread(354,T-19,438,T-18,7);Thread(354,T-23,R-2,T-6,4);Thread(438,T-19,R-2,Crown+7,3);
                Thread(96,Crown+4,40,T-14,4);Thread(384,Crown+4,438,T-13,4);
                Lives(Alive.Thread,40,T-20,84,7);Lives(Alive.Thread,354,T-19,84,7);
                Cluster(8,T+18,36,cyan);Cluster(474,T+19,40,violet);Cluster(10,B-9,30,cyan);Cluster(28,B-6,18,violet);
                break;
        }
    }
}
