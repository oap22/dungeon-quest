// Playtest-only 48 × 54 travel and idle strips, pivots at (24,47).
const {colors,heads,cluster}=require('./bake.cjs');
const {read,write}=require('../idle/png.cjs');
const {min,max,round,floor}=Math;
const fs=require('node:fs');
const directions=['s','se','e','ne','n','nw','w','sw'];
const mirror=rows=>rows.map(row=>row.split('').reverse().join(''));
const faces={
  e:heads.b,
  se:['...h.gh....','..gfhffghh.','.hfefhfeffh','hfdehhfekef','.edfeekktsh','.ddketssstk','.aktutskssk','..adttsssts','...kdtssst.','....kdtkk..'],
  s:['...hg..h...','.hfhfgfhfh.','hfefhfefefh','efdhfeefhfe','.edketkekd.','.dkttstttk.','.dkskssksk.','..ttsssst..','..kttutsk..','...ktttk...'],
  n:['....hgh.h..','..ghfhhfgf.','.hfefefhefh','heefehfeeed','.edfeeedfed','.dfdedfedd.','.ddddeedak.','..adadada..','..kaaaakk..','...kkaak...'],
  ne:['...hgh..h..','..hhffghgf.','.hfefheffeh','heeefdfedfh','.dfeeedefed','.aedeeedtt.','.daadedktst','..aadakatk.','..kaadktk..','....kakk...']
};
for(const name of ['e','ne','se'])faces[name.replace('e','w')]=mirror(faces[name]);
// Lock each painted head to the neck. Texture edges vary by a source pixel.
const runOrigins={s:18,se:21,e:26,ne:23,n:18,nw:15,w:10,sw:16};
const W=48,H=54,px=24,py=47;
function bake(name,run){
  const source=run?'jog':'idle',count=run?24:48,cols=run?6:8,height=run?216:200;
  const {out,w}=read(__dirname+'/../'+source+'/godot/play/'+name+'.png');
  const atlas=Buffer.alloc(W*H*count*4);
  const direction=directions.indexOf(name)*Math.PI/4;
  const side=Math.sin(direction),depth=Math.cos(direction);
  const lead=run?round(2*side):0,drop=run?round(1+depth):0;
  const nearFront=['s','se','sw'].includes(name);
  for(let i=0;i<count;i++){
    const at=(x,y)=>4*((height*floor(i/cols)+y)*w+160*(i%cols)+x);
    const pixel=(x,y)=>4*((count*y+i)*W+x);
    const put=(x,y,key)=>atlas.set(key?[...colors[key],255]:[0,0,0,0],pixel(x,y));
    let crest=height,left=160,right=0;
    for(let y=0;y<39;y++)for(let x=0;x<160;x++)if(out[at(x,y)+3]>127){
      crest=min(crest,y);left=min(left,x);right=max(right,x);
    }
    const face=faces[name],top=round((crest-190)/4)+py+drop;
    const sway=(name==='s'||name==='se')?(i>0&&i<12?1:0):
      (name==='n'||name==='sw')?(i>=12?1:0):0;
    const start=run?runOrigins[name]+sway:round((left+right+1-160)/8-5.5)+px;
    // Shift upper body along the heading, pivoting at the belt. Feet, ankle
    // pitch and contact timing come straight from the approved eight-way rig.
    for(let y=0;y<H;y++)for(let x=0;x<W;x++){
      const lift=min(1,max(0,(30-y)/20));
      const sx=80+(x-px)*4-round(4*lead*lift),sy=190+(y-py)*4-round(4*drop*lift);
      let red=0,green=0,blue=0,total=0,glint=0;
      for(let j=0;j<4;j++)for(let k=0;k<4;k++){
        if(sx+k<0||sx+k>=160||sy+j<0||sy+j>=height)continue;
        const off=at(sx+k,sy+j),a=out[off+3]/255;
        red+=out[off]*a;green+=out[off+1]*a;blue+=out[off+2]*a;total+=a;
        glint+=Number(a>.6&&out[off]>180&&out[off+1]>94);
      }
      if(total<6.24)continue;
      const tx=side<-.1?158-sx:sx+2;
      let key=glint>total*.15&&sy>96?'h':cluster(red/total,green/total,blue/total,tx,sy+2,false);
      if(sy<140&&key==='m'&&red/total>116)key='c';
      if(sy>140&&red>1.65*green&&red/total>67)key=red/total>115?'h':'f';
      if(sy>81&&sy<112&&tx>94&&glint>total*.07)key='s';
      if(sy<125&&sy>42&&red>green*2.15&&blue>green*.9&&red>total*66)
        key=red/total>163?'c':red/total>92?'m':'r';
      put(x,y,key);
    }
    for(let y=0;y<top+10;y++)for(let x=0;x<W;x++){
      const key=face[y-top]?.[x-start];
      if(colors[key])put(x,y,key);
      else if(y<top+8||x<start-1||x>start+11)put(x,y);
    }
    if(nearFront||Math.abs(side)>.9){
      const pin=start+(name==='s'?8:side>0?7:3);
      const collar=top+10;
      for(let x=pin-2;x<=pin+2;x++)if(atlas[pixel(x,collar)+3]&&atlas[pixel(x,collar)]<123)put(x,collar,'m');
      put(pin,collar,'g');put(pin+(side<0?1:-1),collar,'c');
    }
  }
  write(__dirname+'/'+(run?'run':'idle')+'-'+name+'.png',W*count,H,[atlas]);
}
const stride={};
for(const name of directions){
  bake(name,false);bake(name,true);
  const [x,y]=require('../jog/contacts.json').travel[name].travel.map(v=>v/8);
  stride[name]={x,y,length:Math.hypot(x,y)};
}
fs.writeFileSync(__dirname+'/medium.json',JSON.stringify({cell:[W,H],pivot:[px,py],run:{frames:24,hz:35,stance:[[0,8],[12,20]],stride},idle:{frames:48,hz:12}},null,2)+'\n');
