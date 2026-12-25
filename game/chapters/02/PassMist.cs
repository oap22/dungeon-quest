using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;

// South of the Mountain Pass the hill falls away in steps, and mist moves over their feet.
internal sealed partial class RiverPaint
{
    /// <summary>Where the last painted land shows open mist (1) or the sunken foot of a rock (2). Moving mist stays inside it.</summary>
    internal static readonly byte[] Mist=new byte[Visit.District.Width*Visit.District.Height];
    /// <summary>For each depth the body of a moving tongue, its lit back and the shade under it.</summary>
    internal static readonly string[] MistInk=new string[9];
    /// <summary>Snowy edges above the road that the wind can blow over.</summary>
    internal static readonly List<(int X,int Y)> SnowLips=new();
    /// <summary>The crests of the three mist ridges, column by column: height, light edge and body. No height means that rock hides them.</summary>
    internal static readonly (int Y,Color Edge,Color Body)[,] Crests=new (int,Color,Color)[3,Visit.District.Width];
    int[][] ridges;
    int[] haze;
    bool[] sunk;
    static int Blend(int a,int b,double amount)
    {
        int Mix(int s)=>(int)(((a>>s)&255)*(1-amount)+((b>>s)&255)*amount);
        return Mix(16)<<16 | Mix(8)<<8 | Mix(0);
    }
    void Chasm()
    {
        int far=dawn?0x9db4c4:0x3d4662,stone=0x695e6c;
        SnowLips.Clear();
        haze=new int[pixels.Length];Array.Fill(haze,-1);sunk=new bool[pixels.Length];
        // Three rows of blocks stand on each other. Their joints do not line up.
        var rows=Crags(5,false);
        Crag[] first=rows[3],second=rows[2],third=rows[1];
        // Where the lip runs, so that a whole block can share one level.
        var foot=new int[width];var brink=new int[width];
        Parallel.For(0,width,x=>{int y=height-1;while(y>300 && Edge(x,y)<=-6+5*Noise(x,y,13))y--;brink[x]=y;});
        int Level(Crag b)=>brink[Math.Clamp(b.X+b.Wide/2,0,width-1)];
        var columns=new (Crag[] Blocks,int[] Across,Crag[] Wests,int[] Ledge)[width];var ends=new int[width];
        Parallel.For(0,width,x=>{
            Crag Find(Crag[] row,out int u,out Crag west){int i=Array.FindIndex(row,b=>x<b.X+b.Wide);u=x-row[i].X;west=i>0?row[i-1]:row[i];return row[i];}
            var blocks=new Crag[3];var across=new int[3];var wests=new Crag[3];
            blocks[0]=Find(first,out across[0],out wests[0]);blocks[1]=Find(second,out across[1],out wests[1]);blocks[2]=Find(third,out across[2],out wests[2]);
            // Heights below the lip. Each block has its own.
            int Drop(int t)=>blocks[t].Brow(across[t])-blocks[t].Lip+(int)(Lattice(x/6,t*9+3)*1.5f);
            var ledge=new[]{0,0,0};
            int Below(int t,int depth,int least)=>Math.Max(least,Level(blocks[t])+depth-brink[x])+Drop(t);
            ledge[1]=Below(1,17+(blocks[1].X*7+90)%18,12);
            ledge[2]=Math.Max(ledge[1]+14,Below(2,40+(blocks[2].X*5+90)%19,28));
            // The mist lies nearly level. Blocks that stand forward go down deeper before it takes them.
            int fall=60+(int)(9*Noise(x,3,46));
            fall=fall+7>ledge[2]?Below(2,fall+blocks[2].Out*13,ledge[2]+16):Below(1,fall-6+blocks[1].Out*6,30);
            columns[x]=(blocks,across,wests,ledge);ends[x]=brink[x]+fall;
        });
        // The feet of the rock: no thin gaps, and every block grows narrower before it is gone.
        var gap=new bool[width];
        var corners=Feet(ends,gap);
        ridges=new int[width][];
        Parallel.For(0,width,x=>{
            int up=0,fall=ends[x]-brink[x];
            var crests=new int[3];
            for(int r=0;r<3;r++)crests[r]=386+r*42-(int)(26*Noise(x+r*300,r*50,64)+9*Noise(x,r*70,17));
            ridges[x]=crests;
            var (blocks,across,wests,ledge)=columns[x];
            for(int y=300;y<height;y++){
                if(Edge(x,y)>-6+5*Noise(x,y,13)){up=0;continue;}
                up++;
                int c=Shade(far,-34+(y-340)/22*3);
                // Three ridges stand in flat bands of mist.
                for(int r=0;r<3;r++){
                    if(y<crests[r])continue;
                    int deep=y-crests[r];
                    c=Shade(far,-26-r*15+(deep<2?24:deep<16?6:deep<30?14:26));
                }
                int sky=c;
                if(up<fall){
                    foot[x]=y;
                    int t=up<ledge[1]?0:up<ledge[2]?1:2,u=across[t],down=up-ledge[t],wide=t==0?0:4+blocks[t].Out*2,tone;
                    var b=blocks[t];var west=wests[t];
                    if(down<wide){
                        // A ledge, seen from above. The wall behind it is dark at the foot, its front edge is lit.
                        tone=down<1?-40:down>=wide-2?42:18;
                        if(u>b.Wide*3/4)tone-=12;
                    }else{
                        int under=down-wide,jag=(int)(Lattice(b.X+t,under/8)*2.4f);
                        tone=u<b.Left+jag+under*b.Lean/11?20:u<b.Wide-b.Right+jag?-6:-32;
                        if(!b.Plain && tone==-6 && Lattice((u-b.Left)/11+b.X,under/10+t*5)>.5f)tone+=8;
                        if(u>=b.Wide-2)tone=-60;else if(west.Out>b.Out && u<5+under/8)tone=-44;else if(u==0)tone=34;
                        if(t>0 && under<4)tone-=under<2?26:14;
                        if(t<2 && ledge[t+1]-up<4 || fall-up<0)tone-=12;
                    }
                    if(gap[x] && t>0)tone=-32;
                    if(t==0 && up<7)tone=up<2?48:up<5?20:-34;
                    c=Shade(stone,tone-t*13);
                    // The last part sinks into the mist in two flat steps.
                    int left=fall-up+(int)(Lattice(x/9,77)*2);
                    if(left<7)c=Blend(c,sky,.72);else if(left<14)c=Blend(c,sky,.38);
                    if(left<10){haze[y*width+x]=c;sunk[y*width+x]=true;}
                }else haze[y*width+x]=c;
                pixels[y*width+x]=c;
            }
        });
        // Flat tongues of mist lie over the foot of the rock, and one over every corner where a block ends far above its neighbour.
        var random=new Random(seed*11+3);
        for(int i=0;i<24;i++){
            int x=i*width/24+random.Next(26)-13,long_=30+random.Next(34),low=foot[Math.Clamp(x+long_/2,0,width-1)]-random.Next(9);
            if(low>=330)Tongue(x,low,long_,3+random.Next(2),Shade(far,random.Next(2)==0?-20:-12));
        }
        foreach(var (x,y,side) in corners){
            // It comes out of the open mist and ends on the rock.
            int long_=30+random.Next(16),over=10+random.Next(5);
            Tongue(side>0?x-long_+over:x-over,y-4+random.Next(3),long_,5,Shade(far,-12));
        }
    }
    /// <summary>
    /// Shapes the lower ends of the rock. Gaps under eight pixels close, and the last part of a block steps in from both sides.
    /// Returns the corners that are left: where, how high, and on which side the deeper block stands.
    /// </summary>
    List<(int X,int Y,int Side)> Feet(int[] ends,bool[] gap)
    {
        for(int x=1;x<width;x++){
            if(ends[x]>=ends[x-1]-5)continue;
            for(int n=1;n<8 && x+n<width;n++){
                if(ends[x+n]<ends[x]+6)continue;
                int low=Math.Min(ends[x-1],ends[x+n]);
                for(int a=x;a<x+n;a++){ends[a]=low;gap[a]=true;}
                break;
            }
        }
        var corners=new List<(int,int,int)>();
        var old=(int[])ends.Clone();
        for(int x=1;x<width;x++){
            int step=old[x]-old[x-1];
            if(Math.Abs(step)<5)continue;
            // The deeper block loses its corner in short uneven steps.
            int side=Math.Sign(step),near=side>0?x:x-1,high=Math.Min(old[x],old[x-1]),deep=Math.Max(old[x],old[x-1]);
            for(int d=0,rise=0;d<7;d++){
                int a=near+side*d;
                if((uint)a>=(uint)width || Math.Abs(old[a]-deep)>8)break;
                ends[a]=Math.Min(ends[a],Math.Max(high,deep-20+rise));
                rise+=3+(int)(1.6f*(Lattice(a,55)+1)*.7f);
            }
            if(Math.Abs(step)>12)corners.Add((x,high,side));
        }
        return corners;
    }
    void Tongue(int x,int y,int length,int high,int c)
    {
        for(int j=0;j<high;j++){
            int from=x+(j==0?length/4:j==1?length/9:j==high-1?length/6:0)+j,to=x+length-(j==0?length/5:j==high-1?length/4:j==1?0:length/12)+j;
            for(int a=from;a<to;a++){
                if((uint)a>=(uint)width || y+j>=height || Edge(a,y+j)>-14)continue;
                int k=(y+j)*width+a;
                pixels[k]=haze[k]=j==0?Shade(c,8):c;sunk[k]=false;
            }
        }
    }
    // Everything is painted now. Only pixels that still show mist may carry moving mist.
    void SettleMist()
    {
        Array.Clear(Mist);
        if(haze==null)return;
        for(int k=0;k<haze.Length;k++)Mist[k]=(byte)(haze[k]<0 || pixels[k]!=haze[k]?0:sunk[k]?2:1);
        int far=dawn?0x9db4c4:0x3d4662;
        for(int band=0;band<3;band++)for(int i=0;i<3;i++){
            int c=Shade(far,14-band*8+i switch{0=>0,1=>9,_=>-26});
            if(blight)c=Blend(c,0x4e204e,.08);
            MistInk[band*3+i]=c.ToString("x6");
        }
        static Color Tone(int c)=>Color.Color8((byte)(c>>16),(byte)(c>>8),(byte)c);
        for(int r=0;r<3;r++)for(int x=0;x<width;x++){
            int y=ridges[x][r];
            bool open=y>300 && y+4<height && Mist[y*width+x]==1 && Mist[(y+4)*width+x]==1;
            Crests[r,x]=open?(y,Tone(pixels[y*width+x]),Tone(pixels[(y+4)*width+x])):(0,default,default);
        }
    }
}

public partial class Room
{
    /// <summary>Tongues of mist slide past far below. The nearest go fastest.</summary>
    void ChasmMist()
    {
        const int wide=Visit.District.Width;
        // Slow swells run along the ridges, so the whole abyss moves and not only what drifts over it.
        for(int r=0;r<3;r++)for(int x=Math.Max(0,View.Left+cx);x<Math.Min(wide,View.Right+cx);x++){
            var (y,edge,skin)=RiverPaint.Crests[r,x];
            if(y==0)continue;
            float swell=MathF.Sin(x*.043f-clock*(.42f+r*.12f)+r*2)+.5f*MathF.Sin(x*.017f-clock*.23f+r);
            int lift=(int)(swell*2.6f);
            if(lift<1)continue;
            for(int b=y-lift;b<y+2;b++)if(RiverPaint.Mist[b*wide+x]==1)frame.SetPixel(x-cx,b-cy,b<y-lift+2?edge:skin);
        }
        for(int i=0;i<10;i++){
            int band=i%3,long_=50+i*37%41+band*10,high=4+(i+band/2)%2,row=346+band*48+i*29%42;
            // Every fourth one passes in front of the lowest part of the rock.
            bool front=i%4==1;
            float pace=3+band*1.7f+i%2*.5f;
            int span=View.Width+long_*2+20,x=View.Left+cx-long_+Mathf.PosMod(i*173+(int)(clock*pace)-View.Left-cx,span),y=row+(int)MathF.Round(1.2f*MathF.Sin(clock*.21f+i*1.7f));
            if(y-cy>View.Bottom || y+high+1-cy<View.Top)continue;
            Color body=Canvas.Ink(RiverPaint.MistInk[band*3]),lit=Canvas.Ink(RiverPaint.MistInk[band*3+1]),low=Canvas.Ink(RiverPaint.MistInk[band*3+2]);
            for(int j=0;j<=high;j++){
                if((uint)(y+j)>=Visit.District.Height)continue;
                // Flat pieces with stepped ends. Under them lies one short piece of shade.
                int west=j==0?long_*(2+i%3)/9:j==1?7+i%4:j==high-1?4:0,east=j==0?long_*(3+i%2)/9:j==1?9-i%3:j==high-1?5:2;
                if(j==high){west=long_*(2+i%3)/8;east=long_-west-long_*(3+i%2)/12;}
                int from=Math.Max(x+west,View.Left+cx),to=Math.Min(x+long_-east,View.Right+cx);
                for(int a=Math.Max(0,from);a<Math.Min(wide,to);a++){
                    int open=RiverPaint.Mist[(y+j)*wide+a];
                    if(open==1 || open==2 && front)frame.SetPixel(a-cx,y+j-cy,j==0 || j==1 && a<x+long_/3?lit:j==high?low:body);
                }
            }
        }
    }
    /// <summary>When the gust passes, it takes a thin line of snow off a few ledges.</summary>
    void SnowDust()
    {
        float gust=clock%6.2f/6.2f*(View.Width+520)-110;
        foreach(var (u,v) in RiverPaint.SnowLips){
            int x=u-cx,y=v-cy;
            if(x<View.Left || x>View.Right || y<View.Top || y>View.Bottom)continue;
            float t=(gust-(x-View.Left))/300;
            if(t is <0 or >1)continue;
            int long_=6+u%5,go=(int)(t*26);
            for(int i=0;i<long_;i++){
                // It lifts off the edge, then sinks along the dark face.
                int a=go+i;
                if(a<t*60)frame.Tint(x+a,y-2+a*a/70,Canvas.Ink("e6eef6"),(i%4==3?.4f:.95f)*(1-t*.5f));
            }
        }
    }
    /// <summary>A basket hangs on the ropeway. It swings by one pixel, and the rope end follows late.</summary>
    void RopeLoad()
    {
        int x=119-cx,y=49-cy;
        if(x<View.Left-30 || x>View.Right+30 || y>View.Bottom || y+34<View.Top)return;
        int sway=(int)MathF.Round(1.3f*MathF.Sin(clock*1.1f)),mid=(int)MathF.Round(.7f*MathF.Sin(clock*1.1f));
        Box(x-1,y,2,5,"171725");Box(x-1+mid,y+5,2,5,"171725");Box(x-1+sway,y+10,2,4,"171725");
        x+=sway;
        Box(x-15,y+13,30,18,"171725");Box(x-14,y+14,28,16,"7d543e");Box(x-14,y+14,28,1,"b0876b");Box(x-14,y+15,1,15,"a0775e");
        for(int i=0;i<3;i++){Box(x-14,y+18+i*4,28,1,"5a3c30");Box(x-11+i*7,y+17+i*4,5,1,"926650");}
        Box(x+13,y+15,1,15,"4a3029");
        Oval(x,y+13,12,4,"171725");Oval(x,y+12,11,3,"a0603e");Box(x-8,y+10,9,1,"d08a5c");
        // A loose end hangs from the floor of the basket.
        int late=(int)MathF.Round(1.6f*MathF.Sin(clock*1.1f-.9f));
        Box(x+7,y+31,1,4,"8a7a78");Box(x+7+late-sway,y+35,1,4,"8a7a78");Box(x+6+late-sway,y+39,2,2,"6a5c5a");
    }
}
