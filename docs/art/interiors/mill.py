"""Paint the mill's stone rooms. Doors, pillars and floor edges follow the rules."""

import math
import sys

import numpy as np

from kit import HERE, NIGHT, Plate, mix, ramp, rgb
from PIL import Image

IRON = ramp("16131f", "2b2834", "46424f", "6c6873", "a19a9b")
WOOD = ramp("1b131b", "3a2526", "5e3a2b", "875433", "b98148")
BRASS = ramp("241820", "573a2c", "8a6038", "c08c4a", "f0cb7d")

# Joint, foot, tones, lit edge.
SLATE = ramp("0d1426", "131c31", "1f2b43", "253350", "2c3b59", "344663", "5d7391")
SLATE_WALL = ramp("0c1122", "121a2d", "1d273d", "222e46", "28364f", "4a5c78")
PLUM = ramp("120f22", "1c1830", "2c2743", "352e4d", "3e3657", "483f62", "776a8c")
PLUM_WALL = ramp("0f0d1e", "191529", "272239", "2d2842", "352f4b", "5e5474")
MOSSY = ramp("10131a", "191e22", "272d2f", "303737", "3a413d", "454c44", "6f7763")
MOSSY_WALL = ramp("0e1118", "161a1f", "222729", "292f30", "323837", "565d53")
SPRING = ramp("151220", "211c2b", "322c39", "3c3540", "474047", "534a4e", "857568")
SPRING_WALL = ramp("121020", "1d1929", "2b2637", "332d3e", "3d3546", "685b63")
WHEEL = ramp("10131f", "1a1e2a", "282d38", "313742", "3c434d", "474f58", "78818a")
WHEEL_WALL = ramp("100f1a", "1b1822", "2b262e", "342e35", "3f373b", "6b5b53")

LEFT, RIGHT, FOOT, FRONT = 6, 474, 64, 238


class Chamber(Plate):
    def __init__(self, seed, floor, wall, wear=None):
        super().__init__(seed)
        self.floor, self.stone = floor, wall
        patch = self.noise(seed, 46)

        def tone(x, y):
            # The way between the doors is polished. The far corners are dull.
            path = math.exp(-((x - 240 - 10 * math.sin(y * .05)) / 46) ** 2)
            ring = math.exp(-(((x - 240) / 150) ** 2 + ((y - 155) / 62) ** 2) ** 2)
            here = patch[int(min(max(y - self.top, 0), self.h - 1)), int(min(max(x - self.left, 0), self.w - 1))]
            return .12 + .42 * path + .2 * ring + .3 * here

        self.flags(-80, FOOT, 560, FRONT + 4, floor, wear or tone)
        self.wall(-80, -45, 560, FOOT, wall)

    # Architecture
    def pilaster(self, x, top=-26, w=20):
        joint, foot, *t, edge = self.stone
        self.dim(np.where(self.area(x + w, top, 7, FOOT - top), .4, 0))
        self.box(x - 1, top, w + 2, FOOT - top + 3, joint)
        for n, y in enumerate(range(top, FOOT - 4, 14)):
            c = t[n * 7 % len(t)]
            h = min(13, FOOT - 4 - y)
            self.box(x, y, w, h, c)
            self.box(x, y, 3, h, mix(c, edge, .5))
            self.box(x + w - 5, y, 5, h, mix(c, foot, .6))
            self.box(x, y, w, 1, mix(c, edge, .7))
            self.box(x + 1, y + h - 1, w - 1, 1, foot)
        self.ledge(x - 4, top - 2, w + 8, 7)
        self.ledge(x - 3, FOOT - 7, w + 6, 9)

    def ledge(self, x, y, w, h):
        joint, foot, *t, edge = self.stone
        self.box(x - 1, y - 1, w + 2, h + 2, joint)
        self.box(x, y, w, h, t[-1])
        self.box(x, y, w, 1, edge)
        self.box(x, y + 1, w, 1, mix(t[-1], edge, .4))
        self.box(x, y + h - 2, w, 2, foot)

    def cornice(self, y=-30):
        joint, foot, *t, edge = self.stone
        self.box(-80, -45, 640, y + 45, mix(joint, "07070f", .5))
        for x in range(-80, 560, 32):
            self.box(x + 2, -45, 28, y + 45, mix(t[0], joint, .55))
            self.box(x + 2, y - 4, 28, 1, mix(t[0], edge, .25))
        self.ledge(-82, y, 644, 7)
        for x in range(-76, 560, 16):
            self.box(x, y + 8, 9, 5, joint)
            self.box(x, y + 8, 8, 4, t[1])
            self.box(x, y + 8, 8, 1, mix(t[1], edge, .5))
        self.dim(np.where(self.area(-80, y + 8, 640, 6), .3, 0))

    def arch(self, x, foot, half, height, fill="0d0c19", stones=9):
        """Round arch with cut voussoirs. The opening ends at `foot`."""
        joint, low, *t, edge = self.stone
        spring = foot - height + half
        d = np.hypot(self.x - x, (self.y - spring))
        body = (self.y >= spring) & (self.y < foot)
        side = np.abs(self.x - x)
        self.paint(((d <= half + 8) & (self.y < spring)) | (body & (side <= half + 8)), joint)
        up = (d <= half + 7) & (d > half + .5) & (self.y < spring)
        angle = np.arctan2(self.y - spring, self.x - x)
        cell = np.floor((angle + math.pi) / math.pi * stones).astype(int)
        frac = (angle + math.pi) / math.pi * stones % 1
        for k in range(stones):
            m = up & (cell == k)
            c = t[(k * 3 + 1) % len(t)]
            self.paint(m, mix(c, edge, .28))
            self.paint(m & (d > half + 5.6), mix(c, edge, .8 if k < stones * .65 else .35))
            self.paint(m & (d < half + 2), mix(c, low, .7))
            self.paint(m & (frac < .09), joint)
        for y in range(spring, foot, 9):
            h = min(8, foot - y)
            for s in (-1, 1):
                u = x - half - 7 if s < 0 else x + half + 1
                c = t[(y // 9 + s) % len(t)]
                self.box(u, y, 7, h, mix(c, edge, .2))
                self.box(u, y, 7, 1, mix(c, edge, .7))
                self.box(u, y, 1, h, mix(c, edge, .5))
                self.box(u + 6, y, 1, h, low)
        hole = ((d <= half) & (self.y < spring)) | (body & (side <= half))
        if fill:
            self.paint(hole, fill)
        return hole

    def door(self, barred):
        hole = self.arch(240, 67, 17, 42, "100e1c")
        # A lit reveal gives the wall its depth.
        joint, foot, *t, edge = self.stone
        self.paint(hole & (self.x > 252) & (self.y > 40), mix(t[0], joint, .5))
        self.box(224, 35, 33, 32, "141225")
        if barred:
            for x in range(226, 257, 6):
                self.box(x, 30, 3, 37, IRON[0])
                self.box(x, 30, 2, 37, IRON[2])
                self.box(x, 30, 1, 37, IRON[3])
            for y in (40, 54):
                self.box(223, y, 35, 4, IRON[0])
                self.box(223, y, 35, 3, IRON[1])
                self.box(223, y, 35, 1, IRON[3])
        for i in range(3):
            w = 46 + i * 9
            self.box(240 - w // 2 - 1, 67 + i * 4, w + 2, 5, joint)
            self.box(240 - w // 2, 67 + i * 4, w, 3, mix(t[-1], edge, .12 + .12 * i))
            self.box(240 - w // 2, 67 + i * 4, w, 1, mix(t[-1], edge, .75))
        self.contact(244, 81, 36, 4, .3)

    def window(self, x, y, w=22, h=38, glass=("2d4a63", "4b7489", "88b3b8"), shaft=True, reach=150):
        """Arched window with iron glazing and its light on the floor."""
        joint, foot, *t, edge = self.stone
        half = w // 2
        d = np.hypot(self.x - x, self.y - (y + half))
        shape = lambda g: ((d <= half + g) & (self.y < y + half)) | \
            ((np.abs(self.x - x) <= half + g) & (self.y >= y + half) & (self.y < y + h + (g > 0)))
        self.paint(shape(5), joint)
        self.paint(shape(4), mix(t[-1], edge, .25))
        self.paint(shape(4) & (self.x > x + half), mix(t[0], foot, .4))
        self.paint(shape(1), "0f0f1c")
        pane = shape(0)
        self.paint(pane, glass[1])
        self.paint(pane & (self.x + self.y < x + y + h * .55), glass[2])
        self.paint(pane & (self.y > y + h - 11), glass[0])
        self.paint(pane & ((self.x - x) % 6 == 0), "1c2233")
        self.paint(pane & ((self.y - y) % 10 == 7), "1c2233")
        self.ledge(x - half - 7, y + h + 1, w + 14, 5)
        if shaft:
            self.beamlight(x, y + h, half, reach, glass[2])

    def beamlight(self, x, y, half, reach, c):
        """A faint shaft and the bright patch where it lands."""
        run = (self.y - y) / reach
        spine = x + (self.y - y) * .42
        wide = half + (self.y - y) * .07
        inside = (run > 0) & (run < 1)
        across = 1 - np.abs(self.x - spine) / np.maximum(1, wide)
        shaft = np.where(inside & (across > 0), np.floor(np.clip(across * 3 + self.dither, 0, 3)) / 3 * .13, 0)
        self.a = np.minimum(255, self.a + np.array(rgb(c)) * shaft[..., None]).astype(np.uint8)
        px, py = x + reach * .42 + 2, y + reach - 6
        u, v = (self.x - px) - (self.y - py) * .42, self.y - py
        patch = (np.abs(u) < half + 7) & (np.abs(v) < 16) & (np.abs(u) + np.abs(v) * .5 < half + 12)
        patch &= (np.mod(u + 100, 9) > 1.4) & (np.mod(v + 99, 12) > 1.4)
        lit = np.where(patch & (self.y > FOOT), .3, 0)
        self.a = np.minimum(255, self.a * (1 + lit[..., None]) + np.array(rgb(c)) * lit[..., None] * .3).astype(np.uint8)

    def lamp(self, x, y, c="ffb257", reach=88, glow=.75):
        """Wall lantern with a stepped pool of light."""
        self.glow(x, y + 18, reach, int(reach * .8), c, glow)
        self.box(x - 1, y - 13, 3, 5, IRON[0])
        self.box(x - 6, y - 10, 13, 2, IRON[1])
        self.box(x - 6, y - 10, 13, 1, IRON[3])
        self.box(x - 6, y - 7, 13, 17, IRON[0])
        self.box(x - 7, y - 7, 15, 3, IRON[2])
        self.box(x - 7, y - 7, 15, 1, IRON[4])
        self.box(x - 4, y - 3, 9, 10, mix(c, "a04a22", .45))
        self.box(x - 3, y - 2, 7, 8, c)
        self.box(x - 1, y - 1, 3, 6, "fff2bd")
        self.box(x + 1, y - 3, 1, 10, IRON[1])
        self.box(x - 6, y + 7, 13, 3, IRON[1])
        self.box(x - 6, y + 7, 13, 1, IRON[3])

    # Ground
    def damp(self, seed, amount=.5, level=.2, tint="16304a"):
        field = self.noise(seed, 54)
        wet = (field > level) & (self.y > FOOT + 6) & (self.y < FRONT)
        self.paint(wet, tint, amount * .3)
        self.paint(wet & (field > level + .09), tint, amount * .3)
        return wet

    def pool(self, x, y, rx, ry, seed, water=("152638", "1e3a4f", "3d6d7e")):
        """A shallow puddle that shows a little sky colour on its far side."""
        d = ((self.x - x) / rx) ** 2 + ((self.y - y) / ry) ** 2 + self.noise(seed, 18) * .55
        self.paint(d < 1.28, "0d1120", .45)
        self.paint(d < 1, water[0], .82)
        self.paint((d < .72) & (self.y < y + ry * .3), water[1], .8)
        self.paint((d < 1) & (d > .84) & (self.y > y), water[2], .8)
        streak = (d < .8) & ((self.y * 5 + (self.x + self.y * 3) // 9) % 11 == 0)
        self.paint(streak, water[2], .55)

    def moss(self, mask, colors=("24392c", "35513a", "557245"), chance=.3):
        r = np.random.default_rng(self.rng.randrange(9999))
        spots = np.argwhere(mask & (r.random(mask.shape) < chance))
        for j, i in spots:
            k = r.random()
            x, y = int(i) + self.left, int(j) + self.top
            self.box(x, y, 2 + int(k * 3), 1 + (k > .7), colors[0 if k < .5 else 1])
            if k > .82:
                self.px(x + 1, y, colors[2])

    def rubble(self, x, y, n, spread=16):
        joint, foot, *t, edge = self.floor
        for _ in range(n):
            u, v = x + int(self.rng.gauss(0, spread * .5)), y + int(self.rng.gauss(0, spread * .2))
            w, h = self.rng.randrange(4, 10), self.rng.randrange(3, 6)
            self.contact(u + w // 2 + 2, v + h, w // 2 + 2, 2, .4)
            c = self.rng.choice(t[1:])
            self.box(u, v, w, h, joint)
            self.box(u, v, w - 1, h - 1, c)
            self.box(u, v, w - 2, 1, edge)

    def ivy(self, x, y, length, spread=9, colors=("1c3230", "2c4f42", "4b7350", "7d9a5d")):
        """Hanging leaves, dark behind and lit in front."""
        r = self.rng
        for layer in range(3):
            for _ in range(length * (4 - layer) // 5):
                t = r.random()
                u = x + int(r.gauss(0, spread * (1 - t * .6) * .6))
                v = y + int(t * length)
                c = colors[layer]
                self.box(u, v, 4, 2, c)
                self.box(u + 1, v + 2, 2, 1, c)
                self.px(u, v, colors[layer + 1])

    # Edges of the room
    def channel(self, side, water=("0d1c2b", "15303f", "24505d", "5b9198"), x=None):
        """A sunken water channel, so the missing floor explains itself."""
        joint, foot, *t, edge = self.floor
        a, b = (-46, LEFT - 8) if side < 0 else (RIGHT + 8, 526)
        y0, y1 = FOOT + 8, FRONT + 2
        self.box(a, y0, b - a, y1 - y0, water[0])
        band = self.noise(91 + side, 26)
        m = self.area(a, y0, b - a, y1 - y0)
        self.paint(m & (band > -.1), water[1])
        self.paint(m & (band > .3), water[2], .6)
        for _ in range(150):
            u, v = self.rng.randrange(a + 3, b - 8), self.rng.randrange(y0 + 12, y1 - 1)
            self.box(u, v, self.rng.randrange(2, 7), 1, self.rng.choice(water[1:3]))
        # The left lip throws a shadow on the water. The north face is visible.
        self.dim(np.where(self.area(a, y0, 7, y1 - y0), .45, 0))
        self.wall(a, y0 - 1, b, y0 + 10, self.stone, 10)
        self.box(a, y0 + 9, b - a, 2, water[3])
        # Far wall of the channel and its walkway
        u0, u1 = (-80, a) if side < 0 else (b, 560)
        self.flags(u0, y0 - 8, u1, y1, self.floor, lambda *_: .12)
        self.curb(a - 6 if side < 0 else b, y0, y1)
        self.curb(b if side < 0 else a - 8, y0, y1)
        self.dim(np.where(self.area(u0, FOOT, u1 - u0, y1 - FOOT), .38, 0))

    def curb(self, x, y0, y1, w=8):
        joint, foot, *t, edge = self.floor
        y = y0
        while y < y1:
            h = min(self.rng.randrange(17, 25), y1 - y)
            c = self.rng.choice(t[1:])
            self.box(x, y, w, h, joint)
            self.box(x, y, w - 1, h - 1, c)
            self.box(x, y, w - 1, 1, edge)
            self.box(x, y, 1, h - 2, mix(c, edge, .6))
            self.box(x + w - 2, y + 1, 1, h - 2, mix(c, foot, .6))
            y += h

    def culvert(self, x, water=("2f6170", "5f9aa2", "b4dcd6")):
        """The mill race enters through the back wall."""
        self.arch(x, FOOT + 9, 11, 28, "0b0a15", 7)
        for k in range(-8, 9):
            top = FOOT - 6 + abs(k) // 3
            self.box(x + k, top, 1, FOOT + 17 - top, water[1] if k % 3 else water[0])
            if k % 4 == 0:
                self.box(x + k, top + 2, 1, 9, water[2])
        for k in range(-13, 14, 2):
            self.box(x + k, FOOT + 16 + abs(k) % 3, 3, 1, water[2])

    def front(self, stairs=True):
        """Cap stones of the near wall, its face, and the way down."""
        joint, foot, *t, edge = self.stone
        y = FRONT
        self.wall(-80, y + 14, 560, 315, self.stone, 13)
        fade = np.clip((self.y - y - 16) / 52, 0, 1) * (self.y > y + 13)
        self.dim(self.steps(fade, 5) * .78)
        x = -80
        while x < 560:
            w = self.rng.randrange(26, 42)
            c = self.rng.choice(self.floor[3:5])
            self.box(x, y, w, 14, self.floor[0])
            self.box(x, y + 1, w - 1, 9, c)
            self.box(x, y + 1, w - 2, 1, self.floor[-1])
            self.box(x, y + 2, 1, 7, mix(c, self.floor[-1], .5))
            self.box(x + 1, y + 10, w - 2, 3, mix(c, self.floor[1], .7))
            if self.rng.random() < .4:
                self.box(x + self.rng.randrange(3, w - 9), y + 5, 5, 1, mix(c, self.floor[1], .5))
            x += w
        self.dim(np.where(self.area(-80, y + 14, 640, 5), .5, 0))
        if not stairs:
            return
        self.box(204, 226, 72, 89, joint)
        for i in range(12):
            v = 226 + i * 8
            c = mix(self.floor[5], "0c0b17", min(.92, max(0, i - 1) * .1))
            self.box(212, v, 56, 8, mix(c, joint, .72))
            self.box(212, v, 56, 5, c)
            self.box(212, v, 56, 1, mix(c, self.floor[-1], max(0, .8 - i * .08)))
            self.box(212, v + 1, 7 + i % 2, 4, mix(c, joint, .28))
        for u in (204, 268):
            for k, v in enumerate(range(236, 315, 13)):
                c = mix(self.floor[4], "0c0b17", min(.85, k * .16))
                self.box(u, v, 8, 13, joint)
                self.box(u, v, 7, 12, c)
                self.box(u, v, 7, 1, mix(c, self.floor[-1], max(0, .7 - k * .14)))
                self.box(u, v, 1, 11, mix(c, self.floor[-1], .3))

    def shade(self, corner=.5):
        """Wall shadow on the floor and darker corners."""
        near = np.clip(1 - (self.y - FOOT) / 15, 0, 1) * (self.y >= FOOT)
        self.dim(self.steps(near, 3) * .42 * (self.y < FOOT + 16))
        u, v = (self.x - 240) / 320, (self.y - 140) / 190
        self.dim(self.steps(np.clip((u * u * .95 + v * v * .8 - .42) / .95, 0, 1), 7) * corner)


def _inlay(self, metal=("9a7446", "6a4d38"), worn=False):
    """A brass compass set in one round slab."""
    cx, cy, q = 240, 153, .76
    d = np.hypot(self.x - cx, (self.y - cy) / q)
    joint, foot, *t, edge = self.floor
    r = np.random.default_rng(7)
    keep = (self.noise(77, 22) < .22) if worn else np.ones(d.shape, bool)
    self.paint((d < 58) & (d > 55.5), joint, .8)
    self.paint(d < 55.5, mix(t[2], t[-1], .5), .55)
    for lo, hi in ((51, 53.6), (46, 47.4)):
        ring = (d >= lo) & (d < hi) & keep
        self.paint(ring, metal[1])
        self.paint(ring & (self.x + self.y < cx + cy + 14), metal[0])
    angle = np.arctan2((self.y - cy) / q, self.x - cx)
    for i in range(8):
        off = (angle - i * math.pi / 4 + math.pi) % (2 * math.pi) - math.pi
        size = 43 if i % 2 == 0 else 32
        half = (1 - d / size) * (.36 if i % 2 == 0 else .3) * 1.1
        ray = (d < size) & (np.abs(off) < np.maximum(half, 0)) & keep
        self.paint(ray & (off < 0), mix(metal[0], t[-1], .35))
        self.paint(ray & (off >= 0), mix(metal[1], t[0], .35))
    self.paint((d < 9) & keep, metal[1])
    self.paint((d < 7) & keep, mix(metal[0], t[-1], .3))
    self.paint((d < 3.4) & keep, metal[1])


def _mirror(self, x):
    """Tall bronze mirror. The gallery teaches the shield to reflect."""
    self.arch(x, FOOT - 2, 15, 66, "0f0d1b", 9)
    c = BRASS
    for g, k in ((13, c[1]), (12, c[3]), (11, c[2]), (10, "141a2d")):
        self.oval(x, 22, g, g + 12, k)
    d = ((self.x - x) / 9.4) ** 2 + ((self.y - 22) / 21.4) ** 2 <= 1
    self.paint(d, "2b4664")
    self.paint(d & (self.x - x + (self.y - 22) * .6 < -2), "41678a")
    band = self.x - x + (self.y - 22) * .6
    self.paint(d & (band > -7) & (band < -4), "8fc0d2")
    self.paint(d & (band > 5) & (band < 6.2), "5f8fae")
    self.box(x - 12, 48, 25, 6, c[0])
    self.box(x - 11, 48, 23, 4, c[2])
    self.box(x - 11, 48, 23, 1, c[4])
    self.glow(x + 6, FOOT + 28, 44, 24, "7fb4d8", .5)


def _column(self, x, y, h=92, w=20):
    """Free standing column. (x, y) is the middle of its foot."""
    joint, foot, *t, edge = self.stone
    self.cast(x - w // 2 - 2, y + 3, w + 4, 9, 34, .42)
    self.contact(x, y + 2, w // 2 + 7, 5, .5)
    for k in range(8):
        self.box(x - w // 2 - 4 + k // 4, y + 3 - k, w + 8 - k // 4 * 2, 1, foot if k < 3 else t[-1] if k < 7 else edge)
    top = y - h
    for i in range(w):
        u = i / (w - 1)
        c = mix(t[-1], edge, .55) if .1 < u < .26 else t[-1] if u < .45 else t[2] if u < .7 else t[0] if u < .88 else foot
        self.box(x - w // 2 + i, top, 1, h - 4, c)
    self.box(x - w // 2 - 1, top, 1, h - 4, joint)
    self.box(x + w // 2, top, 1, h - 4, joint)
    for v in range(top + 24, y - 8, 23):
        self.box(x - w // 2, v, w, 1, joint)
        self.box(x - w // 2, v + 1, w - 6, 1, mix(t[-1], edge, .5))
    for k in range(9):
        self.box(x - w // 2 - k // 2 - 1, top + 6 - k, w + 2 * (k // 2) + 2, 1, edge if k == 8 else t[-1] if k > 2 else foot)
    self.dim(np.where(self.area(x - w // 2, top + 7, w, 5), .4, 0))


def _colonnade(self, side):
    """A lower aisle behind a row of columns."""
    a, b = (-80, LEFT - 4) if side < 0 else (RIGHT + 4, 560)
    m = self.area(a, FOOT, b - a, FRONT - FOOT)
    self.flags(a, FOOT, b, FRONT + 2, self.floor, lambda *_: .2)
    self.curb(LEFT - 8 if side < 0 else RIGHT, FOOT + 2, FRONT + 2)
    self.dim(np.where(m, .3, 0))
    self.dim(np.where(m & (np.abs(self.x - 240) > 296), .35, 0))
    for u in (-22, 502):
        if (u < 0) == (side < 0):
            for y in (146, 236):
                self.column(u, y, 78)


def _soil(self, side):
    """The outer wall gave way. Earth and roots fill the old aisle."""
    edge = self.noise(120 + side, 30) * 16 + self.noise(9, 9) * 5
    reach = (LEFT + 8 - self.x) if side < 0 else (self.x - RIGHT + 8)
    depth = reach + edge
    zone = (self.y > FOOT - 34 + np.abs(self.x - 240) * .02) & (self.y < FRONT)
    bank = lambda k: zone & (depth > k + np.clip(FOOT + 14 - self.y, 0, 60) * .6)
    self.dim(np.where(bank(-7), .4, 0))
    for k, c in ((0, "17131a"), (2, "2c2320"), (9, "3a2c24"), (20, "463528"), (38, "332822"), (58, "221b1c")):
        self.paint(bank(k), c)
    # The upper left of every step catches light.
    lit = bank(9) & ~np.roll(bank(9), 1, 0)
    self.paint(lit, "6a5138")
    lit = bank(20) & ~np.roll(bank(20), 1, 0)
    self.paint(lit, "7a6040")
    r = self.rng
    for _ in range(46):
        x, y = r.randrange(-80, 0) if side < 0 else r.randrange(484, 556), r.randrange(FOOT - 20, FRONT - 6)
        w = r.randrange(4, 11)
        if not bank(6)[y - self.top, x - self.left]:
            continue
        c = r.choice(self.floor[2:6])
        self.box(x, y, w, w // 2 + 1, "14121a")
        self.box(x, y, w - 1, w // 2, c)
        self.box(x, y, w - 2, 1, self.floor[-1])
    for i in range(7):
        x, y = (-70, FOOT - 20 + i * 27) if side < 0 else (552, FOOT - 24 + i * 27)
        self.root(x, y, -side, 66 + r.randrange(34))
    self.moss(bank(-4) & ~bank(3), ("2c4530", "46683c", "7f9a4f"), .22)
    for i in range(9):
        self.fern((LEFT if side < 0 else RIGHT) + r.randrange(-18, 10) * (1 if side < 0 else -1), 84 + i * 18, 5)


def _root(self, x, y, way, length):
    r = self.rng
    v, a = y, r.uniform(-.1, .5)
    path = []
    for i in range(length):
        a += r.uniform(-.16, .16)
        a = max(-.7, min(.9, a))
        v += a * .7
        path.append((x + way * i, int(v), max(1, int(7 * (1 - i / length) + 1))))
    for u, w, n in path:
        self.box(u, w + n // 2 + 1, 2, 3, "15121a")
    for u, w, n in path:
        self.box(u, w - n // 2, 1, n + 1, "2a1f1d")
        self.box(u, w - n // 2, 1, max(1, n - 1), "5b4431" if u % 9 else "4a3729")
        self.box(u, w - n // 2, 1, max(1, n // 3), "8f7048")
    if length > 34:
        u, w, _ = path[length // 2]
        self.root(u, w, way, length // 3)


def _fern(self, x, y, blades=7):
    r = self.rng
    self.contact(x + 3, y, 10, 3, .4)
    for k in range(blades):
        a, h = x + r.randrange(-12, 13), y - r.randrange(7, 20)
        c = r.choice(("2f5140", "3f6846", "587f4c"))
        for i in range(9):
            t = i / 8
            u, v = round(x + (a - x) * t), round(y + (h - y) * (1 - (1 - t) ** 2))
            self.box(u - 1, v, 3 if 1 < i < 7 else 2, 1, c)
            if i % 3 == 2:
                self.px(u, v - 1, "95ae62")


def _wheel(self):
    """The great bronze wheel stands in the wall above the spring."""
    cx, cy = 240, 20
    joint, foot, *t, edge = self.stone
    d = np.hypot(self.x - cx, self.y - cy)
    up = self.y < FOOT
    self.paint((d < 62) & up, joint)
    n = np.floor((np.arctan2(self.y - cy, self.x - cx) + math.pi) / math.tau * 28)
    f = (np.arctan2(self.y - cy, self.x - cx) + math.pi) / math.tau * 28 % 1
    stone = (d < 61) & (d > 51) & up
    for k in range(28):
        c = mix(t[k * 5 % len(t)], edge, .25)
        self.paint(stone & (n == k), c)
    self.paint(stone & (d > 59) & (self.x + self.y < cx + cy), edge)
    self.paint(stone & (f < .08), joint)
    self.paint((d < 51) & up, "0f1322")
    self.paint((d < 51) & up & (self.y > cy + 18), "142234")
    for lo, hi, c in ((40, 48, 0), (41, 47, 2), (44.5, 47, 3), (33, 36, 0), (33.6, 35.4, 2)):
        self.paint((d >= lo) & (d < hi) & up, BRASS[c])
    self.paint((d >= 45.6) & (d < 47) & (self.x + self.y < cx + cy - 8), BRASS[4])
    for i in range(16):
        a = i * math.pi / 8
        u, v = cx + 42 * math.cos(a), cy + 42 * math.sin(a)
        self.line(cx, cy, round(u), round(v), 5, BRASS[0])
        self.line(cx, cy, round(u), round(v), 3, BRASS[2])
        self.line(cx, cy - 1, round(u), round(v) - 1, 1, BRASS[3])
        u, v = round(cx + 50 * math.cos(a)), round(cy + 50 * math.sin(a))
        if v < FOOT - 4:
            self.box(u - 4, v - 3, 9, 7, BRASS[0])
            self.box(u - 3, v - 2, 7, 5, BRASS[2])
            self.box(u - 3, v - 2, 7, 1, BRASS[4])
    for g, c in ((14, 0), (12, 3), (10, 2), (7, 0), (5, 1)):
        self.oval(cx, cy, g, g, BRASS[c])
    self.paint((d < 12) & (d > 10) & (self.x + self.y < cx + cy - 4), BRASS[4])


def _basin(self):
    joint, foot, *t, edge = self.floor
    self.contact(246, 78, 78, 11, .4)
    for g, c in ((0, joint), (1, t[-1]), (4, foot)):
        self.oval(240, 71, 72 - g, 13 - g, c)
    self.paint(self.disc(240, 71, 71, 12) & ~self.disc(241, 72, 70, 11), edge)
    self.oval(240, 71, 66, 9, "17303f")
    self.oval(240, 70, 58, 6, "24505f")
    # The worn brass lip marks the altar in the middle of the floor.
    self.contact(244, 133, 40, 15, .3)
    for rx, ry, c in ((36, 14, joint), (35, 13, BRASS[1]), (34, 12, BRASS[2]), (30, 10, BRASS[0]), (28, 9, "142836")):
        self.oval(240, 131 - (ry in (12, 13)), rx, ry, c)
    self.paint(self.disc(240, 130, 34, 12) & ~self.disc(241, 131, 33, 11), BRASS[4])


def _stores(self, a, b):
    """Raised plank stage with sacks and spare gear beside the wheel floor."""
    self.planks(a, FOOT + 2, b, FRONT + 2, ramp("15111a", "241a20", "33262a", "3b2c2c", "453430", "7a5a42"), 11)
    left = a < 0
    x = b - 2 if left else a - 4
    self.beam(x, FOOT + 2, 7, FRONT - FOOT, WOOD, (6, 80, 150))
    self.dim(np.where(self.area(a, FOOT, b - a, FRONT - FOOT), .22, 0))
    if left:
        for u, v in ((-58, 226), (-34, 230), (-48, 212)):
            self.sack(u, v)
        self.gear(-44, 96, 26)
        self.keg(-20, 128)
    else:
        self.gear(522, 104, 20)
        for u, v in ((502, 228), (528, 232), (516, 212)):
            self.sack(u, v)
        self.keg(540, 170)
        self.keg(516, 164)


def _sack(self, x, y):
    self.contact(x + 4, y, 17, 5, .5)
    for j in range(26):
        t = j / 25
        w = int(12 * math.sqrt(max(0, 1 - (1.6 * t - .75) ** 2 * .55))) - (3 if j < 3 else 0)
        for i in range(-w, w + 1):
            u = i / max(1, w)
            c = "3a2f30" if abs(u) > .93 or j == 25 else "cbb58c" if u < -.4 and j < 14 else "a88f69" if u < .25 else "7c674f" if u < .7 else "584740"
            self.px(x + i, y - 25 + j, c)
    self.box(x - 4, y - 28, 8, 4, "8a7355")
    self.box(x - 5, y - 25, 10, 2, "4a3a35")
    self.box(x - 3, y - 13, 6, 5, "6d5a49")


def _keg(self, x, y, h=30):
    self.contact(x + 4, y, 17, 5, .5)
    for j in range(h):
        w = 11 + int(2.6 * math.sin(math.pi * j / h))
        for i in range(-w, w + 1):
            u = i / w
            hoop = j in (5, 6, h - 7, h - 6)
            pal = ("8d8890", "5a5662", "393643") if hoop else ("b0733f", "7f4b2d", "4c2c25")
            c = "1b131b" if abs(i) == w else pal[0] if u < -.35 else pal[1] if u < .4 else pal[2]
            if not hoop and i % 5 == 0 and abs(i) < w:
                c = mix(c, "1b131b", .4)
            self.px(x + i, y - h + j, c)
    self.oval(x, y - h, 11, 4, "1b131b")
    self.oval(x, y - h, 10, 3, "a26a3d")
    self.oval(x + 1, y - h + 1, 8, 2, "5b3728")


def _gear(self, x, y, r):
    """A spare cog leans on the wall."""
    self.contact(x + 6, y + r + 2, r + 4, 5, .45)
    d = np.hypot(self.x - x, self.y - y)
    a = np.arctan2(self.y - y, self.x - x)
    teeth = (np.sin(a * 14) > 0) & (d < r + 4)
    self.paint((d < r + 1) | teeth & (d < r + 5), WOOD[0])
    self.paint((d < r) | teeth, WOOD[2])
    self.paint(((d < r) | teeth) & (self.x + self.y < x + y - 6), WOOD[3])
    self.paint((d < r - 1) & (d > r - 3) & (self.x + self.y < x + y), WOOD[4])
    self.paint(d < r - 7, "15121c")
    for i in range(3):
        u, v = (r - 5) * math.cos(i * math.pi / 3 + .3), (r - 5) * math.sin(i * math.pi / 3 + .3)
        self.line(round(x - u), round(y - v), round(x + u), round(y + v), 5, WOOD[0])
        self.line(round(x - u), round(y - v), round(x + u), round(y + v), 3, WOOD[3])
    self.oval(x, y, 5, 5, IRON[0])
    self.oval(x, y, 4, 4, IRON[2])
    self.px(x - 2, y - 2, IRON[4])


def _stairwell(self):
    """West way back to the cellar, at the rules' door line."""
    joint, foot, *t, edge = self.stone
    self.box(-80, 118, 112, 66, joint)
    self.wall(-80, 120, 24, 136, self.stone, 8)
    for i in range(9):
        x = 18 - i * 11
        c = mix(self.floor[5], "0c0b17", min(.9, i * .12))
        self.box(x, 134, 11, 46, mix(c, joint, .7))
        self.box(x + 1, 134, 9, 46, c)
        self.box(x + 9, 134, 1, 46, mix(c, self.floor[-1], max(0, .8 - i * .1)))
    self.curb(24, 116, 134)
    self.curb(24, 180, 194)
    self.box(-80, 180, 106, 5, joint)
    for x in range(-80, 26, 22):
        self.box(x, 181, 21, 8, t[2])
        self.box(x, 181, 21, 1, edge)


def vault():
    p = Chamber(37, SLATE, SLATE_WALL)
    p.damp(5, .55, .16)
    p.moss((p.y > FOOT + 8) & (p.y < FRONT) & (np.abs(p.x - 240) > 170) & (p.a[..., 1] < 22), chance=.1)
    p.cornice()
    for side in (-1, 1):
        p.channel(side)
    for x in (-64, 74, 174, 286, 386, 524):
        p.pilaster(x)
    p.culvert(-24)
    p.culvert(504)
    p.door(False)
    p.window(134, -12, reach=148)
    p.window(346, -12, shaft=False)
    p.pool(96, 188, 33, 9, 8)
    p.pool(402, 112, 22, 6, 9)
    p.rubble(438, 88, 7)
    p.rubble(50, 226, 5, 12)
    p.front()
    p.shade()
    p.lamp(42, 18, reach=112)
    p.lamp(438, 18, reach=112)
    p.ivy(36, FRONT + 2, 30, 14)
    p.ivy(452, FRONT + 1, 34, 13)
    p.ivy(-68, -20, 50, 10)
    p.ivy(538, -24, 62, 11)
    return p


def gallery():
    p = Chamber(61, PLUM, PLUM_WALL)
    p.damp(15, .4, .3, "2a1c40")
    p.inlay()
    p.cornice()
    for x in (-64, 74, 174, 286, 386, 524):
        p.pilaster(x)
    for side in (-1, 1):
        p.colonnade(side)
    p.door(True)
    for x in (134, 346):
        p.mirror(x)
    p.window(42, -16, h=34, glass=("2b3f63", "4a6c94", "8db4cc"), reach=136)
    p.window(438, -16, h=34, glass=("2b3f63", "4a6c94", "8db4cc"), shaft=False)
    p.front()
    p.shade()
    p.lamp(230 - 26, 26, "86c9e8", 92, .6)
    p.lamp(250 + 26, 26, "86c9e8", 92, .6)
    p.rubble(446, 226, 6)
    p.ivy(-72, -20, 40, 8, ("1c2436", "2c3f4c", "46635c", "6f8a72"))
    return p


def roots():
    p = Chamber(83, MOSSY, MOSSY_WALL)
    p.damp(25, .5, .22, "1a3526")
    p.inlay(("4d4838", "3a382f"), worn=True)
    p.moss((p.y > FOOT + 8) & (p.y < FRONT) & (np.abs(p.x - 240) > 110) & (p.a[..., 1] < 27), chance=.16)
    p.cornice()
    for x in (-64, 74, 174, 286, 386, 524):
        p.pilaster(x)
    for side in (-1, 1):
        p.soil(side)
    p.door(True)
    p.window(134, -12, glass=("2f4f45", "55805e", "a3bd82"), reach=148)
    p.window(346, -12, glass=("2f4f45", "55805e", "a3bd82"), shaft=False)
    p.front()
    p.shade()
    p.lamp(42, 18, "f0b45c", 96, .55)
    p.rubble(444, 92, 8)
    p.rubble(40, 224, 5, 10)
    for x, n in ((74, 60), (180, 40), (300, 46), (392, 74), (530, 80), (-60, 66)):
        p.ivy(x, -18, n, 10)
    for x in (60, 160, 330, 440):
        p.ivy(x, FRONT + 1, 26 + x % 13, 15)
    return p


def spring():
    p = Chamber(515, SPRING, SPRING_WALL)
    p.damp(35, .45, .24, "1d3444")
    p.cornice()
    for x in (-64, 74, 386, 524):
        p.pilaster(x)
    for side in (-1, 1):
        p.channel(side, ("10212f", "1b3d49", "2f6b70", "85c0b6"))
    glass = ("33566e", "5f93a2", "b4dcd2")
    for x in (24, 134, 346, 456):
        p.window(x, -14, h=36, glass=glass, shaft=x in (24, 134, 346), reach=140)
    p.culvert(-24)
    p.culvert(504)
    p.wheel()
    p.basin()
    p.front()
    p.shade(.4)
    for side in (-1, 1):
        for i in range(9):
            p.fern(240 + side * (222 + p.rng.randrange(18)), 90 + i * 18)
    for x, n in ((-60, 60), (76, 50), (392, 44), (530, 70)):
        p.ivy(x, -18, n, 9)
    for x in (30, 150, 340, 456):
        p.ivy(x, FRONT + 1, 24 + x % 11, 14)
    return p


def cache():
    p = Chamber(558, WHEEL, WHEEL_WALL)
    p.damp(45, .5, .2, "173142")
    p.cornice()
    for x in (-58, 58, 366, 470, 540):
        p.beam(x - 7, -24, 15, 92, WOOD, (3, 40, 80))
    p.beam(-80, -26, 640, 13, WOOD, (30, 134, 294, 462, 584))
    # The race runs along the wall behind the three wheels.
    p.box(66, 40, 296, 26, "12131f")
    p.wall(68, 42, 360, 58, WHEEL_WALL, 9)
    p.beam(64, 55, 300, 12, WOOD, (4, 60, 155, 250, 288))
    for x in (128, 223, 318):
        p.box(x - 20, 50, 40, 80, IRON[0])
        p.wall(x - 18, 60, x + 18, 128, WHEEL_WALL, 10)
        p.box(x - 14, 62, 28, 66, "10111c")
        p.beam(x - 20, 58, 6, 72, WOOD)
        p.beam(x + 14, 58, 6, 72, WOOD)
        p.beam(x - 24, 54, 48, 9, WOOD, (3, 39))
        p.contact(x + 6, 146, 40, 9, .3)
        p.oval(x, 144, 37, 9, "12131f")
        p.oval(x, 143, 36, 8, WHEEL[5])
        p.oval(x, 143, 33, 6, "0e1a26")
        p.oval(x, 144, 31, 5, "1b3a48")
    for a, b in ((-80, LEFT - 6), (RIGHT + 6, 560)):
        p.stores(a, b)
    p.stairwell()
    p.front(False)
    p.shade()
    p.lamp(24, 30, reach=118)
    p.lamp(424, 30, reach=118)
    return p


def source(name):
    return np.array(Image.open(HERE / f"source/{name}.png").convert("RGB"))


ENTRY = ramp("1b1822", "271f28", "352a2f", "3d3033", "463638", "503f3e", "7c665c")
ENTRY_WALL = ramp("11111c", "1a1a28", "272836", "2e2f3e", "363747", "545668")
CELLAR = ramp("201c22", "2c272d", "443e44", "4c454a", "565054", "615a5c", "8b8180")
CELLAR_WALL = ramp("17141b", "221e25", "332e35", "3b353b", "443d42", "6c6263")


def roof(p, holes):
    """Rafters and split shingles above the old top beam."""
    r = p.rng
    p.box(-80, -45, 640, 52, "0c0b14")
    for n, y in enumerate(range(-45, 6, 8)):
        x = -80 - n % 2 * 9
        while x < 560:
            w = r.randrange(12, 24)
            c = r.choice(("231c25", "2a2129", "31262b"))
            p.box(x, y, w - 1, 7, c)
            p.box(x, y, w - 2, 1, mix(c, "7c6152", .3))
            p.box(x, y + 6, w - 1, 1, "14111a")
            x += w
    for x, w in holes:
        # Broken shingles show the sky the shafts fall from.
        for y in range(-40, 7):
            row = (y + 45) // 8
            half = w * (.5 - .035 * (6 - row) + .12 * ((row * 7 + x) % 5 - 2) / 2)
            c = x - (row * 8 - 48) * .3 + (row * 5 + x) % 7 - 3
            p.box(int(c - half) - 1, y, int(half * 2) + 3, 1, "120f18")
            p.box(int(c - half), y, int(half * 2), 1, "a9cbe0" if y > -12 else "7fa5c2")
            if (y + 45) % 8 == 0:
                p.box(int(c - half), y, int(half * 2), 1, "4f6f88")
    for x in range(-70, 560, 74):
        p.beam(x, -45, 11, 52, WOOD)


def entry():
    p = Plate(21)
    old = source("entry")
    dark = lambda x, y: .1 + .5 * max(0, 1 - abs(x - 240) / 330)
    p.planks(-80, 81, 560, 234, ENTRY, 9, 0, (40, 90), dark)
    p.wall(-80, 6, 560, 81, ENTRY_WALL, 11)
    roof(p, ((186, 32), (302, 13), (384, 40)))
    # Keep the painted machinery. Its boards end where a plank ends.
    keep = np.zeros(old.shape[:2], bool)
    for y in range(17, 234):
        a = 42 if y < 82 else 43 + (y // 9 * 7) % 5
        keep[y, a:480 - a] = True
    # Lift the old vignette out of the outer boards.
    gain = 1 + .3 * np.clip((66 - np.minimum(np.arange(480), 479 - np.arange(480))) / 26, 0, 1)
    art = old * gain[None, :, None]
    # The outer boards were painted violet. Bring them back to the new wood.
    out = np.clip((92 - np.minimum(np.arange(480), 479 - np.arange(480))) / 44, 0, 1)
    out = np.floor(out * 5) / 5 * .8
    wood = p.a[130:270, 80:560].astype(float).mean((0, 1))
    floor = art[82:234]
    warm = floor.mean(2, keepdims=True) * wood / wood.mean()
    art[82:234] = floor + (warm - floor) * out[None, :, None]
    p.paste(np.clip(art, 0, 255).astype(np.uint8), (0, 0), mask=keep)
    p.beam(-80, 3, 640, 15, WOOD, (40, 112, 268, 356, 512, 590))
    for x, w in ((186, 40), (302, 17), (384, 48)):
        p.paste(old, (int(x - w / 2 - 2), 5), (int(x - w / 2 - 2), 5, w + 4, 14))
    p.beam(-80, 71, 122, 10, WOOD, (8, 60))
    p.beam(438, 71, 122, 10, WOOD, (54, 106))
    for x in (-66, -18, 34, 434, 486, 540):
        p.beam(x, 17, 12, 66, WOOD, (54,))
    for x, way in ((-54, 1), (-18, -1), (498, 1), (540, -1)):
        p.line(x + (0 if way > 0 else 0), 40, x + way * 20, 20, 7, WOOD[0])
        p.line(x, 39, x + way * 20, 19, 5, WOOD[2])
        p.line(x, 37, x + way * 20, 17, 1, WOOD[4])
    # Loft ladder, grain store and a cart wheel fill the side bays.
    p.ladder(-52, 18, 126)
    for u, v in ((8, 124), (-12, 130), (24, 132), (4, 112), (14, 142)):
        p.sack(u, v)
    p.keg(-62, 176)
    p.keg(-40, 180)
    p.keg(-52, 192)
    p.crate(-26, 200)
    p.crate(-60, 226)
    p.sack(-6, 226)
    p.sack(18, 230)
    p.gear(516, 112, 27)
    p.sack(466, 128)
    p.sack(484, 134)
    p.keg(546, 172)
    p.keg(524, 178)
    p.crate(476, 186)
    p.crate(500, 194)
    p.crate(486, 162)
    p.sack(546, 224)
    p.sack(528, 230)
    p.sack(470, 230)
    p.lumber(490, 226)
    for x, n in ((-70, 46), (-14, 34), (492, 38), (548, 56)):
        p.ivy(x, 17, n, 9, ("27332f", "3d5442", "5b7a50", "86a062"))
    sill(p, 214, 52, ENTRY)
    dusk(p, .62)
    return p


def sill(p, door, width, floor, y=234):
    """Front beam, the wall below it and the doorstep."""
    p.wall(-80, y + 12, 560, 315, ENTRY_WALL if floor is ENTRY else CELLAR_WALL, 12)
    fade = np.clip((p.y - y - 14) / 50, 0, 1) * (p.y > y + 11)
    p.dim(p.steps(fade, 5) * .8)
    p.beam(-80, y, 640, 13, WOOD, (30, 130, 420, 520, 610))
    p.dim(np.where(p.area(-80, y + 13, 640, 5), .5, 0))
    p.box(door - 2, y - 5, width + 4, 86, "14121b")
    for i in range(9):
        c = mix("77695f", "0e0c15", min(.93, i * .13))
        p.box(door, y - 4 + i * 9, width, 8, mix(c, "0e0c15", .5))
        p.box(door, y - 4 + i * 9, width, 5, c)
        p.box(door, y - 4 + i * 9, width, 1, mix(c, "c9b79c", max(0, .6 - i * .08)))


def dusk(p, corner, y0=80):
    near = np.clip(1 - (p.y - y0) / 14, 0, 1) * (p.y >= y0) * (np.abs(p.x - 240) > 198)
    p.dim(p.steps(near, 3) * .4)
    u, v = (p.x - 240) / 320, (p.y - 140) / 190
    p.dim(p.steps(np.clip((u * u * 1.05 + v * v * .7 - .38) / .95, 0, 1), 8) * corner)


def cellar():
    p = Plate(29)
    old = source("cellar")
    pick = lambda x, y, w, h, to=None: p.paste(old, to or (x, y), (x, y, w, h))
    wear = lambda x, y: .3 + .35 * math.exp(-((x - 111) / 40) ** 2) + .4 * math.exp(-((x - 335) / 50) ** 2 - ((y - 140) / 70) ** 2)
    p.flags(-80, 80, 560, 236, CELLAR, wear)
    p.floor = CELLAR
    p.stone = CELLAR_WALL
    p.damp(65, .5, .1, "2a3444")
    p.moss((p.y > 90) & (p.y < 234) & (np.abs(p.x - 230) < 100) & (p.a[..., 1] < 32), chance=.12)
    p.wall(-80, -45, 560, 80, CELLAR_WALL)
    # Upper vault: ribs, relieving arches and one barred light over the race.
    p.cornice(-32)
    for x in (-40, 60, 140, 420, 520):
        p.arch(x, 6, 24, 24, None, 11)
    p.beam(-80, 5, 640, 13, WOOD, (30, 118, 210, 270, 356, 512, 610))
    p.beam(-80, 68, 640, 12, WOOD, (30, 140, 344, 512, 600))
    for x in (-62, 40, 116, 304, 412, 474, 540):
        p.beam(x, 17, 13, 62, WOOD, (50,))
    for x, way in ((52, 1), (412, -1), (-50, 1), (474, -1), (540, -1), (116, -1), (316, 1)):
        p.line(x, 40, x + way * 22, 19, 8, WOOD[0])
        p.line(x, 39, x + way * 22, 18, 6, WOOD[2])
        p.line(x, 37, x + way * 22, 16, 2, WOOD[3])
    gate = np.zeros(old.shape[:2], bool)
    yy, xx = np.mgrid[0:270, 0:480]
    gate[(np.hypot(xx - 240, (yy - 46) * 1.02) < 41) & (yy < 47)] = True
    gate[(np.abs(xx - 240) < 41) & (yy >= 46) & (yy < 79)] = True
    p.paste(old, (0, 0), mask=gate)
    # Keep the race and its stone lips where the lift works.
    p.dim(np.where(p.area(303, 84, 8, 150), .3, 0))
    pick(179, 76, 124, 160)
    p.arch(358, 79, 20, 54, "100e19")
    p.paint(p.area(371, 44, 7, 35), "231f2a")
    for i in range(4):
        w = 48 + i * 6
        p.box(358 - w // 2 - 1, 79 + i * 5, w + 2, 6, CELLAR[0])
        p.box(358 - w // 2, 79 + i * 5, w, 4, mix(CELLAR[5], CELLAR[6], i * .15))
        p.box(358 - w // 2, 79 + i * 5, w, 1, mix(CELLAR[6], "c0b2a4", .2 + i * .1))
    p.contact(364, 101, 38, 4, .3)
    for x, base in ((116, 114), (139, 137)):
        pick(x, 111, 7, 84)
        pick(base, 194, 12, 7)
    plinth(p)
    p.crate(71, 117)
    p.crate(412, 233)
    # West: the cask store. East: a thick wall and the pit wheel behind it.
    for y in (126, 160, 194, 228):
        p.cask(20, y)
        p.cask(-18, y + 3)
        p.cask(-58, y)
    pitwheel(p)
    sill(p, 85, 53, CELLAR, 235)
    dusk(p, .55, 80)
    p.lamp(144, 26, "ff9c45", 96, .62)
    p.lamp(296, 26, "ff9c45", 96, .62)
    p.lamp(8, 28, "ff9c45", 80, .55)
    return p


def plinth(p):
    p.contact(372, 161, 34, 7, .5)
    p.cast(345, 160, 47, 12, 18, .3)
    joint, foot, *t, edge = CELLAR
    p.box(344, 124, 49, 37, "17131a")
    p.box(347, 146, 43, 14, t[0])
    p.box(347, 146, 43, 4, foot)
    for x in range(351, 388, 9):
        p.box(x, 151, 6, 7, foot)
        p.box(x, 157, 6, 1, t[2])
    p.box(345, 125, 47, 22, "8c7254")
    p.box(345, 125, 47, 1, "d8bd8c")
    p.box(345, 126, 1, 20, "b99c70")
    p.box(345, 143, 47, 3, "5d4a3c")
    p.box(349, 128, 39, 13, "6d2f35")
    p.box(349, 128, 39, 1, "a9544a")
    p.box(350, 139, 37, 1, "c08c4a")


def pitwheel(p):
    """The secret opening is drawn at x 429, so solid stone must stand here."""
    p.box(438, 80, 122, 156, "0f0d15")
    p.wall(470, 80, 560, 236, CELLAR_WALL, 12)
    p.dim(np.where(p.area(470, 80, 90, 156), .35, 0))
    p.box(474, 96, 86, 126, "0c0b13")
    p.gear(522, 156, 44)
    p.beam(520, 148, 40, 17, WOOD, (8, 30))
    y = 80
    while y < 236:
        h = min(p.rng.randrange(17, 24), 236 - y)
        for x, w in ((434, 20), (454, 19)):
            c = p.rng.choice(CELLAR[2:5])
            p.box(x, y, w, h, CELLAR[0])
            p.box(x, y, w - 1, h - 1, c)
            p.box(x, y, w - 1, 1, CELLAR[6])
            p.box(x, y, 1, h - 2, mix(c, CELLAR[6], .5))
            p.box(x + 3, y + h - 4, w - 6, 1, mix(c, CELLAR[1], .5))
        y += h
    p.dim(np.where(p.area(473, 80, 8, 156), .5, 0))


def _ladder(self, x, y0, y1):
    self.dim(np.where((np.abs(self.x - x - 16 - (self.y - y0) * .1) < 3) & (self.y > y0) & (self.y < y1), .4, 0))
    for y in range(y0 + 6, y1 - 4, 11):
        self.box(x - 8, y, 18, 4, WOOD[0])
        self.box(x - 8, y, 18, 2, WOOD[3])
    self.beam(x - 11, y0, 5, y1 - y0, WOOD)
    self.beam(x + 9, y0, 5, y1 - y0, WOOD)


def _crate(self, x, y, w=36, h=26):
    """A crate with a visible lid. (x, y) is the middle of its foot."""
    a, lid = x - w // 2, 14
    self.contact(x + 5, y, w // 2 + 5, 5, .5)
    self.cast(a, y, w, 12, 12, .32)
    self.box(a - 1, y - h - lid, w + 2, h + lid + 1, WOOD[0])
    for k in range(3):
        self.box(a, y - h - lid + 1 + k * 4 + k // 2, w, 4, ("c08a4f", "ad7843", "9c6a3c")[k])
        self.box(a, y - h - lid + 1 + k * 4 + k // 2, w, 1, "dcab6a")
    for i in range(0, w, 7):
        c = ("774a2f", "6b412b", "7e5033")[i // 7 % 3]
        self.box(a + i, y - h + 1, min(6, w - i), h - 2, c)
        self.box(a + i, y - h + 1, 1, h - 2, mix(c, "c08a4f", .35))
    self.dim(np.where(self.area(a, y - h, w, 3), .45, 0))
    self.line(a + 5, y - h + 5, a + w - 6, y - 6, 6, WOOD[0])
    self.line(a + 5, y - h + 5, a + w - 6, y - 6, 4, "94602f")
    self.line(a + 6, y - h + 4, a + w - 5, y - 7, 1, "cf9a5b")
    for v in (y - h + 1, y - 6):
        self.box(a, v, w, 5, WOOD[0])
        self.box(a, v, w, 4, "94602f")
        self.box(a, v, w, 1, "cf9a5b")
        self.box(a + 2, v + 2, 1, 1, WOOD[0])
        self.box(a + w - 3, v + 2, 1, 1, WOOD[0])


def _cask(self, x, y, r=17):
    """A barrel on its side in a wooden cradle."""
    self.contact(x + 5, y, r + 6, 6, .5)
    d = np.hypot(self.x - x, (self.y - (y - r)) * 1.02)
    self.box(x - r - 2, y - 7, 2 * r + 5, 7, WOOD[0])
    self.box(x - r - 1, y - 6, 2 * r + 3, 4, WOOD[2])
    self.box(x - r - 1, y - 6, 2 * r + 3, 1, WOOD[4])
    self.paint(d < r + 1, WOOD[0])
    self.paint(d < r, IRON[2])
    self.paint((d < r) & (self.x - x + self.y - y + r < -9), IRON[3])
    self.paint(d < r - 2, WOOD[0])
    for i in range(-r + 3, r - 2, 6):
        m = (d < r - 3) & (self.x - x >= i) & (self.x - x < i + 5)
        c = mix("8d5834", "5a3728", (i + r) / (2 * r))
        self.paint(m, c)
        self.paint(m & (self.x - x == i), mix(c, "cb8f55", .5))
    self.paint((d < r - 3) & (self.y > y - r + 7), WOOD[0], .28)
    self.box(x - r + 5, y - r - 3, 2 * r - 9, 5, WOOD[1])
    self.box(x - r + 5, y - r - 3, 2 * r - 9, 1, WOOD[4])
    self.oval(x, y - r + 6, 2, 2, "1b131b")
    self.px(x - 1, y - r + 5, "d9a764")


def _lumber(self, x, y):
    self.contact(x + 4, y, 24, 5, .45)
    for k, (dx, dy) in enumerate(((0, 0), (4, -6), (-3, -11))):
        self.beam(x - 20 + dx, y - 7 + dy, 40, 8, WOOD)
        self.oval(x + 20 + dx, y - 4 + dy, 3, 3, WOOD[0])
        self.oval(x + 20 + dx, y - 4 + dy, 2, 2, WOOD[4])


LEAF = ramp("14272b", "1d3834", "2a4c40", "3a634b", "4f7d58", "77996a")


def _tree(self, x, y, rx, ry, seed):
    """A round canopy built from leaf clumps, lit from the upper left."""
    r = np.random.default_rng(seed)
    d = ((self.x - x) / rx) ** 2 + ((self.y - y) / ry) ** 2 + self.noise(seed, 20) * .16
    self.dim(np.where((((self.x - x - 9) / rx) ** 2 + ((self.y - y - 8) / ry) ** 2) < 1, .42, 0) * (d >= .95))
    self.paint(d < .97, LEAF[0])
    lumps = [(r.uniform(-.62, .62), r.uniform(-.62, .62), r.uniform(.3, .46)) for _ in range(9)]
    lumps.sort(key=lambda v: v[1])
    for _ in range(int(rx * ry * .5)):
        u, v = r.uniform(-1, 1), r.uniform(-1, 1)
        if u * u + v * v > .93:
            continue
        light = .34 - .24 * u - .42 * v
        for a, b, s in lumps:
            e = math.hypot(u - a, v - b) / s
            if e < 1:
                light = .5 - .42 * (u - a) / s - .5 * (v - b) / s - .18 * v - .3 * e * e
        c = LEAF[max(1, min(5, int(light * 5 + r.uniform(-.4, .6))))]
        i, j = int(x + u * rx), int(y + v * ry)
        self.box(i, j + 1, 4, 2, LEAF[0])
        self.box(i, j, 3 + (j & 1), 2, c)


def _tuft(self, x, y, dry=False):
    for _ in range(9):
        u, h = x + self.rng.randrange(-8, 9), self.rng.randrange(3, 9)
        c = self.rng.choice(("a8883f", "8c7036", "c9a552") if dry else ("4c7436", "6c9440", "8cb050"))
        self.box(u, y - h, 1, h, c)
    self.dim(np.where(self.disc(x + 2, y, 9, 1), .25, 0))


def approach():
    """Woods, river and wet grass around the old mill plate."""
    p = Plate(17)
    old = source("approach")
    field = p.noise(3, 40)
    # Take the tones from the old lawn so the new ground meets it.
    lawn = old[240:268, 214:250].reshape(-1, 3)
    lawn = lawn[np.argsort(lawn.sum(1))]
    tones = [lawn[int(len(lawn) * q)] for q in (.12, .35, .55, .75, .96)]
    for k, c in ((-9, tones[1]), (-.1, tones[2]), (.3, tones[3])):
        p.paint(field > k, c)
    for _ in range(4200):
        x, y = p.rng.randrange(-80, 558), p.rng.randrange(-45, 314)
        p.box(x, y, p.rng.randrange(2, 5), 1, p.rng.choice(tones))
    # River and stone banks run through the whole window.
    p.paste(old, (56, 224), (56, 180, 124, 90))
    # Mirrored rows join the old top edge without a step.
    p.paste(old[:16][::-1], (0, -16))
    p.paste(old[:45][::-1], (56, -45), (56, 0, 104, 45))
    ragged = p.noise(8, 24)[45:315, 80:560]
    p.paste(old, (0, 0), mask=np.mgrid[0:270, 0:480][0] < 262 + ragged * 14)
    # The path keeps drifting to the road.
    for y in range(255, 315):
        w = 86 + (y * 7 % 5)
        x = 282 + int(max(0, y - 262) * .34) + (y * 5 % 3)
        p.box(x, y, w, 1, "a68458")
        for k in range(14):
            p.box(x + p.rng.randrange(w - 4), y, 3, 1, p.rng.choice(("9d7b4f", "ad8b60", "a28054")))
        for side in (x - 2, x + w - 1):
            p.box(side + p.rng.randrange(-2, 3), y, 3, 1, "88803f")
    for x, y, rx, ry, s in (
            (-52, -20, 64, 44, 1), (16, -28, 58, 36, 2), (-20, 30, 66, 48, 3), (180, -38, 62, 30, 4),
            (256, -44, 60, 32, 5), (334, -42, 62, 32, 6), (412, -38, 64, 34, 7), (486, -20, 66, 44, 8),
            (546, 10, 60, 50, 9), (-58, 92, 52, 48, 10), (30, 80, 44, 44, 11), (498, 66, 58, 48, 12),
            (536, 112, 54, 50, 13), (-8, 126, 50, 44, 14), (462, 142, 44, 40, 15), (-56, 178, 48, 44, 16),
            (512, 182, 54, 42, 17), (-30, 262, 58, 46, 18), (30, 290, 46, 36, 19), (478, 262, 50, 40, 20),
            (540, 248, 52, 46, 21), (518, 304, 60, 34, 22)):
        p.tree(x, y, rx, ry, s)
    for x, y, dry in ((206, 268, 1), (224, 288, 0), (252, 300, 0), (268, 306, 0), (402, 296, 0), (432, 226, 0),
                      (440, 306, 0), (200, 306, 1), (420, 206, 0), (266, 262, 0)):
        p.tuft(x, y, dry)
    return p



def dream():
    """The round floor of the dream: ringed slabs that break off into the dark."""
    p = Plate(71, fill="0b0a17")
    u, v = p.x - 240, (p.y - 150) / .6
    r, a = np.hypot(u, v), np.arctan2(v, u) + math.pi
    tones = [rgb(c) for c in ("1d1c31", "232239", "292842", "30304c", "383a58")]
    ragged = p.noise(5, 30) * 26
    edge = 0
    for n, w in enumerate((34, 24, 26, 28, 30, 32, 34, 36, 38, 40, 42)):
        parts = max(8, int((edge + w) * 6.28 / (30 + n * 3)))
        k = a / (2 * math.pi) * parts + n * .37
        cell, f = np.floor(k).astype(int) % parts, k % 1
        band = (r >= edge) & (r < edge + w)
        gap = 1.6 / np.maximum(1, r * 2 * math.pi / parts)
        for c in range(parts):
            # Outer slabs go missing one by one.
            if n > 6 and p.rng.random() < (n - 6) * .2:
                continue
            m = band & (cell == c)
            t = tones[max(0, min(4, int(4.4 - n * .42 + p.rng.uniform(-.8, .8))))]
            p.paint(m, t)
            p.paint(m & (r > edge + w - 2.6), mix(t, "0b0a17", .75))
            p.paint(m & (f < gap), mix(t, "0b0a17", .8))
            p.paint(m & (v < 0) & (r > edge + w - 5) & (r <= edge + w - 2.6), mix(t, "8a8fb4", .22))
            p.paint(m & (v >= 0) & (r < edge + 2.2), mix(t, "8a8fb4", .22))
            if n > 6:
                # The sides of the last slabs drop into the dark.
                drop = np.zeros_like(m)
                for j in range(1, 8):
                    drop |= np.roll(m, j, 0)
                p.paint(drop & (p.a.sum(2) < 50) & (p.y < 312), mix(t, "0b0a17", .6))
        edge += w
    p.dim(p.steps(np.clip((r + ragged - 120) / 230, 0, 1), 7) * .75)
    ring = np.abs(r - 134) < 2.4
    p.paint(ring, "4d4f72", .7)
    for k in range(7):
        b = k * math.tau / 7 + 1.57
        x, y = 240 + 159 * math.cos(b), 142 + 78 * math.sin(b)
        p.line(round(240 + (x - 240) * .3), round(150 + (y - 150) * .3), round(240 + (x - 240) * .72),
               round(150 + (y - 150) * .72), 1, "4d4f72")
    p.glow(240, 146, 150, 92, "8f9ce0", .34, 6)
    return p


for _name, _part in list(globals().items()):
    if _name.startswith("_") and not _name.startswith("__") and callable(_part):
        setattr(Plate, _name[1:], _part)
for _name in ("arch", "cornice", "ledge", "lamp", "damp", "moss", "ivy", "rubble"):
    setattr(Plate, _name, getattr(Chamber, _name))

ROOMS = {"vault": vault, "gallery": gallery, "roots": roots, "spring": spring, "cache": cache,
         "entry": entry, "cellar": cellar, "approach": approach,
         "dream": dream}

if __name__ == "__main__":
    for name in sys.argv[1:] or ROOMS:
        ROOMS[name]().save("mill/" + name)
