using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

public sealed partial class Canvas
{
    /// <summary>Write the picture as a PNG on another thread, from a copy of its pixels. Call Files.Finish before the game ends.</summary>
    public void Keep(string path)=>Files.Add(path,pixels,Width,Height);

    /// <summary>PNG files for checks and art review. The story proof writes thousands, and the engine's writer took longer than the drawing.</summary>
    internal static class Files
    {
        static readonly SemaphoreSlim room=new(48);
        static readonly Dictionary<string,Task> open=new();
        internal static void Add(string path,uint[] pixels,int width,int height)
        {
            // A picture with the same name replaces the one before it.
            if(open.TryGetValue(path,out var before))before.GetAwaiter().GetResult();
            // A full queue waits here, so the copies cannot fill the memory.
            room.Wait();
            var copy=System.Buffers.ArrayPool<uint>.Shared.Rent(width*height);
            Array.Copy(pixels,copy,width*height);
            open[path]=Task.Run(()=>{
                try{Write(path,copy.AsSpan(0,width*height),width,height);}
                finally{System.Buffers.ArrayPool<uint>.Shared.Return(copy);room.Release();}
            });
        }
        /// <summary>The file is there, or on its way.</summary>
        internal static bool Has(string path)=>open.ContainsKey(path) || File.Exists(path);
        /// <summary>Wait for every file. Throws if one could not be written.</summary>
        internal static void Finish()
        {
            var all=open.Values.ToArray();
            open.Clear();
            Task.WaitAll(all);
        }
        static void Write(string path,ReadOnlySpan<uint> pixels,int width,int height)
        {
            var packed=new MemoryStream(1<<17);
            using(var zip=new ZLibStream(packed,CompressionLevel.Fastest,true)){
                // Each row starts with its filter. 2 stores the difference from the row above, which is mostly zero here.
                int stride=width*4;
                var line=new byte[stride+1];
                var bytes=MemoryMarshal.AsBytes(pixels);
                for(int y=0;y<height;y++){
                    var row=bytes.Slice(y*stride,stride);
                    if(y==0)row.CopyTo(line.AsSpan(1));
                    else{
                        line[0]=2;
                        Under(row,bytes.Slice((y-1)*stride,stride),line.AsSpan(1));
                    }
                    zip.Write(line);
                }
            }
            using var file=File.Create(path);
            file.Write([137,80,78,71,13,10,26,10]);
            var head=new byte[13];
            BinaryPrimitives.WriteInt32BigEndian(head,width);
            BinaryPrimitives.WriteInt32BigEndian(head.AsSpan(4),height);
            head[8]=8;head[9]=6;
            Chunk(file,"IHDR"u8,head);
            Chunk(file,"IDAT"u8,packed.GetBuffer().AsSpan(0,(int)packed.Length));
            Chunk(file,"IEND"u8,default);
        }
        static void Under(ReadOnlySpan<byte> row,ReadOnlySpan<byte> above,Span<byte> to)
        {
            int i=0;
            for(int wide=System.Numerics.Vector<byte>.Count;i<=row.Length-wide;i+=wide)
                (new System.Numerics.Vector<byte>(row[i..])-new System.Numerics.Vector<byte>(above[i..])).CopyTo(to[i..]);
            for(;i<row.Length;i++)to[i]=(byte)(row[i]-above[i]);
        }
        static void Chunk(Stream file,ReadOnlySpan<byte> kind,ReadOnlySpan<byte> data)
        {
            Span<byte> number=stackalloc byte[4];
            BinaryPrimitives.WriteInt32BigEndian(number,data.Length);
            file.Write(number);file.Write(kind);file.Write(data);
            BinaryPrimitives.WriteUInt32BigEndian(number,~Check(Check(uint.MaxValue,kind),data));
            file.Write(number);
        }
        static readonly uint[] table=Table();
        static uint[] Table()
        {
            var all=new uint[256];
            for(uint i=0;i<256;i++){
                uint c=i;
                for(int k=0;k<8;k++)c=(c&1)!=0?0xedb88320^c>>1:c>>1;
                all[i]=c;
            }
            return all;
        }
        static uint Check(uint sum,ReadOnlySpan<byte> data)
        {
            foreach(byte b in data)sum=table[(byte)(sum^b)]^sum>>8;
            return sum;
        }
    }
}
