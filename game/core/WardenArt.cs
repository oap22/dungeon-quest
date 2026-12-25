using Godot;
using System;
using V=System.Numerics.Vector2;

static partial class Bestiary
{
    /// <summary>What a Warden does. Add it as the rank of the pose. The frames of <see cref="Pose"/> still give the breath, the windup and the blow.</summary>
    internal const int Keeps=0,Dazed=1,Alone=2,Fallen=3,Glances=4;
    const string Bright="1a2030 3e4a62 7484a0 b4c4d4 f4fafc",BrightFar="121724 2a344a 4e5c76 7a8aa2 a8b8c8",Vow="3e2410 84581e c4923a f0cc6c fff6c8",
        TealCape="081c20 123a3c 1f625c 3c9084 7cc8b0",TealFar="061416 0c2a2e 164844 286a62 4c9484",RedCape="200810 4c101c 84202a b84440 e88068",RedFar="16060c 340c16 5c161e 8a302e b8584a",
        Braid="4a2c10 946424 d0a044 f4d880 fffac8",Plume="280a10 641420 a82a2c dc5c40 ffa878",Strap="22161a 44302c 6e5040 987458 c49c78";
    static void Wardens()
    {
        All["Aldric"]=new(180,140,122,19,Aldric);
        All["Lyra"]=new(190,140,122,15,Lyra);
    }
    /// <summary>More frames than <see cref="Pose"/> has: a breath of eight, two of a run, and two of the stop after it.</summary>
    internal const int Runs=24,Stops=26,Turns=28;
    static (float Step,float Lift,float Wind,float Hit,float Breath) Bear(Pose p)=>p.Frame switch{
        Turns=>(0,0,0,0,1),
        >=Stops=>(0,0,0,p.Frame==Stops?.75f:0,0),
        >=Runs=>(0,0,0,1,0),
        >=Calm=>(0,0,0,0,(1-MathF.Cos((p.Frame-Calm)*MathF.Tau/8))*1.6f),
        _=>(p.Step,p.Lift,p.Wind,p.Hit,p.Breath)};
    /// <summary>How far a loose part has swung in the breath. A part that hangs lower comes later.</summary>
    static float Swing(Pose p,float late,float size)=>p.Frame==Turns?-size:p.Frame>=Runs?(p.Frame%2==0?size:-size):p.Frame>=Calm?size*MathF.Sin((p.Frame-Calm-late)*MathF.Tau/8):0;
    static int Folds(float u,float v)=>(int)MathF.Floor(v*3+u*1.5f+30)%3==0?-1:0;
    static void WardenLeg(Clay c,float hipX,float hip,float knee,float rise,float foot,float up,float r,bool far)
    {
        string metal=far?BrightFar:Bright;
        c.Tube(metal,hipX,hip,r,knee,rise-up*.5f,r*.84f);
        c.Tube(metal,(u,v)=>Math.Abs(v)<.14f?1:0,knee,rise-up*.5f,r*.82f,foot,-5-up,r*.7f);
        c.Ball(knee+1,rise-up*.5f,r*.82f,r*.78f,metal);c.Spike(Vow,knee+r*.55f,rise-up*.5f,-.3f,r,r*.55f,3);
        c.Line(knee-r*.6f,rise+r*.8f-up*.5f,knee+r*.6f,rise+r*.7f-up*.5f,"c4923a");
        c.Tube(metal,(u,v)=>(int)(u*9)%2==0?-1:0,foot-3,-3.4f-up,r*.64f,foot+3,-2.8f-up,r*.58f,foot+r*1.7f,-1.7f-up,1.7f);
    }
    /// <summary>Aldric stands behind a shield that is as wide as a door.</summary>
    static void Aldric(Clay c,Pose p)
    {
        int mode=p.Rank;
        var (s,lift,w,h,breath)=Bear(p);
        bool down=mode==Fallen,dazed=mode==Dazed,runs=p.Frame==11||p.Frame is >=Runs and <Stops,past=p.Frame==Stops,back=p.Frame==Stops+1;
        if(dazed)s=Swing(p,0,1);
        // Before he runs he goes down behind the shield in three clear steps.
        float dip=(down?21:dazed?4:0)+(w>.8f?7:w>.5f?5.4f:w>0?2.8f:0)+5*h+breath*.5f+(back?2:0),lean=down?7:dazed?-5+s:5*w+14*h-1+(runs?5:past?4:back?-3:0),hip=-27+dip*.72f,sx=lean,sy=-51+dip;
        // A short, heavy cape.
        for(int i=-3;i<=2;i++){
            float hem=sx-9+i*6.6f-14*h-3*w+s*(1+.3f*i)+(dazed?0:Swing(p,2+i*.6f,1.4f)),low=-9-(i*i%3)*2+(down?7:0)-(runs?3+i:0);
            c.Tube(i%2==0?TealFar:TealCape,Folds,sx-7+i*3.8f,sy-1,5,sx-11+i*5.2f-6*h,(sy+low)*.5f,6,hem,low-3,5.4f);
            c.Line(hem-5,low+1,hem+4,low+1,"c4923a");
        }
        WardenLeg(c,lean*.5f+6,hip,down?20:lean*.4f+11+4*h,down?-15:-14,down?17:13+10*h,down?0:Math.Max(0,-lift)*1.2f*(1-w)*(1-h),6.6f,true);
        // The sword arm. He hardly ever needs it.
        float gx=down?-20:dazed?-22:sx-17-5*w-3*h,gy=down?-7:dazed?-18+s:sy+25-2*w,angle=down?.12f:dazed?1.9f:mode==Alone?-2.2f-.4f*w+2.4f*h:2.35f;
        if(mode==Alone&&!down){gx=sx-19-3*w+34*h;gy=sy+6-14*w+16*h;angle=-1.9f-.8f*w+2.1f*h;}
        void Sword()
        {
            float ca=MathF.Cos(angle),sa=MathF.Sin(angle),length=mode==Alone?44:32;
            c.Tube(Strap,gx-ca*7,gy-sa*7,1.7f,gx+ca*3,gy+sa*3,1.7f);c.Ball(gx-ca*9,gy-sa*9,2.4f,2.4f,Vow);
            // Alone he carries her saber.
            if(mode==Alone)Saber(c,gx,gy,angle,length);
            else c.Plate("28334a 5a6c88 98acc4 d4e4f0 ffffff",2,(u,v)=>{float k=(u-gx)*-sa+(v-gy)*ca;return k<-.4f?1:k>.8f?-1:0;},gx+ca*4-sa*3,gy+sa*4+ca*3,gx+ca*(length-7)-sa*2.4f,gy+sa*(length-7)+ca*2.4f,gx+ca*length,gy+sa*length,gx+ca*(length-7)+sa*2.4f,gy+sa*(length-7)-ca*2.4f,gx+ca*4+sa*3,gy+sa*4-ca*3);
            c.Tube(Vow,gx+ca*4-sa*6,gy+sa*4+ca*6,1.4f,gx+ca*4,gy+sa*4,2,gx+ca*4+sa*6,gy+sa*4-ca*6,1.4f);
        }
        WardenLeg(c,lean*.5f-6,hip,down?-3:lean*.4f-7-3*h,down?-5:-14,down?-16:-12-9*h-6*w,down?0:Math.Max(0,lift)*1.2f*(1-w)*(1-h),6.8f,false);
        // Skirt of plates, a tabard, and a chest like a barrel.
        for(int i=-2;i<=2;i++)c.Plate(i%2==0?Bright:BrightFar,2,lean*.5f+i*5-3.4f,hip-5,lean*.5f+i*5+3.4f,hip-5,lean*.45f+i*6.2f+4,hip+8-Math.Abs(i),lean*.45f+i*6.2f-4,hip+8-Math.Abs(i));
        c.Plate(TealCape,2,(u,v)=>(int)MathF.Floor(u*.45f+90)%3==0?-1:0,lean*.5f-5,hip-4,lean*.5f+5,hip-4,lean*.35f+5-s*.6f+Swing(p,2,.8f),hip+15,lean*.35f+Swing(p,2,.9f),hip+19,lean*.35f-5-s*.6f+Swing(p,2,.8f),hip+15);
        c.Plate(Vow,2,lean*.5f-1.3f,hip-4,lean*.5f+1.3f,hip-4,lean*.35f+1.2f,hip+16,lean*.35f-1.2f,hip+16);
        c.Tube(Bright,(u,v)=>u is >.42f and <.48f?-2:0,lean*.5f,hip-2,12,(lean*.5f+sx)/2,(hip+sy)/2,12.6f,sx,sy+4,14);
        c.Line(sx-10,sy+2,sx+10,sy+2,"c4923a");c.Line(sx,sy+3,sx,sy+15,"f4fafc");c.Line(sx-9,sy+7,sx-3,sy+15,"3e4a62");c.Line(sx+9,sy+7,sx+3,sy+15,"3e4a62");
        c.Line(sx-7,sy+11,sx+4,sy+7,"1a2030");
        c.Tube(Strap,lean*.5f-11,hip-3,2,lean*.5f,hip-2,2.2f,lean*.5f+11,hip-3,2);c.Ball(lean*.5f,hip-2,3.2f,3,Vow);
        for(int d=1;d>=-1;d-=2){
            string metal=d>0?BrightFar:Bright;
            for(int i=2;i>=0;i--)c.Ball(sx+d*(15+i*1.3f),sy+1+i*3.2f,9-i*.9f,6.6f-i*.5f,metal,d*.35f);
            c.Tube(Vow,sx+d*10,sy-5,1.4f,sx+d*17,sy-7,1.8f,sx+d*23,sy-3,1.2f);
            c.Ball(sx+d*17,sy-2,2.6f,2.6f,Vow);
        }
        Helm(c,p,sx+1+(down?4:dazed?-1:h*3)-(p.Frame==Turns?2:0),sy-13+(down?7:0)+2*w,1.08f,down,dazed,w>0||h>0);
        if(!down&&mode==Alone&&w>0)Sword();
        float ox=sx-14,oy=sy+5,mx=(ox+gx)/2-(w>0?5:3),my=(oy+gy)/2+3;
        c.Tube(Bright,ox,oy,5.6f,mx,my,4.8f,gx,gy,3.9f);c.Ball(mx,my,4.8f,4.6f,Bright);c.Spike(Vow,mx-1,my+1,2.6f,5,3,3);
        if(down||mode!=Alone||w<=0)Sword();
        c.Ball(gx,gy,4.2f,3.9f,Bright);
        // The shield, held low before he runs.
        float bx=down?28:dazed?sx+25:sx+15-3*w+8*h,by=down?-14:dazed?sy+30:sy+14+5*w+3*h+Swing(p,2,.9f),tilt=down?1.15f:dazed?.55f:.10f*w+.16f*h;
        c.Tube(BrightFar,sx+13,sy+5,5.2f,(sx+13+bx)/2+3,(sy+5+by)/2+3,4.6f,bx,by,3.8f);
        // When he is down, his sister has it.
        if(p.Frame==Turns)Greatshield(c,sx+9,sy+13,0,1,.34f);else if(!down)Greatshield(c,bx,by,tilt,1);else c.Ball(bx-6,by+6,4,3.6f,BrightFar);
    }
    static void Saber(Clay c,float gx,float gy,float a,float length)
    {
        // Long, thin and curved, like the first bit of a moon.
        const int n=8;
        var edge=new float[(n+1)*4];
        for(int i=0;i<=n;i++){
            float t=i/(float)n,l=4+(length-4)*t,b=-MathF.Sin(t*1.9f)*5.5f+t*2,wide=(1-t*t)*2.1f+.3f;
            float X(float k)=>gx+MathF.Cos(a)*l-MathF.Sin(a)*k;
            float Y(float k)=>gy+MathF.Sin(a)*l+MathF.Cos(a)*k;
            edge[i*2]=X(b-wide);edge[i*2+1]=Y(b-wide);
            edge[edge.Length-2-i*2]=X(b+wide);edge[edge.Length-1-i*2]=Y(b+wide);
        }
        c.Plate("3a4660 7e92b0 bcd0e0 eef8ff ffffff",2,edge);
    }
    /// <summary>The greatshield. The model is also used alone, when it lies on the floor.</summary>
    /// <param name="face">1 shows the whole front. A small number shows it from the edge.</param>
    static void Greatshield(Clay c,float x,float y,float tilt,float size,float face=1)
    {
        float cos=MathF.Cos(tilt),sin=MathF.Sin(tilt);
        float[] At(params float[] q)
        {
            var o=new float[q.Length];
            for(int i=0;i<q.Length;i+=2){float a=q[i]*size*face,b=q[i+1]*size;o[i]=x+a*cos-b*sin;o[i+1]=y+a*sin+b*cos;}
            return o;
        }
        (float U,float V) Own(float u,float v){u-=x;v-=y;return ((u*cos+v*sin)/size/face,(v*cos-u*sin)/size);}
        c.Plate(Vow,2,At(-15,-22,-6,-25,6,-25,15,-22,16,8,11,20,0,29,-11,20,-16,8));
        if(face<.6f){
            // Seen from the edge it is one lit plane, one plane in shade and a boss that stands out between them.
            c.Plate(Bright,3,At(-11,-20,1,-23,1,25,-9,17,-12,7));
            c.Plate(BrightFar,2,At(1,-23,11,-20,12,7,9,17,1,25));
            c.Ball(x-1,y-4.5f,3,5,Vow);
            return;
        }
        c.Plate(Bright,2,(u,v)=>{var (a,b)=Own(u,v);return (a<-7?1:a>7?-1:0)+((int)(a*2+b*3+400)%23==0?-1:0);},At(-13,-20,-5,-23,5,-23,13,-20,14,7,9.5f,18,0,26,-9.5f,18,-14,7));
        // A cross of gold, a boss in the middle, and rivets on the rim.
        c.Plate(Vow,2,At(-2.6f,-22,2.6f,-22,2.6f,24,0,26,-2.6f,24));c.Plate(Vow,2,At(-13,-7,13,-7,13,-2,-13,-2));
        c.Ball(x+4.5f*sin,y-4.5f*cos,5.4f*size*face,5.4f*size,Vow);c.Ball(x+4.5f*sin-.6f,y-4.5f*cos-.6f,3*face,3,TealCape);
        foreach(var (a,b) in new[]{(-14f,-17f),(14f,-17f),(-14.6f,0f),(14.6f,0f),(-12f,15f),(12f,15f)}){var q=At(a,b);c.Dot(q[0],q[1],1,1,"fff6c8");}
        // The dents that only one person ever gave him.
        foreach(var (a,b,e,f) in new[]{(-10f,-16f,-5f,-11f),(6f,3f,11f,10f),(-9f,5f,-5f,14f)}){var q=At(a,b,e,f);c.Line(q[0],q[1],q[2],q[3],"3e4a62");c.Line(q[0]+1,q[1],q[2]+1,q[3],"f4fafc");}
    }
    static void Helm(Clay c,Pose p,float x,float y,float k,bool down,bool dazed,bool angry)
    {
        bool runs=p.Frame==11||p.Frame is >=Runs and <Stops;
        c.Tube(BrightFar,x-1,y+9*k,5*k,x,y+6*k,4.6f*k);
        for(int i=0;i<6;i++){
            float wave=runs?(p.Frame%2==0?1:-1)*(i%2==0?1.4f:-1.4f):MathF.Sin((p.Frame-1)*MathF.Tau/8-i*.8f)*1.6f,h=Bear(p).Hit*(runs?1.6f:1);
            c.Tube(Plume,(u,v)=>(int)(u*13+i)%3==0?-1:0,x,y-9*k,1.6f,x-4-i*1.6f,y-18*k+i*.8f,2.6f,x-12-i*2.2f-6*h,y-19*k+i*3.4f+wave*.4f-(runs?i*.8f:0),2.5f,x-17-i*1.6f-10*h,y-12*k+i*4.4f+wave-(runs?6+i*1.2f:0),.7f);
        }
        c.Tube(Vow,x-3,y-9*k,1.7f,x+1,y-11*k,2.3f,x+4,y-9*k,1.7f);
        c.Ball(x,y,8.6f*k,9.8f*k,Bright);
        c.Plate(Bright,2,x-6*k,y+1,x+7*k,y+1,x+6*k,y+9*k,x+1,y+13*k,x-5*k,y+9*k);
        c.Plate(Vow,2,x+.4f,y-10*k,x+3,y-10*k,x+3,y+11*k,x+.4f,y+11*k);
        c.Dot(x-6*k,y-2,(int)(14*k),3,"06060c");
        if(!down){string eye=angry?"ffffff":dazed?"8a94b0":"c8e8ff";c.Dot(x-3,y-1,3,1,eye);c.Dot(x+4,y-1,3,1,eye);}
        for(int i=0;i<3;i++){c.Dot(x-3,y+4+i*2,1,1,"1a2030");c.Dot(x+5,y+4+i*2,1,1,"1a2030");}
    }
    /// <summary>Lyra is light on her feet, and looks at you before she goes.</summary>
    static void Lyra(Clay c,Pose p)
    {
        int mode=p.Rank;
        var (s,lift,w,h,breath)=Bear(p);
        bool down=mode==Fallen,dazed=mode==Dazed,looks=mode==Glances||w>0,runs=p.Frame==11||p.Frame is >=Runs and <Stops,past=p.Frame==Stops,back=p.Frame==Stops+1,turns=p.Frame==Turns;
        if(dazed)s=Swing(p,0,1);
        float dip=(down?20:dazed?5:0)+8*w+7*h+breath*.5f+(back?2:0),lean=down?6:dazed?-6+s:-6*w+17*h+(past?4:back?-3:0),hip=-29+dip*.7f,sx=lean,sy=-51+dip;
        for(int i=-2;i<=2;i++){
            float hem=sx-9+i*5.4f-26*h+6*w+s*(1.4f+.4f*i)+(dazed?0:Swing(p,2+i*.7f,runs?1:1.7f)),low=-3-(i*i%3)*3-14*h+(down?3:0)+(runs?Swing(p,0,1.2f)*(i%2==0?1:-1):0);
            c.Tube(i%2==0?RedFar:RedCape,Folds,sx-5+i*2.6f,sy,3.8f,sx-9+i*4f-11*h+2*w,(sy+low)*.5f,4.8f,hem,low-3,4.2f);
            c.Spike(RedCape,hem-1,low-1,1.7f-i*.12f,5+i*i%3*2,4,1);
        }
        WardenLeg(c,lean*.5f+3.6f,hip,down?15:lean*.4f+9+7*h-3*w,down?-15:-15+3*h,down?13:8+19*h+3*w,down?0:Math.Max(0,-lift)*1.8f*(1-w)*(1-h),4.9f,true);
        // The empty hand is held out for balance.
        float ex=down?sx+16:sx+14-5*w-20*h,ey=down?sy+16:sy+13+2*w-4*h,fx=down?sx+18:dazed?sx+13:sx+21+4*w-46*h,fy=down?-4:dazed?sy+24:sy+5+3*w-3*h+s+Swing(p,1,.8f);
        // In a turn she draws both elbows in.
        if(turns)(ex,ey,fx,fy)=(sx+13,sy+12,sx+10,sy+17);
        c.Tube(BrightFar,sx+8,sy+3,3.8f,ex,ey,3.3f,fx,fy,2.7f);c.Ball(ex,ey,3.4f,3.2f,BrightFar);c.Ball(fx,fy,2.9f,2.7f,BrightFar);
        for(int i=-1;i<=1;i++)c.Tube(BrightFar,fx,fy,1.3f,fx+(h>0?-5:5),fy-1+i*2.6f,.8f);
        // Alone she carries his shield on her back, and it is much too big.
        if(mode==Alone)Greatshield(c,sx-15-5*h,sy+16,-.28f+.3f*h,.82f);
        WardenLeg(c,lean*.5f-3.6f,hip,down?-3:lean*.3f-5-8*h+2*w,down?-5:-14,down?-15:-9-20*h-6*w,down?0:Math.Max(0,lift)*1.8f*(1-w)*(1-h)+(h>0?3:0),5,false);
        for(int i=-1;i<=1;i++)c.Plate(i==0?Bright:BrightFar,2,lean*.5f+i*5-3,hip-4,lean*.5f+i*5+3,hip-4,lean*.4f+i*6.6f+3.6f,hip+7,lean*.4f+i*6.6f-3.6f,hip+8);
        c.Plate(RedCape,2,(u,v)=>(int)MathF.Floor(u*.5f+90)%3==0?-1:0,lean*.5f-4,hip-3,lean*.5f+4,hip-3,lean*.35f+4-s-4*h,hip+16,lean*.35f-1-4*h,hip+20,lean*.35f-5-s-4*h,hip+15);
        c.Plate(Vow,2,lean*.5f-1.1f,hip-3,lean*.5f+1.1f,hip-3,lean*.35f+.6f-s*.5f-3*h,hip+17,lean*.35f-1.6f-s*.5f-3*h,hip+17);
        c.Tube(Bright,(u,v)=>u is >.36f and <.44f?-2:0,lean*.5f,hip-2,7.4f,(lean*.5f+sx)/2,(hip+sy)/2,6.8f,sx,sy+3,9.4f);
        c.Line(sx-6,sy+1,sx+6,sy+1,"c4923a");c.Line(sx-5,sy+4,sx,sy+10,"3e4a62");c.Line(sx+5,sy+4,sx,sy+10,"3e4a62");c.Line(sx,sy+2,sx,sy+9,"f4fafc");
        c.Tube(Strap,lean*.5f-7.4f,hip-3,1.6f,lean*.5f,hip-2,1.8f,lean*.5f+7.4f,hip-3,1.6f);c.Ball(lean*.5f,hip-2,2.4f,2.3f,Vow);
        for(int d=1;d>=-1;d-=2){string metal=d>0?BrightFar:Bright;for(int i=1;i>=0;i--)c.Ball(sx+d*(9.4f+i),sy+1+i*2.6f,5.6f-i*.7f,4.2f-i*.4f,metal,d*.4f);c.Line(sx+d*6,sy+2,sx+d*13,sy+3,"c4923a");}
        float hx=sx+1+(looks?1:0)+(down?4:0)-(turns?1:0),hy=sy-13+(down?6:0);
        Helm(c,p,hx,hy,.86f,down,dazed,looks||h>0);
        // The braid is as long as her back, tied with gold.
        {
            float px=hx-6,py=hy-1;
            for(int i=0;i<9;i++){
                float t=(i+1)/9f,q=hx-7-3*MathF.Sin(t*2.2f)-34*h*t+5*w*t+s*1.8f*t+(dazed?0:Swing(p,1+t*2,1.5f)*t),r=hy-1+38*t-22*h*t*t;
                c.Ball((px+q)/2,(py+r)/2,2.9f-.9f*t,3-.5f*t,Braid,i%2==0?.7f:-.7f);(px,py)=(q,r);
            }
            c.Ball(px,py,2,1.6f,Vow);c.Tube(Braid,px,py,1.6f,px-1-3*h,py+5,.6f);
        }
        float gx,gy,angle;
        if(down)(gx,gy,angle)=(sx-14,-8,.05f);
        else if(dazed)(gx,gy,angle)=(sx-15,sy+25+s,1.85f);
        else if(turns)(gx,gy,angle)=(sx+9,sy+13,-1.5f);
        else if(h>0)(gx,gy,angle)=(sx+22+4*h,sy+3,.02f);
        else if(w>0)(gx,gy,angle)=(sx-16-5*w,sy+4-3*w,-.10f*w);
        else(gx,gy,angle)=(sx-15+Swing(p,1,.5f),sy-9+s*.5f+Swing(p,3,.5f),-1.05f+Swing(p,0,.035f));
        float ox=sx-9,oy=sy+3,mx=(ox+gx)/2-(h>0?0:turns?8:6),my=(oy+gy)/2+(h>0?3:6);
        void Blade(){float ca=MathF.Cos(angle),sa=MathF.Sin(angle);c.Tube(Strap,gx-ca*6,gy-sa*6,1.4f,gx+ca*3,gy+sa*3,1.4f);if(turns)c.Plate("3a4660 7e92b0 bcd0e0 eef8ff ffffff",3,gx-.6f,gy-4,gx+1.6f,gy-4,gx+3.4f,gy-34,gx+4,gy-47,gx+1.4f,gy-34);else Saber(c,gx,gy,angle,47);
            c.Tube(Vow,gx-ca*6,gy-sa*6,1.2f,gx-ca*2-sa*-4.5f,gy-sa*2-ca*4.5f*-1,1.1f,gx+ca*4-sa*3,gy+sa*4+ca*3,1.4f,gx+ca*4+sa*3,gy+sa*4-ca*3,1.2f);}
        if(w>0)Blade();
        c.Tube(Bright,ox,oy,3.9f,mx,my,3.4f,gx,gy,2.8f);c.Ball(mx,my,3.5f,3.3f,Bright);c.Spike(Vow,mx-1,my+1,2.6f,4,2.4f,3);
        if(w<=0&&!down)Blade();
        c.Ball(gx,gy,3.1f,2.9f,Bright);
    }
}

// The Twin Wardens: two knights with one shadow between them. A fight gives the places and the times.
public partial class Room
{
    static float Fleck(int a,int b)
    {
        uint h=(uint)(a*374761393+b*668265263);
        h=(h^h>>13)*1274126177;
        return ((h^h>>16)&0xffff)/65536f;
    }
    /// <summary>One Warden.</summary>
    /// <param name="sunk">0 stands on the floor. 1 is all the way inside the shadow. Use it for the change of places.</param>
    /// <summary>The way each Warden looked last, and since when.</summary>
    readonly (int Side,float Since)[] turned=new (int,float)[2];
    void DrawWarden(string name,V at,int side,Pose pose,float sunk=0,bool hurt=false)
    {
        var kind=Bestiary.All[name];
        // The chapter gives two frames for a rest and one for a run. Here they get their breath and their speed.
        int who=name=="Aldric"?0:1;
        var (still,held)=Bearing(who,at,pose.Frame);
        if(pose.Rank!=Bestiary.Fallen){
            if(pose.Frame is 2 or 3 && (still || pose.Frame!=((int)(clock*8+who*3)&7)))pose=new(Bestiary.Calm+((int)(clock*5+who*3)&7),pose.Rank);
            else if(pose.Frame==11 && pose.Rank!=Bestiary.Alone)pose=new(Bestiary.Runs+((int)(clock*12)&1),pose.Rank);
            else if(pose.Frame==12)pose=new(Bestiary.Stops+(held<.09f?0:1),pose.Rank);
        }
        // Nobody flips a shield or a saber at once. For a moment it is seen from the edge, and what hangs from them still trails the old way.
        ref var last=ref turned[who];
        if(last.Side==0 || clock<last.Since)last=(side,-9);
        if(last.Side!=side)last=(side,clock);
        bool settled=who==0?pose.Rank is Bestiary.Keeps or Bestiary.Alone && pose.Frame is not (11 or 12):pose.Rank is Bestiary.Keeps or Bestiary.Alone or Bestiary.Glances && (pose.Frame<8 || pose.Frame is >=Bestiary.Calm and <Bestiary.Runs);
        if(settled && clock-last.Since<.08f && sunk<=0){pose=new(Bestiary.Turns,who==0?Bestiary.Keeps:pose.Rank);side=-side;}
        var body=Model(name,pose,side).Body;
        if(hurt)body=Flash(body);
        int down=(int)(sunk*96),shown=kind.Foot+4-down;
        if(sunk<=0)shown=kind.Height;
        if(shown<=0)return;
        frame.BlendRect(body,new(0,0,kind.Width,shown),new((int)at.X-kind.Width/2,(int)at.Y-kind.Foot+down));
        if(sunk<=0)return;
        // The floor closes round him like black water.
        for(int k=0;k<2;k++)for(int i=0;i<44;i++){
            float a=i*MathF.Tau/44,r=kind.Girth+4+k*7+2*MathF.Sin(clock*9+k);
            Box((int)(at.X+r*MathF.Cos(a)),(int)(at.Y+2+r*.36f*MathF.Sin(a)),2,1,k==0?"9a7ad8":"4a3478");
        }
    }
    /// <summary>The one shadow that both of them have. It lies on the floor, so draw it first.</summary>
    /// <param name="thin">0 is one thick shadow. Near 1 it is a thread in the middle, just before they change places.</param>
    /// <param name="arms">How far its arms reach out, from 0 to 1.</param>
    /// <param name="eyes">The shadow is awake.</param>
    void WardenShadow(V a,V b,float thin=0,float arms=1,bool eyes=true)
    {
        var way=b-a;
        float length=Math.Max(1,way.Length());
        way/=length;
        var side=new V(-way.Y,way.X);
        Color ink=Canvas.Ink("05030c"),rim=Canvas.Ink("7a56c8"),glow=Canvas.Ink("2a1a4c");
        // Every arm is a curve of circles. All parts go into one field, so the rim runs round the whole shape.
        var dots=new System.Collections.Generic.List<(V At,float R)>();
        for(float t=0;t<=1;t+=2.5f/length){
            float mid=MathF.Pow(MathF.Sin(t*MathF.PI),.8f),r=20-mid*(3+15*thin)+1.4f*MathF.Sin(t*17+clock*2.2f)*(1-thin);
            dots.Add((a+(b-a)*t+side*(mid*(6+4*MathF.Sin(clock*.9f))),Math.Max(1.2f,r)));
        }
        const int count=6;
        for(int i=0;i<count;i++){
            float t=(i+.5f)/count,mid=MathF.Sin(t*MathF.PI),d=side.Y>=0?1:-1;
            var from=a+(b-a)*t+side*(d*6);
            // It has more arms than they do. They feel their way over the floor.
            var to=from+side*(d*(34+13*MathF.Sin(i*2.3f+clock*.7f))*arms)+way*((i-(count-1)*.5f)*11*arms+7*MathF.Sin(clock*.8f+i*1.7f));
            var bend=(from+to)*.5f+way*(12*MathF.Sin(i*1.9f+clock*.5f));
            for(float u=0;u<=1;u+=.03f){var q=from*(1-u)*(1-u)+bend*(2*u*(1-u))+to*u*u;dots.Add((q,Math.Max(1.3f,(6.4f-4.4f*u)*(1-.5f*thin*mid)*Math.Min(1,arms*1.6f))));}
            if(arms<.3f)continue;
            var fore=V.Normalize(to-bend);
            dots.Add((to,3.8f));
            for(int k=-2;k<=2;k++){float g=k*.5f+.1f*MathF.Sin(clock*3+k+i),cos=MathF.Cos(g),sin=MathF.Sin(g);var f=new V(fore.X*cos-fore.Y*sin,fore.X*sin+fore.Y*cos);for(float u=0;u<=9;u+=1)dots.Add((to+f*u,1.7f-u*.1f));}
        }
        float x0=1e9f,x1=-1e9f,y0=1e9f,y1=-1e9f;
        foreach(var (q,r) in dots){x0=Math.Min(x0,q.X-r);x1=Math.Max(x1,q.X+r);y0=Math.Min(y0,q.Y-r);y1=Math.Max(y1,q.Y+r);}
        int left=(int)x0-3,top=(int)y0-3,wide=(int)x1-left+4,high=(int)y1-top+4;
        var field=new bool[wide*high];
        foreach(var (q,r) in dots)for(int j=(int)(-r*.62f);j<=r*.62f;j++)for(int i=(int)-r;i<=r;i++){
            if(i*i+j*j/.3844f>r*r)continue;
            field[((int)MathF.Round(q.Y)+j-top)*wide+(int)MathF.Round(q.X)+i-left]=true;
        }
        for(int j=1;j<high-1;j++)for(int i=1;i<wide-1;i++){
            int at=j*wide+i;
            if(field[at]){
                bool edge=!field[at-wide]||!field[at-1]||!field[at+1]||!field[at+wide];
                float n=Fleck((i+left)/2,(j+top)/2);
                frame.Tint(i+left,j+top,edge?glow:ink,edge?.9f:.93f);
                // A few stars are lost in it.
                if(!edge && n>.985f && MathF.Sin(clock*2+n*900)>-.3f)frame.SetPixel(i+left,j+top,Canvas.Ink("8a7ac0"));
            }else if(field[at-wide]||field[at-1]||field[at+1]||field[at+wide])frame.Tint(i+left,j+top,rim,.55f+.25f*MathF.Sin(clock*3+i*.1f));
        }
        if(!eyes||thin>.8f)return;
        var look=(a+b)*.5f+side*7;
        if((clock+.7f)%4.3f<.13f)return;
        for(int d=-1;d<=1;d+=2){Box((int)(look.X+way.X*d*13)-3,(int)(look.Y+way.Y*d*13)-1,6,2,"e8e0ff");frame.Glow((int)(look.X+way.X*d*13),(int)(look.Y+way.Y*d*13),9,6,Canvas.Ink("a890ff"),.5f);}
    }
    /// <summary>The ground that a charge or a lunge will hit. The two edges are exact.</summary>
    /// <param name="half">Half the width of the lane.</param>
    void WardenLane(V from,V to,float half,float progress,bool saber)
    {
        var way=to-from;
        float length=way.Length();
        if(length<1)return;
        way/=length;
        var side=new V(-way.Y,way.X);
        string edge=progress>.75f?"fff6d0":"ffb754";
        for(float t=0;t<length*Math.Min(1,progress*1.5f);t++){
            if((int)t%6<4)foreach(int d in new[]{-1,1}){var q=from+way*t+side*(d*half);Box((int)q.X,(int)q.Y,2,1,edge);}
            // The shield pushes a wave of dust. The saber leaves one thin line of light.
            if(saber){if((int)t%3!=0){var q=from+way*t;Box((int)q.X,(int)q.Y,1,1,"dcefff");}}
            else if((int)(t+clock*60)%22<5){float k=(int)((t+clock*60)/22)*37%(int)(half*2)-half;var q=from+way*t+side*k;Box((int)q.X,(int)q.Y,4,1,"c9bda4");}
        }
        for(int k=0;k<3;k++){
            var q=from+way*(length*(.35f+.2f*k));
            for(int i=0;i<6;i++)foreach(int d in new[]{-1,1}){var r=q-way*i+side*(d*i);Box((int)r.X,(int)r.Y,2,1,edge);}
        }
    }
}
