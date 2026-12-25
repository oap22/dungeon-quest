using System;

static partial class Bestiary
{
    static int Wrap(float u,float v)=>(int)MathF.Floor((v*1.3f+MathF.Sin(u*3)*.25f)*3+30)%2==0?-1:0;
    static partial void Third()
    {
        Add("Eel",120,84,20,FogEel);
        Add("Sand Wraith",100,92,14,Mason);
        // The ghost ship keeps its hooded ghosts.
        Add("Shade",92,84,12,Wraith);
        Add("Mummy",100,84,12,Named);
        Add("Tidebound",100,84,20,Tidebound);
        Leaning();
        FoldedKing();
        Add("Frostling",84,72,14,Frostling);
        Add("Winter Knight",136,92,15,(c,p)=>Guard(c,p,new(Night,"24355c 3b5a86 6189ad 9cc3d6 e6fbff",1.15f,2),(x,y)=>{
            c.Plate("3a1530 6c2342 a03850 d0625c f2a27c",2,x-6,y-7,x-18,y-8-p.Step*2,x-17,y-2-p.Step,x-7,y);
            for(int i=0;i<3;i++)c.Spike(Ice,x-4+i*4,y-5,-2.1f+i*.45f,13-i%2*3,4.5f);
            c.Ball(x,y,7.5f,8,"24355c 3b5a86 6189ad 9cc3d6 e6fbff");
            c.Plate(Ice,3,x+2,y-7,x+5,y-6,x+5,y+7,x+2,y+8);
            Slit(c,x,y,p.Wind>0?"fffbd2":p.Rank==0?"9ff2ff":"ff6090");
            Horns(c,p,x,y-5);
        },(x,y)=>{
            c.Plate(Steel,2,x-6,y-9,x+6,y-9,x+6,y+2,x,y+11,x-6,y+2);
            c.Plate(Ice,3,x-1,y-6,x+3,y-1,x+1,y+6,x-3,y);
        },(x,y,a)=>{
            float u=MathF.Cos(a),v=MathF.Sin(a);
            c.Tube(Wood,x-u*14,y-v*14,1.4f,x+u*20,y+v*20,1.4f);
            c.Spike(Ice,x+u*16,y+v*16,a,18,7,3);
            c.Spike(Ice,x+u*17,y+v*17,a+2.2f,7,3.5f,2);c.Spike(Ice,x+u*17,y+v*17,a-2.2f,7,3.5f,3);
        }));
    }
    static void Wraith(Clay c,Pose p)
    {
        const string robe="35182e 5c2838 8c3f42 c06a4c eda768",sand="6a4238 9a6844 c99a58 eac980 fff0ba";
        float lean=-4*p.Wind+7*p.Hit,y=-36+p.Breath*2-3*p.Wind,sway=p.Step*3;
        // Sand turns below a robe that never quite touches the floor.
        for(int i=0;i<4;i++){
            float w=5+i*3.2f,h=-3-i*4;
            c.Ball(MathF.Sin(i*1.4f+p.Frame*MathF.Tau/8)*3,h,w,2.6f,sand,.1f,(u,v)=>(int)MathF.Floor(u*4+i+p.Frame*.5f+20)%3==0?-1:0);
        }
        void Arm(int d)
        {
            float sx=lean+d*7,sy=y+9,hx=sx+d*(8+3*p.Wind)+(p.Hit>0?d>0?9:20:2),hy=sy+9-21*p.Wind-8*p.Hit+p.Step*d;
            c.Tube(robe,d>0?Far:Fell,sx,sy,3.6f,(sx+hx)/2,(sy+hy)/2+3,4,hx,hy,4.6f);
            for(int i=-1;i<=1;i++)c.Spike(Bone,hx,hy,(p.Hit>0?.15f:p.Wind>0?-1.4f:1.3f)+i*.42f,9,2.6f);
        }
        Arm(1);
        c.Plate(robe,2,(u,v)=>(int)MathF.Floor((u-lean*(v+36)/-30f)*.33f+MathF.Sin(v*.2f)+40)%3==0?-1:0,
            lean-9,y+6,lean+9,y+6,12+sway*.4f,-13,8+sway,-7,5+sway,-12,sway,-4,-4+sway,-12,-9+sway,-6,-13+sway*.4f,-14);
        c.Ball(lean,y+8,10,6,robe,0,Fell);
        c.Plate(robe,2,lean-8,y+4,lean-15-sway*.5f,y-4,lean-6,y-8);
        c.Ball(lean,y,9,10,robe,.12f);
        c.Ball(lean+3,y+1,6,7,"150b18 20101f 2f1726 45212f 5f303a");
        c.Tube(Brass,lean-3,y-8,1.2f,lean+5,y-8,1.6f,lean+10,y-3,1);
        c.Eye(lean+1,y+1,p.Rank==0?"ffe27a":"ff7a90");c.Eye(lean+6,y+1,p.Rank==0?"ffe27a":"ff7a90");
        c.Ball(lean+4,y+12,2.5f,2.5f,Brass);
        Horns(c,p,lean+1,y-7);
        Arm(-1);
        if(p.Hit>0)for(int i=0;i<16;i++)c.Dot(lean+8+i*13%30,y+i*7%26,3,1,i%2==0?"f0c878":"b98548");
    }
    static void Frostling(Clay c,Pose p)
    {
        const string hide="223a63 38639a 5f93bd 9cc9dc e8fbff";
        float lean=-3*p.Wind+7*p.Hit,sink=4*p.Wind-3*p.Hit+p.Breath,y=-15+sink;
        for(int i=0;i<6;i++)c.Spike(Ice,lean*.4f-8+i*3,y-2,-2.6f+i*.33f,18+(i%2)*7+4*p.Wind,5.5f,i%2==0?2:3);
        for(int d=1;d>=-1;d-=2){
            float foot=d*7+p.Step*2*d+(d>0?5:-2)*p.Hit;
            c.Tube(hide,d>0?Far:null,d*4+lean*.3f,y+4,3.6f,foot-d,-6,3,foot,-3,2.6f);
            c.Ball(foot+1,-2,4.4f,2.4f,hide,0,d>0?Far:null);
        }
        void Arm(int d)
        {
            float sx=lean+d*8,sy=y-2,hx=sx+d*6+(d>0?6:16)*p.Hit,hy=sy+9-20*p.Wind-9*p.Hit;
            c.Tube(hide,d>0?Far:null,sx,sy,2.8f,(sx+hx)/2+d*2,(sy+hy)/2,2.4f,hx,hy,2.6f);
            for(int i=-1;i<=1;i++)c.Spike(Ice,hx,hy,(p.Hit>0?.2f:p.Wind>0?-1.5f:1.4f)+i*.45f,8,3);
        }
        Arm(1);
        c.Ball(lean*.5f,y+1,9,8.5f,hide,0,(u,v)=>u+v>.5f?-1:0);
        c.Ball(lean+2,y-7,8.5f,7,hide,.1f);
        c.Plate(hide,2,lean-5,y-8,lean-16,y-13-p.Step,lean-6,y-3);
        c.Plate(hide,3,lean+8,y-10,lean+16,y-15-p.Step,lean+10,y-5);
        c.Eye(lean+1,y-7,p.Rank==0?"fff59e":"ff7a90");c.Eye(lean+7,y-7,p.Rank==0?"fff59e":"ff7a90");
        c.Dot(lean+2,y-3,7,p.Hit>0?4:2,"14223f");
        for(int i=0;i<3;i++)c.Dot(lean+3+i*2,y-3,1,2,"f4ffff");
        for(int i=0;i<3;i++)c.Spike(Ice,lean-2+i*4,y-12,-1.8f+i*.28f,8+(i==1?4:0),4.5f);
        Horns(c,p,lean+2,y-12);
        Arm(-1);
    }
}

public partial class Room
{
    void ThirdCreature(Foe f,int tier)
    {
        float wind=f.Attack>.72f?Math.Clamp((1.35f-f.Attack)/.6f,0,1):0,hit=f.Attack is >.3f and <=.72f?(f.Attack-.3f)/.42f:0;
        string name=Bestiary.All.ContainsKey(visit.Chamber.Enemy)?visit.Chamber.Enemy:"Mummy";
        Beast(name,f,Pose.At(clock,wind,hit,tier),f.Enemy.X<=visit.Feet.X?1:-1);
    }
}
