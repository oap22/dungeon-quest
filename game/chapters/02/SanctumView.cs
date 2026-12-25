using System;
using System.Linq;
using Godot;

// What gives each room of the Elder Sanctum its shape: pillars, shelves, planters, hedges and the great door.
public partial class Room
{
    /// <summary>Height of the drawing above the lower edge of the footprint.</summary>
    static int Tall(Visit.Fitting f)=>f.Kind switch{"pillar"=>70,"shelf"=>42,"planter"=>30,"table"=>26,"pool"=>0,"root"=>22,"stag"=>54,"drawers"=>44,"fallen"=>30,"bed"=>26,"hedge" or "bramble"=>(int)(f.Body.Deep*2)+16,_=>24};
    /// <summary>Whoever walks behind something tall is covered by it, hero and foe alike.</summary>
    void Coverings(System.Collections.Generic.List<(float Y,Action Draw)> standing)
    {
        foreach(var f in visit.Fittings){
            int foot=(int)(f.Body.At.Y+f.Body.Deep),wide=f.Kind=="pillar"?11:(int)f.Body.Wide,high=Tall(f),x=(int)f.Body.At.X;
            // A hedge runs away from the eye, so only its far end can cover anyone.
            bool hedge=f.Kind is "hedge" or "bramble";
            float edge=hedge?f.Body.At.Y-f.Body.Deep+3:foot-2;
            if(high==0)continue;
            int top=Math.Max(View.Top,foot-high);
            bool Behind(System.Numerics.Vector2 p)=>p.Y<edge && Math.Abs(p.X-x)<wide+30 && p.Y>foot-high-8;
            if(!Behind(visit.Feet) && !Array.Exists(visit.Hero.Fight.Foes,foe=>foe.Life>0 && !foe.Below && Behind(foe.Enemy)))continue;
            standing.Add((edge,()=>frame.BlitRect(hallShell,new(x-wide-View.Left,top-View.Top,wide*2,foot-top),new Vector2I(x-wide,top)-new Vector2I(View.Left,View.Top)+Canvas.Window.Position)));
        }
    }
    partial void RiverLantern(ref float wait)
    {
        if(visit.Challenge is RiverTrial t && (t.Lantern && t.Alive || visit.BrambleNear!=null || visit.Brambles && visit.AtObject))
            wait=t.Alive?t.Recharge:0;
    }
    void SanctumDetails(RiverTrial t)
    {
        if(visit.Temple.Door!="grove")return;
        if(visit.Chamber.Name=="Atrium"){
            // Each bowl beside the great door burns once its brazier does.
            if(visit.Has("West brazier"))Flames(178,8,8,17);
            if(visit.Has("East brazier"))Flames(302,8,8,17);
        }
        if(t.Stair)HeartStones(t);
        if(visit.BrambleNear is {} near){
            int x=(int)near.Body.At.X,y=(int)Math.Clamp(visit.Feet.Y,near.Body.At.Y-near.Body.Deep+8,near.Body.At.Y+near.Body.Deep-4);
            frame.Glow(x,y-8,30,30,Canvas.Ink("ffb04c"),.25f+.12f*MathF.Sin(clock*6));
        }
        foreach(var (what,age) in t.Fires){
            int x=(int)what.Body.At.X,y0=Math.Max(Arena.Top+10,(int)(what.Body.At.Y-what.Body.Deep)),y1=(int)Math.Min(Arena.Bottom,what.Body.At.Y+what.Body.Deep);
            float left=1-age/1.4f;
            for(int y=y0;y<=y1;y+=11)Flames(x+(y/11%2*2-1)*3,y,(int)(3+6*left),(int)(5+17*left));
        }
    }
}

public partial class Room
{
    /// <summary>What is carved into the four stones. Seed, root, leaf and flower in the order of RiverTrial.Stones.</summary>
    static readonly string[][] carvings={
        new[]{"........#........",".......###.......","......##.##......",".....##...##.....","....##..#..##....","....#..##...#....","....#..#....#....","....#..##...#....","....#...##..#....","....##..#..##....",".....##...##.....","......#####......","................."},
        new[]{"........#........",".......###.......",".......###.......",".......###.......","......##.##......","...####.#.####...","..##...###...##..",".##..##.#.##..##.",".#..##..#..##..#.","....#..###..#....","...##..#.#..##...","......##.##......","......#...#......"},
        new[]{"............####.",".........#####.#.",".......###...#.#.",".....###....#..#.","....##.#...#..##.","...##..#..#...#..","...#...#.#...##..","...#...##...##...","...#..#######....","...##.#..###.....","....###.##.......","...##.###........","..##............."},
        new[]{"......#####......",".....##...##.....",".....#.....#.....","..####.....####..",".##..##.#.##..##.",".#.....###.....#.",".#....#####....#.",".#.....###.....#.",".##..##.#.##..##.","..####.....####..",".....#.....#.....",".....##...##.....","......#####......"}};
    void HeartStones(RiverTrial t)
    {
        for(int i=0;i<RiverTrial.Stones.Length;i++){
            int x=(int)RiverTrial.Stones[i].At.X,y=(int)RiverTrial.Stones[i].At.Y;
            bool awake=i<t.Woken,sour=t.Sour>0 && !awake;
            if(awake)frame.Glow(x,y,34,22,Canvas.Ink("8df0a8"),.42f+.08f*MathF.Sin(clock*3+i));
            if(sour)frame.Glow(x,y,30,20,Canvas.Ink("e0484c"),.5f*t.Sour);
            string color=awake?"eaffd0":sour?"ff9a88":t.Alive?"4a5a50":"b8c8a4";
            for(int b=0;b<13;b++)for(int a=0;a<17;a++)if(carvings[i][b][a]=='#'){
                Box(x-8+a,y-6+b+1,1,1,"1c2a26");
                Box(x-8+a,y-6+b,1,1,color);
            }
            if(!awake)continue;
            for(int j=0;j<5;j++){
                float rise=(clock*.45f+j*.2f+i*.13f)%1;
                Box(x-12+(j*11+i*5)%25,y-(int)(rise*24),1,2,rise<.5f?"d6ffb8":"6fc88a");
            }
        }
    }
}

internal sealed partial class RiverPaint
{
    void Fit(Visit.Fitting f)
    {
        int x=(int)f.Body.At.X,wide=(int)f.Body.Wide,deep=(int)f.Body.Deep,y=(int)f.Body.At.Y+deep;
        switch(f.Kind){
            case "pillar":Column(x,y);break;
            case "shelf":Bookcase(x,y,wide,deep);break;
            case "planter":Bed(x,y,wide,deep);break;
            case "table":Altar(x,y,wide,deep);break;
            case "bowl":FireBowl(x,y);break;
            case "stag":StoneStag(x,y);break;
            case "drawers":SeedDrawers(x,y,wide,deep);break;
            case "fallen":FallenCase(x,y,wide,deep);break;
            case "bed":Bedroll(x,y,wide,deep);break;
            case "pool":Pool(x,y,wide,deep);break;
            case "root":GalleryRoot(x,y,wide,deep);break;
            case "hedge":Hedge(x,(int)f.Body.At.Y-deep,y,wide,false);break;
            case "bramble":Hedge(x,(int)f.Body.At.Y-deep,y,wide,true);break;
        }
    }
    // It breaks out of the floor at its thick end and lifts the flags there.
    void GalleryRoot(int x,int y,int wide,int deep)
    {
        int from=x-wide+4,mid=y-deep;const int flag=0x4a5e52;
        float Torn(int i,int j)=>(i-5)*(i-5)/230f+j*j/215f+.3f*Lattice(i/4+x,j/3);
        for(int j=-17;j<=17;j++)for(int i=-13;i<=24;i++){
            float d=Torn(i,j);
            if(d<1)Rect(from+i,mid+j,1,1,d>.8f?0x26322d:0x19171f);
        }
        foreach(var (i,j,half) in new[]{(1,-9,6),(15,-11,5)})Stone(from+i,mid+j,half,3,3,1,flag);
        GreatRoot(from,mid,x+wide-4,mid-2,x<240?-6:6,11);
        for(int j=-17;j<=17;j++)for(int i=-13;i<14;i++)if(Torn(i,j)<1)Dim(from+i,mid+j,i<-5?.85:i<0?.62:i<6?.36:.16);
        foreach(var (i,j,half) in new[]{(-9,-3,4),(-7,8,6),(6,15,6),(19,15,4)})Stone(from+i,mid+j,half,3,3,-1,Shade(flag,j>9?6:0));
        for(int i=0;i<9;i++){int a=from-7+Next(36),b=mid+12+Next(6);Rect(a,b,3,2,0x26322d);Rect(a,b-1,2,1,Shade(flag,14));}
    }
    void Column(int x,int y)
    {
        const int c=0x748272;
        Slant(x-13,y-2,27,12,34);Ground(x+2,y-1,18,7,.5);
        Rect(x-15,y-9,30,10,Ink);Rect(x-14,y-8,28,8,Shade(c,-24));Rect(x-14,y-8,28,3,Shade(c,20));Rect(x-14,y-8,9,8,Shade(c,8));
        for(int j=0;j<52;j++){
            int b=y-10-j;
            Rect(x-11,b,22,1,Ink);
            Rect(x-10,b,20,1,Shade(c,-10));Rect(x-10,b,6,1,Shade(c,24));Rect(x+4,b,6,1,Shade(c,-44));
            // Three flutes run up the shaft.
            foreach(int a in new[]{-6,-1,4})Rect(x+a,b,1,1,Shade(c,-52));
        }
        foreach(int b in new[]{y-26,y-44})Rect(x-10,b,20,1,Shade(c,-60));
        Rect(x-15,y-70,30,10,Ink);Rect(x-14,y-69,28,8,Shade(c,4));Rect(x-14,y-69,28,2,Shade(c,46));Rect(x-14,y-69,8,8,Shade(c,28));Rect(x-14,y-62,28,1,Shade(c,-40));
        // Ivy climbs the lit side.
        for(int i=0;i<13;i++){int a=x-10+(int)(4+4*Math.Sin(i*.9+x)),b=y-12-i*4;Disc(a,b,3,2,0x24402f);Rect(a-2,b-1,4,2,Shade(0x4f7f4a,Next(26)-10));Rect(a-1,b-1,1,1,0x9cc46c);}
        for(int i=0;i<4;i++)Rect(x-12+Next(22),y-3-Next(4),4,2,0x4f6a44);
    }
    void Bookcase(int x,int y,int w,int d)
    {
        Slant(x-w,y,w*2,d*2,16);
        int top=y-42;
        Rect(x-w-1,top-1,w*2+2,43,Ink);
        // The top of the case, then three rows of books.
        Rect(x-w,top,w*2,8,0x8a6046);Rect(x-w,top,w*2,1,0xc89a70);Rect(x-w,top+7,w*2,1,0x4a3028);
        Rect(x-w,top+8,w*2,33,0x2c1c22);
        for(int j=0;j<3;j++){
            int foot=top+18+j*11;
            for(int a=x-w+3;a<x+w-6;){
                int s=3+Next(3),h=6+Next(3);
                if(Next(8)==0){a+=5;continue;}
                int c=new[]{0x8a4640,0x4b6c5c,0xa07c46,0x54507a,0x6b4a3a,0x3f6a6a}[Next(6)];
                Rect(a,foot-h,s,h,c);Rect(a,foot-h,1,h,Shade(c,30));Rect(a+1,foot-h+2,s-2,1,0xd8b878);
                a+=s;
            }
            Rect(x-w,foot,w*2,2,0x7d563f);Rect(x-w,foot,w*2,1,0xb98a62);
        }
        for(int a=x-w;a<x+w;a+=w-2){Rect(a,top+8,3,33,0x7d563f);Rect(a,top+8,1,33,0xb98a62);}
        Rect(x+w-3,top+8,3,33,0x5a3d30);
        for(int i=0;i<3;i++){int a=x-w+8+Next(w*2-26);Rect(a-1,top-4,13,5,Ink);Rect(a,top-3,11,3,Next(2)==0?0x7d4540:0x4d6a5a);Rect(a,top-3,11,1,0xe3d5ac);}
        Ivy(x+w-9,top+2,18+Next(12));
    }
    void Bed(int x,int y,int w,int d)
    {
        Slant(x-w,y,w*2,d*2,14);
        Rect(x-w-1,y-16,w*2+2,17,Ink);Rect(x-w,y-15,w*2,15,0x5f6254);Rect(x-w,y-15,w*2,3,0x99a07e);Rect(x-w,y-3,w*2,3,0x3c4240);
        for(int i=6;i<w*2;i+=13)Rect(x-w+i,y-11,1,8,0x41463f);
        for(int i=0;i<w*2/3;i++){
            int a=x-w+3+Next(w*2-6),b=y-15-Next(12);
            Disc(a,b,5,4,0x1c2f2d);Disc(a,b-1,4,3,Shade(0x46714c,Next(28)-10));Rect(a-2,b-3,3,1,0x8fbf62);
        }
        for(int i=0;i<w/5;i++){
            int a=x-w+5+Next(w*2-10),b=y-19-Next(9),c=new[]{0xf0b46c,0xd078a0,0xe8e6d8}[Next(3)];
            Disc(a,b,3,2,Shade(c,-70));Disc(a,b,2,1,c);Rect(a,b,1,1,0xfff0b0);
        }
    }
    // A sunk basin of rain water with a worn kerb.
    void Pool(int x,int y,int w,int d)
    {
        int h=d*2;
        // The kerb: a lit top, a dark outer foot and joints between its stones.
        Dusk(x-w+2,y+3,w*2+3,4,.5);Dusk(x+w+3,y-h+3,3,h,.45);
        Rect(x-w-3,y-h-3,w*2+6,h+7,Ink);Rect(x-w-2,y-h-2,w*2+4,h+4,0x7f8a70);Rect(x-w-2,y-h-2,w*2+4,1,0xb7c2a0);Rect(x-w-2,y-h-2,1,h+4,0xa0ab8a);Rect(x+w+1,y-h-1,1,h+3,0x5c6a58);Rect(x-w-2,y+2,w*2+4,1,0x4c5a4c);
        for(int a=x-w+9;a<x+w;a+=19){Rect(a,y-h-2,1,2,0x4c5a4c);Rect(a+7,y,1,3,0x4c5a4c);}
        // The far wall goes down to a damp line. Its shadow lies on the water.
        Rect(x-w,y-h,w*2,h,0x24525e);
        Rect(x-w,y-h,w*2,6,0x54665a);Rect(x-w,y-h,w*2,1,0x32403c);Rect(x-w,y-h+4,w*2,2,0x33483f);Rect(x-w,y-h+6,w*2,1,0x5f9aa0);
        for(int a=x-w+15;a<x+w;a+=19)Rect(a,y-h+1,1,5,0x3c4c44);
        for(int j=0;j<6;j++)Rect(x-w,y-h+7+j,w*2-(j==5?9:0),1,j<4?0x163640:0x1b424c);
        Rect(x-w,y-h+7,j6(w),h-7,0x163640);
        // Two calm tones below that: deep in the middle, paler over the near step.
        for(int j=13;j<h;j++)for(int a=x-w+7;a<x+w;a++){float n=Noise(a*.5f,y-h+j,9);if(j>h-6+n*2)Rect(a,y-h+j,1,1,0x2f6570);else if(n<-.35f)Rect(a,y-h+j,1,1,0x1f4854);}
        for(int i=0;i<5;i++)Rect(x-w-2+Next(w*2),y-h-2+Next(2)*(h+2),7,2,0x5f8a4a);
        static int j6(int w)=>Math.Min(6,w/4);
    }
    // The bust of a stag on a block, face to the room. A lamp hangs between its antlers.
    void StoneStag(int x,int y)
    {
        const int c=0x7f8c78;
        Slant(x-15,y,30,14,18);
        Rect(x-16,y-14,32,14,Ink);Rect(x-15,y-13,30,13,Shade(c,-26));Rect(x-15,y-13,30,3,Shade(c,22));Rect(x-15,y-1,30,1,Shade(c,-56));
        for(int i=-10;i<=8;i+=6)Rect(x+i,y-8,3,4,Shade(c,-50));
        // Chest and neck narrow towards the head.
        for(int j=0;j<13;j++){int w=11-j/2;Rect(x-w-1,y-14-j,w*2+2,1,Ink);Rect(x-w,y-14-j,w*2,1,Shade(c,-14));Rect(x-w,y-14-j,w*2/3,1,Shade(c,16));Rect(x+w/2,y-14-j,w-w/2,1,Shade(c,-40));}
        for(int j=0;j<4;j++)Rect(x-3+j%2,y-17-j*3,5,1,Shade(c,-52));
        // A long face: broad brow, narrow muzzle.
        int[] face={4,6,6,6,5,5,4,4,3,3,3,3,2};
        for(int j=0;j<face.Length;j++){int w=face[j],b=y-36+j;Rect(x-w-1,b,w*2+3,1,Ink);Rect(x-w,b,w*2+1,1,Shade(c,6));Rect(x-w,b,w,1,Shade(c,34));Rect(x+w-1,b,2,1,Shade(c,-30));}
        foreach(int k in new[]{-1,1}){
            Line(x+k*7,y-34,x+k*12,y-36,Ink,4);Line(x+k*7,y-33,x+k*11,y-35,Shade(c,k<0?30:-12),2);
            foreach(int pass in new[]{0,1}){
                int t=pass==0?Ink:Shade(c,k<0?48:20),q=pass==0?3:1,o=pass==0?-1:0;
                Line(x+k*3+o,y-37+o,x+k*10+o,y-43+o,t,q);Line(x+k*10+o,y-43+o,x+k*13+o,y-53+o,t,q);
                Line(x+k*10+o,y-43+o,x+k*17+o,y-46+o,t,q);Line(x+k*7+o,y-41+o,x+k*7+o,y-49+o,t,q);
            }
        }
        foreach(int k in new[]{-4,3})Rect(x+k,y-33,2,2,0x9dffc8);
        Disc(x,y-46,3,3,Ink);Disc(x,y-46,2,2,0xbfffd2);Wash(x,y-44,26,22,0x8df0b0,.3);
        for(int i=0;i<9;i++)Rect(x-14+Next(27),y-14-Next(3),4,2,Shade(0x4f7a4a,Next(24)-8));
    }
    // Many small drawers, one for each kind of seed. Some hang open and sprout.
    void SeedDrawers(int x,int y,int w,int d)
    {
        int top=y-44;
        Slant(x-w,y,w*2,d*2,16);
        Rect(x-w-1,top-1,w*2+2,45,Ink);Rect(x-w,top,w*2,43,0x5a3d30);Rect(x-w,top,w*2,8,0x8a6046);Rect(x-w,top,w*2,1,0xc89a70);
        for(int r=0;r<3;r++)for(int k=0;k<6;k++){
            int a=x-w+2+k*(w*2-2)/6,b=top+10+r*11,t=Shade(0x8a6046,Next(22)-14);
            Rect(a,b,10,9,0x2c1c22);Rect(a,b,9,8,t);Rect(a,b,9,1,Shade(t,32));Rect(a,b+7,9,1,Shade(t,-30));
            Rect(a+3,b+2,3,2,0xe3d5ac);Rect(a+4,b+5,1,1,0xffd27a);
            if(Next(4)!=0)continue;
            Rect(a-1,b+3,11,7,Ink);Rect(a,b+4,9,5,Shade(t,18));Rect(a,b+4,9,1,Shade(t,48));
            for(int j=0;j<3;j++)Rect(a+1+j*3,b+1-Next(3),1,4,0x7fbf62);
            Rect(a+2,b,3,1,0xa8dc78);Rect(a+6,b+1,2,1,0xa8dc78);
        }
        foreach(var (u,c) in new[]{(-24,0x6a8f9a),(-8,0xa8824a),(12,0x7a6a9a),(26,0x6a8f6a)}){
            Rect(x+u-4,top-9,9,10,Ink);Rect(x+u-3,top-8,7,8,c);Rect(x+u-3,top-8,2,8,Shade(c,38));Rect(x+u-3,top-4,7,4,Shade(c,-34));Rect(x+u-3,top-10,7,2,0xc89a70);
        }
    }
    // A broken case on its back. Its shelves stand on edge and the books have slid into heaps.
    void FallenCase(int x,int y,int w,int d)
    {
        int top=y-d*2-2,h=y-top;
        Slant(x-w,y,w*2,d*2,8);
        for(int i=0;i<24;i++){int a=x-w-12+Next(w*2+18),b=y-1+Next(13);Book(a,b);}
        // The near end has torn away and leans off the rest.
        for(int k=0;k<2;k++){
            int from=k==0?x-w:x+w/3+5,wide=k==0?w*4/3:w*2/3-5,lift=k==0?0:4;
            int t=top+lift,q=h-(k==0?0:1);
            Rect(from-1,t-1,wide+2,q+2,Ink);Rect(from,t,wide,q,0x2c1c22);
            Rect(from,t,wide,3,0xb98a62);Rect(from,t,wide,1,0xdcaa78);Rect(from,t+q-6,wide,6,0x7d563f);Rect(from,t+q-6,wide,1,0xb98a62);Rect(from,t+q-1,wide,1,0x4a3028);
            for(int a=from;a<from+wide;a+=wide/3+1){Rect(a,t,3,q-5,0x94684c);Rect(a,t,1,q-5,0xc89a70);}
            Rect(from+wide-3,t,3,q-5,0x6a4636);
            for(int i=0;i<wide/4;i++)Book(from+4+Next(Math.Max(1,wide-14)),t+5+Next(q-16));
        }
        for(int i=0;i<7;i++){int a=x+w/3-3+Next(8),b=top+2+i*3;Rect(a,b,2+Next(5),1,0xd8b080);}
        Ivy(x-w+5,top+2,14);
    }
    void Book(int x,int y)
    {
        int c=new[]{0x8a4640,0x4b6c5c,0xa07c46,0x54507a,0x3f6a6a}[Next(5)];
        if(Next(3)==0){Rect(x-1,y-1,6,8,Ink);Rect(x,y,4,6,c);Rect(x,y,1,6,Shade(c,34));Rect(x+3,y,1,6,0xe3d5ac);return;}
        Rect(x-1,y-1,9,6,Ink);Rect(x,y,7,4,c);Rect(x,y,7,1,Shade(c,34));Rect(x,y+3,7,1,0xe3d5ac);
    }
    void Bedroll(int x,int y,int w,int d)
    {
        Slant(x-w,y,w*2,d*2,8);
        int top=y-d*2;
        // A low frame of branches, a wolf hide and a red wool blanket.
        Rect(x-w-1,top-3,w*2+2,d*2+4,Ink);Rect(x-w,top-2,w*2,d*2+2,0x5a3d30);Rect(x-w,y-3,w*2,3,0x3c2822);Rect(x-w,y-3,w*2,1,0x94684c);
        for(int b=top-1;b<y-3;b++){int edge=(b*7)%5;Rect(x-w+2+edge/2,b,w*2-4-edge,1,Shade(0x8b8078,(b*5)%14-6));}
        Disc(x-w+11,top+8,8,6,Ink);Disc(x-w+11,top+7,7,5,0xc9b893);Rect(x-w+6,top+4,8,1,0xeee0ba);
        for(int b=top-2;b<y-1;b++){int from=x-6+(b*3)%4;Rect(from,b,x+w-from-1,1,Shade(0x8c3f45,(b-top)/4%2*-12));}
        Rect(x+4,top-2,3,d*2+1,0xd0a45c);Rect(x+w-9,top-2,3,d*2+1,0xd0a45c);Rect(x-5,top-2,1,d*2,0xb8646a);
        foreach(int a in new[]{x-w-1,x+w-3}){Rect(a,top-8,5,10,Ink);Rect(a+1,top-7,3,8,0x8a6046);Rect(a+1,top-7,1,8,0xb98a62);}
    }
    // Rain water stands on the floor. It is shallow, so it never stops the hero.
    void Shallows(int x,int y,int w,int h)
    {
        // Wet flags: a little darker, with one pale rim. The joints of the floor show through.
        bool Wet(int a,int b)=>a*a/(float)(w*w)+b*b/(float)(h*h)+.16f*Noise(x+a,y+b,17)<1;
        for(int b=-h-5;b<=h+5;b++)for(int a=-w-9;a<=w+9;a++){
            if(!Wet(a,b))continue;
            int k=(y+b+top)*width+x+a+left;
            if(k<0 || k>=pixels.Length)continue;
            int c=pixels[k];int Mix(int s,int to)=>(((c>>s)&255)*17+to*8)/25;
            bool rim=!Wet(a,b-1) || !Wet(a-1,b),low=!Wet(a,b+1) || !Wet(a+1,b);
            c=Mix(16,0x2c)<<16|Mix(8,0x5c)<<8|Mix(0,0x68);
            pixels[k]=low?Shade(c,30):rim?Shade(c,-24):Noise((x+a)*.4f,y+b,11)>.42f?Shade(c,9):c;
        }
        for(int i=0;i<3;i++){int a=x-w/2+i*w/3+Next(9),b=y-h/3+i%2*h/2;Rect(a,b,9+Next(7),1,0x6fa9a8);Rect(a+4,b+1,5,1,0x568a8c);}
    }
    void Petals(int x,int y,int w,int h,int n)
    {
        for(int i=0;i<n;i++){int a=x-w+Next(w*2),b=y-h+Next(h*2),c=new[]{0xf0b46c,0xd078a0,0xe8e6d8}[Next(3)];Rect(a,b+1,3,1,0x24332c);Rect(a,b,2+Next(2),1,Shade(c,-20));}
    }
    void StoneDisc(int x,int y)
    {
        Ground(x+2,y+2,25,16,.4);
        Disc(x,y+1,23,15,Ink);Disc(x,y+1,22,14,0x4a574c);Disc(x,y-1,22,14,0x8a987f);Disc(x,y,21,13,0x5d6b5c);Disc(x,y+1,18,11,0x47564a);
        for(int i=0;i<4;i++)Rect(x-(i%2*2-1)*19-2,y-6+Next(12),4,1,0x4f6a44);
    }
    // Grooves lead from the stones to the last door, like sap to a crown.
    void Groove(int x,int y,int a,int b)
    {
        Line(x,y,a,b,0x25332d,3);Line(x,y+2,a,b+2,0x5f7263);
    }

    void Altar(int x,int y,int w,int d)
    {
        Slant(x-w,y,w*2,d*2,12);
        Rect(x-w-1,y-17,w*2+2,18,Ink);Rect(x-w,y-16,w*2,7,0x9aa088);Rect(x-w,y-16,w*2,1,0xc8ccac);Rect(x-w,y-9,w*2,9,0x5c665a);Rect(x-w,y-9,w*2,1,0x3a423c);
        foreach(int a in new[]{x-w+6,x+w-12})Rect(a,y-8,6,8,0x3f4841);
        // Old offerings: bowls, candles and dry flowers.
        foreach(int a in new[]{x-w+10,x+4}){Rect(a-1,y-19,11,5,Ink);Rect(a,y-18,9,3,0xa8824a);Rect(a+1,y-19,7,1,0xd9b070);}
        foreach(int a in new[]{x-4,x+w-8}){Rect(a,y-23,3,8,0xd9ccaa);Rect(a+1,y-26,1,3,0xffdc90);Lights.Add((a+1,y-26,1));Wash(a+1,y-22,16,14,0xffc26a,.25);}
        for(int i=0;i<4;i++)Rect(x-w+24+i*3,y-18+i%2,2,2,i%2==0?0x9a4a5a:0x7a6a48);
    }
    void FireBowl(int x,int y)
    {
        Slant(x-9,y,18,8,12);
        Rect(x-8,y-17,16,17,Ink);Rect(x-7,y-16,14,15,0x6f7c6c);Rect(x-7,y-16,5,15,0x98a688);Rect(x+4,y-16,3,15,0x465049);
        Rect(x-10,y-3,20,4,Ink);Rect(x-9,y-2,18,2,0x8d9a80);
        for(int j=0;j<9;j++){int w=14-j;Rect(x-w-1,y-26+j,2*w+2,1,Ink);Rect(x-w,y-26+j,2*w,1,0x8f7566);Rect(x-w,y-26+j,4,1,0xc2a383);Rect(x+w-5,y-26+j,5,1,0x57464a);}
        Disc(x,y-26,14,4,Ink);Disc(x,y-27,13,3,0xc2a383);Disc(x,y-26,10,2,0x2a2228);
    }
    // A wall of thorn wood. The kind that burns is red with flowers and pale dry canes.
    void Hedge(int x,int y0,int y1,int w,bool burns)
    {
        int top=Math.Max(T-6,y0-8),foot=Math.Min(B+4,y1);
        Slant(x-w,foot,w*2,foot-top,12);
        Rect(x-w-1,top,w*2+2,foot-top,Ink);
        Rect(x-w,top,w*2,foot-top,burns?0x4a2a34:0x22352e);
        int leaf=burns?0x7a5a3c:0x355a40;
        for(int i=0;i<(foot-top)*(burns?1:2)/3;i++){
            int a=x-w+3+Next(w*2-6),b=top+3+Next(foot-top-6);
            Disc(a,b,5,4,Shade(leaf,-46));Disc(a,b-1,4,3,Shade(leaf,Next(26)-12));Rect(a-2,b-3,3,1,Shade(leaf,40));
        }
        // Canes cross from side to side.
        for(int b=top+2;b<foot-12;b+=burns?9:15){
            int c=burns?0xb07a52:0x5a4250,d=Next(2)*2-1;
            Line(x-d*w,b,x+d*w,b+11,Ink,4);Line(x-d*w,b,x+d*w,b+11,c,2);
            for(int k=-1;k<=1;k++){int a=x+d*k*6,v=b+5+k*3;Rect(a,v-4,2,4,Ink);Rect(a,v-4,1,3,0xead8b0);}
        }
        for(int b=top+8;burns && b<foot-4;b+=13){
            int a=x-w+4+Next(w*2-8);
            Disc(a,b,4,4,0x4a1230);Disc(a,b,3,3,0xc0344e);Rect(a-1,b-2,2,2,0xff9aa0);
        }
        // Ragged leaves break the straight sides.
        for(int b=top+2;b<foot;b+=5)foreach(int d in new[]{-1,1}){
            int a=x+d*(w+Next(3));
            Disc(a,b,3,3,Shade(leaf,-52));Disc(a,b-1,2,2,Shade(leaf,d<0?18:-16));
        }
    }
    // The great door of the Atrium. Roots hold it shut until both bowls burn.
    void GreatDoor(bool open)
    {
        const int c=0x7f8a70;
        foreach(int d in new[]{-1,1}){
            int x=240+d*42;
            Rect(x-9,Crown-3,18,T-Crown+9,Ink);Rect(x-8,Crown-2,16,T-Crown+7,c);Rect(x-8,Crown-2,5,T-Crown+7,Shade(c,34));Rect(x+4,Crown-2,4,T-Crown+7,Shade(c,-40));
            for(int j=0;j<3;j++){int b=Crown+6+j*12;Rect(x-3,b,6,6,Shade(c,-52));Rect(x-2,b+1,4,4,open?0xffd27a:0x7fe0b4);}
            Rect(x-11,T-3,22,7,Ink);Rect(x-10,T-2,20,5,Shade(c,16));
        }
        Rect(186,Crown-9,108,11,Ink);Rect(187,Crown-8,106,9,Shade(c,8));Rect(187,Crown-8,106,2,Shade(c,50));
        // Two flames carved over the door say what it waits for.
        foreach(int x in new[]{226,254}){Disc(x,Crown-3,3,3,Shade(c,-50));Rect(x-1,Crown-7,2,6,open?0xffd27a:0x4c5a4c);}
        if(open){Wash(240,T+12,70,34,0xffd48a,.3);return;}
        GreatRoot(201,T+3,268,Crown+10,5,4);GreatRoot(279,T+3,212,Crown+8,-5,4);GreatRoot(202,Crown+4,270,T-7,-5,3);GreatRoot(280,Crown+22,210,T-3,3,3);
        Disc(240,T-19,7,7,Ink);Disc(240,T-19,6,6,0x2f6a58);Disc(239,T-20,4,4,0x7fe0b4);Rect(237,T-23,2,2,0xeafff0);
        Wash(240,T-14,40,26,0x7fe0b4,.16);
    }
    void Sanctum(Visit visit)
    {
        if(visit.Chamber.Name=="Atrium")GreatDoor(visit.Has("West brazier") && visit.Has("East brazier"));
        switch(visit.Chamber.Name){
            case "Silent Threshold":
                // A woven runner leads in from the light.
                Rect(222,T+3,36,B-T-6,0x2a2230);Rect(224,T+3,32,B-T-6,0x5c3040);
                foreach(int a in new[]{226,252})Rect(a,T+3,2,B-T-6,0xa8824a);
                for(int b=T+12;b<B-14;b+=22){for(int j=0;j<9;j++){int w=j<5?j:8-j;Rect(240-w,b+j,w*2+1,1,0xa8824a);Rect(240-Math.Max(0,w-2),b+j,Math.Max(0,w-2)*2+1,1,0x6f9a6a);}}
                for(int i=0;i<26;i++)Rect(222+Next(34),T+6+Next(B-T-14),3+Next(4),2,Next(3)==0?0x4f6a44:0x453041);
                for(int i=0;i<22;i++){int a=L+30+Next(400),b=T+44+Next(190);Rect(a,b+1,4,1,0x2a241f);Rect(a,b,3,2,new[]{0xa0703c,0x8a5030,0x6f7a3c}[Next(3)]);}
                break;
            case "Western Shrine":
                // The knight has kept this floor for a long time.
                foreach(var (x,y,q) in new[]{(70,90,1),(392,86,-1),(86,226,1),(408,220,-1)}){
                    Ground(x+2,y+3,17,4);Line(x-14,y+q*4,x+13,y-q*4,Ink,4);Line(x-14,y+q*4,x+13,y-q*4,0xa9b4b0,2);Rect(x-15,y+q*4-2,5,6,0x8a6046);
                    Disc(x+7*q,y+9,6,4,Ink);Disc(x+7*q,y+8,5,3,0x7a6a50);Rect(x+7*q-3,y+6,4,1,0xc8ccac);
                }
                for(int i=0;i<22;i++){double a=i*.57;int x=240+(int)(Math.Cos(a)*(104+Next(50))),y=145+(int)(Math.Sin(a)*(72+Next(26)));Line(x,y,x+9+Next(8),y-3-Next(4),0x2b3a33);}
                break;
            case "Hanging Gardens":
                Petals(240,150,200,100,120);
                foreach(int x in new[]{L+16,R-16})for(int i=0;i<3;i++)Fern(x+(x<240?i*7:-i*7),T+58+i*3,14-i*2);
                break;
            case "Drowned Cloister":Shallows(90,146,74,26);Shallows(236,238,64,17);Shallows(376,150,62,24);Shallows(262,52,54,15);foreach(int x in new[]{43,437})Niche(x,0x5fd8d0);foreach(int x in new[]{125,355})Light(x);Fern(478,T+22,17);Fern(476,B-5,16);break;
            case "Root Gallery":GreatRoot(20,T-20,150,T-6,8,8);GreatRoot(470,T-24,330,T-4,-8,7);foreach(var (x,y,r) in new[]{(472,B-6,18),(8,B-5,16)})Bramble(x,y,r,false);Mushrooms(180,T+12);Mushrooms(300,T+10);break;
            case "Hunter's Rest":
                foreach(int x in new[]{125,355})Rack(x,0x9ab08a);
                Crate(20,T+20,30,14,0x71563f);Barrel(440,T+18,0x6b5038);Barrel(456,T+22,0x7d5638);
                // A bedroll, a cold fire and an old banner.
                // Antlers over the way in, and three marks on a hide: the hunter counted his wolves.
                foreach(int d in new[]{-1,1}){Line(240,T-14,240+d*16,T-28,Ink,4);Line(240,T-14,240+d*16,T-28,0xd8cba6,2);Line(240+d*8,T-21,240+d*7,T-31,0xd8cba6,2);Line(240+d*12,T-25,240+d*20,T-24,0xd8cba6,2);}
                Disc(240,T-13,5,6,Ink);Disc(240,T-13,4,5,0x8a6046);
                Rect(424,196,34,44,Ink);Disc(441,218,20,18,Ink);Disc(441,218,19,17,0x8b8078);Rect(426,198,30,40,0x9a8d80);for(int i=0;i<3;i++)Line(433+i*7,210,430+i*7,226,0x5a3038,2);
                Disc(200,216,13,6,Ink);Disc(200,215,11,4,0x5a5560);for(int i=0;i<5;i++)Rect(192+i*4,212+i%2*2,6,3,0x3a2a28);
                Wash(110,90,50,40,0xffc26a,.3);break;
            case "Fallen Shelves":foreach(int x in new[]{43,437})Shelf(x);for(int i=0;i<16;i++){int a=60+Next(360),b=T+30+Next(B-T-50);Rect(a-1,b-1,9,6,Ink);Rect(a,b,7,4,new[]{0x7d4540,0x4d6a5a,0x9a7a48}[Next(3)]);Rect(a,b,7,1,0xe3d5ac);}break;
            case "Seed Vault":foreach(int x in Bays)Niche(x,0xe8d47a);foreach(int x in new[]{12,468})Planter(x,T+24);
                // Spilled seeds have rooted between the flags. They still glow.
                for(int i=0;i<60;i++){double a=i*2.4,r=26+i*2.4;int x=240+(int)(Math.Cos(a)*r*1.25),y=140+(int)(Math.Sin(a)*r*.72);if(y<T+20 || y>B-8)continue;
                    if(i%4==0){Rect(x,y-5,1,6,0x5f9a52);Rect(x-2,y-6,2,1,0xa8dc78);Rect(x+1,y-5,2,1,0xa8dc78);Wash(x,y-3,9,7,0xd8f08a,.3);}
                    else{Rect(x,y+1,3,1,0x24332c);Rect(x,y,2,1,0xf0d072);}}
                foreach(var (x,y,c) in new[]{(28,B-10,0x8a6046),(46,B-7,0x6a8f9a),(452,B-9,0xa8824a),(434,B-6,0x7a6a9a)})Jar(x,y,17,c,0xd8b878);
                Wash(240,110,90,60,0xffd48a,.3);break;
            case "Heart Stair":
                foreach(var (name,at) in RiverTrial.Stones)Groove((int)at.X,(int)at.Y,at.X<240?228:252,T+44);
                Groove(228,T+44,236,T+4);Groove(252,T+44,244,T+4);
                foreach(var (name,at) in RiverTrial.Stones)StoneDisc((int)at.X,(int)at.Y);
                if(!visit.PassageOpen(visit.Current.North)){
                    GreatRoot(196,T+6,270,Crown+9,6,6);GreatRoot(284,T+6,210,Crown+8,-6,6);GreatRoot(202,Crown+6,276,T-5,-5,4);GreatRoot(240,T+12,232,Crown+4,8,5);
                    Disc(240,T-18,9,9,Ink);Disc(240,T-18,8,8,0x6a2c44);Disc(239,T-19,5,5,0xc0485e);Rect(236,T-23,3,2,0xffb0a8);Wash(240,T-14,44,28,0xe0586a,.2);
                }else Wash(240,T+14,70,40,0xb9f08a,.3);
                foreach(int d in new[]{-1,1})for(int i=0;i<8;i++)Root(d<0?L:R,T+10+i*30,-d,40+Next(30),0x6b4c38);WoodenVillage();break;
        }
        foreach(var f in System.Linq.Enumerable.OrderBy(visit.Fittings,f=>f.Body.At.Y))Fit(f);
    }
}
