using Godot;
using Godot.NativeInterop;

[ScriptPath("res://playground/Street.cs")]
public partial class Street
{
    static readonly StringName[] events=Events.Of(typeof(Street));
    protected override bool HasGodotClassMethod(in godot_string_name method)=>Events.Has(events,method) || base.HasGodotClassMethod(method);
}
