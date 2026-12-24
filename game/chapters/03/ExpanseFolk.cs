using System;

// The city that is older than people.
static partial class Bestiary
{
    // Somebody cut names into everything here. A name is two or three strokes.
    static void Name(Clay c,float x,float y,string ink,bool wide=true)
    {
        c.Dot(x,y,1,2,ink);c.Dot(x+1,y+2,1,1,ink);c.Dot(x+2,y,1,2,ink);
        if(wide)c.Dot(x+4,y,1,3,ink);
    }
    // Wrapped in names, to hold a shape that is not its own.
    static void Named(Clay c,Pose p)
    {
        const string flesh="1a1020 2a1830 442444 5e3454 7a4a66",ink="8a3f2a";
        float lean=-3*p.Wind+7*p.Hit,sink=2*p.Wind+p.Breath,chest=-24+sink,neck=-37+sink,s=p.Step;
        void Leg(int d)
        {
            float foot=d*5-d*s*3+(d>0?6:-4)*p.Hit,up=Math.Max(0,-p.Lift*d);
            c.Tube(Linen,d>0?DarkWrap:LightWrap,d*3.4f,-15,4,foot,-8-up,3.6f,foot,-2.6f-up,3);
        }
        void Arm(int d)
        {
            float sx=lean+d*7,sy=chest-7,hx=sx+(d>0?9:5)-12*p.Wind+(d>0?5:13)*p.Hit,hy=sy+5-14*p.Wind-2*p.Hit+s*d;
            // What the cloth is holding shows at the hand.
            for(int i=-1;i<=1;i++)c.Spike(flesh,hx,hy,(p.Hit>0?.1f:p.Wind>0?-1.2f:.7f)+i*.4f,7,2.4f,1);
            c.Tube(Linen,d>0?Wrap:LightWrap,sx,sy,3.6f,(sx+hx)/2-1,(sy+hy)/2+3,3.3f,hx,hy,2.8f);
        }
        Leg(1);Arm(1);Leg(-1);
        c.Tube(Linen,LightWrap,0,-15,7.4f,lean*.5f,chest+1,8.2f,lean,chest-6,8);
        for(int j=0;j<4;j++)for(int i=0;i<2;i++)Name(c,lean*(1-j*.24f)-6+i*7,chest-9+j*5,ink,i==0||j%2==0);
        // One strip has come loose, and the dark shows under it.
        c.Plate(flesh,1,lean+3,chest-1,lean+8,chest-3,lean+7,chest+2,lean+4,chest+3);
        float t=lean-8;
        c.Tube(Linen,null,t,chest-4,1.8f,t-6,chest-7-s*2,1.7f,t-11,chest-2-s,1.7f,t-17-3*p.Hit,chest-6-s*3,1.4f,t-22-5*p.Hit,chest-1-s*2,.9f);
        Name(c,t-12,chest-4-s,ink,false);
        c.Ball(lean+1,neck,7.4f,8.4f,Linen,0,LightWrap);
        c.Plate(flesh,1,lean-3,neck-2,lean+8,neck-2,lean+8,neck+2,lean-3,neck+2);
        string eye=p.Wind>0?"fffbd2":p.Rank==0?"ffd35c":"ff7a90";
        c.Dot(lean,neck-1,2,2,eye);c.Dot(lean+5,neck-1,2,2,eye);
        Horns(c,p,lean+1,neck-8);
        Arm(-1);
    }
    static int DarkWrap(float u,float v)=>Wrap(u,v)-1;
    static int LightWrap(float u,float v)=>Wrap(u,v)+1;
    // It has too many arms, and it is still building the city.
    static void Mason(Clay c,Pose p)
    {
        const string sand="5a2f22 8f5530 c98a48 eab870 ffe6ae",block="4a2018 6f3222 98482e bf6a44 e09a6a";
        float lean=-4*p.Wind+7*p.Hit,y=-33+p.Breath*1.5f-2*p.Wind,s=p.Step*2;
        int Drift(float u,float v)=>(int)MathF.Floor(u*7+MathF.Sin(v*3)*.6f+p.Frame*.25f+40)%3==0?-1:0;
        for(int i=0;i<3;i++)c.Ball(MathF.Sin(i*1.7f+p.Frame*MathF.Tau/8)*4,-2-i,17-i*4,3,sand,0,Far);
        void Arm(int d,int k)
        {
            // Three pairs: the top holds stones, the middle holds blocks, the low one feels along the ground.
            float sx=lean*.8f+d*7,sy=y+3+k*6,reach=k==1?17:15,lift=k==0?-15:k==1?0:11;
            float hx=sx+d*reach+(d<0?16:6)*p.Hit,hy=sy+lift-(8+4*(2-k))*p.Wind+(10-k*4)*p.Hit+p.Step*d*(k-1);
            c.Tube(sand,d>0?Far:null,sx,sy,3.2f,(sx+hx)/2,(sy+hy)/2+(k==0?4:2),2.6f,hx,hy,2);
            if(k==0){c.Plate(Stone,d>0?2:3,hx-3,hy-6,hx+3,hy-7,hx+4,hy-1,hx-2,hy);}
            else if(k==1){c.Plate(block,d>0?1:2,hx-5,hy-4,hx+5,hy-4,hx+5,hy+3,hx-5,hy+3);Name(c,hx-3,hy-2,"ffc890",true);}
            else for(int i=-1;i<=1;i++)c.Line(hx,hy,hx+d*3,hy+2+i*2,"c98a48");
        }
        for(int k=2;k>=0;k--)Arm(1,k);
        c.Tube(sand,Drift,s*.6f,-7,7.4f,-s*.4f,-12,4.6f,lean*.3f,-18,6.4f,lean*.7f,y+8,8.6f,lean,y,8);
        c.Tube(sand,lean,y-3,3,lean+.6f,y-7,3);
        c.Ball(lean+1,y-13,6.8f,8.6f,sand,0,(u,v)=>v>.55f?-1:0);
        // Two holes. Sand runs out of them.
        for(int i=0;i<2;i++){
            float x=lean-1.6f+i*5;
            c.Dot(x-1,y-15,3,4,"2a1018");c.Dot(x,y-16,1,6,"2a1018");
            if(p.Wind>0)c.Dot(x,y-14,1,2,"fffbd2");else c.Dot(x,y-11,1,2+p.Frame%4,"ffe6ae");
        }
        for(int k=2;k>=0;k--)Arm(-1,k);
        Horns(c,p,lean+1,y-20);
        if(p.Hit>0)for(int i=0;i<14;i++)c.Dot(lean+6+i*13%28,y+4+i*7%26,2,1,i%2==0?"f0c878":"b98548");
    }
}
