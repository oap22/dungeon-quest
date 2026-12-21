"""Gloamwing. Original south-facing pixel animation, Python + Pillow."""
from pathlib import Path
from math import sin, pi
from PIL import Image, ImageDraw

out = Path(__file__).parent
ink = '#091025'
teal = '102338 163d4b 166062 288c80 5cc7a3 a6efbd e5ffe0'.split()
gold = '412236 854031 c36a2b f7a835 ffda70 fff7b1 fffff3'.split()
violet = '20112f 441840 782761 b13a8c ee66c8 ffa6ea fff2ff'.split()


def wing(fold, infected, power, droop=0, project=None):
    """Draw one wing pair around a stationary thorax joint."""
    im = Image.new('RGBA',(128,128) if project else (48,72))
    pen = ImageDraw.Draw(im)
    def point(x,y):
        span = (47-x)/44
        if project:
            return project(x+span*fold*17,y,span*(droop-fold*4))
        return round(x+span*fold*17),round(y+span*(droop-fold*4))
    def poly(palette,index,*points):
        pen.polygon([point(*xy) for xy in points],ink if index<0 else '#'+palette[index])
    def line(palette,index,*points):
        pen.line([point(*xy) for xy in points],ink if index<0 else '#'+palette[index])
    # Trailing swallowtail with a brass crescent.
    poly(teal,-1,(45,30),(44,45),(38,52),(33,51),(25,60),(18,62),(23,54),(23,49),(15,45),(14,33))
    poly(teal,2,(43,34),(41,46),(36,50),(33,48),(24,59),(21,60),(26,50),(17,43),(16,35))
    poly(teal,3,(41,36),(32,47),(24,47),(18,42),(19,36))
    poly(gold,3,(20,42),(26,45),(35,43),(30,47),(25,46))
    line(teal,5,(31,49),(26,55),(24,57))
    poly(teal,1,(40,38),(34,48),(33,43))
    # Forewing with stepped outer edge and broad directional ribs.
    poly(teal,-1,(47,31),(32,21),(14,13),(4,12),(2,16),(5,28),(9,30),(9,35),(14,37),(16,41),(24,43),(31,41),(39,43),(47,38))
    poly(teal,1,(45,32),(31,22),(14,14),(5,13),(3,16),(6,26),(11,30),(11,34),(16,36),(17,40),(24,41),(31,39),(39,41),(45,37))
    poly(teal,3,(44,32),(29,22),(12,15),(5,15),(9,24),(16,32),(23,37),(32,36),(39,39))
    poly(teal,4,(42,31),(23,21),(7,15),(11,21),(26,27))
    poly(teal,5,(6,14),(13,15),(25,21),(11,17))
    poly(teal,2,(43,33),(27,29),(16,23),(22,31),(31,34),(23,33),(31,36),(40,36))
    line(teal,1,(41,32),(26,27),(18,21),(10,19))
    line(teal,5,(38,32),(30,30),(26,29))
    line(teal,4,(10,27),(14,33),(20,37),(25,38))
    line(gold,3,(5,19),(8,26),(10,27))
    line(gold,4,(12,32),(14,34))
    line(gold,2,(18,38),(23,40),(29,38))
    # Eye marking
    poly(teal,0,(11,23),(15,20),(22,22),(27,29),(24,34),(16,33),(12,29))
    poly(gold,3,(12,24),(16,21),(21,23),(25,29),(23,32),(17,32),(13,28))
    poly(gold,5,(13,24),(17,22),(21,24),(16,25),(15,28))
    poly(teal,0,(16,25),(19,24),(23,28),(21,31),(17,30))
    line(teal,5,(18,25),(19,26))
    if infected:
        poly(violet,-1,(8,21),(3,6),(12,13),(17,13),(19,6),(24,18),(30,21),(23,27),(17,24))
        poly(violet,2,(9,20),(5,9),(12,15),(18,14),(19,9),(23,19),(28,21),(22,25))
        poly(violet,4,(6,11),(13,16),(17,16),(11,18))
        poly(violet,3,(17,16),(19,10),(20,18),(25,21),(19,20))
        line(violet,5,(7,12),(12,16))
        for path in [[(12,17),(19,22),(21,28),(29,29),(32,33),(41,35)],
                     [(20,25),(15,30),(17,35),(15,37)],
                     [(23,28),(29,25),(31,23)],[(29,29),(27,34),(30,38)]]:
            line(violet,0,*[(x,y+1) for x,y in path])
            line(violet,3+power,*path)
    return im


def injury(fold, late, index):
    right, droop = fold, 0
    if late and index < 8:
        # One 40 ms pose behind the healthy wing.
        right = (1-sin((index-1)*pi/4))/2
        droop = 1
    elif late and index < 16:
        # The next opening stalls. Keep the root fixed as the tip sags.
        right = [.85,.72,.67,.56,.22,.08,.43,.85][index-8]
        droop = [1,3,6,8,9,6,3,1][index-8]
    return right, droop


def sprite(fold, charge, late, index, body_only=False):
    im = Image.new('RGBA',(96,72))
    if not body_only:
        right, droop = injury(fold, late, index)
        im.alpha_composite(wing(fold,False,0))
        damaged = wing(right,late,charge,droop)
        im.alpha_composite(damaged.transpose(Image.Transpose.FLIP_LEFT_RIGHT),(48,0))
    pen = ImageDraw.Draw(im)
    def poly(palette,index,*points):
        pen.polygon(points,ink if index<0 else '#'+palette[index])
    # Tapered striped abdomen, tuft and ochre collar.
    poly(teal,-1,(41,30),(43,20),(47,14),(52,20),(55,32),(53,43),(42,43))
    poly(teal,2,(43,30),(44,21),(47,16),(51,21),(53,32))
    for y,w in [(20,2),(24,3),(28,4)]:
        poly(gold,3,(47-w,y),(47,y-2),(48+w,y),(47,y),(46-w,y+2))
    for side in (-1,1):
        for offset in (0,4):
            pen.line([(48,39),(48+side*(9+offset),41),(48+side*(12+offset),47+offset)],ink,2)
        pen.line([(48,43),(48+side*10,50),(48+side*17,51),(48+side*21,47)],ink,2)
        pen.line([(48+side*11,50),(48+side*17,50),(48+side*20,47)],'#eea436')
        pen.ellipse((47+side*21,45,49+side*21,47),'#ffe48e')
    poly(gold,-1,(35,31),(41,31),(44,27),(48,30),(52,27),(55,31),(60,30),(57,38),(60,40),(53,44),(42,44),(35,39),(39,38))
    poly(gold,2,(37,32),(42,33),(44,29),(48,32),(52,29),(55,33),(58,32),(55,37),(57,40),(41,41))
    poly(gold,4,(38,33),(43,34),(44,30),(47,34),(51,31),(48,37),(42,37))
    poly(gold,5,(40,34),(44,34),(44,32),(46,34),(44,36))
    poly(teal,-1,(38,39),(42,36),(53,36),(58,39),(56,47),(48,51),(40,47))
    poly(teal,1,(40,39),(44,37),(52,37),(56,40),(54,45),(48,49),(41,45))
    for side in (-1,1):
        poly(gold,5,(48+side*3,42),(48+side*8,39),(48+side*6,43),(48+side*4,43))
    # Seed held beneath the mask
    if charge < 0:
        return im
    radius = 3+charge
    for r,c in [(radius+1,ink),(radius,'#cd6528'),(radius-1,'#ffbd36'),(radius-2,'#fff6ab')]:
        pen.ellipse((48-r,48-r,48+r,48+r),c)
    pen.point((47,47),'white')
    return im


def export():
    # 16 hover beats, brace, hold, release and settle.
    sheet = Image.new('RGBA',(96*8,72*8))
    for i in range(32):
        fold = (1-sin(i*pi/4))/2 if i<16 else [0.5,.75,.95,1,.9,.65,.35,.15,.05,0,0,0,.6,1,.95,.8][i-16]
        charge = -1 if i>=28 else 0 if i<18 else (1 if i<22 else 2)
        for late in (0,1):
            frame = sprite(fold,charge,late,i)
            l,t,r,b = frame.getbbox()
            assert min(l,t,96-r,72-b)>0
            sheet.paste(frame,(96*(i%8),72*(i//8+4*late)))
    sheet.save(out/'wings.png')
    bolt = Image.new('RGBA',(20,28))
    p = ImageDraw.Draw(bolt)
    for w,y,c in [(8,25,'#a34820'),(6,24,'#ff9820'),(4,22,'#ffdb52'),(2,20,'#fffee0')]:
        p.polygon([(10-w,16),(10-w//2,10),(10,y-18),(10+w//2,10),(10+w,16),(10,y)],c)
    p.line((10,2,10,18),'#fffed3')
    bolt.save(out/'seed.png')


if __name__ == '__main__':
    export()
