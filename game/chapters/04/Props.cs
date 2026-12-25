using Godot;
using System;

// Things that stand on the castle ground. Every one brings its own shadow.
internal partial class Stonework
{
    void Statue(int x,int y,bool whole,int light=0)
    {
        c.CastBlock(x-16,y,32,12,whole?34:15,.34f);
        // Plinth
        Rect(x-17,y-22,34,22,Ink);Rect(x-16,y-21,32,20,Stone);
        Rect(x-16,y-21,32,5,Tone(Stone,30));Rect(x-16,y-21,32,1,Tone(Stone,58));
        Rect(x-16,y-15,3,13,Tone(Stone,16));Rect(x+10,y-16,6,15,Tone(Stone,-26));Rect(x-16,y-5,32,4,Tone(Stone,-30));
        Rect(x-8,y-13,15,6,Tone(Stone,-24));Rect(x-7,y-12,13,4,Brass);Rect(x-7,y-12,8,1,Gold);
        if(!whole){
            // Only the broken feet are left.
            foreach(int d in new[]{-6,5}){
                Rect(x+d-4,y-27,8,9,Ink);Rect(x+d-3,y-26,5,7,Stone);Rect(x+d-3,y-26,2,6,Tone(Stone,40));
            }
            Rect(x+19,y-4,7,5,Ink);Rect(x+20,y-4,4,3,Tone(Stone,24));
            return;
        }
        int b=y-19;
        // Cloak, wide at the hem and falling in folds.
        for(int j=0;j<40;j++){
            int r=7+j*8/39;
            Rect(x-r-1,b-41+j,2*r+3,1,Ink);
            for(int i=-r;i<=r;i++){
                double u=(i+r)/(2.0*r);
                int tone=u<.12?-8:u<.34?34:u<.5?14:u<.68?-8:u<.86?-26:-44;
                if(j>14 && (i+r)*7/(2*r+1)%2==1)tone-=13;
                Rect(x+i,b-41+j,1,1,Tone(Stone,tone));
            }
        }
        // Shoulders
        Disc(x-9,b-37,6,6,Ink);Disc(x-9,b-37,5,5,Tone(Stone,12));Disc(x-10,b-39,3,2,Tone(Stone,54));
        Disc(x+9,b-37,6,6,Ink);Disc(x+9,b-37,5,5,Tone(Stone,-26));Disc(x+8,b-39,2,1,Tone(Stone,6));
        // Closed helm
        Disc(x,b-49,8,10,Ink);Disc(x,b-49,7,9,Tone(Stone,-12));Disc(x-2,b-51,4,6,Tone(Stone,28));
        Rect(x-5,b-56,4,2,Tone(Stone,62));Rect(x-6,b-50,12,3,Ink);Rect(x-1,b-51,2,11,Tone(Stone,44));
        for(int j=0;j<4;j++)Rect(x-4+j*2+j/2,b-45,1,2,Ink);
        // A greatsword held point down.
        Rect(x-2,b-34,5,33,Ink);Rect(x-1,b-33,1,31,Tone(Silver,38));Rect(x,b-33,2,31,Tone(Silver,-22));
        Rect(x-8,b-33,17,3,Ink);Rect(x-7,b-33,15,2,Brass);Rect(x-7,b-33,8,1,Gold);
        Rect(x-5,b-37,11,5,Ink);Rect(x-4,b-37,5,4,Tone(Stone,40));Rect(x+1,b-36,4,3,Tone(Stone,-12));
        if(light==0)return;
        Disc(x,b-26,4,4,Ink);Disc(x,b-26,3,3,Tone(light,-40));Disc(x-1,b-27,2,2,light);Rect(x-1,b-28,2,1,0xfffbe6);
        // The relic keeps its own colour in its own light.
        Glow(x,b-26,34,34,light,.95,(u,v)=>(u-x)*(u-x)+(v-b+26)*(v-b+26)<18);Glow(x+6,y+5,40,15,light,.7);
    }
    void Crate(int x,int y,int s=15)
    {
        c.CastBlock(x,y,s,5,s,.32f);
        Rect(x-1,y-s-4,s+2,s+5,Ink);Rect(x,y-s-3,s,5,Tone(Wood,46));Rect(x,y-s-3,s,1,Tone(Wood,70));
        Rect(x,y-s+2,s,s-2,Tone(Wood,12));Rect(x+s-4,y-s+2,4,s-2,Tone(Wood,-14));
        for(int j=y-s+5;j<y-2;j+=4)Rect(x+2,j,s-4,1,Tone(Wood,-22));
        Line(x+2,y-3,x+s-3,y-s+4,Tone(Wood,-26),3);Line(x+2,y-4,x+s-3,y-s+3,Tone(Wood,34));
        Rect(x,y-1,s,1,Tone(Wood,-34));
    }
    void Barrel(int x,int y)
    {
        c.CastBlock(x-7,y,14,5,13,.32f);
        for(int j=0;j<20;j++){
            int r=6+(j is >4 and <15?1:0);
            Rect(x-r-1,y-19+j,2*r+3,1,Ink);
            for(int i=-r;i<=r;i++)Rect(x+i,y-19+j,1,1,Tone(j is 4 or 15?0x5a5a68:Wood,i<-r+2?-4:i<-1?32:i<3?8:-22));
        }
        Disc(x,y-19,7,3,Ink);Disc(x,y-19,6,2,Tone(Wood,30));Disc(x+1,y-19,4,1,Tone(Wood,-6));
    }
    void Sack(int x,int y)
    {
        c.Contact(x+3,y,9,3,.36f);
        Disc(x,y-6,8,7,Ink);Disc(x,y-6,7,6,0x9c7d5c);Disc(x-2,y-8,4,3,0xc6a57a);Disc(x+3,y-3,3,2,0x74583f);
        Rect(x-3,y-15,6,4,Ink);Rect(x-2,y-14,4,3,0xb8966c);Rect(x-3,y-12,6,1,0x5d4334);
    }
    void Rubble(int x,int y,int n)
    {
        for(int i=0;i<n;i++){
            int u=x+R(22)-11,v=y+R(9)-4,s=2+R(4);
            c.Contact(u+2,v+1,s+2,2,.3f);
            Rect(u-s/2-1,v-s,s+3,s+1,Tone(Stone,-60));Rect(u-s/2,v-s,s+1,s,Stone);Rect(u-s/2,v-s,s,1,Tone(Stone,44));
        }
    }
    void Pot(int x,int y,int bloom)
    {
        c.CastBlock(x-6,y,12,4,12,.32f);
        for(int j=0;j<11;j++){int r=6-j/4;Rect(x-r-1,y-11+j,2*r+3,1,Ink);Rect(x-r,y-11+j,2*r+1,1,0x8a5442);Rect(x-r,y-11+j,3,1,0xbb7a58);}
        Rect(x-8,y-13,17,3,Ink);Rect(x-7,y-13,15,2,0xb0704f);
        Bush(x,y-18,9,8,bloom,false);
    }
    void Bush(int x,int y,int rx,int ry,int bloom=0,bool cast=true)
    {
        if(cast){c.Contact(x+4,y+ry-1,rx+4,Math.Max(3,ry/2),.42f);}
        Disc(x,y,rx+1,ry+1,Tone(Leaf,-44));Disc(x,y-1,rx,ry,Tone(Leaf,-18));Disc(x-rx/5,y-ry/4,rx*3/4,ry*3/5,Tone(Leaf,4));
        for(int i=0;i<rx*ry/3;i++){
            double a=R(628)/100.0,d=Math.Sqrt(R(100)/100.0);
            int u=(int)(rx*d*Math.Cos(a)),v=(int)(ry*d*Math.Sin(a));
            int lit=-u-2*v*rx/ry;
            Rect(x+u-1,y+v-1,3,2,Tone(Leaf,lit>rx?(dawn?56:40):lit>0?20:lit>-rx?-6:-26));
        }
        if(bloom!=0)for(int i=0;i<Math.Max(3,rx*ry/22);i++){
            int u=R(2*rx-3)-rx+2,v=(int)((R(100)/100.0-.6)*ry*Math.Sqrt(1-u*u/(double)(rx*rx))*1.2);
            Rect(x+u-1,y+v-1,3,3,Tone(bloom,-34));Rect(x+u-1,y+v-1,2,2,bloom);Rect(x+u-1,y+v-1,1,1,Tone(bloom,70));
        }
    }
    /// <summary>A clipped hedge with a lit top and a shaded front.</summary>
    void Hedge(int x,int y,int w,int h,int bloom=0)
    {
        c.CastBlock(x,y,w,h/2,14,.36f);
        Rect(x-1,y-h-1,w+2,h+2,Tone(Leaf,-46));
        int top=Math.Max(5,h/2);
        Rect(x,y-h,w,top,Tone(Leaf,16));Rect(x,y-h+top,w,h-top,Tone(Leaf,-16));Rect(x,y-3,w,3,Tone(Leaf,-34));
        for(int i=0;i<w*h/9;i++){
            int u=x+R(w-2),v=y-h+R(h-1);
            bool up=v<y-h+top;
            Rect(u,v,2+R(2),1+R(2),Tone(Leaf,up?R(3)*13+(dawn?18:6):R(3)*10-32));
        }
        for(int i=x;i<x+w-3;i+=4)Rect(i,y-h-R(2),3,1,Tone(Leaf,dawn?54:40));
        if(bloom!=0)for(int i=0;i<w/6;i++){
            int u=x+2+R(w-5),v=y-h+1+R(h-3);
            Rect(u,v,3,2,Tone(bloom,-30));Rect(u,v,2,1,Tone(bloom,34));
        }
    }
    void Tree(Image art,int x,int y)
    {
        if(art==null){Bush(x,y-22,16,22);return;}
        var cell=new Rect2I(0,0,64,80);
        c.Cast(art,cell,new(x-32,y-76),76,.36f);c.Contact(x+2,y-1,12,4);
        c.BlendRect(art,cell,new(x-32,y-76));
        Stirs(Stir.Leaves,x,y);
    }
    /// <summary>A flame of dark leaves: pointed, widest low down, and round at the foot.</summary>
    void Cypress(int x,int y,int h=52)
    {
        c.CastBlock(x-7,y,14,5,h/2,.34f);c.Contact(x+2,y,11,4,.42f);
        Rect(x-3,y-7,6,8,Tone(Wood,-60));Rect(x-2,y-7,2,7,Tone(Wood,10));Rect(x,y-7,2,7,Tone(Wood,-26));
        int full=h-4;
        int Half(int j)=>(int)Math.Round(j<full*.7?1+9*Math.Pow(j/(full*.7),.85):10*Math.Sqrt(Math.Max(0,1-Math.Pow((j-full*.7)/(full*.34),2))));
        int top=y-h-1;
        for(int j=0;j<full;j++){int w=Half(j)+(j%5==2?1:0);Rect(x-w-1,top+j,2*w+3,1,Tone(Leaf,-52));}
        for(int j=1;j<full-1;j++){int w=Half(j);Rect(x-w,top+j,2*w+1,1,Tone(Leaf,-22));if(w>2)Rect(x+w/3+1,top+j,w-w/3,1,Tone(Leaf,-38));}
        // Upright tongues of leaves, lit from the upper left
        for(int j=full-6;j>2;j-=3)for(int k=0;k<3;k++){
            int w=Half(j);if(w<2)break;
            int i=(int)((k-1)*w*.62)+R(3)-1,n=4+R(5),third=i<-w/4?0:i<w/3?1:2;
            if(Math.Abs(i)>=w)continue;
            int body=third==0?(dawn?36:22):third==1?-2:-24;
            Rect(x+i,top+j-n,2,n,Tone(Leaf,body));Rect(x+i,top+j-n-1,1,2,Tone(Leaf,body+(third==0?22:12)));Rect(x+i+2,top+j-n+2,1,n-1,Tone(Leaf,body-22));
        }
        Rect(x,top-2,1,4,Tone(Leaf,dawn?30:14));
    }
    void Fountain(int x,int y,int rx,int ry)
    {
        c.Contact(x+8,y+7,rx+8,ry+4,.36f);
        Disc(x,y+6,rx+2,ry+1,Ink);Disc(x,y+5,rx+1,ry,Tone(Stone,-26));Disc(x,y+1,rx+1,ry,Tone(Stone,-8));
        Disc(x,y-1,rx+1,ry,Tone(Stone,42));Disc(x+1,y,rx-1,ry-1,Tone(Stone,12));
        Disc(x,y+1,rx-6,ry-5,Tone(Stone,-54));Disc(x,y+3,rx-7,ry-7,0x2a6076);Disc(x+3,y+5,rx-13,ry-11,0x347389);
        for(int i=0;i<rx;i++){
            double a=R(628)/100.0,d=Math.Sqrt(R(100)/100.0);
            int n=3+R(8);
            Rect(x+(int)((rx-15)*d*Math.Cos(a))-n/2,y+4+(int)((ry-10)*d*Math.Sin(a)),n,1,R(3)==0?0xa8d9d6:0x4b90a0);
        }
        for(int i=0;i<12;i++){
            double a=i*Math.Tau/12+.2;
            int u=x+(int)((rx-2)*Math.Cos(a)),v=y+(int)((ry-2)*Math.Sin(a));
            Rect(u,v-1,1,4,Tone(Stone,-34));
        }
        // A low bowl keeps the view open where a fountain ends a road.
        if(ry<30){
            Rect(x-4,y-8,9,14,Ink);Rect(x-3,y-8,7,13,Tone(Stone,-6));Rect(x-3,y-8,2,13,Tone(Stone,26));
            Disc(x,y-9,15,5,Ink);Disc(x,y-10,14,4,Tone(Stone,30));Disc(x,y-10,11,3,0x347389);Rect(x-5,y-11,8,1,0xa8d9d6);
            Rect(x-1,y-20,2,10,0x9fd6da);Rect(x-1,y-20,1,8,0xe9fbf6);
        }else Statue(x,y+4,true);
        Stirs(Stir.Fountain,x,y,rx,ry);
        // Only the still part of each jet is painted here. The falling drops are drawn live on top of it.
        bool large=ry>30;
        foreach(int d in new[]{-1,1}){
            if(large){Disc(x+d*17,y-11,3,3,Ink);Disc(x+d*17,y-11,2,2,Brass);}
            for(int i=0;i<=90;i++){
                float t=i/90f;
                var (u,v)=Jet(rx,ry,d,t);
                if(!large){Rect(x+u,y+v,1,2,0x3f8296);continue;}
                if(t>.38f){if(JetGaps[i*JetGaps.Length/91]>1)Rect(x+u,y+v,1,2,0x3f8296);continue;}
                Rect(x+u,y+v,2,2,0x5fa6b0);Rect(x+u,y+v,2,1,0xc4eeea);Rect(x+u,y+v+2,1,1,0x3f8296);
            }
        }
    }
    /// <summary>Uneven gaps between the drops of one jet.</summary>
    internal static readonly int[] JetGaps={0,2,0,3,1,2,0,0,2,1,3,0,2};
    /// <summary>A point of a fountain's jet, seen from its middle. It rises a little and then falls on the water.</summary>
    internal static (int X,int Y) Jet(int rx,int ry,int side,float t)
    {
        bool large=ry>30;
        int from=large?19:0,to=18+25*(rx-30)/26,start=large?-12:-20;
        float rise=large?7:4,drop=(large?10:7)-start,b=(MathF.Sqrt(rise*(rise+drop))+rise)*2;
        return (side*(from+(int)((to-from)*t)),start+(int)MathF.Round(-b*t+(b+drop)*t*t));
    }
    void Bench(int x,int y,int w)
    {
        c.CastBlock(x,y,w,4,8,.32f);
        foreach(int d in new[]{3,w-7}){Rect(x+d,y-7,4,7,Ink);Rect(x+d,y-7,2,6,Stone);}
        Rect(x-1,y-11,w+2,6,Ink);Rect(x,y-10,w,3,Tone(Stone,30));Rect(x,y-10,w,1,Tone(Stone,58));Rect(x,y-7,w,1,Tone(Stone,-20));
    }
    void Stall(int x,int y,int w,int hue,bool broken)
    {
        c.CastBlock(x-3,y,w+6,20,24,.34f);
        Rect(x,y-52,w,34,0x2b2233);Rect(x,y-52,w,16,0x211a2b);
        for(int j=0;j<2;j++){
            int a=x+j*(w-5);
            Rect(a-1,y-65,7,65,Ink);Rect(a,y-65,2,64,Tone(Wood,46));Rect(a+2,y-65,3,64,Tone(Wood,2));
        }
        // Counter
        Rect(x-4,y-24,w+8,25,Ink);Rect(x-3,y-23,w+6,6,Tone(Wood,46));Rect(x-3,y-23,w+6,1,Tone(Wood,72));
        for(int i=x-3;i<x+w+3;i+=9){
            int n=Math.Min(8,x+w+3-i),face=Tone(Wood,R(3)*7-6);
            Rect(i,y-16,n,15,face);Rect(i,y-16,1,15,Tone(face,20));Rect(i,y-4,n,3,Tone(face,-20));
        }
        Rect(x-3,y-17,w+6,2,Tone(Wood,-36));
        // Awning
        for(int i=0;i<w+6;i+=11){
            if(broken && i>=22 && i<44)continue;
            int a=x-3+i,b=y-70+(broken?i/6:0),n=Math.Min(11,w+6-i),cloth=i%22==0?hue:0xcbb08c;
            Rect(a-1,b-1,n+2,26,Ink);
            Rect(a,b,n,8,Tone(cloth,26));Rect(a,b,n,1,Tone(cloth,54));Rect(a,b+8,n,12,cloth);Rect(a+n-2,b,2,20,Tone(cloth,-18));
            Disc(a+n/2,b+20,n/2,5,Ink);Disc(a+n/2,b+19,Math.Max(1,n/2-1),4,Tone(cloth,-20));
        }
        if(!broken)Stirs(Stir.Hem,x-3,y-57,w+6,12);
        if(broken){
            Line(x+5,y-45,x+w-14,y-17,Ink,6);Line(x+5,y-46,x+w-14,y-18,Tone(Wood,30),3);
            Rubble(x+w/2,y+6,4);
        }else for(int i=x+6;i<x+w-6;i+=13){
            int kind=R(3);
            Rect(i-1,y-29,12,8,Ink);Rect(i,y-26,10,4,Tone(Wood,20));Rect(i,y-26,10,1,Tone(Wood,52));
            for(int j=0;j<4;j++){
                int fruit=kind==0?0xc8553f:kind==1?0x8c9a48:0xd99a44;
                Rect(i+j*3-(j>1?1:0),y-29-j%2,3,3,Tone(fruit,-16));Rect(i+j*3-(j>1?1:0),y-29-j%2,2,2,Tone(fruit,20));
            }
        }
    }
    void House(int x,int y,int w,int h,int roof,int tint,int door=-1)
    {
        c.CastBlock(x,y,w,26,34,.38f);
        int plaster=dawn?0xb59a7c:0x8d7a72,split=y-h*9/20;
        Rect(x-1,y-h,w+2,h+1,Ink);
        Rect(x,y-h,w,h,plaster);
        for(int j=y-h;j<split;j+=3)for(int i=x;i<x+w;i+=5)Rect(i,j,5,3,Tone(plaster,Patch(i,j,26,5)));
        Wall(x,split,w,y-split,0x6d6470);
        void Beam(int a,int b,int u,int v,int s){Line(a,b,u,v,Tone(Wood,-50),s+2);Line(a,b,u,v,Tone(Wood,-8),s);Line(a-1,b-1,u-1,v-1,Tone(Wood,26));}
        Beam(x+3,y-h,x+3,split,4);Beam(x+w-4,y-h,x+w-4,split,4);
        Beam(x+7,split-3,x+22,y-h+4,3);Beam(x+w-8,split-3,x+w-23,y-h+4,3);
        Rect(x-1,split-3,w+2,6,Tone(Wood,-50));Rect(x-1,split-2,w+2,3,Wood);Rect(x-1,split-2,w+2,1,Tone(Wood,40));
        int n=Math.Max(1,(w-14)/36),gap=w/n;
        for(int k=0;k<n;k++)for(int floor=0;floor<2;floor++){
            int a=x+gap/2+k*gap,b=floor==0?split-6:y-9,tall=floor==0?Math.Min(20,h*11/20-10):h*9/20-14;
            if(floor==1 && k==door){
                Rect(a-10,y-29,20,29,Ink);Disc(a,y-29,9,5,Ink);
                for(int i=-8;i<8;i+=4){Rect(a+i,y-28,4,28,Tone(Wood,i<0?16:-6));Rect(a+i,y-28,1,28,Tone(Wood,-30));}
                Rect(a-8,y-22,14,2,Joint);Rect(a-8,y-10,14,2,Joint);Rect(a+4,y-15,2,2,Gold);
                Rect(a-12,y,24,3,Tone(Stone,30));Rect(a-12,y+3,24,2,Tone(Stone,-30));
                continue;
            }
            if(tall<8)continue;
            Rect(a-10,b-tall-1,20,tall+2,Ink);
            bool open=dawn || !dark && (a+floor*7)%5==0;
            if(open){
                Rect(a-8,b-tall+1,16,tall-2,Early(0xf6b563));Rect(a-8,b-tall+1,16,3,Early(0xd9803f));Rect(a-8,b-5,16,4,Early(0xffd08a));
                Rect(a-1,b-tall,2,tall,Joint);Rect(a-8,b-tall/2,16,1,Joint);
                Glow(a,b-tall/2,24,20,0xffa850,dawn?.35:.8,(u,v)=>u>=a-8 && u<a+8 && v>b-tall && v<b);
            }else{
                // Boarded shutters
                for(int i=-8;i<8;i+=4){Rect(a+i,b-tall+1,4,tall-2,Tone(Wood,i<0?0:-14));Rect(a+i,b-tall+1,1,tall-2,Tone(Wood,-34));}
                Line(a-10,b-4,a+9,b-tall+5,Ink,5);Line(a-10,b-5,a+9,b-tall+4,Tone(Wood,40),3);
            }
            Rect(a-12,b,24,3,Ink);Rect(a-11,b,22,2,Tone(Stone,26));
        }
        Shade(x,y-h,w,7,.4);
        Roof(x-7,y-h-roof,w+14,roof,Math.Min(w/3,roof),tint);
        Rect(x+w-29,y-h-roof+2,11,20,Ink);Rect(x+w-28,y-h-roof+3,4,18,Tone(Stone,20));Rect(x+w-24,y-h-roof+3,5,18,Tone(Stone,-20));
        Ledge(x+w-31,y-h-roof,14);
        Shade(x,y-5,w,5,.3);
    }
    void Shelf(int x,int y,int w,int rows,bool standing=false)
    {
        int h=rows*15+4;
        if(standing)c.CastBlock(x-4,y+h+3,w+8,10,26,.36f);
        Rect(x-5,y-5,w+10,h+9,Ink);
        Rect(x-4,y-4,w+8,4,Tone(Wood,34));Rect(x-4,y-4,w+8,1,Tone(Wood,64));
        Rect(x-4,y,3,h,Tone(Wood,24));Rect(x+w+1,y,3,h,Tone(Wood,-24));
        int[] spines={0x9a4748,0x4b7480,0x7d5486,0xaa6a3f,0x5f6a48,0x4d567f};
        for(int j=0;j<rows;j++){
            int b=y+j*15+12;
            Rect(x-1,b-12,w+2,12,0x1c1626);
            Rect(x-1,b,w+2,3,Wood);Rect(x-1,b,w+2,1,Tone(Wood,44));
            for(int i=x;i<x+w-4;){
                if(R(17)==0){i+=5+R(6);continue;}
                int n=3+R(3),t=6+R(5),hue=spines[(R(3)+i/18+j)%6];
                Rect(i,b-t,n,t,Tone(hue,-22));Rect(i,b-t,n-1,t,hue);Rect(i,b-t,1,t,Tone(hue,30));
                if(n>3)Rect(i+1,b-t+2,n-2,1,Gold);
                i+=n;
            }
            Shade(x-1,b-12,w+2,3,.42);
        }
        Rect(x-5,y+h,w+10,4,Tone(Wood,-26));Rect(x-5,y+h,w+10,1,Tone(Wood,20));
    }
    void Desk(int x,int y,int w)
    {
        c.CastBlock(x,y,w,8,12,.34f);
        Rect(x-1,y-22,w+2,23,Ink);Rect(x,y-21,w,9,Tone(Wood,36));Rect(x,y-21,w,1,Tone(Wood,66));
        Rect(x,y-12,w,12,Tone(Wood,-10));Rect(x+4,y-9,w-8,6,Tone(Wood,-26));Rect(x+4,y-3,w-8,1,Tone(Wood,14));
        Rect(x+6,y-20,14,6,0xe0cba0);Rect(x+13,y-20,1,6,0x8b7158);Rect(x+8,y-18,4,1,0x9a8468);Rect(x+15,y-17,4,1,0x9a8468);
        Rect(x+w-14,y-24,9,3,0x9a4748);Rect(x+w-13,y-27,8,3,0x4b7480);
        Candle(x+w/2+3,y-16);
    }
    void Candle(int x,int y)
    {
        Rect(x-3,y-1,7,2,Brass);Rect(x-1,y-8,3,7,0xe8d9b4);Rect(x,y-11,1,3,0xffd873);Rect(x,y-12,1,1,0xfff6c8);
        if(!dark)Stirs(Stir.Candle,x,y-8);
        Glow(x,y-8,34,24,0xffa850,.8);
    }
    void Rack(int x,int y,int w)
    {
        c.CastBlock(x,y,w,5,20,.32f);
        foreach(int d in new[]{0,w-4}){Rect(x+d-1,y-38,6,39,Ink);Rect(x+d,y-37,2,37,Tone(Wood,34));Rect(x+d+2,y-37,2,37,Tone(Wood,-10));}
        for(int i=x+9;i<x+w-6;i+=10){
            Line(i,y-3,i+3,y-50,Ink,4);Line(i,y-3,i+3,y-48,Brass,2);
            Rect(i+1,y-59,6,11,Ink);Rect(i+2,y-58,2,10,Tone(Silver,50));Rect(i+4,y-57,2,8,Slate);
        }
        foreach(int b in new[]{y-33,y-13}){Rect(x-2,b-1,w+4,6,Ink);Rect(x-1,b,w+2,2,Tone(Wood,46));Rect(x-1,b+2,w+2,2,Tone(Wood,-6));}
    }
    void Shield(int x,int y,int r,int hue)
    {
        Disc(x+3,y+4,r,r,Tone(Slate,-34));
        Disc(x,y,r,r,Ink);Disc(x,y,r-1,r-1,Tone(Brass,-24));Disc(x-1,y-1,r-2,r-2,Brass);
        Disc(x,y,r-4,r-4,hue);Disc(x-r/5,y-r/4,r*3/5,r/2,Tone(hue,18));
        Rect(x-1,y-r+4,3,2*r-7,Brass);Rect(x-r+4,y-1,2*r-7,3,Brass);
        Disc(x,y,r/4+1,r/4+1,Ink);Disc(x,y,r/4,r/4,Brass);Disc(x-1,y-1,Math.Max(1,r/8),Math.Max(1,r/8),0xffe6ad);
    }
    void Dummy(int x,int y)
    {
        c.CastBlock(x-3,y,6,3,22,.34f);
        Rect(x-3,y-44,6,44,Ink);Rect(x-2,y-44,2,43,Tone(Wood,30));Rect(x,y-44,2,43,Tone(Wood,-14));
        Rect(x-15,y-33,31,6,Ink);Rect(x-14,y-32,29,2,Tone(Wood,40));Rect(x-14,y-30,29,2,Tone(Wood,-8));
        Disc(x,y-25,9,11,Ink);Disc(x,y-25,8,10,0xa98a58);Disc(x-2,y-28,5,5,0xd2b478);Disc(x+4,y-20,3,4,0x7f6340);
        Rect(x-8,y-24,17,2,0x6b4636);Disc(x,y-42,6,6,Ink);Disc(x,y-42,5,5,0xb4966a);Disc(x-1,y-44,3,2,0xdabd85);
    }
    void Target(int x,int y)
    {
        c.CastBlock(x-12,y,24,4,18,.34f);
        Line(x-9,y-14,x-13,y,Ink,5);Line(x-9,y-14,x-13,y-1,Wood,3);Line(x+9,y-14,x+13,y,Ink,5);Line(x+9,y-14,x+13,y-1,Tone(Wood,-14),3);
        int[] rings={Ink,0xc8b18a,0xa8423f,0xd9c79e,0xa8423f,Gold};
        for(int i=0;i<6;i++)Disc(x,y-22,15-i*(i==0?0:1)-Math.Max(0,i-1)*2,15-i-Math.Max(0,i-1)*2,rings[i]);
        Line(x+4,y-25,x+13,y-33,0xe0d2b0);Rect(x+12,y-35,3,3,0x9a4748);
    }
    void Tent(int x,int y,int w,int h,int hue)
    {
        c.CastBlock(x-w/2,y,w,14,30,.36f);
        for(int j=0;j<h;j++){
            int r=3+(w/2-3)*j/h;
            Rect(x-r-1,y-h+j,2*r+3,1,Ink);
            for(int i=-r;i<=r;i++){
                int k=(i+r)*8/(2*r+1);
                int cloth=k%2==0?hue:0xc4ad8c;
                Rect(x+i,y-h+j,1,1,Tone(cloth,k<2?16:k<4?4:k<6?-12:-30));
            }
        }
        for(int j=0;j<h*3/5;j++){int r=j*11/(h*3/5);Rect(x-r,y-h*3/5+j,2*r+1,1,0x1d1828);}
        Rect(x-w/2-1,y-2,w+2,2,Tone(hue,-40));Rect(x,y-h-10,1,10,Tone(Wood,30));Rect(x+1,y-h-10,9,5,Gold);Rect(x+1,y-h-6,7,1,Brass);
    }
}
