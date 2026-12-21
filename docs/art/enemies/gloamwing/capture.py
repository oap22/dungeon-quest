"""Check shot travel in Godot viewport PNGs and package the loop."""
from pathlib import Path
from sys import argv
from PIL import Image, ImageSequence

out = Path(__file__).parent
views = []
for i in range(120):
    view = Image.open(Path(argv[1])/f'{i:03}.png').convert('RGB')
    assert view.size == (336,152)
    if len(argv) > 2:
        baseline = Image.open(Path(argv[2])/f'{i:03}.png').convert('RGB')
        assert view.crop((0,0,168,152)).tobytes() == baseline.crop((0,0,168,152)).tobytes()
        if 40 <= i < 84:
            assert view.tobytes() == baseline.tobytes()
        if i == 26:
            # Compare the white seed highlight at the bottom of the mask.
            def highlight(im):
                return max(y for y in range(45,70) for x in range(257,265)
                           if min(im.getpixel((x,y))) > 235)
            assert highlight(view) - highlight(baseline) == 7
    for side,release in enumerate([84,76]):
        # Track the gold core independently of the glow and rain.
        x = (75,245)[side]
        y = 50+4*(i-release)
        if 78 <= y <= 144:
            pixels = view.crop((x-3,y-3,x+4,y+4)).get_flattened_data()
            assert sum(r>240 and g>185 for r,g,b in pixels)>15,(i,x,y)
        if i < release:
            assert not any(r>240 and g>185 for r,g,b in view.crop((x-3,80,x+4,145)).get_flattened_data())
    views.append(view.resize((1008,456),0))
views[26].save(out/'dip.png')
views[0].save(out/'injury.gif',save_all=True,append_images=views[1:],duration=20,loop=0)
assert sum(f.info['duration'] for f in ImageSequence.Iterator(Image.open(out/'injury.gif'))) == 2400
print('PASS 120 views, projectile paths and GIF timing')
