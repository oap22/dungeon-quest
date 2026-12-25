using Godot;
using System;
using System.Collections.Generic;

// Flat pixel brushes for the baked castle. Light falls from the upper left.
internal partial class Stonework
{
    static readonly int[] Relics={0xe0ac54,0x71ba89,0xe67244,0x4faedb,0xffd47a,0xbde5ee,0xca9ae6};
    readonly Canvas c;
    readonly Random dice;
    readonly bool dawn;
    const int Ink=0x171528, Joint=0x2a283c, Slate=0x545266, Silver=0xb0a398, Stone=0x7a707c,
        Brass=0xb07b49, Gold=0xf4c47a, Wood=0x74493a, Wine=0x8c2f48, Leaf=0x4c6b42;

    internal Stonework(Canvas canvas,int seed,bool restored)
    {
        c=canvas;dice=new(seed);dawn=restored;
    }

    int R(int n)=>dice.Next(n);
    static Color Hue(int v)=>Color.Color8((byte)(v>>16),(byte)(v>>8),(byte)v);
    // Lighter tones lean towards the sun and darker ones towards the night.
    static int Tone(int v,int d)
    {
        int Up(int shift,double k)=>Math.Clamp((v>>shift&255)+(int)(d*k),0,255)<<shift;
        if(d>0)return Up(16,1.05)|Up(8,.95)|Up(0,.8);
        double keep=Math.Max(.08,1+d/112.0);
        int Down(int shift,int night)=>(int)((v>>shift&255)*keep+night*(1-keep))<<shift;
        return Down(16,0x12)|Down(8,0x12)|Down(0,0x24);
    }
    // Broad flat patches, from 0 to 1, for wear and damp.
    static double Cloud(int x,int y,int size)
    {
        static double At(int a,int b)
        {
            uint h=(uint)(a*374761393+b*668265263);
            h=(h^h>>13)*1274126177;
            return (h^h>>16)%1000/999.0;
        }
        x+=9000;y+=9000;
        int u=x/size,v=y/size;
        double s=x%size/(double)size,t=y%size/(double)size;
        s=s*s*(3-2*s);t=t*t*(3-2*t);
        return (At(u,v)*(1-s)+At(u+1,v)*s)*(1-t)+(At(u,v+1)*(1-s)+At(u+1,v+1)*s)*t;
    }
    static int Patch(int x,int y,int size,int step)=>((int)(Cloud(x,y,size)*4.99)-2)*step;

    void Rect(int x,int y,int w,int h,int color)=>c.FillRect(new(x,y,w,h),Hue(color));
    /// <summary>Doorways: the only places where a hall is not solid.</summary>
    readonly List<Rect2I> cleared=new();
    void Clear(int x,int y,int w,int h){cleared.Add(new(x,y,w,h));c.FillRect(new(x,y,w,h),new Color(0,0,0,0));}
    void Tint(int x,int y,int w,int h,int color,double amount)
    {
        var hue=Hue(color);
        for(int j=y;j<y+h;j++)for(int i=x;i<x+w;i++)c.Tint(i,j,hue,(float)amount);
    }
    void Shade(int x,int y,int w,int h,double amount)=>Tint(x,y,w,h,0x12142b,amount);
    void Line(int x,int y,int u,int v,int color,int w=1)
    {
        int n=Math.Max(1,Math.Max(Math.Abs(u-x),Math.Abs(v-y)));
        for(int i=0;i<=n;i++)Rect(x+(u-x)*i/n-w/2,y+(v-y)*i/n-w/2,w,w,color);
    }
    void Disc(int x,int y,int w,int h,int color)
    {
        for(int i=-h;i<=h;i++){
            int r=(int)(w*Math.Sqrt(1-i*i/(double)(h*h)));
            Rect(x-r,y+i,r*2+1,1,color);
        }
    }
    void Glow(int x,int y,int rx,int ry,int color,double amount,Func<int,int,bool> spare=null)=>c.Glow(x,y,rx,ry,Hue(color),(float)amount,true,spare);

    /// <summary>Dressed stone with a lit top course and a dark foot.</summary>
    void Wall(int x,int y,int w,int h,int color,int course=9)
    {
        Rect(x,y,w,h,Tone(color,-34));
        for(int j=y,row=0;j<y+h;j+=course,row++){
            int band=j-y<h/5?8:j-y>h*3/4?-9:0,b=Math.Min(course,y+h-j);
            for(int i=x-(row%2)*8-R(5);i<x+w;){
                int span=16+R(13),a=Math.Max(i,x),n=Math.Min(i+span,x+w)-a;
                int face=Tone(color,band+Patch(i,j,46,4)+R(3)*3-3);
                if(R(19)==0)face=Tone(face,-10);
                if(n>1){
                    Rect(a,j,n-1,b-1,face);
                    Rect(a,j,n-1,1,Tone(face,17));Rect(a,j,1,b-1,Tone(face,9));
                    Rect(a+1,j+b-2,n-2,1,Tone(face,-12));
                    if(R(9)==0)Rect(a+n-3,j,2,2,Tone(color,-26));
                    if(n>12 && R(6)==0)Rect(a+3+R(n-9),j+2+R(Math.Max(1,b-5)),3+R(4),1,Tone(face,-9));
                }
                i+=span;
            }
        }
    }
    /// <summary>Large paving stones, worn into broad lighter and darker patches.</summary>
    void Slabs(int x,int y,int w,int h,int color,int course,bool polished=false)
    {
        Rect(x,y,w,h,Tone(color,polished?-16:-24));
        for(int j=y,row=0;j<y+h;j+=course,row++)for(int i=x-(row%2)*course-(polished?0:R(9));i<x+w;){
            int span=polished?course*2:course+8+R(course+8),a=Math.Max(i,x),n=Math.Min(i+span,x+w)-a;
            int b=Math.Min(course,y+h-j),face=Tone(color,Patch(i+span/2,j,58,5)+(polished?((i/span+row)&1)*7-3:R(3)*3-3));
            if(n>2){
                laid.Add((a,j,n-1,b-1));
                Rect(a,j,n-1,b-1,face);
                Rect(a,j,n-1,1,Tone(face,8));Rect(a,j+1,1,b-2,Tone(face,5));
                Rect(a+1,j+b-2,n-2,1,Tone(face,-7));
                if(!polished){
                    if(R(3)==0)Rect(a,j,2,2,Tone(color,-20));
                    if(R(4)==0)Rect(a+n-3,j+b-3,2,2,Tone(color,-20));
                }
                if(n>18 && R(polished?26:13)==0){
                    int u=a+5+R(n-14),v=j+1;
                    for(;v<j+b-2;v++){Rect(u,v,1,1,Tone(face,-19));Rect(u+1,v,1,1,Tone(face,8));u+=R(3)-1;}
                }
            }
            i+=span;
        }
    }
    void Cobbles(int x,int y,int w,int h,int color)
    {
        Rect(x,y,w,h,Tone(color,-20));
        for(int j=y,row=0;j<y+h;j+=7,row++)for(int i=x-(row%2)*5;i<x+w;){
            int span=8+R(5),a=Math.Max(x,i),n=Math.Min(i+span,x+w)-a-1,b=Math.Min(6,y+h-j);
            int face=Tone(color,Patch(i,j,40,5)+R(3)*3-3);
            if(n>3){
                Rect(a+1,j,n-2,b,face);Rect(a,j+1,n,b-2,face);
                Rect(a+1,j,n-3,1,Tone(face,11));Rect(a+1,j+b-1,n-2,1,Tone(face,-9));
            }
            i+=span;
        }
    }
    int Grass=>dawn?0x64853f:0x46603f;
    void Lawn(int x,int y,int w,int h)
    {
        for(int j=y;j<y+h;j+=2)for(int i=x;i<x+w;i+=4)
            Rect(i,j,Math.Min(4,x+w-i),Math.Min(2,y+h-j),Tone(Grass,Patch(i+j/3,j,44,4)));
        for(int i=0;i<w*h/75;i++)Tuft(x+3+R(Math.Max(1,w-6)),y+4+R(Math.Max(1,h-4)));
        for(int i=0;i<w*h/900;i++)Rect(x+R(w),y+R(h),2,1,new[]{0xf1d9a8,0xe7a24a,0xa58fd0}[R(3)]);
    }
    void Tuft(int x,int y,int tall=3)
    {
        Rect(x-3,y,7,1,Tone(Grass,-22));
        for(int i=-3;i<=3;i+=2)Rect(x+i,y-1-R(tall),1,2,Tone(Grass,i<0?26:14));
    }
    void Verge(int x,int y,int w,int tall=4)
    {
        for(int i=x;i<x+w;i+=3+R(4))if(R(5)>0)Tuft(i,y+R(3)-1,tall);
    }
    void Pool(int x,int y,int w,int h,int color=0x24556a)
    {
        for(int j=y;j<y+h;j++){
            int band=(j-y)*4/h;
            Rect(x,j,w,1,Tone(color,band*5-(j-y<5?16:4)));
        }
        for(int i=0;i<w*h/110;i++){
            int n=4+R(10),a=x+R(Math.Max(1,w-n)),b=y+3+R(Math.Max(1,h-4));
            Rect(a,b,n,1,Tone(color,R(4)==0?52:22));
        }
        if(w*h>900)Stirs(Stir.Pool,x,y,w,h);
    }
    void Ledge(int x,int y,int w,int body=Stone)
    {
        Rect(x-1,y-1,w+2,8,Tone(body,-72));Rect(x,y,w,5,body);
        Rect(x,y,w,1,Tone(body,48));Rect(x,y+1,w,1,Tone(body,18));Rect(x,y+4,w,1,Tone(body,-26));
        for(int i=x+R(16);i<x+w;i+=17+R(24))Rect(i,y,1,4,Tone(body,-30));
    }
    /// <summary>A round column with its capital, base and shadow.</summary>
    /// <param name="foot">Row where the base meets the ground.</param>
    void Column(int x,int foot,int h,int r=10,int color=Stone,bool cast=true)
    {
        if(cast)c.CastBlock(x-r-1,foot,2*r+2,r,Math.Min(46,h/2+6),.3f);
        Rect(x-r,foot-h,2*r,h,Tone(color,-72));
        int[] tones={-34,-6,20,38,24,4,-14,-28,-40,-46};
        for(int i=1-r;i<r-1;i++)
            Rect(x+i,foot-h,1,h,Tone(color,tones[(i+r)*10/(2*r)]-(r>8 && (i+r)%5==0?9:0)));
        for(int j=foot-h+24;j<foot-14;j+=23){
            Rect(x-r+1,j,2*r-2,1,Tone(color,-52));Rect(x-r+3,j+1,r-2,1,Tone(color,46));
        }
        Shade(x-r+1,foot-h+6,2*r-2,4,.3);
        Ledge(x-r-2,foot-h,2*r+4,Tone(color,6));
        Rect(x-r-1,foot-10,2*r+2,4,Tone(color,-14));Rect(x-r,foot-10,r,1,Tone(color,30));
        Ledge(x-r-3,foot-6,2*r+6,Tone(color,-4));
    }
    /// <summary>A pointed window set deep into the wall.</summary>
    void Lancet(int x,int bottom,int h,int r,int glass)
    {
        int Rise(int i,int k)=>h+k-(int)(1.35*(r+k)*Math.Pow(Math.Abs(i)/(double)(r+k),1.9));
        for(int i=-r-3;i<=r+3;i++){
            int rise=Rise(i,3);
            Rect(x+i,bottom-rise,1,rise,Tone(Stone,i<-r?26:i>r?-22:4));
            Rect(x+i,bottom-rise,1,2,Tone(Stone,i<2?52:14));
        }
        for(int i=-r;i<=r;i++){
            int rise=Rise(i,0);
            Rect(x+i,bottom-rise,1,rise,Ink);
            if(i==r){Rect(x+i,bottom-rise+5,1,rise-5,Tone(Stone,20));continue;}
            if(i<2-r)continue;
            for(int j=4;j<rise;j++){
                int y=bottom-rise+j;
                double depth=(bottom-y)/(double)h;
                int band=depth>.72?0:depth>.4?1:2,tone=band==0?-26:band==1?-8:12;
                // Small diamond panes, some of them a little brighter
                int u=y+i+900,v=y-i+900;
                tone=u%9==0 || v%9==0?tone-34:(u/9*5+v/9*3)%7==0?tone+22:tone;
                Rect(x+i,y,1,1,dawn?Kindle(glass==Lamplight,band,u%9==0 || v%9==0?-1:(u/9*5+v/9*3)%7==0?1:0):Tone(glass,tone));
            }
        }
        if(r>8){
            Rect(x-1,bottom-h+4,3,h-4,Ink);Rect(x-1,bottom-h+5,1,h-5,Tone(Stone,24));
            int m=Math.Max(3,r/4);
            Disc(x,bottom-h+r+1,m+1,m+1,Ink);Disc(x,bottom-h+r+1,m,m,h>50?0xb84654:Tone(glass,-18));
            Disc(x-1,bottom-h+r,m/2,m/2,h>50?0xe88a78:Tone(glass,30));
        }
        Ledge(x-r-5,bottom,2*r+10,Tone(Stone,8));
        if(dawn || !dark && glass==Lamplight){
            // The light lies on the stone around the opening. The panes keep their own tones.
            Glow(x+2,bottom-h/3,r+16,h*2/3,glass,.5,(a,b)=>a>x-r+1 && a<x+r && b<bottom && b>=bottom-Rise(a-x,0));
        }
    }
    static readonly int[] Kindled={0xe59a55,0xf8b96c,0xffd592,0xd98645,0xf0a458,0xfcc27c};
    /// <summary>A lit pane: orange at the top, lighter low down, as in the houses of the other towns.</summary>
    /// <param name="deep">One of the few windows with a lower fire.</param>
    /// <param name="step">-1 for the lead between two panes, 1 for a brighter pane.</param>
    int Kindle(bool deep,int band,int step)
    {
        int v=Kindled[(deep?3:0)+band];
        return Early(step<0?Tone(v,-26):step>0?Blend(v,0xffe4b0,.4):v);
    }
    static int Blend(int a,int b,double t)
    {
        int Part(int shift)=>(int)((a>>shift&255)*(1-t)+(b>>shift&255)*t)<<shift;
        return Part(16)|Part(8)|Part(0);
    }
    /// <summary>The colour that becomes this one when the morning has warmed it. Halls get no morning of their own.</summary>
    int Early(int v)=>!street || !dawn?v:(int)((v>>16)/1.24)<<16|(int)((v>>8&255)/1.16)<<8|v&255;
    /// <summary>This picture is a district, and Sunrise will pass over it.</summary>
    bool street;
    /// <summary>Nobody lights the candles and lamps of the city.</summary>
    bool dark;
    int Lamplight=>dark?0x3d4a63:0xe59f56;
    int Glass=>dawn?0xffcf7e:0x4a6d8c;

    void Wheel(int x,int y,int r,int n,int color)
    {
        Disc(x+2,y+3,r+4,r+4,Tone(Stone,-66));
        Disc(x,y,r+4,r+4,Ink);Disc(x,y,r+3,r+3,Tone(Stone,-16));Disc(x-1,y-1,r+2,r+2,Tone(Stone,34));
        Disc(x,y,r+1,r+1,Ink);
        for(int j=1-r;j<r;j++)for(int i=1-r;i<r;i++){
            double d=Math.Sqrt(i*i+j*j);
            if(d>r-1)continue;
            double turn=((Math.Atan2(j,i)/Math.Tau+1)*n)%1;
            bool lead=d*Math.Min(turn,1-turn)*Math.Tau/n<.8 || Math.Abs(d-r*.62)<.7;
            int tone=(i+j<-r*.35?26:i+j>r*.55?-22:0)+(d>r*.62?(int)(turn*2)*14-22:8);
            Rect(x+i,y+j,1,1,lead?Joint:Tone(color,tone));
        }
        for(int j=0;j<n;j++){
            double t=(j+.5)*Math.Tau/n;
            if(r>11)Disc(x+(int)Math.Round(r*.8*Math.Cos(t)),y+(int)Math.Round(r*.8*Math.Sin(t)),1,1,Gold);
        }
        int hub=Math.Max(2,r/5);
        Disc(x,y,hub+1,hub+1,Ink);Disc(x,y,hub,hub,Brass);Disc(x-1,y-1,hub-1,hub-1,Gold);
    }
    void Ivy(int x,int y,int n,bool roses=false)
    {
        for(int i=0;i<n;i++){
            int u=x+R(28)-14,v=y+R(12)-6;
            Disc(u+1,v+1,7,5,0x1b2a33);Disc(u,v-1,6,4,Tone(Leaf,-24));
            for(int j=0;j<9;j++){
                int a=R(11)-6,b=R(7)-5;
                Rect(u+a,v+b,2+R(2),2,Tone(Leaf,a+b*2<-7?(dawn?52:34):a+b*2<0?10:-10));
            }
            if(roses && R(3)==0){Disc(u,v,2,2,0xa44055);Rect(u-1,v-1,2,1,0xffaba0);}
        }
    }
    void Banner(int x,int y,int h,int hue,int half=10)
    {
        Shade(x-half+4,y+6,half*2+1,h-2,.34);
        Rect(x-half-4,y,half*2+9,3,Tone(Brass,-40));Rect(x-half-4,y,half*2+9,1,Gold);
        for(int i=-half;i<=half;i++){
            int len=h-Math.Abs(i)*8/half,fold=((i+half)*5/(2*half+1)) switch{0=>10,1=>-14,2=>16,3=>-8,_=>-24};
            Rect(x+i,y+3,1,len,Tone(hue,-46));
            Rect(x+i,y+3,1,len-2,Math.Abs(i)==half-1?Tone(Brass,fold):Tone(hue,fold));
            Rect(x+i,y+3,1,3,Tone(hue,-34));
        }
        int s=Math.Min(6,half-3);
        Stirs(Stir.Cloth,x-half,y+3,2*half+1,h);
        for(int i=-s;i<=s;i++)Rect(x-s+Math.Abs(i),y+17+i,2*(s-Math.Abs(i))+1,1,i<0?Gold:Brass);
        Rect(x-1,y+15,3,5,hue);
    }
    void Roof(int x,int y,int w,int h,int inset,int tint)
    {
        for(int i=0;i<h;i+=7){
            int d=inset*(h-i)/h,b=Math.Min(7,h-i);
            Rect(x+d-2,y+i-1,w-2*d+4,b+2,Tone(tint,-46));
            for(int j=x+d-(i/7%2)*6;j<x+w-d;){
                int span=10+R(6),a=Math.Max(j,x+d),n=Math.Min(x+w-d,j+span)-a;
                int face=Tone(tint,Patch(j,y+i,34,6)+R(3)*4-4+(i<h/4?9:i>h*3/4?-6:0));
                if(n>1){
                    Rect(a,y+i,n-1,b-1,face);Rect(a,y+i,n-1,1,Tone(face,-14));
                    if(n>4)Rect(a+1,y+i+2,n-4,b-4,Tone(face,13));
                    Rect(a,y+i+b-2,n-1,1,Tone(face,-10));
                }
                j+=span;
            }
        }
        for(int j=0;j<=h;j++){
            int d=inset*(h-j)/h;
            Rect(x+d-2,y+j,4,1,Tone(tint,44));Rect(x+d+2,y+j,1,1,Tone(tint,-34));
            Rect(x+w-d-2,y+j,4,1,Tone(tint,-22));Rect(x+w-d+1,y+j,1,1,Tone(tint,-50));
        }
        Rect(x+inset-3,y-4,w-2*inset+6,6,Tone(tint,-48));Rect(x+inset-2,y-3,w-2*inset+4,3,Tone(tint,20));
        Rect(x+inset-2,y-3,w-2*inset+4,1,Tone(tint,58));
        Rect(x-3,y+h,w+6,5,Tone(Wood,-34));Rect(x-3,y+h,w+6,1,Tone(Wood,46));Rect(x-3,y+h+2,w+6,1,Wood);
    }
}
