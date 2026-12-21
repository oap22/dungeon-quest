"""Check game framing and compare isolated boss silhouettes with the player."""
from pathlib import Path
from argparse import ArgumentParser
from PIL import Image

sample = Path(__file__).parent / "sample"
parser = ArgumentParser(description=__doc__)
parser.add_argument("boss", nargs="*", type=Path, help="Transparent native-size body PNG per standing phase")
args = parser.parse_args()

def metrics(image):
    """Return solid silhouette area and height in world pixels."""
    mask = image.convert("RGBA").getchannel("A").point(lambda a: 255 if a >= 128 else 0)
    bounds = mask.getbbox()
    if not bounds or not mask.histogram()[0]:
        raise ValueError("Use a non-empty sprite on transparent ground")
    return mask.histogram()[255], bounds[3]-bounds[1]

config = (sample / "project.godot").read_text().splitlines()
assert "window/size/viewport_width=960" in config
assert "window/size/viewport_height=540" in config
assert 'window/stretch/scale_mode="integer"' in config
sheet = Image.open(sample / "jog-north.png")
assert sheet.size == (480,432)
poses = [metrics(sheet.crop((x,y,x+80,y+108))) for x in range(0,480,80) for y in range(0,432,108)]
largest = max(area for area,_ in poses)
heights = [h for _,h in poses]
print(f"960 x 540. Player {min(heights)}–{max(heights)} px high. Largest silhouette {largest} px.")
failed = []
for path in args.boss:
    area,height = metrics(Image.open(path))
    print(f"{path.name}: {height} px tall, {area/largest:.2f}x player silhouette")
    if area <= largest:
        failed.append(path.name)
if failed:
    raise SystemExit("Boss body needs size review: "+", ".join(failed))
if not args.boss:
    print("No boss art supplied. Boss compliance unverified.")
