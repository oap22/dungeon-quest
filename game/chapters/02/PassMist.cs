using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Godot;

// South of the Mountain Pass the hill falls away in steps, and mist moves over their feet.
internal sealed partial class RiverPaint
{
    /// <summary>Where the last painted land shows open mist. Moving mist stays inside it.</summary>
    internal static readonly bool[] Mist=new bool[Visit.District.Width*Visit.District.Height];
    /// <summary>Two light tones for that mist and one for the shade under it.</summary>
    internal static readonly string[] MistInk={"7d92a2","8ca2b2","6d8292"};
    /// <summary>Snowy edges above the road that the wind can blow over.</summary>
    internal static readonly List<(int X,int Y)> SnowLips=new();
    int[] haze;
    static int Blend(int a,int b,double amount)
    {
        int Mix(int s)=>(int)(((a>>s)&255)*(1-amount)+((b>>s)&255)*amount);
        return Mix(16)<<16 | Mix(8)<<8 | Mix(0);
    }
    void Chasm()
    {
        int far=dawn?0x9db4c4:0x3d4662,stone=0x695e6c;
        SnowLips.Clear();
        haze=new int[pixels.Length];Array.Fill(haze,-1);
        // Three rows of blocks stand on each other. Their joints do not line up.
        var rows=Crags(5,false);
        Crag[] first=rows[3],second=rows[2],third=rows[1];
        // Where the lip runs, so that a whole block can share one level.
        var foot=new int[width];var brink=new int[width];
        Parallel.For(0,width,x=>{int y=height-1;while(y>300 && Edge(x,y)<=-6+5*Noise(x,y,13))y--;brink[x]=y;});
        int Level(Crag b)=>brink[Math.Clamp(b.X+b.Wide/2,0,width-1)];
        Parallel.For(0,width,x=>{
            int up=0;
            var crests=new int[3];
            for(int r=0;r<3;r++)crests[r]=386+r*42-(int)(26*Noise(x+r*300,r*50,64)+9*Noise(x,r*70,17));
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
                    if(t==0 && up<7)tone=up<2?48:up<5?20:-34;
                    c=Shade(stone,tone-t*13);
                    // The last part sinks into the mist in two flat steps.
                    int left=fall-up+(int)(Lattice(x/9,77)*2);
                    if(left<7)c=Blend(c,sky,.72);else if(left<14)c=Blend(c,sky,.38);
                    if(left<7)haze[y*width+x]=c;
                }else haze[y*width+x]=c;
                pixels[y*width+x]=c;
            }
        });
        // Flat tongues of mist lie over the foot of the rock.
        var random=new Random(seed*11+3);
        for(int i=0;i<40;i++){
            int x=i*width/40+random.Next(20)-10,long_=20+random.Next(32),low=foot[Math.Clamp(x+long_/2,0,width-1)]-random.Next(12);
            if(low<330)continue;
            int c=Shade(far,random.Next(2)==0?-20:-12),high=2+random.Next(3);
            for(int j=0;j<high;j++){
                int inset=j==0?long_/5:j==high-1?long_/8:0,slip=j*2;
                for(int a=x+inset+slip;a<x+long_-inset+slip;a++){
                    if((uint)a>=(uint)width || low+j>=height || Edge(a,low+j)>-14)continue;
                    int k=(low+j)*width+a;
                    pixels[k]=haze[k]=j==0?Shade(c,10):c;
                }
            }
        }
    }
    // Everything is painted now. Only pixels that still show mist may carry moving mist.
    void SettleMist()
    {
        Array.Clear(Mist);
        if(haze==null)return;
        for(int k=0;k<haze.Length;k++)Mist[k]=haze[k]>=0 && pixels[k]==haze[k];
        int far=dawn?0x9db4c4:0x3d4662;
        for(int i=0;i<3;i++){int c=Shade(far,i switch{0=>-7,1=>9,_=>-34});if(blight)c=Blend(c,0x4e204e,.08);MistInk[i]=c.ToString("x6");}
    }
}

public partial class Room
{
    /// <summary>Tongues of mist slide past far below. The nearest go fastest.</summary>
    void ChasmMist()
    {
        const int wide=Visit.District.Width;
        for(int i=0;i<14;i++){
            int band=i%3,long_=42+i*37%49+band*4,high=4+(i+band)%2+band/2,row=344+band*46+i*29%46;
            float pace=3+band*1.7f+i%2*.5f;
            int span=View.Width+long_*2+20,x=View.Left+cx-long_+Mathf.PosMod(i*173+(int)(clock*pace)-View.Left-cx,span),y=row+(int)MathF.Round(1.2f*MathF.Sin(clock*.21f+i*1.7f));
            if(y-cy>View.Bottom || y+high-cy<View.Top)continue;
            Color dim=Canvas.Ink(RiverPaint.MistInk[0]),lit=Canvas.Ink(RiverPaint.MistInk[1]),low=Canvas.Ink(RiverPaint.MistInk[2]);
            for(int j=0;j<high;j++){
                // Flat pieces with stepped ends. The lower rows trail behind.
                int inset=j==0?long_/4:j==high-1?long_/7:0,from=Math.Max(x+inset-j*3,View.Left+cx),to=Math.Min(x+long_-inset-j*3,View.Right+cx);
                if((uint)(y+j)>=Visit.District.Height)continue;
                for(int a=Math.Max(0,from);a<Math.Min(wide,to);a++)
                    if(RiverPaint.Mist[(y+j)*wide+a])frame.SetPixel(a-cx,y+j-cy,j==0?lit:j==high-1?low:dim);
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
