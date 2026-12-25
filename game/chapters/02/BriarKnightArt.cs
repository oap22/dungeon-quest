using Godot;
using System;
using System.IO;
using V=System.Numerics.Vector2;

static partial class Bestiary
{
    /// <summary>What the Briar Knight does. The rank of the pose is one of these plus how often he has grown back, from 0 to 3.</summary>
    internal const int Walks=0,Trapped=10,Grows=20,Emptied=30,Frees=40,Bends=50,Carries=60;
    const string OldSteel="171d2a 364356 66788a 9fb2ba e6f0ea",OldSteelFar="111622 283242 4b5a6b 748791 a5b6b8",Verdigris="123026 1f5240 38805c 6db585 b4e4b4",
        Heartwood="26120f 57301d 8d5530 c48a4c f0cb86",HeartwoodFar="160c14 30201e 4e3428 70503a 947052",Ringwood="5a3018 a06a34 d8a45c f4d494 fff2cc",
        Thornvine="0d2418 1c4a2c 357a3c 6cab4c b6dc74",Worn="101c1c 1c3a34 2f5e4c 4f8a68 86b98c",Tarnish="3a2410 74501e b0842f dcb85a fff0ac";
    /// <summary>Where his sword stands in the floor, seen from his feet.</summary>
    const float StuckX=44.6f,StuckY=.5f;
    static int Furrow(float u,float v)=>(v*2.6f+MathF.Sin(u*8)*.55f+MathF.Sin(u*21+v)*.2f+20)%1<.27f?-1:0;
    static void Woodsworn()=>All["Briar Knight"]=new(200,130,112,17,BriarKnight);
    static void Vine(Clay c,Pose p,float sway,params float[] at)
    {
        c.Tube(Thornvine,(u,v)=>MathF.Sin(u*30+v*2)>.75f?-1:0,at);
        for(int k=0;k+5<at.Length;k+=3){
            float dx=at[k+3]-at[k],dy=at[k+4]-at[k+1],a=MathF.Atan2(dy,dx);
            for(int j=0;j<2;j++){
                float t=.3f+j*.45f,r=at[k+2]+(at[k+5]-at[k+2])*t;
                c.Spike("6a5a3c a89468 dccc9c f6eecc ffffee",at[k]+dx*t,at[k+1]+dy*t,a+(j==0?-1.35f:1.35f),r+3,2,3);
            }
        }
    }
    /// <summary>One half of him is a knight. The wood grew the other half from memory.</summary>
    static void BriarKnight(Clay c,Pose p)
    {
        int grown=p.Rank%10,mode=p.Rank/10*10;
        // One foot at a time carries him. What hangs on him comes one frame later.
        bool goes=mode is Walks or Carries,walks=goes && p.Frame<8 && !p.Stands;
        float s=walks?p.Trail*1.4f:p.Stands?p.Sway*.5f:p.Step,w=p.Wind,h=p.Hit,stride=goes?p.Reach*8:0;
        // His blade is in the floor. He breathes, pulls with all of his body, and sinks back. What hangs on him follows one frame later.
        bool frees=mode==Frees,free=frees && p.Frame>0,carries=mode==Carries;
        float tug=0,late=0,sag=0;
        if(mode==Trapped)(tug,late,sag)=p.Frame switch{1 or 2=>(0,0,1),4=>(.5f,0,0),5=>(1,.5f,0),6=>(.9f,1,0),7=>(0,.6f,2),_=>(0f,0f,0f)};
        bool kneels=mode==Emptied,held=mode is Trapped or Frees,roots=mode==Grows,bends=mode==Bends;
        if(held)s=-3*late;
        float dip=(kneels?17:free?2:frees?3:held?7-2.5f*tug+sag:roots?3:bends?5:carries?1:0)+2*w+4*h+(held?0:p.Breath*.4f)+Math.Abs(stride)*.28f,lean=kneels?5:free?2:frees?4:held?9-4*tug+.5f*sag:carries?2:bends?3:-5*w+9*h-(roots?2:0);
        float hip=-28+dip*.7f,sx=lean,sy=-52+dip;
        // Briars drag behind him. When he heals, they hold on to the floor and pull.
        float pull=roots?1:bends?.5f:0;
        for(int i=0;i<(pull>0?6:4);i++){
            int d=i%2==0?1:-1;
            float far=d*(30+i*6+pull*18),y=-2+(i%3)*3;
            // On the walk each one is held by the floor, goes tight, and snaps forward in its turn.
            float turn=(p.Frame/8f+i*.25f)%1,held_=walks?turn<.75f?turn/.75f:4-turn*4:0,drag=-13*held_;
            Vine(c,p,s,d*4,-9,3.4f,d*(13+i*2)+drag*.3f,-3-pull*(8+i%3*5)-s*(i%2)+held_,3,far*.62f+drag*.7f,y+2-pull*3*(i%2)-held_*2,2.3f,far+drag,y-3+s*.6f+held_*2,.9f);
        }
        // An old green cape, torn by thorns.
        for(int i=-3;i<=1;i++){
            float hem=sx-10+i*5.6f-8*h+3*w+s*(1+.3f*i)-(walks?3:0),low=-5-(i*i%3)*4+(kneels?3:0);
            c.Tube(i%2==0?Worn:"0c1618 162c2a 264a3e 3e6c54 68947c",(u,v)=>(int)MathF.Floor(v*3+u*2+30)%3==0?-1:0,sx-6+i*2.6f,sy,4,sx-10+i*4.4f-3*h,(sy+low)*.5f,5,hem,low-2,4);
            c.Spike(Worn,hem-1,low-1,1.7f-i*.1f,6+i*i%4,4.4f,1);
        }
        // The wooden leg is a trunk that grips the floor with toes of root.
        {
            float foot=11+9*h+3*w+(kneels?3:0)-stride,up=goes?p.Foot(-1)*3.6f:0,knee=lean*.4f+(kneels?17:12)-stride*.45f+up*.5f;
            c.Tube(HeartwoodFar,Furrow,lean*.5f+5,hip,7.2f,knee,-15+dip*.2f,5.6f,foot,-5-up,5.4f);
            for(int i=0;i<5;i++)c.Tube(HeartwoodFar,Furrow,foot-1,-5-up,3.4f,foot-8+i*5,-2-up+i%2,2.2f,foot-13+i*7.4f,.5f-up*.5f+i%2*1.5f,.8f);
            c.Ball(knee+1,-15+dip*.2f,4,3.4f,Heartwood,.4f,(u,v)=>(u*u+v*v*1.4f)is >.2f and <.42f?-2:0);
        }
        // Extra arms. The wood did not know how many a knight has.
        void Hand(float x,float y,float a,int fingers,float size,string bark)
        {
            for(int i=0;i<fingers;i++){
                float t=a+(i-(fingers-1)*.5f)*.42f,l=size*(1-.12f*Math.Abs(i-fingers/2));
                c.Tube(bark,x,y,2,x+MathF.Cos(t)*l*.55f,y+MathF.Sin(t)*l*.55f-1.5f,1.5f,x+MathF.Cos(t+.25f)*l,y+MathF.Sin(t+.25f)*l,.6f);
            }
            c.Ball(x,y,3,2.8f,bark);
        }
        void Arm(string bark,float r,int fingers,float size,params float[] q)
        {
            var tube=new float[q.Length/2*3];
            for(int i=0;i<q.Length/2;i++){tube[i*3]=q[i*2];tube[i*3+1]=q[i*2+1];tube[i*3+2]=r*(1-.45f*i/(q.Length/2-1));}
            c.Tube(bark,Furrow,tube);
            for(int i=1;i<q.Length/2-1;i++)c.Ball(q[i*2],q[i*2+1],r*.95f,r*.85f,bark,.5f,(u,v)=>(u*u+v*v)is >.2f and <.45f?-1:0);
            int n=q.Length;
            Hand(q[n-2],q[n-1],MathF.Atan2(q[n-1]-q[n-3],q[n-2]-q[n-4]),fingers,size,bark);
        }
        float drop=pull,hang=kneels?1:0;
        if(grown>=3){
            // The last one has two elbows too many, and a hand that grew out of the first hand.
            float x=sx+34-6*w+4*h,y=sy-22+14*hang+4*drop;
            Arm(HeartwoodFar,4.2f,7,11,sx+8,sy+2,sx+20,sy-15+20*hang,sx+30,sy-6+10*hang+s,sx+42,sy-20+30*hang,x+18,sy-2+30*hang+s);
        }
        if(grown>=2 && !kneels){
            float y=drop>=1?-6:sy+34+12*hang-8*w+4*drop;
            Arm(HeartwoodFar,4.6f,6,11,sx+6,sy+14,sx+21,sy+9+4*hang,sx+31,sy+19+6*hang-3*w,sx+35+6*h,y+s*.6f);
        }
        // Near leg: plate, with moss in the joints.
        {
            float foot=kneels?-14:-9-8*h-4*w,knee=kneels?-3:(lean*.5f-5+foot)*.5f+2,rise=kneels?-5:-15,up=goes?p.Foot(1)*3.8f:0;
            foot+=stride;knee+=stride*.5f+up*.6f;
            c.Tube(OldSteel,lean*.5f-4,hip,5.6f,knee,rise-up*.5f,4.6f);
            c.Tube(OldSteel,(u,v)=>Math.Abs(v)<.14f?1:0,knee,rise-up*.5f,4.4f,foot,-5-up,3.8f);
            c.Ball(knee+1,rise-up*.5f,4.4f,4.2f,OldSteel);c.Spike(Tarnish,knee+3,rise-up*.5f,-.3f,5,3,3);
            c.Tube(OldSteel,(u,v)=>(int)(u*8)%2==0?-1:0,foot-3,-3.4f-up,3.4f,foot+3,-2.8f-up,3.2f,foot+9,-1.8f-up,1.8f);
            c.Leaf(foot-3,-7-up,-2.6f,6,Verdigris);
        }
        // Tabard with the oak of the kingdom, then the breastplate.
        c.Plate(Worn,2,(u,v)=>(int)MathF.Floor(u*.45f+90)%3==0?-1:0,lean*.6f-8,hip-4,lean*.6f+3,hip-4,lean*.3f+3-s,hip+15,lean*.3f-3,hip+20,lean*.3f-10-s,hip+14);
        c.Plate(Tarnish,2,lean*.6f-4,hip-4,lean*.6f-2,hip-4,lean*.3f-3,hip+16,lean*.3f-5,hip+15);
        c.Tube(OldSteel,(u,v)=>u is >.4f and <.47f?-2:0,lean*.5f-1,hip-2,8.8f,(lean*.5f+sx)/2-1,(hip+sy)/2,8.4f,sx-1,sy+4,11);
        c.Line(sx-9,sy+1,sx-1,sy+1,"b0842f");c.Line(sx-7,sy+4,sx-4,sy+12,"364356");c.Line(sx-8,sy+13,sx-1,sy+9,"171d2a");c.Line(sx-8,sy+14,sx-1,sy+10,"e6f0ea");
        // The wooden half splits the plate and carries on where the chest stops.
        c.Tube(Heartwood,Furrow,lean*.5f+5,hip+1,6,(lean*.5f+sx)/2+6,(hip+sy)/2,7,sx+7,sy+3,8.4f,sx+9,sy-6,5);
        for(int i=0;i<4;i++){
            // Roots reach over the steel like stitches. There are more of them each time.
            float y=sy+2+i*6.4f,x=sx+2-i*.9f,far=1.5f+grown*1.7f+i%2*2.4f;
            c.Tube(Heartwood,x+3,y,1.6f,x-far*.4f,y+1.2f,1,x-far,y-.6f+i%2*2,.5f);
        }
        // Growth rings show where a branch was cut and grew again.
        c.Ball(sx+9,sy+10,4.4f,5,Ringwood,.2f,(u,v)=>{float r=MathF.Sqrt(u*u+v*v);return r<.14f?-3:(int)(r*6.5f)%2==0?-1:1;});
        c.Tube("2a1a18 4a2e24 7a4c34 a87450 d0a078",lean*.5f-9.5f,hip-3,1.8f,lean*.5f-1,hip-2,2,lean*.5f+4,hip-4,1.6f);c.Ball(lean*.5f-3,hip-2,2.6f,2.4f,Tarnish);
        // First wooden arm. It is there from the start, and it is almost right.
        if(roots)Arm(Heartwood,5.2f,5,12,sx+10,sy-1,sx+22,sy+5,sx+24,sy+24,sx+20,-7);
        else if(bends)Arm(Heartwood,5.2f,5,11,sx+10,sy-1,sx+24,sy+5,sx+29,sy+19,sx+25,-19);
        else if(kneels)Arm(Heartwood,5.2f,5,12,sx+10,sy-1,sx+20,sy+13,sx+22,-6);
        else if(held)Arm(Heartwood,5.2f,5,12-5*tug,sx+10,sy-1,sx+22-tug,sy+9-2*tug,sx+29-4*tug,sy+2-5*tug+1.5f*sag);
        else Arm(Heartwood,5.2f,5,12,sx+10,sy-1,sx+22-4*w,sy+9-6*w,sx+29-10*w+3*h,sy+2-9*w+8*h+s*.8f);
        if(grown>=1){
            // The wood saw that he has a sword, and grew one.
            float bx=sx+25-5*w+5*h-6*drop,by=sy+18-9*w+10*hang+8*drop-2*tug,a=kneels?1.45f:roots?1.35f:bends?.5f:-.42f-.3f*tug-.9f*w+.75f*h,ca=MathF.Cos(a),sa=MathF.Sin(a);
            c.Tube(HeartwoodFar,Furrow,sx+6,sy+11,4.4f,sx+15,sy+21,3.6f,bx,by,2.8f);
            c.Tube(Heartwood,Furrow,bx-ca*5,by-sa*5,1.8f,bx+ca*12,by+sa*12+1,2.3f,bx+ca*21-sa*2,by+sa*21,1.8f,bx+ca*30,by+sa*30+1,.6f);
            c.Tube(Heartwood,bx+ca*4-sa*6,by+sa*4+ca*6,1.1f,bx+ca*3,by+sa*3,1.9f,bx+ca*5+sa*6,by+sa*5-ca*7,1);
            c.Leaf(bx+ca*15,by+sa*15,a-1.2f,6,Thornvine);c.Leaf(bx+ca*22,by+sa*22,a+1.1f,5,Thornvine);
            c.Ball(bx,by,3.1f,2.8f,Heartwood);
        }
        // Shoulders: one of steel, one of bark with new shoots.
        for(int i=2;i>=0;i--)c.Ball(sx-11-i*1.1f,sy+1+i*2.8f,7-i*.7f,5-i*.4f,OldSteel,-.35f);
        c.Line(sx-17,sy+4,sx-7,sy+2,"b0842f");
        c.Ball(sx+11,sy-1,7.4f,6,Heartwood,.3f,Furrow);
        for(int i=0;i<4+grown;i++)c.Leaf(sx+7+i*3,sy-4+i*i*.35f,-2.1f+i*.36f,7+i%2*3,i%2==0?Thornvine:Verdigris);
        for(int i=0;i<3;i++)c.Spike("6a5a3c a89468 dccc9c f6eecc ffffee",sx+8+i*4,sy-4+i,-1.9f+i*.4f,5,2,3);
        // Later a second helmet comes up out of the shoulder. It looks the wrong way.
        if(grown>=2){
            float qx=sx+16,qy=sy-10-2*(grown-2);
            c.Tube(HeartwoodFar,sx+12,sy-2,3.6f,qx,qy+5,3.2f);
            c.Ball(qx,qy,6,6.6f,Heartwood,.25f,Furrow);
            c.Dot(qx-3,qy-1,7,2,"140a0c");
            if(grown>=3){c.Dot(qx-2,qy-1,1,1,"b6dc74");c.Dot(qx+1,qy-1,1,1,"b6dc74");c.Dot(qx-1,qy+3,4,2,"140a0c");}
            c.Spike(Heartwood,qx-1,qy-5,-1.3f,8,3,2);c.Spike(Heartwood,qx+3,qy-4,-.7f,6,2.4f,2);
        }
        Head();
        // The steel arm and his sword.
        float gx,gy,angle,point=free?StuckY-9:StuckY;
        if(kneels)(gx,gy,angle)=(sx-4,-32,1.57f);
        else if(held){(gx,gy)=free?(28,-47):frees?(29,-39):(32-4*tug,-30-2*tug);angle=MathF.Atan2(point-gy,StuckX-gx);}
        else if(carries)(gx,gy,angle)=(sx+17,sy+21,.42f);
        else if(bends)(gx,gy,angle)=(sx-19,sy+17,2.45f);
        else if(roots)(gx,gy,angle)=(sx-17,sy+22,1.72f);
        else if(h>=1)(gx,gy,angle)=(sx+22,sy+19,.12f);
        else if(h>0)(gx,gy,angle)=(sx+20,sy+25,.7f);
        else if(w>0)(gx,gy,angle)=(sx-12-10*w,sy+16-24*w,-1.5f-1.3f*w);
        else(gx,gy,angle)=(sx-15-(walks?s:0),sy+23+s*.7f,2.0f+(walks?s*.05f:0));
        float ox=sx-11,oy=sy+3,mx=(ox+gx)/2-(w>0?7:kneels||held?0:5),my=(oy+gy)/2+(w>0?1:held?6-6*tug:6);
        if(w>0)Blade();
        c.Tube(OldSteel,ox,oy,4.6f,mx,my,4,gx,gy,3.2f);c.Ball(mx,my,4.1f,3.8f,OldSteel);c.Spike(Tarnish,mx-1,my+1,2.6f,4.5f,2.8f,3);
        if(w<=0)Blade();
        c.Ball(gx,gy,3.6f,3.3f,OldSteel);
        void Blade()
        {
            float ca=MathF.Cos(angle),sa=MathF.Sin(angle),length=held?MathF.Sqrt((StuckX-gx)*(StuckX-gx)+(point-gy)*(point-gy)):kneels?33:43;
            c.Tube("2a1a18 4a2e24 7a4c34 a87450 d0a078",gx-ca*8,gy-sa*8,1.7f,gx+ca*3,gy+sa*3,1.7f);c.Ball(gx-ca*10,gy-sa*10,2.6f,2.6f,Tarnish);
            float tip=held && !free||kneels?2:0;
            c.Plate("28364a 566c80 94aebc d2e6e8 ffffff",2,(u,v)=>{float k=(u-gx)*-sa+(v-gy)*ca;return k<-.4f?1:k>.8f?-1:0;},
                gx+ca*4-sa*2.8f,gy+sa*4+ca*2.8f,gx+ca*(length-7)-sa*2.2f,gy+sa*(length-7)+ca*2.2f,gx+ca*length-sa*tip,gy+sa*length+ca*tip,gx+ca*length+sa*tip,gy+sa*length-ca*tip,gx+ca*(length-7)+sa*2.2f,gy+sa*(length-7)-ca*2.2f,gx+ca*4+sa*2.8f,gy+sa*4-ca*2.8f);
            // Notches from an old war.
            c.Dot(gx+ca*18-sa*2,gy+sa*18+ca*2,1,1,"28364a");c.Dot(gx+ca*27+sa*2,gy+sa*27-ca*2,1,1,"28364a");
            c.Tube(Tarnish,gx+ca*4-sa*8,gy+sa*4+ca*8,1.5f,gx+ca*4,gy+sa*4,2.1f,gx+ca*4+sa*8,gy+sa*4-ca*8,1.5f);
            c.Tube(Thornvine,gx+ca*7-sa*3,gy+sa*7+ca*3,1,gx+ca*12+sa*3,gy+sa*12-ca*3,1,gx+ca*17-sa*2,gy+sa*17+ca*2,.7f);
        }
        void Head()
        {
            float hx=sx+1+(kneels?5:2*h)-2*tug,hy=sy-13+(kneels?7:bends?1:frees?1:held?3-1.5f*tug:0)+2*h;
            c.Tube(OldSteelFar,sx,sy-2,5,hx,hy+7,4.6f);
            // What is left of a red plume.
            for(int i=0;i<4;i++)c.Tube("2c0c14 5c1a20 96302c c85a40 f0986a",(u,v)=>(int)(u*11+i)%3==0?-1:0,hx-1,hy-9,1.6f,hx-6-i*1.6f,hy-17+i*2.4f,2.2f,hx-12-i*1.8f-3*h+s*.5f,hy-15+i*4.4f,.7f);
            if(kneels){
                // The helmet opens, and there is nobody. There are only rings.
                c.Ball(hx,hy,8.6f,9.6f,OldSteelFar);
                c.Ball(hx+1.5f,hy+1,7.4f,8,Ringwood,.15f,(u,v)=>{float r=MathF.Sqrt((u+.12f)*(u+.12f)+v*v);return r<.11f?-3:(int)(r*7.4f+MathF.Sin(MathF.Atan2(v,u)*3)*.16f)%2==0?-1:1;});
                c.Line(hx+2,hy+2,hx+7,hy-3,"5a3018");
                c.Plate(OldSteel,2,hx-7,hy-7,hx-3,hy-15,hx+7,hy-16,hx+11,hy-9,hx+5,hy-6);c.Line(hx-1,hy-11,hx+8,hy-12,"171d2a");
                c.Ball(hx-6,hy-6,1.8f,1.8f,Tarnish);
                return;
            }
            c.Ball(hx-.5f,hy,8.6f,9.8f,OldSteel);
            c.Plate(OldSteel,2,hx-6,hy+1,hx+3,hy+1,hx+4,hy+10,hx,hy+13,hx-5,hy+8);
            c.Plate(Tarnish,2,hx-2,hy-10,hx+.4f,hy-10,hx+.4f,hy+10,hx-2,hy+10);
            // Bark closes over the far half of the face.
            c.Plate(Heartwood,2,(u,v)=>(int)MathF.Floor(u*.7f+MathF.Sin(v*.5f)*.8f+90)%3==0?-1:0,hx+1,hy-10,hx+6,hy-9,hx+10,hy-3,hx+9.5f,hy+5,hx+6,hy+11,hx+2,hy+9,hx+3,hy+3,hx+.5f,hy-3);
            c.Dot(hx-7,hy-2,8,3,"06060c");c.Dot(hx+3,hy-2,5,3,"140a0c");
            string eye=w>0||h>0?"ffffff":roots?"d8ffa0":"ffd97a";
            c.Dot(hx-4,hy-1,3,1,eye);
            // The wood has not learned eyes yet. It made one that is a knot.
            c.Dot(hx+5,hy-1,2,1,roots?"d8ffa0":grown>0?"b6dc74":"57301d");
            for(int i=0;i<3;i++)c.Dot(hx-5,hy+4+i*2,1,1,"171d2a");
            c.Tube(Heartwood,Furrow,hx+5,hy-8,2.4f,hx+9,hy-15,1.8f,hx+8-s*.4f,hy-22,.7f);c.Tube(Heartwood,hx+8,hy-14,1.5f,hx+14,hy-18,.6f);
            c.Leaf(hx+9,hy-20,-.6f,7,Thornvine);c.Leaf(hx+6,hy-16,-2.6f,6,Verdigris);c.Leaf(hx+13,hy-18,-.1f,6,Thornvine);
        }
    }
}

public partial class Room
{
    // What the drawing remembers of him: when the blade was last in the floor, where, and when he last began and ended to heal.
    Foe knight;
    float knightSeen,stuckAt=-9,healFrom=-9,healTo=-9;
    bool grew;
    V crack;
    /// <summary>The knight of the Western Shrine. The fight is the old one; only his body is new.</summary>
    void DrawBriarKnight(Foe foe,RiverTrial t)
    {
        float ready=foe.Attack>1.65f?(2.4f-foe.Attack)/.75f+.01f:0;
        bool blow=foe.Attack is >1.15f and <=1.65f,stuck=foe.Attack is >0 and <=1.15f || t.Opening>0;
        int side=foe.Enemy.X<=visit.Feet.X?1:-1,grown=Math.Min(3,t.Regrown);
        if(knight!=foe || clock<knightSeen)(knight,stuckAt,healFrom,healTo)=(foe,-9,-9,-9);
        else if(t.Healing!=grew){if(t.Healing)healFrom=clock;else healTo=clock;}
        (knightSeen,grew)=(clock,t.Healing);
        if(stuck && !t.Healing)(stuckAt,crack)=(clock,foe.Enemy+new V(side*44,1));
        // Between two poses he needs a moment: down to the floor and up again, and out of the crack.
        bool bends=clock-healFrom<.1f && t.Healing || clock-healTo<.1f && !stuck && !blow;
        bool carries=!stuck && !blow && !t.Healing && ready<=0 && clock-stuckAt<.09f;
        var pose=bends?new Pose(0,Bestiary.Bends+grown):t.Healing?new Pose((int)(clock*6)%8,Bestiary.Grows+grown):stuck?Struggle(foe,t,grown):
            carries?Pose.At(t.Clock,0,0,Bestiary.Carries+grown):Pose.At(t.Clock+foe.Enemy.X*.01f,ready,blow?1:0,grown);
        if((stuck || carries) && !t.Healing){
            // The blade is deep in the floor.
            int u=(int)crack.X-cx,v=(int)crack.Y-cy;
            for(int i=0;i<7;i++){float a=i*.9f+.2f;Stroke(u,v,(int)(u+MathF.Cos(a)*(9+i%3*4)),(int)(v+MathF.Sin(a)*(3+i%2*2)),1,"0d1a18");}
            // The loose stones jump when he pulls.
            int hop=pose is {Frame:5,Rank:<20} or {Rank:>=Bestiary.Frees}?2:0;
            bool free=pose is {Frame:1,Rank:>=Bestiary.Frees and <Bestiary.Bends};
            for(int i=0;i<5;i++){int b=v+(i*5%7-3)-(i%2==0?hop:hop/2)-(i is 1 or 4?free?6+i:carries?3:0:0);Box(u-9+i*4,b,3,2,"17201f");Box(u-9+i*4,b-1,2,1,"7d9486");}
        }
        if(blow)Slash(foe.Enemy,side,(1.65f-foe.Attack)/.5f);
        Beast("Briar Knight",foe,pose,side);
        int x=(int)foe.Enemy.X-cx,y=(int)foe.Enemy.Y-cy;
        if(t.Healing){
            // Sap climbs out of the floor into the wood.
            frame.Glow(x+side*8,y-34,30,40,Canvas.Ink("7dff8a"),.24f+.08f*MathF.Sin(clock*7));
            for(int i=0;i<16;i++){
                float up=(clock*.9f+i*.173f)%1,a=i*2.4f;
                Box(x+side*8+(int)((1-up)*(34*MathF.Cos(a))),y+4-(int)(up*52)+(int)((1-up)*7*MathF.Sin(a)),1+i%2,2,i%3==0?"e8ffc0":"83e07a");
            }
        }
        if(ready<=0 && !t.Healing)return;
        int top=y-Model("Briar Knight",new(0),side).Crown-14;
        string cue=t.Healing?"83ff91":"ffb754";
        for(int d=-1;d<=1;d+=2){Stroke(x+d*12,top-1,x+d*5,top+2,4,"1b1322");Stroke(x+d*12,top-1,x+d*5,top+2,2,cue);}
        Diamond(x,top,"1b1322");Diamond(x,top+1,cue);
    }
    /// <summary>How he fights to get his sword out: a slump, a few breaths, one long pull, and at the end he comes up with it.</summary>
    static Pose Struggle(Foe foe,RiverTrial t,int grown)
    {
        float left=t.Opening>0?t.Opening:foe.Attack,age=(t.Opening>0?2.2f:1.15f)-left;
        if(left<.12f)return new(left<.06f?1:0,Bestiary.Frees+grown);
        // Seconds at which each drawing ends. A longer wait begins again.
        age%=1.04f;
        int frame=age switch{<.1f=>7,<.2f=>0,<.36f=>1,<.44f=>3,<.5f=>4,<.62f=>5,<.74f=>6,<.86f=>7,<.94f=>1,_=>0};
        return new(frame,Bestiary.Trapped+grown);
    }
    /// <summary>The path of his blade. It shows where the sword is, not what it hurts.</summary>
    void Slash(V at,int side,float age)
    {
        // Three drawings: the whole swing, its last half, and what is left at the tip.
        int step=(int)(age*10);
        if(step>2)return;
        float from=step switch{0=>.04f,1=>.4f,_=>.7f},thick=step switch{0=>17,1=>12,_=>6};
        int ox=(int)at.X-cx+side*4,oy=(int)at.Y-cy-34;
        const float raised=-2.65f,level=.14f;
        for(int j=-84;j<=14;j++)for(int i=-84;i<=74;i++){
            float part=(MathF.Atan2(j,i)-raised)/(level-raised);
            if(part<from || part>1)continue;
            // The tip of the sword runs along the outer edge.
            float outer=81-10*part-step,deep=outer-MathF.Sqrt(i*i+j*j),wide=thick*MathF.Pow((part-from)/(1-from),.7f);
            if(deep<0 || deep>wide)continue;
            frame.SetPixel(ox+side*i,oy+j,Canvas.Ink(deep<wide*.28f && step<2?"ffffff":deep<wide*.62f?"c8dcd8":"7f98a4"));
        }
    }
    float briarFell=-1;
    /// <summary>What stays when he falls: a helmet full of rings.</summary>
    void BriarHusk(Foe foe)
    {
        int side=foe.Enemy.X<=240?1:-1,x=(int)foe.Enemy.X-cx,y=(int)foe.Enemy.Y-cy;
        // The fight no longer counts down his flash, so the drawing does.
        if(lastSeen.Remove(foe))briarFell=clock;
        Pedestal("Briar Knight",new(0,Bestiary.Emptied+3),side,x,y,0,clock-briarFell is >=0 and <.1f);
        for(int i=0;i<7;i++){
            float fall=(clock*.13f+i*.143f)%1;
            Box(x-34+i*41%68+(int)(5*MathF.Sin(clock*1.6f+i)),y-70+(int)(fall*70),2,1,i%3==0?"c85a40":"b0842f");
        }
    }

    partial void BriarLook(string folder,string save)
    {
        void Scene(string name,V at,V hero,int grown,Action<Foe,RiverTrial> set)
        {
            visit=Visit.Peek(save,"grove/5",hero,true);
            mill=null;titleActive=false;paused=false;clock=7;
            var foe=visit.Hero.Fight.Foes[0];
            var t=(RiverTrial)visit.Challenge;
            foe.Enemy=at;t.Regrown=grown;
            set(foe,t);
            Render();
            var watch=System.Diagnostics.Stopwatch.StartNew();
            for(int i=0;i<10;i++)Render();
            GD.Print($"{name} {watch.Elapsed.TotalMilliseconds/10:F1} ms");
            frame.SavePng(Path.Combine(folder,name+".png"));
        }
        V spot=new(222,150);
        Scene("0-first",spot,new(300,170),0,(f,t)=>{});
        Scene("0-sweep",spot,new(272,166),0,(f,t)=>f.Attack=1.72f);
        Scene("1-strike",spot,new(272,166),1,(f,t)=>f.Attack=1.5f);
        Scene("1-stuck",spot,new(282,170),1,(f,t)=>f.Attack=.7f);
        Scene("2-grows",spot,new(150,196),2,(f,t)=>t.Clock=6);
        Scene("2-stands",spot,new(300,190),2,(f,t)=>f.Life=5);
        Scene("3-stands",spot,new(310,186),3,(f,t)=>f.Life=3);
        Scene("4-hollow",spot,new(300,186),3,(f,t)=>f.Life=0);
    }
}
