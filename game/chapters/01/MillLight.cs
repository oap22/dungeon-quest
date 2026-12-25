using Godot;
using System;
using System.Collections.Generic;

// Everything in the mill that burns, glints or ripples. Frames are baked once and stamped by time.
public partial class Room
{
    // Lamps in window coordinates: the middle of the glass and its first row. The last value marks a cold flame.
    static readonly Dictionary<int,(int X,int Y,bool Cold)[]> millLamps=new(){
        [1]=new[]{(88,68,false),(224,68,false),(376,68,false)},
        [2]=new[]{(122,60,false),(518,60,false)},
        [3]=new[]{(284,68,true),(356,68,true)},
        [4]=new[]{(122,60,false)},
        [6]=new[]{(104,72,false),(504,72,false)}};
    static readonly string[] lampRooms={"","cellar","vault","gallery","roots","spring","cache"};
    readonly Dictionary<int,Canvas[]> lampPools=new();
    Canvas[] wicks;

    // Four shapes of one small flame behind the glass, first warm and then cold.
    static Canvas[] BakeWicks()
    {
        // Each row gives the left edge and width of the mid tone, then of the core.
        int[][] shapes={
            new[]{3,1,0,0, 3,1,0,0, 2,2,0,0, 2,3,3,1, 1,4,2,2, 1,4,2,2, 1,4,2,2, 2,3,2,2},
            new[]{0,0,0,0, 3,1,0,0, 3,2,0,0, 2,3,3,1, 2,3,3,1, 1,4,2,2, 1,4,2,2, 2,3,2,2},
            new[]{0,0,0,0, 2,1,0,0, 2,2,0,0, 2,2,2,1, 1,4,2,1, 1,4,2,2, 1,4,2,2, 2,3,2,2},
            new[]{0,0,0,0, 0,0,0,0, 3,1,0,0, 2,2,0,0, 2,3,2,2, 1,4,2,2, 1,4,2,2, 2,3,2,2}};
        var made=new Canvas[8];
        for(int k=0;k<8;k++){
            bool cold=k>=4;
            var g=made[k]=new Canvas(7,8);
            Dab(g,0,0,7,8,cold?"5fb8dc":"e08a3c");Dab(g,0,0,7,2,cold?"4a93b8":"b8622f");
            for(int j=0;j<8;j++){
                var s=shapes[k%4];
                Dab(g,s[j*4],j,s[j*4+1],1,cold?"b4f0ff":"ffc25e");Dab(g,s[j*4+2],j,s[j*4+3],1,"fff6d0");
            }
            // The bar of the lamp stands before the flame.
            Dab(g,4,0,1,8,"18121e");
        }
        return made;
    }
    // The wall around a lamp, one flat step brighter. Only the pixels that change are kept.
    Canvas LampPool(string file,int x,int y,bool cold)
    {
        const int rx=26,ry=22;
        var plate=mill.Art("mill/"+file);
        var pool=new Canvas(rx*2+1,ry*2+1);
        for(int j=-ry;j<=ry;j++)for(int i=-rx;i<=rx;i++){
            float d=i*i/(float)(rx*rx)+j*j/(float)(ry*ry)+(Hash(x+i>>1,y+j>>1)&3)*.03f;
            bool glass=Math.Abs(i)<7 && j is >-8 and <9;
            if(d>=1 || glass)continue;
            var c=plate.GetPixel(x+i,y+4+j);
            float lift=d<.42f?.2f:.1f;
            pool.SetPixel(rx+i,ry+j,cold?new(c.R*(1+lift*.7f),c.G*(1+lift),c.B*(1+lift*1.2f)):new(c.R*(1+lift*1.2f),c.G*(1+lift*.9f),c.B*(1+lift*.5f)));
        }
        return pool;
    }
    void MillLamps()
    {
        int room=visit.Mill.Room;
        if(!millLamps.TryGetValue(room,out var lamps))return;
        wicks??=BakeWicks();
        if(!lampPools.TryGetValue(room,out var pools)){
            pools=lampPools[room]=new Canvas[lamps.Length];
            for(int i=0;i<lamps.Length;i++)pools[i]=LampPool(lampRooms[room],lamps[i].X,lamps[i].Y,lamps[i].Cold);
        }
        for(int i=0;i<lamps.Length;i++){
            var (x,y,cold)=lamps[i];
            x+=View.Left;y+=View.Top;
            float own=clock+i*3.7f+room;
            if(MathF.Sin(own*2.3f)+MathF.Sin(own*5.1f+1)*.7f>.15f)frame.BlendRect(pools[i],new(0,0,53,45),new(x-26,y+4-22));
            int step=(int)(own*(cold?5:8));
            frame.BlitRect(wicks[(cold?4:0)+Hash(step,i+room)%4],new(0,0,7,8),new(x-3,y+1));
        }
    }

    // A slow band of light crosses each mirror and then rests.
    void MirrorGlint()
    {
        for(int m=0;m<2;m++){
            float t=(clock/7+m*.37f)%1*4;
            if(t>1)continue;
            int x=(m==0?214:426)+View.Left,y=67+View.Top,at=(int)(t*74)-37;
            for(int j=-21;j<=21;j++)for(int i=-10;i<=10;i++){
                if(i*i/100f+j*j/441f>1)continue;
                int band=i*2+j-at;
                if(band is >=0 and <5 or >=8 and <10)frame.Tint(x+i,y+j,Canvas.Ink("d8f0ff"),band<5?.42f:.24f);
            }
        }
    }

    // The room of roots breathes a little: ivy ends stir, and now and then a crumb of soil rolls off a bank.
    void RootRoom()
    {
        foreach(var (x,y,n) in new[]{(157,88,5),(259,66,6),(382,73,5),(470,101,4),(613,103,5)}){
            float wind=MathF.Sin(clock*1.3f-x*.013f)+.5f*MathF.Sin(clock*2.9f+x);
            for(int j=0;j<n;j++){
                int sway=(int)MathF.Round(wind*j/n*.9f),a=x+View.Left+sway+(j%2==0?-1:1),b=y+View.Top+j*2;
                Box(a,b,3,2,j%3==1?"2f6350":"3f7d58");Box(a,b,j%2==0?2:1,1,j%3==0?"7db573":"5a9a62");
            }
        }
        for(int side=0;side<2;side++){
            float t=clock/3.1f+side*.55f;
            int turn=(int)t;
            float age=(t-turn)*4;
            if(age>1)continue;
            int x=(side==0?30+Hash(turn,3)%48:566+Hash(turn,4)%44)+View.Left,y=140+Hash(turn,side+5)%110+View.Top;
            int fall=(int)(age*age*17),roll=(int)(age*4)*(side==0?1:-1);
            Box(x+roll,y+fall,2,2,"2a1a18");Box(x+roll,y+fall,1,1,"9a6a48");
            if(age>.3f)Box(x+roll-3,y+fall-5,1,1,"7a5038");
        }
    }

    readonly Dictionary<bool,Canvas[]> fires=new();
    // Broad in the bowl, then two or three licks that lean, taper and let go of a spark.
    static Canvas[] BakeFire(bool clear)
    {
        string[] ink=clear?new[]{"1c6a60","3fb893","9ff0cc","f0fff4"}:new[]{"9a3420","e8722b","ffc25a","fff3c0"};
        // Three licks per frame: foot, height, lean of the tip.
        (int Foot,int Tall,int Lean)[][] licks={
            new[]{(-4,8,-2),(0,15,1),(4,9,2)},new[]{(-4,10,-1),(0,14,3),(4,7,1)},new[]{(-3,12,1),(1,12,3),(5,6,0)},
            new[]{(-4,11,2),(0,13,-1),(4,8,-1)},new[]{(-4,7,1),(-1,15,-2),(4,11,-2)},new[]{(-5,6,-1),(0,14,-2),(3,12,1)}};
        (int X,int Y)[] sparks={(4,-15),(5,-17),(-5,-14),(-6,-17),(2,-18),(3,-13)};
        var made=new Canvas[6];
        for(int k=0;k<6;k++){
            var g=made[k]=new Canvas(21,22,10,19);
            for(int layer=0;layer<4;layer++)foreach(var (foot,tall,lean) in licks[k]){
                int high=layer switch{0=>tall+1,1=>tall-1,2=>(int)(tall*.62f),_=>(int)(tall*.34f)};
                float wide=layer switch{0=>3.7f,1=>2.7f,2=>1.7f,_=>.9f};
                for(int j=0;j<high;j++){
                    float t=j/(float)high,body=wide*MathF.Pow(1-t,.75f)*(t<.12f?.85f:1);
                    float middle=foot*(1-t*.45f)+lean*t*t*high/tall;
                    int a=(int)MathF.Round(middle-body),b=(int)MathF.Round(middle+body);
                    Dab(g,a,-j,Math.Max(1,b-a+(t>.8f?0:1)),1,ink[layer]);
                }
            }
            Dab(g,sparks[k].X,sparks[k].Y,1,k%2==0?2:1,ink[k%2+1]);
        }
        return made;
    }
    void BrazierFire(int x,int y,bool clear)
    {
        if(!fires.TryGetValue(clear,out var set))set=fires[clear]=BakeFire(clear);
        int step=(int)(clock*10+Hash(x,y)%6);
        // The far wall of the bowl takes the light of the fire.
        for(int i=-10;i<=10;i++)Box(x+i,y-48+i*i/50,1,3-Math.Abs(i)/5,Math.Abs(i)<6?clear?"5fc7a6":"d0713a":clear?"357a6c":"87432f");
        frame.BlendRect(set[step%6],new(-10,-19,21,22),new(x-10,y-44-19));
        // The front lip stands before the foot of the flame.
        for(int i=-13;i<=13;i++){
            int b=y-45+(int)(4*MathF.Sqrt(1-i*i/200f));
            Box(x+i,b,1,1,Math.Abs(i+3)<5?clear?"c8f0d8":"f0cc90":"bc9964");
        }
    }

    readonly Dictionary<bool,Canvas> shaftPools=new();
    static bool InPool(int x,int y)
    {
        float u=(x-240.5f)/29.4f,v=(y-130.7f)/9.5f;
        return u*u+v*v<1;
    }
    // The spring pool: a wall under the near lip, calm bands of water and a pale edge at the lower right.
    static Canvas BakePool(bool clear)
    {
        string[] ink=clear?new[]{"123a44","1f5a64","2b757a","3f938d","a6ecd6"}:new[]{"0c1824","152b3a","1b3747","24465a","55808c"};
        var g=new Canvas(62,22,-209,-120);
        for(int y=120;y<142;y++)for(int x=209;x<271;x++){
            if(!InPool(x,y))continue;
            int wall=!InPool(x,y-3)?InPool(x,y-2)?1:0:9;
            float n=Noise(x,y*5,17)*.7f+Noise(x+90,y*4,8)*.3f;
            string tone=wall==0?ink[0]:wall==1?ink[0]:n>.62f?ink[3]:n>.42f?ink[2]:ink[1];
            if(wall==9 && x>236 && !InPool(x+2,y+1))tone=ink[4];
            Dab(g,x,y,1,1,tone);
        }
        return g;
    }
    void SpringPool(bool clear)
    {
        if(!shaftPools.TryGetValue(clear,out var pool))pool=shaftPools[clear]=BakePool(clear);
        frame.Blend(pool);
        var light=Canvas.Ink(clear?"c4ffe8":"7fb0ba");
        for(int k=0;k<2;k++){
            float t=(clock*.23f+k*.5f)%1,rx=3+28*t,ry=1+9*t;
            for(int a=0;a<96;a++){
                if((a/6+k*3)%5==0)continue;
                float angle=a*MathF.Tau/96;
                int x=(int)MathF.Round(240.5f+rx*MathF.Cos(angle)),y=(int)MathF.Round(132+ry*MathF.Sin(angle));
                if(InPool(x,y) && InPool(x,y-3))frame.Tint(x,y,light,(clear?.7f:.45f)*(1-t));
            }
        }
        // Short glints over the whole width, each with its own time.
        for(int i=0;i<5;i++){
            float t=clock*(.5f+i*.07f)+i*.63f;
            int turn=(int)t;
            float glow=MathF.Sin((t-turn)*MathF.PI);
            if(glow<.35f)continue;
            int x=218+i*9+Hash(turn,i)%7,y=127+Hash(i,turn)%10,w=2+(int)(glow*4);
            for(int j=0;j<w;j++)if(InPool(x+j+1,y+1))frame.Tint(x+j,y,light,clear?.8f:.5f);
        }
    }
}
