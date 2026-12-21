extends Node2D


func _ready() -> void:
	var args := OS.get_cmdline_user_args()
	if args.has("--verify"):
		get_tree().quit(_verify())
		return

	var capture := args.find("--capture")
	if capture != -1 and capture + 1 < args.size():
		await RenderingServer.frame_post_draw
		var frame := get_viewport().get_texture().get_image()
		get_tree().quit(frame.save_png(args[capture + 1]))


func _unhandled_key_input(event: InputEvent) -> void:
	if event.is_action_pressed(&"ui_cancel"):
		get_tree().quit()
	if event is InputEventKey and event.pressed and not event.echo:
		match event.physical_keycode:
			KEY_R:
				$Arrival/Rain.visible = not $Arrival/Rain.visible
			KEY_M:
				_set_map(not $Overhead.visible)


func _set_map(show_map: bool) -> void:
	$Arrival.visible = not show_map
	$Overhead.visible = show_map


func _verify() -> int:
	var expected := Vector2i(960, 540)
	if Vector2i(get_viewport_rect().size) != expected:
		push_error("Expected a 960 × 540 viewport.")
		return 1
	var layers := $Arrival.get_children()
	layers.append($Overhead)
	for sprite: Sprite2D in layers:
		if Vector2i(sprite.texture.get_size()) != expected or sprite.centered or sprite.position != Vector2.ZERO:
			push_error("Layer bounds or placement mismatch: " + sprite.name)
			return 1
	if texture_filter != CanvasItem.TEXTURE_FILTER_NEAREST:
		push_error("Expected nearest filtering.")
		return 1
	var key := InputEventKey.new()
	key.pressed = true
	key.physical_keycode = KEY_R
	_unhandled_key_input(key)
	if $Arrival/Rain.visible:
		return 1
	key.physical_keycode = KEY_M
	_unhandled_key_input(key)
	if not $Overhead.visible or $Arrival.visible:
		return 1
	print("Godot preview: 9 layers, 960 × 540, nearest sampling, rain and map toggles.")
	return 0
