"""Paint the street's building row on a 240 × 135 grid and export it at 2×."""

from pathlib import Path

from PIL import Image, ImageDraw

HERE = Path(__file__).resolve().parent
GRID = (240, 135)
INK = "#282637"
STONE = "#555968"
COLD = "#3d4558"
EDGE = "#777984"
WOOD = "#795443"
DARK_WOOD = "#4d3740"
OCHRE = "#d39252"
GOLD = "#ffd893"
FLUE = ("#686571", "#474654", "#989196")


def slate_courses(draw, left, right, top, bottom, colors):
    """Broad bands with a staggered seam and a few wet edges per course."""
    shadow, body, lit = colors
    draw.rectangle((left, top, right, bottom), fill=shadow)
    for course, y in enumerate(range(top, bottom, 4)):
        end = min(y + 2, bottom)
        draw.rectangle((left, y, right, end), fill=body)
        for x in range(left + (7 if course % 2 else 3), right - 1, 10):
            draw.line((x, y + 1, x, end), fill=shadow)
            if course % 2 or x % 3 == 0:
                draw.line((x + 1, end, min(x + 5, right), end), fill=lit)


def stone_wall(draw, bounds, face=STONE):
    x, y, right, bottom = bounds
    draw.rectangle(bounds, fill=face)
    draw.rectangle((x, y, right, y + 2), fill=COLD)
    draw.rectangle((x, bottom - 2, right, bottom), fill=COLD)
    for row in range(y + 6, bottom - 2, 5):
        offset = (row - y) % 2 * 5
        for px in range(x + 1 + offset, right - 2, 12):
            draw.line((px, row, min(px + 8, right - 1), row), fill=COLD)
            if (px + row) % 3:
                draw.line((px + 1, row - 1, min(px + 5, right - 1), row - 1), fill=EDGE)


def window(draw, x, y, width, height, lit=False):
    right, bottom = x + width, y + height
    draw.rectangle((x - 1, y - 1, right + 1, bottom + 1), fill=INK)
    draw.rectangle((x, y, right, bottom), fill="#6c4d45" if lit else "#30354b")
    draw.rectangle((x + 1, y + height // 2, right - 1, bottom - 1),
                   fill=OCHRE if lit else "#465365")
    draw.line((x + 2, bottom - 1, right - 2, bottom - 1),
              fill=GOLD if lit else "#626977")
    draw.line((x + width // 2, y, x + width // 2, bottom), fill=DARK_WOOD if lit else INK)
    draw.line((x - 2, bottom + 1, right + 2, bottom + 1), fill=EDGE)


def flue(draw, x, y, height):
    front, shade, cap = FLUE
    draw.rectangle((x, y + 2, x + 6, y + height), fill=shade)
    draw.rectangle((x, y + 3, x + 4, y + height - 1), fill=front)
    draw.line((x, y + 6, x + 3, y + 6), fill=shade)
    draw.polygon([(x - 1, y + 1), (x + 2, y), (x + 7, y), (x + 7, y + 2),
                  (x + 4, y + 3), (x - 1, y + 3)], fill=cap)
    draw.line((x + 2, y + 1, x + 5, y + 1), fill=INK)


def door(draw, x, y, right, bottom):
    draw.polygon([(x, y + 3), (x + 3, y), (right - 3, y), (right, y + 3),
                  (right, bottom), (x, bottom)], fill=DARK_WOOD)
    draw.line([(x, bottom), (x, y + 3), (x + 3, y), (right - 3, y)],
              fill="#a28977")
    draw.rectangle((x + 2, y + 4, right - 2, bottom), fill="#62483f")
    for px in range(x + 4, right - 2, 3):
        draw.line((px, y + 5, px, bottom - 1), fill=DARK_WOOD)
    draw.line((x + 2, bottom - 2, right - 2, bottom - 2), fill=INK)
    draw.point((right - 4, bottom - 6), fill=OCHRE)
    draw.line((x - 1, bottom + 1, right + 1, bottom + 1), fill=EDGE)


def lamp(draw, x, y):
    draw.rectangle((x - 2, y - 2, x + 2, y + 3), fill="#725044")
    draw.rectangle((x - 1, y - 1, x + 1, y + 2), fill=OCHRE)
    draw.line((x, y, x, y + 1), fill=GOLD)
    draw.line((x - 1, y + 3, x + 1, y + 3), fill=DARK_WOOD)


def barrel(draw, x, y):
    draw.rectangle((x - 1, y + 5, x + 6, y + 6), fill=INK)
    draw.polygon([(x, y + 1), (x + 1, y), (x + 4, y), (x + 5, y + 1),
                  (x + 5, y + 5), (x + 4, y + 6), (x + 1, y + 6),
                  (x, y + 5)], fill=WOOD)
    draw.line((x + 1, y, x + 4, y), fill="#b5815a")
    draw.line((x, y + 4, x + 5, y + 4), fill=DARK_WOOD)
    draw.point((x + 1, y + 2), fill=OCHRE)


def smithy(draw):
    draw.rectangle((6, 36, 68, 80), fill=INK)
    stone_wall(draw, (8, 36, 66, 78))
    draw.line((8, 53, 65, 53), fill=INK, width=2)
    draw.line((8, 52, 65, 52), fill=EDGE)
    window(draw, 28, 42, 10, 7)
    window(draw, 51, 42, 8, 7, lit=True)
    door(draw, 44, 59, 60, 76)
    draw.rectangle((43, 77, 61, 79), fill="#766d73")
    draw.line((43, 78, 60, 78), fill=EDGE)
    lamp(draw, 42, 65)
    draw.rectangle((59, 55, 66, 62), fill=INK)
    draw.line((60, 57, 65, 57), fill="#b7a68c")
    draw.rectangle((62, 58, 64, 60), fill="#b7a68c")
    draw.line((61, 60, 65, 60), fill="#b7a68c")

    # Stepped firebox, coals and an iron anvil with a lit horn.
    draw.rectangle((16, 60, 35, 71), fill=DARK_WOOD)
    draw.polygon([(18, 69), (18, 64), (21, 61), (31, 61), (34, 64),
                  (34, 69)], fill=INK)
    draw.line([(18, 66), (18, 64), (21, 61), (31, 61)], fill="#aa775d")
    draw.polygon([(19, 69), (20, 66), (23, 66), (24, 63), (27, 67),
                  (29, 64), (32, 67), (33, 69)], fill="#e36e3c")
    draw.polygon([(22, 69), (24, 67), (26, 68), (29, 66), (31, 69)], fill=GOLD)
    draw.line((17, 71, 34, 71), fill=OCHRE)
    draw.rectangle((26, 77, 38, 79), fill=INK)
    draw.rectangle((29, 75, 36, 78), fill=WOOD)
    draw.polygon([(24, 73), (36, 72), (38, 73), (37, 74), (34, 74),
                  (33, 76), (36, 76), (36, 77), (28, 77), (29, 75),
                  (31, 74), (26, 74)], fill="#414957")
    draw.line((24, 73, 36, 72), fill="#bac0b8")
    draw.line((30, 72, 34, 72), fill="#dfb385")
    draw.line([(39, 73), (42, 68)], fill=OCHRE)
    draw.line([(40, 67), (43, 69)], fill="#a6a6a8")

    slate_courses(draw, 6, 68, 3, 19, ("#323b4f", "#414f65", "#536880"))
    slate_courses(draw, 6, 68, 19, 35, ("#304759", "#4a687c", "#6d8794"))
    draw.line((6, 19, 68, 19), fill=INK, width=2)
    draw.line((6, 18, 68, 18), fill="#81939b")
    draw.rectangle((6, 34, 68, 36), fill=INK)
    draw.line((6, 34, 68, 34), fill="#718391")
    flue(draw, 51, 6, 10)


def tavern(draw):
    draw.polygon([(65, 38), (171, 41), (171, 87), (65, 87), (65, 83),
                  (67, 81)], fill=INK)
    stone_wall(draw, (69, 60, 170, 85))
    draw.polygon([(65, 44), (70, 47), (70, 86), (65, 82)], fill="#444258")
    draw.line([(66, 65), (66, 81), (69, 84)], fill="#676578")
    draw.rectangle((69, 45, 170, 60), fill="#786053")
    for x in (72, 90, 110, 132, 150, 168):
        draw.line((x, 45, x, 60), fill=DARK_WOOD, width=2)
    for x in (73, 133, 151):
        draw.line([(x, 59), (x + 7, 52)], fill="#594044")
    draw.rectangle((70, 59, 169, 61), fill=INK)
    draw.line((71, 59, 168, 59), fill="#a27861")
    for x, lit in ((79, True), (98, False), (140, True), (154, False)):
        window(draw, x, 47, 9, 9, lit)
    window(draw, 86, 66, 15, 12, lit=True)
    window(draw, 142, 66, 13, 12, lit=True)
    draw.line((80, 82, 99, 82), fill="#9a7254")
    draw.line((82, 83, 82, 84), fill=DARK_WOOD)
    draw.line((97, 83, 97, 84), fill=DARK_WOOD)

    # Entrance and steps use the same bounds as the medium plate.
    draw.polygon([(110, 83), (110, 68), (114, 64), (128, 64), (132, 68),
                  (132, 83)], fill=INK)
    draw.line([(110, 81), (110, 68), (114, 64), (128, 64), (131, 67)], fill="#a17b64")
    draw.rectangle((116, 68, 126, 78), fill="#543738")
    draw.line((116, 75, 126, 75), fill="#8c5d49")
    draw.rectangle((120, 72, 121, 74), fill=GOLD)
    draw.polygon([(111, 69), (115, 68), (115, 80), (111, 82)], fill="#a16c47")
    draw.polygon([(127, 68), (131, 69), (131, 82), (127, 80)], fill=WOOD)
    for x in (112, 129):
        draw.line((x, 72, x, 80), fill=DARK_WOOD)
    draw.polygon([(116, 79), (126, 79), (129, 83), (113, 83)], fill=OCHRE)
    draw.line((117, 80, 126, 80), fill=GOLD)
    for y, left in ((84, 110), (86, 109), (88, 107)):
        draw.line((left, y + 1, 242 - left, y + 1), fill=COLD)
        draw.line((left, y, 242 - left, y), fill="#9f7b66")
        draw.line((116, y, 126, y), fill=OCHRE)
    lamp(draw, 107, 71)
    lamp(draw, 135, 71)
    barrel(draw, 103, 81)
    barrel(draw, 134, 81)
    barrel(draw, 140, 82)
    draw.rectangle((155, 63, 165, 71), fill=INK)
    draw.line((155, 63, 165, 63), fill=WOOD)
    draw.line([(161, 66), (164, 66), (164, 69), (161, 69)], fill=GOLD)
    draw.rectangle((157, 65, 161, 70), fill=OCHRE)
    draw.rectangle((157, 65, 161, 66), fill="#fff0bf")
    draw.line((158, 67, 158, 69), fill=GOLD)
    draw.line((161, 67, 161, 70), fill="#ad633f")

    slate_courses(draw, 69, 170, 9, 21, ("#423340", "#68444e", "#845660"))
    slate_courses(draw, 68, 170, 21, 44, ("#533748", "#935b53", "#b27763"))
    draw.rectangle((65, 43, 171, 45), fill=INK)
    draw.line((65, 43, 171, 43), fill="#a36c61")
    draw.line((69, 21, 170, 21), fill=INK, width=2)
    draw.line((69, 20, 170, 20), fill="#a37169")
    flue(draw, 147, 11, 13)
    draw.polygon([(120, 23), (120, 35), (104, 46), (111, 33)], fill="#603d4a")
    draw.polygon([(120, 23), (129, 32), (138, 46), (120, 35)], fill="#a5695a")
    draw.line([(121, 24), (125, 33), (131, 41)], fill="#c28972")
    draw.polygon([(104, 46), (120, 35), (138, 46)], fill="#856252")
    draw.line([(104, 45), (120, 35), (138, 45)], fill=INK, width=2)
    draw.rectangle((118, 39, 122, 44), fill=INK)
    draw.rectangle((119, 40, 121, 43), fill=OCHRE)
    draw.point((119, 42), fill=GOLD)


def bottle(draw, x, top, kind, shades):
    """Use the same left key light, tinted liquid and opaque dark edges on each vessel."""
    glass, liquid, shine, deep = shades
    draw.line((x - 2, 79, x + 5, 79), fill="#342832", width=2)
    if kind == "round":
        shape = [(x - 2, top + 1), (x + 1, top + 1), (x + 1, top + 4),
                 (x + 3, top + 6), (x + 3, 77), (x + 1, 79),
                 (x - 2, 79), (x - 4, 77), (x - 4, top + 6), (x - 2, top + 4)]
        dark = [(x + 1, top + 5), (x + 2, top + 6), (x + 2, 77),
                (x + 1, 78), (x, 78), (x + 1, 76)]
        liquid_area = [(x - 3, 75), (x + 1, 74), (x + 2, 75), (x + 2, 77),
                       (x, 78), (x - 2, 78), (x - 3, 77)]
    elif kind == "flask":
        shape = [(x - 1, top + 1), (x + 1, top + 1), (x + 1, top + 5),
                 (x + 4, 77), (x + 3, 79), (x - 3, 79), (x - 4, 77), (x - 1, top + 5)]
        dark = [(x + 1, top + 6), (x + 3, 77), (x + 2, 78), (x, 78)]
        liquid_area = [(x - 2, 75), (x + 1, 75), (x + 3, 77), (x + 2, 78),
                       (x - 2, 78), (x - 3, 77)]
    else:
        shape = [(x - 1, top + 1), (x + 1, top + 1), (x + 1, top + 4),
                 (x + 3, top + 5), (x + 3, 78), (x + 2, 79), (x - 3, 79),
                 (x - 4, 78), (x - 4, top + 5), (x - 1, top + 4)]
        dark = [(x + 1, top + 5), (x + 2, top + 6), (x + 2, 78), (x, 78), (x + 1, 75)]
        liquid_area = [(x - 3, 74), (x + 2, 75), (x + 2, 78), (x - 3, 78)]
    draw.polygon(shape, fill=glass, outline=INK)
    draw.polygon(liquid_area, fill=liquid)
    draw.polygon(dark, fill=deep)
    draw.line((x - 1, top, x + 1, top), fill="#d69a68")
    draw.line((x - 1, top + 1, x + 1, top + 1), fill="#8b604d")
    highlight_x = x - 1 if kind == "flask" else x - 2
    draw.line((highlight_x, top + 5, highlight_x - 1, top + 7), fill=shine)


def apothecary(draw):
    draw.rectangle((171, 41, 235, 87), fill=INK)
    stone_wall(draw, (172, 58, 234, 84), "#575e65")
    draw.rectangle((172, 43, 234, 60), fill="#63716b")
    for x in (173, 200, 234):
        draw.line((x, 43, x, 59), fill=DARK_WOOD, width=2)
    draw.rectangle((172, 59, 234, 61), fill=INK)
    draw.line((173, 59, 233, 59), fill="#9b8773")
    window(draw, 177, 46, 14, 8, lit=True)
    window(draw, 208, 46, 15, 8)
    door(draw, 211, 67, 228, 86)
    lamp(draw, 208, 73)
    draw.rectangle((225, 62, 233, 69), fill=INK)
    draw.rectangle((228, 63, 230, 67), fill="#467a7b")
    draw.rectangle((227, 66, 231, 68), fill="#6fc0a7")
    draw.point((228, 67), fill="#d1e5be")
    draw.rectangle((175, 69, 203, 80), fill="#3b2e39")
    draw.line((175, 69, 175, 80), fill="#795c52")
    draw.line((176, 69, 201, 69), fill="#775147")
    draw.rectangle((176, 78, 202, 79), fill="#92664d")
    bottle(draw, 180, 70, "round", ("#407d78", "#65bba1", "#d3efd1", "#245055"))
    bottle(draw, 189, 69, "flask", ("#6a5689", "#b680c3", "#ead0ec", "#483863"))
    bottle(draw, 198, 69, "square", ("#637d48", "#b7bc56", "#f1e8a8", "#3d503b"))
    draw.line((174, 81, 204, 81), fill=INK)
    draw.line((175, 80, 203, 80), fill="#c08e62")
    draw.polygon([(174, 62), (201, 62), (205, 67), (172, 67)], fill="#3e6265")
    for x in (175, 183, 191, 199):
        draw.polygon([(x, 62), (x + 2, 62), (x + 2, 67), (x - 1, 67)],
                     fill="#88a28c")
    draw.line((172, 68, 205, 68), fill=INK)
    for x in (173, 204):
        draw.point((x, 69), fill="#b59b77")
        draw.line((x, 70, x, 74), fill="#5c865c", width=2)
        draw.point((x - 1, 71), fill="#a5aa71")

    slate_courses(draw, 171, 231, 10, 20, ("#374454", "#4e5f70", "#607686"))
    slate_courses(draw, 171, 235, 20, 42, ("#34494c", "#57716b", "#748d7c"))
    draw.line((171, 20, 232, 20), fill=INK, width=2)
    draw.line((172, 19, 232, 19), fill="#7a8f86")
    draw.rectangle((171, 41, 235, 43), fill=INK)
    draw.line((171, 41, 235, 41), fill="#778d81")
    flue(draw, 218, 11, 9)
    draw.rectangle((189, 29, 201, 37), fill="#4b6060")
    draw.rectangle((192, 30, 198, 35), fill=INK)
    draw.line((194, 31, 194, 34), fill="#6e8384")
    draw.polygon([(187, 29), (190, 25), (199, 25), (202, 29)], fill="#739292")
    draw.line((187, 29, 202, 29), fill=INK)


def main():
    source = Image.open(HERE / "chunky.png").convert("RGB")
    design = source.resize(GRID, Image.Resampling.NEAREST)
    draw = ImageDraw.Draw(design)
    smithy(draw)
    tavern(draw)
    apothecary(draw)
    # Both joins are a single edge, with short setbacks below their own eaves.
    draw.line([(68, 10), (68, 35), (65, 43)], fill="#747985")
    draw.line([(171, 10), (171, 41), (173, 42)], fill="#747985")
    draw.line([(65, 43), (68, 44), (71, 44)], fill=INK)
    draw.line([(169, 44), (171, 44), (171, 42), (175, 42)], fill=INK)
    enlarged = design.resize(source.size, Image.Resampling.NEAREST)
    # Keep the lane below the tavern steps at its exact comparison coordinates.
    source.paste(enlarged.crop((0, 0, 480, 180)), (0, 0))
    source.save(HERE / "bold.png")


if __name__ == "__main__":
    main()
