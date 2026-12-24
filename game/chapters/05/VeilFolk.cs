using System;

// The Castle of the Veil. Auren paid for every room with one of his own memories.
static partial class Bestiary
{
    const string Velvet="1c1236 33225c 533a86 7a5cb0 ab92d8",Bonewhite="7a6a70 b0a29c dcd2c2 f6f0e0 ffffff";
    static partial void Keep()
    {
        Add("King's Guard",96,92,14,VeilGuard);
        Add("Binder",104,92,14,Binder);
        for(int i=0;i<3;i++){
            float size=i==0?1:i==1?.8f:.56f;
            Add("Unwritten"+(i==0?"":" "+(i+1)),92,92,i==2?6:10,(c,p)=>{c.Scale=size;Unwritten(c,p);});
        }
        Add("Horror",112,96,22,BehindTheWall);
    }
    // Everyone wears the same face. It has been crying gold.
    static void Mask(Clay c,float x,float y,float size,string eye)
    {
        c.Plate(Bonewhite,3,x-6*size,y-8*size,x+6*size,y-8*size,x+7*size,y-1*size,x+4*size,y+6*size,x+.5f*size,y+9*size,x-3*size,y+6*size,x-7*size,y-1*size);
        for(int d=-1;d<=1;d+=2){c.Dot(x+d*3*size-1,y-2,3,2,"120b1c");c.Dot(x+d*3*size+(d<0?-2:2),y-1,1,1,"120b1c");}
        if(eye!=""){c.Dot(x-3*size,y-2,1,1,eye);c.Dot(x+3*size,y-2,1,1,eye);}
        c.Dot(x-3*size-1,y+1,1,3,"e0a83a");
        c.Dot(x-1,y+4,3,1,"b02a3c");c.Dot(x+2,y+3,1,1,"b02a3c");c.Dot(x-2,y+3,1,1,"b02a3c");
    }
    static void VeilGuard(Clay c,Pose p)=>Guard(c,p,new("150e28 251a42 3a2a60 584484 8370b0",Velvet,1.05f,2),(x,y)=>{
        c.Ball(x-1,y,8,8.6f,"150e28 251a42 3a2a60 584484 8370b0",0,Fell);
        Mask(c,x+1.6f,y+.5f,.84f,p.Wind>0?"ff6a4a":"");
        for(int i=0;i<4;i++)c.Dot(x+.5f,y+11+i*5,1,3,"e0b04a");
    },null,(x,y,a)=>Sword(c,x,y,a,30,Steel,4));
    // It sews the masks on.
    static void Binder(Clay c,Pose p)
    {
        const string robe="2a0c1c 4c1630 7a2646 a8405c d87a84",thread="e8d088";
        float lean=-3*p.Wind+6*p.Hit,s=p.Step*1.5f,y=-40+p.Breath-p.Wind;
        // The far hand keeps the next mask ready.
        float mx=lean+18+5*p.Hit,my=-23+s-3*p.Wind;
        c.Tube(robe,Far,lean+6,y+10,3.6f,lean+12,y+17,3.4f,mx-5,my+2,2.8f);
        c.Plate(robe,2,(u,v)=>(int)MathF.Floor((u-lean*(-v)/40)*.36f+90)%3==0?-1:0,
            lean-8,y+7,lean+8,y+7,11-s*.4f,-12,14-s,-1,7-s,1,1,-1,-6-s,1,-14-s,-1,-11-s*.4f,-12);
        c.Ball(lean,y+8,9.4f,5.4f,robe,0,Fell);
        c.Plate(robe,2,lean-8,y+2,lean-3,y-13,lean+3,y-13,lean+10,y+2,lean+6,y+9,lean-5,y+9);
        c.Ball(lean+2,y,6,7.4f,"07040c 07040c 0c0714 120b1c 1a1028");
        if(p.Wind>0){c.Dot(lean+1,y-1,1,1,"ff6a4a");c.Dot(lean+5,y-1,1,1,"ff6a4a");}
        Mask(c,mx,my,.85f,"");
        for(int i=0;i<3;i++){c.Line(mx-6,my-4+i*4,mx-9-i%2*2,my-5+i*5,thread);c.Line(mx+6,my-4+i*4,mx+9+i%2,my-4+i*4,thread);}
        // A needle as long as an arm, and the thread that runs to the mask.
        float a=p.Hit>0?0:p.Wind>0?-1f-.7f*p.Wind:1.9f,hx=lean+(p.Hit>0?14:-13-3*p.Wind),hy=p.Hit>0?y+13:y+13-15*p.Wind,u=MathF.Cos(a),v=MathF.Sin(a);
        float ex=hx-u*6,ey=hy-v*6;
        for(int i=0;i<=24;i++){
            float t=i/24f;
            c.Dot(ex+(mx-ex)*t,ey+(my+4-ey)*t+MathF.Sin(t*MathF.PI)*(p.Hit>0?4:13+s),1,1,thread);
        }
        c.Spike("5a6a80 8a9cb0 c0d0d8 e8f2f2 ffffff",hx-u*6,hy-v*6,a,30,2.8f,4);
        c.Dot(ex,ey,1,1,"120b1c");
        c.Tube(robe,Fell,lean-7,y+10,3.8f,(lean-7+hx)/2-2,(y+10+hy)/2+4,3.6f,hx,hy,2.8f);
        c.Ball(hx,hy,2,2,Bonewhite);
    }
    // The years that Auren gave away. Only the outline is left, and the outline has gaps.
    static void Unwritten(Clay c,Pose p)
    {
        float lean=-3*p.Wind+7*p.Hit,s=p.Step*3,y=-42+p.Breath;
        // It is there only while it strikes.
        bool solid=p.Hit>0;
        string ink=solid?"ffffff":p.Wind>0?"ffe9c0":"cfc4dc",faint=solid?"d8c8f0":"8a7ca4";
        float walk=0;
        void Trace(params float[] q)
        {
            for(int k=0;k+3<q.Length;k+=2){
                float dx=q[k+2]-q[k],dy=q[k+3]-q[k+1],length=MathF.Sqrt(dx*dx+dy*dy)*c.Scale;
                for(float t=0;t<length;t+=.7f){
                    walk+=.7f;
                    if(!solid && (walk+p.Frame*1.5f)%8>5)continue;
                    float x=q[k]+dx*t/length,b=q[k+1]+dy*t/length;
                    c.Dot(x,b+1,2,2,faint);c.Dot(x,b,2,1,ink);
                }
            }
        }
        float[] circle=new float[34];
        for(int i=0;i<17;i++){float a=i*MathF.Tau/16-1.57f;circle[i*2]=lean+1+MathF.Cos(a)*6.5f;circle[i*2+1]=y+MathF.Sin(a)*7.5f;}
        if(solid){
            c.Tube(Velvet,Far,0,-15,6,lean,y+12,7.5f);c.Ball(lean+1,y,6,7,Velvet,0,Far);
        }
        Trace(circle);
        Trace(lean-7,y+10,lean+8,y+10,lean*.5f+7,-14,lean*.5f-7,-14,lean-7,y+10);
        Trace(-3,-13,-4-s,-1,-7-s,-1);Trace(4,-13,5+s+5*p.Hit,-1,9+s+5*p.Hit,-1);
        Trace(lean+8,y+11,lean+13,y+19,lean+12+4*p.Hit,y+26+s*.4f);
        if(solid)Trace(lean-7,y+11,lean+8,y+14,lean+25,y+13);
        else Trace(lean-7,y+11,lean-13+2*p.Wind,y+18-9*p.Wind,lean-13+5*p.Wind,y+26-31*p.Wind+s*.4f);
        // Pieces of it come away.
        for(int i=0;i<4;i++){
            float t=(p.Frame/8f+i*.25f)%1;
            c.Dot(lean-12+i*8+t*4,y-4-t*14,2,1,i%2==0?ink:faint);
        }
    }
    // It is what is behind the wallpaper. You never see all of it.
    static void BehindTheWall(Clay c,Pose p)
    {
        const string paper="2c1238 4a2058 6e347a 964e9c c884c4",arm="6a5878 9c88a8 cbb8d4 ece0f0 ffffff";
        float swell=1+.12f*p.Wind-.06f*p.Hit+p.Lift*.025f,wide=25*swell,tall=48*swell,lean=4*p.Hit;
        int Pattern(float u,float v)
        {
            // The print on the paper stretches over whatever pushes from the other side.
            float a=u*.16f/swell,b=v*.12f/swell+(int)MathF.Floor(a+90)%2*.5f;
            float x=(a+90)%1-.5f,y=(b+90)%1-.5f,q=Math.Abs(x)*1.5f+Math.Abs(y);
            float side=u/wide;
            return (q is >.3f and <.42f?1:0)+(side<-.55f?1:side>.5f?-1:0);
        }
        c.Plate(paper,2,Pattern,-wide-3,0,-wide*.98f,-tall*.45f,-wide*.72f+lean,-tall*.8f,-wide*.25f+lean,-tall,wide*.3f+lean,-tall*.98f,wide*.75f+lean,-tall*.76f,wide*.98f,-tall*.42f,wide+3,0);
        // A face presses against it.
        float fx=1+lean,fy=-tall*.66f;
        for(int d=-1;d<=1;d+=2){
            c.Ball(fx+d*8,fy,5.4f,2.8f+p.Wind,"1a0a24 2c1238 3c1a4a 4a2058 6e347a",d*.12f);
            if(p.Wind>0)c.Dot(fx+d*8,fy-1,2,2,"ff6a4a");
            c.Line(fx+d*3,fy-5,fx+d*13,fy-6-p.Lift,"c884c4");
        }
        float grin=3+2*p.Wind+4*p.Hit;
        for(int i=-12;i<=12;i++){float bend=fy+12-i*i*.045f;c.Dot(fx+i,bend,1,1+(int)(grin*(1-i*i/160f)*.8f),"1a0a24");c.Dot(fx+i,bend-1,1,1,"c884c4");}
        for(int i=0;i<3;i++)c.Line(-wide*.8f,-tall*.3f+i*5,-wide*.2f-i*3,-tall*.26f+i*5,"4a2058");
        // The tear, with its edges curled back.
        float tx=13+lean,ty=-15;
        c.Plate("050308 050308 0a0612 100a1c 1a1028",2,tx-7,ty+4,tx-5,ty-7,tx+2,ty-10,tx+8,ty-5,tx+7,ty+5,tx,ty+9);
        c.Plate(paper,4,tx-5,ty-7,tx-11,ty-10,tx-7,ty);c.Plate(paper,3,tx+8,ty-5,tx+15,ty-9,tx+7,ty+3);c.Plate(paper,4,tx,ty+9,tx-5,ty+13,tx+5,ty+7);
        // One pale arm feels its way out.
        float ex=tx+7-4*p.Wind+7*p.Hit,ey=ty-2-13*p.Wind,hx=tx+11-6*p.Wind+22*p.Hit,hy=ty+13-30*p.Wind-9*p.Hit+p.Step*1.5f;
        c.Tube(arm,(u,v)=>(u*9)%1<.16f?-1:0,tx,ty,2.8f,ex,ey,2.4f,hx,hy,2);
        for(int i=-2;i<=2;i++){
            float a=(p.Hit>0?.2f:p.Wind>0?-1.2f:1.3f)+i*.36f;
            c.Tube(arm,hx,hy,1.2f,hx+MathF.Cos(a)*5,hy+MathF.Sin(a)*5,1,hx+MathF.Cos(a-.25f)*10,hy+MathF.Sin(a-.25f)*10,.7f);
        }
    }
}

public partial class Room
{
    void VeilCreature(Foe foe,int index,RoyalTrial t)
    {
        string name=visit.Chamber.Enemy+(visit.Chamber.Enemy=="Unwritten" && index>0?" "+(index+1):"");
        float wind=foe.Attack>1.65f?Math.Clamp((2.7f-foe.Attack)/1.05f+.01f,0,1):0,hit=foe.Attack is >1.22f and <=1.65f?(foe.Attack-1.22f)/.43f:0;
        int side=(foe.Attack>1.22f?t.Aim[index].X>=0:foe.Enemy.X<=visit.Feet.X)?1:-1;
        Beast(name,foe,Pose.At(clock+index*.3f,wind,hit),side);
    }
}
