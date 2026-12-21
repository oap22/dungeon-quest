extends Node2D

const VIEWS = ["S", "SE", "E", "NE", "N", "NW", "W", "SW"]
var actors: Array[AnimatedSprite2D] = []
var facing := 0
var auto_turn := false
var stages := [0,2,5,7]

var beats: Array = []
var previous := [0,0,0,0,0,0,0,0]
var rolls := 0

# Reserve slot zero for seamless handover. Draw without replacement within a pass.
func roll() -> void:
    beats.clear()
    rolls += 1
    for stage in 8:
        var choices := range(1, stage+1)
        var slots := range(1,12)
        var row := []
        row.resize(12)
        row.fill(0)
        slots.shuffle()
        slots.resize([0,1,1,2,2,3,4,5][stage])
        slots.sort()
        for slot in slots:
            choices.shuffle()
            if choices.size()>1 and choices.back()==previous[stage]:
                choices.reverse()
            previous[stage]=choices.pop_back()
            row[slot]=previous[stage]
        beats.append(row)

func reroll() -> void:
    roll()
    refresh()

func library(stage: int, direction: int) -> SpriteFrames:
    var clips := SpriteFrames.new()
    for motion in [&"idle", &"walk"]:
        clips.add_animation(motion)
        clips.set_animation_loop(motion, true)
        clips.set_animation_speed(motion, 12.5 if motion == &"idle" else 25.0)
        var walk: bool = motion == &"walk"
        for j in (288 if walk else 144):
            var tick := j if walk else 2*j
            var i := j % 48
            var gesture: int = beats[stage][floori(tick/24.0)]
            var tile := AtlasTexture.new()
            tile.atlas = load("res://drawn-%d-%d.png" % [direction,gesture])
            tile.region = Rect2(160 * (i % 12), 200 * (floori(i / 12.0) + (4 if motion == &"walk" else 0)), 160, 200)
            clips.add_frame(motion, tile)
    return clips

func _ready() -> void:
    var args := OS.get_cmdline_user_args()
    if "--preview-plan" in args:
        seed(int(args[-1]))
        roll()
        var output := FileAccess.open("res://beats.json",FileAccess.WRITE)
        output.store_line(JSON.stringify(beats))
        output.close()
        print(beats)
        get_tree().quit()
        return
    if "--capture-drawn" in args or "--street" in args:
        beats = JSON.parse_string(FileAccess.get_file_as_string("res://beats.json"))
    else:
        roll()
    texture_filter = CanvasItem.TEXTURE_FILTER_NEAREST
    for i in 8:
        var actor := AnimatedSprite2D.new()
        actor.centered = false
        actor.offset = Vector2(-80, -190)
        actor.position = Vector2(96 + 184 * (i % 2) + 380 * (floori(i / 2.0) % 2), 218 + 236 * floori(i / 4.0))
        actors.append(actor)
        add_child(actor)
    refresh()
    if "--street" in OS.get_cmdline_user_args():
        street(OS.get_cmdline_user_args()[-1])
        return
    actors[1].frame_changed.connect(on_frame)
    actors[1].animation_looped.connect(reroll, CONNECT_DEFERRED)
    if "--inspect-contact" in OS.get_cmdline_user_args():
        inspect_contact()
    if "--verify-drawn" in OS.get_cmdline_user_args():
        verify()
    if "--capture-drawn" in OS.get_cmdline_user_args():
        for i in actors.size():
            actors[i].pause()
            actors[i].frame = 101 if i % 2 == 0 else 202
        await RenderingServer.frame_post_draw
        get_tree().quit(get_viewport().get_texture().get_image().save_png("res://godot-drawn.png"))

# Optional local comparison using the weather team's square and north-facing player.
func street(folder: String) -> void:
    get_window().content_scale_size = Vector2i(960,540)
    get_window().size = Vector2i(960,540)
    var square := Sprite2D.new()
    square.texture = ImageTexture.create_from_image(Image.load_from_file(folder.path_join("city-square.png")))
    square.position = Vector2(480,222)
    add_child(square)
    move_child(square,0)
    var player := Sprite2D.new()
    player.texture = ImageTexture.create_from_image(Image.load_from_file(folder.path_join("joined-north.png")))
    player.region_enabled = true
    player.region_rect = Rect2(0,0,80,108)
    player.position = Vector2(480,438)
    add_child(player)
    for i in actors.size():
        var actor := actors[i]
        actor.scale = Vector2(0.5,0.5)
        actor.position = Vector2(237+51*i+int(i/2)*29,408)
        actor.pause()
        actor.frame = 101 if i%2==0 else 202
    await RenderingServer.frame_post_draw
    get_tree().quit(get_viewport().get_texture().get_image().save_png("res://street.png"))

func on_frame() -> void:
    if auto_turn and actors[1].frame % 24 == 0:
        turn.call_deferred(1)

func turn(delta: int) -> void:
    facing = posmod(facing + delta,8)
    refresh()

func refresh() -> void:
    for i in 4:
        var frames := library(stages[i], facing)
        for j in 2:
            var actor := actors[2*i+j]
            var frame := actor.frame
            var phase := actor.frame_progress
            actor.set_block_signals(true)
            actor.sprite_frames = frames
            actor.play(&"idle" if j == 0 else &"walk")
            actor.set_frame_and_progress(frame,phase)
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
            stages = [0,1,2,3] if stages[1] == 2 else ([4,5,6,7] if stages[0] == 0 else [0,2,5,7])
            refresh()
    queue_redraw()

func _draw() -> void:
    var font := ThemeDB.fallback_font
    draw_rect(Rect2(0,0,760,540),Color("0b1221"))
    for i in 4:
        var x := 380*(i%2)
        var y := 236*floori(i/2.0)
        draw_rect(Rect2(x+4,y+4,372,228),Color("142038"))
        var caption := "Arrival" if not stages[i] else "Return %d" % stages[i]
        draw_string(font,Vector2(x, y+24),caption,HORIZONTAL_ALIGNMENT_CENTER,380,16,Color("ffcf89"))
        for j in 2:
            draw_set_transform(Vector2(x+96+j*184,y+218),0,Vector2(1,0.16))
            draw_circle(Vector2.ZERO,36,Color("0a1020"))
            draw_set_transform(Vector2.ZERO)
    draw_string(font,Vector2(0,496),"Idle on left   /   Walk on right     •     "+VIEWS[facing],HORIZONTAL_ALIGNMENT_CENTER,760,16)
    draw_string(font,Vector2(0,524),"Left / Right   Face      •      Space   Auto-turn      •      Tab   Stages",HORIZONTAL_ALIGNMENT_CENTER,760,15,Color("aec8e1"))

func verify() -> void:
    var count := 0
    for d in 8:
        for s in 8:
            var frames := library(s,d)
            var interruptions := 0
            for slot in 12:
                var tick := 24*slot+12
                var idle_sheet: Texture2D = frames.get_frame_texture("idle",floori(tick/2.0)).atlas
                var walk_sheet: Texture2D = frames.get_frame_texture("walk",tick).atlas
                assert(idle_sheet == walk_sheet)
                assert(idle_sheet.resource_path == "res://drawn-%d-%d.png" % [d, beats[s][slot]])
                if idle_sheet.resource_path != "res://drawn-%d-0.png" % d:
                    interruptions += 1
            assert(interruptions == [0,1,1,2,2,3,4,5][s])
            var image: Image = load("res://drawn-%d-%d.png" % [d,s]).get_image()
            assert(image.get_size() == Vector2i(1920,1600))
            for action in [&"idle", &"walk"]:
                var length := 144 if action == &"idle" else 288
                assert(frames.get_frame_count(action) == length and frames.get_animation_loop(action))
                assert(frames.get_animation_speed(action) == (12.5 if action == &"idle" else 25.0))
                for index in length:
                    var j := index % 48
                    var region: Rect2 = frames.get_frame_texture(action,index).region
                    assert(region.position == Vector2(160*(j%12),floori(j/12.0)*200 + (800 if action == &"walk" else 0)))
                    assert(region.size == Vector2(160,200))
                    count += 1
    print("Verified ", count, " regions and animation settings")
    for actor in actors:
        actor.animation_looped.connect(func(): actor.set_meta("looped",true))
    await get_tree().create_timer(12.0).timeout
    assert(rolls >= 2)
    print("Random schedules generated ",rolls)
    for actor in actors:
        assert(actor.has_meta("looped"))
    for d in 8:
        turn(1)
        await get_tree().process_frame
        for actor in actors:
            assert(actor.is_playing())
    print("All 8 actors looped and cycled all views")
    get_tree().quit()

# Render the near eastbound stance at full resolution, with the camera fixed.
func inspect_contact() -> void:
    for actor in actors:
        actor.hide()
    var actor := actors[0]
    actor.sprite_frames = library(0, 2)
    actor.show()
    actor.play(&"walk")
    actor.pause()
    var reference: PackedByteArray
    var ground: PackedByteArray
    var samples := 0
    for t in 24:
        actor.position = Vector2(205 + t * 3, 218)
        actor.frame = (12 + t) % 48
        await RenderingServer.frame_post_draw
        var image := get_viewport().get_texture().get_image()
        var sole := image.get_region(Rect2i(215, 215, 32, 4)).get_data()
        var strip := image.get_region(Rect2i(195, 221, 160, 7)).get_data()
        if t == 0:
            reference = sole
            ground = strip
            assert(image.get_pixel(225,216) != image.get_pixel(202,216))
        if t <= 13:
            assert(sole == reference, "Rendered stance drift at frame %d" % t)
            samples += 1
        assert(strip == ground, "Fixed camera changed")
    print("Rendered contact verified for ", samples, " stance frames, fixed strip for 24")
    get_tree().quit()
