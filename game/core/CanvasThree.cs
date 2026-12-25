using Godot;
using System;
using System.Numerics;

public sealed partial class Canvas
{
    /// <summary>A pixel after a trip through a colour of floats and back.</summary>
    public static uint Trip(uint p)=>trips[p&255]|trips[p>>8&255]<<8|trips[p>>16&255]<<16|trips[p>>24]<<24;
    /// <summary>The weight that Tint gives to this amount.</summary>
    public static int Weight(float amount)=>(int)(Math.Clamp(amount,0,1)*256);
    /// <summary>A finished colour on its way to another one.</summary>
    public static uint Lerp(string from,string to,float part)=>Bits(Ink(from).Lerp(Ink(to),part));
    /// <summary>The engine image of a picture that nobody paints on any more. Read then finds the pixels without a copy.</summary>
    public Image Finished()
    {
        var image=Image;
        sheets.AddOrUpdate(image,new(pixels,Width,Height));
        return image;
    }
    /// <summary>Move a rectangle towards a finished colour. The weight goes from 0 to 256.</summary>
    public void TintRect(int x,int y,int width,int height,uint color,int weight)
    {
        int right=Math.Min(Width,x+width+left),bottom=Math.Min(Height,y+height+top);
        x=Math.Max(0,x+left);y=Math.Max(0,y+top);
        if(right<=x)return;
        for(;y<bottom;y++)Mix(pixels.AsSpan(y*Width+x,right-x),color,weight);
    }
    /// <summary>The shadow of a whole painted picture on the ground. The same sum as for an engine image, without a trip through the engine.</summary>
    /// <param name="x">Left edge of the drawn picture.</param>
    /// <param name="y">Its upper edge.</param>
    /// <param name="feet">Row of the picture that touches the ground.</param>
    public void Cast(Canvas source,int x,int y,int feet,float amount,float length)=>Cast(source,0,0,source.Width,x,y,feet,amount,length);
    /// <summary>The same for a part of the picture. Its corner is counted from the corner of the pixels.</summary>
    public void Cast(Canvas source,int column,int line0,int width,int x,int y,int feet,float amount,float length)
    {
        int reach=(int)(feet*length);
        for(int row=0;row<reach;row+=2){
            int from=feet-1-(int)((row+.5f)/length);
            if(from<0)break;
            int line=y+feet-1+row/2+top,edge=x+(int)(row*1.15f)+left;
            if((uint)line>=(uint)Height)continue;
            int first=Math.Max(0,-edge),last=Math.Min(width,Width-edge);
            if(last<=first)continue;
            var dusk=new Dusk(amount*(1-.45f*row/reach));
            var body=source.pixels.AsSpan((line0+from)*source.Width+column+first,last-first);
            var ground=pixels.AsSpan(line*Width+edge+first,last-first);
            for(int i=0;i<body.Length;i++)if(body[i]>>24>=128)ground[i]=Dim(ground[i],dusk);
        }
    }
    /// <summary>Blend finished pixels, each with its own weight from 0 to 256.</summary>
    public static Vector<uint> Mix(Vector<uint> a,Vector<uint> b,Vector<uint> w)
    {
        Vector<uint> odd=new(0xff00ff),even=new(0xff00),v=new Vector<uint>(256)-w;
        return ((a&odd)*v+(b&odd)*w>>>8&odd)|((a&even)*v+(b&even)*w>>>8&even)|a&new Vector<uint>(0xff000000);
    }
}
