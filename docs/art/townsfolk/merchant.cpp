#include <algorithm>
#include <cmath>
#include <cstdio>
#include <cstdlib>
#include <cassert>
#include <cstdint>
#include <initializer_list>
using namespace std;
// Orthographic three-dimensional sprite renderer. Local axes right, forward, up.
constexpr double pi=M_PI, tau=2*pi;
struct V {
 double x=0,y=0,z=0;
 V operator+(V b)const{return{x+b.x,y+b.y,z+b.z};}
 V operator-(V b)const{return{x-b.x,y-b.y,z-b.z};}
 V operator*(double k)const{return{x*k,y*k,z*k};}
 double dot(V b)const{return x*b.x+y*b.y+z*b.z;}
 V cross(V b)const{return{y*b.z-z*b.y,z*b.x-x*b.z,x*b.y-y*b.x};}
 double len()const{return sqrt(dot(*this));}
 V unit()const{return *this*(1/max(len(),.0001));}
};
const V X{1,0,0},Y{0,1,0},Z{0,0,1};
double smooth(double v){v=clamp(v,0.,1.);return v*v*(3-2*v);}
double window(double t,double a,double b,double c,double d){
 return smooth((t-a)/(b-a))*smooth((d-t)/(d-c));
}
enum {ink=0x241827,black=0x120f19,boot=0x603329,edge=0xa25c30,pants=0x3f3b49,
 fold=0x282338,teal=0x1c7774,deep=0x11424d,sea=0x319088,linen=0xe0c7a0,
 gold=0xf0ad43,light=0xffeb9a,skin=0xee9d66,blush=0xca6946,hair=0xaaa09a,
 silver=0xe4d4b7,grey=0x736979,hide=0x96502b,strap=0x673425};
constexpr int SS=2,w=128*SS,h=176*SS;
struct Pixel{float depth;int color;};
Pixel buf[w*h];uint32_t out[128*176];
double angle,headAngle,tilt,pitch;
V pivot;
bool head;
V view(V v){
 if(head){
  double x=v.x*cos(tilt)-v.z*sin(tilt),z=v.z*cos(tilt)+v.x*sin(tilt);
  double y=v.y*cos(pitch)+z*sin(pitch);
  v=pivot+V{x*cos(headAngle)+y*sin(headAngle),y*cos(headAngle)-x*sin(headAngle),z*cos(pitch)-v.y*sin(pitch)};
 }
 double y=v.y*cos(angle)-v.x*sin(angle);
 return {v.x*cos(angle)+v.y*sin(angle),.52*y-.85416626*v.z,.85416626*y+.52*v.z};
}
int rgb(double a,double b,double c){
 return (int(clamp(a,1.,255.))<<16)|(int(clamp(b,1.,255.))<<8)|int(clamp(c,1.,255.));
}
// Intersect view rays with oriented ellipsoids. Lighting stays in world space.
void solid(V p,V radii,int color,V axis=Z){
 V center=view(p),u=(abs(axis.z)>.96?Y:Z).cross(axis).unit(),v=axis.cross(u);
 
 V a=(view(p+u)-center)*(1/radii.x),b=(view(p+v)-center)*(1/radii.y),c=(view(p+axis)-center)*(1/radii.z);
 V i{a.x,b.x,c.x},j{a.y,b.y,c.y},k{a.z,b.z,c.z};
 double rx=abs(a.x)*radii.x*radii.x+abs(b.x)*radii.y*radii.y+abs(c.x)*radii.z*radii.z;
 double ry=abs(a.y)*radii.x*radii.x+abs(b.y)*radii.y*radii.y+abs(c.y)*radii.z*radii.z;
 double cx=center.x+64,cy=center.y+147,inv=1/k.dot(k);
 for(int y=max(0,int((cy-ry)*SS));y<min(h,int((cy+ry)*SS)+1);y++)
 for(int x=max(0,int((cx-rx)*SS));x<min(w,int((cx+rx)*SS)+1);x++){
  V q=i*((x+.5)/SS-cx)+j*((y+.5)/SS-cy);
  double l=q.dot(k)*inv,disc=l*l+(1-q.dot(q))*inv;
  if(disc<0)continue;
  double d=sqrt(disc)-l;
  Pixel &px=buf[y*w+x];
  if(center.z+d<=px.depth)continue;
  V r=q+k*d,n=V{r.dot(i),r.dot(j),r.dot(k)}.unit();
  double sun=max(0.,n.dot({-.65,-.66,.38})),rim=max(0.,n.dot({.83,-.44,-.33}));
  double lit=.46+floor(sun*6+.35)*.14;
  double warm=pow(max(0.,n.dot({-.79,-.61,.05})),6)*55;
  double shine=pow(max(0.,n.dot({-.4,-.4,.8246})),24)*(color==gold?170:color==skin?21:33);
  double cool=rim*rim*100;
  px={float(center.z+d),rgb((color>>16)*lit+shine+warm+cool*.25,((color>>8)&255)*(.94*lit+.03)+shine*.85+warm*.7+cool*.66,(color&255)*(.79*lit+.18)+shine*.5+cool+9)};
 }
}
void ball(V p,double a,double b,double c,int col){solid(p,{a,b,c},col);}
void rod(V a,V b,double r,int c,double overlap=.55){
 V d=b-a;
 if(d.len()<.01)return;
 solid((a+b)*.5,{r,r,d.len()*.5+r*overlap},c,d.unit());
}
void finish(){
 for(int y=0;y<176;y++)for(int x=0;x<128;x++){
  double red=0,green=0,blue=0;
  int count=0,outline=0;
  for(int a=0;a<SS;a++)for(int b=0;b<SS;b++){
   int pos=(y*SS+a)*w+x*SS+b;
   Pixel p=buf[pos];
   if(p.depth<-500){
    if(x&&x<127&&y&&y<175)for(int off:{SS,-SS,w*SS,-w*SS})outline+=buf[pos+off].depth>-500;
    continue;
   }
   if(!(x>0&&x<127&&y>0&&y<175)){fprintf(stderr,"clip %d %d %f\n",x,y,angle);abort();}
   double shade=1;
   for(int off:{SS,-SS,w*SS,-w*SS}){
    double diff=buf[pos+off].depth-p.depth;
    if(diff>2.4)shade*=.68;
    if(diff< -6)shade*=.77;
   }
   count++;red+=(p.color>>16)*shade;green+=((p.color>>8)&255)*shade;blue+=(p.color&255)*shade;
  }
  out[y*128+x]=count>=2?rgb(red/count,green/count,blue/count):outline||count?0x100e1c:0;
 }

}
void render(int stage,int dir,bool walking,int t){
 fill_n(buf,w*h,Pixel{-1000,0});
 angle=dir*pi/4;
 double f=stage/7.,phase=t*tau/16.,step=walking?cos(phase):0;
 double breath=sin(t*tau/48),normal=1-f;
 double look=window(t,5,12,19,26),lock=window(t,12,14,32,35);
 double smile=window(t,7,12,16+stage*3,22+stage*3);
 double hitch=stage>=4?window(t,22,23,24,25):0;
 double bob=walking?-2*cos(phase*2):.8*breath;
 double shift=walking?1.6*sin(phase):1.4*breath;
 V hip{shift,0,71+bob},chest=hip+V{0,1+2*f,31+(!walking?breath:0)};
 for(int s:{-1,1}){
  // The stance foot moves linearly. The unloaded heel lifts through the passing pose.
  double q=fmod(t/16.+(s>0?.5:0),1.);
  double u=q<.5?1-4*q:-cos((q-.5)*tau);
  double lift=walking&&q>.5?sin((q-.5)*tau):0;
  V thigh=hip+V{s*8.,s*step*2,-1};
  V ankle{s*9.,walking?u*15:s*2.,8+lift*9};
  V knee=(thigh+ankle)*.5+V{s*1.,4+lift*9,1+lift*3};
  rod(thigh,knee,8.5,pants);rod(knee,ankle,6.6,pants);
  ball(knee,7.5,7.6,8,pants);
  for(int j=0;j<3;j++){
   V k=knee+V{0,5.2,-2.+j*3};
   rod(k-X*5,k+X*4+Z*(s*3),1.4,j==1?fold:pants);
  }
  V top=ankle+(knee-ankle)*.54;
  rod(ankle,top,6.6,boot,1);
  ball(top,7.7,8,3.6,edge);ball(top+Z*2,7.9,8.2,1.4,hide);
  V toe=ankle+V{s*1.,5,-3-lift*3};
  ball(toe-Z*2.5,7.2,12.2,2.6,black);ball(toe,7,12,4.4,boot);
  ball(toe+Y*6,6.7,6.2,3.6,strap);
  for(int j=0;j<3;j++)rod(ankle+V{-3,6.,1.+j*3},ankle+V{3,6.,2.+j*3},.75,edge);
 }
 // Shirt, collar, apron and belt.
 ball(hip,18,12,16,pants);
 ball(chest-Z*7,20,13,23,teal);
 ball(chest+Z*10,9,8,13,skin);
 for(int s:{-1,1}){
  rod(chest+V{s*12.,2,12},chest+V{s*3.,12,1},4,linen);
  rod(chest+V{s*10.,7,10},chest+V{s*12.,11,-10},2.5,strap);
  rod(chest+V{s*11.,3,11},chest+V{s*11.,-6,9},2.5,hide);
  rod(chest+V{s*11.,-6,9},chest+V{s*7.,-12,3},2.5,strap);
  rod(chest+V{s*7.,-12,3},hip+V{-s*13.,-13,10},2.25,edge);
 }
 for(int k=0;k<=96;k++){
  double v=k/96.,a=13+v*4;
  V p=hip+V{0,13+sin(v*pi)*1.5+f*2.4*(1-v)*max(0.,1-3*v)+abs(step)*v*v*3,32-51*v};
  ball(p,a,2.7,4,hide);
  for(int s:{-1,1})ball(p+V{s*(a-1),1.2,0},1.1,1.2,2.6,edge);
 }
 for(int s:{-1,1})ball(hip+V{s*11.,15+f*2.4,31},1.6,1,1.6,gold);
 ball(hip+Z*10,19.2,19,5,strap);
 for(int j=-6;j<=6;j++)ball(hip+V{j*2.,16.8-.013*j*j,10},3.5,1.8,3.6,strap);
 rod(hip+V{-10,17.4,0},hip+V{9,17.4,0},1.35,strap);
 for(int s:{-1,1})rod(hip+V{s*10.,17.4,0},hip+V{s*9.,17+abs(step)*1.6,-10},.82,edge);
 rod(hip+V{-9,17+abs(step)*1.6,-10},hip+V{9,17+abs(step)*1.6,-10},.8,edge);
 V buckle=hip+V{0,19,10};
 for(int s:{-1,1}){
  rod(buckle+V{-5,0,3.*s},buckle+V{5,0,3.*s},1,gold);
  rod(buckle+V{5.*s,0,-3},buckle+V{5.*s,0,3},1,gold);
 }
 rod(buckle,buckle+X*5,1,gold);
 // Brass rivets, darkened stitched pocket and apron edge.
 for(int j=-4;j<=4;j++)ball(hip+V{j*2.,17.5+abs(step)*1.6,-10},.45,.55,.5,edge);
 for(int s:{-1,1})for(int j=0;j<5;j++)
  ball(hip+V{s*14.,15.8,15.+j*3},.55,.55,.55,edge);
 V hook=hip+V{12,17,6};
 for(int j=0;j<16;j++){
  double a=j*pi/8;ball(hook+V{cos(a)*4,1,sin(a)*4},1,1,1,gold);
 }
 for(int s:{-1,1}){
  V a=hook+V{2.*s,1,-3},b=a+V{(walking?3*sin(phase-.7):breath)+s*1.5,2+step*3,-12.-s*2};
  rod(a,b,1.15,gold);rod(b,b+X*3,1.3,gold);rod(b+Z*3,b+Z*3+X*2,1,gold);
 }

 for(int s:{-1,1}){
  double greeting=walking?0:window(t,4,13,20+stage*2,30+stage*2);
  double wave=s<0?greeting:0;
  double waveAngle=(sin((t-12)*pi/5)*(1-lock*f)*.29+f*lock*.23)*wave;
  double swing=s*step*(1-(s<0?.95:.4)*f*lock);
  V shoulder=chest+V{s*18.,swing*4,3};
  V elbow=shoulder+V{s*(7+wave*14),-3+swing*9+wave*9,-24+wave*20};
  double rot=.29+wave*3.07+.35*swing;
  V wrist=elbow+V{-s*3.+sin(waveAngle)*19-4*wave,21*sin(rot),-21*cos(rot)}.unit()*22;
  ball(shoulder,8.7,9,7.8,teal);
  rod(shoulder,elbow,8.8,teal,1.3);
  ball(elbow,7.8,7.8,7.8,teal);
  rod(elbow,wrist,7.2,teal,.7);
  for(int j=0;j<3;j++){
   V point=elbow+(shoulder-elbow)*(.11*j)+Y*3.5;
   rod(point-X*4,point+X*4+Y*2+Z*2,3.4,teal);
  }
  V hand=(wrist-elbow).unit();
  rod(wrist-hand*5,wrist,7.1,linen,.25);
  rod(wrist-hand*1,wrist+hand,7.2,strap,.2);
  ball(wrist+Y*6,1,1,1,gold);
  V palm=wrist+hand*5;
  rod(wrist,palm,4.6,skin);
  V fingers=(hand+V{sin(waveAngle)*.25,.25*wave,0}).unit();
  for(int j=0;j<4;j++){
   V spread=V{1,0,-fingers.x*wave}.unit();
   V p=palm+spread*((j-1.5)*2.1);
   rod(p,p+fingers*(7.3-abs(j-1.3))+spread*((j-1.5)*wave*1.45),1.23,skin);
  }
  rod(palm+V{-s*2.,2,0},palm+V{-s*5.,3,2.*wave-2},1.8,skin);
 }
 // Recognition cues remain constant. Only gaze, neck and facial muscles change.
 head=true;
 pivot=chest+V{0,3,25};
 headAngle=walking?-.09*step*(1-f)+lock*f*.63:-.3*look*normal+.14*breath*normal+.48*lock*f;
 tilt=.04*breath+f*lock*.29-.12*hitch;
 pitch=-.27-.11*smile+.15*f*lock;
 ball({},14,13,16,skin);ball({0,3,-5},12,11,11,skin);
 ball({0,-4,2},15,12,15,grey);
 for(int s:{-1,1}){
  for(int k=0;k<7;k++){
   double a=k*.28;
   V p{s*13.5*cos(a),-12*sin(a),0};
   rod(p+Z*7,p-Z*(8+sin(a)*5),3.1,k%2?hair:grey);
  }
  ball({s*14.,1,-2},2.8,3,5,skin);ball({s*14.7,3,-2},1.8,1.4,3,blush);
  rod({s*12.,5,4},{s*11.,7,-9},2.2,hair);
  ball({s*7.,10,-4},5.2,3.2,4,skin);
  V eye{s*5.7,12.4,1};
  ball(eye,4,1.6,2.65,strap);
  bool blink=(t==4||(t==28&&stage<4))&&(!walking||stage<4);
  if(!blink){
   ball(eye+Y*.7,3.15,1.35,1.68+f*lock*.46,linen);
   V pupil=eye+V{-headAngle*3.5,2,0};
   ball(pupil,1.55,.85,1.75,black);ball(pupil+V{-.5,.75,.6},.54,.5,.56,light);
  }
  rod(eye+V{-s*3.4,.7,4.1},eye+V{s*4.,-1,3.1+smile*1.3},1.5,hair);
  rod({s*10.,8,-6},{s*6.,10,-13},2.4,hair);
 }
 ball({0,12,0},2.7,3,6,skin);
 ball({0,15,-3},3.5,3.1,3,skin);
 ball({0,10,-12},7.6,4.5,4,hair);
 ball({0,14,-9.6},5.5,1.9,1+smile,ink);
 if(smile>.05)ball({0,15.7,-9.8},4.5,1.4,smile*1.45,linen);
 for(int s:{-1,1}){
  rod({s*1.,15,-5.8},{s*8.,12,-9+2*smile},2.6,silver);
  rod({s*2.,16,-5.5},{s*9.,11,-8+smile},1.15,linen);
 }
 // Slouched teal cloth cap, fitted band, brass button and stitched crown.
 ball({0,0,9},15.8,15.6,5,deep);
 ball({2,-2,13},17.4,16.3,8.6,teal);
 ball({0,9,8},15.6,10,2.5,deep);
 ball({0,10,9},15.1,9,1.65,teal);
 for(int s:{-1,1})for(int i=0;i<13;i++){
  double a=.18+i*.105;
  ball({2+s*10*cos(a),-2+13*sin(a),13+8.6*sqrt(max(.01,1-pow(10*cos(a)/17.4,2)-pow(13*sin(a)/16.3,2)))},.53,.54,.54,sea);
 }
 ball({13,10,11},3.2,3,3,gold);ball({14,12,12},1.4,1,1.5,strap);
 finish();
 // Lock small landmarks to exact native pixels after projection.
 auto mark=[](V pt,int color,int ox=0,int oy=0){
  auto p=view(pt);
  int x=2*(int((p.x+64)/2)+ox),y=2*(int((p.y+147)/2)+oy);
  if(x<0||x>=127||y<0||y>=175)return;
  for(int k:{0,1,128,129})out[y*128+x+k]=color;
 };
 if(cos(angle+headAngle)>.48){
  for(int s:{-1,1}){
   V eye{s*5.7-headAngle*3.5,14.4,1};
   mark(eye,0x170e19);
   if(t!=4&&(t!=28||stage>=4))mark(eye,0x291220,0,1);
   mark(eye,0xbda396,0,-1);
  }
  mark({-1,17,-3},0xffc582);
  mark({-3,16,-6},0xffe8b8);
 }
 if(cos(angle+headAngle+.85)>.25){
  mark({14,12,12},0xffd65e);
  mark({14,12,12},0x994225,0,1);
 }
 head=false;
 if(cos(angle)>.55){
  mark(buckle-X*4+Z*3,0xffdc75);
  mark(buckle+Z*3,0xd68a31);
  if(dir==0){
   mark(hook-X*3+Z*3,0xffd16a);
   mark(hook-X*4,0xd58a36);
  }
 }
 fwrite(out,sizeof out,1,stdout);
}
int main(int argc,char**argv){
 int stage=atoi(argv[1]);
 for(int dir=0;dir<8;dir++)for(int t=0;t<96;t++)render(stage,dir,t>=48,t%48);
}

