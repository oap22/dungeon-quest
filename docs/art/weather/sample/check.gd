extends SceneTree

func _initialize():
    run.call_deferred()

func run():
    root.content_scale_size = Vector2i(192,144)
    var scene = load("res://opening.tscn").instantiate()
    root.add_child(scene)
    var player = scene.get_node("AnimationPlayer")
    if not player.is_playing() or scene.get_node("Light").material.blend_mode != CanvasItemMaterial.BLEND_MODE_ADD:
        push_error("Check autoplay and additive lighting")
        quit(1)
        return
    player.callback_mode_process = AnimationMixer.ANIMATION_CALLBACK_MODE_PROCESS_MANUAL
    var capture = "--capture" in OS.get_cmdline_user_args()
    player.advance(0.001)
    for step in range(97):
        for layer in ["Light", "Rings", "Rain"]:
            var sprite = scene.get_node(layer)
            if sprite.frame != step % 48 or sprite.get_rect().size != Vector2(192,144):
                push_error("%s at %d got frame %d" % [layer,step,sprite.frame])
                quit(1)
                return
        if capture and step <= 48:
            await RenderingServer.frame_post_draw
            if root.get_texture().get_image().save_png("res://.godot/frame%02d.png" % step) != OK:
                quit(1)
                return
        player.advance(0.06)
    print("PASS: two 48-frame cycles at 60 ms, synchronized layers, additive light")
    quit()
