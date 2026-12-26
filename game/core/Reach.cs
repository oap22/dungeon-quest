using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Text;

/// <summary>Compiles the library code that the game's own code leads to and that comes without finished code.</summary>
/// <remarks>
/// A list of the game's own structs, or a sort by numbers, is library code that the runtime compiles for the game. It does so at
/// the first call, and that can be the first blow of a fight. Only the code that makes the call names it, so this reads the code.
/// </remarks>
sealed class Reach
{
    // Two calls deep finds most of what a step or a picture needs. Each further call costs more time and memory and finds less.
    const int Deep=2;
    const BindingFlags members=BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.DeclaredOnly;
    static readonly Assembly engine=typeof(Godot.Node).Assembly;
    readonly Dictionary<short,OpCode> codes=typeof(OpCodes).GetFields(BindingFlags.Public|BindingFlags.Static).Select(field=>(OpCode)field.GetValue(null)).ToDictionary(code=>code.Value);
    readonly HashSet<string> seen=new();
    readonly Queue<(MethodBase Method,int Depth)> next=new();

    /// <param name="own">The game's own methods. They are compiled already.</param>
    internal static void Compile(IEnumerable<MethodBase> own,Func<bool> closed)
    {
        var reach=new Reach();
        foreach(var method in own){
            if(closed())return;
            reach.Read(method,1);
        }
        while(!closed() && reach.next.TryDequeue(out var one))reach.Read(one.Method,one.Depth+1);
    }
    /// <summary>Go through the instructions of a method and take every method that they name.</summary>
    void Read(MethodBase method,int depth)
    {
        var code=method.GetMethodBody()?.GetILAsByteArray();
        if(code==null)return;
        var type=method.DeclaringType is {IsGenericType:true} home?home.GetGenericArguments():null;
        var own=method.IsGenericMethod?method.GetGenericArguments():null;
        for(int i=0;i<code.Length;){
            short value=code[i++];
            if(value==0xfe)value=(short)(0xfe00|code[i++]);
            var op=codes[value];
            if(op.OperandType==OperandType.InlineMethod)Take(method.Module.ResolveMethod(BitConverter.ToInt32(code,i),type,own),op==OpCodes.Newobj,depth);
            i+=op.OperandType switch{
                OperandType.InlineNone=>0,
                OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar=>1,
                OperandType.InlineVar=>2,
                OperandType.InlineI8 or OperandType.InlineR=>8,
                OperandType.InlineSwitch=>4+4*BitConverter.ToInt32(code,i),
                _=>4};
        }
    }
    void Take(MethodBase method,bool born,int depth)
    {
        var type=method.DeclaringType;
        bool generic=type.IsGenericType || method.IsGenericMethod;
        // The library brings finished code for its plain methods. The engine's part of it does not.
        if(!generic && type.Assembly!=engine)return;
        if(method.ContainsGenericParameters || type.IsSubclassOf(typeof(Delegate)) || !seen.Add(Shape(method)))return;
        if(!method.IsAbstract){
            RuntimeHelpers.PrepareMethod(method.MethodHandle,Arguments(method).Select(one=>one.TypeHandle).ToArray());
            if(depth<Deep)next.Enqueue((method,depth));
        }
        if(!generic)return;
        if(type.TypeInitializer is {} start)Take(start,false,depth);
        // The steps of a query hide behind an interface, so no code names their methods.
        if(born && !type.IsVisible)
            for(var part=type;part.IsGenericType;part=part.BaseType)
                foreach(var hidden in part.GetMethods(members))if(hidden.IsVirtual)Take(hidden,false,depth);
    }
    static IEnumerable<Type> Arguments(MethodBase method)=>
        (method.DeclaringType.IsGenericType?method.DeclaringType.GetGenericArguments():[]).Concat(method.IsGenericMethod?method.GetGenericArguments():[]);
    /// <summary>One text for all methods with the same finished code. All classes share one, and every struct has its own.</summary>
    static string Shape(MethodBase method)
    {
        var text=new StringBuilder(method.Module.Name).Append(method.MetadataToken);
        foreach(var type in Arguments(method))text.Append(' ').Append(type.IsValueType?type.TypeHandle.Value:0);
        return text.ToString();
    }
}
