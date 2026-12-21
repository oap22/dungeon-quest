extends Node2D

const FRAMES = preload("res://mudbell.tres")
const FLOOR_TILE = preload("res://street.png")
const RAIN = preload("res://rain.png")
const SHADOW = preload("res://shadow.png")
# Keys are (milliseconds, two-pixel steps). Pauses land at double support.
const APPROACH = [
    Vector2i(0, 0), Vector2i(360, 12), Vector2i(520, 12),
    Vector2i(640, 8), Vector2i(740, 8), Vector2i(1140, 24),
    Vector2i(1320, 24), Vector2i(1560, 32)
]
const RETREAT = [
    Vector2i(0, 32), Vector2i(440, 16), Vector2i(580, 16),
    Vector2i(700, 12), Vector2i(900, 12), Vector2i(1260, 0), Vector2i(1460, 0)
]
const ATTACK_MS = 1560
const RETREAT_MS = ATTACK_MS + 2000
const LOOP_MS = RETREAT_MS + 1460
var actors: Array[AnimatedSprite2D] = []
var shadows: Array[Sprite2D] = []
var weather: Array[Sprite2D] = []
var clock_ms := 0.0
var paused := false
var slow := false
var recording := false

func tile(texture: Texture2D, origin: Vector2) -> Sprite2D:
    var sprite := Sprite2D.new()
    sprite.texture = texture
    sprite.centered = false
    sprite.position = origin
    add_child(sprite)
    return sprite

func _ready() -> void:
    if not actors.is_empty():
        return
    create_pair(true)
    pose_at(0)
    var args := OS.get_cmdline_user_args()
    recording = "--capture" in args or "--check" in args
    if recording:
        verify_loop("--capture" in args)

func create_pair(with_street: bool) -> void:
    for i in 2:
        var origin := Vector2(168 * i, 0)
        if with_street:
            tile(FLOOR_TILE, origin)
        shadows.append(tile(SHADOW, origin))
        var actor := AnimatedSprite2D.new()
        actor.sprite_frames = FRAMES
        actor.centered = false
        actor.offset = Vector2(-48, -64)
        add_child(actor)
        actors.append(actor)
        if with_street:
            weather.append(tile(RAIN, origin))

func step_at(ms: int, keys: Array) -> int:
    for i in range(1, keys.size()):
        var start: Vector2i = keys[i - 1]
        var end: Vector2i = keys[i]
        if ms < end.x:
            var fraction := float(ms - start.x) / (end.x - start.x)
            return start.y + int((end.y - start.y) * fraction)
    return keys.back().y

# Original hold end and time removed, in ms. Leave the final reset shared.
const SHORTEN = [
    Vector2i(520, 40), Vector2i(740, 20), Vector2i(1320, 40),
    Vector2i(RETREAT_MS + 580, 40), Vector2i(RETREAT_MS + 900, 60)
]

func corrupted_time(ms: int) -> int:
    for hold in SHORTEN:
        if ms >= hold.x - hold.y:
            ms += hold.y
    return mini(ms, LOOP_MS - 1)

func pose_at(ms: int) -> void:
    for i in 2:
        var time := ms if i == 0 else corrupted_time(ms)
        var walking := time < ATTACK_MS or time >= RETREAT_MS
        var local := time - ATTACK_MS
        var travel := 32
        var step := 0
        if walking:
            step = step_at(time, APPROACH) if time < ATTACK_MS else step_at(time - RETREAT_MS, RETREAT)
            travel = -32 + step * 2
        var clip := "early" if i == 0 else "late"
        if walking:
            clip += "_walk"
        var actor := actors[i]
        var offset := Vector2(i * 168 + travel, 0)
        shadows[i].position = offset
        actor.position = offset + Vector2(84, 75)
        actor.animation = clip
        # Tie leg phase to distance so neither feet nor shadow drift at stops.
        if walking:
            actor.frame = step % 8
            continue
        var remaining := float(local)
        for index in FRAMES.get_frame_count(clip):
            var duration := 1000.0 * FRAMES.get_frame_duration(clip, index) / FRAMES.get_animation_speed(clip)
            if remaining < duration:
                actor.frame = index
                break
            remaining -= duration

func _process(delta: float) -> void:
    if not recording and not paused:
        clock_ms = fmod(clock_ms + delta * (250 if slow else 1000), LOOP_MS)
        pose_at(int(clock_ms))

func _unhandled_key_input(event: InputEvent) -> void:
    if not event.is_pressed() or event.is_echo() or recording:
        return
    match event.keycode:
        KEY_R:
            for overlay in weather:
                overlay.visible = not overlay.visible
        KEY_SPACE:
            paused = not paused
        KEY_RIGHT, KEY_LEFT:
            paused = true
            clock_ms = fposmod(clock_ms + (20 if event.keycode == KEY_RIGHT else -20), LOOP_MS)
            pose_at(int(clock_ms))
        KEY_S:
            slow = not slow

func verify_loop(capture: bool) -> void:
    var seen := {}
    if capture:
        DirAccess.make_dir_recursive_absolute("user://comparison")
    for ms in range(0, LOOP_MS, 20):
        pose_at(ms)
        for actor in actors:
            seen[str(actor.animation) + str(actor.frame)] = true
        if ms == ATTACK_MS - 100 and (actors[1].animation != &"late" or actors[0].animation != &"early_walk"):
            push_error("Expected corrupted form to arrive 100 ms earlier")
            get_tree().quit(1)
            return
        if capture:
            await RenderingServer.frame_post_draw
            var shot := get_viewport().get_texture().get_image()
            if shot.save_png("user://comparison/%04d.png" % ms) != OK:
                get_tree().quit(1)
                return
    print("Loop poses ", seen.size(), " capture ", capture, " ", ProjectSettings.globalize_path("user://comparison"))
    get_tree().quit(0 if seen.size() == 58 else 1)
