"""Encode synchronized Godot captures using integer scaling for each panel."""
from pathlib import Path
import subprocess
import sys
import imageio_ffmpeg as ff
from PIL import Image

root = Path(__file__).parent
source = root/'sample/.godot'
detailed = "--detailed" in sys.argv
village = detailed or "--village" in sys.argv
name = "village-distance" if village else "camera-distance"
prefix = "village" if village else "wide"
if detailed:
    name, prefix = "detailed-distance", "detailed"
width,height = (576,324) if village else (384,216)
x,y = (144,130) if village else (96,86)
w,h = width*3,height*3
video = root/(name+".mp4")
with Image.open(source/(prefix+"-panels.png" if village else "panels.png")) as panels:
    assert panels.size == (2*w+16,h)
    panels.convert("RGB").save(root/(name+".png"))
if village and not detailed:
    for i in range(423):
        with Image.open(source/f"wide{i:03d}.png") as old, Image.open(source/f"village{i:03d}.png") as new:
            assert old.tobytes()==new.crop((x,y,x+width,y+height)).tobytes(),i
    print("423 matched prior wide view")
filters = (f"split=2[a][b];[a]crop={width}:{height}:{x}:{y},scale={w}:{h}:flags=neighbor,"
           f"pad={w+16}:{h}:0:0:color=0x101926[l];[b]scale={w}:{h}:flags=neighbor[r];"
           "[l][r]hstack")
subprocess.run([ff.get_ffmpeg_exe(),'-loglevel','error','-y','-framerate','60',
                '-i',str(source/f'{prefix}%03d.png'),'-frames:v','308' if detailed else '423','-filter_complex',filters,
                '-vcodec','libx264','-crf','13','-pix_fmt','yuv420p','-movflags','+faststart',
                str(video)],check=True)
print(ff.count_frames_and_secs(str(video)))
