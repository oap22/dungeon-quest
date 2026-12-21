"""Verify and assemble the 50 Hz Godot viewport captures without interpolation."""
from pathlib import Path
from sys import argv
from itertools import accumulate
from PIL import Image, ImageChops
from study import out, poses

frames = []
sheet = Image.open(out/'attack.png')
floor,shade,rain = [Image.open(out/f'{name}.png') for name in ('street','shadow','rain')]
ends = list(accumulate(pose[0] for pose in poses))
# Independent reference trajectory: signed steps and duration in 20 ms ticks.
def trajectory(start, segments):
    for distance, ticks in segments:
        assert start % 4 == 0
        for tick in range(ticks):
            yield start + int(distance*tick/ticks)
        start += distance

def route(a,b,c,d,e):
    approach = list(trajectory(0, [(12,18),(0,a),(-4,6),(0,b),(16,20),(0,c),(8,12)]))
    retreat = list(trajectory(32, [(-16,22),(0,d),(-4,6),(0,e),(-12,18)]))
    timeline = approach + [None]*(ends[-1]//20) + retreat
    return len(approach),timeline + [0]*(251-len(timeline))

routes = [route(8,5,9,7,10),route(6,4,7,5,7)]
for tick in range(251):
    ms = tick*20
    view = Image.open(Path(argv[1])/f'{ms:04}.png').convert('RGB')
    assert view.size == (336,100)
    for side,(arrival,timeline) in enumerate(routes):
        step = timeline[tick]
        walking = step is not None
        dx = -32+2*step if walking else 32
        col = step%8 if walking else next(i for i,end in enumerate(ends) if ms-20*arrival < end)
        tile = floor.copy()
        tile.alpha_composite(shade,(dx,0))
        x,y = 96*col,88*(side+2*walking)
        tile.alpha_composite(sheet.crop((x,y,x+96,y+88)),(36+dx,11))
        tile.alpha_composite(rain)
        actual = view.crop((168*side,0,168*(side+1),100))
        diff = ImageChops.difference(tile.convert('RGB'),actual)
        assert max(high for low,high in diff.getextrema()) <= 2,(ms,side,diff.getextrema())
    frames.append(view.resize((1008,300),0))
frames[0].save(out/'comparison.gif',save_all=True,append_images=frames[1:],duration=20,loop=0)
print('PASS',len(frames),'Godot frames at 50 Hz')
