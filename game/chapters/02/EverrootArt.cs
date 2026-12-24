using System;

// The body of the Everroot while the seal holds him. The kind tree he was is Tree, in RiverTrialView.cs.
static partial class Bestiary
{
    /// <summary>A trunk of drowned wood that grew eyes, with writhing roots where a crown should be.</summary>
    /// <remarks>
    /// Gold belongs to the open mouth alone, because it tells the player to strike.
    /// Everything else stays bone, violet and the cold colour of the eyes.
    /// </remarks>
    static void Everroot(Clay c,Pose p,bool late)
    {
        string bark=late?"1d1226 412740 70495a a37a78 e2c0a6":"221b22 463836 756454 a8977a dfd2ac";
        const string flesh="35122a 632340 95405a c8747c f0b4a6",gut="12081a 220d24 3a1430 5e2440 86384e";
        string iris=late?"3a1460 6c2ca4 a957e4 dc9cff ffe6ff":"17402e 2c7048 5bb05c a8e46c f0ffb8";
        bool open=p.Rank==1;
        float raise=p.Wind-1.1f*p.Hit,gape=open?1:p.Hit>0?.7f:.3f*p.Wind,sway=p.Step,turn=p.Lift;
        // A windup carries the idle sway in ranks 2 to 9, so the roots keep moving while the arms rise.
        if(p.Rank>=2){sway=MathF.Sin((p.Rank-2)*MathF.Tau/8);turn=MathF.Cos((p.Rank-2)*MathF.Tau/8);}
        // How far the lids stand apart. The great eye rolls shut when the mouth falls open.
        float stare=open?.3f:p.Hit>0||p.Wind>.9f?1:.72f+.25f*p.Wind;
        int Ridge(float u,float v)=>(int)MathF.Floor(v*4+MathF.Sin(u*9)*.8f+30)%3==0?-1:0;
        int Shade(float u,float v)=>Ridge(u,v)-1;

        // A limb that keeps bending. Pale cups sit in a row along its inner side.
        void Limb(float x,float y,float angle,float length,float thick,float bend,float beat,bool far=false,bool cups=true,int twigs=0)
        {
            const int joints=10;
            var line=new float[(joints+1)*3];
            var forks=new System.Collections.Generic.List<Action>();
            for(int i=0;i<=joints;i++){
                float t=i/(float)joints;
                line[i*3]=x;line[i*3+1]=y;line[i*3+2]=Math.Max(.9f,thick*(1-t*.88f));
                angle+=bend*(.35f+t*1.5f)/joints+MathF.Sin(t*5+beat)*.05f;
                x+=MathF.Cos(angle)*length/joints;y+=MathF.Sin(angle)*length/joints;
                // Twigs fork off on alternate sides, so a limb still reads as a branch.
                if(twigs>0 && i is 3 or 5 or 7){
                    float a=x,b=y,side=i==5?1:-1,w=angle+side*.85f,long1=length*(.36f-i*.02f),thin=line[i*3+2]*.62f;
                    forks.Add(()=>Limb(a,b,w,long1,thin,-side*1.5f,beat+a,far,false,twigs-1));
                }
            }
            foreach(var fork in forks)fork();
            float inner=MathF.Sign(bend);
            c.Tube(bark,(u,v)=>{
                float w=v*inner;
                if(cups && !far && w is >.35f and <.8f && u is >.12f and <.8f && (int)(u*length/2.6f)%3==0)return 2;
                return far?Shade(u,v):Ridge(u,v);
            },line);
        }
        // Lids are part of the wood, so a shut eye is only a scar.
        void Watcher(float x,float y,float r,float lids,float tilt=0,float look=0)
        {
            c.Ball(x,y,r+2.2f,r*.8f+2,bark,tilt,(u,v)=>-1);
            if(lids<.12f){c.Line(x-r,y,x+r,y+1,"150d1c");return;}
            c.Ball(x,y,r,r*.72f*lids+.6f,"4a3a50 8a7a84 c4b8a8 ece4c8 fffff0",tilt);
            float d=r*.62f*Math.Min(1,lids+.2f);
            c.Ball(x+look*r*.35f,y,d,d,iris);
            int tall=Math.Max(2,(int)(d*1.5f)),wide=r>8?3:r>4?2:1;
            c.Dot(x+look*r*.35f-wide/2,y-tall/2,wide,tall,"0c0614");
            c.Dot(x+look*r*.35f-d*.5f,y-d*.5f,r>4?2:1,1,"ffffff");
        }

        // Roots that should hold the ground reach for the ceiling instead.
        for(int d=-1;d<=1;d+=2){
            float lift=.10f*raise;
            Limb(d*8,-86,-1.57f+d*.45f,50,6,d*1.5f,sway+d,true,false,1);
            Limb(d*14,-80,-1.57f+d*(1.0f-lift),92,8.5f,d*.7f,turn+d*2,true,false,1);
            Limb(d*16,-72,-1.57f+d*(1.42f-lift),128,9,d*-.5f,sway*1.2f+d,true,false,1);
            // Threads of rot hang from the longest limbs.
            for(int i=0;i<7;i++){
                float x=d*(46+i*14),top=-88+i*2.5f+MathF.Abs(i-3)*1.5f,drop=11+i*7%15;
                c.Line(x,top,x+sway*1.2f,top+drop,i%2==0?bark.Split(' ')[1]:"2a1a34");
                c.Dot(x+sway*1.2f,top+drop,1,2,i%3==0?iris.Split(' ')[3]:flesh.Split(' ')[2]);
            }
            Limb(d*14,-82,-1.57f+d*(.72f-lift),74,7.5f,d*1.9f,turn*1.3f+d,false,true,1);
            Limb(d*17,-74,-1.57f+d*(1.3f-lift*2),126,9,d*.75f,sway+d*3,false,true,1);
            Limb(d*5,-90,-1.57f+d*.2f,36,5,d*-2.4f,turn+d);
            // The last leaves have gone black.
            for(int i=0;i<9;i++)c.Leaf(d*(26+i*11),-92+i*2.2f-i%3*6+sway*(i%2),1.2f+i*.5f+d*.4f,8,late?"150d20 2c1836 4c2850 74406c a8688e":"171a1c 28322c 40503c 647650 96a06a");
        }

        // Feelers spread over the floor and curl at the tips.
        for(int d=-1;d<=1;d+=2)for(int i=3;i>=0;i--)
            Limb(d*(10+i*2),-14+i,d>0?.16f-i*.10f:3.14f-.16f+i*.10f,52+i*15,8-i,d*(i%2==0?-.75f:.35f)*(i==3?.6f:1),i,i>1,i%2==0);
        c.Tube(bark,(u,v)=>(int)MathF.Floor(v*7+MathF.Sin(u*11)*.9f+30)%4==0?-1:0,
            0,-15,25,-1,-32,21,1,-52,26,-1,-70,24,0,-88,15);
        c.Soft=true;
        for(int i=-3;i<=3;i++)c.Tube(bark,Ridge,i*6,-20+Math.Abs(i)*2,5,i*10,-8,4.6f,i*15,-2+(3-Math.Abs(i))*.7f,3,i*21,3-Math.Abs(i)*.6f,1.1f);
        // Swellings push out from under the bark.
        c.Ball(-19,-66,8,10,bark,.3f,Ridge);c.Ball(20,-42,7,9,bark,-.2f,Ridge);c.Ball(16,-76,8,7,bark,.2f,Ridge);c.Ball(-20,-38,6,8,bark,.1f,Ridge);
        c.Soft=false;

        // Two pairs of arms rise before the ground breaks, then beat down.
        for(int d=-1;d<=1;d+=2){
            float up=Math.Max(0,raise),down=Math.Max(0,-raise);
            float ex=d*(50+5*raise),ey=-46-12*raise+sway*1.5f,hx=d*(59-5*raise),hy=-15-50*up+down*8+sway*1.5f;
            c.Tube(bark,Ridge,d*20,-60,8,d*36,-62-down*6,7,ex,ey,5.6f,d*(61+2*raise),(ey+hy)/2,5,hx,hy,4.2f);
            for(int i=0;i<4;i++){
                float t=(i+.6f)/4.4f;
                c.Ball(ex+(hx-ex)*t-d*2.5f,ey+(hy-ey)*t,1.9f,1.7f,flesh);
            }
            // Fingers are roots as well. They open wide at the top of the swing.
            float way=raise>.1f?-1.57f:1.57f;
            for(int j=-1;j<=1;j++)Limb(hx,hy,way+j*(.4f+.35f*up),17+6*up,3.2f,(j==0?d*.5f:j)*(raise>.1f?.9f:-.9f),0,false,false);
        }

        // A round mouth with rings of teeth. It is the only thing here that shines gold.
        const float my=-24;
        float mw=10+4.5f*gape,mh=4+9*gape;
        c.Ball(0,my,mw+3.5f,mh+3.2f,flesh,0,(u,v)=>(int)MathF.Floor(MathF.Atan2(v,u)*5+40)%2==0?-1:0);
        c.Ball(0,my,mw,mh,gut);
        if(open){
            c.Ball(0,my,mw-3,mh-3,"b5401f f07c26 ffb441 ffe07c fffbd4");
            c.Ball(0,my,mw-7,mh-7,"ffb441 ffd060 ffe07c fff2b0 ffffff");
        }
        for(int i=0;i<14;i++){
            float a=(i+.5f)*MathF.Tau/14,u=MathF.Cos(a),v=MathF.Sin(a);
            if(gape<.2f && Math.Abs(v)<.35f)continue;
            c.Spike(Bone,u*mw,my+v*mh,MathF.Atan2(-v*mh,-u*mw),2.6f+3.2f*gape,3,3);
        }

        // One great eye, and the lesser ones that woke around it.
        Watcher(0,-57,12.5f,stare,0,open?0:sway*.25f);
        c.Soft=true;
        c.Tube(bark,Ridge,-16,-58,2.2f,-9,-67+stare*-1.5f,3,0,-69-stare*2,3.4f,9,-67+stare*-1.5f,3,16,-58,2.2f);
        c.Soft=false;
        float small=open?.1f:stare;
        Watcher(-19,-69,4.6f,small,.2f,sway*.5f);
        Watcher(18,-41,3.8f,p.Frame is 5?0:small,-.2f,-sway*.5f);
        Watcher(-20,-39,3.2f,p.Frame is 2?0:small,.1f,turn*.5f);
        if(late || p.Wind>.3f || p.Hit>0){
            Watcher(17,-77,4.2f,small,-.3f,turn*.5f);
            Watcher(-7,-80,2.8f,p.Frame is 6?0:small);
            Watcher(21,-60,2.6f,small);
        }
        if(late){
            Watcher(-14,-13,2.8f,small,.2f);Watcher(13,-9,2.4f,p.Frame is 3?0:small);
            for(int d=-1;d<=1;d+=2)Watcher(d*50,-85+sway,3.4f,small,0,d*.4f);
        }
        // The relic is still caught in the wood.
        c.Ball(4,-91,4,5.5f,late?"3c1a5c 6c33a0 a85fe0 dca0ff fff0ff":"1d4a4c 2f7a69 5fbb91 a6f2bd f2fff0");
    }
    /// <summary>What breaks through the floor: hooked feelers with pale tips that stay bright on dark stone.</summary>
    static void Feeler(Clay c,Pose p)
    {
        const string hide="1d1226 47283f 8a4a5c d99a84 ffecc8";
        float h=p.Frame==0?9:p.Frame==1?15:21,lean=p.Rank-1;
        c.Ball(0,-.5f,6,2,"150d1c 241a26 3a2c38 54424c 75606a");
        for(int i=0;i<3;i++){
            int k=i==2?0:i*2-1;
            float tall=h-Math.Abs(k)*(6+lean*k*2),x=k*4;
            c.Tube(hide,(u,v)=>u>.6f?2:u<.3f?-1:0,x,0,2.1f,x+k*2+lean,-tall*.45f,1.7f,x+k*1.5f+lean*2.5f,-tall*.8f,1.2f,x-k*1.5f+lean*4,-tall,.8f);
        }
    }
}
