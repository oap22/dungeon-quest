# Isolated art playback harness. No input or gameplay simulation.
extends Node2D

const CYCLE := 0.88
const SECONDS := 8 * CYCLE
const FPS := 60
const WINDOW := Vector2i(384,216)
const LAMP := Vector2(357,71)
var comparison := false
var wide := false
var village := false
var detailed := false
var elapsed := 0.0
var capture := "--capture" in OS.get_cmdline_user_args()
var hero: Sprite2D
var camera := Camera2D.new()
var feet := preload("res://feet.gd").new()
var shadow := Polygon2D.new()
var patch := preload("res://opening.tscn").instantiate()
var rain := Sprite2D.new()

func _ready():
    if not comparison:
        var window = get_window()
        window.content_scale_size = WINDOW
        window.size = WINDOW * 2
        window.move_to_center()
    var street := Sprite2D.new()
    street.texture = preload("res://street.png")
    if wide:
        street.texture = preload("res://verge.png")
        street.position = Vector2(-96,-96)
    if village:
        street.texture = preload("res://village.png")
        street.position = Vector2(-224,-224)
    street.centered = false
    add_child(street)
    patch.position = Vector2(240,40)
    add_child(patch)
    patch.get_node("Lantern").texture = preload("res://tall.png")
    patch.get_node("Lantern").position.y = -24
    patch.get_node("Light").texture = preload("res://street-light.png")
    patch.get_node("Paving").hide()
    patch.get_node("Rain").hide()
    patch.get_node("AnimationPlayer").stop()
    for j in 32:
        var angle = TAU*j/32.0
        shadow.polygon = shadow.polygon + PackedVector2Array([Vector2(cos(angle)*17,sin(angle)*5)])
    shadow.color = Color(0.012,0.015,0.045,0.66)
    add_child(shadow)
    shadow.visible = not detailed
    add_child(feet)
    feet.visible = detailed
    if detailed:
        feet.setup("east")
    hero = Sprite2D.new()
    hero.texture = preload("res://Walk.png")
    hero.hframes = 24
    hero.vframes = 8
    hero.centered = false
    hero.offset = Vector2(-80,-99)
    if detailed:
        hero.texture = preload("res://joined-east.png")
        hero.hframes = 6
        hero.vframes = 4
        hero.offset = Vector2(-40,-95)
    var material_light := ShaderMaterial.new()
    material_light.shader = preload("res://traveller.gdshader")
    hero.material = material_light
    add_child(hero)
    add_child(camera)
    var screen := CanvasLayer.new()
    add_child(screen)
    rain.texture = preload("res://screen-rain.png")
    rain.centered = false
    rain.hframes = 8
    rain.vframes = 12
    rain.texture_filter = CanvasItem.TEXTURE_FILTER_NEAREST
    screen.add_child(rain)
    if wide:
        # Match rain to the old view in the overlap and continue outside it.
        rain.position = Vector2(240,216) if village else Vector2(96,86)
        for dx in [-384,0,384]:
            for dy in [-216,0,216]:
                if dx == 0 and dy == 0:
                    continue
                var extra = rain.duplicate()
                extra.position += Vector2(dx,dy)
                screen.add_child(extra)
                rain.frame_changed.connect(func(): extra.frame = rain.frame)
    pose(0)
    if comparison:
        set_process(false)
    elif capture:
        set_process(false)
        record.call_deferred()

func pose(t: float):
    var cycles := t/CYCLE
    var weather_frame := int(t/0.06) % 48
    for layer in ["Light","Rings"]:
        patch.get_node(layer).frame = weather_frame
    rain.frame = int(t/0.06) % 96
    # The rough sheet moves the grounded boot forward in source order.
    # Reverse its cycle so the planted boot instead travels with the street.
    if not detailed:
        hero.frame = 48 + posmod(-roundi(cycles*24),24)
        hero.position = Vector2(224+round(cycles*32),174)
    if detailed:
        # 96 sheet pixels per cycle, displayed at half scale. Each exposure
        # travels two screen pixels to keep the contact boot over its stone.
        var step := int(t*25)
        hero.frame = step % 24
        hero.position = Vector2(224 + step*2,174)
        feet.pose(hero.frame,hero.position)
    shadow.position = hero.position + Vector2(0,2)
    var dx = hero.position.x-LAMP.x
    shadow.scale.x = 1.0 + 0.25*exp(-pow(dx/58.0,2))
    hero.material.set_shader_parameter("lamp_delta",LAMP-hero.position)
    camera.position = hero.position - Vector2(0,146 if village else (97 if wide else 65))
    if detailed:
        camera.position.x = 224 + floor(t*50)
    camera.force_update_scroll()

func _process(delta: float):
    elapsed = fmod(elapsed+delta,SECONDS)
    pose(elapsed)

func record():
    for i in int(ceil(SECONDS*FPS)):
        pose(float(i)/FPS)
        await RenderingServer.frame_post_draw
        var image := get_viewport().get_texture().get_image()
        if image.get_size() != WINDOW or image.save_png("res://.godot/pass%03d.png" % i) != OK:
            push_error("Frame capture failed at %d, size %s" % [i,image.get_size()])
            get_tree().quit(1)
            return
    print("Captured 8 walk cycles at 60 fps, final feet ",hero.position)
    get_tree().quit()
