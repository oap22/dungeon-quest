using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

// Ylvara's Aerie: a lake at the top of the mountain, frozen so clear that it holds everything above it.
internal sealed partial class RiverPaint
{
    internal void LakeHall()
    {
        const int shore=LakeIce.Shore,snow=0xc4d8e8;
        // Storm light over far mountains.
        var clouds=new[]{0x26364a,0x334760,0x455c76,0x5e7890,0x8199ac};
        Parallel.For(View.Top,shore,[MethodImpl(MethodImplOptions.AggressiveOptimization)] (y)=>{
            Span<float> wide=stackalloc float[View.Width],small=stackalloc float[View.Width];
            Noise(wide,View.Left+300,y*3+200,53);Noise(small,View.Left+20,y*3,21);
            for(int x=View.Left;x<View.Right;x++){
            float n=wide[x-View.Left]*.6f+small[x-View.Left]*.4f,grain=((x&1)*2+(y&1)*3&3)*.08f;
            int k=(int)Math.Clamp((n+grain+.55f)*3.2f+(y+45)*.012f,0,4);
            Dot(x,y,clouds[k]);
        }});
        for(int row=0;row<3;row++){
            // Each ridge is a line of sharp peaks. Snow lies on the side away from the wind.
            int c=new[]{0x4a6078,0x384e66,0x24384e}[row],foot=shore;
            float[] high=new float[View.Width+2];
            for(int k=0,x=-20-row*17;x<View.Width+60;k++){
                int wide=34+Next(46)-row*6,tall=16+Next(24)-row*3;
                for(int u=-wide;u<=wide;u++){int at=x+u;if(at<0||at>=high.Length)continue;high[at]=Math.Max(high[at],tall*(1-MathF.Abs(u)/(float)wide)+1.6f*Noise(at,row*50+9,4)+6-row*3);}
                x+=wide*3/4+Next(14);
            }
            for(int k=0;k<View.Width;k++){
                float slope=high[Math.Min(k+3,View.Width)]-high[Math.Max(0,k-3)];
                int x=View.Left+k,top=foot-(int)high[k];
                for(int y=Math.Max(View.Top,top);y<foot;y++){
                    int d=y-top,line=(int)(6+high[k]*.34f+2*Noise(x*2,y,5));
                    int ink=slope>0?(d<line?Shade(snow,-46-row*4-d):Shade(c,10)):(d<line/2?Shade(snow,-96):Shade(c,-10));
                    if((x+y*2)%9==0&&d>line)ink=Shade(ink,-9);
                    Rect(x,y,1,1,ink);
                }
            }
        }
        // The ice is black where it is deep. Old snow and air bubbles are caught in it.
        var depths=new[]{0x071222,0x0a1a30,0x0f2440,0x163252,0x204566,0x2f5c7c};
        Parallel.For(shore,View.Bottom,[MethodImpl(MethodImplOptions.AggressiveOptimization)] (y)=>{
            Span<float> wide=stackalloc float[View.Width],mid=stackalloc float[View.Width],small=stackalloc float[View.Width];
            Noise(wide,View.Left,y*2,59);Noise(mid,View.Left+90,y*2+40,23);Noise(small,View.Left+7,y*3,9);
            for(int x=View.Left;x<View.Right;x++){
            float far=(y-shore)/(float)(View.Bottom-shore);
            float n=wide[x-View.Left]*.55f+mid[x-View.Left]*.30f+small[x-View.Left]*.15f,grain=((x&1)*2+(y&1)*3&3)*.06f;
            int k=(int)Math.Clamp((n+grain+.62f)*3.1f+(1-far)*1.1f,0,5);
            int c=depths[k];
            // The sky lies on it near the far shore.
            if(y<shore+26)c=Shade(c,(shore+26-y)*2);
            Dot(x,y,c);
        }});
        Rect(View.Left,shore-1,View.Width,1,0xdff2fc);Rect(View.Left,shore,View.Width,1,0x9cc4dc);
        // White lines, where the lake has moved in the night.
        for(int i=0;i<26;i++){
            float x=L+Next(R-L),y=shore+8+Next(B-shore-10),a=Next(628)/100f;
            int n=26+Next(80);
            for(int j=0;j<n;j++){
                a+=(Next(9)-4)*.07f;
                x+=MathF.Cos(a);y+=MathF.Sin(a)*.55f;
                if(y<shore+3||y>B+20)break;
                Rect((int)x,(int)y,1,1,j%7<5?0x4f7c9a:0x2f5570);
                if(i%4==0 && j%19<10)Rect((int)x,(int)y+1,1,2+Next(3),0x1f4260);
            }
        }
        for(int i=0;i<260;i++){int x=L+Next(R-L),y=shore+6+Next(B-shore);if(Next(3)==0){Rect(x,y,2,1,0x5f8cab);Rect(x,y+2,1,1,0x35607e);Rect(x+1,y+4,1,1,0x284c68);}else Rect(x,y,1,1,0x46718e);}
        // Snow has closed in on three sides. The middle has been swept clean.
        Parallel.For(shore,View.Bottom,[MethodImpl(MethodImplOptions.AggressiveOptimization)] (y)=>{
            const int size=View.Width;
            Span<float> all=stackalloc float[size*6];
            Noise(all[..size],View.Left,y*2,37);Noise(all.Slice(size,size),View.Left+50,y*2+90,13);
            Noise(all.Slice(2*size,size),View.Left,y*2,27);Noise(all.Slice(3*size,size),View.Left+33,y*2,11);
            Noise(all.Slice(4*size,size),View.Left-4,(y-3)*2,27);Noise(all.Slice(5*size,size),View.Left+29,(y-3)*2,11);
            float way=Noise(3,y,19);
            for(int x=View.Left;x<View.Right;x++){
            int i=x-View.Left;
            float side=Math.Min(x-L,R-x),end=B-2-y,n=all[i]*16+all[i+size]*6;
            float cover=MathF.Max(17-side,MathF.Max(13-end,(shore+7-y)*1.6f))+n*.8f;
            if(cover<=0)continue;
            if(cover<7 && ((x&1)*2+(y&1)*3&3)*1.9f>cover)continue;
            float h=all[i+2*size]*.75f+all[i+3*size]*.25f,up=all[i+4*size]*.75f+all[i+5*size]*.25f;
            int tone=h-up>.16f?9:h-up<-.16f?-13:0;
            if(cover<10)tone-=20;
            // Many people have come in from the south, and few of them went back.
            if(Math.Abs(x-240-5*way)<19 && y>B-26)tone-=(x*5+y*3)%7<2?34:15;
            Dot(x,y,Shade(snow,tone-16));
        }});
        foreach(var p in LakeIce.Stones)FrozenStone((int)p.X,(int)p.Y);
        // The first of the old towers has sunk. Only its top is out of the snow.
        foreach(int d in new[]{-1,1})for(int i=0;i<2;i++){
            int x=240+d*(284+i*14),y=96+i*104,w=17;
            for(int j=-58;j<14;j++){
                int half=w-(j<-52?0:j<-46?-3:0);
                Rect(x-half-1,y+j,half*2+2,1,0x14202e);
                for(int k=-half;k<half;k++){int c=k<-half+4?18:k>half-6?-26:0;if((j+80)%10==0||(k+((j+80)/10%2)*7+60)%14==0)c-=18;Rect(x+k,y+j,1,1,Shade(0x4a6078,c));}
            }
            for(int k=-w-2;k<=w+2;k++){int h=4+(int)(3*Noise(x+k,i*9,7));Rect(x+k,y-59-h,1,h+3,k<0?0xe8f6fe:0xb8d0e2);}
            for(int k=0;k<7;k++)Rect(x-w+k*5,y-46,1,6+k*5%9,0xb8dcf0);
            Rect(x-4,y-34,8,16,0x0c141e);Rect(x-3,y-36,6,2,0x0c141e);
            for(int k=-w-6;k<=w+6;k++){int h=6+(int)(5*Noise(x+k,40+i*7,9));Rect(x+k,y+14-h,1,h+4,Shade(snow,k<0?0:-22));}
        }
    }
    void FrozenStone(int x,int y)
    {
        // Under the ice the stone goes on, a long way down.
        for(int j=0;j<30;j++){int w=11-j/6;for(int k=-w;k<=w;k++)if(((x+k&1)*2+(j&1)*3&3)*.25f<.85f-j*.026f)Rect(x+k+(int)(MathF.Sin(j*.5f)*1.2f),y+3+j,1,1,k<0?0x1d3e5c:0x122c46);}
        for(int j=0;j<52;j++){
            int w=j<9?4+j/2:9+(j>38?(j-38)/5:0),b=y-51+j,lean=(int)(MathF.Sin(j*.13f+x)*1.5f);
            Rect(x-w-1+lean,b,w*2+3,1,0x101a28);
            for(int k=-w;k<=w;k++){
                float n=Noise(x+k,b*2,7);
                int c=k<-w/2?24:k>w/2?-28:0;
                if(n>.35f)c+=9;else if(n<-.35f)c-=12;
                Rect(x+k+lean,b,1,1,Shade(0x4c6278,c));
            }
            // Ice has run down the windward side.
            if(j>5 && j%2==0)Rect(x-w+lean+(int)(2*Noise(x,j*5,5)),b,2,2,0xbfe2f4);
        }
        for(int k=-7;k<=7;k++){int h=3+(int)(3*MathF.Sqrt(Math.Max(0,1-k*k/50f)));Rect(x+k,y-52-h,1,h+3,k<1?0xf0faff:0xbcd4e6);}
        for(int i=0;i<4;i++)Rect(x-6+i*4,y-40+i*5%7,1,5+i*3%6,0xd4eefa);
        for(int k=-17;k<=17;k++){int h=(int)(6*MathF.Sqrt(Math.Max(0,1-k*k/290f))+1.5f*Noise(x+k,y,5));Rect(x+k,y+2-h,1,h+2,k<2?0xdcecf6:0x9cb8cc);}
    }
}
