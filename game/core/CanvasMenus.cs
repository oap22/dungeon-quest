using System;
using System.Numerics;
using System.Runtime.InteropServices;

// Strokes that the menus, the text and the title use most. Colours are finished pixels.
public sealed partial class Canvas
{
    /// <summary>Paint the set bits of a small drawing. Bit 0 of a row is its left end.</summary>
    public void Stencil(ReadOnlySpan<ushort> rows,int x,int y,uint ink)
    {
        x+=left;y+=top;
        bool inside=x>=0 && x+16<=Width;
        for(int j=0;j<rows.Length;j++,y++){
            if((uint)y>=(uint)Height)continue;
            uint bits=rows[j];
            if(inside){
                var row=pixels.AsSpan(y*Width+x,16);
                for(;bits!=0;bits&=bits-1)row[BitOperations.TrailingZeroCount(bits)&15]=ink;
            }else for(;bits!=0;bits&=bits-1){
                int at=x+BitOperations.TrailingZeroCount(bits);
                if((uint)at<(uint)Width)pixels[y*Width+at]=ink;
            }
        }
    }
    /// <summary>Move a rectangle towards one colour. The weight goes from 0 to 256.</summary>
    public void Shade(int x,int y,int width,int height,uint ink,int weight)
    {
        int right=Math.Min(Width,x+width+left),bottom=Math.Min(Height,y+height+top);
        x=Math.Max(0,x+left);y=Math.Max(0,y+top);
        if(right<=x)return;
        for(;y<bottom;y++)Mix(pixels.AsSpan(y*Width+x,right-x),ink,weight);
    }
    /// <summary>Fade a row in over another one. The same numbers as Lerp on two colours of GetPixel, and SetPixel after it.</summary>
    public static void Lerp(ReadOnlySpan<uint> under,Span<uint> over,float part)
    {
        int i=0;
        Vector<float> whole=new(255f),share=new(part);
        Vector<int> low=new(255);
        for(int wide=Vector<int>.Count;i<=over.Length-wide;i+=wide){
            Vector<int> a=Vector.AsVectorInt32(new Vector<uint>(under[i..])),b=Vector.AsVectorInt32(new Vector<uint>(over[i..]));
            Vector<int> Channel(Vector<int> from,Vector<int> to)
            {
                Vector<float> x=Vector.ConvertToSingle(from)/whole,y=Vector.ConvertToSingle(to)/whole;
                return Vector.ConvertToInt32(Vector.Min(Vector.Max((x+(y-x)*share)*whole,Vector<float>.Zero),whole));
            }
            var mixed=Channel(a&low,b&low)|Channel(a>>>8&low,b>>>8&low)<<8|Channel(a>>>16&low,b>>>16&low)<<16|Channel(a>>>24,b>>>24)<<24;
            Vector.AsVectorUInt32(mixed).CopyTo(over[i..]);
        }
        for(;i<over.Length;i++)over[i]=Pack(Unpack(under[i]).Lerp(Unpack(over[i]),part));
    }
    /// <summary>The part of the stage that this picture covers.</summary>
    public Godot.Rect2I Bounds=>Area;
    /// <summary>One row of this picture from a stage point.</summary>
    public Span<uint> Row(int x,int y,int width)=>pixels.AsSpan((y+top)*Width+x+left,width);

    /// <summary>The pixels that CastBlock darkens on a picture of this size, without the ones under the block. An odd number marks the soft rim.</summary>
    public int[] ShadowMarks(int x,int y,int width,int depth,int reach)
    {
        var marks=new System.Collections.Generic.List<int>();
        int right=Math.Min(x+width+reach,Width-left),foot=Math.Min(y+reach/2,Height-top);
        for(int j=Math.Max(y-depth,-top);j<foot;j++)for(int i=Math.Max(j<y?x+width:x,-left);i<right;i++){
            float first=Math.Max(Math.Max(0,i-x-width+1),(j-y+1)*2),last=Math.Min(Math.Min(reach,i-x),(j-y+depth)*2);
            if(first>last)continue;
            float end=(reach-first)/Math.Max(1,reach*.2f)+(i*7+j*13)%5*.12f;
            if(end>.3f)marks.Add(((j+top)*Width+i+left)*2+(end<1?1:0));
        }
        return marks.ToArray();
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    public void CastMarks(int[] marks,float amount=.36f)
    {
        Dusk dark=new(amount),rim=new(amount*.6f);
        foreach(int mark in marks)pixels[mark>>1]=Dim(pixels[mark>>1],(mark&1)!=0?rim:dark);
    }

    /// <summary>For each row, the longest run of pixels that hide what lies under them.</summary>
    public (short From,short To)[] Solid()
    {
        var all=new (short From,short To)[Height];
        for(int y=0;y<Height;y++){
            var row=pixels.AsSpan(y*Width,Width);
            int best=0;
            for(int x=0;x<Width;){
                int from=x;
                while(x<Width && row[x]>>24==255)x++;
                if(x-from>best){best=x-from;all[y]=((short)from,(short)x);}
                x++;
            }
        }
        return all;
    }
    /// <summary>The same as BlendRect of a part of a picture of the same size onto its own place. Solid runs are copied.</summary>
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    public void Lay(Canvas board,(short From,short To)[] solid,Godot.Rect2I part)
    {
        part=part.Intersection(Area);
        int from=part.Position.X+left,to=part.End.X+left;
        for(int y=part.Position.Y+top;y<part.End.Y+top;y++){
            int a=Math.Clamp((int)solid[y].From,from,to),b=Math.Clamp((int)solid[y].To,a,to);
            var plank=board.pixels.AsSpan(y*Width,Width);
            var row=pixels.AsSpan(y*Width,Width);
            plank[a..b].CopyTo(row[a..b]);
            for(int x=from;x<to;x++){
                if(x==a && b>a)x=b;
                if(x>=to)break;
                uint c=plank[x];
                if(c>>24==0)continue;
                if(c>>24==255)row[x]=c;else BlendRect(board,new(x-left,y-top,1,1),new(x-left,y-top));
            }
        }
    }
    /// <summary>Wash this picture and hang a board over it. Same as Wash, a shadow at the right and the foot of the board, and BlendRect at (0,down).</summary>
    /// <remarks>Pixels that the board hides are not washed first.</remarks>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    public void Hang(Canvas board,(short From,short To)[] solid,int down,uint wash,int weight)
    {
        const uint black=0xff000000;
        for(int y=0;y<Height;y++){
            var row=pixels.AsSpan(y*Width,Width);
            int k=y-top-down,from=0,to=0;
            if((uint)k<(uint)solid.Length){from=solid[k].From+left;to=solid[k].To+left;}
            if(from<0 || to>Width || to<=from)from=to=0;
            if(weight>0){Mix(row[..from],wash,weight);Mix(row[to..],wash,weight);}
            // The shadow: nine columns beside the board and nine rows under it, darker near it.
            int depth=k-264;
            for(int i=0;i<9;i++)if(k>=26+i && depth<i && (uint)(470+i+left)<(uint)Width)row[470+i+left]=Mix(row[470+i+left],black,i<5?128:66);
            if((uint)depth<9){
                int a=Math.Max(0,26+depth+left),b=Math.Min(Width,470+depth+left);
                if(b>a)Mix(row[a..b],black,depth<5?128:66);
            }
            if((uint)k>=(uint)solid.Length)continue;
            var plank=board.pixels.AsSpan(k*board.Width,board.Width);
            if(to>from)plank[(from-left)..(to-left)].CopyTo(row[from..to]);
            for(int x=0;x<plank.Length;x++){
                if(x+left==from && to>from)x=to-left;
                if(x>=plank.Length)break;
                uint c=plank[x];
                if(c>>24==0 || (uint)(x+left)>=(uint)Width)continue;
                if(c>>24==255)row[x+left]=c;else BlendRect(board,new(x,k,1,1),new(x,k+down));
            }
        }
    }
}
