// Oswin's collection. All measurements are native Lantern pixels.
module.exports = function drawCollection({px,box,line,oval,board,post,molding,r,pick,mix},returned){
  const night=0x191625,brass=0xc58943,light=0xffdf8a,brown=0x69362a,cream=0xe6bb77,teal=0x235358
  const {sin,cos,abs,round,hypot,PI,min}=Math
  const TAU=2*PI
  function ring(x,y,radius,c){
    for(let t=0;t<TAU;t+=.5/radius)px(x+cos(t)*radius,y+sin(t)*radius,c)
  }
  function glow(x,y,size,c,opacity){
    for(let j=-size;j<=size;j++)for(let i=-size;i<=size;i++){
      let d=hypot(i,j)
      if(d<size&&x+i>57&&x+i<422&&y+j>9&&y+j<246)px(x+i,y+j,c,opacity*(1-d/size)**2)
    }
  }
  function rivet(x,y){
    oval(x,y,2,2,0x452922);oval(x,y,1,1,brass);px(x-1,y-1,light)
  }
  function books(x,y,n){
    for(let i=0;i<n;i++){
      let h=10+r(12),w=4+r(4)
      box(x,y-h,w,h,pick([0x863a37,0x987042,0x32465c,0x39706b,0x70404f]))
      box(x,y-h,1,h,night,.6);box(x+1,y-h,1,h,cream,.28)
      for(let v of [y-h+2,y-3])box(x+1,v,w-1,1,brass)
      if(i%2)box(x+2,y-h+5,w-3,3,cream)
      x+=w
    }
  }
  function tomes(x,y,n){
    for(let j=0;j<n;j++){
      let a=x+r(5),b=y-j*5
      box(a,b-5,25,6,pick([0x633444,0x35615c,0x773223]))
      box(a+3,b-4,21,3,0xb58455);box(a+4,b-3,20,1,cream)
      box(a+1,b-4,1,3,brass)
    }
  }
  function drawer(x,y,w){
    box(x,y,w,12,night)
    board(x+1,y+1,w-2,10)
    box(x+3,y+3,w-6,6,0x68372d)
    box(x+w/2-4,y+4,9,4,0x38222a)
    box(x+w/2-3,y+4,7,2,brass)
    px(x+w/2-3,y+4,light)
  }
  function casework(x,w){
    box(x-2,14,w+6,86,night,.77)
    for(let i=0;i<w;i+=9){
      box(x+i,20,8,63,pick([0x40232b,0x46252a,0x542f29]))
      box(x+i,20,1,63,0xcd9b6a,.19)
    }
    for(let y of [15,47,78]){
      molding(x-1,y,w+2)
      if(y<78)for(let j=0;j<7;j++)box(x,y+8+j,w,1,night,.62-j*.08)
    }
    for(let i=0;i<4;i++)drawer(x+i*w/4,86,w/4)
    for(let u of [x,x+w-8])post(u,15,83)
  }
  function vase(x,y,c){
    oval(x,y-1,10,2,night)
    oval(x,y-8,8,9,0x251c26);oval(x,y-8,7,8,c)
    box(x-3,y-21,7,10,c);box(x-5,y-22,11,3,brass)
    box(x-5,y-22,11,1,light);box(x-6,y-11,13,1,brass)
    box(x-6,y-6,13,1,brass)
    for(let i=-4;i<6;i+=4)oval(x+i,y-8,1,1,cream)
    box(x-5,y-13,2,6,0xffffff,.35)
    box(x+3,y-13,2,11,night,.3)
  }
  function ship(x,y){
    oval(x,y,25,2,night)
    for(let i=0;i<7;i++)box(x-24+i,y-7+i,48-2*i,1,i%3==0?brass:brown)
    for(let k of [-12,1,13]){
      let h=k==1?23:17
      box(x+k,y-h,1,h-5,brass)
      for(let j=0;j<h-9;j++){
        let w=round(4+2*sin(PI*j/(h-9)))
        box(x+k-w,y-h+j+1,w*2,1,mix(0xffe1a0,0x9c643c,j/h))
        px(x+k+1,y-h+j+1,0x885539)
      }
      if(k==1)box(x+k,y-h-1,8,2,0xcd3c36)
    }
    for(let k=-16;k<17;k+=6)px(x+k,y-4,light)
  }
  // Faded chart with coastlines, mountain chains, ports and a wind rose.
  function chart(){
    box(177,16,126,70,night)
    for(let j=0;j<57;j++)for(let i=0;i<112;i++){
      let coast=sin(i/8+j/12)+cos(j/7-i/18)+sin(i/4-j/3)*.26+.14*sin(i+j)
      let c=coast>.12?0xca9559:coast>-.12?0x815132:coast>-.36?0x9da57b:0x527579
      if(i%14==0||j%14==0)c=mix(c,night,.15)
      px(184+i,22+j,mix(c,0xffdb8d,r(16)/100))
    }
    for(let i=0;i<20;i++){
      let x=190+r(47),y=28+r(10)
      line(x-3,y,x,y-4,brown);line(x,y-4,x+2,y,cream)
    }
    for(let i=0;i<35;i++){
      let x=193+i*2,y=57+round(7*sin(i/4))-i/3
      px(x,y,0x702d27)
      if(i%11==0){oval(x,y,2,2,0x7c241e);px(x-1,y-1,light)}
    }
    for(let i=0;i<8;i++){
      let t=i*PI/4,d=i%2?6:11
      line(279,36,279+cos(t)*d,36+sin(t)*d,brown)
      line(278,35,278+cos(t)*d,35+sin(t)*d,light)
    }
    ring(279,36,8,brass);rivet(279,36)
    for(let x of [175,296])post(x,17,69)
    molding(175,14,129);molding(175,78,129)
    for(let x of [188,291])for(let y of [25,74])rivet(x,y)
  }
  // Carved mask and miniature antlers from a mountain fair.
  function mask(x,y){
    for(let s of [-1,1]){
      for(let i=0;i<13;i++){
        let v=y-4-round(i*i/13)
        box(x+s*(i+5),v,2,3,cream)
        if(i==6||i==10)line(x+s*(i+5),v,x+s*(i+4),v-5,light)
      }
    }
    for(let j=-9;j<=9;j++){
      let w=round(9-abs(j)*.5)
      box(x-w,y+j,2*w+1,1,0xa35431)
      box(x-w,y+j,w,1,0xdb9246)
    }
    for(let s of [-1,1]){
      line(x+s*2,y,x+s*6,y-3,night)
      line(x+s*2,y+1,x+s*6,y-2,night)
      line(x+s*2,y+4,x+s*6,y+1,teal)
    }
    box(x-1,y-6,3,11,light);box(x-2,y+6,5,1,brown)
  }
  function lamp(x,y){
    for(let j=11;j<y-9;j+=4)oval(x,j,1,2,brass)
    oval(x,y-10,6,5,0x3c2425)
    box(x-7,y-10,15,20,night);box(x-5,y-8,11,16,0xdd6a22)
    box(x-3,y-7,7,14,0xffc048);box(x-1,y-6,3,12,0xfff2bd)
    for(let j of [-10,7]){box(x-8,y+j,17,3,brown);box(x-7,y+j,15,1,brass)}
    glow(x,y,46,0xffaa2f,.53)
  }
  box(76,16,328,79,0x291b29)
  box(76,93,328,142,0x141a29,.31)
  // The chests and counter cast the darkest shadows at the feet.
  for(let [x,y,w,h] of [[241,162,95,12],[125,222,37,10],[362,219,42,11],[113,167,32,8],[367,164,32,9]]){
    for(let j=0;j<6;j++)oval(x,y,w-j*2,h-j,night,.15)
  }
  for(let x of [75,301]){
    for(let j=0;j<10;j++)box(x,99+j,104,1,night,(10-j)*.055)
  }
  casework(75,104);casework(301,104);chart()
  books(85,46,6);ship(145,46)
  vase(96,77,0x29736f);vase(115,77,0xa45332)
  tomes(131,77,4)
  books(311,46,7);mask(375,36)
  vase(321,77,0x376473);vase(342,77,0x476663)
  vase(363,77,0xb66734);vase(384,77,0x684679)
  for(let x of [321,363,384]){
    for(let j=0;j<3;j++)box(x-6,70+j,13,1,j==1?0x833932:0xe5b65c)
    for(let side of [-1,1]){
      ring(x+side*7,65,3,brass)
      px(x+side*7,62,light)
    }
  }
  lamp(178,54);lamp(302,54)
  // Narrow patterned runner leaves timber visible on both sides.
  box(187,152,111,83,night,.6)
  for(let j=0;j<81;j++)for(let i=0;i<106;i++){
    let d=min(j,80-j,i,105-i),a=abs(i-52),b=abs(j-40)
    let k=abs(a%18-9)+abs(b%18-9)
    let c=d<8?[brown,brass,0x662837,0x702831,0xa65538,0x77242e,brass,night][d]:
      k==8?0x387179:k<=2?0xb37245:teal
    if(d>=8&&a+b<27)c=[13,19,23,25].includes(a+b)?brass:0x853536
    px(187+i,152+j,mix(c,night,r(21)/100))
  }
  for(let i=0;i<106;i+=2)box(187+i,232,1,2+r(3),cream)
  // The weave is flattened on the path to the till and frayed at the sill.
  for(let i=0;i<1350;i++){
    let y=166+r(68),x=240+r(21)-r(21)+round(3*sin(y/12))
    box(x,y,1+r(3),1,pick([0xfdd897,0x4d3938,0xbb8c70]),.14)
  }
  for(let i=0;i<58;i++){
    let x=222+r(37),y=230+r(10)
    line(x,y,x+r(3),y+r(3),pick([cream,brown,0x886543]),.69)
  }
  for(let y=166;y<177;y++)box(187,y,106,1,night,(177-y)*.044)
  // Sea chest, iron corner plates and a spill of foreign coins.
  function chest(x,y){
    oval(x,y+2,34,7,night,.65)
    for(let j=0;j<5;j++)board(x-27,y-24+j*5,54,5)
    for(let j=0;j<10;j++)box(x-27,y-33+j,54,1,mix(0xcb7340,brown,j/10))
    for(let i of [-26,-15,12,22]){
      box(x+i,y-33,5,33,0x24232d);box(x+i+1,y-32,2,31,0x58525a)
      for(let v of [-29,-21,-4])px(x+i+2,y+v,cream)
    }
    box(x-27,y-21,54,2,night)
    box(x-5,y-23,10,11,brass);box(x-4,y-22,8,1,light)
    oval(x,y-18,2,2,night);box(x-1,y-17,3,3,night)
  }
  chest(123,221)
  // The latch is polished. Parallel dents trace the swing of the lid.
  for(let i=0;i<19;i++){
    let x=114+r(19),y=196+r(11)
    box(x,y,2,1,light,.38)
  }
  for(let x of [99,109,138,146]){
    box(x,190,1,29,0x98a7ac,.53)
    for(let y of [195,206,216])rivet(x,y)
  }
  for(let i=0;i<32;i++)box(102+r(40),222+r(4),1+r(4),1,0xd38446,.3)
  function coin(x,y){
    oval(x,y+1,3,2,0x703c1e);oval(x,y,3,1,brass);box(x-2,y-1,4,1,light)
  }
  for(let i=0;i<17;i++)coin(141+r(27),211+r(13))
  // Brass meridian globe on a tripod.
  const gx=113,gy=132
  oval(gx,gy+36,26,5,night,.6)
  for(let k of [-1,0,1])for(let i=0;i<4;i++)
    line(gx+i,gy+19,gx+i+17*k,gy+36, i==1?brass:brown)
  ring(gx,gy,25,brass);ring(gx,gy,24,light)
  for(let j=-21;j<=21;j++)for(let i=-21;i<=21;i++){
    let d=hypot(i,j)
    if(d>21)continue
    let c=sin((i+j*.45)/4)+cos(j/4)+sin(i-j*.6)*.2>.1?0xc79952:0x347580
    if((j+round(i*.23))%7==0)c=mix(c,light,.22)
    px(gx+i,gy+j,mix(c,night,(i+j+30)/87+d*d/2200))
  }
  line(102,105,125,159,brass);rivet(102,105);rivet(125,159)
  // Rolled textiles above a shield rack.
  for(let x of [343,386])post(x,113,53)
  for(let j=0;j<4;j++){
    let c=[0x446a73,0xad6338,0x862f3a,0x4b805d][j],y=114+j*10
    box(348,y,38,9,c);box(348,y,38,2,light,.42)
    for(let x of [352,355,376])box(x,y,1,9,cream)
    oval(385,y+4,5,4,c);oval(385,y+4,3,3,cream);oval(385,y+4,2,1,brown)
  }
  molding(338,154,60)
  chest(361,217)
  for(let i=-1;i<=1;i++){
    let x=353+i*16
    line(x,208,x+i*7,175,brass)
    for(let k=-4;k<=4;k++)box(x+i*7+k,164+abs(k)*2,1,15-abs(k)*2,k<0?0xc5ced1:0x677282)
  }
  oval(343,201,22,22,night);oval(343,200,21,21,brass)
  oval(343,200,18,18,0x88372f)
  for(let i=0;i<8;i++)rivet(343+round(18*cos(i*PI/4)),200+round(18*sin(i*PI/4)))
  oval(343,200,9,9,0x593131);oval(343,199,7,7,0xb29268);oval(341,197,3,3,light)
  // The sword and map share an uncluttered strip of blue felt.
  box(150,142,180,25,night,.65)
  for(let x=152;x<328;x+=22)drawer(x,146,22)
  molding(148,157,184)
  for(let j=0;j<4;j++)board(145,121+j*7,190,7)
  for(let x of [146,326])post(x,121,43)
  box(190,122,101,26,night);box(191,123,99,24,brass);box(192,124,97,22,0x1d3a50)
  box(192,145,97,1,0x52818a)
  function offer(){
    // Worn blade, silver cutting edge and copper corrosion.
    box(198,134,18,4,0x763b27)
    for(let i=0;i<4;i++)box(200+i*3,134,1,4,brass)
    rivet(198,136)
    for(let i=0;i<39;i++){
      let w=min(4,round((39-i)/2))
      box(214+i,136-w,1,w*2+1,night)
      box(214+i,136-w,1,w,0xc7c4af)
      box(214+i,136,1,w,0x777384)
      if([2,5,6,11,13,17,22,23,29,33].includes(i))box(214+i,135-i%3,2,3,0xb66936)
    }
    box(213,128,4,16,brass);box(213,129,1,14,light)
    for(let y of [128,143])rivet(214,y)
    box(257,128,26,16,0xc89057);box(258,129,23,13,0xf4d999)
    for(let y of [127,142]){box(255,y,29,3,0xb47738);box(256,y,27,1,light)}
    for(let i=0;i<15;i++)px(261+i,136+round(3*sin(i*.4)),brown)
    line(275,131,279,135,0x9f241d);line(279,131,275,135,0x9f241d)
  }
  if(!returned)offer()
  tomes(156,143,3)
  ring(172,128,6,light);oval(172,128,5,5,0x81c6d3,.54)
  line(176,132,184,140,brass);line(176,133,184,141,brass)
  for(let i=0;i<12;i++)coin(298+r(20),137+r(8))
  // Brass balance.
  box(298,132,22,3,brown);box(308,113,3,20,brass)
  box(297,115,26,2,brass);rivet(309,114)
  for(let x of [298,321]){
    for(let s of [-1,1])line(x,117,x+s*6,126,cream)
    oval(x,127,7,2,brass);box(x-6,126,13,1,light)
  }
  // Brass hinge set apart for inspection, key ring and travelling papers.
  function hinge(x,y){
    box(x-7,y-4,15,10,night)
    for(let i of [-7,1]){
      box(x+i,y-4,6,8,brass);box(x+i,y-4,6,1,light)
      for(let j of [-2,2])px(x+i+3,y+j,night)
    }
    box(x-1,y-5,2,11,light);px(x+1,y,0xad7127)
  }
  hinge(176,144)
  ring(194,88,5,brass)
  for(let j=0;j<3;j++){
    let x=189+j*5,y=93+j*2
    ring(x,y,2,light);box(x,y+2,1,9,brass);box(x,y+8,3,2,light)
  }
  rivet(194,85)
  for(let i=0;i<4;i++){
    let x=267+i*6
    box(x,88+i*2,6,17,0xc28345)
    box(x+1,88+i*2,3,17,0xffda8c)
    box(x,96+i*2,6,2,0x9d342a)
    oval(x+2,88+i*2,3,1,cream);px(x+2,88+i*2,brown)
  }
  // Buckled map case beneath the chart.
  oval(276,111,18,4,night,.64)
  board(263,100,27,12)
  box(263,102,27,3,0x53262a);box(263,109,27,2,0x492228)
  box(274,101,6,5,brass);box(275,102,4,3,brown)
  // Teal geode and a string of pearl beads on the chest.
  for(let [x,y,h] of [[107,188,12],[113,187,19],[118,188,10]]){
    for(let j=-3;j<=3;j++)box(x+j,y-h+abs(j),1,h-abs(j),[0x243749,0x58c0b8,0xaeffe3,0x57c9b7,0x258592,0x285b74,night][j+3])
  }
  for(let j=0;j<13;j++){
    let x=122+j*2,y=188+round(8*sin(j*PI/12))
    oval(x,y,1,1,0xc99e73);px(x,y-1,0xffefd0)
  }
  // Worn lacquer, hand-stitched borders and chipped metal.
  for(let x of [95,115,321,342,363,384]){
    for(let j=-1;j<=1;j++)px(x+j,69-abs(j),light)
    px(x-4,64,0xf9db99);px(x+3,72,0x361e29)
  }
  for(let y of [114,124,134,144]){
    for(let i=0;i<10;i++){
      let x=358+i*2
      px(x,y+3+i%2,light,.64);px(x,y+7-i%2,night,.39)
    }
  }
  for(let i=0;i<110;i++){
    let x=r(39)-19,y=r(39)-19
    if(hypot(x,y)>12&&hypot(x,y)<17)px(343+x,200+y,pick([0xfcc581,night]),.38)
  }
  for(let i=0;i<14;i++){
    let x=339+r(8),y=195+r(7)
    px(x,y,0xffedbd,.49)
  }
  for(let i=0;i<7;i++)line(330+i,179,328+i,172,0xb28c5d,.42)
  // A lens catches the same warm light as the polished edges of the chart.
  line(168,128,172,124,0xfff1be);px(169,129,light)
  for(let x of [178,302]){
    for(let j=0;j<4;j++){
      box(x-6,48+j*4,13,1,0xffc35b,.53)
      box(x-4,48+j*4,1,2,0xffefa2)
    }
    glow(x,72,56,0xff9826,.27)
    glow(x,54,21,0xffb62b,.45)
  }
  for(let x of [157,325])glow(x,131,64,0xffaa3f,.19)
}
