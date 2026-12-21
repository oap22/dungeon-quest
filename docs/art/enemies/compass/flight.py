"""Projected flapping wings, hanging abdomen and direction-specific head."""
from math import sin, cos, pi, hypot
from PIL import Image, ImageDraw
from gloamwing import draw as moth


def flight(face, late, i):
    fold = (1-sin(i*pi/4))/2 if i<16 else [.5,.75,.95,1,.9,.65,.35,.15,.05,0,0,0,.6,1,.95,.8][i-16]
    charge = -1 if i>=28 else 0 if i<18 else (1 if i<22 else 2)
    im = Image.new('RGBA',(128,128))
    pen = ImageDraw.Draw(im)
    c,s = face.c,face.s
    palette = moth.teal
    gold = moth.gold
    ink = moth.ink
    def oval(x,y,w,h,color):
        pen.ellipse((x-w,y-h,x+w,y+h),color)
    def pt(x,y):
        return round(x),round(y)
    def band(x,y,w,h,pal):
        oval(x,y,w,h,ink)
        oval(x,y-1,w-1,h-1,'#'+pal[1])
        oval(x-1,y-2,w-2,h-2,'#'+pal[3])
        pen.line((x-w+2,y-2,x-1,y-h+1),'#'+pal[5])

    wings = {}
    for side in (-1,1):
        angle,droop = fold,0
        if late and side == 1 and i<16:
            # Half-step samples preserve the delayed beat and its recovery.
            if i<8:
                angle = (1-sin((i-1)*pi/4))/2
                droop = 1
            else:
                k = int(i)
                a,d = moth.injury(fold,True,k)
                b,e = moth.injury(fold,True,8+(k+1)%8)
                angle,droop = a+(b-a)*(i-k),d+(e-d)*(i-k)
        near = -s*side
        def basis(index):
            heading = (4-index)*pi/4
            sx,cy = round(sin(heading),5),round(cos(heading),5)
            if abs(sx)<.5:
                return cy*side*(45.5-17*angle),-12-22*angle,0,.94*cy
            front = -sx*side>0
            if cy < -.5:
                u,v = (40-7*angle,26-30*angle) if front else (-43+14*angle,-13-23*angle)
            elif cy > .5:
                u,v = (-46+14*angle,8-32*angle) if front else (22-12*angle,-32-10*angle)
            else:
                u,v = (-47+16*angle,12-43*angle) if front else (-19+29*angle,-26-16*angle)
            width = (.99 if front else -.83)/hypot(u,v)
            return sx*u,v,sx*v*width,-u*width
        start = int(face.index)
        mix = face.index-start
        u,v,du,dv = [a+(b-a)*mix for a,b in zip(basis(start),basis((start+1)%8))]
        def project(x,y,z):
            span = (47.5-x)/(45.5-17*angle)
            chord = y-34
            return pt(64-3*s+u*span+du*chord,61+(v+droop)*span+dv*chord)
        part = moth.wing(angle,late and side==1,charge,droop,project)
        if near < -.5:
            part = part.point([int(v*.76) for v in range(256)]*3+list(range(256)))
        wings[near,side] = part
    for (near,side),part in sorted(wings.items()):
        if near<=.5:
            im.alpha_composite(part)

    # A vertical spine stays upright even in a rear view.
    for j in range(4,-1,-1):
        x,y = pt(64-s*(j*4+2),66+j*(4-1.6*c)+fold*2)
        band(x,y,5+(4-j)//2,5,gold if j%2 else palette)
    for (near,side),part in sorted(wings.items()):
        if near>.5:
            im.alpha_composite(part)

    # Forelegs and feelers follow the mask, not the wing plane.
    for side in (-1,1):
        for reach in [10,15]:
            x,y = pt(64+side*reach+3*s,76+reach*.35)
            pen.line([(64,64),(x,y-6),(x-side*3,y)],ink,2)
    x,y = pt(64+9*s,60+6*c)
    for side in (-1,1):
        a = pt(x+side*8+5*s,y-14)
        b = pt(x+side*14+6*s,y-16+side*s*4)
        pen.line([(x,y),a,b],ink,3)
        pen.line([(x,y-1),a,b],'#e8a24c')
        oval(*b,2,2,ink)
        oval(*b,1,1,'#ffe781')
    band(64,63,13,10,gold)
    band(x,y,10,9,palette)
    if c>=-.2:
        for side in (-1,1):
            if side*s>.8:
                continue
            ex,ey = pt(x+side*5+4*s,y+1)
            oval(ex,ey,4,4,ink)
            pen.line((ex-side*2,ey+1,ex+side*2,ey-1),'#ffbb38',3)
            pen.point((ex,ey),'#fffde0')
    else:
        pen.line((x-5,y-4,x,y-6,x+4,y-4),'#74d6ab',2)
        band(64,66,11,7,gold)
        pen.line([(56,64),(60,66),(64,63),(68,66),(72,64)],'#ffdd80')
        pen.line([(58,69),(64,67),(70,69)],'#a35123')
    if charge>=0:
        mx,my = pt(64+15*s,64+(22 if c<0 else 15)*c)
        for radius,color in [(5,ink),(4,'#cd6528'),(3,'#ffbd36'),(2,'#fff6ab')]:
            oval(mx,my,radius+charge,radius+charge,color)
    return im
