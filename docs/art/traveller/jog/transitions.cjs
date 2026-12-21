// Bake poses, never blend RGBA silhouettes. The first 48 cells share the idle rig.
// The next four rows of poses cover every stride phase at each intermediate weight.
const {W,H,jog}=require('./rig.cjs');
const {views,paste,half}=require('../idle/bake.cjs');
const {write,read}=require('../idle/png.cjs');
const assert=require('node:assert/strict');
process.chdir(__dirname);
const w=W/2,h=H/2,cols=12;
for(const [d,[name]] of views.entries()){
  const sheet=Buffer.alloc(w*h*4*144);
  const idle=read('../idle/godot/play/'+name+'.png');
  for(let level=0;level<5;level++){
    const f=level/5, weight=f*f*(3-2*f);
    for(let i=0;i<(level?24:48);i++){
      const frame=jog(d,i/(level?24:48),weight);
      for(let p=3;p<frame.length;p+=4)if(frame[p]){
        const x=(p>>>2)%W,y=Math.floor(p/(W*4));
        assert(x>0&&x<W-1&&y>0&&y<H-1,name+' border '+i);
      }
      const small=half(frame,W,H);
      if(!level)for(let y=0;y<200;y++){
        const k=4*((Math.floor(i/8)*200+y)*idle.w+(i%8)*w);
        assert(small.subarray(y*w*4,(y+1)*w*4).equals(idle.out.subarray(k,k+w*4)),name+' idle mismatch '+i);
      }
      const cell=level?48+(level-1)*24+i:i;
      paste(sheet,cols*w,small,w,cell%cols*w,Math.floor(cell/cols)*h);
    }
  }
  write('godot/play/blend_'+name+'.png',cols*w,12*h,[sheet]);
  console.log(name,'48 matching idles and 96 in-betweens');
}
