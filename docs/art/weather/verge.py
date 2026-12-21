"""Extend the street outside the old camera bounds without changing its pixels."""
from pathlib import Path
from random import Random
from PIL import Image, ImageDraw, ImageOps

out = Path(__file__).parent / "sample"
old = Image.open(out/"street.png")
img = Image.new("RGBA",(864,352),"#071824")
img.paste(old,(96,96))
img.paste(ImageOps.mirror(old.crop((0,0,96,232))),(0,96))
img.paste(ImageOps.mirror(old.crop((576,0,672,232))),(768,96))
d = ImageDraw.Draw(img)
r = Random(70)
pick, rand = r.choice, r.randint
for top,bottom in [(0,95),(328,351)]:
    for _ in range(10500):
        x,y=rand(0,864),rand(top,bottom)
        d.line((x,y,x+rand(-4,4),y-rand(1,7)),pick(["#082734","#10353a","#142f37","#0c2231","#0b292c"]),2)

def crown(x,y,size):
    # Overlapping leaf sprays with dark undersides, moonlit tips and rain beads.
    d.ellipse((x-size-3,y-size+6,x+size+3,y+size+9),"#041321")
    for j in range(75):
        u,v=rand(-size,size),rand(-size,size)
        if u*u+v*v > size*size: continue
        a,b=x+u,y+v
        d.ellipse((a-7,b-4,a+7,b+8),"#061a29")
    for h in range(3):
        for _ in range(size*2):
            u,v=rand(-size,size),rand(-size,size)
            if u*u+v*v > (size-h*5)**2: continue
            a,b=x+u,y+v-h*4
            for i in (-1,1):
                c,e=a+i*rand(3,8),b+rand(3,9)
                d.polygon([(a,b),(c,b+2),(c,e),(a,b+4)],pick([
                    ["#092536","#09202c","#0b303a"],
                    ["#0d3d45","#123745","#154343"],
                    ["#1a514c","#24544a","#1d4852"]][h]))
                if rand(0,3)==0:
                    d.line((a,b,a+i*3,b+1),pick(["#346761","#426256","#508475"]))
                if rand(0,24)==0: d.point((c,e),"#91b8cc")
for x in range(0,930,54):
    crown(x,rand(8,24),rand(31,47))
for x in [35,138,167,286,469,529,695,783,850]:
    crown(x,rand(42,53),rand(26,33))
for x in range(0,870,47):
    crown(x,rand(354,366),rand(22,30))
for _ in range(80):
    x,y=rand(0,864),rand(69,95)
    for k in range(5):
        u,v=x+rand(-5,5),y-rand(1,6)
        d.line((x,y,u,v),pick(["#294940","#174744","#316145"]))
        if rand(0,6)==0:
            d.line((u,v,u+1,v),pick(["#a8a3c6","#7099c2","#bea653"]))
# Preserve the existing road, lamp and walk exactly inside the original camera.
img.paste(old.crop((0,1,672,217)),(96,97))
img.save(out/"verge.png")

# The second camera test reveals the lane behind the hedge. Retain all
# original pixels where the two views overlap.
old_verge=img
img=Image.new("RGBA",(1152,512),"#091e29")
d=ImageDraw.Draw(img)
for x in range(0,1152,672):
    img.paste(old,(x,-82))
for x in range(0,1200,46):
    crown(x,110+rand(-16,12),rand(30,51))
for x in range(0,1200,48):
    crown(x,505+rand(-10,12),rand(30,47))

windows=[]
def cottage(x,w,base):
    # Blue slate, timber lintels and inset window panes behind the trees.
    d.rectangle((x,0,x+w,base+5),"#060e20")
    d.rectangle((x+3,0,x+w-3,base-6),"#4b302e")
    for v in range(base-48,base-6,6):
        d.line((x+3,v,x+w-3,v),"#261d26")
    for u in range(x+5,x+w-4,34):
        d.rectangle((u,base-46,u+4,base-5),"#161521")
        d.line((u+1,base-45,u+1,base-6),"#74432e")
        if u+30>=x+w or rand(0,3)==0: continue
        windows.append((u+18,base-25))
        d.rectangle((u+8,base-38,u+28,base-13),"#150f1c")
        for j in range(2):
            for k in range(2):
                a,b=u+10+9*j,base-35+10*k
                d.rectangle((a,b,a+6,b+8),"#de6620")
                d.rectangle((a+1,b+1,a+5,b+6),"#ffb832")
                d.line((a,b,a+6,b+8),"#923716")
        d.line((u+7,base-12,u+29,base-12),"#e18b39")
    for j,v in enumerate(range(base-145,base-47,11)):
        for u in range(x-9-(j%2)*7,x+w+6,15):
            face=pick(["#392336","#4b2636","#472338","#552a37","#432538"])
            d.rounded_rectangle((u,v,u+15,v+13),3,"#140f20")
            d.rounded_rectangle((u+1,v,u+13,v+10),2,face)
            d.line((u+2,v+10,u+12,v+10),"#854236")
            d.line((u+2,v+1,u+2,v+7),"#623344")
            d.point((u+rand(3,10),v+rand(2,8)),"#92605c")
    d.line((x-10,base-44,x+w+8,base-44),"#1a1220",3)

for x,w,b in [(24,204,106),(325,221,118),(682,183,102),(981,144,119)]:
    cottage(x,w,b)
for x in range(0,1200,56):
    crown(x,rand(140,155),rand(31,45))
for x in (260,590,922):
    crown(x,31,48)
    crown(x+23,65,42)
from PIL import ImageChops,ImageFilter
spill=Image.new("RGB",img.size)
glow=ImageDraw.Draw(spill)
for u,v in windows:
    glow.ellipse((u-14,v-15,u+14,v+15),"#be550f")
img=ImageChops.add(img.convert("RGB"),spill.filter(ImageFilter.GaussianBlur(13))).convert("RGBA")
img.paste(old_verge,(128,128))
img.paste(ImageOps.mirror(old_verge.crop((0,0,128,352))),(0,128))
img.paste(ImageOps.mirror(old_verge.crop((704,0,864,352))),(992,128))
img.save(out/"village.png")
