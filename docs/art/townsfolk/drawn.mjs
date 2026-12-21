// Cutout rig built from the shopkeeper's original eight-view turnaround.
// texture.cjs is the shared traveller PNG codec copied locally for portability.
import {legs} from './gait.mjs'
import {read} from './texture.cjs'
import {canvas} from './pixels.mjs'
import {gif} from './art.mjs'
import {writeFileSync} from 'node:fs'
import assert from 'node:assert/strict'
const {round:r,sin,cos,abs,min,max,PI}=Math
const source=read('shopkeeper.png')
const views=[[256,382],[1529,823],[1096,821],[682,821],[258,818],[1506,383],[1090,383],[671,383]]
function extract([cx,cy]){
 const s=canvas(160,200)
 for(let y=0;y<200;y++)for(let x=0;x<160;x++){
  const off=((cy-380+2*y)*source.w+cx-160+2*x)*3
  let a=0,b=0,c=0
  for(const k of [off,off+3,off+3*source.w,off+3*source.w+3]){
   a+=source.out[k];b+=source.out[k+1];c+=source.out[k+2]
  }
  a=r(a/4);b=r(b/4);c=r(c/4)
  if(c-a>=10&&a<27&&b-a>=2&&b<36)continue
  if(y>170&&c>a+6&&b>a)continue
  s.dot(x,y,(a<<16)|(b<<8)|c||1)
 }
 const seen=new Set()
 for(let i=0;i<32000;i++)if(!seen.has(i)){
  let group=[i];seen.add(i)
  for(const p of group)for(const k of [p+1,p-1,p+160,p-160]){
   if(k>=0&&k<32000&&!seen.has(k)&&!!s.data[k]===!!s.data[p]){seen.add(k);group.push(k)}
  }
  if(group.length<(s.data[i]?40:22))for(const p of group)s.data[p]=s.data[i]?0:0x160f1c
 }
 return s
}
const art=views.map(extract)
function comparison(){
 const board=canvas(640,400);board.data.fill(0x111a30)
 for(const [i,dir] of ['s','e'].entries()){
  const hero=read(process.argv[2]+'/'+dir+'.png')
  for(let y=0;y<200;y++)for(let x=0;x<160;x++){
   const k=(y*hero.w+x)*4
   if(hero.out[k+3]>120)board.dot(x+i*320,y,hero.out.readUIntBE(k,3))
  }
  board.stamp(art[2*i],160+i*320,0)
 }
 art.forEach((s,i)=>{if(i%2)board.stamp(s,160*(i>>1),200)})
 board.save('match')
}
// Each pose has its own arm seams, boot split and head pivot in atlas pixels.
// Ignore the second (near) bunch on the SE apron, using the adjacent leather.
for(let y=98;y<=126;y++)for(let x=67;x<=80;x++){
 if(x<68&&y>107&&y<119)continue
 art[1].dot(x,y,art[1].data[y*160+82+abs(x-74)])
}
if(process.argv[2])comparison()
const anatomy=[
 [80,49,61,99,81,145,81,81],[77,48,66,97,78,139,60,108],
 [79,49,86,120,80,140,77,110],[75,49,61,87,78,135,52,100],
 [80,49,62,99,81,137,80,80],[79,49,74,98,83,141,70,100],
 [80,48,40,76,79,144,60,85],[78,48,59,94,83,146,48,101]]
const blank=()=>canvas(160,200)
// Trace the inside edge of each wrist against the belt and apron.
const cuffs=[
 [[85,61],[94,58],[105,55],[111,59],[123,59],[126,57]],
 [[85,99],[96,101],[105,103],[110,101],[124,101],[126,105]],
 [[85,63],[92,61],[101,62],[107,65],[119,67],[121,63]],
 [[85,97],[92,98],[99,101],[111,103],[118,103],[120,104]],
 [[85,67],[92,69],[101,74],[110,77],[118,76],[122,79]],
 [[85,84],[92,83],[101,85],[110,89],[118,89],[122,86]],
 [[85,61],[92,61],[102,59],[111,58],[117,57]],
 [[85,87],[91,96],[102,100],[113,100],[119,99]],
 [[85,62],[95,59],[103,55],[108,59],[120,59],[123,55]],
 [[85,99],[93,102],[102,105],[110,102],[122,102],[124,108]],
 [[85,71],[94,66],[103,62],[112,61],[123,63],[124,61]],
 [[85,98],[95,101],[103,102],[112,104],[120,104]],
 [[85,76],[93,76],[104,73],[112,70],[120,70],[125,72]],
 [[85,91],[94,87],[104,83],[114,83],[124,83],[126,79]],
 [[85,61],[94,59],[104,57],[113,58],[123,58],[125,57]],
 [[85,98],[94,100],[104,99],[115,95],[125,94],[126,95]]
]
function edge(points,y){
 for(let i=1;i<points.length;i++){
  const [v,x]=points[i-1],[w,z]=points[i]
  if(y<=w)return r(x+(z-x)*(y-v)/(w-v))
 }
 return null
}
function rig(src,dir){
 const [hx,hy,left,right,split,hem,ax,bx]=anatomy[dir]
 const [skull,body,a,b,legA,legB,keys]=Array.from({length:7},blank)
 const side=dir===2||dir===6
 for(let y=0;y<200;y++)for(let x=0;x<160;x++){
  const i=y*160+x,c=src.data[i]
  if(!c)continue
  let part=body
  if(y<hy-2||y<hy+4&&abs(x-hx)<9)part=skull
  else if(y>=hem){
   const splitX=split+(dir===2?4:dir===6?-4:0)
   part=x<splitX?legA:legB
  }else if(dir===0&&x>=88&&x<=101&&y>=105&&y<=132)part=keys
  else if(y>=85&&y<=126){
   const l=edge(cuffs[2*dir],y),h=edge(cuffs[2*dir+1],y)
   if(side){
    if(l!==null&&x>=l&&x<h)part=dir===2?a:b
   }else if(l!==null&&x<l)part=a
   else if(h!==null&&x>=h)part=b
  }
  else if(y>56&&y<85){
   if(side){
    if(y<124&&abs(x-(dir===2?(y<92?75:81):(y<92?84:79)))<9)part=dir===2?a:b
   }else if(x<left-(y>93&&dir===0?2:0))part=a
   else if(x>=right+(dir===0&&y>93?3:0))part=b
  }
  part.data[i]=c
 }
 if(side){
  // The profile plate occludes the far boot. Use the whole visible boot twice.
  for(let y=hem;y<200;y++)for(let x=0;x<160;x++){
   const i=y*160+x
   legA.data[i]=src.data[i]
   legB.data[i]=src.data[i]
  }
  for(let y=60;y<126;y++)for(let x=dir===2?68:72;x<=(dir===2?89:92);x++)
   {
    const leather=art[0].data[y*160+64+(x%19)]
    const shirt=art[4].data[y*160+69+(x%19)]
    body.dot(x,y,y>87?leather:shirt)
   }
 }
 // Hidden overlaps at the hip, sleeves and neck keep the moving cutouts joined.
 for(let y=hem-14;y<hem;y++)for(let x=0;x<160;x++){
  const k=hem*160+x
  if(legA.data[k])legA.dot(x,y,0x231a20)
  if(legB.data[k])legB.dot(x,y,0x211820)
 }
 for(let i=0;i<32000;i++){
  const x=i%160,y=Math.floor(i/160)
  if(keys.data[i])body.data[i]=src.data[y*160+84-abs(x-94)]
  if(y>58&&y<85&&((a.data[i]&&x>left-4)||(b.data[i]&&x<right+4)))body.data[i]=y>88?0x321e1c:0x18232d
  if(!side&&y>=85&&y<126&&(a.data[i]||b.data[i])){
   const lo=[58,57,0,53,60,62,0,50][dir],hi=[101,102,0,99,101,102,0,98][dir]
   if(x>=lo&&x<=hi)body.data[i]=src.data[y*160+80+(x%7)]||0x301b1b
  }
  if(skull.data[i]&&y>hy-5&&abs(x-hx)<9)body.data[i]=0x6e3722
 }
 if(!side){
  for(let y=59;y<88;y++)for(let x=left-2;x<=right+2;x++){
   if(!body.data[160*y+x]&&src.data[160*y+x])body.dot(x,y,0x192029)
  }
 }
 return {skull,body,a,b,legA,legB,keys,hx,hy,ax,bx,left,right,split,hem}
}
const rigs=art.map(rig)
if(process.env.HANDS){
 const board=canvas(960,540)
 board.data.fill(0x526477)
 for(let d=0;d<8;d++){
  const {a,b,body,keys}=rigs[d]
  for(const [j,part] of [a,b,art[d]].entries()){
   for(let y=85;y<130;y++)for(let x=40;x<120;x++){
    const c=part.data[y*160+x]
    if(c){const u=(d%4)*240+3*(x-40),v=(Math.floor(d/4)*2+(j===2?1:0))*135+3*(y-85);board.box(u,v,u+2,v+2,c)}
   }
  }
 }
 board.save('hand-layers')
 process.exit()
}
const ease=x=>min(1,max(0,x))**2*(3-2*min(1,max(0,x)))
const pulse=(t,a,b,c,d)=>ease((t-a)/(b-a))*ease((d-t)/(d-c))
function animate(dir,stage,walk,t){
 const {skull,body,a,b,legA,legB,keys,hx,hy,ax,bx,left,right,split,hem}=rigs[dir]
 const img=blank(),f=stage/7,phase=t*PI/12
 const vx=sin(dir*PI/4),vy=cos(dir*PI/4)
 // One gesture per plate. Enter and exit at the same phase of the neutral stride.
 const second=stage===5
 const local=walk?t%24:2*(t%12)
 const beat=local-[12,8,12,14,10,12,10,12][stage]
 const late=ease((stage-3)/4)
 const hold=stage?pulse(beat,-5,-1,stage===3?2:4,min(9,21-local+beat)):0
 const twitch=stage===7?hold*pulse(beat,0,2,2,5):0
 const locked=stage===7?hold-.65*twitch:0
 const shrug=stage===2?hold*(1-.85*pulse(beat,-1,1,2,4)):0
 const bow=stage===3?hold:0
 const recoil=stage===5?hold:0
 const puppet=stage===6?hold:0
 const grasp=stage===4?hold:0
 const startle=twitch
 const breath=sin(t*PI/24)*(1-hold)
 const bend=walk?(.155+.059*locked+.125*bow-.20*recoil):0
 const lean=bend*vx+(walk?.024*sin(phase)*vy:0)+(.09*shrug-.105*locked)*vy
 const socket=(x,y)=>[r(dx+80+(x-80)*cos(lean)-(y-110)*sin(lean)),
                       r(dy+110+(x-80)*sin(lean)+(y-110)*cos(lean))]
 const step=walk?cos(phase-.18):0
 const dx=walk?r(sin(phase)*1.5*vy):r(.7*breath),dy=walk?r(cos(phase*2)*1.4):r(breath*1.5)
 function attach(s,x,y,theta,cx,cy,x0=0,x1=160,y0=0,y1=200){
  const u=cos(theta),v=sin(theta)
  for(let j=y0;j<y1;j++)for(let i=x0;i<x1;i++){
   const a=r(cx+u*(i-x-cx)+v*(j-y-cy)),b=r(cy-v*(i-x-cx)+u*(j-y-cy))
   if(a<0||a>=160||b<0||b>=200)continue
   const c=s.data[b*160+a]
   if(c)img.dot(i,j,c)
  }
 }
 if(walk)legs(img,art,dir,t)
 else {img.stamp(legA,0,0);img.stamp(legB,0,0)}
 function arm(side,far,behind=false){
  const profile=abs(vx)>.99
  const sleeve=profile?(vx>0?a:b):(side<0?a:b)
  const lane=profile?(vx>0?-1:1):side
  const active=!far&&(profile||side===(vy<0?-1:1))
  const hitch=locked+.92*grasp
  const reach=active?hitch:0
  const x=profile?(vx>0?76:83):(side<0?left-5:right+5)
  const swing=step*lane*(far?-1:1)*(1-.85*reach)*(1-.95*hold)
  const sign=profile?-vx:side
  const theta=(walk?(.32*vx+.095*vy)*swing:side*.026*breath)
              +sign*reach*(profile?.27:-.13)+lean*.28
              -side*(.26*shrug+.38*puppet+.21*recoil)
  const elbow=28,fore=theta-(walk?.21*vx:0)+sign*(reach*(profile?1.64:2.09)+puppet*(profile?1.0:1.42)+recoil*.5)
  const lift=r((walk?3*swing*vy:0)-reach*(3+late*4)-late*startle*4-(side<0?9:1)*shrug-6*puppet-4*recoil)
  const [sx,sy]=socket(x,61)
  // Shoulder and forearm overlap at the elbow. Both use original sleeve and hand pixels.
  for(const lower of [false,true]){
   if((vy<-.5&&lower&&active)!==behind)continue
   const angle=lower?fore:theta,u=cos(angle),v=sin(angle)
   const ex=sx-(lower?sin(theta)*elbow:0),ey=sy+lift+(lower?cos(theta)*elbow:0)
   for(let j=26;j<146;j++)for(let i=14;i<146;i++){
    const a=r(x+(i-ex)*u+(j-ey)*v),b=r(61+(lower?elbow:0)+(j-ey)*u-(i-ex)*v)
    if(a<0||a>=160||b<56||b>126||(lower?b<87:b>90))continue
    // Suppress the outer corner of the straight cuff when the elbow closes.
    if(!lower&&reach>.35&&b>=86&&sign*(a-x)>3)continue
    const color=sleeve.data[b*160+a]
    if(color)img.dot(i,j,far?(color>>1)&0x7f7f7f:color)
   }
  }
 }
 const near=vx>0?-1:1
 if(walk&&abs(vx)>.99)arm(near,true)
 if(vy<-.5)arm(-1,false,true)
 attach(body,dx,dy,lean,80,110,0,160,30,160)
 const [kx,ky]=socket(94,105)
 if(dir===0)attach(keys,kx-94,ky-105,lean+(walk?.14*sin(phase-.5):breath*.055)*(1-.9*f*hold),94,105,74,112,99,141)
 if(abs(vx)<.99)arm(-near,false)
 arm(near,false)
 // Change the painted viewing angle only on the glance. Hold each tilt on a pixel step.
 const turn=hold>.5&&[1,5].includes(stage)?(dir===0?(second?-1:1):
    (stage===5&&abs(vx)>.99?2:1)):0
 const face=rigs[(dir+(dir>0&&dir<=4?-1:1)*turn+8)%8]
 const [nx,ny]=socket(hx,hy)
 const nod=pulse(t,6,11,13,18)*(walk?1:3)*(1-hold)
 const tilt=(second?-1:1)*(.08+.48*f)
 const angle=r(18*(bend*vx*.6+tilt*(locked-1.1*startle)+.13*shrug-.1*recoil))/18
 const headX=nx-face.hx+r(vx*bend*23+late*locked*2+vx*(bow*3-recoil*4))
 const headY=ny-face.hy+r(nod+(walk?3+3*vy:0)+locked*f*6-startle*late*4+12*bow+6*puppet+4*shrug-3*recoil)
 attach(face.skull,headX,headY,angle,face.hx,face.hy,0,160,0,74)
 if(face===rigs[0]&&!hold&&(t===8||t===35)){
  for(const x of [75,84]){
   const u=r(hx+headX+(x-hx)*cos(angle)-(32-hy)*sin(angle))
   const v=r(hy+headY+(x-hx)*sin(angle)+(32-hy)*cos(angle))
   img.box(u-2,v,u+2,v+1,0xb76a44);img.box(u-2,v+1,u+2,v+1,0x422124)
  }
 }
 return img
}
const test=canvas(960,600)
test.data.fill(0x121e33)
for(let i=0;i<6;i++)for(let j=0;j<3;j++)test.stamp(animate([0,0,1,2,4,7][i],i?7:0,j>0,[6,12,36][j]),160*i,j*200)
test.save('joint-check')
const poses=canvas(960,600)
poses.data.fill(0x425069)
for(let g=0;g<8;g++)for(let j=0;j<3;j++){
 const p=animate([0,2,4][j],g,j!==0,j===0?5:10)
 poses.stamp(p,120*g-20,j*200)
}
poses.save('gestures')
if(process.env.POSES)process.exit()

const alphabet={A:'699f99',L:'88888f',R:'e99ea9',I:'722227',V:'999996',T:'f44444',U:'999996',E:'f8e88f',N:'9ddbb9',2:'69148f',5:'f8e196',7:'f11244'}
function label(b,word,x,y){
 for(const char of word){
  if(char!==' ')for(let j=0;j<6;j++)for(let k=0;k<4;k++)if(parseInt(alphabet[char][j],16)&(8>>k))b.box(x+2*k,y+2*j,x+2*k+1,y+2*j+1,0xf9cf86)
  x+=12
 }
}
function encode(name,frames){
 // One palette derived from the master, fixed for the entire loop.
 const hist=new Map()
 for(const frame of frames)for(let i=0;i<frame.data.length;i+=7){
  const c=frame.data[i]&0xfcfcfc
  hist.set(c,(hist.get(c)||0)+1)
 }
 function group(list){
  const n=list.reduce((s,c)=>s+hist.get(c),0)
  let range=0,axis=0
  for(const shift of [0,8,16]){
   let lo=255,hi=0
   for(const c of list){const a=(c>>shift)&255;lo=min(lo,a);hi=max(hi,a)}
   if(hi-lo>range){range=hi-lo;axis=shift}
  }
  return {n,list,axis,score:range*Math.pow(n,.26)}
 }
 const groups=[group([...hist.keys()])]
 while(groups.length<255){
  groups.sort((a,b)=>b.score-a.score)
  const {n,list,axis,score}=groups.shift()
  assert(score)
  list.sort((a,b)=>((a>>axis)&255)-((b>>axis)&255))
  let j=0,k=0
  while(j<n/2&&k<list.length-1)j+=hist.get(list[k++])
  groups.push(group(list.slice(0,k)),group(list.slice(k)))
 }
 const colors=groups.map(({n,list})=>[0,8,16].reduce((s,i)=>s|(r(1.5+list.reduce((v,c)=>v+((c>>i)&255)*hist.get(c),0)/n)<<i),0))
 const cache=new Map()
 function nearest(c){
  const key=c&0xfcfcfc
  if(cache.has(key))return cache.get(key)
  let best=Infinity,col
  for(const v of colors){
   let dist=0
   for(let j=0;j<=16;j+=8)dist+=(((v>>j)&255)-((key>>j)&255)-1.5)**2
   if(dist<best){col=v;best=dist}
  }
  cache.set(key,col)
  return col
 }
 for(const f of frames)for(let i=0;i<f.data.length;i++)f.data[i]=nearest(f.data[i])
 writeFileSync(name+'.gif',gif(frames,4))
}
import beats from './beats.json' with {type:'json'}
function playback(d,s,walk,t){
 return animate(d,beats[s][Math.floor(t/24)],walk,(walk?t:t>>1)%48)
}
const frames=[],angles=[],profiles=[]
for(let t=0;t<288;t++){
 const page=canvas(744,468)
 page.data.fill(0x0b1221)
 for(const [i,stage] of [0,2,5,7].entries()){
  const x=i%2*376,y=(i>>1)*236
  page.box(x,y,x+367,y+231,0x142038)
  label(page,['ARRIVAL','RETURN 2','RETURN 5','RETURN 7'][i],x+139,y+11)
  for(let walk=0;walk<2;walk++){
   const u=x+12+walk*184
   page.oval(u+80,y+217,39,6,0x0a1020)
   page.stamp(playback(0,stage,walk,t),u,y+28)
  }
 }
 frames.push(page)
 const side=canvas(640,218)
 side.data.fill(0x142038)
 for(const [i,stage] of [0,2,5,7].entries()){
   label(side,['ARRIVAL','RETURN 2','RETURN 5','RETURN 7'][i],160*i+34,7)
   side.oval(i*160+80,210,39,6,0x0a1020)
   side.stamp(playback(2,stage,true,t),160*i,20)
 }
 profiles.push(side)
 if(t>=96)continue
 const lineup=canvas(640,400)
 lineup.data.fill(0x142038)
 for(let d=0;d<8;d++)lineup.stamp(animate(d,0,true,t%48),160*(d%4),200*(d>>2))
 angles.push(lineup)
}
frames[202].save('drawn-pairs')
encode('drawn-pairs',frames)
encode('drawn-turns',angles)
encode('profile-walk',profiles)
// A locked camera and marked pavement let the viewer judge sole contact.
const road=[]
for(let t=0;t<96;t++){
 const b=canvas(432,232)
 b.data.fill(0x19253b)
 for(let y=0;y<232;y+=16)for(let x=(y%32?-12:0);x<432;x+=24){
  b.box(x,y,x+22,y+14,0x223351)
  b.box(x+2,y,x+20,y,0x2c4363)
 }
 for(let x=0;x<432;x+=36)b.box(x,200,x+1,205,0xeab565)
 const u=72+t*3
 b.oval(u,192,32,5,0x0e1523)
 b.stamp(animate(2,0,true,t%48),u-80,2)
 road.push(b)
}
encode('stride',road)
if(process.env.SHEETS==='yes'){
 for(let d=0;d<8;d++)for(let stage=0;stage<8;stage++){
  const sheet=canvas(1920,1600)
  for(let i=0;i<96;i++){
   const f=animate(d,stage,i>=48,i%48)
   for(let x=0;x<160;x++)assert(!f.data[x]&&!f.data[199*160+x],'clipped '+[d,stage,i])
   sheet.stamp(f,i%12*160,Math.floor(i/12)*200)
  }
  sheet.save('drawn-'+d+'-'+stage)
 }
}

