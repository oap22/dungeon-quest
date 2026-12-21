extends Node2D

var camera := Camera2D.new()
var hero := Sprite2D.new()
var feet := preload("res://feet.gd").new()
var rain := preload("res://rainfall.gd").new()
var sheets := {}
var route: Array
var lights: Array
var elapsed := 0.0
var tick := 0
var drops := []
var glints := []

func data(file: String):
    return JSON.parse_string(FileAccess.get_file_as_string("res://city/"+file+".json"))

func art(file: String):
    return load("res://city/"+file+".png")

func _ready():
    var stage = data("stage")
    lights = stage.lights
    route = data("route")
    var pivots = data("pivots")
    var quay := Sprite2D.new()
    quay.texture = art("quay")
    quay.centered = false
    quay.position.y = -120
    quay.z_index = -1
    add_child(quay)
    for item in stage.props:
        var prop := Sprite2D.new()
        var pivot = pivots[item.kind].foot_pivot
        prop.texture = art(item.kind)
        prop.centered = false
        prop.position = Vector2(item.at[0],item.at[1])
        prop.offset = -Vector2(pivot[0],pivot[1])
        prop.z_index = item.at[1]
        add_child(prop)
    for dir in ["n","nw","w","sw"]:
        sheets[dir] = art(dir)
    for step in route:
        feet.tracks.append(step.boots)
    add_child(feet)
    hero.centered = false
    hero.offset = Vector2(-40,-95)
    hero.hframes = 6
    hero.vframes = 4
    hero.material = ShaderMaterial.new()
    hero.material.shader = preload("res://city_light.gdshader")
    add_child(hero)
    add_child(camera)
    var sky := CanvasLayer.new()
    add_child(sky)
    sky.add_child(rain)
    var rng := RandomNumberGenerator.new()
    rng.seed = 48
    for i in 175:
        var p := Vector2(rng.randi_range(0,1439),rng.randi_range(308,412))
        if p.x>978 and p.x<1150:
            p = Vector2(rng.randi_range(1015,1080),rng.randi_range(0,281))
        drops.append(p)
    for i in 390:
        var p := Vector2(rng.randi_range(1014,1086),rng.randi_range(0,555))
        if i%2==0:
            var l = lights[rng.randi_range(0,lights.size()-1)]
            p = Vector2(l[0]+rng.randi_range(-18,18),l[1]+rng.randi_range(83,147))
        elif p.y>281 and p.y<415:
            continue
        if p.y<284 and i%2==0: continue
        glints.append([p,i%2,rng.randi_range(2,11)])
    pose(0.0)
    if "--capture" in OS.get_cmdline_user_args() or "--test-views" in OS.get_cmdline_user_args():
        set_process(false)
        record.call_deferred()

func _draw():
    for i in glints.size():
        var g = glints[i]
        var c := Color("82beff") if g[1] else Color("ffbc4c")
        c.a = .46*pow(maxf(0,sin(i*52+tick*.27)),3)
        draw_rect(Rect2(g[0]+Vector2(round(2*sin(i+tick*.28)),0),Vector2(g[2],1)),c)
    for i in drops.size():
        var age := posmod(tick-i*17,83)
        if age>12: continue
        var col := Color(.52,.76,1,(13-age)*.046)
        var p: Vector2 = drops[i]
        if age<2: draw_line(p-Vector2(1,2),p,col)
        for k in 36:
            if k%9==0: continue
            var angle := TAU*k/36
            var dot := Vector2(cos(angle),.45*sin(angle))*age
            draw_rect(Rect2(p+dot.round(),Vector2.ONE),col)

func pose(t: float):
    var index := mini(floori(t*32),route.size()-1)
    var step = route[index]
    hero.texture = sheets[step.dir]
    hero.frame = step.frame
    var next = route[mini(index+1,route.size()-1)]
    hero.position = Vector2(step.x,step.y).lerp(Vector2(next.x,next.y),t*32-index).round()
    hero.z_index = int(hero.position.y)
    feet.pose(index,hero.position)
    var sources := [Vector2(435,223)-hero.position]
    for l in lights:
        sources.append(Vector2(l[0],l[1])-hero.position)
    var centre := Vector2(0,-45)
    sources.sort_custom(func(a,b): return centre.distance_squared_to(a)<centre.distance_squared_to(b))
    hero.material.set_shader_parameter("lamps",PackedVector2Array(sources.slice(0,6)))
    var focus := Vector2.ZERO
    for j in range(-24,25):
        var at := clampf(t*32+j,0,route.size()-1)
        var a = route[int(at)]
        var b = route[mini(int(at)+1,route.size()-1)]
        focus += Vector2(a.x,a.y).lerp(Vector2(b.x,b.y),at-int(at))
    focus /= 49
    camera.position = Vector2(clampf(focus.x-75,480,960),focus.y-54-60*smoothstep(7,11,t)).round()
    camera.force_update_scroll()
    tick = floori(t/.06)
    rain.tick = tick
    rain.queue_redraw()
    queue_redraw()

func _process(delta: float):
    elapsed = fmod(elapsed+delta,route.size()/32.0)
    pose(elapsed)

func record():
    var count := ceili(route.size()*60.0/32)
    var frames := [0,112,260,370,480,563,667] if "--test-views" in OS.get_cmdline_user_args() else range(count)
    for i in frames:
        pose(i/60.0)
        await RenderingServer.frame_post_draw
        var image := get_viewport().get_texture().get_image()
        if image.get_size()!=Vector2i(960,540) or image.save_png("res://.godot/city%03d.png"%i)!=OK:
            get_tree().quit(1)
            return
    print("Captured ",frames.size()," frames, final anchor ",hero.position)
    get_tree().quit()
