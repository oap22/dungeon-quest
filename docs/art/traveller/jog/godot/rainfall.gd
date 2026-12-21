extends Node2D
var size: Vector2i
var ground := false
var tick := 0
var events: Array = []
func _ready():
    var rng := RandomNumberGenerator.new()
    rng.seed = 176
    size = get_window().content_scale_size
    var density := 344.0 / (864*486)
    for i in roundi(size.x*size.y*density):
        events.append([rng.randi_range(0,size.x-1),rng.randi_range(0,size.y-1),rng.randi_range(6,15),rng.randf_range(0.14,0.55)])

func _draw():
    if ground:
        for i in 64:
            var drop = events[i]
            var pos := Vector2(155+int(drop[0])%600,322+int(drop[1])%240)
            if (pos.x>588 and pos.y<431) or (pos.x>522 and pos.x<573 and pos.y<380):
                continue
            var age := posmod(tick-i*5,79)
            if age>14: continue
            var warm := absf(pos.x-432)<20 or absf(pos.x-514)<10
            var c := Color("ffb33b") if warm else Color("629eea")
            c.a = (15-age)*0.045
            if age<2: draw_line(pos-Vector2(1,2),pos+Vector2(1,0),c)
            for radius in [age,age-4]:
                if radius<=0: continue
                for k in 44:
                    if k%11==1: continue
                    var a := TAU*k/44
                    var point: Vector2 = Vector2(cos(a),sin(a)*0.52)*radius
                    draw_rect(Rect2(pos+point.round(),Vector2.ONE),c)
        return
    for drop in events:
        var x := posmod(int(drop[0])-tick*4,size.x)
        var y := posmod(int(drop[1])+tick*int(drop[2]),size.y)
        var c := Color(0.56,0.76,1.0,drop[3]*0.52)
        draw_line(Vector2(x,y),Vector2(x-3,y+drop[2]),c)
        draw_line(Vector2(x-3,y+drop[2]),Vector2(x-4,y+drop[2]+3),Color(0.73,0.85,1,drop[3]))
