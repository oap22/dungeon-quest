import {deflateSync,crc32} from 'node:zlib'
import {writeFileSync} from 'node:fs'
import assert from 'node:assert/strict'
export function canvas(w,h){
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
