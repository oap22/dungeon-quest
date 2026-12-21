"""Draw the native street plates and layered building masters with Pillow."""

from io import BytesIO
from pathlib import Path
from random import Random
from zipfile import ZIP_DEFLATED, ZipFile
from xml.etree.ElementTree import Element, SubElement, tostring

from PIL import Image, ImageColor, ImageDraw


HERE = Path(__file__).resolve().parent
SIZE = (960, 540)
MODULES = HERE / "modules"
SCENE = HERE / "scene"
SMITH_SETBACK = 30


def tone(color, delta):
    rgb = ImageColor.getrgb(color) if isinstance(color, str) else color
    return tuple(max(0, min(255, value + delta)) for value in rgb)


def mix(a, b, fraction):
    return tuple(round(x + (y - x) * fraction) for x, y in zip(a, b))


class Paint:
    def __init__(self, seed):
        self.image = Image.new("RGBA", SIZE)
        self.draw = ImageDraw.Draw(self.image)
        self.rng = Random(seed)

    def rect(self, bounds, color):
        self.draw.rectangle(bounds, fill=color)

    def poly(self, points, color):
        self.draw.polygon(points, fill=color)

    def line(self, points, color, width=1):
        self.draw.line(points, fill=color, width=width)

    def surface(self, points, palette, columns, rows, *, roof=False, light=None):
        """Lay irregular courses on a projected quadrilateral in integer pixels."""
        top_left, top_right, bottom_right, bottom_left = points
        base, mortar, highlight = map(ImageColor.getrgb, palette)

        def at(u, v):
            a = mix(top_left, top_right, u)
            b = mix(bottom_left, bottom_right, u)
            return mix(a, b, v)

        self.poly(points, mortar)
        seam = 0.16 if roof else 0.07
        for row in range(rows):
            stagger = (row % 2) * 0.45
            for col in range(-1, columns):
                u = max(0, (col + stagger) / columns)
                right = min(1, (col + 1 + stagger - seam) / columns)
                if right <= u:
                    continue
                v = row / rows
                lower = (row + (0.81 if roof else 0.90)) / rows
                a, b, c, d = at(u, v), at(right, v), at(right, lower), at(u, lower)
                delta = self.rng.randint(-7, 7) if roof else self.rng.randint(-10, 10)
                shade = tone(base, delta + (round(9 * v) if roof else 0))
                rim = tone(highlight, delta)
                if light:
                    sx, sy, strength, reach = light
                    glow = max(0, 1 - abs(sx - a[0]) / reach - abs(sy - a[1]) / (reach * 1.5))
                    shade = mix(shade, (161, 103, 60), glow * strength)
                    rim = mix(rim, (211, 148, 86), glow * strength)
                clipped = at(u + (right - u) * self.rng.uniform(0.08, 0.25), lower)
                upper = at(u + (right - u) * 0.11, v)
                self.poly([upper, b, c, clipped, d, at(u, v + 0.026 / rows)], shade)
                bevel = at(u + (right - u) * 0.25, (v + lower) * 0.5)
                if roof:
                    rib = at(u + (right - u) * 0.72, lower)
                    self.poly([bevel, at(u + (right - u) * 0.58, v), rib, clipped],
                              tone(shade, 4))
                else:
                    shoulder = at(u + (right - u) * 0.78, v)
                    self.poly([upper, shoulder, bevel, at(u, (v + lower) * 0.5)],
                              tone(shade, 5))
                edge = at(u + (right - u) * self.rng.uniform(0.27, 0.72), lower if roof else v)
                self.line([clipped, edge] if roof else [upper, edge], rim, 2 if roof else 1)
                if self.rng.random() < 0.64:
                    self.line([d, at(u, (v + lower) * 0.5)], tone(shade, -9))
                    fleck = at(self.rng.uniform(u, right), self.rng.uniform(v, lower))
                    self.draw.point(fleck, fill=tone(rim, -3))
                    if self.rng.random() < 0.42:
                        other = (fleck[0] + 1, fleck[1])
                        self.draw.point(other, fill=tone(shade, -5))

    def masonry(self, x, y, right, base, palette, light=None):
        self.surface([(x, y), (right, y), (right, base), (x, base)], palette,
                     max(1, (right - x) // 22), max(1, (base - y) // 10), light=light)

    def beam(self, a, b, width=7):
        self.line([a, b], "#25202a", width + 2)
        self.line([a, b], "#463435", width)
        offset = (1, 0) if a[0] == b[0] else (0, -1)
        self.line([(a[0] + offset[0], a[1] + offset[1]),
                   (b[0] + offset[0], b[1] + offset[1])], "#6a5148")
        for step in range(12, max(abs(a[0] - b[0]), abs(a[1] - b[1])), 13):
            length = max(abs(a[0] - b[0]), abs(a[1] - b[1]))
            x, y = mix(a, b, step / length)
            self.draw.point((x, y), fill="#8b7060")

    def plaster(self, bounds, color):
        x, y, r, b = bounds
        self.rect(bounds, color)
        for _ in range((r - x) * (b - y) // 20):
            px, py = self.rng.randrange(x, r), self.rng.randrange(y, b)
            shade = tone(color, self.rng.choice([-8, -5, 5, 7]))
            self.line([(px, py), (min(r, px + self.rng.randrange(1, 4)), py)], shade)
        for inset in range(9):
            self.line([(x + inset, y), (r - inset, y)], tone(color, inset * 2 - 18))
            self.line([(r - inset, y), (r - inset, b)], tone(color, inset - 12))

    def window(self, x, y, w, h, *, lit=True, stone=False, display=False):
        surround = "#5b5357" if stone else "#473438"
        self.rect((x - 5, y - 5, x + w + 5, y + h + 5), "#20222c")
        self.rect((x - 3, y - 3, x + w + 3, y + h + 2), surround)
        self.line([(x - 3, y - 3), (x + w + 3, y - 3)], tone(surround, 18))
        self.rect((x, y, x + w, y + h), "#21232e")
        for my in range(2, h):
            ratio = my / h
            color = mix((105, 59, 42), (240, 166, 79), ratio) if lit else mix(
                (25, 28, 40), (47, 63, 75), ratio)
            self.line([(x + 2, y + my), (x + w - 2, y + my)], color)
        if display:
            self.line([(x + 2, y + h - 8), (x + w - 2, y + h - 8)], "#894c30", 2)
            for px in range(x + 8, x + w - 4, 9):
                rise = self.rng.randint(5, 10)
                self.rect((px, y + h - 10 - rise, px + 2, y + h - 9), "#543b36")
                self.rect((px - 1, y + h - 6 - rise, px + 3, y + h - 10), "#645341")
                self.draw.point((px, y + h - 5 - rise), fill="#ddae6c")
        cross = "#57362b" if lit else "#272c39"
        for px in range(x + w // 3, x + w - 3, w // 3):
            self.line([(px, y + 2), (px, y + h)], cross, 2)
            self.line([(px + 1, y + 2), (px + 1, y + h)], "#ad774d" if lit else "#56616b")
        if not display:
            self.line([(x + 2, y + h // 2), (x + w - 2, y + h // 2)], cross, 2)
        for _ in range(w // 4):
            px = self.rng.randint(x + 3, x + w - 3)
            py = self.rng.randint(y + 3, y + h - 3)
            self.draw.point((px, py), fill="#efb668" if lit else "#586774")
        self.rect((x - 6, y + h + 3, x + w + 6, y + h + 5), "#302b32")
        self.line([(x - 5, y + h + 3), (x + w + 5, y + h + 3)], tone(surround, 22))

    def entry(self, center, top, base, width, *, open_width=0, stone=False):
        left, right = center - width // 2, center + width // 2
        arch = [(left - 5, base), (left - 5, top + 12), (left + 8, top),
                (right - 8, top), (right + 5, top + 12), (right + 5, base)]
        self.poly(arch, "#453b3e" if stone else "#241f27")
        self.line(arch[0:4], "#8e6d55" if stone else "#91614a", 3)
        self.line(arch[3:], "#55454a", 3)
        self.poly([(left, base), (left, top + 15), (left + 9, top + 5), (right - 9, top + 5),
                   (right, top + 15), (right, base)], "#241c23")
        if open_width:
            inner = center - open_width // 2
            edge = center + open_width // 2
            self.rect((inner, top + 10, edge, base), "#463025")
            self.rect((inner + 7, top + 13, edge - 7, base - 3), "#483026")
            self.poly([(inner, top + 13), (inner + 7, top + 20), (inner + 7, base - 24),
                       (inner, base - 12)], "#765039")
            self.poly([(edge, top + 13), (edge - 7, top + 20), (edge - 7, base - 24),
                       (edge, base - 12)], "#3e2825")
            self.line([(inner + 7, base - 24), (edge - 7, base - 24)], "#7a4a30", 2)
            self.rect((inner + 9, base - 32, inner + 15, base - 28), "#c48a4e")
            for y in range(base - 19, base, 3):
                boost = round(2.8 * (y - base + 19))
                self.line([(inner, y), (edge, y)], tone("#b7773f", boost), 2)
                self.draw.point((self.rng.randint(inner + 1, edge - 1), y), fill="#ffcf7a")
            for face, hinge in ((inner, left), (edge, right)):
                self.poly([(hinge, top + 16), (face, top + 11), (face, base - 6),
                           (hinge, base + 2)], "#785034")
                for u in (0.25, 0.53, 0.75):
                    px = round(hinge + (face - hinge) * u)
                    self.line([(px, top + 16), (px, base - 4)], "#4d322b")
                self.line([(hinge, top + 17), (face, top + 12), (face, base - 6)], "#b9804d")
                self.line([(hinge, top + 30), (face, top + 27)], "#593b2d", 2)
        else:
            self.rect((left + 2, top + 16, right - 2, base - 1), "#483436")
            for px in range(left + 4, right - 1, 6):
                self.line([(px, top + 17), (px, base - 1)], "#2e2930")
                self.line([(px + 1, top + 18), (px + 1, base - 3)], "#6b4f46")
            for y in (top + 24, base - 9):
                self.line([(left + 2, y), (right - 2, y)], "#282834", 3)
                self.draw.point((left + 6, y - 1), fill="#96918a")
                self.draw.point((right - 7, y - 1), fill="#96918a")
            self.rect((right - 11, base - 22, right - 8, base - 20), "#bd8956")
        self.line([(left - 8, base + 3), (right + 8, base + 3)], "#77727a", 2)

    def lantern(self, x, y):
        self.line([(x - 4, y - 9), (x + 1, y - 9), (x + 1, y - 3)], "#252331", 2)
        self.poly([(x, y - 4), (x + 6, y), (x + 5, y + 12), (x - 5, y + 12),
                   (x - 6, y)], "#3d2a28")
        self.rect((x - 3, y + 1, x + 3, y + 9), "#ef9f51")
        self.rect((x - 1, y + 2, x + 2, y + 8), "#ffd387")
        self.line([(x - 5, y), (x + 5, y)], "#6d4631")
        self.line([(x - 4, y + 10), (x + 4, y + 10)], "#c58e50")

    def chimney(self, x, y, w, h):
        self.masonry(x, y + 7, x + w, y + h, ("#454652", "#262936", "#60616a"))
        self.poly([(x + w, y + 7), (x + w + 8, y + 2), (x + w + 8, y + h - 5),
                   (x + w, y + h)], "#282b39")
        self.poly([(x - 3, y + 4), (x + 5, y - 2), (x + w + 9, y - 2),
                   (x + w + 2, y + 6)], "#73717a")
        self.poly([(x + 3, y + 3), (x + 7, y), (x + w + 4, y), (x + w, y + 3)], "#22242e")
        self.line([(x - 2, y + 6), (x + w + 3, y + 6)], "#8c8587", 2)

    def sign(self, x, y, trade):
        self.line([(x - 17, y - 4), (x + 26, y - 4)], "#22242b", 5)
        self.line([(x - 17, y - 5), (x + 25, y - 5)], "#7b6654")
        self.line([(x - 15, y - 2), (x - 15, y + 4), (x - 6, y - 3)], "#504b4b", 2)
        self.line([(x - 3, y - 4), (x - 3, y + 3)], "#a79a82")
        self.line([(x + 18, y - 4), (x + 18, y + 3)], "#a79a82")
        shape = [(x - 8, y + 2), (x + 24, y + 2), (x + 24, y + 21),
                 (x + 8, y + 27), (x - 8, y + 21)]
        self.poly(shape, "#28262d")
        self.line(shape + [shape[0]], "#8b6d50", 2)
        ink = "#bca586"
        if trade == "tavern":
            self.rect((x + 2, y + 8, x + 13, y + 19), ink)
            self.line([(x + 13, y + 10), (x + 17, y + 10), (x + 17, y + 15),
                       (x + 13, y + 17)], ink, 2)
            self.line([(x + 5, y + 10), (x + 5, y + 18)], "#6f523d")
        elif trade == "smith":
            self.poly([(x - 1, y + 9), (x + 18, y + 9), (x + 15, y + 13), (x + 11, y + 14),
                       (x + 11, y + 18), (x + 16, y + 20), (x + 1, y + 20),
                       (x + 5, y + 16), (x + 5, y + 13)], ink)
        else:
            self.poly([(x + 5, y + 8), (x + 12, y + 8), (x + 12, y + 13),
                       (x + 16, y + 19), (x + 14, y + 21), (x + 3, y + 21),
                       (x + 1, y + 19), (x + 5, y + 13)], ink)
            self.line([(x + 4, y + 17), (x + 12, y + 17)], "#626856")

    def steps(self, x, y, w, rows):
        for row in range(rows):
            left, right, top = x - row * 3, x + w + row * 3, y + row * 6
            self.masonry(left, top, right, top + 5,
                         ("#4e4e5b", "#242836", "#6b6c75"), light=(x + w // 2, y, 0.55, w // 2))
            self.line([(left, top + 5), (right, top + 5)], "#2d2a31")
        self.line([(x - (rows - 1) * 3, y + rows * 6),
                   (x + w + (rows - 1) * 3, y + rows * 6)], "#222637", 2)

    def eaves_shadow(self, points, depth):
        shade = Image.new("RGBA", SIZE)
        brush = ImageDraw.Draw(shade)
        for dy in range(depth):
            brush.line([(x, y + dy) for x, y in points],
                       fill=(22, 23, 34, round(202 * (1 - dy / depth) ** 1.4)), width=2)
        self.image.alpha_composite(shade)

    def worn_edges(self, x, y, height, width=13):
        for i, py in enumerate(range(y, y + height, 10)):
            end = x + width + (4 if i % 2 else 0)
            self.poly([(x, py), (end, py), (end - 2, py + 7), (x, py + 8)], "#525765")
            self.line([(x + 1, py), (end - 2, py)], "#747786")
            self.line([(x, py + 8), (end - 2, py + 8)], "#2b313e")

    def roof_grid(self):
        half = (SIZE[0] // 2, SIZE[1] // 2)
        self.image = self.image.resize(half, Image.Resampling.NEAREST).resize(
            SIZE, Image.Resampling.NEAREST)


def lantern_spill(sections, lamps):
    """Tint occupied facade pixels with tight, dithered warm pools on a paintable layer."""
    result = Paint(71)
    mask = Image.new("RGBA", SIZE)
    for _, part in sections:
        mask.alpha_composite(part.image)
    pigment = result.image.load()
    surface = mask.load()
    for cx, cy, rx, ry, power in lamps:
        for x in range(cx - rx, cx + rx + 1):
            for y in range(cy - ry, cy + ry + 1):
                r, g, b, a = surface[x, y]
                if not a:
                    continue
                distance = ((x - cx) / rx) ** 2 + ((y - cy) / ry) ** 2
                if distance >= 1:
                    continue
                alpha = round((1 - distance) ** 2 * (0.5 + max(r, g, b) / 200) * power)
                alpha = (alpha + result.rng.randint(0, 5)) // 6 * 6
                if alpha > pigment[x, y][3]:
                    pigment[x, y] = (227, 135, 68, alpha)
    return result


SLATE = ("#3a4c5c", "#252d3a", "#627785")
SHADE_SLATE = ("#2f394a", "#202735", "#4a5769")
CLAY = ("#694145", "#3c2b39", "#95655d")
SHADE_CLAY = ("#4d343e", "#2e2633", "#735058")
MOSS = ("#434f4e", "#28323a", "#64756c")
LIMESTONE = ("#555866", "#343541", "#72717a")
FOUNDATION = ("#404654", "#2b2d3c", "#5a6372")


def smithy(straight_roof=False):
    face, roof, trade = Paint(110), Paint(111), Paint(112)
    face.masonry(31, 189, 289, 356, LIMESTONE)
    face.masonry(31, 267, 289, 359, FOUNDATION, light=(109, 330, 0.23, 95))
    if straight_roof:
        face.beam((33, 191), (278, 191), 6)
    else:
        face.poly([(31, 192), (31, 180), (152, 140), (278, 180), (278, 192)], "#56535a")
        face.beam((33, 182), (152, 141), 6)
        face.beam((152, 147), (152, 191), 5)
        face.beam((152, 141), (275, 182), 6)
        face.beam((36, 191), (275, 191), 6)
        face.poly([(126, 177), (126, 173), (138, 168), (138, 177)], "#3b3742")
        face.poly([(167, 177), (167, 168), (179, 173), (179, 177)], "#3b3742")
    face.window(117, 216, 39, 31, lit=False, stone=True)
    face.window(203, 216, 35, 32, stone=True)
    face.rect((32, 258, 288, 263), "#282936")
    face.line([(32, 257), (288, 257)], "#78707a", 2)
    face.masonry(46, 279, 60, 347, LIMESTONE)
    face.window(72, 293, 65, 35, stone=True)
    face.entry(209, 284, 353, 51, stone=True)
    face.steps(177, 356, 66, 2)
    face.masonry(258, 267, 288, 356, FOUNDATION)
    face.line([(288, 267), (288, 354)], "#222735", 3)
    face.worn_edges(33, 201, 146)
    face.worn_edges(270, 201, 146, 11)
    eave = [(34, 193), (275, 193)] if straight_roof else [(34, 193), (102, 194), (275, 199)]
    face.eaves_shadow(eave, 18)
    face.eaves_shadow([(33, 264), (288, 264)], 11)
    if straight_roof:
        roof.surface([(25, 100), (279, 100), (279, 57), (25, 57)],
                     SHADE_SLATE, 20, 4, roof=True)
        roof.surface([(25, 100), (279, 100), (281, 190), (23, 190)],
                     SLATE, 20, 7, roof=True)
        roof.line([(25, 58), (25, 98), (23, 191), (281, 191), (279, 98), (279, 58)],
                  "#262d3a", 6)
        roof.line([(25, 100), (279, 100)], "#2c3442", 8)
        roof.line([(27, 97), (277, 97)], "#647784", 3)
        for x in range(30, 279, 13):
            roof.line([(x, 97), (x, 103)], "#394653", 2)
        roof.line([(25, 188), (279, 188)], "#6d7481", 3)
    else:
        ridge_back, ridge_front = (144, 54), (152, 137)
        left_back, left_front = (20, 77), (26, 179)
        right_back, right_front = (268, 77), (278, 179)
        roof.surface([ridge_front, ridge_back, left_back, left_front],
                     SHADE_SLATE, 10, 9, roof=True)
        roof.surface([ridge_back, ridge_front, right_front, right_back],
                     SLATE, 10, 9, roof=True)
        roof.line([ridge_back, ridge_front], "#272f3e", 8)
        roof.line([(143, 55), (151, 137)], "#64717b", 3)
        for y in range(60, 135, 10):
            x = 144 + (y - 54) * 8 // 83
            roof.line([(x - 3, y), (x + 3, y - 1)], "#394451", 2)
        roof.line([left_back, left_front, ridge_front, right_front, right_back], "#252834", 6)
        roof.line([(25, 177), (152, 135), (279, 177)], "#6b6d75", 3)
    roof.chimney(205, 74, 27, 58)
    roof.roof_grid()
    trade.sign(242, 272, "smith")
    trade.lantern(170, 303)
    # Iron stock and a low rain barrel tucked underneath the window.
    trade.poly([(58, 341), (85, 335), (100, 341), (98, 356), (63, 361)], "#28262e")
    trade.poly([(58, 341), (85, 335), (100, 341), (70, 347)], "#655045")
    for px in range(65, 97, 5):
        trade.line([(px, 350), (px, 356)], "#4d3c37")
    trade.line([(61, 347), (71, 349), (99, 343)], "#97836d")
    for i in range(4):
        x = 111 + i * 4
        trade.line([(x, 355), (x + 7, 335)], "#262834", 3)
        trade.line([(x + 1, 353), (x + 8, 335)], "#67707a")
    roof_label = "Straight slate roof and chimney" if straight_roof else "Slate gable and chimney"
    sections = [("Stone facade and threshold", face), (roof_label, roof)]
    glow = lantern_spill(sections, [(170, 309, 35, 34, 63), (102, 324, 46, 35, 37)])
    return sections + [("Warm light", glow), ("Ironwork, sign and lamp", trade)]


def tavern():
    face, roof, fixtures = Paint(210), Paint(211), Paint(212)
    # The side wall joins the recessed smithy to the projecting tavern front.
    face.surface([(265, 175), (291, 198), (291, 354), (265, 327)],
                 ("#474552", "#2d2c3a", "#686472"), 2, 15)
    face.line([(265, 315), (291, 342)], "#31303d", 4)
    face.line([(265, 314), (291, 340)], "#615d67", 2)
    face.poly([(265, 324), (291, 350), (291, 359), (265, 332)], "#2a2c3a")
    face.masonry(281, 198, 685, 349, FOUNDATION, light=(482, 328, 0.29, 170))
    face.plaster((292, 183, 676, 266), "#685c54")
    for x in (294, 376, 443, 523, 602, 674):
        face.beam((x, 176), (x, 263), 8)
    for x1, x2 in ((295, 374), (523, 600), (603, 674)):
        face.beam((x1, 262), (x2, 197), 5)
    face.window(320, 212, 34, 33)
    face.window(392, 212, 29, 33, lit=False)
    face.window(543, 212, 32, 33)
    face.window(621, 212, 32, 33, lit=False)
    face.eaves_shadow([(293, 199), (674, 199)], 17)
    face.beam((288, 267), (683, 267), 9)
    face.entry(485, 276, 351, 76, open_width=41)
    face.window(342, 297, 60, 35, stone=True)
    face.window(566, 297, 58, 35, stone=True)
    face.masonry(282, 345, 436, 359, LIMESTONE)
    face.masonry(535, 345, 683, 359, LIMESTONE)
    face.steps(442, 354, 87, 4)
    face.eaves_shadow([(283, 271), (442, 271)], 15)
    face.eaves_shadow([(526, 271), (680, 271)], 15)
    roof.surface([(282, 106), (662, 106), (670, 54), (276, 54)],
                 SHADE_CLAY, 25, 5, roof=True)
    roof.surface([(282, 106), (662, 106), (685, 198), (259, 198)], CLAY, 26, 7, roof=True)
    roof.line([(282, 105), (662, 105)], "#352832", 8)
    roof.line([(282, 103), (662, 103)], "#9d6c61", 3)
    for x in range(285, 662, 13):
        roof.line([(x, 102), (x, 108)], "#533a42", 2)
    roof.line([(259, 198), (685, 198)], "#29242f", 7)
    roof.line([(261, 195), (683, 195)], "#795650", 3)
    roof.chimney(588, 63, 29, 73)

    # Both valleys rise into the same main roof plane at the cross gable.
    roof.poly([(416, 205), (483, 161), (552, 205)], "#63534e")
    roof.surface([(483, 160), (483, 110), (448, 148), (413, 203)],
                 SHADE_CLAY, 6, 5, roof=True)
    roof.surface([(483, 110), (483, 160), (555, 203), (520, 148)],
                 CLAY, 6, 5, roof=True)
    roof.line([(483, 111), (483, 160)], "#a17465", 4)
    roof.line([(413, 204), (483, 159), (555, 204)], "#302630", 6)
    roof.line([(415, 202), (483, 157), (553, 202)], "#92675e", 3)
    roof.window(472, 176, 23, 23)
    roof.beam((416, 204), (553, 204), 5)
    roof.roof_grid()
    fixtures.lantern(427, 301)
    fixtures.lantern(543, 301)
    fixtures.sign(638, 273, "tavern")
    # Long bench with exposed end grain and iron bracing.
    fixtures.poly([(319, 348), (386, 348), (392, 355), (319, 355)], "#312b30")
    fixtures.beam((323, 347), (323, 359), 5)
    fixtures.beam((382, 347), (382, 359), 5)
    fixtures.poly([(315, 346), (381, 346), (390, 351), (320, 351)], "#785846")
    fixtures.line([(315, 346), (381, 346)], "#ae8260")
    fixtures.line([(320, 350), (389, 350)], "#493633")
    for x in (320, 379):
        fixtures.draw.point((x, 347), fill="#b0a08b")
    fixtures.line([(673, 204), (673, 341), (668, 349)], "#2b2d34", 4)
    fixtures.line([(672, 204), (672, 339)], "#6c6462")
    sections = [("Timber upper floor and recessed entry", face),
                ("Clay roof, cross gable and chimney", roof)]
    glow = lantern_spill(sections, [(427, 307, 48, 42, 91), (543, 307, 46, 42, 83),
                                     (485, 354, 56, 31, 132), (370, 324, 47, 39, 46),
                                     (594, 324, 43, 36, 40)])
    return sections + [("Warm light", glow), ("Bench, sign, lamps and downpipe", fixtures)]


def apothecary():
    face, roof, shop = Paint(310), Paint(311), Paint(312)
    face.masonry(682, 179, 938, 365, FOUNDATION)
    face.plaster((690, 178, 932, 264), "#535b59")
    face.beam((690, 182), (690, 266), 7)
    face.beam((930, 182), (930, 266), 7)
    face.beam((797, 183), (797, 265), 9)
    face.beam((690, 263), (933, 263), 8)
    face.window(718, 204, 45, 39)
    face.window(836, 202, 51, 39, lit=False)
    face.masonry(831, 276, 930, 366, LIMESTONE)
    face.entry(878, 292, 363, 43, stone=True)
    face.steps(848, 366, 63, 1)
    face.window(709, 300, 96, 41, display=True)
    face.beam((696, 339), (821, 339), 7)
    face.masonry(694, 345, 830, 368, LIMESTONE)
    face.worn_edges(921, 280, 76, 14)
    face.eaves_shadow([(686, 192), (932, 192)], 18)
    face.eaves_shadow([(696, 297), (820, 297)], 17)
    face.eaves_shadow([(823, 268), (933, 268)], 13)
    roof.surface([(708, 102), (906, 102), (924, 57), (691, 57)], SHADE_SLATE, 16, 5, roof=True)
    roof.surface([(708, 102), (906, 102), (942, 189), (676, 189)], MOSS, 19, 7, roof=True)
    roof.surface([(691, 57), (708, 102), (676, 189), (675, 182)], SHADE_SLATE, 4, 7, roof=True)
    roof.surface([(906, 102), (924, 57), (944, 182), (942, 189)], SLATE, 4, 7, roof=True)
    roof.line([(708, 102), (906, 102)], "#64736e", 4)
    for x in range(713, 906, 12):
        roof.line([(x, 101), (x, 104)], "#3b484b", 2)
    roof.line([(677, 189), (941, 189)], "#282a32", 6)
    roof.line([(678, 186), (941, 186)], "#6b716a", 3)
    roof.chimney(870, 64, 23, 55)
    # Broad dormer with a low copper standing-seam hood.
    roof.plaster((755, 142, 805, 170), "#535d5c")
    roof.window(771, 145, 19, 18, lit=False)
    roof.poly([(751, 142), (761, 117), (797, 117), (810, 142)], "#46595a")
    roof.line([(762, 118), (796, 118)], "#718078", 3)
    for x in range(766, 801, 8):
        roof.line([(x, 120), (x + (x - 782) // 5, 140)], "#637470", 2)
    roof.line([(751, 142), (810, 142)], "#282f37", 4)
    roof.roof_grid()
    shop.poly([(698, 270), (810, 270), (821, 293), (690, 293)], "#394f54")
    for x in range(704, 810, 13):
        shop.line([(x, 271), (x + (x - 752) // 9, 293)], "#5d6c6b", 2)
    shop.line([(696, 271), (812, 271)], "#81867a", 2)
    shop.rect((690, 293, 821, 298), "#3a3b40")
    shop.line([(691, 295), (821, 295)], "#626c69")
    shop.sign(908, 270, "bottle")
    shop.lantern(835, 305)
    # Low bundles under the sill.
    for x, y in ((723, 356), (735, 360), (747, 355)):
        shop.poly([(x - 7, y), (x - 5, y - 7), (x + 4, y - 7), (x + 7, y),
                   (x + 5, y + 6), (x - 5, y + 6)], "#554b45")
        shop.line([(x - 4, y - 6), (x + 4, y - 6), (x + 5, y - 2)], "#807163")
        shop.line([(x - 5, y + 2), (x + 5, y + 2)], "#3d3638")
    sections = [("Plaster facade and recessed shop", face), ("Mossy slate, dormer and chimney", roof)]
    glow = lantern_spill(sections, [(835, 311, 39, 39, 75), (760, 332, 57, 40, 56)])
    return sections + [("Warm light", glow), ("Awning, trade sign, lamp and bundles", shop)]


def paving():
    ground = Paint(41)
    ground.rect((0, 0, 959, 539), "#212939")
    ground.surface([(0, 0), (959, 0), (959, 539), (0, 539)],
                   ("#303d54", "#222a3c", "#4f6078"), 73, 65)
    # A farther block leaves visible fragments of roofs above the primary row.
    ground.masonry(0, 24, 959, 154, ("#252d3e", "#222a3a", "#2e394c"))
    for left, top, right, lower in ((-20, 4, 180, 79), (189, -29, 449, 56),
                                    (464, -18, 681, 62), (728, 1, 982, 92)):
        ground.surface([(left + 12, top), (right - 12, top), (right, lower), (left, lower)],
                       ("#293244", "#222b3b", "#354255"), 20, 8, roof=True)
        ground.line([(left, lower), (right, lower)], "#242b3b", 4)
    # Slab apron and a broken gutter establish the curb and keep the lane open.
    ground.surface([(0, 344), (959, 348), (959, 391), (0, 385)],
                   ("#3b4355", "#242c3b", "#565b6a"), 48, 4)
    for x in range(0, 960, 23):
        y = 385 + round(6 * x / 960)
        if abs(x - 485) > 54:
            ground.line([(x, y), (x + 17, y)], "#67707d", 2)
        ground.line([(x - 5, y + 4), (x + 14, y + 4)], "#262c3b", 2)
    # Contact shadow follows the three footprints, with smaller pockets at the stoops.
    ground.surface([(31, 326), (279, 326), (280, 358), (24, 353)],
                   ("#3a4355", "#272e3e", "#515a6c"), 14, 4)
    ground.line([(24, 353), (280, 358)], "#4f596a", 2)
    for x, y, right in ((20, 354 - SMITH_SETBACK, 273), (278, 356, 687), (679, 366, 946)):
        ground.line([(x, y + 3), (right, y + 4)], "#202634", 9)
    for cx, cy, rx, ry in ((130, 434, 55, 10), (559, 479, 51, 11), (731, 429, 48, 9),
                           (335, 508, 69, 12), (892, 500, 45, 7), (28, 485, 32, 7)):
        for _ in range(95):
            dx, dy = ground.rng.uniform(-1, 1), ground.rng.uniform(-1, 1)
            if dx * dx + dy * dy < 0.88:
                x, y = round(cx + rx * dx), round(cy + ry * dy)
                ground.line([(x, y), (x + ground.rng.randint(1, 6), y)], ground.rng.choice(
                    ["#26354a", "#2e4057", "#384e67", "#4a627c"]))
    return ground.image


def reflections():
    paint = Paint(51)
    for cx, start, reach, width, strength in (
        (102, 355 - SMITH_SETBACK, 58, 52, 0.55), (482, 374, 118, 61, 1.0),
        (622, 355, 75, 47, 0.44),
        (751, 368, 69, 56, 0.53), (835, 364, 58, 39, 0.72), (426, 361, 74, 31, 0.45)
    ):
        for dy in range(reach):
            for dx in range(-width, width):
                distance = (dx / (width * 0.65)) ** 2 + (dy / reach) ** 2
                if distance < 1:
                    alpha = round((1 - distance) ** 3 * strength * 50)
                    if alpha:
                        paint.draw.point((cx + dx, start + dy), fill=(227, 126, 65, alpha))
        for _ in range(850):
            dy = paint.rng.randrange(reach)
            sway = paint.rng.gauss(0.0, 0.35)
            if abs(sway) > 1:
                continue
            y = start + dy
            x = round(cx + sway * width * (0.49 + dy / reach))
            decay = (1 - dy / reach) ** 1.75 * (1 - abs(sway)) ** 2 * strength
            alpha = round(paint.rng.randint(45, 198) * decay)
            if alpha > 8:
                color = (238, 154, 79, alpha) if alpha < 99 else (255, 180, 104, alpha)
                paint.line([(x, y), (x + paint.rng.randint(1, 6), y)], color)
    return paint.image


def precipitation():
    paint = Paint(52)
    for _ in range(260):
        x, y = paint.rng.randrange(960), paint.rng.randrange(540)
        length = paint.rng.randint(4, 15)
        blue = paint.rng.randint(34, 77)
        paint.line([(x + round(length * 0.28), y - length), (x, y)], (112, 159, 198, blue))
        if length > 11:
            paint.draw.point((x, y), fill=(151, 191, 214, blue + 12))
    for x, y in ((95, 472), (210, 425), (362, 446), (600, 467), (695, 499), (885, 426),
                 (768, 451), (263, 523), (539, 509), (34, 410), (919, 527), (156, 513)):
        for rx, ry, alpha in ((8, 2, 65), (4, 1, 43)):
            paint.draw.ellipse((x - rx, y - ry, x + rx, y + ry), outline=(126, 171, 204, alpha))
    return paint.image


def png_bytes(image):
    buffer = BytesIO()
    image.save(buffer, format="PNG")
    return buffer.getvalue()


def write_module(key, layers):
    combined = Image.new("RGBA", SIZE)
    for _, paint in layers:
        combined.alpha_composite(paint.image)
    x, y, right, bottom = combined.getbbox()
    crop = (x, y, right, bottom)
    combined = combined.crop(crop)
    combined.save(MODULES / f"{key}.png")
    root = Element("image", w=str(combined.width), h=str(combined.height), name=key, version="0.0.3")
    stack = SubElement(root, "stack")
    with ZipFile(MODULES / f"{key}.ora", "w") as archive:
        archive.writestr("mimetype", "image/openraster")
        for i, (label, paint) in enumerate(reversed(layers)):
            src = f"data/layer{i:02}.png"
            archive.writestr(src, png_bytes(paint.image.crop(crop)), ZIP_DEFLATED)
            SubElement(stack, "layer", name=label, src=src, x="0", y="0",
                       opacity="1.0", visibility="visible", attrib={"composite-op": "svg:src-over"})
        archive.writestr("stack.xml", tostring(root, encoding="utf-8"))
        archive.writestr("mergedimage.png", png_bytes(combined))
        thumbnail = combined.copy()
        thumbnail.thumbnail((256, 256), Image.Resampling.NEAREST)
        archive.writestr("Thumbnails/thumbnail.png", png_bytes(thumbnail))
    return x, y


def traveller():
    atlas = Image.open(HERE.parent / "traveller/idle/godot/play/n.png").convert("RGBA")
    frame = atlas.crop((0, 0, 160, 200))
    visible = frame.getbbox()
    width = round(160 * 90 / (visible[3] - visible[1]))
    height = round(200 * 90 / (visible[3] - visible[1]))
    frame = frame.resize((width, height), Image.Resampling.NEAREST)
    # Preserve the original atlas pivot at (80, 190) after the nearest resample.
    pivot = (round(width * 80 / 160), round(height * 190 / 200))
    color = frame.load()
    for py in range(height):
        for px in range(width):
            r, g, b, a = color[px, py]
            if a:
                warm = max(0.0, 1.0 - abs(px - pivot[0] - 8) / 25) * (1 - py / height)
                color[px, py] = (min(255, round(r * 0.93 + 35 * warm)),
                                 min(255, round(g * 0.9 + 26 * warm)),
                                 min(255, round(b * 0.94 + 8 * warm)), a)
    frame.save(SCENE / "traveller.png")
    return pivot, frame.getbbox()


def main():
    print("smithy offset:", write_module("smithy", smithy()))
    print("tavern offset:", write_module("tavern", tavern()))
    print("apothecary offset:", write_module("apothecary", apothecary()))
    paving().save(SCENE / "paving.png")
    reflections().save(SCENE / "reflections.png")
    precipitation().save(SCENE / "rain.png")
    print("traveller pivot and visible bounds:", traveller())


if __name__ == "__main__":
    main()
