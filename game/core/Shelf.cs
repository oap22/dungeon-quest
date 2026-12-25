using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Godot;

/// <summary>Pictures by name. Work named with Later is done on other threads, or right away when somebody needs the picture first.</summary>
/// <remarks>The title needs one picture of more than eighty, so it does not wait for the rest.</remarks>
internal sealed class Shelf
{
    readonly ConcurrentDictionary<string,Image> ready=new();
    readonly ConcurrentDictionary<string,Lazy<bool>> due=new();
    readonly ConcurrentQueue<Lazy<bool>> queue=new();
    readonly List<Task> hands=new();
    Thread quiet;
    volatile bool closed;

    public Image this[string key]
    {
        get=>TryGetValue(key,out var image)?image:throw new KeyNotFoundException(key);
        set=>ready[key]=value;
    }
    public bool ContainsKey(string key)=>ready.ContainsKey(key) || due.ContainsKey(key);
    public bool TryGetValue(string key,out Image image)
    {
        if(ready.TryGetValue(key,out image))return true;
        // Value waits if another thread is already making it, and throws if the file is missing.
        return due.TryGetValue(key,out var work) && work.Value && ready.TryGetValue(key,out image);
    }
    /// <summary>Promise pictures. The work must put every one of them on the shelf.</summary>
    public void Later(Action make,params string[] keys)
    {
        var work=new Lazy<bool>(()=>{make();return true;});
        foreach(string key in keys)due[key]=work;
        queue.Enqueue(work);
    }
    /// <summary>Somebody plays, so the hands may work ahead. A check or a sheet of pictures ends too soon to gain from it.</summary>
    public bool Eager{get;private set;}
    /// <summary>Start on the promises. One core stays free for the game.</summary>
    public void Start(bool eager)
    {
        for(int i=Math.Clamp(System.Environment.ProcessorCount-1,1,4);i>0;i--)Hire();
        if(!(Eager=eager))return;
        // The pictures come first. Then one thread compiles, and more would only take the cores from the game.
        var first=hands.ToArray();
        quiet=Warmth.Quietly(()=>{Task.WaitAll(first);Warmth.Compile(()=>closed);});
    }
    void Hire()
    {
        hands.RemoveAll(hand=>hand.IsCompleted);
        hands.Add(Task.Run(()=>{
            while(!closed)
                try{
                    if(queue.TryDequeue(out var work))_=work.Value;
                    else return;
                }catch(Exception ex){GD.PrintErr(ex);}
        }));
    }
    /// <summary>Do some work on another thread while the game goes on. Call it from the game's own thread.</summary>
    /// <remarks>Name the pictures that it will put on the shelf.</remarks>
    public void Soon(Action work,params string[] keys)
    {
        Later(work,keys);
        // One hand is enough, so the other cores stay with the game.
        if(hands.TrueForAll(hand=>hand.IsCompleted))Hire();
    }
    /// <summary>The engine must not close while a thread still talks to it.</summary>
    public void Close(){closed=true;Task.WaitAll(hands.ToArray());quiet?.Join();}
}
/// <summary>Compiles the game's own code before it is needed, so that the first picture of a place does not wait for it.</summary>
static class Warmth
{
    /// <summary>A thread for work that nobody waits for. The system runs it after the threads that draw.</summary>
    internal static Thread Quietly(Action work)
    {
        var thread=new Thread(()=>{try{work();}catch(Exception ex){GD.PrintErr(ex);}}){IsBackground=true,Priority=ThreadPriority.BelowNormal};
        thread.Start();
        return thread;
    }
    /// <summary>Compile everything, with the painters first.</summary>
    internal static void Compile(Func<bool> closed)
    {
        RuntimeHelpers.RunClassConstructor(typeof(Outfit).TypeHandle);
        var types=typeof(Room).Assembly.GetTypes().Where(type=>!type.ContainsGenericParameters && !type.IsSubclassOf(typeof(Delegate))).OrderBy(Turn)
            // The first sound of a place comes in the middle of the game.
            .Concat([typeof(AudioStream),typeof(AudioStreamWav),typeof(AudioStream.MethodName),typeof(AudioStreamWav.MethodName),typeof(AudioStreamPlayer),typeof(AudioStreamPlayer.MethodName)]).ToArray();
        // Code that is tuned from the start comes out better after its class is ready, so it goes last.
        foreach(bool tuned in new[]{false,true})foreach(var type in types)
            foreach(var method in type.GetMethods(all).Concat<MethodBase>(type.GetConstructors(all)).Where(method=>Whole(method) && Tuned(method)==tuned)){
                if(closed())return;
                RuntimeHelpers.PrepareMethod(method.MethodHandle);
            }
    }
    const BindingFlags all=BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.DeclaredOnly;
    static bool Whole(MethodBase method)=>!method.IsAbstract && !method.ContainsGenericParameters;
    static bool Tuned(MethodBase method)=>(method.MethodImplementationFlags&MethodImplAttributes.AggressiveOptimization)!=0;
    static int Turn(Type type)
    {
        while(type.DeclaringType!=null)type=type.DeclaringType;
        return type==typeof(Canvas) || type==typeof(Outfit)?0:type==typeof(Room)?1:2;
    }
}
/// <summary>A few large pictures of one kind. Each is painted from a few facts of the story, and the oldest makes room for a new one.</summary>
/// <param name="room">How many stay. More than the ones that somebody can walk to next only fill the memory.</param>
/// <param name="paint">Only looks at the facts, because another thread may run it.</param>
/// <param name="drop">Gives the memory of a finished picture back, if the collector does not do that alone.</param>
internal sealed class Several<TFacts,TMade>(int room,Func<TFacts,TMade> paint,Action<TMade> drop=null) where TFacts:struct,IEquatable<TFacts>
{
    // The last one is the newest.
    readonly List<(TFacts Facts,Lazy<TMade> Made)> kept=new();
    int Find(TFacts facts)
    {
        for(int i=kept.Count-1;i>=0;i--)if(kept[i].Facts.Equals(facts))return i;
        return -1;
    }
    /// <summary>Paint it on another thread, unless it is here already.</summary>
    public void Promise(TFacts now,Shelf shelf)
    {
        if(Find(now)>=0)return;
        var work=Begin(now);
        shelf.Soon(()=>_=work.Value);
    }
    /// <summary>The picture for these facts, for this frame. Waits for the other thread, or paints it here if nobody started.</summary>
    public TMade For(TFacts now)
    {
        int at=Find(now);
        if(at<0)return Begin(now).Value;
        var one=kept[at];
        // The one in use stays the newest, so a promise never throws it away.
        if(at<kept.Count-1){kept.RemoveAt(at);kept.Add(one);}
        return one.Made.Value;
    }
    public bool Shows(TFacts now)=>Find(now) is >=0 and var at && kept[at].Made.IsValueCreated;
    /// <summary>Paint something more on another thread, from a picture that was promised before.</summary>
    public void After(TFacts now,Action<TMade> then,Shelf shelf)
    {
        int at=Find(now);
        if(at<0)return;
        var made=kept[at].Made;
        shelf.Soon(()=>then(made.Value));
    }
    Lazy<TMade> Begin(TFacts now)
    {
        if(kept.Count==room){
            // Work that another thread still does is left to the collector.
            if(kept[0].Made.IsValueCreated)drop?.Invoke(kept[0].Made.Value);
            kept.RemoveAt(0);
        }
        Lazy<TMade> made=new(()=>paint(now));
        kept.Add((now,made));
        return made;
    }
}
/// <summary>One large picture that is painted from a few facts of the story. Another thread can paint it before somebody walks in.</summary>
internal sealed class Early<TFacts,TMade>(Func<TFacts,TMade> paint) where TFacts:struct,IEquatable<TFacts>
{
    TFacts facts;
    Lazy<TMade> made;
    /// <summary>Paint it on another thread, unless this is the picture that is here already.</summary>
    public void Promise(TFacts now,Shelf shelf)
    {
        if(made!=null && facts.Equals(now))return;
        var work=Begin(now);
        shelf.Soon(()=>_=work.Value);
    }
    /// <summary>The picture for these facts. Waits for the other thread, or paints it here if nobody started.</summary>
    public TMade For(TFacts now)=>made!=null && facts.Equals(now)?made.Value:Begin(now).Value;
    /// <summary>Somebody changed the picture by hand, so that it shows new facts.</summary>
    public void Mend(TFacts now)=>facts=now;
    public bool Shows(TFacts now)=>made is {IsValueCreated:true} && facts.Equals(now);
    Lazy<TMade> Begin(TFacts now)
    {
        facts=now;
        return made=new(()=>paint(now));
    }
}
