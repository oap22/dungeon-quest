using System;
using System.Linq;
using System.Reflection;
using Godot;
using Godot.NativeInterop;

// The engine's code generators are off (see DungeonQuest.csproj). They wrote almost a megabyte of source that lets the engine
// find every method and field of a scene by name. Nothing here is called by name, and building and registering all of it cost
// time at each build and each start. What the engine does need is here: which file each scene script is in, and the events that it
// listens to. A new scene script needs a ScriptPath too.
[assembly:AssemblyHasScripts]

/// <summary>The engine events that a scene script answers: every public method of ours with a name like _Ready.</summary>
static class Events
{
    internal static StringName[] Of(Type type)
    {
        var found=new System.Collections.Generic.HashSet<string>();
        for(;type.Assembly==typeof(Events).Assembly;type=type.BaseType)
            foreach(var method in type.GetMethods(BindingFlags.Instance|BindingFlags.Public|BindingFlags.DeclaredOnly))
                if(method.IsVirtual && method.Name[0]=='_')found.Add(method.Name);
        return found.Select(name=>new StringName(name)).ToArray();
    }
    internal static bool Has(StringName[] events,in godot_string_name method)
    {
        foreach(var one in events)if(method==one)return true;
        return false;
    }
}

[ScriptPath("res://core/SatchelScreen.cs")]
public abstract partial class SatchelScreen {}

[ScriptPath("res://core/CountryLayer.cs")]
public abstract partial class CountryLayer {}

[ScriptPath("res://core/Room.cs")]
public partial class Room
{
    static readonly StringName[] events=Events.Of(typeof(Room));
    protected override bool HasGodotClassMethod(in godot_string_name method)=>Events.Has(events,method) || base.HasGodotClassMethod(method);
    public override void _ExitTree()
    {
        art.Close();
        WarmUp.Close();
        // After a failed check, keep the pictures that were made before it.
        try{Canvas.Files.Finish();}catch(Exception ex){GD.PrintErr(ex);}
    }
}
