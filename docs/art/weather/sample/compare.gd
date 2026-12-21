extends Node

const CROSSING = preload("res://crossing.tscn")
const SIZE = Vector2i(384,216)
const WIDE = Vector2i(576,324)
@export var village := false
@export var detailed := false
var views: Array[SubViewport] = []
var elapsed := 0.0

func _ready():
    var window = get_window()
    window.content_scale_size = Vector2i(3472,972) if village else Vector2i(2320,648)
    window.size = window.content_scale_size
    window.move_to_center()
    for index in 2:
        var viewport := SubViewport.new()
        viewport.size = SIZE if index == 0 else WIDE
        if village:
            viewport.size = WIDE if index == 0 else Vector2i(864,486)
        viewport.world_2d = World2D.new()
        viewport.render_target_update_mode = SubViewport.UPDATE_ALWAYS
        add_child(viewport)
        views.append(viewport)
        var scene = CROSSING.instantiate()
        scene.comparison = true
        scene.detailed = detailed
        scene.wide = village or index == 1
        scene.village = village and index == 1
        viewport.add_child(scene)
        var panel := Sprite2D.new()
        panel.texture = viewport.get_texture()
        panel.texture_filter = CanvasItem.TEXTURE_FILTER_NEAREST
        panel.centered = false
        panel.position.x = index*(1744 if village else 1168)
        panel.scale = Vector2.ONE*(3 if index == 0 else 2)
        add_child(panel)
    if "--capture" in OS.get_cmdline_user_args():
        set_process(false)
        record.call_deferred()

func pose(t: float):
    for view in views:
        view.get_child(0).pose(t)

func _process(delta: float):
    elapsed = fmod(elapsed+delta,5.12 if detailed else 7.04)
    pose(elapsed)

func record():
    var overlap := Rect2i(144,130,576,324) if village else Rect2i(96,86,384,216)
    var prefix := "village" if village else "wide"
    var count := 308 if detailed else 423
    if detailed:
        prefix = "detailed"
    for i in count:
        pose(i/60.0)
        await RenderingServer.frame_post_draw
        var near_image = views[0].get_texture().get_image()
        var far_image = views[1].get_texture().get_image()
        if near_image.get_data() != far_image.get_region(overlap).get_data():
            push_error("View mismatch at %d" % i)
            get_tree().quit(1)
            return
        if far_image.save_png("res://.godot/%s%03d.png" % [prefix,i]) != OK:
            get_tree().quit(1)
            return
        if detailed and i == 127:
            get_viewport().get_texture().get_image().save_png("res://.godot/detailed-panels.png")
        if not detailed and i == 175:
            get_viewport().get_texture().get_image().save_png("res://.godot/village-panels.png" if village else "res://.godot/panels.png")
    print("PASS ",count," synchronized frame pairs with identical shared pixels")
    get_tree().quit()
