// Use the original Shopkeeper's four cardinal animation sheets and V5 grid.
const {read,write}=require('./png.cjs')
const fs=require('node:fs')
const assert=require('node:assert/strict')
process.chdir(__dirname)
const {round,min,max,floor}=Math
function sample(src,t,x,y){
 let n=0,r=0,g=0,b=0
 for(let j=0;j<4;j++)for(let i=0;i<4;i++){
  const u=80+4*x+i,v=190+4*(y-47)+j
  if(u<0||u>=160||v<0||v>=200)continue
  const p=4*((floor(t/12)*200+v)*src.w+t%12*160+u)
  if(!src.out[p+3])continue
  n++;r+=src.out[p];g+=src.out[p+1];b+=src.out[p+2]
 }
 if(n<7)return 0
 const q=a=>min(255,max(6,round((a/n*1.09-4)/12)*12))
 return q(r)<<16|q(g)<<8|q(b)
}
// Hair / headwear, tunic, sleeves, kerchief, skin depth, cut, garment.
const cast=[
 ['342334','794031','596577','ce8334',.68,'knot','hammer'],
 ['613425','c89a6a','416159','83302a',1,'moustache','apron'],
 ['a84521','256460','4c695b','9863a4',.9,'braid','herbs'],
 ['58617a','394968','697388','d39844',.72,'helm','guard'],
 ['dfbd89','c59969','873c47','ce8544',1,'bonnet','apron'],
 ['963b20','75442c','425c76','ba7637',.86,'beard','hammer'],
 ['382538','60486d','876276','c79b52',.66,'curls','pen'],
 ['bb5627','30645b','b98b63','e7a448',1,'tails','dress'],
 ['332334','b16a2d','5b4951','438877',.65,'crop','bag'],
 ['332233','883f5b','68486c','dfb881',.88,'bob','dress'],
 ['395c84','394e76','376772','e49538',1,'cap','bag'],
 ['4c2c24','326664','833954','d4ab7d',.87,'knot','pins'],
 ['b47831','37546b','305a5d','b8863e',.76,'brim','bag'],
 ['b7a29b','664763','586259','b28574',1,'bun','dress'],
 ['32716b','394967','a45e26','47988b',1,'cap','bag'],
 ['49566d','355562','6b7583','50a298',.88,'plume','guard'],
 ['2f3b38','3b4a48','4a4a50','a5303a',.9,'hood','witness']
]
function tint(rgb,light){
 const q=shift=>min(255,round(((rgb>>shift)&255)*light))
 return q(16)<<16|q(8)<<8|q(0)
}
function pose(base,id,d,t){
 const [hair,coat,sleeve,trim,skin,cut,job]=cast[id].map((v,k)=>k<4?parseInt(v,16):v)
 const child=id>=7&&id<=10, side=d%2, back=d===2
 const dir=[0,1,0,-1][d],walk=t>=12,phase=walk?(t-12)*Math.PI/12:0
 const lift=walk?round(Math.cos(phase*2)*1.4):round(Math.sin(t*Math.PI/6)*1.5)
 const head=round((32-190+lift+(walk?3+3*[1,0,-1,0][d]:0))/4-.5)+47
 const cx=walk?dir*4+round(Math.sin(phase)*[1,0,-1,0][d]):0
 const buf=new Uint32Array(48*54)
 const dot=(x,y,c)=>{if(y>0&&y<53&&x>-23&&x<23)buf[y*48+x+24]=c}
 const at=(x,y)=>buf[y*48+x+24]
 for(let y=1;y<53;y++)for(let x=-20;x<20;x++){
  const c=base[y*48+x+24]
  if(!c)continue
  const r=c>>16,g=c>>8&255,b=c&255
  const l=(r*2+g*3+b)/6
  const u=x-cx,v=y-head
  let color=c
  if(v<=4){
   if(v< -1 || back || (v<=1 && (r<75||g>=r*.85)) || (side&&u*dir<-1))
    color=tint(hair,min(1.68,l/70))
   else color=tint(c,skin)
  }else if(y<36){
   const hand=y>=21&&r>108&&r>1.42*g&&g>b*1.18&&(side||Math.abs(x)>=6)
   const arm=(b>r*.8&&g>r*.82)||(!side&&Math.abs(x)>5&&y<23)
   if(hand)color=tint(c,skin)
   else if(l>24)color=tint(arm?sleeve:coat,min(1.65,l/(arm?68:61)))
  }
  dot(x,y,color)
 }
 const ink=0x271b24,gold=0xd99544
 const mark=(u,v,c)=>dot(cx+u,head+v,c)
 function patch(x,y,r,h,c){
  for(let j=-h;j<=h;j++)for(let i=-r;i<=r;i++)
   if((i/(r+.3))**2+(j/(h+.3))**2<=1)
    mark(x+i,y+j,tint(c,max(.3,1-.32*i/r-.46*j/h)))
 }
 if(!['cap','hood','brim','helm','plume','bonnet'].includes(cut)){
  for(let j=-6;j<=-1;j++)for(let i=-7;i<=7;i++)
   if(Math.abs(i)>3||j< -4)mark(i,j,0)
  patch(-dir,-3,3,1,hair)
  patch(-dir-1,-4,2,1,hair)
  mark(-dir-2,-4,tint(hair,1.95))
  mark(-dir+2,-1,tint(hair,.68))
  mark(-dir-3,-2,tint(hair,1.25))
 }
 if(['knot','bun','curls'].includes(cut))patch(-dir*3,-4,2,2,hair)
 if(cut==='bonnet')patch(-dir,-3,4,2,hair)
 if(cut==='helm'||cut==='plume'){
  patch(0,-3,4,2,hair)
  for(let i=-4;i<=4;i++)mark(i,-1,tint(trim,1-i*.1))
  if(cut==='plume')patch(-3,-5,2,1,trim)
 }
 if(cut==='brim')for(let i=-5;i<=5;i++)mark(i,-1,tint(hair,1.2-i*.09))
 if(cut==='hood'){
  // A deep cowl with a peak that leans back. It frames the face from every side.
  for(let y=-5;y<=5;y++)for(let x=-6;x<=6;x++){
   const wide=y<-3?3:y<-1?5:6
   if(Math.abs(x)>wide)continue
   mark(x,y,Math.abs(x)===wide||y===5?0x1b2226:tint(hair,max(.6,1.5-x*.1-(y+5)*.09)))
  }
  // A tired human face, drained by bad sleep. One eye is the green of the Everroot.
  if(!back){
   const rows=side?['.dddd','dkksk','dkESs','dkssS','dkkmk','.dkk.']:['.ddddd.','dkkkkkd','dkEkGkd','dkkSkkd','dkkmmkd','.dkkkd.']
   const inks={d:0x141519,k:0xcfa68f,s:0xe6c4aa,S:0xb08572,m:0x9a6054,E:0x21131d,G:0x9ff27a}
   for(const [j,row] of rows.entries())for(const [i,ch] of [...row].entries())
    if(ch!=='.')mark(side?dir*(i+1):i-3,j-2,ch==='E'&&dir===1?inks.G:inks[ch])
  }
  for(let i=0;i<4;i++)mark(-dir*(3+i)+(side?0:i-2),-6+floor(i/2),tint(hair,1.2-i*.15))
 }
 if(['braid','tails','bob','curls','bun','knot'].includes(cut)){
  for(const s of side?[-dir]:[-1,1]){
   patch(s*3,1,1,cut==='bob'?3:2,hair)
   if(cut==='tails'||(cut==='braid'&&(side||s<0))){
    const len=cut==='tails'?5:10
    for(let j=0;j<len;j++)patch(s*(4+round(Math.sin(phase)*j/len)),2+j,1,1,j===len-2?trim:hair)
   }
  }
 }
 if(!back&&cut!=='hood'){
  if(!side){
   for(let i=-2;i<=1;i++){
    mark(i,-1,tint(0xd87b46,skin*(1-i*.1)))
    mark(i,0,tint(0xe08853,skin))
    mark(i,1,tint(0xc36b40,skin))
   }
  }
  for(const i of side?[2*dir]:[-2,0])mark(i,0,!walk&&t===(id*7)%12?0x714030:0x21131d)
  mark(side?dir*3:-1,1,tint(0xebac72,skin))
  if(cut==='beard')patch(dir,3,3,2,hair)
  if(cut==='moustache'||cut==='beard'||cut==='brim')
   for(let i=-2;i<=1;i++)mark(dir+i,2,tint(hair,.65))
  else for(let i=-1;i<=1;i++)mark(dir+i-1,2,tint(0x713628,skin))
 }
 // Tie accessories to the collar and waist, keeping moving hands unobstructed.
 const belt=26+round(lift/4), mid=walk?dir*2:0
 for(let i=-4;i<=4;i++)if(at(mid+i,head+6))
  dot(mid+i,head+6-floor(Math.abs(i)/3),tint(trim,1-i*.1))
 if(!side){
  for(let i=-5;i<=5;i++)if(at(i,belt))dot(i,belt,0x382023)
  if(!back){
   dot(-1,belt,gold);dot(0,belt,0xf6bc66)
   if(job==='bag'||job==='pen'||job==='herbs'){
    for(let i=0;i<12;i++)dot(round(i*.65)-4,belt-11+i,0x90502e)
    for(let j=0;j<5;j++)for(let i=1;i<=4;i++)dot(i,belt+j,tint(0x804427,j===0?1.4:1-i*.09))
    dot(2,belt+2,gold)
    if(job!=='bag')for(let i=0;i<3;i++)dot(2+i,belt-2+i%2,job==='pen'?0xeacf9b:0xb990ce)
   }
   if(job==='hammer'){
    for(let i=0;i<7;i++)dot(-4,belt+i,0x9a5529)
    for(let i=-6;i<=-2;i++){dot(i,belt+1,0xb0a7a3);dot(i,belt+2,0x585162)}
   }
   if(job==='guard')for(let i=-2;i<=2;i++)dot(i,belt+6,trim)
   if(job==='pins')for(let i=1;i<=3;i++)dot(i,belt+2,i===2?gold:0xc65545)
  }
 }
 return buf
}
const chores=require('./chores.cjs')
const builds=require('./builds.cjs')
// Redraw the garments at their final pixel size. A step moves the hem but
// never changes the ankle anchor. Profile views keep the painted swing.
function dress(art,id,d,t){
 const [neck,belt,shoulder,waist,hip,hem,skull]=builds[id]
 const [,fabric,,accent,,,job]=cast[id]
 const cloth=parseInt(fabric,16),trim=parseInt(accent,16)
 const child=id>=7&&id<=10,side=d%2,dir=[0,1,0,-1][d]
 const walk=t>=12, phase=walk?(t-12)*Math.PI/12:0
 const swing=round(Math.sin(phase)),shift=walk?dir*2:0
 const pixels=new Uint32Array(48*54)
 const draw=(x,y,c)=>{if(y>0&&y<53&&Math.abs(x)<23)pixels[48*y+24+x]=c}
 const mix=(a,b,u)=>a+(b-a)*min(1,max(0,u))
 for(let y=1;y<53;y++){
  const v=y<neck?13+(y-neck)/skull:y<belt?13+13*(y-neck)/(belt-neck):26+21*(y-belt)/(47-belt)
  if(v<0||v>53)continue
  const breadth=v<12?skull:v<16?mix(skull,shoulder,(v-12)/4):
    v<26?mix(shoulder,waist,(v-16)/10):v<32?mix(waist,hip,(v-26)/6):
    mix(hip,child?.76:1,(v-32)/7)
  const center=walk?dir*max(0,4-(v-8)*.15):0
  const stoop=id===13?dir*round(max(0,3-v/7)):0
  for(let x=-21;x<=21;x++){
   const sx=round((x-stoop-center)/breadth+center)
   if(Math.abs(sx)>=24)continue
   const c=art[round(v)*48+24+sx]
   if(c)draw(x,y,c)
  }
 }
 if(hem){
  const end=hem+(walk&&Math.cos(2*phase)<-.5?1:0)
  const wide=round(hip*(side?6:8))
  for(let y=belt+2;y<=end;y++){
   const u=(y-belt)/(end-belt)
   const radius=round(mix((side?3:5)*waist,wide,u))
   const offset=round((1-u)*shift+u*(side?-dir:swing))
   for(let i=-radius;i<=radius;i++){
    if(u<.55&&Math.abs(i)<radius-1)continue
    const fold=Math.cos((i+radius)*1.55)*.14
    const light=Math.abs(i)===radius||y===end?.38:.91-i*.038+fold-u*.18
    draw(offset+i,y,tint(y===end-1&&id!==4?trim:cloth,light))
   }
  }
 }
 // Shoulder mantles, mail caps and children's contrasting hoods.
 if(child||id===13||job==='guard'||id===6){
  const span=round((side?4:7)*shoulder)
  for(let x=-span;x<=span;x++){
   const edge=Math.abs(x)/span
   const depth=job==='guard'?round(2+Math.sin(edge*Math.PI)*1.5-edge):round((child?3:5)*(1-edge*.65))
   if(job==='guard'&&edge<.48)continue
   for(let j=0;j<=depth;j++){
    const y=neck+round(edge*edge*3)+j
    const c=job==='guard'?0x70798a:id===13?0x644968:id===6?0x815872:trim
    draw(x+shift,y,tint(j===depth?tint(trim,.76):c,(j===0?1.25:.86)-x*.04-j*.09))
   }
  }
 }
 chores(pixels,id,d,t,belt)
 if(id===16)haunt(pixels)
 return pixels
}
// Drain the warmth from Rowan's painted hands, so they match the face.
function haunt(pixels){
 for(let i=48*19;i<48*34;i++){
  const c=pixels[i],r=c>>16,g=c>>8&255,b=c&255
  if(r>95&&r>1.35*g&&g>1.05*b)pixels[i]=tint(0xcfa68f,min(1.12,(r*2+g*3+b)/6/165))
 }
}
const width=48*12,height=54*12
const sheets=cast.map(()=>Buffer.alloc(width*height*4))
for(let d=0;d<4;d++){
 const src=read('../drawn-'+2*d+'-0.png')
 for(let t=0;t<36;t++){
  const base=new Uint32Array(48*54)
  for(let y=0;y<54;y++)for(let x=-20;x<20;x++)
   base[y*48+x+24]=sample(src,t<12?t*4:48+t-12,x,y)
  for(const [id,out] of sheets.entries()){
   const art=dress(pose(base,id,d,t),id,d,t)
   const left=t%12*48,top=(d*3+floor(t/12))*54
   for(let y=0;y<54;y++)for(let x=0;x<48;x++){
    const c=art[y*48+x]
    if(!c)continue
    assert(x>0&&x<47&&y>0&&y<53)
    out.writeUInt32BE(c*256+255,4*((top+y)*width+left+x))
   }
  }
 }
}
// Leave a sheet alone when its pixels did not change.
sheets.forEach((out,i)=>{
 const file=String(i+1).padStart(2,'0')+'.png'
 if(!fs.existsSync(file)||!read(file).out.equals(out))write(file,width,height,[out])
})
// Check the actual exports, including every directional walk loop.
for(const [id,out] of sheets.entries()){
 const png=read(String(id+1).padStart(2,'0')+'.png')
 assert(png.out.equals(out))
 for(let d=0;d<4;d++){
  const steps=new Set()
  for(let t=0;t<36;t++){
   const rows=[]
   for(let y=0;y<54;y++){
    const offset=4*((d*162+floor(t/12)*54+y)*width+t%12*48)
    rows.push(out.subarray(offset,offset+48*4))
   }
   assert(rows.some(row=>row.some(Boolean)))
   if(t>=12)steps.add(Buffer.concat(rows).toString('base64'))
  }
  assert(steps.size>=12)
 }
}
console.log('Verified 17 residents, 68 directional walks and 2448 cells.')
