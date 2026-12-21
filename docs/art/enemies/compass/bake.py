"""Build pixel atlases in N, NE, E, SE, S, SW, W, NW order."""
from pathlib import Path
from math import sin, cos, pi
import sys
from PIL import Image, ImageDraw, ImageChops

out = Path(__file__).parent
sys.path.insert(0,str(out.parent))
import study as crab
from flight import flight

ink = crab.ink
plate = crab.shell(False,'plate')
growth = crab.shell(True,'lesion')
little = crab.shell(False).crop((51,34,67,50))
for y in range(16):
    for x in range(16):
        if x+y<5:
            little.putpixel((x,y),(0,0,0,0))


def blank():
    return Image.new('RGBA',(128,128))


class Facing:
    def __init__(self, index):
        self.index = index
        self.c = cos((4-index)*pi/4)
        self.s = sin((4-index)*pi/4)

    def at(self,x,y,lift=0):
        return round(64+x*self.c+y*self.s),round(64+(-x*self.s+y*self.c)*.94+lift)

    def place(self,part,anchor,lift=0):
        # Inverse ground projection. Elevation always points up on screen.
        c,s = self.c,self.s
        return part.transform((128,128),Image.Transform.AFFINE,(
            c,-s/.94,anchor[0]-64*c+(64+lift)*s/.94,
            s,c/.94,anchor[1]-64*s-(64+lift)*c/.94))


def limbs(face,lift,phase):
    im = blank()
    pen = ImageDraw.Draw(im)
    for side in (-1,1):
        for i,(span,front) in enumerate([(28,-15),(35,-6),(34,6),(25,17)]):
            step = (phase+4*((i+(side==1))%2))%8 if phase is not None else 0
            stride = (4,2,0,-2,-4,-2,0,2)[step] if phase is not None else 0
            rise = (0,0,0,0,0,3,5,3)[step]
            hip = face.at(side*11,front*.55,lift+2)
            knee = face.at(side*(span-6),front+stride*.5,lift*.5-rise*.5)
            toe = face.at(side*span,front+stride,13-rise)
            for w,color in [(8,ink),(6,'#6d2a26'),(3,'#b5532e')]:
                pen.line([hip,knee],color,w)
            x,y = knee
            pen.polygon([(x-4,y),(x,y-4),(x+4,y),(toe[0]+1,toe[1]-3),toe,(toe[0]-1,toe[1]-3)],ink)
            pen.polygon([(x-3,y),(x,y-3),(x+3,y),(toe[0],toe[1]-3)],'#8c3727')
            pen.line([(x-2,y),(x,y-2),(x+2,y-1)],'#ffb853',2)
            pen.line([(x,y+1),((x+toe[0])//2,(y+toe[1])//2)],'#d7692d')
    return im


def mud(face,late,i):
    moving = i<8
    pose = crab.walk[i] if moving else crab.poses[i-8]
    lift = crab.bob[i] if moving else crab.lifts[i-8]
    pose = crab.clear_face(pose)
    _,charge,dx,dy,_,_ = pose
    im = limbs(face,lift,i if moving else None)
    # Keep the upper-left glint stationary on the domed carapace.
    body = blank()
    body.alpha_composite(plate,(24,36+lift))
    if late:
        body.alpha_composite(face.place(growth,(40,26),lift-2))
    pen = ImageDraw.Draw(body)
    # The two sockets travel on one ellipse. The far eye tucks behind
    # the rim instead of changing sides when the crab turns to profile.
    for side in (-1,1):
        angle = (4-face.index)*pi/4 + side*.48
        depth = cos(angle)
        if depth < -.12:
            continue
        x = 64+round(14*sin(angle))
        y = 64+lift+round(10*depth)
        crab.eye(pen,x,y,side,round(2+2*depth),round(face.s),max(0,depth))
    hinge = face.at(-27+dx,16+dy,lift)
    elbow = face.at(-24+dx*.5,10+dy*.5,lift)
    arm = ImageDraw.Draw(im)
    for width,color in [(12,ink),(9,'#70302b'),(5,'#bd5929')]:
        arm.line([face.at(-10,5,lift),elbow,hinge],color,width,joint='curve')
    big = face.place(crab.attack(False,pose,0,claw_only=True),(48,34),lift)
    small = face.place(little,(-11,-6),lift)
    parts = [(0,body),(hinge[1]-64-lift,big),(face.at(19,14)[1]-64,small)]
    for _,part in sorted(parts,key=lambda item:item[0]):
        im.alpha_composite(part)
    if charge and late:
        glow_base = Image.new('RGBA',crab.size,'black')
        crab.pulse(glow_base,charge,(21+dx,50+dy))
        glow_base.putalpha(glow_base.convert('L').point(lambda n:255 if n else 0))
        glow = face.place(glow_base,(48,32),lift)
        glow.putalpha(ImageChops.multiply(glow.getchannel('A'),im.getchannel('A')))
        im.alpha_composite(glow)
    return im


def bake():
    proof = Image.new('RGB',(8*112,4*112),'#1a2b43')
    for name,draw,count,pose in [('mudbell',mud,29,8),('gloamwing',flight,32,25)]:
        sheet = Image.new('RGBA',(128*count,128*16))
        for row in range(16):
            face = Facing(row%8)
            for i in range(count):
                frame = draw(face,row>=8,i)
                l,t,r,b = frame.getbbox()
                assert min(l,t,128-r,128-b)>0,(name,row,i)
                sheet.paste(frame,(128*i,128*row))
                if i == pose:
                    proof.paste(frame,(112*(row%8)-8,112*(2*(name=='gloamwing')+row//8)-8),frame)
        path = out/(name+'.png')
        if name=='mudbell' and path.exists() and Image.open(path).tobytes()==sheet.tobytes():
            continue
        sheet.save(path)
    proof.save(out/'facings.png')
    # Quarter-turn subdivisions, independent of gait phase. Each texture
    # stays at or below 4096 pixels on both axes.
    for species,draw,columns in [('turn',mud,8),('hover',flight,32)]:
        for late in range(2):
            atlas = Image.new('RGBA',(128*columns,4096))
            for row in range(32):
                face = Facing(row/4)
                for k in range(columns):
                    frame = draw(face,late,k if columns==8 else k/2)
                    l,t,r,b = frame.getbbox()
                    assert min(l,t,128-r,128-b)>0,(species,row,k)
                    atlas.paste(frame,(128*k,128*row))
            atlas.save(out/f'{species}{late}.png')


if __name__ == '__main__':
    bake()
