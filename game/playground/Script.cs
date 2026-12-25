using Godot;
using Godot.NativeInterop;

[ScriptPath("res://playground/Street.cs")]
public partial class Street
{
    static readonly StringName ready="_Ready",physics="_PhysicsProcess",input="_Input";
    protected override bool HasGodotClassMethod(in godot_string_name method)=>
        method==ready || method==physics || method==input || base.HasGodotClassMethod(method);
}
