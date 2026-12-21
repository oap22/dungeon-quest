extends "res://compass/compass.gd"

const CYCLE := 192

func _ready() -> void:
    get_window().content_scale_size = Vector2i(464,300)
    get_window().size = Vector2i(928,600)
    recording = "--capture" in OS.get_cmdline_user_args()
    if recording:
        capture()

func _process(delta: float) -> void:
    if not recording and not paused:
        ticks = fmod(ticks+delta*50,CYCLE)
        queue_redraw()

func _unhandled_key_input(event: InputEvent) -> void:
    if event.is_pressed() and not event.is_echo() and not recording:
        if event.keycode == KEY_P:
            paused = not paused
        elif event.keycode in [KEY_LEFT,KEY_RIGHT]:
            paused = true
            ticks = fposmod(ticks + (2 if event.keycode == KEY_RIGHT else -2),CYCLE)
            queue_redraw()

func _draw() -> void:
    var n := int(ticks)
    for row in 2:
        for side in 2:
            var origin := Vector2(232*side,150*row)
            draw_texture_rect_region(COURT,Rect2(origin,Vector2(232,150)),Rect2(28,20,232,150))
            var travel := roundi(-42*cos(n*TAU/CYCLE))
            var ground := origin+Vector2(116+travel*(1-2*row),99)
            draw_actor(1,side,2+4*row,ground,n/2,-1)
            draw_rect(Rect2(origin,Vector2(232,150)),Color("0b1424"),false,2)

func capture() -> void:
    DirAccess.make_dir_recursive_absolute("user://profile")
    for i in range(CYCLE):
        ticks = i
        queue_redraw()
        await RenderingServer.frame_post_draw
        var view := get_viewport().get_texture().get_image()
        if view.save_png("user://profile/%03d.png" % i) != OK:
            get_tree().quit(1)
            return
    print("PASS 192 profile frames")
    await get_tree().process_frame
    get_tree().quit()
