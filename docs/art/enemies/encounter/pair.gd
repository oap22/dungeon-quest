extends "res://gloamwing/study.gd"

const COURT = preload("res://encounter/court.png")
const Mudbells = preload("res://preview.gd")
const LENGTH := 240
var crabs := Mudbells.new()
var moment := 0
var slow := false
var drizzle := Node2D.new()

func _ready() -> void:
    get_window().content_scale_size = Vector2i(544,180)
    get_window().size = Vector2i(1088,360)
    crabs.process_mode = Node.PROCESS_MODE_DISABLED
    crabs.create_pair(false)
    add_child(crabs)
    add_child(drizzle)
    drizzle.draw.connect(draw_rain)
    recording = "--capture" in OS.get_cmdline_user_args()
    stage(0)
    if recording:
        capture()

func stage(index: int) -> void:
    moment = index
    tick = (index + 51) % PERIOD
    crabs.pose_at(index*20)
    for side in 2:
        var delta_pos := Vector2(side*104-3,66)
        crabs.actors[side].position += delta_pos
        crabs.shadows[side].position += delta_pos
    queue_redraw()
    drizzle.queue_redraw()

func flight_x(phase: int) -> int:
    return 154 + roundi(52*cos((phase-80)*TAU/PERIOD))

func _draw() -> void:
    for side in 2:
        var origin := Vector2(side*272,0)
        draw_texture(COURT,origin)
        draw_moth(side,origin)

func draw_rain() -> void:
    if not rain:
        return
    for i in 135:
        var y := posmod(i*47 + moment*3,180)
        var x := posmod(i*113 - y/3,272)
        for offset in [0,272]:
            var point := Vector2(x+offset,y)
            drizzle.draw_line(point,point+Vector2(-2,6),Color(0.59,0.8,1,0.22))

func _process(delta: float) -> void:
    if not frozen and not recording:
        elapsed = fmod(elapsed + delta * (12.5 if slow else 50.0), LENGTH)
        stage(int(elapsed))

func _unhandled_key_input(event: InputEvent) -> void:
    if event.is_pressed() and not event.is_echo() and not recording:
        match event.keycode:
            KEY_SPACE: frozen = not frozen
            KEY_R: rain = not rain
            KEY_S: slow = not slow
            KEY_LEFT, KEY_RIGHT:
                frozen = true
                elapsed = posmod(moment + (1 if event.keycode == KEY_RIGHT else -1), LENGTH)
        stage(int(elapsed))

func capture() -> void:
    DirAccess.make_dir_recursive_absolute("user://pair")
    for i in LENGTH:
        stage(i)
        await RenderingServer.frame_post_draw
        var shot := get_viewport().get_texture().get_image()
        if shot.get_size() != Vector2i(544,180) or shot.save_png("user://pair/%03d.png" % i) != OK:
            push_error(str(shot.get_size()))
            get_tree().quit(1)
            return
    print("Captured ",LENGTH," paired frames")
    get_tree().quit()
