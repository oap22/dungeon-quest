extends Node2D

var tracks: Array
var pose_index := 0

func setup(direction: String):
    tracks = JSON.parse_string(FileAccess.get_file_as_string("res://"+direction+"-feet.json"))

func pose(index: int, anchor: Vector2):
    position = anchor
    pose_index = index
    queue_redraw()

func _draw():
    draw_set_transform(Vector2.ZERO,0,Vector2(1,0.36))
    draw_circle(Vector2.ZERO,16,Color(0.025,0.018,0.04,0.36))
    for boot in tracks[pose_index]:
        draw_set_transform(Vector2(boot[0],boot[1]),0,Vector2(1,0.48))
        draw_circle(Vector2.ZERO,5,Color(0.02,0.01,0.04,0.78-boot[2]*0.025))
