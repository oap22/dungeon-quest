using Godot;
using System;

// Small opaque pixel brushes for the baked landscape and hall layers.
internal partial class Stonework
{
    readonly int width,height;
    readonly byte[] pixels;
    readonly Random dice;
    readonly bool dawn;
    const int Ink=0x151422, Joint=0x242333, Slate=0x484557, Silver=0xa89a90,
        Brass=0xb07b49, Gold=0xf4c47a, Wood=0x644036, Wine=0x842e46;

    internal Stonework(int w,int h,int seed,bool restored)
    {
        width=w;height=h;pixels=new byte[w*h*4];dice=new(seed);dawn=restored;
    }

    internal Image Bake()=>Image.CreateFromData(width,height,false,Image.Format.Rgba8,pixels);
    int R(int n)=>dice.Next(n);
    void Rect(int x,int y,int w,int h,int c)
    {
        for(int j=Math.Max(y,0);j<Math.Min(height,y+h);j++){
            int a=(j*width+Math.Max(0,x))*4;
            for(int i=Math.Max(0,x);i<Math.Min(width,x+w);i++){
                pixels[a++]=(byte)(c>>16);pixels[a++]=(byte)(c>>8);
                pixels[a++]=(byte)c;pixels[a++]=(byte)(c<0?0:255);
            }
        }
    }
    void Line(int x,int y,int u,int v,int c,int w=1)
    {
        int n=Math.Max(1,Math.Max(Math.Abs(u-x),Math.Abs(v-y)));
        for(int i=0;i<=n;i++)Rect(x+(u-x)*i/n-w/2,y+(v-y)*i/n-w/2,w,w,c);
    }
    void Disc(int x,int y,int w,int h,int c)
    {
        for(int i=-h;i<=h;i++){
            int r=(int)(w*Math.Sqrt(1-i*i/(double)(h*h)));
            Rect(x-r,y+i,r*2+1,1,c);
        }
    }
    void Wheel(int x,int y,int r,int n,int color)
    {
        Disc(x,y,r+3,r+3,Ink);Disc(x,y,r+1,r+1,Brass);Disc(x,y,r,r,Joint);
        Disc(x,y,r-3,r-3,color);
        for(int j=0;j<n;j++){
            double t=j*Math.Tau/n;
            Line(x,y,x+(int)(r*Math.Cos(t)),y+(int)(r*Math.Sin(t)),Ink,2);
            Disc(x+(int)((r-1)*Math.Cos(t)),y+(int)((r-1)*Math.Sin(t)),1,1,Gold);
        }
        Disc(x,y,5,5,Ink);Disc(x,y,3,3,Gold);
    }

    void Blocks(int x,int y,int w,int h,int color,int course=9)
    {
        Rect(x,y,w,h,Joint);
        for(int j=y;j<y+h;j+=course){
            for(int i=x;i<x+w;){
                int span=Math.Min(i==x?5+R(15):14+R(14),x+w-i);
                int b=Math.Min(course,y+h-j);
                int face=color+R(10)*0x010101;
                Rect(i,j,span-1,b-1,face);
                Rect(i+1,j,span-3,1,face+0x17151a);
                Rect(i+1,j+b-2,span-2,1,face-0x08070a);
                if(span>6 && b>4){
                    Rect(i+R(span-4),j+2+R(b-4),1+R(4),1,face-0x12101a);
                    Rect(i+R(span-3),j+1,2,1,face+0x121117);
                }
                i+=span;
            }
        }
    }
    void Ledge(int x,int y,int w,int body=0x706372)
    {
        Rect(x-1,y-1,w+2,8,Ink);Rect(x,y,w,5,body);
        Rect(x,y,w,1,Silver);Rect(x,y+3,w,1,Joint);
        for(int i=x+R(16);i<x+w;i+=17+R(24))Rect(i,y,1,4,Joint);
    }
    void Pillar(int x,int y,int h,int r=10)
    {
        Rect(x-r,y,2*r,h,Ink);
        for(int i=-r+2;i<r-1;i++){
            int a=i+r;
            Rect(x+i,y,1,h,a<4?Slate:a<6?Silver:a<r?0x796974:a<r+4?0x514759:0x322d41);
        }
        for(int j=y+14;j<y+h-6;j+=19){
            Rect(x-r+1,j,2*r-2,2,Joint);Rect(x-r+4,j+2,r,1,Silver);
        }
        Ledge(x-r-2,y,2*r+4);Ledge(x-r-3,y+h-6,2*r+6);
    }
    void Lancet(int x,int bottom,int h,int r,int glass)
    {
        for(int i=-r;i<=r;i++){
            int rise=h-Math.Abs(i)*Math.Abs(i)/r;
            Rect(x+i,bottom-rise,1,rise,Ink);
            Rect(x+i,bottom-rise+1,1,2,0x716576);
            if(Math.Abs(i)<r-2)Rect(x+i,bottom-rise+6,1,rise-9,glass);
        }
        for(int j=bottom-6;j>bottom-h+r+4;j-=8){
            Line(x-r+3,j-4,x,j,Joint);Line(x,j,x+r-3,j-4,Joint);
            if(r>14){
                Line(x-r+3,j,x,j-4,Joint);Line(x,j-4,x+r-3,j,Joint);
            }
        }
        if(r>14){
            for(int i=-1;i<=1;i+=2){
                Rect(x+i*r/2-1,bottom-h+r/2,3,h-r/2,Ink);
                Rect(x+i*r/2-1,bottom-h+r/2,1,h-r/2,Brass);
            }
            Rect(x-r+3,bottom-h+r,2,h-r-3,0x90909e);
        }
        Rect(x,bottom-h+5,1,h-6,Ink);Rect(x-r,bottom,r*2,2,Silver);
    }
    void Ivy(int x,int y,int n,bool roses=false)
    {
        for(int i=0;i<n;i++){
            int u=x+R(28)-14,v=y+R(12)-6;
            Disc(u,v,6,4,0x162433);Disc(u-1,v-2,5,3,dawn?0x44604b:0x254049);
            for(int j=0;j<7;j++)
                Rect(u-6+R(9),v-5+R(6),2+R(2),2,j<3?0x386056:dawn?0x8ba552:0x527469);
            if(roses && R(3)==0){Disc(u,v,2,2,0xa44055);Rect(u-1,v-1,2,1,0xffaba0);}
        }
    }
    void Banner(int x,int y,int h,int hue)
    {
        Rect(x-14,y,29,3,Brass);
        for(int i=-10;i<=10;i++){
            int len=h-Math.Abs(i);
            Rect(x+i,y+2,1,len,Ink);
            Rect(x+i,y+2,1,len-3,Math.Abs(i)==9?Brass:i%5==0?hue-0x0d1011:hue);
        }
        for(int i=-6;i<=6;i++)Rect(x-5+Math.Abs(i),y+16+i,11-2*Math.Abs(i),1,Gold);
        Rect(x-1,y+14,3,5,hue);
    }
}
