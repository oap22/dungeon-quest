"""Run with uv run --with pillow --with numpy study.py to rebuild the study."""
from pathlib import Path
from random import Random
from math import sin, tau, exp
import numpy as np
from PIL import Image, ImageDraw

OUT = Path(__file__).parent
W, H, N = 192, 144, 48
rng = Random(98)
rand = rng.randint
Y, X = np.mgrid[:H, :W]
blank = lambda: Image.new("RGBA", (W,H))

def field(cx, cy, rx, ry):
    return np.exp(-((X-cx)/rx)**2-((Y-cy)/ry)**2)

def rgb(arr):
    return Image.fromarray(np.clip(arr,0,255).astype('uint8')).convert('RGBA')

# Chips, bevels and specular breaks stay fixed as the light moves.
stone = Image.new('L',(W,H),8)
edge = Image.new('L',(W,H))
d, e = map(ImageDraw.Draw,(stone,edge))
y = -4
while y < H:
    h = rand(7,11)
    x = -rand(3,15)
    while x < W:
        w = rand(8,17)
        a,b = x+w-1,y+h-1
        v = rand(30,53)
        k = rand(1,3)
        d.rounded_rectangle((x,y,a,b),k,17)
        d.rounded_rectangle((x,y,a-1,b-1),k,v)
        d.line((x+k,y,a-k,y),v+15)
        for _ in range(8):
            i,j=rand(x+2,a-3),rand(y+1,b-3)
            d.line((i,j,i+rand(0,2),j),v+rand(-13,10))
        for _ in range(3):
            i=rand(x+1,a-3)
            e.line((i,y,i+rand(0,2),y),rand(65,240))
        x+=w
    y+=h

noise=np.random.default_rng(5)
wet = field(42,83,29,14)+field(119,105,24,25)+field(82,29,22,9)+field(166,125,20,10)
water = wet + .09*np.sin(X*.3+Y)+.08*np.cos(Y*2) > .56
v = np.asarray(stone)+noise.normal(0,2,(H,W))
v = v*np.where(water,.47,1)
shine = np.asarray(edge)/255
blue = v[:,:,None]*[.78,1.12,1.58]+[3,8,20]
blue += (water*12+shine**3*34)[:,:,None]*[.35,1,1.8]
blue *= (.68+.36*field(95,70,120,100)-.56*field(151,88,19,5))[:,:,None]
ground=rgb(blue)
ground.save(OUT/'paving.png')

lamp=blank()
d=ImageDraw.Draw(lamp)
ink='#100e1a'
def poly(points,c,outline=None):
    d.polygon(points,c,outline)
def line(points,c,width=1):
    d.line(points,c,width)
def box(coords,c,outline=None):
    d.rectangle(coords,c,outline)

# Iron shoe, oak post, brace and overhanging beam.
box((142,76,155,87),'#302434',ink)
box((144,25,153,84),'#44232a',ink)
box((145,26,148,82),'#ac5321')
line((145,35,145,72),'#ffbb38')
line((150,26,150,81),'#231628',2)
for y in [33,67,78]:
    box((143,y,154,y+4),'#353042',ink)
    line((144,y+1,149,y+1),'#b59362')
    d.point((146,y+2),'#ffeb90')
poly([(125,30),(132,30),(145,46),(145,53)],'#71311d',ink)
line((128,32,144,50),'#ffa532')
poly([(111,26),(159,18),(159,26),(111,35)],'#733416',ink)
line((112,27,158,19),'#cb8747',2)
line((113,33,146,27),'#ffb332')
for x,y in [(117,25),(139,21),(153,19)]:
    box((x,y,x+3,y+8),'#322134',ink)
    line((x+1,y+1,x+2,y+1),'#acd0df')
    d.point((x+1,y+7),'#ffdd6a')
poly([(143,19),(149,16),(154,19),(154,27),(144,29)],'#523024',ink)
poly([(144,19),(149,17),(153,19),(148,22)],'#e4a456')
line((145,21,145,27),'#ffcf52')
for y in [34,37,40]:
    d.ellipse((115,y,118,y+4),outline=ink)
    d.point((115,y+2),'#ffc83b')
poly([(108,50),(125,50),(123,62),(117,65),(110,62)],'#ff8b0d',ink)
box((111,51,122,60),'#ffdf37')
d.ellipse((113,52,120,61),'#ffffc4')
for x in [109,113,121,124]:
    line((x,51,x+(1 if x<117 else -1),61),'#692008')
poly([(106,49),(114,43),(115,41),(119,41),(120,44),(127,49),(126,51),(117,53),(106,51)],'#32202a',ink)
line((108,49,115,44),'#ba7140')
line((117,44,117,50),'#725050')
line((108,51,117,53,125,51),'#ffbb21')
line((111,61,117,63,123,61),'#4b1811',2)
line((113,62,117,63,121,62),'#ffbb19')
# Tufted verge with a climbing vine.
for x,y,count in [(153,86,58),(165,82,23),(140,91,22),(149,67,8),(141,26,10)]:
    for _ in range(count):
        i,j=x+rand(-8,8),y+rand(-4,4)
        u,t=i+rand(-4,4),j-rand(2,9)
        line((i,j,u,t),'#102529',2)
        line((i,j-1,u,t),rng.choice(['#28503d','#50622b','#97812a','#18444a']))
        if rand(0,3)==0:
            d.point((u,t),'#ffe35a')
lamp.save(OUT/'lantern.png')

scatter=noise.random((H,W))
spark=shine*1.8+(scatter>.96)*.7+water*scatter**5
def reflection(f):
    phase=tau*f/N
    wave=np.sin(Y*1.7+phase*2)+np.sin(Y*.7-phase*3)
    band=np.exp(-((X-115-wave*2)/10)**2-((Y-100)/32)**2)
    glints=band*(.34+spark*(1.05+.17*wave))
    glow=field(117,55,26,22)*.56+field(117,55,12,11)*.65
    light=(glow+glints+field(117,83,38,34)*(.18+shine*.56))*(1+.04*sin(phase*3))
    return rgb(light[:,:,None]*[239,106,3]+np.maximum(light-1,0)[:,:,None]*[30,75,48])

drops=[(rand(0,W),rand(0,H),rand(0,N-1),rng.choice([6,9,12]),rand(45,165)) for _ in range(78)]
hits=[(x,y,(i*5)%N) for i,(x,y) in enumerate([(42,83),(114,98),(86,31),(167,125),(122,115),(31,80),(78,27),(126,95),(52,86),(161,123),(108,108),(39,87),(91,29),(117,90),(176,127),(123,104),(47,77),(110,117),(73,29),(33,85)])]
def weather(f,heavy):
    rings,rain=blank(),blank()
    r,s=map(ImageDraw.Draw,(rings,rain))
    for x,y,start in hits[:20 if heavy else 7]:
        age=(f-start)%N
        color=(255,196,65) if 100<x<140 else (92,176,255)
        if age<2:
            r.line((x-1,y-2,x,y,x+2,y-3),color+(220,))
        for t in [age,age-3]:
            if 0<=t<11:
                a,b=t+1,round(t*.54)+1
                for lo,hi in [(5,142),(160,239),(255,351)]:
                    r.arc((x-a,y-b,x+a,y+b),lo,hi,color+(180-t*16,))
    for x,y,start,speed,alpha in drops[:78 if heavy else 23]:
        t=(f+start)%N
        # Wrap the repeating screen-space field along both axes.
        i,j=(x-t*4)%W,(y+t*speed)%H
        for u in [i,i+W]:
            for v in [j,j-H]:
                s.line((u,v,u-3,v+speed+2),(132,190,255,alpha//2))
                s.line((u-2,v+speed-1,u-3,v+speed+2),(176,216,255,alpha))
    return rings,rain

def pair(f):
    base=rgb(blue+np.asarray(reflection(f))[:,:,:3])
    frame=Image.new('RGB',(W*2+4,H),'#090f20')
    for heavy in [False,True]:
        rings,rain=weather(f,heavy)
        view=Image.alpha_composite(base,rings)
        view.alpha_composite(lamp)
        view.alpha_composite(rain)
        frame.paste(view,((W+4)*heavy,0))
    return frame.resize((frame.width*2,H*2),Image.Resampling.NEAREST)

if __name__=='__main__':
    # Native 8-column sheets, left to right then down. Light uses additive blending.
    for idx,name in enumerate(["light","rings","rain","rings-heavy","rain-heavy"]):
        sheet=Image.new("RGBA",(8*W,6*H))
        for f in range(N):
            layer=reflection(f) if idx==0 else weather(f,idx>2)[(idx-1)%2]
            sheet.paste(layer,(f%8*W,f//8*H))
        sheet.save(OUT/(name+".png"))
    frames=[pair(f) for f in range(N)]
    assert pair(N).tobytes()==frames[0].tobytes()
    frames[4].save(OUT/'preview.png')
    palette=frames[4].quantize(256)
    frames=[im.quantize(palette=palette,dither=Image.Dither.NONE) for im in frames]
    frames[0].save(OUT/'comparison.gif',save_all=True,append_images=frames[1:],duration=60,loop=0,optimize=False)
