"""Extend the existing arrival study with provisional neighboring shopfronts."""
from pathlib import Path
from random import Random
import numpy as np
from PIL import Image, ImageDraw, ImageOps

out = Path(__file__).parent/"sample"
source = Image.open(out/"square.png").convert("RGB")
img = Image.new("RGB",(960,636))
img.paste(source,(48,36))
img.paste(ImageOps.mirror(source.crop((0,0,48,600))),(0,36))
img.paste(ImageOps.mirror(source.crop((816,0,864,600))),(912,36))
img.paste(ImageOps.flip(img.crop((0,36,960,72))),(0,0))
d=ImageDraw.Draw(img)
rng=Random(618)
lights=[]
ink="#100e21"

def beam(x,y,w,h):
    d.rectangle((x,y,x+w,y+h),"#48252b",ink)
    d.line((x+1,y+h-1,x+1,y+1,x+w-1,y+1),"#945335")

def bay(x,y,w,cool):
    # Shop kit reused from the tavern sheet. Windows share its pixel grid.
    d.rectangle((x-3,y+75,x+w+3,y+244),"#0a1322")
    d.rectangle((x,y+80,x+w,y+238),"#8b5940",ink)
    for v in range(135,237,6):
        d.line((x,v+y,x+w,v+y),"#633934")
    for u in range(x+6,x+w-40,57):
        beam(u,y+131,6,102)
        for v in (144,198):
            d.rectangle((u+11,v+y,u+46,v+y+27),ink)
            for i in range(4):
                for j in range(3):
                    a,b=u+13+i*8,y+v+2+j*8
                    lit = (u//57+v//50)%3 != 0
                    d.rectangle((a,b,a+6,b+6),rng.choice(["#ffb234","#ef8724","#ffce56"]) if lit else "#35415a")
                    d.line((a,b,a+6,b+6),"#9d4114" if lit else "#202239")
            if lit: lights.append((u+28,y+v+14))
            beam(u+8,v+y+27,41,4)
    for v in (132,178,232):
        beam(x,y+v,w,7)
    for u in (x,x+w-9): beam(u,y+128,9,112)
    for i in range(10):
        v=y+i*13
        u=x+16-i*3 - (i%2)*7
        while u<x+w-15+i*3:
            col=rng.choice(["#30354b","#2a3652","#344361"]) if cool else rng.choice(["#532333","#702e37","#5f2633"])
            d.rounded_rectangle((u,v,u+16,v+18),3,col,ink)
            d.line((u+2,v+2,u+2,v+14,u+12,v+14),"#52678a" if cool else "#9f4730")
            d.point((u+3,v+12),"#a58570")
            u+=15
    beam(x+10,y-4,w-20,8)
    # Striped canvas and a low shop counter.
    for i in range(11):
        a=x+8+i*14
        cloth=("#2c6661" if cool else "#8c323a") if i%2 else "#ca995b"
        d.polygon([(a+6,y+183),(a+19,y+183),(a+14,y+201),(a,y+201)],cloth,ink)
        d.rounded_rectangle((a,y+198,a+14,y+206),3,cloth,ink)
    beam(x+6,y+229,157,12)
    for i in range(6):
        u=x+8+i*26
        beam(u,y+222,24,14)
        for j in range(13):
            a,b=u+rng.randint(2,20),y+rng.randint(218,224)
            d.ellipse((a,b,a+4,b+4),["#ab332f","#b87322","#809433"][i%3],ink)
            d.point((a+1,b+1),"#eec668")

bay(-36,27,179,False)
lights.clear()
bay(10,115,178,True)
bay(819,14,176,True)
lights[:]=[(x,y) for x,y in lights if x<400]
bay(782,89,186,False)
for x,y in [(178,340),(803,310)]:
    d.line((x,y-20,x,y+22),ink,4)
    d.rectangle((x-5,y-11,x+5,y+2),"#ffb325",ink)
    d.rectangle((x-2,y-9,x+2,y),"#fff3a0")
    d.polygon([(x-7,y-11),(x,y-17),(x+7,y-11)],"#312334",ink)
    lights.append((x,y-5))
Y,X=np.mgrid[:636,:960]
rgb=np.array(img,dtype=float)
for x,y in lights:
    glow=np.exp(-((X-x)/23)**2-((Y-y)/19)**2)
    rgb+=np.round(glow*14)[...,None]*[7,3,0.4]
Image.fromarray(np.clip(rgb,0,255).astype("uint8")).save(out/"city-square.png")
