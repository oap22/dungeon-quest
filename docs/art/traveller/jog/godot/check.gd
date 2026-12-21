extends SceneTree

func _initialize():
    verify.call_deferred()

func verify():
    var issues := 0
    for folder in ["full","play","pixel"]:
        var sprite: AnimatedSprite2D = load("res://"+folder+"/traveller.tscn").instantiate()
        root.add_child(sprite)
        var size: Vector2 = Vector2(320,432)/float({"full":1,"play":2,"pixel":4}[folder])
        var frames := sprite.sprite_frames
        if not sprite.is_playing() or sprite.offset != -size*Vector2(0.5,380.0/432.0) or sprite.centered:
            issues += 1
        for d in ["n","ne","e","se","s","sw","w","nw"]:
            var clip = "jog_"+d
            if not frames.get_animation_loop(clip) or frames.get_frame_count(clip)!=24 or frames.get_animation_speed(clip)!=32:
                issues += 1
            for i in 24:
                var cell: AtlasTexture = frames.get_frame_texture(clip,i)
                if cell.atlas.get_size()!=size*Vector2(6,4) or cell.region!=Rect2(Vector2(i%6,floori(i/6.0))*size,size) or cell.atlas.resource_path.get_file()!=d+".png":
                    issues += 1
        sprite.queue_free()
    var review: Node2D = load("res://crossing.tscn").instantiate()
    root.add_child(review)
    review.set_process(false)
    for coarse in [false,true]:
        review.apply_grid(coarse)
        for d in 8:
            review.direction=d
            for i in 24:
                review.pose(i)
                if review.hero.frame!=i or review.hero.animation!="jog_"+review.DIRECTIONS[d]:
                    issues += 1
    review.apply_grid(false)
    var controller = review.motion
    for d in review.DIRECTIONS:
        controller.prepare(d)
        for i in 144:
            var frame: AtlasTexture = controller.sheet.get_frame_texture("poses",i)
            var region := Rect2((i%12)*160,floori(i/12.0)*216,160,216)
            if not frame.filter_clip or frame.region!=region or frame.atlas.get_size()!=Vector2(1920,2592) or frame.atlas.resource_path.get_file()!="blend_"+d+".png":
                issues += 1
        for start in 24:
            controller.phase = start
            controller.level = 0
            # Start, stop partway, restart, reach full jog, settle completely.
            var levels = [1,2,3,2,1,2,3,4,5,5,4,3,2,1,0]
            for i in levels.size():
                var previous: float = controller.phase
                controller.advance(i<3 or (i>=5 and i<10))
                controller.display(review.hero,d)
                var step := fposmod(controller.phase-previous,24.0)
                if controller.level!=levels[i] or step<=0.0 or step>1.00001:
                    issues += 1
                var offset: int = 48+24*(controller.level-1)
                var frame: int = roundi(controller.phase)%24
                if controller.level==0:
                    frame = roundi(controller.phase*2)%48
                elif controller.level!=5:
                    frame += offset
                if review.hero.frame!=frame or review.hero.is_playing():
                    issues += 1
    print("1152 transition cells and 192 interrupted starts checked")
    print("24 clips, 576 atlas cells, 384 street poses, issues ", issues)
    quit(1 if issues else 0)
