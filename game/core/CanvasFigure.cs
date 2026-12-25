using System;
using System.Numerics;
using System.Runtime.InteropServices;
using Godot;

// Pictures that are made pixel by pixel in managed memory: the traveller and the sculpted creatures.
public sealed partial class Canvas
{
    /// <summary>Copy finished pixels into an engine image. Read then gives the same pixels back without asking the engine.</summary>
    public static void Finish(Image image,Sheet sheet)
    {
        image.SetData(sheet.Width,sheet.Height,false,Image.Format.Rgba8,MemoryMarshal.AsBytes<uint>(sheet.Pixels));
        sheets.AddOrUpdate(image,sheet);
    }
    /// <summary>A new engine image of finished pixels. Do not change the pixels later.</summary>
    public static Image Finish(Sheet sheet)
    {
        var image=Image.CreateFromData(sheet.Width,sheet.Height,false,Image.Format.Rgba8,MemoryMarshal.AsBytes<uint>(sheet.Pixels));
        sheets.AddOrUpdate(image,sheet);
        return image;
    }

    /// <summary>The pixel that is left after a trip through a Color. Some bytes lose one on the way.</summary>
    public static uint Worn(uint p)=>trips[p&255]|trips[p>>8&255]<<8|trips[p>>16&255]<<16|trips[p>>24]<<24;
    /// <summary>The pixel that an engine image keeps for a colour. The engine works in doubles, so this can differ from Bits.</summary>
    public static uint Stored(Color c)
    {
        static uint Byte(float v)=>(uint)Math.Clamp(v*255.0,0,255);
        return Byte(c.R)|Byte(c.G)<<8|Byte(c.B)<<16|Byte(c.A)<<24;
    }
    /// <summary>The weight of a tint, from 0 to 256.</summary>
    public static int Weight(float amount)=>(int)(Math.Clamp(amount,0,1)*256);

    /// <summary>Project the outline of a finished picture onto the ground. See Cast for an engine image.</summary>
    /// <param name="feet">Row of the crop that touches the ground.</param>
    /// <param name="tall">Height of the uncut picture above that row. It sets the length of the shadow.</param>
    public void Cast(Sheet sheet,Rect2I crop,Vector2I at,int feet,int tall,float amount=.38f,float length=.58f,int solid=128)
    {
        int width=sheet.Width,reach=(int)(tall*length);
        uint least=(uint)solid<<24;
        // Only every second row is drawn.
        for(int row=0;row<reach;row+=2){
            int from=crop.Position.Y+feet-1-(int)((row+.5f)/length);
            if(from<crop.Position.Y)break;
            int shift=(int)(row*1.15f);
            float ink=amount*(1-.45f*row/reach);
            int line=at.Y+feet-1+row/2+top,edge=at.X+shift+left;
            if((uint)line>=(uint)Height)continue;
            int first=Math.Max(0,-edge),last=Math.Min(crop.Size.X,Width-edge);
            if(last<=first)continue;
            var body=sheet.Pixels.AsSpan(from*width+crop.Position.X+first,last-first);
            var ground=pixels.AsSpan(line*Width+edge+first,last-first);
            var dusk=new Dusk(ink);
            int i=0,wide=Vector<uint>.Count;
            Vector<uint> limit=new(least),odd=new(0xff00ff),even=new(0xff00),high=new(0xff000000);
            uint blue=(uint)dusk.Blue,rest=256-blue;
            Vector<uint> rb=new((shade&0xff00ff)*blue),g=new((shade&0xff00)*blue);
            for(;i<=body.Length-wide;i+=wide){
                var hit=Vector.GreaterThanOrEqual(new Vector<uint>(body[i..]),limit);
                if(hit==Vector<uint>.Zero)continue;
                var p=new Vector<uint>(ground[i..]);
                var dark=(((p&odd)*dusk.Keep>>>8&odd)*rest+rb>>>8&odd)|(((p&even)*dusk.Keep>>>8&even)*rest+g>>>8&even)|p&high;
                Vector.ConditionalSelect(hit,dark,p).CopyTo(ground[i..]);
            }
            for(;i<body.Length;i++)if(body[i]>=least)ground[i]=Dim(ground[i],dusk);
        }
    }
}
