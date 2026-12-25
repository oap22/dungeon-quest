using System;
using System.Buffers.Binary;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

/// <summary>Packs one picture at a time as a PNG. It only looks for what these pictures have, whole pixels that came before,
/// so it is several times faster than the general packer of .NET. One writer belongs to one thread.</summary>
internal sealed class PngWriter
{
    const int End=256,Lengths=286,Ways=30,Longest=258,Reach=32768,HashBits=13;
    // Each token is a pixel as it is, or, from Pair on, a length and a distance, or, from Lone on, one byte.
    const ulong Pair=1ul<<32,Lone=1ul<<48;
    ulong[] tokens=[];
    byte[] packed=[];
    uint[] rows=[];
    readonly int[] last=new int[1<<HashBits];
    readonly int[] often=new int[Lengths],oftenWay=new int[Ways];
    readonly byte[] bits=new byte[Lengths],bitsWay=new byte[Ways];
    // Each code, with its size in the high half.
    readonly uint[] code=new uint[Lengths],codeWay=new uint[Ways];
    ulong held;
    int heldBits,at;

    /// <summary>The whole file. It stays valid until the next picture.</summary>
    public ReadOnlySpan<byte> Pack(ReadOnlySpan<uint> pixels,int width,int height)
    {
        // A run of equal pixels is at most one byte and its pieces, so a row has at most two tokens for each pixel.
        int most=(width*4+1)*height;
        if(tokens.Length<(width*2+1)*height)tokens=new ulong[(width*2+1)*height];
        // No code is longer than 15 bits, and the tables and chunks need less than 1000 bytes.
        if(packed.Length<most*2+1000)packed=new byte[most*2+1000];
        if(rows.Length<width*height)rows=new uint[width*height];
        int count=Find(pixels,width,height,out uint sum);
        ReadOnlySpan<byte> start=[137,80,78,71,13,10,26,10];
        start.CopyTo(packed);
        at=8;
        Span<byte> head=stackalloc byte[13];
        head.Clear();
        BinaryPrimitives.WriteInt32BigEndian(head,width);
        BinaryPrimitives.WriteInt32BigEndian(head[4..],height);
        head[8]=8;head[9]=6;
        int from=Open("IHDR"u8);
        head.CopyTo(packed.AsSpan(at));at+=13;
        Close(from);
        from=Open("IDAT"u8);
        packed[at++]=0x78;packed[at++]=1;
        Deflate(count);
        BinaryPrimitives.WriteUInt32BigEndian(packed.AsSpan(at),sum);at+=4;
        Close(from);
        Close(Open("IEND"u8));
        return packed.AsSpan(0,at);
    }

    /// <summary>Turn the picture into bytes and earlier matches, and count how often each one comes.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    int Find(ReadOnlySpan<uint> pixels,int width,int height,out uint sum)
    {
        Array.Clear(often);Array.Clear(oftenWay);
        Array.Fill(last,-Reach);
        var all=rows.AsSpan(0,width*height);
        int count=0;
        // The checksum of the plain bytes. A run of zeros only adds its length to the second part.
        ulong one=1,two=0;
        for(int y=0;y<height;y++){
            // Each row stores the difference from the row above, which is mostly zero here.
            var row=all.Slice(y*width,width);
            if(y==0)pixels[..width].CopyTo(row);
            else Under(pixels.Slice(y*width,width),pixels.Slice((y-1)*width,width),row);
            byte kind=(byte)(y==0?0:2);
            tokens[count++]=Lone|kind;often[kind]++;
            one+=kind;two+=one;
            for(int x=0;x<width;){
                uint now=row[x];
                int run=1;
                if(now==0){
                    run=row[x..].IndexOfAnyExcept(0u);
                    if(run<0)run=width-x;
                    two+=one*(ulong)(run*4);
                    // One byte, then the same byte again and again.
                    tokens[count++]=Lone;often[0]++;
                    count=Match(count,run*4-1,1);
                    x+=run;
                    continue;
                }
                int here=y*width+x,slot=(int)(now*2654435761u>>32-HashBits),before=last[slot];
                last[slot]=here;
                // How far back in the file, with the kind bytes of the rows between.
                int back=before<0?Reach+1:(here-before)*4+y-before/width;
                if(back<=Reach && all[before]==now){
                    // A match may not cross the end of either row, because of the kind bytes.
                    int room=width-Math.Max(x,before%width);
                    while(run<room && all[here+run]==all[before+run])run++;
                }
                if(run>1){
                    foreach(byte b in MemoryMarshal.AsBytes(row.Slice(x,run))){one+=b;two+=one;}
                    count=Match(count,run*4,back);
                }else{
                    uint a=now&255,b=now>>8&255,c=now>>16&255,d=now>>24;
                    two+=one*4+a*4+b*3+c*2+d;one+=a+b+c+d;
                    tokens[count++]=now;
                    often[a]++;often[b]++;often[c]++;often[d]++;
                }
                x+=run;
            }
            one%=65521;two%=65521;
        }
        sum=(uint)(two<<16|one);
        often[End]++;
        return count;
    }

    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static void Under(ReadOnlySpan<uint> row,ReadOnlySpan<uint> above,Span<uint> to)
    {
        var a=MemoryMarshal.AsBytes(row);var b=MemoryMarshal.AsBytes(above);var c=MemoryMarshal.AsBytes(to);
        int i=0;
        for(int wide=System.Numerics.Vector<byte>.Count;i<=a.Length-wide;i+=wide)
            (new System.Numerics.Vector<byte>(a[i..])-new System.Numerics.Vector<byte>(b[i..])).CopyTo(c[i..]);
        for(;i<a.Length;i++)c[i]=(byte)(a[i]-b[i]);
    }

    /// <summary>Repeat what came before, in pieces of at most 258 bytes and at least 3.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    int Match(int count,int length,int back)
    {
        int way=Way(back);
        while(length>0){
            int part=Math.Min(length,Longest);
            if(length-part is 1 or 2)part-=3;
            tokens[count++]=Pair|(uint)(part<<16|back-1);
            often[Step(part)]++;oftenWay[way]++;
            length-=part;
        }
        return count;
    }

    // Deflate groups lengths and distances. Each group has a code, and the rest follows as plain bits.
    static int Step(int length)
    {
        if(length==Longest)return 285;
        int n=length-3;
        if(n<8)return 257+n;
        int extra=System.Numerics.BitOperations.Log2((uint)n)-2;
        return 257+extra*4+(n>>extra);
    }
    static int StepBits(int step)=>step is <265 or 285?0:(step-261)/4;
    static int Way(int back)
    {
        int n=back-1;
        if(n<4)return n;
        int extra=System.Numerics.BitOperations.Log2((uint)n)-1;
        return extra*2+(n>>extra);
    }
    static int WayBits(int way)=>way<4?0:way/2-1;

    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void Deflate(int count)
    {
        Codes(often,bits,code);
        // A reader wants at least one distance.
        if(oftenWay.AsSpan().IndexOfAnyExcept(0)<0)oftenWay[0]=1;
        Codes(oftenWay,bitsWay,codeWay);
        held=0;heldBits=0;
        Put(1,1);Put(2,2);
        Put(Lengths-257,5);Put(Ways-1,5);Put(19-4,4);
        // The code lengths are 0 to 15. Store each one in 4 plain bits, and leave out the three codes for repeats.
        for(int i=0;i<19;i++)Put(i<3?0u:4u,3);
        foreach(byte b in bits)Put(Turn(b,4),4);
        foreach(byte b in bitsWay)Put(Turn(b,4),4);
        var to=packed;
        ulong hold=held;int have=heldBits,spot=at;
        for(int i=0;i<count;i++){
            ulong token=tokens[i];
            // Less than 64 bits are ever held: 7 from before and at most 48 new ones, or 30 and then 30 for a whole pixel.
            if(token<Pair){
                uint a=code[token&255],b=code[token>>8&255];
                ulong two=a&0xffff|(ulong)(b&0xffff)<<(int)(a>>16);
                int size=(int)((a>>16)+(b>>16));
                hold|=two<<have;have+=size;
                BinaryPrimitives.WriteUInt64LittleEndian(to.AsSpan(spot),hold);
                spot+=have>>3;hold>>=have&~7;have&=7;
                a=code[token>>16&255];b=code[token>>24];
                two=a&0xffff|(ulong)(b&0xffff)<<(int)(a>>16);
                hold|=two<<have;have+=(int)((a>>16)+(b>>16));
            }else if(token<Lone){
                int length=(int)(token>>16&0xffff),back=(int)(token&0xffff)+1,step=Step(length),way=Way(back);
                uint a=code[step],b=codeWay[way];
                hold|=(ulong)(a&0xffff)<<have;have+=(int)(a>>16);
                int extra=StepBits(step);
                hold|=(ulong)(uint)(length-3&(1<<extra)-1)<<have;have+=extra;
                hold|=(ulong)(b&0xffff)<<have;have+=(int)(b>>16);
                extra=WayBits(way);
                hold|=(ulong)(uint)(back-1&(1<<extra)-1)<<have;have+=extra;
            }else{
                uint a=code[token&255];
                hold|=(ulong)(a&0xffff)<<have;have+=(int)(a>>16);
            }
            BinaryPrimitives.WriteUInt64LittleEndian(to.AsSpan(spot),hold);
            spot+=have>>3;hold>>=have&~7;have&=7;
        }
        at=spot;held=hold;heldBits=have;
        Put(code[End]&0xffff,(int)(code[End]>>16));
        if(heldBits>0)Put(0,8-heldBits);
    }

    void Put(uint value,int size)
    {
        held|=(ulong)value<<heldBits;heldBits+=size;
        while(heldBits>=8){packed[at++]=(byte)held;held>>=8;heldBits-=8;}
    }

    /// <summary>Deflate reads codes from their highest bit.</summary>
    static uint Turn(uint value,int size)
    {
        uint turned=0;
        for(int i=0;i<size;i++)turned|=(value>>i&1)<<size-1-i;
        return turned;
    }

    /// <summary>Huffman's codes: the more often a symbol comes, the shorter it is, up to 15 bits.</summary>
    static void Codes(int[] often,byte[] bits,uint[] code)
    {
        int n=often.Length;
        var weight=new long[n*2];
        var parent=new int[n*2];
        var line=new System.Collections.Generic.PriorityQueue<int,long>();
        for(int less=0;;less++){
            Array.Clear(bits);
            line.Clear();
            // If a code is too long, bring the counts closer together and try again.
            for(int i=0;i<n;i++)if(often[i]>0)line.Enqueue(i,weight[i]=(often[i]>>less)+1);
            int next=n;
            // One symbol alone still needs one bit.
            if(line.Count==1){bits[line.Peek()]=1;break;}
            while(line.Count>1){
                int a=line.Dequeue(),b=line.Dequeue();
                parent[a]=parent[b]=next;
                line.Enqueue(next,weight[next]=weight[a]+weight[b]);
                next++;
            }
            int top=next-1,deepest=0;
            for(int i=0;i<n;i++){
                if(often[i]==0)continue;
                int deep=0;
                for(int k=i;k!=top;k=parent[k])deep++;
                deepest=Math.Max(deepest,deep);
                bits[i]=(byte)Math.Min(deep,255);
            }
            if(deepest<=15)break;
        }
        uint value=0;
        for(int size=1;size<=15;size++){
            for(int i=0;i<n;i++)if(bits[i]==size)code[i]=Turn(value++,size)|(uint)size<<16;
            value<<=1;
        }
    }

    int Open(ReadOnlySpan<byte> kind)
    {
        int from=at+4;
        kind.CopyTo(packed.AsSpan(from));
        at=from+4;
        return from;
    }
    void Close(int from)
    {
        BinaryPrimitives.WriteInt32BigEndian(packed.AsSpan(from-4),at-from-4);
        BinaryPrimitives.WriteUInt32BigEndian(packed.AsSpan(at),~Check(packed.AsSpan(from,at-from)));
        at+=4;
    }

    // The checksum of a chunk, eight bytes at a time.
    static readonly uint[] table=Table();
    static uint[] Table()
    {
        var all=new uint[8*256];
        for(uint i=0;i<256;i++){
            uint c=i;
            for(int k=0;k<8;k++)c=(c&1)!=0?0xedb88320^c>>1:c>>1;
            all[i]=c;
        }
        for(int i=256;i<all.Length;i++)all[i]=all[all[i-256]&255]^all[i-256]>>8;
        return all;
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static uint Check(ReadOnlySpan<byte> data)
    {
        uint sum=uint.MaxValue;
        var t=table;
        for(;data.Length>=8;data=data[8..]){
            ulong n=BinaryPrimitives.ReadUInt64LittleEndian(data)^sum;
            sum=t[7*256+(int)(n&255)]^t[6*256+(int)(n>>8&255)]^t[5*256+(int)(n>>16&255)]^t[4*256+(int)(n>>24&255)]^
                t[3*256+(int)(n>>32&255)]^t[2*256+(int)(n>>40&255)]^t[256+(int)(n>>48&255)]^t[(int)(n>>56)];
        }
        foreach(byte b in data)sum=t[(byte)(sum^b)]^sum>>8;
        return sum;
    }
}
