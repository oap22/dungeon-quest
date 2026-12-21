# World-scale check using copies of the weather study's square, spill and rain.
extends Node2D

const FACES = ["e","ne","n","nw","w","sw","s","se"]
const RATE := 32
const LENGTH := 240
var hero = preload("res://play/traveller.tscn").instantiate()
var motion = preload("res://play/motion.gd").new()
var rain = preload("res://rainfall.gd").new()
var rings = preload("res://rainfall.gd").new()
var shadow := Polygon2D.new()
var spill := Sprite2D.new()
var anchor := Vector2(314,476)
var tick := 0
var clock := 0.0

func _ready():
    get_window().content_scale_size = Vector2i(960,540)
    get_window().size = Vector2i(960,540)
    var square := Sprite2D.new()
    square.centered = false
    square.texture = preload("res://city-square.png")
    square.position = Vector2(-48,-36)
    add_child(square)
    position = Vector2(48,-12)
    spill.centered = false
    spill.position = Vector2(332,312)
    spill.texture = preload("res://spill.png")
    spill.hframes = 4
    spill.vframes = 4
    var additive := CanvasItemMaterial.new()
    additive.blend_mode = CanvasItemMaterial.BLEND_MODE_ADD
    spill.material = additive
    add_child(spill)
    rings.ground = true
    add_child(rings)
    for j in 32:
        var angle := TAU*j/32.0
        shadow.polygon = shadow.polygon + PackedVector2Array([Vector2(cos(angle)*18,sin(angle)*4)])
    shadow.color = Color(0.012,0.015,0.045,0.62)
    add_child(shadow)
    var lighting := ShaderMaterial.new()
    lighting.shader = preload("res://traveller.gdshader")
    hero.material = lighting
    hero.scale = Vector2.ONE*0.5
    add_child(hero)
    var sky := CanvasLayer.new()
    add_child(sky)
    sky.add_child(rain)
    pose()
    if "--capture" in OS.get_cmdline_user_args():
        set_process(false)
        record.call_deferred()

func pose():
    if tick == 0:
        anchor = Vector2(314,476)
        motion.level = 0
        motion.phase = 0.0
    var face := clampi(1+floori((tick-83)/14.0),0,8)%8
    var moving := tick >= 24 and tick < 201
    anchor += motion.step(moving,-face*TAU/8.0)*0.5
    motion.display(hero,FACES[face])
    hero.position = anchor.round()
    shadow.position = hero.position-Vector2(0,2)
    var light := Vector2(515,323)
    hero.material.set_shader_parameter("lamp_delta",(light-hero.position)*2.0)
    spill.frame = floori(tick/(RATE*0.08))%16
    for layer in [rain,rings]:
        layer.tick = floori(tick/(RATE*0.06))
        layer.queue_redraw()

func _process(delta):
    clock += RATE*delta
    while clock >= 1.0:
        clock -= 1.0
        tick = (tick+1)%LENGTH
        pose()

func record():
    for i in LENGTH:
        tick = i
        pose()
        await RenderingServer.frame_post_draw
        var image := get_viewport().get_texture().get_image()
        if image.get_size()!=Vector2i(960,540) or image.save_png("res://.godot/town%03d.png"%i)!=OK:
            push_error("Capture error at tick %d" % i)
            get_tree().quit(1)
            return
    print("Town capture complete at ",hero.position," over ",LENGTH," frames")
    get_tree().quit()
