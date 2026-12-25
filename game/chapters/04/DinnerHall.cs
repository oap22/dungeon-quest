using System;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;

// Caelan's hall. Dinner is on the tables, and it is still warm.
internal sealed partial class RiverPaint
{
    internal void DinnerHall()
    {
        const int foot=SetTables.WallFoot,wall=0x4a4260,floor=0x4c465e;
        // Polished squares of dark stone. Two colours, both nearly the same in this light.
        Parallel.For(foot,View.Bottom,[MethodImpl(MethodImplOptions.AggressiveOptimization)](y)=>{
            Span<float> broad=stackalloc float[R-L+2],fine=stackalloc float[R-L+2];
            Noise(broad,L-1,y,15);Noise(fine,L+59,y*2,6);
            for(int x=L-1;x<=R;x++){
            int a=(int)MathF.Floor((x-240)/30f),b=(y-foot)/21,i=(int)((x-240)-a*30),j=(y-foot)%21;
            int c=((a+b)&1)==0?0:-13;
            c+=((a*37+b*61)&7)-4;
            float n=broad[x-L+1]*.6f+fine[x-L+1]*.4f;
            c+=n>.4f?5:n<-.42f?-6:0;
            if(i==0||j==0)c-=17;else if(i==1||j==1)c+=8;else if(i==29||j==20)c-=7;
            // A slow shine lies across the floor.
            if(((x+y*2)%97)<13 && i>2)c+=5;
            Dot(x,y,Shade(floor,c));
        }});
        for(int i=0;i<26;i++){int x=L+8+Next(R-L-20),y=foot+16+Next(B-foot-20);for(int j=0;j<9+Next(14);j++){Rect(x,y,1,1,Shade(floor,-30));Rect(x,y+1,1,1,Shade(floor,12));x+=1;y+=Next(3)-1;}}
        // A long carpet comes in from the south door and stops where he stands.
        Parallel.For(112,View.Bottom,[MethodImpl(MethodImplOptions.AggressiveOptimization)](y)=>{
            Span<float> weave=stackalloc float[85];
            Noise(weave,396,y,5,2);
            for(int x=198;x<=282;x++){
            int d=Math.Min(x-198,282-x),e=Math.Min(d,y-112);
            float n=weave[x-198];
            int c=0x2c3a62;
            if(e<2)c=0x141a30;else if(e<5)c=0xa8823c;else if(e<7)c=0x1c2644;else if(e<9)c=0x6a5630;
            else{
                // Woven oak leaves in rows.
                int u=((x-240)%22+33)%22-11,v=(y-112)%26-13,leaf=Math.Abs(u)+Math.Abs(v)/2;
                if(leaf is 5 or 6)c=0x425488;else if(leaf<3)c=0x8a6c38;
            }
            Rect(x,y,1,1,Shade(c,(n>.35f?5:n<-.35f?-6:0)-((x+y)&1)*3));
        }});
        for(int x=200;x<282;x+=3)Rect(x,109,1,4,0xc8a452);
        // The wall: deep courses of stone, then tall windows with the night in them.
        Parallel.For(View.Top,foot,[MethodImpl(MethodImplOptions.AggressiveOptimization)](y)=>{
            Span<float> stain=stackalloc float[View.Width];
            Noise(stain,View.Left,y,15);
            for(int x=View.Left;x<View.Right;x++){
            int row=(y-View.Top)/12,shift=row%2*16,k=(x-View.Left+shift)%32,j=(y-View.Top)%12;
            int c=((x-View.Left+shift)/32*29+row*13)%9-4;
            if(j==0||k==0)c-=14;else if(j==1)c+=8;
            float n=stain[x-View.Left];
            Dot(x,y,Shade(wall,c+(n>.35f?5:n<-.35f?-7:0)-Math.Max(0,(y-foot+13)*2)));
        }});
        foreach(int x in new[]{-44,22,458,524}){
            for(int j=0;j<66;j++){
                int y=foot-14-j,w=j<48?14:(int)(14*MathF.Sqrt(MathF.Max(0,1-(j-48)*(j-48)/324f)));
                Rect(x-w-4,y,w*2+9,1,0x181428);Rect(x-w-3,y,w*2+7,1,Shade(wall,26));Rect(x-w-1,y,w*2+3,1,0x181428);
                for(int i=-w;i<=w;i++){float n=Noise(x+i+80,y*2,19);Rect(x+i,y,1,1,n>.3f?0x2c3c6a:n>-.2f?0x202c54:0x172042);}
                if(j%11==0)Rect(x-w,y,w*2+1,1,0x181428);
                if(w>2){Rect(x,y,1,1,0x181428);}
            }
            for(int i=0;i<7;i++)Rect(x-11+Next(22),foot-20-Next(46),1,1,0xd8e0ff);
            Rect(x-19,foot-14,39,4,0x181428);Rect(x-18,foot-14,37,3,Shade(wall,34));
        }
        // Hangings with the arms of the kingdom. The middle of every shield has been picked out.
        foreach(int x in new[]{88,150,330,392}){
            for(int j=0;j<62;j++){
                int y=foot-74+j,w=18,cut=j>50?(j-50):0;
                for(int i=-w;i<=w;i++){
                    if(cut>0 && Math.Abs(Math.Abs(i)-9)<cut*.8f)continue;
                    float fold=MathF.Sin(i*.62f+j*.03f+x);
                    int c=Math.Abs(i)>w-3?0xa07c3a:0x27315a;
                    int sx=Math.Abs(i),sy=j-20;
                    if(sy is >=0 and <22 && sx<10-Math.Max(0,sy-11)*.8f){c=sx>8-Math.Max(0,sy-11)*.8f||sy<2?0xc49a48:0x6a2c40;if(sx<5&&sy is >4 and <15)c=(i+j)%3==0?0x3a2a3c:0x2a2036;}
                    Rect(x+i,y,1,1,Shade(c,(int)(fold*13)-j/8));
                }
            }
            Rect(x-22,foot-77,45,4,0x181428);Rect(x-21,foot-76,43,2,0xb08a44);Rect(x-21,foot-76,43,1,0xe4c074);
            foreach(int d in new[]{-1,1})Disc(x+d*22,foot-75,2,2,0xe4c074);
        }
        // A high chair stands in the middle, turned to the wall.
        Dusk(218,foot+2,46,9,.45);
        for(int j=0;j<78;j++){
            int y=foot+4-j,w=j<30?17:15+(j>70?-(j-70):0);
            Rect(240-w-1,y,w*2+3,1,0x120e1a);Rect(240-w,y,w*2+1,1,Shade(0x4e3430,-j/8));
            Rect(240-w,y,3,1,0x7e5842);Rect(240+w-2,y,3,1,0x35231f);
            if(j is >34 and <68)for(int i=-10;i<=10;i++){int d=Math.Abs(i)+Math.Abs(j-51)/2;Rect(240+i,y,1,1,d>12?0x3e2826:d==12?0xa8823c:(i+j)%4==0?0x363f6c:0x283058);}
        }
        for(int i=-2;i<=2;i++)Rect(240+i*6-1,foot-79-(i==0?5:i%2==0?0:2),3,5,0xc49a48);
        // Side walls.
        foreach(int d in new[]{-1,1})Parallel.For(foot-6,View.Bottom,[MethodImpl(MethodImplOptions.AggressiveOptimization)](y)=>{for(int k=0;k<66;k++){
            int x=d<0?L-2-k:R+1+k,row=y/13+9,c=((k+row%2*10)/20*31+row*13)%9-4;
            if((y+130)%13==0||(k+row%2*10)%20==0)c-=14;
            Rect(x,y,1,1,Shade(wall,c+(d>0?2:-12)-k/4-(k<3?14:0)));
        }});
        foreach(int d in new[]{-1,1})foreach(int y0 in new[]{152,282}){
            int x=240+d*276;
            for(int j=0;j<96;j++){int y=y0-j,w=j<6||j>90?11:8;Rect(x-w-1,y,w*2+3,1,0x120e1a);for(int i=-w;i<=w;i++)Rect(x+i,y,1,1,Shade(wall,(i<-w/2?22:i>w/2?-24:4)+(i%4==0?-8:0)));}
        }
        for(int x=L-1;x<=R;x++)for(int y=foot,end=foot+15+(int)(4*Noise(x,3,13));y<end;y++)Dim(x,y,y<foot+6?.5:.27);
        for(int t=0;t<4;t++)Dinner(t);
    }
    void Dinner(int index)
    {
        var (x,y,wide,high)=SetTables.Tables[index];
        int seat=index<2?44:46,cloth=high+13;
        // The chairs behind it are pulled in close. One of them is not.
        for(int i=0;i*seat+24<wide;i++){
            int u=x+22+i*seat,back=index==1&&i==2?-8:0,lean=index==1&&i==2?6:0;
            for(int j=0;j<34;j++){
                int v=y+3+back-j;
                foreach(int d in new[]{-1,1}){Rect(u+d*10-2+lean*j/34,v,4,1,0x120e1a);Rect(u+d*10-1+lean*j/34,v,2,1,d<0?0xa87a4c:0x6e4a34);}
                if(j is >8 and <12 or >18 and <22 or >27){Rect(u-9+lean*j/34,v,18,1,j%3==0?0x8a6040:0x5c3e30);}
            }
            Rect(u-12+lean,y-32+back,25,1,0x120e1a);Rect(u-11+lean,y-31+back,23,2,0xc0905c);
        }
        Dusk(x-6,y+high+6,wide+20,12,.5);
        // The cloth: flat on top, then long folds down the front.
        Span<float> worn=stackalloc float[wide];
        for(int j=0;j<cloth;j++){Noise(worn,x,y+j,13);for(int i=0;i<wide;i++){
            bool front=j>=high-8;
            float n=worn[i];
            int c=0x6c2438;
            int t=front?(int)(MathF.Sin(i*.29f+MathF.Sin(i*.08f)*2)*13)-20-(j-high+8):(n>.35f?6:n<-.35f?-7:0)+((i^j)&1)*2;
            if(front&&j>cloth-4+(int)(1.6f*MathF.Sin(i*.29f)))continue;
            if(!front&&(j==0||i==0||i==wide-1))t+=22;
            if(j==high-9)t+=26;
            if(j==cloth-6||j==cloth-7){c=0xb08a44;t+=8;}
            Dot(x+i,y+j,Shade(c,t));
        }}
        // A pale runner with a gold edge goes the whole length.
        for(int i=4;i<wide-4;i++){for(int j=5;j<12;j++)Rect(x+i,y+j,1,1,j is 5 or 11?0xb08a44:Shade(0xb8a890,((i/3+j)&1)*-9-12));}
        foreach(var p in SetTables.Plates)if(p.X>x&&p.X<x+wide&&p.Y>y&&p.Y<y+high)Setting((int)p.X,(int)p.Y);
        // Between the plates: bread, a jug, fruit, and a bird that nobody has cut.
        for(int i=0;i<wide/44;i++){
            int u=x+30+i*44+(index&1)*4,v=y+13,kind=(i*5+index*3)%4;
            Dusk(u-7,v+1,16,3,.35);
            if(kind==0){Disc(u,v-3,8,4,0x3a2018);Disc(u,v-4,7,3,0xb87c40);for(int k=-4;k<5;k+=3)Rect(u+k,v-6,1,3,0xe8bc78);}
            else if(kind==1){for(int j=0;j<14;j++){int w=j<3?2:j<5?3:5-(j>11?1:0);Rect(u-w-1,v-14+j,w*2+3,1,0x120e1a);Rect(u-w,v-14+j,w*2+1,1,0x8a92a4);Rect(u-w,v-14+j,2,1,0xdfe6ee);Rect(u+w-1,v-14+j,2,1,0x545a70);}Rect(u+6,v-10,2,7,0x8a92a4);}
            else if(kind==2){Disc(u,v,9,3,0x545a70);Disc(u,v-1,8,2,0xa8b0c0);foreach(var (a,b,c) in new[]{(-4,-4,0x9c2c34),(3,-4,0x7c9040),(0,-7,0xc08034),(-1,-3,0xb03c38)}){Disc(u+a,v+b,3,3,0x1c1018);Disc(u+a,v+b,2,2,c);Rect(u+a-1,v+b-1,1,1,Shade(c,60));}}
            else{Disc(u,v,11,3,0x545a70);Disc(u,v-1,10,2,0xa8b0c0);Disc(u,v-5,8,5,0x2c1610);Disc(u-1,v-6,7,4,0xa45e2c);Disc(u-2,v-7,4,2,0xe0a058);Disc(u+8,v-3,3,2,0x8a4c24);Disc(u-8,v-3,3,2,0xa45e2c);}
        }
    }
    void Setting(int x,int y)
    {
        Dusk(x-9,y+2,20,3,.35);
        Disc(x,y,10,4,0x2c1420);Disc(x,y-1,9,4,0xe8e2d4);Disc(x,y-1,7,3,0xc4bcb0);Disc(x,y-1,6,2,0xd8d0c0);
        Disc(x-1,y-2,4,1,0x8a5430);Rect(x+1,y-2,3,1,0x708a40);Rect(x-3,y-3,2,1,0xd49a58);
        Rect(x-13,y-3,1,6,0xc8ceda);Rect(x-14,y-4,3,1,0xc8ceda);Rect(x+13,y-4,1,7,0xe4e9f0);Rect(x+13,y+1,1,2,0x8a5a3c);
        // The cup is full.
        Rect(x+16,y-10,5,5,0x8f6a34);Rect(x+16,y-10,2,5,0xe4c074);Rect(x+16,y-10,5,1,0x5a1428);Rect(x+18,y-5,1,3,0xb08a44);Rect(x+16,y-2,5,1,0x8f6a34);
    }
}

public partial class Room
{
    static partial void PaintFourthHall(RiverPaint paint,HallLook visit)
    {
        if(visit.Temple.Door=="gardens" && visit.Chamber.Guardian=="Caelan")paint.DinnerHall();
    }
}
