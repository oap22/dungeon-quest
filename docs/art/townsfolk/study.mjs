// Original south-facing studies. Run with Node 22+. Foot pivot (20,48).
import {deflateSync,crc32} from 'node:zlib'
import {writeFileSync} from 'node:fs'
import assert from 'node:assert/strict'
function canvas(w,h){
 const data=new Uint32Array(w*h)
 function dot(x,y,c){if(x>=0&&y>=0&&x<w&&y<h)data[y*w+x]=c}
 function box(x,y,a,b,c){for(let j=y;j<=b;j++) for(let i=x;i<=a;i++)dot(i,j,c)}
 function oval(x,y,a,b,c){
  for(let j=-b;j<=b;j++){
   let r=Math.floor((a+.45)*Math.sqrt(1-(j/(b+.35))**2))
   box(x-r,y+j,x+r,y+j,c)
  }
 }
 function stamp(s,x,y,k=1){
  s.data.forEach((c,i)=>{if(c){let u=x+i%s.w*k,v=y+Math.floor(i/s.w)*k;box(u,v,u+k-1,v+k-1,c)}})
 }
 function save(name){
  const n=x=>{let b=Buffer.alloc(4);b.writeUInt32BE(x);return b}
  const join=Buffer.concat
  function chunk(t,d){let b=join([Buffer.from(t),d]);return join([n(d.length),b,n(crc32(b))])}
  let raw=Buffer.alloc((w*4+1)*h)
  data.forEach((c,i)=>raw.writeUInt32BE(c*256+(c?255:0),4*i+1+Math.floor(i/w)))
  writeFileSync(new URL(name+'.png',import.meta.url),join([Buffer.from('89504e470d0a1a0a','hex'),
   chunk('IHDR',join([n(w),n(h),Buffer.from([8,6,0,0,0])])),
   chunk('IDAT',deflateSync(raw)),chunk('IEND',Buffer.alloc(0))]))
 }
 return {w,h,data,dot,box,oval,stamp,save}
}
const ink=0x100f21,dark=0x362032,leather=0x703a30,tan=0xb56433,honey=0xf9ad45,
light=0xffec99,skin=0xe18a55,peach=0xffc27a,teal=0x15505b,sea=0x25817c,
mint=0x75c5a2,blue=0x283663,indigo=0x425d98,sky=0x809ccc,cream=0xffe3aa,
silver=0xb2a59c,grey=0x665977
function keeper(a){
 const sprite=canvas(40,52)
 function layer(paint){
  const s=canvas(40,52)
  paint(s)
  sprite.stamp(s,0,0)
 }
 layer(({oval:o,box:b})=>{
  for(let x of [14,25]){
   b(x-3,36,x+3,46,ink);o(x,46,4,2,ink);o(x,45,3,2,dark)
   b(x-2,44,x+1,45,leather);b(x-2,44,x-1,44,tan)
  }
 })
 layer(({oval:o,box:b,dot:p})=>{
  o(20,30,a?13:10,12,ink)
  if(!a){o(20,38,13,6,ink);o(20,37,12,6,blue);o(17,36,9,6,indigo)
   b(12,35,13,40,sky);b(21,37,22,42,blue)}
  o(20,30,a?12:9,11,a?teal:blue)
  o(17,28,8,10,a?sea:indigo)
  for(let x of a?[8,32]:[10,30]){
   o(x,28,5,8,ink);o(x,27,4,7,a?teal:blue);o(x-1,25,3,5,a?sea:indigo)
   o(x-2,23,1,2,a?mint:sky);o(x,34,3,4,ink);o(x,34,2,3,leather)
   o(x-1,33,1,2,skin);b(x-3,30,x+2,31,silver);b(x-3,30,x,30,cream)
  }
  if(a){
   o(19,33,10,9,dark);o(18,32,9,9,leather);o(16,31,6,9,tan)
   b(12,22,14,29,tan);b(23,22,25,29,leather)
   b(11,36,12,38,honey);b(14,40,20,40,tan)
  }else{
   o(19,22,9,5,teal);o(17,22,7,4,sea);b(13,25,14,36,teal)
   b(14,26,15,33,mint);o(19,26,2,2,dark);o(19,26,1,1,honey);p(18,25,light)
  }
  b(10,30,28,32,dark);b(11,30,26,30,leather);b(16,30,20,32,honey);b(17,31,19,31,dark);p(16,30,light)
  if(a){
   o(25,32,3,3,ink);o(25,32,2,2,honey);o(25,32,1,1,dark)
   for(let x of [23,27]){b(x-1,34,x+1,39,dark);b(x,34,x,x===23?39:37,honey);p(x+1,x===23?38:36,light);p(x,34,light)}
  }else{
   for(let i=0;i<12;i++){
    let x=29-Math.floor(i/2);b(x-3,26+i,x+3,26+i,dark);b(x-2,26+i,x+2,26+i,silver);b(x-1,26+i,x,26+i,cream)
   }
   o(29,26,3,2,leather);o(29,26,2,1,cream);p(30,26,tan)
   b(24,31,29,32,leather);p(26,31,honey);o(29,33,2,2,skin);b(28,32,29,32,peach)
  }
 })
 layer(({oval:o,box:b,dot:p})=>{
  o(19,15,10,9,ink);o(19,15,9,8,a?grey:leather)
  o(18,17,7,6,leather);o(17,17,6,5,skin);o(15,17,4,4,peach)
  for(let x of [14,21]){b(x-1,15,x+1,15,dark);b(x,17,x,18,ink)}
  b(17,18,18,19,peach);p(18,20,leather)
  if(a){
   o(18,23,6,3,dark);o(18,23,4,2,grey)
   for(let x of [14,21]){o(x,21,4,2,silver);o(x-1,20,3,1,cream)}
   b(16,19,18,20,skin);b(16,19,17,19,peach)
   o(20,10,13,7,ink);o(20,9,12,6,teal);o(17,8,9,5,sea)
   o(14,6,5,2,mint);b(11,7,17,8,sea);o(24,9,3,3,teal)
   o(17,13,10,3,ink);o(17,12,10,2,teal);b(10,11,19,11,sea)
   b(10,13,17,13,mint);o(26,12,2,2,dark);o(26,12,1,1,honey);p(25,11,light)
  }else{
   b(16,21,19,21,leather);p(20,20,leather)
   o(20,11,10,6,dark);o(18,10,9,5,tan);o(15,9,5,3,honey)
   o(23,11,6,4,leather);o(22,10,5,3,tan)
   o(24,6,7,5,ink);o(24,6,6,4,leather);o(23,5,5,3,tan);o(22,4,3,1,honey)
   b(20,9,27,10,teal);b(20,9,23,9,mint)
   for(let i=0;i<10;i++){let x=27+i,y=12-i;b(x,y-1,x,y+1,dark);p(x,y,honey);if(i>3)b(x-2,y-1,x,y,cream)}
   o(27,16,2,4,leather);b(26,15,26,18,tan);p(26,21,light)
  }
  for(let x of [14,21]){b(x,17,x+1,18,ink);p(x,17,0x54312c);p(x-1,16,skin)
  }
 })
 assert(sprite.data.every((c,i)=>!c||(i%40>0&&i%40<39&&i>=40&&i<49*40)))
 return sprite
}
const board=canvas(720,510)
board.box(0,0,719,509,0x10182a)
for(let i=0;i<2;i++){
 const s=keeper(!i)
 s.save(i?'quill':'keys')
 const street=canvas(180,90)
 let seed=71
 const rand=n=>Math.floor(((seed=seed*16807%2147483647)/2147483647)*n)
 street.box(0,0,179,89,0x101930)
 for(let y=-2;y<90;y+=7)for(let x=-rand(15);x<180;){
  const w=9+rand(10),hot=Math.abs(x-40)<rand(46),v=rand(12)*0x010101
  street.box(x,y+1,x+w-2,y+5,(hot?0x52343a:0x172745)+v)
  street.box(x+1,y,x+w-3,y+4,(hot?0x794a39:0x23395a)+v)
  street.box(x+2,y,x+3+rand(w-5),y,hot?tan:0x40547c)
  if(rand(3)===0)street.box(x+3,y+1,x+5,y+1,hot?honey:sky)
  x+=w
 }
 street.oval(95,71,18,6,0x101930);street.oval(90,71,12,4,ink)
 street.stamp(s,70,23)
 for(let j=0;j<50;j++){
  let x=rand(180),y=rand(90)
  if(Math.abs(x-90)<14)continue
  for(let k=0;k<rand(10)+2;k++)street.dot(x-Math.floor(k/3),y+k,0x597ca3)
 }
 board.stamp(street,i*360,0,2)
 board.stamp(s,i*360+60,190,6)
}
board.box(359,0,360,509,0x35405a)
board.save('comparison')
