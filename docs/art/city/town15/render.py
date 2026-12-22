"""Generate the four Town 15 PNGs with Python and Pillow."""

from math import cos, sin, sqrt, tau
from pathlib import Path
from random import Random

from PIL import Image, ImageDraw

OUT = Path(__file__).resolve().parent
WORLD = (1160, 940)
# Fixed bottom-center positions from game/core/Rules/Town.cs.
FOUNTAIN_FEET = (640, 523)
TREE_FEET = ((46, 285), (48, 594), (1090, 574), (590, 262), (692, 274),
             (684, 734), (1085, 832), (72, 864), (520, 877), (371, 291),
             (878, 288), (971, 592))
# V5's paving palette, with a few blue-grey edge and shadow shades.
STONE = [(54, 67, 88), (56, 68, 90), (66, 76, 98), (56, 71, 89),
         (69, 78, 95), (48, 62, 82), (65, 76, 101), (56, 67, 86)]
MORTAR = (37, 46, 66)
CRACK = (25, 33, 53)
WEEDS = ("#253d35", "#3a5341", "#526849", "#76834e")


def tint(color, value):
    return tuple(max(0, min(255, c + value)) for c in color)


def flagstone(draw, rng, left, top, width, height, course):
    """Draw the sloped bevel, wet face and chipped lower edge of one stone."""
    x, y = left, top
    right = x + width - 2
    bottom = y + height - 2
    lean = rng.choice((-1, 0, 0, 0, 1))
    chip = rng.randint(2, width - 4)
    waviness = [
        round(1.4 * sin(px / 27 + course) + .7 * sin(px / 7))
        for px in range(x, right + 1)
    ]
    shade = round(3 * sin(x / 79 + top / 93) + 2 * cos(top / 39 - x / 213))
    base = tint(rng.choice(STONE), shade + rng.randint(-3, 2))
    has_chip = rng.random() < .27
    highlight = rng.randint(9, 21)
    for i, shift in enumerate(waviness):
        edge = min(i, width - i - 2)
        upper = max(0, 2 - edge)
        if has_chip:
            upper += max(0, 2 - abs(i - chip))
        lower = bottom + shift - (1 if edge < 1 else 0)
        upper += y + shift
        dst = x + i
        side = edge < 1
        draw.line((dst, upper, dst + lean, lower), fill=tint(base, -13) if side else base)
        draw.point((dst, upper), fill=tint(base, highlight if i < width * .68 else 5))
        draw.point((dst + lean, lower), fill=tint(base, -15))
        if i < width * .65 and lower - upper > 4:
            draw.point((dst + lean, lower - 1), fill=tint(base, -5))
    if top + 4 < bottom:
        for _ in range(rng.randrange(4)):
            point_x = rng.randint(x + 2, right - 2)
            point_y = rng.randint(top + 3, bottom - 1)
            draw.line((point_x, point_y, point_x + rng.randrange(3), point_y),
                      fill=tint(base, rng.choice((-8, -5, 3))))


def crack(draw, rng, start, length, axis):
    x, y = start
    sign = rng.choice((-1, 1))
    path = [(x, y)]
    for i in range(length):
        along = rng.randint(1, 3)
        cross = rng.choice((-1, 0, 1))
        dx, dy = (along * sign, cross) if axis == "x" else (cross, along * sign)
        path.append((x + dx, y + dy))
        if i % 4 == 2:
            draw.line((x + 1, y + 1, x + dx + 1, y + dy + 1), fill=(70, 84, 104))
        x += dx
        y += dy
    draw.line(path, fill=CRACK)
    return path[len(path) // 2]


def standing_water(draw, rng, x, y, rx, ry):
    """Broken horizontal reflections from the slate-blue sky."""
    for j in range(-ry, ry + 1):
        span = int(rx * sqrt(1 - (j / ry) ** 2))
        left, right = x - span + rng.randint(-3, 3), x + span + rng.randint(-3, 3)
        if right <= left:
            continue
        ink = rng.choice(("#273348", "#29384f", "#2b3b50", "#304159"))
        draw.line((left, y + j, right, y + j), fill=ink)
        if j in (-2, 0, 2) and right - left > 15:
            center = rng.randint(x - span // 2, x + span // 2)
            end = min(right - 2, center + rng.randint(5, 14))
            draw.line((center, y + j, end, y + j), fill=rng.choice(("#3e536b", "#4d617a", "#425873")))


def tuft(draw, rng, x, y, lush=False):
    width = rng.randint(4, 7) if lush else rng.randint(2, 4)
    draw.line((x - width, y, x + width + 1, y), fill=CRACK)
    draw.line((x - width + 1, y - 1, x + width, y - 1), fill=WEEDS[0])
    for _ in range(rng.randint(5, 9) if lush else rng.randint(2, 5)):
        px = x + rng.randint(-width + 1, width - 1)
        height = rng.randint(1, 6 if lush else 4)
        mx = px + rng.choice((-1, 0, 0, 1))
        draw.line((px, y - 1, mx, y - height), fill=rng.choice(WEEDS[1:]))
        if lush and height >= 5:
            draw.point((mx, y - height), fill="#87925c")


def leaf(draw, rng, x, y):
    colors = rng.choice((("#a56939", "#c58642"), ("#7b603c", "#af8e50"),
                         ("#66543e", "#8d7450")))
    lean = rng.choice((-1, 1))
    draw.line((x - lean, y + 1, x + 2 * lean, y + 1), fill="#263146")
    draw.point((x, y), fill=colors[0])
    draw.point((x + lean, y - 1), fill=colors[1])


def street_paving():
    rng = Random(15191)
    w, h = WORLD
    plate = Image.new("RGB", WORLD, MORTAR)
    draw = ImageDraw.Draw(plate)
    y = -8
    while y < h:
        course = y / 40
        height = rng.randint(7, 12)
        x = -rng.randint(8, 29)
        while x < w:
            width = rng.randint(11, 25)
            if rng.random() < .16 and width >= 19 and height >= 10:
                cut = rng.randint(7, width - 8)
                flagstone(draw, rng, x, y, cut, 5, course)
                flagstone(draw, rng, x + cut, y, width - cut, 5, course)
                flagstone(draw, rng, x, y + 5, width, height - 5, course)
            else:
                flagstone(draw, rng, x, y, width, height, course)
            x += width
        y += height

    # Scatter breakage and low puddles without tiling or a repeated landmark.
    for _ in range(162):
        anchor = (rng.randrange(w), rng.randrange(h))
        axis = rng.choice(("x", "x", "y"))
        joint = crack(draw, rng, anchor, rng.randint(4, 16), axis)
        if rng.random() < .52:
            crack(draw, rng, joint, rng.randint(2, 6), "y" if axis == "x" else "x")
        jx, jy = joint
        if rng.random() < .46:
            draw.line((jx - 3, jy + 4, jx - 1, jy + 4), fill="#586981")
            draw.point((jx - 4, jy + 5), fill=CRACK)
    for _ in range(75):
        standing_water(draw, rng, rng.randrange(w), rng.randrange(h),
                       rng.randint(12, 37), rng.randint(2, 5))

    # The two building bands share these thresholds. Paint contact only where
    # facades meet the ground; the full road and side lanes remain paved.
    shadow = Image.new("RGBA", WORLD)
    s = ImageDraw.Draw(shadow)
    for y in (180, 480, 780):
        for left, right in ((80, 559), (720, 1039)):
            for dy, alpha in enumerate((66, 64, 58, 48, 45, 29, 24, 15, 9, 5)):
                inset = max(0, dy - 1)
                s.line((left + inset, y + dy - 1, right - inset, y + dy - 1),
                       fill=(13, 21, 34, alpha))
            for _ in range(19):
                px, py = rng.randint(left, right), y + rng.randint(3, 13)
                tuft(draw, rng, px, py, lush=True)
                if rng.random() < .49:
                    leaf(draw, rng, px + rng.randint(-12, 12), py + rng.randint(1, 10))
    for _ in range(185):
        x, y = rng.randrange(w), rng.randrange(h)
        tuft(draw, rng, x, y)
    for _ in range(253):
        x, y = rng.randrange(w), rng.randrange(h)
        leaf(draw, rng, x, y)
    return Image.alpha_composite(plate.convert("RGBA"), shadow).convert("RGB")


def fountain_plaza(draw, feet):
    """Lay concentric rows of dressed stone and narrow inlaid bands."""
    cx, cy = feet
    rng = Random(3101)

    def point(radius, turn):
        return (cx + round(radius * cos(turn * tau)),
                cy + round(radius * .66 * sin(turn * tau)))

    def arc(radius, start, end):
        count = max(2, round((end - start) * radius * 4))
        return [point(radius, start + (end - start) * k / count) for k in range(count + 1)]

    def slab(inner, outer, start, end, color, bevel):
        outer_edge = arc(outer, start, end)
        inner_edge = arc(inner, start, end)
        draw.polygon(outer_edge + inner_edge[::-1], fill=color)
        draw.line(outer_edge, fill=tint(color, bevel))
        draw.line(inner_edge, fill=tint(color, -8))

    draw.polygon(arc(78, 0, 1), fill=(34, 44, 59))
    draw.polygon(arc(75, 0, 1), fill=(48, 60, 73))
    draw.polygon(arc(72, 0, 1), fill=(55, 67, 82))
    for inner, outer, count, offset, base in (
        (65, 74, 26, .5, (77, 88, 101)),
        (53, 63, 22, 0, (72, 83, 97)),
        (43, 51, 18, .5, (82, 93, 103)),
        (31, 40, 14, 0, (72, 85, 97)),
        (18, 29, 12, .5, (84, 93, 103)),
        (2, 16, 8, 0, (74, 86, 96)),
    ):
        for i in range(count):
            start = (i + offset) / count
            end = (i + offset + 1) / count
            mid = (start + end) / 2
            gap = .36 / outer
            light = 3 if sin(mid * tau) < 0 else -2
            color = tint(base, rng.randint(-4, 4) + light)
            slab(inner, outer, start + gap, end - gap, color, 10 if light > 0 else 6)
            if rng.random() < .48:
                x, y = point(rng.randint(inner + 2, outer - 2), mid)
                draw.line((x, y, x + 2, y), fill=tint(color, rng.choice((-5, 6))))

    # Silver-grey stone and muted brass pick out the two inlay circuits.
    for radius, color in ((64, (104, 111, 109)), (52, (94, 105, 109)),
                          (41, (119, 111, 90)), (30, (100, 106, 101))):
        draw.line(arc(radius, 0, 1), fill=color)
    for i in range(8):
        x, y = point(52, i / 8)
        draw.polygon([(x - 3, y), (x, y - 2), (x + 3, y), (x, y + 2)],
                     fill=(132, 122, 99), outline=(69, 77, 83))


def tree_bed(draw, feet):
    """Ground the existing trunk in exposed earth and a low stone border."""
    x, y = feet
    rng = Random(x * 1000 + y)
    # Pull the bed north at thresholds where another shop begins below it.
    center_y = y - 4
    if y % 300 >= 285 and (80 <= x < 560 or 720 <= x < 1040):
        center_y = min(center_y, (y // 300 + 1) * 300 - 18)
    radius = rng.randint(19, 23)
    border = [
        (x + round(cos(k * tau / 18) * (radius + rng.randint(-1, 1))),
         center_y + round(sin(k * tau / 18) * (12 + rng.randint(-1, 1))))
        for k in range(18)
    ]
    draw.polygon([(px, py + 1) for px, py in border], fill="#273141")
    draw.polygon(border, fill="#554b3f", outline="#38434c")
    draw.ellipse((x - radius + 4, center_y - 9, x + radius - 4, center_y + 8),
                 fill="#403c33")
    draw.ellipse((x - 10, center_y - 5, x + 10, center_y + 6), fill="#302e29")

    for _ in range(45):
        px = rng.randint(x - radius + 2, x + radius - 2)
        py = rng.randint(center_y - 10, center_y + 9)
        if ((px - x) / (radius - 2)) ** 2 + ((py - center_y) / 10) ** 2 > 1:
            continue
        draw.line((px, py, px + rng.randrange(2), py),
                  fill=rng.choice(("#51493b", "#665646", "#393832", "#5b5446")))
    for dx, dy in ((-15, 2), (-9, 6), (12, 5), (16, -1)):
        end_y = center_y + dy
        knee = x + dx // 2
        draw.line((x, y - 7, knee, end_y - 1, x + dx, end_y), fill="#342d26", width=2)
        draw.line((knee, end_y - 2, x + dx, end_y - 1), fill="#705944")

    for i, (ax, ay) in enumerate(border):
        bx, by = border[(i + 1) % len(border)]
        if rng.random() < .15:
            continue
        stone = rng.choice(("#61747a", "#606a70", "#526469", "#747976"))
        draw.line((ax, ay, bx, by), fill=stone, width=2)
        draw.point((bx, by), fill="#354344")
        if ay < center_y or rng.random() < .45:
            draw.point(((ax + bx) // 2, (ay + by) // 2), fill="#838781")
    for side in (-1, 1):
        for _ in range(rng.randint(2, 4)):
            px = x + side * rng.randint(radius - 9, radius - 4)
            py = center_y + rng.randint(-3, 5)
            tuft(draw, rng, px, py, lush=rng.random() < .33)


def ground():
    plate = street_paving()
    draw = ImageDraw.Draw(plate)
    fountain_plaza(draw, FOUNTAIN_FEET)
    for feet in TREE_FEET:
        tree_bed(draw, feet)
    return plate


def sprite(size):
    sheet = Image.new("RGBA", size)
    return sheet, ImageDraw.Draw(sheet)


def fountain():
    sheet, d = sprite((80, 72))
    rng = Random(12392)
    # Octagonal basin top, shaded wall below and a separate central pedestal.
    outside = [(7,35),(18,26),(56,23),(72,31),(76,42),(65,51),(23,54),(6,47)]
    rim = [(9,36),(21,28),(54,25),(69,33),(73,42),(63,49),(23,51),(10,46)]
    inner = [(16,37),(24,32),(53,29),(63,35),(67,41),(60,45),(25,48),(16,44)]
    d.ellipse((4, 45, 79, 69), fill=(15, 24, 35, 122))
    d.polygon([(x,y+12) for x,y in outside], fill="#232c3e", outline="#141d2a")
    for i in range(4, 8):
        (x,y),(u,v) = outside[i], outside[(i + 1) % len(outside)]
        d.polygon([(x,y),(u,v),(u,v+10),(x,y+11)],
                  fill=("#4b566c","#414e65","#394458","#333e51")[i - 4], outline="#263246")
        d.line((x+1,y+6,u-1,v+6), fill="#2c394d")
        d.line((x+1,y+7,u-1,v+7), fill="#57647a")
        for j in (1, 2):
            px, py = x + (u-x)*j//3, y + (v-y)*j//3
            d.line((px,py+1,px,py+5), fill="#273346")
            offset = 2 if i % 2 else -2
            d.line((px+offset,py+7,px+offset,py+10), fill="#273346")
    d.polygon(outside, fill="#536279", outline="#2a384d")
    d.polygon(rim, fill="#6b7887")
    d.polygon(inner, fill="#283e53", outline="#384c60")
    d.line((9,39,11,45,23,50,46,48), fill="#808794")
    d.line((46,48,63,46,69,41), fill="#5e6f82")
    for px,py in ((13,34),(22,30),(32,28),(43,27),(53,27),(62,31),(68,36),(68,45),(57,49),(43,50),(30,51),(17,48)):
        d.line((px,py,px+2,py+3), fill="#48576a")
        d.line((px-3,py-1,px,py-1), fill="#84919e")
    for _ in range(26):
        x, y = rng.randint(23, 58), rng.randint(34, 45)
        d.line((x,y,x+rng.randint(1,4),y), fill=rng.choice(("#3a556b","#4b697d","#38576c","#31475d")))
    d.ellipse((29, 36, 50, 44), fill="#182d44")
    d.polygon([(32,38),(36,31),(36,17),(34,15),(35,11),(39,8),(44,10),(46,13),
               (44,17),(44,30),(48,37),(46,42),(36,43)], fill="#596579", outline="#344154")
    d.line((36,37,36,19,38,15),fill="#829098")
    d.line((44,19,44,36,46,39),fill="#3b4c60")
    d.line((37,23,38,23), fill="#9aa3a5")
    d.line((37,31,43,31), fill="#425368")
    d.line((33,38,43,39), fill="#74828c")
    d.ellipse((31, 10, 49, 18), fill="#536b7c", outline="#37485d")
    d.arc((32, 10, 48, 18), 188, 330, fill="#95a2a7")
    d.ellipse((36, 10, 45, 14), fill="#466479")
    d.line((40, 12, 40, 7, 42, 6, 44, 8), fill="#7d9fae")
    d.line((45, 13, 50, 14, 52, 18, 53, 26, 53, 36), fill="#668b9e")
    d.line((35, 14, 30, 17, 28, 23, 27, 35), fill="#6c90a3")
    d.point((27, 36), fill="#8ea8ae")
    d.point((53, 37), fill="#8ea8ae")
    return sheet


def tree():
    sheet, d = sprite((64, 80))
    rng = Random(64)
    d.ellipse((5,61,61,78), fill=(15,24,33,113))
    d.polygon([(26,42),(37,41),(37,62),(41,70),(48,74),(43,76),(33,72),
               (28,76),(21,76),(27,69),(23,71),(17,73),(16,71),(24,64)],
              fill="#443728", outline="#292923")
    d.polygon([(29,47),(31,50),(30,65),(26,72),(23,73),(27,66)], fill="#68503a")
    d.line((33,53,33,66,37,71), fill="#362d27", width=2)
    d.line((31,57,31,69),fill="#796046")
    d.line((33,53,44,43),fill="#624932",width=3)
    d.line((26,54,19,43),fill="#483b2d",width=3)
    d.line((40,72,43,73), fill="#755940")
    shades = ("#213a38","#2b4740","#375649","#456450","#567355","#6f865d")
    crown = [(3,44),(4,35),(8,32),(8,26),(13,23),(16,15),(23,12),(25,7),
             (32,4),(42,5),(46,10),(52,13),(56,21),(60,25),(60,32),(62,37),
             (59,46),(54,48),(53,55),(46,58),(38,57),(34,61),(24,59),(21,55),
             (15,56),(8,52)]
    d.polygon(crown, fill=shades[0])
    clusters = [(14,36,10,13),(23,43,12,11),(38,47,14,11),(48,37,12,13),
                (43,23,14,14),(32,16,12,12),(22,25,12,11),(35,31,12,11)]
    for cx,cy,rx,ry in clusters:
        profile = [(cx+round(cos(i*tau/12)*rx*rng.uniform(.75,1)),
                    cy+round(sin(i*tau/12)*ry*rng.uniform(.75,1))) for i in range(12)]
        cluster_tone = 3 if cy < 28 else 2
        d.polygon(profile, fill=shades[cluster_tone])
        d.line((profile[6],profile[7],profile[8]), fill=shades[cluster_tone+1], width=2)
        for _ in range(34):
            x, y = cx + rng.randint(-rx + 3,rx - 3), cy + rng.randint(-ry + 3,ry - 3)
            if ((x-cx)/rx)**2 + ((y-cy)/ry)**2 > .62:
                continue
            tone = rng.choice((2,2,3,3,4,4,5)) if y < cy else rng.choice((0,1,1,2,3,4))
            d.polygon([(x-1,y+1),(x,y),(x+2,y),(x+3,y+1),(x+2,y+2),(x,y+2)], fill=shades[tone])
    return sheet


def cart():
    sheet, d = sprite((64, 48))
    d.ellipse((5,26,61,46), fill=(16,24,38,115))
    for x,y in ((14,33),(46,36)):
        d.ellipse((x-7,y-9,x+6,y+9), fill="#302827", outline="#1d252e")
        d.arc((x-6,y-8,x+5,y+8), 80, 280, fill="#8b6d52", width=2)
        d.line((x,y-7,x,y+7), fill="#776049")
        d.line((x-5,y+1,x+5,y-1), fill="#776049")
        d.line((x-3,y+4,x+3,y-5), fill="#776049")
        d.rectangle((x-1,y-1,x+1,y+1), fill="#849098")
    d.line((29,27,50,44), fill="#3d2d27", width=3)
    d.line((42,25,60,40), fill="#3d2d27", width=3)
    d.line((29,26,50,43), fill="#957452")
    d.line((42,24,60,39), fill="#957452")
    d.polygon([(8,13),(17,6),(44,9),(53,15),(48,29),(27,35),(8,27)],
              fill="#604531", outline="#302d2d")
    d.polygon([(10,13),(17,8),(42,10),(49,15),(45,24),(26,28),(11,23)],
              fill="#46362c", outline="#8d6a48")
    d.line((10,15,26,26,48,21), fill="#765a42")
    d.line((9,22,26,32,49,26), fill="#8a6446")
    d.line((11,22,11,27,25,34), fill="#413327")
    for x,y in ((18,12),(28,14),(38,13)):
        d.polygon([(x-4,y+5),(x-3,y),(x+2,y-3),(x+7,y-1),(x+8,y+4),
                   (x+5,y+7),(x-1,y+7)],fill="#8d7d5c",outline="#62543c")
        d.line((x-2,y+1,x+1,y-1,x+4,y-1), fill="#ae9c74")
        d.point((x+4,y+3), fill="#747058")
    for x,y in ((11,22),(26,30),(46,25)):
        d.point((x,y), fill="#8c9698")
    return sheet


if __name__ == "__main__":
    for name, paint in (("ground", ground), ("fountain", fountain), ("tree", tree), ("cart", cart)):
        paint().save(OUT / f"{name}.png", optimize=True)
