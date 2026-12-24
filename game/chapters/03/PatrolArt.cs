using System;
using System.Linq;
using K=Patrol.Kind;
using V=System.Numerics.Vector2;

static partial class Bestiary
{
    static partial void Road()
    {
        Doors();
        Add("Brineclaw",84,60,17,Crab);
        Add("Sailor",96,84,13,(c,p)=>MadSailor(c,p,0));
        Add("Sailor Harpoon",104,96,13,(c,p)=>MadSailor(c,p,1));
        Add("Sailor Net",96,84,13,(c,p)=>MadSailor(c,p,2));
        Add("Drowned Deckhand",92,80,13,(c,p)=>Guard(c,p,new("241f38 38324f 565070 827c96 b9b4bf",Teal,1,0,Fell),(x,y)=>{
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
        Add("Siren",92,84,16,Siren);
        Add("Gull",92,64,10,Gull);
        Add("Fang",92,64,16,(c,p)=>Wolf(c,p,"26304f 41577d 6e8fae a9c6d5 f2fcff",Ice,p.Wind>0?"fff757":"ff5c7a"));
        Add("Burrower",108,64,24,Furrower);
        Add("Ice Bat",96,76,12,(c,p)=>Bat(c,p,"231c42 3b3264 5f5390 8f83b8 cfc6e4","1d2444 30406e 4f6a9a 86a6c8 d7eef6",p.Wind>0?"fff757":"ff9951"));
        Add("Troll",136,112,24,Mender);
        Add("Wisp",72,76,18,OnlyTheLight);
        Add("Lantern Wisp",60,76,9,Wisp);
        Add("Drake",124,92,18,Drake);
        Add("Frost Guard",96,92,15,FrostGuard);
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
            int lift=!m.Airborne?0:hit>0?m.Warning>0?8:1:m.Recovery>rest-.6f?8:m.Type==K.Drake?18:20;
            string name=m.Type switch{K.Bat=>"Ice Bat",K.Knight=>"Frost Guard",K.Sailor=>(Array.IndexOf(patrol.Pack,m)%3) switch{1=>"Sailor Harpoon",2=>"Sailor Net",_=>"Sailor"},_=>m.Type.ToString()};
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
