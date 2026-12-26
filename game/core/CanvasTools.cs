using System;
using System.Buffers;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

public sealed partial class Canvas
{
    /// <summary>Write the picture as a PNG on another thread, from a copy of its pixels. Call Files.Finish before the game ends.</summary>
    public void Keep(string path)=>Files.Add(path,pixels,Width,Height);

    /// <summary>PNG files for checks and art review. The story proof writes thousands, and the engine's writer took longer than the drawing.</summary>
    internal static class Files
    {
        sealed class Copy{internal uint[] Pixels;internal int Width,Height;}
        // The newest pictures wait here. The story keeps some names again and again, and only the last picture of a name counts.
        const int Waits=32;
        static readonly Dictionary<string,Copy> waiting=new();
        static readonly LinkedList<string> order=new();
        static readonly SemaphoreSlim room=new(48);
        static readonly Dictionary<string,Task> open=new();
        static readonly ConcurrentBag<PngWriter> writers=new();
        internal static void Add(string path,uint[] pixels,int width,int height)
        {
            if(waiting.Remove(path,out var copy)){
                order.Remove(path);
                ArrayPool<uint>.Shared.Return(copy.Pixels);
            }
            copy=new(){Pixels=ArrayPool<uint>.Shared.Rent(width*height),Width=width,Height=height};
            Array.Copy(pixels,copy.Pixels,width*height);
            waiting[path]=copy;
            order.AddLast(path);
            if(order.Count>Waits)Write();
        }
        /// <summary>The file is there, or on its way.</summary>
        internal static bool Has(string path)=>waiting.ContainsKey(path) || open.ContainsKey(path) || File.Exists(path);
        /// <summary>Wait for every file. Throws if one could not be written.</summary>
        internal static void Finish()
        {
            while(order.Count>0)Write();
            var all=open.Values.ToArray();
            open.Clear();
            Task.WaitAll(all);
        }
        /// <summary>Write the picture that has waited longest on another thread.</summary>
        static void Write()
        {
            string path=order.First.Value;
            order.RemoveFirst();
            waiting.Remove(path,out var copy);
            // A picture with the same name replaces the one before it.
            if(open.TryGetValue(path,out var before))before.GetAwaiter().GetResult();
            // A full queue waits here, so the copies cannot fill the memory.
            room.Wait();
            open[path]=Task.Run(()=>{
                if(!writers.TryTake(out var writer))writer=new();
                try{
                    using var file=File.Create(path,1);
                    file.Write(writer.Pack(copy.Pixels.AsSpan(0,copy.Width*copy.Height),copy.Width,copy.Height));
                }finally{writers.Add(writer);ArrayPool<uint>.Shared.Return(copy.Pixels);room.Release();}
            });
        }
    }
}
