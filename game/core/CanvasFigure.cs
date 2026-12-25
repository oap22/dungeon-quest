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

    /// <summary>The pixel that an engine image keeps for a colour. The engine works in doubles, so this can differ from Bits.</summary>
    public static uint Stored(Color c)
    {
        static uint Byte(float v)=>(uint)Math.Clamp(v*255.0,0,255);
        return Byte(c.R)|Byte(c.G)<<8|Byte(c.B)<<16|Byte(c.A)<<24;
    }

    /// <summary>Project the outline of a finished picture onto the ground. See Cast for an engine image.</summary>
    /// <param name="feet">Row of the crop that touches the ground.</param>
    /// <param name="tall">Height of the uncut picture above that row. It sets the length of the shadow.</param>
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    public void Cast(Sheet sheet,Rect2I crop,Vector2I at,int feet,int tall,float amount=.38f,float length=.58f,int solid=128)
    {
        int width=sheet.Width,reach=(int)(tall*length);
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
            DimRow(body,ground,new(ink),solid);
        }
    }
}
