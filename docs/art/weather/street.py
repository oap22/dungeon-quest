"""Generate the larger street outside the selected 192 x 144 patch."""
from PIL import Image,ImageDraw
import numpy as np
from random import Random
import paving as p

out = p.OUT / 'sample'
p.W,p.H = 672,232
p.y,p.x = np.mgrid[:p.H,:p.W]
road,_,_,_ = p.paving()
# Neutralize the second copy of the study's baked-in light and shadow.
road /= (.68+.36*p.field(95,70,120,100)-.56*p.field(151,88,19,5))[...,None]
road *= (.66+.35*p.field(351,114,123,106))[...,None]
x,y = p.x-240,p.y-40
road *= (1-.35*np.exp(-((y-2)/14)**2)-.32*np.exp(-((y-169)/12)**2))[...,None]
# Match the original stones with a feathered, irregular perimeter.
mask = np.clip(np.minimum.reduce([x,191-x,y,143-y])/13+p.patch(4)*.09,0,1)
mask[(x<0)|(x>=192)|(y<0)|(y>=144)]=0
patch=road[40:184,240:432]
a=mask[40:184,240:432,None]
patch[:]=patch*(1-a)+np.asarray(Image.open(out/'worn.png'))[:,:,:3]*a
img=p.image(road)
d=ImageDraw.Draw(img)
r=Random(413)
rand=r.randint
for side in (0,1):
    curb=side*209+1
    d.rectangle((0,curb if side else -40,672,232 if side else curb),'#091c26')
    for _ in range(2800):
        i,j=rand(0,672),curb+rand(0,40)*(1 if side else -1)
        d.line((i,j,i+rand(-5,4),j-rand(1,8)),r.choice(['#123634','#144449','#082631','#194543','#245457']),rand(1,3))
    i=-4
    while i<672:
        w=rand(12,23)
        top=curb+rand(-2,1)
        d.rounded_rectangle((i,top,i+w-1,top+12),3,'#10182c','#071420')
        d.rounded_rectangle((i,top,i+w-2,top+8),2,r.choice(['#26344e','#303951','#24324b','#36425a']))
        d.line((i+2,top,i+w-4,top),'#516483')
        d.line((i+2,top+8,i+w-4,top+8),'#18243c')
        for _ in range(9):
            u,v=i+rand(1,w-4),top+rand(0,7)
            d.line((u,v,u+rand(0,2),v),r.choice(['#23304a','#18273a','#41516a']))
        i+=w
    for _ in range(70):
        i,j=rand(0,672),curb+rand(8,15)
        for _ in range(rand(3,15)):
            u,v=i+rand(-6,6),j-rand(2,10)
            d.line((i+rand(-3,3),j,u,v),r.choice(['#103033','#1a4540','#254d45','#37603b']))
            if rand(0,6)==0:
                d.point((u,v),r.choice(['#82ac7a','#91acb7','#bfb055']))
img.save(out/'street.png')

# Taller fixture for the walk test. Leave the shoe and grass rooted.
lamp=Image.open(out/'lantern.png').convert("RGBA")
post=Image.new("RGBA",(192,168))
post.paste(lamp.crop((0,0,192,58)),(0,0))
post.paste(lamp.crop((142,55,156,58)).resize((14,27),Image.Resampling.NEAREST),(142,55))
post.paste(lamp.crop((0,58,192,144)),(0,82))
# The body of the lantern hangs separately from the post.
post.paste((0,0,0,0),(105,82,131,91))
post.paste(lamp.crop((105,57,131,66)),(105,57))
post.save(out/'tall.png')

# Move only the halo, preserving the animated reflection at ground level.
p.W,p.H=192,144
light=Image.open(out/'worn-light.png').convert('RGB')
xx,yy=np.meshgrid(np.arange(192),np.arange(144))
def glow(cy):
    return sum(weight*np.exp(-((xx-117)/w)**2-((yy-cy)/h)**2)
               for weight,w,h in [(.56,26,22),(.65,12,11)])
p.x,p.y=xx,yy
p.rng=np.random.default_rng(149)
_,shine,pools,grit=p.paving()
glint=shine*1.55+(grit>.975)*.6+pools*grit**7
spark=np.maximum(glint,.76*np.roll(glint,1,axis=1))+.36*np.roll(glint,-1,axis=1)
fade=np.clip(np.minimum(yy,143-yy)/10,0,1)
for f in range(48):
    phase=2*np.pi*f/48
    wave=np.sin(yy*1.7+phase*2)+np.sin(yy*.7-phase*3)
    band=np.exp(-((xx-115-wave*2)/10)**2-((yy-100)/32)**2)
    strength=(glow(31)+band*(.33+spark*(1.28+.17*wave))
              +p.field(117,83,38,34)*(.18+shine*.56))*(1+.04*np.sin(phase*3))*fade
    tile=strength[...,None]*[249,111,1]+np.maximum(strength-1,0)[...,None]*[30,72,12]
    light.paste(p.image(tile),(f%8*192,f//8*144))
light.save(out/'street-light.png')

# Match the restrained density in a single camera-sized rain field.
rain=Image.new("RGBA",(384*8,216*12))
drops=[(rand(0,383),rand(0,215),r.choice([6.75,9,11.25]),rand(45,165)) for _ in range(69)]
for f in range(96):
    layer=Image.new("RGBA",(384,216))
    draw=ImageDraw.Draw(layer)
    for u,v,speed,alpha in drops:
        x,y=(u-4*f)%384,round(v+speed*f)%216
        for i in (x,x+384):
            for j in (y,y-216):
                end=j+round(speed)
                draw.line((i,j,i-3,end+2),(132,190,255,alpha//2))
                draw.line((i-2,end-1,i-3,end+2),(176,216,255,alpha))
    rain.paste(layer,(384*(f%8),216*(f//8)))
rain.save(out/'screen-rain.png')
