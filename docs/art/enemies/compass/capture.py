"""Match both Godot captures to directional poses, then encode GIFs."""
from pathlib import Path
from sys import argv
from math import pi, sin, cos
from PIL import Image, ImageSequence

out = Path(__file__).parent
root = Path(argv[1])
crab,moth = [Image.open(out/(n+'.png')) for n in ('mudbell','gloamwing')]
turn_atlas = [Image.open(out/f'turn{i}.png') for i in range(2)]
hover = [Image.open(out/f'hover{i}.png') for i in range(2)]
starts = [(-39,16),(-39,-16),(-16,-39),(16,-39),(39,-16),(39,16),(16,39),(-16,39)]


def check_sprite(view, atlas, row, col, x, y):
    frame = atlas.crop((128*col,128*row,128*col+128,128*row+128))
    actual = view.crop((x-64,y-64,x+64,y+64))
    from PIL import ImageChops
    diff = ImageChops.difference(frame.convert("RGB"),actual)
    check = Image.composite(diff,Image.new("RGB",frame.size),frame.getchannel("A"))
    assert check.getbbox() is None,(row,col,x,y,check.getbbox())


def encode(views,name,ms):
    w,h = views[0].size
    sample = Image.new('RGB',(w,h*8))
    for j,i in enumerate([0,10,22,36,52,64,78,88]):
        sample.paste(views[i],(0,h*j))
    palette = sample.quantize(colors=256)
    frames = [im.quantize(palette=palette,dither=Image.Dither.NONE) for im in views]
    path = out/(name+'.gif')
    frames[0].save(path,save_all=True,append_images=frames[1:],duration=ms,loop=0,optimize=False)
    with Image.open(path) as gif:
        assert sum(f.info['duration'] for f in ImageSequence.Iterator(gif)) == len(views)*ms


moves = []
turns = []
# Each pupil has four dark pixels. Claw overlap must not hide one mid-step.
pupil = (24,14,26)
eyes = [0]*5+[1]*5+[2]*13+[1]*5+[0]*4
for i in range(256):
    view = Image.open(root/'directions'/f'{i:03}.png').convert('RGB')
    d = i//32
    heading = 4*d+max(0,(i%32-24)//2)
    start,end = starts[d],starts[(d+1)%8]
    # Godot rounds half away from zero.
    def pos(a,b,scale=1):
        v = (a+(b-a)*((i if scale!=1 else i-i%2)%32)/32)*scale
        return int(v+.5 if v>=0 else v-.5)
    turn = Image.new("RGB",(232,96))
    for side in range(2):
        x = 104+208*side+pos(start[0],end[0])
        y = 90+pos(start[1],end[1])
        phase = i//2%8
        check_sprite(view,turn_atlas[side],heading,phase,x,y)
        closeup = view.crop((x-58,y-48,x+58,y+48))
        assert list(closeup.get_flattened_data()).count(pupil) == eyes[heading]*4,(d,phase,side)
        turn.paste(closeup,(116*side,0))
        phase = i%16
        height = 15+round(2*sin(phase*pi/8))
        missed = i%64-16
        if side and 0<=missed<=20:
            height -= [0,0,0,1,1,2,3,4,5,6,7,7,6,5,3,2,1,0,-1,-1,0][missed]
            if missed<16:
                phase = 16+missed
        mx = 104+208*side+pos(start[0],end[0],.72)
        my = 293+pos(start[1],end[1],.72)-height
        check_sprite(view,hover[side],heading,phase,mx,my)
    turns.append(turn.resize((928,384),0))
    moves.append(view.resize((832,720),0))
print('PASS 1024 rendered movement poses')
encode(moves,'movement',20)
moves.clear()
encode(turns,'turns',20)
turns.clear()

attacks = []
for i in range(120):
    view = Image.open(root/'attacks'/f'{i:03}.png').convert('RGB')
    for side in range(2):
        for d in range(8):
            x = 64+128*d
            if i == 65:
                check_sprite(view,crab,d+8*side,20,x,64+128*side)
            t = i+side*8
            if 87<=t<=92:
                distance = 15+(t-84)*4
                cx = x+round(distance*sin(d*pi/4))
                cy = 317+128*side-round((distance+(7 if d in [0,1,7] else 0))*cos(d*pi/4))
                r,g,b = view.getpixel((cx,cy))
                assert r>220 and g>160,(i,d,side,r,g,b)
    attacks.append(view)
print('PASS 16 strikes and 16 projectile paths')
encode(attacks,'attacks',20)

world = []
for i in range(256):
    frame = Image.open(root/'enemy-scale'/f'{i:03}.png').convert('RGB')
    assert frame.size == (960,540)
    world.append(frame)
encode(world,'world',20)
world.clear()

profiles = []
for i in range(192):
    view = Image.open(root/'profile'/f'{i:03}.png').convert('RGB')
    assert view.size == (464,300)
    for row in range(2):
        for late in range(2):
            phase = i%16
            y = 84+150*row-round(2*sin(phase*pi/8))
            missed = i%64-16
            if late and 0<=missed<=20:
                y += [0,0,0,1,1,2,3,4,5,6,7,7,6,5,3,2,1,0,-1,-1,0][missed]
                if missed<16:
                    phase += 16
            x = 116+232*late-round(42*cos(i*pi/96))*(1-2*row)
            check_sprite(view,hover[late],8+16*row,phase,x,y)
    profiles.append(view.resize((928,600),0))
encode(profiles,'profile',20)
print('PASS 768 profile sprites')
