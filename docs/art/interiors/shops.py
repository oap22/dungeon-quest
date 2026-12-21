"""Paint the inn, the bakery, the apothecary and the store as whole rooms.

The middle of each shop is the first 480 x 270 plate, so the counter, the
keeper and the door stay where the rules expect them.
"""

import math
import sys

import numpy as np

import mill  # Adds sacks, kegs, crates and ladders to Plate.
from kit import ART, Plate, mix, ramp, rgb
from mill import BRASS, IRON, WOOD, source

INK = "1b131b"
# Joint, foot, tones, lit edge.
BAKE = ramp("452a2a", "57342e", "643c31", "6e4335", "784b37", "80523a", "a5774c")
BAKE_WALL = ramp("5a3a30", "7b5038", "976743", "a06e47", "a8754b", "c99a62")
HERB = ramp("33252d", "3d2c30", "463233", "4c3735", "533b36", "5b4138", "7d5d49")
HERB_WALL = ramp("1c1a22", "25262c", "2e3335", "33393a", "394040", "55615a")
STOCK = ramp("2c2128", "3a282b", "49312e", "4f352f", "563a31", "5c3f33", "805a43")
STOCK_WALL = ramp("201821", "2c2026", "3a282b", "412d2e", "493230", "6c4a3a")
CUT = ramp("17141d", "211c26", "2e2831", "342d36", "3b333b", "5c5157")
STREET = ramp("1b1c27", "23242f", "333440", "3b3c47", "44444e", "4d4c55", "74706f")
BACK = 88


class Shop(Plate):
    def __init__(self, seed, name, floor, wall, gain=.22):
        super().__init__(seed)
        self.old, self.wood, self.side = source(name), floor, wall
        self.planks(-80, BACK, 560, 236, floor, 10, 8, (38, 90), lambda x, y: .62 - .3 * abs(x - 240) / 320)
        dark = [mix(c, "100d16", .45) for c in wall]
        self.planks(-80, -45, 560, 14, dark, 11, 3, (50, 120))
        self.planks(-80, 14, 560, BACK, wall, 12, 5, (40, 96))
        # The old corners were painted violet. Bring dull pixels back to the wood.
        d = np.minimum(np.arange(480) - 77, 403 - np.arange(480))
        t = np.floor(np.clip((26 - d) / 22, 0, 1) * 6)[None, :, None] / 6
        art = self.old.astype(float)
        light = art.mean(2, keepdims=True)
        dull = (np.ptp(art, 2)[..., None] < light * .95) & (light < np.mean(floor[4]) * 1.04)
        warm = light * (1 + gain * t) * (np.array(floor[3]) / np.mean(floor[3]))
        art = np.where(dull, art + (warm - art) * t * .85, art)
        art[:BACK] = self.old[:BACK]
        keep = np.zeros((270, 480), bool)
        for y in range(13, 231):
            j = 0 if y < BACK else ((y - 8) // 10 * 7) % 9
            keep[y, 77 + j:404 - j] = True
        self.paste(np.clip(art, 0, 255).astype(np.uint8), (0, 0), mask=keep)

    def timber(self):
        """Loft, tie beams and the posts that carry them."""
        for x in range(-70, 560, 62):
            self.beam(x, -45, 9, 56, WOOD)
        self.beam(-80, -45, 640, 9, WOOD)
        self.dim(np.where(self.y < 14, .34, 0))
        for x, w in ((-80, 158), (402, 158)):
            self.beam(x, 11, w, 11, WOOD, (30, 100))
            self.beam(x, BACK - 6, w, 8, WOOD, (30, 100))
            self.dim(np.where(self.area(x, 22, w, 4), .35, 0))
            self.dim(np.where(self.area(x, BACK + 2, w, 5), .3, 0))
        for x in (67, 402):
            self.beam(x, 11, 11, BACK - 8, WOOD, (3, 66))
        for x in (-80, 548):
            self.beam(x, 11, 12, 225, WOOD, (40, 120, 190))
            self.dim(np.where(self.area(x + 12, 22, 6, 214), .3, 0))

    def sill(self, dawn):
        """Front beam, stone footing and the street that the door opens on."""
        self.wall(-80, 247, 560, 282, CUT, 12)
        self.flags(-80, 281, 560, 315, STREET, lambda x, y: .75 - abs(x - 240) / 460, (8, 9, 9), (9, 19), 0)
        self.dim(np.where(self.y > 247, .1 if dawn else .34, 0))
        self.dim(np.where(self.area(-80, 281, 640, 4), .5, np.where(self.area(-80, 285, 640, 4), .25, 0)))
        self.beam(-80, 231, 640, 9, WOOD, (30, 140, 440, 520, 600))
        self.beam(-80, 239, 640, 9, WOOD)
        self.dim(np.where(self.area(-80, 248, 640, 5), .5, 0))
        self.paste(self.old, (196, 229), (196, 229, 88, 19))
        if self.side is STOCK_WALL:
            self.paste(self.old, (186, 229), (186, 229, 108, 4))
        for i in range(4):
            w = 60 + i * 8
            self.box(239 - w // 2, 248 + i * 9, w + 2, 10, "120f17")
            for v, h, c in ((0, 5, "86786a"), (5, 4, "4b434a")):
                self.box(240 - w // 2, 248 + i * 9 + v, w, h, mix(c, "120f17", .1 if dawn else .3))
            self.box(240 - w // 2, 248 + i * 9, w, 1, mix("c9b79c", "120f17", .1 if dawn else .3))
        self.contact(244, 285, 52, 4, .4)
        for x in (-62, -20, 34, 88, 142, 330, 392, 431, 500, 538):
            self.tuft(x, 285)
        if not dawn:
            self.glow(240, 268, 74, 40, "ffb257", .3, 5)

    def finish(self, corner=.55):
        u, v = (self.x - 240) / 320, (self.y - 130) / 185
        self.dim(self.steps(np.clip((u * u * 1.05 + v * v * .6 - .34) / .95, 0, 1), 8) * corner)

    # Built-in furniture
    def case(self, x, y, w, rows, back=None):
        """Open shelves. `rows` are heights; returns the line that stock stands on."""
        back = back or [mix(c, "120d15", .35) for c in self.side]
        h = sum(rows) + 5 * len(rows) + 5
        self.cast(x, y + h, w, 8, 9, .3)
        self.box(x, y, w, h, back[0])
        for i in range(x + 4, x + w - 4, 9):
            c = back[2 + (i * 7 // 9) % 3]
            self.box(i, y, 8, h, c)
            self.box(i, y, 1, h, mix(c, back[-1], .3))
        out, at = [], y + 5
        for n in rows:
            self.dim(np.where(self.area(x + 4, at, w - 8, 5), .45, 0))
            self.dim(np.where(self.area(x + 4, at, 5, n), .3, 0))
            at += n
            self.beam(x + 2, at, w - 4, 5, WOOD)
            out.append(at)
            at += 5
        self.beam(x - 2, y, w + 4, 6, WOOD)
        for u in (x - 1, x + w - 6):
            self.beam(u, y + 2, 7, h - 1, WOOD)
        return out

    def board_on(self, x, y, w):
        """A wall shelf on two brackets."""
        for u in (x + 5, x + w - 9):
            self.line(u, y + 4, u, y + 11, 3, WOOD[0])
            self.px(u, y + 6, WOOD[3])
        self.beam(x, y, w, 5, WOOD)
        self.dim(np.where(self.area(x + 2, y + 5, w, 4), .35, 0))

    def table(self, x, y, w, depth=16, h=14, cloth=None):
        """(x, y) is the middle of the front legs on the floor."""
        a = x - w // 2
        self.contact(x + 4, y - 3, w // 2 + 7, 7, .45)
        self.cast(a, y, w, 12, 12, .25)
        for u in (a + 3, a + w - 9):
            self.beam(u, y - h, 7, h, WOOD)
        self.box(a - 1, y - h - depth - 1, w + 2, depth + 8, INK)
        for k in range(depth):
            c = mix("ab7643", "8a5a35", k / depth) if not cloth else cloth[k * 3 // depth]
            self.box(a, y - h - depth + k, w, 1, c)
        if not cloth:
            for k in range(4, depth, 5):
                self.box(a, y - h - depth + k, w, 1, "6d442c")
            for _ in range(w // 5):
                n = self.rng.randrange(3, 10)
                self.box(a + self.rng.randrange(w - n), y - h - self.rng.randrange(1, depth), n, 1, "c18c52")
        self.box(a, y - h - depth, w, 1, "dba968" if not cloth else mix(cloth[0], "ffffff", .3))
        self.box(a, y - h, w, 5, "5e3a2b")
        self.box(a, y - h, w, 1, "8f6039")
        return y - h - depth // 2

    def pane(self, x, y, w, h, curtain=("b4483c", "8d3034", "5f2430"), dawn=False):
        """Leaded window with a sill, curtains and its patch of light."""
        glass = ("6f98a8", "95bcc2", "d8e6cf") if dawn else ("3d5a72", "55788c", "86a9b0")
        self.box(x - 6, y - 6, w + 12, h + 12, WOOD[0])
        self.beam(x - 5, y - 5, w + 10, 6, WOOD)
        self.beam(x - 5, y - 5, 6, h + 10, WOOD)
        self.beam(x + w - 1, y - 5, 6, h + 10, WOOD)
        for j in range(h):
            for i in range(w):
                k = i + j * 1.3
                self.px(x + i, y + j, glass[0] if j > h * .72 else glass[2] if k % 26 < 5 else glass[1])
        for i in range(w // 3, w, w // 3):
            self.box(x + i, y, 2, h, "2b2230")
        self.box(x, y + h // 2, w, 2, "2b2230")
        self.dim(np.where(self.area(x, y, w, 3), .4, 0))
        for side in (0, 1):
            for j in range(h - 3):
                n = max(4, 11 - j // 4)
                u = x - 1 if side == 0 else x + w + 1 - n
                for i in range(n):
                    self.px(u + i, y - 1 + j, curtain[(i + (j > 8) * side) % 3])
        self.beam(x - 8, y + h, w + 16, 6, WOOD)
        self.dim(np.where(self.area(x - 6, y + h + 6, w + 14, 4), .35, 0))

    def shaft(self, x, y, w, reach, c, amount):
        """Window light on the boards, broken by the glazing bars."""
        u, v = (self.x - x) - (self.y - y) * .5, self.y - y
        patch = (u > 0) & (u < w) & (v > 0) & (v < reach) & (np.mod(u, w / 3) > 1.6) & (np.abs(v - reach / 2) > 1.2)
        lit = np.where(patch, amount, 0)[..., None]
        self.a = np.clip(self.a * (1 + lit) + np.array(mill.rgb(c)) * lit * .28, 0, 255).astype(np.uint8)

    # Stock. (x, y) is the middle of the foot unless it hangs.
    def jar(self, x, y, c, w=9, h=13, label=True):
        a = x - w // 2
        self.box(a - 1, y - h, w + 2, h, INK)
        self.box(a, y - h + 1, w, h - 1, c)
        self.box(a, y - h + 1, 1, h - 2, mix(c, "ffffff", .4))
        self.box(a + w - 2, y - h + 1, 2, h - 1, mix(c, INK, .4))
        self.box(a, y - 2, w, 2, mix(c, INK, .35))
        self.box(a, y - h - 3, w, 4, INK)
        self.box(a + 1, y - h - 2, w - 2, 2, "b98b4e")
        if label and w > 7:
            self.box(a + 1, y - h + 5, w - 3, 5, "e0cc9a")
            self.box(a + 2, y - h + 7, w - 5, 1, "7a5b45")

    def flask(self, x, y, c, r=5):
        self.oval(x, y - r, r + 1, r + 1, INK)
        self.box(x - 2, y - r * 2 - 6, 5, 8, INK)
        self.oval(x, y - r, r, r, mix(c, INK, .3))
        self.oval(x - 1, y - r, r - 1, r - 1, c)
        self.box(x - 1, y - r * 2 - 4, 3, 5, "9fb6b4")
        self.box(x - 1, y - r * 2 - 6, 3, 2, "a8743f")
        self.box(x - r + 2, y - r - 2, 1, 3, mix(c, "ffffff", .6))

    def books(self, x, y, w, high=17):
        r, end = self.rng, x + w
        while x < end - 3:
            n, h = r.randrange(3, 6), r.randrange(high - 6, high)
            c = r.choice(("6e2f38", "3b5a66", "4d6146", "8a5a35", "57406a", "a37b42", "2f4a5e", "7b3b34"))
            if r.random() < .1 and x + h < end:
                self.box(x, y - n, h, n, INK)
                self.box(x, y - n, h - 1, n - 1, c)
                self.box(x, y - n, h - 1, 1, mix(c, "f0d9a0", .4))
                x += h + 1
                continue
            self.box(x, y - h, n + 1, h, INK)
            self.box(x, y - h, n, h, c)
            self.box(x, y - h, 1, h, mix(c, "f0d9a0", .35))
            self.box(x + n - 1, y - h + 1, 1, h - 1, mix(c, INK, .4))
            for v in (3, h - 5):
                self.box(x, y - h + v, n, 1, "c69c58")
            x += n + 1

    def loaf(self, x, y, w=20, h=9, round_=False):
        for j in range(h):
            t = (j + .5) / h
            n = int(w / 2 * math.sqrt(max(0, 1 - (1 - t) ** (2 if round_ else 2.8))))
            for i in range(-n, n + 1):
                k = i / max(1, n) + (t - .5) * 1.2
                c = INK if abs(i) == n or j == 0 else "f0b65c" if k < -.55 else "d98f3d" if k < .15 else "b36a2e" if k < .8 else "84492a"
                self.px(x + i, y - h + j, c)
        for i in range(-w // 2 + 5, w // 2 - 4, 5):
            self.line(x + i, y - h + 3, x + i + 2, y - h + 5, 1, "f8d58a")
        self.box(x - w // 2 + 2, y - 1, w - 4, 1, "5a3024")

    def basket(self, x, y, w=22, h=11, fill=None):
        a = x - w // 2
        self.contact(x + 2, y, w // 2 + 3, 3, .4)
        if fill:
            fill(x, y - h + 3)
        self.box(a, y - h, w, h, INK)
        for j in range(1, h - 1):
            n = 1 if j < h - 3 else 2
            for i in range(n, w - n):
                on = (i // 3 + j // 2) % 2
                self.px(a + i, y - h + j, ("a87440", "7a4d2f")[on] if i < w * .7 else ("7d5232", "573627")[on])
        self.box(a - 1, y - h - 1, w + 2, 3, INK)
        self.box(a, y - h - 1, w, 2, "c48e50")

    def plant(self, x, y, blades=9, pot="a35a3c", tall=20):
        self.contact(x + 3, y, 11, 4, .45)
        for k in range(blades):
            t = (k / (blades - 1) - .5) * 2
            for i in range(tall):
                u = i / tall
                v = round(x + t * 17 * u * u + t * 3), round(y - 10 - tall * u * (1.25 - .55 * abs(t) * u))
                c = ("2f5140", "46724c", "6d9a58")[(k + (u > .5)) % 3]
                self.box(*v, 3 if u < .7 else 2, 2, c)
                self.px(v[0], v[1] + 2, "1d332f")
        self.box(x - 8, y - 12, 17, 5, INK)
        self.box(x - 7, y - 11, 15, 3, mix(pot, "f2c088", .3))
        for j in range(8):
            n = 6 - j // 3
            self.box(x - n - 1, y - 8 + j, n * 2 + 3, 1, INK)
            self.box(x - n, y - 8 + j, n * 2 + 1, 1, pot)
            self.box(x - n, y - 8 + j, 2, 1, mix(pot, "f2c088", .45))
            self.box(x + n - 3, y - 8 + j, 4, 1, mix(pot, INK, .4))

    def bunch(self, x, y, c=("35543c", "54804c", "86a85a"), bloom=None, long=18):
        """Herbs hang from a string at y."""
        r = self.rng
        self.box(x, y, 1, 5, "c7a873")
        self.box(x - 1, y + 4, 3, 2, "8a5f3c")
        for k in range(26):
            j = r.randrange(long)
            i = round(r.uniform(-1, 1) * (1.5 + j * .36))
            self.box(x + i, y + 6 + j, 2, 2, r.choice(c))
        for i in (-3, 0, 3):
            self.line(x, y + 6, x + i, y + 4 + long, 1, c[0])
        if bloom:
            for _ in range(7):
                self.box(x + r.randrange(-6, 6), y + long - r.randrange(6) + 6, 2, 2, bloom)

    def braid(self, x, y, n=6, c="c98a48"):
        """Onions or garlic on a rope."""
        self.box(x, y, 1, n * 5, "a8854f")
        for k in range(n):
            u = x + (-3 if k % 2 else 3)
            self.oval(u, y + 6 + k * 5, 4, 4, INK)
            self.oval(u, y + 6 + k * 5, 3, 3, mix(c, INK, .25))
            self.oval(u - 1, y + 5 + k * 5, 2, 2, c)
            self.px(u - 1, y + 4 + k * 5, mix(c, "fff0c8", .6))

    def candle(self, x, y, reach=60, glow=.4):
        self.glow(x, y - 8, reach, int(reach * .75), "ffb257", glow, 6)
        self.oval(x, y, 5, 2, "2a1d20")
        self.box(x - 2, y - 10, 5, 10, "b58a52")
        self.box(x - 2, y - 10, 3, 10, "ead39a")
        self.box(x - 1, y - 15, 3, 5, "ff9e3d")
        self.box(x, y - 14, 1, 4, "fff2bd")

    def rug(self, x, y, w, h, c=("7e2f3a", "a5533f", "d1a05c", "4e1f2f")):
        self.dim(np.where(self.area(x + 2, y + 2, w + 2, h + 2), .3, 0))
        self.box(x, y, w, h, c[3])
        self.box(x + 1, y + 1, w - 2, h - 2, c[2])
        self.box(x + 2, y + 2, w - 4, h - 4, c[1])
        self.box(x + 4, y + 4, w - 8, h - 8, c[3])
        self.box(x + 5, y + 5, w - 10, h - 10, c[0])
        inner = self.area(x + 7, y + 7, w - 14, h - 14)
        u, v = np.mod(self.x - x - w // 2, 18), np.mod(self.y - y - h // 2, 18)
        ring = np.minimum(u, 18 - u) + np.minimum(v, 18 - v)
        self.paint(inner & (ring == 9), c[1])
        self.paint(inner & (ring < 2), c[2])
        for i in range(x + 1, x + w - 1, 3):
            self.box(i, y + h, 1, 3, c[2])
        self.dim(np.where(inner & (self.y % 2 == 0) & (self.x % 3 == 0), .1, 0))

    def rack(self, x, y, w, tools):
        """Weapons lean on a rail. `tools` are kinds, left to right."""
        self.contact(x + w // 2 + 4, y, w // 2 + 6, 4, .45)
        for k, kind in enumerate(tools):
            u = x + 8 + k * (w - 14) // max(1, len(tools) - 1)
            self.dim(np.where((np.abs(self.x - u - 4) < 2) & (self.y > y - 50) & (self.y < y - 3), .3, 0))
            self.box(u - 1, y - 48, 4, 45, INK)
            self.box(u, y - 48, 2, 44, "8b5d38")
            self.box(u, y - 48, 1, 44, "b98550")
            if kind == "spear":
                for j in range(13):
                    n = min(j // 2, 3) if j < 9 else 1
                    self.box(u - n - 1, y - 60 + j, 2 * n + 4, 1, INK)
                    self.box(u - n, y - 60 + j, n + 1, 1, "d6dadb")
                    self.box(u + 1, y - 60 + j, n + 1, 1, "7f8a97")
            elif kind == "axe":
                for j in range(14):
                    n = 9 - abs(j - 7) // 2
                    self.box(u + 1, y - 50 + j, n + 1, 1, INK)
                    self.box(u + 2, y - 50 + j, n - 2, 1, "6d7885")
                    self.box(u + n - 1, y - 50 + j, 2, 1, "d6dadb")
            else:
                self.box(u - 2, y - 46, 6, 34, INK)
                self.box(u - 1, y - 45, 2, 32, "d6dadb")
                self.box(u + 1, y - 45, 2, 32, "7f8a97")
                self.box(u - 5, y - 17, 12, 4, INK)
                self.box(u - 4, y - 16, 10, 2, BRASS[3])
        for v in (y - 24, y - 6):
            self.beam(x, v, w, 6, WOOD)
        for u in (x - 2, x + w - 4):
            self.beam(u, y - 32, 7, 32, WOOD)

    def armour(self, x, y):
        """Plate mail on a wooden stand."""
        self.contact(x + 4, y, 15, 5, .5)
        self.cast(x - 9, y, 18, 8, 16, .3)
        self.beam(x - 11, y - 5, 22, 5, WOOD)
        def plate(j, n, dx=0, lit=0):
            self.box(x - n - 1 + dx, y - j, 2 * n + 3, 1, INK)
            for i in range(-n, n + 1):
                u = i / max(1, n)
                c = "d3d8d9" if -.55 < u < -.25 else "9aa3ad" if u < .15 else "6b7480" if u < .7 else "48505e"
                self.px(x + i + dx, y - j, mix(c, "ffffff", lit))
        for side in (-5, 5):
            for j in range(3, 18):
                plate(j, 4 if j > 10 or j < 5 else 3, side)
            self.box(x + side - 4, y - 11, 9, 2, "3a414e")
        for j in range(18, 25):
            plate(j, 11 - (24 - j) // 3)
        for k in range(18, 25, 3):
            self.box(x - 10, y - k, 21, 1, "3a414e")
        for j in range(25, 42):
            plate(j, 8 + (j - 25) // 4 if j < 38 else 12 - (j - 38))
        self.box(x, y - 40, 1, 15, "4a5160")
        for side in (-1, 1):
            for j in range(30, 42):
                plate(j, 4 if j < 33 or j > 39 else 5, side * 14, .05)
            self.box(x + side * 14 - 4, y - 34, 9, 1, "3a414e")
        self.box(x - 11, y - 27, 23, 3, "6a3d2c")
        self.box(x - 2, y - 27, 4, 3, BRASS[3])
        for j in range(43, 58):
            plate(j, 6 if j < 54 else 6 - (j - 53))
        self.box(x - 5, y - 51, 11, 2, "14121c")
        self.box(x, y - 57, 1, 14, "e6eaea")
        for j in range(8):
            self.box(x + j // 2, y - 60 + j, 9 - j // 2, 2, ("c2483f", "8d3034")[j % 2])

    def alembic(self, x, y):
        """Copper still with a swan neck and a glass receiver."""
        self.contact(x + 8, y, 24, 4, .4)
        for u in (x - 7, x + 6):
            self.box(u, y - 8, 3, 8, IRON[1])
            self.box(u, y - 8, 1, 8, IRON[3])
        self.box(x - 3, y - 4, 7, 4, "c4572c")
        self.box(x - 2, y - 6, 4, 4, "ffb04a")
        for r, c, d in ((12, INK, 0), (11, "7a3f2c", 0), (10, "b9683d", -1), (6, "dd9458", -3)):
            self.oval(x + d, y - 17 + d // 2, r, r - 2, c)
        self.box(x - 6, y - 20, 2, 5, "f7cf95")
        self.box(x - 4, y - 32, 9, 8, INK)
        self.box(x - 3, y - 32, 6, 8, "b9683d")
        self.box(x - 3, y - 32, 2, 8, "dd9458")
        for k in range(26):
            v = y - 36 + int(k * k * .035)
            self.box(x - 2 + k, v - 1, 3, 5, INK)
            self.box(x - 2 + k, v, 2, 3, "b9683d")
            self.box(x - 2 + k, v, 2, 1, "f0b878")
        self.flask(x + 26, y, "6fb7a4", 6)

    def bales(self, x, y, colors, w=34):
        """Rolls of cloth or carpet stacked on the floor."""
        self.contact(x + 4, y, w // 2 + 7, 5, .45)
        for k, c in enumerate(colors):
            a, v = x - w // 2 + (k % 2) * 3, y - 10 - k * 9
            self.box(a - 1, v - 1, w + 7, 11, INK)
            for j in range(9):
                t = mix(c, "ffe9bd", .3) if j == 1 else c if j < 5 else mix(c, INK, .3) if j < 8 else mix(c, INK, .5)
                self.box(a, v + j, w, 1, t)
            for i in range(a + 4, a + w - 3, 7):
                self.box(i, v + 1, 2, 7, mix(c, "f0cf8a", .45))
            self.oval(a + w, v + 4, 4, 4, INK)
            self.oval(a + w, v + 4, 3, 3, mix(c, "ffe9bd", .2))
            self.oval(a + w, v + 4, 1, 1, INK)


def bakery(dawn):
    p = Shop(41, "room", BAKE, BAKE_WALL)
    p.timber()
    if dawn:
        p.shaft(-30, 140, 40, 60, "ffdf9a", .5)
        p.shaft(462, 164, 34, 50, "ffdf9a", .5)
    # The oven flue keeps going through the loft.
    for n, y in enumerate(range(-45, 14, 9)):
        for u, w in ((109, 20), (129, 20)) if n % 2 else ((109, 10), (119, 20), (139, 10)):
            c = ("8f4734", "9d5238", "85412f")[(n + u) % 3]
            p.box(u, y, w, 9, "3c2229")
            p.box(u, y, w - 1, 8, c)
            p.box(u, y, w - 1, 1, mix(c, "f0a878", .4))
    p.dim(np.where(p.area(149, -45, 6, 56), .45, 0))
    p.dim(np.where(p.area(109, -45, 40, 56), .15, 0))
    # Loft stock.
    for u in (-44, -20, 8):
        p.basket(u, 11, 22, 12)
    p.crate(48, 12, 30, 12)
    for u in (196, 218, 238):
        p.loaf(u, 11, 22, 10, True)
    p.basket(290, 11, 26, 13)
    for u in (352, 366, 380):
        p.jar(u, 11, ("a3563f", "b7863f", "76803f")[u % 3], 10, 12)
    for u in (430, 460):
        p.sack(u, 11)
    p.basket(506, 11, 28, 14)
    # West: flour store under a window.
    p.pane(-42, 30, 38, 36, dawn=dawn)
    for u, n in ((12, 6), (24, 7), (56, 5)):
        p.braid(u, 22, n, "d8c39a" if u == 24 else "c98a48")
    p.board_on(-2, 66, 66)
    for u, c in ((40, "b7863f"), (52, "8d4a3c")):
        p.jar(u, 66, c)
    for u, v in ((-52, 122), (-26, 118), (-40, 134), (-12, 132), (-60, 146)):
        p.sack(u, v)
    top = p.table(24, 134, 54, 18)
    p.loaf(8, top + 1, 20, 9)
    p.loaf(20, top + 6, 20, 9)
    p.loaf(42, top + 3, 16, 9, True)
    p.keg(-56, 204)
    p.keg(-34, 210)
    p.keg(-50, 224)
    p.crate(-2, 220)
    p.basket(30, 224, 26, 13, lambda x, y: [p.loaf(x + k, y, 12, 9, True) for k in (-6, 5)])
    # East: cooling racks, pantry and a work table.
    a, b, c = p.case(424, 24, 72, (15, 17, 17))
    for u in (438, 460, 482):
        p.loaf(u, a, 20, 9)
    for u in (440, 461, 481):
        p.loaf(u, b, 18, 11, True)
    for u, k in ((436, "b7863f"), (449, "8d4a3c"), (462, "76803f"), (475, "a3563f"), (487, "b7863f")):
        p.jar(u, c, k)
    p.pane(510, 34, 30, 32, dawn=dawn)
    top = p.table(500, 158, 68, 20)
    p.oval(484, top - 2, 11, 5, INK)
    p.oval(484, top - 3, 10, 4, "e8d9b4")
    p.oval(483, top - 4, 7, 2, "f6ecd0")
    p.flask(510, top + 2, "8fb0b0", 5)
    p.basket(526, top + 6, 20, 10)
    p.keg(434, 132, 26)
    p.keg(538, 214)
    p.sack(440, 222)
    p.sack(462, 226)
    p.crate(504, 224)
    p.lumber(436, 178)
    p.sill(dawn)
    p.finish(.38 if dawn else .55)
    p.glow(128, 78, 150, 110, "ff9a48", .4, 7)
    return p


def apothecary(dawn):
    p = Shop(43, "mari", HERB, HERB_WALL)
    p.timber()
    if dawn:
        p.shaft(-30, 146, 44, 60, "ffe7a8", .55)
        p.shaft(478, 166, 34, 46, "ffe7a8", .5)
    lilac, straw = "9a78b4", ("6b5a34", "98803f", "c2a75c")
    for k, u in enumerate(range(-60, 552, 23)):
        if 60 < u < 80 or 396 < u < 416:
            continue
        p.bunch(u, -36, straw if k % 4 == 2 else ("35543c", "54804c", "86a85a"), (lilac, None, None, "c8605a")[k % 4], 20 + k * 7 % 9)
    for u in (100, 150, 290, 330):
        p.basket(u, 12, 26, 11)
    for u, c in ((186, "6a8f7a"), (200, "7d5a8a"), (214, "8a7a42"), (228, "6a8f7a")):
        p.jar(u, 11, c, 10, 12)
    # West: a drying wall, a potting bench and seedlings under the window.
    p.pane(-46, 28, 44, 38, ("5c7a5c", "44604c", "2f463e"), dawn)
    a, b = p.case(8, 26, 54, (24, 24), None)
    for u, c in ((20, "7d5a8a"), (33, "5b8f86"), (47, "8a7a42")):
        p.jar(u, a, c, 10, 15)
    for u, c in ((20, "b4485a"), (35, "5fa88a"), (50, "8f6bb0")):
        p.flask(u, b, c, 5)
    top = p.table(-24, 136, 76, 18)
    for u, n in ((-52, 6), (-32, 7), (-10, 6)):
        p.plant(u, top + 5, n, "a35a3c", 14)
    p.plant(-58, 206, 11, "54707a", 30)
    p.plant(-34, 222, 9, "a35a3c", 22)
    p.basket(4, 212, 26, 12)
    p.keg(36, 128, 26)
    p.crate(48, 224, 34, 18)
    p.bunch(48, 184, bloom=lilac, long=14)
    # East: the still, more stock and a reading corner.
    a, b, c = p.case(424, 22, 76, (17, 16, 16))
    p.books(431, a, 34, 16)
    for u, k in ((472, "7d5a8a"), (485, "5b8f86")):
        p.jar(u, a, k)
    for u, k in ((434, "5fa88a"), (447, "b4485a"), (460, "5fa88a"), (473, "8f6bb0"), (486, "c2a24c")):
        p.flask(u, b, k, 4)
    for u, k in ((436, "8a7a42"), (450, "5b8f86"), (464, "8a7a42")):
        p.jar(u, c, k, 10, 12)
    p.basket(482, c, 18, 9)
    p.pane(514, 32, 28, 34, ("5c7a5c", "44604c", "2f463e"), dawn)
    top = p.table(494, 152, 84, 20)
    p.alembic(476, top + 4)
    p.flask(516, top + 4, "b4485a", 5)
    p.jar(528, top + 5, "8a7a42")
    p.plant(536, 216, 11, "54707a", 30)
    p.plant(512, 226, 8, "a35a3c", 18)
    p.keg(430, 222)
    p.keg(452, 226, 26)
    p.crate(484, 224, 30, 18)
    p.sill(dawn)
    p.finish(.38 if dawn else .55)
    p.candle(-2, 118, 70, .42)
    p.glow(352, 100, 74, 60, "7fe0a4", .22, 5)
    p.glow(476, 128, 60, 46, "ffa04a", .3, 5)
    return p


def store(dawn, name="oswin"):
    p = Shop(47, name, STOCK, STOCK_WALL, .3)
    p.timber()
    if dawn:
        p.shaft(26, 146, 38, 50, "ffdf9a", .55)
        p.shaft(470, 190, 34, 36, "ffdf9a", .5)
    for x in (178, 302):
        for y in range(-36, 14, 4):
            p.box(x, y, 2, 3, BRASS[2 + (y // 4) % 2])
    for u in (-50, -14):
        p.crate(u, 12, 30, 12)
    p.bales(30, 12, ("7e2f3a", "3b5a66"), 40)
    p.basket(98, 11, 26, 12)
    p.keg(140, 12, 24)
    p.crate(222, 12, 34, 12)
    p.bales(262, 12, ("4d6146",), 34)
    p.keg(340, 12, 24)
    p.crate(376, 12, 32, 12)
    p.bales(450, 12, ("a37b42", "57406a"), 44)
    p.crate(506, 12, 30, 12)
    # West: books, the armour and an old rug.
    a, b, c = p.case(-62, 22, 60, (17, 17, 15))
    for v in (a, b, c):
        p.books(-55, v, 47, 17)
    p.pane(14, 30, 38, 36, ("3f6470", "2f4a58", "223542"), dawn)
    p.rug(-52, 146, 92, 54)
    p.armour(-46, 138)
    top = p.table(16, 128, 56, 18)
    for k, w in ((0, 16), (1, 13), (2, 10)):
        c = ("6e2f38", "3b5a66", "a37b42")[k]
        p.box(-6 - w // 2, top - 1 - k * 4, w + 1, 5, INK)
        p.box(-6 - w // 2, top - 1 - k * 4, w, 4, c)
        p.box(-6 - w // 2, top - 1 - k * 4, w, 1, mix(c, "f0d9a0", .5))
    p.box(12, top - 6, 24, 13, INK)
    p.box(13, top - 5, 22, 11, "d9c08c")
    p.line(16, top + 2, 23, top - 2, 1, "8d4a3c")
    p.line(23, top - 2, 30, top + 2, 1, "4f7480")
    p.crate(-54, 226)
    p.keg(-24, 226)
    p.keg(-4, 228, 26)
    p.bales(40, 226, ("3b5a66", "7e2f3a", "4d6146"), 30)
    # East: arms, casks and crates for the road.
    p.rack(424, 126, 64, ("spear", "sword", "axe", "spear"))
    p.pane(504, 32, 34, 34, ("3f6470", "2f4a58", "223542"), dawn)
    p.crate(524, 136)
    p.crate(512, 154, 30, 18)
    p.cask(438, 184)
    p.cask(476, 187)
    p.cask(457, 158)
    p.keg(538, 206)
    p.keg(516, 212)
    p.sack(536, 230)
    p.crate(440, 228, 34, 18)
    p.bales(484, 228, ("a37b42", "7e2f3a"), 32)
    p.sill(dawn)
    p.finish(.42 if dawn else .6)
    for x in (178, 302):
        p.glow(x, 50, 120, 96, "ffab50", .26, 6)
    p.candle(34, top + 3, 70, .42)
    p.lamp(486, 40, "ff9c45", 84, .5)
    return p


INN = ramp("2b1b21", "3e2627", "57332a", "61392d", "6b4031", "754836", "9c6845")
INN_WALL = ramp("24161c", "3a2224", "5d3626", "693d29", "75462d", "a06a3f")
HEARTH = ramp("1d1820", "332a2f", "584a48", "655551", "73625a", "a08b77")


def layer(name):
    return np.array(mill.Image.open(mill.HERE / f"source/inn-{name}.png").convert("RGBA"))


class Inn(Shop):
    def __init__(self, seed):
        Plate.__init__(self, seed, -216, 0, 888, 390)
        self.wood, self.side = INN, INN_WALL

    def put(self, art, at=(0, 0), crop=None, solid=False):
        """Lay a painted piece. `solid` drops its soft shadow and glow."""
        self.paste(art, at, crop, art[..., 3] > 250 if solid else None)

    def floor(self):
        def wear(x, y):
            aisle = math.exp(-((x - 240) / 46) ** 2) * (y > 118)
            lane = math.exp(-((y - 300) / 34) ** 2)
            bar = math.exp(-((y - 134) / 14) ** 2)
            return .3 + .34 * max(aisle, lane, bar)
        self.planks(-216, 97, 672, 390, INN, 10, 7, (34, 92), wear)
        self.dim(np.where(self.area(-216, 97, 888, 4), .5, np.where(self.area(-216, 101, 888, 5), .28, 0)))

    def hearth(self, x):
        """Fieldstone fireplace for the snug. The game draws the fire in it."""
        self.stone = HEARTH
        self.wall(x - 42, 0, x + 43, 97, HEARTH, 9, (10, 20))
        self.dim(np.where(self.area(x + 43, 0, 7, 97), .45, 0))
        self.box(x - 43, 0, 1, 97, INK)
        self.box(x + 43, 0, 1, 97, INK)
        hole = self.arch(x, 85, 27, 48, "1c1016", 11)
        self.paint(hole & (self.y > 58), "3b1a17")
        self.paint(hole & (self.y > 70), "5e2519")
        for i in range(-22, 22, 7):
            self.beam(x + i, 78 + abs(i) % 3, 12, 6, WOOD)
        self.box(x - 48, 85, 97, 12, INK)
        for i in range(x - 47, x + 47, 16):
            self.box(i, 86, 15, 9, HEARTH[3])
            self.box(i, 86, 15, 2, HEARTH[5])
        self.beam(x - 50, 24, 101, 9, WOOD, (8, 88))
        self.dim(np.where(self.area(x - 46, 33, 92, 4), .4, 0))
        for u, c in ((-38, "7e4a36"), (-26, "54707a")):
            self.jar(x + u, 24, c, 9, 11, False)
        for j in range(17):
            n = 9 - abs(j - 8) // 2
            self.box(x - n - 1, 5 + j, 2 * n + 3, 1, INK)
            self.box(x - n, 5 + j, 2 * n + 1, 1, "a46d3d" if j < 9 else "7b4b2d")
        self.oval(x, 13, 5, 5, "e8d6a6")
        self.line(x, 13, x, 9, 1, INK)
        self.line(x, 13, x + 3, 13, 1, INK)
        self.candle(x + 28, 24, 26, .3)
        self.candle(x + 38, 24, 26, .3)

    def rail(self):
        """Low screen between the snug and the front of the room."""
        self.cast(-198, 362, 176, 10, 12, .34)
        for y in (320, 332, 344):
            self.beam(-196, y, 170, 11, WOOD)
        self.dim(np.where(self.area(-196, 355, 170, 7), .45, 0))
        for x in (-200, -116, -36):
            self.beam(x, 312, 15, 52, WOOD, (4, 40))
            self.box(x - 1, 309, 17, 4, INK)
            self.box(x, 309, 15, 3, WOOD[4])
            self.contact(x + 9, 364, 12, 4, .4)

    def front(self):
        """Front wall beams, the threshold and its two candle posts."""
        self.dim(np.where(self.area(-216, 368, 888, 7), .3, 0))
        for x, w in ((-216, 404), (292, 380)):
            self.beam(x, 374, w, 9, WOOD, tuple(range(24, w - 10, 92)))
            self.beam(x, 382, w, 9, WOOD)
        for k, y in enumerate((366, 374, 382)):
            self.box(197, y, 86, 8, INK)
            self.box(197, y, 86, 7, ("8a5a38", "744a30", "5d3b29")[k])
            self.box(197, y, 86, 1, ("c08c56", "a06f45", "7f5638")[k])
        for x in (181, 284):
            self.contact(x + 10, 385, 14, 5, .5)
            self.beam(x, 334, 15, 52, WOOD, (3, 40))
            self.box(x - 1, 330, 17, 5, INK)
            self.box(x, 330, 15, 3, WOOD[4])
            self.candle(x + 7, 330, 64, .4)


def inn(dawn):
    """The whole tavern on one plate, and the furniture that hides people."""
    p = Inn(53)
    hall, back, casks = layer("hall"), layer("back"), layer("casks")
    counter, seats, tables, feast = layer("counter"), layer("seats"), layer("tables"), layer("feast")
    trim = layer("trim")
    p.planks(-216, 0, 672, 97, INN_WALL, 10, 7, (26, 70))
    p.put(hall, crop=(0, 0, 473, 97))
    p.put(back, crop=(0, 0, 473, 97), at=(0, 0))
    p.floor()
    # West wall: the snug hearth and a case of books.
    p.hearth(-150)
    a, b, c = p.case(-88, 8, 66, (21, 21, 20))
    p.books(-81, a, 26, 18)
    p.jar(-46, a, "54707a", 9, 12, False)
    p.jar(-34, a, "7e4a36", 9, 14, False)
    p.books(-81, b, 52, 19)
    for u in (-74, -60, -46):
        p.jar(u, c, ("a3563f", "b7863f", "76803f")[u % 3], 10, 12)
    p.basket(-32, c, 14, 10)
    p.braid(-204, 6, 9)
    p.beam(-14, 0, 24, 97, WOOD, (6, 80))
    p.dim(np.where(p.area(10, 0, 5, 95), .35, 0))
    # East wall: pegs, spare casks and the rainy window over the booth.
    p.beam(466, 0, 15, 97, WOOD, (6, 80))
    p.beam(486, 18, 60, 6, WOOD)
    p.dim(np.where(p.area(488, 24, 56, 4), .35, 0))
    for x, c, n in ((494, "4d5f4a", 30), (510, "6e2f38", 34), (528, "57506a", 28)):
        p.box(x + 1, 22, 2, 4, BRASS[4])
        for j in range(n):
            w = 5 + j * 4 // n
            for i in range(-w, w + 1):
                k = i / w + (.35 if (i + j // 9) % 5 == 0 else 0)
                p.px(x + 2 + i, 25 + j, INK if abs(i) == w or j == n - 1 else mix(c, "f0d9a0", .22) if k < -.4
                     else c if k < .35 else mix(c, INK, .4))
    p.put(casks, (504, 61), (312, 61, 56, 46))
    glass = hall[0:80, 362:452].copy()
    if dawn:
        lit = glass[..., 2].astype(int) > glass[..., 0].astype(int) + 14
        lit &= glass[..., :3].mean(2) > 56
        band = np.minimum(np.mgrid[0:80, 0:90][0] // 20, 3)
        # Clear morning sky in place of the rain.
        glass[lit, :3] = np.array([rgb(c) for c in ("7fb0c4", "9cc4c8", "c3d6c0", "e6dcae")])[band[lit]]
    p.put(glass, (554, 0))
    for x in (546, 644):
        p.beam(x, 0, 11, 97, WOOD, (6, 80))
    p.dim(np.where(p.area(557, 78, 86, 5), .35, 0))
    # Rugs lie flat, so they come before everything that stands.
    p.rug(200, 116, 80, 248)
    p.rug(6, 140, 168, 88)
    p.rug(326, 148, 154, 92)
    p.rug(496, 148, 160, 92, ("6f2c3c", "93503f", "c08a50", "43202f"))
    p.rug(-182, 158, 138, 146)
    if dawn:
        p.shaft(566, 126, 66, 88, "ffdf9a", .5)
    snug = layer("snug")
    p.dim(np.where(p.area(-184, 130, 6, 180), .4, 0))
    p.put(snug, (-210, 126), (6, 12, 27, 180))
    for y in (108, 180):
        p.contact(-116, 118 + y, 46, 10, .5)
        p.cast(-154, 119 + y, 68, 10, 14, .3)
        p.put(tables, (-159, 77 + y), (367, 77, 78, 44), True)
        for x in (-176, -80):
            p.contact(x + 14, 116 + y, 13, 5, .45)
            p.put(counter, (x, 90 + y), (142, 101, 22, 26), True)
    p.rail()
    p.put(casks, (0, 110), (0, 110, 480, 160))
    p.put(casks, (312, 58), (312, 58, 60, 52))
    for x in (501, 616):
        p.cast(x, 253, 30, 10, 12, .3)
        p.put(casks, (x, 211), (18, 219, 36, 48))
    # Tables and stools stand on their own shadow.
    for x, y, w in ((16, 226, 152), (338, 233, 134)):
        p.contact(x + w // 2 + 4, y, w // 2 + 10, 12, .42)
        p.cast(x, y + 6, w, 12, 16, .28)
    p.contact(188, 119, 98, 6, .5)
    p.cast(138, 118, 172, 10, 14, .3)
    p.contact(605, 119, 40, 8, .45)
    p.put(trim, crop=(0, 0, 480, 100))
    p.put(trim, crop=(60, 80, 80, 40), at=(60, 80))
    mask = np.zeros((p.h, p.w), bool)
    for art, dx, dy in ((counter, 0, 0), (seats, 0, 0), (tables, 192, 0), (feast, 0, 17)):
        p.put(art, (dx, dy), solid=True)
        if art is not seats:
            solid = art[:, :, 3] > 250
            x = dx + 216
            n = min(480, p.w - x)
            mask[dy:dy + 270, x:x + n] |= solid[:, :n]
    p.front()
    u, v = (p.x - 228) / 444, (p.y - 190) / 200
    p.dim(p.steps(np.clip((u * u * .9 + v * v * .7 - .42) / .95, 0, 1), 8) * (.3 if dawn else .5))
    p.glow(66, 92, 180, 130, "ff9a48", .32, 7)
    p.glow(-150, 92, 170, 130, "ff9a48", .46, 7)
    for x in (66, -150):
        p.glow(x, 122, 120, 62, "ff9a48", .3, 5)
    for x, y in ((206, 78), (305, 76), (57, 190), (123, 190), (378, 196), (430, 196), (577, 80), (-150, 190), (-150, 262)):
        p.glow(x, y, 48, 34, "ffb257", .26, 5)
    if not dawn:
        p.glow(600, 60, 90, 80, "7fa6d8", .16, 5)
    over = np.dstack((p.a, np.where(mask, 255, 0).astype(np.uint8)))
    over[~mask] = 0
    mill.Image.fromarray(over[50:270]).save(ART / f"shops/tavern-front{'-dawn' if dawn else ''}.png", optimize=True)
    return p


SHOPS = {"tavern": inn, "bakery": bakery, "apothecary": apothecary, "store": store,
         "store-return": lambda dawn: store(dawn, "oswin-return")}

if __name__ == "__main__":
    for shop in sys.argv[1:] or SHOPS:
        for dawn in (False, True):
            SHOPS[shop](dawn).save("shops/" + shop + ("-dawn" if dawn else ""))
