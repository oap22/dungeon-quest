using System;

// The north. Something as big as the valley lies under the ice.
static partial class Bestiary
{
    const string Snow="6e8aae 9cb8d2 c6dcea e6f3f8 ffffff";
    static void FrostGuard(Clay c,Pose p)
    {
        const string plate="22365a 3a5c84 5f8bb0 93bdd4 daf2fa";
        // It is frozen, so nothing breathes. Only a blow moves it.
        Guard(c,p.Frame<8?p with {Frame=p.Frame<4?1:5}:p,new("1c2c4c 2f4a72 4a6f98 7298b8 a8cadc",plate,1.18f,2),(x,y)=>{
            c.Plate(plate,2,x-7,y-7,x+8,y-7,x+8,y+6,x+3,y+8,x-6,y+6);
            c.Plate(plate,3,x+2,y-7,x+4,y-7,x+4,y+7,x+2,y+7);
            for(int i=0;i<5;i++)c.Spike(Ice,x-6+i*3.4f,y-6,-1.75f+i*.09f,8+i%2*4,4,3);
            c.Dot(x-4,y-2,11,3,"0f1626");
            string eye=p.Wind>0?"fff757":"ecfeff";c.Dot(x-1,y-1,2,1,eye);c.Dot(x+4,y-1,2,1,eye);
        },(x,y)=>{
            for(int i=-1;i<=1;i++)c.Spike(Ice,x,y,.9f+i*.45f,8,3.2f,2);
        },(x,y,a)=>{
            // Long ice has grown out of the hand.
            for(int i=-1;i<=1;i++)c.Spike(Ice,x,y,(p.Hit>0?0:p.Wind>0?-1.2f:1.4f)+i*.35f,15-Math.Abs(i)*4,4.5f);
        });
        float lean=(-3*p.Wind+6*p.Hit)*.2f;
        for(int i=0;i<5;i++)c.Spike(Ice,lean-8+i*4,-14,1.57f,6+i%2*4,3.4f,3);
    }
    // It follows the shape under the ice. You are only in the way.
    static void Furrower(Clay c,Pose p)
    {
        const string fur="222b48 3a4768 5d6d92 8c9cba c4d0e2",nose="5a3038 8a5558 b98680 dfb7a8 f8dccc";
        float push=-6*p.Wind+10*p.Hit,y=-15+p.Breath-3*p.Hit,s=p.Step*2;
        // Snow piles up behind it.
        Lumps(c,snowInk,false,-39,-1.4f,4.5f,2.4f,-33,-4,5.5f,4,-26,-6,6,5.4f,-18,-9,7,7.4f);
        void Claw(int d)
        {
            float x=12+push+d*3,h=-9-8*p.Wind-(d>0?3:0)+s*d*.5f;
            c.Tube(fur,d>0?Far:Fell,4+push*.6f,y+7,5,x,h,4);
            for(int i=-1;i<=2;i++)c.Spike(Bone,x+2,h,(p.Wind>0?-.6f:.25f)+i*.26f,11,3,d>0?2:3);
        }
        Claw(1);
        c.Ball(-7+push*.5f,y,20,14.5f,fur,.06f,(u,v)=>(u*3.2f+20)%1<.14f?-1:Fell(u,v));
        c.Ball(10+push,y+2,10,9,fur,.1f,Fell);
        c.Tube(nose,(u,v)=>(u*7)%1<.25f?-1:0,13+push,y+2,6.4f,25+push,y+4,3.2f);
        // A star of feelers, and no eyes at all.
        for(int i=0;i<7;i++){float a=-1.6f+i*.53f;c.Tube("5a1a28 8f2f3c c4545a ea8a84 ffc4b8",27+push,y+4,1.4f,27+push+MathF.Cos(a)*(5+p.Lift+3*p.Hit),y+4+MathF.Sin(a)*(5-p.Lift+3*p.Hit),1);}
        c.Ball(27+push,y+4,2.2f,2.2f,"5a1a28 8f2f3c c4545a ea8a84 ffc4b8");
        Claw(-1);
        float bank=push*.3f;
        // Clods of every size, thrown up on both sides of the way it has come.
        float shake=p.Frame<8?p.Step*.6f:0;
        Lumps(c,snowInk,false,
            -36+bank,.4f,4,2,-29+bank,-2,5.4f,4,-22+bank,.6f,4.6f,3,-15+bank,-4-shake,6.4f,5.6f,-7+bank,-.4f,5,3.4f,0+bank,1.4f,3.4f,2.2f,
            6+bank,-3.4f+shake,6,5,13+bank,-.4f,4.6f,3.2f,20+bank,.2f,4,2.2f,25+bank,-1.4f,2.4f,1.4f,
            -41+bank,2,1.6f,1.2f,-25+bank,4.6f,2,1.2f,-11+bank,4.4f,1.6f,1.2f,9+bank,4.4f,2.2f,1.3f,29+bank,1.6f,1.4f,1.1f);
        // Crumbs roll down the bank while it digs.
        for(int i=0;i<6;i++){
            float t=((p.Frame<8?p.Frame/8f:0)+i*.37f)%1,x=-28+i*10+bank+t*3;
            c.Dot(x,-9+i%2*2+t*t*10,i%3==0?2:1,i%3==0?2:1,t<.6f?"ffffff":"c6dcea");c.Dot(x+(i%3==0?2:1),-8+i%2*2+t*t*10,1,1,"6e8aae");
        }
        if(p.Hit>0)for(int i=0;i<12;i++)c.Dot(14+push+i*11%26,-4-i*7%20,2,2,i%2==0?"ffffff":"c6dcea");
    }
    /// <summary>The rank of a strike after the block has left the hands.</summary>
    internal const int Threw=9;
    /// <summary>The block in the air. Three frames are a quarter turn, and then it looks the same again. The middle is 14 above the foot.</summary>
    static void ThrownIce(Clay c,Pose p)
    {
        float turn=(p.Frame%3)*MathF.PI/6;
        System.Numerics.Vector2 Corner(int i){float a=turn+i*MathF.PI/2-MathF.PI*.75f;return new(-2+MathF.Cos(a)*13,-11+MathF.Sin(a)*13);}
        const float deepX=6,deepY=-6;
        for(int i=0;i<4;i++){
            var a=Corner(i);var b=Corner(i+1);var out1=new System.Numerics.Vector2(b.Y-a.Y,a.X-b.X);
            if(out1.X*deepX+out1.Y*deepY<=4)continue;
            c.Plate(Ice,out1.X*-.6f+out1.Y*-.8f>4?4:1,a.X,a.Y,b.X,b.Y,b.X+deepX,b.Y+deepY,a.X+deepX,a.Y+deepY);
        }
        var f0=Corner(0);var f1=Corner(1);var f2=Corner(2);var f3=Corner(3);
        c.Plate(Ice,3,f0.X,f0.Y,f1.X,f1.Y,f2.X,f2.Y,f3.X,f3.Y);
        float u=MathF.Cos(turn),v=MathF.Sin(turn);
        void Mark(float ax,float ay,float bx,float by,string ink)=>c.Line(-2+ax*u-ay*v,-11+ax*v+ay*u,-2+bx*u-by*v,-11+bx*v+by*u,ink);
        Mark(-5,-4,-1,4,"5aa1c8");Mark(1,-6,6,-1,"ecfeff");
        Mark(-3,4,1,1,"2c5c86");Mark(1,1,5,3,"2c5c86");Mark(-3,5,1,2,"3a7098");Mark(1,2,5,4,"3a7098");
    }
    // It carries ice back to close the holes, because it is afraid of what is below.
    static void Mender(Clay c,Pose p)
    {
        const string hide="22333c 3b545a 5f7f80 8fada6 cfe2d2";
        float lean=-5*p.Wind+9*p.Hit,sink=3*p.Wind+4*p.Hit+p.Breath,y=-34+sink;
        for(int d=1;d>=-1;d-=2){
            float foot=d*11-d*p.Step*3+(d>0?6:-3)*p.Hit;
            c.Tube(hide,d>0?Far:null,d*8,y+16,8.5f,foot,-7,7);
            c.Ball(foot+2,-4,9,4.6f,hide,0,d>0?Far:null);
        }
        bool threw=p.Rank==Threw && p.Hit>0;
        float bx=lean+(threw?30:p.Hit>0?34:p.Wind>0?10:24),by=threw?y+2-6*p.Hit:p.Hit>0?-20:p.Wind>0?y-26-10*p.Wind:y+2;
        void Arm(int d)
        {
            float sx=lean+d*17,sy=y-8,hx=bx+(d>0?5:-9),hy=by+(p.Wind>0?9:2+d*-4);
            if(threw){hx=bx+d*4;hy=by+d*5;}
            c.Tube(hide,d>0?Far:null,sx,sy,7.6f,(sx+hx)/2+(p.Wind>0?d*7:0),(sy+hy)/2+(p.Wind>0?-2:6),6.4f,hx,hy,5.4f);
            // The hands are still open from the throw.
            if(threw)for(int i=-1;i<=2;i++)c.Tube(hide,d>0?Far:null,hx+3,hy+i*1.6f-1,2.1f,hx+9-Math.Abs(i),hy+i*3.4f-1,1.5f);
        }
        Arm(1);
        c.Ball(lean*.6f,y,20,20.5f,hide,.1f,(u,v)=>v>.5f?-1:(u*2+v*3+20)%1<.12f?-1:0);
        // Hide tied over the belly.
        c.Plate("2a1a1c 46302a 6b4a38 8f6a4c b8946a",2,Slats,lean*.5f-14,y+11,lean*.5f+15,y+10,lean*.3f+10,y+24,lean*.3f+3,y+20,lean*.3f-5,y+26,lean*.3f-11,y+20);
        c.Tube(Wood,lean*.6f-18,y+11,2.6f,lean*.6f+3,y+14,2.8f,lean*.6f+18,y+10,2.6f);
        float hx2=lean+5,hy2=y-23-(p.Wind>0?-3:0);
        c.Ball(hx2,hy2,10.5f,11,hide);
        c.Ball(hx2-9,hy2,2.6f,3.6f,hide,0,Far);
        // It looks down at the ice, not at you.
        for(int i=0;i<2;i++){c.Dot(hx2-3+i*8,hy2-2,3,3,"141e24");c.Dot(hx2-2+i*8,hy2+(p.Wind>0?-2:-1),1,1,p.Wind>0?"fff757":"daf2fa");}
        c.Line(hx2-5,hy2-6,hx2-1,hy2-5,"22333c");c.Line(hx2+4,hy2-5,hx2+8,hy2-6,"22333c");
        c.Ball(hx2+2.5f,hy2+2,2.6f,2.2f,hide);
        c.Line(hx2-2,hy2+8,hx2+3,hy2+7,"22333c");c.Line(hx2+3,hy2+7,hx2+9,hy2+8,"22333c");
        for(int d=0;d<2;d++)c.Spike(Bone,hx2-1.5f+d*9,hy2+8,-1.57f,5,2.6f);
        if(!threw){
            // The block, with something dark frozen in it.
            c.Plate(Ice,3,bx-11,by-9,bx+8,by-11,bx+8,by+7,bx-11,by+9);
            c.Plate(Ice,4,bx-11,by-9,bx-6,by-15,bx+13,by-17,bx+8,by-11);
            c.Plate(Ice,1,bx+8,by-11,bx+13,by-17,bx+13,by+1,bx+8,by+7);
            c.Line(bx-7,by-5,bx-3,by+3,"5aa1c8");c.Line(bx-1,by-7,bx+4,by-2,"ecfeff");
            c.Tube("2c5c86 3a7098 4a86ac 5a98bc 6aa8c8",bx-4,by+4,1,bx,by-1,1.2f,bx+4,by+3,.8f);
        }
        Arm(-1);
        if(p.Hit>0 && !threw)for(int i=0;i<10;i++)c.Spike(Ice,bx-8+i*3,-2,-2.2f+i*.17f,5+i%3*3,2.6f,3);
    }
    // The town says: it's only the light.
    static void OnlyTheLight(Clay c,Pose p)
    {
        const string deep="0c1c38 14305a 1e4a78 2c6a98 4a94ba",light="2f86b0 62c0dc a6ecf4 e2fcff ffffff";
        float up=10*p.Wind+22*p.Hit,s=p.Step*2,y=-6-up;
        c.Ball(0,-3,20,7,deep,0,(u,v)=>u*u+v*v<.35f+.15f*p.Lift?1:0);
        // Cracks run out from it.
        for(int i=0;i<5;i++){
            float a=.5f+i*1.26f,r=9+5*p.Wind+4*p.Hit;
            c.Line(MathF.Cos(a)*4,-3+MathF.Sin(a)*1.6f,MathF.Cos(a+.2f)*r,-3+MathF.Sin(a+.2f)*r*.36f,"baf0f6");
            c.Line(MathF.Cos(a+.2f)*r,-3+MathF.Sin(a+.2f)*r*.36f,MathF.Cos(a-.1f)*(r+5),-3+MathF.Sin(a-.1f)*(r+5)*.36f,"72c4de");
        }
        // Thin arms hang from the light until it comes up.
        for(int i=-1;i<=1;i++){
            float reach=p.Hit>0?-13:p.Wind>0?-3:3,x=i*3.4f;
            c.Tube(light,x*.6f,y+3,1.1f,x*2+s*.4f,y+5+reach*.4f+Math.Abs(i),1,i*(8+5*p.Hit)+s*.5f,p.Hit>0?y+7+reach:Math.Min(1,y+7+reach),.7f);
        }
        float big=1+.25f*p.Wind+.35f*p.Hit;
        c.Tube(light,0,y+2,4.6f*big,s*.2f,y-4*big,3.4f*big,s*.5f,y-11*big,.8f);
        c.Ball(0,y+1,2.6f*big,3*big,"a6ecf4 e2fcff ffffff ffffff ffffff");
        if(p.Wind+p.Hit>0){c.Dot(-2,y-1,1,2,"1e4a78");c.Dot(2,y-1,1,2,"1e4a78");c.Dot(-1,y+3,3,p.Hit>0?3:1,"1e4a78");}
        if(p.Hit>0)for(int i=0;i<9;i++)c.Spike(Ice,-14+i*3.5f,-3,-2.3f+i*.18f,6+i%3*3,2.8f,3);
    }
}
