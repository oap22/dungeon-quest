// Reconstruct the planted point from the rig and the actual Godot pose log.
const assert=require('node:assert/strict'),fs=require('node:fs');
const {skeleton}=require('./rig.cjs'),{views}=require('../idle/bake.cjs');
process.chdir(__dirname);
const rows=fs.readFileSync('godot/.godot/motion.csv','utf8').trim().split(/\r?\n/);
assert.equal(rows.length,240);
let previous=new Map(),max=0,snapped=0,checked=0;
for(const [index,line] of rows.entries()){
  const [tick,face,k,frame,x,y]=line.split(',');
  assert.equal(+tick,index);
  const d=views.findIndex(v=>v[0]===face);
  const f=k/5,weight=f*f*(3-2*f),points=new Map();
  for(const side of [-1,1]){
    const leg=skeleton(d,frame/24,side,weight);
    if(leg.lift>1e-5)continue;
    const key=face+side, prior=previous.get(key);
    const ground=leg.ground.map((p,i)=>p/2+Number([x,y][i]));
    const pixel=leg.ground.map((p,i)=>Math.round(p/2)+Math.round([x,y][i]));
    if(prior){
      const error=(a,b)=>Math.max(...a.map((v,i)=>Math.abs(v-b[i])));
      max=Math.max(max,error(prior.ground,ground));
      snapped=Math.max(snapped,error(prior.pixel,pixel));
      if(+k>0&&+k<5)checked++;
    }
    points.set(key,prior||{ground,pixel});
  }
  previous=points;
}
console.log('Transition contacts',checked,'worst drift in play pixels',max,'after rounding',snapped);
assert(checked>=16 && max<.001 && snapped<=1);
