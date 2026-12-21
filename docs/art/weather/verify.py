"""Check Godot 4.5.1 lossless imports and make the standalone opening preview."""
from io import BytesIO
from pathlib import Path
import numpy as np
from PIL import Image, ImageChops

ROOT = Path(__file__).parent
SAMPLE = ROOT / "sample"


def imported(name):
    source = ROOT / (name + ".png")
    assert source.read_bytes() == (SAMPLE / source.name).read_bytes(), name
    cache = next((SAMPLE / ".godot/imported").glob(source.name + "-*.ctex"))
    # This particular Godot import contains a single lossless WebP payload.
    raw = cache.read_bytes()
    texture = Image.open(BytesIO(raw[raw.index(b"RIFF"):])).convert("RGBA")
    expected = Image.open(source).convert("RGBA")
    assert texture.size == expected.size
    assert texture.getchannel("A").tobytes() == expected.getchannel("A").tobytes()
    visible = np.asarray(expected)[:,:,3] > 0
    assert np.array_equal(np.asarray(texture)[visible], np.asarray(expected)[visible]), name
    return texture


def tile(sheet, frame):
    x, y = frame % 8 * 192, frame // 8 * 144
    return sheet.crop((x, y, x+192, y+144))


ground, light, rings, lamp, rain = map(imported, ["worn","worn-light","rings","lantern","rain"])
frames = []
for f in range(48):
    frame = ImageChops.add(ground, tile(light, f))
    for layer in (tile(rings, f), lamp, tile(rain, f)):
        frame.alpha_composite(layer)
    frames.append(frame.convert("RGB").resize((384,288), Image.Resampling.NEAREST))
assert frames[4].tobytes() == Image.open(ROOT / "stones.png").crop((392,0,776,288)).tobytes()
assert len({frame.tobytes() for frame in frames}) == 48
values = np.asarray(frames, dtype=np.int16)
changes = np.abs(values - np.roll(values, 1, axis=0)).mean(axis=(1,2,3))
print("RGB mean absolute change, wrap / internal min / internal max:", changes[0], changes[1:].min(), changes[1:].max())
assert changes[1:].min() <= changes[0] <= changes[1:].max()
palette = frames[4].quantize(256)
gif = [frame.quantize(palette=palette, dither=Image.Dither.NONE) for frame in frames]
gif[0].save(ROOT / "opening.gif", save_all=True, append_images=gif[1:], duration=60, loop=0, optimize=False)
print("PASS: 5 imported textures, 48 distinct composites, exact reference frame 4")

# Optional GPU comparison using check.gd --capture. Use the original PNGs
# for the reference, before GIF quantization or Godot's texture import.
if (SAMPLE / ".godot/frame00.png").exists():
    captures = [Image.open(SAMPLE / f".godot/frame{i:02}.png").convert("RGB") for i in range(49)]
    assert captures[0].tobytes() == captures[-1].tobytes()
    assert all(im.size == (192,144) for im in captures)
    assert len({im.tobytes() for im in captures}) == 48
    ground, light, rings, lamp, rain = [
        Image.open(ROOT / (name+".png")).convert("RGBA")
        for name in ("worn","worn-light","rings","lantern","rain")]
    pairs, errors = [], []
    for f, actual in enumerate(captures[:-1]):
        ref = ImageChops.add(ground, tile(light,f))
        for layer in (tile(rings,f),lamp,tile(rain,f)):
            ref.alpha_composite(layer)
        ref = ref.convert("RGB")
        errors.append(np.abs(np.asarray(ref,dtype=np.int16)-np.asarray(actual)))
        pair = Image.new("RGB",(388,144),"#090f20")
        pair.paste(ref)
        pair.paste(actual,(196,0))
        pairs.append(pair.resize((776,288),Image.Resampling.NEAREST))
    err = np.stack(errors)
    print("GPU wrap identical, RGB max / mean error, exact pixels %:",err.max(),err.mean(),100*(err.max(axis=3)==0).mean())
    pairs[4].save(ROOT/"engine.png")
    captures[4].save(ROOT/"godot-native.png")
    pal = pairs[4].quantize(256)
    loop = [pair.quantize(palette=pal,dither=Image.Dither.NONE) for pair in pairs]
    loop[0].save(ROOT/"engine.gif",save_all=True,append_images=loop[1:],duration=60,loop=0,optimize=False)
    assert err.max() <= 1, "GPU differs from source by more than one 8-bit level"
