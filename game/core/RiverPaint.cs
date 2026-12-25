using System;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using Godot;

// Native pixel canvas for the static layers. Work in packed RGB until upload.
// (left,top) is the origin, so a dungeon hall can use stage coordinates.
internal sealed partial class RiverPaint(int width,int height,int seed,int left=0,int top=0,int[] used=null)
{
    // Pixels of trees, rocks and walls. They throw the shared cast shadow.
    bool[] solid;
    bool raised;
    // A used array still holds its old picture, so the first stroke must cover all of it.
    readonly int[] pixels=used??new int[width*height];
    readonly Random rng=new(seed);
    const int Ink=0x171725, Gold=0xfdb05a, Cream=0xffedac;
    int Next(int n)=>rng.Next(n);
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static int Shade(int c,int d)
    {
        // Darker tones scale, so the hue survives. Lighter tones add.
        int r=c>>16&255,g=c>>8&255,b=c&255;
        if(d<0){
            uint part=(uint)Math.Max(0,118+d);
            return (int)((uint)r*part/118<<16 | (uint)g*part/118<<8 | (uint)b*part/118);
        }
        return Math.Min(255,r+d)<<16 | Math.Min(255,g+d)<<8 | Math.Min(255,b+d);
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Rect(int x,int y,int w,int h,int c)
    {
        x+=left;y+=top;
        int from=Math.Max(0,x),count=Math.Min(width,x+w)-from;
        if(count<=0)return;
        int end=Math.Min(height,y+h);
        for(int b=Math.Max(y,0);b<end;b++)
        {
            var row=pixels.AsSpan(b*width+from,count);
            // Most strokes are a few pixels wide.
            if(count<8)for(int i=0;i<row.Length;i++)row[i]=c;else row.Fill(c);
            if(raised)solid.AsSpan(b*width+from,count).Fill(true);
        }
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Line(int x,int y,int a,int b,int c,int size=1)
    {
        int n=Math.Max(1,Math.Max(Math.Abs(a-x),Math.Abs(b-y)));
        for(int i=0;i<=n;i++)Rect(x+(a-x)*i/n,y+(b-y)*i/n,size,size,c);
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Disc(int x,int y,int w,int h,int c)
    {
        // The lower half mirrors the upper one, and later rows never hide earlier ones.
        var half=(uint)w<64 && (uint)h<64?rounds[w*64+h]??=Round(w,h):Round(w,h);
        if(x-w+left<0 || x+w+left>=width || y-h+top<0 || y+h+top>=height || w<0 || h<=0){
            for(int i=half.Length-1;i>=0;i--){
                int r=half[i];
                Rect(x-r,y-i,2*r+1,1,c);
                if(i>0)Rect(x-r,y+i,2*r+1,1,c);
            }
            return;
        }
        // All of it lies on the picture, so no row has to be cut.
        int middle=(y+top)*width+x+left;
        for(int i=half.Length-1;i>=0;i--){
            int r=half[i],up=middle-i*width-r,down=middle+i*width-r;
            pixels.AsSpan(up,2*r+1).Fill(c);pixels.AsSpan(down,2*r+1).Fill(c);
            if(raised){solid.AsSpan(up,2*r+1).Fill(true);solid.AsSpan(down,2*r+1).Fill(true);}
        }
    }
    // Half the width of every row of a disc, from the middle row out. Trees ask for the same few sizes.
    static readonly int[][] rounds=new int[64*64][];
    static int[] Round(int w,int h)
    {
        var half=new int[Math.Max(0,h+1)];
        for(int i=0;i<half.Length;i++)half[i]=(int)(w*Math.Sqrt(1-i*i/(double)(h*h)));
        return half;
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Wash(int x,int y,int w,int h,int color,double opacity)
    {
        x+=left;y+=top;
        for(int b=Math.Max(0,y-h);b<=Math.Min(height-1,y+h);b++)
        for(int a=Math.Max(0,x-w);a<=Math.Min(width-1,x+w);a++){
            double across=(a-x)/(double)w,down=(b-y)/(double)h,fall=1-across*across-down*down;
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
        // Pixels next to each other mostly ask for the same amount.
        var night=last;
        if(night.Amount!=amount)last=night=new(amount,Night(amount));
        Dim(x,y,night.Parts);
    }
    sealed record Nightfall(double Amount,int[] Parts);
    Nightfall last=new(0,Night(0));
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    void Dim(int x,int y,int[] night)
    {
        x+=left;y+=top;
        if((uint)x>=(uint)width || (uint)y>=(uint)height)return;
        ref int c=ref pixels[y*width+x];
        c=night[c>>16&255]|night[256+(c>>8&255)]|night[512+(c&255)];
    }
    /// <summary>What each of the three parts of a colour turns into. There are only a few amounts.</summary>
    static readonly ConcurrentDictionary<double,int[]> nights=new();
    static int[] Night(double amount)=>nights.TryGetValue(amount,out var known)?known:nights.GetOrAdd(amount,static amount=>{
        var all=new int[768];
        for(int i=0;i<256;i++){
            int Mix(int night)=>(int)(i*(1-amount)+night*amount*.55);
            all[i]=Mix(0x16)<<16;all[256+i]=Mix(0x18)<<8;all[512+i]=Mix(0x34);
        }
        return all;
    });
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Dusk(int x,int y,int w,int h,double amount)
    {
        var night=Night(amount);
        for(int b=y;b<y+h;b++)for(int a=x;a<x+w;a++)Dim(a,b,night);
    }
    /// <summary>Contact shadow under a prop, darker in the middle.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Ground(int x,int y,int w,int h,double amount=.5)
    {
        int[] middle=Night(amount),rim=Night(amount*.6);
        for(int b=-h;b<=h;b++)for(int a=-w;a<=w;a++){
            double d=a*a/(w*w+.6)+b*b/(h*h+.6);
            if(d<=1)Dim(x+a,y+b,d<.5?middle:rim);
        }
    }
    /// <summary>Shadow of an upright block, laid down and to the right.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Slant(int x,int y,int w,int depth,int reach,double amount=.42)
    {
        int[] whole=Night(amount),rim=Night(amount*.6);
        for(int b=y-depth;b<y+reach/2;b++)for(int a=x;a<x+w+reach;a++){
            if(a<x+w && b<y)continue;
            int first=Math.Max(Math.Max(0,a-x-w+1),(b-y+1)*2),last=Math.Min(Math.Min(reach,a-x),(b-y+depth)*2);
            if(first>last)continue;
            double end=(reach-first)/Math.Max(1,reach*.2)+(a/3*7+b/2*13)%5*.12;
            if(end>.3)Dim(a,b,end<1?rim:whole);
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
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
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
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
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
