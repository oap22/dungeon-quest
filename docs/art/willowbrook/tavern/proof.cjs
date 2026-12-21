// Build the loop from the engine's actual camera output.
const {read,write}=require('../../traveller/idle/png.cjs')
const frames=Array.from({length:156},(_,i)=>{
  const {w,h,out}=read('proof/raw'+i+'.png')
  if(w!==480||h!==270)throw Error('Camera size')
  return out
})
write('proof/entrance.png',480,270,frames,12)

const glide=Array.from({length:135},(_,i)=>read('proof/glide'+i+'.png').out)
write('proof/mage.png',480,270,glide,15)

for(const [name,n] of [['East',17],['West',17],['Door',22]]){
  const frames=Array.from({length:n},(_,i)=>read('proof/'+name+i+'.png').out)
  write('proof/'+name+'.png',480,270,[...Array(6).fill(frames[0]),...frames,...Array(9).fill(frames[n-1])],30)
}

const greeting=Array.from({length:166},(_,i)=>read('proof/nellaWalk'+i+'.png').out)
write('proof/greeting.png',480,270,greeting,15)
