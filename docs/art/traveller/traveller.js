// Independent pixel motion study. Coordinates are local to the traveller's facing.
const actions=['Idle','Walk','Run','Turn','Interact','Pick up','Unlock','Drink','Slash','Charge','Heavy swing','Shoot','Throw','Block','Reflect','Hit','Fall','Revive'];
const dirs=['S','SE','E','NE','N','NW','W','SW'];
const N=160,pi=Math.PI,tau=pi*2,{sin,cos,abs,round,min,max}=Math;
const colors=['000000','130f1c','251a27','3e2c31','644032','905435','c67d40','ffbf59','ffe39b','7c3829','bd6037','ee9755','ffd186','ffebbd','281728','4d1225','79152b','ad1b29','e43225','ff6131','ffab49','1f1d2c','333040','494151','726056','99704c','c39a66','ffe2a1','454154','788198','c2d7d5','f9fff2','346379','52c5cd','b3ffff','203142','122236','122032','0d192a','17293c','26394c','efa83d','7f92a2','102034'];
function frame(action,dir,t){
 const pixels=new Uint8Array(N*N);let clipped=false;
 function span(y,x,b,c){if(x>b)return;if(y<0||y>=N||x<0||b>=N){clipped=true;return}pixels.fill(c,N*y+x,N*y+b+1)}
 function dot([x,y],w,h,c){x=round(x);y=round(y);for(let j=-h;j<=h;j++){let k=round(w*Math.sqrt(1-(j/(h+.25))**2));span(y+j,x-k,x+k,c)}}
 function line(a,b,w,c){let x=b[0]-a[0],y=b[1]-a[1],n=max(1,Math.ceil(max(abs(x),abs(y))));for(let i=0;i<=n;i++)dot([a[0]+x*i/n,a[1]+y*i/n],w,w,c)}
 function poly(c,...p){for(let y=Math.floor(min(...p.map(q=>q[1])));y<=max(...p.map(q=>q[1]));y++){
 let xs=[];p.forEach(([x1,y1],i)=>{let [x2,y2]=p[(i+1)%p.length];if((y1>y)!=(y2>y))xs.push(round(x1+(x2-x1)*(y-y1)/(y2-y1)))});
 xs.sort((a,b)=>a-b);for(let j=0;j<xs.length;j+=2)span(y,xs[j],xs[j+1],c)}}
 const at=([x,y],a,b)=>[x+a,y+b],mix=(a,b,f)=>a.map((x,i)=>x+(b[i]-x)*f);
 function limb(a,b,r,d,m,l){line(a,b,r,1);line(a,b,r-1,d);line(at(a,-1,-1),at(b,-1,-1),r-2,m);line(at(a,-r+2,-1),at(mix(a,b,.72),-r+2,-1),0,l)}
 const is=x=>action===x,step=t*tau,walk=is('Walk')||is('Run'),run=is('Run'),swing=walk?sin(step):0,
 u=clamp=>max(0,min(1,clamp)),smooth=x=>u(x)**2*(3-2*u(x)),pulse=(a,b,c)=>smooth((t-a)/(b-a))-smooth((t-b)/(c-b)),
 slash=is('Slash')||is('Charge')||is('Heavy swing'),heavy=is('Heavy swing'),shield=is('Block')||is('Reflect'),
 windup=slash?pulse(0,is('Charge')?.53:.29,is('Charge')?.69:.49):0,
 strike=slash?pulse(is('Charge')?.52:.28,is('Charge')?.69:.49,.96):0,
 reach=(is('Pick up')||is('Interact')||is('Unlock'))?pulse(.03,.43,.95):0,
 drink=is('Drink')?pulse(.05,.48,.94):0, hit=is('Hit')?pulse(.12,.32,.93):0,
 dead=is('Fall')?smooth((t-.14)/.63):is('Revive')?1-smooth((t-.15)/.62):0,
 recoil=shield?pulse(.34,.47,.9):0, bow=is('Shoot'),aim=bow?pulse(.02,.47,.9):0,
 toss=is('Throw')?pulse(.25,.51,.97):0, angle=(dir+(is('Turn')?Math.floor(t*8):0))*pi/4,
 S=sin(angle),C=cos(angle),move=walk?(run?11:8):0,
 bend=reach*(is('Pick up')?12:4)+windup*3+strike*3+hit*4+recoil*2,
 lean=reach*7+strike*7-windup*3-hit*9+(run?5:0)+toss*6;
 function p(side,f,h){return [80+C*side+S*(f-recoil*7-hit*5),99+.59*(C*(f-recoil*7-hit*5)-S*side)-h]}
 const breath=walk?abs(cos(step))*(run?4:2):sin(step*2)*.85;
 function body(side,f,h){let w=u((h-19)/36);return p(side+dead*h*.78,f+lean*w,h+breath-bend-dead*(h-5))}
 const head=body(0,1,55),hip=body(0,0,24),near=S>0?-1:1;
 function leg(i){
 const z=move*swing*i,lift=walk?max(0,-cos(step)*i)*(run?8:5):0;
 let a=body(4*i,0,24),b=p(5*i+dead*11,z*.58+lift+2+dead*5,13+lift*.6-dead*10),d=p(5*i+dead*2,z+i*(strike*6+windup*3+recoil*4)+dead*6,4+lift),toe=at(d,S*5+i*1.3,C*3+1);
 limb(a,b,5,21,22,23);limb(b,d,4,2,3,4);limb(d,toe,4,2,4,5);
 line(at(d,-2,-3),at(d,2,-3),1,5);line(at(b,-3,2),at(b,3,2),2,1);line(at(b,-3,2),at(b,3,2),1,5);line(at(b,-3,1),at(b,0,1),0,6);
 }
 function cloak(){
 const rows=[],g=sin(step)+.44*sin(2*step+.5);
 for(let j=0;j<=14;j++){
 const v=j/14,o=body(0,-5,45-30*v),row=[];
 for(let k=0;k<=14;k++){let h=k/7-1,wave=sin(step*2-4*v+2*h);
 row.push(at(o,h*(8+v*(5+4*abs(C)))+v**1.6*(-10-7*g-S*(walk?18:6)+wave*2),
 v**2*(wave*4+sin(step-2*v)*3+abs(h)*2-(walk?8:2)-C*4)+(j===14?sin(k*7)*2:0)))}
 rows.push(row)}
 for(let j=1;j<15;j++)for(let k=1;k<15;k++){
 let a=rows[j-1],b=rows[j],f=sin(k*1.48+j*.23+sin(step)*j*.05);
 poly((k===1||k===14)?15:(f>.48?19:f>-.15?18:f>-.72?17:16)-(j>10?1:0),a[k-1],a[k],b[k],b[k-1]);}
 for(let k of [0,14])for(let j=1;j<15;j++)line(rows[j-1][k],rows[j][k],0,k?14:19);
 for(let k=1;k<15;k++)line(rows[14][k-1],rows[14][k],0,15);
 }
 function torso(){
 limb(hip,body(0,0,39),9,2,4,5);
 if(C>0)line(body(0,3,40),body(0,3,29),3,26);
 line(body(-7,1,26),body(7,1,26),2,2);dot(body(0,5,26),2,1,7);
 }
 function bag(){
 const a=body(-8,0,24),b=body(7,0,43);
 line(a,b,2,1);line(a,b,1,5);line(at(a,-1,0),at(b,-1,0),0,6);
 let x=at(a,-S*3,swing*2);
 const box=(w,h,c,y=0)=>poly(c,at(x,-w,y-h),at(x,w,y-h),at(x,w,y+h),at(x,-w,y+h));
 box(6,6,1);box(5,5,4);box(5,3,6,-2);box(5,2,5,-2);box(1,3,3);dot(x,1,1,7)
 }
 function face(){
 const D=(x,y,w,h,c)=>dot(at(head,x,y),w,h,c);
 D(0,0,10,10,1);D(0,1,9,9,9);D(1,2,8,8,11);D(-2,2,6,7,12);
 if(C>=-.1){for(let i of [-1,1]){
 if(i*S>.8)continue;
 let x=round(S*8+C*4*i);D(x,3,1,2,1);D(x,2,0,0,31);
 line(at(head,x-2,0),at(head,x+1,0),0,3);
 }D(S*9,5,1,1,11);D(S*6,7,1,0,9);D(-S*8,3,2,2,10)}
 const hair=C<-.1?0:-7;
 D(-S,hair,11,9,1);D(-S,hair-1,10,8,3);
 for(let i=0;i<12;i++){
 let a=i*tau/12+.15,x=cos(a),y=sin(a),r=11+i%3;
 if(y>.42&&C>=-.1&&x*S>-.35)continue;
 let q=at(head,x*r-S*1.4,hair+y*r*.84);
 poly(1,at(head,x*6-y*4,hair+y*6+x*4),q,at(head,x*7+y*4,hair+y*7-x*4));
 poly(y<0?4:2,at(head,x*5-y*3,hair+y*5+x*3),at(q,-x,-y),at(head,x*6+y*3,hair+y*6-x*3));
 }
 for(let i=0;i<8;i++){
 let x=i*2.5-9,y=hair-6+abs(x)*.4+sin(i*4)*1.5;
 poly(4,at(head,x-2,y),at(head,x+4,y-4),at(head,x,y+6));
 line(at(head,x-1,y),at(head,x+2,y-2),0,i<5?6:5);
 if(i<4)D(x,y,0,0,7)}
 if(C>=-.1)for(let j=-2;j<=2;j++)poly(3,at(head,j*3-3,-5),at(head,j*3+3,-6),at(head,j*3-S*3,j%2?-2:0));
 }
 function arm(i){
 let a=body(9*i,0,40),hand=body(11*i,-swing*i*move*1.2,23+abs(swing)*4);
 let tool=i===-1,blade;
 if(tool){
 if(reach)hand=body(-5,reach*17,23+reach*(is('Pick up')?-8:12));
 if(drink)hand=mix(hand,at(head,S*8,9),drink);
 if(slash){
 let k=windup, f=strike;
 hand=body(-11-6*k+10*f,6+14*f,28+17*k+6*f);
 let twist=-.45-1.10*k+1.65*f;
 let r=heavy?35:28;blade=[r*sin(angle+twist)*(1-k),r*(.6*cos(angle+twist)*(1-k)-.52-.45*k+f*.42)];
 
 }
 if(is('Throw'))hand=body(-10,22*toss-7,26+19*pulse(0,.33,.8));
 if(bow)hand=body(-5,aim*(15-19*pulse(.07,.42,.53)),26+aim*14)
 }else{
 if(heavy)hand=body(-6+strike*8,5+strike*13,28+windup*15+strike*6);
 if(shield)hand=body(5,13,33);
 if(bow)hand=body(4,19*aim,28+11*aim)
 }
 let elbow=at(mix(a,hand,.5),-S*3+i*1.5,3);
 limb(a,elbow,4,2,4,5);limb(elbow,hand,3,2,5,6);
 dot(hand,3,3,1);dot(hand,2,2,11);
 if(blade){
 let [x,y]=blade,b=at(hand,x,y),q=at(hand,x*.18,y*.18),w=heavy?4:2;
 let l=Math.hypot(x,y)||1,off=(a,m)=>at(a,-y*m/l,x*m/l);
 line(q,b,w+1,1);line(q,b,w,29);line(off(q,w-1),off(b,w-1),0,31);line(off(q,-5),off(q,5),1,6);dot(q,1,1,7);
 if(is('Charge')&&windup>.4)for(let i=0;i<6;i++)dot(at(b,cos(step+i)*5,sin(step+i)*5),1,1,7)
 }
 if(tool&&is('Drink')){dot(hand,4,5,1);dot(hand,3,4,18);dot(at(hand,-1,-1),1,1,31);dot(at(hand,0,-5),1,1,7)}
 if(tool&&is('Throw')){let q=t<.5?hand:p(0,15+(t-.5)*80,34-60*(t-.5));dot(q,5,5,1);dot(q,4,4,22);dot(at(q,-2,-2),1,1,29);dot(at(q,1,-6),1,1,19)}
 if(tool&&(is('Pick up')||is('Unlock'))){let q=is('Pick up')?mix(p(0,17,3),at(head,0,-21),smooth((t-.36)/.4)):hand;dot(q,3,3,7);dot(q,1,1,3);line(q,at(q,7,0),1,7);line(at(q,6,0),at(q,6,3),1,7)}
 if(!tool&&shield){
 dot(hand,10,13,1);dot(hand,9,12,29);dot(hand,8,10,3);dot(hand,7,9,5);
 for(let j of [-4,0,4])line(at(hand,j,-7),at(hand,j,7),0,3);
 dot(hand,4,4,1);dot(hand,3,3,28);dot(at(hand,-1,-1),1,1,30);
 }
 if(!tool&&bow){let a=at(hand,-S*4,-15),b=at(hand,-S*4,15),d=at(hand,S*4,0),k=at(hand,-S*15*pulse(.04,.42,.52),0);
 for(let q of [a,b]){line(q,d,1,6);line(q,k,0,27)}}
 }
 if(C>=0)cloak();
 leg(swing*C>0?-1:1);leg(swing*C>0?1:-1);
 if(C<0){arm(-near);if(C<-.9)arm(near)}
 torso();if(C<0)cloak();bag();
 if(C>=0)arm(-near);if(C>=-.9)arm(near);
 limb(body(-8,0,44),body(8,0,44),5,15,17,19);
 dot(body(0,0,44),8,4,17);if(C>0)dot(body(5,3,44),2,2,7);
 face();
 if(drink>.72&&C>0){let q=at(head,S*8,9);dot(q,4,4,1);dot(q,3,3,18);dot(at(q,-1,-1),1,1,31)}
 if(shield){
 let f=t<.4?(.4-t)*112:is('Reflect')?(t-.4)*80:0;
 if(t<.4||is('Reflect')){let q=p(3,18+f,33);dot(q,3,3,32);dot(q,2,2,34)}
 }
 if(bow&&t>.47){let q=p(2,18+(t-.47)*80,38);line(q,at(q,-S*14,-C*8),1,6);dot(q,2,2,30)}
 if(recoil||hit||is('Revive'))for(let i=0;i<9;i++){
 let q=is('Revive')?p(20*sin(i*22),0,(t*65+i*9)%70):at(body(0,12,35),cos(i*7)*17,sin(i*7)*17);
 dot(q,0,1,hit?19:34);dot(q,1,0,hit?19:34)}
 return {pixels,clipped}
}
if(typeof module!=='undefined')module.exports={frame,actions,dirs,colors,N};
