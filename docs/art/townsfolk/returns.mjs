// Original 8-way motion study. Facing order matches the traveller exports.
import {canvas} from './pixels.mjs'
import {draw,layers,gif,tile,I,D,L,B,T,H,G,Y,W,F,S,M,N,A,C,E,J,K,Q,R,U,V,X,Z} from './art.mjs'
import {writeFileSync} from 'node:fs'
import assert from 'node:assert/strict'
const {round:r,abs}=Math
const views=['S','SE','E','NE','N','NW','W','SW']
const parts=Array.from({length:48},(_,t)=>{
 const pieces=[]
 draw(t>=36,t%36,true,pieces)
 return pieces
})
function pose(stage,dir,frame){
 const walk=frame>=36,t=frame%36,f=stage/7
 const img=canvas(64,80), paint=layers(img)
 const angle=dir*Math.PI/4,x=Math.sin(angle),y=Math.cos(angle)
 const back=y<-.1,profile=abs(x)>.99,diag=abs(x)>.5&&!profile
 const stride=[6,4,2,0,-2,-4,-6,-6,-4,0,4,6]
 const sway=walk?r(Math.sin(t*Math.PI/6)*(1-f)):0
 const bob=walk?r([1,1,0,-1,-1,0][t%6]*(1-f)):0
 const breath=!walk&&t>=6&&t<20-stage*2?-1:0
 const reach=!walk?[0,0,1,2,3,4,5,6,6,6,6,6,6,5,4,3,2,1][t-9]||0:0
 const twitch=!walk&&stage>=3&&[11,12,27].includes(t)?1:0
 const bow=r(f*4)+twitch
 const dx=sway+r(x*(1+bow)),dy=bob+breath
 const bib=parts[frame][3]
 // Legs use a planted half-cycle and a raised return. Foreground leg draws last.
 function leg(side){
  const j=(t+(side>0?6:0))%12
  const d=walk?stride[j]:0,lift=walk&&j>6?[1,3,4,3,1][j-7]:0
  const hip=32+r(y*side*5),foot=32+r(y*side*(diag?8:6)+x*d*1.45)
  const knee=r((foot+hip)/2+x*(lift+1))
  const sole=68+r(y*d-x*side*2)-lift
  const ky=r((sole+42)/2)-lift
  const toe=foot+r(x*5+side*y),ty=sole+r(y*2)
  paint(0,0,(p,l,o)=>{
   function tube(c,w,...path){
    for(let i=-w;i<=w;i++)l(c,...path.map((v,k)=>k%2?v:v+i))
   }
   for(const [color,w] of [[I,5],[N,4],[Q,2]]) {
    const off=color===Q?-2:0
    tube(color,w,hip+off,42,knee+off,ky,foot+off,sole-3)
   }
   l(R,knee-4,ky-2,knee-2,ky);l(D,knee-3,ky+1,knee+2,ky,knee+4,ky-2)
   const cuff=sole-9
   tube(I,4,foot,cuff,foot,sole)
   tube(D,3,foot,cuff,foot,sole)
   l(B,foot-3,cuff,foot+2,cuff+1,foot+3,cuff)
   l(T,foot-3,cuff,foot-1,cuff+1)
   l(L,foot-2,cuff+2,foot-2,sole-1)
   o(I,foot,sole,4,3);o(I,toe,ty,4,2)
   o(D,foot,sole-1,3,2)
   if(!back){o(L,toe,ty-1,3,1);l(T,toe-2,ty-1,toe,ty-2)}
   else l(Q,foot-2,sole,foot+2,sole)
  })
 }
 const near=x>0?-1:1
 leg(-near);leg(near)
 function arm(side){
  const j=(t+(side>0?6:0))%12
  const v=walk?-stride[j]*(1-.78*f):0
  const grip=side===1?f*(walk?6:reach+2):0
  const shoulder=32+r(y*side*12+x*bow*.5)+sway
  const a=32+r(y*side*(14-grip)+x*(v*1.45+grip*.7))+sway
  const b=46+r(y*v-x*side*2-grip*1.1+f*2)+dy
  const elbow=r((a+shoulder)/2-x*2+y*side*2)
  const h=22+dy-r(x*side*2)-r(f*2)
  paint(0,0,(p,l,o,d)=>{
   for(const [c,w,offset] of [[I,6,0],[A,5,0],[C,3,-1]]){
    o(c,shoulder+offset,h,w,w)
    for(let k=-w;k<=w;k++)l(c,shoulder+offset+k,h,elbow+offset+k,32+dy,a+offset+k,b-6)
   }
   o(E,shoulder-2,h-1,3,3);l(J,shoulder-5,h,shoulder-3,h-4,shoulder,h-5)
   l(K,shoulder-4,h-2,shoulder-3,h-4)
   l(N,elbow-4,31+dy,elbow,33+dy,elbow+4,30+dy)
   l(E,elbow-3,33+dy,elbow,35+dy)
   o(I,a,b,4,5);o(M,a,b,3,4);o(S,a-1,b,2,2);d(F,a-2,b-1)
   p(I,a-5,b-8,a,b-6,a+5,b-8,a+4,b-3,a,b-2,a-5,b-4)
   l(R,a-4,b-6,a,b-4,a+4,b-6);l(V,a-4,b-7,a,b-5,a+3,b-7);d(W,a-4,b-7)
   if(stage>4){l(D,a-1,b+1,a-1,b+3);l(L,a+1,b+1,a+1,b+3)}
  })
 }
 arm(-near)
 if(!back&&!profile){
  img.stamp(bib,sway+(dir===0?2:x>0?4:0),bob-6)
 }else paint(sway,bob,(p,l,o)=>{
  const w=profile?10:14
  p(I,32-w,21,29,13,37,14,32+w,21,30+w,34,32+w,48,36,53,26,52,32-w,48,34-w,32)
  p(A,33-w,22,29,14,37,15,31+w,21,29+w,34,31+w,47,36,51,26,50,33-w,47,35-w,32)
  p(C,33-w,22,29,15,35,16,38,24,34,33,26,35,35-w,30)
  l(J,33-w,22,29,15,34,15);l(E,34-w,25,27,31,33,32)
  l(N,34-w,45,29,49,38,48);l(X,31+w,43,31+w,47,37,50)
  if(back){
   for(const side of [-1,1]){
    for(const [c,k] of [[I,-2],[I,2],[B,-1],[T,0],[B,1]])
     l(c,32+side*8+k,18,32-side*9+k,37)
    l(H,32+side*8,19,32+side*5,22)
   }
   o(D,32,27,2,2);o(H,32,27,1,1)
  }else{
   const a=32+r(x*8)
   p(L,a,21,a+r(2*x),24,a+r(x*3),48,a-r(x*5),51,a-r(x*6),36)
   l(T,a,23,a-r(x*3),35,a+r(x*2),48)
  }
  for(let k=-2;k<=2;k++)l(k===-1?T:k===0?B:I,34-w,36+k,32,38+k,30+w,36+k)
  if(back){l(B,32,38,27,44,25,43);l(T,32,38,36,42,37,45)}
 })
 const pendulum=walk?r((1-f)*2*Math.sin((t-1)*Math.PI/6)):0
 function keys(){
  const hook=32+r(y*(diag?8:5)+x*4)+sway
  paint(0,0,(p,l,o,d)=>{
   const h=39+bob
   o(I,hook,h,4,4);o(H,hook,h,3,3);o(D,hook,h,2,2)
   l(Y,hook-3,h,hook-2,h-2,hook,h-3);d(W,hook-2,h-2)
   for(const k of [-2,1]){
    const top=hook+k,a=top+pendulum,b=h+(k<0?10:8)
    for(let i=-1;i<=1;i++)l(I,top+i,h+2,a+i,b+1)
    l(I,a,b+1,a+3,b+1,a+3,b-2,a,b-2)
    l(H,top,h+2,a,b,a+2,b);l(Y,top,h+2,top,h+4);d(W,a,b)
   }
  })
 }
 if(near===1&&(!back||!diag))keys()
 arm(near)
 if(near!==1&&dir===1)keys()

 // The late stare stops following the idle glance. The walk remains readable.
 const glance=walk?0:stage<3?(t>=24&&t<34?-2:0):stage<6?(t>=12&&t<29?2:0):0
 const nod=dy+bow+(walk?0:stage<3&&t>=25&&t<33?1:0)
 const head=canvas(64,80)
 layers(head)(0,0,(p,l,o,d)=>{
  o(I,32,16,10,10);o(Q,32,17,9,8)
  if(back){
   p(N,23,14,41,13,40,21,36,25,28,25,23,20)
   for(let j=-3;j<=3;j++){
    const a=32+j*2,b=24-abs(j)
    l(R,a,15,a+1,b-2,a,b);l(j<0?V:U,a-1,16,a,b-2)
   }
   if(diag){o(M,23,17,2,2);l(F,22,16,23,15)}
   l(X,40,16,39,20,37,22)
  }else{
   const mid=profile?22:diag?27:32
   if(profile||diag){
    p(M,22,13,34,14,32,22,27,25,22,21)
    o(S,25,19,3,3);o(M,33,18,2,2);l(F,32,18,33,17,34,17)
    l(U,36,15,35,20,31,24);l(X,39,16,37,20)
    l(V,31,17,30,21,28,23)
   }else{
    o(M,32,18,8,6);o(S,31,18,6,5)
    l(V,24,17,25,21,29,24);l(U,39,17,38,21,36,24)
   }
   const eye=stage<3?I:stage<6?H:0xff7734
   for(const a of profile?[24]:[mid-3,mid+3]){
    l(L,a-2,17,a+2,17)
    l(stage<3?V:Q,a-2,stage>=4&&a<mid?16:17,a+1,stage>=4&&a>mid?16:17)
    l(I,a-1,18,a+1,18)
    if(walk||t!==22||stage>2){d(eye,a,18);d(stage>=6?Y:I,a,19);if(stage===7){d(Y,a+1,18);d(W,a,18)}}
   }
   o(D,mid+1,23,4,2)
   l(V,mid-2,24,mid+1,25,mid+4,23)
   l(U,mid-4,22,mid,20,mid+4,21,mid+5,22);l(W,mid-4,21,mid-1,20)
   l(F,mid-1,19,mid,20,mid+1,20);d(W,mid-1,19)
   if(stage>=5)l(V,mid-2,22,mid,23,mid+3,22)
   if(stage===7){d(W,mid-3,22);d(W,mid+4,21)}
  }
  const center=profile?29:diag?30:32
  p(I,center-11,10,center-6,6,31,4,37,4,42,8,43,13,39,16,30,17,center-11,14)
  p(A,center-10,11,center-5,6,31,5,37,5,41,8,42,13,38,15,30,16,center-10,13)
  p(C,center-9,11,center-5,7,31,5,36,5,40,8,38,12,29,14,center-9,12)
  p(E,center-9,11,28,7,32,5,36,6,33,9,26,12)
  l(J,center-8,10,29,7,33,6);l(K,center-9,10,27,7,31,5);l(Y,center-9,10,center-6,8)
  l(C,26,12,31,9,34,6);l(J,29,11,33,9)
  l(A,35,7,38,9,39,12);l(X,42,10,41,13,38,14)
  l(N,center-10,12,center-4,14,34,14,40,11);l(E,center-10,13,center-4,15,31,15)
  l(K,center-10,13,center-7,14)
  if(!back){
   const pin=profile?31:diag?35:39
   o(D,pin,14,2,2);o(H,pin,14,1,1);d(W,pin-1,13);d(B,pin+1,15)
  }else l(C,26,15,32,16,39,14)
 })
 const mirror=x>.1
 head.data.forEach((c,i)=>{
  if(!c)return
  const u=i%64,v=i>>6
  img.dot((mirror?64-u:u)+dx+glance,v+nod+r((u-32)*f*.16),c)
 })
 // Cool the shadow side and weather the leather without losing brass or teal.
 const dusk=new Map([[C,0x173850],[E,0x215669],[J,0x468896],[B,0x432435],[T,0x783838],[S,0x996054],[F,0xd68b66],[M,0x653643],[V,0xb6b2aa],[K,0x74a4ac]])
 img.data.forEach((c,i)=>{
  if(!c)return
  assert(i%64>0&&i%64<63&&(i>>6)>0&&(i>>6)<79)
  if(dusk.has(c)){
   let v=0
   for(const shift of [0,8,16])v|=r(((c>>shift)&255)*(1-f)+((dusk.get(c)>>shift)&255)*f)<<shift
   img.data[i]=v
  }
 })
 return img
}
const strips=[]
for(let stage=0;stage<8;stage++){
 const sheet=canvas(3072,640)
 const rows=views.map((_,dir)=>Array.from({length:48},(_,t)=>{
  const sprite=pose(stage,dir,t)
  sheet.stamp(sprite,64*t,80*dir)
  return sprite
 }))
 sheet.save('return-'+stage)
 strips.push(rows)
}
const lineup=canvas(1024,320)
lineup.box(0,0,1023,319,0x18263b)
for(let i=0;i<8;i++)for(const j of [0,1])lineup.stamp(strips[j*7][i][0],i*128,j*160,2)
lineup.save('turns')

function preview(name,frames){
 writeFileSync(new URL(name+'.gif',import.meta.url),gif(frames))
 frames[0].save(name)
}
const compare=[]
for(let t=0;t<36;t++){
 const b=canvas(864,540)
 b.box(0,0,863,539,0x0b1424)
 for(const [i,stage] of [0,2,5,7].entries()){
  for(let j=0;j<2;j++){
   const street=canvas(70,88)
   for(let k=0;k<2;k++)street.stamp(tile,-17,j*t*2-k*144)
   street.oval(38,74,22,7,N);street.oval(35,74,15,4,I)
   street.stamp(strips[stage][0][j?36+t%12:t],3,5)
   for(let n=0;n<27;n++){
    const a=n*41%70,y=(n*17+t*9)%108
    if(a>11&&a<59)continue
    for(let k=0;k<5;k++)street.dot(a-r(k/3),y+k,k===4?Z:X)
   }
   b.stamp(street,3+i*216,3+j*270,3)
  }
 }
 compare.push(b)
}
preview('corruption',compare)
// One continuous lap. Feet travel two units per tick vertically, three horizontally.
const tour=[]
let u=36,v=42
for(let t=0;t<96;t++){
 const dir=Math.floor(t/12),a=dir*Math.PI/4
 const b=canvas(640,344)
 for(const [col,stage] of [0,7].entries()){
  const street=canvas(160,172)
  street.stamp(tile,0,0);street.stamp(tile,0,144)
  const px=r(u),py=r(v)+46
  street.oval(px+3,py,21,7,N);street.oval(px,py,14,4,I)
  street.stamp(strips[stage][dir][36+t%12],px-32,py-69)
  b.stamp(street,col*320,0,2)
 }
 b.box(318,0,321,343,I)
 tour.push(b)
 u+=Math.sin(a)*3
 v+=Math.cos(a)*2
}
assert(abs(u-36)<.01&&abs(v-42)<.01)
preview('patrol',tour)

// Each quadrant pairs the idle on the left with the walk on the right.
const grid=compare.map(source=>{
 const b=canvas(880,556)
 b.box(0,0,879,555,I)
 for(let k=0;k<4;k++)for(let j=0;j<2;j++){
  const x=(k%2)*448+216*j,y=(k>>1)*286
  for(let row=0;row<270;row++){
   const start=(j*270+row)*864+k*216
   b.data.set(source.data.subarray(start,start+216),(row+y)*880+x)
  }
 }
 return b
})
preview('pairs',grid)
