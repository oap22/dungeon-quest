"""Grow the 480 x 270 title painting to the 640 x 360 window.

usage: title.py SOURCE.png OUT.png

The painting is mirrored past its edges, then patches of its own ground,
plants and willow are grafted on along the seams of least difference.
"""
import sys
import numpy as np
from PIL import Image

LEFT, TOP, BOTTOM = 160, 36, 54
src = np.array(Image.open(sys.argv[1]).convert("RGB")).astype(int)
assert src.shape == (270, 480, 3), "Use the original painting"
out = np.pad(src, ((TOP, BOTTOM), (LEFT, 0), (0, 0)), mode="symmetric")
H, W, _ = out.shape
night = np.array([12, 16, 38])


def cut(cost, depth):
    """Row of the cheapest seam per column within the first rows."""
    cost = cost[:depth].astype(float)
    total = cost.copy()
    for x in range(1, cost.shape[1]):
        last = np.pad(total[:, x - 1], 1, constant_values=1e9)
        total[:, x] += np.minimum(np.minimum(last[:-2], last[1:-1]), last[2:])
    path = [int(total[:, -1].argmin())]
    for x in range(cost.shape[1] - 1, 0, -1):
        low = max(0, path[-1] - 1)
        path.append(low + int(total[low:path[-1] + 2, x - 1].argmin()))
    return np.array(path[::-1])


def graft(box, at, top=0, left=0, right=0, bottom=0, flip=False, dim=0.0):
    x0, y0, x1, y1 = box
    patch = src[y0:y1, x0:x1]
    if flip:
        patch = patch[:, ::-1]
    patch = patch * (1 - dim) + night * dim
    x, y = at
    patch = patch[:H - y, :W - x]
    h, w, _ = patch.shape
    under = out[y:y + h, x:x + w]
    cost = np.abs(patch - under).sum(2)
    keep = np.ones((h, w), bool)
    rows, cols = np.arange(h)[:, None], np.arange(w)[None]
    if top:
        keep &= rows >= cut(cost, top)[None]
    if bottom:
        keep &= rows < h - cut(cost[::-1], bottom)[None]
    if left:
        keep &= cols >= cut(cost.T, left)[:, None]
    if right:
        keep &= cols < w - cut(cost[:, ::-1].T, right)[:, None]
    under[keep] = patch[keep]


def strand(box, at, flip=False, dim=0.0):
    """Hang a willow strand cut out of the evening sky."""
    leaf = src[box[1]:box[3], box[0]:box[2]]
    r, g, b = leaf[..., 0], leaf[..., 1], leaf[..., 2]
    h, w = r.shape
    # The strand narrows to a tip where the cut-out ends.
    tip = np.abs(np.arange(w) - w // 2)[None] < (h - np.arange(h))[:, None] * .7
    paste(leaf * [.86, 1, 1.12], (b < g * 1.18) & (r < g + 10) & tip, at, flip, dim)


def paste(leaf, keep, at, flip, dim):
    if flip:
        leaf, keep = leaf[:, ::-1], keep[:, ::-1]
    x, y = at
    cx, cy = max(0, -x), max(0, -y)
    leaf, keep = leaf[cy:, cx:], keep[cy:, cx:]
    x, y = max(0, x), max(0, y)
    leaf, keep = leaf[:H - y, :W - x], keep[:H - y, :W - x]
    under = out[y:y + leaf.shape[0], x:x + leaf.shape[1]]
    under[keep] = (leaf * (1 - dim) + night * dim)[keep]


# Lean the mirrored half of the trunk so the two sides do not match.
half = out[:, :LEFT].copy()
for x in range(LEFT):
    drop = round(26 * np.sin(np.pi * (LEFT - x) / 300))
    out[:, x] = np.roll(half[:, x], drop, axis=0)
    out[:drop, x] = half[:drop, x]

# Ground and foreground plants below the old edge.
graft((150, 198, 306, 270), (350, 288), top=17, left=26, right=24, flip=True)
graft((60, 198, 200, 270), (196, 288), top=17, left=24, right=24, flip=True)
graft((0, 176, 128, 270), (0, 266), top=34, right=40, dim=.12)
graft((0, 176, 110, 270), (140, 280), top=26, left=26, right=30, flip=True, dim=.2)
graft((376, 214, 480, 270), (536, 305), top=14, left=20)
graft((196, 200, 264, 240), (470, 296), top=9, left=10, right=12, bottom=9)

# Quiet the flowers behind the menu.
menu = out[196:322, 104:226]
r, g, b = menu[..., 0], menu[..., 1], menu[..., 2]
menu[(r > g * 1.05) & (b > g)] //= 2

# Evening sky above the old edge.
graft((322, 0, 424, 16), (538, 0), left=20, bottom=9)
graft((374, 6, 430, 34), (552, 20), top=9, left=14, right=14, bottom=9, flip=True)
for y in range(TOP + 8):
    for x in range(380, W):
        step = (TOP + 8 - y) / 9
        r, g, b = out[y, x]
        if b > g * 1.18 or r > g + 10:
            out[y, x] = out[y, x] * (1 - .075 * step) + np.array([30, 34, 86]) * .075 * step

# New willow strands cover the top seam.
bright, thin, tip, short = (185, 0, 222, 66), (238, 0, 254, 66), (283, 0, 296, 56), (256, 0, 273, 48)
for box, x, y, flip, dim in [
        (thin, 392, -14, False, .05), (tip, 412, -6, True, .1), (short, 428, 0, False, 0), (tip, 446, -12, False, .05),
        (short, 462, -20, True, .12), (tip, 484, -26, True, .1), (short, 498, -34, False, .15),
        (bright, 336, -20, True, .1), (bright, 300, -34, False, .25), (thin, 372, 2, True, .1),
        (bright, 262, -30, True, .35), (bright, 60, -6, False, .4), (bright, 142, -10, False, .4), (thin, 176, 6, True, .35), (thin, 128, -8, True, .45), (bright, 20, -24, True, .3),
        (thin, 100, 4, False, .4), (bright, -14, 0, False, .25), (thin, 6, 40, True, .3)]:
    strand(box, (x, y), flip, dim)
# Near strands in the far corner frame the view.
for box, x, y, flip in [(tip, 626, -8, False), (short, 610, -22, True), (thin, 632, -16, True), (tip, 598, -36, False)]:
    strand(box, (x, y), flip, .55)

Image.fromarray(out.clip(0, 255).astype("uint8")).save(sys.argv[2], optimize=True)
