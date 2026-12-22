using System;
using System.Linq;
using K=Patrol.Kind;
using V=System.Numerics.Vector2;

static partial class Bestiary
{
    static partial void Road()
    {
        const string deep="1b2b4a 2f5077 4b7fa3 86b9cf dff6fb";
        Add("Brineclaw",84,60,17,Crab);
        Add("Sailor",92,80,13,(c,p)=>Guard(c,p,new("241f38 38324f 565070 827c96 b9b4bf",Teal,1,0,Fell),(x,y)=>{
            c.Ball(x,y,6.5f,7,Skin);
            c.Dot(x-1,y-1,3,3,"170e1b");c.Dot(x+4,y-1,3,3,"170e1b");c.Dot(x,y,2,1,p.Wind>0?"fff757":"ff9951");c.Dot(x+5,y,2,1,p.Wind>0?"fff757":"ff9951");c.Dot(x+3,y+2,1,1,"3e3348");
            for(int i=0;i<4;i++)c.Dot(x+i*2,y+4,1,2,"efe6c8");
            for(int i=0;i<3;i++)c.Tube(Teal,x-4+i*4,y+5,2,x-5+i*4-p.Step,y+10,1.2f);
            c.Ball(x,y-5,7.5f,4.6f,Blood,0,null,.35f);
            c.Tube(Blood,x-7,y-4,1.5f,x+8,y-4.5f,1.5f);
            c.Plate(Blood,2,x-6,y-5,x-14,y-2+p.Step,x-12,y+2,x-6,y-2);
        },(x,y)=>{
            c.Tube(Steel,x+1,y,1.6f,x+4,y+6,1.6f,x+9,y+5,1.4f,x+9,y,1);
        },(x,y,a)=>{
            float u=MathF.Cos(a),v=MathF.Sin(a);
            c.Plate(Steel,3,x+u*3-v*2,y+v*3+u*2,x+u*13-v*4,y+v*13+u*4,x+u*25+v*2,y+v*25-u*2,x+u*14+v*3,y+v*14-u*3,x+u*3+v*2,y+v*3-u*2);
            c.Ball(x+u*3,y+v*3,3.4f,3.4f,Brass);
        }));
        Add("Siren",92,84,14,Siren);
        Add("Gull",92,64,10,Gull);
        Add("Fang",92,64,16,(c,p)=>Wolf(c,p,"26304f 41577d 6e8fae a9c6d5 f2fcff",Ice,p.Wind>0?"fff757":"ff5c7a",false));
        Add("Burrower",92,84,15,(c,p)=>Serpent(c,p,deep,Ice,p.Wind>0?"fff757":"ff5c7a",false));
        Add("Ice Bat",96,76,12,(c,p)=>Bat(c,p,"231c42 3b3264 5f5390 8f83b8 cfc6e4","1d2444 30406e 4f6a9a 86a6c8 d7eef6",p.Wind>0?"fff757":"ff9951"));
        Add("Troll",124,112,24,Troll);
        Add("Wisp",60,76,9,Wisp);
        Add("Drake",124,92,18,Drake);
        Add("Frost Guard",96,92,15,(c,p)=>Guard(c,p,new(Night,"252a4e 40497a 6572a2 9ba9cb e4ecfa",1.18f,2),(x,y)=>{
            c.Ball(x,y,7.5f,8,"252a4e 40497a 6572a2 9ba9cb e4ecfa");
            c.Plate(Ice,3,x-2,y-7,x-9,y-19,x+1,y-15,x+5,y-7);
            c.Tube(Brass,x-7,y-4,1.3f,x+1,y-6,1.5f,x+8,y-4,1.3f);
            Slit(c,x,y,p.Wind>0?"fff757":"ff9951");
        },(x,y)=>{
            c.Ball(x,y,7,10,"252a4e 40497a 6572a2 9ba9cb e4ecfa");c.Ball(x,y,3,4,Ice);
        },(x,y,a)=>Sword(c,x,y,a,31,Ice,7)));
    }
    static void Crab(Clay c,Pose p)
    {
        const string shell="4a1a2f 832a37 bf443c ea7a4a ffc182";
        float lean=5*p.Hit-3*p.Wind,y=-13+p.Breath+2*p.Wind;
        for(int d=1;d>=-1;d-=2)for(int i=0;i<3;i++){
            float foot=d*(15+i*4)+p.Step*(i%2*2-1)*2,up=Math.Max(0,p.Lift*(i%2*2-1))*2;
            c.Tube(shell,d>0?Far:null,d*8,y+3,2.4f,d*(15+i*3),y-3+i*3-up,2,foot,-1-up,1);
        }
        void Claw(int d,float size)
        {
            float x=lean+d*17-(d<0?0:3*p.Wind)+(d>0?8:20)*p.Hit*(d>0?1:.4f),h=y-3-9*p.Wind+3*p.Hit+p.Step*d;
            c.Tube(shell,lean+d*9,y+1,3,x-d*2,h+4,2.6f);
            float gape=p.Hit>0?.12f:.45f+.3f*p.Wind,a=p.Hit>0?0:-1.2f;
            c.Ball(x,h,6*size,5.2f*size,shell,.3f*d);
            c.Spike(Bone,x+2*d*(a<0?1:0),h-2,a-gape,11*size,5*size);c.Spike(Bone,x,h,a+gape,10*size,4.4f*size);
        }
        Claw(1,.85f);
        c.Ball(lean*.6f-1,y-1,13.5f,9,shell,0,(u,v)=>v>.45f?-1:(int)MathF.Floor(u*4+v*3+20)%5==0?-1:0);
        for(int i=0;i<4;i++)c.Ball(lean*.6f-9+i*5,y-6-(i%3==0?0:2),1.7f,1.4f,Bone);
        c.Ball(lean*.6f-7,y-7,4,3,Teal);
        for(int d=0;d<2;d++){
            c.Tube(shell,lean+2+d*6,y-3,1.4f,lean+3+d*6,y-10,1.2f);
            c.Ball(lean+3+d*6,y-11,2.4f,2.4f,Night);c.Dot(lean+3+d*6,y-12,2,2,p.Wind>0?"fff757":"ffb04a");
        }
        c.Dot(lean+1,y+2,9,2,"2a0e1d");c.Dot(lean+2,y+2,1,2,"ffd9a0");c.Dot(lean+7,y+2,1,2,"ffd9a0");
        Claw(-1,1.25f);
    }
    static void Siren(Clay c,Pose p)
    {
        const string hair="1a2c4e 27506f 3a8088 6dbd9e cdf2bd",scale="143a4a 1c6468 2f9484 72c994 dff3a8",skin="59405a 8d6a72 c09a88 e6c6a0 fff0cf";
        float lean=-3*p.Wind+5*p.Hit,y=-31+p.Breath-2*p.Wind,s=p.Step*2;
        c.Ball(0,-2,15,3.5f,"16324a 22566e 347f92 6ab7bf c5f3ec",0,Far);
        // A coiled tail carries the singer upright.
        c.Tube(scale,Bands,12,-3,2,19,-9-s,3,14,-15-s,1.4f);
        c.Plate(hair,3,14,-14-s,12,-24-s,17,-18-s,23,-21-s,18,-13-s);
        c.Tube(scale,(u,v)=>(int)MathF.Floor(u*12+Math.Abs(v)*2)%2==0?-1:0,8,-5,5.5f,-7,-6,6.5f,-3,-14,7,lean*.6f,-22,6);
        c.Tube(hair,Fell,lean-3,y-6,6,lean-10-s,y+6,5.5f,lean-13-s*1.5f,y+19,2.5f);
        void Arm(int d)
        {
            float sx=lean+d*5,hx=sx+d*8+(d>0?3:12)*p.Hit,hy=y+17-25*p.Wind-14*p.Hit;
            c.Tube(skin,d>0?Far:null,sx,y+8,2.2f,(sx+hx)/2+d*2,(y+8+hy)/2+3,2,hx,hy,1.8f);
            c.Plate(hair,2,hx-d,hy+1,(sx+hx)/2,(y+hy)/2+12,(sx+hx)/2-d,(y+hy)/2+6);
        }
        Arm(1);
        c.Ball(lean*.8f,y+11,6.5f,8,skin,.1f);
        c.Ball(lean-2,y+10,3,2.6f,Brass);c.Ball(lean+4,y+10,3,2.6f,Brass);
        c.Ball(lean+1,y,6,7,skin);
        c.Dot(lean,y+1,3,2,"22152c");c.Dot(lean+5,y+1,2,2,"22152c");
        c.Dot(lean+1,y+1,1,1,p.Wind>0?"fff757":"8ff2dc");c.Dot(lean+5,y+1,1,1,p.Wind>0?"fff757":"8ff2dc");
        c.Dot(lean+3,y+5,p.Wind+p.Hit>0?3:2,p.Wind+p.Hit>0?3:1,"8a2f4a");
        c.Ball(lean,y-5.5f,7,3.6f,hair,.2f,Fell);
        c.Tube(hair,Fell,lean+5,y-4,2.2f,lean+8,y+3,2,lean+7,y+10+s,1);
        c.Tube(Brass,lean-5,y-5,1.2f,lean+7,y-5,1.4f);
        for(int i=0;i<3;i++)c.Spike(i==1?Blood:Brass,lean-2+i*4,y-6,-1.8f+i*.25f,i==1?10:7,3.4f);
        Arm(-1);
    }
    static void Gull(Clay c,Pose p)
    {
        const string white="4b5a7c 8193ad b9c8d4 e4edf0 ffffff",grey="2e3b5a 4b5f82 7a93ae b2c6d3 eef6f8";
        float flap=p.Wind>0?.9f:p.Hit>0?-.6f:p.Lift,y=-15-p.Step*1.5f,dive=p.Hit>0?5:0;
        void Side(int d)
        {
            float ex=d*12,ey=y-6-8*flap,tx=d*31,ty=y-2-15*flap;
            c.Plate(grey,d>0?2:3,(u,v)=>(int)MathF.Floor(Math.Abs(u)*.3f)%2==0?-1:0,d*3,y-4,ex,ey,tx,ty,d*25,ty+6,d*21,ey+10,d*16,ey+9,d*11,ey+13,d*3,y+4);
            c.Plate("171a30 262b48 3c4465 5b6688 8a97b0",2,tx,ty,d*24,ty+1+3*flap,d*25,ty+7);
        }
        Side(1);
        c.Plate(white,2,-8,y+1,-19,y-2,-20,y+4,-8,y+6);
        c.Ball(0,y+1,10,6.5f,white,.12f,(u,v)=>v>.4f?-1:0);
        c.Tube("8f4a2a c97a35 f0aa45 ffd57a fff0b4",2,y+6,1.2f,3+dive,y+11,1);
        c.Ball(9+dive*.5f,y-4+dive*.5f,5.4f,5,white);
        c.Tube("8f4a2a c97a35 f0aa45 ffd57a fff0b4",12+dive*.5f,y-3+dive*.5f,2.6f,20+dive,y-1+dive,1.4f);
        c.Dot(11+dive*.5f,y-6+dive*.5f,2,2,"170e1b");c.Dot(12+dive*.5f,y-6+dive*.5f,1,1,p.Wind>0?"fff757":"ff9951");
        Side(-1);
    }
    static void Troll(Clay c,Pose p)
    {
        const string hide="233253 3a5479 6087a0 97bcc3 dcf3ea",pelt="3a3a5c 6b708f a3adbf d5dfe4 ffffff";
        float lean=-5*p.Wind+10*p.Hit,sink=3*p.Wind+5*p.Hit+p.Breath,y=-34+sink;
        for(int d=1;d>=-1;d-=2){
            float foot=d*11-d*p.Step*3+(d>0?6:-3)*p.Hit;
            c.Tube(hide,d>0?Far:Fell,d*8,y+16,8.5f,foot,-7,7);
            c.Ball(foot+2,-4,9,4.6f,hide,0,d>0?Far:null);
            for(int i=0;i<3;i++)c.Ball(foot+6+i*2-2,-2.2f-i*.3f,1.8f,1.6f,Bone);
        }
        void Arm(int d)
        {
            float sx=lean+d*18,sy=y-8,hx=sx+d*6+(d>0?8:32)*p.Hit-(d<0?4*p.Wind:0),hy=sy+30-44*p.Wind-4*p.Hit;
            if(d<0){
                // A frozen trunk swings with the near arm.
                float a=p.Hit>0?.35f:p.Wind>0?-2.1f-p.Wind*.4f:1.95f;
                float u=MathF.Cos(a),v=MathF.Sin(a),len=p.Hit>0?24:p.Wind>0?26:12;
                c.Tube(Wood,Grain,hx-u*5,hy-v*5,3,hx+u*len,hy+v*len,6.5f);
                for(int i=0;i<3;i++)c.Spike(Ice,hx+u*(len-3-i*5),hy+v*(len-3-i*5),a+(i%2==0?-1.4f:1.4f),11,5.5f);
            }
            c.Tube(hide,d>0?Far:Fell,sx,sy,8,(sx+hx)/2+d*5,(sy+hy)/2,6.5f,hx,hy,6);
            c.Ball(hx,hy,6.5f,6,hide,0,d>0?Far:null);
        }
        Arm(1);
        c.Ball(lean*.6f,y,20,20,hide,.1f,(u,v)=>v>.55f?-1:0);
        c.Ball(lean*.6f+4,y+5,12,12,"4b4a68 7d8093 adb5ae d6d9c0 f7f3dc",0,(u,v)=>(int)MathF.Floor(v*4+20)%3==0?-1:0);
        c.Tube(Rust,lean*.6f-18,y+14,3,lean*.6f+3,y+18,3.4f,lean*.6f+19,y+13,3);
        c.Ball(lean*.6f+4,y+17.5f,4.2f,3.8f,Bone);
        c.Ball(lean-1,y-15,19,8.5f,pelt,.05f,Fell);
        for(int i=0;i<6;i++)c.Plate(pelt,2,lean-17+i*6,y-13,lean-11+i*6,y-13,lean-15+i*6,y-5+i%2*3);
        float hx=lean+8,hy=y-21;
        for(int d=-1;d<=1;d+=2)c.Tube(Ice,hx+d*7,hy-5,3.4f,hx+d*14,hy-9,2.6f,hx+d*16,hy-18,.8f);
        c.Ball(hx,hy,10,9.5f,hide,0);
        c.Ball(hx+4,hy+5,7.5f,4.8f,hide);
        for(int d=0;d<2;d++)c.Spike(Bone,hx+d*8,hy+5,-1.57f,7,3.4f);
        c.Ball(hx+5,hy+1,3.2f,2.6f,hide);
        c.Tube(pelt,hx-3,hy-4,2,hx+9,hy-3,1.8f);
        c.Eye(hx-1,hy,p.Wind>0?"fff757":"ff9951");c.Eye(hx+8,hy,p.Wind>0?"fff757":"ff9951");
        Arm(-1);
        c.Ball(lean-18,y-10,9,7,pelt,-.3f,Fell);
    }
    static void Wisp(Clay c,Pose p)
    {
        float y=-26+p.Step*2-5*p.Wind,swell=1+.2f*p.Wind+.35f*p.Hit;
        const string fire="24507e 3b86b4 72c4de baf0f6 ffffff";
        for(int i=0;i<3;i++){
            float s=MathF.Sin(p.Frame*MathF.Tau/8+i*2)*3;
            c.Tube(fire,Far,-6+i*6,y,4.5f,-7+i*6+s,y-10-i%2*4,3,-5+i*5-s,y-18-i%2*6,.8f);
        }
        c.Ball(0,y,9.5f*swell,10*swell,fire,0,(u,v)=>u*u+v*v<.25f?1:0);
        c.Tube(fire,-3,y+8,3,-1+p.Step,y+14,1.8f,2-p.Step,y+19,.8f);
        c.Dot(-1,y-3,3,p.Wind+p.Hit>0?5:3,"173258");c.Dot(5,y-3,2,p.Wind+p.Hit>0?5:3,"173258");
        c.Dot(1,y+4,4,p.Wind+p.Hit>0?3:1,"173258");
        for(int i=0;i<5;i++){float a=p.Frame*.785f+i*1.257f;c.Dot(MathF.Cos(a)*15*swell,y+MathF.Sin(a)*8*swell,2,2,i%2==0?"ecfeff":"8fd8ea");}
    }
    static void Drake(Clay c,Pose p)
    {
        const string hide="1c2f56 2c5684 4888ae 84c2d4 dcf8fa",sail="2a2a5a 45488a 6d79b4 a3b2d6 e2ecfa";
        float flap=p.Wind>0?.9f:p.Hit>0?-.55f:p.Lift,y=-28-p.Step*2,lean=6*p.Hit-4*p.Wind;
        Wing(c,1,3,y-4,flap,44,sail,hide,true);
        c.Tube(hide,Bands,-8,y+3,6,-22,y+10+p.Step*2,4,-34,y+5+p.Step*4,2.4f,-43,y-4+p.Step*5,1);
        c.Plate(Ice,3,-42,y-3+p.Step*5,-53,y-7+p.Step*5,-49,y-14+p.Step*5,-41,y-9+p.Step*5);
        for(int d=0;d<2;d++){
            float fx=(d==0?-6:7)+7*p.Hit,fy=y+14-3*p.Hit;
            c.Tube(hide,Far,d==0?-7:5,y+5,4,fx,fy-2,2.6f);
            for(int i=-1;i<=1;i++)c.Spike(Bone,fx,fy-1,1.3f+i*.5f,6,2.6f);
        }
        c.Ball(0,y+2,14,9.5f,hide,-.12f,(u,v)=>(int)MathF.Floor(u*5+v*2+20)%2==0 && v<.2f?-1:0);
        c.Ball(4,y+6,9,4.8f,Bone,-.15f,(u,v)=>(int)MathF.Floor(u*4+20)%2==0?-1:0);
        for(int i=0;i<4;i++)c.Spike(Ice,-11+i*6,y-5,-2f,10-i%2*2,5);
        float hx=23+lean,hy=y-11+6*p.Hit-3*p.Wind;
        c.Tube(hide,Bands,8,y-2,6.5f,16+lean*.5f,y-8,5,hx-2,hy,4.6f);
        float jaw=2+3*p.Wind+5*p.Hit;
        c.Tube(hide,hx+2,hy+3,3,hx+13,hy+3+jaw,1.6f);
        if(p.Wind+p.Hit>0)c.Ball(hx+10,hy+3+jaw*.4f,3.4f,2.4f,"5aa1c8 98d5e6 d0f5fa ecfeff ffffff");
        for(int d=0;d<2;d++)c.Spike(Ice,hx-3+d*3,hy-3,-2.75f+d*.25f,14,4.5f);
        c.Ball(hx,hy,7,6,hide);
        c.Tube(hide,hx+3,hy,4.4f,hx+15,hy+1,2.6f);
        c.Dot(hx+16,hy-1,1,1,"0f1424");
        for(int i=0;i<3;i++)c.Dot(hx+8+i*3,hy+3,1,2,"fff5d3");
        c.Eye(hx+3,hy-1,p.Wind>0?"fff757":"ff9951");
        Wing(c,-1,-1,y-4,flap,44,sail,hide,false);
    }
}

public partial class Room
{
    void DrawPatrol(Patrol patrol)
    {
        foreach(var m in patrol.Pack){
            if(m.Body.Life<=0 || m.Warning<=0)continue;
            var target=m.Target-new V(cx,cy);
            string glow=m.Warning<.22f?"fffca0":"ff744e";
            if(m.Type==K.Eel){
                foreach(int y in new[]{96,350}){
                    for(int i=0;i<10;i++){
                        int a=363-cx,b=y-cy+i*7;
                        for(int j=0;j<9;j++){
                            int v=b+(int)(3*Math.Sin(clock*33+i+j*2));
                            Stroke(a+j*10,b,a+j*10+5,v,1,glow);
                            Stroke(a+j*10+5,v,a+j*10+10,b,1,glow);
                        }
                    }
                }
                continue;
            }
            Ring(target,m.Radius+1,"481833");Ring(target,m.Radius,glow);
            Ring(target,m.Radius*Math.Min(1,m.Warning*1.5f),glow);
            if(m.Plunge || m.Magic){
                for(int i=1;i<12;i++){
                    V p=V.Lerp(m.Origin,m.Target,i/12f);
                    Box((int)p.X-cx,(int)p.Y-cy,2,2,glow);
                }
            }
        }
        foreach(var m in patrol.Pack.OrderBy(m=>m.Body.Enemy.Y)){
            if(m.Body.Life<=0)continue;
            int x=(int)m.Body.Enemy.X-cx,y=(int)m.Body.Enemy.Y-cy;
            if(x<View.Left-55 || x>View.Right+55 || y<View.Top-5 || y>View.Bottom+85)continue;
            if(m.Hidden || m.Type==K.Burrower && m.Warning>.18f){
                Ripple(x,y,m.Hidden && m.Type==K.Sailor);
                continue;
            }
            int side=m.Body.Enemy.X<=visit.Feet.X?1:-1;
            float full=(m.Plunge?.86f:m.Type==K.Troll?1.1f:.68f)-.03f*(visit.Fallen-3);
            float wind=m.Warning>0?Math.Clamp(1.05f-m.Warning/full,.05f,1):0,hit=0;
            // The strike pose runs through the plunge and the first moment after impact.
            float rest=m.Type is K.Troll or K.Drake?1.6f:1;
            if(m.Plunge && m.Warning is >0 and <.19f){wind=0;hit=1;}
            else if(m.Recovery>rest-.26f)hit=(m.Recovery-rest+.26f)/.26f;
            int lift=!m.Airborne?m.Type==K.Wisp?6:0:hit>0?m.Warning>0?8:1:m.Recovery>rest-.6f?8:m.Type==K.Drake?18:20;
            string name=m.Type switch{K.Bat=>"Ice Bat",K.Knight=>"Frost Guard",_=>m.Type.ToString()};
            var pose=Pose.At(clock+m.Body.Enemy.X*.01f,wind,hit);
            Sorted(m.Body.Enemy.Y,()=>Beast(name,m.Body,pose,side,lift));
        }
    }
    void Ripple(int x,int y,bool brine)
    {
        for(int j=0;j<3;j++){
            float t=(clock*.9f+j/3f)%1;
            int w=5+(int)(14*t),h=2+(int)(5*t);
            string tone=t<.4f?"e4fbff":t<.75f?"8ac4d6":"4f86a4";
            for(int i=0;i<40;i++){
                if(i%10>7)continue;
                float a=i*MathF.Tau/40;
                Box(x+(int)(w*MathF.Cos(a)),y+(int)(h*MathF.Sin(a)),2,1,tone);
            }
        }
        frame.Contact(x,y,10,3,.5f);
        for(int i=0;i<4;i++)Box(x-7+i*4,y-2-(int)(3*Math.Abs(Math.Sin(clock*6+i))),2,2,brine?"9fd6c4":"d7f3fa");
    }
}
