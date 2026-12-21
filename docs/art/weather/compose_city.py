"""Bake the quay, wet paving and static light at one pixel per world unit."""
from pathlib import Path
import json, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
root=Path(__file__).parent/'sample/city'
def read(name):
    return json.loads((root/(name+'.json')).read_text())
def art(name):
    return Image.open(root/(name+'.png')).convert('RGBA')
layout=read('layout')
rng=random.Random(376)
W,H,top=1440,750,120
Y,X=np.mgrid[-top:H-top,:W]
p=np.asarray(art('paving'))[:,:,:3].astype(float)
base=np.pad(p,((top,90),(0,480),(0,0)),mode='reflect')
stone=np.tile(np.asarray(art('../worn'))[:,:,:3],(6,8,1))[:H,:W]
weight=np.asarray(Image.fromarray(np.uint8((base[:,:,2]-base[:,:,1]>10)*230)).filter(ImageFilter.GaussianBlur(7)))/255
weight[(X>245)&(X<593)&(Y<289)&(Y>=224)]=0
base=base*(1-weight[:,:,None])+stone*weight[:,:,None]
bank=np.interp(Y,*list(zip(*layout['canal']))[::-1]).astype(int)
water=np.abs(X-bank)<57
base[water]=[9,27,49]
im=Image.fromarray(np.uint8(base))
d=ImageDraw.Draw(im)
def brick(x,y,w,h):
    y+=top
    c=rng.randint(32,62)
    d.rectangle((x,y,x+w-1,y+h-1),(10,17,29))
    d.rectangle((x+1,y+1,x+w-2,y+h-3),(c,c+9,c+24))
    d.line((x+2,y+1,x+w-3,y+1),(c+32,c+47,c+68))
    d.line((x+2,y+2,x+2,y+h-4),(c+15,c+26,c+41))
for _ in range(2600):
    y=rng.randrange(H)
    x=bank[y,0]+rng.randrange(-54,46)
    c=rng.randrange(9,30)
    d.line((x,y,x+rng.randrange(1,12),y),(c,c*2,c*3))
for y in range(-top,630,13):
    for dx in [-72,55]:
        brick(bank[y+top,0]+dx,y,18,13)
im.paste(art('../worn').crop((0,0,159,88)),(985,304+top))
for y in [292,388]:
    d.rectangle((985,y+top,1144,y+top+23),(14,23,38))
    for x in range(985,1144,20):
        brick(x,y+9,20,11)
        brick(x,y-1,20,12)
    for x in [980,1126]:
        brick(x,y-7,24,30)
        brick(x-2,y-9,28,13)
props=layout['furnishings']+[dict(kind=k,at=[x,y]) for k,x,y in [
    ('lamp',994,303),('lamp',1140,303),('barrels',1180,273),('bench',1255,266),
    ('planter',1280,426),('lamp',1376,304),('stall_blue',1385,452),('planter',56,285)]]
lights=[]
def lamp(x,y,r=1):
    lights.append([x,y,r])
def paste(kind,x,y,shade):
    a=art(kind)
    a=Image.fromarray(np.uint8(np.clip(np.array(a)*[*shade,1],0,255)))
    im.paste(a,(x,y+top),a)
for k,x,y,shade in [('apothecary',721,-140,(.77,.84,1)),('smithy',1160,-93,(.82,.9,1)),('smithy',-67,-65,(.78,.87,1)),('tavern',212,-72,(.95,.94,1))]:
    paste(k,x,y,shade)
    for u,v,r in {'tavern':[(223,257,1.55),(165,252,.64),(281,252,.64),(110,262,.95),(334,262,.95),(75,176,.68),(297,176,.68),(221,134,.45)],'smithy':[(98,294,1),(165,290,.6),(216,217,.6)],'apothecary':[(80,271,.9),(160,264,.64),(64,177,.5)]}[k]:
        lamp(x+u,y+v,r)
for k,x,y in [('apothecary',-42,411),('smithy',124,454),('smithy',593,466),('apothecary',789,430),('tavern',1142,468)]:
    paste(k,x,y,(.47,.56,.77))
a=np.array(im,dtype=float)*[.79,.86,1.04]
piv=read('pivots')
for ob in props:
    k=ob['kind']
    x,y=ob['at']
    w,h=piv[k]['blocking_size']
    a*=1-.64*np.exp(-((X-x)/(w*.77+4))**2-((Y-y)/(h*.52+2))**2)[:,:,None]
    if k=='lamp': lamp(x-21,y-42,1.1)
    if k=='gatepost': lamp(x,y-59,.85)
for x,y,r in lights:
    halo=np.exp(-((X-x)/(43*r))**2-((Y-y)/(36*r))**2)
    spill=np.exp(-((X-x)/(64*r))**2-((Y-y-69)/(68*r))**2)
    texture=np.clip((a[:,:,2]-25)/53,.18,1.1)
    a+=halo[:,:,None]*[96,45,6]+(spill*texture)[:,:,None]*[92,46,6]
    if r>=.85:
        for i in range(176):
            u=int(rng.gauss(x,12*r))
            v=y+top+rng.randrange(63,161)
            if 0<u<W-9 and v<H and (v-top>283 or x>700):
                a[v,u:u+rng.randrange(1,9)]+=rng.random()**2*np.array([133,74,12])
Image.fromarray(np.uint8(a.clip(0,255))).save(root/'quay.png')
(root/'stage.json').write_text(json.dumps(dict(props=props,lights=lights)))
