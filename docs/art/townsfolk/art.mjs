// Node 22+, original pixel study. All coordinates refer to a 64x80 frame.
import {canvas} from './pixels.mjs'

import assert from 'node:assert/strict'
const [I,D,L,B,T,H,G,Y,W,F,S,M,N,A,C,E,J,K,Q,R,U,V,X,Z]=
 '0b0b1a 23182a 42202a 73332a a85729 d98233 fbb643 ffe17c fff4cb ffa966 c3613c 863c36 102036 13394a 17585b 238075 44a78e 98c895 474056 756170 b09a8c dfc49e 394b71 667da1'.split(' ').map(x=>parseInt(x,16))
export function draw(walk,t,lean=true,parts=null){
 const rise=lean?6:0
 const img=canvas(64,80)
 // A planted boot travels two pixels back per tick for six ticks.
 const step=[6,4,2,0,-2,-4,-6,-6,-4,0,4,6]
 const sway=walk?[0,1,1,1,1,0,0,-1,-1,-1,-1,0][t%12]:0
 const bob=walk?[1,1,0,-1,-1,0][t%6]:0
 const breath=!walk&&t>=6&&t<20?-1:0
 const look=walk?0:([23,34].includes(t)?-1:t>=24&&t<34?-2:0)
 const swing=walk?[0,-1,-2,-2,-1,0,0,1,2,2,1,0][t%12]:t>=21&&t<26?1:0
 const layer=layers(img,parts)
 for(const side of [-1,1]){
  const phase=(t+(side===1?6:0))%12
  const d=walk?step[phase]:0
  const lift=walk&&phase>6?[1,3,4,3,1][phase-7]:0
  layer(32+side*6-30,d-lift+(side-1)/2,(p,l,o)=>{
   if(lean){
    // Separate knee and ankle bends keep the planted toe on its mark.
    const k=54-Math.round(d/2),h=41-d+lift
    p(I,25,h,36,h,35,k,34,63,25,63,24,k)
    p(N,26,h,34,h,34,k,32,61,27,61,25,k)
    p(Q,26,h,31,h,30,k,26,k+1)
    l(R,26,k-4,25,k-1,29,k);l(D,26,k+2,31,k+1,34,k-1)
    l(X,34,k-5,34,k-2)
    p(I,24,59,34,58,34,69,31,71,23,71,22,68,26,63)
    l(B,25,59,31,60,33,59);l(H,25,59,27,59)
   }else{
   p(I,25,49-d+lift,36,49-d+lift,34,65,34,69,31,71,23,71,22,68,26,63)
   p(N,26,53,34,51,33,62,28,64)
   p(Q,26,54,30,55,31,59,27,61)
   }
   p(D,26,60,34,59,33,68,30,69,23,69,27,64)
   p(L,26,60,32,61,30,66,24,68,27,64)
   l(B,26,60,30,61,33,60);l(T,26,60,28,61);l(B,27,63,30,64)
   l(B,24,67,27,66,29,67);l(T,24,67,26,66);l(Q,31,68,33,66)
  })
 }
 function sleeve(side){
  const v=walk?Math.round(step[(t+(side===1?6:0))%12]*-.8):0
  const x=lean?(side===1?45:20):(side===1?47:18)
  layer(x-18+sway-Math.round(v/3),bob+breath-rise,(p,l,o)=>{
   const b=47+v+(lean?2:0)+(!walk&&side===1&&t>=10&&t<17?-1:0)
   p(I,18,24,23,27,24,b-5,20,b+1,13,b,11,b-7,12,30)
   p(A,18,25,22,29,22,b-5,19,b-1,14,b-2,12,b-8,13,30)
   p(C,17,26,20,28,20,b-10,15,b-5,13,b-9,13,31)
   p(E,17,26,19,29,17,33,13,36,14,29)
   l(J,13,32,15,28,18,27);l(K,14,29,16,27)
   l(N,13,b-9,17,b-7,21,b-10);l(E,14,b-6,18,b-5);l(X,22,32,23,b-7)
   p(I,13,b-3,21,b-2,20,b+5,17,b+7,12,b+5,11,b+1)
   p(M,13,b-1,20,b,19,b+4,16,b+5,12,b+3)
   l(S,13,b,12,b+2,15,b+4);l(F,13,b,12,b+1)
   p(R,12,b-5,17,b-3,22,b-5,21,b-1,17,b,12,b-2)
   l(V,12,b-5,16,b-3,20,b-4);l(W,12,b-5,14,b-4)
  })
 }
 sleeve(-1)
 layer(sway,bob-rise,(p,l,o,d)=>{
  p(I,17,26,28,19,41,21,48,28,43,42,45,55,39,60,25,59,17,55,21,40)
  p(A,18,27,29,20,41,22,46,28,41,42,44,54,39,58,21,54,22,39)
  p(C,18,27,27,22,39,24,43,28,38,37,23,36)
  l(J,18,27,26,22,32,22);l(E,37,40,41,36);l(X,42,49,43,54,40,56)
  p(D,19,30,36,29,39,42,41,55,36,59,23,58,17,55,21,43)
  p(B,20,31,34,31,37,42,39,55,34,57,23,56,18,54,22,42)
  p(T,20,33,29,36,31,43,27,54,19,53,23,42)
  p(L,34,37,37,45,39,54,35,56,32,53)
  l(H,20,33,23,42,19,53,24,55);l(B,25,47,22,52);l(H,27,50,26,53)
  l(T,25,56,33,57,36,56);l(L,22,47,29,49,32,47)
  l(G,21,36,22,38);d(Y,20,52)
  p(I,20,39,30,42,42,39,42,44,32,47,20,44)
  l(L,21,41,30,44,41,41);l(T,21,40,28,42,35,42,41,40)
  l(H,25,42,25,45,30,46,30,42,25,42);l(Y,25,44,25,42,28,42);d(G,28,44)
  if(lean){
   // Straps, rivets and shadow below the beard on the longer bib.
   p(L,21,30,32,29,37,26,35,32,26,35)
   l(D,21,28,23,35,33,36,36,28)
   l(T,22,29,24,34,32,35,35,28)
   l(H,24,35,29,36);d(Y,24,34);d(G,33,34)
   l(B,27,38,32,39);l(T,26,39,30,40)
  }
  l(B,37,34,40,27,43,25);l(H,38,31,40,27)
 })
 sleeve(1)
 layer(sway-2,bob-rise,(p,l,o,d)=>{
  // Ring sits inside the arm arc.
  o(I,37,45,4,4);o(H,37,45,3,3);o(D,37,45,2,2)
  l(Y,34,45,35,43,37,42);d(W,35,43)
  for(const x of [38,35]){
   const y=x===35?55:53,a=x+swing
   for(let i=-1;i<2;i++)l(I,x+i,47,a+i,y+1)
   l(I,a,y+1,a+3,y+1,a+3,y-2,a,y-2)
   l(H,x,47,a,y,a+2,y);l(Y,x,47,x,49);d(G,a+2,y-2);d(W,a,y)
  }
 })

 layer(sway+look,bob+breath+(!walk&&t>=25&&t<33?1:0),(p,l,o,d)=>{
  if(lean){
   // Smaller crown, sideburns and moustache drawn at native resolution.
   p(I,21,11,40,11,38,20,33,25,28,27,23,24,20,19)
   p(Q,22,13,39,13,37,20,32,24,28,26,24,23)
   p(M,21,14,33,13,32,21,27,24,21,20)
   p(S,21,17,30,17,29,21,24,22,21,20)
   o(B,34,18,2,2);l(F,33,18,34,17,35,17)
   l(U,37,16,36,20,34,22);l(X,38,16,37,20)
   l(V,31,17,31,20,29,23);l(R,33,20,31,23,29,24)
   l(V,25,24,27,25,29,24)
   l(L,21,16,30,17);l(V,21,17,23,17);l(U,26,17,29,17)
   for(const x of [22,27]){
    l(I,x,18,x+1,18)
    if(walk||t!==22)d(I,x,19)
   }
   o(D,25,22,4,1)
   l(U,20,22,24,20,28,21,30,22);l(W,20,21,23,20);l(V,25,20,29,21)
   l(F,23,19,24,20,25,20);d(W,23,19)
   p(I,18,11,22,7,29,4,35,4,40,7,41,11,39,14,32,17,24,16,18,14)
   p(A,19,11,23,7,30,5,35,5,39,7,40,11,38,14,31,15,19,13)
   p(C,19,11,25,7,31,5,35,5,39,8,37,12,28,14,20,12)
   p(E,20,11,26,7,31,5,35,6,32,9,25,12)
   l(J,21,10,27,7,32,6);l(K,20,10,24,7,30,5);l(Y,20,10,23,8)
   l(C,24,12,30,9,33,6);l(J,28,11,32,9)
   l(A,34,7,37,9,38,12);l(X,40,10,39,13,37,14)
   l(N,19,12,25,14,33,14,39,11);l(E,19,13,25,15,30,15)
   l(K,19,13,22,14);o(D,34,14,2,2);o(H,34,14,1,1);d(W,33,13);d(B,35,15)
   return
  }
  // Temple, ear, sideburn and the deep cast shadow beneath the brim.
  p(I,19,16,41,14,42,25,37,31,31,37,25,37,19,33,17,24)
  p(Q,20,19,41,16,40,25,35,30,30,36,25,35,20,31)
  p(M,18,20,35,19,34,29,29,33,21,31,18,27)
  p(S,19,24,29,25,31,28,25,31,19,29)
  o(B,36,25,3,3);l(F,34,25,36,23,37,24);d(S,36,26)
  l(U,39,22,38,26,36,28);l(X,41,21,40,25,37,28)
  l(U,32,24,33,28,30,33,27,34);l(R,35,27,33,31,30,33)
  l(V,23,34,26,35,28,34);l(R,24,36,28,36)
  p(L,18,22,34,20,30,26,20,26)
  l(V,18,24,21,24);l(U,25,24,29,25)
  for(const x of [20,27]){
   l(I,x-1,26,x+1,26)
   if(walk||t!==22){d(I,x,27);d(F,x-1,27)}
  }
  o(D,24,32,5,2)
  p(U,23,29,28,29,32,32,29,33,23,31,19,32,17,32,20,29)
  l(W,17,31,20,29,23,29);l(V,24,29,28,30,30,32);l(R,25,31,28,32)
  o(M,23,29,2,1);o(F,22,28,2,1);d(W,21,28)
  // Sloping crown, stitched panels and foreshortened bill.
  p(I,16,14,20,9,28,5,37,5,43,8,46,13,45,19,40,23,32,25,24,24,17,22,14,20)
  p(A,17,14,21,10,29,6,37,6,43,9,45,14,44,18,39,22,31,23,17,20)
  p(C,17,14,23,9,30,6,37,6,42,9,43,13,39,17,29,20,18,18)
  p(E,18,14,24,9,31,6,37,7,39,10,35,14,26,17,18,16)
  p(J,19,13,25,9,31,7,35,7,29,10,26,13)
  l(K,18,14,22,10,29,7,34,6);l(Y,18,14,21,11,24,10)
  l(C,20,16,25,15,32,11,36,8);l(J,26,16,32,12,35,11)
  l(A,35,10,39,12,41,16);l(E,36,10,40,12,42,15)
  l(N,19,18,26,20,36,19,44,15);l(X,44,12,45,15,44,18,41,20)
  p(I,15,18,22,19,29,20,37,19,33,23,26,24,18,22,14,20)
  l(C,16,19,24,21,33,21);l(E,16,20,22,22,28,22);l(K,15,19,18,21,22,22)
  o(D,37,20,3,3);o(H,37,20,2,2);o(B,37,20,1,1);l(Y,35,20,36,18,38,18);d(W,36,19);d(G,38,21)
 })
 return img
}
export {I,D,L,B,T,H,G,Y,W,F,S,M,N,A,C,E,J,K,Q,R,U,V,X,Z}
// Encode the exact palette, preserving pixel edges with no dithering.
export function gif(images,delay=8){
 const palette=new Map()
 for(const f of images)for(const c of f.data)if(!palette.has(c))palette.set(c,palette.size)
 assert(palette.size<=256)
 const table=Buffer.alloc(768)
 for(const [c,i] of palette)table.writeUIntBE(c,i*3,3)
 const le=n=>[n&255,n>>8]
 const {w,h}=images[0]
 const out=[Buffer.from('GIF89a'),Buffer.from([...le(w),...le(h),247,0,0]),table,
  Buffer.from([33,255,11]),Buffer.from('NETSCAPE2.0'),Buffer.from([3,1,0,0,0])]
 for(const f of images){
  out.push(Buffer.from([33,249,4,4,delay,0,0,0,44,0,0,0,0,...le(w),...le(h),0,8]))
  let bits=0,num=0,width=9,next=258,prev=-1
  const bytes=[],dict=new Map()
  function emit(n){
   bits|=n<<num;num+=width
   while(num>=8){bytes.push(bits&255);bits>>>=8;num-=8}
  }
  emit(256)
  for(const c of f.data){
   const value=palette.get(c)
   if(prev<0){prev=value;continue}
   const key=prev*256+value
   if(dict.has(key)){prev=dict.get(key);continue}
   emit(prev)
   if(next===1<<width&&width<12)width++
   if(next<4096)dict.set(key,next++)
   else{emit(256);dict.clear();width=9;next=258}
   prev=value
  }
  emit(prev);if(next===1<<width&&width<12)width++
  emit(257);if(num)bytes.push(bits)
  for(let i=0;i<bytes.length;i+=255)out.push(Buffer.from([Math.min(255,bytes.length-i),...bytes.slice(i,i+255)]))
  out.push(Buffer.from([0]))
 }
 return Buffer.concat([...out,Buffer.from([59])])
}
export const tile=canvas(160,144)
let seed=77
const rand=n=>Math.floor((seed=seed*16807%2147483647)/2147483647*n)
tile.box(0,0,159,143,0x0e162a)
for(let y=0;y<144;y+=8)for(let x=-rand(20);x<160;){
 const w=10+rand(11),hot=Math.abs(x-25)<8+rand(39)
 const shade=rand(5)*0x030303
 tile.box(x,y+1,x+w-2,y+6,(hot?0x452737:0x141f36)+shade)
 tile.box(x+1,y,x+w-3,y+5,(hot?0x673532:0x1c3051)+shade)
 tile.box(x+2,y,x+w-4,y,(hot?0x965033:0x30486a)+shade)
 for(let k=0;k<5;k++)tile.dot(x+1+rand(w-3),y+rand(6),hot?B:0x1c3051)
 if(rand(3)===0)tile.box(x+2,y,x+3+rand(w-5),y,hot?H:X)
 if(Math.abs(x-19)<rand(18))tile.box(x+3,y+1,x+3+rand(6),y+1,rand(2)?G:Y)
 if(rand(2))tile.dot(x+rand(w),y+2,hot?G:Z)
 x+=w
}
tile.stamp(tile,0,72)

export function layers(img,parts=null){
 return function layer(dx,dy,fn){
  const s=canvas(64,80)
  function line(c,...v){
   for(let i=2;i<v.length;i+=2){
    const x=v[i-2],y=v[i-1],a=v[i]-x,b=v[i+1]-y,n=Math.max(1,Math.abs(a),Math.abs(b))
    for(let j=0;j<=n;j++)s.dot(x+Math.round(a*j/n),y+Math.round(b*j/n),c)
   }
  }
  function poly(c,...v){
   const ys=v.filter((_,i)=>i%2)
   for(let y=Math.min(...ys);y<=Math.max(...ys);y++){
    const cuts=[]
    for(let i=0,j=v.length-2;i<v.length;j=i,i+=2){
     const a=v[i+1],b=v[j+1]
     if((a>y)!=(b>y))cuts.push(Math.round(v[i]+(y-a)*(v[j]-v[i])/(b-a)))
    }
    cuts.sort((a,b)=>a-b)
    for(let i=0;i<cuts.length;i+=2)s.box(cuts[i],y,cuts[i+1],y,c)
   }
   line(c,...v,v[0],v[1])
  }
  fn(poly,line,(c,x,y,a,b)=>s.oval(x,y,a,b,c),(c,x,y)=>s.dot(x,y,c))
  s.data.forEach((c,i)=>{if(c)assert(i%64+dx>0&&i%64+dx<63&&(i>>6)+dy>0&&(i>>6)+dy<79)})
  if(parts)parts.push(s)
  img.stamp(s,dx,dy)
 }
}
