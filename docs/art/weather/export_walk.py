"""Encode actual viewport captures. Run after crossing.tscn -- --capture."""
from pathlib import Path
import subprocess
from PIL import Image
import numpy as np
import imageio_ffmpeg as ff

root=Path(__file__).parent
source=root/'sample/.godot'
frames=[Image.open(source/f'pass{i:03d}.png').convert('RGB') for i in range(423)]
assert all(f.size==(384,216) for f in frames)
# Match road pixels at the expected Camera2D offset, away from the hero and light.
street=np.asarray(Image.open(root/'sample/street.png'))[:,:,:3]
matches=[]
for i,frame in enumerate(frames):
    offset=32+round(i*32/(60*.88))
    a=np.asarray(frame)[15:30]
    b=street[16:31,offset:offset+384]
    matches.append(np.all(a==b,axis=2).mean())
print('Minimum exact road pixels in camera strip',min(matches))
assert min(matches)>.85
frames[175].resize((768,432),Image.Resampling.NEAREST).save(root/'crossing.png')
subprocess.run([ff.get_ffmpeg_exe(),'-loglevel','error','-y','-framerate','60','-i',
                str(source/'pass%03d.png'),'-frames:v','423','-vf','scale=1152:648:flags=neighbor',
                '-vcodec','libx264','-crf','11','-pix_fmt','yuv420p','-movflags','+faststart',
                str(root/'crossing.mp4')],check=True)
print(ff.count_frames_and_secs(str(root/'crossing.mp4')))
palette=frames[175].quantize(256)
gif=[f.quantize(palette=palette,dither=Image.Dither.NONE) for f in frames[::2]]
gif[0].save(root/'crossing.gif',save_all=True,append_images=gif[1:],loop=0,
            duration=[30,40,30]*70+[30,20],optimize=False)
