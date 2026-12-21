const {read,write}=require('../traveller/idle/png.cjs')
const frames=Array.from({length:48},(_,i)=>{
  const {w,h,out,channels}=read('proof/frame'+String(i).padStart(2,'0')+'.png')
  if(w!==480||h!==270||channels!==4) throw Error('Unexpected proof format')
  return out
})
if(frames[0].equals(frames[8])) throw Error('No motion')
write('proof/loop.png',480,270,frames,12)
