using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

/// <summary>Compiles the game's own methods on other threads while the title is up. Without it, each new place compiles its painters in its first frame.</summary>
internal static class WarmUp
{
    static readonly ConcurrentQueue<Type> queue=new();
    static readonly List<Task> hands=new();
    static volatile bool closed;

    internal static void Start()
    {
        if(hands.Count>0)return;
        // The places and their painters come first. Most of the rest is only met in a fight.
        var later=new List<Type>();
        foreach(var type in typeof(WarmUp).Assembly.GetTypes()){
            if(type.ContainsGenericParameters)continue;
            var home=type;
            while(home.DeclaringType!=null)home=home.DeclaringType;
            if(home==typeof(Room) || home==typeof(Canvas) || home==typeof(RiverPaint))queue.Enqueue(type);else later.Add(type);
        }
        foreach(var type in later)queue.Enqueue(type);
        // Two threads finish in about a second and leave room for the pictures of the first town.
        for(int i=Math.Clamp(System.Environment.ProcessorCount-2,1,2);i>0;i--)hands.Add(Task.Factory.StartNew(Compile,TaskCreationOptions.LongRunning));
    }
    static void Compile()
    {
        const BindingFlags own=BindingFlags.DeclaredOnly|BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
        while(queue.TryDequeue(out var type))
            foreach(var method in type.GetMembers(own)){
                if(closed)return;
                if(method is not MethodBase body || body.IsAbstract || body.IsStatic && body.IsConstructor || body.ContainsGenericParameters)continue;
                // A method that cannot be compiled now says so when somebody calls it.
                try{RuntimeHelpers.PrepareMethod(body.MethodHandle);}catch(Exception){}
            }
    }
    /// <summary>The game must not close in the middle of a method.</summary>
    internal static void Close(){closed=true;Task.WaitAll(hands.ToArray());}
}
