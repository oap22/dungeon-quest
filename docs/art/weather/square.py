"""Original pixel tavern, square and wet paving for the northbound camera study."""
from pathlib import Path
from random import Random
import numpy as np
from PIL import Image,ImageDraw
import paving as p

out=Path(__file__).parent/'sample'
r=Random(121)
rand,choose=r.randint,r.choice
W,H=864,600
p.W,p.H=W,H
p.y,p.x=np.mgrid[:H,:W]
Y,X=p.y,p.x
def glow(x,y,w,h):
    return np.exp(-((X-x)/w)**2-((Y-y)/h)**2)
road,shine,_,grit=p.paving()
road/=(.68+.36*p.field(95,70,120,100)-.56*p.field(151,88,19,5))[...,None]
road*= (.54+.5*glow(430,380,330,300))[...,None]
wet=np.clip(glow(414,399,37,134)+glow(550,444,32,76)+glow(309,467,56,26)+glow(671,505,57,29)+p.patch(5)*.18-.43,0,1)
road=road*(1-wet[...,None]*.5)+wet[...,None]*[0,15,40]
road[:288]*=.64
im=p.image(road)
d=ImageDraw.Draw(im)
box,line,oval,poly=d.rectangle,d.line,d.ellipse,d.polygon
ink='#110f20'
def timber(x,y,a,b):
    box((x,y,a,b),'#45212a',ink)
    if a-x>b-y:
        line((x+1,y+1,a-1,y+1),'#9e5127')
        line((x+2,b-2,a-2,b-2),'#261421')
    else:
        line((x+1,y+1,x+1,b-1),'#aa5b2e')
        line((a-2,y+2,a-2,b-2),'#271525')
    for _ in range((a-x)*(b-y)//45):
        i,j=rand(x+1,a-1),rand(y+1,b-1)
        line((i,j,min(i+3,a-1),j),'#6f3424')

def block(x,y,w,h):
    d.rounded_rectangle((x,y,x+w,y+h+4),2,'#161629',ink)
    d.rounded_rectangle((x,y,x+w-1,y+h),2,choose(['#46465a','#373b54','#414559','#39455b']),'#232539')
    line((x+2,y+1,x+w-3,y+1),'#808094')
    line((x+2,y+h-1,x+w-3,y+h-1),'#262538')
    for _ in range(w//3):
        a,b=rand(x+2,x+w-3),rand(y+2,y+h-2)
        line((a,b,a+1,b),choose(['#24283c','#626078','#3d3e56']))

def bed(x,y,a,b):
    box((x,y,a,b),'#0b2529')
    for _ in range((a-x)*(b-y)//6):
        i,j=rand(x,a),rand(y,b)
        line((i,j,i+rand(-3,3),j-rand(2,6)),choose(['#123334','#1c4538','#12373b','#294437','#173137']))
        if rand(0,40)==0: d.point((i,j),'#c59745')

def flowers(x,y,n):
    for _ in range(n):
        a,b=x+rand(-13,13),y+rand(-6,4)
        line((a,b,a+rand(-3,3),b-6),choose(['#306124','#4b7d31','#88983f']),2)
        if rand(0,2)==0:
            col=choose(['#a62335','#ea4829','#8046ac','#9254bf'])
            oval((a-2,b-8,a+2,b-4),col)
            d.point((a-1,b-7),'#ffda79')

def tree(x,y,R):
    oval((x-R,y-R+9,x+R,y+R+19),'#061524')
    for level in range(4):
        for _ in range(40):
            a,b=rand(-R,R),rand(-R,R)
            if a*a+b*b>(R-level*6)**2:continue
            u,v=x+a,y+b-level*5
            oval((u-13,v-10,u+14,v+14),'#071b29')
            for _ in range(27):
                i,j=u+rand(-12,12),v+rand(-9,8)
                k=i+choose([-1,1])*rand(3,9)
                leaf=choose([['#0b2633','#0a3035'],['#0f343e','#143b3b'],['#184949','#1b5043'],['#265b4c','#246050']][level])
                poly([(i,j),(k,j+2),(k,j+rand(5,10)),(i,j+4)],leaf)
                if rand(0,4)==0: line((i,j,(k+i)//2,j+1),'#51805a')
                if rand(0,36)==0:d.point((i,j+1),'#c4edff')

def roof(x,y,w,rows):
    # Staggered, individually shaded barrel tiles. Eaves widen toward the viewer.
    for j in range(rows):
        v=y+j*12
        left=x-j*2
        right=x+w+j*2
        u=left
        while u<right:
            k=min(right-u,rand(14,19) if u!=left or j%2==0 else 9)
            if k<5: break
            b=v+rand(14,16)
            face=choose(['#632535','#572336','#6c2733','#512435','#79282c','#522033'])
            d.rounded_rectangle((u,v,u+k,b+3),3,ink)
            d.rounded_rectangle((u+1,v,u+k-1,b),2,face)
            line((u+2,v+1,u+2,b-2),'#95352e')
            line((u+k-2,v+1,u+k-2,b-1),'#33192b',2)
            line((u+3,b-1,u+k-3,b-1),'#a34333')
            for _ in range(4):
                i,t=rand(u+2,u+k-2),rand(v+2,b-2)
                d.point((i,t),choose(['#b55638','#3d1526','#982c2f']))
            u+=k
    for i in range(x,x+w,16):
        d.rounded_rectangle((i,y-5,i+16,y+4),2,'#57202b',ink)
        line((i+2,y-3,i+14,y-3),'#bc5536')
        line((i+1,y-2,i+1,y+2),'#d07445')

def window(x,y):
    timber(x-5,y-5,x+45,y+35)
    box((x-2,y-2,x+42,y+32),ink)
    for i in range(4):
        for j in range(3):
            a,b=x+10*i,y+10*j
            box((a,b,a+8,b+8),'#e7690c')
            box((a+1,b+2,a+7,b+7),choose(['#ffae16','#ffca25','#fff171']))
            line((a,b,a+8,b+8),'#883611')
            line((a+8,b,a,b+8),'#883611')
    timber(x-7,y+31,x+47,y+38)
    flowers(x+6,y+38,18)
    flowers(x+32,y+38,15)

def barrel(x,y):
    d.rounded_rectangle((x-12,y-12,x+12,y+14),5,'#632a1c',ink)
    for i in range(-9,10,4):
        line((x+i,y-5,x+i,y+11),'#a25924')
    for j in [-4,7]:
        box((x-12,y+j,x+12,y+j+3),'#242434',ink)
        line((x-9,y+j+1,x+3,y+j+1),'#74768a')
    oval((x-12,y-15,x+12,y-5),'#b77537',ink)
    oval((x-9,y-13,x+9,y-7),'#512926')

bed(0,0,864,285)
for x in range(0,920,65): tree(x,rand(30,75),rand(54,74))
for x in (36,146,747,843):
    tree(x,161,71)
    tree(x,216,56)
for x in (8,684):
    for i in range(10):
        block(x+i*17,276,17,12)
        if i%2:flowers(x+i*17,272,18)
# Terrace and sandstone stair faces
box((202,177,663,298),'#161528',ink)
for j in range(8):
    for x in range(205,648,23):block(x,185+j*14,23,14)
for j in range(3):
    for x in range(201,655,18):
        if 375<x<480:continue
        block(x,281+j*8,18,8)
for j in range(4):
    for x in range(383,476,24):
        block(x,274+j*10,24,9)
        line((x+2,275+j*10,x+22,275+j*10),'#ffc260')
for x in (365,480):
    for y in [278,290,302]:block(x,y,18,13)
# Timber front, recessed open doors and lanterns
box((235,114,628,267),'#412329',ink)
for j in range(13):timber(237,155+j*8,626,163+j*8)
for x in (239,260,359,386,468,495,590,613):timber(x,168,x+12,266)
for x in (240,359,495,610):block(x,255,17,11)
for x in (288,535):window(x,216)
timber(387,197,478,207)
box((399,206,465,267),ink)
box((404,208,459,266),'#a24211')
for j in range(10):
    line((406,208+j*6,457,208+j*6),'#703019')
for x in (418,442):
    box((x,218,x+5,246),'#6b2914')
    box((x-2,236,x+7,239),'#ffbf29')
box((406,251,457,265),'#ffae23')
for i in range(4):
    line((406,251+4*i,457,251+4*i),'#ffdd49')
for side in (-1,1):
    a,b=432+side*29,432+side*47
    poly([(a,206),(b,214),(b,274),(a,266)],'#6d2b18',ink)
    for j in range(3):
        line((a+side*(j*5+2),210+j*2,a+side*(j*5+2),264+j*2),'#b66322',2)
    for j in (219,252):
        line((a,j,b,j+8),ink,4)
        line((a,j-1,b,j+7),'#8c7150')
    oval((b-2,242,b+2,246),'#ffc344')
    x=432+side*61
    line((x,202,x,222),ink,3)
    poly([(x-8,220),(x,212),(x+8,220)],'#33202b',ink)
    box((x-5,220,x+5,233),'#ffaf1e',ink)
    box((x-2,221,x+2,231),'#fff79c')
    line((x-6,233,x+6,233),ink,2)
roof(234,77,397,10)
# Ridge and chimney, projecting tavern sign
for y in range(70,194,13):
    d.rounded_rectangle((421,y,443,y+15),3,'#703129',ink)
    line((424,y+2,424,y+13),'#d07735',2)
    line((423,y+1,441,y+1),'#e78a31')
for j in range(6):
    for k in range(2):block(303+k*15,55+10*j,15,10)
block(298,48,40,11)
box((303,50,333,54),ink)
timber(607,191,688,198)
for x in [648,678]:line((x,194,x,212),ink,3)
poly([(641,208),(685,208),(685,243),(663,253),(641,243)],'#54251b',ink)
line((643,210,683,210,683,242,663,250,643,242,643,210),'#bc7032',2)
d.rounded_rectangle((664,221,677,235),4,'#e4bc83')
box((658,223,673,232),'#552819')
box((651,219,669,238),'#f39821','#ffc462')
for x in [654,661,666]:line((x,222,x,235),'#ae4a12',2)
for x in (655,660,665):oval((x-4,214,x+4,222),'#ffedbf')
for x in (240,265,616):barrel(x,265)
for x in (337,513,587,208,650):
    d.rounded_rectangle((x-10,262,x+10,282),5,'#914128',ink)
    flowers(x,265,40)
# Well and road verges
for x,y in [(2,380),(77,403),(856,369),(819,438),(80,550),(777,562)]:
    tree(x,y,rand(48,72))
for x,y in [(175,310),(708,307),(159,488),(781,482)]:
    flowers(x,y,32)
for j in range(3):
    y=397-j*10
    oval((616,y-29,727,y+29),'#313044',ink)
    for k in range(18):
        a=k*np.pi/9
        block(round(664+49*np.cos(a)),round(y+24*np.sin(a))-5,15,10)
oval((632,358,712,395),'#080e20',ink)
oval((642,368,702,391),'#102741')
for x in [635,700]:timber(x,310,x+9,387)
timber(640,338,701,344)
line((670,341,670,378),'#aa6e30',2)
barrel(670,377)
roof(620,291,102,4)
for x,y in [(603,423),(711,420),(729,402),(742,387)]:flowers(x,y,16)
im.alpha_composite(Image.open(out/'tall.png'),(398,268))

# Quantized firelight and broken highlights following the paving.
arr=np.asarray(im,dtype=float)[:,:,:3]
gold=glow(432,249,46,44)*.63+glow(432,290,38,26)*.7
for x in (371,493): gold+=glow(x,226,20,22)*.85
for x in (307,554): gold+=glow(x,231,46,28)*.4
gold+=glow(515,323,25,22)*1.1+glow(515,367,41,50)*.27
gold+=glow(430,340,49,62)*.24
gold=np.round(gold*38)/38
arr+=gold[...,None]*[202,94,8]
arr+=np.maximum(0,gold-.85)[...,None]*[12,35,36]
p.image(arr).save(out/'square.png')
# Native 16-frame light atlas, cropped to wet stone beneath the steps.
light=Image.new('RGB',(4*224,4*252))
spark=shine*2+grit**10
for f in range(16):
    phase=f*np.pi/8
    wave=np.sin(Y*.8+phase)+np.sin(Y*1.7-phase*2)
    value=np.exp(-((X-432-wave*2)/16)**2-((Y-322)/74)**2)*(Y>=312)
    value+=np.exp(-((X-514-wave*2)/10)**2-((Y-403)/44)**2)*(Y>=352)
    value*=.12+spark*(.98+.25*wave)
    value+=np.roll(value,1,axis=1)*.53
    a=value[312:564,332:556,None]
    tile=p.image(a*[255,126,4]+np.maximum(0,a-1)*[0,55,38])
    light.paste(tile,(224*(f%4),252*(f//4)))
light.save(out/'spill.png')
