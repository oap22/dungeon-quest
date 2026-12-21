"""Rasterize the editable arrival study and overhead blockout with Pillow."""

import json
from collections import deque
from math import cos, pi, sin
from pathlib import Path
from random import Random

from PIL import Image, ImageChops, ImageDraw, ImageEnhance, ImageFilter, ImageFont

ROOT = Path(__file__).resolve().parent
LAYOUT = json.loads((ROOT / "layout.json").read_text())
WIDTH, HEIGHT = LAYOUT["viewport"]
SIZE = (WIDTH, HEIGHT)
OUT = ROOT / "godot" / "art"
SWATCHES = {
    "wine": ((82, 40, 42), (117, 57, 49), (53, 34, 43)),
    "teal": ((32, 56, 66), (49, 78, 81), (26, 44, 57)),
    "ash": ((42, 48, 61), (62, 71, 88), (32, 37, 54)),
}
OBJECTS = {
    # Source rectangle size, foot pivot, width and depth of ground footprint.
    "well": ((104, 108), (52, 99), (65, 37)),
    "lamp": ((53, 87), (33, 80), (12, 12)),
    "bench": ((83, 41), (42, 33), (58, 16)),
    "barrels": ((62, 47), (30, 40), (43, 19)),
    "stall_russet": ((112, 101), (55, 94), (86, 38)),
    "stall_blue": ((112, 101), (55, 94), (86, 38)),
    "planter": ((67, 44), (33, 36), (52, 23)),
    "gatepost": ((77, 124), (35, 114), (54, 47)),
}


def layer(size=SIZE):
    return Image.new("RGBA", size)


def tint(color, offset):
    return tuple(max(0, min(255, channel + offset)) for channel in color)


def stroke(draw, points, width, color):
    draw.line(points, fill=color, width=width, joint="curve")
    radius = width // 2
    for x, y in points:
        draw.ellipse((x - radius, y - radius, x + radius, y + radius), fill=color)


def draw_zone(mask, project, scale):
    draw = ImageDraw.Draw(mask)
    for plaza in LAYOUT["plazas"].values():
        draw.polygon([project(*point) for point in plaza], fill=2)
    for street in LAYOUT["streets"].values():
        points = [project(*point) for point in street["points"]]
        street_mask = Image.new("L", mask.size)
        stroke(ImageDraw.Draw(street_mask), points, round(street["width"] * scale), 3)
        mask.paste(3, mask=ImageChops.multiply(street_mask.point(lambda p: 255 if p else 0),
                                            mask.point(lambda p: 0 if p else 255)))
    stroke(draw, [project(*point) for point in LAYOUT["canal"]],
           round(LAYOUT["canal_width"] * scale), 4)
    x1, y1, x2, y2 = LAYOUT["bridge"]
    draw.rectangle((*project(x1, y1), *project(x2, y2)), fill=3)


def paving():
    zones = Image.new("L", SIZE)
    draw_zone(zones, lambda x, y: (x, y), 1)
    ground = Image.new("RGBA", SIZE, (12, 23, 31))
    draw = ImageDraw.Draw(ground)
    rng = Random(83)
    row = 0
    y = -18
    near_road = zones.filter(ImageFilter.MaxFilter(15))
    damp = [(97,328,56),(313,370,53),(510,391,72),(795,382,86),(640,235,55),
            (445,473,52),(840,324,67),(232,330,43)]
    while y < HEIGHT:
        height = rng.randint(9, 14)
        x = -24 + (row % 2) * 9
        while x < WIDTH:
            width = rng.randint(15, 27)
            cx, cy = max(0, min(WIDTH - 1, x + width // 2)), max(0, y + height // 2)
            cy = min(HEIGHT - 1, cy)
            zone = zones.getpixel((cx, cy))
            stone = (43, 57, 75) if zone == 3 else (48, 61, 80)
            if not zone:
                stone = (29, 46, 52)
                if near_road.getpixel((cx, cy)):
                    stone = (64, 76, 78)
            patches = sum(max(0, 1 - ((cx-dx)**2 + ((cy-dy)*1.6)**2) / radius**2)
                          for dx,dy,radius in damp)
            color = tint(stone, rng.randint(-10,9) + round(sin(cx/74 + cy/114)*5 - 16*patches))
            if patches > .33:
                color = (color[0]-3, color[1], color[2]+7)
            right, bottom = x + width - 2, y + height - 2
            draw.polygon([(x + 3, y), (right - 3, y), (right, y + 3),
                          (right, bottom - 2), (right - 2, bottom),
                          (x + 2, bottom), (x, bottom - 3), (x, y + 2)], fill=color)
            draw.line((x + 3, y, right - 4, y), fill=tint(color, rng.randint(8, 19)))
            draw.line((x + 4, bottom, right - 3, bottom), fill=tint(color, -12))
            if rng.random() < 0.77:
                mark = rng.randint(x + 3, right - 4)
                draw.line((mark, bottom - 2, mark + rng.randint(1, 4), bottom - 2),
                          fill=tint(color, rng.choice([-7, 7, 13])))
            if rng.random() < .3:
                bevel = rng.randint(x+2,right-4)
                draw.line((bevel,y+1,bevel+2,y+1), fill=tint(color,21))
            if rng.random() < .12:
                fissure = rng.randint(x+4,right-4)
                draw.line((fissure,y+1,fissure-1,y+3,fissure+1,y+5), fill=tint(color,-14))
            for _ in range(rng.randint(4, 8)):
                dx = rng.randint(x + 2, right - 2)
                dy = rng.randint(y + 2, bottom - 2)
                draw.point((dx, dy), fill=tint(color, rng.randint(-11, 18)))
            x += width
        y += height
        row += 1
    # A shallow stone gutter follows the square curb, with breaks at crossings.
    source = LAYOUT["plazas"]["Arrival Square"]
    breaks = {1, 2, 3, 5, 6, 7, 9, 13, 14}
    for i, first in enumerate(source):
        second = source[(i + 1) % len(source)]
        if i in breaks:
            continue
        draw.line((first, second), fill=(26, 31, 44), width=6)
        shifted = [(px, py + 2) for px, py in (first, second)]
        draw.line(shifted, fill=(95, 105, 112), width=2)
    # Dark sheet water between the raised cobbles.
    pools = layer()
    pd = ImageDraw.Draw(pools)
    patches = [(293,327,39,13),(540,388,48,13),(761,368,49,12),(95,367,28,10),
               (450,477,40,14),(654,212,29,9),(869,389,20,7),(349,398,25,8)]
    for x, y, rx, ry in patches:
        polygon = [(x + round(cos(a * pi / 8) * rng.uniform(.76, 1) * rx),
                    y + round(sin(a * pi / 8) * rng.uniform(.72, 1) * ry))
                   for a in range(16)]
        pd.polygon(polygon, fill=(12, 28, 50, 114))
        for _ in range(13):
            px, py = x + rng.randint(-rx // 2, rx // 2), y + rng.randint(-ry + 3, ry - 3)
            pd.line((px, py, px + rng.randint(2, 7), py), fill=(81, 126, 167, rng.randint(30, 95)))
    for _ in range(142):
        x,y = rng.randrange(WIDTH),rng.randrange(HEIGHT)
        if not zones.getpixel((x,y)):
            pd.point((x,y),fill=rng.choice([(56,81,68,183),(72,89,72,160),(103,106,79,119)]))
            pd.line((x+1,y-3,x+1,y),fill=(39,67,57,165))
    ground.alpha_composite(pools)
    return ground, zones


def stone_blocks(draw, bounds, rng):
    x1, y1, x2, y2 = bounds
    draw.rectangle(bounds, fill=(25, 31, 42))
    for n, y in enumerate(range(y1, y2, 9)):
        for x in range(x1 - (n % 2) * 7, x2, 16):
            left, right = max(x, x1), min(x + 14, x2)
            color = tint((55, 64, 76), rng.randint(-7, 8))
            draw.rectangle((left, y, right, min(y + 7, y2)), fill=color)
            draw.line((left, y, right, y), fill=tint(color, 14))


def lantern(draw, x, y):
    draw.line((x, y - 6, x, y), fill=(31, 24, 24), width=2)
    draw.polygon([(x - 6,y + 2),(x,y - 1),(x + 6,y + 2),(x + 5,y + 11),
                  (x + 2,y + 14),(x - 3,y + 14),(x - 5,y + 11)], fill=(59, 36, 25))
    draw.rectangle((x - 4,y + 4,x + 4,y + 10), fill=(228, 107, 30))
    draw.rectangle((x - 2,y + 4,x + 2,y + 11), fill=(255, 198, 77))
    draw.line((x - 2,y + 4,x + 2,y + 4), fill=(255, 238, 148), width=2)
    draw.point((x,y + 3), fill=(255, 248, 182))


def window(draw, x, y, lit):
    draw.rectangle((x - 12, y - 1, x + 12, y + 21), fill=(25, 23, 28))
    draw.polygon([(x - 10,y + 19),(x - 10,y + 4),(x - 5,y),(x + 5,y),
                  (x + 10,y + 4),(x + 10,y + 19)], fill=(192, 101, 43) if lit else (41, 63, 75))
    if lit:
        draw.rectangle((x - 7,y + 5,x + 7,y + 16), fill=(255, 171, 60))
        draw.rectangle((x - 4,y + 7,x + 2,y + 13), fill=(255, 214, 101))
    draw.line((x, y + 1, x, y + 19), fill=(55, 31, 29), width=2)
    draw.line((x - 10, y + 8, x + 10, y + 8), fill=(55, 31, 29))
    draw.rectangle((x - 13,y + 19,x + 13,y + 22), fill=(101, 75, 61) if lit else (53, 62, 69))


def buildings():
    shadows, structures = layer(), layer()
    sd, draw = ImageDraw.Draw(shadows), ImageDraw.Draw(structures)
    rng = Random(31)
    for spec in sorted(LAYOUT["footprints"], key=lambda spec: spec["bounds"][3]):
        x1, y1, x2, y2 = spec["bounds"]
        if "roof" not in spec:
            continue
        main, edge, underside = SWATCHES[spec["roof"]]
        hero = spec.get("hero", False)
        front = y2 - spec["facing_height"]
        ridge = round(.57 * y1 + .43 * front)
        sd.polygon([(x1 - 5, y1), (x2 + 26, y1 + 17), (x2 + 35, y2 + 32),
                    (x1 + 21, y2 + 25), (x1 - 6, y2 + 8)], fill=(6, 15, 28, 143))
        stone_blocks(draw, (x1, front, x2, y2), rng)
        draw.rectangle((x1 + 6,front + 6,x2 - 5,y2 - 10),
                       fill=(71, 50, 46) if hero else (44, 45, 52))
        for x in range(x1 + 11, x2 - 6, 36):
            draw.rectangle((x, front + 5, x + 4, y2 - 8), fill=(37, 31, 37))
            draw.line((x + 1, front + 6, x + 1, y2 - 9), fill=(98, 65, 49) if hero else (63, 61, 60))
        center = (x1 + x2) // 2
        if hero:
            door_x = 435
            draw.rectangle((door_x - 32,front + 2,door_x + 32,y2), fill=(37, 26, 28))
            draw.polygon([(door_x - 25,y2),(door_x - 25,front + 15),
                          (door_x - 17,front + 6),(door_x + 17,front + 6),
                          (door_x + 25,front + 15),(door_x + 25,y2)], fill=(160, 72, 26))
            draw.rectangle((door_x - 19, front + 14, door_x + 19, y2), fill=(230, 131, 46))
            for y in range(front + 17, y2, 6):
                draw.line((door_x - 18, y, door_x + 18, y), fill=(182, 86, 27))
            draw.rectangle((door_x - 20, y2 - 4, door_x + 20, y2), fill=(255, 194, 77))
            for dx in (-98, 99):
                window(draw, door_x + dx, front + 13, True)
            for dx in (-38, 38):
                lantern(draw, door_x + dx, front + 18)
            # Hanging ale sign, placed beside the entrance rather than over it.
            x = x2 + 3
            draw.line((x - 16, front + 2, x + 22, front + 2), fill=(117, 82, 53), width=4)
            draw.line((x + 4,front + 3,x + 4,front + 10), fill=(94, 71, 56), width=2)
            draw.line((x + 19,front + 3,x + 19,front + 10), fill=(94, 71, 56), width=2)
            draw.polygon([(x - 1,front + 9),(x + 24,front + 9),(x + 24,front + 31),
                          (x + 11,front + 37),(x - 1,front + 31)],
                         fill=(56, 41, 36), outline=(185, 113, 56), width=2)
            draw.rectangle((x + 6,front + 16,x + 15,front + 27), fill=(214, 135, 62))
            draw.rectangle((x + 7,front + 14,x + 14,front + 16), fill=(242, 207, 141))
            draw.rectangle((x + 16,front + 18,x + 19,front + 24), outline=(221, 145, 74))
        else:
            draw.rectangle((center - 11,front + 9,center + 12,y2 - 2), fill=(23, 29, 38))
            draw.line((center - 12,front + 8,center + 12,front + 8), fill=(79, 75, 71), width=2)
            window(draw, x1 + 29, front + 8, False)
            window(draw, x2 - 29, front + 8, False)
        # Two roof pitches, overhanging eaves and staggered tile courses.
        draw.polygon([(x1 + 9,y1 - 20),(x2 - 10,y1 - 20),(x2 + 9,ridge),
                      (x2 + 10,front + 5),(x1 - 11,front + 5),(x1 - 7,ridge)],
                     fill=underside, outline=(23, 25, 34), width=3)
        for a, b, pitch in [(y1 - 18, ridge, -12), (ridge, front + 1, 7)]:
            for row, py in enumerate(range(a, b, 9)):
                inset = round(14 * (1 - min(1, (py - a) / max(1, b - a)))) if pitch < 0 else 2
                draw.line((x1 - 7 + inset, py + 5, x2 + 7 - inset, py + 5), fill=underside, width=3)
                for px in range(x1 - 6 + inset + (row % 2) * 5, x2 + 4 - inset, 11):
                    right = min(x2 + 6 - inset, px + 9)
                    tile = tint(main, pitch + rng.randint(-7, 14))
                    draw.polygon([(px,py),(right - 1,py),(right,py + 4),(right - 2,py + 6),
                                  (px + 1,py + 6)], fill=tile)
                    draw.line((px + 2,py + 5,right - 1,py + 5), fill=tint(edge, rng.randint(-11, 4)))
        draw.line((x1 - 6,ridge,x2 + 6,ridge), fill=edge, width=3)
        for px in range(x1 - 6, x2 + 7, 12):
            draw.line((px,ridge - 2,px,ridge + 2), fill=underside)
        draw.line((x1 - 9,front + 4,x2 + 9,front + 4), fill=underside, width=3)
        if hero:
            stone_blocks(draw, (x1 + 57,y1 - 28,x1 + 82,y1 + 27), rng)
            draw.rectangle((x1 + 55,y1 - 31,x1 + 84,y1 - 17), fill=(112, 101, 95))
            draw.rectangle((x1 + 60,y1 - 27,x1 + 79,y1 - 20), fill=(28, 29, 35))
    return shadows, structures


def terrace(ground):
    draw, rng = ImageDraw.Draw(ground), Random(352)
    stone_blocks(draw, (250,226,392,267), rng)
    stone_blocks(draw, (479,226,587,267), rng)
    for left, right in ((249,392),(479,588)):
        draw.line((left,226,right,226), fill=(115, 117, 119), width=3)
        draw.line((left,268,right,268), fill=(17, 24, 33), width=3)
        for x in range(left + 8, right - 3, 18):
            draw.line((x,226,x,235), fill=(42, 50, 62), width=2)
    x1, y1, x2, y2 = LAYOUT["tavern_stair"]
    draw.rectangle((x1, y1, x2, y2), fill=(30, 36, 45))
    for row, y in enumerate(range(y1, y2, 8)):
        y_end = min(y + 7, y2)
        for x in range(x1 - (row % 2) * 9, x2, 17):
            draw.rectangle((max(x1, x),y,min(x + 15,x2),y_end),
                           fill=tint((76, 75, 78), rng.randint(-7, 8)))
        draw.line((x1,y,x2,y), fill=(120, 113, 105))
        draw.line((x1,y_end,x2,y_end), fill=(43, 43, 50))
    for x1, x2 in ((368,392),(479,503)):
        stone_blocks(draw, (x1,240,x2,285), rng)
        draw.rectangle((x1 - 2,235,x2 + 2,244), fill=(101, 109, 112))
        draw.line((x1,235,x2,235), fill=(139, 140, 134))
    for x1, x2 in ((-50,372),(585,1010)):
        stone_blocks(draw, (x1,522,x2,555), rng)
        draw.rectangle((x1,517,x2,524), fill=(67, 83, 90))
        for x in range(x1, x2, 19):
            draw.line((x,518,min(x + 12,x2),518), fill=(99, 111, 113))


def barrel(draw, x, y, width=15, height=19):
    draw.ellipse((x - width // 2 - 2,y - 2,x + width // 2 + 3,y + 3), fill=(15, 22, 29, 155))
    draw.rounded_rectangle((x - width // 2,y - height,x + width // 2,y), 4,
                           fill=(102, 66, 48), outline=(40, 32, 33))
    for dx in range(-width // 2 + 3, width // 2, 4):
        draw.line((x + dx,y - height + 5,x + dx,y - 2), fill=(146, 95, 60))
    for dy in (-5,-height + 7):
        draw.line((x - width // 2,y + dy,x + width // 2,y + dy), fill=(50, 55, 58), width=2)
    draw.ellipse((x - width // 2,y - height,x + width // 2,y - height + 7),
                 fill=(65, 45, 39), outline=(164, 109, 62))


def furnished(kind):
    size, (x,y), (width,depth) = OBJECTS[kind]
    sprite = layer(size)
    draw = ImageDraw.Draw(sprite)
    rng = Random(kind)
    draw.ellipse((x - width // 2,y - depth // 2,x + width // 2 + 5,y + 4), fill=(9, 17, 26, 163))
    if kind == "well":
        draw.ellipse((11,49,93,96), fill=(31, 36, 47))
        draw.ellipse((13,48,90,89), fill=(68, 79, 90), outline=(29, 35, 47), width=2)
        draw.ellipse((22,49,82,73), fill=(131, 135, 127), outline=(92, 100, 107), width=4)
        draw.ellipse((28,51,76,68), fill=(10, 22, 34))
        draw.arc((34,55,70,66), 28, 156, fill=(37, 69, 91), width=2)
        for a in range(10, 180, 24):
            u, v = cos(a * pi / 180), sin(a * pi / 180)
            draw.line((round(52 + 34 * u),round(60 + 14 * v),
                       round(52 + 40 * u),round(69 + 14 * v)), fill=(35, 43, 54), width=2)
        for px in (25,77):
            draw.rectangle((px - 4,27,px + 4,65), fill=(56, 40, 36))
            draw.line((px - 2,27,px - 2,64), fill=(128, 90, 55), width=2)
        draw.polygon([(14,29),(30,10),(78,10),(91,30),(83,37),(18,37)], fill=(54, 37, 43))
        for row in range(3):
            for px in range(21 + (2-row)*4,82 - (2-row)*3,8):
                color = tint((119, 65, 54), rng.randint(-13, 14))
                draw.polygon([(px,13+row*7),(px+6,13+row*7),(px+7,18+row*7),
                              (px+1,18+row*7)], fill=color)
                draw.line((px+2,18+row*7,px+6,18+row*7), fill=tint(color, 19))
        draw.line((30,10,78,10), fill=(153, 84, 62), width=2)
        draw.line((52,38,52,57), fill=(165, 133, 76), width=2)
        barrel(draw, 52,63,12,11)
    elif kind == "lamp":
        draw.polygon([(28,80),(28,23),(39,19),(39,81)], fill=(61, 46, 43))
        draw.line((29,77,29,24), fill=(154, 106, 65), width=3)
        draw.line((37,77,37,25), fill=(32, 29, 31), width=2)
        draw.line((10,21,39,13), fill=(78, 55, 42), width=6)
        draw.line((11,19,38,12), fill=(180, 128, 66), width=2)
        draw.line((14,22,31,39), fill=(88, 66, 48), width=3)
        draw.line((12,22,12,31), fill=(47, 34, 35), width=2)
        lantern(draw, 12,34)
    elif kind == "bench":
        for px in (14,65):
            draw.polygon([(px,23),(px+6,22),(px+6,33),(px,34)], fill=(58, 43, 41))
        for py in (7,13,22,27):
            draw.polygon([(12,py),(69,py - 1),(72,py + 2),(15,py + 4)], fill=(103, 70, 52))
            draw.line((14,py,67,py - 1), fill=(167, 114, 69))
        for px in (16,66):
            draw.point((px,13), fill=(171, 154, 113))
            draw.point((px + 1,26), fill=(171, 154, 113))
    elif kind == "barrels":
        barrel(draw,18,32,19,24)
        barrel(draw,38,37,22,28)
    elif kind == "planter":
        draw.polygon([(7,23),(57,23),(54,36),(12,38)], fill=(84, 51, 45))
        draw.ellipse((6,18,58,29), fill=(111, 69, 52))
        for _ in range(119):
            px, py = rng.randrange(11,55), rng.randrange(10,26)
            color = rng.choice([(43,83,69),(72,114,84),(105,133,81),(43,63,54)])
            draw.line((px,py,px + rng.choice([-2,0,1]),py - rng.randint(1,5)), fill=color)
            if rng.random() < .11:
                draw.point((px,py-3), fill=rng.choice([(175,104,125),(216,154,132),(204,183,140)]))
    elif kind == "gatepost":
        stone_blocks(draw, (8,52,62,114), rng)
        draw.polygon([(11,53),(20,43),(60,43),(65,53),(54,62),(8,62)], fill=(89, 104, 117))
        draw.line((9,58,55,58,63,51), fill=(141, 151, 153), width=2)
        for dx, dy in ((0,0),(17,-6),(31,0)):
            draw.rectangle((9+dx,37+dy,21+dx,54), fill=(65, 81, 94), outline=(33, 50, 62))
            draw.line((9+dx,37+dy,21+dx,37+dy), fill=(139, 151, 151), width=2)
        draw.line((30,68,42,68), fill=(105, 72, 53), width=3)
        lantern(draw, 36,75)
    else:
        base = (132, 65, 55) if kind == "stall_russet" else (53, 101, 104)
        for px in (14,95):
            draw.line((px,28,px,88), fill=(54, 41, 40), width=5)
            draw.line((px - 1,27,px - 1,87), fill=(143, 97, 60), width=2)
        draw.polygon([(16,67),(93,67),(93,87),(18,88)], fill=(73, 49, 39))
        draw.polygon([(15,68),(22,57),(87,57),(95,68)], fill=(136, 92, 61))
        for i in range(38):
            px, py = rng.randint(23,85), rng.randint(57,64)
            color = rng.choice([(175,121,60),(181,148,77),(104,121,69),(138,69,48)])
            draw.ellipse((px,py,px+3,py+2), fill=color)
        draw.polygon([(22,16),(87,16),(102,51),(9,51)], fill=base, outline=(37, 42, 46))
        for i in range(8):
            left, right = 10 + i * 11, 20 + i * 11
            shade = tint(base, 15 if i % 2 else -8)
            draw.polygon([(22+i*8,17),(29+i*8,17),(right,50),(left,50)],
                         fill=shade)
            draw.polygon([(left,51),(right,51),(right-2,56),(left+2,57)], fill=tint(shade,-19))
            draw.line((left+1,49,right,49), fill=tint(shade,22))
        draw.line((23,16,86,16), fill=tint(base,26), width=2)
    return sprite


def light_field(terrain, zones):
    light = layer()
    pixels = light.load()
    ground = terrain.load()
    rng = Random(45)
    sources = [(435,223,73,188,0.98),(486,276,36,116,0.49),(738,305,30,82,0.40),
               (150,308,27,65,0.33),(655,161,24,68,0.38)]
    for x, y, reach_x, reach_y, strength in sources:
        for px in range(max(0,x - reach_x), min(WIDTH,x + reach_x)):
            for py in range(y, min(y + reach_y, HEIGHT)):
                u, v = (px - x) / reach_x, (py - y) / reach_y
                influence = max(0, 1 - u*u - v*v) ** 2 * strength
                reflectivity = max(.11, min(.95, (ground[px,py][0] - 20) / 44))
                if zones.getpixel((px,py)) == 0 and py > 286:
                    reflectivity *= .7
                ripple = 1.17 if py % 3 == 0 else .70
                alpha = round(200 * influence * reflectivity * ripple)
                if rng.random() < .045:
                    alpha += round(110 * influence)
                if alpha > pixels[px,py][3]:
                    pixels[px,py] = (255, round(109 + 62 * influence), 30, min(224,alpha))
    # Broken specular bands on individual stair edges and wet setts.
    draw = ImageDraw.Draw(light)
    for origin_x,start_y,length,spread in ((435,223,151,24),(486,276,87,16),(738,303,61,15)):
        for py in range(start_y, start_y+length):
            falloff = 1 - (py-start_y)/length
            if rng.random() > .66 * falloff:
                continue
            center = origin_x + round(6 * sin(py/17))
            for _ in range(rng.randint(1,3)):
                px = center + rng.randint(-spread,spread)
                red,_,_,alpha = pixels[px,py]
                orange = 123 + round(72 * falloff)
                if alpha > 12 or red == 255:
                    spark = round(96 * falloff)+48
                    width = rng.randint(1,5)
                    draw.line((px,py,px+width,py),fill=(255,orange,63,spark))
                    if falloff > .72:
                        draw.point((px+width//2,py),fill=(255,222,125,174))
    return light


def halos():
    light = layer()
    pixels = light.load()
    sources = [(435,213,85,57,118),(397,202,23,24,61),(473,202,23,24,61),
               (486,234,36,32,101),(738,263,28,26,77),(150,264,25,24,61),
               (655,118,22,22,63),(390,490,22,25,53),(569,490,22,25,53)]
    for x,y,rx,ry,strength in sources:
        for px in range(x-rx,x+rx):
            for py in range(y-ry,y+ry):
                falloff = max(0, 1 - ((px-x)/rx)**2 - ((py-y)/ry)**2)
                opacity = round(strength * falloff**3)
                if opacity > pixels[px,py][3]:
                    pixels[px,py] = (255, 151, 53, opacity)
    return light


def rain():
    weather = layer()
    draw = ImageDraw.Draw(weather)
    rng = Random(18)
    for _ in range(310):
        x, y = rng.randrange(WIDTH), rng.randrange(HEIGHT)
        length = rng.randint(3, 17)
        draw.line((x,y,x-1-length//5,y+length), fill=(139,177,222,rng.randint(20,65)))
        if rng.random() < .13:
            draw.point((x-1-length//5,y+length), fill=(170,201,229,83))
    for x,y in [(295,325),(272,331),(331,322),(536,389),(525,381),(772,369),(760,360),
                (95,366),(455,479),(646,213),(645,219),(357,396),(861,389)]:
        draw.arc((x-8,y-3,x+8,y+3), 16, 327, fill=(99,154,200,105))
        draw.arc((x-4,y-1,x+4,y+1), 37, 340, fill=(124,167,201,103))
    return weather


def traveller():
    source = ROOT.parent / "traveller" / "jog" / "godot" / "pixel" / "n.png"
    atlas = Image.open(source).convert("RGBA")
    sprite = atlas.crop((0,0,80,108))
    alpha = sprite.getchannel("A")
    bounds = alpha.point(lambda a: 255 if a >= 128 else 0).getbbox()
    height = bounds[3] - bounds[1]
    assert 84 <= height <= 94, f"Unexpected traveller height: {height}px"
    sprite = ImageEnhance.Brightness(sprite).enhance(.76)
    sprite.putalpha(alpha)
    x, y = LAYOUT["traveller_foot"]
    actor = layer()
    ImageDraw.Draw(actor).ellipse((x-18,y-9,x+15,y+3), fill=(7,14,24,131))
    actor.alpha_composite(sprite, (x-40,y-95))
    return actor, bounds


def map_font(name, size):
    path = Path("/System/Library/Fonts/Supplemental") / name
    if path.exists():
        return ImageFont.truetype(str(path), size)
    return ImageFont.load_default(size=size)


def map_art():
    sheet = Image.new("RGB", SIZE, (17,27,35))
    draw = ImageDraw.Draw(sheet)
    scale = 0.34375
    def project(x, y):
        return round(96 + (x + 460) * scale), round(25 + (y + 550) * scale)

    zones = Image.new("L", SIZE)
    draw_zone(zones, project, scale)
    for value, color in ((2,(112,106,87)),(3,(87,94,88)),(4,(33,68,83))):
        sheet.paste(color, mask=zones.point(lambda p: 255 if p == value else 0))
    for spec in LAYOUT["footprints"]:
        x1,y1,x2,y2 = spec["bounds"]
        hero = spec.get("hero")
        draw.rectangle((*project(x1,y1),*project(x2,y2)),
                       fill=(143,91,60) if hero else (39,54,64),
                       outline=(235,175,96) if hero else (76,98,106), width=2)
        if not hero:
            a,b = project((x1+x2)/2,y1+9)
            c,d = project((x1+x2)/2,y2-9)
            draw.line((a,b,c,d), fill=(60,82,92))
    x1,y1,x2,y2 = LAYOUT["bridge"]
    draw.rectangle((*project(x1,y1),*project(x2,y2)), outline=(161,171,157), width=2)

    for x1,x2 in ((-437,364),(594,1049)):
        draw.line((project(x1,521), project(x2,521)), fill=(156,153,122), width=5)
    for x,y in LAYOUT["gate_posts"]:
        px,py = project(x,y)
        draw.rectangle((px-7,py-6,px+7,py+6), fill=(149,149,119), outline=(196,189,148), width=2)
    border = project(0,0),project(960,540)
    (x1,y1),(x2,y2) = border
    for y in (y1,y2):
        for x in range(x1,x2,12):
            draw.line((x,y,min(x+5,x2),y), fill=(231,186,100))
    for x in (x1,x2):
        for y in range(y1,y2,12):
            draw.line((x,y,x,min(y+5,y2)), fill=(231,186,100))
    for prop in LAYOUT["furnishings"]:
        kind = prop["kind"]
        px,py = project(*prop["at"])
        if kind == "well":
            draw.ellipse((px - 6,py - 6,px + 6,py + 6), fill=(36,71,87), outline=(179,182,150))
        if kind.startswith("stall"):
            draw.rectangle((px - 7,py - 5,px + 7,py + 4), fill=(129,72,61), outline=(205,152,105))
    px,py = project(*LAYOUT["traveller_foot"])
    draw.polygon([(px,py-5),(px+5,py),(px,py+5),(px-5,py)], fill=(239,192,111),
                 outline=(34,36,38))

    names = [
        ((291,-254),"North Court"),
        ((-362,313),"West Lane"),
        ((793,212),"Market Court"),
        ((1179,294),"Canal Yard"),
        ((336,344),"Arrival Square"),
        ((382,105),"Tavern"),
        ((364,564),"South Gate"),
        ((940,388),"Bridge"),
    ]
    label = map_font("Arial Bold.ttf", 12)
    for (x,y), title in names:
        draw.text(project(x,y),title,font=label,fill=(248,230,182),stroke_fill=(24,32,38),stroke_width=1)
    draw.text((32,23),"City blockout",font=map_font("Georgia.ttf",25),fill=(237,220,180))
    draw.text((33,62),"N",font=label,fill=(218,211,186))
    draw.line((37,101,37,81), fill=(219,211,175),width=2)
    draw.polygon([(37,75),(33,84),(41,84)],fill=(219,211,175))
    legend = [
        ((231,186,100),"Arrival camera"),
        ((39,54,64),"Reserved buildings"),
        ((112,106,87),"Walkable courts"),
        ((87,94,88),"Connected lanes"),
        ((33,68,83),"Canal"),
    ]
    for n, (color, title) in enumerate(legend):
        y = 348 + n*25
        draw.rectangle((777,y+3,789,y+13), fill=color, outline=(130,131,113))
        draw.text((799,y),title,font=label,fill=(219,217,195))
    return sheet


def validate_routes():
    # Use conservative body clearance around placement bounds at 1/4 scale.
    # This is a layout mask, independent of campaign collision and pathfinding.
    left,top,right,bottom = LAYOUT["world_bounds"]
    scale = .25
    def project(x, y):
        return round((x-left)*scale), round((y-top)*scale)

    mask = Image.new("L", (round((right-left)*scale)+1,round((bottom-top)*scale)+1))
    draw = ImageDraw.Draw(mask)
    draw_zone(mask, project, scale)
    for spec in LAYOUT["footprints"]:
        x1,y1,x2,y2 = spec["bounds"]
        draw.rectangle((*project(x1,y1),*project(x2,y2)), fill=0)
    for x1,x2 in ((250,392),(479,588)):
        draw.rectangle((*project(x1,226),*project(x2,267)), fill=0)
    for x1,x2 in ((left,363),(595,990)):
        draw.rectangle((*project(x1,517),*project(x2,555)), fill=0)
    for prop in LAYOUT["furnishings"]:
        x,y = prop["at"]
        _,_,(w,h) = OBJECTS[prop["kind"]]
        draw.rectangle((*project(x-w//2,y-h),*project(x+w//2,y)), fill=0)
    mask = mask.point(lambda p: 255 if p in (2,3) else 0).filter(ImageFilter.MinFilter(7))
    endpoints = {name: project(*point) for name,point in LAYOUT["route_checkpoints"].items()}
    origin = endpoints["arrival"]
    assert mask.getpixel(origin), "Arrival start lacks clearance"
    frontier = deque([origin])
    visited = {origin}
    while frontier:
        x,y = frontier.popleft()
        for nx,ny in ((x-1,y),(x+1,y),(x,y-1),(x,y+1)):
            near = (nx,ny)
            if (0 <= nx < mask.width and 0 <= ny < mask.height
                    and near not in visited and mask.getpixel(near)):
                visited.add(near)
                frontier.append(near)
    unreachable = set(name for name,point in endpoints.items() if point not in visited)
    assert not unreachable, f"Blocked links: {sorted(unreachable)}"
    print(f"Route check: {len(endpoints)} places connected with ~12 px clearance.")


def build():
    validate_routes()
    (OUT / "props").mkdir(parents=True, exist_ok=True)
    terrain, zones = paving()
    terrace(terrain)
    shadows, structures = buildings()
    reflections = light_field(terrain,zones)
    lighting, weather = halos(), rain()
    actor, bounds = traveller()

    sprites = {kind: furnished(kind) for kind in OBJECTS}
    objects = layer()
    placements = sorted(LAYOUT["furnishings"],key=lambda prop: prop["at"][1])
    for prop in placements:
        x,y = prop["at"]
        kind = prop["kind"]
        ax,ay = OBJECTS[kind][1]
        objects.alpha_composite(sprites[kind],(x-ax,y-ay))

    sheet = terrain.copy()
    for image in (shadows, reflections, structures, objects, actor, lighting, weather):
        sheet.alpha_composite(image)
    sheet.save(ROOT / "arrival.png")
    map_art().save(OUT / "overhead.png")
    for name, image in (("paving",terrain),("shadows",shadows),("reflections",reflections),
                        ("massing",structures),("furnishings",objects),("traveller",actor),
                        ("light",lighting),("rain",weather)):
        image.save(OUT / f"{name}.png")
    for kind,sprite in sprites.items():
        sprite.save(OUT / "props" / f"{kind}.png")
    pivots = {kind: {"foot_pivot": data[1],"blocking_size": data[2]} for kind,data in OBJECTS.items()}
    (OUT / "props" / "pivots.json").write_text(json.dumps(pivots,indent=2) + "\n")
    print(f"Traveller visible height: {bounds[3]-bounds[1]} px at foot {LAYOUT['traveller_foot']}.")


if __name__ == "__main__":
    build()
