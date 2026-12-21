// Native Lantern grid. Each transparent plate uses the same world origin.
const {read,write}=require('../../traveller/idle/png.cjs')
const W=480,H=270,art='../../../../Lantern/game/art/'
let seed=47, pixels
const rand=n=>Math.floor(((seed=Math.imul(seed,1664525)+1013904223>>>0)/4294967296)*n)
const {sin,cos,abs,round,sqrt,hypot,min,max}=Math
function plate(name,draw){
  pixels=Buffer.alloc(W*H*4)
  draw()
  write(name+'.png',W,H,[pixels])
}
function mix(a,b,t){
  t=max(0,min(1,t))
  let c=0
  for(let k of [16,8,0]) c=c*256+round(((a>>k)&255)*(1-t)+((b>>k)&255)*t)
  return c
}
function dot(x,y,c,a=255){
  x=round(x);y=round(y)
  if(x<0||y<0||x>=W||y>=H)return
  let i=(x+y*W)*4
  if(a<255&&pixels[i+3]){
    const opacity=a+pixels[i+3]*(1-a/255)
    c=mix(pixels.readUIntBE(i,3),c,a/opacity)
    a=round(opacity)
  }
  pixels.writeUIntBE(c,i,3); pixels[i+3]=a
}
function bar(x,y,w,c,a){for(let i=0;i<w;i++)dot(x+i,y,c,a)}
function line(x,y,u,v,c,a){
  let n=max(1,abs(u-x),abs(v-y))
  for(let i=0;i<=n;i++)dot(x+(u-x)*i/n,y+(v-y)*i/n,c,a)
}
function oval(x,y,w,h,c,a){
  for(let j=-h;j<=h;j++){
    let d=round(w*sqrt(1-j*j/(h+.3)**2))
    bar(x-d,y+j,2*d+1,c,a)
  }
}
const ink=0x1f1521, brass=0xe7a850, ivory=0xffeaac
function rect(x,y,w,h,c,a){for(let i=0;i<h;i++)bar(x,y+i,w,c,a)}
function glow(x,y,r,c,p){
  for(let j=-r;j<=r;j++)for(let i=-r;i<=r;i++){
    let d=hypot(i,j)/r
    if(d<1)dot(x+i,y+j,c,round(p*(1-d)**2))
  }
}
function board(x,y,w,h,c=0x743d2a){
  rect(x,y,w,h,ink)
  rect(x+1,y+1,w-2,h-2,c)
  bar(x+2,y+1,w-4,mix(c,0xffbd71,.43))
  bar(x+1,y+h-2,w-2,mix(c,ink,.5))
  for(let i=0;i<w*h/22;i++){
    let u=x+2+rand(w-4)
    bar(u,y+2+rand(h-4),min(x+w-1-u,rand(10)+1),rand(3)?ink:0xffb75c,45)
  }
  if(w>22)for(let i of [x+3,x+w-5])dot(i,y+3,0x36212a)
}
function post(x,y,h){
  rect(x,y,14,h,ink)
  for(let i=1;i<13;i++)rect(x+i,y,1,h,[0x6b392a,0x512a24,0x834630][rand(3)])
  for(let j of [y+5,y+h-14]){
    board(x-2,j,18,9,0x43323a)
    dot(x+2,j+3,brass);dot(x+11,j+3,brass)
  }
}
function mug(x,y){
  oval(x,y,6,2,ink)
  rect(x+3,y-7,4,6,brass);rect(x+3,y-6,3,4,ink)
  rect(x-4,y-9,9,10,ink);rect(x-3,y-8,7,8,0xb16528)
  rect(x-2,y-7,2,7,0xfbb637);bar(x-3,y-2,7,0x64302a)
  oval(x,y-8,4,1,ivory);bar(x-2,y-10,4,0xfff7da);dot(x+2,y-6,ivory)
}
function bottle(x,y){
  let c=[0x446a54,0x784054,0x406270,0x834521][rand(4)],h=9+rand(7)
  rect(x-3,y-h+5,7,h-4,ink);rect(x-2,y-h+4,5,h-5,c)
  rect(x-1,y-h,3,6,c);bar(x-2,y-h,5,brass)
  rect(x-1,y-h+5,1,3,ivory,140);bar(x-2,y-3,5,0xc4965d)
}
function candle(x,y){
  oval(x,y,5,1,ink);bar(x-4,y-1,9,brass)
  rect(x-1,y-7,3,6,ivory);rect(x,y-11,1,4,0xffac30)
  oval(x,y-10,1,2,0xffdb6c);dot(x,y-10,0xffffff)
  glow(x,y-10,24,0xff9017,110)
}
// The same service glyph already appears on the exterior in shops.png.
function tankard(x,y){
  const shop=read(art+'shops.png')
  for(let j=0;j<12;j++)for(let i=0;i<16;i++){
    const at=((130+j)*shop.w+314+i)*4
    if(shop.out[at]>130)dot(x+i,y+j,shop.out.readUIntBE(at,3))
  }
}
function windowPane(x){
  oval(x,42,39,39,ink);rect(x-39,40,79,39,ink)
  for(let j=0;j<62;j++){
    let r=j<33?round(sqrt(33**2-(j-33)**2)):33
    bar(x-r,11+j,r*2+1,mix(0x273559,0x91d9e5,j/65))
  }
  for(let i=0;i<48;i++){
    let u=x+rand(52)-26,v=27+rand(43)
    line(u,v,u-1,v+rand(5),0xc6e6f8,110)
  }
  for(let k of [-16,0,16])rect(x+k-1,13+abs(k)/4,3,57-abs(k)/4,0x252339)
  for(let j of [36,58])bar(x-33,j,67,ink),bar(x-33,j+1,67,ink)
  board(x-40,73,81,8)
  for(let d of [-1,1])for(let j=0;j<71;j++){
    let w=round(6+17*max(0,1-j/48)+max(0,j-50)*.35)
    for(let k=0;k<w;k++)dot(x+d*(38-k),j+5,j===53?brass:[0x431e31,0x732339,0x8f3142,0x541b2c][(k*4/w*3|0)%4])
  }
}
function table(x,y,w){
  oval(x,y+6,w/2+5,12,ink,147)
  for(let u of [x-w/2+5,x+w/2-12])rect(u,y,8,15,ink),rect(u+1,y,4,12,0x763f2a)
  board(x-w/2,y-9,w,15)
  for(let j=0;j<4;j++)board(x-w/2-2,y-32+j*7,w+4,7,0x935133+j*0x060403)
}
function rug(x,y,w,h){
  rect(x,y,w,h,0x41212c);rect(x+2,y+2,w-4,h-4,0x802839)
  for(let j=0;j<h;j+=3)bar(x-2,y+j,w+4,0xb67942,36)
  for(let u of [x+5,x+w-10])for(let j=0;j<h;j+=8){
    line(u,y+j,u+4,y+j+4,brass);line(u+4,y+j+4,u,y+j+8,brass)
  }
  for(let j=0;j<h;j+=24)for(let i=18;i<w-8;i+=24){
    for(let d of [-1,1])for(let b of [-1,1])line(x+i,y+j+10+6*d,x+i+7*b,y+j+10,0xaa5440)
  }
}
plate('hall',()=>{
  rect(0,0,W,H,ink)
  for(let y=79;y<H;y+=10)for(let x=-rand(50);x<W;x+=64)
    board(x,y,64,10,mix(0x5a3229,0x9f5b38,rand(10)/12))
  rug(199,113,82,160);rug(11,139,163,84);rug(329,149,146,83)
  for(let y=0;y<=78;y+=10)for(let x=-rand(40);x<W;x+=47)board(x,y,47,10,0x532c29)
  for(let x of [2,119,300,351,465])post(x,0,98)
  for(let x of [145,220])for(let y of [27,51,75]){
    rect(x,y-20,71,21,0x2e1c22)
    for(let u=x+6;u<x+68;u+=9)if(rand(6))bottle(u,y-1)
    board(x-1,y,74,7,0x895137)
  }
  windowPane(408)
  for(let j=0;j<9;j++)for(let i=0;i<5;i++){
    let x=20+i*19,y=j*10
    board(x,y,19,10,mix(0x4d393c,0xa27757,rand(7)/9))
  }
  oval(66,67,34,31,ink);rect(32,64,69,25,ink)
  board(15,23,104,10);board(20,86,94,9,0x856456)
  for(let x of [28,39,94])candle(x,21)
  for(let i=0;i<10;i++)oval(42+rand(50),78+rand(7),8,3,0x9a4021)
  glow(66,68,109,0xff7d12,175)
  for(let x of [328,346])for(let y of [77,96]){
    oval(x,y-8,10,13,ink);oval(x,y-9,9,11,0x88542e)
    for(let j of [-15,-5])rect(x-9,y+j,19,3,0x413039)
    bar(x-6,y-19,12,brass)
  }
  board(143,25,24,20,0x39252a)
  for(let x of [19,112,303,461]){
    rect(x-3,29,8,20,ink);rect(x-2,31,6,14,0xffb33e)
    rect(x,32,2,12,ivory);glow(x,39,62,0xff8422,148)
  }
  for(let x of [33,164,325,447]){
    board(x-14,226,28,34);oval(x,226,14,5,ink);oval(x,225,12,4,0xad6940)
    for(let j of [232,250])rect(x-14,j,28,4,0x3e3437)
  }
  for(let y=0;y<H;y++)for(let x=0;x<W;x++){
    let f=max(abs(x-240)/243,abs(y-125)/151)
    dot(x,y,0x150f24,round(125*f**5))
    if(x>350&&y<137)dot(x,y,0x12162e,round(116*(1-y/150)))
  }
  tankard(147,29)
})
plate('counter',()=>{
  rect(141,85,168,37,ink,120)
  for(let i=0;i<7;i++)board(141+i*24,90,24,26,0x713827)
  for(let j=0;j<3;j++)board(136,72+j*7,178,7,0xa35c32)
  board(136,93,178,7);bar(139,94,172,brass)
  for(let x of [152,186,277,296]){
    oval(x,124,10,4,ink);rect(x-4,111,8,13,0x502823)
    oval(x,111,11,7,ink);oval(x,109,10,6,0xae6437);oval(x,108,8,4,0x892e31)
  }
  for(let x of [147,158,291])bottle(x,86)
  for(let x of [182,264])mug(x,87)
  candle(204,88);candle(305,85)
})
plate('tables',()=>{
  table(410,111,66)
  candle(384,89);mug(427,98)
})
pixels=Buffer.alloc(W*H*4)
tankard(0,0)
write('sign.png',16,12,[Buffer.concat(Array.from({length:12},(_,y)=>pixels.subarray(y*W*4,(y*W+16)*4)))])
// Re-costume an existing adult idle strip without changing any alpha or coordinates.
function stranger(){
  const {w,out}=read(art+'town/02.png')
  const sheet=Buffer.alloc(576*54*4)
  for(let f=0;f<12;f++){
    for(let y=0;y<54;y++)for(let x=0;x<48;x++){
      const i=4*(y*w+f*48+x),a=out[i+3]
      if(!a)continue
      const value=(out[i]+out[i+1]*2+out[i+2])/1020
      let c=mix(0x080718,0x433149,value)
      // The rim follows the face down into the cowl rather than across the brow.
      if(y<16){
        const hood=[
          '   bbb  ',
          ' aabbbb ',
          'aabccbbb',
          'abc..ccb',
          'ac....cb',
          'ac.....b',
          'ac.....b',
          ' c....cb',
          '  c..cb ',
          '   ccb  '
        ]
        let tone=hood[y-6]?.[x-20]||' '
        c=({a:0xe1aa70,b:0x554963,c:0x231c32,'.':0x060713})[tone]||0x262541
      }else if(y===16+round(abs(x-24)*.52))c=x<24?0xc28c58:0x655576
      else if(x===24&&y===18)c=brass
      else if(y>18 && y<32 && x===23)c=0xbe8047
      else if(y>18 && y<32 && x===24)c=0x251526
      sheet.writeUIntBE(c,i,3);sheet[i+3]=a
    }
  }
  write('hood.png',576,54,[sheet])
  // One cowl and continuous folds across rest, westward drift and both turns.
  const mantle=Buffer.alloc(1152*54*4*5)
  for(let row=0;row<5;row++)for(let f=0;f<24;f++){
    const phase=f*Math.PI/12, wind=row===0?.22:1
    const west=[0,1,0,f/23,1-f/23][row]
    function stitch(x,y,c,a=255){
      x=round(x);y=round(y)
      if(x<0||x>=48||y<0||y>=54)return
      const i=4*((54*row+y)*1152+48*f+x)
      mantle.writeUIntBE(c,i,3);mantle[i+3]=a
    }
    for(let y=14;y<=46;y++){
      const h=(y-14)/32, swell=wind*h*h
      const drift=west*(11*swell-2)+swell*3.1*sin(phase-6*h)
      const radius=5+5*min(1,h*4)+6*h*h-west*2+1.4*swell*cos(phase-7*h)
      for(let x=0;x<48;x++){
        const u=(x-24-drift)/radius
        const hem=42+2.1*sin(9*u+phase-1)+1.5*cos(14*u-phase)-4*west*u
        if(abs(u)>1 || y>hem)continue
        const fold=cos(11*u+.65*sin(phase-h*5+u*2)*wind+2*h)
        let c=mix(0x100e20,0x50435e,.34+.23*fold-.15*u+.08*cos(27*u))
        if(abs(u)>.92)c=u<0?0x151124:0x67577a
        if(y>=hem-1)c=0x151329
        else if(y>=hem-2 && fold>.1)c=0x888aaf
        if(y===17+round(abs(u)*4))c=u<0?0xd09a60:0x8a6680
        if(y>18 && abs(x-23+west*7-drift)<.7)c=y<21?0xeaba70:0x977150
        stitch(x,y,c)
      }
    }
    // The opening is always unlit, even as the cowl turns.
    for(let y=6;y<=16;y++){
      const width=[2,4,5,5,6,6,6,6,5,4,2][y-6]
      for(let x=-width;x<=width;x++){
        const edge=x===-width
        let c=x<0?0x44394f:0x29223c
        if(edge)c=y<12?0xe1aa70:0x7d5671
        if(x===width)c=0x796887
        if(x===-width+1)c=0x524362
        if(y>=9 && abs(x+west*3)<min(y-7,4,17-y))c=0x060713
        stitch(24+x-west*2,y,c)
      }
    }
    stitch(23-west*8,18,0xffdc95)
  }
  write('mantle.png',1152,270,[mantle])
}
stranger()
plate('beer',()=>mug(5,11))
plate('fire',()=>{
  for(let f=0;f<12;f++){
    for(let j=0;j<3;j++)for(let x=0;x<42;x++){
      let h=round((1-x**2/1800)*(9-j*2)+abs(sin(x*.22+f*Math.PI/6))*10+8*cos(x*.51-f*Math.PI/3)-j*5)
      if(h>0)rect(f*40+(x%40),31-h,1,h,[0xdc4215,0xff9220,0xffee80][j])
    }
  }
})
// Two more bays outside the entrance camera. World x runs from -216 to 671.
plate('snug',()=>{
  for(let y=0;y<H;y+=10)for(let x=-rand(53);x<W;x+=64)
    board(x,y,64,10,mix(0x50302b,0x905036,rand(10)/12))
  rug(26,40,145,157)
  for(let j=0;j<4;j++){
    board(6,12+45*j,22,46)
    for(let k=0;k<5;k++)board(13,12+j*45+k*9,20,9,0x823043)
  }
  for(let j=0;j<3;j++)board(12,205+j*9,179,9,0x85402d)
  table(95,103,80);table(95,175,80)
  for(let y of [87,159]){candle(80,y);bottle(108,y);mug(95,y)}
  for(let x of [19,177])post(x,202,51)
  for(let x of [25,178])glow(x,205,77,0xff9c24,99)
})
plate('floor',()=>{
  for(let y=0;y<H;y+=10)for(let x=-rand(54);x<W;x+=64)
    board(x,y,64,10,mix(0x502a25,0x985032,rand(10)/13))
  for(let x=0;x<W;x++)for(let y=0;y<145;y++)dot(x,y,0x191224,round(170*(y/145)**3))
  for(let x=0;x<W;x+=62)board(x,111,62,14,0x56302b)
})
plate('back',()=>{
  for(let y=0;y<80;y+=10)for(let x=351;x<468;x+=39)board(x,y,39,10,0x593128)
  for(let x of [350,462])post(x,0,99)
  for(let x of [372,407,442]){
    oval(x,41,17,22,ink);oval(x,40,15,20,0x87492e)
    for(let i=-12;i<=12;i+=5)line(x+i,30,x+i,52,0x633127)
    for(let j of [27,50])rect(x-13,j,27,4,0x42333b)
    oval(x,46,3,3,brass);rect(x-1,46,3,7,0xd5833a)
  }
  board(357,65,112,9);glow(376,44,64,0xff9431,70)
})
const patterns={
 '?':'0e110102040004',
 A:'0e11111f111111',B:'1e11111e11111e',C:'0f10101010100f',D:'1e11111111111e',E:'1f10101e10101f',F:'1f10101e101010',G:'0f10101311110f',H:'1111111f111111',I:'0e04040404040e',J:'0702020212120c',K:'11121418141211',L:'1010101010101f',M:'111b1515111111',N:'11191513111111',O:'0e11111111110e',P:'1e11111e101010',Q:'0e11111115120d',R:'1e11111e141211',S:'0f10100e01011e',T:'1f040404040404',U:'1111111111110e',V:'11111111110a04',W:'1111111515150a',X:'11110a040a1111',Y:'11110a04040404',Z:'1f01020408101f','.':'00000000000606',',':'00000000000604','/':'01010204081010'
}
plate('letters',()=>{
  for(let [c,data] of Object.entries(patterns))
    for(let y=0;y<7;y++)for(let x=0;x<5;x++)
      if(parseInt(data.slice(y*2,y*2+2),16)&16>>x)dot((c.charCodeAt(0)-32)*6+x,y,ivory)
})
// Dried hops, brass studs, split logs and the landlord's supper.
function hops(x,y,n){
  for(let i=0;i<n;i++){
    let a=x+i,v=y+round(7*sin(Math.PI*i/n))
    dot(a,v,0x382426)
    if(i%3)continue
    let h=rand(5)+3
    for(let j=0;j<h;j+=2){
      line(a,v+j,a-2,v+j+2,0x4a572d)
      line(a+1,v+j,a+3,v+j+2,0x869347)
      dot(a-1,v+j+1,0xa8a947)
    }
    if(!rand(4))oval(a,v+h,1,2,0xd3a145)
  }
}
plate('trim',()=>{
  hops(17,24,39);hops(78,24,35);hops(362,2,92)
  for(let x of [195,273]){
    for(let i=0;i<5;i++){
      let a=x+i*4
      line(a,0,x+8,11,0xe3ac55)
      line(a+1,2,x+9,11,0xae632e)
    }
    bar(x+5,10,7,0x8f3030)
  }
  for(let x of [151,175,199,223,247,271,295]){
    for(let j of [-1,1]){
      line(x,101,x+j*7,106,0xa66438);line(x+j*7,106,x,111,0x51292a)
    }
    dot(x,105,brass)
  }
  for(let j=0;j<2;j++)for(let i=0;i<4-j;i++){
    let x=100+i*7+j*4,y=102-j*6
    oval(x,y,4,4,ink);oval(x,y,3,3,0x995531);oval(x,y,1,1,0x5e3526)
  }
  for(let j=0;j<9;j++)bar(58+rand(25),82+rand(4),3,0xffb23f)
})
plate('light',()=>{
  for(let [x,y,r] of [[67,69,80],[85,150,36],[386,172,35],[205,78,36],[304,76,29]])glow(x,y,r,0xff9c31,77)
})
function cask(x,y){
  oval(x+2,y+5,17,5,ink,170)
  for(let j=-30;j<=2;j++){
    let r=round(12+3*sin(Math.PI*(j+30)/32))
    for(let i=-r;i<=r;i++){
      let t=(i+r)/(2*r), seam=(t*9)%1
      let c=mix(0x452029,0xcb7840,.17+.61*sin(t*3.7)+rand(6)/48)
      if(seam<.27)c=mix(c,ink,.48)
      if(seam>.86)c=mix(c,0xffc373,.38)
      if(abs(i)==r)c=ink
      dot(x+i,y+j+round(3*sin(Math.PI*t)),c)
    }
  }
  for(let j of [-24,-6]){
    for(let i=-15;i<=15;i++){
      let v=y+j+round(3*cos(i*.1))
      let c=mix(0x352736,0x8a8390,.26+.54*cos((i+5)*.16))
      rect(x+i,v,1,5,ink);rect(x+i,v+1,1,3,c)
      if(i%7===0)dot(x+i,v+2,0xd8b786)
    }
  }
  oval(x,y-30,14,5,ink);oval(x,y-31,13,4,0xd49050)
  oval(x,y-31,11,3,0x573024)
  for(let i=-8;i<=8;i+=4)bar(x+i,y-32,3,0xa26337),bar(x+i,y-31,3,0x955533)
  bar(x-4,y-30,9,0x915331)
}
function joint(x,y,w){
  for(let j=0;j<3;j++)board(x,y+j*4,w,5,[0x894523,0xa95d30,0x703621][j])
  for(let u of [x+4,x+w-9]){
    rect(u,y,5,13,0x3a3034);rect(u+1,y+1,2,11,0x71605a)
    for(let j of [2,9])dot(u+2,y+j,brass)
  }
}
plate('seats',()=>{
  for(let [x,y,w] of [[16,167,150],[338,174,134]]){
    joint(x+5,y-16,w-10)
    oval(x+w/2,y+39,w/2+4,9,ink,130)
  }
})
plate('feast',()=>{
  for(let [x,y,w] of [[16,167,150],[338,174,134]]){
    joint(x,y+22,w)
    for(let u of [x+5,x+w-14]){
      board(u,y+31,10,13,0x603020)
      bar(u+2,y+35,6,brass)
    }
    for(let j=0;j<5;j++){
      board(x-2,y-5+j*6,w+4,7,[0xa05c35,0xb06c43,0x945433,0x995930,0xae6236][j])
      for(let i=0;i<6;i++){
        let a=x+rand(w-16)+6,b=y-3+j*6+rand(3)
        bar(a,b,6,0x52281c,100);bar(a+6,b+1,3,0x613532,145)
      }
    }
    for(let u of [x+5,x+w-9]){
      rect(u,y-4,4,30,0x382634)
      rect(u+1,y-4,2,30,0x726159)
      for(let j of [0,19])dot(u+1,y+j,brass)
    }
    for(let u of [x+24,x+w-25,x+round(w*.5)]){
      for(let j of [3,19]){
        oval(u,y+j,10,4,0x48232a);oval(u,y+j-1,9,4,0xd1a17a)
        oval(u,y+j-1,7,3,0x874331);oval(u-1,y+j-2,5,2,0xe39238)
        bar(u-5,y+j-1,3,0x779643);bar(u,y+j-3,2,0xffcd7e)
      }
    }
    for(let u of [x+41,x+w-43]){
      candle(u,y+10);mug(u-5,y+21);bottle(u+9,y+12)
    }
    oval(x+w/2,y+10,10,4,0x65312a)
    oval(x+w/2,y+9,9,4,0xcf7332)
    for(let j of [-4,0,4])line(x+w/2+j,y+6,x+w/2+j-2,y+9,0xffca74)
    joint(x+8,y+40,w-16)
  }
})
plate('casks',()=>{
  for(let x of [33,164,325,447])cask(x,256)
  for(let x of [328,346])cask(x,96)
  for(let x of [372,407,442]){
    for(let i=-12;i<=12;i++){
      let v=round(17*sqrt(1-(i/13)**2))
      for(let j=-v;j<=v;j++){
        let c=mix(0x482024,0xae6032,.5+.3*cos(i*.16)+rand(7)*.033)
        dot(x+i,40+j,i%5===0?0x532c22:c)
      }
    }
    for(let j of [27,49]){
      rect(x-12,j,25,5,ink);rect(x-12,j+1,25,2,0x826e61)
      for(let i of [-9,0,9])dot(x+i,j+1,ivory)
    }
    oval(x,43,4,4,ink);oval(x,43,3,3,brass);rect(x-1,43,3,7,0xc17224)
    bar(x-3,42,7,ivory)
  }
})
// Shoulder (5,4) in the 26x24 cell. One outward lift and the same path down.
plate('wave',()=>{
  for(let f=0;f<=10;f++){
    let x=26*f, t=f/10, a=1.23-2.56*t
    let ex=x+9+round(t*2),ey=16-round(t*4)
    let u=ex+round(7*cos(a)),v=ey+round(7*sin(a))
    for(let [r,c] of [[3,ink],[2,0x744434],[1,0xb3764b]]){
      for(let j=-r;j<=r;j++)line(x+5+j,11,ex+j,ey,c)
    }
    for(let i=0;i<=7;i++){
      let b=round(ex+i*cos(a)),d=round(ey+i*sin(a))
      oval(b,d,2,2,0x54332b);oval(b,d,1,1,0xe1a168);dot(b,d-1,0xffcf8f)
      if(i===2)bar(b-1,d,3,0xe5cca0)
    }
    line(ex,ey,u,v,0xd38a55)
    line(ex-1,ey,u-1,v,0xeab37c)
    oval(u,v,2,3,0x402638);oval(u,v,1,2,0xe5a66a)
    bar(u-1,v-1,2,0xffd397)
    dot(u-2,v,0xb66a47);dot(u-2,v-1,0xf8c285)
    if(f>=8){dot(u-1,v-2,ivory);dot(u+1,v-2,0xbc784a)}
  }
})
// Proportional mixed-case dialogue type, two extra pixels for descenders.
const lower={
 '&':'0c12140815120d',
 a:'00000e010f110f',b:'10101e1111111e',c:'00000f1010100f',d:'01010f1111110f',
 e:'00000e111f100f',f:'0608081c080808',g:'00000f1111110f010e',h:'10101e11111111',
 i:'04000c0404040e',j:'02000602020202120c',k:'10101214181412',l:'0c04040404040e',
 m:'00001a15151515',n:'00001e11111111',o:'00000e1111110e',p:'00001e1111111e1010',
 q:'00000f1111110f0101',r:'00001619101010',s:'00000f100e011e',t:'08081e08080806',
 u:'0000111111110f',v:'00001111110a04',w:'0000111115150a',x:'0000110a040a11',
 y:'0000111111110f010e',z:'00001f0204081f',"'":'04040800000000','!':'04040404040004',
 ':':'00040000000400','-':'0000000e000000','.' :'00000000000404',',':'0000000000040408',
}
for(let [name,color] of [['type',0xfff0cf],['gold',0xffca76],['dark',0x301929]]){
  plate(name,()=>{
    for(let [c,data] of Object.entries({...patterns,...lower})){
      const n=c.charCodeAt(0)-32
      for(let y=0;y<data.length/2;y++)for(let x=0;x<5;x++)
        if(parseInt(data.slice(y*2,y*2+2),16)&16>>x)dot(n%64*6+x,Math.floor(n/64)*10+y,color)
    }
  })
}
// Layered brass rails and clipped corners. Centre stretches vertically in Godot.
plate('panel',()=>{
  function bevel(x,y,w,h,r,c){
    for(let j=0;j<h;j++){
      let d=max(0,r-min(j,h-j-1));bar(x+d,y+j,w-2*d,c)
    }
  }
  bevel(0,2,436,68,8,0x120f1a)
  bevel(0,0,436,68,8,0x251722)
  bevel(1,1,434,66,8,0x855034)
  bevel(2,2,432,64,8,0xf4c57a)
  bevel(3,3,430,62,8,0x63342d)
  bevel(5,5,426,58,6,0x121827)
  bevel(6,6,424,56,5,0x38404a)
  bevel(7,7,422,54,5,0x192333)
  for(let y=8;y<60;y++)bar(10,y,416,mix(0x252d3c,0x151c2c,y/60))
  for(let x of [9,426])for(let y of [8,59]){
    oval(x,y,4,4,0x573229);oval(x,y,3,3,0xce883f)
    oval(x,y,2,2,0x993e27);bar(x-1,y-1,2,0xffe599)
  }
  for(let x of [16,410])for(let y of [4,63])bar(x,y,10,0xfcdc98)
})
plate('cameo',()=>{
  for(let [r,c] of [[23,0x0f111b],[22,0xf3bd70],[21,0x94603d],[20,0x352734],[19,0x175054]])
    oval(24,24,r,r,c)
  for(let i=0;i<24;i++){
    let a=Math.PI*i/12
    dot(24+round(21*cos(a)),24+round(21*sin(a)),ivory)
  }
})
plate('exit',()=>{
  rug(199,0,82,112)
  board(194,105,92,9)
  for(let x of [180,283]){post(x,56,62);candle(x+7,70)}
})
