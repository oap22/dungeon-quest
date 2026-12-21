"""Encode the northbound pass, verifying the camera and all captured frames."""
from pathlib import Path
import sys
import subprocess
import imageio_ffmpeg as ff
from PIL import Image
import numpy as np

out=Path(__file__).parent
src=out/'sample/.godot'
street=np.asarray(Image.open(out/'sample/city-square.png'))[:,:,:3]
name=sys.argv[1]
duration={'arrival':8.64,'jog':4.5}[name]
count=int(np.ceil(duration*60))
match=[]
for i in range(count):
    frame=Image.open(src/f'{name}{i:03d}.png').convert('RGB')
    assert frame.size==(960,540)
    offset=15+round(80*(1-i/60/duration))
    # Avoid .5 ties between floating-point rounding modes.
    crop=np.asarray(frame)[100:160,150:330]
    match.append(max((crop==street[100+j:160+j,150:330]).all(axis=2).mean()
                     for j in [offset-1,offset,offset+1]))
    if i==round(.45*count):
        frame.save(out/f'{name}.png')
print('Minimum matched background',min(match))
assert min(match)>.85
video=out/f'{name}.mp4'
subprocess.run([ff.get_ffmpeg_exe(),'-loglevel','error','-y','-framerate','60',
    '-i',str(src/(name+'%03d.png')),'-frames:v',str(count),'-vf','scale=1920:1080:flags=neighbor',
    '-c:v','libx264','-pix_fmt','yuv420p','-crf','12','-movflags','+faststart',str(video)],check=True)
print(ff.count_frames_and_secs(str(video)))
assert ff.count_frames_and_secs(str(video))[0]==count
