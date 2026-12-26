using System;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;

// Auren's room, painted three times. Each time another side of it is the floor.
internal sealed partial class RiverPaint
{
    /// <param name="turn">0 as it was built. 1 lies on a side wall. 2 stands on the ceiling.</param>
    internal void MemoryRoom(int turn)
    {
        const int foot=global::MemoryRoom.WallFoot;
        if(turn==0){Boards(foot,View.Bottom);Paper(View.Top,foot,false);Rail(foot);Rug(240,186);NoWall(240,foot);}
        else if(turn==1){
            // The papered wall is the floor now. The boards go up behind it like a cliff.
            Paper(foot,View.Bottom,true);Boards(View.Top,foot);
            Rect(View.Left,foot-3,View.Width,5,0x120a16);Rect(View.Left,foot-2,View.Width,2,0x6a4030);Rect(View.Left,foot-2,View.Width,1,0xa8704a);
            // Old pale marks where pictures hung, and one door that lies flat.
            foreach(var (x,y,w,h) in new[]{(20,92,46,60),(92,168,40,52),(388,96,50,58),(444,190,44,56),(190,222,42,36)}){
                for(int j=0;j<h;j++)for(int i=0;i<w;i++)if(i<2||j<2||i>w-3||j>h-3)Rect(x+i,y+j,1,1,0x38183c);else if(((x+i&1)*2+(y+j&1)*3&3)<2)Rect(x+i,y+j,1,1,0x5e3260);
                Rect(x+w/2,y+3,2,2,0xb08a44);
            }
            FlatDoor(296,176);
            for(int i=0;i<3;i++)WallCandle(150+i*92,84+i%2*8);
        }else{
            // Plaster squares underfoot. The papered wall hangs down with everything on it upside down.
            Plaster(foot);Paper(View.Top,foot,false);
            Rect(View.Left,foot-7,View.Width,9,0x120a16);
            for(int x=View.Left;x<View.Right;x+=14){Rect(x,foot-6,13,6,0xb0a4a8);Rect(x,foot-6,13,1,0xe4dcd8);Rect(x+4,foot-4,5,3,0x8a7c88);}
            // The rose where the lamp was fixed is a wheel in the middle of the floor.
            for(int r=54;r>0;r--){int c=r%12<2?0x6e6272:r%12<5?0xc8bcbc:0xa49aa2;for(int i=0;i<360;i++){double a=i*Math.PI/180;int x=240+(int)(r*1.25*Math.Cos(a)),y=172+(int)(r*.78*Math.Sin(a));Rect(x,y,1,1,Shade(c,(int)(Math.Cos(a*12)*8)-(y>172?8:0)));}}
            Disc(240,172,9,6,0x120a16);Disc(240,171,7,4,0xb08a44);Disc(240,170,4,2,0xf0d080);
            Table(94,118);Table(392,214);
        }
        foreach(int d in new[]{-1,1})Parallel.For(foot-4,View.Bottom,[MethodImpl(MethodImplOptions.AggressiveOptimization)](y)=>{for(int k=0;k<66;k++){
            int x=d<0?L-2-k:R+1+k;
            bool stripe=((k+4)/9&1)==0;
            int c=turn==1?((y+k/7)%16<2?-22:0)+((k/14*37+y/60*11)%9-4):(stripe?0:-12);
            Rect(x,y,1,1,Shade(turn==1?0x5a3832:0x4a2450,c-(k<3?26:0)-k/3+(d>0?3:-9)));
        }});
        for(int x=L-1;x<=R;x++)for(int y=foot,end=foot+15+(int)(4*Noise(x,3,13));y<end;y++)Dim(x,y,y<foot+6?.5:.27);
        for(int y=foot;y<View.Bottom;y++){int reach=9+(y/8*5)%4;for(int k=0;k<reach;k++){Dim(L+k,y,.30);}}
    }
    /// <summary>Behind his throne the wall is gone. There is no room on the other side.</summary>
    void NoWall(int at,int foot)
    {
        for(int y=View.Top;y<foot+4;y++){
            int l=at-45-(int)(Noise(3,y*3,19)*9)+(y/7*5)%4,r=at+45+(int)(Noise(90,y*3,23)*9)-(y/6*7)%4;
            for(int x=l;x<=r;x++){
                int e=Math.Min(x-l,r-x);
                Rect(x,y,1,1,e==0?0x120a16:e<3?0xa88a90:e==3?0x5a4454:e<9?0x140e20:0x07060f);
            }
        }
        // A few lights, very far down.
        for(int i=0;i<16;i++)Rect(at-34+i*37%69,foot-6-i*i*13%84,1,1,i%3==0?0x8a78b8:0x3f3a5c);
        // The floor ends here, in broken boards.
        for(int x=at-47;x<=at+47;x++){int n=3+(x*7+90)%5;Rect(x,foot+3,1,n,0x07060f);Rect(x,foot+3+n,1,1,0x9a7068);}
    }
    void Boards(int from,int to)
    {
        // Dark boards, worn in a ring where one person has walked for years.
        Parallel.For(from,to,[MethodImpl(MethodImplOptions.AggressiveOptimization)](y)=>{
            int row=(y-from)/15,j=(y-from)%15,shift=row*47%90;
            Span<float> broad=stackalloc float[View.Width],fine=stackalloc float[View.Width];
            // Each board has grain of its own.
            for(int i=0;i<View.Width;){
                int id=(i+shift)/90*31+row*17,end=Math.Min(View.Width,((i+shift)/90+1)*90-shift);
                Noise(broad[i..end],View.Left+i,y*7+id*50,17);Noise(fine[i..end],(View.Left+i)*2,y*9+id*20,7,2);
                i=end;
            }
            for(int x=View.Left;x<View.Right;x++){
            int k=(x-View.Left+shift)%90,id=(x-View.Left+shift)/90*31+row*17;
            float grain=broad[x-View.Left]*.7f+fine[x-View.Left]*.3f,ring=MathF.Abs(MathF.Sqrt((x-240)*(x-240)/2.6f+(y-176)*(y-176))-66);
            int c=id%11-5+(int)(grain*13);
            if(from>0 && ring<13)c+=10-(int)(ring*.6f);
            if(j==0||k==0)c=-46;else if(j==1)c+=9;else if(j==14)c-=9;
            if((k is 4 or 86)&&j is 4 or 10)c-=26;
            Dot(x,y,Shade(0x4e3040,c));
        }});
    }
    void Paper(int from,int to,bool down)
    {
        // Striped paper with a small gold eye in every second stripe. It has come loose in places.
        Parallel.For(from,to,[MethodImpl(MethodImplOptions.AggressiveOptimization)](y)=>{
            Span<float> rows=stackalloc float[4*View.Width];
            Span<float> broad=rows[..View.Width],fine=rows.Slice(View.Width,View.Width),bare=rows.Slice(2*View.Width,View.Width),chips=rows.Slice(3*View.Width,View.Width);
            Noise(broad,View.Left,y,19);Noise(fine,View.Left+90,y,7);
            if(down){Noise(bare,View.Left+400,y+77,43);Noise(chips,View.Left+9,y+7,9);}
            for(int x=View.Left;x<View.Right;x++){
            int k=(x-View.Left)%36,s=(x-View.Left)/18,row=(y-from+(s%4==0?0:17))%34;
            bool wide=(s&1)==0;
            int c=wide?0x522858:0x3e1c46,t=k is 0 or 18?-20:k is 1 or 19?10:0;
            float n=broad[x-View.Left]*.6f+fine[x-View.Left]*.4f;
            t+=n>.38f?7:n<-.40f?-9:0;
            int u=(x-View.Left)%18-9,v=row-17;
            if(wide){
                float eye=u*u/30f+v*v/9f;
                if(eye<1 && eye>.55f)c=0x8a6438;else if(eye<=.55f && u*u+v*v<4)c=0xb88a48;
                if(u==0 && v is 6 or -6 or 7 or -7)c=0x7a5434;
            }
            // Bare plaster shows where the paper is gone.
            if(down && bare[x-View.Left]*.7f+chips[x-View.Left]*.3f>.56f){c=0x7a6670;t=n>.1f?6:-6;}
            Dot(x,y,Shade(c,t-(down?0:Math.Max(0,(y-to+12)*2))));
        }});
    }
    void Rail(int foot)
    {
        Rect(View.Left,foot-13,View.Width,14,0x120a16);
        for(int x=View.Left;x<View.Right;x+=26){Rect(x+1,foot-10,24,9,0x4a2c30);Rect(x+1,foot-10,24,1,0x7e5044);Rect(x+4,foot-8,18,5,0x3a2028);Rect(x+4,foot-8,18,1,0x2a161e);}
        Rect(View.Left,foot-12,View.Width,2,0xa07438);Rect(View.Left,foot-12,View.Width,1,0xe0b464);
    }
    void Rug(int cx,int cy)
    {
        Parallel.For(-52,53,[MethodImpl(MethodImplOptions.AggressiveOptimization)](y)=>{
            Span<float> worn=stackalloc float[209];
            Noise(worn,cx-104,cy+y,7);
            for(int x=-104;x<=104;x++){
            float d=MathF.Sqrt(x*x/(104f*104)+y*y/(52f*52));
            if(d>1)continue;
            float a=MathF.Atan2(y*2,x);
            int c=d>.97f?0x120a16:d>.92f?0xa07438:d>.88f?0x2a1030:d>.70f?((int)((a+4)*7)%2==0?0x6a2440:0x7e2e48):d>.66f?0xa07438:d>.42f?(MathF.Sin(a*8)>.3f?0x5a3068:0x42204e):d>.39f?0xa07438:0x6a2440;
            if(d<.22f){float eye=x*x/260f+y*y/50f;c=eye<.35f?0x120a16:eye<1?0xc49a50:c;}
            Dot(cx+x,cy+y,Shade(c,((x+y)&1)*-5+(worn[x+104]>.3f?7:0)));
        }});
    }
    void Plaster(int foot)
    {
        Parallel.For(foot,View.Bottom,[MethodImpl(MethodImplOptions.AggressiveOptimization)](y)=>{
            Span<float> broad=stackalloc float[View.Width],fine=stackalloc float[View.Width];
            Noise(broad,View.Left,y,21);Noise(fine,View.Left+30,y,7);
            for(int x=View.Left;x<View.Right;x++){
            int i=((x-240)%60+120)%60,j=((y-172)%40+80)%40;
            float n=broad[x-View.Left]*.6f+fine[x-View.Left]*.4f;
            int c=n>.35f?6:n<-.38f?-9:0,b=0x8e8088;
            // Deep square coffers between crossing beams.
            if(i<8||j<6){b=0x5c3c3c;c+=i is 0 or 7||j is 0 or 5?-26:i==1||j==1?18:0;}
            else if(i<11||j<9)c-=30;else if(i>56||j>37)c+=16;
            else if(Math.Abs(i-34)+Math.Abs(j-23)*1.5f<9)c+=Math.Abs(i-34)+Math.Abs(j-23)*1.5f<5?-14:15;
            Dot(x,y,Shade(b,c-12));
        }});
        // A brown stain spreads from one corner. Rain once came in from above, or below.
        Parallel.For(foot,View.Bottom,[MethodImpl(MethodImplOptions.AggressiveOptimization)](y)=>{for(int x=300;x<View.Right;x++){float d=MathF.Sqrt((x-470)*(x-470)/2.4f+(y-250)*(y-250))+Noise(x,y,17)*17;if(d<74)Dim(x,y,d>70?.4:.13);}});
    }
    void FlatDoor(int x,int y)
    {
        Rect(x-3,y-3,92,52,0x120a16);Rect(x-2,y-2,90,50,0xa07438);Rect(x-2,y-2,90,1,0xe0b464);Rect(x+1,y+1,84,44,0x120a16);
        for(int j=0;j<42;j++)Rect(x+2,y+2+j,82,1,Shade(0x5a3430,(j/14*7)%9-4+(j%14==0?-24:j%14==1?12:0)));
        foreach(int u in new[]{x+8,x+48}){Rect(u,y+8,30,30,0x3a2024);Rect(u+1,y+9,28,28,0x66403a);Rect(u+1,y+36,28,1,0x8a5a4a);}
        Disc(x+76,y+38,3,3,0xb08a44);Rect(x+75,y+36,2,1,0xf8e0a0);
        // It is open by the width of one finger, and there is light under it.
        Rect(x+2,y+44,82,2,0xffd890);Wash(x+43,y+50,60,16,0xffc070,.34);
    }
    void WallCandle(int x,int y)
    {
        Rect(x-8,y-2,17,5,0x120a16);Rect(x-7,y-1,15,3,0xb08a44);Rect(x+7,y-3,14,6,0x120a16);Rect(x+8,y-2,12,4,0xe8dcc0);Rect(x+8,y-2,12,1,0xfff8e0);
    }
    void Table(int x,int y)
    {
        // A table that fell when the room turned. Its legs are in the air.
        Dusk(x-30,y+2,66,10,.4);
        Rect(x-30,y-6,60,12,0x120a16);Rect(x-29,y-5,58,10,0x5e3a34);Rect(x-29,y-5,58,1,0x9a6850);Rect(x-29,y+3,58,2,0x3a2024);
        foreach(int u in new[]{-26,-14,12,24}){int h=u is -26 or 24?26:20;Rect(x+u-1,y-5-h,5,h,0x120a16);Rect(x+u,y-4-h,3,h,0x7a4c40);Rect(x+u,y-4-h,1,h,0xa8745c);}
    }
}
