// Seeded flagstone plate. Preserve the raised shop thresholds and the full facade.
const {read,write}=require(process.argv[2])
const {out,w,h}=read(process.argv[3])
const original=Buffer.from(out)
let seed=329
function roll(n){seed=(Math.imul(seed,1664525)+1013904223)>>>0;return (seed>>>8)%n}
const get=(x,y)=>out.readUIntBE(4*(y*w+x),3)
const put=(x,y,c)=>{if(x>=0&&x<w&&y>=182&&y<h)out.writeUIntBE(c,4*(y*w+x),3)}
const tint=(c,k)=>[16,8,0].reduce((a,b)=>256*a+Math.max(0,Math.min(255,Math.round(((c>>b)&255)+k))),0)
const dark=0x192135
const picks=[0x364358,0x38445a,0x424c62,0x384759,0x454e5f,0x303e52,0x414c65,0x384356]
function stone(left,top,width,height){
 const rock=picks[roll(picks.length)],slant=roll(5)-2
 const chipped=roll(3)===0,cut=roll(width-5)+2, sun=roll(12)+8
 const pits=Array.from({length:roll(4)},()=>[roll(width-2)+1,roll(height-2)+1])
 for(let i=0;i<width;i++){
   const edge=Math.min(i,width-1-i)
   const upper=(edge<2?2-edge:0)+(chipped&&Math.abs(i-cut)<2?2-Math.abs(i-cut):0)
   const lower=height-2-(edge===0?1:0)-(i>width*.7&&slant===2?1:0)
   for(let j=upper;j<=lower;j++){
     const x=left+i+Math.round(slant*j/height)
     const y=top+j+Math.round(1.6*Math.sin(x/24+top/41)+.7*Math.sin(x/8))
     let tone=i===0||j===lower?-15:i===width-1?-9:j===upper?sun:0
     if(j>height*.55&&i<width*.6)tone-=5
     if(pits.some(([a,b])=>j===b&&i>=a&&i<=a+1))tone-=12
     if(j===upper&&i>width*.7)tone-=8
     put(x,y,tint(rock,tone))
   }
 }
}
for(let y=182;y<h;y++)for(let x=0;x<w;x++)put(x,y,0x252e42)
for(let y=177;y<274;){
 const tall=7+roll(5)
 for(let x=-roll(21);x<w;){
   const wide=10+roll(17)
   if(tall>=10&&roll(4)===0){
     stone(x,y,wide,5)
     stone(x,y+5,wide,tall-5)
   }else stone(x,y,wide,tall)
   x+=wide
 }
 y+=tall
}
// Broken edges and small loose fragments around the worst fissures.
function crack(x,y,dir,n,branch=true){
 let drift=roll(2)?1:-1
 for(let i=0;i<n;i++){
   const dx=dir*(1+roll(4))
   for(let k=0;k<Math.abs(dx);k++){
      put(x,y,dark)
      if(roll(4)===0)put(x,y+1,tint(get(x,y+1),14))
      x+=dir
   }
   if(i===Math.floor(n/2)&&branch)crack(x,y+1,-dir,4+roll(3),false)
   if(roll(5)===0)drift*=-1
   y+=drift
   if(branch&&roll(5)===0){
     put(x,y,dark);put(x+1,y,dark);put(x,y+1,0x263044)
     put(x+2,y+2,0x617088);put(x+3,y+2,0x506079);put(x+2,y+3,dark)
   }
 }
}
for(const [x,y,d,n] of [[6,194,1,12],[123,199,-1,12],[164,228,1,9],[114,249,-1,18],[196,259,1,10],[298,203,1,8],[390,219,-1,16],[313,246,-1,10],[437,258,-1,14],[470,190,-1,10]])crack(x,y,d,n)
// Stepped cross-course breaks interrupt the long horizontal courses.
for(const [start,top,n,dir] of [[85,183,19,1],[175,243,21,-1],[314,185,23,-1],[433,216,22,1],[135,225,13,-1],[358,246,18,1]]){
 let x=start
 for(let j=0;j<n;j++){
   const y=top+j, dx=roll(4)===0?-dir:dir*roll(3)
   for(let i=Math.min(x,x+dx);i<=Math.max(x,x+dx);i++)put(i,y,dark)
   if(j===6||j===14)crack(x,y,-dir,4,false)
   if(j%5<2)put(x+2,y,tint(get(x+2,y),13))
   x+=dx
 }
}
// Pools settle into low sections, with broken horizontal bands of sky.
for(const [cx,cy,rx,ry] of [[46,188,31,4],[145,213,23,4],[32,242,26,5],[215,238,34,5],[250,201,24,5],[340,232,18,4],[413,194,29,5],[396,261,25,3]]){
 for(let j=-ry;j<=ry;j++){
  const span=Math.floor(rx*Math.sqrt(1-(j/ry)**2)), shift=roll(9)-4+Math.round(j*(cx%5-2))
  for(let i=-span+shift;i<span+shift;i++){
   const x=cx+i,y=cy+j
   if(x<0||x>=w)continue
   let c=j===0||j===-2?0x374960:0x2a384e
   if(i<shift-span+3||i>=span+shift-3)c=0x202b41
   if((j===1||j===-2)&&Math.abs(i+shift)<rx*.52 && (i+cx+j*2)%11<8)c=0x4d617a
   if(i+span-shift<5 && j%2===0)continue
   put(x,y,c)
  }
 }
}
if(!out.subarray(0,182*w*4).equals(original.subarray(0,182*w*4)))throw Error('Facade changed')
write(process.argv[4],w,h,[out])
