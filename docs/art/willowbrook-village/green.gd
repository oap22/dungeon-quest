extends Sprite2D

const VIEWS = {"green": Vector2i(96, 112), "bakery": Vector2i(28, 69),
	"fields": Vector2i(133, 0), "market": Vector2i(290, 225), "docks": Vector2i(40, 370)}
var plates := {}
var elapsed := 0.0
var last := -1
var view := 0
var returned := false

func _ready():
	for key in ["arrival", "return", "03", "06", "05", "08", "09", "13", "14", "15", "idle-e"]:
		var img := Image.load_from_file("res://" + key + ".png")
		assert(img != null)
		if key.length() == 2:
			assert(img.get_size() == Vector2i(576,648))
		plates[key] = img
	if "--proof" in OS.get_cmdline_user_args():
		for state in [false, true]:
			var prefix = "return-" if state else ""
			for key in VIEWS:
				var capture = render(8, state).get_region(Rect2i(VIEWS[key], Vector2i(480,270)))
				capture.resize(960,540,Image.INTERPOLATE_NEAREST)
				save(capture, prefix + key)
			assert(render(0,state).get_data() == render(48,state).get_data())
		for i in 48:
			var frame = render(i,false).get_region(Rect2i(VIEWS.green,Vector2i(480,270)))
			save(frame,"frame%02d" % i)
		print("Green proof complete, both loops wrap")
		get_tree().quit()

func save(img, key):
	if img.save_png("res://proof/" + key + ".png") != OK:
		push_error(key)
		get_tree().quit(1)

func _unhandled_key_input(event):
	if event.pressed and not event.echo:
		match event.keycode:
			KEY_SPACE: returned = not returned
			KEY_RIGHT: view = (view+1)%VIEWS.size()
			KEY_LEFT: view = posmod(view-1,VIEWS.size())
		last = -1

func _process(delta):
	elapsed += delta
	var tick = int(elapsed*12)%48
	if tick == last: return
	last = tick
	var corner = VIEWS.values()[view]
	var frame = render(tick,returned).get_region(Rect2i(corner,Vector2i(480,270)))
	if texture: texture.update(frame)
	else: texture = ImageTexture.create_from_image(frame)

func actor(img, key, x, y, tick, facing=0, lift=0):
	for j in range(-3,4):
		var w = roundi(11*sqrt(1-j*j/13.0))
		for i in range(-w,w+1):
			img.set_pixel(x+i,y+j,img.get_pixel(x+i,y+j).darkened(.47))
	var col = tick%48 if key=="idle-e" else int(tick/4)%12
	img.blend_rect(plates[key],Rect2i(48*col,162*facing,48,54),Vector2i(x-24,y-47-lift))

func render(tick, full):
	tick %= 48
	var img = plates["return" if full else "arrival"].duplicate()
	var rng := RandomNumberGenerator.new()
	rng.seed = 213
	for i in 180:
		var x = rng.randi_range(45,748)
		var y = rng.randi_range(586,635)
		if x<302 or y<594: continue
		var start = x+roundi(3*sin(i+tick*TAU/48))
		for j in 6:
			img.set_pixel(start+j,y,img.get_pixel(start+j,y).lightened(.13))
	actor(img,"15",388,98,tick+3,0)
	actor(img,"05",166,306,tick)
	actor(img,"idle-e",322,352,tick)
	actor(img,"13",261,592,tick+9,3)
	if full:
		actor(img,"14",488,344,tick,3)
		actor(img,"08",398,388,tick,2,roundi(8*max(0,sin(tick*TAU/16))))
		actor(img,"09",437,395,tick+8,2,roundi(7*max(0,sin((tick+4)*TAU/16))))
		actor(img,"06",589,431,tick+5,3)
	else:
		actor(img,"09",442,322,tick+8,3)
	actor(img,"14" if not full else "03",543,465,tick+8,2)
	for point in [Vector2i(337,375),Vector2i(410,258),Vector2i(575,345),Vector2i(100,522)]:
		var phase = (tick+point.x)%16
		for i in 32:
			var x = point.x+roundi(phase*.52*cos(i*TAU/32))
			var y = point.y+roundi(phase*.21*sin(i*TAU/32))
			img.set_pixel(x,y,img.get_pixel(x,y).lightened(.58*(1-phase/16.0)))
	for i in (1650 if full else 280):
		var y = (rng.randi_range(0,639)+int(tick*640/48))%640
		var x = rng.randi_range(0,799)-int(y*.25)
		for j in (7 if full else 4):
			var u = posmod(x-int(j/2),800)
			var v = (y+j)%640
			img.set_pixel(u,v,img.get_pixel(u,v).lerp(Color("d4f1ff"),.32 if full else .2))
	return img
