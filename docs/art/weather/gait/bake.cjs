// Input is the traveller team's original turnaround and idle texture module.
// No writes to their checkout. The weather sample owns these two trial walks.
const path = require("node:path");
process.env.TRAVELLER_ART = path.resolve(process.argv[2]);
const {write} = require(process.env.TRAVELLER_ART+"/idle/png.cjs");
const {walk,skeleton,W,H} = require("./rig.cjs");
for (const [d,dir] of [[2,"east"],[4,"north"]]) {
  const atlas=Buffer.alloc(W*H*24*4);
  const anchors=[];
  for(let f=0;f<24;f++){
    const frame=walk(d,f/24);
    const joints=[1,-1].map(side=>skeleton(d,f/24,side));
    anchors.push(joints);
    for(let j=0;j<H;j++){
      const start=((Math.floor(f/6)*H+j)*6+f%6)*W*4;
      frame.copy(atlas,start,j*W*4,(j+1)*W*4);
    }
  }
  const dest=path.join(__dirname,"../sample/.godot/",dir);
  write(dest+".png",W*6,H*4,[atlas]);
  require("node:fs").writeFileSync(dest+".json", JSON.stringify(anchors));
}
