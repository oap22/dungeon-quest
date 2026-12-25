using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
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
    /// <summary>Start on the promises. One core stays free for the game.</summary>
    public void Start()
    {
        for(int i=Math.Clamp(System.Environment.ProcessorCount-1,1,4);i>0;i--)hands.Add(Task.Run(()=>{
            while(!closed && queue.TryDequeue(out var work))
                try{_=work.Value;}catch(Exception ex){GD.PrintErr(ex);}
        }));
    }
    /// <summary>The engine must not close while a thread still talks to it.</summary>
    public void Close(){closed=true;Task.WaitAll(hands.ToArray());}
}
