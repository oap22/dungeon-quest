# Art preview only. The traveller scenes require no script or shader.
extends Node2D

const STEP_COUNT := 24
const FPS := 32
const PERIOD := STEP_COUNT * 5
const LAMP := Vector2(357,71)
const DIRECTIONS = ["e","se","s","sw","w","nw","n","ne"]
const REVIEW := 240
var motion := preload("res://play/motion.gd").new()
var steady := "--steady" in OS.get_cmdline_user_args() or "--coarse" in OS.get_cmdline_user_args()
var manual := false
var moving := false
var travel := Vector2.ZERO
var tick := 0
var clock := 0.0
var paused := false
var direction := 0
var hero: AnimatedSprite2D = preload("res://play/traveller.tscn").instantiate()
var camera := Camera2D.new()
var shadow := Polygon2D.new()
var patch := preload("res://opening.tscn").instantiate()
var rain := Sprite2D.new()

func _ready():
    var street := Sprite2D.new()
    street.texture = preload("res://street.png")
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
        shadow.polygon = shadow.polygon + PackedVector2Array([Vector2(cos(angle)*13,sin(angle)*3.3)])
    shadow.color = Color(0.012,0.015,0.045,0.64)
    add_child(shadow)
    var material_light := ShaderMaterial.new()
    material_light.shader = preload("res://traveller.gdshader")
    hero.material = material_light
    add_child(hero)
    hero.pause()
    apply_grid("--coarse" in OS.get_cmdline_user_args())
    camera.zoom = Vector2.ONE*3.0
    add_child(camera)
    var screen := CanvasLayer.new()
    add_child(screen)
    rain.texture = preload("res://screen-rain.png")
    rain.centered = false
    rain.scale = Vector2.ONE*3
    rain.hframes = 8
    rain.vframes = 12
    rain.texture_filter = CanvasItem.TEXTURE_FILTER_NEAREST
    screen.add_child(rain)
    if steady:
        pose(0)
    else:
        start_review()
    if "--capture" in OS.get_cmdline_user_args():
        set_process(false)
        record.call_deferred()

func apply_grid(coarse: bool):
    hero.sprite_frames = preload("res://pixel/jog.tres") if coarse else preload("res://play/jog.tres")
    hero.offset = Vector2(-40,-95) if coarse else Vector2(-80,-190)
    hero.scale = Vector2.ONE * (2.0 if coarse else 1.0)/3.0
    hero.material.set_shader_parameter("sheet_scale", 2.0 if coarse else 1.0)

func weather(frame: int):
    var weather_frame := floori(frame/(FPS*0.06))
    for layer in ["Light","Rings"]:
        patch.get_node(layer).frame = weather_frame % 48
    rain.frame = weather_frame % 96

func pose(frame: int):
    weather(frame)
    hero.animation = "jog_" + DIRECTIONS[direction]
    hero.frame = frame % STEP_COUNT
    # An eastbound crossing, or a short strip in the chosen direction.
    var distance_px := (frame-PERIOD/2.0)*6.0
    var angle := direction*TAU/8.0
    if direction != 0:
        distance_px = (frame % 48-24)*6.0
    var step := Vector2(cos(angle),sin(angle)*0.375)*distance_px
    hero.position = Vector2(352,174)+step.round()/3.0
    follow(frame,1.0)

func follow(frame: float, weight: float):
    shadow.position = hero.position + Vector2(0,-1.2)
    shadow.color.a = 0.57 + weight*0.1*cos(TAU*(frame-4)/12.0)
    var dx = hero.position.x-LAMP.x
    shadow.scale.x = 1.0 + 0.25*exp(-pow(dx/58.0,2))
    hero.material.set_shader_parameter("lamp_delta",(LAMP-hero.position)*3.0)
    camera.position = hero.position - Vector2(0,65)
    camera.force_update_scroll()


func start_review():
    motion.phase = 0.0
    motion.level = 0
    direction = 0
    moving = false
    travel = Vector2(-288,0)
    tick = 0
    show_motion()

func show_motion():
    weather(tick)
    motion.display(hero,DIRECTIONS[direction])
    hero.position = Vector2(352,174)+travel.round()/3.0
    follow(motion.phase,motion.weight())

func advance_review():
    tick += 1
    if not manual:
        if tick >= REVIEW:
            start_review()
            return
        # First leave from rest, turn in the lantern pool, then take off again.
        moving = (tick >= 24 and tick < 69) or (tick >= 157 and tick < 202)
        if tick >= 90 and tick < 154 and (tick-90)%8 == 0:
            direction = (direction+7)%8
    var angle := direction*TAU/8.0
    travel += motion.step(moving,angle)
    if manual:
        travel = travel.clamp(Vector2(-385,-3),Vector2(375,42))
    show_motion()

func _unhandled_key_input(event: InputEvent):
    if not event.is_pressed() or event.is_echo():
        return
    match event.keycode:
        KEY_RIGHT, KEY_LEFT:
            manual = true
            direction = (direction+(1 if event.keycode==KEY_RIGHT else 7))%8
        KEY_SPACE: paused = not paused
        KEY_J:
            if steady: return
            manual = true
            moving = not moving
        KEY_HOME:
            manual = false
            start_review()
        KEY_P:
            if steady: apply_grid(hero.offset.x == -80)
        KEY_R: rain.visible = not rain.visible
        _: return
    if steady:
        pose(int(clock))
    else:
        show_motion()

func _process(delta: float):
    if paused: return
    clock += delta*FPS
    if steady:
        clock = fmod(clock,PERIOD)
        pose(int(clock))
    else:
        while clock >= 1.0:
            clock -= 1.0
            advance_review()

func record():
    var count := PERIOD if steady else REVIEW
    var log_file := FileAccess.open("res://.godot/" + ("steady" if steady else "motion") + ".csv", FileAccess.WRITE)
    var prefix := "pass" if steady else "motion"
    for i in count:
        if steady:
            pose(i)
        elif i > 0:
            advance_review()
        log_file.store_csv_line([str(i),DIRECTIONS[direction],str(motion.level),str(roundi(motion.phase)%24),str(travel.x),str(travel.y)])
        await RenderingServer.frame_post_draw
        var image := get_viewport().get_texture().get_image()
        if image.get_size() != Vector2i(1152,648) or image.save_png("res://.godot/%s%03d.png" % [prefix,i]) != OK:
            push_error("Capture failed at %d" % i)
            get_tree().quit(1)
            return
    print("Captured ", count, " frames, final feet ",hero.position)
    get_tree().quit()
