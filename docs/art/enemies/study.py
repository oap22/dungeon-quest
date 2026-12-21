"""Original Mudbell study. Run with Python and Pillow to redraw the plate."""
from pathlib import Path
from random import Random
from PIL import Image, ImageDraw, ImageFilter

out = Path(__file__).parent
ink = '#090d20'
bronze = '301a28 663033 a95132 dc7936 ffb956 fff0a4'.split()
bone = '3a2b40 775467 ae8377 e5b882 ffe6ae fffbe0'.split()
rot = '191329 392047 64306c 995398 de83c7 ffd8ed'.split()
steel = '12162a 212744 374965 547795 8bc0c9 e2fbec'.split()


def layer():
    return Image.new('RGBA', (80, 64))


def paint(im, palette, *shapes):
    pen = ImageDraw.Draw(im)
    for shape in shapes:
        tone, *coords = map(int, shape.split())
        color = ink if tone == -1 else '#' + palette[tone]
        if len(coords) <= 4:
            pen.line(coords, color)
        else:
            pen.polygon(coords, color)


def legs(lift, phase=None):
    """Each hip stays inside the moving shell. Four toes bear weight at once."""
    for side in range(2):
        for index,(tx,ty,hx,hy) in enumerate([
                (10,31,27,22),(5,39,23,27),(7,47,24,32),(16,58,32,37)]):
            shift = rise = 0
            if phase is not None:
                step = (phase + 4*((index+side)%2)) % 8
                shift = (4,2,0,-2,-4,-2,0,2)[step] * (1 if side == 0 else -1)
                rise = (0,0,0,0,0,3,5,3)[step]
            x,y = tx+shift,ty-rise
            k = tx+7+shift//2
            j = ty-12+lift//2-rise//2
            h = hy+lift
            leg = layer()
            pen = ImageDraw.Draw(leg)
            for width,tone in [(8,ink),(6,'#602637'),(4,'#aa4b2c')]:
                pen.line([(hx,h),(k,j)],tone,width)
            pen.polygon([(x,y),(x+1,y-7),(k-3,j-2),(k+3,j-3),(k+5,j+3),(k,j+4)],ink)
            pen.polygon([(x+1,y-3),(x+2,y-7),(k-2,j-1),(k+2,j-2),(k+3,j+1),(k,j+2)],'#733237')
            pen.polygon([(x+2,y-7),(k-2,j-1),(k+2,j-2),(k,j+1)],'#cf6633')
            pen.line([(k-3,j),(k-1,j-2),(k+2,j-2)],'#ffbf65')
            pen.line([(k+3,j-1),(hx,h-2)],'#cc6b34')
            yield leg.transpose(Image.Transpose.FLIP_LEFT_RIGHT) if side else leg


def eye(pen,x,y,sign,half=4,gaze=0,tilt=1):
    """A small amber slit under the rim with a two-pixel-wide pupil."""
    def shape(points,color):
        pen.polygon([(x+sign*round(u*half/4),y+v+round(u*(1-tilt)*.25))
                     for u,v in points],color)
    shape([(-5,-2),(4,-4),(5,-2),(4,2),(2,3),(-3,3),(-5,1)],ink)
    shape([(-4,-1),(4,-3),(3,2),(-2,2)],'#e7821f')
    shape([(-3,0),(3,-2),(2,1),(-2,1)],'#ffdf69')
    px = x + gaze - (1 if gaze>0 else 0)
    pen.rectangle((px,y,px+1,y+1),'#180e1a')
    pen.point((px,y-1),'#fffbbe')


def shell(late, part="all"):
    s = layer()
    colors = bronze
    paint(s, colors,
          '-1 19 24 24 17 34 13 46 13 56 17 61 25 59 34 51 41 40 44 28 41 21 34',
          '0 20 24 25 18 35 14 46 14 55 18 60 25 58 33 50 40 40 43 29 40 22 33',
          '1 21 25 26 18 34 15 46 14 55 19 59 26 56 33 48 38 32 38 23 32',
          '2 21 24 26 18 35 14 46 14 55 18 58 24 51 30 41 33 29 31',
          '3 23 24 27 18 36 14 45 14 51 17 46 24 37 28 27 27',
          '4 25 22 29 17 36 14 44 14 36 16 32 20',
          '5 28 19 32 17 30 19', '5 35 16 37 16',
          '1 25 28 34 32 45 32 53 28 46 34 35 34',
          '4 27 28 35 31 43 31 35 32', '3 46 30 52 28',
          '2 33 23 39 19 46 18 40 20', '4 35 24 39 22',
          '1 53 21 55 23 52 25', '3 51 21 52 21',
          '2 34 38 40 39 47 37 41 41', '4 36 39 40 40')
    if part == "plate":
        return s
    if part == "lesion":
        s = layer()
    if late:
        # One lesion at the rear rim, with narrowing vessels under the glaze.
        paint(s,rot,'1 43 16 50 14 56 17 59 24 55 27 48 24 46 20',
              '2 45 17 52 15 56 19 57 24 52 22 49 23',
              '0 46 19 51 15 55 18 52 22 49 21')
        pen = ImageDraw.Draw(s)
        for path in [
            [(50,19),(45,19),(42,17),(38,18),(35,17)],
            [(49,20),(45,23),(41,23),(38,26),(33,26),(31,28)],
            [(53,20),(52,25),(49,27),(48,30),(44,31)],
            [(54,21),(57,24),(56,28),(58,30)],
        ]:
            pen.line(path, '#321331', 2)
            pen.line(path[:-1], '#c64b99')
            pen.line(path[:2], '#ff9cda')
        for path in [[(42,17),(41,15),(39,14)],[(41,23),(38,21),(35,22)],
                     [(38,26),(38,28),(36,29)],[(52,25),(54,27),(53,30)],
                     [(49,27),(46,26),(44,27)],[(56,28),(55,31),(53,32)]]:
            pen.line(path,'#4a1738')
        paint(s,rot,'-1 46 19 49 11 54 10 59 5 57 14 52 20',
              '1 47 18 50 12 54 11 58 7 56 14 52 19',
              '3 47 18 50 12 54 11 58 7 55 12 51 14',
              '4 49 14 50 12 54 11','5 50 12 51 12',
              '0 53 21 56 17 62 14 59 20 56 22',
              '3 54 20 57 17 61 15 57 19','4 55 19 57 17')
    if part == "lesion":
        return s
    pen = ImageDraw.Draw(s)
    eye(pen,32,35,-1)
    eye(pen,48,35,1)
    paint(s,colors,'-1 53 37 60 34 66 36 66 44 61 49 55 48 60 43 54 45 51 42',
          '1 54 38 60 35 65 37 65 43 61 48 57 48 63 41 54 44 52 42',
          '3 54 38 60 35 64 37 60 40 53 42','4 54 38 59 36','3 62 46 58 47')
    return s


claw = layer()
paint(claw,bone,
      '-1 29 36 25 31 17 29 10 32 6 38 7 46 12 52 21 55 29 53 35 48 36 44 29 47 25 46 20 47 24 42 28 42 30 39 34 40',
      '0 28 36 24 32 17 30 11 33 7 39 8 46 13 51 21 54 29 52 34 48 35 46 29 49 24 47 17 48 24 41 28 41 30 38 32 39',
      '2 28 36 23 32 17 30 11 33 7 39 9 45 15 50 21 52 28 51 34 47 29 48 24 47 16 48 23 40 28 41 29 38 32 39',
      '3 30 37 23 32 17 30 11 33 7 39 10 45 15 47 21 40 27 40 28 37',
      '4 29 37 21 32 16 31 11 33 8 39 11 42 16 41 19 38 24 37',
      '5 10 37 12 33 17 31 21 32 15 33','5 9 39 10 39',
      '1 10 44 14 46 17 45 14 48','3 15 49 24 47 29 49 34 46 28 51 21 51',
      '4 17 49 24 47 29 49 23 49','5 30 48 34 46',
      '2 18 36 21 35','3 14 39 15 38')


def pavement():
    rng = Random(17)
    im = Image.new('RGB',(168,100),'#091226')
    pen = ImageDraw.Draw(im)
    for y in range(-4,100,8):
        for x in range(-14+(y//8%2)*7,168,14):
            v = rng.randrange(14)
            light = max(0,1-abs(x-32+y*.18)/28-y/130)
            c = (20+v+int(114*light),38+v+int(46*light),66+v)
            pen.rounded_rectangle((x,y,x+12,y+6),2,c)
            pen.line((x+2,y,x+rng.randrange(3,11),y),tuple(i+13 for i in c))
            for _ in range(4):
                pen.point((x+rng.randrange(1,12),y+rng.randrange(1,6)),tuple(i+rng.randrange(16) for i in c))
            if light > .2:
                pen.line((x+3,y+2,x+rng.randrange(4,10),y+2),(int(255*light+32),int(167*light+40),68))
    return im.convert('RGBA')


# Q1. Owen chose visible bronze with branching, spreading corruption.
# Q2. Pulse toward the claw during windup, keep feet planted.
# Q3. Lift the body with attached legs and show locomotion.
# Duration (ms), charge step, hinge x/y offsets, upper/lower jaw angles.
poses = [
    (680,0,0,0,0,0),
    (60,1,-1,-1,4,-3), (60,2,-2,-3,9,-6), (60,3,-3,-6,15,-11),
    (60,4,-4,-8,20,-16), (60,5,-5,-10,27,-21), (60,6,-6,-11,32,-24),
    (60,7,-6,-11,32,-24), (80,8,-6,-11,32,-24),
    (40,9,-3,-5,27,-26), (40,0,3,6,15,-19), (40,0,10,15,2,-5),
    (90,0,14,19,-10,16),
    (90,0,13,18,-10,16), (130,0,12,17,-10,16), (80,0,10,15,-9,13),
    (70,0,7,12,-7,10), (70,0,4,8,-2,6), (60,0,2,4,2,2),
    (60,0,1,1,2,0), (50,0,0,0,0,0)
]
size = (96,88)
lifts = [0,-1,-2,-3,-4,-5,-5,-5,-5,-3,0,2,3,2,2,1,1,0,-1,-1,0]
walk = [(40,0,dx,dy,0,0) for dx,dy in
        [(0,0),(-1,0),(-2,0),(-1,1),(0,0),(1,0),(2,0),(1,1)]]
bob = [0,-1,-2,-1,0,-1,-2,-1]
shells = [shell(False), shell(True)]


def pulse(frame, step, hinge):
    """Route the bright edge along the lesion, forearm and moving upper jaw."""
    if not step:
        return
    x,y = hinge
    vessels = [
        [(59,24),(57,26),(53,29),(49,29)],
        [(60,26),(60,31),(57,33),(54,32)],
        [(49,29),(46,32),(41,32),(39,34)],
        [(41,32),(38,34),(34,33),(31,35)],
        [(31,35),(29,37),(x+5,y-6)],
        [(x+5,y-6),(x+2,y-8),(x-2,y-8)],
        [(x+2,y-8),(x+3,y-11),(x+6,y-13)],
        [(x+3,y-11),(x+1,y-13),(x+1,y-15)],
    ]
    light = Image.new('RGBA',size)
    pen = ImageDraw.Draw(light)
    for i,path in enumerate(vessels):
        age = step-i-1
        if 0 <= age < 4:
            pen.line(path, ('#e63dcb','#ab208a','#872267','#73265c')[age],3)
            pen.line(path, ('#fff2ff','#ffbaff','#fc6dd7','#ce509b')[age])
    light.putalpha(Image.composite(light.getchannel('A'),Image.new('L',size),frame.getchannel('A')))
    frame.alpha_composite(light)


def clear_face(pose):
    """Ease the resting claw outward, preserving reach at full extension."""
    ms,step,dx,dy,upper,lower = pose
    rest = max(0,1-abs(dy)/9)
    return ms,step,dx-round(3*rest),dy+round(4*rest),upper,lower


def attack(late, pose, lift, phase=None, claw_only=False):
    if not claw_only:
        pose = clear_face(pose)
    _, step, dx, dy, upper, lower = pose
    frame = Image.new('RGBA',size)
    # Paint the upper body in its local coordinates.
    # Arm nestles behind the shell. Its elbow folds during recovery.
    pen = ImageDraw.Draw(frame)
    hinge = (21+dx,50+dy)
    elbow = (23+dx//2,44+dy//2)
    for a,b in [((35,37),elbow),(elbow,hinge)]:
        for width, shade in [(12,ink),(10,'#632e30'),(6,'#a95132'),(2,'#dc7936')]:
            pen.line([a,b],shade,width)
        x,y = b
        for radius,tone in [(5,ink),(4,'#632e30'),(3,'#a95132'),(1,'#dc7936')]:
            pen.ellipse((x-radius,y-radius,x+radius,y+radius),tone)
    frame.alpha_composite(shells[late],(8,6))
    if claw_only:
        frame = Image.new("RGBA",size)
        pen = ImageDraw.Draw(frame)
    # Back the hinge with ivory so the jaws overlap even at full extension.
    x,y = hinge
    pen.ellipse((x-5,y-4,x+4,y+4),'#ae8377')
    for box,angle in [((0,44,80,64),lower),((0,0,80,44),upper)]:
        jaw = Image.new('RGBA',size)
        jaw.paste(claw.crop(box),(8+dx,6+dy+box[1]))
        jaw = jaw.rotate(angle,center=hinge)
        # A single-pixel contour closes the cut edge at the hinge.
        outline = jaw.getchannel('A').filter(ImageFilter.MaxFilter(3))
        if angle:
            edge = (x-6,y-4,x+8,y+4)
            frame.paste(ink,edge,outline.crop(edge))
        frame.alpha_composite(jaw)
    if claw_only:
        return frame
    if late:
        pulse(frame,step,hinge)
    upper_body = frame
    frame = Image.new('RGBA',size)
    for leg in legs(lift,phase):
        frame.alpha_composite(leg,(8,6))
    frame.alpha_composite(upper_body,(0,lift))
    l,t,r,b = frame.getbbox()
    assert l>0 and t>0 and r<96 and b<88
    return frame


def background():
    scene = pavement()
    shade = Image.new('RGBA',scene.size)
    ImageDraw.Draw(shade).ellipse((49,48,117,75),fill=(3,6,20,174))
    shade.save(out/'shadow.png')
    rng = Random(20)
    rain = Image.new('RGBA',scene.size)
    for _ in range(70):
        x,y = rng.randrange(168),rng.randrange(100)
        ImageDraw.Draw(rain).line((x,y,x-2,y+6),(150,205,255,rng.randrange(25,110)))
    return scene,rain


def export():
    scene,rain = background()
    scene.save(out/'street.png')
    rain.save(out/'rain.png')
    scene.alpha_composite(Image.open(out/'shadow.png'))
    sheet = Image.new('RGBA',(96*len(poses),352))
    frames = []
    for i,pose in enumerate(poses):
        plate = Image.new('RGB',(672,456),'#0a1122')
        for late in (False,True):
            sprite = attack(late,pose,lifts[i])
            sheet.paste(sprite,(96*i,88*late))
            view = scene.copy()
            view.alpha_composite(sprite,(36,11))
            view.alpha_composite(rain)
            plate.paste(view.resize((336,200),0),(336*late,0))
            detail = sprite.crop((6,2,90,86)).resize((252,252),0)
            plate.paste(detail,(336*late+42,200),detail)
            if i == 0:
                sprite.crop((8,6,88,70)).save(out / ('late.png' if late else 'early.png'))
        frames.append(plate)
    frames[0].save(out/'study.png')
    for phase,pose in enumerate(walk):
        for late in (False,True):
            sheet.paste(attack(late,pose,bob[phase],phase),(96*phase,176+88*late))
    sheet.save(out/'attack.png')
    frames[0].save(out/'attack.gif',save_all=True,append_images=frames[1:],
                   duration=[pose[0] for pose in poses],loop=0,disposal=2)
    resources = ['[gd_resource type="SpriteFrames" format=3]',
                 '[ext_resource type="Texture2D" path="res://attack.png" id="1"]']
    animations = []
    for row,name in enumerate(['early','late','early_walk','late_walk']):
        entries = []
        for i,pose in enumerate(poses if row < 2 else walk):
            key = f'{name}_{i}'
            resources.append(f'[sub_resource type="AtlasTexture" id="{key}"]\natlas = ExtResource("1")\nregion = Rect2({96*i}, {88*row}, 96, 88)\nfilter_clip = true')
            entries.append(f'{{"duration": {pose[0]/10}, "texture": SubResource("{key}")}}')
        animations.append(f'{{"frames": [{", ".join(entries)}], "loop": true, "name": &"{name}", "speed": 100.0}}')
    resources.append('[resource]\nanimations = ['+',\n'.join(animations)+']')
    (out/'mudbell.tres').write_text('\n\n'.join(resources)+'\n')


if __name__ == '__main__':
    export()
