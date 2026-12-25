using Godot;
using System;
using V=System.Numerics.Vector2;

static partial class Bestiary
{
    internal const string KingGold="3a1c1c 7a4420 c08a30 f0c858 fff8c4",DuskSkin="22121c 4a2a2c 7a4a3c a87054 d8a078",TombLinen="3c2a2a 7a6044 b89a68 e4cc94 fff4d0",
        TombLapis="10183a 1e3468 30589c 5a8cc8 a4d0f0",MoonGold="4a2420 8a5226 c08a30 f0c858 fff8c4",AxeHaft="1e1218 4a2824 7c4832 ac7446 dcac74",Hollowness="030208 07050d 0c0915 140f20 1e182c";
    /// <summary>The Executioner's Crescent, along an angle. (0,0) is the front hand.</summary>
    internal static void MoonAxe(Clay c,float angle,int edge,bool hot)
    {
        float u=MathF.Cos(angle),v=MathF.Sin(angle);
        V P(float along,float over)=>new(u*along-v*over*edge,v*along+u*over*edge);
        c.Tube(AxeHaft,(t,_)=>(int)(t*26)%4==0?-1:0,P(-44,0).X,P(-44,0).Y,2.3f,P(50,0).X,P(50,0).Y,2.3f);
        for(int k=0;k<4;k++){var a=P(-34+k*9,-2.6f);var b=P(-31+k*9,2.6f);c.Tube(KingGold,a.X,a.Y,1.3f,b.X,b.Y,1.3f);}
        c.Ball(P(-46,0).X,P(-46,0).Y,4,4,KingGold);
        // A moon. The outer edge has been sharpened so often that it is almost light.
        var p=new float[(15+13)*2];int n=0;
        for(int i=0;i<15;i++){float a=-1.95f+i*3.9f/14;var q=P(38+MathF.Sin(a)*29,4+MathF.Cos(a)*27);p[n++]=q.X;p[n++]=q.Y;}
        for(int i=0;i<13;i++){float a=1.7f-i*3.4f/12;var q=P(38+MathF.Sin(a)*23,-3+MathF.Cos(a)*18);p[n++]=q.X;p[n++]=q.Y;}
        // Dark metal closes the corner between the socket and the back of the moon.
        var c0=P(28,13);var c1=P(34,7);var c2=P(42,7);var c3=P(48,13);var c4=P(38,18);
        c.Plate(MoonGold,1,c0.X,c0.Y,c1.X,c1.Y,c2.X,c2.Y,c3.X,c3.Y,c4.X,c4.Y);
        // Socket and straps are one casting. It spreads where it goes in behind the back of the moon.
        ReadOnlySpan<float> half=stackalloc float[]{0,20, 2.4f,18, 3.2f,9, 3.8f,3.6f, 11.6f,9.2f, 12.6f,14.4f, 19,10, 15.4f,7.6f, 5,0, 4,-2};
        var yoke=new float[half.Length*2];
        for(int i=0;i<half.Length;i+=2){
            var q=P(38+half[i],half[i+1]);yoke[i]=q.X;yoke[i+1]=q.Y;
            q=P(38-half[i],half[i+1]);yoke[^(i+2)]=q.X;yoke[^(i+1)]=q.Y;
        }
        c.Plate("3a1c1c 6a3a1c a87028 dca848 f8dc90",2,(x,y)=>{
            // The collar and the outer ends are a little darker.
            float al=x*u+y*v-38,ov=(y*u-x*v)*edge;
            return ov is >8 and <10 && MathF.Abs(al)<4||ov>16?-1:0;
        },yoke);
        // Gold on the bevel, then the plate, a darker spine, and a dark foot where the straps hold it.
        c.Plate(MoonGold,2,(x,y)=>{
            float al=x*u+y*v,ov=(y*u-x*v)*edge,rim=1-MathF.Sqrt((al-38)*(al-38)/841+(ov-4)*(ov-4)/729),back=MathF.Sqrt((al-38)*(al-38)/529+(ov+3)*(ov+3)/324)-1;
            float t=rim/Math.Max(.01f,rim+back);
            return t<.20f?1:t<.54f?0:t<.80f?-1:-2;
        },p);
        // Small signs run around the blade. He adds one after each day of work.
        for(int i=0;i<9;i++){float a=-1.2f+i*.3f;var q=P(38+MathF.Sin(a)*25.4f,2+MathF.Cos(a)*22);c.Dot(q.X,q.Y,i%2+1,1,"5c3018");c.Dot(q.X,q.Y+1,i%2+1,1,"d8a040");}
        // The edge is one line. It is bright only where it looks into the light.
        for(int i=0;i<=130;i++){
            float a=-1.82f+i*.028f,nx=MathF.Sin(a)/29,ny=MathF.Cos(a)/27*edge,lit=((u*nx-v*ny)*-.62f+(v*nx+u*ny)*-.78f)*28;
            var q=P(38+MathF.Sin(a)*28,4+MathF.Cos(a)*26);
            c.Dot(q.X,q.Y,1,1,hot?lit>-.35f?"ffffff":"fff8c4":lit>.05f?"fff8c4":lit>-.55f?"f0c858":"d8a040");
        }
        // A rivet through the blade over each end of the casting.
        foreach(int d in new[]{-1,1}){var q=P(38+d*16.5f,13);c.Dot(q.X-1,q.Y-1,2,2,"5c3018");c.Dot(q.X-1,q.Y-1,1,1,"fff8c4");}
        var e0=P(48,0);var e1=P(50,0);c.Tube("2c1820 54301f 84502a b07a3c dca858",e0.X,e0.Y,2.8f,e1.X,e1.Y,2.6f);
        var w0=P(38,-3);c.Ball(w0.X,w0.Y,5.4f,5.4f,KingGold);c.Ball(w0.X,w0.Y,3,3,TombLapis);
        // The back of the socket is short and blunt.
        var h=P(38,-8);var tail=P(38,-9.4f);c.Tube(KingGold,h.X,h.Y,2.6f,tail.X,tail.Y,2);
    }
    /// <summary>The executioner. He has a mask of gold, and there is no face on it.</summary>
    /// <param name="mask">1 on, 0 fallen off.</param>
    internal static void Headsman(Clay c,int beat,float stride,float lean,float crouch,V hand,float angle,int edge,bool behind,bool hot,int mask=1)
    {
        float s=MathF.Sin(beat*MathF.PI/4),walk=MathF.Sin(stride),low=crouch*11+s*.8f;
        V hip=new(lean*4,-44+low),neck=new(lean*15,-82+low),head=neck+new V(lean*5+1,-14);
        V dir=new(MathF.Cos(angle),MathF.Sin(angle)),second=hand-dir*24;
        void Axe(){c.Shift(hand.X,hand.Y);MoonAxe(c,angle,edge,hot);c.Shift(-hand.X,-hand.Y);}
        void Arm(V from,V to,bool front)
        {
            var gap=to-from;float reach=Math.Max(4,gap.Length());
            var bend=(from+to)*.5f+new V(front?6:-7,8)*Math.Clamp(1.5f-reach*.028f,.15f,1.3f);
            c.Tube(DuskSkin,from.X,from.Y,7.6f,(from.X+bend.X)/2,(from.Y+bend.Y)/2,7.8f,bend.X,bend.Y,5.6f,(bend.X+to.X)/2,(bend.Y+to.Y)/2,6,to.X,to.Y,4.3f);
            // Names. They are cut into him as well.
            for(int k=0;k<5;k++){float t=.2f+k*.13f;var q=V.Lerp(from,bend,t);c.Dot(q.X-3+k%2,q.Y-1+k%3,3-k%2,1,"4a2a2c");}
            var band=V.Lerp(from,bend,.62f);c.Tube(KingGold,band.X-6,band.Y+1,2.2f,band.X+6,band.Y-1,2.2f);
            var cuff=V.Lerp(bend,to,.72f);var next=V.Lerp(bend,to,.95f);c.Tube(KingGold,(t,_)=>t>.4f&&t<.6f?-1:0,cuff.X,cuff.Y,5.6f,next.X,next.Y,5f);
        }
        void Fist(V p){c.Ball(p.X,p.Y,5.4f,5,DuskSkin);for(int k=-1;k<=1;k++)c.Dot(p.X+k*2-1,p.Y-1,1,3,"4a2a2c");}
        // A long cloth hangs from the headdress down his back.
        for(int i=-2;i<=2;i++){float w=MathF.Sin(beat*MathF.PI/4+i)*1.5f;c.Tube(i%2==0?KingGold:TombLapis,(t,_)=>(int)(t*18)%3==0?-1:0,head.X-3+i*4,head.Y+2,4,neck.X-6+i*5,neck.Y+16,4,neck.X-10+i*5.4f+w,neck.Y+38+(i*i)*-2,2.6f);}
        if(behind)Axe();
        Arm(neck+new V(-20,9),second,false);
        // Legs, and the feet of a very heavy man.
        for(int d=-1;d<=1;d+=2){
            float f=d*walk,foot=d*11+f*7+lean*2,up=Math.Max(0,-f*MathF.Cos(stride))*4;
            c.Tube(DuskSkin,hip.X+d*7,hip.Y+8,8.6f,hip.X+d*10+f*3,-22+low*.4f,7.6f,foot,-6-up,5.6f);
            c.Tube(KingGold,foot-5,-10-up,2.4f,foot+5,-10-up,2.4f);
            c.Ball(foot+2,-3-up,9.6f,4.6f,DuskSkin);c.Tube(KingGold,foot-6,-1-up,1.4f,foot+9,-1-up,1.4f);c.Line(foot,-7-up,foot+7,-2-up,"f0c858");
        }
        // The kilt: pleated linen with a long front of gold.
        for(int i=-5;i<=5;i++){
            float w=MathF.Sin(beat*MathF.PI/4+i*.7f)*1.1f+walk*2,end=-15+low*.4f+Math.Abs(i)*.5f;
            c.Tube(TombLinen,(t,k)=>k>.3f?-1:k<-.6f?1:0,hip.X+i*2.7f,hip.Y-1,3.4f,hip.X+i*3.7f+w*.5f,(hip.Y+end)/2,3.6f,hip.X+i*4.5f+w,end,3);
        }
        c.Plate(KingGold,2,(x,y)=>((int)(y+200)%5==0?-1:0),hip.X-5,hip.Y,hip.X+5,hip.Y,hip.X+7+walk*2,-13+low*.4f,hip.X+walk*2,-9+low*.4f,hip.X-7+walk*2,-13+low*.4f);
        for(int k=0;k<4;k++){float y=hip.Y+5+k*6;c.Dot(hip.X-3+walk*k*.4f,y,6,2,k%2==0?"30589c":"9a3038");c.Dot(hip.X-3+walk*k*.4f,y,3,1,k%2==0?"a4d0f0":"e87a6a");}
        // The body: broad, old, and written all over.
        c.Tube(DuskSkin,(t,k)=>MathF.Abs(k-.05f)<.06f&&t>.2f?-1:0,hip.X,hip.Y,13.5f,(hip.X+neck.X)/2,(hip.Y+neck.Y)/2+4,15);
        c.Ball(neck.X,neck.Y+15,21,15.5f,DuskSkin,lean*.15f);
        c.Ball(neck.X-8,neck.Y+15,10,7.6f,DuskSkin);c.Ball(neck.X+9,neck.Y+15,10,7.6f,DuskSkin);
        for(int k=0;k<14;k++){float x=neck.X-15+k*17%30,y=neck.Y+12+k*7%22;c.Dot(x,y,k%3+1,1,"4a2a2c");if(k%2==0)c.Dot(x,y+2,1,1,"4a2a2c");}
        c.Tube(KingGold,hip.X-13,hip.Y-2,3.2f,hip.X,hip.Y+1,3.4f,hip.X+13,hip.Y-2,3.2f);c.Ball(hip.X,hip.Y,4.6f,4.4f,KingGold);c.Ball(hip.X,hip.Y,2.6f,2.6f,"4a1018 8a2030 d04040 f08068 ffd8c0");
        // The collar of a king's own servant.
        for(int k=3;k>=0;k--)c.Ball(neck.X,neck.Y+3,12+k*3.2f,5+k*2.6f,k%2==0?KingGold:TombLapis,0,(u,v)=>v<-.3f?-1:MathF.Abs(MathF.IEEERemainder(MathF.Atan2(v,u)*3.4f,1))<.16f?-1:0);
        Arm(neck+new V(20,9),hand,true);
        for(int d=-1;d<=1;d+=2){c.Ball(neck.X+d*20,neck.Y+8,9.6f,8.4f,DuskSkin);c.Ball(neck.X+d*20,neck.Y+4,9,5,KingGold,d*.2f,(u,v)=>MathF.Abs(MathF.IEEERemainder(u*3,1))<.14f?-1:0);}
        if(!behind)Axe();
        Fist(second);Fist(hand);
        // The headcloth, and what should be a face.
        c.Plate(TombLapis,2,(x,y)=>(int)(y+200)%4<2?2:0,head.X-12,head.Y-9,head.X+12,head.Y-9,head.X+17,head.Y+14,head.X+13,head.Y+22,head.X+6,head.Y+20,head.X-6,head.Y+20,head.X-13,head.Y+22,head.X-17,head.Y+14);
        c.Ball(head.X,head.Y-7,13,10,TombLapis,0,(u,v)=>(int)((v+2)*7)%2==0?2:0);
        for(int d=-1;d<=1;d+=2)for(int k=0;k<7;k++)c.Dot(head.X+d*(11+k*.5f)-2,head.Y-4+k*4,5,2,"f0c858");
        c.Ball(head.X,head.Y+1,10.6f,14,Hollowness);
        if(mask>0){
            c.Ball(head.X+lean*2,head.Y,10,13.4f,KingGold,0,(u,v)=>u*u+v*v>.86f?-1:0);
            // One seam, from the brow to the chin. There is a light on the other side.
            float x=head.X+lean*2+1;c.Tube("7a4420 c08a30 ffe88a fffbe0 ffffff",x,head.Y-12,1,x,head.Y+12,1.1f);
            c.Dot(x-1,head.Y-10,2,20,hot?"ffffff":"fff8c4");c.Dot(head.X-6,head.Y-8,3,2,"fff8c4");c.Dot(head.X-6,head.Y-8,1,5,"fff8c4");
        }else{for(int k=0;k<5;k++)c.Dot(head.X-4+k*3%8,head.Y-5+k*4%11,1,1,"6a5a8a");}
        c.Tube(KingGold,head.X-11,head.Y-10,2.4f,head.X,head.Y-12.4f,2.6f,head.X+11,head.Y-10,2.4f);
        // The snake on the brow has no head either.
        c.Tube(KingGold,head.X,head.Y-12,2,head.X+3,head.Y-18,1.8f,head.X-1,head.Y-22,1.6f);
    }
    /// <summary>A guard of the tomb: linen, a round gold face, and a hole in it.</summary>
    internal static void TombGuard(Clay c,int beat,float stride,float spear,bool ready)
    {
        float s=MathF.Sin(beat*MathF.PI/4);
        V dir=new(MathF.Cos(spear),MathF.Sin(spear)),grip=ready?new(9,-26):new(12,-25);
        for(int i=-3;i<=3;i++){float w=MathF.Sin(beat*MathF.PI/4+i+stride)*1.6f;c.Tube(TombLinen,(t,k)=>k>.3f?-1:(int)(t*15+i)%5==0?-1:0,i*1.7f,-38,3.4f,i*2.6f,-20,3.8f,i*3.3f+w,-2-(i*i*3%5),2.6f);}
        c.Tube(TombLinen,-8,-37,3.8f,-11,-27,3.2f,-5+dir.X*2,-24,3);
        c.Tube(KingGold,(t,_)=>(int)(t*9)%2==0?-1:0,-6,-31,2,6,-24,2);
        c.Ball(0,-38,10,5.6f,KingGold,0,(u,v)=>MathF.Abs(MathF.IEEERemainder(u*3,1))<.16f?-1:0);
        c.Tube(TombLinen,0,-42,3.4f,0,-46,3.2f);
        c.Ball(1,-52,8.4f,9.2f,KingGold,0,(u,v)=>u*u+v*v>.8f?-1:0);c.Ball(2,-50.5f,4.6f,5.8f,Hollowness);c.Dot(-4,-58,3,1,"fff8c4");
        // From the hole a little sand runs, all the time.
        for(int k=0;k<4;k++)c.Dot(2+(k+beat)%2,-45+k*3,1,2,"e4cc94");
        var a0=grip-dir*24;var b0=grip+dir*26;var t0=grip+dir*38;
        c.Tube(AxeHaft,a0.X,a0.Y,1.5f,b0.X,b0.Y,1.5f);var over=new V(-dir.Y,dir.X)*4;c.Plate(KingGold,3,b0.X-over.X,b0.Y-over.Y,t0.X,t0.Y,b0.X+over.X,b0.Y+over.Y);
        c.Tube(TombLinen,8,-37,3.8f,13,-31,3.2f,grip.X,grip.Y,3);c.Ball(grip.X,grip.Y,3,3,DuskSkin);
    }
    internal static void FallenMask(Clay c,float turn)
    {
        c.Ball(0,-6,13,9.6f,KingGold,turn,(u,v)=>u*u+v*v>.86f?-1:0);float u0=MathF.Cos(turn),v0=MathF.Sin(turn);c.Line(-11*u0,-6-11*v0*.7f,11*u0,-6+11*v0*.7f,"7a4420");c.Line(-11*u0,-7-11*v0*.7f,11*u0,-7+11*v0*.7f,"fff8c4");
    }
}

public partial class Room
{
    /// <summary>The wall where names are cut out for a king who wants to keep them.</summary>
    static void WallOfNames(Brush b)
    {
        const int L=Arena.Left,T=Arena.Top,R=Arena.Right;
        var random=new Random(507);
        string[] stone={"24141c","3c2226","5c3630","80503c","a8704a","cc9860","ecc684"};
        for(int y=View.Top;y<T;y++)for(int x=L;x<R;x++){
            int v=y+45,d=((x&1)*2+(y&1)*3)&3;float lamp=Math.Max(0,1-MathF.Abs(x-120)/90f)+Math.Max(0,1-MathF.Abs(x-360)/90f);
            float light=1.2f+lamp*1.1f+MathF.Sin(x*.05f+y*.2f)*.15f+d*.25f-.37f;
            if(v<4)light=v==3?.4f:light+1.4f;else if(v>50)light=v==51?4.4f:v==52?.4f:2.4f+lamp;
            b.Box(x,y,1,1,stone[Math.Clamp((int)light,0,6)]);
        }
        // Rows of plates. Some hold a name, and in some the name has been cut away again.
        for(int row=0;row<2;row++)for(int i=0;i<12;i++){
            int x=L+10+i*41,y=-39+row*23;bool blank=(i*7+row*5)%11 is 3 or 8,fresh=i==9&&row==1;
            b.Box(x-1,y-1,36,20,"24141c");
            for(int j=0;j<18;j++)for(int k=0;k<34;k++){float lamp=Math.Max(0,1-MathF.Abs(x+k-120)/90f)+Math.Max(0,1-MathF.Abs(x+k-360)/90f);float light=(blank?3.1f:3.4f)+lamp*1.2f-j*.05f+(((x+k&1)*2+(y+j&1)*3)&3)*.25f-.37f;if(j==0||k==0)light+=1.2f;if(j==17||k==33)light-=1.6f;b.Box(x+k,y+j,1,1,stone[Math.Clamp((int)light,0,6)]);}
            if(fresh){for(int j=3;j<15;j++)for(int k=3;k<31;k++)b.Box(x+k,y+j,1,1,(k*5+j*3)%7==0?"5c3630":(k+j)%5==0?"fff8c4":"cc9860");for(int k=0;k<16;k++)b.Box(x+4+k*13%27,y+19+k%3*4,2,1,"ecc684");continue;}
            if(blank){for(int k=0;k<7;k++)b.Line(x+4+k*4,y+4,x+7+k*4,y+14,1,k%2==0?"5c3630":"80503c");continue;}
            for(int line=0;line<3;line++)for(int k=0;k<6;k++){
                int u=x+4+k*4+k/3*2,w=y+3+line*5;if((k+line*3+i)%7==5)continue;
                int sign=(k*5+line*3+i*7+row)%6;string ink="3c2226";
                if(sign==0){b.Box(u,w,3,1,ink);b.Box(u+1,w,1,3,ink);}else if(sign==1){b.Box(u,w,1,3,ink);b.Box(u+2,w,1,3,ink);}else if(sign==2){b.Box(u,w,3,3,ink);b.Box(u+1,w+1,1,1,"cc9860");}else if(sign==3){b.Box(u,w+2,3,1,ink);b.Box(u+1,w,1,2,ink);}else if(sign==4){b.Box(u,w,2,1,ink);b.Box(u+1,w+1,2,1,ink);b.Box(u,w+2,2,1,ink);}else b.Box(u,w+1,3,1,ink);
                b.Box(u,w+3,3,1,"ecc684");
            }
        }
        // The floor: large slabs, sand in the joints, and old cuts that he has worn down with his feet.
        for(int y=T;y<Arena.Bottom;y++)for(int x=L;x<R;x++){
            int row=(y-T)/24,v=(y-T)%24,off=row*59%71,u=(x+90+off)%71,tile=(x+90+off)/71,d=((x&1)*2+(y&1)*3)&3;
            float n=MathF.Sin(x*.03f+MathF.Sin(y*.05f)*2)+MathF.Sin(y*.06f+MathF.Sin(x*.025f)*1.6f)*.8f,far=(x-240)*(x-240)/70000f+(y-140)*(y-140)/17000f;
            float light=2.2f+((row*7+tile*5)%5-2)*.13f+Math.Max(0,1-far)*.95f-(far>1?(far-1)*.7f:0)+d*.25f-.37f;
            float drift=MathF.Pow(MathF.Max(MathF.Abs(x-240)/262f,MathF.Abs(y-146)/140f),4)*1.3f+n*.17f-.78f;
            if(drift>0)light=2.7f+Math.Min(1.4f,drift*2.4f)+.45f*MathF.Sin(y*.7f+MathF.Sin(x*.045f)*3)+d*.25f;
            else if(v==0||u==0)light-=1.6f;else if(v==1||u==1)light+=.75f;else if((x*11+y*17)%197<2)light-=.9f;
            if(y<T+4)light-=1;
            b.Box(x,y,1,1,stone[Math.Clamp((int)light,0,6)]);
        }
        // Each scar is as old as the floor: a dark groove with a worn lower lip. It stops at the joints and runs out thin.
        foreach(var (cx,cy,r,a,h) in new[]{(148f,96f,74f,.9f,.8f),(318f,120f,88f,1.9f,.7f),(250f,70f,96f,1.3f,.55f),(120f,214f,60f,-.6f,.7f),(372f,226f,64f,3.7f,.8f)}){
            int step=(int)(2*h*r),old=-999;
            for(int i=0;i<step;i++){
                float part=i/(float)step,t=-h+2*h*part,end=Math.Min(part,1-part);
                int x=(int)(cx+MathF.Cos(a+t)*r),y=(int)(cy+MathF.Sin(a+t)*r*.8f);
                if(x<L+4||x>R-6||y<T+6||y>Arena.Bottom-4)continue;
                int v=(y-T)%24,row=(y-T)/24,u=(x+90+row*59%71)%71;
                if(v<2||v>21||u<2||u>69||end<.09f&&i%3==0||MathF.Sin(i*.21f+cx)>.93f)continue;
                bool deep=end>.16f;
                b.Box(x,y,1,1,deep?"3c2226":"4a2a2a");if(deep&&x!=old)b.Box(x,y-1,1,1,"4a2a2a");
                b.Box(x,y+1,1,1,deep?"94603f":"80503c");old=x;
            }
        }
        // Lamps, jars, and the plates that wait for a name.
        foreach(int x in new[]{120,360})b.Set(x,T+14,50,60,c=>{c.Tube(Bestiary.KingGold,0,0,4,0,-22,2.2f);c.Ball(0,-1,9,3.6f,Bestiary.KingGold);c.Ball(0,-25,11,5.4f,Bestiary.KingGold);c.Ball(0,-27,8.4f,3,Bestiary.Hollowness);},9);
        void Jar(int x,int y,float s,int band)=>b.Set(x,y,40,50,c=>{c.Scale=s;c.Ball(0,-11,9,11,"3a1e20 6e3c2c a4623c d0925a f0c890",0,(u,v)=>MathF.Abs(v+.1f)<.12f?-1:0);c.Tube("3a1e20 6e3c2c a4623c d0925a f0c890",0,-20,4,0,-26,5.4f);c.Ball(0,-26,4.6f,1.8f,Bestiary.Hollowness);c.Tube(band==0?Bestiary.TombLapis:Bestiary.KingGold,-8,-14,1.6f,0,-12,1.8f,8,-14,1.6f);},10);
        Jar(6,40,1.1f,0);Jar(24,34,.8f,1);Jar(474,42,1.1f,1);Jar(456,33,.85f,0);Jar(4,262,1.15f,1);Jar(476,264,1.1f,0);Jar(458,270,.8f,1);
        for(int i=0;i<5;i++)b.Set(438+i%2*3,250-i*5,60,30,c=>{c.Plate("24141c 5c3630 a8704a cc9860 ecc684",3,-17,-6,15,-8,18,0,-15,2);c.Plate("24141c 5c3630 a8704a cc9860 ecc684",1,-15,2,18,0,18,3,-15,5);},i==0?16:0);
        for(int i=0;i<4;i++)b.Set(28+i%2*4,226-i*5,60,30,c=>{c.Plate("24141c 5c3630 a8704a cc9860 ecc684",3,-17,-6,15,-8,18,0,-15,2);c.Plate("24141c 5c3630 a8704a cc9860 ecc684",1,-15,2,18,0,18,3,-15,5);},i==0?16:0);
        // Chips of stone, with parts of letters on them.
        for(int i=0;i<70;i++){int x=random.Next(L+6,R-8),y=i<34?random.Next(T+3,T+20):random.Next(T+20,Arena.Bottom-4);b.Box(x,y+1,3,1,"3c2226");b.Box(x,y,random.Next(1,4),1,i%3==0?"ecc684":"cc9860");}
    }

    void DrawExecutioner(GoldenExecutioner man)
    {
        bool gone=man.Beaten;float after=man.Past?99:man.After;
        var state=man.State;float p=man.Part;
        foreach(int fx in new[]{120,360}){
            frame.Glow(fx,-14,70,50,Canvas.Ink("ffb04c"),.3f+.03f*MathF.Sin(clock*11+fx));
            Sorted(Arena.Top+14,()=>{for(int k=-3;k<=3;k++){int h=13+(int)(MathF.Sin(clock*8+k*1.9f+fx)*4)-k*k;if(h<2)continue;Box(fx+k*2-1,-13-h,2,h,"e0702c");if(Math.Abs(k)<3)Box(fx+k*2-1,-13-h*2/3,2,h*2/3,"ffb84c");if(Math.Abs(k)<2)Box(fx+k*2-1,-13-h/3,2,h/3,"fffbe0");}});
        }
        if(gone && after<4 || man.Called && !gone && man.State==GoldenExecutioner.Do.Stride && man.T<1.5f)
            // For a moment the wall remembers.
            for(int row=0;row<2;row++)for(int i=0;i<12;i++){float t=gone?MathF.Sin(Math.Clamp((after-1-i*.07f)/1.6f,0,1)*MathF.PI):i is 2 or 9?1-man.T/1.5f:0;if(t>0)frame.Glow(Arena.Left+27+i*41,-30+row*23,24,14,Canvas.Ink("ffe88a"),t*.8f);}
        int pace=(int)(clock*2.2f)&7;
        var spot=Shaken(man.Body);bool hurt=man.Body.Flash>.09f && !gone;
        var aim=(man.Goal-man.At)*new V(man.Side,1);float angle=MathF.Atan2(aim.Y,aim.X);
        V hand=new(17,-50);float turn=-.95f,lean=0,crouch=.1f,stride=man.Travel*.12f;int edge=1,mask=1;bool behind=true,hot=false;
        V Dir(float a)=>new(MathF.Cos(a),MathF.Sin(a));
        switch(state){
            case GoldenExecutioner.Do.Drag:
                float w=Math.Min(1,p*2.2f);hot=p>.7f;
                if(man.Now==GoldenExecutioner.Blow.Long){hand=V.Lerp(hand,new(2,-88),w);turn=-.95f-1.15f*w;lean=-.35f*w;}
                // The blade drags over the stone behind him. It makes a sound that he likes.
                else{hand=V.Lerp(hand,new(-9,-41),w);turn=-.95f+(MathF.PI-.42f+.95f)*w;lean=.3f*w;crouch=.1f+.6f*w;edge=-1;behind=w>.4f;}
                break;
            case GoldenExecutioner.Do.Cut:
                float t=Math.Min(1,man.T/.13f);stride=man.Travel*.12f;hot=true;behind=false;
                if(man.Now==GoldenExecutioner.Blow.Long){hand=new V(12,-46)+Dir(angle)*8;turn=angle;lean=.8f;crouch=.8f;}
                else{hand=new V(10,-44)+Dir(angle)*8;turn=MathF.PI-.42f-(MathF.PI-.42f-angle+.8f)*t;lean=.55f;crouch=.45f;edge=-1;}
                break;
            case GoldenExecutioner.Do.Rest:hand=new(20,-34);turn=.62f;lean=.5f;crouch=.6f+.08f*MathF.Sin(clock*3);behind=false;stride=.4f;break;
            case GoldenExecutioner.Do.Struck:hand=new(18,-24);turn=.95f;lean=.95f;crouch=1.25f+.1f*MathF.Sin(clock*4);behind=false;stride=.4f;break;
        }
        if(gone){hand=new(18,-16);turn=.3f;lean=.9f;crouch=Math.Min(1.7f,1+after*1.3f);stride=.4f;behind=false;mask=after>1.1f?0:1;}
        float q(float v,float by)=>MathF.Round(v*by)/by;
        hand=new(q(hand.X,.5f),q(hand.Y,.5f));turn=q(turn,32/MathF.Tau);lean=q(lean,5);crouch=q(crouch,5);stride=q(stride%MathF.Tau,8/MathF.Tau);
        var model=Sculpt($"golden{pace}{hand}{turn}{lean}{crouch}{stride}{edge}{behind}{hot}{mask}",300,260,180,man.Side,c=>Bestiary.Headsman(c,pace,stride,lean,crouch,hand,turn,edge,behind,hot,mask));
        int x=(int)MathF.Round(spot.X),y=(int)MathF.Round(spot.Y);
        // Shadows lie on the bare floor, below every mark and every body.
        if(!gone || after<5){
            float there=gone?Math.Clamp((5-after)/2,0,1):1;
            frame.Cast(model.Body,new(0,0,300,260),new(x-150,y-180),180,.36f*there,.46f);
        }
        foreach(var blow in man.Blows)Cutting(blow);
        for(int g=0;g<man.Guards.Length;g++){
            var guard=man.Guards[g];
            if(guard.Life<=0){
                // Under the linen there was only sand.
                float t=man.Sand[g]/.9f;var heap=guard.Enemy;if(t>=1)continue;
                var empty=Fading("guard-gone",Sculpt("tombguard-empty",120,120,90,1,c=>Bestiary.TombGuard(c,0,0,.4f,false)),Math.Clamp((int)(t*8),0,7));
                Sorted(heap.Y,()=>{frame.Contact((int)heap.X,(int)heap.Y,(int)(13+t*7),5,.5f*(1-t));Lay(empty,90,(int)heap.X,(int)(heap.Y+t*12),t<.12f);
                    for(int i=0;i<34;i++){float q=Math.Min(1,t*1.5f+i%5*.05f);Box((int)(heap.X-14+i*11%28+(i%7-3)*t*4),(int)(heap.Y-(i*17%52)*(1-q*q)-1),i%4==0?2:1,1,i%3==0?"fff4d0":"e4cc94");}});
                continue;
            }
            var stab=man.Stab(g);
            int beat=(int)(clock*3+g*3)&7,side=visit.Feet.X>=guard.Enemy.X?1:-1;var at=Shaken(guard);
            float spear=-1.35f;if(stab!=null){var way=(stab.To-stab.At)*new V(side,1);spear=MathF.Round(MathF.Atan2(way.Y,way.X)*8/MathF.Tau*4)/4*MathF.Tau/8;}
            var body=Sculpt($"tombguard{beat}{spear}{stab!=null}",120,120,90,side,c=>Bestiary.TombGuard(c,beat,0,spear,stab!=null));
            float rise=man.State==GoldenExecutioner.Do.Stride && man.T<.9f && man.Guards[1-g].Life>0 && guard.Life>=2 && guard.Enemy.Y<112?man.T/.9f:1;
            float back=stab!=null?stab.Progress*4:0;
            if(rise>=1)frame.Cast(body.Body,new(0,0,120,120),new((int)(at.X-side*back)-60,(int)at.Y-90),90,.34f,.5f);
            Sorted(at.Y,()=>{frame.Contact((int)at.X+1,(int)at.Y,11,4,.5f);if(rise<1){int h=(int)(90*rise);frame.BlendRect(body.Body,new(0,0,120,h+4),new((int)at.X-60,(int)at.Y-h));}else Lay(body,90,(int)(at.X-side*back),(int)at.Y,guard.Flash>.06f);});
        }
        if(gone && after>5)return;
        Sorted(spot.Y,()=>{
            frame.Contact(x+2,y,25,6,.55f*(gone?Math.Clamp((5-after)/2,0,1):1));
            var body=gone && after>2.9f?Fading($"golden-gone",model,Math.Clamp((int)((after-2.9f)*4),1,7)):model;
            Lay(body,180,x,y,hurt);
            if(gone && after>2.2f)for(int i=0;i<60;i++){float r=(clock*.8f+i*.173f)%1;Box((int)(x-30+i*37%60+r*r*30),(int)(y-90+i*23%80+r*30),i%4==0?2:1,1,i%3==0?"fff4d0":"e4cc94");}
        });
        if(state==GoldenExecutioner.Do.Drag && man.Now!=GoldenExecutioner.Blow.Long && p>.3f)for(int i=0;i<7;i++){float r=(clock*2.4f+i*.31f)%1;int sx=(int)(x-man.Side*(46+r*14+i*2)),sy=(int)(y-4-r*(8+i));Box(sx,sy,i%3==0?2:1,1,i%2==0?"fff8c4":"ff9a3c");}
        if(gone && after>1.1f){
            // The mask rolls away. There was never anything behind it.
            float t=Math.Clamp((after-1.1f)/1.1f,0,1),hop=MathF.Abs(MathF.Sin(t*MathF.PI*2.5f))*(1-t)*26;int mx=(int)(x+man.Side*(22+t*34)),my=(int)(y+4+t*10);
            Sorted(my,()=>{frame.Contact(mx,my,12,4,.45f);Lay(Sculpt("mask"+(t<1?(int)(t*9):9),50,40,30,1,c=>Bestiary.FallenMask(c,t<1?(int)(t*9)*.7f:.3f)),30,mx,(int)(my-hop));});
        }
        if(state==GoldenExecutioner.Do.Struck && !gone)Stars(spot.X+man.Side*20,spot.Y-96,20);

        void Cutting(Danger blow)
        {
            if(blow.Kind=="cut" && !blow.Landed || blow.Kind=="stab" && !blow.Landed){MarkGround(blow);return;}
            if(blow.Kind=="stab"){if(blow.Age<.16f){var way=V.Normalize(blow.To-blow.At);Streak(blow.At.X+way.X*24,blow.At.Y-18+way.Y*24,blow.To.X,blow.To.Y-14,2,"fff8c4");}return;}
            if(blow.Kind=="cut"){if(blow.Age<.12f)Line(blow,1,"ffffff",3,0,1);return;}
            // The gold hangs over the ground that it will cross again.
            if(!blow.Landed){
                MarkGround(blow,"ffd24a");
                float s=blow.Progress;Line(blow,1,"c08a30",3,3,1);Line(blow,1,(int)(clock*20)%2==0?"fff8c4":"f0c858",1,0,1);
                if(s>.35f)Line(blow,-1,"ffffff",2,0,(s-.35f)*.35f);
            }else if(blow.Age<.26f)Line(blow,-1,blow.Age<.1f?"ffffff":"ffe88a",blow.Age<.1f?4:2,0,1);
        }
        void Line(Danger blow,int way,string ink,int size,int low,float part)
        {
            var lines=blow;nearer.Add(()=>{
                if(lines.Shape==Danger.Form.Lane){
                    V a=way>0?lines.At:lines.To,z=way>0?lines.To:lines.At;z=V.Lerp(a,z,part);
                    for(int k=-1;k<=1;k++)Streak(a.X+k*4,a.Y-14+low+k*2,z.X+k*4,z.Y-14+low+k*2,k==0?size:1,ink);return;
                }
                float half=lines.Shape==Danger.Form.Fan?lines.Half:MathF.PI,mid=lines.Shape==Danger.Form.Fan?lines.Angle:-MathF.PI/2;
                for(int k=0;k<4;k++){
                    float r=lines.Size-4-k*9;V last=default;int steps=(int)(Math.Max(6,half*22)*part);
                    for(int i=0;i<=steps;i++){float a=mid+way*man.Side*(-half+2*half*part*i/Math.Max(1,steps));var to=lines.At+new V(MathF.Cos(a)*r,MathF.Sin(a)*r-10+low);if(i>0)Streak(last.X,last.Y,to.X,to.Y,k==0?size:1,ink);last=to;}
                }
            });
        }
    }
}
