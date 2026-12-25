using System;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;

/// <summary>Marks code that draws fights. It is tuned from its first call on, and that takes a few milliseconds, so a second thread does it before the first blow falls.</summary>
/// <remarks>The class with the marked methods has the mark too, so that the search is short.</remarks>
[AttributeUsage(AttributeTargets.Method|AttributeTargets.Constructor|AttributeTargets.Class)]
sealed class ReadyAttribute:Attribute
{
    static bool begun;
    /// <summary>Compile all marked code away from the game's own thread. Only the first call does something.</summary>
    /// <remarks>Call it after the first picture. Then the classes have their numbers, and the code comes out better.</remarks>
    internal static void Begin()
    {
        if(begun)return;
        begun=true;
        Warmth.Quietly(()=>{
            const BindingFlags all=BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.DeclaredOnly;
            foreach(var type in typeof(ReadyAttribute).Assembly.GetTypes()){
                if(!type.IsDefined(typeof(ReadyAttribute),false))continue;
                foreach(var method in type.GetMethods(all).Concat<MethodBase>(type.GetConstructors(all)))
                    if(method.IsDefined(typeof(ReadyAttribute),false))RuntimeHelpers.PrepareMethod(method.MethodHandle);
            }
        });
    }
}
