// Adapted from the traveller's jog rig for a walk with overlapping stance.
import assert from 'node:assert/strict'
const {sin,cos,PI,hypot,max,min,abs,sqrt,round:r}=Math
const boots=[[96,86,110],[64,55,77],[77,65,102],[86,77,108],[96,86,106],[76,56,86],[84,59,96],[98,87,108]]
export const stride=72
export function leg(d,t,side){
 const angle=d*PI/4,s=sin(angle),c=cos(angle)
 const phase=((t+(side>0?0:12))%24)/24
 const u=max(0,(phase-13/24)*24/11)
 const travel=stride*(13/48-phase+u*u*(3-2*u))
 const lift=12*sin(PI*u)**2*(1+.38*cos(PI*u))
 const tip=.42*sin(PI*u)*sin(PI*u+1.4)
 const lane=side*13,bob=r(1.65*cos(t*PI/6))
 const hipHeight=75-bob,ankleHeight=15+lift,h=hipHeight-ankleHeight
 const length=hypot(h,travel),bend=sqrt(max(0,32.7**2-length**2/4))/length
 const project=(f,z,l)=>[80+s*f+c*l,190-z+.375*(c*f-s*l-abs(s)*13)]
 return {side,phase,tip:tip*s,hip:project(0,hipHeight,lane*.87),knee:project(travel/2+h*bend,hipHeight-h/2+travel*bend,lane),ankle:project(travel,ankleHeight,lane),ground:project(travel,0,lane),depth:c*travel-s*lane}
}
function shade(c,q){
 return (min(255,r((c>>16)*q))<<16)|(min(255,r(((c>>8)&255)*q))<<8)|min(255,r((c&255)*q))
}
function fabric(img,src,a,b,r0,r1,light,top,bottom){
 const dx=b[0]-a[0],dy=b[1]-a[1],len=hypot(dx,dy)
 for(let y=r(min(a[1],b[1]))-11;y<=max(a[1],b[1])+11;y++)
 for(let x=r(min(a[0],b[0]))-11;x<=max(a[0],b[0])+11;x++){
  const u=((x-a[0])*dx+(y-a[1])*dy)/(len*len)
  const v=((x-a[0])*dy-(y-a[1])*dx)/len
  const k=max(0,min(1,u)),radius=r0+(r1-r0)*k
  const dist=hypot(v,(u-k)*len)
  if(dist>radius)continue
  const p=src.data[r(top+(bottom-top)*k)*160+r(68+v/radius*6)]||0x2a1e22
  img.dot(x,y,dist>radius-1?0x150e17:shade(p,light*(1.17-.3*(v/radius)**2)))
 }
}
export function legs(img,art,d,t){
 const [ax,left,right]=boots[d],s=sin(d*PI/4),c=cos(d*PI/4)
 const order=[leg(d,t,-1),leg(d,t,1)].sort((a,b)=>abs(s)>.5?s*(b.side-a.side):a.depth-b.depth)
 for(const [i,k] of order.entries()){
  const light=i?1:.76
  fabric(img,art[0],k.hip,k.knee,10,9,light,146,155)
  fabric(img,art[0],k.knee,k.ankle,9,6,light,151,161)
  const [x,y]=k.ankle.map(r),flip=abs(s)<.1&&k.side*c<0
  const shin=Math.atan2(k.knee[0]-k.ankle[0],k.ankle[1]-k.knee[1])
  for(const cuff of [false,true]){
   const angle=cuff?shin:k.tip,u=cos(angle),v=sin(angle)
   for(let j=-24;j<24;j++)for(let a=-29;a<30;a++){
    const tx=ax+(flip?-1:1)*r(a*u+j*v),ty=175+r(j*u-a*v)
    if(tx<left||tx>=right||ty<(cuff?159:167)||ty>(cuff?173:190))continue
    if(ty<171&&abs(tx-ax)>10)continue
    const col=art[d].data[ty*160+tx]
    if(col)img.dot(x+a,y+j,shade(col,light))
   }
  }
  for(let j=-11;j<=3;j++){
   const u=r(x-j*sin(shin)),v=r(y+j*cos(shin))
   assert(img.data[v*160+u],'shin gap '+[d,t,k.side,j])
  }
 }
}
for(let d=0;d<8;d++)for(const side of [-1,1]){
 const angle=d*PI/4,first=side<0?12:0
 const base=leg(d,first,side).ground
 for(let t=0;t<=13;t++){
  const p=leg(d,first+t,side).ground
  assert(hypot(p[0]+3*t*sin(angle)-base[0],p[1]+1.125*t*cos(angle)-base[1])<1e-6)
 }
}
