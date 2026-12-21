"""Compare the two existing east poses at similar visible height."""
from pathlib import Path
from PIL import Image
root=Path(__file__).parent
walk=Image.open(root/"sample/Walk.png").convert("RGBA")
detailed=Image.open(root/"sample/walk-east.png").convert("RGBA")
panel=Image.new("RGB",(640,316),"#19283e")
for i,frame in enumerate([walk.crop((160*18,320,160*19,480)),detailed.crop((0,0,160,216))]):
    sprite=frame.crop(frame.getbbox())
    print(sprite.size)
    sprite=sprite.resize((round(262*sprite.width/sprite.height),262),Image.Resampling.NEAREST)
    panel.paste(sprite,(160+i*320-sprite.width//2,27),sprite)
panel.save(root/"sprite-check.png")
detailed.resize((480,432),Image.Resampling.BOX).save(root/"sample/walk-half.png")
