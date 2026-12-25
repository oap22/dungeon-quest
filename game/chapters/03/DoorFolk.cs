using System;

// What the doors of the old city were built for, and what eats its names.
static partial class Bestiary
{
    static void Doors()
    {
        Add("Tall One",176,164,15,TallOne);
        Add("Scarab",60,44,11,ScarabBody);
        Add("Great Scarab",116,84,24,GreatScarab);
        Add("Name Ball",56,56,18,NameBall);
    }
    const string Ivory="4a3c44 85756f c0b09a e8dcc0 fffaea",IvoryFar="33293a 5f5258 8d7f78 b8aa94 ddd0b8";
    /// <summary>Folded, it is as high as a door. It has never stood up straight in front of anybody.</summary>
    /// <remarks>Rank 1 is only the hand that comes around a corner first. The corner is at x = 0. Ranks 4, 3 and 2 are the body on its way up out of a door.</remarks>
    static void TallOne(Clay c,Pose p)
    {
        void Hand(float x,float y,float way,float open,float length,bool far)
        {
            string skin=far?IvoryFar:Ivory;
            for(int i=-2;i<=2;i++){
                float a=way+i*open,b=a+.35f*MathF.Sign(way);
                c.Tube(skin,x,y,1.5f,x+MathF.Cos(a)*length*.55f,y+MathF.Sin(a)*length*.55f,1.4f,x+MathF.Cos(a)*length*.55f+MathF.Cos(b)*length*.5f,y+MathF.Sin(a)*length*.55f+MathF.Sin(b)*length*.5f,.8f);
            }
            c.Ball(x,y,3.2f,2.9f,skin);
        }
        float s=p.Step,w=p.Wind,h=p.Hit;
        if(p.Rank==1){
            // Five long fingers feel for the edge of the wall.
            float y=-66+s;
            c.Tube(Ivory,-3,y+6,2.6f,2,y,2.8f,7,y+3,2.4f);
            for(int i=0;i<5;i++)c.Tube(Ivory,5,y+1+i*1.5f,1.5f,13+i%2+(i==2?s*2:0),y-4+i*4,1.4f,12,y+6+i*4.5f,.8f);
            return;
        }
        float fold=p.Rank>1?(p.Rank-1)*.24f:0;
        float hipX=-9-3*w+7*h+7*fold,hipY=-60-7*w+10*h+30*fold;
        void Leg(int d)
        {
            // The knees bend the wrong way, or perhaps there are too many of them.
            float foot=d*6+s*d*3-(d<0?6:-8)*h,up=Math.Max(0,-p.Lift*d)*3;
            string skin=d>0?IvoryFar:Ivory;
            float kneeY=hipY+20-8*fold;
            c.Tube(skin,hipX,hipY,3.6f,hipX-8+d*2-6*fold,kneeY,2.9f,(hipX+foot)/2+5+5*fold,-20-up+8*fold,2.8f,foot-2,-4-up,2.1f);
            c.Ball(hipX-8+d*2-6*fold,kneeY,3.3f,3.1f,skin);
            c.Tube(skin,foot-2,-3-up,2,foot+7,-1.4f-up,1.3f);
        }
        float sx=13-11*w+13*h-9*fold,sy=-88-18*w+27*h+p.Breath+38*fold,hx=sx+17-2*w-3*h,hy=sy+5-9*w-3*h+s*.6f;
        Leg(1);
        void Arm(int d)
        {
            float ex,ey,x,y;
            if(h>0)(ex,ey,x,y)=(sx+24+d*4,sy+4+d*4,sx+34+d*6,h>.9f?-6+d*3:-10+d*3);
            else if(w>0)(ex,ey,x,y)=(sx+(d>0?20:-14),sy-6-9*w,sx+(d>0?30:4),sy+16-34*w);
            else(ex,ey,x,y)=(sx+(d>0?21:7)-6*fold,sy+29-34*fold,sx+(d>0?26:12)+s*d,-22+s*d+8*fold);
            c.Tube(d>0?IvoryFar:Ivory,sx,sy+3,3,ex,ey,2.7f,x,y,2);
            c.Ball(ex,ey,3.2f,3,d>0?IvoryFar:Ivory);
            Hand(x,y,w>0&&h==0?-1.1f:1.4f,h>0?.42f:.3f,h>0?14:12,d>0);
        }
        Arm(1);Leg(-1);
        // The back is one long bow with every bone in it.
        c.Tube(Ivory,(u,v)=>v<-.1f&&(int)(u*13)%2==0?-1:0,hipX,hipY,4.4f,hipX-1,hipY-13,4,(hipX+sx)/2-4,(hipY+sy)/2-8,4.6f,sx,sy,5);
        c.Tube(Ivory,sx,sy-1,3,(sx+hx)/2,(sy+hy)/2-4,2.4f,hx-2,hy,2.4f);
        if(h>0)Arm(-1);
        // The face is long and smooth. It bends down to see who is so small.
        float tilt=.35f-.4f*w+.3f*h;
        c.Ball(hx+2,hy+1,6.4f,10.5f,Ivory,-tilt,(u,v)=>v>.5f?0:v<-.5f?1:0);
        for(int d=0;d<2;d++){
            float ex=hx-.5f+d*6+tilt*2,ey=hy-1;
            c.Ball(ex,ey,1+.3f*w,2.6f+1.4f*Math.Max(w,h),"07040c 0a0610 0f0914 160d1b 24161f",-tilt*.5f);
        }
        if(h>0)c.Ball(hx+4.5f,hy+7,1.7f,2.6f,"07040c 0a0610 0f0914 160d1b 24161f");else c.Line(hx+3,hy+7,hx+6,hy+7,"4a3c44");
        if(h==0)Arm(-1);
    }
    const string ScarabCase="0e2a3c 145062 1d7f88 46b8b0 a8f0dc",ScarabGold="5a3420 94612a d29a3c f4cc64 fff2b8",ScarabRed="3e1220 742028 b0382e dc6440 f7a878",ScarabBlue="14204a 20377c 3258b0 5f8fdc b4d8ff",
        ScarabLeg="3a2018 6a4420 a8742c d29a3c f4cc64",ScarabWing="4a6a78 7c9c9e a8c4be d8ece0 f4fff8",ScarabBelly="0c1a2c 16304a 22506a 3a7a8c 78b8bc";
    /// <summary>A beetle in blue and gold. It eats names off the walls.</summary>
    static void ScarabBody(Clay c,Pose p)
    {
        const string wing=ScarabCase,gold=ScarabGold,red=ScarabRed,blue=ScarabBlue;
        float w=p.Wind,h=p.Hit,y=-10.5f-p.Breath*.4f-1.5f*w,x=-3*w+5*h;
        for(int d=1;d>=-1;d-=2)for(int i=0;i<3;i++){
            float walk=p.Frame<8?MathF.Sin(p.Frame*MathF.Tau/8+i*2.1f+(d>0?3.1f:0)):0,fx=x-9+i*8+walk*2.4f,fy=(d>0?-3:0)-Math.Max(0,-walk)*1.5f;
            // Like the old one: a thigh, one knee, a thin shin and a claw.
            float hx=x-7+i*5,kx=x-13+i*11+walk,ky=y+5+(d>0?-2:0)+Math.Min(0,walk);
            Func<float,float,int> far=d>0?Far:null;
            c.Tube(ScarabLeg,far,hx,y+3,1.5f,kx,ky,1.2f);c.Tube(ScarabLeg,far,kx,ky,1,fx-2+i*2,fy-1,.8f);
            c.Dot(kx,ky-1,1,1,d>0?"a8742c":"f4cc64");c.Dot(fx-1+i*2,fy,1,1,d>0?"6a4420":"d29a3c");
        }
        // The wing cases part before it runs.
        if(w>0||h>0)for(int i=1;i>=0;i--){float a=-2.6f-i*.34f-w*.25f;ScarabSail(c,x-2,y-4,a,21,3.4f);}
        c.Ball(x-4,y-1,10,7.4f,wing,-.05f-.2f*w,(u,v)=>(int)MathF.Floor((v*3.2f+u*u*.7f)*1.5f+20)%2==0?1:0);
        // Dark rim plates along the lower edge of the case.
        for(int i=0;i<5;i++){
            float b=2.5f-i*.36f,tilt=-.05f-.2f*w,u=MathF.Cos(b)*9,v=MathF.Sin(b)*6.2f;
            float px=x-4+u*MathF.Cos(tilt)-v*MathF.Sin(tilt),py=y-1+u*MathF.Sin(tilt)+v*MathF.Cos(tilt);
            c.Dot(px-1,py,3,1,"94612a");c.Dot(px-1,py+1,3,1,"5a3420");c.Dot(px-1,py,1,1,"c08a34");
        }
        c.Line(x-13,y-2,x+5,y-3-w,"d29a3c");c.Line(x-12,y-1,x+5,y-2-w,"94612a");
        c.Tube(gold,x+4.5f,y-7,1,x+5.5f,y-1,1.2f,x+4.5f,y+5,1);
        c.Ball(x+7,y,4.4f,6.2f,red);
        c.Ball(x+11.5f,y+1+h,3.4f,4,blue);
        c.Dot(x+12,y,1,2,"fffbe0");
        // A crown of teeth, like a rising sun.
        for(int i=-2;i<=2;i++)c.Spike(gold,x+13,y+1+h,i*.42f-.1f,5.5f-Math.Abs(i)*.6f,2.2f,i<0?3:2);
    }
    /// <summary>One thin wing with its veins, from the shoulder outwards.</summary>
    static void ScarabSail(Clay c,float x,float y,float a,float length,float wide)
    {
        float u=MathF.Cos(a),v=MathF.Sin(a);
        float[] at={0,0,.30f,-.7f,.72f,-1,.95f,-.6f,1,0,.80f,.8f,.38f,.9f},p=new float[at.Length];
        for(int i=0;i<at.Length;i+=2){p[i]=x+u*length*at[i]-v*wide*at[i+1];p[i+1]=y+v*length*at[i]+u*wide*at[i+1];}
        c.Plate(ScarabWing,2,p);
        foreach(float k in length>30?new[]{-.45f,.05f,.5f}:new[]{0f})c.Line(x+u*3,y+v*3,x+u*length*.86f-v*wide*k,y+v*length*.86f+u*wide*k,"4a6a78");
        if(length>30)foreach(float t in new[]{.42f,.66f})c.Line(x+u*length*t+v*wide*.5f,y+v*length*t-u*wide*.5f,x+u*length*(t+.08f)-v*wide*.6f,y+v*length*(t+.08f)+u*wide*.6f,"7c9c9e");
    }
    /// <summary>The old one. Its cases have grown a rim of plates, and it is heavy enough to need every joint of its legs.</summary>
    static void GreatScarab(Clay c,Pose p)
    {
        float w=p.Wind,h=p.Hit,open=h>0?1:w,y=-21-p.Breath*.8f-3*w,x=-6*w+10*h;
        void Leg(int d,int i)
        {
            float beat=p.Frame<8?MathF.Sin(p.Frame*MathF.Tau/8+i*2.1f+(d>0?3.1f:0)):0,lift=Math.Max(0,-beat)*3;
            float hx=x-15+i*13,hy=y+10,fx=x-20+i*17+beat*4.8f+(h>0?-4:0),fy=(d>0?-6:-1)-lift,kx=hx+(i==0?-6:i==1?-4:6)+beat*2,ky=y+12-lift*.6f;
            Func<float,float,int> far=d>0?Far:null;
            // A thick thigh, a shin with a spur, and a foot that ends in a claw.
            c.Tube(ScarabLeg,far,hx,hy,2.6f,kx,ky,2.2f);
            c.Tube(ScarabLeg,far,kx,ky+1,1.7f,fx-1,fy-3,1.3f);
            c.Ball(kx,ky,2.2f,2,ScarabLeg,0,far);
            if(d<0)c.Line((kx+fx)/2,(ky+fy)/2,(kx+fx)/2+(i==2?3:-3),(ky+fy)/2-1,"d29a3c");
            c.Tube(ScarabLeg,far,fx-1,fy-2,1.2f,fx+3,fy-1,1);
            c.Line(fx+4,fy-1,fx+6,fy+1,d>0?"94612a":"f4cc64");
        }
        for(int i=0;i<3;i++)Leg(1,i);
        if(open>0){
            // The far case and both wings stand up behind the near case.
            c.Ball(x-9+2*open,y-5-7*open,18,9,ScarabCase,.34f*open,Far);
            for(int i=1;i>=0;i--)ScarabSail(c,x-2,y-7,-2.62f-i*.36f-w*.22f+(h>.9f?.10f:0)*(i+1),44,7-i);
        }
        // Soft rings under the cases.
        c.Ball(x-8,y,19.4f,14,ScarabBelly,-.05f,(u,v)=>MathF.Abs(MathF.IEEERemainder(u*4+v*v*.6f,1))<.13f?-1:0);
        float up=6*open,turn=-.05f+.30f*open,cx=x-8+open,cy=y-1.6f-up,ry=15-4.4f*open;
        float cos=MathF.Cos(turn),sin=MathF.Sin(turn);
        // The near case: bands of blue, fine rows of pits, and one long ridge.
        c.Ball(cx,cy,20,ry,ScarabCase,turn,(u,v)=>{
            float r=(v*3.2f+u*u*.7f)*1.5f+20,part=r-MathF.Floor(r);
            int band=(int)MathF.Floor(r)%2==0?1:0;
            if(part<.13f)return band-1;
            return part is >.42f and <.62f&&(int)MathF.Floor(u*16+40+MathF.Floor(r))%3==0?band-1:band;
        });
        System.Numerics.Vector2 On(float u,float v)=>new(cx+u*20*cos-v*ry*sin,cy+u*20*sin+v*ry*cos);
        // Rim plates along the lower edge, each with a lit corner.
        for(int i=0;i<8;i++){
            float b=2.62f-i*.30f;var q=On(MathF.Cos(b)*.93f,MathF.Sin(b)*.90f);
            c.Ball(q.X,q.Y,2.8f,1.8f,"3a2018 5a3420 94612a c08a34 e8b850",MathF.Cos(b)*-.5f);
        }
        // The seam runs from the shoulder to the tail. In the open pose it is the upper edge.
        for(int i=0;i<=30;i++){float u=-.93f+i*.058f;var q=On(u,-.30f-.12f*u*u-.34f*open);if(open>0&&MathF.Abs(u)>.72f)continue;c.Dot(q.X,q.Y,1,1,"f4cc64");c.Dot(q.X,q.Y+1,1,1,"94612a");}
        // A gold collar holds the red shield. Pits run around its edge.
        c.Tube(ScarabGold,(t,_)=>(int)(t*9)%2==0?-1:0,x+9,y-14,2,x+11.4f,y-1,2.3f,x+9,y+11,1.8f);
        c.Ball(x+14,y,8.8f,12.4f,ScarabRed,0,(u,v)=>{float d=u*u+v*v;return d>.80f?-1:d is >.56f and <.66f?(int)MathF.Floor(MathF.Atan2(v,u)*4+20)%2==0?-1:0:0;});
        c.Line(x+12,y-7,x+14,y+6,"dc6440");c.Line(x+13,y-7,x+15,y+6,"742028");
        for(int i=0;i<3;i++)Leg(-1,i);
        // The head: a blue cap, a brow plate, and one bright eye.
        float hx2=x+23,hy2=y+2+2*h;
        c.Ball(hx2,hy2,6.8f,8,ScarabBlue,0,(u,v)=>v is >.30f and <.44f?-1:0);
        c.Tube(ScarabGold,hx2-2,hy2-7,1.4f,hx2+3,hy2-5.4f,1.6f,hx2+5.6f,hy2-2,1.2f);
        c.Dot(hx2,hy2-3,4,5,"0c1230");c.Dot(hx2+1,hy2-2,2,3,"fffbe0");c.Dot(hx2+1,hy2,1,1,"f4cc64");
        for(int d=0;d<2;d++){float wave=p.Step*.8f*(d*2-1);c.Line(hx2+3,hy2-6+d,hx2+8+d*2,hy2-11+wave+d*2,"94612a");c.Dot(hx2+8+d*2,hy2-12+wave+d*2,2,2,"f4cc64");}
        // A crown of teeth, like a rising sun.
        for(int i=-2;i<=2;i++)c.Spike(ScarabGold,x+26,y+2+2*h,i*.42f-.1f,11-Math.Abs(i)*1.2f,4.4f,i<0?3:2);
        c.Ball(x+26.5f,y+2+2*h,2.6f,3.4f,ScarabGold);
    }
    /// <summary>Stolen names, packed hard. The first eight frames roll.</summary>
    static void NameBall(Clay c,Pose p)
    {
        const float r=19;
        float roll=(p.Frame%8)/8f;
        c.Ball(0,-r,r,r,"5a2a1e 8f4a2c c97f42 e8ad66 ffdfa0",0,(u,v)=>{
            float z=MathF.Sqrt(Math.Max(0,1-u*u-v*v)),a=MathF.Atan2(u,z)/MathF.Tau+roll;
            return (int)MathF.Floor(v*5+20)%2==0&&(a*16+40)%1<.12f?-1:0;
        });
        for(int row=-1;row<=1;row++)for(int i=0;i<4;i++){
            float a=((i+row*.3f+3)/4f-roll+1)%1*2-1,cut=MathF.Sqrt(1-row*row*.25f);
            if(Math.Abs(a)>.42f)continue;
            Name(c,MathF.Sin(a*MathF.PI)*r*.82f*cut-2,-r+row*r*.52f-1,"5a1c18",Math.Abs(a)<.3f);
        }
    }
}
