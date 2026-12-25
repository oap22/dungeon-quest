using Godot;
using System;
using V=System.Numerics.Vector2;

static partial class Bestiary
{
    /// <summary>What the coat does: hands on its hips, arms open below the star, or an empty heap of cloth.</summary>
    internal const int Waits=0,Draws=32,Empty=64;
    /// <summary>The state of a weapon: whole, cracked while it is stuck in the floor, or broken.</summary>
    internal const int Whole=0,Splits=1,Broken=2;
    internal const int ArmTurns=48;
    const string CoatInk="0c0a18 24223c 3c3a5a 5c5c80 8c90b0",CoatFar="080712 181630 2a2846 424262 666a8c",CoatBraid="4a2a10 8c5c20 c8963c f0cc70 fff6cc",Ruff="4a4460 8c86a4 c8c2d4 f0ecf0 ffffff",
        CoatLining="1a040e 3a0a1c 64162c 902c40 b85060",GloveBone="3a3448 8a8296 c4bcc4 ece6e0 ffffff",OrbitSteel="1e2436 4a5670 8494ac c4d2e0 ffffff",Shaft="22100c 4c2a18 7c4a28 a86e3c d09c5c",NoNeck="010104 030308 05050e 080818 0c0c24";
    static void Castellans()
    {
        All["Castellan coat"]=new(220,190,150,16,CastellanCoat);
        foreach(string arm in new[]{"spear","axe","shield"})All["Castellan "+arm]=new(150,150,75,4,(c,p)=>CastellanArm(c,p,arm));
    }
    /// <summary>A very tall coat that stands by itself. There is no one in it.</summary>
    static void CastellanCoat(Clay c,Pose p)
    {
        int state=p.Rank/32*32;
        float s=p.Step,w=p.Wind,h=p.Hit,breath=p.Breath;
        if(state==Empty){CoatHeap(c,p);return;}
        bool draws=state==Draws;
        float lift=draws?4+s:0,lean=-3*w+4*h,top=-84-lift-breath*.6f,cx=lean;
        // The dark red lining, seen below the hem.
        c.Plate(CoatLining,1,(u,v)=>(int)(u*.5f+40)%3==0?1:0,-31,-16-lift,31,-16-lift,33+s,-3-lift,20,-1-lift,0,-3-lift,-20,-1-lift,-33+s,-3-lift);
        Sleeve(1);
        // Eight heavy folds. Each one has its own light and its own torn end.
        for(int pass=0;pass<2;pass++)for(int i=0;i<8;i++){
            if((i%2==0)!=(pass==0))continue;
            float k=i-3.5f,x0=cx+k*4.6f,x1=k*8.9f+s*(.5f+.2f*k)+(draws?k*2.2f:0),mid=cx*.6f+k*6.1f,hem=-5-lift+(i*i%3)*2-(draws?Math.Abs(k)*2.2f:0)+(i%2==0?s*.6f:-s*.6f);
            int number=i;
            Func<float,float,int> cloth=(u,v)=>{
                float t=(v-top)/(hem-top),along=x0+(x1-x0)*t,off=(u-along)/(2.6f+2.4f*t);
                int tone=off<-.55f?1:off>.45f?-1:0;
                // A woven pattern of small crowns, in the same colour as the cloth.
                int mx=((int)MathF.Floor(u-along)+60)%6,my=((int)v+400+number*4)%9;
                if(tone==0&&(my==0&&mx%2==0||my==1&&mx<5||my==2&&mx is >0 and <4))tone=1;
                return tone;
            };
            c.Plate(pass==0?CoatFar:CoatInk,2,cloth,x0-3,top+4,x0+3,top+4,mid+4.4f,-52-lift*.6f,x1+5.4f,hem-3,x1+3.2f,hem+2,x1+1,hem-2,x1-1.4f,hem+4,x1-3.6f,hem-1,x1-5.6f,hem+1,mid-4.4f,-52-lift*.6f);
            for(int n=0;n<2;n++)c.Line(x1-3+n*5,hem+1,x1-3+n*5+s*.7f,hem+5+(i+n)%3,n==0?"3c3a5a":"24223c");
        }
        // The gold band down the front, with a border, buttons and small crowns.
        c.Plate(CoatBraid,2,(u,v)=>{
            float t=(v-top)/-top,mid=cx*(1-t)+s*.3f*t,off=u-mid;
            int row=((int)v+400)%12;
            if(Math.Abs(off)>3.4f+1.4f*t)return 1;
            if(Math.Abs(off)>2.4f+1.4f*t)return -1;
            if(row==1&&Math.Abs(off)<2.6f)return 1;
            if(row is 2 or 3&&(int)Math.Abs(off)%2==0)return 2;
            if(row==4&&Math.Abs(off)<2.6f)return -1;
            return off<-1?1:0;
        },cx-4,top+3,cx+4,top+3,6.4f+s*.3f,-10-lift,s*.3f,-5-lift,-6.4f+s*.3f,-10-lift);
        for(int i=0;i<6;i++){float y=top+17+i*11.5f,x=cx*(1-i*.16f)+7+i*.5f;c.Ball(x,y,1.5f,1.5f,CoatBraid);c.Line(x+1,y,x+4,y-1,"c8963c");c.Ball(x-14-i,y,1.5f,1.5f,CoatBraid);c.Line(x-15-i,y,x-18-i,y-1,"c8963c");}
        // The shoulders are wide and stiff. Gold plates sit on them.
        c.Tube(CoatInk,(u,v)=>v<-.6f?1:0,cx-20,top+8,7,cx-9,top+3,8,cx,top+2,7.4f,cx+9,top+3,8,cx+20,top+8,7);
        Epaulette(1);
        // The chain of the office, and the seal of a king who does not come.
        for(int i=-7;i<=7;i++){float t=i/7f;c.Ball(cx+t*15,top+22-15*t*t,1.6f,1.5f,CoatBraid);}
        c.Ball(cx,top+26,4.4f,4.6f,CoatBraid);c.Ball(cx,top+26,2.7f,2.9f,CoatLining);c.Line(cx-1,top+24,cx-1,top+26,"ffffff");
        // The belt and the keys of every room in the castle.
        float belt=-47-lift*.6f;
        c.Tube(CoatLining,(u,v)=>v<-.3f?1:0,cx*.5f-26,belt-1,2.2f,cx*.5f,belt+2,2.4f,cx*.5f+26,belt-1,2.2f);
        c.Ball(cx*.5f-14,belt+4,3.2f,3.2f,CoatBraid);c.Ball(cx*.5f-14,belt+4,1.7f,1.7f,CoatInk);
        for(int i=0;i<4;i++){
            float x=cx*.5f-18+i*2.8f+s*(.4f+.2f*i),y=belt+7,l=8+i*5%7;
            string ink=i%2==0?"c4d2e0":"f0cc70";
            c.Line(x+(1.5f-i)*.8f,y,x,y+l,ink);c.Line(x+1+(1.5f-i)*.8f,y,x+1,y+l,"4a5670");c.Dot(x+1,y+l-1,3,1,ink);c.Dot(x+1,y+l-3,2,1,ink);
        }
        Collar(c,cx,top,s);
        Sleeve(-1);
        Epaulette(-1);

        void Epaulette(int d)
        {
            c.Ball(cx+d*20,top+5,7.4f,4.2f,CoatBraid,d*.35f,(u,v)=>(int)((u+2)*7)%3==0?-1:0);
            for(int i=-3;i<=3;i++){float x=cx+d*20+i*2.1f;c.Line(x,top+8,x+s*.4f,top+13+(i&1),i%2==0?"f0cc70":"8c5c20");}
        }
        void Sleeve(int d)
        {
            float ox=cx+d*21,oy=top+9,ex,ey,hx,hy,turn;
            if(draws)(ex,ey,hx,hy,turn)=(cx+d*(39+s),top+3-s,cx+d*(35+s),top-24-2*s,-MathF.PI/2);
            else if(d<0&&h>0)(ex,ey,hx,hy,turn)=(cx-4,top+17,cx+30,top+16,0);
            else if(d<0&&w>0)(ex,ey,hx,hy,turn)=(cx-37-3*w,top+6-8*w,cx-29+2*w,top-13-12*w,-1.4f);
            else if(d>0&&(w>0||h>0))(ex,ey,hx,hy,turn)=(cx+39,top+24,cx+34,top+45,1.8f);
            else(ex,ey,hx,hy,turn)=(cx+d*(39+breath*.5f),top+25,cx+d*25,top+41,d>0?2.6f:.54f);
            string cloth=d>0?CoatFar:CoatInk;
            int Folds(float u,float v)=>(int)(u*23)%5==0?-1:v<-.45f?1:0;
            c.Tube(cloth,Folds,ox,oy,6.6f,ex,ey,5.6f,hx,hy,5.8f);
            float ax=MathF.Cos(turn),ay=MathF.Sin(turn);
            // The sleeve hangs open. A cuff of lace and gold holds the hand.
            c.Tube(CoatBraid,(u,v)=>(int)(v*4+8)%2==0?1:-1,hx-ax*1.5f,hy-ay*1.5f,6.2f,hx+ax*1.8f,hy+ay*1.8f,6.4f);
            for(int i=-2;i<=2;i++)c.Ball(hx+ax*3.6f-ay*i*2.5f,hy+ay*3.6f+ax*i*2.5f,1.9f,1.8f,Ruff);
            float px=hx+ax*7,py=hy+ay*7;
            c.Ball(px,py,3.2f,2.8f,GloveBone,turn);
            for(int i=0;i<4;i++){
                float spread=(i-1.5f)*(w>0&&d<0||draws?.34f:.2f),a=turn+spread,l=6.5f+(i is 1 or 2?2.5f:0),kx=px+MathF.Cos(a)*(2+l*.5f),ky=py+MathF.Sin(a)*(2+l*.5f),bend=a+(draws?-.2f*d:d*.5f);
                c.Tube(GloveBone,px+MathF.Cos(a)*2,py+MathF.Sin(a)*2,1.2f,kx,ky,1.2f,kx+MathF.Cos(bend)*l*.6f,ky+MathF.Sin(bend)*l*.6f,.6f);
            }
        }
    }
    static void Collar(Clay c,float x,float top,float s)
    {
        // The back of the ruff, the hole where a neck should be, and the front of the ruff.
        for(int i=0;i<9;i++){float a=-MathF.PI+i*MathF.PI/8;c.Ball(x+11.5f*MathF.Cos(a),top-3+5*MathF.Sin(a),3.1f,3.9f,Ruff,0,(u,v)=>u>.3f?-1:0);}
        c.Ball(x,top-3,9.6f,4.4f,NoNeck);
        c.Dot(x-4,top-4,1,1,"b8a8ff");c.Dot(x+3,top-5,1,1,"ffffff");c.Dot(x+5,top-2,1,1,"8ab0e8");c.Dot(x-1,top-2,1,1,"f4b0dc");
        for(int i=0;i<11;i++){float a=i*MathF.PI/10;c.Ball(x+12.4f*MathF.Cos(a),top-1.5f+5.6f*MathF.Sin(a)+(i%2==0?s*.3f:0),2.7f,3.8f,Ruff,0,(u,v)=>u>.25f?-2:u>-.1f?-1:0);}
    }
    static void CoatHeap(Clay c,Pose p)
    {
        float s=p.Step*.4f;
        c.Plate(CoatLining,1,(u,v)=>(int)(u*.5f+60)%4==0?1:0,-44,-3,-30,-11,34,-9,46,-2,30,3,-32,4);
        (float X,float Y,float R,float U,float W)[] folds={(-40,-4,5,-14,-9),(38,-3,5,12,-8),(-30,0,5,2,-4),(26,1,5,0,-6),(-26,-10,6,20,-11),(-14,-3,5,24,1)};
        foreach(var f in folds)c.Tube(f.X<0?CoatInk:CoatFar,(u,v)=>v<-.5f?1:(int)(u*17)%4==0?-1:0,f.X,f.Y,f.R,(f.X+f.U)/2,(f.Y+f.W)/2-3,f.R+2.4f,f.U,f.W,f.R);
        c.Tube(CoatBraid,(u,v)=>Math.Abs(v)>.55f?1:(int)(u*19)%3==0?1:0,-8,-12,3.4f,2,-6,3.8f,-6,1,3.4f,14,4,2.8f);
        c.Tube(CoatInk,(u,v)=>v<-.5f?1:0,-18,-13,6,0,-17,7,16,-12,6);
        foreach(int d in new[]{-1,1}){c.Ball(d*21,-13+(d>0?3:0),7,4,CoatBraid,d*.7f,(u,v)=>(int)((u+2)*7)%3==0?-1:0);
            float x=d*47,y=2;c.Tube(d<0?CoatInk:CoatFar,(u,v)=>(int)(u*13)%4==0?-1:v<-.4f?1:0,d*24,-9,6,d*36,-3,5.4f,x-d*4,0,5);
            for(int i=-1;i<=1;i++)c.Ball(x,y-1+i*2.4f,1.9f,1.8f,Ruff);
            for(int i=0;i<4;i++)c.Tube(GloveBone,x+d*2,y-2+i*1.4f,1.2f,x+d*7,y-3+i*2.2f,1.1f,x+d*11,y-1+i*2.2f,.6f);}
        Collar(c,-2,-19,s);
        for(int i=0;i<3;i++){float x=22+i*6,y=5+i%2*2;c.Line(x,y,x+8,y+1,i%2==0?"c4d2e0":"f0cc70");c.Line(x,y+1,x+8,y+2,"4a5670");c.Dot(x+7,y+2,1,2,"c4d2e0");}
        c.Ball(21,5,2.6f,2.4f,CoatBraid);
    }
    /// <summary>One weapon around its own middle. The low part of the rank is the turn, and the rest is its state.</summary>
    static void CastellanArm(Clay c,Pose p,string arm)
    {
        int state=p.Rank/ArmTurns;
        float a=p.Rank%ArmTurns*MathF.Tau/ArmTurns,cos=MathF.Cos(a),sin=MathF.Sin(a);
        V At(float x,float y)=>new(x*cos-y*sin,x*sin+y*cos);
        float[] Turn(params float[] q){var o=new float[q.Length];for(int i=0;i<q.Length;i+=2){var v=At(q[i],q[i+1]);o[i]=v.X;o[i+1]=v.Y;}return o;}
        void Rod(string ramp,float r,params float[] xs){for(int i=0;i+1<xs.Length;i++){var u=At(xs[i],0);var v=At(xs[i+1],0);c.Tube(ramp,(t,z)=>(int)(t*9)%3==0?-1:0,u.X,u.Y,r,v.X,v.Y,r);}}
        void Knob(float x,float y,float r,string ramp){var v=At(x,y);c.Ball(v.X,v.Y,r,r,ramp);}
        void Edge(float x,float y,float u,float v,string ink){var q=At(x,y);var r=At(u,v);c.Line(q.X,q.Y,r.X,r.Y,ink);}
        // The light comes from above, whatever way the weapon turns.
        int Lit(float u,float v){float z=-u*sin+v*cos;float side=z*cos;return Math.Abs(z)<.7f?1:side<0?1:-1;}
        if(arm=="spear"){
            Rod(Shaft,2.1f,-50,-22,4);Rod(Shaft,2.1f,4,31);
            for(int i=0;i<5;i++)Knob(-14+i*3,0,2.7f,i%2==0?CoatLining:CoatBraid);
            c.Plate(OrbitSteel,2,Lit,Turn(-50,-2.4f,-61,0,-50,2.4f));
            for(int d=-1;d<=1;d+=2)c.Plate(OrbitSteel,2,Lit,Turn(31,d*2,29,d*11,35,d*6,40,d*3));
            c.Plate(OrbitSteel,2,Lit,Turn(33,-3,45,-7,68,0,45,7,33,3));
            Knob(32,0,4,CoatBraid);Edge(38,0,60,0,"ffffff");
            // Two torn ribbons with the seal of the house.
            var k=At(26,0);for(int i=0;i<2;i++)c.Tube(CoatLining,k.X,k.Y,1.8f,k.X-5-i*4,k.Y+9,2,k.X-3-i*7,k.Y+17-i*4,.8f);
        }else if(arm=="axe"){
            Rod(Shaft,2.5f,-46,-20,4);Rod(Shaft,2.5f,4,42);
            for(int i=0;i<4;i++)Knob(-38+i*3.4f,0,3,i%2==0?CoatLining:CoatBraid);
            Knob(-48,0,3.6f,CoatBraid);c.Plate(OrbitSteel,2,Lit,Turn(41,-2.6f,54,0,41,2.6f));
            c.Plate(OrbitSteel,2,(u,v)=>{float x=u*cos+v*sin,y=-u*sin+v*cos;float d=MathF.Sqrt((x-26)*(x-26)*.8f+(y+6)*(y+6));return d>26?2:d>23.5f?-1:((int)(x*1.3f)+(int)(y*.7f))%7==0?-1:0;},Turn(18,-2,12,-15,5,-27,16,-31,28,-32,40,-29,48,-23,39,-13,34,-2));
            c.Plate(OrbitSteel,2,Lit,Turn(20,2,17,12,26,20,33,11,32,2));
            c.Ball(At(26,-13).X,At(26,-13).Y,4.6f,4.6f,CoatBraid);c.Ball(At(26,-13).X,At(26,-13).Y,2.4f,2.4f,NoNeck);
            Knob(26,0,4.4f,CoatBraid);
        }else{
            float[] rim=Turn(-22,-24,0,-28,22,-24,23,4,16,20,0,33,-16,20,-23,4),face=Turn(-18.5f,-20.5f,0,-24,18.5f,-20.5f,19.3f,3.4f,13.5f,17.6f,0,28.6f,-13.5f,17.6f,-19.3f,3.4f);
            c.Plate(CoatBraid,2,(u,v)=>u-v*-1<0?1:0,rim);
            c.Plate(OrbitSteel,2,(u,v)=>{float x=u*cos+v*sin,y=-u*sin+v*cos;if(Math.Abs(x)<4.4f)return -2;int t=x<0?1:0;return ((int)(x+60)+(int)(y+60))%8==0?t-1:u+v*.6f is >-15 and <-11?2:t;},face);
            c.Plate(CoatBraid,2,(u,v)=>{float x=u*cos+v*sin,y=-u*sin+v*cos;return Math.Abs(x)>2.6f?-1:((int)y+60)%6==0?-1:((int)y+60)%6==1?1:0;},Turn(-4,-22,4,-22,4,24,0,28,-4,24));
            for(int i=0;i<6;i++){float t=i*MathF.Tau/6;Knob(20.5f*MathF.Cos(t+.5f),22*MathF.Sin(t+.5f),1.5f,CoatBraid);}
            Knob(0,-2,7.4f,CoatBraid);Knob(0,-2,5,NoNeck);
            var o=At(0,-2);c.Dot(o.X-2,o.Y-1,1,1,"ffffff");c.Dot(o.X+1,o.Y+1,1,1,"f4b0dc");c.Dot(o.X+1,o.Y-3,1,1,"b8a8ff");
        }
        if(state==Splits)for(int i=0;i<4;i++){
            float x=arm=="shield"?0:arm=="axe"?22+i*2:12+i*13,y=arm=="shield"?-2:arm=="axe"?-12-i*2:0,t=i*1.7f+.6f,far=arm=="spear"?2.4f:6;
            for(int n=0;n<3;n++){float u=x+MathF.Cos(t)*(far+n%2*2),v=y+MathF.Sin(t)*(far+n%2*2);Edge(x,y,u,v,"ffffff");Edge(x+.8f,y+.8f,u+.8f,v+.8f,"f46cb4");x=u;y=v;t+=n%2==0?.8f:-.8f;}
        }
    }
}

// The Castellan: an empty coat under a black star, with three weapons for planets.
public partial class Room
{
    /// <summary>The middle of the star stands this far above the foot of the coat.</summary>
    internal const float StarHigh=112;
    /// <summary>The coat. The star is drawn apart, with <see cref="BlackStar"/>.</summary>
    void DrawCastellan(V at,int side,Pose pose,bool hurt=false)
    {
        var kind=Bestiary.All["Castellan coat"];
        var body=Model("Castellan coat",pose,side).Body;
        if(hurt)body=Flash(body);
        frame.Contact((int)at.X,(int)at.Y,44,10,.62f);
        frame.BlendRect(body,new(0,0,kind.Width,kind.Height),new((int)at.X-kind.Width/2,(int)at.Y-kind.Foot));
    }
    /// <summary>A small black star. It bends its own light, so that the ring behind it shows above it.</summary>
    /// <param name="pull">0 is quiet. 1 draws everything in.</param>
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    void BlackStar(V at,float radius,float pull=0)
    {
        if(radius<1)return;
        int cx=(int)at.X,cy=(int)at.Y,far=(int)(radius*4.6f);
        frame.Glow(cx,cy,(int)(radius*5.4f),(int)(radius*4.6f),Canvas.Ink("7a2a9c"),.42f+.2f*pull);
        frame.Glow(cx,cy,(int)(radius*2.8f),(int)(radius*2.6f),Canvas.Ink("ff6cae"),.5f+.25f*pull);
        const float tilt=-.24f;float tc=MathF.Cos(tilt),ts=MathF.Sin(tilt);
        for(int y=-far;y<=far;y++)for(int x=-far;x<=far;x++){
            float u=(x*tc+y*ts)/radius,v=(-x*ts+y*tc)/radius,d=MathF.Sqrt(u*u+v*v);
            float turn=clock*(2.2f+3*pull),grain=.5f+.5f*MathF.Sin(MathF.Atan2(v*3.6f,u)*5-turn*2+MathF.Sqrt(u*u+v*v*13)*7);
            // The near half of the disc goes in front of the star.
            float disc=MathF.Sqrt(u*u+v*v*13);
            bool front=v>0||d>1.02f;
            if(front&&disc is >1.35f and <4.1f&&(v>-.02f||d>1.02f)){
                float k=1-(disc-1.35f)/2.75f,light=k*(.55f+.45f*grain)*(u<0?1.12f:.86f);
                if(light>.10f){frame.Tint(cx+x,cy+y,Canvas.Ink(light>.80f?"ffffff":light>.60f?"ffe6c0":light>.42f?"ffb0a0":light>.27f?"f06ca8":"9a3cae"),Math.Min(1,light*1.9f));continue;}
            }
            if(d<1){Box(cx+x,cy+y,1,1,"000002");continue;}
            // A thin white ring, then the light of the far half, bent over the top and under the foot.
            if(d<1.12f){Box(cx+x,cy+y,1,1,"ffffff");continue;}
            if(d<1.62f){float k=1-(d-1.12f)/.5f;k*=.62f+.38f*MathF.Sin(MathF.Atan2(v,u)*9+turn);if(k>.06f)frame.Tint(cx+x,cy+y,Canvas.Ink(k>.7f?"fff0d8":k>.42f?"ffa8b4":"d850a8"),Math.Min(1,k*1.5f));}
        }
    }
    /// <summary>Dust, light and the edges of things run into the star.</summary>
    void StarPull(V star,float reach,float strength)
    {
        for(int i=0;i<110;i++){
            float t=(clock*(.35f+.4f*Fleck(i,1))+Fleck(i,2))%1,a=Fleck(i,3)*MathF.Tau+t*t*2.6f,r=reach*(1-t*t)+8;
            for(int k=0;k<4+(int)(9*t);k++){
                float b=a-k*.028f,q=r+k*1.4f;
                frame.Tint((int)(star.X+q*MathF.Cos(b)),(int)(star.Y+q*.8f*MathF.Sin(b)),Canvas.Ink(i%5==0?"ffe6c0":i%2==0?"f06ca8":"b8a8ff"),strength*(1-k*.07f)*Math.Min(1,t*4));
                if(i%4==0)frame.Tint((int)(star.X+q*MathF.Cos(b)),(int)(star.Y+q*.8f*MathF.Sin(b))+1,Canvas.Ink("f06ca8"),strength*.6f*(1-k*.07f));
            }
        }
    }
    /// <summary>The path of the weapons, as a thin line of gold dust. Draw the far half before the coat and the near half after it.</summary>
    void CastellanRing(V star,float wide,float high,bool near)
    {
        int count=(int)(wide*2.4f);
        for(int i=0;i<count;i++){
            float a=i*MathF.Tau/count;
            if(MathF.Sin(a)>0!=near)continue;
            float run=(i+clock*9)%16;
            if(run>10)continue;
            Box((int)(star.X+wide*MathF.Cos(a)),(int)(star.Y+high*MathF.Sin(a)),1,1,run<2?"fff6cc":i%2==0?"c8963c":"a8507c");
        }
    }
    /// <summary>One of the three weapons, turned freely.</summary>
    /// <param name="arm">spear, axe or shield.</param>
    /// <param name="at">The point on the floor below the middle of the weapon.</param>
    /// <param name="angle">The way that the point or the head looks, in radians.</param>
    /// <param name="high">How far the middle is above the floor.</param>
    void DrawCastellanArm(string arm,V at,float angle,float high,int state=Bestiary.Whole,bool hurt=false)
    {
        string name="Castellan "+arm;
        var kind=Bestiary.All[name];
        int turn=((int)MathF.Round(angle/MathF.Tau*Bestiary.ArmTurns)%Bestiary.ArmTurns+Bestiary.ArmTurns)%Bestiary.ArmTurns;
        var body=state==Bestiary.Broken?InTwo(arm,turn):Model(name,new(0,turn+state*Bestiary.ArmTurns),1).Body;
        if(hurt)body=Flash(body);
        float flat=arm=="shield"?20:8+34*Math.Abs(MathF.Cos(angle));
        frame.Contact((int)at.X,(int)at.Y,(int)flat,5,.5f*Math.Clamp(1-high/160,.25f,1));
        if(state==Bestiary.Whole&&high>6)frame.Glow((int)at.X,(int)(at.Y-high),40,34,Canvas.Ink("c85ca8"),.20f);
        frame.BlendRect(body,new(0,0,kind.Width,kind.Height),new((int)at.X-kind.Width/2,(int)(at.Y-high)-kind.Foot));
    }
    readonly System.Collections.Generic.Dictionary<(string,int),Image> brokenArms=new();
    /// <summary>A weapon in two halves that lie a little apart.</summary>
    Image InTwo(string arm,int turn)
    {
        if(brokenArms.TryGetValue((arm,turn),out var done))return done;
        var kind=Bestiary.All["Castellan "+arm];
        var whole=Model("Castellan "+arm,new(0,turn+Bestiary.Splits*Bestiary.ArmTurns),1).Body;
        var two=Image.CreateEmpty(kind.Width,kind.Height,false,whole.GetFormat());
        float a=turn*MathF.Tau/Bestiary.ArmTurns,cos=MathF.Cos(a),sin=MathF.Sin(a),cut=arm=="shield"?0:-2;
        for(int y=0;y<kind.Height;y++)for(int x=0;x<kind.Width;x++){
            var ink=whole.GetPixel(x,y);
            if(ink.A<=0)continue;
            float dx=x-kind.Width/2,dy=y-kind.Foot,u=dx*cos+dy*sin,v=-dx*sin+dy*cos,edge=u-cut+v*.35f+3*MathF.Abs((v+90)%6-3)-4;
            int d=edge<0?-1:1,far=arm=="shield"?6:8;
            int nx=(int)(x+d*far*cos+3*d*sin),ny=(int)(y+d*far*sin*.7f-3*d*cos);
            if(nx<0||ny<0||nx>=kind.Width||ny>=kind.Height)continue;
            two.SetPixel(nx,ny,Math.Abs(edge)<1.2f?Canvas.Ink("ffd8ec"):ink.Darkened(.18f));
        }
        return brokenArms[(arm,turn)]=two;
    }
    /// <summary>A weapon that is stuck in the floor. This is the moment to break it.</summary>
    /// <param name="at">The hole in the floor.</param>
    void StuckCastellanArm(string arm,V at,bool cracked,bool hurt=false)
    {
        // The point goes some pixels under the stone, so the floor cuts it off.
        float angle=arm=="spear"?1.28f:arm=="axe"?1.05f:1.57f*.2f,reach=arm=="spear"?58:arm=="axe"?36:24;
        string name="Castellan "+arm;var kind=Bestiary.All[name];
        int turn=(int)MathF.Round(angle/MathF.Tau*Bestiary.ArmTurns);
        var body=Model(name,new(0,turn+(cracked?Bestiary.Splits:0)*Bestiary.ArmTurns),1).Body;
        if(hurt)body=Flash(body);
        float back=arm=="shield"?0:MathF.Cos(angle)*reach;
        int x=(int)(at.X-back),y=(int)(at.Y-(arm=="shield"?reach:MathF.Sin(angle)*reach));
        frame.Contact((int)at.X-6,(int)at.Y,24,6,.6f);
        // Broken stone around the hole.
        for(int i=0;i<9;i++){float a=i*MathF.Tau/9+.3f,far=9+9*Fleck(i,5);for(float r=5;r<far;r++)Box((int)(at.X+r*1.5f*MathF.Cos(a)),(int)(at.Y+r*.55f*MathF.Sin(a)),1,1,"120a18");}
        int rows=Math.Clamp((int)at.Y+1-(y-kind.Foot),0,kind.Height);
        frame.BlendRect(body,new(0,0,kind.Width,rows),new(x-kind.Width/2,y-kind.Foot));
        for(int i=0;i<9;i++){int u=(int)(at.X+(Fleck(i,7)-.5f)*26),v=(int)at.Y-1+i%3;Box(u,v,3,2,i%2==0?"6a5470":"8c7490");Box(u,v+2,3,1,"1c1220");}
    }
    /// <summary>The line-up: all three weapons and the star stand in one line. The marks inside show the order of the blows.</summary>
    /// <param name="half">Half of the width that hurts.</param>
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    void LineUp(V from,V to,float half,float progress)
    {
        var way=V.Normalize(to-from);V across=new(-way.Y,way.X);
        float length=(to-from).Length();
        var fill=Canvas.Ink("ffb754");
        int x0=(int)(Math.Min(from.X,to.X)-half),x1=(int)(Math.Max(from.X,to.X)+half),y0=(int)(Math.Min(from.Y,to.Y)-half),y1=(int)(Math.Max(from.Y,to.Y)+half);
        for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++){
            V d=new(x-from.X,y-from.Y);float t=V.Dot(d,way),o=Math.Abs(V.Dot(d,across));
            if(t<0||t>length||o>half)continue;
            if(o>half-1.2f){Box(x,y,1,1,progress>.8f?"fff6d0":"ffb754");continue;}
            bool run=t<length*progress,mark=(t+o*.8f-clock*26+4000)%22<4;
            frame.Tint(x,y,fill,mark?.62f:run?.34f:.14f);
        }
    }

    Canvas throneHall;
    /// <summary>The hall of the empty throne: curtains, a worn carpet, the throne, and the rack where the three weapons hung. Draw it first.</summary>
    void ThroneHall()
    {
        const int left=-16,top=-45,wide=512,high=324;
        if(throneHall==null){
            throneHall=new Canvas(wide,high,0,0);
            void Set(int x,int y,string ink){if(x>=left&&x<left+wide&&y>=top&&y<top+high)throneHall.SetPixel(x-left,y-top,Canvas.Ink(ink));}
            void Block(int x,int y,int w,int h,string ink){for(int v=0;v<h;v++)for(int u=0;u<w;u++)Set(x+u,y+v,ink);}
            string[] red={"240612","3e0a1c","601426","862434","ae4048"},gold={"3a2010","7a4c1c","b8842e","e8bc58","fff0b4"};
            // The carpet. Feet have worn a grey path along its middle, and nobody has walked there for a long time.
            for(int y=13;y<278;y++){
                int edge=46+(int)(1.6f*MathF.Sin(y*.31f)*MathF.Sin(y*.07f));
                for(int x=240-edge;x<=240+edge;x++){
                    int o=Math.Abs(x-240);
                    if(o>edge-1){Set(x,y,"140810");continue;}
                    if(o>edge-4){Set(x,y,gold[(y+(x>240?1:0))%7==0?1:2]);continue;}
                    if(o is >38 and <41){Set(x,y,gold[y%12<6?1:2]);continue;}
                    int tone=(x+y)%2==0?1:2;
                    // Woven diamonds with a small crown in each.
                    int dx=o,dy=Math.Abs((y+400)%44-22);
                    if(Math.Abs(dx*22-(22-dy)*30)<26)tone=3;
                    if(dx<6&&dy<5){int row=(y+400)%44-22;tone=row==4?3:row==3?3:row<3&&row>-3&&dx%3==0?3:row is >0?3:tone;}
                    if(o>41)tone=Math.Max(0,tone-1);
                    if(Fleck(x/3+y/4*97,y/5)<.20f&&o<22)tone=Math.Max(0,tone-1);
                    Set(x,y,red[tone]);
                    if(o<14&&Fleck(x*3,y*7)<.22f)Set(x,y,"4c3440");
                }
            }
            // Curtains on both sides of the door, as tall as the wall.
            foreach(int middle in new[]{34,92,388,446}){
                for(int y=-40;y<13;y++)for(int x=-20;x<=20;x++){
                    float hang=20-3.5f*MathF.Sin(Math.Clamp((y+40)/53f,0,1)*MathF.PI),fold=MathF.Sin(x*20/hang*.62f+middle+.02f*y);
                    if(Math.Abs(x)>hang||y>9+2*fold)continue;
                    int tone=fold>.75f?3:fold>.1f?2:fold>-.6f?1:0;
                    if(y<-34)tone=Math.Max(0,tone-1);
                    if(y>4)Set(middle+x,y,gold[tone]);else Set(middle+x,y,red[tone+(y is >-20 and <-6&&tone==3?1:0)]);
                }
                for(int x=-22;x<=22;x++)for(int y=0;y<7;y++){float drop=3+3*MathF.Abs(MathF.Cos(x*.215f));if(y<drop)Set(middle+x,-41+y,y>=drop-1?gold[2]:y==0?gold[3]:red[y<2?3:2]);}
            }
            Throne(148,40);
            Rack(332,34);
            void Throne(int x,int foot)
            {
                for(int y=-2;y<7;y++)for(int u=-34;u<=34;u++)if(u*u/1156f+(y-2)*(y-2)/22f<1)Set(x+u,foot+y,"16101c");
                // Two steps of dark stone.
                Block(x-30,foot-6,60,7,"0e0a16");Block(x-29,foot-6,58,3,"6e5c7c");Block(x-29,foot-3,58,3,"3a2e48");
                Block(x-24,foot-12,48,7,"0e0a16");Block(x-23,foot-12,46,3,"8a7898");Block(x-23,foot-9,46,3,"463856");
                // The back is far too high for a man. Its top is a ring of points with nothing inside.
                for(int y=-70;y<=-12;y++)for(int u=-20;u<=20;u++){
                    float arch=y<-52?19-(-52-y)*(-52-y)*.045f:19;float o=Math.Abs(u);
                    if(o>arch)continue;
                    float e=arch-o;
                    if(e<1){Set(x+u,foot+y,"140a10");continue;}
                    if(e<5||y<-65){int t=e<2?1:(y+400)%9<2?1:(y+400)%9==3?4:u<0?3:2;Set(x+u,foot+y,gold[t]);continue;}
                    if(e<6){Set(x+u,foot+y,"140a10");continue;}
                    // Velvet with buttons, pressed flat by nobody.
                    int cell=((u+60)%8==0&&(y+400+((u+60)/8%2)*5)%10==0)?0:((u+60)*5+(y+400)*4)%40<4||((u+60)*5-(y-400)*4)%40<4?1:u<-3?3:2;
                    Set(x+u,foot+y,cell==0?gold[3]:red[cell]);
                }
                for(int i=-2;i<=2;i++){int h=12-Math.Abs(i)*3,bx=x+i*8,by=foot-66+(Math.Abs(i)==2?9:Math.Abs(i)==1?2:0);
                    for(int y=0;y<h;y++){int w=y>h-4?3:1;for(int u=-w;u<=w;u++)Set(bx+u,by-y,gold[u<0?4:u==0?3:1]);}
                    Block(bx-1,by-h-2,3,3,"030308");Set(bx,by-h-1,i%2==0?"f4b0dc":"b8a8ff");Set(bx-2,by-h-1,gold[3]);Set(bx+2,by-h-1,gold[1]);Set(bx,by-h-3,gold[4]);}
                // The seat and the arms, which end in open hands.
                Block(x-18,foot-28,36,17,"140a10");Block(x-17,foot-28,34,6,red[3]);Block(x-17,foot-28,34,1,red[4]);Block(x-17,foot-22,34,9,red[1]);for(int u=-15;u<16;u+=3)Block(x+u,foot-14,1,3,gold[u%2==0?3:2]);
                foreach(int d in new[]{-1,1}){
                    int ax=x+d*21;Block(ax-4,foot-40,8,29,"140a10");Block(ax-3,foot-39,6,27,gold[1]);Block(ax-3,foot-39,2,27,gold[3]);Block(ax-3,foot-39,6,3,gold[4]);
                    for(int k=0;k<3;k++)Block(ax-3+k*2,foot-36,1,7,gold[k==0?4:2]);
                    for(int k=0;k<4;k++)Set(ax-2+k%3,foot-26+k*4,gold[4]);
                }
            }
            void Rack(int x,int foot)
            {
                for(int u=-34;u<=34;u++)for(int y=-1;y<5;y++)if(u*u/1156f+(y-1)*(y-1)/12f<1)Set(x+u,foot+y,"16101c");
                Block(x-32,foot-60,64,58,"120810");
                for(int y=0;y<56;y++)for(int u=0;u<62;u++){int plank=u%10,t=plank==0?0:plank==1?3:(y*3+u/10*17)%23<2?1:2;Set(x-31+u,foot-59+y,new[]{"1c0e12","301a1a","422622","5a362c"}[t]);}
                Block(x-34,foot-63,68,5,"120810");Block(x-33,foot-62,66,2,gold[3]);Block(x-33,foot-60,66,2,gold[1]);Block(x-33,foot-4,66,5,"120810");Block(x-32,foot-3,64,2,gold[2]);
                // Clean wood in the shape of a spear, a shield and an axe. The rest is dark with age.
                const string pale="8a5c44",lit="a87858";
                Block(x-23,foot-52,2,46,pale);for(int k=0;k<9;k++)Block(x-22-Math.Min(k,3)/2-1,foot-57+k,Math.Min(k,3)+1,1,lit);
                for(int y=0;y<28;y++){int w=y<14?10:(int)(10*MathF.Sqrt(Math.Max(0,1-(y-14)*(y-14)/196f)));Block(x-w,foot-46+y,w*2,1,y<2?lit:pale);}
                Block(x+21,foot-54,2,48,pale);for(int k=0;k<15;k++){int w=6+(k<8?k/2:(14-k)/2);Block(x+21-w,foot-50+k,w,1,k<2?lit:pale);}
                foreach(var (u,y) in new[]{(-25,-40),(-20,-40),(-11,-34),(10,-34),(19,-28),(24,-28)}){Block(x+u,foot+y,2,3,gold[3]);Set(x+u+1,foot+y+2,gold[1]);}
            }
        }
        frame.BlendRect(throneHall,new Rect2I(0,0,wide,high),new(left,top));
    }
}
