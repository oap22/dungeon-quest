using System;

static partial class Bestiary
{
    static int Wrap(float u,float v)=>(int)MathF.Floor((v*1.3f+MathF.Sin(u*3)*.25f)*3+30)%2==0?-1:0;
    static void Third()
    {
        Add("Eel",92,84,15,(c,p)=>Serpent(c,p,"132b40 1c4c5c 2a7a7c 55b09a b9ecc0","8f5a3a c98a4a eebc62 ffe39a fffbe0","fff59e",true));
        Add("Sand Wraith",92,84,12,Wraith);
        Add("Mummy",92,80,12,(c,p)=>Bound(c,p,false));
        Add("Tidebound",92,80,13,(c,p)=>Bound(c,p,true));
        Add("Frostling",84,72,14,Frostling);
        Add("Winter Knight",96,92,15,(c,p)=>Guard(c,p,new(Night,"24355c 3b5a86 6189ad 9cc3d6 e6fbff",1.15f,2),(x,y)=>{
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
    // A body that rises from its own pool. The fins open before a bite.
    static void Serpent(Clay c,Pose p,string skin,string belly,string eye,bool lure)
    {
        float lean=-6*p.Wind+13*p.Hit,sway=p.Step*2,rise=4*p.Wind-9*p.Hit,hx=9+lean,hy=-37-rise+p.Breath*2;
        if(belly==Brass){
            // A land snake rests on two coils.
            c.Tube(skin,Bands,-19,-4,3,-4,-7,4.5f,13,-5,4);c.Tube(skin,Bands,14,-5,4.5f,0,-3,5,-16,-3.5f,4.5f);
        }else for(int i=0;i<2;i++)c.Ball(-1,-1.5f,17-i*5,4-i,i==0?"16324a 22566e 347f92 6ab7bf c5f3ec":skin,0,Far);
        c.Tube(skin,Bands,-19,-3,1.5f,-24,-12-sway,2.6f,-19,-17-sway,1);
        c.Plate(belly,2,-22,-13-sway,-32,-19-sway*2,-27,-10-sway);
        float mx=-8+lean*.3f-sway,my=-20-rise*.5f;
        c.Plate(belly,2,(u,v)=>(int)MathF.Floor(v*.5f+90)%2==0?-1:0,mx-4,my-9,mx-15-3*p.Wind,my-14-3*p.Wind,mx-13,my-3,mx-16,my+4,mx-5,my+8);
        c.Tube(skin,(u,v)=>v>.35f?1:(int)MathF.Floor(u*14)%2==0?-1:0,3,-3,8,-7+lean*.1f-sway,-13,8,mx,my-5,7,hx-6,hy+3,6);
        for(int i=0;i<5;i++)c.Dot(-1-i*1.6f+lean*.1f,-7-i*4-rise*.1f*i,4,1,belly.Split(' ')[3]);
        float jaw=2+3*p.Wind+6*p.Hit;
        c.Tube(skin,hx,hy+4,4,hx+11,hy+4+jaw,2);
        if(p.Wind>0||p.Hit>0){
            c.Plate("2a0e1d 4a1830 7a2a44 a8485a d67a78",1,hx+2,hy+2,hx+14,hy+1,hx+12,hy+2+jaw);
            for(int i=0;i<3;i++)c.Dot(hx+6+i*3,hy+1+jaw,1,2,"fff5d3");
        }
        for(int d=0;d<2;d++)c.Plate(belly,2-d,hx-5,hy-1+d*3,hx-15-4*p.Wind,hy-9+d*9,hx-13-2*p.Wind,hy+1+d*9,hx-3,hy+5);
        c.Ball(hx,hy,8,6.5f,skin,.1f);
        c.Tube(skin,hx+3,hy-1,4.8f,hx+13,hy,2.8f);
        for(int i=0;i<4;i++)c.Dot(hx+6+i*3,hy+3,1,2+i%2,"fff5d3");
        c.Dot(hx+14,hy-2,1,1,"0f1424");
        c.Eye(hx+3,hy-2,eye);
        if(lure){
            float lx=hx+14+3*p.Hit,ly=hy-13+p.Step*1.5f;
            c.Tube(skin,hx,hy-6,1.5f,hx+7,hy-15,1,lx,ly,.8f);
            c.Ball(lx+1,ly+2,3.2f,3.2f,"a8542a e0903c ffc75c ffeb9c ffffe8");
        }else for(int i=0;i<4;i++)c.Spike(belly,hx-6+i*3,hy-4,-2.3f+i*.25f,9-i,3.6f);
        Horns(c,p,hx-1,hy-4);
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
    // Bandaged kings reach with both hands. The drowned wear a diving cage and drag a chain.
    static void Bound(Clay c,Pose p,bool drowned)
    {
        string cloth=drowned?Teal:Linen,flesh=drowned?Skin:"2f2233 4a3440 6e4c4a 946b56 b98f6c";
        float lean=-3*p.Wind+7*p.Hit,sink=2*p.Wind+p.Breath,chest=-22+sink,neck=-34+sink;
        void Leg(int d)
        {
            float foot=d*5+d*-p.Step*3+(d>0?6:-4)*p.Hit,up=Math.Max(0,-p.Lift*d);
            c.Tube(cloth,d>0?Far:Wrap,d*3,-13,3.8f,(d*3+foot)/2+1,-8-up,3.4f,foot,-3-up,3);
            c.Ball(foot+1.5f,-2-up,4.2f,2.5f,drowned?Rust:cloth,0,d>0?Far:Wrap);
        }
        void Arm(int d)
        {
            float sx=lean+d*7,sy=chest-5,hx=sx+7+(d>0?4:1)-9*p.Wind+(d>0?5:12)*p.Hit,hy=sy+6-14*p.Wind+p.Step*d-2*p.Hit;
            c.Tube(cloth,d>0?Far:Wrap,sx,sy,3.4f,(sx+hx)/2-1,(sy+hy)/2+3,3,hx,hy,2.6f);
            c.Ball(hx+1,hy,2.8f,2.5f,flesh);
            for(int i=0;i<3;i++)c.Line(hx+3,hy-1+i*1.5f,hx+5,hy+i*2,flesh.Split(' ')[3]);
            c.Plate(cloth,2,hx-4,hy+2,hx,hy+2,hx-2-p.Step,hy+11,hx-4-p.Step,hy+9);
        }
        Leg(1);Arm(1);Leg(-1);
        c.Ball(lean*.5f,chest,8.5f,10.5f,cloth,.12f,Wrap);
        if(drowned){
            c.Tube(Rust,(u,v)=>(int)MathF.Floor(u*12)%2==0?-1:1,lean-8,chest-6,1.8f,lean+1,chest+3,2,lean+8,chest+5,1.8f);
            for(int i=0;i<5;i++)c.Ball(-9-i*2.5f,chest+6+i*3.4f+(i>3?0:p.Step*.4f),2.2f,1.8f,Steel);
            c.Ball(-20,-4,4.5f,4,Rust);
            c.Ball(lean+1,neck,7,7.5f,Skin);
            c.Ball(lean-1,neck+5,7,3,"16322e 23524a 38755a 66a06a b4d088",0,Fell);
        }else{
            c.Ball(lean+.5f,chest-6,8,4,Brass,.1f,(u,v)=>(int)MathF.Floor(u*5+20)%2==0?-1:0);
            c.Ball(lean+2,chest-5,2,2,"1d3f5c 2c6d8c 4aa6b8 92dcd8 eaffff");
            c.Plate(Brass,2,lean-2,chest+6,lean+5,chest+6,lean+4,chest+16,lean-1,chest+15);
            c.Ball(lean+1,neck,7.5f,8,cloth,0,Wrap);
            c.Plate(cloth,2,lean-6,neck-1,lean-14-p.Step*2,neck+4+p.Step,lean-13-p.Step*2,neck+7,lean-6,neck+3);
        }
        c.Dot(lean-1,neck-2,9,4,"170e1b");
        c.Dot(lean+1,neck-1,2,2,p.Rank==0?"ffe27a":"ff7a90");c.Dot(lean+6,neck-1,2,2,p.Rank==0?"ffe27a":"ff7a90");
        if(drowned){
            // Bars stand in front of the face, so the eyes stay between them.
            c.Tube(Brass,lean-8,neck+7,1.6f,lean+1,neck+9,1.8f,lean+10,neck+7,1.6f);
            foreach(int i in new[]{-6,4,10})c.Tube(Brass,lean+1,neck-10,1.1f,lean+i,neck-3,1,lean+i,neck+7,1);
            c.Ball(lean+1,neck-10,3,2.2f,Brass);
        }else{
            c.Tube(Brass,lean-7,neck-5,1.5f,lean+1,neck-7,1.7f,lean+9,neck-5,1.5f);
            c.Spike(Brass,lean+4,neck-6,-1.3f,7,3);
        }
        Horns(c,p,lean+1,neck-7);
        Arm(-1);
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
