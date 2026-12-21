"""Original courtyard backdrop for the paired enemy study."""
from pathlib import Path
from random import Random
from math import exp
from PIL import Image, ImageDraw

rng = Random(37)
w,h = 272,180
im = Image.new('RGB',(w,h),'#081528')
p = ImageDraw.Draw(im)
for y in range(-4,h,8):
    for x in range(-14+(y//8%2)*7,w,14):
        v = rng.randrange(15)
        light = exp(-((x-24)/28)**2-y/92)
        c = (19+v+int(118*light),35+v+int(48*light),60+v)
        p.rounded_rectangle((x,y,x+12,y+6),2,c)
        p.line((x+2,y,x+rng.randrange(3,11),y),tuple(i+13 for i in c))
        for _ in range(5):
            p.point((x+rng.randrange(1,12),y+rng.randrange(1,6)),tuple(i+rng.randrange(16) for i in c))
        if light > .13:
            p.line((x+3,y+2,x+rng.randrange(4,10),y+2),(int(205*light+42),int(138*light+53),62))
for x in (0,263):
    for y in range(-5,h,14):
        p.rounded_rectangle((x,y,x+8,y+12),2,'#0d1c2e')
        p.rounded_rectangle((x+1,y,x+7,y+10),2,'#35435a')
        p.line((x+2,y,x+6,y),'#596577')
for cx,cy in [(0,0),(269,7),(268,172),(0,182)]:
    for _ in range(200):
        x,y = int(rng.gauss(cx,10)),int(rng.gauss(cy,15))
        p.polygon([(x-4,y+4),(x,y-2),(x+3,y-1),(x+1,y+3)],'#051b29')
        p.line((x-2,y+2,x+1,y-1),rng.choice(['#155054','#36685f','#103744']),2)
        p.point((x+1,y-1),'#7a9979')
p.rectangle((20,15,23,41),'#091326')
p.rectangle((18,38,25,42),'#11152a')
p.polygon([(12,15),(21,6),(31,15),(28,17),(26,28),(17,28),(15,17)],'#161023')
p.line((14,14,21,7,28,14),'#ad6224')
p.rectangle((17,16,26,25),'#ff9f0c')
p.rectangle((18,17,25,23),'#fff36e')
p.line((21,16,21,25),'#9b4b17')
for r in range(34,2,-1):
    ImageDraw.Draw(im,'RGBA').ellipse((21-r,20-r,21+r,20+r),(255,159,23,5))
im.save(Path(__file__).with_name('court.png'))
