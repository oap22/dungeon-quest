"""Verify 50 Hz paired Godot viewport captures and encode a stable-palette GIF."""
from pathlib import Path
from sys import argv
from PIL import Image, ImageSequence

out = Path(__file__).parent
views = []
for i in range(240):
    view = Image.open(Path(argv[1])/f'{i:03d}.png').convert('RGB')
    assert view.size == (544,180)
    for side in range(2):
        lane = view.crop((272*side,0,272*(side+1),180))
        release = 33 - 8*side
        y = 50 + (i%120-release)*4
        if 78 <= y <= 170:
            core = lane.crop((202,y-3,209,y+4)).get_flattened_data()
            assert sum(r>225 and g>155 for r,g,b in core)>15,(i,side)
        # The pale claw and green wing must stay visible throughout.
        claw = lane.crop((0,79,160,165)).get_flattened_data()
        assert sum(r>205 and g>157 and b>100 for r,g,b in claw)>50,(i,side)
        wing = lane.crop((50,0,261,77)).get_flattened_data()
        assert sum(g>125 and g>r+35 and b>95 for r,g,b in wing)>60,(i,side)
        if i == 143-side*5:
            assert sum(r>210 and g>150 and b>100 for r,g,b in lane.crop((88,139,122,155)).get_flattened_data())>45
    views.append(view)
sample = Image.new('RGB',(544,180*12))
for j,index in enumerate([0,20,33,49,74,95,112,127,131,143,151,168]):
    sample.paste(views[index],(0,180*j))
palette = sample.quantize(colors=256)
frames = [v.quantize(palette=palette,dither=Image.Dither.NONE).resize((1088,360),0) for v in views]
frames[0].save(out/'courtyard.gif',save_all=True,append_images=frames[1:],duration=20,loop=0,optimize=False)
with Image.open(out/'courtyard.gif') as gif:
    assert sum(f.info['duration'] for f in ImageSequence.Iterator(gif)) == 4800
print('PASS 240 views, both claws and wings visible, strike positions, four projectile paths, 4.8 s loop')
