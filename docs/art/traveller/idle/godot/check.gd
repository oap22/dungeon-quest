extends SceneTree

var failures := 0
var loops := {"Back": 0, "Small": 0}

func looped(node: String) -> void:
    loops[node] += 1

func expect(ok: bool, why: String) -> void:
    if not ok:
        push_error(why)
        failures += 1

func _initialize() -> void:
    run.call_deferred()

func run() -> void:
    var scene: PackedScene = load("res://review.tscn")
    if scene == null:
        quit(1)
        return
    var review := scene.instantiate()
    root.add_child(review)
    for node in ["Back", "Small"]:
        var sprite: AnimatedSprite2D = review.get_node(node)
        var frames := sprite.sprite_frames
        var size := Vector2i(320,400) if node == "Back" else Vector2i(160,200)
        expect(sprite.is_playing() and sprite.animation == &"idle_n", "Start pose")
        expect(not sprite.centered and sprite.offset == -Vector2(size.x/2.0, size.y*0.95), "Registration")
        expect(frames.get_animation_names().size() == 8, "Facing count")
        for direction in review.DIRS:
            var clip = "idle_" + direction
            expect(frames.has_animation(clip) and frames.get_animation_loop(clip), clip)
            expect(frames.get_animation_speed(clip) == 12.0 and frames.get_frame_count(clip) == 48, clip)
            for i in 48:
                var cell: AtlasTexture = frames.get_frame_texture(clip, i)
                if cell == null or cell.atlas == null:
                    push_error("Missing texture for " + clip)
                    quit(1)
                    return
                expect(cell.region == Rect2((i%8)*size.x,floori(i/8.0)*size.y,size.x,size.y), "Cell " + clip)
                expect(cell.atlas.get_size() == Vector2(size)*Vector2(8,6), "Sheet " + clip)
                expect(cell.atlas.resource_path.get_file() == direction+".png", "Direction " + clip)

    for i in 8:
        review.index = i
        review.show_facing()
        expect(review.get_node("Small").animation == "idle_"+review.DIRS[i], "Turn")
    review.index = 0
    review.show_facing()
    var capture := "--capture" in OS.get_cmdline_user_args()
    for node in loops:
        review.get_node(node).animation_looped.connect(looped.bind(node))
    var visited := {}
    var start := Engine.get_process_frames()
    for i in 255:
        await process_frame
        var frame: int = review.get_node("Back").frame
        expect(frame == review.get_node("Small").frame, "Playback lost sync")
        visited[frame] = true
        if i % 60 == 0:
            print(i, " ticks, frame ", frame, ", loops ", loops)
    print("Process frames ", Engine.get_process_frames()-start)
    expect(visited.size() == 48, "Missed frames")
    expect(loops.Back == 1 and loops.Small == 1, "Expected one loop per size at fixed 60 Hz")
    if capture:
        for node in ["Back", "Front", "Small"]:
            review.get_node(node).pause()
        for frame in 48:
            for node in ["Back", "Front", "Small"]:
                review.get_node(node).frame = frame
            await RenderingServer.frame_post_draw
            var img := root.get_texture().get_image()
            expect(img.save_png("user://frame_%02d.png" % frame) == OK, "Write frame")
        print("Captured ", 48, " frames in ", OS.get_user_data_dir())
    print("16 clips / 768 atlas cells checked. Loops ", loops, ". Failures ", failures)
    quit(1 if failures else 0)
