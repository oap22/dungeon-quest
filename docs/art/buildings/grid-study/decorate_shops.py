"""Paint readable trade details directly on the native medium-grid street."""

from pathlib import Path

from PIL import Image, ImageDraw

HERE = Path(__file__).resolve().parent
INK = "#25242d"


def smithy(draw):
    # Firebrick and coals inside the existing stone opening.
    draw.rectangle((36, 123, 68, 140), fill="#35303a")
    draw.rectangle((37, 124, 67, 137), fill="#503831")
    for y, starts in ((125, (37, 43, 60, 65)), (129, (37, 41, 63)),
                      (133, (37, 42, 63, 66))):
        draw.line((37, y, 67, y), fill="#684638")
        for x in starts:
            draw.line((x, y, x, y + 2), fill="#3e2d30")
    draw.polygon([(42, 137), (42, 129), (46, 125), (59, 125), (64, 129),
                  (64, 137)], fill="#2e252b")
    draw.line([(41, 137), (41, 129), (45, 125), (59, 125), (64, 129)], fill="#a36143")
    draw.line([(45, 126), (58, 126), (63, 130)], fill="#6b4638")
    draw.polygon([(43, 137), (44, 134), (47, 133), (48, 129), (50, 133),
                  (53, 131), (54, 128), (56, 133), (59, 132), (61, 136),
                  (63, 136), (63, 137)], fill="#d95f32")
    draw.polygon([(47, 137), (48, 134), (50, 135), (53, 134), (54, 132),
                  (56, 135), (60, 135), (61, 137)], fill="#ffaf4f")
    draw.line((47, 137, 58, 137), fill="#ffe395")
    draw.point([(46, 129), (57, 130), (60, 127)], fill="#ed9a53")
    draw.line((36, 139, 68, 139), fill="#855644")
    draw.line((42, 140, 64, 140), fill="#a97455")
    draw.line((46, 141, 50, 141), fill="#a76c49")
    draw.line((55, 141, 58, 141), fill="#9a674b")
    draw.point([(34, 134), (69, 137), (70, 138)], fill="#8c6048")

    # The horn points left, with a bright top edge and a dark waist.
    draw.polygon([(51, 157), (58, 154), (73, 154), (78, 157), (72, 159), (54, 159)],
                 fill="#242632")
    draw.polygon([(58, 149), (70, 149), (72, 156), (58, 157)], fill="#503b35")
    draw.line((60, 152, 60, 155), fill="#855c45")
    draw.polygon([(49, 146), (57, 145), (74, 145), (74, 148), (68, 149),
                  (66, 152), (70, 152), (71, 154), (58, 154), (59, 152),
                  (61, 151), (59, 149), (54, 149)], fill="#2a323e")
    draw.line([(49, 146), (57, 145), (73, 145)], fill="#aeb2ad")
    draw.line((57, 145, 63, 145), fill="#c6a381")
    draw.line([(53, 147), (59, 148), (72, 147)], fill="#6c7b84")
    draw.line((61, 153, 68, 153), fill="#626c74")
    # Hammer hangs beside the forge; the diagonal handle leaves a clean silhouette.
    draw.line([(79, 146), (85, 136)], fill="#2e2b32", width=3)
    draw.line([(79, 146), (85, 137)], fill="#a67952")
    draw.polygon([(80, 134), (83, 132), (88, 135), (86, 138)], fill="#343943")
    draw.line([(80, 134), (83, 132), (88, 135)], fill="#a6aaa0")


def barrel(draw, x, y, width, height):
    right = x + width
    base = y + height
    draw.polygon([(x - 2, base - 1), (right + 2, base - 1), (right + 3, base + 1),
                  (x - 1, base + 2)], fill="#252633")
    draw.polygon([(x, y + 2), (x + 2, y), (right - 2, y), (right, y + 2),
                  (right + 1, base - 3), (right - 1, base), (x + 1, base),
                  (x - 1, base - 3)], fill="#704a36")
    draw.line((x, y + 4, x, base - 3), fill="#9b6746")
    draw.line((right, y + 4, right, base - 2), fill="#473235")
    for stave in range(x + 2, right - 1, 3):
        draw.line((stave, y + 3, stave, base - 1), fill="#543a34")
    for hoop in (y + 4, base - 2):
        draw.line((x, hoop, right, hoop), fill="#30313b")
        draw.line((x + 1, hoop, x + 3, hoop), fill="#70717a")
    draw.polygon([(x + 1, y + 1), (x + 3, y), (right - 3, y),
                  (right - 1, y + 1), (right - 2, y + 2), (x + 2, y + 2)], fill="#463235")
    draw.line((x + 3, y, right - 3, y), fill="#b88a5b")


def tavern(draw):
    # A pale foam cap and a separated handle read at 1× on the wooden sign.
    draw.polygon([(312, 126), (329, 126), (329, 138), (322, 141),
                  (312, 138)], fill=INK)
    draw.line([(313, 126), (328, 126), (328, 137), (322, 140), (313, 138),
               (313, 127)], fill="#856452")
    draw.polygon([(316, 130), (324, 130), (323, 137), (317, 137)], fill="#d78c41")
    draw.line([(324, 131), (326, 131), (326, 134), (324, 135)], fill="#ffe6a3")
    draw.line((318, 132, 318, 136), fill="#ffc366")
    draw.line((322, 133, 322, 136), fill="#98603a")
    draw.polygon([(316, 129), (318, 129), (318, 128), (322, 128),
                  (322, 129), (324, 129), (324, 131), (320, 131), (320, 132),
                  (318, 132), (318, 131), (316, 131)], fill="#f6e6bc")
    barrel(draw, 268, 163, 10, 10)
    barrel(draw, 279, 165, 8, 8)
    barrel(draw, 207, 165, 8, 9)

    # A candle and counter in the back of the open room.
    draw.line((235, 151, 252, 151), fill="#966042")
    draw.line((236, 152, 251, 152), fill="#563a31")
    draw.rectangle((243, 147, 244, 150), fill="#e1ac69")
    draw.point((243, 146), fill="#fff0b6")
    draw.line((238, 159, 251, 159), fill="#ebb363")
    draw.line((233, 165, 257, 165), fill="#ce8c51")


def flask(draw, x, base, height, width, glass, liquid, shine):
    top = base - height
    half = width // 2
    draw.rectangle((x - 1, top + 1, x + 1, top + 4), fill=glass)
    draw.line((x - 1, top, x + 1, top), fill="#c99570")
    draw.polygon([(x - 1, top + 3), (x + 1, top + 3), (x + half, top + 6),
                  (x + half, base - 1), (x + half - 1, base),
                  (x - half + 1, base), (x - half, base - 1), (x - half, top + 6)],
                 fill=glass)
    draw.rectangle((x - half + 1, top + 7, x + half - 1, base - 1), fill=liquid)
    draw.line((x - half + 1, top + 6, x - half + 1, base - 2), fill=shine)
    draw.point((x, top + 2), fill=shine)
    draw.line((x - half + 1, base, x + half - 1, base), fill="#26313a")


def apothecary(draw):
    # Weathered alternating canvas panels, with the underside in shadow.
    draw.polygon([(349, 126), (402, 126), (409, 136), (344, 136)], fill="#335256")
    for left in (350, 365, 380, 395):
        offset = (left - 374) // 8
        draw.polygon([(left, 126), (left + 5, 126), (left + 7 + offset, 136),
                      (left + offset, 136)], fill="#698079")
        draw.line((left + 1, 127, left + offset, 135), fill="#82958a")
    draw.line((347, 137, 409, 137), fill="#24383f")
    draw.line((347, 138, 409, 138), fill="#4d615f")
    draw.rectangle((354, 143, 401, 157), fill="#3c3032")
    draw.line((355, 144, 400, 144), fill="#795647")
    draw.line((355, 156, 400, 156), fill="#9b6749")
    for bottle in (
        (357, 156, 10, 5, "#38716c", "#54b4a0", "#a1e1bf"),
        (364, 155, 11, 5, "#574874", "#a783cb", "#dac1e5"),
        (372, 156, 13, 7, "#456a49", "#95be60", "#d5e7a0"),
        (380, 156, 10, 7, "#643e53", "#bd6b7a", "#edadb0"),
        (389, 156, 12, 7, "#365a81", "#658ec7", "#acd9e6"),
        (397, 156, 10, 5, "#715d3d", "#cc984e", "#f1d799"),
    ):
        flask(draw, *bottle)
    draw.line((352, 158, 402, 158), fill="#b47f56")
    for x, drop in ((347, 0), (407, 2)):
        draw.line((x, 139, x, 144 + drop), fill="#b3a17c")
        draw.polygon([(x - 1, 143 + drop), (x + 1, 143 + drop),
                      (x + 3, 147 + drop), (x + 1, 151 + drop),
                      (x - 1, 150 + drop), (x - 3, 147 + drop)], fill="#405c49")
        draw.line([(x, 145 + drop), (x - 1, 148 + drop), (x - 1, 150 + drop)], fill="#82a172")
        draw.point((x + 2, 147 + drop), fill="#a2aa72")
    draw.rectangle((453, 129, 462, 136), fill=INK)
    flask(draw, 457, 138, 10, 7, "#497b77", "#63b6a9", "#c2ecd1")


def main():
    image = Image.open(HERE / "joined-b.png").convert("RGB")
    draw = ImageDraw.Draw(image)
    smithy(draw)
    tavern(draw)
    apothecary(draw)
    image.save(HERE / "shops-b.png")


if __name__ == "__main__":
    main()
