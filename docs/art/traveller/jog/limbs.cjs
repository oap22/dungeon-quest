// Reproduce the lifted boot in isolation. Keep the torque at the ankle out
// of the cuff. No contact measurement can detect a disconnected swing leg.
const {skeleton,W,H,shoe}=require('./rig.cjs');
const assert=require('node:assert/strict');
let missing=0,checked=0,minToe=Infinity;
for(let d=0;d<8;d++)for(let k=0;k<=5;k++)for(const side of [-1,1])for(let i=0;i<24;i++){
  const leg=skeleton(d,i/24,side,(k/5)**2*(3-2*k/5)),buf=Buffer.alloc(W*H*4);
  shoe(buf,d,leg,1);
  const [x,y]=leg.ankle,dx=leg.knee[0]-x,dy=leg.knee[1]-y;
  const len=Math.hypot(dx,dy);
  const alpha=(a,b)=>buf[(Math.round(b)*W+Math.round(a))*4+3];
  // The upper part of the leather must cover the centreline of the shin.
  for(let r=1;r<=22;r++){
    if(alpha(x+dx*r/len,y+dy*r/len)<80)missing++;
    checked++;
  }
  if(d===0){
    let lowest=0;
    for(let y=0;y<H;y++)if(alpha(x,y)>128)lowest=y;
    minToe=Math.min(minToe,lowest-Math.ceil(leg.knee[1]+18));
  }
  let n=0;
  for(let j=0;j<buf.length;j+=4)if(buf[j+3]>127)n++;
  if(!n)throw Error('Empty boot');
}
console.log('Uncovered shin samples',missing,'of',checked);
assert.equal(missing,0);
console.log('Minimum visible toe under front knee',minToe);
assert(minToe>=16,'Less than four world pixels of toe clearance');
