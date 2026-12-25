using Godot;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

/// <summary>Bodies that a second thread models before they are needed.</summary>
/// <remarks>
/// A creature that moves shows its next pose soon, so that pose can wait here. A pose that nobody
/// foresaw is modelled on the spot, so the picture never depends on the second thread.
/// Building a body reads only what it was given.
/// </remarks>
sealed class Molds<T> where T:notnull
{
    const int Most=96;
    readonly Dictionary<T,Lazy<(Canvas.Sheet Body,int Crown)>> ready=new();
    readonly Queue<T> order=new();
    static readonly ConcurrentQueue<Action> waiting=new();
    static int busy;

    /// <summary>Model this body on the second thread, if it is not there yet.</summary>
    public void Soon(T key,Func<Clay> build)
    {
        if(ready.ContainsKey(key))return;
        // The oldest guess goes when there are too many.
        while(ready.Count>=Most && order.TryDequeue(out var old))ready.Remove(old);
        var mold=new Lazy<(Canvas.Sheet,int)>(()=>{var clay=build();return (clay.Done(),clay.Crown);});
        ready[key]=mold;order.Enqueue(key);
        // If a build fails, the one who asks for the body gets the error.
        waiting.Enqueue(()=>{try{_=mold.Value;}catch(Exception){}});
        if(Interlocked.CompareExchange(ref busy,1,0)==0)Task.Run(Work);
    }
    static void Work()
    {
        do{
            while(waiting.TryDequeue(out var next))next();
            Volatile.Write(ref busy,0);
        }while(!waiting.IsEmpty && Interlocked.CompareExchange(ref busy,1,0)==0);
    }
    /// <summary>Take a body out. When the second thread is at it now, wait for it.</summary>
    public bool Take(T key,out (Image Body,int Crown) made)
    {
        made=default;
        if(!ready.Remove(key,out var mold))return false;
        var (body,crown)=mold.Value;
        made=(Canvas.Finish(body),crown);
        return true;
    }
    public void Clear(){ready.Clear();order.Clear();}
}
