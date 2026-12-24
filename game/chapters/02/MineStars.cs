using System;

// The Ashen Peaks. The mine runs through a body as big as the mountain, and these are parts of it.
static partial class Bestiary
{
    const string Void="06040e 0b0818 120d24 1c1534 2a2048";
    static void Planet(Clay c,float turn,float wide,float tall,float x,float y,float size,string ramp,bool ring)
    {
        float a=x+MathF.Cos(turn)*wide,b=y+MathF.Sin(turn)*tall;
        c.Ball(a,b,size,size,ramp,.4f,Bands);
        if(ring)for(int i=-4;i<=4;i++)c.Dot(a+i,b+i*.3f,1,1,"fff0b0");
    }
    // A drop of what runs in the walls. Each drop is a small galaxy.
    static void Galaxy(Clay c,Pose p)
    {
        const string arms="1a0f38 38206c 6b3aa0 b765c4 f6b8e4";
        float squash=p.Wind>0?1-.18f*p.Wind:p.Hit>0?1.1f:1+p.Step*.05f,wide=18/MathF.Sqrt(squash),tall=16*squash,lean=5*p.Hit,y=-tall-1;
        float spin=p.Frame<8?p.Frame*MathF.Tau/16:p.Wind>0?3+p.Wind*2:6;
        string[] worlds={"3a1a2c 7a3440 c0604c f0a060 ffe0a0","16324a 22668e 3a9ac0 84d0e0 e0fbff","2c3a24 4e6a3a 82a050 c0d078 f4f8c0"};
        void Orbit(bool front)
        {
            for(int i=0;i<3;i++){
                float turn=spin*2+i*2.09f;
                if(MathF.Sin(turn)>0==front)Planet(c,turn,wide+8+i%2*3+6*p.Hit,6+i,lean,y+3,2.6f+i%2,worlds[i],i==1);
            }
        }
        Orbit(false);
        c.Ball(0,-2.5f,wide+3,4,Void,0,Far);
        c.Ball(lean,y,wide,tall,arms,.1f*p.Hit,(u,v)=>{
            // Two arms wind out from a bright middle.
            float r=MathF.Sqrt(u*u+v*v),a=MathF.Atan2(v,u)*2-MathF.Log(r+.12f)*4.2f-spin*2,wave=MathF.Cos(a);
            return r<.24f?3:wave>.55f?2:wave>0?0:-2;
        });
        for(int i=0;i<9;i++){
            float a=i*2.4f,r=.35f+i*.065f;
            c.Dot(lean+MathF.Cos(a)*wide*r,y+MathF.Sin(a)*tall*r,1,1,i%3==0?"fff6d0":"d8c8ff");
        }
        // Two stars look back.
        for(int i=0;i<2;i++){
            float x=lean-1+i*8;int r=p.Wind>0?3:2;
            c.Dot(x-1,y-4,3,3,"1a0f38");c.Dot(x,y-3-r,1,2*r+1,"fff6d0");c.Dot(x-r,y-3,2*r+1,1,"fff6d0");c.Dot(x,y-3,1,1,"ffffff");
        }
        Orbit(true);
    }
    // A star that died inside the body. It pulls.
    static void HollowStar(Clay c,Pose p)
    {
        float swell=1+.12f*p.Wind-.15f*p.Hit+p.Step*.03f,y=-25+p.Breath*1.5f,r=10.5f*swell,wide=22+4*p.Wind+7*p.Hit,tall=6.5f+p.Wind;
        void Ring(bool front)
        {
            for(int j=0;j<5;j++)for(int i=0;i<180;i++){
                float a=i*MathF.Tau/180;
                if(MathF.Sin(a)>0!=front)continue;
                float w=wide-j*1.7f,h=tall-j*.75f,flow=(a*3/MathF.Tau+p.Frame*.125f+j*.2f)%1;
                string ink=j==0?"a8321e":j==1?flow<.5f?"e0662c":"c44a24":j==2?flow<.6f?"ffb04a":"f08030":j==3?flow<.4f?"fffbe0":"ffdc80":"ff9a3c";
                float x=MathF.Cos(a)*w,b=MathF.Sin(a)*h;
                c.Dot(x,y+b-x*.16f,1,1,ink);
            }
        }
        void Falling(int i,bool front)
        {
            // Stones and a miner's lamp go around, and in.
            float turn=(p.Frame*.785f)+i*1.57f,near=p.Hit>0?1.5f:p.Wind>0?1-.45f*p.Wind:1;
            if(MathF.Sin(turn)>0!=front)return;
            float a=MathF.Cos(turn)*(29-i)*near,b=y+MathF.Sin(turn)*11*near-a*.16f;
            if(i==3){c.Plate(Steel,2,a-2,b-3,a+3,b-3,a+3,b+4,a-2,b+4);c.Dot(a,b-1,2,3,"ffe28a");}
            else c.Plate(Stone,2+i%2,a-3,b-1,a,b-3-i%2,a+3,b,a+1,b+3,a-2,b+2);
        }
        for(int i=0;i<4;i++)Falling(i,false);
        Ring(false);
        // The light bends over the top of it.
        for(int i=0;i<90;i++){float a=MathF.PI+i*MathF.PI/90;c.Dot(MathF.Cos(a)*(r+2.4f),y+MathF.Sin(a)*(r+2.4f),1,1,i%7<4?"ffdc80":"f08030");c.Dot(MathF.Cos(a)*(r+3.4f),y+MathF.Sin(a)*(r+3.4f),1,1,"a8321e");}
        c.Ball(0,y,r,r,"030208 030208 05040c 07050f 0b0818");
        Ring(true);
        for(int i=0;i<4;i++)Falling(i,true);
        if(p.Wind>0)for(int i=0;i<10;i++){float a=i*.63f+p.Frame,q=30-14*p.Wind+i%3*3;c.Line(MathF.Cos(a)*q,y+MathF.Sin(a)*q*.7f,MathF.Cos(a)*(q-4),y+MathF.Sin(a)*(q-4)*.7f,"ffdc80");}
    }
    // Some of the stars here are eyes. This one came down on a nerve to look at you.
    static void StarEye(Clay c,Pose p)
    {
        const string fire="6a2a20 b0522a e8923a ffcf62 fff6c0",nerve="3a0f1e 6e1c30 a8344a d8646c ffa8a0",white="8a7480 c0acb0 e8dcd4 faf4e8 ffffff";
        float sway=p.Step*2,y=-26+p.Breath*2-3*p.Wind,x=sway*.5f+3*p.Hit;
        c.Tube("120810 1c0a14 2a0e1a 3a1422 4a1c2c",-sway*.6f,-82,1,2-sway*.4f,-60,1.6f);
        c.Tube(nerve,Bands,2-sway*.4f,-62,1.8f,-2+sway*.2f,-48,2,x,y-10,2.6f);
        c.Tube(nerve,2-sway*.4f,-62,1,8,-56,.8f,10-sway,-50,.6f);
        // It looks at the ground in front of it, and what it looks at burns.
        if(p.Wind+p.Hit>0){
            float reach=p.Hit>0?1:.75f*p.Wind;
            for(int j=0;j<28*reach;j++)for(int i=-j/3-3;i<=j/3+3;i++)if((i+j*3+60)%(p.Hit>0?2:4)==0)c.Dot(x+5+j*.75f+i,y+7+j,1,1,p.Hit>0?"fff6c0":"ffcf62");
        }
        for(int i=0;i<10;i++){
            float a=i*MathF.Tau/10-1.57f+p.Step*.06f;
            c.Spike(fire,x+MathF.Cos(a)*7,y+MathF.Sin(a)*7,a,(i%2==0?13:8)+p.Lift*(i%2*2-1)+2*p.Wind,6,i%2==0?3:2);
        }
        c.Ball(x,y,10.5f,10.5f,fire);
        float open=p.Hit>0?1:p.Wind>0?.55f+.45f*p.Wind:p.Frame==5?.12f:.6f;
        c.Ball(x+1.5f,y+.5f,8,7*open+.6f,white);
        if(open>.3f){
            float look=2.5f+1.5f*p.Wind;
            c.Ball(x+1.5f+look,y+1+look*.5f,4.2f,Math.Min(4.2f,7*open),"3a1030 6e1f4a b0406a e87a90 ffc0c0");
            c.Dot(x+1+look,y-1+look*.5f,2,(int)(5*open)+1,"0b0612");c.Dot(x+look,y-1+look*.5f,1,1,"ffffff");
            for(int i=0;i<3;i++)c.Line(x-5,y-2+i*3,x-2,y-1+i*2,"d8646c");
        }
    }
}
