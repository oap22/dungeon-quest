"""Draw adjoining roof courses and stepped flashing on the native B grid."""

from pathlib import Path

from PIL import Image, ImageDraw

HERE = Path(__file__).resolve().parent
FLASHING = (91, 96, 104)
FOLDED_EDGE = (57, 60, 72)
EAVE_SHADOW = (42, 39, 50)


def extend_courses(output, original, source_x, first_x, last_x, top, bottom):
    """Copy the existing tile course across a narrow strip at the same roof height."""
    strip_width = 7
    courses = original.crop((source_x, top, source_x + strip_width, bottom))
    for x in range(first_x, last_x, strip_width):
        width = min(strip_width, last_x - x)
        output.paste(courses.crop((0, 0, width, courses.height)), (x, top))


def main():
    original = Image.open(HERE / "straight-b.png").convert("RGB")
    joined = original.copy()

    # Slate and clay meet above the recessed smithy. Preserve the eave return.
    extend_courses(joined, original, 143, 134, 143, 18, 92)
    extend_courses(joined, original, 121, 130, 138, 18, 73)

    # Bring both roofs up to the party seam. Sample inside each hip so the wedge
    # receives genuine courses, including each roof's ridge and eave trim.
    extend_courses(joined, original, 320, 331, 343, 18, 92)
    extend_courses(joined, original, 363, 343, 360, 19, 88)

    flashing = ImageDraw.Draw(joined)
    flashing.line([(137, 18), (137, 71), (134, 73)], fill=FOLDED_EDGE, width=2)
    flashing.line([(137, 18), (137, 69)], fill=FLASHING)
    flashing.line([(128, 72), (134, 72), (129, 89), (144, 89)], fill=EAVE_SHADOW, width=2)
    flashing.line([(130, 69), (135, 69), (137, 67)], fill=FLASHING)

    flashing.line([(342, 18), (342, 89)], fill=FOLDED_EDGE, width=2)
    flashing.line([(342, 19), (342, 84)], fill=FLASHING)
    flashing.line([(334, 89), (342, 89), (342, 86), (352, 86)], fill=EAVE_SHADOW, width=2)
    flashing.line([(342, 84), (351, 84)], fill=FLASHING)

    joined.save(HERE / "joined-b.png")


if __name__ == "__main__":
    main()
