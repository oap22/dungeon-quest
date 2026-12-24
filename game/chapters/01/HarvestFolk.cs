using System;

// The folk of the Willowbrook fields. Each one is still doing what it did on its last day.
static partial class Bestiary
{
    const string Husk="70492a ad7a34 d9aa4c f4d176 fff3ba",Pale="5c4a50 947c78 c9b3a0 ead9c0 fff6e2",Boot="17111c 241a26 382936 503c48 745c62",
        Whetted="2e3a4e 566c82 96acba d6e4e6 ffffff",Sash="3c1520 6a2028 a23a34 cc5f48 ee9a74";
    static string Tones(string ramp,int i)=>ramp.Split(' ')[i];

    /// <summary>A thin farm hand with a face worn smooth and a scythe longer than he is.</summary>
    static void Mower(Clay c,Pose p)
    {
        const string smock="26301f 3f4d2e 61723f 8b9a5a c0c98a",cloth="1c1a22 2f2b30 48443f 676050 8f866a";
        bool cut=p.Hit>0;
        float lean=-4*p.Wind+(cut?p.Hit>.9f?6:4:0),dip=2*p.Wind+(cut?5:0),rock=p.Step*1.6f,hip=-21+dip*.6f;
        // Long legs. The front knee bends when the blade goes low.
        c.Tube(cloth,Far,4,hip,3.2f,7+lean*.3f,-11,2.8f,8-4*p.Wind+(cut?5:0),-3,2.4f);
        c.Ball(10-4*p.Wind+(cut?5:0),-2,4.4f,2.4f,Boot);
        c.Tube(cloth,Grain,-4,hip,3.4f,-5+lean*.2f,-11,3,-7-3*p.Wind,-3,2.5f);
        c.Ball(-5-3*p.Wind,-1.5f,4.6f,2.6f,Boot);
        float sx=lean+rock*.4f,sy=-46+dip+p.Breath*.5f;
        // The shaft: butt end first, then the heel where the blade sits, then the tip.
        float bx,by,hx,hy,mx,my,tx,ty;
        if(p.Hit>.9f)(bx,by,hx,hy,mx,my,tx,ty)=(-9,-38,28,-9,40,-2,56,-5);
        else if(cut)(bx,by,hx,hy,mx,my,tx,ty)=(-13,-34,20,-6,34,1,50,1);
        else if(p.Wind>0){
            float w=p.Wind;
            (bx,by,hx,hy)=(-6+24*w,-60+12*w,22-52*w,-12-12*w);
            (mx,my,tx,ty)=(hx-12,hy+3+3*w,hx-26,hy-4+4*w);
        }else(bx,by,hx,hy,mx,my,tx,ty)=(-15+rock,-59,21+rock,-12+p.Breath,33+rock,-6+p.Breath,46+rock,-11+p.Breath);
        float gx=bx+(hx-bx)*.3f,gy=by+(hy-by)*.3f,kx=bx+(hx-bx)*.62f,ky=by+(hy-by)*.62f;
        c.Tube(Pale,Far,sx+6,sy+3,2.9f,(sx+6+kx)/2+3,(sy+ky)/2+5,2.5f,kx,ky,2.2f);
        // A smock that hangs straight, with two worn folds.
        float hem=-15+dip*.3f;
        c.Plate(smock,2,(u,v)=>{float m=(u-sx*(-v-14)/32)/9;return Math.Abs(m-.45f)<.09f||Math.Abs(m+.4f)<.09f?-2:v>hem-3?-1:0;},
            sx-6,sy-2,sx+6,sy-2,sx+9,sy+3,9+sx*.3f,hem+1,3,hem-1,-3,hem+1,-10+sx*.2f,hem-1,sx-9,sy+3);
        // The face is still there. Nothing is on it.
        float fx=sx+2+p.Wind,fy=sy-8;
        c.Tube(Pale,Far,sx,sy,2.5f,fx,fy+4,2.5f);
        c.Ball(fx,fy,6.2f,7.4f,Pale,0,(u,v)=>v<-.25f?-1:0);
        c.Line(fx-1,fy+.5f,fx+1,fy+1,Tones(Pale,1));c.Line(fx+4,fy+1,fx+5,fy+.5f,Tones(Pale,1));
        c.Line(fx,fy+4.5f,fx+4,fy+4.5f,Tones(Pale,1));
        if(p.Wind>.5f||cut)for(int d=0;d<2;d++)c.Dot(fx-1+d*4,fy,2,2,"150d1c");
        // The brim is wide and frayed.
        c.Ball(fx,fy-5,16,3.6f,Husk,.07f,(u,v)=>(int)MathF.Floor(u*9+20)%2==0?-1:0);
        for(int i=0;i<5;i++)c.Spike(Husk,fx-12+i*6,fy-3.5f,i<2?2.6f:i>2?.5f:1.5f,5,1.8f,i%2==0?3:2);
        c.Ball(fx-.5f,fy-8,7.5f,7,Husk,.07f,(u,v)=>(int)MathF.Floor(v*5+20)%2==0?-1:0,.4f);
        c.Tube(Sash,fx-7,fy-6.5f,1.3f,fx+6.5f,fy-6,1.3f);
        // The blade is a thin moon.
        c.Tube(Wood,Grain,bx,by,1.8f,hx,hy,1.7f);
        var edge=new float[30];
        for(int i=0;i<10;i++){
            float t=i/9f,u=1-t;
            edge[i*3]=hx*u*u+2*mx*t*u+tx*t*t;edge[i*3+1]=hy*u*u+2*my*t*u+ty*t*t;edge[i*3+2]=3.4f*(1-t*.8f);
        }
        c.Tube(Whetted,(m,n)=>n*MathF.Sign(tx-hx)>.1f?1:-1,edge);
        c.Ball(hx,hy,2.4f,2.4f,Boot);
        c.Tube(Pale,sx-7,sy+3,3,(sx-7+gx)/2-5,(sy+gy)/2+4,2.7f,gx,gy,2.4f);
        c.Ball(gx,gy,2.9f,2.6f,Pale);c.Ball(kx,ky,2.8f,2.5f,Pale);
    }

    /// <summary>A plaited doll the size of a child. Its arms stay out, because it holds hands.</summary>
    static void CornDoll(Clay c,Pose p)
    {
        float hop=p.Frame<8?Math.Max(0,p.Lift)*2:0,w=p.Wind,h=p.Hit,y=-hop-2*w+3*h,sway=p.Step*1.4f+4*h;
        // The skirt is a tied sheaf.
        for(int i=-5;i<=5;i++){
            float x=i*2.3f-sway*.4f,foot=Math.Abs(i)%2;
            c.Tube(Husk,i%2==0?Far:null,sway*.2f+i*.55f,-17+y,1.6f,x*.75f,-8+y*.7f,1.9f,x,-1-foot-hop,1.5f);
        }
        for(int i=-2;i<=2;i++)c.Line(i*2.5f-sway*.2f,-13+y,i*4.6f-sway*.4f,-3-hop,Tones(Husk,i%2==0?0:1));
        float hand=-19+y-15*w+7*h,reach=19-6*w+3*h;
        for(int d=-1;d<=1;d+=2){
            float ex=d*(11-w),ey=-23+y-3*w+3*h;
            c.Tube(Husk,(u,v)=>(int)MathF.Floor(u*9+(v>0?.5f:0)+20)%2==0?-1:0,d*3+sway*.3f,-23+y,2.9f,ex+sway*.4f,ey,2.7f,d*reach+sway*.5f,hand,2.1f);
            c.Ball(d*reach+sway*.5f,hand,2.2f,2,Sash);
            for(int i=-1;i<=1;i++)c.Spike(Husk,d*reach+sway*.5f,hand,(d>0?0:3.14f)+i*.5f-d*w*.8f,4.5f,1.5f);
        }
        c.Plate(Husk,2,(u,v)=>(int)MathF.Floor((u+v)*.5f+90)%2==0?-1:0,sway*.3f-5,-27+y,sway*.3f+5,-27+y,sway*.2f+4,-16+y,sway*.2f-4,-16+y);
        c.Tube(Sash,sway*.2f-5,-17+y,1.6f,sway*.2f+5,-17+y,1.6f);
        c.Tube(Sash,sway*.2f+3,-16+y,1,sway*.1f+5,-10+y,.8f);
        // Two plaits run round the head. The eyes are two holes burned in it.
        float x0=sway*.6f,y0=-34+y,tilt=.12f*p.Step+.2f*w;
        for(int i=-3;i<=3;i++)c.Spike(Husk,x0+i*.8f,y0-6,-1.57f+i*.2f+tilt*.5f,11-Math.Abs(i),1.9f,i%2==0?3:2);
        c.Ball(x0,y0,8,7.8f,Husk,tilt,(u,v)=>(int)MathF.Floor((u+MathF.Abs(v)*.6f)*5+40)%3==0?-1:0);
        c.Tube(Sash,x0-3,y0-7,1.1f,x0+3,y0-7,1.1f);
        for(int d=0;d<2;d++){
            int wide=w>0||h>0?3:2;
            c.Dot(x0-2.5f+d*6,y0-1,wide,wide+1,"17111c");
            if(wide>2)c.Dot(x0-1.5f+d*6,y0,1,1,"fffbe0");
        }
        if(w>0||h>0)c.Ball(x0+.8f,y0+5,2.2f,.8f+1.4f*Math.Max(w,h),Boot);
        else c.Line(x0-2,y0+5,x0+4,y0+5,Tones(Husk,0));
    }

    /// <summary>A starved horse packed with straw. The plough comes behind it with nobody at the handles.</summary>
    static void PloughHorse(Clay c,Pose p)
    {
        const string hide="24161c 442a2a 6b4336 936148 c08d68";
        bool run=p.Hit>0;
        float gait=p.Hit>.9f?1:-1,w=p.Wind,bob=p.Breath*.8f+(run?-3:0)+w*1.5f,back=-3*w+(run?4:0);
        // The plough bites the ground.
        float qx=-52+back*.4f,qy=run?-1:0;
        c.Tube(Wood,Far,qx+4,-10+qy,1.9f,qx-8,-22+qy,1.7f,qx-20,-31+qy,1.5f);
        c.Plate(Whetted,1,qx-9,-9+qy,qx+5,-13+qy,qx+13,qy,qx-3,1+qy);
        c.Tube(Wood,Grain,qx+16,-15+qy,2.1f,qx+2,-11+qy,2.3f,qx-7,-22+qy,1.9f,qx-17,-34+qy,1.6f);
        c.Ball(qx+2,-10+qy,2.5f,2.5f,Boot);
        if(run)for(int i=0;i<5;i++)c.Ball(qx+10-i*5,-2-i%2*3,3-i*.3f,2,"2e1c18 4a2c20 6d4229 946038 b98550");

        void Leg(float x,float y,bool far,bool hind,float foot,float up)
        {
            float kx=(x+foot)/2+(hind?-3:2)+(up>6?4:0),ky=-15-up*.7f;
            c.Soft=!far;
            c.Tube(hide,far?Far:Grain,x,y,hind?7:6,(x*2+kx)/3,(y*2+ky)/3,4.2f,kx,ky,2.9f,foot,-5-up,2);
            c.Soft=false;
            c.Plate(Boot,far?1:2,foot-2.5f,-6-up,foot+2.5f,-6-up,foot+4,-up,foot-3.5f,-up);
        }
        float step=p.Step*3;
        float stamp=w>0?w>.9f?14:w>.6f?4:11:0;
        if(run){Leg(-19,-31+bob,true,true,-24-13*gait,gait>0?4:0);Leg(17,-32+bob,true,false,22+14*gait,gait>0?3:7);}
        else{Leg(-19,-31+bob,true,true,-19-step,Math.Max(0,p.Lift)*2);Leg(17,-32+bob,true,false,22+step-5*w,Math.Max(0,-p.Lift)*2);}

        // A tail of straw, a sunk barrel and ribs like a basket.
        for(int i=0;i<5;i++)c.Spike(Husk,-30+back,-42+bob+i,2.5f-i*.22f+p.Step*.1f+(run?.5f:0),17-i*1.5f,2.6f,i%2==0?3:2);
        c.Tube(hide,Fell,-23+back,-39+bob,9.5f,-5+back,-37+bob,9,14+back,-40+bob,11.5f);
        c.Ball(-24+back,-42+bob,8.5f,8,hide,0,Far);
        for(int i=0;i<6;i++){
            float x=-15+i*4.6f+back;
            c.Line(x,-45+bob,x-1.5f,-38+bob,Tones(hide,0));c.Line(x-1.5f,-38+bob,x+.5f,-31+bob,Tones(hide,0));
            c.Line(x+1,-45+bob,x-.5f,-38+bob,Tones(hide,3));
        }
        // The hide has split. Straw is all there is inside.
        void Split(float x,float y,float r,int n,float way)
        {
            c.Ball(x,y,r*.8f,r,Boot);
            for(int i=0;i<n;i++)c.Spike(Husk,x,y+r*.3f,way+(i-(n-1)/2f)*.36f,r*2+3+i%2*2,2,i%2==0?3:2);
        }
        Split(-8+back,-30+bob,3,5,1.6f);Split(-21+back,-45+bob,2.6f,4,-2);
        Split(10+back,-34+bob,3.2f,5,1.2f);
        if(run){Leg(-22,-31+bob,false,true,-28+15*gait,gait>0?0:5);Leg(16,-32+bob,false,false,24-15*gait,gait>0?6:2);}
        else{Leg(-22,-31+bob,false,true,-25+step,Math.Max(0,-p.Lift)*2);Leg(16,-32+bob,false,false,17-step+(stamp>0?5:0),stamp>0?stamp:Math.Max(0,p.Lift)*2);}

        // The neck hangs low at rest, comes up before the charge and drives forward in it.
        float nx=29+back+(run?6:0)-2*w,ny=-54+bob-8*w+(run?11:0)+p.Breath,hx=nx+8,hy=ny-2+(run?1:0),snout=run?.15f:.55f-.25f*w;
        c.Tube(hide,Grain,14+back,-43+bob,9,23+back-w,-50+bob-3*w+(run?4:0),7,nx,ny,5.6f);
        for(int i=0;i<8;i++){
            float t=i/7f,x=12+back+(nx-12-back)*t,y=-51+bob+(ny-7+51-bob)*t;
            c.Spike(Husk,x,y,run?3.3f+i*.05f:-2.5f+i*.1f+p.Step*.08f,9+i%3*2,2.5f,i%2==0?3:2);
        }
        c.Spike(hide,hx-5,hy-5,-1.9f-(run?.7f:0),9,4,1);
        float cs=MathF.Cos(snout),sn=MathF.Sin(snout);
        float jaw=.1f+.28f*Math.Max(w,p.Hit);
        c.Tube(hide,Far,hx,hy+3,4,hx+17*MathF.Cos(snout+jaw),hy+3+17*MathF.Sin(snout+jaw),2);
        if(w>.3f||run)for(int i=0;i<4;i++)c.Spike(Husk,hx+11*cs,hy+5+11*sn,snout+.1f+i*.32f,11,1.7f,i%2==0?3:2);
        c.Tube(hide,Grain,hx-2,hy,6.4f,hx+8*cs,hy+8*sn,5,hx+18*cs,hy+18*sn,3.5f);
        c.Spike(hide,hx-2,hy-5,-1.45f-(run?.9f:0),9,4,3);
        c.Dot(hx+18*cs,hy+18*sn-1,2,2,"150d1c");
        c.Line(hx+9*cs,hy+9*sn+3,hx+19*cs,hy+19*sn+2,Tones(hide,0));
        // The eye does not look ahead. It looks at you.
        c.Dot(hx+1,hy-3,5,4,"17111c");c.Dot(hx+2,hy-2,3,2,"ece4c8");c.Dot(hx+3,hy-2,1,2,w>0||run?"b3202a":"17111c");
        // The collar and one long trace.
        c.Tube(Sash,Bands,15+back,-54+bob-w,2.6f,21+back,-45+bob,3,19+back,-34+bob,2.8f,13+back,-29+bob,2.2f);
        c.Line(16+back,-35+bob,qx+16,-15+qy,Tones(Linen,2));c.Line(16+back,-34+bob,qx+16,-14+qy,Tones(Linen,0));
    }

    /// <summary>He waves. His arms are too long, and the smile is only a crease.</summary>
    /// <remarks>In a strike the near arm ends at the shoulder's reach. The room draws the rest and ends it with "Neighbour Hand".</remarks>
    static void Neighbour(Clay c,Pose p)
    {
        const string vest="2e1620 552229 84392f ac5b40 d58c60",jean="191b2c 2a3048 414c68 60708c 8e9fb4",shirt="5a4b4c 8d7c72 bdac94 e2d5b4 fbf3d8",hair="1c1218 34211f 54352a 785038 a27650";
        bool low=p.Hit>0;
        float w=p.Wind,lean=low?8*p.Hit:-2*w,dip=low?9*p.Hit:0,rock=p.Step*1.2f;
        for(int d=1;d>=-1;d-=2){
            c.Tube(jean,d>0?Far:Grain,d*3.6f,-22+dip*.7f,3.6f,d*4.4f+(low?4:0),-12+dip*.3f,3.2f,d*5,-3,2.8f);
            c.Ball(d*5+2,-1.8f,4.6f,2.5f,Boot);
        }
        float sx=lean+rock*.4f,sy=-45+dip+p.Breath*.5f;
        void Fingers(float x,float y,float way,float open,float length,bool far)
        {
            for(int i=-2;i<=2;i++){
                float a=way+i*open;
                c.Tube(Pale,far?Far:null,x,y,1.4f,x+MathF.Cos(a)*length*.6f,y+MathF.Sin(a)*length*.6f,1.2f,x+MathF.Cos(a+i*.06f)*length,y+MathF.Sin(a+i*.06f)*length,.8f);
            }
            c.Ball(x,y,2.9f,2.7f,Pale,way,far?Far:null);
        }
        // The far arm hangs until the knuckles touch the ground.
        c.Tube(Pale,Far,sx+7,sy+3,2.9f,sx+14,sy+12,2.6f,sx+15-rock,-20,2.4f,sx+12-rock*1.5f,-8,2.1f);
        Fingers(sx+12-rock*1.5f,-7,1.6f,.26f,7,true);
        c.Plate(shirt,2,(u,v)=>(int)(-v)%7==0&&Math.Abs(u-sx*.5f)<1?-2:0,sx-6,sy-1,sx+7,sy-1,8+sx*.3f,-19+dip*.6f,-7+sx*.3f,-19+dip*.6f);
        for(int d=-1;d<=1;d+=2)
            c.Plate(vest,d<0?2:1,sx+d*8.5f,sy+1,sx+d*2.5f,sy-2,sx*.6f+d*3.6f,-28+dip*.7f,sx*.3f+d*4,-17+dip*.6f,sx*.3f+d*10,-17+dip*.6f);
        // The head tips to one side, as if to hear you better.
        float tilt=.12f*p.Step+.3f*w-(low?.25f:0),hx=sx+1+tilt*7,hy=sy-10;
        c.Tube(Pale,Far,sx,sy,2.6f,hx,hy+5,2.6f);
        c.Ball(hx,hy,7,8.4f,Pale,tilt);
        float grin=Math.Max(w,p.Hit);
        c.Line(hx-2.5f,hy-1,hx,hy-2,Tones(Pale,0));c.Line(hx,hy-2,hx+1,hy-1,Tones(Pale,0));
        c.Line(hx+3.5f,hy-1,hx+4.5f,hy-2,Tones(Pale,0));c.Line(hx+4.5f,hy-2,hx+6,hy-1,Tones(Pale,0));
        if(grin>.3f){
            // The crease opens. It goes further round than a mouth should.
            c.Ball(hx+1.5f,hy+3,5.4f,1.2f+1.6f*grin,Boot,tilt);
            for(int i=0;i<5;i++)c.Dot(hx-2+i*1.8f,hy+2,1,1+i%2,"fff6e2");
        }else{c.Line(hx-3,hy+2,hx-1,hy+4,"7a4a48");c.Line(hx-1,hy+4,hx+4,hy+4,"7a4a48");c.Line(hx+4,hy+4,hx+6,hy+2,"7a4a48");}
        c.Ball(hx-1,hy-5.5f,7.8f,5.4f,hair,tilt,(u,v)=>(int)MathF.Floor(u*6+20)%2==0?-1:0,.35f);
        c.Tube(hair,Far,hx-6.5f,hy-4,2.2f,hx-6.5f,hy+1,1.4f);
        // The near arm.
        float ax=sx-7,ay=sy+3;
        if(low){
            c.Tube(Pale,ax,ay,3.2f,ax+10,ay+15,3,ax+24,-6,2.8f,38,-4,2.6f);
        }else if(w>0){
            float beat=p.Frame==9?1:-1;
            c.Tube(Pale,ax,ay,3.2f,ax-10,ay-4-9*w,2.9f,ax-9+beat*2,ay-14-14*w,2.6f,ax-4+beat*3,ay-20-17*w,2.3f);
            Fingers(ax-4+beat*3,ay-22-17*w,-1.5f+beat*.2f,.33f,8.5f,false);
        }else{
            c.Tube(Pale,ax,ay,3.2f,ax-8,ay+9,2.9f,ax-10+rock,-20,2.6f,ax-6+rock*1.5f,-7,2.2f);
            Fingers(ax-6+rock*1.5f,-6,1.55f,.28f,8,false);
        }
    }
    /// <summary>His hand on the ground, at the far end of the long arm. It enters from the left.</summary>
    static void NeighbourHand(Clay c,Pose p)
    {
        float open=p.Hit>0?.42f:.3f+.02f*p.Step,arch=p.Hit>0?1:4;
        for(int i=-2;i<=2;i++){
            float a=i*open,x=MathF.Cos(a),y=MathF.Sin(a)*.62f;
            c.Tube(Pale,i<0?Far:null,0,-4,1.7f,x*8,-4-arch+y*8,1.5f,x*15,-2.5f+y*13,1);
        }
        c.Tube(Pale,-16,-4,2.6f,-6,-5,2.7f,0,-4.5f,3.6f);
        for(int i=-1;i<=1;i++)c.Line(-1,-5+i*1.5f,4,-5+i*2.2f,Tones(Pale,1));
    }
}
