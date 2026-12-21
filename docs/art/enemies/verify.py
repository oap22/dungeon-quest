"""Check Mudbell exports and optionally Godot 4.5's imported WebP payload."""
from io import BytesIO
import re
import sys

from PIL import Image, ImageSequence
from study import attack, out, poses, walk, lifts, bob, legs, shells
from PIL import ImageChops

sheet = Image.open(out/'attack.png')
gif = Image.open(out/'attack.gif')
resource = (out/'mudbell.tres').read_text()
times = [p[0] for p in poses]
assert [f.info['duration'] for f in ImageSequence.Iterator(gif)] == times
assert [float(n)*10 for n in re.findall(r'"duration": ([\d.]+)',resource)] == times*2 + [40]*16
assert resource.count('"speed": 100.0') == 4
assert sheet.size == (96*len(poses),352)
for row in range(4):
    for i,pose in enumerate(poses if row < 2 else walk):
        x,y = 96*i,88*row
        assert f'region = Rect2({x}, {y}, 96, 88)' in resource
        frame = sheet.crop((x,y,x+96,y+88))
        phase = None if row < 2 else i
        lift = lifts[i] if row < 2 else bob[i]
        assert frame.tobytes() == attack(row%2,pose,lift,phase).tobytes()
        shell = Image.new('L',(80,64))
        shell.paste(shells[row%2].getchannel('A'),(0,lift))
        for index, leg in enumerate(legs(lift,phase)):
            overlap = ImageChops.multiply(shell,leg.getchannel('A')).histogram()[255]
            assert overlap >= 8,(row,i,index,overlap)
            if row < 2:
                toe = [10,5,7,16][index%4]
                assert leg.getpixel((toe if index<4 else 79-toe,[31,39,47,58][index%4]))[3]
        if row == 1 and pose[1]:
            off = attack(row,(pose[0],0,*pose[2:]),lift)
            assert frame.getchannel('A').tobytes() == off.getchannel('A').tobytes()
            assert frame.tobytes() != off.tobytes()
print('PASS 58 poses, 464 hip overlaps, planted attack toes, pulse mask and timing')
if '--imported' in sys.argv:
    for name in ['attack','street','rain','shadow']:
        data = next((out/'.godot/imported').glob(name+'.png-*.ctex')).read_bytes()
        decoded = Image.open(BytesIO(data[data.index(b'RIFF'):])).convert('RGBA')
        src = Image.open(out/(name+'.png')).convert('RGBA')
        assert decoded.size == src.size
        for bg in ['black','white']:
            base = Image.new('RGBA',src.size,bg)
            assert Image.alpha_composite(base,decoded).tobytes() == Image.alpha_composite(base,src).tobytes()
        print('PASS imported visible pixels',name)
