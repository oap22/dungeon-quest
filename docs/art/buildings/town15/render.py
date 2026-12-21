"""Draw twelve original storefronts at half scale and export five town panels."""

from argparse import ArgumentParser
from dataclasses import dataclass
from pathlib import Path
from random import Random

from PIL import Image, ImageChops, ImageColor, ImageDraw

HERE = Path(__file__).resolve().parent
BAY = 80
HEIGHT = 90
INK = "#252737"
DEEP = "#222637"
MORTAR = "#3a3c4e"
STONE = ("#515766", "#666977", "#7f7880")
WOOD = ("#483643", "#694a42", "#966a52")
OCHRE = "#d99654"
GOLD = "#f4cc84"
CREAM = "#f6dfa6"

SLATE = ("#323d52", "#465672", "#5b7290", "#75869e")
CLAY = ("#4a3242", "#6b434b", "#8b5556", "#ae7366")
MOSS = ("#354751", "#4a6260", "#617c70", "#82968a")
PLUM = ("#42384e", "#5e4963", "#77617a", "#968397")
RUST = ("#493742", "#724b48", "#976252", "#b98064")
STONE_ROOF = ("#374051", "#515769", "#676e81", "#88909a")

WALLS = {
    "slate": ("#555d70", "#454d61", "#7c8190"),
    "lime": ("#72665e", "#5a5153", "#928074"),
    "green": ("#576a64", "#495855", "#7d897b"),
    "lavender": ("#635c6c", "#504b60", "#857b8b"),
    "sand": ("#806954", "#66544e", "#a3886c"),
    "rock": ("#626273", "#4a4c5d", "#868392"),
}


@dataclass(frozen=True)
class Shop:
    name: str
    roof: tuple[str, str, str, str]
    wall: str
    crown: int
    ridge: int
    eave: int
    trim: str
    lamp: str
    seed: int


SCRIBE = Shop("scribe", SLATE, "lavender", 7, 23, 43, "#7b627a", "#e8b98a", 21)
CHAPEL = Shop("chapel", STONE_ROOF, "rock", 5, 22, 42, "#798089", "#f1ce8b", 35)
SCHOOL = Shop("school", CLAY, "lime", 9, 24, 45, "#8e6855", "#e9ba76", 49)
MANOR = Shop("manor", PLUM, "lime", 5, 20, 42, "#8d7894", "#e9c58a", 61)
GUARD = Shop("guardhouse", SLATE, "slate", 8, 24, 43, "#687e96", "#e1aa62", 72)
BAKERY = Shop("bakery", RUST, "sand", 8, 24, 44, "#a47153", "#f6bc70", 83)
TAILOR = Shop("tailor", PLUM, "lavender", 6, 22, 43, "#a4829b", "#f0b880", 94)
CARPENTER = Shop("carpenter", MOSS, "green", 7, 22, 43, "#7e8d72", "#ddba80", 103)
HOMES = Shop("homes", CLAY, "sand", 9, 26, 45, "#a3805e", "#ecc787", 115)
INN = Shop("inn", RUST, "lime", 4, 22, 42, "#9b7460", "#f6c683", 126)
FISH = Shop("fishmonger", MOSS, "green", 8, 25, 44, "#70948c", "#eed098", 137)
COOPER = Shop("cooper", SLATE, "sand", 6, 23, 43, "#788c9e", "#eabb7e", 148)

PANELS = {
    "north-west": (SCRIBE, CHAPEL, SCHOOL),
    "north-east": (MANOR, GUARD),
    "middle-east": (BAKERY, TAILOR),
    "south-west": (CARPENTER, HOMES, INN),
    "south-east": (FISH, COOPER),
}


def courses(draw, left, top, right, bottom, colors, rng, width=6):
    """Stagger broad tile pieces, including chipped corners and broken lower edges."""
    mortar, main, lit, rim = colors
    draw.rectangle((left, top, right, bottom), fill=mortar)
    for row, y in enumerate(range(top, bottom + 1, 4)):
        down = min(bottom, y + 2)
        x = left - width + (row % 2) * (width // 2)
        while x <= right:
            span = rng.randint(width - 1, width + 2)
            start = max(left, x)
            end = min(right, x + span - 2)
            x += span
            if start >= end:
                continue
            worn = rng.randrange(4) == 0
            color = lit if worn else main
            draw.rectangle((start, y, end, down), fill=color)
            if end - start > 2 and down > y:
                draw.point((end, down), fill=mortar)
                if rng.randrange(5):
                    tip = min(end - 1, start + rng.randrange(1, 4))
                    draw.line((start, down, tip, down), fill=rim if worn else lit)
                if rng.randrange(5) == 0 and down == y + 2:
                    draw.point((end - 1, y + 1), fill=mortar)
                    draw.point((end - 2, down), fill=mortar)


def chimney(draw, x, y, height, shade="#595a6a"):
    draw.rectangle((x, y + 2, x + 6, y + height), fill="#383b4d")
    draw.rectangle((x, y + 2, x + 4, y + height - 1), fill=shade)
    draw.line((x, y + 6, x + 4, y + 6), fill=MORTAR)
    draw.polygon([(x - 1, y + 1), (x + 2, y), (x + 7, y), (x + 7, y + 2),
                  (x + 4, y + 3), (x - 1, y + 3)], fill="#8c8690")
    draw.line((x + 2, y + 1, x + 5, y + 1), fill=INK)


def shutter(draw, x, y, height, color):
    draw.rectangle((x, y, x + 3, y + height), fill=INK)
    draw.rectangle((x, y + 1, x + 2, y + height - 1), fill=color)
    draw.line((x, y + 3, x + 2, y + 3), fill=WOOD[0])
    draw.line((x, y + height - 3, x + 2, y + height - 3), fill=WOOD[0])


def glass(draw, x, y, w, h, color=OCHRE, *, arch=False, bars=True):
    right, bottom = x + w, y + h
    if arch:
        draw.polygon([(x - 1, bottom), (x - 1, y + 3), (x + 2, y),
                      (right - 2, y), (right + 1, y + 3), (right + 1, bottom)], fill=INK)
        y += 3
    else:
        draw.rectangle((x - 1, y - 1, right + 1, bottom), fill=INK)
    draw.rectangle((x, y, right, bottom), fill="#594952" if color != "#4c6079" else "#343b50")
    draw.rectangle((x + 1, y + (bottom - y) // 2, right - 1, bottom - 1), fill=color)
    if bars:
        draw.line((x + w // 2, y, x + w // 2, bottom), fill=WOOD[0])
    draw.line((x - 2, bottom + 1, right + 2, bottom + 1), fill="#7f7480")
    draw.line((x, bottom + 2, right, bottom + 2), fill=INK)


def display(draw, x, y, w, h):
    right, bottom = x + w, y + h
    draw.rectangle((x - 2, y - 2, right + 2, bottom + 1), fill=WOOD[0])
    draw.rectangle((x, y, right, bottom), fill="#372e3a")
    draw.line((x + 1, y + 1, right - 1, y + 1), fill="#9c6890")
    draw.rectangle((x + 1, bottom - 3, right - 1, bottom), fill="#6f493e")
    draw.line((x - 1, bottom + 1, right + 1, bottom + 1), fill="#9c765c")
    draw.line((x, bottom + 2, right, bottom + 2), fill=INK)


def band(draw, left, y, right, light):
    draw.line((left, y, right, y), fill=light)
    draw.rectangle((left, y + 1, right, y + 2), fill=INK)


def shades(color, *factors):
    rgb = ImageColor.getrgb(color)
    return [tuple(min(255, round(channel * factor)) for channel in rgb) for factor in factors]


def siding(draw, top, bottom, color, rng):
    gap, grain, base, worn, bevel = shades(color, 0.50, 0.74, 0.93, 1.05, 1.17)
    draw.rectangle((0, top, BAY - 1, bottom), fill=gap)
    for y in range(top, bottom + 1, 4):
        x = -rng.randrange(13)
        while x < BAY:
            end = x + rng.randrange(12, 29)
            face = rng.choice((base, base, worn))
            draw.rectangle((x, y, end - 2, min(y + 2, bottom)), fill=face)
            if y + 1 <= bottom:
                grain_x = x + rng.randrange(2, 6)
                draw.line((grain_x, y + 1, min(end - 3, grain_x + rng.randrange(4, 10)), y + 1),
                          fill=grain)
                if rng.randrange(3) == 0:
                    knot = end - rng.randrange(4, 8)
                    draw.line((knot - 1, y + 1, knot, y + 1), fill=gap)
                    draw.point((knot, y), fill=bevel)
            if y + 2 <= bottom:
                draw.line((x + 1, y + 2, end - rng.randrange(3, 7), y + 2), fill=bevel)
                if rng.randrange(3) == 0:
                    draw.point((end - 2, y + 2), fill=gap)
            x = end


def stonework(draw, top, bottom, color, rng, *, ashlar=False):
    mortar, edge, split, *faces = shades(color, 0.52, 1.12, 0.65, 0.76, 0.87, 0.96, 1.04)
    draw.rectangle((0, top, BAY - 1, bottom), fill=mortar)
    row = top
    while row <= bottom:
        height = rng.choice((4, 4, 5)) if ashlar else rng.randrange(4, 7)
        floor = min(row + height - 2, bottom)
        x = -rng.randrange(9)
        while x < BAY:
            span = rng.randrange(7, 12) if ashlar else rng.randrange(6, 16)
            end = x + span - 2
            inset = rng.randrange(2)
            draw.rectangle((x, row, end, floor), fill=rng.choice(faces))
            draw.line((x + inset + 1, row, end - rng.randrange(1, 4), row), fill=edge)
            draw.point((x, row), fill=split if inset else mortar)
            if floor > row + 1:
                draw.line((x + 1, floor, end - 1, floor), fill=split)
                if rng.randrange(3) == 0:
                    nick = x + rng.randrange(2, span - 2)
                    draw.line([(nick, floor), (nick, floor - 1), (nick + 1, floor - 2)], fill=split)
                    draw.point((nick + 1, floor - 1), fill=edge)
            x += span
        row += height


def wall(draw, shop, rng):
    face, shadow, bright = WALLS[shop.wall]
    ashlar = shop.name in ("chapel", "guardhouse", "manor")
    draw.rectangle((0, shop.eave - 1, 79, 59), fill=shadow)
    if ashlar:
        stonework(draw, shop.eave + 2, 56, face, rng, ashlar=True)
    else:
        siding(draw, shop.eave + 2, 56, face, rng)

    masonry_color = STONE[0] if shop.wall in ("lavender", "sand") else face
    stonework(draw, 61, 83, masonry_color, rng, ashlar=ashlar)
    beam_dark, beam_face, beam_lit = shades(shop.trim, 0.48, 0.73, 1.03)
    for x in (2, 75):
        draw.rectangle((x, shop.eave + 2, x + 3, 83), fill=beam_dark)
        draw.line((x, shop.eave + 2, x, 82), fill=beam_face)
        for y in (shop.eave + 5, 69, 80):
            draw.point((x, y), fill=beam_lit if ashlar else bright)
    draw.line((0, shop.eave + 1, 79, shop.eave + 1), fill=INK)
    draw.line((0, shop.eave + 2, 79, shop.eave + 2), fill=beam_dark)
    draw.rectangle((0, 57, 79, 60), fill=beam_dark)
    draw.line((0, 57, 79, 57), fill=beam_face)
    for x in range(3, 75, 15):
        draw.line((x, 58, x + rng.randrange(4, 12), 58), fill=beam_face)
        draw.point((x - 1, 57), fill=beam_lit)
    draw.line((0, 60, 79, 60), fill=INK)

    draw.rectangle((0, 84, 79, 89), fill=MORTAR)
    for x in range(0, 80, 9):
        draw.line((x, 85, min(x + 6, 79), 85), fill=STONE[1])
        draw.line((x + 1, 88, min(x + 7, 79), 88), fill=INK)


def add_facade_details(bay, shop):
    details = Image.new("RGBA", bay.size)
    draw = ImageDraw.Draw(details)
    STORE_ART[shop.name](draw, shop)
    sign(draw, shop.name)

    # Hard, short cast shadows stay on the wall and leave the foreground pixels intact.
    top = shop.eave + 3
    bounds = (0, top, BAY, 84)
    alpha = details.getchannel("A").crop(bounds)
    mask = Image.new("L", alpha.size)
    for dx, dy, opacity in ((3, 2, 57), (1, 2, 96)):
        offset = Image.new("L", alpha.size)
        offset.paste(alpha.point([value * opacity // 255 for value in range(256)]), (dx, dy))
        mask = ImageChops.lighter(mask, offset)
    bay.paste("#1c1d2d", bounds, mask)
    bay.paste(details, (0, 0), details.getchannel("A"))


def doorway(draw, *, width=16, top=63, gate=False, open_door=False):
    left, right = 40 - width // 2, 40 + width // 2
    bottom = 85
    draw.polygon([(left - 2, bottom), (left - 2, top + 5), (left + 2, top + 1),
                  (right - 2, top + 1), (right + 2, top + 5), (right + 2, bottom)],
                 fill=INK)
    draw.line([(left - 2, bottom - 1), (left - 2, top + 5), (left + 2, top + 1),
               (right - 2, top + 1), (right + 2, top + 5)], fill="#96837f", width=2)
    draw.line((right + 2, top + 5, right + 2, bottom - 1), fill="#585063")
    if open_door:
        draw.rectangle((left + 2, top + 6, right - 2, bottom - 1), fill="#5c3c3a")
        draw.rectangle((left + 5, top + 7, right - 5, bottom - 7), fill="#775047")
        draw.line((left + 5, bottom - 8, right - 5, bottom - 8), fill=OCHRE)
        draw.polygon([(left, top + 6), (left + 4, top + 5), (left + 4, bottom - 3),
                      (left, bottom - 1)], fill="#aa744f")
        draw.polygon([(right, top + 6), (right - 4, top + 5), (right - 4, bottom - 3),
                      (right, bottom - 1)], fill="#835940")
        for y in range(bottom - 6, bottom, 2):
            draw.line((left + 4, y, right - 4, y), fill=OCHRE if y < bottom - 2 else GOLD)
    else:
        draw.rectangle((left, top + 6, right, bottom - 1), fill="#4f3e45" if gate else WOOD[1])
        for x in range(left + 2, right, 3):
            draw.line((x, top + 7, x, bottom - 2), fill=INK if gate else WOOD[0])
            draw.line((x - 1, top + 7, x - 1, bottom - 3), fill="#747282" if gate else WOOD[2])
        for y in (top + 10, bottom - 5):
            draw.line((left, y, right, y), fill=INK, width=2)
        draw.line((40, top + 6, 40, bottom - 1), fill=WOOD[0])
        draw.point((43, bottom - 9), fill=GOLD)
    draw.rectangle((left - 2, 85, right + 2, 86), fill=STONE[1])
    draw.line((left - 3, 87, right + 3, 87), fill=INK)
    draw.line((left - 3, 89, right + 3, 89), fill=STONE[1])
    if open_door:
        draw.line((35, 85, 45, 85), fill=GOLD)
        draw.line((34, 89, 46, 89), fill=OCHRE)


def lamp(draw, x, y, color=GOLD):
    draw.line([(x - 2, y - 3), (x, y - 3), (x, y - 1)], fill=INK)
    draw.rectangle((x - 2, y - 1, x + 2, y + 4), fill="#694742")
    draw.rectangle((x - 1, y, x + 1, y + 2), fill=color)
    draw.point((x, y + 1), fill=CREAM)
    draw.line((x - 1, y + 3, x + 1, y + 3), fill=OCHRE)
    draw.point((x - 3, y + 2), fill="#9b6950")


def canopy(draw, x, left, right, y, cloth, streak):
    draw.polygon([(left + 2, y), (right - 2, y), (right, y + 5),
                  (left, y + 5)], fill=cloth)
    for px in range(x, right - 2, 6):
        draw.line([(px, y + 1), (min(right - 1, px + (px - x) // 8), y + 4)],
                  fill=streak, width=2)
    band(draw, left, y + 5, right, streak)


def keg(draw, x, y, w=7, h=8):
    right, bottom = x + w, y + h
    draw.line((x - 1, bottom + 1, right + 1, bottom + 1), fill=INK, width=2)
    draw.polygon([(x, y + 2), (x + 2, y), (right - 2, y), (right, y + 2),
                  (right, bottom - 1), (right - 1, bottom), (x + 1, bottom),
                  (x, bottom - 1)], fill=WOOD[1])
    draw.line((x + 2, y, right - 2, y), fill="#ba8a60")
    draw.line((x + 1, y + 2, x + 1, bottom - 1), fill="#a47453")
    draw.line((right - 1, y + 2, right - 1, bottom - 1), fill=WOOD[0])
    for rail in (y + 3, bottom - 2):
        draw.line((x, rail, right, rail), fill=INK)
        draw.point((x + 2, rail), fill="#7e7b7e")


def gable(draw, cx, y, w, roof, window_color, *, tall=False):
    left, right = cx - w // 2, cx + w // 2
    peak = y - (10 if tall else 7)
    draw.polygon([(left - 1, y + 2), (cx, peak), (right + 1, y + 2)], fill=roof[0])
    draw.polygon([(left + 3, y + 1), (cx, peak + 2), (right - 3, y + 1)], fill=WOOD[1])
    draw.line([(left, y + 1), (cx, peak), (right, y + 1)], fill=roof[3])
    draw.line((left, y + 2, right, y + 2), fill=INK)
    draw.rectangle((cx - 2, y - 4, cx + 2, y), fill=INK)
    draw.rectangle((cx - 1, y - 3, cx + 1, y - 1), fill=window_color)


def sign(draw, kind, x=65, y=57):
    draw.line((x - 8, y - 3, x + 7, y - 3), fill=INK, width=2)
    draw.line((x - 8, y - 4, x + 7, y - 4), fill="#93847d")
    draw.line((x - 5, y - 3, x - 5, y), fill="#82808b")
    draw.line((x + 5, y - 3, x + 5, y), fill="#82808b")
    board = {
        "scribe": "#4c3548", "chapel": "#3d4057", "school": "#594338",
        "manor": "#464263", "guardhouse": "#3d4a62", "bakery": "#613c37",
        "tailor": "#624359", "carpenter": "#405345", "homes": "#654b42",
        "inn": "#70443e", "fishmonger": "#32536a", "cooper": "#634634",
    }[kind]
    draw.polygon([(x - 7, y), (x + 7, y), (x + 7, y + 10), (x, y + 13),
                  (x - 7, y + 10)], fill=board, outline="#a48467")
    if kind == "scribe":
        draw.polygon([(x - 5, y + 8), (x + 1, y + 2), (x + 4, y + 2),
                      (x + 3, y + 5), (x - 1, y + 7)], fill=CREAM)
        draw.line((x - 4, y + 9, x + 2, y + 3), fill="#baa099")
        draw.rectangle((x - 1, y + 8, x + 3, y + 10), fill="#aa81b2")
    elif kind == "chapel":
        draw.polygon([(x - 5, y + 9), (x - 3, y + 7), (x - 3, y + 4),
                      (x - 1, y + 2), (x + 1, y + 2), (x + 3, y + 4),
                      (x + 3, y + 7), (x + 5, y + 9)], fill=GOLD)
        draw.line((x + 2, y + 5, x + 2, y + 8), fill=OCHRE)
        draw.point((x, y + 10), fill=CREAM)
    elif kind == "school":
        draw.polygon([(x - 5, y + 4), (x - 2, y + 3), (x, y + 5),
                      (x + 2, y + 3), (x + 5, y + 4), (x + 5, y + 9),
                      (x + 1, y + 9), (x, y + 10), (x - 1, y + 9),
                      (x - 5, y + 9)], fill=CREAM)
        draw.line((x, y + 5, x, y + 9), fill="#a17a5c")
    elif kind == "manor":
        draw.polygon([(x - 5, y + 4), (x - 3, y + 6), (x, y + 2),
                      (x + 3, y + 6), (x + 5, y + 4), (x + 4, y + 9),
                      (x - 4, y + 9)], fill=GOLD)
        draw.line((x - 3, y + 10, x + 3, y + 10), fill=OCHRE)
    elif kind == "guardhouse":
        draw.polygon([(x - 4, y + 2), (x + 4, y + 2), (x + 4, y + 7),
                      (x, y + 10), (x - 4, y + 7)], fill="#a4bccb")
        draw.line([(x - 3, y + 6), (x, y + 4), (x + 3, y + 6)], fill="#485e7d")
    elif kind == "bakery":
        draw.polygon([(x - 5, y + 7), (x - 3, y + 4), (x + 1, y + 3),
                      (x + 4, y + 4), (x + 5, y + 6), (x + 3, y + 9),
                      (x - 4, y + 9)], fill="#e3a563")
        for px in (x - 2, x + 1):
            draw.line((px, y + 4, px + 1, y + 6), fill=CREAM)
    elif kind == "tailor":
        draw.rectangle((x - 4, y + 3, x + 4, y + 4), fill=CREAM)
        draw.rectangle((x - 3, y + 5, x + 3, y + 8), fill="#d68f9f")
        draw.rectangle((x - 4, y + 9, x + 4, y + 10), fill=CREAM)
        draw.line((x - 2, y + 6, x + 2, y + 7), fill="#8f5776")
        draw.point((x + 4, y + 8), fill="#d68f9f")
    elif kind == "carpenter":
        draw.polygon([(x - 3, y + 5), (x + 5, y + 2), (x + 5, y + 5),
                      (x - 3, y + 9)], fill="#bdc3bd")
        for xx, yy in ((x - 2, y + 8), (x + 1, y + 6), (x + 3, y + 5)):
            draw.point((xx, yy + 1), fill=CREAM)
        draw.rectangle((x - 5, y + 6, x - 3, y + 9), fill="#b98850")
    elif kind == "homes":
        draw.polygon([(x - 5, y + 6), (x, y + 2), (x + 5, y + 6)], fill=CREAM)
        draw.rectangle((x - 3, y + 6, x + 3, y + 10), fill="#d39469")
        draw.rectangle((x, y + 8, x + 1, y + 10), fill=board)
    elif kind == "inn":
        draw.line((x - 5, y + 4, x - 5, y + 10), fill=CREAM, width=2)
        draw.rectangle((x - 3, y + 6, x + 5, y + 9), fill=GOLD)
        draw.rectangle((x - 3, y + 5, x - 1, y + 6), fill=CREAM)
        draw.point((x + 5, y + 10), fill=CREAM)
    elif kind == "fishmonger":
        draw.polygon([(x - 5, y + 6), (x - 2, y + 3), (x + 2, y + 4),
                      (x + 5, y + 3), (x + 4, y + 6), (x + 5, y + 9),
                      (x + 2, y + 8), (x - 2, y + 9)], fill="#b5d1c9")
        draw.point((x - 3, y + 5), fill=board)
    else:
        draw.polygon([(x - 5, y + 5), (x - 3, y + 3), (x + 3, y + 3),
                      (x + 5, y + 5), (x + 5, y + 8), (x + 3, y + 10),
                      (x - 3, y + 10), (x - 5, y + 8)], fill="#d99b62")
        draw.line((x - 5, y + 6, x + 5, y + 6), fill=board)
        draw.line((x - 5, y + 8, x + 5, y + 8), fill=board)


def roof(draw, shop, rng):
    draw.rectangle((0, shop.crown, 79, shop.ridge - 1), fill=shop.roof[0])
    dim = (shop.roof[0], shop.roof[1], shop.roof[1], shop.roof[2])
    courses(draw, 0, shop.crown + 1, 79, shop.ridge - 1, dim, rng, width=7)
    courses(draw, 0, shop.ridge, 79, shop.eave - 1, shop.roof, rng)
    draw.line((0, shop.ridge, 79, shop.ridge), fill=INK, width=2)
    draw.line((0, shop.ridge - 1, 79, shop.ridge - 1), fill=shop.roof[3])
    for x in range(5, 79, 7):
        draw.point((x, shop.ridge - 1), fill=shop.roof[0])
    band(draw, 0, shop.eave - 1, 79, shop.roof[3])


def scribe(draw, spec):
    chimney(draw, 61, 8, 14)
    gable(draw, 25, 30, 18, spec.roof, "#b68cab")
    glass(draw, 13, 47, 13, 7, "#4c6079")
    glass(draw, 52, 47, 13, 7, spec.lamp)
    shutter(draw, 8, 46, 9, "#79576b")
    display(draw, 9, 66, 18, 12)
    for x, y, ink in ((11, 74, "#b9818a"), (15, 71, "#d2a077"), (20, 74, "#8e88b0")):
        draw.rectangle((x, y, x + 4, y + 1), fill=ink)
        draw.line((x + 1, y + 1, x + 3, y + 1), fill=CREAM)
    draw.line((20, 70, 25, 67), fill=CREAM)
    draw.rectangle((19, 77, 23, 78), fill="#a78bb2")
    glass(draw, 55, 72, 12, 7, spec.lamp)
    doorway(draw)
    lamp(draw, 51, 66, spec.lamp)


def chapel(draw, spec):
    # Raised belfry and tall colored lancets distinguish the masonry silhouette.
    draw.rectangle((34, 5, 46, 32), fill="#675e70")
    draw.rectangle((42, 6, 46, 32), fill="#464557")
    draw.polygon([(31, 10), (40, 1), (49, 10)], fill="#57556b", outline="#89899a")
    draw.line((35, 12, 41, 12), fill="#7e7484")
    draw.line((35, 22, 40, 22), fill="#494756")
    draw.rectangle((37, 13, 43, 21), fill=INK)
    draw.rectangle((39, 16, 42, 19), fill=GOLD)
    draw.line((38, 20, 43, 20), fill=OCHRE)
    band(draw, 33, 23, 47, STONE[2])
    draw.polygon([(24, 42), (40, 26), (56, 42), (56, 56), (24, 56)],
                 fill="#666472")
    for y, blocks in ((39, ((28, 37), (39, 49))),
                      (44, ((25, 32), (34, 43), (45, 54))),
                      (49, ((26, 35), (37, 48), (50, 55))),
                      (54, ((25, 31), (33, 40), (42, 53)))):
        for start, end in blocks:
            draw.line((start, y, end, y), fill="#514e60")
            draw.line((start + 1, y - 1, min(start + 4, end), y - 1), fill="#807b88")
    draw.line((55, 42, 55, 56), fill="#504c61")
    draw.line([(23, 43), (40, 26), (57, 43)], fill="#90909b", width=2)
    glass(draw, 36, 38, 8, 12, "#cf9a79", arch=True)
    draw.point((39, 46), fill="#a8abd3")
    for x in (9, 62):
        glass(draw, x, 65, 8, 14, "#b28d9d", arch=True)
        draw.line((x + 2, 73, x + 2, 77), fill="#e6af77")
        draw.point((x + 6, 73), fill="#91a8bd")
    doorway(draw, width=18, top=61)
    lamp(draw, 27, 73, spec.lamp)
    lamp(draw, 53, 73, spec.lamp)


def school(draw, spec):
    chimney(draw, 63, 8, 12, "#7d6a69")
    for cx in (21, 58):
        gable(draw, cx, 40, 15, spec.roof, GOLD)
    for x in (9, 24, 51, 66):
        glass(draw, x, 48, 7, 6, "#d59e65")
    display(draw, 9, 68, 16, 10)
    draw.rectangle((11, 70, 23, 76), fill="#455051")
    draw.line((14, 72, 21, 72), fill="#adbc9f")
    draw.line((16, 74, 20, 74), fill="#adbc9f")
    draw.rectangle((57, 75, 70, 78), fill=WOOD[1])
    draw.line((58, 75, 69, 75), fill=WOOD[2])
    draw.line((58, 79, 58, 82), fill=INK)
    draw.line((68, 79, 68, 82), fill=INK)
    doorway(draw, width=15)
    lamp(draw, 52, 68, spec.lamp)


def manor(draw, spec):
    chimney(draw, 12, 4, 13)
    chimney(draw, 61, 5, 13)
    gable(draw, 40, 34, 24, spec.roof, "#e4b683", tall=True)
    for x in (10, 25, 50, 65):
        glass(draw, x, 46, 6, 8, spec.lamp, arch=True)
    for x in (8, 17, 55, 64, 72):
        draw.line((x, 73, x, 80), fill="#868092", width=2)
        draw.point((x, 73), fill="#a69a98")
    for left, right in ((6, 24), (54, 74)):
        band(draw, left, 73, right, "#aaa29e")
        band(draw, left, 81, right, "#8f878b")
    draw.rectangle((24, 62, 27, 83), fill="#8c8490")
    draw.rectangle((53, 62, 56, 83), fill="#8c8490")
    doorway(draw, width=20, top=61)
    lamp(draw, 27, 66, spec.lamp)
    lamp(draw, 53, 66, spec.lamp)


def guardhouse(draw, spec):
    for x in range(5, 78, 13):
        draw.rectangle((x, 29, x + 7, 37), fill="#666b7a")
        draw.line((x, 29, x + 6, 29), fill="#94949e")
        draw.line((x + 7, 30, x + 7, 36), fill="#3d4356")
        draw.line((x + 1, 34, x + 4, 34), fill="#80818d")
        draw.point((x + 5, 35), fill="#4c4e62")
    stonework(draw, 37, 44, "#565d70", Random(spec.seed), ashlar=True)
    band(draw, 0, 42, 79, "#8c8b9e")
    for x in (15, 39, 63):
        draw.rectangle((x, 48, x + 2, 54), fill=INK)
        draw.point((x + 1, 53), fill=OCHRE)
    for x in (13, 58):
        draw.rectangle((x, 65, x + 9, 76), fill="#373e5b")
        draw.line([(x + 1, 68), (x + 4, 66), (x + 8, 68)], fill="#a1b6bf")
        draw.line((x + 1, 74, x + 8, 74), fill="#6f86a1")
    doorway(draw, width=20, top=61, gate=True)
    lamp(draw, 26, 71, spec.lamp)
    lamp(draw, 54, 71, spec.lamp)


def bakery(draw, spec):
    chimney(draw, 12, 11, 18, "#8c6865")
    gable(draw, 48, 33, 18, spec.roof, GOLD)
    glass(draw, 15, 48, 13, 7, spec.lamp)
    glass(draw, 55, 48, 11, 7, "#4c6079")
    display(draw, 7, 68, 19, 12)
    for x, y in ((10, 73), (17, 71), (22, 74)):
        draw.polygon([(x - 1, y + 4), (x, y + 1), (x + 3, y), (x + 5, y + 1),
                      (x + 5, y + 4)], fill="#dfa05b")
        draw.line((x + 1, y + 1, x + 2, y + 2), fill=CREAM)
    display(draw, 56, 71, 16, 9)
    draw.polygon([(58, 77), (60, 74), (65, 73), (69, 75), (69, 77)], fill="#c88b57")
    draw.line((61, 74, 62, 75), fill=GOLD)
    doorway(draw, open_door=True)
    lamp(draw, 29, 69, spec.lamp)
    lamp(draw, 51, 69, spec.lamp)


def tailor(draw, spec):
    chimney(draw, 64, 11, 13)
    gable(draw, 23, 33, 17, spec.roof, "#c79bbd")
    glass(draw, 14, 47, 15, 8, spec.lamp)
    glass(draw, 53, 47, 13, 8, "#4c6079")
    display(draw, 7, 68, 20, 12)
    for x, color, bright in ((10, "#93567c", "#cf9cbd"), (15, "#497f85", "#91b7b5"),
                             (21, "#ad7765", "#dfac81")):
        draw.polygon([(x, 77), (x + 2, 70), (x + 5, 70), (x + 3, 78)], fill=color)
        draw.line((x + 2, 71, x + 1, 76), fill=bright)
    canopy(draw, 8, 5, 29, 63, "#71516a", "#af8f9d")
    draw.rectangle((56, 72, 69, 79), fill="#725468")
    draw.line((58, 72, 58, 78), fill="#b38797")
    draw.line((67, 73, 67, 78), fill="#ab8294")
    doorway(draw)
    lamp(draw, 52, 67, spec.lamp)


def carpenter(draw, spec):
    chimney(draw, 11, 9, 14)
    gable(draw, 47, 34, 26, spec.roof, "#8b9b92", tall=True)
    draw.line((39, 48, 48, 48), fill=WOOD[2], width=2)
    draw.line((45, 49, 45, 55), fill=INK)
    draw.point((46, 55), fill=GOLD)
    glass(draw, 12, 47, 12, 8, spec.lamp)
    glass(draw, 57, 47, 12, 8, "#4c6079")
    for x, y in ((8, 70), (12, 67), (17, 71)):
        draw.polygon([(x, 82), (x + 2, y), (x + 5, y), (x + 3, 82)], fill="#947054")
        draw.line((x + 2, y + 1, x + 1, 81), fill="#be9163")
    draw.rectangle((56, 74, 72, 76), fill=WOOD[2])
    draw.line((59, 77, 59, 82), fill=WOOD[0], width=2)
    draw.line((69, 77, 69, 82), fill=WOOD[0], width=2)
    draw.line((59, 73, 67, 71), fill="#b8b6b4")
    doorway(draw, width=17)
    lamp(draw, 52, 66, spec.lamp)


def homes(draw, spec):
    chimney(draw, 38, 9, 13, "#896968")
    for x in (19, 59):
        gable(draw, x, 39, 20, spec.roof, spec.lamp)
    for x, lit in ((12, False), (24, True), (52, True), (64, False)):
        glass(draw, x, 49, 7, 6, spec.lamp if lit else "#4c6079")
        shutter(draw, x - 4, 49, 7, "#6d7e70")
    for x in (13, 60):
        glass(draw, x, 69, 9, 8, spec.lamp)
        draw.rectangle((x - 1, 78, x + 10, 80), fill=WOOD[1])
        for dx, color in ((0, "#768c68"), (2, "#ae6971"), (4, "#7d926d"),
                          (6, "#cc925e"), (8, "#768c68")):
            draw.point((x + dx, 77 - dx % 3), fill=color)
    doorway(draw, width=13, top=65)
    lamp(draw, 50, 68, spec.lamp)


def inn(draw, spec):
    chimney(draw, 63, 5, 16, "#886363")
    gable(draw, 40, 34, 33, spec.roof, GOLD, tall=True)
    for x in (10, 23, 51, 64):
        glass(draw, x, 46, 8, 9, spec.lamp)
    glass(draw, 11, 68, 12, 8, spec.lamp)
    glass(draw, 58, 72, 12, 6, spec.lamp)
    keg(draw, 13, 79, 6, 6)
    keg(draw, 62, 79, 7, 7)
    doorway(draw, width=20, top=61, open_door=True)
    lamp(draw, 26, 68, spec.lamp)
    lamp(draw, 54, 68, spec.lamp)


def fishmonger(draw, spec):
    chimney(draw, 62, 11, 12)
    gable(draw, 21, 37, 16, spec.roof, "#8fadc0")
    glass(draw, 13, 48, 13, 8, spec.lamp)
    glass(draw, 54, 48, 13, 8, "#4c6079")
    display(draw, 6, 69, 21, 11)
    for x, y in ((9, 74), (15, 76), (21, 72)):
        draw.polygon([(x - 1, y), (x + 2, y - 1), (x + 4, y), (x + 6, y - 1),
                      (x + 5, y + 1), (x + 6, y + 2), (x + 4, y + 1),
                      (x + 1, y + 2)], fill="#a1c6c1")
        draw.point((x, y), fill=INK)
    canopy(draw, 7, 4, 29, 63, "#40626f", "#809d9b")
    draw.line((54, 81, 72, 81), fill=INK, width=2)
    draw.polygon([(54, 78), (58, 76), (70, 76), (73, 78), (72, 81),
                  (55, 81)], fill="#506372")
    draw.line((58, 77, 69, 77), fill="#94a9ad")
    doorway(draw, width=15)
    lamp(draw, 51, 69, spec.lamp)


def cooper(draw, spec):
    chimney(draw, 15, 7, 15)
    gable(draw, 55, 36, 22, spec.roof, spec.lamp)
    glass(draw, 11, 47, 14, 8, spec.lamp)
    glass(draw, 55, 47, 14, 8, "#4c6079")
    display(draw, 8, 66, 18, 11)
    keg(draw, 13, 70, 8, 8)
    keg(draw, 19, 75, 7, 9)
    keg(draw, 54, 74, 9, 11)
    keg(draw, 64, 78, 7, 8)
    doorway(draw, width=18)
    lamp(draw, 51, 67, spec.lamp)


STORE_ART = {
    "scribe": scribe, "chapel": chapel, "school": school, "manor": manor,
    "guardhouse": guardhouse, "bakery": bakery, "tailor": tailor, "carpenter": carpenter,
    "homes": homes, "inn": inn, "fishmonger": fishmonger, "cooper": cooper,
}


def render_bay(shop):
    rng = Random(shop.seed)
    bay = Image.new("RGB", (BAY, HEIGHT), "#242c40")
    draw = ImageDraw.Draw(bay)
    courses(draw, 0, 0, 79, 16, ("#232b3e", "#2c354a", "#354056", "#3a4459"), rng, width=8)
    wall(draw, shop, Random(shop.seed * 37))
    roof(draw, shop, rng)
    add_facade_details(bay, shop)
    return bay


def render_panel(shops):
    width = len(shops) * BAY
    panel = Image.new("RGB", (width, HEIGHT))
    for column, shop in enumerate(shops):
        panel.paste(render_bay(shop), (column * BAY, 0))
    draw = ImageDraw.Draw(panel)
    for index, (left, right) in enumerate(zip(shops, shops[1:]), 1):
        x = index * BAY
        top = max(left.crown, right.crown)
        eave = max(left.eave, right.eave)
        draw.line((x - 1, top, x - 1, eave), fill=INK)
        draw.line((x, top, x, eave), fill="#7c7b84")
        draw.line((x, eave + 1, x, 84), fill=INK, width=2)
        draw.line((x + 1, eave + 2, x + 1, 82), fill="#616373")
        draw.line((x - 3, eave + 1, x + 3, eave + 1), fill=INK)
    return panel.resize((width * 2, HEIGHT * 2), Image.Resampling.NEAREST)


def main():
    parser = ArgumentParser(description=__doc__)
    parser.add_argument("--output-dir", type=Path, default=HERE)
    args = parser.parse_args()
    args.output_dir.mkdir(parents=True, exist_ok=True)
    for name, shops in PANELS.items():
        panel = render_panel(shops)
        panel.save(args.output_dir / f"{name}.png")
        print(f"{name}.png: {panel.width}×{panel.height} — " + ", ".join(shop.name for shop in shops))


if __name__ == "__main__":
    main()
