"""Opening rain, original vs worn paving. Run after study.py with Pillow and NumPy."""
from pathlib import Path
import numpy as np
from PIL import Image

OUT = Path(__file__).parent
W, H, N = 192, 144, 48
y, x = np.mgrid[:H, :W]
rng = np.random.default_rng(149)


def field(cx, cy, rx, ry):
    return np.exp(-((x-cx)/rx)**2-((y-cy)/ry)**2)


def patch(scale):
    grid = rng.standard_normal((H//scale, W//scale)).astype('float32')
    return np.array(Image.fromarray(grid).resize((W,H), Image.Resampling.BILINEAR))


def paving():
    # Loose courses bow around worn wheel tracks. Neighboring stones share
    # a joint, with a few longer blocks and small packing stones in between.
    u = x + .42*patch(3) + 1.2*patch(13)
    v = y + .36*patch(3) + 1.6*patch(16)
    best = np.full(x.shape, np.inf)
    second = best.copy()
    tone = np.zeros_like(best)
    for row in range(-6,H+10,9):
        left = -rng.integers(8,18)
        while left < W+6:
            width = rng.integers(6,17)
            cx, cy = left + width/2, row + rng.uniform(-1.8,1.8)
            left += width
            # Rounded, slightly squared stones. Distance to the runner-up
            # controls the dark joint and the bevel on either side.
            dx = (u-cx)/(width*.28+2.2)
            dy = (v-cy)/rng.uniform(3.8,5.4)
            dist = (dx**4 + dy**4)**.25
            tone = np.where(dist < best, rng.uniform(32,53), tone)
            second = np.minimum(second, np.maximum(best,dist))
            best = np.minimum(dist,best)

    gap = second-best
    face = np.clip((gap-.03)*3.7,0,1)
    ridge = np.clip(np.roll(face,1,axis=0)*-1+face,0,1)
    grain = patch(2)
    grit = rng.random(x.shape)
    value = 18 + (tone-18)*face + 5*patch(9) + 5*grain + 4*patch(3)
    value += 8*ridge + 4*(grit-.5)
    wet = field(42,83,29,14)+field(119,105,24,25)+field(82,29,22,9)+field(166,125,20,10)
    pools = np.clip((wet+.13*patch(3)+.06*grain-.48)*6,0,1)
    value *= 1-.47*pools
    stone = value[...,None]*[.76,1.08,1.54]+[4,9,21]
    shine = ridge*(grit>.61)*grit + (grit>.987)*.8
    stone += (pools*14+shine**2*42)[...,None]*[.42,1,1.75]
    stone += patch(6)[...,None]*[4,1,-2]
    stone *= (.68+.36*field(95,70,120,100)-.56*field(151,88,19,5))[...,None]
    return stone, shine, pools, grit


def image(arr):
    return Image.fromarray(np.clip(arr,0,255).astype('uint8')).convert('RGBA')


def tile(sheet, f):
    i,j = f%8*W, f//8*H
    return sheet.crop((i,j,i+W,j+H))


def render():
    ground,shine,pools,grit = paving()
    image(ground).save(OUT/'worn.png')
    original,light,lamp,rings,rain = [
        Image.open(OUT/(name+'.png')).convert('RGBA')
        for name in ('paving','light','lantern','rings','rain')]
    revised = Image.new('RGBA', light.size)
    frames = []
    # Short horizontal glints hug adjacent pixels on wet stone lips.
    glint = shine*1.55+(grit>.975)*.6+pools*grit**7
    spark = np.maximum(glint, .76*np.roll(glint,1,axis=1))
    spark += .36*np.roll(glint,-1,axis=1)
    for f in range(N):
        # Retain the same flame and wave timing, catching the new bevels.
        phase = np.pi*2*f/N
        wave = np.sin(y*1.7+phase*2)+np.sin(y*.7-phase*3)
        band = np.exp(-((x-115-wave*2)/10)**2-((y-100)/32)**2)
        glow = field(117,55,26,22)*.56+field(117,55,12,11)*.65
        strength = (glow+band*(.33+spark*(1.28+.17*wave))
                    +field(117,83,38,34)*(.18+shine*.56))*(1+.04*np.sin(phase*3))
        lit = image(strength[...,None]*[249,111,1]+np.maximum(strength-1,0)[...,None]*[30,72,12])
        revised.paste(lit,(f%8*W,f//8*H))
        frame = Image.new('RGB',(W*2+4,H),'#090f20')
        for i,(base,illum) in enumerate([(original,tile(light,f)),(image(ground),lit)]):
            view = image(np.asarray(base,dtype=float)[:,:,:3]+np.asarray(illum)[:,:,:3])
            for overlay in [tile(rings,f),lamp,tile(rain,f)]:
                view.alpha_composite(overlay)
            frame.paste(view,(i*(W+4),0))
        frames.append(frame.resize((frame.width*2,H*2),Image.Resampling.NEAREST))
    revised.save(OUT/'worn-light.png')
    frames[4].save(OUT/'stones.png')
    palette = frames[4].quantize(256)
    frames = [im.quantize(palette=palette,dither=Image.Dither.NONE) for im in frames]
    frames[0].save(OUT/'stones.gif',save_all=True,append_images=frames[1:],duration=60,loop=0,optimize=False)


if __name__ == '__main__':
    render()
