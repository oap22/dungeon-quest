extends Node2D

const WINGS = preload("res://gloamwing/wings.png")
const SEED = preload("res://gloamwing/seed.png")
const STREET = preload("res://street.png")
const RAIN = preload("res://rain.png")
const PERIOD := 120
# The body loses height just after the missed beat, then overshoots on recovery.
const DIP := [0, 0, 0, 1, 1, 2, 3, 4, 5, 6, 7, 7, 6, 5, 3, 2, 1, 0, -1, -1, 0]
var tick := 0
var elapsed := 0.0
var frozen := false
var recording := false
var rain := true

func _ready() -> void:
    get_window().content_scale_size = Vector2i(336, 152)
    get_window().size = Vector2i(1008,456)
    recording = "--capture" in OS.get_cmdline_user_args()
    if recording:
        capture()

func _process(delta: float) -> void:
    if not frozen and not recording:
        elapsed = fmod(elapsed + delta * 50, PERIOD)
        tick = int(elapsed)
        queue_redraw()

func _unhandled_key_input(event: InputEvent) -> void:
    if event.is_pressed() and not event.is_echo() and not recording:
        match event.keycode:
            KEY_SPACE: frozen = not frozen
            KEY_R: rain = not rain
            KEY_LEFT, KEY_RIGHT:
                frozen = true
                tick = posmod(tick + (1 if event.keycode == KEY_RIGHT else -1), PERIOD)
                elapsed = tick
        queue_redraw()

func _draw() -> void:
    for side in 2:
        var origin := Vector2(168 * side,0)
        draw_texture(STREET,origin)
        draw_texture(STREET,origin+Vector2(0,96))
        draw_moth(side, origin)
        if rain:
            draw_texture(RAIN,origin)
            draw_texture(RAIN,origin+Vector2(0,100))

func flight_x(phase: int) -> int:
    return 84 + roundi(9*sin(phase*TAU/PERIOD))

func draw_moth(side: int, origin: Vector2) -> void:
    var t := tick
    # Less hesitation before the same open-wing warning.
    if side == 1:
        t = tick + 8
    # Match the half-open wing pose at both ends of the firing animation.
    var beat := posmod(tick if t < 48 else tick - PERIOD,16)
    var frame := beat / 2
    var bob := roundi(2*sin(beat*TAU/16))
    if side == 1 and tick >= 16 and tick < 16 + DIP.size():
        if tick < 32:
            frame += 8
        bob += DIP[tick-16]
    if t >= 48 and t < 84:
        frame = 16 + mini((t-48)/2,11)
        bob = -mini((t-48)/3,6)
    elif t >= 84 and t < 92:
        frame = 28 + (t-84)/2
        bob = -10 + (t-84)
    elif t >= 92:
        bob = roundi(lerpf(-2.0,float(bob),minf((t-92)/5.0,1.0)))
    var center := origin + Vector2(flight_x(tick),44+bob)
    var anchor := Vector2(center.x,73)
    for j in range(-9,10):
        var width := roundi(26*sqrt(1.0-j*j/100.0))
        draw_rect(Rect2(anchor+Vector2(-width,j),Vector2(2*width,1)),Color(0.01,0.02,0.08,0.55))
    var src := Rect2((frame%8)*96,(side*4+frame/8)*72,96,72)
    draw_texture_rect_region(WINGS,Rect2(center-Vector2(48,36),Vector2(96,72)),src)
    var muzzle := center+Vector2(0,12)
    if t >= 56 and t < 84:
        var power := minf(1.0,(t-56)/14.0)
        for radius in [16,12,8]:
            draw_circle(muzzle,radius,Color(1,0.61,0.08,power*0.095))
        for i in 5:
            var angle := i*TAU/5 + t*0.07
            var point := muzzle + Vector2.from_angle(angle)*(30-(t-56)*0.96)
            draw_rect(Rect2(point.round(),Vector2(2,2)),Color("ffdf74"))
    if t >= 84:
        var shot_x := flight_x(84-side*8)
        var shot := origin+Vector2(shot_x,50+(t-84)*4)
        draw_circle(shot,13,Color(1,0.53,0.1,0.15))
        draw_texture(SEED,shot-Vector2(10,16))

func capture() -> void:
    DirAccess.make_dir_recursive_absolute("user://gloamwing-injury")
    for i in PERIOD:
        tick = i
        queue_redraw()
        await RenderingServer.frame_post_draw
        var shot := get_viewport().get_texture().get_image()
        if shot.get_size() != Vector2i(336,152) or shot.save_png("user://gloamwing-injury/%03d.png" % i) != OK:
            push_error(str(shot.get_size()))
            get_tree().quit(1)
            return
    print("Captured ",PERIOD," Gloamwing frames")
    get_tree().quit()
