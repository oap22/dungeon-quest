# Art-only camera pass. Motion is driven by the walk sheet's foot contacts.
extends Node2D
var frame_size: Vector2i
@export var jog := false
var duration := 8.64
var camera := Camera2D.new()
var feet := preload("res://feet.gd").new()
var rain := preload("res://rainfall.gd").new()
var hero: Sprite2D
var spill: Sprite2D
var rings: Node2D
var elapsed := 0.0

func sprite(tex: Texture2D, pos: Vector2, cols:=1, rows:=1) -> Sprite2D:
    var s := Sprite2D.new()
    s.texture = tex
    s.centered = false
    s.hframes = cols
    s.vframes = rows
    s.position = pos
    add_child(s)
    return s

func _ready():
    duration = 4.5 if jog else 8.64
    frame_size = get_window().content_scale_size
    get_window().move_to_center()
    sprite(preload("res://city-square.png"),Vector2(-48,-36))
    spill = sprite(preload("res://spill.png"),Vector2(332,312),4,4)
    var add := CanvasItemMaterial.new()
    add.blend_mode = CanvasItemMaterial.BLEND_MODE_ADD
    spill.material = add
    rings = preload("res://rainfall.gd").new()
    rings.ground = true
    add_child(rings)
    feet.setup("jog" if jog else "north")
    add_child(feet)
    hero = sprite(preload("res://joined-north.png"),Vector2.ZERO,6,4)
    if jog:
        hero.texture = preload("res://jog-north.png")
    hero.offset = Vector2(-40,-95)
    var light := ShaderMaterial.new()
    light.shader = preload("res://traveller.gdshader")
    hero.material = light
    add_child(camera)
    var sky := CanvasLayer.new()
    add_child(sky)
    sky.add_child(rain)
    pose(0.0)
    if "--capture" in OS.get_cmdline_user_args():
        set_process(false)
        record.call_deferred()

func pose(t: float):
    var step := floori(t*(32.0 if jog else 25.0))
    hero.frame = step%24
    hero.position = Vector2(432,484-round(step*(1.125 if jog else 0.75)))
    feet.pose(hero.frame,hero.position)
    var door := Vector2(432,264)-hero.position
    var lamp := Vector2(515,323)-hero.position
    hero.material.set_shader_parameter("lamp_delta",lamp.lerp(door,smoothstep(0.0,1.0,(388.0-hero.position.y)/48.0)))
    spill.frame = floori(t/0.08)%16
    camera.position = Vector2(432,249+round(80*(1.0-t/duration)))
    camera.force_update_scroll()
    for effect in [rain,rings]:
        effect.tick = floori(t/0.06)
        effect.queue_redraw()

func _process(delta: float):
    elapsed = fmod(elapsed+delta,duration)
    pose(elapsed)

func record():
    var prefix := "jog" if jog else "arrival"
    var count := ceili(duration*60)
    for i in count:
        pose(i/60.0)
        await RenderingServer.frame_post_draw
        var image := get_viewport().get_texture().get_image()
        if image.get_size()!=frame_size or image.save_png("res://.godot/%s%03d.png"%[prefix,i])!=OK:
            get_tree().quit(1)
            return
    print("Captured ",count," frames, final anchor ",hero.position)
    get_tree().quit()
