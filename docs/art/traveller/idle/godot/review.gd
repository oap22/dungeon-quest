extends Node2D

# This preview alone loads both resolutions at once.
const DIRS = ["n","ne","e","se","s","sw","w","nw"]
var index := 0
var paused := false

func _ready() -> void:
    show_facing()

func show_facing() -> void:
    var frame_index: int = $Back.frame
    var progress: float = $Back.frame_progress
    for sprite in [$Back, $Front, $Small]:
        var direction = DIRS[(index + (4 if sprite == $Front else 0)) % 8]
        sprite.play("idle_" + direction)
        sprite.set_frame_and_progress(frame_index, progress)
        if paused:
            sprite.pause()
    $Notes.text = "Full    %s   /   %s                  Gameplay    %s                    ←   →   Turn         Space   Pause" % [
        DIRS[index].to_upper(), DIRS[(index + 4) % 8].to_upper(), DIRS[index].to_upper()]

func _unhandled_key_input(event: InputEvent) -> void:
    if not event.is_pressed() or event.is_echo():
        return
    match event.keycode:
        KEY_LEFT: index = (index + 7) % 8
        KEY_RIGHT: index = (index + 1) % 8
        KEY_SPACE: paused = not paused
        _: return
    show_facing()
