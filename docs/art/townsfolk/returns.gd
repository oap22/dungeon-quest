extends Node2D

const VIEWS = ["S", "SE", "E", "NE", "N", "NW", "W", "SW"]
const STREET = preload("res://paving.png")
var clips: Array[SpriteFrames] = []
var actors: Array[AnimatedSprite2D] = []
var stages := [0, 2, 5, 7]
var facing := 0
var auto_turn := false
var ticks := 0
var travel := Vector2.ZERO

func library(stage: int) -> SpriteFrames:
    var result := SpriteFrames.new()
    var sheets := [load("res://merchant-%d-0.png" % stage), load("res://merchant-%d-1.png" % stage)]
    for direction in 8:
        for motion in ["idle", "walk"]:
            var key := StringName(motion + "_" + VIEWS[direction])
            result.add_animation(key)
            result.set_animation_loop(key, true)
            result.set_animation_speed(key, 1.0 / 0.06)
            for column in 48:
                var cell := AtlasTexture.new()
                cell.atlas = sheets[0 if motion == "idle" else 1]
                cell.region = Rect2((column % 24) * 64, (direction * 2 + int(column >= 24)) * 88, 64, 88)
                result.add_frame(key, cell)
    return result

func _ready() -> void:
    texture_filter = CanvasItem.TEXTURE_FILTER_NEAREST
    for i in 8:
        clips.append(library(i))
        var actor := AnimatedSprite2D.new()
        actor.centered = false
        actor.offset = Vector2(-32, -74)
        actor.position = Vector2(80 + 160 * (i % 4), 186 if i < 4 else 406)
        actor.scale = Vector2(2, 2)
        actors.append(actor)
        add_child(actor)
    refresh()
    actors[4].frame_changed.connect(advance)
    if "--verify-returns" in OS.get_cmdline_user_args():
        verify()
    if "--capture-returns" in OS.get_cmdline_user_args():
        await RenderingServer.frame_post_draw
        get_tree().quit(get_viewport().get_texture().get_image().save_png("res://godot-returns.png"))

func advance() -> void:
    ticks += 1
    travel += Vector2(1.875 * sin(facing * PI / 4), 0.975 * cos(facing * PI / 4))
    if auto_turn and ticks % 16 == 0:
        turn.call_deferred(1)
    queue_redraw()

func turn(change: int) -> void:
    facing = posmod(facing + change, 8)
    refresh()

func refresh() -> void:
    for i in 8:
        var actor := actors[i]
        var frame := actor.frame
        var progress := actor.frame_progress
        actor.set_block_signals(true)
        actor.sprite_frames = clips[stages[i % 4]]
        actor.play(("idle_" if i < 4 else "walk_") + VIEWS[facing])
        actor.set_frame_and_progress(frame, progress)
        actor.set_block_signals(false)
    queue_redraw()

func _unhandled_key_input(event: InputEvent) -> void:
    if not event.is_pressed() or event.is_echo():
        return
    match event.keycode:
        KEY_RIGHT, KEY_LEFT:
            auto_turn = false
            turn(1 if event.keycode == KEY_RIGHT else -1)
        KEY_SPACE:
            auto_turn = not auto_turn
        KEY_TAB:
            stages = [0, 1, 2, 3] if stages[1] == 2 else ([4, 5, 6, 7] if stages[0] == 0 else [0, 2, 5, 7])
            refresh()
    queue_redraw()

func _draw() -> void:
    var font := ThemeDB.fallback_font
    draw_rect(Rect2(0, 0, 640, 560), Color("10182a"))
    for i in 8:
        var x := 160 * (i % 4)
        var y := 35 if i < 4 else 255
        if i < 4:
            var label := "Arrival" if stages[i] == 0 else "Return %d" % stages[i]
            draw_string(font, Vector2(x, 23), label, HORIZONTAL_ALIGNMENT_CENTER, 160, 16, Color("ffda91"))
        var shift := posmod(roundi(travel.y), 48) if i >= 4 else 0
        var left := posmod(10 + roundi(travel.x), 160) if i >= 4 else 10
        for row in [0, 48, 96]:
            var height := mini(48, 105 - row)
            var width := mini(78, 160 - left)
            draw_texture_rect_region(STREET, Rect2(x + 2, y + row * 2, width * 2, height * 2), Rect2(left, shift, width, height))
            if width < 78:
                draw_texture_rect_region(STREET, Rect2(x + 2 + width * 2, y + row * 2, (78 - width) * 2, height * 2), Rect2(0, shift, 78 - width, height))
        draw_set_transform(Vector2(x + 84, y + 151), 0, Vector2(1, 0.34))
        draw_circle(Vector2.ZERO, 40, Color("071125db"))
        draw_set_transform(Vector2.ZERO)
    var mode := "turning" if auto_turn else "fixed"
    draw_string(font, Vector2(0, 497), "Idle above   /   Walk below     •     %s   %s" % [VIEWS[facing], mode], HORIZONTAL_ALIGNMENT_CENTER, 640, 17)
    draw_string(font, Vector2(0, 533), "Left / Right   Face     •     Space   Auto-turn     •     Tab   Stages", HORIZONTAL_ALIGNMENT_CENTER, 640, 15, Color("aec8e1"))

func verify() -> void:
    var count := 0
    for stage in 8:
        for m in 2:
            var path := "res://merchant-%d-%d.png" % [stage, m]
            var source := Image.load_from_file(path)
            var motion := "idle" if m == 0 else "walk"
            var imported: Image = clips[stage].get_frame_texture(motion + "_S", 0).atlas.get_image()
            assert(imported.get_size() == Vector2i(1536, 1408))
            var rect := Rect2i(Vector2i.ZERO, imported.get_size())
            var a := Image.create(1536, 1408, false, Image.FORMAT_RGBA8)
            var b := Image.create(1536, 1408, false, Image.FORMAT_RGBA8)
            a.blend_rect(source, rect, Vector2i.ZERO)
            b.blend_rect(imported, rect, Vector2i.ZERO)
            assert(a.get_data() == b.get_data())
            for direction in 8:
                var key := StringName(motion + "_" + VIEWS[direction])
                assert(clips[stage].get_frame_count(key) == 48)
                assert(clips[stage].get_animation_loop(key))
                assert(is_equal_approx(clips[stage].get_animation_speed(key), 1.0 / 0.06))
                for j in 48:
                    assert(clips[stage].get_frame_texture(key, j).region == Rect2((j % 24) * 64, (direction * 2 + int(j >= 24)) * 88, 64, 88))
                    count += 1
    print("Verified ", count, " frame regions, sheet pixels, alpha and timing")
    for actor in actors:
        actor.animation_looped.connect(func(): actor.set_meta("looped", true))
    await get_tree().create_timer(3.2).timeout
    for actor in actors:
        assert(actor.has_meta("looped"))
    for i in 8:
        turn(1)
        await get_tree().process_frame
        for actor in actors:
            assert(actor.is_playing() and str(actor.animation).ends_with("_" + VIEWS[facing]))
    print("All 8 actors looped and turned through all 8 facings")
    get_tree().quit()
