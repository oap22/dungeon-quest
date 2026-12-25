using Godot;
using System;
using V=System.Numerics.Vector2;

static partial class Bestiary
{
    internal const string RimePlate="1a2844 40607f 7fa6c0 c2deea ffffff",RimeMail="10182a 24344e 435a78 6c86a2 a4bcd0",ColdCape="0e1226 1d2746 33447a 566ca4 8ca4d0",
        RedPlume="2a0e1c 5e1a2c 9a2c38 d0504c f49478",WingSilver="2a2c3c 5c6478 98a4b4 d4dee6 ffffff",OldTabard="30222e 62483e 9a7a56 cca97a f2deae",IceBlock="24507a 4a88b0 7fc0da b8e6f2 ffffff";
    /// <summary>Winter's Edge, along an angle. (0,0) is the hand.</summary>
    internal static void FrostBlade(Clay c,float angle,bool lit=false)
    {
        float u=MathF.Cos(angle),v=MathF.Sin(angle);
        V P(float along,float over)=>new(u*along-v*over,v*along+u*over);
        float[] Shape(params float[] p){var o=new float[p.Length];for(int i=0;i<p.Length;i+=2){var q=P(p[i],p[i+1]);o[i]=q.X;o[i+1]=q.Y;}return o;}
        c.Tube("1a1420 4a2c30 7e4a40 b07a58 e0b888",(t,_)=>(int)(t*9)%2==0?-1:0,P(-15,0).X,P(-15,0).Y,2.1f,P(6,0).X,P(6,0).Y,2.1f);
        c.Ball(P(-17,0).X,P(-17,0).Y,3.6f,3.6f,WingSilver);
        // Near the hilt the blade is wide. The ice has grown over one edge.
        c.Plate(RimePlate,3,Shape(8,-4.6f,50,-3.6f,68,0,50,3.6f,8,4.6f));
        c.Plate("24507a 4a88b0 7fc0da b8e6f2 ffffff",2,Shape(12,1.2f,50,.9f,62,0,50,-.9f,12,-1.2f));
        foreach(var (a,h) in new[]{(16f,4.4f),(24f,3f),(31f,5f),(40f,3.4f),(48f,2.6f)})c.Plate(IceBlock,3,Shape(a-3,4,a+1,4+h,a+4,3.8f));
        var tip=P(67,0);var root=P(12,-3.4f);var end=P(50,-2.8f);
        c.Line(root.X,root.Y,end.X,end.Y,"ffffff");c.Line(end.X,end.Y,tip.X,tip.Y,"ffffff");
        if(lit)for(int k=0;k<6;k++){var q=P(18+k*9,0);c.Dot(q.X-1,q.Y,3,1,"e8ffff");c.Dot(q.X,q.Y-1,1,3,"e8ffff");}
        // The guard is a pair of wings.
        for(int s=-1;s<=1;s+=2)for(int k=2;k>=0;k--){var a=P(7,s*2);var b=P(6+k*3.2f,s*(13-k*2.4f));c.Tube(WingSilver,a.X,a.Y,2.4f,b.X,b.Y,1.1f);}
        c.Ball(P(7,0).X,P(7,0).Y,3.8f,3.8f,WingSilver);c.Dot(P(7,0).X-1,P(7,0).Y-1,3,3,"5cc8f0");c.Dot(P(7,0).X-1,P(7,0).Y-1,1,1,"ffffff");
    }
    /// <summary>The commander on his feet.</summary>
    /// <param name="hand">The hand near the guard. The other one follows it on the grip.</param>
    /// <param name="gaze">0 looks at nothing, 1 sees the traveller, -1 is dark.</param>
    internal static void Commander(Clay c,int beat,float stride,float lean,float crouch,V hand,float angle,bool behind,int gaze,bool lit=false)
    {
        float s=MathF.Sin(beat*MathF.PI/4),walk=MathF.Sin(stride),low=crouch*9+s*.6f;
        V hip=new(lean*3,-37+low),neck=new(lean*10,-68+low),hat=neck+new V(lean*3+1,-13);
        V grip=new(MathF.Cos(angle),MathF.Sin(angle));V second=hand-grip*9;
        void Blade(){c.Shift(hand.X,hand.Y);FrostBlade(c,angle,lit);c.Shift(-hand.X,-hand.Y);}
        void Arm(V from,V to,bool front)
        {
            var gap=to-from;float reach=gap.Length();
            var mid=(from+to)*.5f+new V(front?4:-5,7)*Math.Clamp(1.4f-reach*.03f,.2f,1.2f);
            c.Tube(RimeMail,(t,k)=>((int)(t*12)+(k>0?1:0))%2==0?-1:0,from.X,from.Y,6,mid.X,mid.Y,5.2f,to.X,to.Y,4.4f);
            c.Tube(RimePlate,(mid.X+to.X)/2,(mid.Y+to.Y)/2,5.6f,to.X-gap.X/reach*2,to.Y-gap.Y/reach*2,4.8f);
            c.Ball(mid.X,mid.Y,5.4f,5.2f,RimePlate);c.Spike(RimePlate,mid.X,mid.Y,front?-.3f:MathF.PI+.3f,9,4);
        }
        void Fist(V p){c.Ball(p.X,p.Y,4.8f,4.6f,RimePlate);for(int k=-1;k<=1;k++)c.Dot(p.X+k*2-1,p.Y,1,3,"40607f");}
        // The cape: heavy cloth that froze while the wind was in it.
        for(int i=-4;i<=4;i++){
            float w=MathF.Sin(beat*MathF.PI/4+i*.8f)*1.6f,end=-5-(i*i*5%7)*1.5f+(i<-2?-6:0);
            c.Tube(ColdCape,(t,k)=>k>.3f?-1:0,neck.X-3+i*2.4f,neck.Y+7,4.2f,hip.X-7+i*4.6f,-38+low*.4f,5,hip.X-11+i*6.2f+w,end,3.4f);
            if(i%2==0)c.Plate(IceBlock,3,hip.X-14+i*6.2f+w,end+1,hip.X-8+i*6.2f+w,end+1,hip.X-11+i*6.2f+w,end+8);
        }
        // What the old fight left in his back.
        foreach(var (x,y,a,l) in new[]{(-9f,6f,-2.5f,24f),(-13f,15f,-2.85f,20f)}){
            float ex=neck.X+x+MathF.Cos(a)*l,ey=neck.Y+y+MathF.Sin(a)*l;
            c.Tube("241a22 4f3830 80573c b58a58 e6c88c",neck.X+x,neck.Y+y,1.2f,ex,ey,1.2f);
            for(int k=0;k<4;k++){float t=1-k*.09f;c.Tube(k%2==0?RedPlume:RimePlate,neck.X+x+(ex-neck.X-x)*t,neck.Y+y+(ey-neck.Y-y)*t,.9f,neck.X+x+(ex-neck.X-x)*(t+.12f)+2,neck.Y+y+(ey-neck.Y-y)*(t+.12f)-4,.7f);}
        }
        if(behind)Blade();
        Arm(neck+new V(-13,7),second,false);
        // Legs in plate.
        for(int d=-1;d<=1;d+=2){
            float f=d*walk,foot=d*8+f*6+lean*2,up=Math.Max(0,-f*MathF.Cos(stride))*4;
            c.Tube(RimeMail,hip.X+d*5,hip.Y+2,7,hip.X+d*7.4f+f*3,-20+low*.5f,6,foot,-8-up,4.8f);
            c.Tube(RimePlate,hip.X+d*7.4f+f*3,-17+low*.4f,6,foot,-6-up,5.2f);
            c.Ball(hip.X+d*7.4f+f*3+1,-20+low*.5f,5.4f,5.2f,RimePlate);
            c.Ball(foot+2,-3-up,8.4f,4.4f,RimePlate,0,(u,v)=>MathF.Abs(u*2.4f%1)<.16f?-1:0);
            if(d<0)c.Plate(IceBlock,2,foot-9,1-up,foot-6,-9-up,foot-2,-3-up,foot+3,-7-up,foot+7,1-up);
        }
        // The old tabard, and plates over the hips.
        c.Plate(OldTabard,2,(x,y)=>((int)(x*1.3f+y*.4f)%5==0?-1:0),hip.X-6,hip.Y-2,hip.X+6,hip.Y-2,hip.X+7+walk,-15+low*.3f,hip.X+3+walk,-19+low*.3f,hip.X+1+walk,-12+low*.3f,hip.X-4+walk,-16+low*.3f,hip.X-7+walk,-13+low*.3f);
        for(int d=-1;d<=1;d+=2)for(int k=2;k>=0;k--)c.Plate(RimePlate,2,hip.X+d*(4+k),hip.Y-3+k*5,hip.X+d*(14+k),hip.Y-1+k*5,hip.X+d*(15+k*1.3f),hip.Y+5+k*5,hip.X+d*(6+k),hip.Y+5+k*5);
        // The breastplate, with her sign on it.
        c.Tube(RimeMail,hip.X,hip.Y-2,11,(hip.X+neck.X)/2,(hip.Y+neck.Y)/2,12);
        c.Ball(neck.X-1,neck.Y+13,16,15.5f,RimePlate,lean*.2f,(u,v)=>MathF.Abs(u-.12f)<.045f?-1:v>.72f?-1:0);
        c.Tube(WingSilver,hip.X-11,hip.Y-3,2.4f,hip.X,hip.Y-.6f,2.6f,hip.X+11,hip.Y-3,2.4f);c.Ball(hip.X,hip.Y-1,3.4f,3.2f,WingSilver);
        for(int d=-1;d<=1;d+=2)for(int k=0;k<4;k++)c.Line(neck.X+1+d*2,neck.Y+16-k,neck.X+1+d*(10-k*1.4f),neck.Y+7+k*2.8f,k%2==0?"ffffff":"5c6478");
        c.Dot(neck.X,neck.Y+13,3,5,"d4dee6");c.Dot(neck.X,neck.Y+13,1,4,"ffffff");
        // An old break in the steel. There is ice inside, and no blood.
        c.Plate("0c1c34 1a4468 3a88b4 8cd8ee ffffff",2,neck.X-11,neck.Y+15,neck.X-6,neck.Y+13,neck.X-4,neck.Y+18,neck.X-8,neck.Y+22,neck.X-10,neck.Y+19);
        c.Dot(neck.X-8,neck.Y+16,2,2,"dffaff");
        // Shoulders. Ice grows from them like feathers.
        Arm(neck+new V(13,7),hand,true);
        for(int d=-1;d<=1;d+=2){
            for(int k=0;k<4;k++)c.Spike(IceBlock,neck.X+d*(11+k*2),neck.Y+2+k*1.5f,-MathF.PI/2+d*(.35f+k*.28f),19-k*3,5.4f,3);
            for(int k=2;k>=0;k--)c.Ball(neck.X+d*(14+k*1.6f),neck.Y+5+k*3.4f,9.4f-k*.6f,6.6f,RimePlate,d*.22f);
            c.Dot(neck.X+d*13-1,neck.Y+3,3,1,"ffffff");
        }
        if(!behind)Blade();
        Fist(second);Fist(hand);
        // Collar of silver wings, helmet, plume.
        for(int d=-1;d<=1;d+=2)for(int k=2;k>=0;k--)c.Tube(WingSilver,neck.X+d*4,neck.Y+2-k,2.8f,neck.X+d*(13-k*2),neck.Y-5-k*3,1.2f);
        for(int k=0;k<6;k++){float t=k/5f,w=MathF.Sin(beat*MathF.PI/4+k*.6f)*1.3f;c.Ball(hat.X-3-t*15,hat.Y-15-MathF.Sin(t*2.6f)*7+t*9+w*t,5.4f-t*2.4f,4.6f-t*1.6f,RedPlume);}
        c.Ball(hat.X,hat.Y,10.4f,12.4f,RimePlate,0,(u,v)=>v<-.72f?1:0);
        c.Plate(RimePlate,2,hat.X-9,hat.Y+3,hat.X+9.6f,hat.Y+3,hat.X+8,hat.Y+12,hat.X+3,hat.Y+16,hat.X-6,hat.Y+13);
        c.Tube(WingSilver,hat.X+1,hat.Y-13,1.8f,hat.X+3,hat.Y-4,1.8f);
        c.Plate("04060c 080c16 0c1422 141e30 1c2a40",2,hat.X-8,hat.Y-3,hat.X+10,hat.Y-3,hat.X+10,hat.Y+1.6f,hat.X-8,hat.Y+1.6f);
        c.Plate("04060c 080c16 0c1422 141e30 1c2a40",2,hat.X+1,hat.Y+1,hat.X+4,hat.Y+1,hat.X+3.4f,hat.Y+11,hat.X+1.4f,hat.Y+11);
        if(gaze>=0)foreach(float e in new[]{-3.6f,5.4f}){
            // While he fights the past, his eyes are on something behind you.
            string hot=gaze>0?"6ae8ff":"4a7a94";c.Dot(hat.X+e-1,hat.Y-2,3,2,hot);if(gaze>0){c.Dot(hat.X+e,hat.Y-2,1,2,"ffffff");c.Dot(hat.X+e-2,hat.Y-1,1,1,"2a90b8");c.Dot(hat.X+e+2,hat.Y-1,1,1,"2a90b8");}
        }
        for(int k=0;k<4;k++)c.Dot(hat.X-6+k*1.6f,hat.Y+5+k%2*3,1,1,"16243c");
        // Rime hangs from the visor like a beard.
        foreach(var (x,h) in new[]{(-6f,6f),(-3f,9f),(0f,7f),(4f,10f),(7f,5f)})c.Plate(IceBlock,3,hat.X+x-1.6f,hat.Y+11,hat.X+x+1.6f,hat.Y+11,hat.X+x+.3f,hat.Y+12+h);
    }
    /// <summary>One clear block of ice. A level of 0 has nobody in it.</summary>
    internal static void Berg(Clay c,float w,float h,float lean)
    {
        c.Plate(IceBlock,2,(x,y)=>(int)(x*.9f+y*.35f+200)%17<3?1:0,-w,0,-w*.8f,-h*.62f,-w*.3f+lean,-h*.94f,w*.1f+lean,-h,w*.75f,-h*.7f,w,0,w*.4f,4,-w*.5f,4);
        c.Plate(IceBlock,3,-w*.8f,-h*.62f,-w*.3f+lean,-h*.94f,-w*.2f,-h*.3f,-w*.55f,-4);
        c.Plate(IceBlock,1,w*.75f,-h*.7f,w,0,w*.4f,3,w*.3f,-h*.4f);
        c.Line(-w*.3f+lean,-h*.94f,-w*.2f,-h*.3f,"ffffff");c.Line(w*.1f+lean,-h,w*.3f,-h*.4f,"ffffff");
    }
}

public partial class Room
{
    /// <summary>The broken end of the causeway. The wall is down, and beyond it is the lake.</summary>
    static void LastPost(Brush b)
    {
        const int L=Arena.Left,T=Arena.Top,R=Arena.Right;
        var random=new Random(312);
        bool Gap(int x,int y){float jag=MathF.Sin(y*.27f+2)*5+MathF.Sin(y*.7f)*3+(y+45)/8*5%8;return x>36+jag && x<446-jag && y<T;}
        string[] sky={"0c1230","141e44","1e2f5c","2e4a78","466c94","6c98b4","a0c8d4"};
        for(int y=View.Top;y<T;y++)for(int x=28;x<456;x++){
            if(!Gap(x,y))continue;
            float h=(y+45)/56f,veil=MathF.Sin(x*.017f+MathF.Sin(y*.09f)*1.2f+1),light=h*h*4.4f+.3f+(((x&1)*2+(y&1)*3)&3)*.25f-.37f;
            b.Box(x,y,1,1,sky[Math.Clamp((int)light,0,6)]);
            // The lights that people call dragons.
            float ray=(1-MathF.Abs(h-.28f-veil*.12f)*5.5f)*(.55f+.45f*MathF.Sin(x*.5f+veil*4));
            if(ray+(((x&1)*2+(y&1)*3)&3)*.2f>.75f)b.Box(x,y,1,1,ray>.8f?"8cf0d0":ray>.5f?"4cb8b0":"3a7ea0");
        }
        for(int i=0;i<90;i++){int x=random.Next(40,440),y=random.Next(View.Top,-14);if(Gap(x,y))b.Box(x,y,1,1,i%5==0?"ffffff":"8ca4d0");}
        for(int layer=0;layer<3;layer++)for(int x=30;x<452;x++){
            float top=-10+layer*7-MathF.Abs(MathF.Sin(x*(.021f+layer*.009f)+layer*2.1f))*(19-layer*5)-MathF.Abs(MathF.Sin(x*.083f+layer))*(5-layer);
            for(int y=(int)top;y<T-2;y++)if(Gap(x,y)){float v=y-top;b.Box(x,y,1,1,v<2+layer?layer==0?"8cb0cc":layer==1?"a8cadc":"d0e8f0":v<7 && ((x+(int)v*2)%5<2)?layer==2?"8cb4cc":"5c84a8":layer==0?"2c4470":layer==1?"3c5c88":"54789c");}
        }
        for(int y=T-4;y<T;y++)for(int x=30;x<452;x++)if(Gap(x,y))b.Box(x,y,1,1,y==T-4?"e8f8fc":y==T-3?"b4d8e4":"86b0c8");
        for(int y=View.Top;y<T;y++)for(int side=0;side<2;side++)for(int k=0;k<9;k++){
            int x=0;for(int u=26;u<70;u++){x=side==0?u:481-u;if(Gap(x,y))break;}
            int w=side==0?x-1-k:x+1+k;
            string ink=k==0?side==0?"0c1230":"d0e8f0":k<3?side==0?"4e6884":"8ab0c8":k<5?"33455f":"";
            if(ink!="" && !(((y+45)%15==0)&&k>0))b.Box(w,y,1,1,ink);
        }
        // Snow with the wind's marks in it. The paving shows where he has walked for a hundred years.
        string[] snow={"3c5480","5474a0","7494ba","94b4d0","b4d0e2","d2e8f0","f0fafc"};string[] pave={"16203a","243452","344a6a","466284","5c7c9c"};
        for(int y=T;y<Arena.Bottom;y++)for(int x=L;x<R;x++){
            float n=MathF.Sin(x*.029f+MathF.Sin(y*.043f)*2.2f)+MathF.Sin(y*.051f+MathF.Sin(x*.021f+1)*1.9f)*.8f,sweep=MathF.Sin((x*.5f+y*1.4f)*.11f+MathF.Sin(x*.03f)*1.6f);
            int dither=((x&1)*2+(y&1)*3)&3;
            float ring=MathF.Sqrt((x-240)*(x-240)/9200f+(y-142)*(y-142)/3300f),bare=1-MathF.Abs(ring-.98f)*3.4f+n*.4f+MathF.Sin(x*.17f+y*.21f)*.1f-.6f;
            if(bare>.52f){
                int row=(y-T)/15,v=(y-T)%15,off=row*41%47,u=(x+90+off)%47;
                float l=1.8f+(row*3+(x+90+off)/47*5)%4*.22f+dither*.25f-.37f;if(v==0||u==0)l=0;else if(v==1)l+=.8f;
                b.Box(x,y,1,1,bare<.58f?"5474a0":pave[Math.Clamp((int)l,0,4)]);continue;
            }
            float light=3.3f+n*.42f+sweep*.65f-Math.Max(0,(ring-1.7f)*.5f)+dither*.25f-.37f;
            if(bare>.42f)light-=1.2f;if(y<T+3)light-=1.4f;
            b.Box(x,y,1,1,(x*17+y*31)%613==0?"ffffff":snow[Math.Clamp((int)light,0,6)]);
        }
        // His company. They did not thaw, and nobody will come for them.
        void Block(int x,int y,float w,float h,float lean,int who)=>b.Set(x,y,(int)(w*2+44),(int)h+30,c=>{
            Bestiary.Berg(c,w,h,lean);
            if(who==0)return;
            // A man in the ice: only his dark shape. In the last block the shape is empty.
            string dark=who>1?"cdf4fa":"2c5a80";
            void Man(string ink){for(int j=0;j<44;j++){float t=j/43f,half=t<.2f?MathF.Sqrt(Math.Max(0,1-MathF.Pow((t-.1f)/.1f,2)))*4.4f:t<.62f?7.4f-(t-.2f)*3:2.6f;if(t<.62f)c.Dot(-half,-48+j,(int)(half*2),1,ink);else{c.Dot(-5.4f,-48+j,4,1,ink);c.Dot(1.6f,-48+j,4,1,ink);}}}
            Man(dark);
            if(who==1){c.Line(9,-52,9,-6,"2c5a80");c.Line(10,-52,10,-6,"2c5a80");c.Dot(-3,-45,2,1,"8cd8ee");c.Dot(1,-45,2,1,"8cd8ee");}
            else for(int j=0;j<44;j+=3)c.Dot(-7.4f+(j>26?2:0),-48+j,1,2,"4a88b0");
        },(int)w);
        Block(24,66,20,70,-4,1);Block(66,52,14,50,3,0);Block(442,58,18,66,4,1);Block(468,96,14,44,-2,0);
        Block(398,50,17,64,-3,2);
        Block(14,262,17,54,2,1);Block(50,272,11,30,0,0);Block(464,262,18,60,-3,1);
        // Swords and one banner in the snow.
        b.Set(98,46,60,86,c=>{c.Tube("241a22 4f3830 80573c b58a58 e6c88c",0,0,1.7f,3,-68,1.6f);c.Plate("20142a 48264a 7a3a5a b05a6e e09a94",2,(x,y)=>(int)(x*.6f+y*.2f+60)%6==0?-1:0,3,-66,24,-60,19,-50,26,-42,16,-36,20,-26,8,-30,2,-28);for(int k=0;k<3;k++){c.Line(9,-46+k*2,18,-54+k*4,"f4e4d8");}for(int k=0;k<5;k++)c.Plate(Bestiary.IceBlock,3,5+k*4,-32+k%2*3,8+k*4,-32+k%2*3,6+k*4,-23+k%3*3);},8);
        foreach(var (x,y,a) in new[]{(134,34,1.75f),(352,30,1.4f),(20,150,1.7f)})b.Set(x,y,80,70,c=>{c.Tube(Bestiary.RimeMail,0,0,2,MathF.Cos(a+MathF.PI)*30,MathF.Sin(a+MathF.PI)*30,1.8f);float gx=MathF.Cos(a+MathF.PI)*30,gy=MathF.Sin(a+MathF.PI)*30;c.Tube(Bestiary.WingSilver,gx-7,gy+1,1.8f,gx+7,gy-1,1.8f);c.Tube("1a1420 4a2c30 7e4a40 b07a58 e0b888",gx,gy,1.6f,gx*1.28f,gy*1.28f,1.6f);b.Oval(x,y+1,7,2,"f0fafc");},7);
        // Snow lies against everything.
        foreach(var (x,y,w) in new[]{(24,68,26),(66,54,18),(442,60,24),(468,98,18),(398,52,22),(14,264,22),(50,273,14),(464,264,24),(98,47,10)}){b.Oval(x+2,y+2,w,4,"7494ba");b.Oval(x,y+1,w-1,3,"d2e8f0");b.Oval(x-3,y,w-6,2,"ffffff");}
    }

    void DrawEirik(CommanderEirik man)
    {
        bool gone=man.Beaten;float after=man.Past?99:man.After;
        var state=man.State;float p=man.Part;
        foreach(var print in man.Prints){
            // Someone walks here. There is only the snow to say so.
            float age=man.Clock-print.Born,fade=Math.Clamp(1.4f-age/7,0,1);
            var way=print.Way;var over=new V(-way.Y,way.X);
            for(int j=-6;j<=6;j++)for(int i=-3;i<=3;i++){
                float edge=i*i/8.5f+j*j/38f;if(edge>1 || j==-1 && Math.Abs(i)>1)continue;
                var toe=print.At+way*j+over*i;frame.Tint((int)MathF.Round(toe.X),(int)MathF.Round(toe.Y),Canvas.Ink(edge>.6f?"2c4678":"141f48"),.86f*fade);
            }
            var rim=print.At-new V(3,1);if(fade>.4f){Box((int)rim.X,(int)print.At.Y+6,6,1,"ffffff");if(age<.3f)for(int k=0;k<6;k++)Box((int)(print.At.X+MathF.Cos(k)*age*30),(int)(print.At.Y-age*26+k),1,1,"ffffff");}
        }
        if(gone && after>4.2f){Marks();if(!man.Past)Remains(1);Snowfall();return;}
        int beat=state==CommanderEirik.Do.Ice?0:(int)(clock*2.4f)&7;
        var at=Shaken(man.Body);bool hurt=man.Body.Flash>.09f && !gone;
        var aim=(man.Goal-man.At)*new V(man.Side,1);float angle=MathF.Atan2(aim.Y,aim.X);
        // One long cut from high behind to low in front, through the marked ground.
        V hand=new(14,-46);float turn=-1.05f,lean=0,crouch=.15f,stride=0;bool behind=false,lit=false;int gaze=man.Awake?1:0;
        switch(state){
            case CommanderEirik.Do.Ice:gaze=-1;hand=new(16,-52);turn=-.75f;lean=.35f;break;
            case CommanderEirik.Do.Thaw:gaze=p>.6f?0:-1;hand=new(16,-52);turn=-.75f;lean=.35f-.2f*p;hurt=false;break;
            case CommanderEirik.Do.Steps:stride=clock*5;hand=new(17,-50);turn=-.65f;crouch=.3f;break;
            case CommanderEirik.Do.Old:case CommanderEirik.Do.Sweep:Cut(state==CommanderEirik.Do.Old?Math.Min(1,man.T/.85f):p,state==CommanderEirik.Do.Old?Math.Max(0,man.T-.85f):0);break;
            case CommanderEirik.Do.Turn:hand=new(12,-34);turn=.9f;lean=p<.5f?.3f:0;gaze=p<.45f?0:1;break;
            case CommanderEirik.Do.Walk:stride=man.Travel*.16f;hand=new(15,-44);turn=-.95f;crouch=.25f;break;
            // The blade lies still across his body. Only the light on it moves.
            case CommanderEirik.Do.Guard:hand=new(15,-50);turn=MathF.PI+.22f;crouch=.35f;lit=true;break;
            case CommanderEirik.Do.Counter:hand=p<.7f?new V(6,-48)-Dir(angle)*8:new V(12,-46)+Dir(angle)*14;turn=angle;lean=p<.7f?-.3f:.7f;crouch=.5f;lit=true;break;
            case CommanderEirik.Do.Wave:
                // The point goes down into the snow, and stays there until the ice runs.
                hand=new(17,-58+Math.Min(1,p*3)*14);turn=1.25f;crouch=.4f+.3f*Math.Min(1,p*3);lit=p>.35f;break;
            case CommanderEirik.Do.Rest:hand=new(17,-29);turn=.72f;lean=.55f;crouch=.75f+.1f*MathF.Sin(clock*4);gaze=0;break;
        }
        var age2=man.Blows.Find(b=>b.Landed && b.Kind is "sweep" or "old" or "counter");
        if(age2!=null && age2.Landed && age2.Age<.3f && state!=CommanderEirik.Do.Old){
            if(age2.Kind=="counter"){hand=new V(12,-46)+Dir(angle)*16;turn=angle;lean=.8f;}
            else Cut(1,age2.Age);
        }
        if(gone){hand=new(15,-24);turn=MathF.PI/2;lean=.5f;crouch=Math.Min(1.7f,.7f+after*1.6f);gaze=after<2.6f?1:-1;hurt=false;}
        float q(float v,float by)=>MathF.Round(v*by)/by;
        hand=new(q(hand.X,.5f),q(hand.Y,.5f));turn=q(turn,32/MathF.Tau);lean=q(lean,5);crouch=q(crouch,5);stride=q(stride%MathF.Tau,8/MathF.Tau);
        var model=Sculpt($"eirik{beat}{hand}{turn}{lean}{crouch}{stride}{behind}{gaze}{lit}",250,200,150,man.Side,c=>Bestiary.Commander(c,beat,stride,lean,crouch,hand,turn,behind,gaze,lit));
        int x=(int)MathF.Round(at.X),y=(int)MathF.Round(at.Y);
        bool ice=state is CommanderEirik.Do.Ice or CommanderEirik.Do.Thaw;
        float there=gone?Math.Clamp((4.2f-after)/1.4f,0,1):1,melt=state==CommanderEirik.Do.Thaw?p:0;
        // Shadows lie on the bare snow, below every mark and every body.
        frame.Cast(model.Body,new(0,0,250,200),new(x-125,y-150),150,.36f*there,.5f);
        if(ice && melt<.9f)frame.CastBlock(x-44,y+2,86,6,(int)(46*(1-melt)),.22f);
        Marks();
        Sorted(at.Y,()=>{
            frame.Contact(x+2,y,21,6,.5f*there);
            if(gone && after>2.8f)model=Fading($"eirik-gone{hand}{turn}",model,Math.Clamp((int)((after-2.8f)*5),1,7));
            Lay(model,150,x,y,hurt);
            if(ice){
                var block=Sculpt("eirik-ice",130,150,136,1,c=>{Bestiary.Berg(c,46,118,8);}).Body;
                // The ice is clear enough to see him, and it goes from the top. Each face of it melts in its own time.
                for(int i=0;i<130;i++){
                    int top=melt<=0?0:(int)(melt*158-Facet(i)*Math.Min(1,melt*5));
                    for(int j=Math.Max(0,top);j<150;j++){
                        var ink=block.GetPixel(i,j);if(ink.A<=0)continue;
                        int deep=j-top;
                        bool rim=i==0||j==0||i==129||block.GetPixel(i-1,j).A<=0||block.GetPixel(Math.Min(129,i+1),j).A<=0;
                        if(melt>0 && deep<2){frame.SetPixel(x-65+i,y-134+j,Canvas.Ink(deep==0?"ffffff":"b8e6f2"));continue;}
                        // Below the wet edge the water darkens the face, and thin streams run down it.
                        bool wet=melt>0 && deep<7,stream=melt>0 && i%13==5 && deep<34 && (j-(int)(clock*46)+i*7&15)<9;
                        frame.Tint(x-65+i,y-134+j,stream?Canvas.Ink("eafaff"):wet?Canvas.Ink("4a88b0"):ink,rim?.95f:stream?.8f:.44f);
                    }
                }
                if(melt>0){
                    // Pieces come off and lie at his feet until they are water too.
                    for(int k=0;k<6;k++){
                        float off=Math.Clamp((melt-.10f-k*.09f)/.10f,0,1),left=Math.Clamp((1-melt)/.16f,0,1);if(off<=0||left<=0)continue;
                        int px=x+(k%2==0?-1:1)*(27+k*5)+k%3*3,py=y+3+k*5%9,size=(int)MathF.Ceiling(left*3),kind=k%3;
                        frame.Contact(px+2,py,7,2,.32f*left);
                        Lay(Sculpt($"thaw-piece{size}{kind}",30,30,24,1,c=>{float w=3+size*1.6f,h=2+size*(2+kind);c.Plate(Bestiary.IceBlock,2,-w,1,-w*.7f,-h*.7f,w*.1f-kind,-h,w,-h*.4f,w*.8f,2,-w*.3f,3);c.Plate(Bestiary.IceBlock,3,-w*.7f,-h*.7f,w*.1f-kind,-h,0,-h*.3f,-w*.5f,0);}),24,px,(int)(py-26*(1-off)*(1-off)));
                    }
                    frame.Glow(x,y-50,90,70,Canvas.Ink("ffb04c"),.35f*(1-melt));
                    for(int i=0;i<14;i++){float t=(clock*1.5f+i*.17f)%1;int sx=-44+i*37%88,from=(int)(y-134+melt*158-Facet(sx+65));if(from+t*t*44<y+2)Box(x+sx,(int)(from+t*t*44),1,t<.4f?2:3,i%3==0?"ffffff":"8cd8ee");}
                }
            }
        });
        if(state==CommanderEirik.Do.Guard){int glint=(int)(p*70);nearer.Add(()=>{int gx=x+man.Side*(8-glint),gy=y-54-glint/5;Box(gx-3,gy,7,1,"ffffff");Box(gx,gy-3,1,7,"ffffff");Box(gx-1,gy-1,3,3,"e8ffff");});}
        if(state==CommanderEirik.Do.Turn && p>.45f && p<.62f)nearer.Add(()=>{Box(x-1,y-118,3,9,"fff6d0");Box(x-1,y-106,3,3,"fff6d0");});
        foreach(var blow in man.Blows){
            float t=blow.Age;
            if(!blow.Landed){if(blow.Kind=="wave")for(int i=0;i<5;i++){float r=(clock*1.8f+i*.2f)%1;Box((int)(x+man.Side*36+MathF.Cos(i*2)*r*16),(int)(y+4-r*12),1,2,"ffffff");}continue;}
            if(blow.Kind is "sweep" or "old" && t<.24f)nearer.Add(()=>{
                // The edge draws the whole width of the cut.
                for(int k=0;k<4;k++){float r=blow.Size-3-k*7,part=Math.Clamp(t/.1f,0,1);V last=default;
                    for(int i=0;i<=26*part;i++){float a=blow.Angle+(-1+2*i/26f)*blow.Half*(man.Side>0?1:-1);var to=blow.At+new V(MathF.Cos(a)*r,MathF.Sin(a)*r-8);if(i>0 && (k<2 || i%2==0))Streak(last.X,last.Y,to.X,to.Y,k==0?2:1,k<2?"ffffff":"9adcf0");last=to;}}});
            if(blow.Kind=="counter" && t<.2f){var way=V.Normalize(blow.To-blow.At);for(int i=-1;i<=1;i++)Streak(blow.At.X+way.X*30-way.Y*i*5,blow.At.Y-14+way.Y*30+way.X*i*5,blow.To.X,blow.To.Y-8,i==0?2:1,i==0?"ffffff":"9adcf0");}
            if(blow.Kind=="wave"){
                // A row of ice stands up along the lane, and then it breaks.
                var way=blow.To-blow.At;float length=way.Length();way/=Math.Max(1,length);var lane=blow;
                for(int k=2;k*13<length;k++){
                    var spot=lane.At+way*k*13+new V(-way.Y,way.X)*((k%3-1)*6);float up=Math.Clamp(t/.07f-k*.12f,0,1)*Math.Clamp((.62f-t)/.17f,0,1);if(up<=0)continue;int size=(int)(up*4),kind=k%3;
                    Sorted(spot.Y,()=>{frame.Contact((int)spot.X,(int)spot.Y,10,4,.4f);Lay(Sculpt($"spur{size}{kind}",50,64,56,1,c=>{float h=8+size*(8+kind*2);Bestiary.Shard(c,Bestiary.IceBlock,-5,0,5,h*.6f,-.3f);Bestiary.Shard(c,Bestiary.IceBlock,4,1,5,h*.7f,.35f);Bestiary.Shard(c,Bestiary.IceBlock,0,2,6,h,kind*.12f-.1f);}),56,(int)spot.X,(int)spot.Y+3);});
                }
            }
        }
        if(gone && after>2.6f)Remains(Math.Clamp((after-2.6f)/1.4f,0,1));
        if(state==CommanderEirik.Do.Rest && !gone)Stars(at.X+man.Side*8,at.Y-92);
        Shouted(man,x,y-104);
        Snowfall();

        V Dir(float a)=>new(MathF.Cos(a),MathF.Sin(a));
        void Cut(float up,float since)
        {
            float t=since>0?Math.Clamp(since/.12f,0,1):0,w=Math.Min(1,up*1.8f);
            // First he takes the sword back behind his shoulder.
            hand=since>0?V.Lerp(new(-6,-66),new V(10,-42)+Dir(angle)*10,t):V.Lerp(new(15,-46),new(-6,-66),w);
            turn=since>0?-2.45f+(angle+.75f+2.45f)*t:-1.05f-1.4f*w;
            lean=since>0?.7f:-.35f*w;crouch=since>0?.7f:.2f+.2f*w;behind=since<=0 && w>.5f;lit=up>.76f;
        }
        void Remains(float t)
        {
            // Snow takes him quickly. It has waited a long time.
            int rx=(int)man.At.X,ry=(int)man.At.Y;
            // The wind comes from the left: a long back, a low crest, two ledges and a torn lee.
            float High(int i)
            {
                if(i<-43 || i>44)return 0;
                if(i<=8){float u=(i+43)/51f;return t*(15*u*u*(3-2*u)+2.2f*MathF.Sin(i*.31f)*u*(1-u)*3);}
                // The lee falls in steps, and its edge crumbles.
                float fall=i<16?15-(i-8)*.24f:i<21?13-(i-16)*.8f:i<29?9-(i-21)*.14f:i<33?7.8f-(i-29)*.85f:4.4f-(i-33)*.4f;
                return t*Math.Max(0,fall+(Speck(i>>1,140)-.5f)*(i<29?.9f:1.8f));
            }
            // The foot runs out in tongues of different length.
            int Foot(int i)=>(int)(5*MathF.Sqrt(Math.Max(0,1-(i+2)*(i+2)/2100f))+2.2f*MathF.Max(0,MathF.Sin(i*.37f+.6f))+1.6f*MathF.Max(0,MathF.Sin(i*.83f)));
            // The shadow narrows to a torn point.
            var night=Canvas.Ink("22305c");
            for(int j=0;j<11;j++){
                float reach=t*(j<3?66-j*2:60-(j-3)*(j-3)*.9f-j*2.4f)+5*(Speck(j,141)-.5f);
                for(int i=-20+j*4;i<reach;i++){if(i>reach-9 && (i+j&1)==0)continue;frame.Tint(rx+i,ry+3+j,night,(i>reach-14?.20f:.32f)*t);}
            }
            Sorted(ry+1,()=>{
                for(int i=-43;i<=44;i++){
                    int high=(int)High(i),foot=Foot(i);if(high<1)continue;
                    float slope=High(i+1)-High(i-1);
                    bool step=i is >16 and <22 or >29 and <34;
                    for(int j=0;j<high+foot;j++){
                        // The crest leans over the lee, so the shade starts on a curved line.
                        float down=j/(float)(high+3),lee=i-(8-down*down*12);
                        int fold=(int)MathF.Floor((j+i*.34f+2*MathF.Sin(i*.13f))/5);
                        string ink=j<2&&slope>.3f||j<1&&i<9?"ffffff":lee>0?step?j<4?"7494ba":"86a5c8":j<1?"e6f3f8":j<2?"b4d0e2":down>.8f?"7494ba":"94b4d0":down>.86f?"94b4d0":(fold&1)==0&&down>.2f?"b4d0e2":"d2e8f0";
                        Box(rx+i,ry+4-high+j,1,1,ink);
                    }
                }
                // Lumps that have broken off lie in the lee.
                if(t>.8f)foreach(var (i,j,w) in new[]{(47,6,3),(52,8,2),(39,10,3),(58,5,1),(28,12,2)}){Box(rx+i,ry+j,w,2,"94b4d0");Box(rx+i,ry+j,Math.Max(1,w-1),1,"f4fbff");Box(rx+i+1,ry+j+2,w,1,"6484aa");}
            });
        }
        void Marks(){foreach(var blow in man.Blows)MarkGround(blow,blow.Kind=="old"?"ffd28a":"ffa53c");}
        // How far one face of the ice stands above the melting line. The faces are uneven, but always the same.
        static float Facet(int i)
        {
            int g=(i+200)/11;float t=((i+200)%11)/11f;
            float Edge(int k)=>(k*7%5)*2.2f+(k&1)*3;
            return Edge(g)+(Edge(g+1)-Edge(g))*(t<.7f?t*.5f:.35f+(t-.7f)*2.17f);
        }
        void Snowfall()
        {
            for(int i=0;i<70;i++){float t=(clock*(.10f+i%5*.02f)+i*.137f)%1;int sx=(int)(View.Left+(i*83+t*170+MathF.Sin(clock+i)*8)%View.Width),sy=(int)(View.Top+t*(View.Height-20));nearer.Add(()=>Box(sx,sy,i%7==0?2:1,i%7==0?2:1,i%3==0?"ffffff":"c0dcea"));}
        }
    }
}
