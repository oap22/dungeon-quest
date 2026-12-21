"""Redraw architecture at 480 × 270 with larger shapes and fewer shades."""

from pathlib import Path

from PIL import Image, ImageDraw

HERE = Path(__file__).resolve().parent
INK = "#262532"
FLASHING = "#747985"
SLATE = ("#293646", "#3e566a", "#486579", "#698293")
SLATE_SHADE = ("#293344", "#354659", "#3c4e62", "#526678")
CLAY = ("#462e41", "#74484e", "#835253", "#a26b63")
CLAY_SHADE = ("#3d2c3b", "#563b47", "#62414b", "#79525a")
MOSS = ("#2d3c42", "#465a59", "#526863", "#728176")


def courses(image, polygon, top, bottom, width, rise, colors):
    mortar, main, accent, edge = colors
    layer = Image.new("RGB", image.size, mortar)
    brush = ImageDraw.Draw(layer)
    left = min(x for x, _ in polygon)
    right = max(x for x, _ in polygon)
    for row, y in enumerate(range(top, bottom + 1, rise)):
        for column, x in enumerate(range(left - width + (row % 2) * (width // 2), right + 1, width)):
            tile = accent if (column + row * 2) % 5 in (1, 2) else main
            brush.polygon([(x, y), (x + width - 2, y), (x + width - 2, y + rise - 3),
                           (x + width - 4, y + rise - 2), (x + 2, y + rise - 2),
                           (x, y + rise - 4)], fill=tile)
            brush.rectangle((x + 2, y + rise - 3, x + width - 6, y + rise - 2),
                            fill=edge if (column + row) % 3 else tile)
    mask = Image.new("L", image.size)
    ImageDraw.Draw(mask).polygon(polygon, fill=255)
    image.paste(layer, (0, 0), mask)


def chimney(draw, x, y, height, front, side):
    draw.polygon([(x, y + 5), (x + 14, y + 5), (x + 14, y + height),
                  (x + 11, y + height + 2), (x, y + height + 2)], fill=side)
    draw.rectangle((x, y + 6, x + 9, y + height), fill=front)
    for offset in range(11, height, 6):
        draw.line((x, y + offset, x + 9, y + offset), fill=side, width=2)
    draw.polygon([(x - 2, y + 3), (x + 3, y), (x + 16, y), (x + 16, y + 4),
                  (x + 11, y + 7), (x - 2, y + 7)], fill="#797680")
    draw.polygon([(x + 2, y + 3), (x + 5, y + 1), (x + 14, y + 1), (x + 10, y + 4),
                  (x + 2, y + 4)], fill="#30303c")
    draw.line((x, y + 6, x + 10, y + 6), fill="#a0928d")


def roofs(image):
    courses(image, [(12, 5), (137, 5), (137, 39), (12, 39)], 5, 39, 13, 8, SLATE_SHADE)
    courses(image, [(12, 39), (137, 39), (137, 70), (12, 70)], 39, 70, 13, 8, SLATE)
    courses(image, [(138, 19), (341, 19), (341, 42), (138, 42)], 19, 42, 14, 8, CLAY_SHADE)
    courses(image, [(138, 42), (341, 42), (341, 88), (130, 88), (135, 70)],
            42, 88, 14, 8, CLAY)
    courses(image, [(343, 20), (462, 20), (465, 41), (343, 41)],
            20, 41, 13, 8, SLATE_SHADE)
    courses(image, [(343, 41), (465, 41), (470, 84), (343, 84)], 41, 84, 13, 8, MOSS)

    draw = ImageDraw.Draw(image)
    for left, right, y, color in ((12, 137, 39, SLATE[3]), (138, 341, 42, CLAY[3]),
                                  (343, 465, 41, MOSS[3])):
        draw.line((left, y, right, y), fill=INK, width=4)
        draw.line((left, y - 1, right, y - 1), fill=color, width=2)
        for x in range(left + 4, right - 1, 12):
            draw.line((x, y - 1, x, y), fill=INK)
    for left, right, y, color in ((12, 137, 70, SLATE[3]), (130, 341, 88, CLAY[3]),
                                  (343, 470, 84, MOSS[3])):
        draw.line((left, y, right, y), fill=INK, width=3)
        draw.line((left, y - 1, right, y - 1), fill=color)
    draw.line([(137, 19), (137, 69), (134, 72), (129, 88)], fill=INK, width=2)
    draw.line((137, 19, 137, 69), fill=FLASHING)
    draw.line([(342, 19), (342, 88), (342, 85), (351, 85)], fill=INK, width=2)
    draw.line((342, 19, 342, 83), fill=FLASHING)

    chimney(draw, 103, 12, 21, "#626671", "#393c4b")
    chimney(draw, 295, 22, 27, "#67616b", "#3e3948")
    chimney(draw, 436, 21, 19, "#60656c", "#3b414e")

    # Slope the tile courses down each side of the cross gable.
    draw.polygon([(241, 46), (241, 70), (208, 91), (223, 66)], fill="#573a4c")
    draw.polygon([(241, 46), (260, 66), (276, 91), (241, 70)], fill="#89534f")
    for line in (
        [(232, 57), (232, 77)], [(226, 64), (223, 82)], [(219, 73), (214, 87)],
        [(249, 55), (250, 75)], [(255, 61), (259, 81)], [(263, 71), (269, 86)],
    ):
        draw.line(line, fill="#4b3141", width=2)
    draw.line([(241, 47), (241, 70)], fill="#af7969", width=2)
    draw.line([(249, 56), (250, 67)], fill="#aa6b60", width=2)
    draw.line([(257, 66), (260, 76)], fill="#aa6b60", width=2)
    draw.polygon([(208, 92), (241, 70), (275, 92)], fill="#65514d")
    draw.line([(207, 92), (241, 70), (276, 92)], fill=INK, width=4)
    draw.line([(208, 90), (241, 69), (275, 90)], fill="#ae786b", width=2)
    draw.rectangle((235, 78, 247, 90), fill=INK)
    draw.rectangle((237, 80, 245, 88), fill="#d69252")
    draw.rectangle((239, 82, 244, 87), fill="#f3bf70")
    draw.line((241, 80, 241, 88), fill="#68463a")
    draw.line((209, 92, 273, 92), fill=INK, width=2)

    draw.rectangle((377, 60, 403, 76), fill="#405352")
    draw.rectangle((383, 61, 395, 74), fill=INK)
    draw.rectangle((385, 63, 393, 72), fill="#35434f")
    draw.line((389, 64, 389, 71), fill="#617178")
    draw.polygon([(373, 61), (380, 50), (399, 50), (406, 61)], fill="#3c5559")
    draw.polygon([(380, 50), (399, 50), (404, 58), (375, 58)], fill="#597275")
    for x in (382, 389, 396):
        draw.line((x, 51, x, 58), fill="#78908b", width=2)
    draw.line((374, 61, 405, 61), fill=INK, width=2)


def trim(draw):
    # Opaque trim groups small surface marks into a few connected bands.
    for left, right, y in ((17, 130, 106), (146, 332, 122), (347, 464, 121)):
        draw.line((left, y, right, y), fill=INK, width=4)
        draw.line((left, y - 2, right, y - 2), fill="#746365", width=2)
    # Coarse ashlar around the forge and solid plaster shapes between the upper windows.
    for box, color in (
        ((18, 81, 43, 85), "#626876"), ((20, 86, 31, 90), "#4e5768"),
        ((21, 92, 47, 97), "#535d6f"), ((17, 99, 36, 102), "#697081"),
        ((55, 81, 74, 84), "#525d6c"), ((77, 88, 93, 92), "#626876"),
        ((18, 112, 37, 115), "#606675"), ((18, 118, 30, 122), "#515768"),
        ((18, 128, 29, 133), "#626876"), ((19, 135, 30, 139), "#53586a"),
        ((224, 96, 259, 102), "#7c6659"), ((224, 103, 260, 118), "#756052"),
        ((404, 94, 416, 105), "#64706b"), ((406, 107, 416, 117), "#5c6764"),
    ):
        draw.rectangle(box, fill=color)


def trade_details(draw):
    # Three graphic flames in the existing forge housing; keep the entrance clear.
    draw.rectangle((36, 123, 68, 139), fill="#583931")
    draw.polygon([(38, 138), (38, 128), (43, 124), (61, 124), (66, 128),
                  (66, 138)], fill="#302730")
    draw.line([(38, 136), (38, 128), (43, 124), (61, 124), (65, 127)],
              fill="#a66649", width=2)
    draw.polygon([(41, 138), (41, 134), (45, 134), (45, 129), (48, 132), (51, 132),
                  (53, 126), (57, 131), (60, 133), (62, 130), (65, 136),
                  (65, 139), (41, 139)], fill="#e4743e")
    draw.polygon([(44, 138), (48, 136), (51, 136), (54, 131), (57, 136),
                  (61, 136), (62, 138), (60, 139), (44, 139)], fill="#ffd279")
    draw.line((39, 140, 66, 140), fill="#9e6146", width=2)
    draw.line((49, 145, 73, 145), fill="#acb4b2", width=2)

    # Big tankard with a dark hole in the handle so its shape is obvious at 1×.
    draw.line((312, 124, 332, 124), fill="#89705d", width=2)
    draw.polygon([(310, 126), (332, 126), (332, 139), (323, 143), (310, 140)], fill=INK)
    draw.line([(310, 127), (331, 127), (331, 138), (323, 142), (310, 139)], fill="#80604d")
    draw.line([(324, 131), (328, 131), (328, 136), (325, 137)], fill="#f1cc82", width=2)
    draw.polygon([(314, 130), (325, 130), (324, 138), (316, 138)], fill="#e8a348")
    draw.rectangle((317, 131, 319, 136), fill="#ffce6a")
    draw.line((323, 133, 323, 137), fill="#ad683c", width=2)
    draw.polygon([(313, 130), (313, 128), (316, 128), (316, 127), (322, 127),
                  (322, 128), (325, 128), (326, 131), (322, 131), (322, 132),
                  (319, 132), (319, 131), (313, 131)], fill="#fff0c5")

    # Fewer, bigger gaps between bottle silhouettes and a thick shop shelf.
    draw.rectangle((353, 142, 401, 158), fill="#372d34")
    draw.line((354, 142, 400, 142), fill="#86604b", width=2)
    for x, y, color, shine in (
        (359, 147, "#68bda8", "#c2ead0"), (371, 145, "#9bbd53", "#e2eaa1"),
        (383, 144, "#aa79c6", "#e0bfe7"), (396, 147, "#db9060", "#ffdc9e"),
    ):
        draw.rectangle((x - 2, y, x + 2, y + 5), fill=color)
        draw.line((x - 2, y, x + 2, y), fill="#c89a70", width=2)
        draw.polygon([(x - 2, y + 3), (x + 2, y + 3), (x + 4, y + 6),
                      (x + 4, 156), (x + 2, 157), (x - 3, 157),
                      (x - 4, 155), (x - 4, y + 6)], fill=color)
        draw.line((x - 2, y + 6, x - 2, 154), fill=shine, width=2)
    draw.line((351, 158, 404, 158), fill="#c18c60", width=2)
    draw.line((351, 160, 404, 160), fill=INK, width=2)


def main():
    image = Image.open(HERE / "shops-b.png").convert("RGB")
    roofs(image)
    draw = ImageDraw.Draw(image)
    trim(draw)
    trade_details(draw)
    image.save(HERE / "chunky.png")


if __name__ == "__main__":
    main()
