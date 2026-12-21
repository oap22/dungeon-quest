"""Compare three raster grids with the same empty street and camera."""

import argparse
from pathlib import Path
import sys

from PIL import Image

HERE = Path(__file__).resolve().parent
BUILDINGS = HERE.parent
FRAME_SIZE = (960, 540)
VERTICAL_SHIFT = 18
POSITIONS = {
    "smithy": (18, 24),
    "tavern": (258, 54),
    "apothecary": (674, 56),
}
VARIANTS = (
    ("a", FRAME_SIZE, None),
    ("b", (480, 270), 80),
    ("c", (320, 180), 52),
)


def straight_smithy():
    sys.path.insert(0, str(BUILDINGS))
    from draw import SIZE, SMITH_SETBACK, smithy

    building = Image.new("RGBA", SIZE)
    for _, layer in smithy(straight_roof=True):
        building.alpha_composite(layer.image)
    return building.crop((0, SMITH_SETBACK, SIZE[0], SIZE[1]))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--straight", action="store_true", help="Render the alternate B roof study.")
    args = parser.parse_args()
    base = Image.open(BUILDINGS / "scene/paving.png")
    base.alpha_composite(Image.open(BUILDINGS / "scene/reflections.png"))
    for building, position in POSITIONS.items():
        if building == "smithy" and args.straight:
            base.alpha_composite(straight_smithy())
        else:
            base.alpha_composite(Image.open(BUILDINGS / "modules" / f"{building}.png"), position)

    frame = Image.new("RGB", FRAME_SIZE)
    frame.paste(base.crop((0, VERTICAL_SHIFT, 960, 540)))
    # Extend by one strip of the same paving to hold the camera's native height.
    frame.paste(base.crop((0, 504, 960, 522)), (0, 522))
    variants = (("straight-b", (480, 270), 80),) if args.straight else VARIANTS
    for name, size, colors in variants:
        variant = frame
        if colors:
            # Average texture detail into larger clusters and reuse fewer shades.
            # Leave dithering disabled to avoid a fine checkerboard on the lower grids.
            variant = frame.resize(size, Image.Resampling.BOX)
            variant = variant.quantize(colors=colors, dither=Image.Dither.NONE).convert("RGB")
        variant.save(HERE / f"{name}.png")


if __name__ == "__main__":
    main()
