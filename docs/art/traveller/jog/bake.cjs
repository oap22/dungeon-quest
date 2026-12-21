const {W,H,stride,base,jog,skeleton}=require('./rig.cjs');
const {views,paste}=require('../idle/bake.cjs');
const {write}=require('../idle/png.cjs');
const fs=require('node:fs'),z=require('node:zlib'),assert=require('node:assert/strict');
process.chdir(__dirname);
const count=24,cols=6,fps=32;
const {half}=require('../idle/bake.cjs');
// Opaque pixel clusters with a hard silhouette. Preserve warm highlights.
function pixelated(frame){
  const pixels=half(frame,W/2,H/2);
  for(let i=0;i<pixels.length;i+=4){
    if(pixels[i+3]<115){pixels.fill(0,i,i+4);continue}
    if(pixels[i+3]<195)for(let k=0;k<3;k++)pixels[i+k]*=.65;
    pixels[i+3]=255;
    for(let k=0;k<3;k++)pixels[i+k]=Math.min(255,Math.round(pixels[i+k]/8)*8);
  }
  return pixels;
}
const grid=Array.from({length:count},()=>Buffer.alloc(W*2*H*4));
const travel={};
for(const [d,[name]] of views.entries()){
  const frames=[], small=[];
  const a=d*Math.PI/4,delta=[stride*Math.sin(a),stride*.375*Math.cos(a)];
  const contacts=[];
  for(let i=0;i<count;i++){
    const t=i/count,frame=jog(d,t);
    frames.push(frame);small.push(half(frame,W,H));
    paste(grid[i],W*2,small[i],W/2,d%4*W/2,(d>>2)*H/2);
    for(let k=3;k<frame.length;k+=4)if(frame[k]){
      const x=(k>>>2)%W,y=Math.floor(k/4/W);
      assert(x>0&&x<W-1&&y>0&&y<H-1,name+' clipped '+i+' at '+x+','+y);
    }
    const contact=skeleton(d,t,i<count/2?1:-1);
    if(i%12>8){
      assert(contact.lift>0&&skeleton(d,t,i<12?-1:1).lift>0);
      contacts.push(null);
      continue;
    }
    assert(contact.lift<1e-8);
    const [x,y]=contact.ground;
    contacts.push([x,y]);
    const px=Math.round(x),py=Math.round(y)-9;
    assert(frame[4*(py*W+px)+3]>100,name+' missing foot '+i);
  }
  for(let i=1;i<count;i++)if(contacts[i]&&contacts[i-1]){
    for(const k of [0,1])assert(Math.abs(contacts[i][k]+delta[k]/count-contacts[i-1][k])<1e-6);
  }
  assert.equal(z.crc32(jog(d,1)),z.crc32(frames[0]));
  for(const [scale,list] of [[1,frames],[2,small],[4,small.map(pixelated)]]){
    assert.equal(new Set(list.map(f=>z.crc32(f))).size,count);
    const w=W/scale,h=H/scale,atlas=Buffer.alloc(w*h*count*4);
    list.forEach((f,i)=>paste(atlas,cols*w,f,w,i%cols*w,Math.floor(i/cols)*h));
    const dir='godot/'+(scale===1?'full':scale===2?'play':'pixel');
    fs.mkdirSync(dir,{recursive:true});
    write(dir+'/'+name+'.png',w*cols,h*count/cols,[atlas]);
  }
  travel[name]={travel:delta.map(v=>Math.round(v*1000)/1000),contacts:contacts.map(pt=>pt?.map(v=>Math.round(v*1000)/1000))};
  console.log(name,'24 distinct poses per size, loop, borders and both stance paths checked');
}
fs.writeFileSync('contacts.json',JSON.stringify({fps,count,base,stride,travel},null,2)+'\n');
for(const buf of grid)for(let i=0;i<buf.length;i+=4){
  const alpha=buf[i+3]/255;
  for(let c=0;c<3;c++)buf[i+c]=Math.round(alpha*buf[i+c]+(1-alpha)*[15,24,43][c]);
  buf[i+3]=255;
}
write('directions.png',W*2,H,grid,fps);
require('../idle/resources.cjs')(views.map(v=>v[0]),W,H,count,fps,cols,'jog');
