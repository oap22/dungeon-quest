// Native Lantern grid. Each transparent plate uses the same world origin.
const {read,write}=require('../traveller/idle/png.cjs')
const W=720,H=360,art='../../../Lantern/game/art/'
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
const ink=0x172639
function stone(x,y,r){
  let h=max(1,round(r*.6)),s=rand(3)
  oval(x,y,r+1,h+1,0x253b3d)
  oval(x,y,r,h,0x455057)
  oval(x-1,y-1,r-1,h-1,[0x767775,0x777d81,0x687581][s])
  bar(x-r+1,y-1,r,0xaaa48b)
  if(r>4)bar(x+1,y,2,0x555964)
}
const edge=(y,side)=>round((side?333:126)+12*sin(y*.037+side*2)+6*sin(y*.095)+2*sin(y*.39)+sin(y*.71))
plate('river',()=>{
  for(let y=0;y<H;y++)for(let x=0;x<W;x++){
    let d=min(x-edge(y,0),edge(y,1)-x)
    let wave=sin(x*.12+y*.77+sin(y*.2))+sin(y*1.9-x*.06)+sin(x*.05+y*.32)
    let c=mix(0x508c84,0x214964,(d+wave*3)/65)
    c=mix(c,0x112d40,.42*max(0,1-d/21)+.2*sin(y*.056+x*.08)+wave*.035)
    dot(x,y,c)
  }
  for(let i=0;i<1800;i++){
    let x=90+rand(285),y=rand(H)
    bar(x,y,1+rand(13),rand(3)?0x95d5cb:0x0c263e,12+rand(46))
  }
})
function grass(x,y,tall=3){
  for(let k=-2;k<=2;k++){
    let h=rand(tall)+2
    line(x+k,y,x+2*k,y-h,0x244c36)
    line(x+k,y-1,x+2*k,y-h-1,rand(2)?0x769844:0x96ac52)
  }
}
plate('banks',()=>{
  for(let y=0;y<H;y++)for(let x=0;x<W;x++){
    let d=max(edge(y,0)-x,x-edge(y,1))
    if(d<0)continue
    let n=sin(x*.04+y*.02)+sin(y*.09-x*.03)+sin(x*.11+y*.12)
    let c=mix(0x365e3d,0x8da84b,.48+n*.095+rand(6)*.02)
    if(d<13)c=d<2?0x152f37:d<7?0x443c36:d<10?0x65523a:0x284330
    if(d<18&&d>=13)c=0x83a345
    dot(x,y,c)
  }
  for(let i=0;i<16000;i++){
    let x=rand(W),y=rand(H)
    if(x>edge(y,0)-12&&x<edge(y,1)+12)continue
    bar(x,y,rand(4)+1,rand(2)?0xcddd60:0x113f36,30+rand(60))
    if(!rand(24))grass(x,y)
    if(!rand(60)){
      let c=[0xffe9bb,0xffbe48,0xc5a6f5][rand(3)]
      for(let j=0;j<4;j++)bar(x+rand(10),y+rand(5),2,c)
    }
  }
  for(let side of [0,1])for(let y=1;y<H;y+=2){
    let x=edge(y,side),s=side?1:-1
    bar(x-5,y,9,0x8fd6bf,115)
    if(!rand(2))stone(x+s*(rand(16)-6),y,2+rand(6))
    if(!rand(3))grass(x+s*10,y,8)
    if(!rand(10))for(let j=0;j<6;j++){
      let u=x+rand(12)-6,h=9+rand(14)
      line(u,y,u+2,y-h,0x96ac54)
      bar(u+1,y-h,3,0x633d2a)
      line(u+2,y-h,u+2,y-h-5,0xae6d32)
    }
  }
  // Worn lane and the path to the inn.
  for(let y=0;y<H;y++)for(let x=0;x<W;x++){
    if(x>=132&&x<=330)continue
    let d=min(abs(y-238-9*sin(x*.018))-32,y<243?abs(x-541)-27+max(0,175-y):999)
    if(d+rand(8)>4)continue
    let c=mix(0x927051,0xd7b47b,.44+.13*sin(x*.06+y*.17)+rand(7)*.04)
    dot(x,y,d>-6?0x937441:c)
    if(!rand(23))bar(x-2,y,3,0x755d49,110)
  }
  for(let i=0;i<300;i++){
    let x=355+rand(365),y=rand(2)?197+rand(9):258+rand(13)
    if(abs(x-541)>36)grass(x,y)
  }
  oval(479,253,30,5,0x795c46);oval(479,251,29,5,0x779294)
  bar(467,248,19,0xe0daac);bar(454,252,12,0xb6d4c6)
})
function block(x,y,w,h,t){
  let c=mix(0x475363,0x989793,t)
  for(let j=0;j<h;j++){
    let cut=j==0||j==h-1?2:1
    bar(x+cut,y+j,w-2*cut,j===0?mix(c,0xffe6b5,.42):j>=h-2?mix(c,ink,.48):c)
    if(j>0&&j<h-2)dot(x+1,y+j,mix(c,0xf8e1bf,.23))
    for(let i=0;i<2;i++)dot(x+cut+rand(w-2*cut),y+j,mix(c,ink,.18))
  }
  if(w>10&&!rand(4)){
    let u=x+4+rand(w-8)
    for(let j=0;j<h*.68;j++){
      dot(u,y+j,0x394254);dot(u+1,y+j,0x95958b);u+=rand(3)-1
    }
  }
}
plate('bridge',()=>{
  for(let x=98;x<=370;x++){
    let lift=round(11*sin((x-98)*Math.PI/272))
    let arch=sqrt(max(0,1-((x-234)/85)**2))
    for(let y=279-lift;y<=319-arch*44;y++)dot(x,y,ink)
    for(let y=0;y<28;y++)dot(x,round(319-arch*44)+y,0x0c1f32,round(165-y*5))
    for(let y=196;y<281;y++)dot(x,y-lift,0x303648)
  }
  for(let j=0;j<9;j++)for(let x=99;x<368;){
    let w=min(368-x,14+rand(12)),lift=round(11*sin((x+w/2-98)*Math.PI/272))
    if(w>4)block(x,199+j*9-lift,w,9,.42+rand(4)*.1)
    x+=w
  }
  for(let s of [0,1])for(let j=0;j<4;j++)for(let k=0;k<3;k++){
    let x=s?315+18*k:99+18*k
    block(x,278+j*10,18,10,.17+rand(3)*.1)
  }
  // Dressed arch voussoirs, radial mortar and recessed soffit.
  for(let x=99;x<=368;x++)for(let y=270;y<=317;y++){
    let dx=x-234,dy=317-y
    let r=hypot(dx/82,dy/36)
    if(r<.95) continue
    let angle=Math.atan2(dy/36,dx/82)*17/Math.PI
    let k=Math.floor(angle)
    let c=mix(0x384158,0x92908b,.33+.15*sin(k*14))
    if(r>1.38)c=(y%10===0||(x+Math.floor(y/10)*8)%18===0)?ink:0x465363
    else if(r<1.08)c=0x222e42
    else if(angle-k<.07||r>1.34)c=ink
    else if(angle-k<.16||r>1.30)c=0x918f83
    dot(x,y,c)
  }

  for(let x=98;x<=369;x++){
    let v=round(11*sin((x-98)*Math.PI/272))
    for(let j=0;j<12;j++)dot(x,207-v+j,0x152135,round(150-j*12))
    for(let j=0;j<5;j++)dot(x,260-v+j,0x152135,70)
  }
  for(let y of [191,265])for(let x=98;x<370;x+=16){
    let v=y-round(11*sin((x-90)*Math.PI/272))
    block(x,v+8,16,12,.14);block(x,v,16,10,.86)
    if(!rand(4))bar(x,v+10,8,0x5c773f)
  }
  for(let x of [97,351])for(let y of [182,256]){
    block(x,y+11,21,16,.32);block(x-2,y+5,25,10,.63);block(x,y,21,9,.98)
  }
})
function willow(x,y,s){
  oval(x,y,52,10,0x102d31,110)
  function limb(u,v,b,c,r){
    let n=max(abs(b-u),abs(c-v))
    for(let i=0;i<n;i++){
      let t=i/n,w=r*(1-.73*t),a=u+(b-u)*t+sin(t*6)*r*.35
      for(let j=-round(w);j<=w;j++){
        let f=(j/w+1)*.5
        let k=sin(j*1.6+i*.11)+sin(j*.9-i*.1)
        dot(a+j,v+(c-v)*t,abs(j)>=w-1?0x1d3030:mix(0x382f31,0xbb8950,.8-f*.68+k*.16))
      }
    }
  }
  for(let k=-2;k<=2;k++)limb(x,y-21,x+k*16,y+rand(6),7)
  limb(x,y,x+10*s,y-102,17)
  for(let k=-3;k<=3;k++)limb(x,y-46,x+k*21,y-114+abs(k)*9,10)
  for(let row=0;row<4;row++)for(let k=-3+row%2;k<=3;k++){
    let u=x+23*k+rand(10),v=y-103-row*13+abs(k)*6+rand(7)
    for(let j=-21;j<=21;j++){
      let l=round(sqrt(1-j*j/460)*18),a=u+j
      let end=v+l+rand(15)+(abs(k)>1?rand(32):rand(11))
      let tone=rand(4)*.025+.10*row+.12*sin(k*4+row)
      for(let b=v-l+rand(5);b<end;b++){
        let f=tone+(v-b)*.01+rand(3)*.02
        dot(a,b,mix(0x113e38,0x87aa42,f))
      }
    }
    for(let j=0;j<25;j++){
      let a=u+rand(37)-18,b=v-14+rand(16),len=21+rand(25)+(abs(k)>1?rand(42):0)
      let light=rand(5)*.045+row*.09+.14*sin(j*.3+k)
      for(let i=0;i<len;i++){
        let z=a+round(sin(i*.09+j)*1.5)+round(i*.045)
        let f=light+.25-i/len*.53
        dot(z,b+i,0x355636)
        if(i%3===0&&rand(7)){
          let d=i%2?1:-1
          line(z,b+i,z+2*d,b+i+3,mix(0x1c5138,0xc3cc51,f))
          dot(z+d,b+i+1,mix(0x327439,0xe5e46d,f+.06))
        }
      }
    }
  }
}
plate('west',()=>willow(83,174,1))
plate('east',()=>willow(367,172,-1))
plate('inn',()=>{
  let shop=read(art+'shops.png')
  for(let j=18;j<181;j++)for(let i=137;i<342;i++)
    dot(i+302,j+16,shop.out.readUIntBE((j*480+i)*4,3))
  for(let i=0;i<120;i++){
    let x=425+rand(235)
    if(abs(x-544)>30)grass(x,193+rand(10),6)
  }
})
plate('yard',()=>{
  for(let x of [-55,391,580])for(let y of [309]){
    for(let j=0;j<2;j++)for(let k=0;k<130;k++){
      bar(x+k,y+j*8,1,0xb19156)
      for(let b=1;b<=4;b++)dot(x+k,y+j*8+b,b==4?0x41383a:0x785135)
    }
    for(let i=x;i<=x+130;i+=26){
      for(let j=-6;j<18;j++)bar(i,y+j,6,j==-6?0xe2bb78:0x523b31),bar(i,y+j,3,0x996540)
      dot(i+2,y+2,ink);grass(i,y+18,7)
    }
  }
  for(let x of [107,361]){
    for(let i=146;i<185;i++)bar(x-3,i,7,ink),bar(x-1,i,2,0xa37146)
    for(let i=0;i<16;i++)bar(x-6,136+i,13,ink)
    for(let i=0;i<10;i++)bar(x-4,139+i,9,0xec903d),bar(x-2,140+i,5,0xffe596)
    for(let i=0;i<6;i++)bar(x-8+i,136-i,17-i*2,0x374052)
    bar(x-2,128,5,ink)
    bar(x-5,133,10,0x99866a)
    for(let j=140;j<148;j++){
      bar(x-2,j,5,0xffda73);bar(x-1,j,3,0xfff6bd)
      dot(x-4,j,0x9e5430);dot(x+4,j,0x9e5430)
    }
  }
})
// Keep the native atlas regions and feet anchors for the engine study.
for(const [name,path] of [['bram','town/02'],['pip','town/08'],['traveller','idle-e']]){
  const {w,h,out}=read(art+path+'.png')
  if(h!==54&&h!==648)throw Error(path)
  write(name+'.png',w,h,[out])
}

plate('shallows',()=>{
  for(let y=0;y<H;y++){
    for(let side of [0,1]){
      let s=side?-1:1,bank=edge(y,side)
      let depth=round(22+sin(y*.18)*5+sin(y*.73)*2)
      for(let j=0;j<depth;j++){
        let x=bank+j*s
        dot(x,y,0x55bbaa,round(85*(1-j/depth)))
      }
      if(!rand(2)){
        let x=bank+s*rand(26)
        bar(x,y,rand(6)+1,0x9cddc8,rand(60)+60)
      }
      if(y>109&&y<197){
        let w=round(52+sin(y*.55)*6+rand(16))
        bar(bank-(side?w:0),y,w,rand(3)?0x133b3b:0x356446,rand(70)+55)
        bar(bank+s*rand(w),y,rand(11)+3,0x86af67,rand(80)+15)
      }
    }
  }
  for(let [x,y] of [[174,87],[287,33],[280,125],[201,351],[213,77]]){
    for(let k=0;k<5;k++){
      let u=x+rand(27)-13,v=y+rand(17)
      oval(u,v+2,6,2,0x143841,160)
      oval(u,v,5,2,0x477848)
      bar(u-3,v-2,6,0x9cb958)
      bar(u+1,v,4,0x214a45)
      if(k===2){
        bar(u-2,v-1,5,0xf4c5bb);bar(u-1,v-2,3,0xfff2d2)
      }
    }
  }
})
plate('shade',()=>{
  for(let [x,y,w,h] of [[78,167,99,29],[372,165,88,33],[550,187,124,25]]){
    for(let j=-h;j<=h;j++)for(let i=-w;i<=w;i++){
      let d=hypot(i/w,j/h)+rand(6)*.012
      if(d<1)dot(x+i,y+j,0x102936,round(110*(1-d*d)))
    }
  }
  for(let x of [107,361,544]){
    let y=x===544?183:144
    for(let j=-32;j<=32;j++)for(let i=-32;i<=32;i++){
      let d=hypot(i,j)/32
      if(d<1)dot(x+i,y+j,0xffac42,round(85*(1-d)**2))
    }
  }
})
