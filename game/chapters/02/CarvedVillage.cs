using System;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;

// The hall of Old Hollow: Willowbrook, carved in wood by something that has only felt it through its roots.
internal sealed partial class RiverPaint
{
    /// <param name="still">The fight is over. The windows go dark, and nothing else changes.</param>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void CarvedVillage(bool still)
    {
        const int earth=0x3d342b,night=0x141a2c;
        // Trodden earth, with a worn track from the south door to the tree.
        const int span=R-L+1;
        Parallel.For(T,B+1,[MethodImpl(MethodImplOptions.AggressiveOptimization)](y)=>{
            Span<float> broad=stackalloc float[span],fine=stackalloc float[span],side=stackalloc float[span];
            Noise(broad,L,y,17);Noise(fine,L+90,y*2,6);Noise(side,L,y,9);
            float bend=Noise(3,y,40);
            for(int x=L;x<=R;x++){
                float n=broad[x-L]*.6f+fine[x-L]*.4f;
                float track=Math.Abs(x-240-9*bend)-20-7*side[x-L];
                int tone=n>.42f?9:n>.2f?4:n<-.4f?-15:n<-.15f?-7:0;
                Dot(x,y,Shade(earth,tone+(track<0?10:track<5?4:0)-(y<T+26?(T+26-y)/2:0)));
            }
        });
        // Shavings lie everywhere. Somebody has been carving for a long time.
        for(int i=0;i<230;i++){
            int x=L+6+Next(R-L-14),y=T+12+Next(B-T-16),c=new[]{0x7a5a40,0x94704c,0x5e4634}[Next(3)];
            Rect(x,y+1,3,1,0x211b1a);
            if(Next(3)==0){Rect(x,y-1,2,1,c);Rect(x+2,y,2,1,c);}else Rect(x,y,2+Next(3),1,c);
        }
        // Trees stand behind the houses with no gap between them.
        Rect(View.Left,View.Top,View.Width,T-View.Top+2,night);
        for(int row=0;row<3;row++)for(int x=View.Left-Next(8);x<View.Right;x+=(row==2?21:12)+Next(row==2?16:9)){
            int w=row==2?7+Next(5):3+Next(4),c=new[]{0x1c2438,0x18202f,0x231f28}[row],foot=T-8+row*4;
            var sways=new Upright(this,x,23);
            for(int y=View.Top;y<foot;y++){
                int sway=(int)(2*sways.At(y)),flare=Math.Max(0,(y-foot+9)/3);
                Rect(x+sway-flare,y,w+2*flare,1,c);Rect(x+sway-flare,y,1,1,Shade(c,13));Rect(x+sway+w+flare-1,y,1,1,Shade(c,-22));
                if(row==2 && (y+x)%7==0)Rect(x+sway+2,y,w-3,1,Shade(c,-20));
            }
        }
        for(int x=View.Left;x<View.Right;x++)for(int y=T-7,end=T+2+(int)(3*Noise(x,5,9));y<end;y++)Rect(x,y,1,1,Shade(earth,-52+(y-T)*2));
        // The side walls are the same wood, grown shut.
        foreach(int d in new[]{-1,1})for(int i=0;i<4;i++){
            int x=d<0?L-13-i*15:R+13+i*15,w=11+Next(4);
            var bends=new Upright(this,x,19);
            for(int y=T-12-i*3;y<View.Bottom;y++){
                int u=x+(int)(3*bends.At(y)),c=Shade(0x2c2226,-i*13);
                Rect(u-w/2-1,y,w+2,1,0x120e16);Rect(u-w/2,y,w,1,c);
                Rect(u-w/2,y,2,1,Shade(c,d>0?17:7));Rect(u+w/2-2,y,2,1,Shade(c,-24));
                if((y*3+i*7)%11<3)Rect(u-1+(y/11+i)%3*2-2,y,1,1,Shade(c,-26));
            }
        }
        // Every house faces the tree. Each has one thing that is wrong.
        House(66,T-3,30,20,0,still);House(414,T-3,30,20,1,still);
        House(18,T+15,46,30,2,still);House(120,T+9,38,25,3,still);House(360,T+9,38,25,4,still);House(462,T+15,46,30,5,still);
        // The well is only the outside of a well.
        Dusk(424,T+36,40,8,.3);Disc(440,T+33,14,6,0x171218);Disc(440,T+31,14,6,0x6f4a34);Disc(440,T+28,13,5,0x9a6a48);Disc(440,T+28,9,3,0x7d5439);Disc(440,T+28,4,1,0x5a3a2c);
        foreach(int x in new[]{428,450})Rect(x,T+10,3,18,0x7d5439);Rect(424,T+7,33,4,0x9a6a48);Rect(424,T+7,33,1,0xc08a5c);
        // A chair with five legs waits by the first house.
        Dusk(56,T+34,18,4,.3);foreach(int x in new[]{54,58,62,65,68})Rect(x,T+27,2,8+x%3,0x7d5439);Rect(53,T+24,18,4,0xa87850);Rect(53,T+24,18,1,0xd2a06c);Rect(53,T+8,2,16,0x8a5c42);Rect(53,T+8,10,3,0xa87850);
    }
    void House(int x,int foot,int w,int h,int odd,bool still)
    {
        const int plank=0x7b4f38;
        int left=x-w/2,top=foot-h,light=still?0x1b1620:0xe0b868,rim=still?0x2a2228:0x9a7444;
        Dusk(left-4,foot-1,w+16,7,.35);
        Rect(left-1,top-1,w+2,h+2,0x171118);
        for(int j=0;j<h;j++){
            int row=j/6,tone=(row*7+odd*5)%4*5-8+(j%6==0?14:j%6==5?-22:0);
            Rect(left,top+j,w,1,Shade(plank,tone));Rect(left+(row*17+odd*9)%Math.Max(8,w-6),top+j,1,1,Shade(plank,-34));
        }
        for(int j=0;j<h;j++){Rect(left,top+j,2,1,Shade(plank,24));Rect(left+w-3,top+j,3,1,Shade(plank,-26));}
        // Two windows and a door, like a face.
        int door=w/4,sill=odd==3?7:0,high=h*3/5;
        Rect(x-door/2-1,foot-high-1-sill,door+2,high+1,0x24181c);Rect(x-door/2,foot-high-sill,door,high,0x0b0810);
        foreach(int d in new[]{-1,1}){
            int wide=w/6,u=x+d*w/3-wide/2,v=top+h/4+(odd==1 && d>0?5:0);
            if(odd==4 && d<0){Rect(u-1,v-1,wide+2,wide+3,0x24181c);Rect(u,v,wide,wide+1,Shade(plank,10));continue;}
            Rect(u-1,v-1,wide+2,wide+3,0x24181c);Rect(u,v,wide,wide+1,light);Rect(u+wide/2,v,1,wide+1,rim);
            if(!still)Wash(u+wide/2,v+3,w/3,h/2,0xc8924a,.13);
        }
        // Shingles, cut from the same block.
        int tall=h*3/4;
        for(int j=0;j<=tall;j++){
            int half=(w/2+7)*(j+4)/(tall+4),y=top-tall+j,c=Shade(0x5c382c,(j/4*3+odd)%3*6-6+(j%4==0?18:j%4==3?-24:0));
            Rect(x-half-1,y,half*2+2,1,0x171118);Rect(x-half,y,half*2,1,c);
            for(int u=x-half+j/4%2*3;u<x+half;u+=7)Rect(u,y,1,1,Shade(c,-26));
            Rect(x-half,y,2,1,Shade(c,26));
        }
        Rect(x-w/2-8,top,w+16,2,0x171118);
        if(odd is 2 or 5){int u=odd==2?x+w/4:x-w/2-6,v=odd==2?top-tall-2:top+3;Rect(u-1,v-1,8,13,0x171118);Rect(u,v,6,11,0x6b4433);Rect(u,v,6,2,0xa87850);}
    }
}
