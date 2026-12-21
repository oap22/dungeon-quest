"""Check both contact paths and ankle silhouettes on the final pixel grid."""
import json
from pathlib import Path
from PIL import Image
from math import dist

out=Path(__file__).parent/"sample"
proof=Image.new("RGB",(6*64,4*54),"#49637d")
for j,d in enumerate(["east","north"]):
    src=Image.open(out/".godot"/(d+".png"))
    sheet=src.resize((480,432),Image.Resampling.BOX)
    sheet.save(out/("joined-"+d+".png"))
    legs=json.loads((out/".godot"/(d+".json")).read_text())
    tests=[]
    for f,pair in enumerate(legs):
        x,y=f%6*80,f//6*108
        cell=sheet.crop((x,y,x+80,y+108))
        for leg in pair:
            for a,b in [('knee','ankle'),('ankle','ground')]:
                for i in range(10 if b=='ankle' else 7):
                    u,v=[round((q+(r-q)*i/10)/4-.5) for q,r in zip(leg[a],leg[b])]
                    tests.append(max(cell.getpixel((u+k,v))[3] for k in (-1,0,1)))
        if f%2==0:
            tile=cell.crop((8,50,72,104))
            proof.paste(tile,(f//2%6*64,(2*j+f//12)*54),tile)
    for side in range(2):
        travel=[(0,-.75),(2,0)][d=="east"]
        def planted(f):
            return [a/4+f*b for a,b in zip(legs[f][side]['ground'],travel)]
        start=side*12
        assert max(dist(planted(f),planted(start)) for f in range(start,start+12))<.001
    assert min(tests)>=160
    contacts=[[[round(leg["ground"][0]/4-40),round(leg["ground"][1]/4-95),round(leg["lift"],2)]
               for leg in pair] for pair in legs]
    (out/(d+"-feet.json")).write_text(json.dumps(contacts))
    print(d,"minimum centerline alpha",min(tests),"plant travel 0")
proof.resize((1152,648),Image.Resampling.NEAREST).save(out.parent/"boots.png")


# Each ankle must remain in the torso's connected silhouette after downsampling.
for direction in ("east","north"):
    atlas=Image.open(out/f"joined-{direction}.png")
    poses=json.loads((out/".godot"/(direction+".json")).read_text())
    for f,pair in enumerate(poses):
        x,y=f%6*80,f//6*108
        alpha=atlas.crop((x,y,x+80,y+108)).getchannel("A")
        stack=[(40,50)]
        seen=set()
        while stack:
            i,j=stack.pop()
            if (i,j) in seen or not (0<=i<80 and 0<=j<108) or alpha.getpixel((i,j))<128:
                continue
            seen.add((i,j))
            stack.extend([(i+1,j),(i-1,j),(i,j-1),(i,j+1)])
        for leg in pair:
            i,j=[round(q/4-.5) for q in leg["ankle"]]
            assert (i,j) in seen and (i,j+5) in seen,(direction,f,i,j)
    print(direction,"both boots connected to torso in all 24 frames")
