extends Sprite2D

const VIEWS = {"green": Vector2i(96, 112), "bakery": Vector2i(28, 69),
	"fields": Vector2i(133, 0), "market": Vector2i(290, 225), "docks": Vector2i(40, 370), "counter": Vector2i.ZERO,
	"apothecary": Vector2i.ZERO, "merchant": Vector2i.ZERO}
var plates := {}
var elapsed := 0.0
var last := -1
var view := 0
var returned := false
var field_x := 387
var prompt := Label.new()
var offered := false
var handed_over := false

func crop_at(x):
	if abs(x-338) <= 31: return "corn"
	if abs(x-436) <= 31: return "wheat"
	return ""

func inspect_target():
	if offered:
		offered = false
		handed_over = true
		prompt.text = "Mari refills your bottle." if VIEWS.keys()[view] == "apothecary" else "Nella hands you a warm loaf."
		return
	if prompt.visible:
		prompt.hide()
		return
	match VIEWS.keys()[view]:
		"fields":
			match crop_at(field_x):
				"corn": prompt.text = "Plump husks. Inside, only a few kernels."
				"wheat": prompt.text = "The heads look ripe, but the husks are empty."
				_: return
			if returned: prompt.text = "The grain is filling out again."
		"merchant":
			prompt.text = "Oswin   “That hinge? Royal, I’ll have you know.”"
		"apothecary":
			if handed_over:
				prompt.text = "You need an empty bottle."
			else:
				offered = true
				prompt.text = "Refill healing potion?    E   Yes    Esc   Cancel"
		"counter":
			if handed_over: return
			offered = true
			prompt.text = "Buy bread?     E   Yes      Esc   Cancel"
		"bakery": view = VIEWS.keys().find("counter"); return
		_: return
	prompt.show()

func _ready():
	add_child(prompt)
	prompt.position = Vector2(60, 230)
	prompt.size = Vector2(360, 25)
	prompt.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	prompt.vertical_alignment = VERTICAL_ALIGNMENT_CENTER
	prompt.add_theme_font_size_override("font_size", 13)
	prompt.add_theme_color_override("font_color", Color("ffdf9a"))
	var bg := StyleBoxFlat.new()
	bg.bg_color = Color("261e2b")
	prompt.add_theme_stylebox_override("normal", bg)
	prompt.hide()
	for key in ["oswin", "oswin-return", "keeper", "room", "mari", "idle-n", "idle-w", "arrival", "return", "03", "06", "05", "08", "09", "13", "14", "15", "idle-e"]:
		var img := Image.load_from_file("res://" + key + ".png")
		assert(img != null)
		if key.length() == 2:
			assert(img.get_size() == Vector2i(576,648))
		plates[key] = img
	if "--proof" in OS.get_cmdline_user_args():
		for state in [false, true]:
			var prefix = "return-" if state else ""
			for key in VIEWS:
				var capture = camera(key, 8, state, 387)
				capture.resize(960,540,Image.INTERPOLATE_NEAREST)
				save(capture, prefix + key)
			assert(render(0,state).get_data() == render(48,state).get_data())
		assert(crop_at(387) == "" and crop_at(356) == "corn" and crop_at(418) == "wheat")
		for x in [356,418]:
			var crop = camera("fields", 8, false, x)
			crop.resize(960,540,Image.INTERPOLATE_NEAREST)
			save(crop, crop_at(x))
			assert(camera("fields",0,false,x).get_data() == camera("fields",48,false,x).get_data())
		view = VIEWS.keys().find("fields")
		inspect_target()
		assert(not prompt.visible)
		for x in [356,418]:
			field_x = x
			inspect_target()
			assert(prompt.visible and prompt.text.contains("kernels" if x == 356 else "empty"))
			inspect_target()
		view = VIEWS.keys().find("bakery")
		inspect_target()
		assert(VIEWS.keys()[view] == "counter")
		inspect_target()
		assert(offered and not handed_over)
		inspect_target()
		assert(handed_over and not offered)
		save(camera("counter",8,false,387),"handoff")
		view = VIEWS.keys().find("apothecary")
		handed_over = false
		prompt.hide()
		assert(camera("apothecary",0,false,387).get_data() == camera("apothecary",48,false,387).get_data())
		inspect_target()
		assert(offered and prompt.text.contains("healing"))
		inspect_target()
		assert(handed_over and prompt.text.contains("refills"))
		inspect_target()
		inspect_target()
		assert(not offered and prompt.text.contains("empty bottle"))
		print("Mari refill and full bottle prompts passed")
		assert(plates.keeper.get_size() == Vector2i(2304,54))
		assert(camera("merchant",0,false,387).get_data() == camera("merchant",48,false,387).get_data())
		assert(camera("merchant",0,false,387).get_data() != camera("merchant",8,false,387).get_data())
		var felt := Rect2i(192,124,97,22)
		var offer = camera("merchant",8,false,387)
		var after = camera("merchant",8,true,387)
		assert(offer.get_region(felt).get_data() != after.get_region(felt).get_data())
		offer.blit_rect(after,felt,felt.position)
		assert(offer.get_data() == after.get_data())
		print("Oswin poses, handoff and loop passed")
		for i in 48:
			var frame = render(i,false).get_region(Rect2i(VIEWS.green,Vector2i(480,270)))
			save(frame,"frame%02d" % i)
			save(camera("merchant",i,false,387),"frame-oswin%02d" % i)
		print("Green proof complete, both loops wrap")
		get_tree().quit()

func save(img, key):
	if img.save_png("res://proof/" + key + ".png") != OK:
		push_error(key)
		get_tree().quit(1)

func _unhandled_key_input(event):
	if event.pressed and not event.echo:
		if event.keycode != KEY_E:
			offered = false
			prompt.hide()
			handed_over = false
		match event.keycode:
			KEY_A: field_x = maxi(356,field_x-31)
			KEY_D: field_x = mini(418,field_x+31)
			KEY_E: inspect_target()
			KEY_SPACE: returned = not returned
			KEY_RIGHT: view = (view+1)%VIEWS.size()
			KEY_LEFT: view = posmod(view-1,VIEWS.size())
		last = -1

func _process(delta):
	elapsed += delta
	var tick = int(elapsed*12)%48
	if tick == last: return
	last = tick
	var frame = camera(VIEWS.keys()[view], tick, returned, field_x)
	if texture: texture.update(frame)
	else: texture = ImageTexture.create_from_image(frame)

func actor(img, key, x, y, tick, facing=0, lift=0):
	for j in range(-3,4):
		var w = roundi(11*sqrt(1-j*j/13.0))
		for i in range(-w,w+1):
			img.set_pixel(x+i,y+j,img.get_pixel(x+i,y+j).darkened(.47))
	var col = tick%48 if key == "keeper" or key.begins_with("idle-") else int(tick/4)%12
	img.blend_rect(plates[key],Rect2i(48*col,162*facing,48,54),Vector2i(x-24,y-47-lift))

# Fixed poses for inspecting interaction distance. No campaign movement or inventory.
func cue(img, center, tick):
	var pulse = .5 + .5*sin(TAU*(tick%24)/24.0)
	for j in range(-12,13):
		for i in range(-12,13):
			var d = Vector2(i,j).length()
			if d > 11: continue
			var point = center + Vector2i(i,j)
			var c = img.get_pixelv(point)
			if d < 6:
				c = c.lerp(Color("ffdd78"),.13+.22*pulse)
			elif d < 7 or d > 9:
				c = c.lerp(Color("392435"),.85*(11-d)/3 if d > 9 else .85)
			else:
				c = Color("ffdd78").lightened(.45*pulse)
			img.set_pixelv(point,c)

func camera(key, tick, full, x):
	if key == "merchant":
		var display = plates["oswin-return" if full else "oswin"]
		var shop = display.duplicate()
		# Dust only catches light within a lantern’s pool, behind the actors.
		for lamp in [178,302]:
			for i in 24:
				var phase = (tick%48)*TAU/48 + i*1.7 + lamp
				var dx = (i*17)%61-30 + roundi(4*sin(phase))
				var dy = (i*29)%72-19 + roundi(6*cos(phase))
				var fade = maxf(0.0,1.0-Vector2(dx,dy-8).length()/37.0)
				var point = Vector2i(lamp+dx,54+dy)
				var dust = shop.get_pixelv(point).lerp(Color("ffe298"),fade*(.42+.31*cos(phase)))
				shop.set_pixelv(point,dust)
		actor(shop,"keeper",240,126,tick)
		shop.blit_rect(display,Rect2i(214,121,52,14),Vector2i(214,121))
		actor(shop,"idle-n",240,209,tick)
		for x_lamp in [178,302]:
			var t = (tick%48)*TAU/48 + x_lamp
			var height = 4+roundi(sin(t*3)+cos(t*5))
			shop.fill_rect(Rect2i(x_lamp-1,60-height,3,height),Color("fffacc"))
		return shop
	if key in ["counter", "apothecary"]:
		var mari = key == "apothecary"
		var source = plates.room
		if mari:
			source = plates.mari
		var room = source.duplicate()
		if mari:
			for i in 4:
				var phase = (tick + i*7)%16
				var center = Vector2i(338+i*6,106-int(phase/2))
				var color = Color("dbffcb").lerp(room.get_pixelv(center),phase/16.0)
				room.fill_rect(Rect2i(center,Vector2i(2,2)),color)
		var center = 214 if mari else 202
		var edge = 115 if mari else 133
		actor(room,"03" if mari else "05",center,edge+5,tick)
		var corner = Vector2i(center-26,edge)
		room.blit_rect(source,Rect2i(corner,Vector2i(52,20)),corner)
		actor(room,"idle-n",center,edge+79,tick)
		if mari:
			return room
		if not handed_over:
			cue(room,Vector2i(248,141),tick)
		else:
			room.fill_rect(Rect2i(238,135,20,16),Color("e2b688"))
			room.blit_rect(source,Rect2i(238,135,20,16),Vector2i(192,138))
		return room
	var img = render(tick,full)
	if key == "fields":
		actor(img,"idle-w" if x < 387 else "idle-e",x,131,tick)
		match crop_at(x):
			"corn": cue(img,Vector2i(332,94),tick)
			"wheat": cue(img,Vector2i(446,112),tick)
	return img.get_region(Rect2i(VIEWS[key],Vector2i(480,270)))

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
