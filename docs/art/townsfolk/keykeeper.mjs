// Node 22+, original pixel study. All coordinates refer to a 64x80 frame.
import {canvas} from './pixels.mjs'
import {writeFileSync} from 'node:fs'
import assert from 'node:assert/strict'
import {draw,gif,tile,I,Z} from './art.mjs'
let seed=41
const rand=n=>Math.floor((seed=seed*16807%2147483647)/2147483647*n)
const frames=Array.from({length:48},(_,t)=>draw(t>=36,t%36))
const sheet=canvas(768,320)
frames.forEach((f,i)=>sheet.stamp(f,64*(i%12),80*Math.floor(i/12)))
sheet.save('keeper')
const test=canvas(768,320)
test.box(0,0,767,319,0x243350)
for(let i=0;i<3;i++)test.stamp(frames[36+i*3],i*256,0,4)
test.save('poses')


// Tile wraps every three strides, with two pixels of travel per tick.
tile.save('stones')
const old=frames.map((_,i)=>draw(i>=36,i%36,false))
const pairs=[]
const boards=[]
for(let t=0;t<36;t++){
 const pair=canvas(896,560)
 pair.box(0,0,895,559,0x111a30)
 const board=canvas(640,560)
 board.box(0,0,639,559,0x111a30)
 for(let i=0;i<2;i++){
  const s=frames[i?36+t%12:t],street=canvas(160,120)
  const off=i?t*2:0
  street.stamp(tile,0,off);street.stamp(tile,0,off-144)
  street.oval(85,89,22,8,0x111a30);street.oval(81,89,15,5,I)
  for(let version=0;version<2;version++){
   const pose=version?s:old[i?36+t%12:t]
   const x=i*448+version*224
   const crop=canvas(112,120)
   crop.stamp(street,-24,0)
   crop.stamp(pose,24,20)
   pair.stamp(crop,x,0,2)
   pair.stamp(pose,x-16,240,4)
  }
  street.stamp(s,48,20)
  seed=41
  for(let k=0;k<68;k++){
   const x=rand(160),y=(rand(144)+t*8)%144
   if(x>58&&x<102)continue
   for(let j=0;j<6;j++)street.dot(x-Math.floor(j/3),y+j,j===5?Z:0x40587b)
  }
  board.stamp(street,320*i,0,2)
  board.stamp(s,320*i+32,240,4)
 }
 board.box(319,0,320,559,0x36435f)
 pair.box(445,0,450,559,0x080c16)
 pairs.push(pair)
 boards.push(board)
}
writeFileSync(new URL('keykeeper.gif',import.meta.url),gif(boards))
boards[0].save('still')
writeFileSync(new URL('proportions.gif',import.meta.url),gif(pairs))
pairs[0].save('proportions')
const atlases=frames.map((_,i)=>`[sub_resource type="AtlasTexture" id="Pose_${i}"]
atlas = ExtResource("1")
region = Rect2(${i%12*64}, ${Math.floor(i/12)*80}, 64, 80)`)
const clips=['idle','walk'].map((name,k)=>{
 const slices=frames.slice(k?36:0,k?48:36).map((_,j)=>`{"duration": 1.0, "texture": SubResource("Pose_${j+k*36}")}`)
 return `{"frames": [${slices.join(', ')}], "loop": true, "name": &"${name}", "speed": 12.5}`
})
writeFileSync(new URL('keykeeper.tres',import.meta.url),`[gd_resource type="SpriteFrames" load_steps=50 format=3]

[ext_resource type="Texture2D" path="res://keeper.png" id="1"]

${atlases.join('\n\n')}

[resource]
animations = [${clips.join(',\n')}]
`)

