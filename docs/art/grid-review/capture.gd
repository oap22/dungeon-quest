extends SceneTree

# Deterministic CPU compositor. Each world is rendered at its native resolution.
func _initialize():
    var worlds = []
    for i in 3:
        var layers = []
        for name in ["street","hero","npc"]:
            var path = "input/%s-%s.png" % [name, "abc"[i]]
            if name == "street" and i == 1 and "--straight" in OS.get_cmdline_user_args():
                path = "input/straight-b.png"
            if name == "street" and i == 1 and "--joined" in OS.get_cmdline_user_args():
                path = "input/joined-b.png"
            var img = Image.load_from_file(path)
            if img == null:
                quit(1)
                return
            img.convert(Image.FORMAT_RGBA8)
            layers.append(img)
        worlds.append(layers)
    DirAccess.make_dir_recursive_absolute("frames")
    for tick in 128:
        var row = Image.create(2880,540,false,Image.FORMAT_RGBA8)
        for i in 3:
            var scale = i+1
            var scene = worlds[i][0].duplicate()
            var x = 300+3*tick
            actor(scene,worlds[i][2],scale,560,396,tick*12/32,48)
            actor(scene,worlds[i][1],scale,x,462,tick%24,24)
            weather(scene,scale,tick)
            scene.resize(960,540,Image.INTERPOLATE_NEAREST)
            row.blit_rect(scene,Rect2i(0,0,960,540),Vector2i(i*960,0))
        if row.save_png("frames/%03d.png" % tick) != OK:
            quit(1)
            return
    print("128 frames • 32 Hz • 3 grids")
    quit()

func actor(dst,strip,s,x,y,frame,count):
    var w = strip.get_width()/count
    var h = strip.get_height()
    assert(w == 96/s and h == 108/s)
    var foot = Vector2i(roundi(float(x)/s),roundi(float(y)/s))
    var pivot = Vector2i(w/2,[95,47,32][s-1])
    for j in range(-6/s,6/s+1):
        var span = roundi(24.0/s*sqrt(maxf(0,1-pow(j*s/7.0,2))))
        for k in range(-span,span+1):
            var p = foot+Vector2i(k,j)
            dst.set_pixelv(p,dst.get_pixelv(p).lerp(Color("09101d"),0.62))
    dst.blend_rect(strip,Rect2i(frame*w,0,w,h),foot-pivot)

func weather(dst,s,t):
    for i in 145:
        var x = posmod(i*367 + i*i*53 - t*3,960)
        var y = posmod(i*137 + i*i*17 + t*(12+i%5),540)
        for j in range(0,7+i%7,s):
            var p = Vector2i(posmod(x-j/4,960)/s,((y+j)%540)/s)
            dst.set_pixelv(p,dst.get_pixelv(p).lerp(Color("c1d8f7"),0.24/sqrt(s)))
    for i in 44:
        var age = (t+i*9)%32
        if age >= 12: continue
        var x = (i*373+25)%924+18
        var y = (i*29)%148+384
        for side in [-1,1]:
            var p = Vector2i((x+side*(age+1))/s,y/s)
            var light = Color("ffc986") if abs(x-480)<64 else Color("9bc2da")
            dst.set_pixelv(p,dst.get_pixelv(p).lerp(light,0.44-age*0.03))
