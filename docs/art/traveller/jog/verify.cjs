// Check decoded sprite contacts at both ends of the scale range, independently
// from the joints. Road speed is 12 source pixels per pose, or 6 on screen.
const {read}=require('../idle/png.cjs'), assert=require('node:assert/strict');
process.chdir(__dirname);
for(const [folder,scale] of [['full',1],['play',2],['pixel',4]]){
  for(const direction of ['e','w']){
    const {w,out}=read('godot/'+folder+'/'+direction+'.png');
    const sign=direction==='e'?1:-1;
    const width=320/scale,height=432/scale;
    const start=direction==='e'?12:0;
    const offsets=[];
    for(let f=0;f<=8;f++){
      const i=start+f;
      const bottom=Math.floor(377/scale);
      let xs=[];
      for(let y=bottom-1;y<=bottom;y++)for(let x=0;x<width;x++){
        const idx=((Math.floor(i/6)*height+y)*w+(i%6)*width+x)*4;
        if(out[idx+3]>127)xs.push(x);
      }
      assert(xs.length>0,'Boot missing in '+direction+i);
      offsets.push((Math.min(...xs)+Math.max(...xs))/2+sign*f*12/scale);
    }
    const drift=Math.max(...offsets)-Math.min(...offsets);
    console.log(folder,direction,'near sole excursion',drift,'texels');
    assert(drift<=1);
  }
}
if(process.argv.includes('--capture')){
  const road=read('godot/street.png');
  let worst=1;
  for(let f=0;f<120;f++){
    const img=read('godot/.godot/pass'+String(f).padStart(3,'0')+'.png');
    assert(img.w===1152&&img.h===648);
    let equal=0;
    for(let y=15;y<30;y++)for(let x=0;x<384;x++){
      const p=((3*y+1)*img.w+3*x+1)*img.channels;
      const q=((y+1)*road.w+x+40+2*f)*road.channels;
      if(img.out[p]===road.out[q]&&img.out[p+1]===road.out[q+1]&&img.out[p+2]===road.out[q+2])equal++;
    }
    worst=Math.min(worst,equal/(15*384));
  }
  console.log('Minimum matching road pixels over 120 frames',worst);
  assert(worst>.85);
}
