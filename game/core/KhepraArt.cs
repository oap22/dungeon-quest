using Godot;
using System;
using V=System.Numerics.Vector2;

// Khepra, Devourer of Kings. It was here before the desert had a name. The crowns in its shell are not a trophy. It forgot to spit them out.
static partial class Bestiary
{
    internal const string Scarab="3a1a16 7e4522 c68733 f2c65e fff3b8",DeadGold="1c1722 453a40 6f6058 9a8872 c6b494",Chitin="110a1c 2a183a 4b2d5e 775286 b193ba",DeadShell="15121a 2c2630 453d44 625860 857a7c",
        Venom="2a4a8a 5e96dc a8dcff e8fbff ffffff";
    // Signs are cut into each plate. Nobody can read them now, and that is good.
    static int Etched(float u,float v)
    {
        if(v>.62f)return -1;
        float m=MathF.Abs(MathF.IEEERemainder(u*6.2f,1));
        if(v is >-.35f and <.25f && u is >-.8f and <.8f){
            int k=(int)MathF.Floor(u*6.2f+40);
            if(k%3==0 && MathF.Abs(m-.25f)<.06f || k%3==1 && MathF.Abs(v+.05f)<.09f && m<.33f || k%3==2 && MathF.Abs(m*m*9+(v+.05f)*(v+.05f)*14-.7f)<.22f)return -2;
        }
        return v<-.62f?1:0;
    }
    internal static void Crown(Clay c,float x,float y,float w,int kind,float turn=0,bool old=false)
    {
        string metal=old?DeadGold:kind%3==0?"4a2a14 8a5a20 d8a038 ffd868 fffbd0":kind%3==1?"2e3448 5a6480 98a4c0 d2dcec ffffff":"4a1c18 8c3e28 cc7448 f0a878 ffe0c0";
        float cos=MathF.Cos(turn),sin=MathF.Sin(turn);
        float X(float u,float v)=>x+cos*u-sin*v;float Y(float u,float v)=>y+sin*u+cos*v;
        int tips=kind%2==0?5:3;var p=new float[(tips*2+3)*2];int n=0;
        void Add(float u,float v){p[n++]=X(u,v);p[n++]=Y(u,v);}
        Add(-w,0);
        for(int i=0;i<tips;i++){float a=-w+2*w*i/(tips-1f);Add(a,-w*(i%2==0?1.25f:1.05f)-(i==tips/2?w*.35f:0));if(i<tips-1)Add(a+w/(tips-1f),-w*.52f);}
        Add(w,0);Add(w*.6f,w*.18f);Add(-w*.6f,w*.18f);
        c.Plate(metal,2,p);
        for(int i=0;i<tips;i++){float a=-w+2*w*i/(tips-1f);c.Dot(X(a,-w*1.2f)-(i==0?0:1),Y(a,-w*(i%2==0?1.25f:1.05f)-(i==tips/2?w*.35f:0))-1,2,2,"fff8dc");}
        for(int i=-1;i<=1;i++)c.Dot(X(i*w*.55f,-w*.24f)-1,Y(i*w*.55f,-w*.24f)-1,2,2,i==0?"e03a50":kind%2==0?"4a9ae0":"58c088");
    }
    /// <param name="eyes">How many of the six eyes are open.</param>
    internal static void Khepra(Clay c,int beat,int eyes,int look,bool left,bool right,bool stone)
    {
        string gold=stone?DeadGold:Scarab,dark=stone?DeadShell:Chitin;
        float w=beat*MathF.Tau/8,b=stone?3:MathF.Sin(w)*1.1f;
        // Eight legs, folded like the poles of a tent.
        for(int k=0;k<4;k++)for(int d=-1;d<=1;d+=2){
            float s=stone?0:MathF.Sin(w+k*1.4f+d)*1.3f;
            float kx=94+k*9,ky=-82+k*13+s,tx=114+k*13,ty=-34+k*13;
            c.Tube(dark,(u,v)=>(int)(u*12)%5==0?-1:0,d*48,-64+k*7+b,8.5f,d*(kx*.72f),ky-2,6.4f,d*kx,ky,5.6f);
            c.Tube(dark,d*kx,ky,5.6f,d*(kx+12),(ky+ty)/2,4.4f,d*tx,ty,2);
            c.Ball(d*kx,ky,6.6f,6,gold);c.Dot(d*kx-1,ky-3,3,1,stone?"c6b494":"fff3b8");
        }
        // The back: heavy plates, one over the other, from far to near.
        float[] wide={56,74,84,86,80,70,58};
        for(int i=0;i<7;i++){
            float y=-98+i*12+b*(1-i*.1f);
            c.Ball(0,y+5,wide[i]+2,19,dark,0,(u,v)=>-1);
            c.Ball(0,y,wide[i],18,gold,0,i%2==0?Etched:(u,v)=>v>.62f?-1:MathF.Abs(MathF.IEEERemainder(u*11,1))<.09f?-1:v<-.62f?1:0);
            // Horns along the rim of each plate.
            for(int d=-1;d<=1;d+=2)c.Spike(gold,d*(wide[i]-5),y+1,d>0?.35f:MathF.PI-.35f,15,9,2);
        }
        // Crowns of dead kings. They have grown in.
        foreach(var (x,y,s,k,t) in new[]{(-47f,-84f,8f,0,-.3f),(38f,-92f,7f,1,.24f),(-14f,-96f,6f,2,-.08f),(60f,-64f,8f,2,.42f),(-64f,-56f,7f,1,-.45f),(14f,-72f,9f,0,.1f),(-30f,-61f,6f,4,-.2f)})Crown(c,x,y+b,s,k,t,stone);
        // Shoulders of the claws.
        for(int d=-1;d<=1;d+=2){
            c.Ball(d*60,-44+b,20,16,dark);c.Ball(d*62,-48+b,16,11,gold,d*.2f);
            if(d<0?!left:!right){c.Ball(d*72,-38+b,8,8,"1a0a1e 3e1636 7a2a4a b8506a e89aa0");for(int i=0;i<4;i++)c.Dot(d*(70+i*3),-33+b+i%2*2,2,3,"a8dcff");}
        }
        // The head hangs low, between plates.
        c.Ball(0,-24+b,52,21,dark);c.Ball(0,-27+b,49,19,gold,0,(u,v)=>v>.55f?-1:MathF.Abs(u)<.03f?-1:v<-.6f?1:0);
        c.Plate(gold,3,-22,-41+b,0,-52+b,22,-41+b,14,-33+b,0,-30+b,-14,-33+b);
        c.Plate(dark,1,-7,-42+b,0,-47+b,7,-42+b,0,-36+b);if(!stone){c.Dot(-1,-43+b,3,3,"a8dcff");c.Dot(0,-42+b,1,1,"ffffff");}
        for(int i=0;i<6;i++){
            float x=new[]{-37f,-24,-10,10,24,37}[i],y=-20+b+new[]{-4f,0,2,2,0,-4}[i],r=i is 2 or 3?6.4f:5.2f;
            // The outer eyes close first. The last one to close is one of the two in the middle.
            bool open=eyes>new[]{5,3,1,0,2,4}[i];
            c.Ball(x,y,r+1.4f,r+.8f,dark);
            if(open){
                c.Ball(x,y,r,r-.4f,"4a78b8 9cc8ec dff4ff ffffff ffffff");
                c.Dot(x-1+look*1.5f,y-2,2,5,"110a1c");c.Dot(x-3+look*.5f,y-3,2,2,"ffffff");
            }else{c.Ball(x,y,r,r-.6f,gold);c.Line(x-r+1.5f,y+1,x,y+2.6f,"110a1c");c.Line(x,y+2.6f,x+r-1.5f,y+1,"110a1c");}
        }
        // Mouth parts. They never stop working.
        for(int d=-1;d<=1;d+=2){
            float m=stone?0:MathF.Sin(w*2+d)*1.6f;
            c.Tube(dark,d*12,-10+b,5,d*(19+m),-1+b,4.2f,d*(13+m),7+b,3,d*(5+m),9+b,1.4f);
            c.Tube(gold,d*24,-10+b,4.4f,d*(31+m*.5f),0,3.6f,d*(26+m*.5f),6,2);
            for(int i=0;i<3;i++)c.Tube(dark,d*(3+i*3),-9+b,1.8f,d*(3+i*2.4f+m*.4f),-1+b+i%2*2,1);
        }
    }
    internal static void TailRing(Clay c,int size,bool gold,bool stone)
    {
        float r=4.6f+size*1.5f;
        c.Ball(0,0,r+1,r,gold?stone?DeadGold:Scarab:stone?DeadShell:Chitin,0,(u,v)=>gold && MathF.Abs(v-.2f)<.1f?-1:0);
        if(gold && size>2){c.Dot(-1,-r*.2f,2,2,stone?"453a40":"7e4522");}
    }
    /// <param name="a">The way that the sting points.</param>
    internal static void Stinger(Clay c,float a,int hot,bool stone)
    {
        float cos=MathF.Cos(a),sin=MathF.Sin(a);
        c.Ball(-cos*3,-sin*3,12,11,stone?DeadGold:Scarab,0,Etched);
        for(int d=-1;d<=1;d+=2)c.Spike(stone?DeadShell:Chitin,cos*5-sin*d*7,sin*5+cos*d*7,a+d*.25f,13,7,2);
        c.Spike(stone?DeadGold:hot>1?"a8dcff e8fbff ffffff ffffff ffffff":Venom,cos*6,sin*6,a,hot>1?33:30,10,3);
        if(!stone)c.Line(cos*8,sin*8,cos*30,sin*30,"ffffff");
    }
    /// <param name="open">0 shut, 3 wide.</param>
    internal static void Pincer(Clay c,int open,bool stone)
    {
        string gold=stone?DeadGold:Scarab,dark=stone?DeadShell:Chitin;float g=open*.16f;
        c.Ball(-2,-37,15,13,dark);
        c.Ball(0,-35,19,16,gold,.15f,Etched);
        c.Ball(-7,-42,7,4.6f,gold);
        // Two hooks that close on each other. The thick one stays, the thin one moves.
        Hook(-1,1.1f,open*2.2f);Hook(1,.86f,open*3.6f);
        for(int i=0;i<3;i++)c.Dot(-9+i*8,-49+Math.Abs(i-1)*2,3,2,stone?"c6b494":"fff3b8");
        void Hook(int d,float w,float gap)
        {
            float[] x={9,19+gap,18+gap*1.5f,3+gap*1.5f},y={-31,-19,-5,5-gap*.4f};
            c.Tube(dark,d*x[0],y[0]+1,9.5f*w,d*x[1],y[1]+1,8.6f*w,d*x[2],y[2]+1,5.8f*w,d*(x[3]+1),y[3]+1,2);
            c.Tube(gold,(u,v)=>(int)(u*9)%3==0 && MathF.Abs(v)<.8f?-1:0,d*x[0],y[0],8.6f*w,d*(x[1]+1),y[1]-1,7.4f*w,d*(x[2]+1),y[2]-1,4.8f*w,d*x[3],y[3],1);
            // Teeth on the inner side, and spines on the outer side.
            for(int k=0;k<4;k++){float t=k/3f,tx=d*(x[1]-7+(x[2]-x[1])*t),ty=y[1]-3+(y[2]-y[1])*t;c.Spike(stone?DeadGold:"8a5a20 d8a038 fff3b8 ffffff ffffff",tx,ty,d>0?MathF.PI:0,5,3.4f,3);}
            for(int k=0;k<2;k++)c.Spike(gold,d*(x[1]+5),y[1]-6+k*9,d>0?-.35f:MathF.PI+.35f,8,5,2);
        }
    }
}

public partial class Room
{
    V[] reach;float reachClock;
    // Six signs. Each one is a few straight cuts.
    static readonly float[][] Cuts={
        new[]{-.6f,-.5f,.6f,-.5f, 0,-.5f,0,.6f, -.5f,.1f,.5f,.1f, -.3f,.6f,.3f,.6f},
        new[]{-.6f,0,0,-.6f, 0,-.6f,.6f,0, .6f,0,0,.6f, 0,.6f,-.6f,0, 0,-.2f,0,.2f},
        new[]{-.5f,-.6f,-.5f,.6f, -.5f,0,.4f,-.5f, -.5f,0,.4f,.5f, .5f,-.2f,.5f,.2f},
        new[]{-.6f,.5f,0,-.6f, 0,-.6f,.6f,.5f, -.3f,.1f,.3f,.1f, 0,.1f,0,.6f},
        new[]{-.6f,-.3f,.6f,-.3f, -.6f,.3f,.6f,.3f, -.2f,-.6f,-.2f,.6f, .3f,-.6f,.1f,.6f},
        new[]{0,-.6f,0,.6f, -.6f,-.2f,0,.1f, 0,.1f,.6f,-.2f, -.4f,.6f,.4f,.6f}};
    /// <summary>A sign in the sand, drawn as far as the tail has come.</summary>
    void Glyph(V at,int shape,float ink,float size,bool spoiled,Action<int,int,int,string> dot)
    {
        var cuts=Cuts[shape%6];int count=cuts.Length/4;float done=ink*count;
        for(int k=0;k<count && k<done;k++){
            float to=Math.Min(1,done-k);var a=new V(cuts[k*4],cuts[k*4+1]*.72f)*size;var b=new V(cuts[k*4+2],cuts[k*4+3]*.72f)*size;
            int steps=(int)(V.Distance(a,b));
            for(int i=0;i<=steps*to;i++){
                var p=at+V.Lerp(a,b,i/(float)Math.Max(1,steps));
                if(spoiled)p+=new V(MathF.Sin(i*1.7f+k)*4,MathF.Cos(i*2.3f+k)*3);
                dot((int)p.X,(int)p.Y,i,spoiled?"8a6a4c":"");
            }
        }
    }
    void DrawKhepra(Khepra old)
    {
        bool gone=old.Beaten;float after=old.Past?99:old.After;
        bool stone=gone && after>2.4f;
        if(reach==null || reach.Length!=5 || sculpts.Count==0 || Math.Abs(clock-reachClock)>.5f)reach=null;
        float step=Math.Clamp(clock-reachClock,0,.1f);reachClock=clock;
        int beat=stone?0:(int)(clock*3)&7,look=Math.Clamp((int)MathF.Round((visit.Feet.X-240)/70),-1,1);
        SepulchreLife();
        foreach(var blow in old.Blows)Scripture(blow);
        // The wet signs.
        foreach(var sign in old.Signs){
            float full=sign.Ink;bool whole=old.State==Khepra.Do.Word;
            if(!sign.Spoiled)frame.Glow((int)sign.At.X,(int)sign.At.Y,(int)(24+full*18),(int)(17+full*12),Canvas.Ink("9ad8ff"),.3f+full*.5f);
            for(int i=0;i<64;i++){float a=i*MathF.Tau/64;if(sign.Spoiled?i%4==0:i<full*64)Box((int)(sign.At.X+MathF.Cos(a)*Khepra.SignSize),(int)(sign.At.Y+MathF.Sin(a)*Khepra.SignSize*.72f),2,1,sign.Spoiled?"8a6a4c":"a8dcff");else if(!sign.Spoiled && (i+(int)(clock*10))%4<2)frame.Tint((int)(sign.At.X+MathF.Cos(a)*Khepra.SignSize),(int)(sign.At.Y+MathF.Sin(a)*Khepra.SignSize*.72f),Canvas.Ink("a8dcff"),.6f);}
            Glyph(sign.At,sign.Shape,full,24,sign.Spoiled,(x,y,i,hex)=>{Box(x-1,y,3,3,"3a1a16");Box(x-1,y-1,3,2,hex!=""?hex:whole&&(int)(clock*16)%2==0?"ffffff":"a8dcff");if(hex=="")Box(x,y-1,1,1,"ffffff");});
        }
        var shake=old.State==Khepra.Do.Held?default:Shaken(old.Body)-old.Body.Enemy;
        bool hurt=old.Body.Flash>.09f && !gone;
        int bx=240+(int)shake.X;
        // Where each limb wants to be.
        var goal=new V[5];var hot=new int[5];var open=new int[5];
        for(int i=0;i<5;i++){
            var limb=old.Limbs[i];int d=limb.Rest.X<235?-1:limb.Rest.X>245?1:0;float s=stone?0:MathF.Sin(clock*1.5f+i*1.3f);
            goal[i]=limb.Rest+(i<2?new V(d*s*2,s*2+6):new V(s*7,-6+MathF.Cos(clock*1.1f+i)*4));
            open[i]=1+(int)(clock*1.4f+i*.5f)%2;
            if(stone){goal[i]=i<2?limb.Rest+new V(0,10):new V(limb.Rest.X+d*22,48);open[i]=0;continue;}
            if(gone){goal[i]=i<2?limb.Rest+new V(0,10):V.Lerp(goal[i],new V(limb.Rest.X+d*22,48),Math.Clamp(after/2,0,1));continue;}
            if(limb!=old.Busy)continue;
            float p=old.Part;
            switch(old.State){
                case Khepra.Do.Claw:
                    open[i]=p<.12f?1:p<.9f?3:0;
                    goal[i]=p<.84f?V.Lerp(limb.Rest,new V(limb.Rest.X+d*16,limb.Rest.Y-34),MathF.Min(1,p*2)):old.Goal+new V(0,14);break;
                case Khepra.Do.Sting:
                    hot[i]=p>.3f?2:1;goal[i]=p<.86f?new V(limb.Rest.X-d*14,limb.Rest.Y-16-MathF.Min(1,p*2)*14):old.Goal;break;
                case Khepra.Do.Write:
                    if(old.Signs.Count>0){
                        // The point follows its own line.
                        var sign=old.Signs[^1];var cuts=Cuts[sign.Shape%6];int count=cuts.Length/4;float at=Math.Min(count-.01f,sign.Ink*count);int k=(int)at;float t=at-k;
                        goal[i]=sign.At+new V(cuts[k*4]+(cuts[k*4+2]-cuts[k*4])*t,(cuts[k*4+1]+(cuts[k*4+3]-cuts[k*4+1])*t)*.72f)*24;hot[i]=1;
                    }
                    break;
                case Khepra.Do.Held:open[i]=0;goal[i]=old.Goal+new V(MathF.Sin(clock*34)*1.5f,i<2?14:0);break;
            }
        }
        if(reach==null)reach=(V[])goal.Clone();
        for(int i=0;i<5;i++)reach[i]=V.Lerp(reach[i],goal[i],1-MathF.Exp(-step*(old.Limbs[i]==old.Busy && old.State is Khepra.Do.Claw or Khepra.Do.Sting?26:11)));
        int eyes=gone?after<1.4f?1:0:old.Eyes;
        Sorted(98,()=>{
            for(int i=2;i<5;i++)if(old.Limbs[i].Alive && reach[i].Y<84)Tail(i);
            frame.Contact(240,104,128,18,.55f);
            var model=Sculpt($"khepra{beat}{eyes}{look}{old.Limbs[0].Alive}{old.Limbs[1].Alive}{stone}",330,200,160,1,c=>{c.Scale=.92f;Bestiary.Khepra(c,beat,eyes,look,old.Limbs[0].Alive,old.Limbs[1].Alive,stone);});
            Lay(model,160,bx,108,hurt && old.State!=Khepra.Do.Held);
            for(int i=2;i<5;i++)if(!old.Limbs[i].Alive){
                // A stump, and light where blood should be.
                int x=(int)(240+(old.Limbs[i].Rest.X-240)*.62f),y=i==3?4:16;Lay(Sculpt("stump",30,30,15,1,c=>{Bestiary.TailRing(c,5,false,stone);c.Ball(0,-3,7,5,"2a4a8a 5e96dc a8dcff e8fbff ffffff");}),15,x,y);
                if(!gone && old.Limbs[i].Gone<4)for(int k=0;k<4;k++){float t=(clock*1.2f+k*.25f)%1;Box((int)(x-6+k*4),(int)(y-4-t*20),1,2,"a8dcff");}
            }
            if(old.State==Khepra.Do.Bare && !gone)Stars(240,60,24);
        });
        for(int i=2;i<5;i++){int k=i;if(old.Limbs[i].Alive && reach[i].Y>=84)Sorted(Math.Max(99,reach[i].Y),()=>Tail(k));}
        for(int i=0;i<2;i++){int k=i;if(old.Limbs[i].Alive)Sorted(Math.Max(99+i,reach[i].Y),()=>Claw(k));}
        foreach(var limb in old.Limbs)if(!limb.Alive && limb.Gone<6.5f && !old.Past){
            // It lies where it broke, and slowly it turns to stone.
            var one=limb;float hop=limb.Gone<.5f?MathF.Sin(limb.Gone*2*MathF.PI)*22:0;
            // The grey starts at the break and creeps to the tip.
            bool Cold(int ring)=>one.Gone>1.1f+(5-ring)*.1f;
            float creep=Math.Clamp((limb.Gone-1.1f)/.6f,0,1);
            // Then the sand takes it back, one row after another, from below.
            int deep=limb.Gone<3?0:(int)((limb.Gone-3)*(limb.Tail?11:19));
            Sorted(one.Fell.Y,()=>{
                int x=(int)one.Fell.X,y=(int)(one.Fell.Y-hop),line=(int)one.Fell.Y+(one.Tail?7:9);
                if(deep==0)frame.Contact(x,(int)one.Fell.Y,24,8,.45f);else if(deep<(one.Tail?16:44))frame.Contact(x,line-1,one.Tail?28:22,4,.3f);
                if(one.Tail){for(int k=5;k>=0;k--)Sink(Sculpt($"ring{Math.Max(1,k)}{k%2==0}{Cold(k)}",36,36,18,1,c=>Bestiary.TailRing(c,Math.Max(1,k),k%2==0,Cold(k))),18,x-24-k*9,y-5-(int)(MathF.Sin(k*.7f)*3));Sink(Sculpt($"sting-lie{creep>=1}",90,90,45,1,c=>Bestiary.Stinger(c,.12f,0,creep>=1)),45,x-12,y-5);}
                else{
                    Sink(Sculpt($"pincer-lie{creep>=1}",80,80,66,1,c=>Bestiary.Pincer(c,2,creep>=1)),66,x,y+4);
                    if(creep is >0 and <1){
                        var grey=Sculpt("pincer-lieTrue",80,80,66,1,c=>Bestiary.Pincer(c,2,true)).Body;
                        for(int i=0;i<20;i++)frame.BlendRect(grey,new(i*4,0,4,Math.Clamp(10+(int)(creep*14)*4+(i*5&3)*2,0,80)),new(x-40+i*4,y-62));
                    }
                }
                void Sink((Image Body,int Crown) model,int foot,int px,int py)
                {
                    if(deep==0){Lay(model,foot,px,py);return;}
                    int w=model.Body.GetWidth(),left=px-w/2,top=py-foot+deep,rows=Math.Min(model.Body.GetHeight(),line-top);
                    if(rows<=0)return;
                    frame.BlendRect(model.Body,new(0,0,w,rows),new(left,top));
                    // An uneven lip of sand closes round whatever still stands out.
                    for(int i=0;i<w;i++){
                        if(model.Body.GetPixel(i,rows-1).A==0)continue;
                        int at=left+i,high=1+((at/3*7+at/5*3)&3)/2;
                        Box(at,line-high,1,1,"a47848");Box(at,line-high+1,1,high,"7e573f");
                        // Grains run off it as it goes down.
                        if((at*13&63)<5){float t=(clock*1.6f+(at*37%16)/16f)%1;Box(at,line-high-(int)(9*(1-t)),1,1+(at&1),(at&1)==0?"a47848":"c89a5c");}
                    }
                }
            });
        }
        if(gone && after>1.8f){
            // One crown comes loose at last.
            float t=old.Past?1:Math.Clamp((after-1.8f)/1.3f,0,1);float hop=MathF.Abs(MathF.Sin(t*MathF.PI*2.5f))*(1-t)*34;
            int x=(int)(224-t*42),y=(int)(74+t*66);
            Sorted(y+6,()=>{frame.Contact(x,y,9,3,.4f);Lay(Sculpt("crown"+(t<1?(int)(t*9)%4:0),40,40,28,1,c=>Bestiary.Crown(c,0,0,9,0,t<1?((int)(t*9)%4-1.5f)*.5f:.14f)),28,x,(int)(y-hop));});
        }
        if(stone && after<6)nearer.Add(()=>{for(int i=0;i<40;i++){float t=(clock*.7f+i*.137f)%1;Box((int)(120+i*61%240+MathF.Sin(i)*6),(int)(-10+i*7%60+t*80),1,2,i%3==0?"f0d8a0":"b89060");}});

        void Tail(int i)
        {
            var tip=reach[i];int d=i==2?-1:i==4?1:0;
            V a=new(bx+d*50,i==3?22:36),e=tip;
            // High over its own back, then down.
            float up=tip.Y<84?-8:-52;
            V b=new(a.X+d*62+(d==0?-46:0),-26+up*.4f),c0=new(tip.X+(d==0?-6:d*14),tip.Y<84?-34:Math.Min(tip.Y-60,up+12));
            int Rings;V last=a;float turn=0;
            V Curve(float t){float q=1-t;return q*q*q*a+3*q*q*t*b+3*q*t*t*c0+t*t*t*e;}
            // The rings sit at equal steps along the tail, also when it is stretched far.
            var way0=new float[65];for(int k=1;k<65;k++)way0[k]=way0[k-1]+V.Distance(Curve((k-1)/64f),Curve(k/64f));
            Rings=Math.Clamp((int)(way0[64]/7.5f),12,46);int seat=0;
            for(int k=0;k<Rings;k++){
                float t=k/(Rings-1f),walk=t*way0[64];while(seat<63 && way0[seat+1]<walk)seat++;
                var p=Curve((seat+Math.Clamp((walk-way0[seat])/Math.Max(.01f,way0[seat+1]-way0[seat]),0,1))/64f);
                if(k>0)turn=MathF.Atan2(p.Y-last.Y,p.X-last.X);
                last=p;if(k==Rings-1)break;
                int size=Math.Max(0,(int)(5.4f-t*4.4f));bool gold=k%2==0;
                Lay(Sculpt($"ring{size}{gold}{stone}",36,36,18,1,m=>Bestiary.TailRing(m,size,gold,stone)),18,(int)p.X,(int)p.Y);
            }
            // The sting ends at the goal, so the bulb hangs a little behind it.
            bool down=tip.Y>=84;if(down)turn=MathF.PI/2+(tip.X-c0.X)*-.012f;else turn=MathF.PI/2-d*-.5f*(stone?0:1);
            int way=((int)MathF.Round(turn/(MathF.Tau/16))%16+16)%16;float real=way*MathF.Tau/16;
            var bulb=e-new V(MathF.Cos(real),MathF.Sin(real))*(down?30:6);
            bool struck=hurt && old.State==Khepra.Do.Held && old.Limbs[i]==old.Busy;
            Lay(Sculpt($"sting{way}{hot[i]}{stone}",90,90,45,1,m=>Bestiary.Stinger(m,real,hot[i],stone)),45,(int)bulb.X,(int)bulb.Y,struck);
            if(!stone){var end=bulb+new V(MathF.Cos(real),MathF.Sin(real))*32;frame.Glow((int)end.X,(int)end.Y,18+hot[i]*12,16+hot[i]*10,Canvas.Ink("9ad8ff"),.4f+hot[i]*.3f);
                if(hot[i]>1)nearer.Add(()=>{for(int k=0;k<6;k++){float g=k*MathF.Tau/6+clock*5;Streak(end.X+MathF.Cos(g)*5,end.Y+MathF.Sin(g)*5,end.X+MathF.Cos(g)*13,end.Y+MathF.Sin(g)*13,1,"e8fbff");}});}
            if(down)Dig(e,old.Limbs[i]==old.Busy && old.State==Khepra.Do.Held);
        }
        void Claw(int i)
        {
            int d=i==0?-1:1;var to=reach[i];
            V a=new(bx+d*72,62),wrist=to-new V(0,40),elbow=new((a.X+wrist.X)/2+d*Math.Max(4,46-V.Distance(a,wrist)*.2f),Math.Min(a.Y,wrist.Y)-8);
            frame.Contact((int)to.X,(int)to.Y,22,7,.45f);
            int count=Math.Max(9,(int)(V.Distance(a,wrist)/5));
            for(int k=0;k<=count;k++){
                float t=k/(float)count;var p=(1-t)*(1-t)*a+2*t*(1-t)*elbow+t*t*wrist;
                Lay(Sculpt($"arm{k%3==0}{stone}",36,36,18,1,c=>{c.Ball(0,0,k%3==0?10.5f:9,k%3==0?10:8.6f,stone?Bestiary.DeadShell:Bestiary.Chitin);if(k%3==0)c.Ball(0,-3,6,4,stone?Bestiary.DeadGold:Bestiary.Scarab);}),18,(int)p.X,(int)p.Y);
            }
            bool struck=hurt && old.State==Khepra.Do.Held && old.Limbs[i]==old.Busy;
            Lay(Sculpt($"pincer{open[i]}{stone}",80,80,66,d,c=>Bestiary.Pincer(c,open[i],stone)),66,(int)to.X,(int)to.Y,struck);
            if(old.Limbs[i]==old.Busy && old.State==Khepra.Do.Held)Dig(to-new V(0,2),true);
        }
        void Dig(V at,bool stuck)
        {
            for(int k=0;k<9;k++){float a=k*MathF.Tau/9;Box((int)(at.X+MathF.Cos(a)*11)-2,(int)(at.Y+MathF.Sin(a)*5)-1,4,3,k%2==0?"8a6038":"d8ac6c");}
            if(stuck)nearer.Add(()=>{for(int k=0;k<8;k++){float t=(clock*2+k*.125f)%1,a=k*2.4f;Box((int)(at.X+MathF.Cos(a)*(8+t*16)),(int)(at.Y+MathF.Sin(a)*5-MathF.Sin(t*MathF.PI)*14),2,1,k%2==0?"f0d8a0":"b89060");}});
        }
    }
    void Scripture(Danger blow)
    {
        MarkGround(blow);
        float t=blow.Age;
        if(blow.Kind=="word"){
            float top=82,foot=Arena.Bottom;
            if(!blow.Landed){
                // Old signs shine through the sand, row after row.
                for(int k=0;k<14;k++){
                    float x=blow.At.X+((k*53+17)%100/50f-1)*(blow.Size-14),y=top+18+(k*37%100)/100f*(foot-top-34);
                    if(x<Arena.Left+8 || x>Arena.Right-8 || k/14f>blow.Progress*1.2f)continue;
                    Glyph(new(x,y),k,1,10,false,(px,py,i,_)=>frame.Tint(px,py,Canvas.Ink("e8fbff"),.35f+blow.Progress*.6f));
                }
            }else if(t<.5f)nearer.Add(()=>{
                float fade=1-t*2;
                for(int x=(int)Math.Max(Arena.Left,blow.At.X-blow.Size);x<Math.Min(Arena.Right,blow.At.X+blow.Size);x++){
                    float n=MathF.Sin(x*.37f)+MathF.Sin(x*.11f+3);if(n<-.7f+t*3)continue;
                    for(int y=(int)top;y<foot;y+=1)if((x+y&1)==0||n>1.1f)frame.Tint(x,y,Canvas.Ink(n>1.1f?"ffffff":"a8dcff"),fade*.75f);
                }
                for(int k=0;k<60;k++){float x=blow.At.X+((k*61+13)%200/100f-1)*blow.Size,y=top+(k*47%190);if(x<Arena.Left||x>Arena.Right)continue;Box((int)x,(int)(y-MathF.Sin(Math.Min(1,t*2)*MathF.PI)*(18+k%5*8)),k%3+1,2,k%2==0?"f0d8a0":"b89060");}
            });
            return;
        }
        if(!blow.Landed || t>.4f)return;
        var at=blow.Shape==Danger.Form.Lane?blow.To:blow.At;
        if(blow.Kind=="sting"){
            var way=V.Normalize(blow.To-blow.At);float length=(blow.To-blow.At).Length();
            nearer.Add(()=>{for(int k=0;k<9;k++){float d0=length*(.2f+k*.09f);var p=blow.At+way*d0;Streak(p.X,p.Y-20*(1-k/9f),p.X+way.X*12,p.Y+way.Y*12-20*(1-(k+1)/9f),1,k%2==0?"ffffff":"a8dcff");}});
        }
        nearer.Add(()=>{for(int k=0;k<30;k++){float a=k*2.399f,r=6+t*(90+k%6*22);Box((int)(at.X+MathF.Cos(a)*r),(int)(at.Y+MathF.Sin(a)*r*.6f-MathF.Sin(Math.Min(1,t*2.5f)*MathF.PI)*(10+k%5*6)),k%3+1,2,k%3==0?"fff0c0":k%3==1?"d8ac6c":"8a6038");}});
    }

    /// <summary>The blue lamps burn, and a little gold slides from one of the heaps.</summary>
    void SepulchreLife()
    {
        for(int side=0;side<2;side++){
            int x=side==0?64:416,step=((int)(clock*6)+side)%3,lean=step-1,high=new[]{13,17,15}[step];
            frame.Glow(x,40,26,24,Canvas.Ink("7ab8ff"),.16f+.07f*MathF.Sin(clock*2.6f+side*2));
            for(int j=0;j<high;j++){
                int w=j<3?3:j<high/2?4:j<high-4?2:1,bend=j>high/2?lean:0;
                Box(x-w+bend,50-j,2*w+1,1,"8cc8f6");
                if(j>0 && j<high-3)Box(x-w/2+bend,50-j,w/2*2+1,1,j<high/2?"ffffff":"d8f4ff");
            }
        }
        // Every second and a half three coins lose their hold.
        float t=clock%1.5f/.9f;
        if(t<1)for(int i=0;i<3;i++){
            float at=t*1.25f-i*.12f;
            if(at is <0 or >1)continue;
            int gx=(int)(466-25*at),gy=(int)(110+14*at*at+i);
            Box(gx,gy+1,2,1,"7e4522");Box(gx,gy,2,1,"fffbd0");
        }
    }
    // A den under a dead city. The wall tells the story of the kings. In each picture the last figure has been scratched out.
    static void KingsDen(Brush b)
    {
        const int L=Arena.Left,R=Arena.Right,Foot=80;
        var random=new Random(5);
        string[] stone={"150f1e","271b2c","40303a","5f4644","86644e","b48c60"};
        for(int y=-45;y<Foot;y++)for(int x=L;x<R;x++){
            int row=(y+60)/21,off=row%2*23,col=(x+60+off)/46,u=(x+60+off)%46,v=(y+60)%21;
            float heat=0;foreach(int f in new[]{64,416}){float dx=(x-f)/80f,dy=(y-40)/70f;heat+=Math.Max(0,1-dx*dx-dy*dy)*1.4f;}
            float light=1.1f+(row*5+col*3)%4*.16f+heat+MathF.Sin(x*.3f+y*.2f+col)*.14f+(((x&1)*2+(y&1)*3)&3)*.25f-.3f;
            if(u==0||v==0)light-=1.1f;else if(u==1||v==1)light+=.6f;
            b.Box(x,y,1,1,stone[Math.Clamp((int)light,0,5)]);
        }
        // The roof has fallen in, and the night looks through. The stars there make its own shape.
        bool Hole(int x,int y)=>(x-240)*(x-240)/(132f*132f)+(y+34)*(y+34)/(66f*66f)+MathF.Sin(x*.13f)*.05f+MathF.Sin(x*.31f+y*.2f)*.04f<1;
        b.Sky(Hole,96,-45,384,40,12,"070716","2c2560");
        for(int y=-45;y<42;y++)for(int x=94;x<388;x++){
            if(Hole(x,y))continue;
            if(Hole(x,y-1)||Hole(x+1,y)||Hole(x-1,y))b.Box(x,y,1,1,"e0b478");else if(Hole(x,y-3)||Hole(x+3,y)||Hole(x-3,y))b.Box(x,y,1,1,(x+y&1)==0?"b48c60":"86644e");
        }
        var stars=new V[]{new(170,-30),new(182,-18),new(200,-10),new(222,-6),new(246,-8),new(268,-16),new(284,-28),new(300,-20),new(310,-8),new(304,6)};
        for(int i=0;i<stars.Length;i++){
            if(i>0){var a=stars[i-1];var c0=stars[i];for(float t=0;t<1;t+=.09f){int x=(int)(a.X+(c0.X-a.X)*t),y=(int)(a.Y+(c0.Y-a.Y)*t);b.Box(x,y,1,1,"5a5c9e");}}
            int sx=(int)stars[i].X,sy=(int)stars[i].Y;b.Box(sx-1,sy,3,1,"e8fbff");b.Box(sx,sy-1,1,3,"e8fbff");b.Box(sx,sy,1,1,"ffffff");
        }
        // Kings in a row, all bowing the same way.
        void King(int x,int y,int kind)
        {
            string cut="150f1e",lit="d8ac6c";bool lost=kind==3;
            void Line(int x0,int y0,int x1,int y1){b.Line(x+x0,y+y0+1,x+x1,y+y1+1,1,lit);b.Line(x+x0,y+y0,x+x1,y+y1,1,cut);}
            if(lost){for(int i=0;i<13;i++)Line(-8+i*5%15,-30+i*7%28,-2+i*3%13,-26+i*11%27);return;}
            Line(-5,0,-3,-14);Line(5,0,3,-14);Line(-3,-14,-5,-24);Line(3,-14,5,-24);Line(-5,-24,5,-24);Line(5,-23,12,-17);Line(-5,-23,-9,-14);
            b.Oval(x,y-29,3,4,cut);b.Box(x-1,y-30,1,1,lit);Line(-4,-34,-4,-37);Line(0,-34,0,-39);Line(4,-34,4,-37);Line(-4,-33,4,-33);
        }
        foreach(int side in new[]{-1,1})for(int i=0;i<3;i++)King(240+side*(150+i*27),58,i==2?3:i);
        // Pillars with old paint.
        foreach(int p in new[]{8,112,368,472})for(int y=-45;y<Foot+6;y++)for(int i=-15;i<=15;i++){
            bool cap=y<-22||y>Foot-10;if(!cap && Math.Abs(i)>11)continue;
            float light=2.9f-(i+4)*(i+4)*.018f-(i>6?1:0)+(((i&1)*2+(y&1)*3)&3)*.22f;
            if(!cap && (i+30)%6==0)light-=1;if(y is -22 or -23||y==Foot-10)light=.4f;
            string ink=stone[Math.Clamp((int)light+1,0,5)];
            if(!cap && (y+60)%44<7)ink=(y+60)%44 is 0 or 6?"150f1e":i<4?"3f6fb4":"274a80";
            if(!cap && (y+60)%44 is >=9 and <12)ink=i<4?"c68733":"7e4522";
            b.Box(p+i,y,1,1,ink);
        }
        // Sand. The wind comes in through the hole and draws in it.
        string[] sand={"3a2630","5a3c38","7e573f","a47848","c89a5c","e8c484"};
        for(int y=Foot;y<=Arena.Bottom+2;y++)for(int x=L;x<R;x++){
            float dune=MathF.Sin(x*.021f+MathF.Sin(y*.03f)*2.1f)+MathF.Sin(y*.045f+x*.012f)*.6f;
            float ripple=MathF.Sin(y*.62f+x*.07f+MathF.Sin(x*.04f+y*.05f)*3.2f);
            float d=(x-240)*(x-240)/46000f+(y-165)*(y-165)/15000f;
            float light=1.9f+dune*.32f+(ripple>.75f?.55f:ripple<-.8f?-.5f:0)+Math.Max(0,1.05f-d)*1.05f-(y<Foot+12?(Foot+12-y)*.09f:0)+(((x&1)*2+(y&1)*3)&3)*.25f-.37f;
            b.Box(x,y,1,1,sand[Math.Clamp((int)light,0,5)]);
        }
        // The foot of the wall is plain stone, and the floor is dark beside it.
        for(int y=Foot;y<=Arena.Bottom+4;y++)for(int d=-1;d<=1;d+=2)for(int k=0;k<(d<0?6:7);k++){
            int x=d<0?L-1-k:R+k;bool joint=(y+4)%23==0;
            b.Box(x,y,1,1,k<2?"1c1424":joint?"231a2c":k>=5?d<0?"554360":"2b2034":(y+4)%23==1?"4c3c56":d<0?"3a2e44":"443650");
        }
        // Two long drifts on each side, blown up against the stone. The floor runs on into them, and both ends run out to nothing.
        static int[] Drift(int len,float wide)
        {
            var up=new int[len];
            // The wind comes from above, so the crest lies a little before the middle.
            for(int j=0;j<len;j++){float t=(j+.5f)/len,u=t<.42f?t/.84f:.5f+(t-.42f)/1.16f,swell=MathF.Sin(u*MathF.PI);up[j]=(int)MathF.Round(wide*swell*swell);}
            return up;
        }
        var banked=new int[2,Arena.Bottom+8];
        foreach(var (d,y0,len,wide) in new[]{(-1,Foot+18,58,6f),(-1,172,60,5f),(1,Foot+42,60,6f),(1,206,54,5f)}){
            var up=Drift(len,wide);
            for(int j=0;j<len;j++){
                int y=y0+j,h=up[j];banked[d<0?0:1,y]=h;
                for(int k=0;k<h;k++){
                    int x=d<0?L-1-k:R+k;var under=b.Sheet.GetPixel(d<0?L+k:R-1-k,y);
                    b.Sheet.SetPixel(x,y,under);
                    // Only the crest catches the light, and only where it still climbs.
                    if(k==h-1)b.Box(x,y,1,1,j<len*.24f?sand[2]:j<len*.36f?sand[4]:j<len*.56f?sand[3]:j<len*.74f?sand[2]:sand[1]);
                }
                if(h>0)b.Box(d<0?L-1-h:R+h,y,1,1,"1c1424");
            }
        }
        for(int y=Foot;y<=Arena.Bottom+1;y++)for(int k=0;k<2;k++){
            if(banked[0,y]<2)b.Sheet.Tint(L+k,y,Canvas.Ink("150f1e"),k==0?.6f:.3f);
            if(banked[1,y]<2)b.Sheet.Tint(R-1-k,y,Canvas.Ink("150f1e"),k==0?.45f:.2f);
        }
        // The gilded edge of the back wall ends on a small stone.
        foreach(int x in new[]{L-6,R+1}){b.Box(x-1,Foot-5,8,6,"1c1424");b.Box(x,Foot-4,6,4,x<0?"4c3c56":"554360");b.Box(x,Foot-4,6,1,"86644e");b.Box(x,Foot-1,6,1,"2b2034");}
        // Moonlight falls in a soft square.
        for(int y=Foot;y<=Arena.Bottom;y++)for(int x=130;x<350;x++)if(MathF.Abs(x-240-(y-170)*.12f)<86 && ((x&1)*2+(y&1)*3&3)<2)b.Sheet.Tint(x,y,Canvas.Ink("b8c8ff"),.1f);
        foreach(int f in new[]{64,416}){
            b.Set(f,Foot+4,54,64,c=>{
                c.Plate(Bestiary.DeadGold,1,-9,0,9,0,5,-10,-5,-10);c.Tube(Bestiary.Scarab,0,-10,4,0,-26,3);c.Ball(0,-19,6,3,Bestiary.Scarab);
                c.Ball(0,-29,15,7,Bestiary.Scarab,0,(u,v)=>v>0&&MathF.Abs(MathF.IEEERemainder(u*6,1))<.12f?-1:0);c.Ball(0,-33,11,3,"110a1c 1a2a5a 2a4a8a 5e96dc a8dcff");
                foreach(var (x,h,w) in new[]{(-6,12,5),(5,14,5),(0,21,7)}){c.Plate("2a4a8a 5e96dc a8dcff e8fbff ffffff",2,x-w,-33,x+w,-33,x+w*.5f,-33-h*.6f,x+1,-33-h,x-w*.6f,-33-h*.5f);}
            },14);
            b.Sheet.Glow(f,34,74,62,Canvas.Ink("7ab8ff"),.62f);b.Sheet.Glow(f,96,60,26,Canvas.Ink("7ab8ff"),.4f);
        }
        // What is left of the kings: gold nobody comes for, ribs, a stone coffin that was opened from inside.
        void Heap(int x,int y,int w)
        {
            for(int j=w/2;j>=-w/2;j--)for(int i=-w;i<=w;i++){float top=(1-i*i/(float)(w*w))*w*.55f;if(j>=0?i*i/(float)(w*w)+j*j/(w*w*.09f)>1:-j>top)continue;int h=(x+i)*7+(y+j)*13;b.Box(x+i,y+j,1,1,h%11==0?"fffbd0":h%5==0?"7e4522":(i+j&3)==0?"ffd868":j<-top*.4f?"f2c65e":"c68733");}
            for(int i=0;i<w/3;i++){int cx=x+random.Next(-w,w),cy=y+random.Next(-2,6);b.Box(cx,cy+1,3,1,"3a2630");b.Box(cx,cy,3,1,"ffd868");}
        }
        Heap(14,116,24);Heap(472,120,22);Heap(470,266,26);Heap(-2,262,18);
        b.Set(18,108,40,40,c=>Bestiary.Crown(c,0,-8,8,1,-.3f));b.Set(462,254,40,40,c=>Bestiary.Crown(c,0,-6,9,0,.25f));b.Set(484,112,40,40,c=>Bestiary.Crown(c,0,-8,7,2,.2f));
        b.Set(30,206,90,60,c=>{c.Plate(Bestiary.DeadGold,1,-34,0,30,0,34,-16,-30,-16);c.Plate(Bestiary.DeadGold,3,-30,-16,34,-16,30,-22,-26,-22);c.Plate("110a1c 110a1c 1c1430 2a183a 3a2450",1,-24,-17,28,-17,26,-21,-22,-21);c.Plate(Bestiary.DeadGold,2,8,-20,40,-8,42,-2,10,-13);for(int i=0;i<5;i++)c.Line(-26+i*11,-12,-22+i*11,-4,"453a40");},32);
        b.Set(450,190,80,44,c=>{const string bone="3a2e34 7a6a60 b8a68c e4d8bc fffbe8";for(int i=0;i<5;i++)c.Tube(bone,-22+i*10,0,2,-20+i*10,-13-i%2*3,2.4f,-12+i*10,-17-i%2*3,1.4f);c.Tube(bone,-26,-1,2.4f,24,-2,2.4f);c.Ball(29,-6,7,6.4f,bone);c.Dot(27,-7,2,2,"110a1c");c.Dot(31,-7,2,2,"110a1c");},26);
        for(int i=0;i<70;i++){int x=random.Next(L+6,R-8),y=random.Next(Foot+10,Arena.Bottom-3);b.Box(x,y+1,2,1,"5a3c38");b.Box(x,y,random.Next(1,3),1,i%5==0?"ffd868":"e8c484");}
        // Words that it wrote before you came. The wind has almost closed them.
        for(int k=0;k<9;k++){int x=random.Next(70,410),y=random.Next(120,260);var cuts=Cuts[k%6];for(int i=0;i<cuts.Length;i+=4)for(float t=0;t<1;t+=.07f)b.Sheet.Tint((int)(x+(cuts[i]+(cuts[i+2]-cuts[i])*t)*13),(int)(y+(cuts[i+1]+(cuts[i+3]-cuts[i+1])*t)*9),Canvas.Ink("5a3c38"),.45f);}
    }
}
