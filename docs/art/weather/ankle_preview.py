"""Compare the old and updated profile at identical walking phases."""
from pathlib import Path
from PIL import Image
root=Path(__file__).parent
sheets=[Image.open(root/'sample'/name) for name in ('walk-half.png','joined-east.png')]
frames=[]
for f in range(24):
    x,y=f%6*80,f//6*108
    pair=Image.new('RGB',(134,60),'#405670')
    for k,sheet in enumerate(sheets):
        sprite=sheet.crop((x+9,y+43,x+75,y+103))
        pair.paste(sprite,(68*k,0),sprite)
    frames.append(pair.resize((670,300),Image.Resampling.NEAREST))
frames[0].save(root/'ankles.gif',save_all=True,append_images=frames[1:],loop=0,duration=120)
