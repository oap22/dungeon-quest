extends Node2D

const CLIPS = preload("res://keykeeper.tres")
const PAVING = preload("res://stones.png")
var walker: AnimatedSprite2D
var cycles := 0
var elapsed := 0.0

func _ready() -> void:
    texture_filter = CanvasItem.TEXTURE_FILTER_NEAREST
    for i in 4:
        var actor := AnimatedSprite2D.new()
        actor.sprite_frames = CLIPS
        actor.centered = false
        actor.offset = Vector2(-32, -69)
        actor.scale = Vector2.ONE * (2 if i < 2 else 4)
        actor.position = Vector2(160 + 320 * (i % 2), 178 if i < 2 else 516)
        add_child(actor)
        actor.play(&"walk" if i % 2 else &"idle")
        if i == 1:
            walker = actor
            walker.animation_looped.connect(func(): cycles = (cycles + 1) % 3)
    if "--check" in OS.get_cmdline_user_args():
        verify()
    if "--capture" in OS.get_cmdline_user_args():
        capture()

func _process(delta: float) -> void:
    elapsed += delta
    queue_redraw()

func _draw() -> void:
    draw_rect(Rect2(0, 0, 640, 560), Color("111a30"))
    for side in 2:
        var x := side * 320
        var shift := (2 * walker.frame + 24 * cycles) if side else 0
        for row in [0, 72]:
            var height := mini(72, 120 - row)
            draw_texture_rect_region(PAVING, Rect2(x, row * 2, 320, height * 2), Rect2(0, shift, 160, height))
        draw_set_transform(Vector2(x + 170, 178), 0, Vector2(1, 0.36))
        draw_circle(Vector2.ZERO, 44, Color("08122ac0"))
        draw_set_transform(Vector2.ZERO)
        for i in 52:
            var u := (i * 73) % 320
            var v := (i * 37 + int(elapsed * 200)) % 256
            if abs(u - 160) > 42 and v < 228:
                draw_line(Vector2(x + u, v), Vector2(x + u - 3, v + 11), Color("86b7ff60"), 2)
    draw_rect(Rect2(319, 0, 2, 560), Color("36435f"))

func verify() -> void:
    var source := Image.load_from_file("res://keeper.png")
    var count := 0
    for clip in [&"idle", &"walk"]:
        assert(CLIPS.get_animation_loop(clip))
        assert(CLIPS.get_animation_speed(clip) == 12.5)
        assert(CLIPS.get_frame_count(clip) == (36 if clip == &"idle" else 12))
        for j in CLIPS.get_frame_count(clip):
            var tex: AtlasTexture = CLIPS.get_frame_texture(clip, j)
            assert(CLIPS.get_frame_duration(clip, j) == 1.0)
            var origin := Vector2i(count % 12 * 64, floori(count / 12.0) * 80)
            assert(tex.region == Rect2(origin, Vector2i(64, 80)))
            var imported := tex.atlas.get_image()
            for y in 80:
                for x in 64:
                    var pos := origin + Vector2i(x, y)
                    var a := source.get_pixelv(pos)
                    var b := imported.get_pixelv(pos)
                    assert(a.a == b.a and (a.a == 0 or a == b))
            count += 1
    print("Verified ", count, " frames, visible pixels, alpha, loop flags and timing")
    for actor in get_children():
        actor.animation_looped.connect(func(): actor.set_meta("looped", true))
    await get_tree().create_timer(3.1).timeout
    for actor in get_children():
        assert(actor.has_meta("looped"))
    print("All four AnimatedSprite2D instances looped")
    get_tree().quit()

func capture() -> void:
    await RenderingServer.frame_post_draw
    var result := get_viewport().get_texture().get_image().save_png("res://godot-preview.png")
    get_tree().quit(result)
