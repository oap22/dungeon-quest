using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;
using Godot;

/// <summary>A picture kept in managed memory and addressed in stage coordinates.</summary>
/// <remarks>
/// Drawing outside the edges is safe. Pixels are RGBA bytes in one uint, so
/// thousands of small strokes, shadows and lights never cross into the engine.
/// </remarks>
[Ready]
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
    Canvas(uint[] pixels)
    {
        Width=View.Width;Height=View.Height;left=-View.Left;top=-View.Top;
        this.pixels=pixels;
    }
    /// <summary>A full window layer with anything in it, for a painter who covers every pixel first.</summary>
    internal static Canvas Raw()=>new(used.TryTake(out var old)?old:GC.AllocateUninitializedArray<uint>(View.Width*View.Height));
    // The memory of layers that nobody shows any more. Fresh memory costs more than the paint on it.
    static readonly System.Collections.Concurrent.ConcurrentBag<uint[]> used=new();
    /// <summary>Hand on the memory of a full window layer. Nobody may look at that layer again.</summary>
    internal static void Retire(Canvas layer)
    {
        if(layer.pixels.Length==View.Width*View.Height && used.Count<4)used.Add(layer.pixels);
    }
    /// <summary>Copy an engine image so it can be painted.</summary>
    public Canvas(Image source):this(Read(source)) {}
    Canvas(Sheet source):this(source.Width,source.Height)=>source.Pixels.CopyTo(pixels,0);

    /// <summary>The pixels themselves, row by row from the top left corner of the picture, for loops that touch many of them.</summary>
    /// <remarks>Stage point (x,y) is at (y+OffsetY)*Width+x+OffsetX. Stay inside the edges.</remarks>
    public uint[] Pixels=>pixels;
    public int OffsetX=>left;
    public int OffsetY=>top;

    /// <summary>The engine image for the texture, files and older helpers.</summary>
    public Image Image
    {
        get {
            upload??=Image.CreateEmpty(Width,Height,false,Image.Format.Rgba8);
            upload.SetData(Width,Height,false,Image.Format.Rgba8,MemoryMarshal.AsBytes<uint>(pixels));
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

    /// <summary>Finished art as plain numbers. Asking the engine for a size or a pixel is slow.</summary>
    public sealed record Sheet(uint[] Pixels,int Width,int Height);
    // Finished art is read from the engine once. Call Forget after repainting an image.
    static readonly ConditionalWeakTable<Image,Sheet> sheets=new();
    public static Sheet Read(Image image)
    {
        if(sheets.TryGetValue(image,out var data))return data;
        if(image.GetFormat()!=Image.Format.Rgba8)throw new ArgumentException("Expected an RGBA image");
        data=new(MemoryMarshal.Cast<byte,uint>(image.GetData()).ToArray(),image.GetWidth(),image.GetHeight());
        // Two threads may read the same picture at once.
        return sheets.GetValue(image,_=>data);
    }
    public static void Forget(Image image)=>sheets.Remove(image);

    static readonly System.Collections.Concurrent.ConcurrentDictionary<string,Color> inks=new();
    /// <summary>Parse a hex colour once.</summary>
    public static Color Ink(string hex)=>
        inks.TryGetValue(hex,out var color)?color:inks[hex]=new Color(hex);
    // Every byte of a colour goes through a float and back. The rounding of that trip is part of the pictures.
    static readonly uint[] trips=Trips();
    static uint[] Trips()
    {
        var all=new uint[256];
        for(int i=0;i<256;i++)all[i]=(uint)(i/255f*255);
        return all;
    }
    static readonly sbyte[] digits=Digits();
    static sbyte[] Digits()
    {
        var all=new sbyte[128];
        Array.Fill(all,(sbyte)-1);
        for(int i=0;i<16;i++)all["0123456789abcdef"[i]]=all["0123456789ABCDEF"[i]]=(sbyte)i;
        return all;
    }
    /// <summary>The same colour as Bits(Ink(hex)), without a search.</summary>
    public static uint Bits(string hex)
    {
        if(hex.Length==6){
            int a=Digit(hex[0]),b=Digit(hex[1]),c=Digit(hex[2]),d=Digit(hex[3]),e=Digit(hex[4]),f=Digit(hex[5]);
            if((a|b|c|d|e|f)>=0)return trips[a<<4|b]|trips[c<<4|d]<<8|trips[e<<4|f]<<16|0xff000000;
        }
        return Bits(Ink(hex));
    }
    static int Digit(char c)=>c<128?digits[c]:-1;
    /// <summary>A colour as one pixel.</summary>
    public static uint Bits(Color c)
    {
        var scaled=Vector128.Min(Vector128.Max(Vector128.Create(c.R,c.G,c.B,c.A)*255f,Vector128<float>.Zero),Vector128.Create(255f));
        var whole=Vector128.ConvertToInt32(scaled).AsUInt32();
        return whole[0]|whole[1]<<8|whole[2]<<16|whole[3]<<24;
    }
    static uint Pack(Color c)=>Bits(c);
    /// <summary>One pixel as a colour.</summary>
    public static Color Unpack(uint p)=>new((p&255)/255f,(p>>8&255)/255f,(p>>16&255)/255f,(p>>24)/255f);
    /// <summary>A pixel after a trip through a colour and back. A few bytes lose one on the way, and that is part of the pictures.</summary>
    public static uint Trip(uint p)=>trips[p&255]|trips[p>>8&255]<<8|trips[p>>16&255]<<16|trips[p>>24]<<24;
    /// <summary>The weight for Tint and Mix that stands for an amount from 0 to 1.</summary>
    public static int Weight(float amount)=>(int)(Math.Clamp(amount,0,1)*256);

    int At(int x,int y)
    {
        x+=left;y+=top;
        return (uint)x<(uint)Width && (uint)y<(uint)Height?y*Width+x:-1;
    }
    public bool Has(int x,int y)=>At(x,y)>=0;
    public void Fill(Color color)=>Array.Fill(pixels,Pack(color));
    public void FillRect(Rect2I rect,Color color)=>FillRect(rect.Position.X,rect.Position.Y,rect.Size.X,rect.Size.Y,Pack(color));
    /// <summary>Fill a rectangle with a finished pixel.</summary>
    public void FillRect(int x,int y,int width,int height,uint value)
    {
        int right=Math.Min(Width,x+width+left),bottom=Math.Min(Height,y+height+top);
        x=Math.Max(0,x+left);y=Math.Max(0,y+top);
        int w=right-x;
        if(w<=0)return;
        if(w<8){
            // Most strokes are a few pixels wide.
            for(;y<bottom;y++){
                var row=pixels.AsSpan(y*Width+x,w);
                for(int i=0;i<row.Length;i++)row[i]=value;
            }
            return;
        }
        for(;y<bottom;y++)pixels.AsSpan(y*Width+x,w).Fill(value);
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
    /// <summary>Move one pixel towards a finished colour. The weight goes from 0 to 256.</summary>
    public void Tint(int x,int y,uint color,int weight)
    {
        int i=At(x,y);
        if(i>=0)pixels[i]=Mix(pixels[i],color,weight);
    }
    /// <summary>Move a run of pixels towards one colour.</summary>
    public static void Mix(Span<uint> row,uint color,int weight)
    {
        uint w=(uint)weight,v=256-w;
        // The colour's part of the sum is the same for every pixel.
        uint rb=(color&0xff00ff)*w,g=(color&0xff00)*w;
        int i=0;
        if(row.Length>=Vector<uint>.Count){
            var strips=MemoryMarshal.Cast<uint,Vector<uint>>(row);
            Vector<uint> odd=new(0xff00ff),even=new(0xff00),top=new(0xff000000),VRb=new(rb),VG=new(g);
            for(int k=0;k<strips.Length;k++){
                var a=strips[k];
                strips[k]=((a&odd)*v+VRb>>>8&odd)|((a&even)*v+VG>>>8&even)|a&top;
            }
            i=strips.Length*Vector<uint>.Count;
        }
        for(;i<row.Length;i++){
            uint a=row[i];
            row[i]=((a&0xff00ff)*v+rb>>8&0xff00ff)|((a&0xff00)*v+g>>8&0xff00)|a&0xff000000;
        }
    }
    /// <summary>Blend two finished pixels. The weight goes from 0 to 256.</summary>
    public static uint Mix(uint a,uint b,int weight)
    {
        // Blend two channels at a time. The destination keeps its own opacity.
        uint w=(uint)weight,v=256-w;
        uint rb=((a&0xff00ff)*v+(b&0xff00ff)*w)>>8&0xff00ff;
        uint g=((a&0xff00)*v+(b&0xff00)*w)>>8&0xff00;
        return rb|g|a&0xff000000;
    }

    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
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
            int i=0;
            for(int wide=Vector<uint>.Count;i<=w-wide;i+=wide){
                var paint=new Vector<uint>(from[i..]);
                var cover=paint>>>24;
                if(cover==Vector<uint>.Zero)continue;
                if(Vector.GreaterThanOrEqualAll(paint,new Vector<uint>(0xff000000))){paint.CopyTo(to[i..]);continue;}
                var ground=new Vector<uint>(to[i..]);
                // Over solid ground one sum fits every opacity.
                if(!Vector.GreaterThanOrEqualAll(ground,new Vector<uint>(0xff000000))){Lay(from.Slice(i,wide),to.Slice(i,wide));continue;}
                Vector<uint> odd=new(0xff00ff),even=new(0xff00),weight=cover+(cover>>>7),rest=new Vector<uint>(256)-weight;
                (((ground&odd)*rest+(paint&odd)*weight>>>8&odd)|((ground&even)*rest+(paint&even)*weight>>>8&even)|new Vector<uint>(0xff000000)).CopyTo(to[i..]);
            }
            Lay(from[i..],to[i..]);
        }
        static void Lay(ReadOnlySpan<uint> from,Span<uint> to)
        {
            for(int i=0;i<from.Length;i++){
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
    public void BlendRect(Image source,Rect2I crop,Vector2I at)=>BlendRect(Read(source),crop,at);
    public void BlendRect(Sheet source,Rect2I crop,Vector2I at)=>Copy(source.Pixels,source.Width,source.Height,crop,at,true);
    public void BlitRect(Image source,Rect2I crop,Vector2I at)=>BlitRect(Read(source),crop,at);
    public void BlitRect(Sheet source,Rect2I crop,Vector2I at)=>Copy(source.Pixels,source.Width,source.Height,crop,at,false);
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
        if(weight>0)Mix(pixels,ink,weight);
    }
}
