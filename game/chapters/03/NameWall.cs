using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

// Azhar's Rest. Every stone has a name in it, except where the sand has worn it smooth.
internal sealed partial class RiverPaint
{
    // One short word in a script that nobody reads any more.
    void Word(int x,int y,int length,int c,int seed)
    {
        for(int i=0;i<length;i+=4){
            int k=(seed*31+i*17)&7;
            if(k==7)continue;
            Rect(x+i,y,k%3==0?3:1,1,c);if(k is 1 or 4)Rect(x+i+2,y,1,3,c);if(k is 0 or 5)Rect(x+i,y+2,3,1,c);if(k is 2 or 6)Rect(x+i,y,1,3,c);if(k==3)Rect(x+i+1,y+1,1,2,c);
        }
    }
    internal void NameWall()
    {
        const int slab=0x7e5b34,wall=0x5f4329,foot=TombDoors.WallFoot;
        // Large floor slabs. Rows of names are cut into them, and feet have worn a path from door to door.
        var marks=new float[160];
        for(int y=foot,row=0;y<B+5;row++){
            int h=18+row%3*3;
            for(int x=L-1-(row*37)%50;x<=R;){
                int w=38+(x*7+row*53&31),a=Math.Max(L-1,x),q=Math.Min(x+w,R+1)-a;
                x+=w;
                if(q<3)continue;
                int tone=(row*29+x*13&15)-8;
                for(int j=0;j<h&&y+j<B+5;j++){
                    var broad=marks.AsSpan(0,q);var fine=marks.AsSpan(q,q);
                    Noise(broad,a,y+j,13);Noise(fine,a+40,(y+j)*2,5);
                    for(int i=0;i<q;i++){
                    float n=broad[i]*.6f+fine[i]*.4f;
                    int c=tone+(n>.38f?6:n<-.4f?-7:0);
                    if(j==h-1||i==q-1)c=-34;else if(j==0||i==0)c+=11;else if(j==h-2)c-=9;
                    Dot(a+i,y+j,Shade(slab,c));
                }}
                // Names stay along the edges. The middle has gone smooth.
                bool worn=Math.Abs(a+q/2-240)<70 || Next(5)==0;
                if(!worn && q>30)for(int k=0;k<2;k++){int u=a+5+Next(5),v=y+4+k*6;Word(u,v+1,q-14-Next(8),Shade(slab,tone+16),x+k);Word(u,v,q-14-Next(8),Shade(slab,tone-30),x+k);}
            }
            y+=h;
        }
        // The back wall is higher than any hand could reach.
        Parallel.For(View.Top,foot,[MethodImpl(MethodImplOptions.AggressiveOptimization)] (y)=>{
            Span<float> stain=stackalloc float[View.Width];
            Noise(stain,View.Left,y,17);
            for(int x=View.Left;x<View.Right;x++){
            int row=(y-View.Top)/13,shift=row%2*19,k=(x-View.Left+shift)%38,j=(y-View.Top)%13;
            int c=((x-View.Left+shift)/38*23+row*11)%9-4;
            if(j==0||k==0)c-=15;else if(j==1)c+=8;
            float n=stain[x-View.Left];
            Dot(x,y,Shade(wall,c+(n>.35f?6:n<-.35f?-8:0)-Math.Max(0,(y-foot+16))));
        }});
        for(int i=0;i<34;i++){int x=View.Left+Next(View.Width-30),y=View.Top+3+Next(6)*13+Next(5);if(y<foot-12)Word(x,y,16+Next(16),Shade(wall,-26),i);}
        for(int i=0;i<TombDoors.Stones;i++){
            var p=TombDoors.Stone(i);
            NameStone((int)p.X,(int)p.Y,i,0xb98d55);
        }
        foreach(int d in new[]{-1,1})SideWall(d,wall,slab);
        for(int i=0;i<6;i++){var f=TombDoors.Frame(i);TallDoor((int)f.X,(int)f.Y,15,84);}
        TallDoor(240,foot,34,91);
        // Sand has drifted into the corners, thin at its edges.
        Parallel.For(foot,B+4+1,[MethodImpl(MethodImplOptions.AggressiveOptimization)] (y)=>{
            Span<float> wide=stackalloc float[R-L+2],small=stackalloc float[R-L+2],ripple=stackalloc float[R-L+2];
            Noise(wide,L-1,y*2,31);Noise(small,L+89,y*3,11);Noise(ripple,L-1,y,23);
            for(int x=L-1;x<=R;x++){
            float side=Math.Min(x-L,R-x),end=Math.Min((y-foot)*1.6f,(B+4-y)*1.6f),n=wide[x-L+1]*22+small[x-L+1]*9;
            float deep=54-MathF.Sqrt(side*side+end*end)*.86f+n;
            if(deep<=0||deep<13&&((x&1)*2+(y&1)*3&3)*3.2f>deep)continue;
            float wave=MathF.Sin(y*.62f+ripple[x-L+1]*4+x*.05f);
            Dot(x,y,Shade(0xa67e4a,(wave>.6f?13:wave<-.6f?-11:0)+(deep<13?-7:0)));
        }});
        for(int x=L-1;x<=R;x++)for(int y=foot;y<foot+13+(int)(4*Noise(x,3,13));y++)Dim(x,y,y<foot+5?.5:.27);
        // Bowls of fire stand between the doors.
        foreach(int x in new[]{66,190,290,414}){
            Dusk(x-9,foot+11,22,5,.4);
            Rect(x-2,foot-3,5,14,0x20140f);Rect(x-1,foot-3,3,13,0x8a5a30);Rect(x-1,foot-3,1,13,0xc89048);
            for(int j=0;j<6;j++){int w=10-j;Rect(x-w-1,foot-9+j,w*2+3,1,0x20140f);Rect(x-w,foot-9+j,w*2+1,1,Shade(0xa8703a,28-j*12));}
            Rect(x-6,foot+10,13,2,0x20140f);Rect(x-5,foot+9,11,2,0x7a4c28);
        }
    }
    void NameStone(int x,int y,int seed,int c)
    {
        Rect(x-14,y-8,28,17,0x2a1a12);
        for(int j=0;j<15;j++)for(int i=0;i<26;i++){
            float n=Noise(x+i+seed*9,y+j,7);
            int t=j==0||i==0?26:j==14||i==25?-24:n>.3f?6:n<-.35f?-7:0;
            Rect(x-13+i,y-7+j,1,1,Shade(c,t-8));
        }
        for(int k=0;k<3;k++){Word(x-10,y-3+k*4,19-(seed*7+k*5)%6,Shade(c,34),seed*5+k);Word(x-10,y-4+k*4,19-(seed*7+k*5)%6,0x3c2417,seed*5+k);}
    }
    // Too tall and too thin. The frame leans in to the top.
    void TallDoor(int x,int foot,int half,int high)
    {
        for(int j=0;j<high;j++){
            int y=foot-1-j,w=half-j*half/(high*4),post=7;
            Rect(x-w-post-1,y,(w+post)*2+3,1,0x24150e);
            Rect(x-w-post,y,post,1,Shade(0xc08a40,(j/9%2==0?6:-8)+12));Rect(x-w-post,y,1,1,0xf4d488);Rect(x-w-2,y,2,1,0x7a4a22);
            Rect(x+w+1,y,post,1,Shade(0xb07c38,j/9%2==0?4:-10));Rect(x+w+1,y,1,1,0xe8c070);Rect(x+w+post-1,y,2,1,0x6a3e1e);
            if(j%9==0){Rect(x-w-post,y,post,1,0x6a3e1e);Rect(x+w+1,y,post,1,0x6a3e1e);}
            Rect(x-w,y,w*2+1,1,j<3?0x140d10:0x08060c);
        }
        int top=foot-high,wide=half-half/4+10;
        Rect(x-wide-2,top-7,wide*2+5,8,0x24150e);Rect(x-wide-1,top-6,wide*2+3,6,0xc08a40);Rect(x-wide-1,top-6,wide*2+3,1,0xf8dc94);Rect(x-wide-1,top-1,wide*2+3,1,0x7a4a22);
        for(int i=-wide+3;i<wide-2;i+=6){Rect(x+i,top-4,3,2,0x2f7f96);Rect(x+i,top-4,3,1,0x68c0cc);}
        // The sill has been worn down by something that dragged its feet.
        Rect(x-half-7,foot-1,half*2+15,3,0x24150e);Rect(x-half-6,foot-1,half*2+13,2,0x9a6e38);Rect(x-half/2,foot-1,half,1,0xd0a058);
    }
    void SideWall(int d,int wall,int slab)
    {
        int foot=(int)TombDoors.Frame(4).Y;
        for(int y=TombDoors.WallFoot-8;y<View.Bottom;y++)for(int k=0;k<68;k++){
            int x=d<0?L-1-k:R+1+k,row=(y+90)/14,c=((k+row%2*11)/22*31+row*13)%9-4;
            if((y+90)%14==0||(k+row%2*11)%22==0)c-=15;
            Rect(x,y,1,1,Shade(wall,c+(d>0?6:-8)-k/4-(k<3?12:0)));
        }
        // A step of the floor runs back to each side door.
        for(int y=foot;y<foot+30;y++)for(int k=0;k<62;k++){
            int x=d<0?L-1-k:R+1+k,c=(k%29==0||(y-foot)%15==0)?-32:(k%29==1||(y-foot)%15==1)?8:-4;
            Rect(x,y,1,1,y>foot+25?Shade(slab,-46-(y-foot-25)*4):Shade(slab,c-(y<foot+6?22:0)));
        }
    }
}
