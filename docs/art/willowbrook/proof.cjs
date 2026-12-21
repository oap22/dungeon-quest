const {read,write}=require('../traveller/idle/png.cjs')
const frames=Array.from({length:48},(_,i)=>{
  const {w,h,out}=read('proof/frame_'+String(i).padStart(2,'0')+'.png')
  if(w!==720||h!==360)throw Error('World dimensions')
  return out
})
if(new Set(frames.map(f=>require('node:crypto').createHash('sha256').update(f).digest('hex'))).size!==48)throw Error('Repeated frames')
write('proof/arrival.png',720,360,frames)
