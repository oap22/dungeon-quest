// Offline sprite bake. Use the original turnaround for texture detail at every angle.
// Run from any directory with Node >=22.15.
const fs=require('node:fs'), path=require('node:path'), assert=require('node:assert/strict');
const {read,write}=require('./png.cjs');

const source=read(path.join(__dirname,'../turnaround.png'));
assert.deepEqual([source.w,source.h,source.channels],[1774,887,3]);
const W=320,H=400,F=48,fps=12, cols=8;
const {sin,cos,abs,min,max,round,sqrt,PI}=Math;
const clamp=x=>max(0,min(1,x));
const ease=x=>clamp(x)**2*(3-2*clamp(x));
// Direction, boot registration, wind side, fixed edge outside sleeve/bag, free hem.
const views=[
 ['s',262,382,1,72,115],['se',1535,824,-1,66,135],
 ['e',1091,824,-1,49,108],['ne',675,823,-1,44,121],
 ['n',262,820,-1,42,130],['nw',1500,382,1,59,133],
 ['w',1091,382,1,52,109],['sw',677,384,1,70,136]
];
function texture(cx,cy){
  const out=Buffer.alloc(W*H*4);
  for(let y=0;y<H;y++)for(let x=0;x<W;x++){
    const s=((cy-380+y)*source.w+cx-160+x)*3,i=(y*W+x)*4;
    const r=source.out[s],g=source.out[s+1],b=source.out[s+2];
    // The plate and its painted foot shadows are blue. Keep almost-black ink.
    let a=ease((r-g+6)/7)*ease((r-b+18)/12);
    if(y>342 && b>r+5 && g>=r+2)a=0;
    if(a<.1)continue;
    out[i]=r;out[i+1]=g;out[i+2]=b;out[i+3]=round(255*a);
  }
  // Keep the connected figure and close detached thread ends. Discard background specks.
  const seen=new Uint8Array(W*H);
  for(let id=0;id<W*H;id++){
    if(!out[id*4+3]||seen[id])continue;
    const group=[id];seen[id]=1;
    for(let i=0;i<group.length;i++){
      for(let n of [group[i]-1,group[i]+1,group[i]-W,group[i]+W]){
        if(out[n*4+3]&&!seen[n]){seen[n]=1;group.push(n)}
      }
    }
    if(group.length<24)for(let j of group)out.fill(0,j*4,j*4+4);
  }
  // Keep the dark ink in enclosed folds. Only the outside and large gaps
  // between limbs should show the ground through the silhouette.
  seen.fill(0);
  for(let id=0;id<W*H;id++){
    if(out[4*id+3]===255||seen[id])continue;
    const gap=[id];seen[id]=1;
    for(let i=0;i<gap.length;i++){
      for(const n of [gap[i]-1,gap[i]+1,gap[i]-W,gap[i]+W]){
        if(!seen[n]&&out[n*4+3]<255){seen[n]=1;gap.push(n)}
      }
    }
    if(gap.length<100)for(const j of gap){
      const s=((cy-380+Math.floor(j/W))*source.w+cx-160+j%W)*3;
      source.out.copy(out,j*4,s,s+3);
      out[j*4+3]=255;
    }
  }
  return out;
}
// Each cloth strip extends from the pinned inner folds toward the torn edge.
// Travel in depth changes projected length and light. Keep 3D segment lengths
// constant as the loose cloth lifts and rolls, with phase lag toward the hem.
function strip(t,y,len) {
  const samples=[],phase=2*PI*t, q=(y-210)/115;
  let x=0,height=0,z=0;
  for(let j=0;j<=len+34;j++){
    const s=min(1,j/len), lag=3.25*s+.92*q;
    const swell=sin(phase-lag)+.48*sin(2*phase-lag*1.55+.85);
    const curl=sin(3*phase-5*s-2*q);
    const pitch=s*(.31*swell+.11*curl);
    const yaw=.33+s*(.27*cos(phase-lag)+.16*curl);
    samples.push([x,j*cos(.33),height+.32*(z-j*sin(.33)),1+s*(.085*(cos(yaw)-cos(.33))+.07*pitch)]);
    x+=cos(pitch)*cos(yaw);height+=sin(pitch);z+=cos(pitch)*sin(yaw);
  }
  const result=[];
  for(let j=0,k=0;j<=len+16;j++){
    while(k+1<samples.length-1&&samples[k+1][0]<j)k++;
    const a=samples[k],b=samples[k+1],w=(j-a[0])/(b[0]-a[0]);
    result.push([1,2,3].map(i=>a[i]+(b[i]-a[i])*w));
  }
  return result;
}
function pose(tex,view,t){
  const [,cx,cy,sign,anchor,edge]=view;
  const rgba=Buffer.alloc(tex.length);
  const breath=1.45*sin(4*PI*t+.4)+.4*sin(2*PI*t);
  for(let y=0;y<H;y++){
    const lift=breath*ease((305-y)/121)*ease((y-64)/68);
    const flow=y>100&&y<319?strip(t,y,edge-anchor):null;
    for(let x=0;x<W;x++){
      const distance=sign*(x-160)-anchor,i=(y*W+x)*4;
      let sx=x,sy=y-lift,light=1;
      if(flow&&distance>0){
        const sample=flow[min(distance,flow.length-1)];
        const falloff=ease((y-106)/61)*ease((319-y)/24);
        sx+=sign*(sample[0]-min(distance,flow.length-1))*falloff;
        sy-=sample[1]*falloff*(1+.5*clamp((70-edge+anchor)/27));light=1+(sample[2]-1)*falloff;
      }
      if(sx<0||sx>=W-1||sy<0||sy>=H-1)continue;
      const ax=Math.floor(sx),ay=Math.floor(sy),u=sx-ax,v=sy-ay,n=(ay*W+ax)*4;
      if(!tex[n+3]&&!tex[n+7]&&!tex[n+4*W+3]&&!tex[n+4*W+7])continue;
      const a=(1-u)*(1-v)*tex[n+3],b=u*(1-v)*tex[n+7],
            c=(1-u)*v*tex[n+4*W+3],d=u*v*tex[n+4*W+7],alpha=a+b+c+d;
      if(alpha<1)continue;
      rgba[i+3]=round(alpha);
      for(let k=0;k<3;k++){
        const s=n+k;
        rgba[i+k]=min(255,round(light*(a*tex[s]+b*tex[s+4]+c*tex[s+4*W]+d*tex[s+4*W+4])/alpha));
      }
    }
  }
  return rgba;
}
function half(buf,W=320,H=400){
  const small=Buffer.alloc(W*H);
  for(let y=0;y<H;y+=2)for(let x=0;x<W;x+=2){
    const i=(y*W+x)*4,k=y*W+x*2;
    if(!(buf[i+3]||buf[i+7]||buf[i+4*W+3]||buf[i+4*W+7]))continue;
    let a=0,r=0,g=0,b=0;
    for(let n of [i,i+4,i+4*W,i+4*W+4]){
      const m=buf[n+3];a+=m;r+=m*buf[n];g+=m*buf[n+1];b+=m*buf[n+2];
    }
    small[k]=round(r/a);small[k+1]=round(g/a);small[k+2]=round(b/a);small[k+3]=round(a/4);
  }
  return small;
}
function paste(image,w,buf,bw,l,t){
  const size=bw*4;
  for(let row=0;row<buf.length/size;row++)buf.copy(image,((t+row)*w+l)*4,row*size,(row+1)*size);
}
function exportView(view){
  const [name]=view;
  const {jog}=require('../jog/rig.cjs');
  const still=t=>jog(views.indexOf(view),t,0).subarray(0,W*H*4);
  const frames=Array.from({length:F},(_,i)=>still(i/F));
  assert.deepEqual(frames[0],still(1));
  const deltas=[];
  for(let i=0;i<F;i++){
    const a=frames[i],b=frames[(i+1)%F];let d=0;
    for(let y=0;y<H;y++)for(let x=0;x<W;x++){
      const j=(y*W+x)*4;
      if(a[j+3])assert(x>1&&x<W-2&&y>1&&y<H-2,name+' touches border '+x+','+y);
      if(y>=319)assert.equal(a.readUInt32LE(j),b.readUInt32LE(j));
      if(y>120&&y<315&&view[3]*(x-160)>view[4])d+=abs(a[j]-b[j]);
    }
    deltas.push(d);
  }
  assert(min(...deltas)>0);
  console.log(name,'hem delta min/max/wrap',min(...deltas),max(...deltas),deltas[F-1]);
  for(let scale of [1,2]){
    const dir='godot/'+(scale===1?'full':'play'),w=W/scale,h=H/scale;
    fs.mkdirSync(dir,{recursive:true});
    const sheet=Buffer.alloc(w*h*F*4);
    frames.forEach((f,i)=>paste(sheet,cols*w,scale===1?f:half(f),w,i%cols*w,Math.floor(i/cols)*h));
    write(dir+'/'+name+'.png',w*cols,h*F/cols,[sheet]);
  }
  return frames;
}
module.exports={texture,pose,views,paste,half};
if(require.main===module){
process.chdir(__dirname);
const overview=Array.from({length:F},()=>Buffer.alloc(640*400*4));
const hero=Array.from({length:F},()=>Buffer.alloc(640*400*4));
for(const [i,view] of views.entries()){
  const frames=exportView(view);
  frames.forEach((f,j)=>{
    paste(overview[j],640,half(f),160,i%4*160,Math.floor(i/4)*200);
    if(i===0||i===4)paste(hero[j],640,f,W,i===0?0:320,0);
  });
}
function preview(name,frames){
  for(const buf of frames)for(let i=0;i<buf.length;i+=4){
    const a=buf[i+3]/255;
    for(let k=0;k<3;k++)buf[i+k]=round(a*buf[i+k]+(1-a)*[15,24,43][k]);
    buf[i+3]=255;
  }
  write(name,640,400,frames,fps);
}
preview('idle.png',hero);
preview('directions.png',overview);

require('./resources.cjs')(views.map(v=>v[0]),W,H,F,fps,cols);
}
