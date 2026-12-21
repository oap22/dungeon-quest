const assert=require('node:assert/strict'),{crc32}=require('node:zlib');
const {read}=require('../idle/png.cjs');
for(const [name,width,height,pivot] of [['a',96,108,95],['b',48,54,47],['c',32,36,32]]){
  const {w,h,out,channels}=read(__dirname+'/'+name+'.png');
  assert.deepEqual([w,h,channels],[width*24,height,4]);
  const world=108/h,heights=[],alpha=new Set(),frames=new Set(),feet=[[],[]];
  for(let i=0;i<24;i++){
    const rows=[];let bottom=-1,top=h,heel=0;
    for(let y=0;y<h;y++){
      const index=4*(y*w+i*width);
      rows.push(out.subarray(index,index+4*width));
      for(let x=0;x<width;x++){
        const opacity=out[index+4*x+3];
        alpha.add(opacity);
        if(opacity===0)continue;
        assert(x>0&&y>0&&x<width-1&&y<h-1);
        if(opacity<128)continue;
        top=Math.min(y,top);
        if(y>bottom){bottom=y;heel=x}
      }
    }
    frames.add(crc32(Buffer.concat(rows)));
    heights.push(bottom-top+1);
    if(i%12<=8){
      const half=i<12?0:1;
      assert.equal(bottom,pivot-1-(half?0:Math.round(3/world)));
      feet[half].push(world*heel+3*(i%12));
    }
  }
  assert.equal(frames.size,24);
  assert(alpha.has(0)&&alpha.has(255));
  if(name!=='a')assert.equal(alpha.size,2);
  const drift=feet.map(series=>Math.max(...series)-Math.min(...series));
  assert(Math.max(...drift)<=1);
  console.log(name,w+'x'+h,'RGBA, 24 poses, clear borders, heights',Math.min(...heights),Math.max(...heights),'stance excursion (world px)',drift);
}
