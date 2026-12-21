// Pixel brushes and world coordinates, shared by both visits.
const {read,write}=require('../traveller/idle/png.cjs')
const root='../../../Lantern/game/art/'
const W=800,H=640
const {sin,cos,abs,round,min,max,hypot}=Math
let seed=151, p=Buffer.alloc(W*H*4)
function r(n){seed=(Math.imul(1664525,seed)+1013904223)>>>0;return Math.floor(seed*n/4294967296)}
function pick(list){return list[r(list.length)]}
function mix(a,b,f){
  let c=0
  for(let s of [16,8,0])c=c*256+round(((a>>s)&255)*(1-f)+((b>>s)&255)*f)
  return c
}
function px(x,y,c,a=1){
  x=round(x);y=round(y)
  if(x<0||y<0||x>=W||y>=H)return
  let i=(x+y*W)*4
  if(a<1)c=mix(p.readUIntBE(i,3),c,a)
  p.writeUIntBE(c,i,3);p[i+3]=255
}
function box(x,y,w,h,c,a){for(let j=0;j<h;j++)for(let i=0;i<w;i++)px(x+i,y+j,c,a)}
function line(x,y,u,v,c,a){
  let n=max(abs(x-u),abs(y-v),1)
  for(let i=0;i<=n;i++)px(x+(u-x)*i/n,y+(v-y)*i/n,c,a)
}
function oval(x,y,w,h,c,a){
  for(let j=-h;j<=h;j++){
    let d=round(w*Math.sqrt(1-(j/(h+.2))**2))
    box(x-d,y+j,2*d+1,1,c,a)
  }
}
const cache={}
function stamp(name,x,y,l=0,t=0,w,h){
  let im=cache[name]??=read(root+name+'.png')
  for(let j=0;j<(h??im.h);j++)for(let i=0;i<(w??im.w);i++){
    let k=((j+t)*im.w+l+i)*im.channels
    px(x+i,y+j,im.out.readUIntBE(k,3),im.channels===4?im.out[k+3]/255:1)
  }
}
const ink=0x253043, wood=0x613f34, bark=0x96633e, sun=0xd89959
function board(x,y,w,h){
  box(x,y,w,h,wood);box(x+1,y+1,w-2,h-2,bark)
  box(x,y,w,1,sun)
  for(let i=0;i<w*h/18;i++)box(x+r(w-2),y+r(h),2,1,pick([wood,sun]),.52)
}
function fence(x,y,n){
  for(let j of [6,14])board(x,y+j,24*n,4)
  for(let i=x;i<=x+n*24;i+=24){
    oval(i,y+21,7,2,ink,.38);board(i-2,y,5,22);px(i,y+7,ink)
  }
}
function tuft(x,y,h){
  for(let j=-3;j<=3;j++){
    let k=r(h)+1
    line(x+j,y,x+j+j*.6,y-k,0x335638)
    line(x+j,y-1,x+j+j*.6,y-k-1,pick([0x709639,0x93af48,0xbabc55]))
  }
}
function patch(x,y,w,h){
  for(let i=0;i<w*h/10;i++){
    let u=x+r(w),v=y+r(h)
    tuft(u,v,5)
    if(!r(4))box(u,v-5,2,2,pick([0xffdaa0,0xffb345,0xd79fcc]))
  }
}
function bank(x){return 555+12*sin(x/83)+.0005*(x-400)**2}
function lane(x){return 354+10*sin((x-155)/112)}
for(let y=0;y<H;y++)for(let x=0;x<W;x++){
  let d=min(abs(y-lane(x))-24,abs(x-387)-19+max(0,y-220),
    abs(x-387-(y-220)*1.23)-21+max(0,220-y,y-353)*3,
    abs(x-387+(y-220)*1.22)-21+max(0,220-y,y-363)*3,
    abs(x-190)-18+max(0,260-y,y-355),abs(x-589)-16+max(0,260-y,y-350),
    abs(x-639)-17+max(0,338-y,y-514),abs(y-511)-16+max(0,112-x,x-639),
    abs(x-78-(y-367)*.32)-15+max(0,355-y,y-508))
  let m=.5+.18*sin(x/21+cos(y/8))+.16*cos(y/11+x/47)+.11*sin(y/4-x/13)+r(5)*.035
  let c=mix(0x42673e,0x95ad44,m)
  if(d<5*sin(x/30+y/13)+r(4))c=mix(0x785638,0xdcb77d,min(1,.24+m*.44-d*.012))
  if(y>bank(x))c=mix(0x204660,0x60a397,m*.45+max(0,1-(y-bank(x))/28)*.5)
  px(x,y,c)
}
for(let i=0;i<44000;i++){
  let x=r(W),y=r(H),water=y>bank(x)
  box(x,y,1+r(water?13:4),1,pick([0xffecab,ink]),water?.13:.11)
  if(!water&&!r(12)&&p[(y*W+x)*4+1]>p[(y*W+x)*4])tuft(x,y,3)
}
for(let x=0;x<W;x+=2){
  tuft(x,bank(x),7)
  if(!r(5))line(x,bank(x)+3,x+1,bank(x)-10-r(10),0x986835)
}
for(let x of [153,261]){
  oval(x,572,24,49,ink,.36)
  for(let y=552;y<613;y+=7)board(x-18,y,37,7)
  for(let y=558;y<=612;y+=34)for(let i of [-18,18]){
    board(x+i-3,y-10,7,15);oval(x+i,y-10,3,2,sun)
  }
}
for(let i=0;i<7;i++)board(119,524+i*6,176,6)
// The clear channel comes from the west, elbows south and feeds both plots.
for(let [x,y,w,h] of [[0,62,282,18],[264,62,18,104],[264,148,536,18]]){
  box(x,y,w,h,0x2c5146);box(x,y+3,w,h-5,0x427c84)
  for(let i=0;i<w*h/12;i++)box(x+r(w),y+3+r(h-5),3+r(5),1,0x97dad0,.36)
}
for(let y=137;y<179;y+=5)board(364,y,46,5)
for(let x of [365,406])board(x,136,4,43)
function field(corn,full){
  let x0=corn?0:435,w=corn?343:365
  for(let y=-12;y<=140;y+=corn?14:7){
    for(let x=x0;x<x0+w;x+=corn?9:3){
      if(x<285&&y>57)continue
      let u=x+r(4),v=y+r(4),thin=!full&&!corn&&hypot(u-478,v-132)<31
      if(thin&&!r(3))continue
      let h=thin?5+r(6):corn?27+r(9):14+r(7)
      line(u,v,u-2,v-h,0x495229)
      if(corn){
        for(let k=0;k<5;k++){
          let s=k%2?1:-1,b=v-2-k*4
          for(let j=0;j<4;j++)line(u,b+j,u+s*7,b-7+j/2,[0xaeca52,0x85aa41,0x537a39,0x365b31][j])
          line(u+s*7,b-7,u+s*10,b-4,0x95ae43)
        }
        oval(u-2,v-15,1,4,0xeaba42)
      }else{
        line(u+1,v,u-1,v-h,0xcf943f)
        oval(u-2,v-h,1,3,pick([0xd9a241,0xeeb851,0xb97c34]))
        line(u-3,v-h-4,u-2,v-h-1,0xffdd7b)
      }
    }
  }
}
field(true,true)
const land=Buffer.from(p)
function stall(x,y,rich){
  oval(x,y,48,8,ink,.45)
  for(let k of [-34,30])board(x+k,y-59,5,60)
  box(x-36,y-17,72,15,wood)
  for(let i=-36;i<36;i+=6)board(x+i,y-16,6,14)
  board(x-38,y-21,76,6)
  for(let i=0;i<(rich?3:1);i++){
    let u=x-24+i*24
    for(let j=0;j<14;j++){
      let a=u+r(16)-8,b=y-22-r(7)
      oval(a,b,3,3,[0xca512b,0xe8a532,0x82a838][i]);px(a-1,b-2,0xffdf89)
    }
    board(u-10,y-24,21,5)
  }
  for(let i=0;i<10;i++){
    let a=x-40+i*8,c=i%2?0xfbe3ac:0xb44732
    for(let j=0;j<20;j++)box(a+(i-5)*(20-j)*-.078,y-64+j,8,1,mix(c,wood,j*.014))
    oval(a+4,y-44,4,4,mix(c,wood,.36))
  }
  board(x-35,y-67,70,4)
}
function village(full){
  p=Buffer.from(land);seed=221
  field(false,full)
  seed=917
  fence(285,142,3);fence(429,142,8)
  for(let [x,y,w] of [[110,273,160],[494,268,126],[131,508,158]]){
    oval(x+w/2,y,w*.65,17,ink,.38)
    patch(x-16,y-6,32,18);patch(x+w-16,y-8,32,16)
  }
  stamp('town/middle-east',110,108,0,15,160,165)
  stamp('shops',494,110,345,20,126,158)
  stamp('town/south-west',131,342,161,14,158,166)
  for(let [x,y] of [[61,265],[309,238],[681,211],[330,479],[761,479],[55,531]])stamp('town/tree',x-32,y-76)
  for(let [x,y] of [[180,273],[578,268],[201,508]])for(let i=0;i<3;i++){box(x-12-i*2,y+i*3,44+i*4,3,0x554742);box(x-12-i*2,y+i*3,44+i*4,2,0x93846d)}
  for(let [x,y] of [[107,259],[251,273],[538,272],[166,505]])patch(x-31,y,23,9)
  for(let [x,y] of [[337,375],[410,258],[575,345],[100,522]]){
    oval(x,y,full?38:22,full?8:5,0x668486,.83)
    box(x-13,y-3,11,1,0xc1d5b9)
  }
  // Cooling rack under the bakery window.
  board(114,286,44,12);board(112,282,48,6)
  for(let i=0;i<3;i++){
    let x=121+i*14
    oval(x,281,7,4,0x763d26);oval(x,280,6,3,0xd48439)
    for(let j=-3;j<=3;j+=3)line(x+j,277,x+j-2,280,0xffda87)
  }
  stall(537,437,full);stall(697,423,full)
  stamp('town/cart',full?410:660,full?302:473)
  if(full){
    for(let x=410;x<448;x+=6)for(let j=0;j<6;j++)
      line(x+j,321,x+r(9),301+r(12),pick([0xffdc77,0xc88a2e,0xedb847]))
    for(let x=370;x<=619;x+=249)board(x,265,5,155)
    for(let i=0;i<249;i++){
      let y=267+round(21*sin(i*Math.PI/249))
      px(372+i,y,wood)
      let d=abs(i%18-6)
      if(d<=6)box(372+i,y+1,1,13-2*d,[0xd7543c,0xffcf65,0x48a99c][Math.floor(i/18)%3])
    }
  }
  write(full?'return.png':'arrival.png',W,H,[p])
}
village(false);village(true)
for(let key of ['03','06','05','08','09','13','14','15','idle-e']){
  let {w,h,out}=read(root+(key==='idle-e'?'':'town/')+key+'.png')
  write(key+'.png',w,h,[out])
}
