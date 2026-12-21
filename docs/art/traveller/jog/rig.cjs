// Orthographic gait, in pixels at the resolution of the approved turnaround.
// X is right, Y is down, Z is toward camera. Project depth onto the road at 3:8.
const {views,texture,pose}=require('../idle/bake.cjs');
const {sin,cos,PI,sqrt,round,abs,min,max,hypot}=Math;
const tau=2*PI, W=320,H=432, stride=288, base=380;
const plates=views.map(v=>texture(v[1],v[2]));
const clamp=(v,a,b)=>min(b,max(a,v));
const texel=(x,y)=>4*(W*round(y)+round(x));
const ink=[17,11,19];
function pixel(buf,x,y,c,light=1,a=1){
  if(x<0||x>=W||y<0||y>=H||a<=0)return;
  const i=(y*W+x)*4,under=(1-a)*buf[i+3]/255;
  for(let k=0;k<3;k++)buf[i+k]=clamp(round((a*c[k]*light+under*buf[i+k])/(a+under)),0,255);
  buf[i+3]=round(255*(a+under));
}
function sample(out,x,y,tex,u,v,light=1){
  const j=texel(u,v);
  if(tex[j+3])pixel(out,x,y,tex.subarray(j,j+3),light,tex[j+3]/255);
}
// A boot stays stationary on the ground for one third of a stride. The recovery
// polynomial matches position and speed at lift-off and heel strike.
function skeleton(d,t,side,weight=1){
  const a=d*PI/4, s=sin(a),c=cos(a), phase=(t+(side===1?0:.5))%1;
  const r=max(0,(phase-1/3)*1.5);
  const f=weight*stride*(1/6-phase+r*r*(3-2*r))+(1-weight)*side*s*12;
  // Foreshorten the backswing toward the camera. Keep the leather toe
  // below the knee even at peak recovery in the south-facing drawing.
  const lift=weight*(d===0?28:47)*sin(PI*r)**1.25*(1+.51*cos(PI*r));
  const tip=weight*1.04*sin(PI*r)*sin(PI*r+1.04);
  const bob=round(weight*(7+7*cos(2*tau*(t-1/6))));
  const sway=round(weight*3*sin(tau*t));
  const lane=side*(26-7*weight);
  const ankleHeight=40+lift,hipHeight=151-bob;
  // Two 60-pixel bones meet at the forward intersection of two spheres
  // in the sagittal plane. The ankle drives the knee during recovery.
  const h=hipHeight-ankleHeight, dist=hypot(f,h);
  const bend=(.07+.93*weight)*sqrt(max(0,60**2-dist**2*.25))/dist;
  const project=(travel,up,across)=>[160+s*travel+c*across,base-up+.375*(c*travel-s*across-abs(s)*19)];
  return {phase,bob,sway,f,lift,tip,side,
    hip:project(0,hipHeight,lane*.84+sway),
    knee:project(f*.5+h*bend,hipHeight-h*.5+f*bend,lane+sway*.4),
    ankle:project(f,ankleHeight,lane),ground:project(f,0,lane)};
}
// Map the fabric from the trousers to two articulated, shaded, tapered
// sections. Extend the joint caps so the knee stays covered at full flexion.
function segment(out,p,q,r0,r1,top,bottom,shade){
  const dx=q[0]-p[0],dy=q[1]-p[1],length=hypot(dx,dy);
  const lo=round(min(p[1],q[1]))-23,hi=round(max(p[1],q[1]))+23;
  for(let y=lo;y<=hi;y++)for(let x=round(min(p[0],q[0]))-23;x<=round(max(p[0],q[0]))+23;x++){
    const u=((x-p[0])*dx+(y-p[1])*dy)/(length*length);
    const l=clamp(u,0,1),r=r0+(r1-r0)*l;
    const v=((x-p[0])*dy-(y-p[1])*dx)/length;
    const radial=hypot(v,(u-l)*length);
    if(radial>r+.5)continue;
    const i=texel(185+v/r*12,top+(bottom-top)*l);
    const col=radial>r-1.4&&(u>.14||top===243)?ink:plates[0].subarray(i,i+3);
    const crease=top===277?1+.20*sin(31*l-4*abs(v/r))*sin(l*PI):1;
    pixel(out,x,y,col,shade*crease*(1.06-.24*(v/r)**2),min(1,r+.5-radial));
  }
}
// Ankle, sole, left and right silhouette. Trace only the near boot in profile.
const shoes=[
 [187,380,164,216],[122,380,101,148],[162,379,137,211],[181,380,157,222],
 [187,379,162,215],[156,382,113,179],[167,382,118,193],[193,380,171,218]
];
function shoe(out,d,leg,shade){
  const [ax,sole,left,right]=shoes[d],tex=plates[d],center=sole-40;
  const X=round(leg.ankle[0]),Y=round(leg.ankle[1]);
  const foot=leg.tip*sin(d*PI/4);
  // A foreshortened shin can point straight through the camera in front view.
  const shin=d===0||d===4?0:Math.atan2(leg.knee[0]-leg.ankle[0],leg.ankle[1]-leg.knee[1]);
  // Split the leather at the ankle. The overlapping shaft follows the tibia.
  // Bound the raster by the rotated diagonal, including the tip of the toe.
  const radius=Math.ceil(hypot(max(ax-left,right-ax)+1,42));
  for(const cuff of [false,true]){
   const angle=cuff?shin:foot, radiusPx=cuff?36:radius;
   const C=cos(angle),S=sin(angle);
   for(let j=-radiusPx;j<=radiusPx;j++)for(let i=-radiusPx;i<=radiusPx;i++){
    const u=round(ax+i*C+j*S),v=round(center+j*C-i*S);
    if(cuff ? v>center+5 : v<center-7)continue;
    if(u<left||u>right||v<center-27||v>sole+1)continue;
    if(d===2&&u>177+max(0,v-347)*1.3&&v<363)continue;
    if(d===6&&u<149-max(0,v-348)*1.45&&v<365)continue;
    if(d===3&&u<166&&v<367||d===5&&u>171&&v<369)continue;
    if(v<center-21&&abs(u-ax)>19)continue;
    // Exclude the other boot and trouser edge painted behind the facing boot.
    if(d===2&&(u<140||v<319&&u<144||v>344&&v<364&&u<144))continue;
    if(d===6&&(u>181||v<321&&u>182||v>344&&v<365&&u>182))continue;
    if(d===2&&v>337&&v<355&&u>173+(v-337)*.53)continue;
    if(d===6&&v>340&&v<354&&u<154-(v-340)*.6)continue;
    const flip=(d===0||d===4)&&leg.side*cos(d*PI/4)<0;
    sample(out,X+(flip?-i:i),Y+j,tex,u,v,shade);
   }
  }
}
function drawLeg(out,d,leg,shade){
  const folded=d===0;
  if(!folded)segment(out,leg.hip,leg.knee,21,18,243,292,shade);
  segment(out,leg.knee,leg.ankle,18,15,277,315,shade);
  shoe(out,d,leg,shade);
  if(folded)segment(out,leg.hip,leg.knee,21,18,243,292,shade);
}
// Per-facing cut lines in the original drawing, from shoulder to knuckles.
// The outside arm swings opposite the leg on the same side.
const sleeves=[
 [[147,96,120],[170,91,120],[207,86,117],[218,90,115],[251,89,115]],
 [[149,103,122],[169,94,124],[201,94,126],[216,100,126],[250,103,133]],
 [[127,168,178],[148,152,181],[180,153,185],[208,159,191],[216,172,193],[235,172,197],[248,175,194]],
 [[121,195,202],[152,191,219],[193,198,228],[213,205,231],[239,210,233],[246,213,227]],
 [[125,203,211],[167,198,227],[200,205,234],[218,209,235],[250,207,232]],
 [[124,138,147],[167,123,151],[208,106,141],[220,106,132],[242,103,130],[251,109,126]],
 [[130,150,161],[158,144,170],[204,137,165],[221,130,160],[256,124,153]],
 [[150,186,208],[170,186,217],[209,188,219],[220,183,212],[252,178,209]]
];
function limits(rows,y){
  if(y<rows[0][0]||y>rows.at(-1)[0])return null;
  let j=1;while(rows[j][0]<y)j++;
  const a=rows[j-1],b=rows[j],r=(y-a[0])/(b[0]-a[0]);
  return [round(a[1]+r*(b[1]-a[1])),round(a[2]+r*(b[2]-a[2]))];
}
// The lower contour hides the original legs. Preserve only the trailing fabric.
const waistlines=[250,243,245,247,251,250,248,245];
function separate(d){
  const body=Buffer.from(plates[d]),arm=Buffer.alloc(body.length);
  const rows=sleeves[d],waist=waistlines[d];
  for(let y=0;y<400;y++){
    const edge=limits(rows,y);
    for(let x=0;x<W;x++){
      const i=texel(x,y);
      if(!body[i+3])continue;
      if(d===0&&y>=153&&y<256&&x>=201&&x<232){
        if(x>206){const j=texel(238,clamp(y,194,248));body.copy(body,i,j,j+4);continue;}
        const j=texel(197,y);body.copy(body,i,j,j+4);continue;
      }
      const trailing=views[d][3]*(x-160);
      const cape=trailing>=[47,51,44,43,44,50,49,50][d]&&
        (body[i]>1.5*body[i+1]&&body[i+2]>=body[i+1]*.7||
         trailing>78||y<178&&(d===1||d===7));
      const bag=(d===2&&x<=162&&x>116&&y<=257)||(d===6&&x>=162&&x<209&&y<=260)||
        (d===3&&x<181&&x>112&&y<=254)||(d===5&&x>145&&x<219&&y<=260)||
        (d===4&&x>=123&&x<=197&&y<=260);
      if(edge&&x>=edge[0]&&x<=edge[1]&&(!cape||((d===1||d===7)&&y>168&&body[i+1]>body[i+2]*.93))&&!(y<172&&body[i]>body[i+1]*2.25&&body[i+2]>body[i+1]*.75)){
        body.copy(arm,i,i,i+4);
      }
      if(bag&&y>195||cape&&y<293)continue;
      if((d===3&&x>203||d===5&&x<132||d===4&&x>203)&&y>rows[0][0]+6){
        body.fill(0,i,i+4);continue;
      }
      if(y>waist){body.fill(0,i,i+4);continue}
      if(y<rows[0][0])continue;
      const outer=[-1,-1,1,1,1,-1,-1,1][d];
      const boundary=[120,126,200,201,202,134,126,187][d];
      if(outer*(x-boundary)>0&&y>rows[0][0]+6&&!(d===1||d===7)){
        if(y<194&&outer*(x-boundary)<6&&body[i]>body[i+1]*1.9)continue;
        body.fill(0,i,i+4);
        continue;
      }
      if(!edge||x<edge[0]||x>edge[1])continue;
      if((d===1||d===7)&&y>166){
        const j=texel(72,clamp(y,186,244));
        const back=plates[1];
        for(let c=0;c<3;c++)body[i+c]=back[j+c];
        continue;
      }
      const k=texel(181+round(19*clamp((x-edge[0])/max(1,edge[1]-edge[0]),0,1)),min(245,y));
      const donor=plates[0];
      for(let c=0;c<3;c++)body[i+c]=round(.73*donor[k+c]);
    }
  }
  coat(d,body);
  return {body,arm};
}
// Reconstruct the coat under the original, inconsistent baked-in satchels.
// Trace the boundaries along the belt or cape fold in each source view.
const oldBags=[
  null,[[197,93,109],[218,90,126],[251,92,127]],
  null,
  [[193,141,176],[212,120,182],[244,110,182],[257,116,181]],
  [[201,157,197],[222,124,198],[252,120,198],[262,126,198]],
  [[199,144,187],[214,144,204],[247,142,221],[263,144,221]],
  [[203,163,185],[218,161,205],[248,161,211],[262,162,210]],
  [[197,198,215],[213,188,228],[251,185,232]]
];
function coat(d,body){
  if(!oldBags[d])return;
  for(let y=190;y<264;y++){
    const bounds=limits(oldBags[d],y);
    if(!bounds)continue;
    for(let x=bounds[0];x<=bounds[1];x++){
      const k=texel(x,y);
      if(!body[k+3])continue;
      const edge=[0,116,123,120,122,196,190,203][d];
      const margin=d<=4?x-edge:edge-x;
      const behind=d>=5&&margin<0;
      if(behind){
        const donor=texel(90-(x-edge),y);
        if(y<245||x>edge+7)plates[1].copy(body,k,donor,donor+4);
        else body.fill(0,k,k+4);
      }else if(margin<0||y>246){
        body.fill(0,k,k+4);
      }else{
        const j=texel(182+round((x-160)*.32),clamp(y+47,243,298));
        const hem=texel(179+round(21*margin/31),y);
        for(let c=0;c<3;c++)body[k+c]=margin<31
          ? round(.68*plates[0][hem+c])
          : round(.76*plates[0][j+c]+[10,4,1][c]);
      }
    }
  }
}
// Project one satchel worn behind the traveller's right hip. Its face
// narrows at grazing angles and disappears behind the jacket on the far side.
function bagPose(d,t,weight){
  const a=d*PI/4,s=sin(a),c=cos(a);
  return {x:160-23*c-23*s+weight*2*sin(tau*t-.5)*s,
          y:229+4*s+weight*2*sin(2*tau*t-.8),
          width:round(43+25*abs(c)),front:d>=1&&d<=5};
}
const bagEdges=[[205,153,191],[209,146,195],[224,128,196],[234,125,196],
                [251,125,196],[257,129,193],[259,137,187]];
function satchel(out,d,t,weight,X,Y){
  // The east profile has its own painted gusset behind the arm.
  if(d===2||d===6)return;
  const {x,y,width,front}=bagPose(d,t,weight);
  const shade=front?1:.72;
  for(let j=-27;j<=27;j++){
    const edge=limits(bagEdges,j+232);
    if(!edge)continue;
    for(let i=-Math.ceil(width/2);i<=Math.ceil(width/2);i++){
      const u=round(160+i*72/width);
      if(u<edge[0]||u>edge[1])continue;
      const px=X+round(x)+i,py=Y+round(y)+j;
      if(d===5&&px-X>195+.75*j)continue;
      if(u-edge[0]<2||edge[1]-u<2||j===27)pixel(out,px,py,ink);
      else sample(out,px,py,plates[4],u,j+232,shade);
    }
  }
}
const rigs=views.map((v,d)=>separate(d));
function swingArm(out,d,t,X,Y,weight,far=false){
  const rows=sleeves[d],sx=(rows[0][1]+rows[0][2])/2,sy=rows[0][0]+12;
  const s=sin(d*PI/4),c=cos(d*PI/4);
  const side=[-1,-1,-1,-1,-1,1,1,1][d];
  const swing=weight*(far?1:-1)*side*(.30+.22*abs(s))*cos(tau*t+.12);
  const theta=swing-weight*(.16+.27*abs(s));
  const elbow=round((rows[3][0]-sy)*.62);
  const forearm=swing+.56*weight;
  const reach=d===0?.19:d===4?-.21:s;
  const bend=theta*reach;
  const ex=elbow*sin(bend),ey=elbow*max(.53,cos(theta)+.30*c*sin(theta));
  const arm=rigs[d].arm;
  // Use the same point on the sleeve for both bones. Blend the two local
  // coordinate systems over a rounded joint before sampling the texture.
  const joint=limits(rows,sy+elbow);
  const center=(joint[0]+joint[1])/2;
  const pivot=center-sx;
  const jointX=ex+pivot*cos(bend),jointY=ey-pivot*sin(bend);
  function basis(turn){
    const a=turn*reach,b=max(.53,cos(turn)+.30*c*sin(turn));
    const det=b*cos(a)+sin(a)**2;
    return [b/det,-sin(a)/det,sin(a)/det,cos(a)/det];
  }
  const up=basis(theta),down=basis(forearm);
  for(let j=-36;j<=138;j++)for(let i=-112;i<=112;i++){
    const px=i-jointX,py=j-jointY;
    const u1=px*up[0]+py*up[1],v1=px*up[2]+py*up[3];
    const u2=px*down[0]+py*down[1],v2=px*down[2]+py*down[3];
    const k=clamp(.5+(v1+v2)/46,0,1),w=k*k*(3-2*k);
    const x=center+u1+w*(u2-u1),y=sy+elbow+v1+w*(v2-v1);
    if(x<=0||x>=319||y<=0||y>=399)continue;
    const u=Math.floor(x),v=Math.floor(y),ax=x-u,ay=y-v;
    const off=texel(u,v);
    const color=[0,0,0];let total=0;
    for(const [k,w] of [[off,(1-ax)*(1-ay)],[off+4,ax*(1-ay)],[off+4*W,(1-ax)*ay],[off+4*W+4,ax*ay]]){
      const weight=arm[k+3]*w;
      total+=weight;
      for(let ch=0;ch<3;ch++)color[ch]+=arm[k+ch]*weight;
    }
    if(!total)continue;
    const xScreen=round(sx)+i;
    const mirror=d===0&&far;
    pixel(out,X+(mirror?320-xScreen:xScreen),Y+sy+j,color.map(c=>c/total),far&&!mirror?.62:1,total/255);
  }
}
function jog(d,t,weight=1){
  const s=sin(d*PI/4),c=cos(d*PI/4),legs=[skeleton(d,t,1,weight),skeleton(d,t,-1,weight)];
  const {bob,sway}=legs[0];
  const out=Buffer.alloc(W*H*4),X=round(sway*c+6*s*weight),Y=bob-round(5*abs(s))-2;
  const top=pose(rigs[d].body,views[d],t);
  function torso(back){
    for(let y=0;y<314;y++)for(let x=0;x<W;x++){
      const j=texel(x,y);
      if(!top[j+3])continue;
      const cape=y>165&&top[j]>1.9*top[j+1]+8&&top[j+2]>top[j+1]&&views[d][3]*(x-160)>38;
      if((cape&&y>220)!==back)continue;
      const lean=round(weight*s*clamp((233-y)/171,0,1)*27);
      sample(out,x+X+lean,y+Y,top,x,y);
    }
  }
  torso(true);
  const bag=bagPose(d,t,weight);
  if(!bag.front)satchel(out,d,t,weight,X,Y);
  if(abs(s)<.1&&c*legs[0].f>0)legs.reverse();
  if(abs(s)>.1)legs.sort((a,b)=>s*(b.side-a.side));
  drawLeg(out,d,legs[0],.94-.24*abs(s));
  drawLeg(out,d,legs[1],1);
  if(d===2||d===6)swingArm(out,d,t,X+round(s*15*weight),Y-9,weight,true);
  // The rotating jacket overlaps the thigh, including at maximum extension.
  for(let y=164;y<=244;y++){
    const radius=round((d===0?47:d===2||d===6?33:41)+5*sin(PI*(y-164)/80));
    for(let x=-radius;x<=radius;x++){
      const j=texel(160+round(39*x/radius),y);
      const cloth=plates[0].subarray(j,j+3);
      pixel(out,160+x+X,y+Y,abs(x)>=radius-1?ink:cloth,.62);
    }
  }
  if(d===0||d===4){
    const side=d===0?1:0;
    for(let y=145;y<224;y++)for(let x=37;x<55;x++){
      const k=texel(194+(x%8),y);
      for(const sign of side?[-1,1]:[1]){
        if(x<54-(y-145)*.17)pixel(out,X+160+sign*x,Y+y,plates[0].subarray(k,k+3),.5);
      }
    }
  }
  torso(false);
  if(bag.front)satchel(out,d,t,weight,X,Y);
  swingArm(out,d,t,X+round(s*13*weight),Y,weight);
  if(d===0)swingArm(out,d,t,X,Y,weight,true);
  if(d===0){
    for(let y=136;y<185;y++)for(let x=85;x<235;x++){
      if(abs(x-160)>36)sample(out,X+x,Y+y,plates[0],x,y);
    }
  }
  // Remove isolated fragments left where the silhouette crosses a traced seam.
  const seen=new Uint8Array(W*H);
  for(let i=0;i<seen.length;i++){
    if(seen[i]||!out[i*4+3])continue;
    let group=[i];seen[i]=1;
    for(let j=0;j<group.length;j++){
      const n=group[j];
      for(const k of [n-1,n+1,n-W,n+W])if(out[k*4+3]&&!seen[k]){
        seen[k]=1;group.push(k);
      }
    }
    if(group.length<100)for(const n of group)out.fill(0,n*4,n*4+4);
  }
  return out;
}
module.exports={jog,skeleton,W,H,stride,base};

module.exports.shoe=shoe;
module.exports.bagPose=bagPose;
