import {read} from '../texture.cjs'
import {canvas} from '../pixels.mjs'
import assert from 'node:assert/strict'
import {fileURLToPath} from 'node:url'
process.chdir(fileURLToPath(new URL('..',import.meta.url)))
const src=read('drawn-0-0.png')
const board=canvas(864,324)
board.data.fill(0x162337)
for(const [name,k,py] of [['a',2,95],['b',4,47],['c',6,32]]){
 const w=192/k,h=216/k,img=canvas(48*w,h)
 for(let t=0;t<48;t++){
  for(let y=0;y<h;y++)for(let x=0;x<w;x++){
   let n=0,r=0,g=0,b=0,key=0
   for(let j=0;j<k;j++)for(let i=0;i<k;i++){
    const u=80+k*(x-w/2)+i,v=190+k*(y-py)+j
    if(u<0||u>=160||v<0||v>=200)continue
    const p=4*((Math.floor(t/12)*200+v)*src.w+t%12*160+u)
    const a=src.out[p],m=src.out[p+1],c=src.out[p+2]
    if(!src.out[p+3])continue
    n++;r+=a;g+=m;b+=c
    if(u>=87&&u<=101&&v>=105&&v<=133&&a>148&&m>85&&m>1.8*c)key++
   }
   if(n<k*k*.42)continue
   const step=k===2?1:k===4?12:20
   const q=a=>Math.min(255,Math.max(6,Math.round((a/n*1.09-4)/step)*step))
   let color=key>=k/2&&k>2?0xac6828:(q(r)<<16)|(q(g)<<8)|q(b)
   if(k>2){
    const dx=x-w/2,v=y-py
    const head=Math.round((32-190+1.5*Math.sin(t*Math.PI/24))/k-.5)
    if(v===head&&(dx===-2||dx===0))color=0x321825
    if(v===head+1&&dx===-1)color=0xebac72
    if(v===head+2&&dx>=-2&&dx<=0)color=0x613023
    if(k===4&&v>=-21&&v<=-15){
     const line=['.##.','#..#','.##.','.#.#','.#.#','.#.#','##.#'][v+21]
     if(line[dx-2]==='#')color=v===-21?0xffce70:0xda9039
     else if(dx>=2&&dx<=5)color=0x48241c
    }
    if(k===6&&v>=-14&&v<=-11&&dx>=2&&dx<=3)color=(dx===2||v===-14||v===-11)?0xd39136:0x4b251a
   }
   img.dot(t*w+x,y,color)
   if(t===0){
    const z=1.5*k,u=288*([2,4,6].indexOf(k))+x*z,v=y*z
    board.box(u,v,u+z-1,v+z-1,color)
   }
  }
 }
 img.save('grid-study/'+name)
 const {w:width,h:height,out}=read('grid-study/'+name+'.png')
 assert(width===48*w&&height===h)
 const heights=[],poses=new Set()
 for(let t=0;t<48;t++){
  let top=h,bottom=0,pose=''
  for(let y=0;y<h;y++)for(let x=0;x<w;x++){
   const i=4*(width*y+t*w+x)
   if(out[i+3]){
    assert(x>0&&x<w-1&&y>0&&y<h-1)
    top=Math.min(y,top);bottom=Math.max(y,bottom)
    pose+=x+','+y+':'+out.readUIntBE(i,3)
   }
  }
  assert(bottom===py-1)
  heights.push(bottom-top+1);poses.add(pose)
 }
 console.log(name,width,height,'alpha heights',Math.min(...heights),Math.max(...heights),'sole',py-1,'distinct poses',poses.size)
}
board.save('grid-study/check')
