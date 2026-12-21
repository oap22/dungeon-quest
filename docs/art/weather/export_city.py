"""Check the rendered camera path against the actual quay, then encode at 2x."""
from pathlib import Path
import json
import subprocess
import numpy as np
import imageio_ffmpeg as ff
from PIL import Image

root=Path(__file__).parent
source=root/'sample/.godot'
data=root/'sample/city'
route=json.loads((data/'route.json').read_text())
xy=np.array([(s['x'],s['y']) for s in route])
quay=np.asarray(Image.open(data/'quay.png'))
count=int(np.ceil(len(route)*60/32))
scores=[]
positions=[]
for i in range(count):
    t=i/60
    at=np.clip(t*32+np.arange(-24,25),0,len(route)-1)
    x,y=[np.interp(at,np.arange(len(route)),axis).mean() for axis in xy.T]
    q=np.clip((t-7)/4,0,1)
    left=int(np.clip(x-75,480,960).round())-480
    top=int(round(y-54-60*q*q*(3-2*q)))-270+120
    positions.append((left,top))
    frame=Image.open(source/f'city{i:03d}.png').convert('RGB')
    assert frame.size==(960,540)
    arr=np.asarray(frame)
    match=(arr[::8,::8]==quay[top:top+540:8,left:left+960:8]).all(axis=2).mean()
    scores.append(match)
    if i in (112,370,667):
        frame.save(root/f'city-{i}.png')
print('Minimum sampled background agreement',min(scores),'at',np.argmin(scores))
print('Maximum per-axis camera change',np.abs(np.diff(positions,axis=0)).max(axis=0))
assert min(scores)>.60
video=root/'city.mp4'
subprocess.run([ff.get_ffmpeg_exe(),'-loglevel','error','-y','-framerate','60',
    '-i',str(source/'city%03d.png'),'-frames:v',str(count),'-vf','scale=1920:1080:flags=neighbor',
    '-c:v','libx264','-pix_fmt','yuv420p','-crf','13','-movflags','+faststart',str(video)],check=True)
print(ff.count_frames_and_secs(str(video)))
assert ff.count_frames_and_secs(str(video))[0]==count
