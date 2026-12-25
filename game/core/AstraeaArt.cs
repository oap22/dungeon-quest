using Godot;
using System;
using System.Numerics;
using V=System.Numerics.Vector2;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

// Astraea, the Crystal Weaver. She holds the stars up. Somebody has to.
static partial class Bestiary
{
    internal const string StarGlass="16204a 38579e 7eaee6 c8e8ff ffffff",Lilac="241a52 55459c 9682da d2c0fc fdf2ff",Rose="6a2360 b8458e f284c6 ffcbec ffffff",DeepIce="0d1434 1f3170 3f62ac 78a8dc c2e6fa";
    /// <summary>A cut stone: a ring of facets around a flat table. Each facet takes the light by its own angle.</summary>
    internal static void Gem(Clay c,string ramp,float x,float y,float rx,float ry,int sides,float table=.52f,float turn=0,float lift=-.08f,int bright=0)
    {
        (float X,float Y) At(int i,float r,float up)=>(x+MathF.Cos(turn+i*MathF.Tau/sides)*rx*r,y+MathF.Sin(turn+i*MathF.Tau/sides)*ry*r+up*ry);
        for(int i=0;i<sides;i++){
            var (ax,ay)=At(i,1,0);var (bx,by)=At(i+1,1,0);var (cx,cy)=At(i+1,table,lift);var (dx,dy)=At(i,table,lift);
            float a=turn+(i+.5f)*MathF.Tau/sides,lit=-(MathF.Cos(a)*.55f+MathF.Sin(a)*.83f);
            c.Plate(ramp,Math.Clamp((int)MathF.Round(1.9f+lit*1.9f+(i%2==0?.35f:-.35f))+bright,0,4),ax,ay,bx,by,cx,cy,dx,dy);
        }
        var p=new float[sides*2];for(int i=0;i<sides;i++){var (u,v)=At(i,table,lift);p[i*2]=u;p[i*2+1]=v;}
        c.Plate(ramp,3+Math.Min(1,bright),(u,v)=>u+v*1.4f<(x+y*1.4f)-ry*.25f?1:0,p);
    }
    /// <summary>A long crystal that stands on the ground.</summary>
    internal static void Shard(Clay c,string ramp,float x,float y,float w,float h,float lean)
    {
        float tx=x+lean*h,ty=y-h;
        c.Plate(ramp,3,x-w,y,x-w*.2f,y+w*.3f,tx-w*.12f,ty+h*.2f,tx-w*.2f,ty,tx-w*.85f,ty+h*.24f);
        c.Plate(ramp,1,x-w*.2f,y+w*.3f,x+w,y,tx+w*.75f,ty+h*.26f,tx-w*.2f,ty,tx-w*.12f,ty+h*.2f);
        c.Line(x-w*.2f,y,tx-w*.14f,ty+h*.18f,ramp.Split(' ')[4]);
    }
    /// <param name="mode">0 weaving, 1 plucking, 2 folded, 3 standing, 4 fallen.</param>
    internal static void Weaver(Clay c,int mode,int beat,int harm,bool rest)
    {
        float w=beat*MathF.Tau/8,b=mode==4?0:MathF.Sin(w)*1.2f,cy=mode==4?-34:mode==3?-46+b:-52+b;
        // Eight legs, thin as needles. The far four first.
        for(int pass=0;pass<2;pass++)for(int d=-1;d<=1;d+=2)for(int k=0;k<4;k++){
            if((k<2)!=(pass==0))continue;
            float busy=MathF.Sin(w+k*1.7f+(d>0?.9f:0));
            float kx,ky,tx,ty;
            switch(mode){
                case 0:kx=new[]{38f,56,58,42}[k];ky=cy+new[]{-36f,-18,8,24}[k]+busy*2;tx=new[]{58f,92,94,62}[k]+busy*2;ty=cy+new[]{-66f,-34,20,58}[k]+busy*4;break;
                case 1:kx=new[]{40f,58,50,26}[k];ky=cy+new[]{-38f,-22,14,30}[k];tx=new[]{66f,100,68,8}[k];ty=cy+new[]{-70f,-40,34,62}[k]+(k==3?busy*5:0);break;
                case 2:kx=new[]{26f,34,34,24}[k];ky=cy+new[]{-30f,-14,8,22}[k];tx=new[]{14f,18,18,12}[k];ty=cy+new[]{-58f,-44,40,54}[k];break;
                case 3:kx=new[]{36f,54,60,46}[k];ky=cy+new[]{-34f,-26,-16,-6}[k]+b;tx=new[]{50f,82,92,64}[k];ty=new[]{-20f,-9,-1,7}[k];break;
                default:kx=new[]{42f,58,60,44}[k];ky=cy+new[]{-10f,2,14,20}[k]+busy*.6f;tx=new[]{78f,98,94,70}[k];ty=new[]{-26f,-12,1,9}[k];break;
            }
            float sx=d*(18-Math.Abs(k-1.5f)*3),sy=cy+(-13+k*9);
            Limb(sx,sy,d*kx,ky,d*tx,ty,pass==0);
        }
        // The great stone, turned a little with each breath.
        Gem(c,DeepIce,0,cy-14,37,33,10,.6f,.16f,-.05f);
        Gem(c,StarGlass,0,cy-15,33,30,8,.56f,MathF.PI/8,-.1f);
        // A second, smaller cut inside the first.
        Gem(c,Lilac,0,cy-14,19,17,6,.6f,0,-.05f);
        c.Ball(0,cy-14,10.5f,10,Rose);c.Ball(-1,cy-15,6.4f,6,"f284c6 ffcbec fff0fb ffffff ffffff");
        for(int i=0;i<6;i++){float a=i*MathF.Tau/6+w*.125f;c.Line(MathF.Cos(a)*12,cy-14+MathF.Sin(a)*11,MathF.Cos(a)*16,cy-14+MathF.Sin(a)*14.6f,"ffcbec");}
        // Edges catch the light.
        foreach(var (x,y) in new[]{(-25,-32),(-8,-43),(14,-41),(-32,-12),(27,-24)}){c.Dot(x-1,cy+y,3,1,"ffffff");c.Dot(x,cy+y-1,1,3,"ffffff");}
        // Her head: a small kite with six quiet lights in it.
        c.Plate(StarGlass,3,-12,cy+14,0,cy+10,0,cy+25,-9,cy+25);c.Plate(StarGlass,1,0,cy+10,12,cy+14,9,cy+25,0,cy+25);
        c.Plate(Lilac,2,-9,cy+25,0,cy+25,0,cy+38);c.Plate(Lilac,1,0,cy+25,9,cy+25,0,cy+38);
        foreach(var (x,y,s) in new[]{(-7,19,3),(5,19,3),(-4,25,2),(3,25,2),(-9,15,1),(9,15,1)}){
            c.Dot(x-1,cy+y-1,s+2,s+1,"140c34");
            if(rest)c.Dot(x,cy+y,s,1,"7eaee6");else{c.Dot(x,cy+y,s,Math.Max(1,s-1),"ffcbec");c.Dot(x,cy+y,1,1,"ffffff");}
        }
        for(int d=-1;d<=1;d+=2)c.Spike(StarGlass,d*4,cy+30,MathF.PI/2+d*.25f,11,4,3);
        // Cracks, with light in them.
        if(harm>0)Crack(-28,-26,-20,-19,-22,-10,-15,-6);
        if(harm>1)Crack(26,-4,18,-8,17,-18,10,-24);
        if(harm>2){Crack(-9,-42,-5,-33,-10,-27,-6,-22);Crack(-24,6,-15,3,-12,8,-5,5);}

        void Limb(float sx,float sy,float kx,float ky,float tx,float ty,bool far)
        {
            string ramp=far?DeepIce:StarGlass;
            c.Tube(ramp,(u,v)=>v>.35f?-1:0,sx,sy,4.4f,(sx+kx)/2,(sy+ky)/2-2,3,kx,ky,2.6f);
            c.Tube(ramp,kx,ky,2.8f,(kx*2+tx)/3,(ky*2+ty)/3,2.4f,tx,ty,.8f);
            c.Ball(kx,ky,4.2f,4.2f,far?StarGlass:Lilac);c.Dot(kx-1,ky-2,2,1,"ffffff");
        }
        void Crack(params float[] p){for(int i=0;i+3<p.Length;i+=2){c.Line(p[i]+1,cy+p[i+1]+1,p[i+2]+1,cy+p[i+3]+1,"38579e");c.Line(p[i],cy+p[i+1],p[i+2],cy+p[i+3],i==2?"ffffff":"f284c6");}}
    }
    /// <summary>A peg that holds one thread.</summary>
    internal static void Peg(Clay c,int left)
    {
        Shard(c,DeepIce,-9,0,5,15,-.25f);Shard(c,DeepIce,10,1,5,13,.3f);
        Shard(c,StarGlass,0,2,7,left==0?12:28,.02f);
        Shard(c,Lilac,-6,4,4,11,-.2f);Shard(c,StarGlass,7,5,4,10,.25f);
        if(left==1){c.Line(-4,-8,1,-14,"ffffff");c.Line(1,-14,-2,-20,"f284c6");c.Line(2,-6,5,-12,"16204a");}
        if(left==0){c.Plate(Lilac,4,-6,-11,0,-14,6,-10,1,-7);}
    }
}

public partial class Room
{
    static V ThreadEnd(Astraea.Thread thread)=>thread.Peg-new V(0,27);
    void DrawAstraea(Astraea she)
    {
        bool gone=she.Beaten;float after=she.Past?99:she.After;
        // She goes back up and picks up the first thread again.
        float home=gone?Math.Clamp((after-1.6f)/2.2f,0,1):0;home=home*home*(3-2*home);
        int beat=(int)(clock*(gone&&after<1.6f?0:3.4f))&7,harm=gone?after>4?0:3:Math.Min(3,(int)((1-she.Life/she.FullLife)*4));
        var foot=she.Body.Enemy;
        int mode=she.State switch{Astraea.Do.Pluck=>1,Astraea.Do.Rise=>2,Astraea.Do.Dust=>2,Astraea.Do.Land=>3,Astraea.Do.Fall=>2,Astraea.Do.Down=>4,Astraea.Do.Climb=>she.Part<.35f?3:2,_=>0};
        float lift=she.Aloft?MathF.Sin(clock*1.6f)*2:0;
        if(gone){foot=V.Lerp(she.Past?Astraea.Hang:foot,Astraea.Hang,home);mode=after<1.6f?4:home<1?2:0;lift=home*MathF.Sin(clock*1.6f)*2;}
        else switch(she.State){
            case Astraea.Do.Rise:lift=she.Part*she.Part*150;break;
            case Astraea.Do.Dust:{float d=Math.Clamp((she.Part-.86f)/.14f,0,1);foot=she.Goal;lift=(1-d*d)*240+(d>0?0:200);break;}
            case Astraea.Do.Climb:{float up=Math.Clamp((she.Part-.35f)/.65f,0,1);up=up*up*(3-2*up);foot=V.Lerp(she.Body.Enemy,Astraea.Hang,up);break;}
        }
        foreach(var web in she.Webs)Webbing(web);
        foreach(var blow in she.Blows)Starlight(blow,she);
        for(int i=0;i<5;i++)Strand(she,i,foot-new V(0,66+lift),she.Aloft||gone&&home>=1);
        foreach(var one in she.Threads){
            int left=Math.Max(0,one.Left);var peg=one;
            float jolt=peg.Shake>0?MathF.Sin(peg.Shake*70)*2:0;
            Sorted(peg.Peg.Y,()=>{
                frame.Contact((int)peg.Peg.X,(int)peg.Peg.Y+2,17,6,.45f);
                Lay(Sculpt("peg"+left,60,56,46,1,c=>Bestiary.Peg(c,left)),46,(int)(peg.Peg.X+jolt),(int)peg.Peg.Y);
                if(left>0)frame.Glow((int)peg.Peg.X,(int)peg.Peg.Y-14,24,22,Canvas.Ink("c8b8ff"),.4f+.1f*MathF.Sin(clock*4+peg.Hole));
            });
            if(peg.Shake>.2f)nearer.Add(()=>{for(int k=0;k<8;k++){float a=k*2.4f,r=(.4f-peg.Shake)*110;Box((int)(peg.Peg.X+MathF.Cos(a)*r),(int)(peg.Peg.Y-15+MathF.Sin(a)*r),2,1,k%2==0?"ffffff":"f284c6");}});
        }
        if(!gone && she.State==Astraea.Do.Dust && she.Part<.8f)return;
        var shake=Shaken(she.Body)-she.Body.Enemy;
        int x=(int)(foot.X+shake.X),y=(int)(foot.Y-lift);
        bool rests=gone && after<1.6f;
        var model=Sculpt($"weaver{mode}/{harm}{rests}",beat,220,190,164,1,(c,k)=>Bestiary.Weaver(c,mode,k,harm,rests));
        bool high=lift>8 || she.Aloft || gone&&home>.3f;
        void Body()
        {
            if(high)frame.Contact((int)foot.X,(int)Math.Max(foot.Y+(she.Aloft||gone?34:0),118),(int)(62-Math.Min(30,lift*.2f)),13,.36f);
            else frame.Contact(x,(int)foot.Y,72,15,.5f);
            Lay(model,164,x,y,she.Body.Flash>.09f && !gone);
            float bright=she.State==Astraea.Do.Down?1:.55f;int cy=y-(mode==4?48:mode==3?60:66);
            frame.Glow(x,cy,(int)(44+bright*26),(int)(40+bright*20),Canvas.Ink("ffb4e4"),.35f*bright+.08f*MathF.Sin(clock*5));
            // The light in her: a very small sun with rays.
            for(int i=0;i<8;i++){float a=i*MathF.Tau/8+clock*.8f,r=4+bright*(i%2==0?6:3);Streak(x,cy,x+MathF.Cos(a)*r,cy+MathF.Sin(a)*r,1,i%2==0?"ffffff":"ffcbec");}
            Box(x-2,cy-2,5,5,"ffffff");
            if(she.Dizzy>0)Stars(x,y-112,22);
        }
        if(high && !she.Aloft)nearer.Add(Body);else Sorted(she.Aloft?84:foot.Y,Body);
        if(she.State==Astraea.Do.Down && !gone)nearer.Add(()=>{
            // Splinters and loose light, so that nobody misses the chance.
            for(int i=0;i<12;i++){float t=(clock*.6f+i/12f)%1,a=i*2.4f;Box((int)(x+MathF.Cos(a)*(20+i%4*14)),(int)(y-30-t*50),1,2,i%3==0?"ffffff":"ffb4e4");}
        });
    }
    /// <summary>One thread, from its hole through the dark to its peg. When it is plucked, it sings.</summary>
    void Strand(Astraea she,int i,V body,bool tied)
    {
        var one=she.Threads[i];var top=new V(one.Hole,-36);var foot=ThreadEnd(one);
        // The star that hangs in the hole.
        bool lit=!one.Cut;
        if(lit){
            float pulse=.8f+.2f*MathF.Sin(clock*2.3f+i*1.9f);int sx=(int)top.X,sy=(int)top.Y;
            frame.Glow(sx,sy,30,24,Canvas.Ink("d8c8ff"),.7f*pulse);
            Box(sx-4,sy,9,1,"b9c4ff");Box(sx,sy-4,1,9,"b9c4ff");Box(sx-2,sy-1,5,3,"ffffff");Box(sx-1,sy-2,3,5,"ffffff");
        }
        float sing=she.State==Astraea.Do.Pluck?MathF.Max(0,1-she.T):one.Shake*2;
        nearer.Add(()=>{
            if(lit){
                Line(top,foot,sing*4,true);
                if(tied)Line(body+new V((one.Hole-240)*.12f,(i==4?-20:-6)),V.Lerp(top,foot,i==4?.12f:.4f),sing*3,false);
            }else if(one.Gone<.9f){
                // It goes slack, and both ends run away.
                float t=one.Gone/.9f;Line(top,V.Lerp(foot,top,t),8*(1-t),false);
                for(int k=0;k<10;k++)Box((int)(foot.X+MathF.Sin(k*2.1f)*18*t),(int)(foot.Y+k*3*t),1,1,"ffffff");
            }
        });
        void Line(V a,V b,float wave,bool beads)
        {
            var d=b-a;float length=d.Length();if(length<2)return;var side=new V(-d.Y,d.X)/length;
            int steps=(int)length;
            for(int k=0;k<=steps;k++){
                float t=k/(float)steps;var p=a+d*t+side*(MathF.Sin(t*MathF.PI*5+clock*38)*wave*MathF.Sin(t*MathF.PI));
                int x=(int)MathF.Round(p.X),y=(int)MathF.Round(p.Y);
                float shine=(t*4-clock*.7f+i*.31f)%1;if(shine<0)shine+=1;
                if(shine<.07f)Box(x,y,1,1,"ffffff");else frame.Tint(x,y,Canvas.Ink(shine<.4f?"e6dcff":"a8b8f4"),shine<.4f?1:.85f);
                frame.Tint(x+1,y,Canvas.Ink("8a7ae0"),.45f);
                if(beads && k%27==13){Box(x-1,y,3,1,"c8e8ff");Box(x,y-1,1,3,"ffffff");}
            }
        }
    }
    // How far and which way each pixel lies from the middle of a web. These never change.
    static readonly (float Far,float Angle)[] webRays=WebRays();
    static (float,float)[] WebRays()
    {
        const int reach=(int)Astraea.Web.Size,side=2*reach+1;
        var rays=new (float,float)[side*side];
        for(int j=-reach;j<=reach;j++)for(int i=-reach;i<=reach;i++)rays[(j+reach)*side+i+reach]=(MathF.Sqrt(i*i+j*j),MathF.Atan2(j,i));
        return rays;
    }
    void Webbing(Astraea.Web web)
    {
        float grow=Math.Clamp(web.Age*2,0,1),fade=Math.Clamp((Astraea.Web.Seconds-web.Age)*1.6f,0,1),r=Astraea.Web.Size*grow;
        var at=web.At;
        uint silk=Canvas.Bits("d2c0fc"),thread=Canvas.Bits("a8c8f8"),mist=Canvas.Bits("9682da");
        static int Part(float amount)=>(int)(Math.Clamp(amount,0,1)*256);
        int strong=Part(.9f*fade),middle=Part(.8f*fade),faint=Part(.14f*fade);
        const int reach=(int)Astraea.Web.Size,side=2*reach+1;
        for(int j=(int)-r;j<=r;j++)for(int i=(int)-r;i<=r;i++){
            var (d,angle)=webRays[(j+reach)*side+i+reach];
            if(d>r || at.Y+j<84)continue;
            float turn=MathF.IEEERemainder(angle-web.Turn,MathF.Tau/10),spoke=MathF.Abs(turn)*d;
            int x=(int)at.X+i,y=(int)at.Y+j;
            if(spoke<.7f){frame.Tint(x,y,silk,strong);continue;}
            // Between two spokes each ring hangs inward.
            float sag=1+.13f*MathF.Cos(turn/(MathF.Tau/20)*MathF.PI*.5f)*-1+.13f;
            float ring=(d*sag)%8.5f;
            if(ring<1.1f)frame.Tint(x,y,thread,middle);
            else if((i+j&1)==0)frame.Tint(x,y,mist,faint);
        }
        for(int k=0;k<9;k++){float a=k*2.4f,q=r*(.3f+k%4*.2f);if(fade>.5f && (int)(clock*3+k)%5!=0){int x=(int)(at.X+MathF.Cos(a)*q),y=(int)(at.Y+MathF.Sin(a)*q);if(y>84){Box(x,y,2,2,"ffffff");Box(x,y+2,2,1,"7eaee6");}}}
    }
    void Starlight(Danger blow,Astraea she)
    {
        MarkGround(blow);
        float t=blow.Age;
        switch(blow.Kind){
            case "light":
                var way=blow.To-blow.At;float length=way.Length();if(length<1)return;way/=length;var side=new V(-way.Y,way.X);
                if(!blow.Landed){
                    for(float d=(clock*40)%10;d<length;d+=10){var p=blow.At+way*d;Box((int)p.X-1,(int)p.Y-1,3,3,"b8458e");Box((int)p.X,(int)p.Y-1,2,2,blow.Progress>.7f?"ffffff":"ffcbec");}
                    // The crystal where it will turn starts to hum.
                    frame.Glow((int)blow.To.X,(int)blow.To.Y,20,16,Canvas.Ink("ffb4e4"),blow.Progress*.9f);
                }else if(t<.38f){
                    float w=Math.Max(1,5*(1-t*2.6f));
                    nearer.Add(()=>{
                        for(float d=0;d<length;d++){
                            var p=blow.At+way*d;float flick=MathF.Sin(d*.5f+clock*60)*.8f;
                            Streak(p.X-side.X*(w+flick),p.Y-side.Y*(w+flick),p.X+side.X*(w+flick),p.Y+side.Y*(w+flick),1,"f284c6");
                        }
                        for(float d=0;d<length;d++){var p=blow.At+way*d;float q=w*.45f;Streak(p.X-side.X*q,p.Y-side.Y*q,p.X+side.X*q,p.Y+side.Y*q,1,"ffffff");}
                        int x=(int)blow.To.X,y=(int)blow.To.Y,r=(int)(16*(1-t*2));
                        for(int k=0;k<8;k++){float a=k*MathF.Tau/8+.2f;Streak(x,y,x+MathF.Cos(a)*r*(k%2+1)*.7f,y+MathF.Sin(a)*r*(k%2+1)*.7f,1,k%2==0?"ffffff":"ffcbec");}
                    });
                    for(float d=10;d<length;d+=26){var p=blow.At+way*d;frame.Glow((int)p.X,(int)p.Y,24,18,Canvas.Ink("ff9ade"),.5f*(1-t*2.4f));}
                }
                break;
            case "drop":
                if(!blow.Landed){
                    // Ice dust comes down first. Then the light goes away.
                    float s=blow.Size*(.3f+.7f*blow.Progress);
                    for(int j=(int)-s;j<=s;j++)for(int i=(int)-s;i<=s;i++)if(i*i+j*j*2.2f<s*s)frame.Tint((int)blow.At.X+i,(int)blow.At.Y+j,Canvas.Ink("0a0c2c"),.2f+.3f*blow.Progress);
                    nearer.Add(()=>{for(int i=0;i<30;i++){float f=(clock*1.1f+i*.137f)%1;int x=(int)(blow.At.X+MathF.Sin(i*2.7f)*blow.Size*.9f),y=(int)(blow.At.Y-150*(1-f)+i%5*4);Box(x,y,1,i%3+1,i%2==0?"ffffff":"c8e8ff");}});
                }else if(t<.5f)Shatter(blow,40,"ffffff","7eaee6");
                break;
            case "star":
                if(!blow.Landed){
                    float f=blow.Progress*blow.Progress;var from=new V(blow.At.X*.7f+72,-60);var p=V.Lerp(from,blow.At,f);
                    nearer.Add(()=>{
                        for(int k=1;k<9;k++){var q=V.Lerp(p,from,k*.045f);int s=Math.Max(1,5-k/2);Box((int)q.X-s/2+(int)(MathF.Sin(k*2+clock*30)*2),(int)q.Y,s,s,k<3?"ffffff":k<6?"ffcbec":"9682da");}
                        int x=(int)p.X,y=(int)p.Y,r=(int)(5+f*7);for(int k=0;k<8;k++){float a=k*MathF.Tau/8+clock*4;Streak(x,y,x+MathF.Cos(a)*r*(k%2==0?1:.5f),y+MathF.Sin(a)*r*(k%2==0?1:.5f),k%2==0?2:1,k%2==0?"fff6dc":"ffcbec");}Box(x-3,y-3,7,7,"ffffff");
                    });
                    frame.Glow((int)blow.At.X,(int)blow.At.Y,(int)(blow.Size*1.3f),(int)blow.Size,Canvas.Ink("ffe8c0"),f*.8f);
                }else if(t<.5f){Shatter(blow,34,"fff6dc","f284c6");frame.Glow((int)blow.At.X,(int)blow.At.Y,60,44,Canvas.Ink("fff0d0"),1-t*2);}
                break;
        }
    }
    void Shatter(Danger blow,int count,string near,string far)=>nearer.Add(()=>{
        float t=blow.Age;
        for(int i=0;i<count;i++){
            float a=i*2.399f,r=8+t*(120+i%6*26);int x=(int)(blow.At.X+MathF.Cos(a)*r),y=(int)(blow.At.Y+MathF.Sin(a)*r*.7f-MathF.Sin(Math.Min(1,t*2.2f)*MathF.PI)*(10+i%5*6));
            Box(x,y,i%3==0?3:2,i%2+1,i%2==0?near:far);
        }
        for(int i=0;i<40;i++){float a=i*MathF.Tau/40,r=blow.Size*(.5f+t*1.5f);if(t<.3f)Box((int)(blow.At.X+MathF.Cos(a)*r),(int)(blow.At.Y+MathF.Sin(a)*r*.75f),2,1,near);}
    });

    // The ordered pattern of four grains, for a few pixels of a row.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Vector<float> Dither(int x,int y)
    {
        var at=new Vector<int>(x)+Vector.ConvertToInt32(Waves.Steps);
        return Vector.ConvertToSingle(((at&Vector<int>.One)*2+new Vector<int>((y&1)*3))&new Vector<int>(3));
    }
    // The tone of a few pixels: the whole part of the light, from 0 to the last one.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static void Levels(Vector<float> light,int last,Span<int> to)=>
        Vector.Max(Vector<int>.Zero,Vector.Min(new Vector<int>(last),Vector.ConvertToInt32(light))).CopyTo(to);
    /// <summary>True when some of the lights are so close to the next tone that the sines of Waves could pick the wrong one.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static bool Close(Vector<float> light)=>Vector.LessThanAny(Vector.Abs(light-Vector.Floor(light+new Vector<float>(.5f))),new Vector<float>(1e-4f));

    // A plate of old ice over nothing. Above it are five holes, and behind each hole there is a sky.
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static void StarLoft(Brush b)
    {
        const int L=Arena.Left,R=Arena.Right,Edge=78;
        var random=new Random(77);
        // The outline of the plate, for each column and each row, with some room around the picture.
        const int Spare=48,wide=View.Width+2*Spare,high=View.Height+2*Spare;
        int[] rim=new int[wide],foot=new int[wide],west=new int[high],east=new int[high];
        for(int i=0;i<wide;i++){
            int x=i+View.Left-Spare;
            rim[i]=Edge+(int)(MathF.Sin(x*.11f)*2+MathF.Sin(x*.31f)*1.4f);foot[i]=Arena.Bottom+5+(int)(MathF.Sin(x*.09f)*2);
        }
        for(int i=0;i<high;i++){
            int y=i+View.Top-Spare;
            west[i]=L-4+(int)(MathF.Sin(y*.13f)*3);east[i]=R+4+(int)(MathF.Sin(y*.17f+1)*3);
        }
        bool Floor(int x,int y)
        {
            int i=x-View.Left+Spare,j=y-View.Top+Spare;
            return y>=rim[i] && y<=foot[i] && x>=west[j] && x<east[j];
        }
        // The deep: slow clouds of far light.
        string[] deep={"05050f","0a0a20","121338","1f1f56","363078","5a4a9e","8a72c4"};
        uint[] far=Array.ConvertAll(deep,Canvas.Bits);
        var sky=b.Sheet.Pixels;
        Parallel.For(View.Top,View.Bottom,[MethodImpl(MethodImplOptions.AggressiveOptimization)](y)=>{
            float Light(int x)
            {
                float u=x*.013f,v=y*.021f,n=MathF.Sin(u*2+MathF.Sin(v*2.2f+u)*1.6f)+MathF.Sin(v*3-u*1.7f+MathF.Sin(u*3.1f)*1.2f)*.8f+MathF.Sin(u*6+v*5)*.25f;
                float band=1-MathF.Abs(y-10-(x-240)*.08f)/90f;
                return 1+n*.75f+Math.Max(0,band)*1.7f+(((x&1)*2+(y&1)*3)&3)*.25f-.3f;
            }
            var row=sky.AsSpan((y-View.Top)*View.Width,View.Width);
            Span<int> level=stackalloc int[Vector<int>.Count];
            float v=y*.021f;
            for(int i=0;i<row.Length;i+=level.Length){
                int from=Math.Min(i,row.Length-level.Length)+View.Left;
                var xs=Vector.ConvertToSingle(new Vector<int>(from))+Waves.Steps;
                var u=xs*.013f;
                var n=Waves.Sine(u*2f+Waves.Sine(new Vector<float>(v*2.2f)+u)*1.6f)+Waves.Sine(new Vector<float>(v*3)-u*1.7f+Waves.Sine(u*3.1f)*1.2f)*.8f+Waves.Sine(u*6f+new Vector<float>(v*5))*.25f;
                var band=Vector<float>.One-Vector.Abs(new Vector<float>(y-10)-(xs-new Vector<float>(240f))*.08f)/new Vector<float>(90f);
                var light=Vector<float>.One+n*.75f+Vector.Max(Vector<float>.Zero,band)*1.7f+Dither(from,y)*.25f-new Vector<float>(.3f);
                Levels(light,6,level);
                if(Close(light))for(int k=0;k<level.Length;k++)level[k]=Math.Clamp((int)Light(from+k),0,6);
                for(int k=0;k<level.Length;k++)row[from-View.Left+k]=far[level[k]];
            }
            // Nothing is drawn behind the way out.
            if(y>Arena.Bottom)row.Slice(203-View.Left,75).Clear();
        });
        for(int i=0;i<900;i++){int x=random.Next(View.Left,View.Right),y=random.Next(View.Top,View.Bottom);if(y>Arena.Bottom&&x is >200 and <280)continue;b.Box(x,y,1,1,i%6==0?"ffffff":i%5==0?"ffcbec":i%2==0?"9fb4f0":"5a5c9e");if(i%60==0){b.Box(x-2,y,5,1,"9fb4f0");b.Box(x,y-2,1,5,"9fb4f0");b.Box(x-1,y-1,3,3,"e6e4ff");b.Box(x,y,1,1,"ffffff");}}
        // The roof of ice, with teeth.
        uint[] roof=Array.ConvertAll(new[]{"0d1434","1f3170","2f4a90","3f62ac","78a8dc"},Canvas.Bits);
        uint drip=Canvas.Bits("c2e6fa");
        Parallel.For(View.Left,View.Right,[MethodImpl(MethodImplOptions.AggressiveOptimization)](x)=>{
            float low=-22+MathF.Sin(x*.05f)*5+MathF.Sin(x*.13f+1)*3;
            int u=(x+200)%23;float tooth=Math.Max(0,(11-Math.Abs(u-11))*(1+(x+200)/23*7%5*.35f)-3);
            foreach(int h in new[]{88,392,14,466,240}){float d=Math.Abs(x-h)/22f;if(d<1){tooth*=d*d;low=Math.Min(low,-20+d*4);}}
            for(int y=View.Top;y<low+tooth;y++){
                float light=1.2f+(low+tooth-y)*.03f+MathF.Sin(x*.21f+y*.1f)*.5f+(u<9?.35f:-.1f)+MathF.Sin(x*.07f+y*.16f)*.5f+(((x&1)*2+(y&1)*3)&3)*.22f;
                if(y<View.Bottom)sky[(y-View.Top)*View.Width+x-View.Left]=y>low+tooth-1.6f?drip:roof[Math.Clamp((int)light,0,4)];
            }
        });
        foreach(int h in new[]{88,392,14,466,240}){
            for(int y=-45;y<-22;y++)for(int x=h-19;x<=h+19;x++){float d=MathF.Sqrt((x-h)*(x-h)/300f+(y+36)*(y+36)/130f)+MathF.Sin(MathF.Atan2(y+36,x-h)*7)*.06f;if(d<1)b.Box(x,y,1,1,d>.88f?"ffffff":d>.78f?"9682da":(x*7+y*13+400)%41==0?"b9c4ff":"06040f");}
        }
        // Big crystals grow at the edge of the plate.
        void Grow(int x,int y,float w,float h,float lean,string ramp)=>b.Set(x,y,(int)(w*2+Math.Abs(lean)*h*2+30),(int)h+30,c=>{Bestiary.Shard(c,Bestiary.DeepIce,-w*.9f,0,w*.6f,h*.55f,lean-.2f);Bestiary.Shard(c,ramp,0,2,w,h,lean);Bestiary.Shard(c,Bestiary.Lilac,w*.8f,4,w*.5f,h*.4f,lean+.24f);});
        // The plate: clear in the middle. There are stars under it as well.
        string[] ice={"121c48","1e3470","2f5494","4a7ab8","74a6d6","a8d2ee"};
        uint[] plate=Array.ConvertAll(ice,Canvas.Bits);
        uint star=Canvas.Bits("b9c4ff"),night=Canvas.Bits("0f1642"),dusk=Canvas.Bits("17225a");
        const int West=L-8,span=R+8-West;
        // What only changes from column to column: the bend of the waves, the way to the middle, and the reflections of what hangs above.
        float[] bend=new float[span],aside=new float[span],hung=new float[span];
        for(int i=0;i<span;i++){
            int x=West+i;
            bend[i]=MathF.Sin(x*.027f)*2.4f;aside[i]=(x-240)*(x-240)/52000f;
            foreach(int h in new[]{88,392,240}){float q=MathF.Abs(x-h)/16f;if(q<1)hung[i]=(1-q)*.7f;}
        }
        Parallel.For(Edge-4,Arena.Bottom+9,[MethodImpl(MethodImplOptions.AggressiveOptimization)](y)=>{
            float sway=MathF.Sin(y*.05f)*2.1f,down=(y-160)*(y-160)/13000f,shine=MathF.Sin(y*.5f)*.3f+.7f;
            float Wave(int x)=>MathF.Sin(x*.034f+sway)+MathF.Sin(y*.061f+bend[x-West])*.8f;
            float Light(int x,float n)
            {
                float d=aside[x-West]+down;
                return 2.1f+n*.45f+Math.Max(0,1-d)*1.1f-(d>1?(d-1)*.7f:0)+(((x&1)*2+(y&1)*3)&3)*.25f-.37f+hung[x-West]*shine;
            }
            var row=sky.AsSpan((y-View.Top)*View.Width,View.Width);
            Span<int> level=stackalloc int[Vector<int>.Count],hole=stackalloc int[Vector<int>.Count];
            var one=Vector<float>.One;
            for(int i=0;i<span;i+=level.Length){
                int k0=Math.Min(i,span-level.Length),from=West+k0;
                var xs=Vector.ConvertToSingle(new Vector<int>(from))+Waves.Steps;
                var n=Waves.Sine(xs*.034f+new Vector<float>(sway))+Waves.Sine(new Vector<float>(y*.061f)+new Vector<float>(bend,k0))*.8f;
                var d=new Vector<float>(aside,k0)+new Vector<float>(down);
                var light=new Vector<float>(2.1f)+n*.45f+Vector.Max(Vector<float>.Zero,one-d)*1.1f-Vector.Max(Vector<float>.Zero,d-one)*.7f+Dither(from,y)*.25f-new Vector<float>(.37f)+new Vector<float>(hung,k0)*shine;
                Levels(light,5,level);
                Vector.LessThan(n,new Vector<float>(-1.15f)).CopyTo(hole);
                bool close=Close(light) || Vector.LessThanAny(Vector.Abs(n+new Vector<float>(1.15f)),new Vector<float>(1e-4f));
                for(int k=0;k<level.Length;k++){
                    int x=from+k;
                    if(!Floor(x,y))continue;
                    if(close){float wave=Wave(x);level[k]=Math.Clamp((int)Light(x,wave),0,5);hole[k]=wave<-1.15f?-1:0;}
                    row[x-View.Left]=hole[k]==0?plate[level[k]]:(x*11+y*17)%37==0?star:(((x&1)*2+(y&1)*3)&3)<2?night:dusk;
                }
            }
        });
        // Old cracks run from the pegs to the middle, and white frost lies on the rim.
        for(int i=0;i<17;i++){
            float x=random.Next(L+30,R-30),y=random.Next(Edge+20,Arena.Bottom-16),a=(float)random.NextDouble()*MathF.Tau;
            for(int k=0;k<26;k++){if(k%6==0)a+=((float)random.NextDouble()-.5f)*1.5f;x+=MathF.Cos(a)*2;y+=MathF.Sin(a)*1.3f;if(!Floor((int)x,(int)y+3))break;b.Box((int)x,(int)y,2,1,"d6f0fc");b.Box((int)x,(int)y+1,2,1,"1e3470");}
        }
        for(int x=L-8;x<R+8;x++)for(int y=Edge-5;y<=Arena.Bottom+8;y++){
            if(!Floor(x,y))continue;
            // Far from every side there is nothing to draw.
            if(x>L+4 && x<R-4 && y==Edge+8)y=Arena.Bottom;
            if(!Floor(x,y-1)||!Floor(x-1,y))b.Box(x,y,1,1,"ffffff");
            else if(!Floor(x,y-3)||!Floor(x-3,y)||!Floor(x+3,y))b.Box(x,y,1,1,(x+y&1)==0?"d6f0fc":"a8d2ee");
            // The broken side of the plate is blue and thick.
            if(!Floor(x,y+1) && !(y>Arena.Bottom && x is >198 and <282))for(int k=1;k<10+(x*7%5);k++)b.Box(x,y+k,1,1,k==1?"d6f0fc":k<4?"4a7ab8":k<7?"2f5494":"1e3470");
        }
        for(int i=0;i<150;i++){int x=random.Next(L+4,R-6),y=random.Next(Edge+8,Arena.Bottom-2);b.Box(x,y,random.Next(1,4),1,i%3==0?"ffffff":"a8d2ee");}
        foreach(var (x,y,w,h,l,k) in new[]{(-30,86,15f,92f,-.06f,0),(6,80,10f,58f,.1f,1),(-46,150,12f,66f,-.12f,1),(-34,214,14f,78f,-.05f,0),(-44,286,13f,58f,-.1f,1),(510,86,15f,96f,.06f,0),(474,80,10f,54f,-.1f,1),(528,150,12f,64f,.12f,1),(516,216,14f,80f,.05f,0),(526,288,13f,56f,.1f,1),(150,80,7f,34f,-.12f,1),(330,80,7f,38f,.12f,1),(60,79,6f,26f,.05f,0),(420,79,6f,24f,-.05f,0)})
            Grow(x,y,w,h,l,k==0?Bestiary.StarGlass:Bestiary.Lilac);
        // Snow under the crystals.
        foreach(var (x,y,w) in new[]{(6,84,26),(474,84,26),(150,83,17),(330,83,17),(60,82,14),(420,82,14)}){b.Oval(x,y+2,w,4,"4a7ab8");b.Oval(x-1,y,w-1,3,"d6f0fc");b.Oval(x-3,y-1,w-6,2,"ffffff");}
    }
}
