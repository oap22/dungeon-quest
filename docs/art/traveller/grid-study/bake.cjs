// East-facing art experiment. Keep all 24 inputs, their order and their contact timing.
const {read,write}=require('../idle/png.cjs');
const {out,w:srcWidth}=read(__dirname+'/../jog/godot/play/e.png');
const {min,max,round,floor}=Math;
const colors={
  k:'150f1d',a:'281827',b:'3b2330',d:'4c2c28',e:'703c26',f:'9b5228',
  h:'c87433',g:'ffc365',u:'e79956',s:'ffbe7b',t:'cf7547',
  r:'5b172a',m:'9d1929',c:'db2c29',o:'ff6030',l:'362d39',p:'59404a'
};
for(const key in colors)colors[key]=colors[key].match(/../g).map(i=>parseInt(i,16));
// Pixel clusters for the profile. The highlight follows the hair crest, never the step.
const heads={
  b:['....gh..h..','..hgfefghh.','.hfhehfeffh','hfdehfdeekf','.edefekktsk','.dkekttsks.','.adktutssts','..akdettsk.','..kkketss..','....kdtkk..'],
  c:['...g.h..','.hghhfh.','hfeefkfh','.edkttk.','.dktukss','.akteus.','..kktts.']
};
function cluster(r,g,b,x,y,small){
  const light=.36*r+.5*g+.14*b;
  if(light<24)return 'k';
  if(r>g*1.78 && b>g*.82 && y<144 && (x<88||y<72)){
    return r<58?'a':r<99?'r':r<145?'m':r<201?'c':'o';
  }
  if(y>130&&r<1.66*g)return light<34?'k':light<54?'l':'p';
  if(light>130&&y<123&&x>78)return light>161?'s':'u';
  if(light<36)return 'a';
  if(light<49)return small?'d':'b';
  if(light<68)return 'd';
  if(light<85)return 'e';
  if(light<109)return 'f';
  if(light<141)return 'h';
  return 'g';
}
module.exports={colors,heads,cluster};
if(require.main===module)for(const [name,w,h,px,py,scale] of [['a',96,108,48,95,2],['b',48,54,24,47,4],['c',32,36,16,32,6]]){
  const sheet=Buffer.alloc(w*h*24*4);
  for(let i=0;i<24;i++){
    const at=(x,y)=>4*((216*floor(i/6)+y)*srcWidth+160*(i%6)+x);
    const put=(x,y,c)=>sheet.set(c,4*((24*y+i)*w+x));
    let crest=216;
    for(let y=0;y<h;y++)for(let x=0;x<w;x++){
      const sx=80+(x-px)*scale,sy=190+(y-py)*scale;
      if(name==='a'){
        if(sx>=0&&sx<160){
          const off=at(sx+1,sy+1);
          if(out[off+3])put(x,y,out.subarray(off,off+4));
        }
        continue;
      }
      let red=0,green=0,blue=0,total=0,glint=0;
      for(let j=0;j<scale;j++)for(let k=0;k<scale;k++){
        if(sx+k<0||sx+k>=160||sy+j<0||sy+j>=216)continue;
        const off=at(sx+k,sy+j),a=out[off+3]/255;
        if(a>.5)crest=min(crest,sy+j);
        red+=out[off]*a;green+=out[off+1]*a;blue+=out[off+2]*a;total+=a;
        glint+=Number(a>.6&&out[off]>180&&out[off+1]>94);
      }
      if(total<scale*scale*.39)continue;
      let key=glint>total*.15&&sy>96?'h':cluster(red/total,green/total,blue/total,sx+scale/2,sy+scale/2,name==='c');
      // Retain the bright fold of red wool, the brass pin and the boot leather.
      if(sy<140&&key==='m'&&red/total>116)key='c';
      if(sy>140&&red>1.65*green&&red/total>67)key=red/total>115?'h':'f';
      if(sy>81&&sy<112&&sx>94&&glint>total*.07)key='s';
      put(x,y,[...colors[key],255]);
    }
    if(name==='a')continue;
    const top=round((crest-190)/scale)+py;
    const pin=px+(name==='b'?7:4);
    put(pin,top+heads[name].length,[...colors.g,255]);
    put(pin-1,top+heads[name].length,[...colors.c,255]);
    for(let y=0;y<top+heads[name].length;y++)for(let x=px-1;x<w;x++){
      const key=heads[name][y-top]?.[x-px];
      if(colors[key])put(x,y,[...colors[key],255]);
      else if(y<top+heads[name].length-2||x>px+floor(36/scale))put(x,y,[0,0,0,0]);
    }
  }
  write(__dirname+'/'+name+'.png',w*24,h,[sheet]);
}
