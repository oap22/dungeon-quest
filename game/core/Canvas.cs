using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Godot;

/// <summary>A picture kept in managed memory and addressed in stage coordinates.</summary>
/// <remarks>
/// Drawing outside the edges is safe. Pixels are RGBA bytes in one uint, so
/// thousands of small strokes, shadows and lights never cross into the engine.
/// </remarks>
public sealed partial class Canvas
{
    public static Rect2I Window=>new(View.Left,View.Top,View.Width,View.Height);
    public readonly int Width,Height;
    readonly int left,top;
    readonly uint[] pixels;
    Image upload;

    /// <summary>A full window layer. (0,0) is the corner of the old 480 x 270 stage.</summary>
    public Canvas():this(View.Width,View.Height,-View.Left,-View.Top) {}
    /// <summary>A free standing picture with its origin in the top left corner.</summary>
    public Canvas(int width,int height,int left=0,int top=0)
    {
        Width=width;Height=height;this.left=left;this.top=top;
        pixels=new uint[width*height];
    }
    /// <summary>Copy an engine image so it can be painted.</summary>
    public Canvas(Image source):this(source.GetWidth(),source.GetHeight())=>Read(source).CopyTo(pixels,0);

    /// <summary>The engine image for the texture, files and older helpers.</summary>
    public Image Image
    {
        get {
            var bytes=MemoryMarshal.AsBytes<uint>(pixels).ToArray();
            upload??=Image.CreateEmpty(Width,Height,false,Image.Format.Rgba8);
            upload.SetData(Width,Height,false,Image.Format.Rgba8,bytes);
            return upload;
        }
    }
    public Error SavePng(string path)=>Image.SavePng(path);
    public Vector2I GetSize()=>new(Width,Height);
    public int GetWidth()=>Width;
    public int GetHeight()=>Height;
    public Canvas Duplicate()
    {
        var copy=new Canvas(Width,Height,left,top);
        pixels.CopyTo(copy.pixels,0);
        return copy;
    }
    public Image GetRegion(Rect2I area)
    {
        var part=new Canvas(area.Size.X,area.Size.Y);
        part.Copy(pixels,Width,Height,new(area.Position+new Vector2I(left,top),area.Size),Vector2I.Zero,false);
        return part.Image;
    }

    // Finished art is read from the engine once. Call Forget after repainting an image.
    static readonly ConditionalWeakTable<Image,uint[]> sheets=new();
    static uint[] Read(Image image)
    {
        if(sheets.TryGetValue(image,out var data))return data;
        if(image.GetFormat()!=Image.Format.Rgba8)throw new ArgumentException("Expected an RGBA image");
        data=MemoryMarshal.Cast<byte,uint>(image.GetData()).ToArray();
        sheets.Add(image,data);
        return data;
    }
    public static void Forget(Image image)=>sheets.Remove(image);

    static readonly Dictionary<string,Color> inks=new();
    /// <summary>Parse a hex colour once.</summary>
    public static Color Ink(string hex)
    {
        if(!inks.TryGetValue(hex,out var color))inks[hex]=color=new Color(hex);
        return color;
    }
    static uint Pack(Color c)
    {
        // Written out, because many cores call it at once and the library counts its first calls in one shared place.
        static uint Byte(float v)=>(uint)((v*=255)<0?0:v>255?255:v);
        return Byte(c.R)|Byte(c.G)<<8|Byte(c.B)<<16|Byte(c.A)<<24;
    }
    static Color Unpack(uint p)=>new((p&255)/255f,(p>>8&255)/255f,(p>>16&255)/255f,(p>>24)/255f);

    int At(int x,int y)
    {
        x+=left;y+=top;
        return (uint)x<(uint)Width && (uint)y<(uint)Height?y*Width+x:-1;
    }
    public bool Has(int x,int y)=>At(x,y)>=0;
    public void Fill(Color color)=>Array.Fill(pixels,Pack(color));
    public void FillRect(Rect2I rect,Color color)
    {
        int x=Math.Max(0,rect.Position.X+left),y=Math.Max(0,rect.Position.Y+top);
        int right=Math.Min(Width,rect.End.X+left),bottom=Math.Min(Height,rect.End.Y+top);
        if(right<=x)return;
        uint value=Pack(color);
        for(;y<bottom;y++)pixels.AsSpan(y*Width+x,right-x).Fill(value);
    }
    public Color GetPixel(int x,int y)=>Unpack(pixels[
        Math.Clamp(y+top,0,Height-1)*Width+Math.Clamp(x+left,0,Width-1)]);
    public void SetPixel(int x,int y,Color color)
    {
        int i=At(x,y);
        if(i>=0)pixels[i]=Pack(color);
    }
    /// <summary>Move one pixel towards a colour.</summary>
    public void Tint(int x,int y,Color color,float amount)
    {
        int i=At(x,y);
        if(i>=0)pixels[i]=Mix(pixels[i],Pack(color),(int)(Math.Clamp(amount,0,1)*256));
    }
    static uint Mix(uint a,uint b,int weight)
    {
        // Blend two channels at a time. The destination keeps its own opacity.
        uint w=(uint)weight,v=256-w;
        uint rb=((a&0xff00ff)*v+(b&0xff00ff)*w)>>8&0xff00ff;
        uint g=((a&0xff00)*v+(b&0xff00)*w)>>8&0xff00;
        return rb|g|a&0xff000000;
    }

    void Copy(uint[] source,int width,int height,Rect2I crop,Vector2I at,bool blend)
    {
        int sx=crop.Position.X,sy=crop.Position.Y,x=at.X+left,y=at.Y+top;
        int w=crop.Size.X,h=crop.Size.Y;
        int trim=Math.Max(0,Math.Max(-sx,-x));sx+=trim;x+=trim;w-=trim;
        trim=Math.Max(0,Math.Max(-sy,-y));sy+=trim;y+=trim;h-=trim;
        w=Math.Min(w,Math.Min(width-sx,Width-x));h=Math.Min(h,Math.Min(height-sy,Height-y));
        if(w<=0)return;
        for(int row=0;row<h;row++){
            var from=source.AsSpan((sy+row)*width+sx,w);
            var to=pixels.AsSpan((y+row)*Width+x,w);
            if(!blend){from.CopyTo(to);continue;}
            for(int i=0;i<w;i++){
                uint c=from[i],a=c>>24;
                if(a==0)continue;
                uint under=to[i]>>24;
                if(a==255 || under==0){to[i]=c;continue;}
                if(under==255){to[i]=Mix(to[i],c,(int)(a+(a>>7)));continue;}
                uint alpha=a+under*(255-a)/255;
                to[i]=Mix(to[i],c,(int)(a*256/alpha))&0xffffff|alpha<<24;
            }
        }
    }
    public void BlendRect(Image source,Rect2I crop,Vector2I at)=>Copy(Read(source),source.GetWidth(),source.GetHeight(),crop,at,true);
    public void BlitRect(Image source,Rect2I crop,Vector2I at)=>Copy(Read(source),source.GetWidth(),source.GetHeight(),crop,at,false);
    public void BlendRect(Canvas source,Rect2I crop,Vector2I at)=>
        Copy(source.pixels,source.Width,source.Height,new(crop.Position+new Vector2I(source.left,source.top),crop.Size),at,true);
    public void BlitRect(Canvas source,Rect2I crop,Vector2I at)=>
        Copy(source.pixels,source.Width,source.Height,new(crop.Position+new Vector2I(source.left,source.top),crop.Size),at,false);
    Rect2I Area=>new(-left,-top,Width,Height);
    /// <summary>Lay a whole picture over this one, origin on origin.</summary>
    public void Blend(Canvas layer)=>BlendRect(layer,layer.Area,layer.Area.Position);
    public void Blit(Canvas layer)=>BlitRect(layer,layer.Area,layer.Area.Position);
    /// <summary>Copy the part of a world picture that the camera sees.</summary>
    public void Show(Image world,int cx,int cy)=>BlitRect(world,new(cx-left,cy-top,Width,Height),Area.Position);
    /// <summary>Move the whole picture towards a colour.</summary>
    public void Wash(Color color,float amount)
    {
        uint ink=Pack(color);
        int weight=(int)(Math.Clamp(amount,0,1)*256);
        if(weight>0)for(int i=0;i<pixels.Length;i++)pixels[i]=Mix(pixels[i],ink,weight);
    }
}
