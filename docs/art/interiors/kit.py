"""Pixel tools for the interior plates. Light comes from the upper left.

Coordinates are stage coordinates: (0, 0) is the corner of the old 480 x 270
stage and a window plate shows x -80..560, y -45..315.
"""

import math
from pathlib import Path
from random import Random

import numpy as np
from PIL import Image

HERE = Path(__file__).resolve().parent
ART = HERE.parents[2] / "Lantern/game/chapters/01/art"
NIGHT = (18, 20, 43)


def rgb(c):
    return tuple(int(c[i:i + 2], 16) for i in (0, 2, 4)) if isinstance(c, str) else tuple(c)


def mix(a, b, t):
    return tuple(int(round(x + (y - x) * t)) for x, y in zip(rgb(a), rgb(b)))


def ramp(*colors):
    return [rgb(c) for c in colors]


def load(name):
    return np.array(Image.open(ART / f"{name}.png").convert("RGBA"))


class Plate:
    """An RGB picture addressed in stage coordinates."""

    def __init__(self, seed, left=-80, top=-45, width=640, height=360, fill="0b0d17"):
        self.left, self.top, self.w, self.h = left, top, width, height
        self.a = np.zeros((height, width, 3), np.uint8)
        self.a[:] = rgb(fill)
        self.rng = Random(seed)
        self.y, self.x = np.mgrid[top:top + height, left:left + width]
        # An ordered pattern hides the step between two flat tones.
        self.dither = ((self.x & 1) * 2 + (self.y & 1) * 3 & 3) * .25

    def save(self, name):
        path = ART / f"{name}.png"
        Image.fromarray(self.a).save(path, optimize=True)

    # Marks
    def box(self, x, y, w, h, c):
        x0, y0 = max(0, x - self.left), max(0, y - self.top)
        x1, y1 = x + w - self.left, y + h - self.top
        if x1 > x0 and y1 > y0:
            self.a[y0:y1, x0:x1] = rgb(c)

    def has(self, x, y):
        return 0 <= x - self.left < self.w and 0 <= y - self.top < self.h

    def px(self, x, y, c, t=1):
        if self.has(x, y):
            at = y - self.top, x - self.left
            self.a[at] = mix(self.a[at], c, t) if t < 1 else rgb(c)

    def get(self, x, y):
        return tuple(int(v) for v in self.a[y - self.top, x - self.left])

    def line(self, x, y, u, v, size, c):
        n = max(1, abs(u - x), abs(v - y))
        for i in range(n + 1):
            self.box(round(x + (u - x) * i / n) - size // 2, round(y + (v - y) * i / n) - size // 2, size, size, c)

    def oval(self, x, y, rx, ry, c):
        self.paint(self.disc(x, y, rx, ry), c)

    def disc(self, x, y, rx, ry):
        return ((self.x - x) / (rx + .3)) ** 2 + ((self.y - y) / (ry + .3)) ** 2 <= 1

    def area(self, x, y, w, h):
        return (self.x >= x) & (self.x < x + w) & (self.y >= y) & (self.y < y + h)

    def paint(self, mask, c, t=1):
        if t >= 1:
            self.a[mask] = rgb(c)
        else:
            self.a[mask] = (self.a[mask] * (1 - t) + np.array(rgb(c)) * t).astype(np.uint8)

    def paste(self, art, at, crop=None, mask=None):
        """Lay part of a picture on the plate. Clear pixels stay clear."""
        if crop:
            x, y, w, h = crop
            art = art[y:y + h, x:x + w]
            mask = mask[y:y + h, x:x + w] if mask is not None else None
        h, w = art.shape[:2]
        x, y = at[0] - self.left, at[1] - self.top
        cx, cy = max(0, -x), max(0, -y)
        ex, ey = min(w, self.w - x), min(h, self.h - y)
        if ex <= cx or ey <= cy:
            return
        art = art[cy:ey, cx:ex]
        spot = self.a[y + cy:y + ey, x + cx:x + ex]
        alpha = art[..., 3:4] / 255 if art.shape[2] == 4 else np.ones(art.shape[:2] + (1,))
        if mask is not None:
            alpha = alpha * mask[cy:ey, cx:ex, None]
        spot[:] = (spot * (1 - alpha) + art[..., :3] * alpha).round().astype(np.uint8)

    # Light
    def dim(self, amount):
        """Darken towards night blue. `amount` is a number per pixel."""
        k = np.clip(amount, 0, 1)[..., None]
        base = self.a * (1 - k)
        self.a = (base + (np.array(NIGHT) - base) * k * .27).astype(np.uint8)

    def contact(self, x, y, rx, ry, amount=.42):
        d = ((self.x - x) / (rx + .3)) ** 2 + ((self.y - y) / (ry + .3)) ** 2
        self.dim(np.where(d > 1, 0, np.where(d < .5, amount, amount * .62)))

    def cast(self, x, y, w, depth, reach, amount=.36):
        """Shadow of an upright block that stands on the ground line y."""
        i, j = self.x, self.y
        first = np.maximum(np.maximum(0, i - x - w + 1), (j - y + 1) * 2)
        last = np.minimum(np.minimum(reach, i - x), (j - y + depth) * 2)
        end = (reach - first) / max(1, reach * .2) + (i * 7 + j * 13) % 5 * .12
        hit = (first <= last) & (end > .3) & ~((i < x + w) & (j < y))
        self.dim(np.where(hit, np.where(end < 1, amount * .6, amount), 0))

    def glow(self, x, y, rx, ry, c, amount, steps=7):
        d = 1 - np.sqrt(((self.x - x) / rx) ** 2 + ((self.y - y) / ry) ** 2)
        level = np.clip(np.floor(d * steps + self.dither) / steps, 0, 1) * (d > 0) * amount
        a = self.a.astype(float)
        # A little of the lamp colour also replaces the cool surface colour.
        a += (np.array(rgb(c)) * a.mean(2, keepdims=True) / 150 - a) * level[..., None] * .45
        self.a = np.clip(a + (a + 24) * (np.array(rgb(c)) / 255) * level[..., None], 0, 255).astype(np.uint8)

    def steps(self, value, count=6):
        """Turn a smooth field into flat bands."""
        return np.clip(np.floor(np.clip(value, 0, 1) * count + self.dither) / count, 0, 1)

    def noise(self, seed, size):
        """Soft blotches from -1 to 1 for irregular edges."""
        r = np.random.default_rng(seed)
        out = np.zeros((self.h, self.w))
        for k, weight in ((size, .6), (size // 2, .28), (max(2, size // 5), .12)):
            grid = r.uniform(-1, 1, (self.h // k + 3, self.w // k + 3))
            v, u = (self.y - self.top) / k, (self.x - self.left) / k
            j, i = v.astype(int), u.astype(int)
            fv, fu = v - j, u - i
            fv, fu = fv * fv * (3 - 2 * fv), fu * fu * (3 - 2 * fu)
            top = grid[j, i] * (1 - fu) + grid[j, i + 1] * fu
            low = grid[j + 1, i] * (1 - fu) + grid[j + 1, i + 1] * fu
            out += weight * (top * (1 - fv) + low * fv)
        return out

    # Materials. A palette runs from dark joint to bright edge.
    def flags(self, x0, y0, x1, y1, pal, wear=None, rows=(13, 15, 17), widths=(20, 44), broken=.02):
        """Worn floor slabs. `wear(x, y)` picks the tone, 0 dark to 1 polished."""
        r = self.rng
        joint, foot, *tones, edge = pal
        self.box(x0, y0, x1 - x0, y1 - y0, joint)
        y = y0
        while y < y1:
            h = min(r.choice(rows), y1 - y)
            x = x0 - r.randrange(widths[0])
            while x < x1:
                w = r.randrange(*widths)
                a, b = max(x, x0), min(x + w, x1)
                if b - a > 3 and h > 3:
                    self.slab(a, y, b - a - 1, h - 1, joint, foot, tones, edge,
                              wear(x + w / 2, y + h / 2) if wear else .5, r.random() < broken)
                x += w
            y += h

    def slab(self, x, y, w, h, joint, foot, tones, edge, wear, broken):
        r = self.rng
        i = max(0, min(len(tones) - 1, int(wear * len(tones) + r.uniform(-.95, .95))))
        c = tones[i]
        lit = mix(c, edge, .5)
        self.box(x, y, w, h, c)
        self.box(x, y + h - 1, w, 1, mix(c, foot, .75))
        self.box(x + w - 1, y, 1, h, mix(c, foot, .55))
        self.box(x + 1, y, w - 3, 1, lit)
        self.box(x, y + 1, 1, h - 3, mix(c, edge, .24))
        for u, v in ((x, y), (x + w - 1, y), (x, y + h - 1), (x + w - 1, y + h - 1)):
            self.px(u, v, joint)
        # Shallow tool marks and pits follow the slab.
        for _ in range(r.randrange(1, 4)):
            u, v, n = x + r.randrange(2, max(3, w - 4)), y + r.randrange(2, max(3, h - 2)), r.randrange(2, 6)
            self.box(u, v, min(n, x + w - 2 - u), 1, mix(c, foot if r.random() < .6 else edge, .22))
        if r.random() < .13 and w > 14:
            u, v = x + r.randrange(4, w - 6), y
            while v < y + h - 1 and x < u < x + w - 2:
                self.px(u, v, mix(c, joint, .8))
                self.px(u + 1, v, mix(c, edge, .3))
                v += 1
                u += r.choice((-1, 0, 0, 1))
        elif r.random() < .2:
            n = r.randrange(2, 5)
            left = r.random() < .5
            for k in range(n):
                self.box(x if left else x + w - n + k, y + h - 1 - k, n - k, 1, joint)
        if broken and w > 16:
            # One corner has sunk and left two shards.
            for k in range(min(h - 2, 9)):
                self.box(x + w - 12 + k // 2, y + h - 2 - k, 12 - k // 2, 1, joint)
            for u, v, n in ((x + w - 9, y + h - 5, 5), (x + w - 5, y + h - 9, 4)):
                self.box(u, v, n, 3, mix(c, foot, .3))
                self.box(u, v, n - 1, 1, lit)
            for k in range(w - 13):
                self.px(x + w - 13 - k, y + h - 3 - k * (h - 4) // max(1, w - 13), mix(c, joint, .8))

    def wall(self, x0, y0, x1, y1, pal, h=12, widths=(18, 30), shift=0):
        """Dressed stone courses seen from the front."""
        r = self.rng
        joint, foot, *tones, edge = pal
        self.box(x0, y0, x1 - x0, y1 - y0, joint)
        for n, y in enumerate(range(y0 - shift, y1, h)):
            x = x0 - (n % 2) * 11 - r.randrange(5)
            while x < x1:
                w = r.randrange(*widths)
                a, b, t, e = max(x, x0), min(x + w - 1, x1), max(y, y0), min(y + h - 1, y1)
                if b - a > 1 and e - t > 1:
                    c = r.choice(tones)
                    self.box(a, t, b - a, e - t, c)
                    self.box(a, t, b - a - 1, 1, mix(c, edge, .55))
                    self.box(a, t, 1, e - t - 1, mix(c, edge, .3))
                    self.box(a + 1, e - 1, b - a - 1, 1, mix(c, foot, .8))
                    self.box(b - 1, t + 1, 1, e - t - 1, mix(c, foot, .6))
                    if r.random() < .5 and b - a > 9 and e - t > 6:
                        self.box(a + r.randrange(2, b - a - 6), t + r.randrange(2, e - t - 2), r.randrange(2, 6), 1,
                                 mix(c, foot if r.random() < .6 else edge, .3))
                    if r.random() < .15:
                        self.box(b - 3, e - 3, 3, 3, mix(c, foot, .8))
                x += w

    def planks(self, x0, y0, x1, y1, pal, row=10, phase=0, widths=(38, 84), wear=None):
        """Floor boards. Rows stay on `phase` so they meet boards on older art."""
        r = self.rng
        joint, foot, *tones, edge = pal
        y = y0 - (y0 - phase) % row
        while y < y1:
            x = x0 - r.randrange(widths[0])
            while x < x1:
                w = r.randrange(*widths)
                a, b, t, e = max(x, x0), min(x + w, x1), max(y, y0), min(y + row, y1)
                if b > a and e > t:
                    level = wear(x + w / 2, y + row / 2) if wear else .5
                    self.board(a, t, b - a, e - t, x + w <= x1, joint, foot,
                               tones[max(0, min(len(tones) - 1, int(level * len(tones) + r.uniform(-.7, .7))))], edge)
                x += w
            y += row

    def board(self, x, y, w, h, end, joint, foot, c, edge):
        r = self.rng
        self.box(x, y, w, h, c)
        self.box(x, y, w, 1, mix(c, edge, .4))
        self.box(x, y + h - 1, w, 1, joint)
        self.box(x, y + h - 2, w, 1, mix(c, foot, .5))
        for _ in range(max(1, w // 9)):
            n = r.randrange(3, 14)
            u, v = x + r.randrange(max(1, w - 2)), y + r.randrange(2, max(3, h - 2))
            self.box(u, v, min(n, x + w - u), 1, mix(c, foot if r.random() < .55 else edge, r.uniform(.18, .42)))
        if end:
            self.box(x + w - 1, y, 1, h, joint)
            for v in (2, h - 4):
                self.px(x + w - 4, y + v, foot)
        if r.random() < .06 and w > 20:
            u = x + r.randrange(6, w - 10)
            self.box(u, y + 3, 6, 3, mix(c, foot, .5))
            self.box(u + 1, y + 4, 4, 1, foot)

    def beam(self, x, y, w, h, pal, straps=()):
        """Timber with a lit upper or left face and a dark lower or right face."""
        r = self.rng
        ink, foot, mid, light, edge = pal
        long = w >= h
        across, along = (h, w) if long else (w, h)
        self.box(x, y, w, h, ink)
        for k in range(1, across - 1):
            v = (k - 1) / max(1, across - 3)
            c = edge if k == 1 else light if v < .34 else mid if v < .7 else foot
            self.box(*((x, y + k, w, 1) if long else (x + k, y, 1, h)), c)
            u = r.randrange(9)
            while u < along:
                n = r.randrange(3, 12)
                g = mix(c, foot if r.random() < .6 else edge, .3)
                n = min(n, along - u)
                self.box(*((x + u, y + k, n, 1) if long else (x + k, y + u, 1, n)), g)
                u += n + r.randrange(5, 22)
        for s in straps:
            bx = (x + s, y - 1, 6, h + 2) if long else (x - 1, y + s, w + 2, 6)
            self.box(*bx, "17141f")
            self.box(bx[0], bx[1], bx[2] - 1, 1, "6d6470")
            self.box(bx[0], bx[1] + 1, 1, bx[3] - 2, "4a4553")
            self.box(bx[0] + 1, bx[1] + 1, bx[2] - 2, bx[3] - 2, "332f3d")
            self.px(bx[0] + bx[2] // 2, bx[1] + bx[3] // 2, "b9a287")
