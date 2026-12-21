extends Node2D

const TURNS = [preload("res://compass/turn0.png"),preload("res://compass/turn1.png")]
const HOVERS = [preload("res://compass/hover0.png"),preload("res://compass/hover1.png")]
const CRAB = preload("res://compass/mudbell.png")
const MOTH = preload("res://compass/gloamwing.png")
const SEED = preload("res://gloamwing/seed.png")
const COURT = preload("res://encounter/court.png")
const ATTACK = preload("res://mudbell.tres")
const DIP = preload("res://gloamwing/study.gd").DIP
const HEADINGS = ["N","NE","E","SE","S","SW","W","NW"]
const STARTS = [Vector2(-39,16),Vector2(-39,-16),Vector2(-16,-39),Vector2(16,-39),
    Vector2(39,-16),Vector2(39,16),Vector2(16,39),Vector2(-16,39)]
var ticks := 0.0
var gallery := false
var world := false
var recording := false
var paused := false
var manual := false
var facing := 0
var heading := 0.0
var offset := Vector2.ZERO
var distance := 0.0
var firing := -1.0
var walking := false

func _ready() -> void:
    var args := OS.get_cmdline_user_args()
    gallery = "--attacks" in args
    world = "--world" in args
    recording = "--capture" in args
    resize_view()
    if recording:
        capture()
    elif "--check" in args:
        check_controls()

func resize_view() -> void:
    var size := Vector2i(1024,512) if gallery else Vector2i(416,360)
    if world and not gallery:
        size = Vector2i(960,540)
    get_window().content_scale_size = size
    get_window().size = size if gallery or world else size*2

func _process(delta: float) -> void:
    if recording or paused:
        return
    ticks = fmod(ticks+delta*50,120 if gallery else 256)
    if manual:
        var input := Input.get_vector("ui_left","ui_right","ui_up","ui_down")
        walking = input != Vector2.ZERO and firing < 0
        if walking:
            facing = posmod(roundi(input.angle()/(PI/4))+2,8)
            var next := (offset+input*50*delta).clamp(Vector2(-43,-30),Vector2(43,30))
            distance += offset.distance_to(next)
            offset = next
        var turn := wrapf(facing*4-heading,-16.0,16.0)
        heading = fposmod(heading+clampf(turn,-25*delta,25*delta),32.0)
        if firing >= 0:
            firing += delta*50
            if firing >= 120:
                firing = -1
    queue_redraw()

func _unhandled_key_input(event: InputEvent) -> void:
    if recording or not event.is_pressed() or event.is_echo():
        return
    match event.keycode:
        KEY_V:
            world = not world
            gallery = false
            resize_view()
        KEY_A:
            gallery = not gallery
            manual = false
            ticks = 0
            resize_view()
        KEY_ESCAPE:
            manual = false
            paused = false
            firing = -1
        KEY_P: paused = not paused
        KEY_LEFT, KEY_RIGHT, KEY_UP, KEY_DOWN, KEY_SPACE:
            if not gallery:
                if not manual:
                    offset = Vector2.ZERO
                    facing = int(ticks)/32
                    heading = facing*4
                    manual = true
                if event.keycode == KEY_SPACE and firing < 0:
                    heading = facing*4
                    firing = 0
    queue_redraw()

func crab_frame(t: int) -> int:
    var ms := t*20
    for i in ATTACK.get_frame_count(&"early"):
        ms -= roundi(10*ATTACK.get_frame_duration(&"early",i))
        if ms < 0:
            return 8+i
    return 8

func draw_actor(kind: int, late: int, dir: int, ground: Vector2, phase: int, attack: int, subdir: int = -1) -> void:
    var aim := Vector2.UP.rotated(dir*PI/4)
    var center := ground
    var frame := phase % 8
    var t := attack
    var at := int(ticks)
    var flight_pose := at%16
    if subdir < 0:
        subdir = dir*4
    if kind == 0:
        if attack >= 0:
            frame = crab_frame(attack)
    else:
        var height := 15 + roundi(2*sin(at*PI/8))
        var miss := int(ticks)%64 - 16
        if attack >= 0:
            t += late*8
            miss = attack-16
        if late == 1 and miss >= 0 and miss < DIP.size():
            height -= DIP[miss]
            if miss < 16:
                flight_pose = 16+miss
        if t >= 48 and t < 84:
            frame = 16+mini((t-48)/2,11)
            height = 15+mini((t-48)/3,6)
        elif t >= 84 and t < 92:
            frame = 28+(t-84)/2
            height = 25-(t-84)
        center.y -= height
    for j in range(-9,10):
        var w := roundi((29-kind*7)*sqrt(1-j*j/100.0))
        draw_rect(Rect2(ground+Vector2(-w,j+11),Vector2(2*w,1)),Color(0,0.02,0.08,0.54))
    var src := Rect2(128*frame,128*(dir+8*late),128,128)
    var texture: Texture2D = CRAB if kind == 0 else MOTH
    if kind == 0 and attack < 0:
        texture = TURNS[late]
        src = Rect2(128*frame,128*subdir,128,128)
    elif kind == 1 and (t < 48 or t >= 92):
        texture = HOVERS[late]
        src = Rect2(128*flight_pose,128*subdir,128,128)
    draw_texture_rect_region(texture,Rect2(center-Vector2(64,64),Vector2(128,128)),src)
    if kind == 1 and t >= 56 and t < 84:
        var muzzle := center + (aim*Vector2(15,22 if aim.y < -0.1 else 15)).round()
        draw_circle(muzzle,10,Color(1,.58,.12,.2))
        for i in 5:
            var pt := muzzle+Vector2.from_angle(i*TAU/5+t*.07)*(30-(t-56)*.96)
            draw_rect(Rect2(pt.round(),Vector2(2,2)),Color("ffdf74"))
    if kind == 1 and t >= 84 and t < 93:
        var start := aim*Vector2(15,22 if aim.y < -0.1 else 15)
        var shot := ground-Vector2(0,21)+(start+aim*(t-84)*4).round()
        draw_circle(shot,9,Color(1,.53,.10,.18))
        draw_set_transform(shot,(dir-4)*PI/4)
        draw_texture(SEED,Vector2(-10,-16))
        draw_set_transform(Vector2.ZERO)

func _draw() -> void:
    var n := int(ticks)
    for row in (4 if gallery else 2):
        for col in (8 if gallery else 2):
            var late := row%2 if gallery else col
            var kind := row/2 if gallery else row
            var dir := col if gallery else n/32
            var size := Vector2(128,128) if gallery else Vector2(208,180)
            if world and not gallery:
                size = Vector2(480,270)
            var origin := Vector2(col,row)*size
            var ground := origin + size/2 + Vector2(0,kind*(18 if gallery else 23))
            var phase := n/2
            var attack := n if gallery else -1
            var src := Rect2(Vector2(32,0) if not gallery else Vector2(65,22),size)
            if world and not gallery:
                for x in range(0,480,160):
                    for y in range(0,270,90):
                        draw_texture_rect_region(COURT,Rect2(origin+Vector2(x,y),Vector2(160,90)),Rect2(52,44,160,90))
            else:
                draw_texture_rect_region(COURT,Rect2(origin,size),src)
            if manual:
                dir = facing
                ground += offset.round()
                attack = int(firing)
                if kind == 0:
                    phase = int(distance/2) if walking else 0
            elif not gallery:
                var progress := float(n%32)/32 if kind == 1 else float((n%32)/2)/16
                var path: Vector2 = STARTS[dir].lerp(STARTS[(dir+1)%8],progress)
                ground += (path if kind == 0 else path*.72).round()
            var subdir := dir*4
            if manual:
                subdir = roundi(heading)%32
            elif not gallery:
                subdir += maxi(0,(n%32-24)/2)
            draw_actor(kind,late,dir,ground,phase,attack,subdir)
            draw_rect(Rect2(origin,size),Color("091327"),false,2)
    var direction: String = HEADINGS[facing if manual else n/32] if not gallery else "All"
    get_window().title = "Dungeon Quest  •  " + direction + "    Arrows move   Space attacks   A gallery   V world   Esc demo"

func capture() -> void:
    var path := "user://directions" if not gallery else "user://attacks"
    if world:
        path = "user://enemy-scale"
    DirAccess.make_dir_recursive_absolute(path)
    for i in range(120 if gallery else 256):
        ticks = i
        queue_redraw()
        await RenderingServer.frame_post_draw
        var image := get_viewport().get_texture().get_image()
        if image.save_png(path+"/%03d.png" % i) != OK:
            get_tree().quit(1)
            return
    print("Captured ",path)
    await get_tree().process_frame
    get_tree().quit()

func check_controls() -> void:
    for dir in 8:
        var axis := Vector2.UP.rotated(dir*PI/4).round()
        var event := InputEventKey.new()
        event.keycode = KEY_UP
        event.pressed = true
        _unhandled_key_input(event)
        var actions := []
        if axis.x != 0:
            actions.append("ui_right" if axis.x > 0 else "ui_left")
        if axis.y != 0:
            actions.append("ui_down" if axis.y > 0 else "ui_up")
        for action in actions:
            Input.action_press(action)
        var start := offset
        _process(0.08)
        for action in actions:
            Input.action_release(action)
        if facing != dir or not (offset-start).normalized().is_equal_approx(axis.normalized()):
            push_error("Movement failed for " + HEADINGS[dir])
            get_tree().quit(1)
            return
        event.keycode = KEY_SPACE
        _unhandled_key_input(event)
        _process(1.2)
        if facing != dir or firing != 60:
            push_error("Attack failed for " + HEADINGS[dir])
            get_tree().quit(1)
            return
        _process(1.2)
    print("PASS eight input vectors and direction-locked attacks")
    get_tree().quit()
