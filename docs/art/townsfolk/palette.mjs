// Handpicked shared ramps. The contour is one native pixel, including at diagonals.
import {canvas} from './pixels.mjs'
export const palette=('100e1c 20152a 302139 42304a 574059 786379 a39092 d9b8a0 ffe1ab fff3c7 '+
 '0d1e32 12354a 12505c 146966 268782 54aa94 99d3aa '+
 '381b27 50232a 72322a 92452c ba602f de8540 ffa74e ffcd68 fff088 '+
 '823c38 ae5340 d47652 f39961 ffbd80 ebd0ad 39344a 51485b 7f8196').split(' ').map(x=>parseInt(x,16))
const cache=new Map()
function paint(a,b,c){
 const key=(a>>2)*4096+(b>>2)*64+(c>>2)
 if(cache.has(key))return cache.get(key)
 let score=Infinity,color
 for(const p of palette){
  const dist=((p>>16)-a)**2+1.25*(((p>>8)&255)-b)**2+((p&255)-c)**2
  if(dist<score){color=p;score=dist}
 }
 cache.set(key,color)
 return color
}
export function pixelPose(raw){
 const img=canvas(64,88)
 for(let y=1;y<87;y++)for(let x=1;x<63;x++){
  const i=y*256+x*2
  let r=0,g=0,b=0,n=0
  for(const k of [i,i+1,i+128,i+129]){
   const p=raw[k]
   if(p&&p!==0x100e1c){r+=p>>16;g+=(p>>8)&255;b+=p&255;n++}
  }
  if(n>=2)img.dot(x,y,paint(1.14*r/n,1.07*g/n,.94*b/n))
 }
 const src=img.data.slice()
 for(let i=64;i<src.length-64;i++)if(!src[i]&&(src[i-1]||src[i+1]||src[i-64]||src[i+64]))img.data[i]=palette[0]
 return img
}
