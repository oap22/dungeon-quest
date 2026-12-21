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
      let u=x+r(4),v=y+r(4)
      // Bare soil breaks the rows nearest the sluice into ragged islands.
      const damage=!corn&&!full && [
        [455,115,19,20],[489,83,29,16],[457,62,14,13],
        [529,49,31,15],[557,79,18,13],[600,108,21,13],
        [478,26,20,11],[639,68,26,14]
      ].some(([cx,cy,rx,ry])=>hypot((u-cx)/rx,(v-cy)/ry)<1+.15*sin(u*.39+v*.14)+r(10)/50)
      let thin=damage||(!full&&hypot((u-(corn?333:463))*.87,v-130)<43+r(8))
      if(damage){
        oval(u,v-4,5,6,pick([0x775035,0x68422e,0x805638,0x92633c]))
        line(u-2,v-4,u+2,v-5,0x523528)
        if(!r(3))continue
        line(u,v,u-3,v-7,0x412c25)
        line(u+1,v,u-2,v-6,0xc68945)
        line(u-2,v-6,u+3,v-3,0xd5a44c)
        continue
      }
      if(thin){
        oval(u,v,4,2,0x563829,.6)
        if(!r(4))continue
        let tip=v-7-r(10),lean=r(7)-3
        line(u,v,u+lean,tip,0x503324)
        line(u+1,v,u+lean+1,tip,0xb48342)
        for(let side of [-1,1]){
          let a=u+lean+side*(corn?7:4)
          line(u+lean,tip+4,a,tip+2,0xe1af53)
          line(a,tip+2,a+side*2,tip+8,0x854527)
        }
        line(u+lean,tip,u+lean+4,tip-2,0xd9ac6b)
        oval(u+lean+5,tip,1,2,0xb47439)
        continue
      }
      let h=corn?27+r(9):14+r(7)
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
  field(true,full)
  seed=882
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
  // A little canvas hood shelters the outdoor rack.
  for(let x of [107,158])board(x,248,4,49)
  for(let i=0;i<8;i++){
    let c=i%2?0xffdfa7:0xa84232
    for(let j=0;j<16;j++)box(106+i*7+round((i-4)*j/18),231+j,8,1,mix(c,wood,.016*j))
    oval(106+i*8,247,4,4,mix(c,wood,.35))
  }
  board(105,229,57,3)
  oval(136,297,32,6,ink,.36)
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
  if(process.argv.includes('--chapter')){
    // Preserve the campaign's separate tree layers and shop fronts.
    const path=root+'../chapters/01/art/chapter/meadow.png'
    const {out}=read(path)
    for(let y=0;y<143;y++)p.copy(out,(y*W+426)*4,(y*W+426)*4,(y*W+800)*4)
    write(path,W,H,[out])
    process.exit(0)
  }
  write(full?'return.png':'arrival.png',W,H,[p])
}
village(false);village(true)
for(let key of ['03','06','05','08','09','13','14','15','keeper','idle-e','idle-w','idle-n']){
  let {w,h,out}=read(root+(key==='keeper'||key.startsWith('idle-')?'':'town/')+key+'.png')
  write(key+'.png',w,h,[out])
}

// One room seen from the threshold. Workbench and oven share a back wall.
function loaf(x,y){
  oval(x,y+2,10,4,wood,.7)
  oval(x,y,9,5,0x8b4024)
  oval(x,y-1,8,4,0xe49743)
  for(let j=-4;j<=4;j+=4)line(x+j+1,y-4,x+j-1,y-1,0xffde88)
}
function roomBase(){
  seed=853
  p=Buffer.alloc(W*H*4)
  box(0,0,480,270,0x191623)
  box(58,8,364,240,0x36212a)
  for(let y=88;y<240;y+=10){
    for(let x=62-r(62);x<412;x+=73){
      board(x,y,73,10)
      box(x,y,73,10,0x411f25,.35+r(4)*.06)
      px(x+3,y+4,wood)
    }
  }
  box(0,0,58,270,0x191623);box(422,0,58,270,0x191623)
  box(64,14,350,77,0xb27951)
  for(let y=16;y<92;y+=10)box(64,y,350,2,0x885239)
  for(let x of [63,180,292,403])board(x,16,11,78)
  for(let y of [12,83])board(60,y,360,10)
  for(let x of [58,404])board(x,12,18,233)
  for(let x of [58,266])board(x,236,156,10)
  for(let x of [213,263])board(x,235,5,14)
  // Rain-streaked panes and gathered curtains.
  box(199,24,76,48,0x482732)
  for(let i=0;i<4;i++)for(let j=0;j<2;j++){
    let x=203+i*17,y=27+j*21
    box(x,y,15,19,j?0x668580:0x6b90a4)
    for(let n=0;n<3;n++)line(x+4+r(9),y+2,x+2+r(7),y+8,0xb3d2c7,.52)
  }
  for(let y=0;y<47;y++)for(let side of [-1,1]){
    let w=5+round(abs(y-33)*.37)
    for(let i=0;i<w;i++)px(237+side*(39-i),24+y,[0x782935,0xb44c3a,0xd56d49,0x963537][i%4])
  }
  board(194,70,86,6)
}
function bakery(){
  roomBase()
  interiorFinish(true)
  // Masonry oven and a recessed arched hearth.
  oval(128,102,48,10,0x271928,.59)
  for(let j=0;j<10;j++){
    let width=j<3?2:4
    for(let i=0;i<width;i++){
      let x=129-width*10+i*20,y=10+j*9
      box(x,y,20,9,0x41242b)
      box(x+1,y,18,8,pick([0x9d5040,0x904534,0xb26146]))
      box(x+2,y,16,1,0xd98658)
    }
  }
  oval(129,76,31,25,0x522731)
  for(let i=0;i<13;i++){
    let t=i*Math.PI/12
    oval(129+29*cos(t),78-26*sin(t),5,5,0xc58259)
  }
  oval(129,78,24,20,0x301a28)
  box(105,76,49,17,0x301a28)
  for(let i=0;i<39;i++){
    let x=110+i,h=r(14)+5
    line(x,91,x,91-h,0xe75124)
    line(x,91,x,94-h,0xffac32)
    line(x,91,x,92-h/2,0xffec8b)
  }
  box(86,93,86,9,0x573035);box(86,93,86,4,0xd59569)
  bakeryWalls()
  breadRack()
  for(let x of [344,377]){
    oval(x,123,17,6,0x281925,.64)
    oval(x,109,15,17,0xb48051);oval(x-2,108,12,15,0xd0a16b)
    oval(x,96,12,6,wood);oval(x,95,10,4,0xffedbf)
    box(x-7,104,12,12,0xc49061)
    line(x-1,114,x-1,106,wood)
    for(let i=0;i<3;i++)line(x-1,112-i*2,x-5,109-i*2,wood)
    for(let i=0;i<12;i++)line(x-10+r(21),95,x-9+r(19),94,0xf4daa2)
    for(let i=0;i<8;i++)px(x-10+i*3,100+round(1.9*sin(i*.5)),0x744337)
    for(let j=0;j<4;j++)line(x-11+j,105,x-12+j,115,0xffce8a,.32)
    for(let i=0;i<42;i++)px(x-16+r(32),123+r(6),0xf4dcb2,.49)
  }
  // Shop counter. Keep a clear opening at the right.
  oval(191,172,113,10,0x221522,.58)
  for(let x=89;x<299;x+=14)board(x,149,14,24)
  board(87,166,214,5)
  for(let i=0;i<3;i++)board(84,133+i*7,220,7)
  molding(86,166,218)
  for(let x of [88,158,219,291])post(x,153,21)
  for(let x of [96,238]){
    box(x,134,59,17,0xe2b688)
    for(let i=0;i<59;i+=5)box(x+i,134,2,17,0xa22c30,.43)
    for(let j=134;j<151;j+=5)box(x,j,59,2,0xa22c30,.43)
    for(let i=0;i<3;i++)loaf(x+10+i*19,142)
  }
  for(let y=12;y<245;y++)for(let x=58;x<422;x++){
    let d=hypot(x-130,(y-87)*.83)
    px(x,y,0x251627,.36*min(1,(abs(x-238)/186)**3+(abs(y-115)/174)**3))
    if(d<113)px(x,y,0xff9225,.36*(1-d/113)**2)
  }
  saveRoom('room')
}
function saveRoom(name){
  const rows=Array.from({length:270},(_,y)=>p.subarray(y*W*4,(y*W+480)*4))
  write(name+'.png',480,270,[Buffer.concat(rows)])
}

// Same village joinery as Nella's, with blue-green plaster and brass fittings.
function flask(x,y,c){
  oval(x,y+6,9,2,0x231829,.52)
  box(x-3,y-12,7,11,0x26313c)
  box(x-2,y-11,5,9,0x89ada7)
  oval(x,y,7,7,0x202433)
  oval(x,y,6,6,0x96baba)
  oval(x,y+1,5,4,c)
  box(x-4,y-2,9,1,mix(c,0xfff6c1,.52))
  box(x-4,y-12,9,3,0xd6debd)
  box(x-2,y-15,5,4,wood);box(x-2,y-15,5,1,sun)
  box(x-4,y-3,2,4,0xffffdf);px(x+3,y+3,0xffda93)
}
function herbs(x,y){
  line(x,y,x,y+11,wood)
  for(let j=-4;j<=4;j++){
    let v=y+16+r(10)
    line(x,y+7,x+j*2,v,0x354232)
    for(let k=0;k<4;k++)oval(x+j*2+r(3)-1,v-k*2,1,2,pick([0x4a713b,0x718733,0xb9b856]))
    if(j%2)oval(x+j*2,v,1,2,0xba85b4)
  }
  box(x-4,y+8,9,2,0xd7a25c)
}
function apothecary(){
  roomBase()
  box(76,22,328,61,0x215550,.62)
  for(let x of [180,292])board(x,16,10,72)
  for(let y of [15,80])board(75,y,330,6)
  for(let i=0;i<450;i++){
    let x=76+r(328),y=24+r(55)
    if(x<180||x>295)box(x,y,r(6)+1,1,pick([ink,0xd7bb85]),.18)
  }
  box(77,93,327,143,0x1d2739,.37)
  interiorFinish(false)
  box(157,157,120,72,ink,.57)
  for(let j=0;j<69;j++)for(let i=0;i<116;i++){
    let d=min(j,68-j,i,115-i),a=abs((i+2)%20-10),b=abs((j+6)%20-10)
    let c=[0x41242d,0xd09255,0x7d3835,0x643031,0x7d3835,0xd09255][d]
    if(!c)c=a+b==9?0x9f5444:a+b<3?0xbb6b43:0x743a39
    px(157+i,157+j,mix(c,ink,r(25)/100))
  }
  for(let i=0;i<115;i+=2)box(157+i,226,1,2+r(4),0xc79461)
  for(let x of [89,108,127])herbs(x,18)
  // Mortar, pestle, a bench and bundles of dried leaves.
  board(82,76,95,22);board(80,70,99,10)
  for(let x of [87,111])board(x,81,22,15)
  for(let x of [97,121])oval(x,87,2,2,0xffce69)
  oval(117,71,13,4,0x332437);oval(117,66,11,8,0x908a82)
  oval(117,62,12,4,0x49424a)
  for(let j=0;j<4;j++)line(119+j,64,128+j,49,0xc7ac87)
  for(let i=0;i<13;i++)oval(85+r(16),70+r(5),3,1,pick([0x415436,0x819743]))
  // Rows of labelled ingredient jars, kept distinct from the red refill.
  box(304,22,98,65,0x261f2b)
  for(let y of [50,81]){
    for(let x=327;x<399;x+=20){
      let h=13+r(9)
      box(x-6,y-h,13,h,0x514448)
      box(x-5,y-h+2,11,h-3,pick([0x91623a,0x528175,0x82647c,0x787443]))
      box(x-6,y-h,13,3,0xc08e4f)
      box(x-3,y-10,7,5,0xe5cb98);box(x-2,y-8,5,1,wood)
      box(x-4,y-h+4,1,4,0xd7d7ad)
    }
    molding(314,y,89)
    post(396,y-27,28)
  }
  // Low iron pot with a copper rim.
  oval(351,132,36,8,0x1a1723,.65)
  oval(351,115,27,21,0x1e1e2c);oval(351,115,23,18,0x39404a)
  oval(346,113,17,16,0x50585a);oval(355,114,19,17,0x30323e)
  oval(351,106,29,12,0xcd8046);oval(351,105,27,10,0x292337)
  oval(351,106,24,8,0x419879);oval(347,105,18,5,0x79c286)
  for(let i=0;i<3;i++)line(362+i,107,376+i,85,0x693f2d)
  potionCabinet()
  // Copper bands, glow from the coals and rivets on the cauldron.
  for(let i=-22;i<=22;i++){
    let j=round(8*Math.sqrt(1-(i/23)**2))
    px(351+i,118+j,0xbb7040)
    px(351+i,119+j,0x482834)
    if(i%6==0)px(351+i,120+j,0xffb66c)
    box(351+i,135-r(3),1,2,pick([0x802d1f,0xf1782a,0xf4bc5c]))
  }
  for(let x of [324,378]){
    oval(x,111,5,6,0x292233);oval(x,111,3,4,0x996342)
    oval(x,111,2,3,0x242532)
  }
  // Panelled oak counter. Nothing obstructs the central handoff mat.
  box(102,144,218,18,ink,.45)
  box(107,148,206,9,0x1f1520,.64)
  for(let x=110;x<308;x+=18)board(x,130,18,25)
  for(let x of [115,163,211,259]){
    box(x,134,44,16,0x4b2830)
    box(x+2,136,40,13,0xb17343)
    box(x+3,136,38,12,0x7c482e)
    for(let i=0;i<22;i++)box(x+3+r(34),137+r(10),3,1,pick([wood,sun]),.38)
    for(let k of [5,37])px(x+k,138,0xffce71)
  }
  board(107,150,204,5)
  for(let i=0;i<3;i++)board(104,115+i*7,210,7)
  box(105,136,208,3,0x311f28,.72)
  for(let x of [109,301]){
    box(x,115,6,23,0x705035);box(x+1,115,4,20,0xbd864a)
    for(let y of [117,132])box(x+2,y,2,2,0xffdf81)
  }
  box(184,115,61,26,0x191c25,.63)
  for(let i=0;i<60;i++)for(let j=0;j<24;j++){
    let d=min(i,j,59-i,23-j)
    let c=d==2||d==0?0xe1a659:0x206259
    px(184+i,115+j,mix(c,ink,r(20)/100+(j>20?.32:0)))
  }
  for(let x of [190,237])for(let y of [121,132])oval(x,y,1,1,0xe9c56a)
  // Field notes and pressed sprigs at one end of the counter.
  for(let x of [128,147]){
    box(x-2,114,22,21,0x4d2730);box(x,114,18,18,0xbf915c)
    box(x,112,18,18,0xffd692)
    for(let y=115;y<129;y+=3)box(x+2,y,6+r(8),1,0xa47646)
  }
  line(150,127,159,114,0x486237)
  for(let i=0;i<4;i++)oval(150+2*i,124-3*i,2,1,0x718136)
  // Specimen drawers, basket of clippings and amber lamp by the entrance.
  for(let x of [81,351]){
    oval(x+22,219,29,6,ink,.55)
    board(x,179,46,39)
    for(let y of [186,196,206])for(let u of [x+2,x+23]){
      box(u,y,20,10,0x3f2627);board(u+1,y+1,18,8)
      box(u+6,y+3,8,4,0x644132);box(u+7,y+3,6,2,0xe4b85e)
    }
    for(let i=0;i<3;i++)board(x-1,169+i*6,48,6)
  }
  for(let j=0;j<6;j++){
    let x=358+r(26)
    line(x,177,x-2,151+r(12),0x687434)
    oval(x,166,4,2,0x789642);oval(x-4,159,2,3,0xb289b7)
  }
  for(let j=0;j<6;j++)box(353+j%2,171+j*2,39,2,j%2?0x986136:0xcb9357)
  for(let x=357;x<391;x+=6)box(x,171,2,12,wood,.62)
  for(let x of [93,283]){
    let y=x==93?176:124
    oval(x,y,9,3,0x342127);oval(x,y-1,7,2,0xba8647)
    box(x-3,y-15,7,14,0xe6b675);box(x-3,y-15,3,13,0xffea9f)
    oval(x,y-15,4,2,0xffdd90);box(x,y-19,1,4,wood)
    oval(x,y-21,2,4,0xffa13e);oval(x,y-20,1,2,0xfffde1)
    for(let j=-38;j<=38;j++)for(let i=-38;i<=38;i++){
      let d=hypot(i,j)
      if(d<38)px(x+i,y-21+j,0xffad35,.46*(1-d/38)**2)
    }
  }
  for(let y=12;y<245;y++)for(let x=58;x<422;x++){
    px(x,y,0x141425,.45*min(1,(abs(x-238)/186)**3+(abs(y-115)/174)**3))
    let d=hypot(x-350,y-105)
    if(d<54)px(x,y,0x72efac,.23*(1-d/54))
  }
  saveRoom('mari')
}

// Walnut rails, highlighted lips, shadow lines and pegged uprights.
function molding(x,y,w){
  const bands=[0x321e27,0xd39253,0x9e6038,0x804329,0x55302a,0x361f26,0x78422f,0x321e27]
  for(let j=0;j<bands.length;j++)box(x,y+j,w,1,bands[j])
  for(let i=0;i<w/5;i++)box(x+r(w-5),y+1+r(4),2+r(4),1,pick([0xfcd084,0x381b22]),.35)
}
function post(x,y,h){
  for(let i=0;i<9;i++)box(x+i,y,1,h,[0x311d28,0x684032,0xd18b4f,0x9c5835,0x74412d,0x68362b,0x90492e,0x47232a,0x251924][i])
  for(let j of [y,y+h-6]){
    box(x-1,j,11,6,0x4b302a);box(x-1,j,11,1,0xca8249)
    box(x+3,j+2,3,2,0xa87243);px(x+3,j+2,0xffdc90)
  }
}
function interiorFinish(baker){
  // Scuffed plank ends, occasional knots, light catching the grain.
  for(let j=0;j<15;j++){
    let y=88+j*10
    for(let x=76;x<404;x++){
      let k=(x+j*31)%63
      let shade=sin((x+j*31-k)/67+j*7)*.11
      box(x,y,1,10,shade>0?0xfaba66:0x151126,abs(shade))
      if(k==0)box(x,y,1,10,0x2a1723,.7)
      if(k==3||k==60)for(let v of [2,7]){
        px(x,y+v,0x281b23,.75);px(x,y+v+1,0xe4af70,.45)
      }
    }
    for(let i=0;i<39;i++){
      let x=78+r(304),v=y+1+r(8)
      line(x,v,x+3+r(17),v+r(2),pick([0xffbc70,0x321726]),.2)
    }
    for(let i=0;i<2;i++){
      let x=90+r(294)
      if((x+j)%3)continue
      oval(x,y+5,8,2,0xeea15c,.21);oval(x,y+5,5,1,0x2e1520,.62)
      box(x-2,y+5,4,1,0x975038)
    }
  }
  // Uneven inset wainscot with raised beams and tarnished fittings.
  for(let x=76;x<400;x+=18){
    if(baker&&x>=190&&x<291)continue
    box(x,22,2,62,0x2b1b29,.48);box(x+2,22,1,62,0xf8b868,.34)
    for(let i=0;i<10;i++)box(x+3+r(13),24+r(39),1,3+r(16),pick([ink,0xffcd8e]),.14)
  }
  molding(71,83,338)
  for(let y=92;y<104;y++)box(75,y,329,1,0x191125,.54*(104-y)/12)
  for(let x of [58,404]){
    for(let j=0;j<15;j++){
      let y=12+j*15
      box(x,y,18,15,0x251e29)
      box(x+1,y+1,15,13,pick([0x59505a,0x70615e,0x514351]))
      box(x+2,y+1,13,2,0x958175)
      for(let i=0;i<9;i++)box(x+2+r(11),y+3+r(10),2,1,pick([ink,0xb89877]),.35)
    }
    post(x+5,13,230)
    for(let i=0;i<25;i++)box(x==58?76+i:403-i,94,1,142,0x100e1b,.54*(1-i/25))
    for(let y of [13,82,152,229])molding(x-1,y,20)
  }
  molding(57,235,158);molding(265,235,158)
  for(let x of [58,199,266,405])post(x,229,18)
  for(let i=0;i<3;i++)board(215,234+i*5,50,5)
  if(!baker)return
  // Pools of daylight from the south doorway.
  for(let y=175;y<235;y++){
    let x=215+(235-y)*.52
    box(x,y,49,1,0xffcf80,(y-175)*.004)
    box(x+17,y,2,1,ink,.11)
  }
}
function potionCabinet(){
  box(133,12,187,82,0x211725,.78)
  // Engraved category plates remain visible even if a shelf is empty.
  const emblems=[
    ['          ##','         ###','        ### ','       ###  ','      ###   ',' #   ###    ','  # ###     ','   ###      ','   ###      ','  #   #     ',' #     #    ','##          '],
    ['  ###  ###  ',' ########## ','############','############','############',' ########## ','  ########  ','   ######   ','    ####    ','     ##     '],
    ['    ####    ','############','##        ##','##   ##   ##','##   ##   ##','##   ##   ##',' ##  ##  ## ',' ##  ##  ## ','  ## ## ##  ','   ######   ','     ##     ']
  ]
  for(let [i,x] of [166,224,282].entries()){
    box(x-29,17,58,65,0x2f2026)
    for(let k=-25;k<25;k+=10){
      box(x+k,40,9,33,pick([0x49302c,0x54342b,0x462b29]))
      box(x+k,42,1,30,0xb17849,.34)
      for(let a=0;a<5;a++)box(x+k+r(8),45+r(17),1,4+r(6),0x221825,.31)
    }
    for(let j=0;j<12;j++)box(x-25,40+j,50,1,0x130d1c,.72-j*.06)
    box(x-25,70,50,7,0x845032)
    box(x-25,75,50,1,0xcf8950)
    for(let y of [22,40])box(x-24,y,48,1,0xd69851)
    box(x-23,23,46,17,0x214341)
    for(let side of [-1,1]){
      line(x+side*10,31,x+side*19,31,0x996c42)
      oval(x+side*18,31,1,1,0xf6cc78)
    }
    emblems[i].forEach((row,y)=>[...row].forEach((v,k)=>{
      if(v=='#')px(x+k-6,26+y,i==1?0xfe7361:0xf2ca81)
    }))
  }
  for(let x of [133,191,249,307])post(x,17,66)
  for(let x of [208,224,240])flask(x,66,0xd9213e)
  molding(131,13,187);molding(131,76,187)
}

function breadRack(){
  box(292,15,112,79,0x241928,.78)
  for(let j=0;j<3;j++){
    let y=44+j*20
    box(296,y-19,104,19,0x512d27)
    for(let x=299;x<395;x+=8)box(x,y-19,2,18,0x2f1e22)
    box(295,y-17,104,4,0x291422,.6)
    for(let x of [317,348,379]){
      oval(x,y-2,14,3,0x321c20)
      if(j==0){
        // Rustic flour-dusted round loaves.
        oval(x,y-6,11,7,0x8c4327);oval(x-1,y-7,10,6,0xce752f)
        oval(x-2,y-9,8,4,0xe09a4e)
        for(let i=0;i<13;i++)px(x-8+r(15),y-10+r(6),0xffdda2,.67)
        for(let d of [-1,1])line(x-4,y-9-3*d,x+4,y-9+3*d,0x934524)
      }else if(j==1){
        for(let i=-1;i<2;i++){
          oval(x+i*8,y-7,5,5,0x8e3f1d)
          oval(x+i*8,y-8,4,4,0xe18c34)
          box(x+i*8-2,y-11,4,2,0xffc564)
        }
        for(let k=0;k<3;k++){
          box(x-14,y-6+k*2,28,2,0x7d4128)
          for(let a=0;a<5;a++)box(x-13+a*5+k%2,y-6+k*2,3,1,0xe4a14f)
        }
      }else{
        for(let d of [-3,2]){
          for(let k=0;k<5;k++)line(x-11,y-5+d+k,x+10,y-11+d+k,[0xffc77a,0xd78342,0xcc6b30,0xa95424,0x693320][k])
          for(let k=0;k<4;k++)line(x-9+k*5,y-5+d-k,x-7+k*5,y-3+d-k,0xffdc92)
        }
      }
    }
    box(297,y,103,4,0x562b28);box(297,y,103,1,0xe3a557)
    for(let x of [302,335,366,392])box(x,y+1,2,2,0xd79543)
  }
  for(let x of [293,394])post(x,18,75)
  molding(291,12,113);molding(291,85,113)
}
function bakeryWalls(){
  // Deep window recess, curtain ties and a row of cooling pies.
  for(let x of [180,282])post(x,17,76)
  molding(178,13,115);molding(187,70,96)
  for(let x of [202,270]){
    box(x-6,54,13,3,0xe69e4e)
    line(x,56,x-4,63,0xffc355)
    for(let k=0;k<4;k++)box(x-3+k*2,62,1,4,0xf1b954)
  }
  for(let i=0;i<3;i++){
    let x=215+i*21
    for(let j=0;j<3;j++){
      box(x+j*2,63+j*2,20-j*4,2,0x733228)
      box(x+1+j*2,63+j*2,17-j*4,1,0xb45b32)
    }
    oval(x+9,62,10,3,0xf2b166);oval(x+9,62,8,2,0x972b37)
    for(let k=0;k<4;k++)line(x+2+k*4,61,x+5+k*4,64,0xffcd73)
  }
  // Chipped firebrick, ash, glowing logs and iron door straps.
  for(let i=0;i<260;i++){
    let x=90+r(78),y=39+r(54)
    if(hypot(x-129,y-78)>35)box(x,y,1+r(3),1,pick([0x361521,0xfeb969]),.45)
  }
  for(let i=0;i<13;i++){
    let t=i*Math.PI/12,x=129+29*cos(t),y=78-26*sin(t)
    for(let j=0;j<5;j++)line(x-4,y+j,x+3,y+j,pick([0x975139,0xab5b36,0xce7551]))
    box(x-3,y-3,5,1,0xf8b96e)
  }
  for(let x of [111,123,135]){
    box(x,86,13,7,0x4b1b24);oval(x,89,3,3,0x8c3823)
    box(x+1,87,11,1,0xf45a1d)
    for(let i=0;i<10;i++)px(x+r(12),88+r(5),pick([0xf58e24,0xbe3621]))
  }
  for(let x of [93,156])for(let y of [70,85]){
    box(x,y,10,5,0x3a2b2e);box(x,y,10,1,0x847060)
    for(let j of [2,7])px(x+j,y+2,0xe7b577)
  }
  for(let y of [102,111,120])for(let x=80;x<179;x+=20){
    box(x,y,20,9,0x322731)
    box(x+1,y,18,8,pick([0x695553,0x82685a,0x715d59]))
    box(x+2,y,15,1,0xbb9070)
    for(let i=0;i<8;i++)box(x+2+r(13),y+1+r(6),3,1,pick([ink,0xeda464]),.39)
  }
  // Baker's peel leaning against the jamb.
  for(let i=0;i<5;i++)line(284+i,62,273+i,114,[0x45252a,0xe29c52,0xb2733e,0x9e603d,0x4e3025][i])
  oval(275,110,10,13,0x572f25);oval(274,109,9,12,0xb97b44)
  for(let i=0;i<5;i++)line(271+i*2,102,269+i*2,116,0xd99f60,.67)
  // Split logs in a low iron cradle.
  oval(113,218,33,8,ink,.67)
  for(let j=0;j<3;j++)for(let i=0;i<5-j;i++){
    let x=90+i*10+j*5,y=213-j*8
    for(let k=-4;k<=4;k++)line(x,y+k,x+6,y-10+k,pick([0x512b27,0x78412b,0xa96334]))
    oval(x,y,5,5,0x492925);oval(x,y,4,4,0xcb8c4d);oval(x,y,2,2,0x9b542f)
    px(x,y,0xfbb96d)
  }
  for(let x of [82,137])box(x,196,4,25,0x352633)
  box(82,216,59,4,0x412b29);box(82,216,59,1,0xab7745)
  // Flour-dusted kneading table, pin and dough.
  oval(363,211,38,8,ink,.45)
  for(let x of [335,383])post(x,183,30)
  for(let j=0;j<4;j++)board(327,166+j*8,72,8)
  molding(326,196,74)
  for(let i=0;i<280;i++){
    let x=r(58)-29,y=r(24)-12
    if(hypot(x/28,y/12)<1)px(362+x,182+y,0xffe2b3,.6)
  }
  oval(375,182,12,8,0xb68053);oval(374,180,12,8,0xe5c196)
  oval(373,177,9,4,0xffdbaf)
  for(let i=0;i<9;i++)line(335,170+i,356,181+i,[0x693621,0xbd7e42,0xe8ac63,0xffca7d,0xd29a5d,0xc37a3a,0xb57344,0x875136,0x643322][i])
  for(let j=0;j<3;j++){
    line(329,170+j,335,173+j,0x69361f)
    line(356,184+j,362,187+j,0x69361f)
  }
}
bakery()
apothecary()

const drawCollection = require('./oswin.cjs')
for(let returned of [false,true]){
  roomBase()
  interiorFinish(false)
  drawCollection({px,box,line,oval,board,post,molding,r,pick,mix},returned)
  saveRoom(returned?'oswin-return':'oswin')
}
