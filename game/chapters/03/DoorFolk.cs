using System;

// What the doors of the old city were built for, and what eats its names.
static partial class Bestiary
{
    static void Doors()
    {
        Add("Tall One",176,164,15,TallOne);
        Add("Scarab",60,44,11,ScarabBody);
        Add("Great Scarab",116,84,24,(c,p)=>{c.Scale=2;ScarabBody(c,p);});
        Add("Name Ball",56,56,18,NameBall);
    }
    const string Ivory="4a3c44 85756f c0b09a e8dcc0 fffaea",IvoryFar="33293a 5f5258 8d7f78 b8aa94 ddd0b8";
    /// <summary>Folded, it is as high as a door. It has never stood up straight in front of anybody.</summary>
    /// <remarks>Rank 1 is only the hand that comes around a corner first. The corner is at x = 0.</remarks>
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
        float hipX=-9-3*w+7*h,hipY=-60-7*w+10*h;
        void Leg(int d)
        {
            // The knees bend the wrong way, or perhaps there are too many of them.
            float foot=d*6+s*d*3-(d<0?6:-8)*h,up=Math.Max(0,-p.Lift*d)*3;
            string skin=d>0?IvoryFar:Ivory;
            c.Tube(skin,hipX,hipY,3.6f,hipX-8+d*2,hipY+20,2.9f,(hipX+foot)/2+5,-20-up,2.8f,foot-2,-4-up,2.1f);
            c.Ball(hipX-8+d*2,hipY+20,3.3f,3.1f,skin);
            c.Tube(skin,foot-2,-3-up,2,foot+7,-1.4f-up,1.3f);
        }
        float sx=13-11*w+13*h,sy=-88-18*w+27*h+p.Breath,hx=sx+17-2*w-3*h,hy=sy+5-9*w-3*h+s*.6f;
        Leg(1);
        void Arm(int d)
        {
            float ex,ey,x,y;
            if(h>0)(ex,ey,x,y)=(sx+24+d*4,sy+4+d*4,sx+34+d*6,h>.9f?-6+d*3:-10+d*3);
            else if(w>0)(ex,ey,x,y)=(sx+(d>0?20:-14),sy-6-9*w,sx+(d>0?30:4),sy+16-34*w);
            else(ex,ey,x,y)=(sx+(d>0?21:7),sy+29,sx+(d>0?26:12)+s*d,-22+s*d);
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
    /// <summary>A beetle in blue and gold. It eats names off the walls.</summary>
    static void ScarabBody(Clay c,Pose p)
    {
        const string wing="0e2a3c 145062 1d7f88 46b8b0 a8f0dc",gold="5a3420 94612a d29a3c f4cc64 fff2b8",red="3e1220 742028 b0382e dc6440 f7a878",blue="14204a 20377c 3258b0 5f8fdc b4d8ff";
        float w=p.Wind,h=p.Hit,y=-10.5f-p.Breath*.4f-1.5f*w,x=-3*w+5*h;
        for(int d=1;d>=-1;d-=2)for(int i=0;i<3;i++){
            float walk=p.Frame<8?MathF.Sin(p.Frame*MathF.Tau/8+i*2.1f+(d>0?3.1f:0)):0,fx=x-9+i*8+walk*2.4f,fy=(d>0?-3:0)-Math.Max(0,-walk)*1.5f;
            c.Tube(gold,d>0?Far:null,x-6+i*5,y+2,1.4f,x-10+i*8.5f,y+4+(d>0?-2:1),1.3f,fx-2+i*2,fy,.9f);
        }
        // The wing cases part before it runs.
        if(w>0||h>0)for(int i=0;i<2;i++){float a=-2.6f-i*.28f-w*.25f;c.Tube("35505e 54747e 7c9c9e a8c4be d8ece0",(u,v)=>(int)(u*9)%3==0?-1:0,x-2,y-4,1.5f,x-2+MathF.Cos(a)*11,y-4+MathF.Sin(a)*11,2.8f,x-2+MathF.Cos(a-.1f)*21,y-4+MathF.Sin(a-.1f)*21,1.2f);}
        c.Ball(x-4,y-1,10,7.4f,wing,-.05f-.2f*w,(u,v)=>(int)MathF.Floor((v*3.2f+u*u*.7f)*1.5f+20)%2==0?1:0);
        c.Line(x-13,y-2,x+5,y-3-w,"d29a3c");c.Line(x-12,y-1,x+5,y-2-w,"94612a");
        c.Tube(gold,x+4.5f,y-7,1,x+5.5f,y-1,1.2f,x+4.5f,y+5,1);
        c.Ball(x+7,y,4.4f,6.2f,red);
        c.Ball(x+11.5f,y+1+h,3.4f,4,blue);
        c.Dot(x+12,y,1,2,"fffbe0");
        // A crown of teeth, like a rising sun.
        for(int i=-2;i<=2;i++)c.Spike(gold,x+13,y+1+h,i*.42f-.1f,5.5f-Math.Abs(i)*.6f,2.2f,i<0?3:2);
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
