using System;

// The coast, where the tide is a breath.
static partial class Bestiary
{
    static readonly string[] waking={"e8f6f0","fff757"};
    // It is made of what the sea left. It only moves with the water.
    static void Tidebound(Clay c,Pose p)
    {
        const string flesh="12333c 1f5258 34787a 5aa39a 9ed8c4",weed="1f3a24 35592f 557f3a 86ab4c bfd878",wave="16324a 22566e 347f92 6ab7bf c5f3ec";
        float lean=-4*p.Wind+7*p.Hit,rise=3*p.Wind-2*p.Hit+p.Breath*1.4f,neck=-31-rise,s=p.Step;
        c.Ball(0,-2.5f,24+2*p.Lift,5.5f,wave,0,Far);
        int Ripples(float u,float v)=>(u*4.5f+v*v*.35f+20)%1<.2f?1:0;
        // The far arm.
        c.Tube(flesh,Far,lean+8,neck+7,4.4f,lean+16,neck+13,4,lean+17+3*p.Hit,neck+22-s,3.4f);
        c.Tube(flesh,Ripples,0,-12,12.6f,lean*.4f,-17,13,lean*.8f,neck+7,9.6f);
        for(int i=0;i<3;i++)c.Ball(lean*.3f+(i==1?6:-5+i),-9-i*7-rise*.3f,2.4f,1.7f,Bone,.3f);
        c.Ball(lean+1,neck-3,9.4f,9.6f,flesh);
        // Weed hangs where the ears would be.
        for(int d=-1;d<=1;d+=2)c.Tube(weed,Bands,lean+1+d*8,neck-7,1.7f,lean+1+d*12,neck-7+s,1.7f,lean+1+d*13,neck+2+s*2,1.1f);
        for(int i=0;i<2;i++){
            float x=lean-1+i*7;
            c.Dot(x-1,neck-5,4,6,"12333c");c.Dot(x,neck-4,2,4,waking[p.Wind>0?1:0]);
        }
        c.Dot(lean+2,neck+3,p.Hit>0?5:3,p.Hit>0?3:1,"0d2028");
        // The near arm lifts like a wave and falls like one.
        float ax=lean-8,ay=neck+8,ex=ax-7+6*p.Wind+15*p.Hit,ey=ay+7-14*p.Wind-6*p.Hit,hx=ax-8+9*p.Wind+30*p.Hit,hy=ay+18-39*p.Wind-7*p.Hit+s;
        for(int i=-2;i<=2;i++)c.Tube(flesh,hx,hy,1.5f,hx+MathF.Cos(p.Hit>0?.25f+i*.35f:p.Wind>0?-1.57f+i*.4f:1.57f+i*.3f)*8,hy+MathF.Sin(p.Hit>0?.25f+i*.35f:p.Wind>0?-1.57f+i*.4f:1.57f+i*.3f)*8,1);
        c.Tube(flesh,Ripples,ax,ay,4.8f,ex,ey,4.2f,hx,hy,3.2f);
        c.Ball(-13,-2,8,3,wave,.1f);c.Ball(11+3*p.Hit,-1.5f,10+4*p.Hit,3,wave,-.1f);
        for(int i=0;i<5;i++)c.Dot(-20+i*9+s,-4-i%2*2,4,1,"e4fbff");
    }
    /// <summary>A bank of something loose, such as fog or dug snow. It has no outline, because it has no edge of its own.</summary>
    /// <param name="ink">Five colours from the shaded foot to the light on the upper left.</param>
    /// <param name="p">Lumps as (x, y, half width, half height).</param>
    static void Lumps(Clay c,string[] ink,params float[] p)
    {
        float near=1e9f,far=-1e9f,high=1e9f,low=-1e9f,step=1/c.Scale;
        for(int i=0;i<p.Length;i+=4){near=Math.Min(near,p[i]-p[i+2]);far=Math.Max(far,p[i]+p[i+2]);high=Math.Min(high,p[i+1]-p[i+3]);low=Math.Max(low,p[i+1]+p[i+3]);}
        // A mirrored bank is lit from the same side. The callback of a hidden ball tells which way this cell faces: its first column is on the left.
        float left=0;
        c.Ball(p[0],p[1],1.2f,1.2f,Bone,0,(u,v)=>{if(left==0 && MathF.Abs(u)>.2f)left=u<0?1:-1;return 0;});
        for(float y=MathF.Floor(high);y<=low;y+=step)for(float x=MathF.Floor(near);x<=far;x+=step){
            float top=0,a=0,b=0;int own=0;
            for(int i=0;i<p.Length;i+=4){
                float u=(x-p[i])/p[i+2],v=(y-p[i+1])/p[i+3],z=1-u*u-v*v;
                if(z<=0 || z*p[i+3]<=top)continue;
                top=z*p[i+3];a=u;b=v;own=i;
            }
            if(top<=0)continue;
            float l=-a*.42f*left-b*.86f;
            c.Dot(x,y,1,1,ink[l>.70f?4:l>.34f?3:l>-.18f?2:l>-.58f?1:0]);
        }
    }
    /// <summary>The lowest fog creeps over the ground in a few uneven tongues.</summary>
    /// <param name="p">The lumps that they come out of.</param>
    static void FogTongues(Clay c,ReadOnlySpan<float> p,float drift)
    {
        // Where each one starts, how wide it is, and how far it reaches down.
        ReadOnlySpan<int> tongues=stackalloc int[]{-40,5,1,-31,9,3,-17,4,1,-10,7,2,9,8,3,21,3,1,29,6,2};
        float step=1/c.Scale;
        for(int k=0;k<tongues.Length;k+=3){
            int wide=tongues[k+1],deep=tongues[k+2];
            for(float n=0;n<wide;n+=step){
                float x=MathF.Floor(tongues[k]+drift*(k%2==0?1:-1))+n,low=-99;
                for(int i=0;i<p.Length;i+=4){float u=(x-p[i])/p[i+2];if(u*u<1)low=MathF.Max(low,p[i+1]+p[i+3]*MathF.Sqrt(1-u*u));}
                // One long side and one short one.
                float reach=MathF.Min(deep,MathF.Min(1+n*.6f,(wide-n)*1.1f));
                if(low>-50)for(float j=-1;j<reach;j+=step)c.Dot(x,MathF.Floor(low)+j,1,1,fogInk[0]);
            }
        }
    }
    static readonly string[] fogInk={"5a7078","70878d","8b9ea2","acbbba","e2eae5"},snowInk={"6484aa","86a5c4","abc5d9","d5e6ef","ffffff"};
    // The sea is gone, so it swims in the fog.
    static void FogEel(Clay c,Pose p)
    {
        const string skin="0f1830 1c2c50 2f4676 5478aa a0c4e0";
        float s=p.Step*2,lean=-9*p.Wind+13*p.Hit,hx=20+lean,hy=-29-5*p.Wind+9*p.Hit+p.Breath*2,jaw=1.5f+4*p.Wind+6*p.Hit;
        int Back(float u,float v)=>v<-.45f?2:v>.5f?-1:0;
        // Fog lies behind it and in front of it. Each lump of it swells in its own time.
        float Swell(int i)=>p.Frame<8?MathF.Sin(p.Frame*MathF.Tau/8+i*2.1f):0;
        Lumps(c,fogInk,-29,-5+Swell(0)*.6f,10,5,-13,-7+Swell(1)*.7f,9,5,15,-6+Swell(2)*.7f,12,5.5f,30,-3,8,3.5f);
        c.Tube(skin,Back,-40,-6,2,-33,-14-s,4,-22,-20-s,6,-10,-15,6.6f,-2,-5,6.4f);
        c.Plate("3a5478 5478aa 7ea4cc a8cbe4 d6ecf6",2,-34,-17-s,-24,-32-s,-17,-25-s,-13,-20);
        c.Tube(skin,Back,-1,-3,6.4f,5,-9,6.6f,9+lean*.4f,-19-3*p.Wind,6.2f,hx-5,hy+1,5.6f);
        c.Tube(skin,hx,hy+4,3.2f,hx+13,hy+4+jaw,1.7f);
        c.Plate(Hollow,1,hx+2,hy+2,hx+16,hy+1,hx+14,hy+3+jaw,hx+2,hy+5);
        c.Ball(hx,hy,7.6f,6.4f,skin,.05f);
        c.Tube(skin,Back,hx+2,hy-.5f,5,hx+16,hy+.5f,2.6f);
        // Thin teeth that do not fit the mouth.
        for(int i=0;i<4;i++){c.Dot(hx+5+i*3,hy+3,1,3+i%2,"f4f7ea");c.Dot(hx+6+i*3,hy+1+jaw*(.6f+i*.13f),1,3,"d8dfcf");}
        c.Ball(hx+4,hy-2,2.8f,2.8f,"5a3a1c 9a6a28 d8a040 ffd46a fff2b8");c.Dot(hx+4,hy-4,1,4,"120b14");
        if(p.Wind>0)c.Dot(hx+3,hy-3,1,1,"fffbe0");
        for(int i=0;i<3;i++)c.Line(hx-6-i*3,hy-1+i*3,hx-5-i*3,hy+3+i*3,"0f1830");
        // The lower edge runs out in tongues, and two lumps roll up against the body.
        Lumps(c,fogInk,Front());
        FogTongues(c,Front().AsSpan(0,32),Swell(3)*.8f);
        float[] Front()=>new[]{
            -35+Swell(3),0,7,3,-25,-2+Swell(0)*.5f,9,5,-15,1,7,3.4f,-8+Swell(1),-4+Swell(1)*.8f,7.5f,6,2,0,8,3.6f,
            13,-3.4f+Swell(2)*.8f,8,5.6f,21,.6f,7,3.2f,30,-1+Swell(4)*.5f,7,3.4f,38-Swell(3),1,4.5f,2,
            -44+Swell(2)*1.4f,-1,2.6f,1.4f,-20+Swell(4)*1.4f,5.4f,3.4f,1.3f,8+Swell(0)*1.4f,5.2f,3,1.2f,45+Swell(1)*1.4f,-1.6f,2.6f,1.2f};
    }
    // She sings to the deep, not to you.
    static void Siren(Clay c,Pose p)
    {
        const string hair="0f1f1c 1b3630 2b5444 477a5c 7fae84",scale="123c3c 1c5c56 2f867a 5cb69c b0ead0",skin="5a6c6c 8ba39c b8cdbd dcebd6 f8fff0";
        float lean=-2*p.Wind+4*p.Hit,sway=p.Step,y=-36+p.Breath;
        // A kitchen chair on the sea floor.
        c.Tube(Wood,Grain,-15,-42,1.8f,-12,-1,1.8f);c.Tube(Wood,Far,-6,-44,1.6f,-3,-3,1.6f);
        for(int i=0;i<4;i++)c.Tube(Wood,-14.6f+i*.4f,-40+i*6,1.4f,-6+i*.4f,-41+i*6,1.4f);
        c.Tube(Wood,Far,10,-14,1.5f,10,-2,1.5f);
        c.Plate(Wood,3,-14,-16,10,-17,13,-13,-9,-12);
        c.Tube(Wood,Grain,7,-13,1.7f,7,0,1.7f);
        // The tail hangs over the seat.
        c.Plate(scale,3,20,-5,29,-12+sway,28,-5+sway,32,0,22,0);
        c.Tube(scale,(u,v)=>(int)MathF.Floor(u*13+Math.Abs(v)*2)%2==0?-1:0,lean*.4f,-24,5.6f,2,-16,6.4f,11,-11,5.4f,21,-3,2.8f);
        c.Tube(hair,Fell,lean-2,y-1,5.6f,lean-5-sway,-25,4.6f,lean-6-sway*1.5f,-13,2);
        void Arm(int d)
        {
            float sx=lean+d*5,hx=sx+d*3+(d>0?7:-5)*Math.Max(p.Hit,p.Wind*.6f),hy=-15-10*Math.Max(p.Hit,p.Wind);
            c.Tube(skin,d>0?Far:null,sx,-28,2.1f,(sx+hx)/2+d*2,(-28+hy)/2+2,1.9f,hx,hy,1.7f);
            for(int i=-1;i<=1;i++)c.Line(hx,hy,hx+2+i,hy+(p.Wind+p.Hit>0?-3:3),"dcebd6");
        }
        Arm(1);
        c.Tube(scale,lean*.4f,-22,5.4f,lean,-28,5.8f);
        c.Ball(lean+1,-30.5f,3,2.2f,skin);
        c.Ball(lean+1.8f,y,6.6f,7.6f,skin,0,(u,v)=>u<.6f?1:0);
        // Closed eyes and an open mouth.
        for(int i=0;i<2;i++){float x=lean-.6f+i*4.6f;c.Dot(x,y,3,1,"33504a");c.Dot(x-(i==0?1:-3),y+1,1,1,"33504a");}
        float mouth=p.Wind+p.Hit>0?1:.35f+.2f*p.Lift;
        c.Ball(lean+2.6f,y+4,1.4f+.8f*mouth,1+2.4f*mouth,"1c0a14 2a101c 431a28 5a2434 5a2434");
        c.Ball(lean+.6f,y-5.6f,7.6f,4.2f,hair,.1f,Fell,.55f);
        c.Tube(hair,Fell,lean+8,y-4,1.6f,lean+9.4f,y+5,1.7f,lean+9+sway,y+15,1);
        c.Tube(hair,Fell,lean-5.4f,y-3,1.9f,lean-6.4f,y+7,2.2f,lean-6-sway,y+18,1.4f);
        Arm(-1);
        // The song.
        int rings=p.Hit>0?3:p.Wind>0?2:p.Frame%8<4?1:0;
        for(int i=0;i<rings;i++)for(int k=-3-i;k<=3+i;k++){
            float a=k*.22f,r=9+i*6+(p.Frame%4);
            c.Dot(lean+4+MathF.Cos(a)*r,y+4+MathF.Sin(a)*r,1,1,p.Wind+p.Hit>0?"fff757":"c5f3ec");
        }
    }
}

// They counted the breaths of the sea for too long. Now they laugh.
static partial class Bestiary
{
    static void MadSailor(Clay c,Pose p,int job)
    {
        const string face="6a3f38 a06a54 d09a78 f0c8a0 ffe8c8",beard="4a2a1c 7a4628 b0703a dca058 f8d498";
        string shirt=job==0?"3a4258 6a7890 c8d4d8 ecf2ee ffffff":job==1?"4a1a28 7a2a34 b04a44 d87a5c f8b888":"24384a 3a5a6e 5a8496 88b0b8 c4dcd8";
        string slops=job==0?"241f38 38324f 565070 827c96 b9b4bf":"2a2430 463c48 6a5c62 94867e c0b49c";
        // Nothing about the way it stands is steady.
        var q=p.Frame<8?new Pose((p.Frame*3+job*2)%8,p.Rank):p;
        Guard(c,q,new(slops,shirt,1,job,(u,v)=>(int)MathF.Floor(u*9+20)%2==0?-2:0),(x,y)=>{
            x+=q.Step*1.2f;
            c.Ball(x,y,6.8f,7.2f,face,.08f*q.Step);
            if(job==1)c.Ball(x+1,y+6,6,4.4f,beard,0,Fell);
            // Eyes that never close, and a grin that is too wide.
            for(int i=0;i<2;i++){
                float e=x-.4f+i*5.4f;int big=i==job%2?4:3;
                c.Ball(e,y-1.6f,big*.72f,big*.76f,"9aa0a4 d0d4d0 f4f4ec ffffff ffffff");
                c.Dot(e+(p.Wind>0?.6f:-.4f+q.Step*.5f),y-2,1,p.Wind>0?2:1,p.Wind>0?"c81e1e":"1a1018");
            }
            float grin=p.Wind+p.Hit>0?4:3;
            c.Dot(x-3,y+2,10,(int)grin,"3a0f18");
            for(int i=0;i<5;i++)c.Dot(x-2+i*2,y+2,1,1+(i+job)%2,"fff6e0");
            c.Dot(x-4,y+1,1,2,"6a3f38");c.Dot(x+7,y+1,1,2,"6a3f38");
            if(job==0){c.Ball(x-.5f,y-5,7.4f,4.4f,Blood,0,null,.35f);c.Tube(Blood,x-7,y-4.4f,1.3f,x+7,y-5,1.3f);c.Plate(Blood,2,x-6,y-5,x-14,y-3+q.Step*2,x-12,y+1+q.Step,x-6,y-2);}
            else if(job==1){c.Ball(x,y-5.5f,7.6f,4.4f,"1a2438 2c3c58 445a7c 6a86a4 a4bccc",0,null,.3f);c.Tube("1a2438 2c3c58 445a7c 6a86a4 a4bccc",x-7,y-4.6f,1.5f,x+9,y-4.4f,1.3f);}
            else for(int i=0;i<6;i++)c.Spike(beard,x-6+i*2.2f,y-5,-2.3f+i*.32f+q.Step*.06f,7+i%2*3,3,2+i%2);
        },(x,y)=>{
            if(job==2){
                // The net. It has caught shoes before.
                float open=p.Hit>0?1:.35f+.3f*p.Wind;
                for(int i=0;i<=5;i++){
                    float a=.2f+i*.5f*open+(1-open)*1.1f;
                    float u=x+MathF.Cos(a)*22*Math.Max(open,.7f),v=y+MathF.Sin(a)*19;
                    c.Line(x,y,u,v,"d8c8a0");
                    for(int k=1;k<4;k++){
                        float b=a+.5f*open,t=k/3.6f;
                        if(i<5)c.Line(x+(u-x)*t,y+(v-y)*t,x+MathF.Cos(b)*22*Math.Max(open,.7f)*t,y+MathF.Sin(b)*19*t,"a89868");
                    }
                    c.Ball(u,v,1.6f,1.6f,Rust);
                }
            }else if(job==0)c.Tube(Steel,null,x+1,y,1.4f,x+4,y+5,1.5f,x+8,y+5,1.4f,x+9,y+1,1);
        },(x,y,a)=>{
            float u=MathF.Cos(a),v=MathF.Sin(a);
            if(job==1){
                c.Tube(Wood,Grain,x-u*13,y-v*13,1.5f,x+u*20,y+v*20,1.5f);
                c.Spike(Steel,x+u*19,y+v*19,a,11,5.5f);
                for(int d=-1;d<=1;d+=2)c.Spike(Steel,x+u*22,y+v*22,a+d*2.5f,7,2.6f);
                c.Tube("7a6a48 a89868 d8c8a0 f0e4c0 fff8e0",null,x-u*12,y-v*12,.8f,x-u*14-4,y-v*14+9,.8f,x-u*10-8,y-v*10+15,.7f);
            }else if(job==2){
                c.Tube(Wood,x-u*3,y-v*3,1.5f,x+u*11,y+v*11,1.5f);
                c.Tube(Steel,null,x+u*11,y+v*11,1.5f,x+u*17,y+v*17,1.4f,x+u*18-v*5,y+v*18+u*5,1.3f,x+u*13-v*7,y+v*13+u*7,.8f);
            }else{
                c.Plate(Steel,3,x+u*3-v*2,y+v*3+u*2,x+u*13-v*4,y+v*13+u*4,x+u*25+v*2,y+v*25-u*2,x+u*14+v*3,y+v*14-u*3,x+u*3+v*2,y+v*3-u*2);
                c.Ball(x+u*3,y+v*3,3.2f,3.2f,Brass);
            }
        });
    }
}
