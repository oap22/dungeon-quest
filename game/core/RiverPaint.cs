using System;
using Godot;

// Native pixel canvas for the static layers. Work in packed RGB until upload.
// (left,top) is the origin, so a dungeon hall can use stage coordinates.
internal sealed partial class RiverPaint(int width,int height,int seed,int left=0,int top=0)
{
    // Pixels of trees, rocks and walls. They throw the shared cast shadow.
    bool[] solid;
    bool raised;
    readonly int[] pixels=new int[width*height];
    readonly Random rng=new(seed);
    const int Ink=0x171725, Gold=0xfdb05a, Cream=0xffedac;
    int Next(int n)=>rng.Next(n);
    static int Shade(int c,int d)
    {
        // Darker tones scale, so the hue survives. Lighter tones add.
        int Channel(int shift){
            int v=(c>>shift)&255;
            return Math.Clamp(d<0?v*Math.Max(0,118+d)/118:v+d,0,255);
        }
        return Channel(16)<<16 | Channel(8)<<8 | Channel(0);
    }
    void Rect(int x,int y,int w,int h,int c)
    {
        x+=left;y+=top;
        int from=Math.Max(0,x),count=Math.Min(width,x+w)-from;
        if(count<=0)return;
        for(int b=Math.Max(y,0);b<Math.Min(height,y+h);b++)
        {
            Array.Fill(pixels,c,b*width+from,count);
            if(raised)Array.Fill(solid,true,b*width+from,count);
        }
    }
    void Line(int x,int y,int a,int b,int c,int size=1)
    {
        int n=Math.Max(1,Math.Max(Math.Abs(a-x),Math.Abs(b-y)));
        for(int i=0;i<=n;i++)Rect(x+(a-x)*i/n,y+(b-y)*i/n,size,size,c);
    }
    void Disc(int x,int y,int w,int h,int c)
    {
        for(int i=-h;i<=h;i++){
            int r=(int)(w*Math.Sqrt(1-i*i/(double)(h*h)));
            Rect(x-r,y+i,2*r+1,1,c);
        }
    }
    void Wash(int x,int y,int w,int h,int color,double opacity)
    {
        x+=left;y+=top;
        for(int b=Math.Max(0,y-h);b<=Math.Min(height-1,y+h);b++)
        for(int a=Math.Max(0,x-w);a<=Math.Min(width-1,x+w);a++){
            double fall=1-Math.Pow((a-x)/(double)w,2)-Math.Pow((b-y)/(double)h,2);
            if(fall<=0)continue;
            int k=b*width+a,c=pixels[k],alpha=(int)(256*opacity*Step(fall*fall,a,b));
            int Mix(int s)=>(((c>>s)&255)*(256-alpha)+((color>>s)&255)*alpha)>>8;
            pixels[k]=Mix(16)<<16 | Mix(8)<<8 | Mix(0);
        }
    }
    // Flat bands with an ordered edge between them, in place of a smooth fade.
    static double Step(double v,int x,int y)=>Math.Min(1,Math.Floor(v*6+((x&1)*2+(y&1)*3&3)*.25)/6);
    /// <summary>Turn one ground pixel towards night blue.</summary>
    void Dim(int x,int y,double amount)
    {
        x+=left;y+=top;
        if((uint)x>=(uint)width || (uint)y>=(uint)height)return;
        int c=pixels[y*width+x];
        int Mix(int s,int night)=>(int)(((c>>s)&255)*(1-amount)+night*amount*.55);
        pixels[y*width+x]=Mix(16,0x16)<<16 | Mix(8,0x18)<<8 | Mix(0,0x34);
    }
    void Dusk(int x,int y,int w,int h,double amount)
    {
        for(int b=y;b<y+h;b++)for(int a=x;a<x+w;a++)Dim(a,b,amount);
    }
    /// <summary>Contact shadow under a prop, darker in the middle.</summary>
    void Ground(int x,int y,int w,int h,double amount=.5)
    {
        for(int b=-h;b<=h;b++)for(int a=-w;a<=w;a++){
            double d=a*a/(w*w+.6)+b*b/(h*h+.6);
            if(d<=1)Dim(x+a,y+b,d<.5?amount:amount*.6);
        }
    }
    /// <summary>Shadow of an upright block, laid down and to the right.</summary>
    void Slant(int x,int y,int w,int depth,int reach,double amount=.42)
    {
        for(int b=y-depth;b<y+reach/2;b++)for(int a=x;a<x+w+reach;a++){
            if(a<x+w && b<y)continue;
            int first=Math.Max(Math.Max(0,a-x-w+1),(b-y+1)*2),last=Math.Min(Math.Min(reach,a-x),(b-y+depth)*2);
            if(first>last)continue;
            double end=(reach-first)/Math.Max(1,reach*.2)+(a/3*7+b/2*13)%5*.12;
            if(end>.3)Dim(a,b,end<1?amount*.6:amount);
        }
    }
    internal Image Bake()
    {
        var bytes=new byte[pixels.Length*4];
        for(int i=0;i<pixels.Length;i++){
            int c=pixels[i];
            bytes[4*i]=(byte)(c>>16);bytes[4*i+1]=(byte)(c>>8);bytes[4*i+2]=(byte)c;bytes[4*i+3]=255;
        }
        return Image.CreateFromData(width,height,false,Image.Format.Rgba8,bytes);
    }
    void Beam(int x,int y,int w,int h,int c)
    {
        Rect(x,y,w,h,Ink);
        Rect(x+1,y+1,w-2,h-2,c);
        Rect(x+1,y+1,w-2,1,Shade(c,45));
        Rect(x+1,y+1,1,h-2,Shade(c,28));
        for(int i=0;i<w*h/28;i++){
            int a=x+2+Next(w-3),b=y+2+Next(h-3);
            Rect(a,b,w>h?Math.Min(x+w-a-1,1+Next(8)):1,w>h?1:Math.Min(y+h-b-1,1+Next(8)),Shade(c,Next(36)-19));
        }
    }
    void Masonry(int x,int y,int w,int h,int color,int size=10)
    {
        Rect(x,y,w,h,Ink);
        for(int b=0;b<h;b+=size)
        for(int a=0;a<w;){
            int len=Math.Min(w-a,size+Next(size*2));
            int c=Shade(color,Next(21)-10);
            Rect(x+a+1,y+b+1,len-1,size-1,Shade(c,-15));
            Rect(x+a+1,y+b+1,len-2,size-3,c);
            Rect(x+a+2,y+b+1,len-4,1,Shade(c,22));
            for(int j=0;j<len/5;j++)Rect(x+a+Next(len),y+b+2+Next(size-3),2,1,Shade(c,Next(29)-16));
            a+=len;
        }
    }
    void Lamp(int x,int y)
    {
        Line(x,y-14,x,y,Ink,2);
        Beam(x-5,y-6,11,14,0x7f4831);
        Rect(x-3,y-4,7,8,Gold);Rect(x-2,y-3,4,6,Cream);
        Rect(x-6,y-7,13,3,Ink);
        Wash(x,y,31,32,0xff922b,.34);
        Wash(x,y+25,32,13,Gold,.19);
    }
}
