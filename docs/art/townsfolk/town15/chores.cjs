// Props share a cell and phase with their carrier. Tools are occluded when
// the carrier turns away. All positions are relative to the foot line.
module.exports=function chores(pixels,id,d,t,belt){
 const side=[0,1,0,-1][d],back=d===2,walk=t>=12
 const bob=walk?Math.round(Math.cos((t-12)*Math.PI/6)):0
 const ink=0x231b25,oak=0x773e26,edge=0xc27a3b,skin=0xe7985c,light=0xf5c880
 const dot=(x,y,c)=>{pixels[y*48+24+x]=c}
 function box(x,y,w,h,c){
  for(let i=0;i<w;i++)for(let j=0;j<h;j++)dot(x+i,y+j,c)
 }
 function line(x,y,u,v,c){
  const n=Math.max(1,Math.abs(x-u),Math.abs(y-v))
  for(let i=0;i<=n;i++)dot(Math.round(x+(u-x)*i/n),Math.round(y+(v-y)*i/n),c)
 }
 if(id===0&&!side&&!back){
  // A two-beat lift, strike and rest at the forge.
  const lift=[0,3,7,9,6,0,0,2,6,4,0,0][t%12]
  box(-18,45,13,2,ink);box(-16,40,9,5,0x45282a);box(-15,40,2,5,oak)
  box(-17,38,11,2,ink);box(-14,34,5,4,0x414052)
  box(-18,31,13,3,ink);box(-17,31,12,1,0x8b8791)
  box(-15,30,7,1,0xed7434)
  line(-8,27,-11,27-Math.round(lift*.45),oak)
  line(-10,27-Math.round(lift*.45),-13,29-lift,edge)
  box(-15,26-lift,5,4,ink);box(-15,26-lift,5,1,0xb1a99b)
  box(-14,27-lift,3,2,0x545261)
  box(-11,26-Math.round(lift*.45),3,2,0xb16c46)
  if(t===5||t===10){dot(-17,27,light);dot(-19,29,0xff8823);dot(-9,28,light)}
 }
 if((id===4||id===14)&&!back){
  const bread=id===4
  const lift=walk?bob:[0,0,0,1,1,2,2,1,1,0,0,0][t]
  const x=side*(walk?8:6),y=belt+1-lift,w=bread?8:5
  if(!side){
   for(const s of [-1,1])for(let y=belt+1;y<=belt+5;y++)
    for(let i=bread?7:5;i<=11;i++)dot(s*i,y,0)
  }
  if(bread){
   box(x-w,y-1,w*2+1,3,ink);box(x-w,y-1,w*2+1,1,edge)
   for(const u of [-5,0,5]){
    box(x+u-2,y-4,5,3,oak);box(x+u-1,y-5,3,3,0xe39b48)
    box(x+u-1,y-5,2,1,light);dot(x+u,y-4,oak)
   }
  }else{
   box(x-w,y-7,11,9,ink);box(x-w+1,y-6,9,7,0xa36539)
   box(x-w+1,y-6,9,2,0xd39b57);box(x,y-6,1,7,light)
   box(x-w+1,y-3,9,1,light);box(x,y-3,2,2,0xa7352a)
  }
  for(const s of side?[-side]:[-1,1]){
   const start=side?1:s*(bread?7:6)
   const end=x+s*(w-2)
   for(let j=0;j<3;j++)line(start,belt-3+j,end,y+j,bread?0x7f3942:0x93552d)
   box(end-1,y,3,2,skin);dot(end-1,y,light)
  }
 }
 if(id===12){
  // A swinging wooden pail at the fisherman's right hand.
  const x=side? -side*4:back?-9:9
  const y=belt+4+bob, end=x+(walk?Math.round(2*Math.sin((t-12)*Math.PI/12)):0)
  line(x,y,end-3,y+5,0x998675);line(x,y,end+3,y+5,0x998675)
  box(end-3,y+5,7,6,ink);box(end-2,y+5,5,5,oak)
  box(end-3,y+5,7,1,0xaba593);box(end-2,y+8,5,1,edge)
  line(side?0:x,y-4,x,y,0x3a5054);box(x-1,y-1,2,2,0xb87341)
 }
}
