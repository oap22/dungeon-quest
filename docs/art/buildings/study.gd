extends Node2D

const NATIVE_SIZE := Vector2i(960, 540)

@onready var rain: Sprite2D = $Rain


func _ready() -> void:
    var args := OS.get_cmdline_user_args()
    if "--capture" not in args:
        return
    var index := args.find("--capture")
    if index + 2 >= args.size():
        push_error("Pass the rain and clear PNG output paths after --capture.")
        get_tree().quit(1)
        return
    capture.call_deferred(args[index + 1], args[index + 2])


func _unhandled_key_input(event: InputEvent) -> void:
    if event is InputEventKey and event.pressed and not event.echo and event.keycode == KEY_R:
        rain.visible = not rain.visible


func capture(rain_path: String, clear_path: String) -> void:
    await RenderingServer.frame_post_draw
    if not save_native_frame(rain_path):
        get_tree().quit(1)
        return
    rain.hide()
    await RenderingServer.frame_post_draw
    get_tree().quit(0 if save_native_frame(clear_path) else 1)


func save_native_frame(path: String) -> bool:
    var frame := get_viewport().get_texture().get_image()
    if frame.get_size() != NATIVE_SIZE or frame.save_png(path) != OK:
        push_error("Expected a 960 × 540 PNG at " + path)
        return false
    print("Saved ", frame.get_size(), " camera pass at ", path)
    return true
