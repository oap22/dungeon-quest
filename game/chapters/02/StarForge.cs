using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using V=System.Numerics.Vector2;

// The bottom of the mine. The floor has ended, and the sky is below it.
internal sealed partial class RiverPaint
{
    /// <param name="still">The fight is over. The sky has more light in it.</param>
    void StarForge(bool still)
    {
        Night(still);
        const int slate=0x2a3950;
        // Uneven flagstones. Each one keeps its own tone, and the joints are dark.
        const int cell=30;
        (V At,int Tone) Stone(int a,int b)
        {
            int h=(a*7349+b*9151+a*b*31&0x7fffffff)%997;
            return (new((a+.5f+(b&1)*.5f)*cell+h%15-7,(b+.5f)*cell*.62f+h/15%9-4),h%19-9);
        }
        const int a0=-8,b0=-4,across=40,down=40;
        var stones=new (V At,int Tone)[across*down];
        for(int b=0;b<down;b++)for(int a=0;a<across;a++)stones[b*across+a]=Stone(a+a0,b+b0);
        const int wide=View.Width;
        Parallel.For(T-6,View.Bottom,[MethodImpl(MethodImplOptions.AggressiveOptimization)](y)=>{
            Span<float> broad=stackalloc float[wide],fine=stackalloc float[wide];
            Noise(broad,View.Left,y,11);Noise(fine,View.Left+60,y*2,5);
            float path=34+8*Noise(3,y,30);
            // The twelve stones around a cell, and how far below them this row is.
            Span<(float X,float Down,int Tone)> close=stackalloc (float,float,int)[12];
            int b=(int)MathF.Floor(y/(cell*.62f)),known=int.MinValue;
            for(int x=View.Left;x<View.Right;x++){
            float edge=HeartRing.Edge(new V(x,y));
            if(edge<0)continue;
            int a=(int)MathF.Floor(x/(float)cell);
            if(a!=known){
                known=a;
                int n0=0;
                for(int j=-1;j<=1;j++)for(int i=-2;i<=1;i++){
                    ref readonly var s=ref stones[(b+j-b0)*across+a+i-a0];
                    float down=y-s.At.Y;down*=1.5f;
                    close[n0++]=(s.At.X,down*down,s.Tone);
                }
            }
            float near=1e18f,next=1e18f;int found=0;
            for(int i=0;i<close.Length;i++){
                float aside=x-close[i].X,far=aside*aside+close[i].Down;
                if(far<near){next=near;near=far;found=i;}else if(far<next)next=far;
            }
            float joint=MathF.Sqrt(next)-MathF.Sqrt(near);
            int tone=close[found].Tone;
            float n=broad[x-View.Left]*.6f+fine[x-View.Left]*.4f;
            int c=tone+(n>.4f?6:n<-.4f?-6:0);
            // The upper left side of a stone catches light. The lower right side falls away.
            if(joint<1.3f)c=-34;
            else if(joint<3.2f)c+=(x-close[found].X)*.5f+(y-stones[(b+found/4-1-b0)*across+a+found%4-2-a0].At.Y)<0?15:-13;
            // Worn paths are smoother and paler.
            if(joint>=1.3f && Math.Abs(x-240)<path && y>110)c+=5;
            // The broken lip.
            bool south=y>240;
            if(edge<1.2f)c=south?26:46;else if(edge<3)c+=south?10:18;else if(edge<7)c-=9;
            Dot(x,y,Shade(edge<1.2f && !south?0x5a4a48:slate,c));
        }});
        // Old cracks run in from the edge, and there is sky in them.
        foreach(var (x0,y0,dx,dy,n) in new[]{(168,72,-1f,.7f,46),(318,70,1f,.6f,52),(250,104,.3f,1f,40),(-10,190,1f,-.2f,38),(492,160,-1f,.35f,44),(60,278,.6f,-1f,30),(420,276,-.5f,-1f,34)}){
            float x=x0,y=y0;
            for(int i=0;i<n;i++){
                int w=Math.Max(1,(n-i)/14);
                Rect((int)x-1,(int)y-1,w+2,1,Shade(slate,-26));Rect((int)x,(int)y,w,1,i%9==4?0x7f8fd0:0x0a0a1c);Rect((int)x,(int)y+1,w,1,Shade(slate,14));
                x+=dx+(Next(5)-2)*.5f;y+=dy*.8f+(Next(5)-2)*.35f;
            }
        }
        Underside(slate);
        foreach(var p in HeartRing.Anvils){
            int x=(int)p.X,y=(int)p.Y-HeartRing.ForgeBack;
            // A low forge stands behind each anvil. The coals are drawn live.
            Slant(x-17,y-8,34,7,9);
            for(int j=0;j<17;j++){int w=17-Math.Max(0,j-11);Rect(x-w-1,y-27+j,w*2+2,1,0x0d0e18);Rect(x-w,y-27+j,w*2,1,Shade(0x3c4256,j<2?34:(j/5+x)%2*7-j));}
            for(int j=2;j<17;j+=5)for(int i=-15+j%2*5;i<15;i+=9)Rect(x+i,y-27+j,1,4,0x252a3a);
            Rect(x-17,y-22,34,1,0x252a3a);Rect(x-17,y-17,34,1,0x252a3a);
            Disc(x,y-27,15,5,0x0d0e18);Disc(x,y-27,14,4,0x1b1622);
            ColdAnvil(x,(int)p.Y+10);
        }
    }
    // Old iron with a pale face, bolted to a block of stone.
    void ColdAnvil(int x,int y)
    {
        Slant(x-13,y,26,7,12);
        for(int j=0;j<9;j++){int w=11+j/4;Rect(x-w-1,y-9+j,w*2+2,2,0x0d0e18);Rect(x-w,y-9+j,w*2,1,Shade(0x56607a,j==0?26:j<4?4:-14));}
        for(int j=0;j<7;j++){int w=j<2?8:j<5?6:9;Rect(x-w-1,y-16+j,w*2+2,1,0x0d0e18);Rect(x-w,y-16+j,w*2,1,Shade(0x6a748c,-j*4));Rect(x-w,y-16+j,2,1,0xa4b0c4);}
        for(int j=0;j<7;j++){
            // The horn points left and the heel is square.
            int left=x-14-Math.Max(0,7-j*2),right=x+14;
            Rect(left-1,y-23+j,right-left+2,1,0x0d0e18);Rect(left,y-23+j,right-left,1,Shade(0x7c88a0,j==0?62:j<3?18:-j*5));
        }
        Rect(x-21,y-24,36,1,0x0d0e18);Rect(x+8,y-23,3,1,0x20242f);Rect(x-6,y-23,9,1,0xe8f2fa);
        foreach(int a in new[]{x-9,x+7})Rect(a,y-5,2,2,0x9aa6ba);
    }
    // The body of the mine has turned into night: thin clouds, old ribs, and red threads that once were flesh.
    void Night(bool still)
    {
        var clouds=new[]{0x05050f,0x080818,0x0d0c24,0x141033,0x1e1744,0x2b2158};
        const int wide=View.Width;
        Weave Cloud(int x,int y,float size)=>new(this,wide,View.Left+x,1,size,View.Top+y,View.Bottom+y);
        Weave w70=Cloud(300,300,70),w31=Cloud(90,500,31),w13=Cloud(0,40,13),w46=Cloud(700,100,46),w17=Cloud(20,900,17);
        Parallel.For(View.Top,View.Bottom,[MethodImpl(MethodImplOptions.AggressiveOptimization)](y)=>{
            Span<float> n70=stackalloc float[wide],n31=stackalloc float[wide],n13=stackalloc float[wide],n46=stackalloc float[wide],n17=stackalloc float[wide];
            w70.Row(n70,y+300);w31.Row(n31,y+500);w13.Row(n13,y+40);w46.Row(n46,y+100);w17.Row(n17,y+900);
            for(int x=View.Left;x<View.Right;x++){
            int k=x-View.Left;
            float a=n70[k]*.55f+n31[k]*.3f+n13[k]*.15f;
            float red=n46[k]*.7f+n17[k]*.3f;
            // An ordered pattern keeps the clouds in clean steps.
            float grain=((x&1)*2+(y&1)*3&3)*.045f;
            int level=(int)Math.Clamp(MathF.Floor((a+grain+.35f)*5),0,5);
            int c=clouds[level];
            if(red+grain>.28f)c=Shade(c,0)+(red+grain>.5f?0x180408:0x0c0204);
            if(still)c=Shade(c,7);
            Rect(x,y,1,1,c);
            }
        });
        // Ribs stand around the heart, so large that they look like cliffs.
        foreach(int d in new[]{-1,1})for(int i=3;i>=0;i--){
            for(int k=0;k<150;k++){
                float t=k/149f,x=240+d*(64+i*62+34*MathF.Sin(t*2.6f)),y=T+62-t*150+i*8,w=7-t*3.5f+i*.6f;
                int c=new[]{0x4a4668,0x35324f,0x25233b,0x1a192c}[i];
                Rect((int)(x-w),(int)y,(int)(w*2)+1,2,Shade(c,-20));
                Rect((int)(x-w)+1,(int)y,(int)w,1,Shade(c,d<0?-4:10));
                if(d>0)Rect((int)(x-w)+1,(int)y,1,1,Shade(c,36));else Rect((int)(x+w)-1,(int)y,1,1,Shade(c,36));
                if(k%13==0)Rect((int)(x-w)+2,(int)y,(int)w,1,Shade(c,-24));
            }
        }
    }
    // The near side of the floor hangs over nothing.
    void Underside(int slate)
    {
        for(int x=View.Left;x<View.Right;x++){
            int y=View.Bottom;
            while(y>B-30 && HeartRing.Edge(new(x,y-1))<0)y--;
            if(y<=B-30 || y>=View.Bottom)continue;
            int deep=13+(int)(9*Noise(x,9,14)+6*Noise(x,40,5));
            for(int j=0;j<deep && y+j<View.Bottom;j++){
                int c=-34-j*3+(int)(8*Noise(x*2,y+j,6));
                if((j+(x/11)*3)%7==0)c-=10;
                Rect(x,y+j,1,1,Shade(slate,c));
            }
        }
    }
}
