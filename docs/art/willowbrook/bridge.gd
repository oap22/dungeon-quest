extends Sprite2D

const SIZE = Vector2i(720,360)
var art := {}
var ticks := 0.0
var last := -1

func _ready():
	for key in ["river","shade","shallows","banks","bridge","west","east","inn","yard","pip","bram","traveller"]:
		var img = Image.load_from_file("res://" + key + ".png")
		assert(img != null)
		art[key] = img
	assert(art.pip.get_size() == Vector2i(576,648))
	assert(art.bram.get_size() == art.pip.get_size())
	assert(art.traveller.get_size() == Vector2i(2304,54))
	if "--proof" in OS.get_cmdline_user_args():
		for i in 48:
			var full = render(i)
			if full.save_png("res://proof/frame_%02d.png" % i) != OK:
				get_tree().quit(1)
				return
			if i not in [0,9]:
				continue
			var view = full.get_region(Rect2i(155,36,480,270))
			for pair in [["view",view],["wide",full]]:
				var im = pair[1]
				im.resize(im.get_width()*2,im.get_height()*2,Image.INTERPOLATE_NEAREST)
				if im.save_png("res://proof/"+pair[0]+str(i)+".png") != OK:
					get_tree().quit(1)
					return
		get_tree().quit()

func _process(delta):
	ticks += delta
	var frame = int(ticks*12)
	if frame != last:
		last = frame
		var view = render(frame).get_region(Rect2i(155,36,480,270))
		if not texture:
			texture = ImageTexture.create_from_image(view)
		else:
			texture.update(view)

func actor(img,key,x,y,col,row):
	for j in range(-3,4):
		var r = int(12*sqrt(1-j*j/13.0))
		for k in range(-r,r+1):
			img.set_pixel(x+k,y+j,img.get_pixel(x+k,y+j).darkened(0.56))
	img.blend_rect(art[key],Rect2i(col*48,row*54,48,54),Vector2i(x-24,y-47))

func render(frame):
	var img = art.river.duplicate()
	var rng = RandomNumberGenerator.new()
	rng.seed = 470
	for i in range(370):
		var x = rng.randi_range(98,359)
		var y = rng.randi_range(0,359)
		var t = frame*TAU/48.0 + i
		var width = rng.randi_range(2,11)
		var strength = (0.5+0.5*sin(t))*0.48
		for j in width:
			var u = x+j+int(3*sin(t))
			var v = (y+int(2*cos(t))+360)%360
			img.set_pixel(u,v,img.get_pixel(u,v).lerp(Color("a9e5da"),strength))
	for key in ["shallows","banks","bridge","inn","shade","west","east","yard"]:
		img.blend_rect(art[key],Rect2i(Vector2i.ZERO,SIZE),Vector2i.ZERO)
	for i in 23:
		var x = rng.randi_range(155,304) if i else 481
		var y = rng.randi_range(4,168) if i else 251
		var phase = (frame+i*7)%16
		var r = phase/2 + 1
		for a in 26:
			var u = x+roundi(r*cos(a*TAU/26))
			var v = y+roundi(r*0.32*sin(a*TAU/26))
			img.set_pixel(u,v,img.get_pixel(u,v).lerp(Color("bde3d9"),0.51*(1-phase/16.0)))
	actor(img,"traveller",361,236,frame%48,0)
	actor(img,"bram",539,211,(frame/4+2)%12,0)
	actor(img,"pip",445,248,(frame/4+8)%12,3)
	for i in 150:
		var y = (rng.randi_range(0,359)+int(frame*7.5))%360
		var x = rng.randi_range(0,719)-int(y*0.25)
		for j in 4:
			var u = posmod(x-j/2,720)
			var v = (y+j)%360
			img.set_pixel(u,v,img.get_pixel(u,v).lerp(Color("c8e6ee"),0.18))
	return img
