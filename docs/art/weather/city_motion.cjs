// Bake contacts and check the route against the supplied street layout.
const fs=require('node:fs'), path=require('node:path');
const {skeleton}=require(path.resolve(process.argv[2],'jog/rig.cjs'));
const dest=path.join(__dirname,'sample/city');
const read=name=>JSON.parse(fs.readFileSync(path.join(dest,name+'.json')));
const layout=read('layout'),props=read('pivots');
const travel=[['w',6,144],['sw',7,60],['w',6,48],['nw',5,44],['n',4,60]];
const steps=[];
let [x,y]=layout.route_checkpoints['far quay'];
const rects=layout.footprints.map(f=>f.bounds);
for(const {kind,at:[px,py]} of layout.furnishings){
  const [w,h]=props[kind].blocking_size;
  rects.push([px-w/2,py-h/2,px+w/2,py+h/2]);
}
let clearance=Infinity;
for(const [dir,id,count] of travel){
  for(let i=0;i<count;i++){
    const frame=steps.length%24;
    const boots=[1,-1].map(side=>{
      const leg=skeleton(id,frame/24,side);
      return [Math.round(leg.ground[0]/4-40),Math.round(leg.ground[1]/4-95),Math.min(29,leg.lift)];
    });
    for(const [l,t,r,b] of rects){
      clearance=Math.min(clearance,Math.hypot(Math.max(l-x,x-r,0),Math.max(t-y,y-b,0)));
    }
    if(x>layout.bridge[0]&&x<layout.bridge[2]&&(y<layout.bridge[1]+10||y>layout.bridge[3]-10))
      throw Error('Off bridge');
    steps.push({dir,frame,x,y,boots});
    x+=3*Math.sin(id*Math.PI/4);
    y+=1.125*Math.cos(id*Math.PI/4);
  }
  console.log(dir,x,y);
}
console.log('Minimum clearance',clearance);
if(clearance<10)throw Error('Footprint conflict');
fs.writeFileSync(path.join(dest,'route.json'),JSON.stringify(steps));
