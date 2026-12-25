using Godot;
using System;
using V=System.Numerics.Vector2;

// The Iron Colossus: a machine that nobody ordered, built around a small sun that looks back.
static partial class Bestiary
{
    internal const string Cast="14111d 2a2736 4d4a5a 827f88 c6bfb8",Copper="24101a 552a2a 945236 cf8a4e f9d296",Coal="08070d 13111b 211f2c 35323f 544f5a",
        Hot="4a1420 a5321c ee7a22 ffc25a fff4c8",ColdCopper="17141f 332a35 5b4a4c 86706a b3a18f";
    // Riveted plates: seams run around the boiler and along it.
    static int Plates(float u,float v)
    {
        float wide=MathF.Sqrt(Math.Max(.05f,1-v*v)),m=u/wide;
        float seam=MathF.Abs(MathF.IEEERemainder(m*2.6f+.5f,1)),band=MathF.Abs(MathF.IEEERemainder(v*2.4f+.5f,1));
        if(band<.045f || seam<.03f)return -2;
        if(band<.1f && v>0 || seam<.07f)return 1;
        // A rivet at each corner, and streaks of soot under it.
        if(band<.17f && MathF.Abs(MathF.IEEERemainder(m*7.8f,1))<.13f)return 2;
        return MathF.Sin(m*31+MathF.Sin(v*9))>.93f?-1:0;
    }
    static int Hoops(float u,float v)=>MathF.Abs(MathF.IEEERemainder(u*5,1))<.13f?-2:MathF.Abs(MathF.IEEERemainder(u*5,1))<.24f?1:0;
    /// <param name="harm">0 whole, 3 nearly broken.</param>
    /// <param name="lamps">How many of the 20 lamps burn.</param>
    internal static void Colossus(Clay c,int beat,int harm,int lamps,bool arm,bool dead)
    {
        string skin=dead?ColdCopper:Copper;float b=dead?3:MathF.Sin(beat*MathF.Tau/8)*.8f;
        // Two stacks behind the back.
        for(int d=-1;d<=1;d+=2){
            c.Tube(Cast,Hoops,d*40,-88+b,10,d*45,-124+b,8.5f);
            c.Ball(d*45,-125+b,12,4,Cast);c.Ball(d*45,-126+b,9,2.6f,dead?Coal:Hot,0,(u,v)=>-1);
        }
        // Pipes bend from the back into the hips.
        for(int d=-1;d<=1;d+=2){
            c.Tube(skin,Hoops,d*50,-88+b,4.5f,d*71,-76+b,4.5f,d*67,-48+b,4.5f,d*40,-34+b,4.5f);
            c.Ball(d*70,-74+b,6,6,Cast);c.Ball(d*66,-49+b,6,6,Cast);
        }
        // Legs like bridge pillars. They have not moved for a long time.
        for(int d=-1;d<=1;d+=2){
            c.Tube(Cast,d*17,-34,3,d*21,-5,3);
            c.Tube(skin,Hoops,d*27,-38+b,14,d*31,-20,12.5f,d*33,-6,15);
            c.Ball(d*34,-2,21,8.5f,Cast,0,null,.75f);
            c.Ball(d*30,-20,11,8,Cast);c.Ball(d*30,-20,4,3.4f,skin);
            for(int i=-2;i<=2;i++)c.Dot(d*34+i*7,1-Math.Abs(i),2,2,"c6bfb8");
        }
        c.Plate(Cast,1,(u,v)=>(int)MathF.Floor(v)%6==0?-1:0,-22,-40+b,22,-40+b,16,-21,-16,-21);
        for(int i=-2;i<=2;i++)c.Plate(Coal,1,i*6-2,-35+b,i*6+2,-35+b,i*6+2,-25,i*6-2,-25);
        // The boiler.
        c.Ball(0,-74+b,63,43,skin,0,Plates);
        c.Ball(0,-41+b,34,8,Cast,0,Hoops);
        // Patches of old mending. Somebody took care of it once.
        c.Plate(ColdCopper,2,-54,-88+b,-40,-95+b,-36,-84+b,-49,-77+b);c.Plate(ColdCopper,2,41,-59+b,53,-66+b,51,-54+b,43,-51+b);
        foreach(var (x,y) in new[]{(-52,-87),(-41,-93),(-38,-85),(-48,-79),(43,-59),(51,-64),(49,-55)})c.Dot(x,y+b,1,1,"f9d296");
        // A head too small for the body. The slit is only a lamp.
        c.Tube(Cast,0,-104+b,9,0,-116+b,8);
        c.Ball(0,-121+b,19,13,Cast,0,(u,v)=>MathF.Abs(u)<.04f?1:MathF.Abs(MathF.Abs(u)-.62f)<.05f?-1:0);
        c.Plate(Coal,0,-13,-124+b,13,-124+b,11,-118+b,-11,-118+b);
        if(!dead){c.Dot(-10,-122+b,21,3,"ee7a22");c.Dot(-9,-122+b,19,2,"ffc25a");c.Dot(-7,-122+b,9,1,"fff4c8");}
        for(int i=-3;i<=3;i++)c.Dot(i*3,-115+b,1,4,"14111d");
        c.Plate(Cast,2,-3,-134+b,3,-134+b,2,-131+b,-2,-131+b);
        for(int d=-1;d<=1;d+=2){c.Ball(d*20,-120+b,4,6,skin);c.Ball(d*21,-120+b,2,3,Cast);}
        // The ring that holds the sun.
        c.Ball(0,-72+b,38,36,Cast);
        c.Ball(0,-72+b,33,31.5f,skin);
        c.Ball(0,-72+b,28,27,Coal,0,(u,v)=>-1);
        for(int i=0;i<20;i++){
            float a=i*MathF.Tau/20-MathF.PI/2;int x=(int)MathF.Round(MathF.Cos(a)*35),y=(int)MathF.Round(-72+b+MathF.Sin(a)*33.6f);
            bool lit=i<lamps && !dead;
            c.Dot(x-1,y-2,3,5,"14111d");c.Dot(x-2,y-1,5,3,"14111d");c.Dot(x-1,y-1,3,3,lit?"ffc25a":"35323f");c.Dot(x-1,y-1,lit?2:1,lit?2:1,lit?"fff4c8":"827f88");
        }
        // Shoulders.
        for(int d=-1;d<=1;d+=2){
            c.Ball(d*62,-96+b,23,18,skin,0,(u,v)=>v>.46f && v<.56f?-2:v>.56f && v<.64f?1:0);
            c.Ball(d*64,-90+b,13,12,Cast);
            if(d>0 && !arm){c.Ball(66,-87+b,9,9,Coal);for(int i=0;i<5;i++)c.Line(66,-87+b,60+i*4,-74+b+i%2*4,i%2==0?"cf8a4e":"827f88");}
            else c.Ball(d*65,-89+b,6,6,skin);
            for(int i=0;i<4;i++)c.Dot(d*62-12+i*8,-109+b+MathF.Abs(i-1.5f)*2,2,1,"f9d296");
        }
        if(harm>0){Crack(-30,-104,-38,-92,-33,-84,-41,-74);}
        if(harm>1){Crack(33,-103,40,-92,36,-83,44,-73);Crack(-24,-50,-33,-46,-38,-52,-46,-50);}
        if(harm>2){Crack(20,-48,30,-46,34,-54,42,-52);Crack(-6,-114,-2,-109,-7,-104,-4,-100);Crack(-40,-60,-49,-64,-52,-58,-56,-62);}

        void Crack(params float[] p)
        {
            for(int i=0;i+3<p.Length;i+=2){
                c.Line(p[i]+1,p[i+1]+1+b,p[i+2]+1,p[i+3]+1+b,"24101a");c.Line(p[i]-1,p[i+1]+b,p[i+2]-1,p[i+3]+b,"24101a");
                c.Line(p[i],p[i+1]+b,p[i+2],p[i+3]+b,dead?"08070d":i==2?"fff4c8":"ffc25a");
            }
        }
    }
    /// <summary>A block of iron as heavy as a cart.</summary>
    internal static void Hammer(Clay c)
    {
        c.Ball(0,-30,11,8,Cast);
        c.Plate(Cast,2,(u,v)=>(int)(MathF.Abs(u)+40)%13==0?-1:v>-9?-1:0,-27,-27,27,-27,29,-23,29,-4,25,1,-25,1,-29,-4,-29,-23);
        c.Plate(Cast,3,-27,-28,27,-28,24,-33,-24,-33);
        for(int d=-1;d<=1;d+=2){c.Plate(Copper,2,d*21,-31,d*13,-31,d*13,1,d*21,1);for(int i=0;i<4;i++)c.Dot(d*17-1,-26+i*7,2,2,"f9d296");}
        c.Ball(0,-13,8,8,Copper);c.Ball(0,-13,4.6f,4.6f,Coal);c.Dot(-2,-15,2,2,"827f88");
        c.Line(-9,-26,-4,-20,"14111d");c.Line(5,-24,10,-27,"14111d");c.Line(-25,-24,-14,-24,"c6bfb8");
    }
    /// <param name="open">0 shut, 3 wide.</param>
    internal static void Claw(Clay c,int open)
    {
        float w=open*4f;
        c.Ball(0,-34,11,9,Cast);c.Ball(0,-34,5,4.4f,Copper);
        for(int d=-1;d<=1;d+=2){
            c.Tube(Cast,Hoops,d*5,-31,5.6f,d*(11+w),-20,5.4f,d*(9+w*.9f),-9,4);
            c.Ball(d*(11+w),-20,5,5,Copper);
            c.Spike(Cast,d*(9+w*.9f),-10,d>0?1.9f+open*.05f:1.24f-open*.05f,15,8,3);
            c.Dot(d*(11+w)-1,-21,2,2,"14111d");
        }
    }
    /// <summary>One segment of an arm that can be as long as it needs.</summary>
    internal static void Segment(Clay c,bool joint)
    {
        if(joint){c.Ball(0,0,10,10,Copper);c.Ball(0,0,5,5,Cast);c.Dot(-1,-1,2,2,"14111d");return;}
        c.Ball(0,0,7.6f,7.6f,Cast,0,(u,v)=>v>.3f?-1:0);c.Ball(0,-1,4.6f,4.4f,Cast);
    }
    /// <summary>The arm that fell off walks on its fingers.</summary>
    internal static void Severed(Clay c,int walk,int rear,bool turned,bool dead)
    {
        float s=dead?0:MathF.Sin(walk*MathF.Tau/8);
        if(turned){
            c.Tube(Cast,Hoops,-3,-5,6,-15,-5,6,-29,-6,6.6f);c.Ball(-30,-6,6,7,Hot);
            c.Ball(4,-7,10,8,Cast);
            for(int i=0;i<4;i++){float w=MathF.Sin(walk*MathF.Tau/8+i*1.7f)*3;c.Tube(Cast,i*5-3,-11,3,i*6-4+w,-19,2.6f,i*6-2-w,-25,1.8f);c.Ball(i*6-4+w,-19,2.8f,2.8f,Copper);}
            return;
        }
        float up=rear*4;
        for(int i=0;i<2;i++)Finger(i,1);
        c.Tube(Cast,Hoops,0,-15-up,7,-13,-22-up*.4f,6,-27,-27+s,7);
        c.Ball(-13,-22-up*.4f,6,6,Copper);
        c.Ball(-29,-28+s,6.4f,8,dead?Coal:Hot);c.Ball(-29,-28+s,3,4,dead?Coal:"a5321c ee7a22 ffc25a fff4c8 ffffff");
        c.Ball(4,-14-up,11,8,Cast,-.2f);c.Ball(1,-16-up,5,3.4f,Copper);
        for(int i=2;i<4;i++)Finger(i,0);
        void Finger(int i,int far)
        {
            float w=dead?0:MathF.Sin(walk*MathF.Tau/8+i*2.1f)*3.4f,x=i switch{0=>1,1=>12,2=>6,_=>15},lift=Math.Max(0,w)*.8f+up*(i%2==1?1.2f:.4f);
            c.Tube(Cast,x-3,-13-up,3.4f,x+3+w,-13-lift,3,x+4+w,-lift+far*-2,2.2f);c.Ball(x+3+w,-13-lift,3.2f,3.2f,Copper);
        }
    }
}

public partial class Room
{
    void DrawColossus(IronColossus machine)
    {
        bool gone=machine.Beaten;
        float after=machine.Past?99:machine.After;
        int beat=(int)(clock*3)&7,harm=gone?3:Math.Min(3,(int)((1-machine.Life/machine.FullLife)*4)),lamps=(int)MathF.Ceiling(machine.Life/machine.FullLife*20);
        bool cold=gone && after>1.5f,arm=machine.Arm==null;
        Slag();
        foreach(var blow in machine.Blows)Forged(blow);
        var shake=Shaken(machine.Body)-machine.Body.Enemy;
        if(gone && after<1.5f)shake+=new V((int)(clock*40)%2*2-1,0);
        int x=240+(int)shake.X,y=89;
        var hammer=machine.Blows.Find(b=>b.Kind=="hammer");
        var claw=machine.Blows.Find(b=>b.Kind=="claw");
        Sorted(84,()=>{
            frame.Contact(240,y,78,15,.6f);
            var model=Sculpt($"colossus{(cold?0:beat)}{harm}{lamps}{arm}{cold}",220,164,148,1,c=>Bestiary.Colossus(c,beat,harm,lamps,arm,cold));
            bool hurt=machine.Body.Flash>.09f;
            Lay(model,148,x,y,hurt);
            float b=cold?3:MathF.Sin(beat*MathF.Tau/8)*.8f;
            if(!hurt)Sun(machine,x,(int)MathF.Round(y-72+b),after);
            if(!cold)for(int d=-1;d<=1;d+=2)for(int i=0;i<6;i++){
                // Smoke and sparks leave the stacks.
                float t=(clock*.45f+i/6f+d*.07f)%1;int px=(int)(x+d*45+MathF.Sin(clock*2+i*2)*4*t+t*10),py=(int)(y-128-t*30),s=3+(int)(t*7);
                if(py>View.Top)frame.Glow(px,py,s+2,s,Canvas.Ink("8a5a50"),.5f*(1-t));
                if(i%2==0)Box(px+3,(int)(py-t*16),1,2,"ffc25a");
            }
        });
        // The arms reach across the whole room, joint by joint.
        V left=new(x-64,y-90),right=new(x+64,y-90);
        float sway=cold?0:MathF.Sin(clock*1.7f)*2;
        var rest=new V(148,y-6+(cold?6:sway));
        V hand=rest;float high=0;
        if(hammer!=null && !gone){
            float p=hammer.Progress;
            if(!hammer.Landed){
                // Up, a long look, and then down.
                float rise=Math.Clamp(p/.45f,0,1);rise=rise*rise*(3-2*rise);
                float drop=Math.Clamp((p-.9f)/.1f,0,1);
                hand=V.Lerp(V.Lerp(rest,new(hammer.At.X*.5f+rest.X*.5f,y-10),rise),hammer.At+new V(0,12),drop);
                high=rise*(1-drop*drop)*108;
            }else{
                float back=Math.Clamp((hammer.Age-.18f)/.3f,0,1);back=back*back*(3-2*back);
                hand=V.Lerp(hammer.At+new V(0,12),rest,back);high=MathF.Sin(back*MathF.PI)*26;
            }
        }
        Reach(left,hand,high,-1,34,()=>Lay(Sculpt("hammer",80,52,44,1,Bestiary.Hammer),44,(int)hand.X,(int)(hand.Y-high)),29);
        if(machine.Arm is {} crawler)Crawl(crawler,gone && after>9);
        else{
            var home=new V(334,y+4+(cold?4:-sway));var grab=home;int open=1;
            if(claw!=null && !gone){
                if(!claw.Landed){
                    // It opens and shuts twice. Then it comes.
                    float p=claw.Progress;open=p>.8f?3:(int)(p*10)%4 is 0 or 1?3:0;
                    grab=home+new V(0,-14*Math.Clamp((p-.5f)*3,0,1));
                    if(p<.8f && (int)(p*10)%4==2)frame.Glow((int)grab.X,(int)grab.Y-4,10,8,Canvas.Ink("fff4c8"),.5f);
                }else{
                    float t=claw.Age,go=t<.12f?t/.12f:Math.Clamp(1-(t-.2f)/.28f,0,1);open=t<.1f?3:0;
                    grab=V.Lerp(home,claw.To+new V(0,14),go);
                }
            }
            Reach(right,grab,0,1,38,()=>Lay(Sculpt("claw"+open,70,64,50,1,c=>Bestiary.Claw(c,open)),50,(int)grab.X,(int)grab.Y),17);
        }
        if(machine.State==IronColossus.Do.Lose && !gone && machine.T<.6f)nearer.Add(()=>{
            for(int i=0;i<16;i++){float a=i*2.4f,r=machine.T*(60+i%5*20);Box((int)(x+66+MathF.Cos(a)*r),(int)(y-88+MathF.Sin(a)*r+machine.T*machine.T*90),2,2,i%3==0?"fff4c8":"ee7a22");}
        });
        // Where it looks. The line and the glow on the floor say the same thing.
        bool looks=machine.State is IronColossus.Do.Look or IronColossus.Do.Open && !gone;
        if(looks || gone && after>2.2f){
            var from=new V(x,y-70);var to=gone?visit.Feet-new V(0,14):machine.Eye;float strong=gone?.35f:machine.State==IronColossus.Do.Look?1:machine.Part;
            if(!gone)frame.Glow((int)to.X,(int)to.Y,(int)(20+strong*14),(int)(12+strong*8),Canvas.Ink("ffc25a"),.3f+strong*.6f);
            nearer.Add(()=>{
                var way=to-from;int count=(int)(way.Length()/6);
                for(int i=5;i<count;i++){
                    float t=(i+(clock*3%1))/count;if(t>1)continue;
                    var p=from+way*t;int s=strong>.8f?2:1;
                    if(gone && i%3!=0)continue;
                    Box((int)p.X,(int)p.Y,s,s,i%3==0?"fff4c8":"ffc25a");
                }
                if(!gone && strong>.8f){int r=6+(int)(clock*12)%3;for(int i=0;i<8;i++){float a=i*MathF.Tau/8+clock*2;Box((int)(to.X+MathF.Cos(a)*r*1.6f),(int)(to.Y+MathF.Sin(a)*r),2,1,"fff4c8");}}
            });
        }
        if(machine.Dizzy>0)Stars(x,y-142,20);

        void Reach(V from,V to,float height,int d,float wrist,Action end,int girth)
        {
            frame.Contact((int)to.X,(int)to.Y,(int)(girth*(1-height/300)),(int)(girth*.36f),.5f-height/400);
            var tip=to-new V(0,height+wrist);var gap=tip-from;float long_=gap.Length();
            // The elbow stays outside while the arm is short.
            var elbow=(from+tip)/2+new V(d*Math.Max(0,30-long_*.1f),-Math.Min(24,long_*.12f)+(long_<90?8:0));
            Sorted(Math.Max(85,to.Y),()=>{
                var link=Sculpt("segment",26,26,13,1,c=>Bestiary.Segment(c,false));
                int count=Math.Max(4,(int)(long_/5.5f));
                for(int i=0;i<count;i++){
                    float t=i/(count-1f);var p=(1-t)*(1-t)*from+2*t*(1-t)*elbow+t*t*tip;
                    if(p.Y>View.Top-12)Lay(link,13,(int)p.X,(int)p.Y);
                }
                var mid=.25f*from+.5f*elbow+.25f*tip;
                var joint=Sculpt("joint",30,30,15,1,c=>Bestiary.Segment(c,true));
                Lay(joint,15,(int)mid.X,(int)mid.Y);
                end();
            });
        }
    }
    void Crawl(IronColossus.Crawler arm,bool dead)
    {
        int walk=(int)(arm.Travel*.5f+(arm.Rear>0?clock*14:arm.Turned>0?clock*9:0))&7,rear=arm.Rear<=0?0:arm.Rear>.7f?1:arm.Rear>.18f?2:0;
        float fall=arm.Fresh>.9f?(arm.Fresh-.9f)/.3f:0;
        Sorted(arm.At.Y,()=>{
            frame.Contact((int)arm.At.X,(int)arm.At.Y,20,6,.5f);
            Lay(Sculpt($"severed{walk}{rear}{arm.Turned>0}{dead}",90,64,54,arm.Side,c=>Bestiary.Severed(c,walk,rear,arm.Turned>0,dead)),54,(int)arm.At.X,(int)(arm.At.Y-fall*fall*86));
            if(!dead)for(int i=0;i<3;i++){float t=(clock*1.3f+i/3f)%1;Box((int)(arm.At.X-arm.Side*(29+t*5)),(int)(arm.At.Y-30-t*14),1,2,i==0?"fff4c8":"ee7a22");}
        });
    }
    /// <summary>The small sun: a boiling surface, an iris, and shutters for lids.</summary>
    void Sun(IronColossus machine,int cx,int cy,float after)
    {
        const int R=26;
        bool gone=machine.Beaten;float part=machine.Part;
        // How far the shutters stand open.
        float open=gone?after<1.5f?.2f+.2f*MathF.Abs(MathF.Sin(clock*17)):Math.Min(1,(after-1.5f)*.8f):machine.Dizzy>0?.3f:machine.State switch{
            IronColossus.Do.Wake=>.3f*part,IronColossus.Do.Open=>.34f+.66f*part*part,IronColossus.Do.Look=>1,
            // It has to blink: it is tired, and it can be hurt now.
            IronColossus.Do.Blink=>.52f+.1f*MathF.Sin(clock*5),_=>.34f};
        bool tired=!gone && (machine.State==IronColossus.Do.Blink || machine.Dizzy>0),calm=gone && after>1.5f;
        var gaze=(gone?visit.Feet-new V(0,14):machine.Eye)-new V(cx,cy);
        var look=V.Normalize(gaze+new V(0,.01f))*Math.Min(9,gaze.Length()*.06f);
        if(tired)look=new(MathF.Sin(clock*3)*3,5);
        string[] fire=tired?new[]{"7a2018","b8401c","e2702a","f39a48","ffc27a"}:calm?new[]{"a5501c","d8842c","f3b04a","ffd486","fff0c0"}:new[]{"b03a14","ee7a22","ffb23e","ffdc84","fff8dc"};
        for(int j=-R;j<=R;j++)for(int i=-R;i<=R;i++){
            float d=(i*i+j*j)/(float)(R*R);
            if(d>1)continue;
            float lid=R*MathF.Sqrt(Math.Max(0,1-i*i/(float)(R*R)))*open;
            int px=cx+i,py=cy+j;
            if(MathF.Abs(j)>lid){
                // Shutters of overlapping iron, bright along the lip.
                float edge=MathF.Abs(j)-lid;int slat=(int)(MathF.Abs(j)+i*i*.012f)%6;
                Box(px,py,1,1,edge<1.1f?"14111d":edge<2.2f?j<0?"c6bfb8":"827f88":slat==0?"14111d":slat==1?"827f88":j<0?"4d4a5a":"2a2736");
                continue;
            }
            float z=MathF.Sqrt(1-d);
            // The surface boils.
            float u=i/(z+.6f),v=j/(z+.6f);
            float boil=MathF.Sin(u*.42f+clock*1.3f+MathF.Sin(v*.35f+clock))+MathF.Sin(v*.5f-clock*1.1f+MathF.Sin(u*.3f)*1.6f);
            float level=1.3f+z*2.5f+boil*.42f+(((px&1)*2+(py&1)*3)&3)*.2f;
            string ink=fire[Math.Clamp((int)level,0,4)];
            float ex=i-look.X,ey=j-look.Y,r=MathF.Sqrt(ex*ex+ey*ey),a=MathF.Atan2(ey,ex);
            float size=tired?9:11;
            if(r<size){
                float ray=MathF.Sin(a*11+MathF.Sin(r*.8f));
                ink=r>size-1.4f?"5e1433":r>size-3?"a5321c":ray>.2f?"ee7a22":ray>-.5f?"cf5a1c":"8a2c18";
                // The pupil is a slit, and there are stars in it.
                float slit=(tired?4.6f:2.6f+MathF.Sin(clock*2)*.4f)*MathF.Sqrt(Math.Max(0,1-ey*ey/(size*size*.72f)));
                if(MathF.Abs(ex)<slit)ink=(i*7+j*13+400)%23==0?"b9c4ff":(i*5+j*11+400)%31==0?"ffffff":"0a0714";
                else if(MathF.Abs(ex)<slit+1)ink="ffc25a";
            }
            if(ex>-6 && ex<-3 && ey>-7 && ey<-4)ink="fffdf2";
            Box(px,py,1,1,ink);
        }
        float glow=calm?.35f:.25f+open*.55f;
        frame.Glow(cx,cy,(int)(46+open*22),(int)(42+open*18),Canvas.Ink(tired?"ee7a22":"ffc25a"),glow*(1+.08f*MathF.Sin(clock*9)));
        // The heat wakes the floor in front.
        frame.Glow(cx,cy+106,(int)(70+open*70),(int)(26+open*30),Canvas.Ink("ff9a48"),.12f+open*.22f);
        if(tired)for(int i=0;i<4;i++){float t=(clock*.9f+i/4f)%1;Box(cx-15+i*10,(int)(cy+18+t*22),1,3,"ffc25a");Box(cx-15+i*10,(int)(cy+21+t*22),1,1,"fff4c8");}
    }
    void Forged(Danger blow)
    {
        MarkGround(blow);
        float t=blow.Age;int x=(int)blow.At.X,y=(int)blow.At.Y;
        switch(blow.Kind){
            case "burn":
                if(!blow.Landed){frame.Glow(x,y,16,11,Canvas.Ink("ffc25a"),.6f*blow.Progress);break;}
                // The plates glow, and flames stand on them.
                float heat=Math.Clamp((blow.Live+.12f-t)*3,0,1);
                if(heat<=0)break;
                frame.Glow(x,y,24,17,Canvas.Ink("ff7a2a"),heat);
                for(int j=-(int)blow.Size;j<=blow.Size;j++)for(int i=-(int)blow.Size;i<=blow.Size;i++){
                    if(!blow.Holds(new(x+i,y+j)))continue;
                    float n=MathF.Sin(i*.6f+x)+MathF.Sin(j*.8f+y+i*.3f);
                    if(n>.7f)frame.Tint(x+i,y+j,Canvas.Ink(n>1.5f?"fff4c8":"ffa53c"),heat*.8f);
                }
                Sorted(y+4,()=>{
                    for(int i=0;i<5;i++){
                        int fx=x-11+i*5+(x+i)%3,fy=y-6+(i*5+x)%12,h=(int)((7+(i*3+y)%6+MathF.Sin(clock*15+i*2)*2)*heat);
                        for(int k=0;k<h;k++){int w=Math.Max(1,(int)((1-k/(float)h)*5));int dx=(int)(MathF.Sin(clock*12+k*.5f+i)*k*.16f);Box(fx+dx-w/2,fy-k,w,1,k<h*.35f?"fff4c8":k<h*.65f?"ffc25a":"ee7a22");}
                    }
                });
                break;
            case "hammer":
                if(!blow.Landed){
                    // The shadow grows while the hammer hangs above.
                    float s=blow.Size*(.25f+.6f*blow.Progress);
                    for(int j=(int)-s;j<=s;j++)for(int i=(int)-s;i<=s;i++)if(i*i/(s*s)+j*j/(s*s*.4f)<1)frame.Tint(x+i,y+j,Canvas.Ink("0a0714"),.25f+.3f*blow.Progress);
                }else if(t<.5f){
                    for(int i=0;i<14;i++){
                        float a=i*MathF.Tau/14+.2f;var d=new V(MathF.Cos(a),MathF.Sin(a)*.8f);float r=14+i*5%17;
                        Streak(x+d.X*8,y+d.Y*8,x+d.X*(r+12),y+d.Y*(r+12),1,"0a0714");
                    }
                    nearer.Add(()=>{
                        for(int i=0;i<34;i++){
                            float a=i*2.399f,r=10+t*(110+i%6*22);int px=(int)(x+MathF.Cos(a)*r),py=(int)(y+MathF.Sin(a)*r*.7f-MathF.Sin(Math.Min(1,t*2.4f)*MathF.PI)*(8+i%5*5));
                            int s=t<.25f?3:2;if(i%3==0)Box(px,py,s,s,"827f88");else if(i%3==1)Box(px,py,s,1,"ffc25a");else Box(px,py,2,2,"4d4a5a");
                        }
                    });
                }
                break;
            case "slap" when blow.Landed && t<.25f:
                for(int i=0;i<10;i++){float a=i*MathF.Tau/10;Streak(x+MathF.Cos(a)*(8+t*30),y+MathF.Sin(a)*(5+t*20),x+MathF.Cos(a)*(13+t*40),y+MathF.Sin(a)*(8+t*28),1,"ffc25a");}
                break;
            case "claw" when blow.Landed && t<.3f:
                var way=V.Normalize(blow.To-blow.At);var side=new V(-way.Y,way.X);float length=(blow.To-blow.At).Length();
                for(int k=-1;k<=1;k+=2)for(float q=20;q<length;q+=7){var p=blow.At+way*q+side*k*7;Streak(p.X,p.Y,p.X+way.X*4,p.Y+way.Y*4,1,(int)q%3==0?"fff4c8":"ee7a22");}
                break;
        }
    }

    static readonly int[] SlagRuns={26,454};
    const int SlagBar=12;
    /// <summary>Hot cores float down the two channels, one pixel at a time.</summary>
    void Slag()
    {
        const int foot=76,run=204;
        int moved=(int)(clock/.15f);
        for(int side=0;side<2;side++)for(int i=0;i<6;i++){
            int at=(moved+i*34+side*17+i*i*5)%run,x=SlagRuns[side]-3+(i*5+side*2)%5;
            for(int j=0;j<3;j++){
                int y=foot+at+j;
                // The bars lie over the melt.
                if((y-foot)%SlagBar<4 || y>Arena.Bottom+1)continue;
                Box(x+(j==1?0:1),y,j==1?3:1,1,j==1?"e8701e":"b8431a");
                if(j==1)Box(x+1,y,1,1,"ffa53c");
            }
        }
    }

    // The deepest room of the works. The furnaces burn, and there is nobody who feeds them.
    static void SunForge(Brush b)
    {
        const int L=Arena.Left,T=Arena.Top,R=Arena.Right,Foot=76;
        var random=new Random(9);
        string[] brick={"1a1119","2a1920","3f242a","5a3432","7a4a3c"};
        for(int y=-45;y<Foot;y++)for(int x=L;x<R;x++){
            int row=(y+90)/9,off=row%2*9,col=(x+90+off)/18;bool joint=(y+90)%9==0||(x+90+off)%18==0;
            // Heat from the four furnaces climbs the bricks.
            float heat=0;foreach(int f in new[]{28,100,380,452}){float dx=(x-f)/34f,dy=(y-46)/40f;heat+=MathF.Max(0,1-dx*dx-dy*dy)*1.9f;}
            float light=1.1f+(row*7+col*5)%5*.13f+heat+(((x&1)*2+(y&1)*3)&3)*.24f-(y<-20?.6f:0);
            b.Box(x,y,1,1,joint?light>2.4f?"3f1c20":"120b12":brick[Math.Clamp((int)light,0,4)]);
        }
        // Great wheels stand still behind the machine.
        void Wheel(float cx,float cy,float r,int teeth,string rim,string face,string dark)
        {
            for(int y=(int)(cy-r-6);y<=cy+r+6;y++)for(int x=(int)(cx-r-6);x<=cx+r+6;x++){
                if(y<-45||y>=Foot||x<L||x>=R)continue;
                float d=MathF.Sqrt((x-cx)*(x-cx)+(y-cy)*(y-cy)),a=MathF.Atan2(y-cy,x-cx);
                float edge=r+(MathF.Cos(a*teeth)>.1f?5:0);
                if(d>edge)continue;
                bool spoke=MathF.Abs(MathF.Sin(a*3))<4.5f/Math.Max(1,d);
                if(d<r-9 && d>r*.3f && !spoke)continue;
                float light=(cx-x+cy-y)/r;
                b.Box(x,y,1,1,d>edge-1.3f?light>.2f?rim:dark:d>r-9&&d<r-7.6f?dark:light>.5f?rim:face);
            }
            b.Oval(cx,cy,r*.16f,r*.16f,dark);b.Oval(cx-1,cy-1,r*.1f,r*.1f,rim);
        }
        Wheel(168,-8,38,16,"6a4a48","3a2a34","170f18");Wheel(318,2,31,14,"6a4a48","3a2a34","170f18");Wheel(212,-34,22,11,"5a4044","30222c","140d15");
        // Pipes with collars.
        void Pipe(int x,int y,int w,int h)
        {
            bool up=h>w;
            for(int j=0;j<h;j++)for(int i=0;i<w;i++){
                int k=up?i:j,n=up?w:h;float t=k/(float)(n-1);bool collar=(up?j:i)%34 is >=0 and <4;
                string ink=t<.12f?"552a2a":t<.3f?"cf8a4e":t<.42f?"f0b878":t<.68f?"945236":"552a2a";
                if(collar)ink=t<.12f?"2a2736":t<.4f?"c6bfb8":t<.7f?"827f88":"4d4a5a";
                if(t>=.93f)ink="24101a";
                b.Box(x+i,y+j,1,1,ink);
            }
        }
        Pipe(L,-38,512,9);Pipe(L,-24,150,6);Pipe(362,-24,134,6);Pipe(62,-24,9,100);Pipe(410,-24,9,100);Pipe(134,-29,7,105);Pipe(339,-29,7,105);
        // Four furnaces. Each mouth has teeth.
        foreach(int f in new[]{28,100,380,452})b.Set(f,Foot,76,84,c=>{
            c.Plate(Bestiary.CastRamp,1,-30,0,30,0,30,-52,22,-64,-22,-64,-30,-52);
            c.Plate(Bestiary.CopperRamp,2,-33,-50,33,-50,33,-56,-33,-56);
            c.Ball(0,-26,23,22,Bestiary.CastRamp);
            c.Ball(0,-25,18,17,"5e1433 a5321c ee7a22 ffc25a fff4c8",0,(u,v)=>v>.25f?1:v<-.5f?-2:MathF.Sin(u*9)>.4f?-1:0);
            for(int i=-3;i<=3;i++)c.Plate(Bestiary.CastRamp,1,i*5-1.5f,-44+Math.Abs(i)*2,i*5+1.5f,-44+Math.Abs(i)*2,i*5+1,-10-Math.Abs(i)*2,i*5-1,-10-Math.Abs(i)*2);
            c.Plate(Bestiary.CastRamp,2,-27,0,27,0,24,-5,-24,-5);
            for(int i=0;i<6;i++)c.Dot(-27+i*11,-53,2,2,"f9d296");
        },30);
        foreach(int f in new[]{28,100,380,452})b.Sheet.Glow(f,50,44,40,Canvas.Ink("ff8a3a"),.7f);
        // Chains hang from the dark.
        foreach(var (cx,cy) in new[]{(52,34),(76,8),(126,20),(354,14),(404,30),(430,4),(286,-22)}){
            for(int y=-45;y<cy;y+=6){b.Box(cx,y,1,5,"0f0b13");b.Box(cx+3,y,1,5,"0f0b13");b.Box(cx+1,y,2,1,"827f88");b.Box(cx+1,y+4,2,1,"4d4a5a");b.Box(cx+1,y+5,2,2,"4d4a5a");}
            b.Line(cx+1,cy,cx-3,cy+5,2,"827f88");b.Line(cx-3,cy+5,cx+2,cy+9,2,"4d4a5a");b.Line(cx+2,cy+9,cx+5,cy+5,2,"827f88");
        }
        // Floor plates, each one worn in its own way.
        string[] iron={"17141d","242029","332c34","463b3f","60504a"};
        for(int y=Foot;y<=Arena.Bottom+2;y++)for(int x=L;x<R;x++){
            int col=(x+40)/40,row=(y-Foot)/34,u=(x+40)%40,v=(y-Foot)%34;
            float n=MathF.Sin(x*.05f+MathF.Sin(y*.07f)*2)+MathF.Sin(y*.09f+x*.021f);
            float d=(x-240)*(x-240)/52000f+(y-130)*(y-130)/17000f;
            float light=1.75f+n*.2f+(col*3+row*5)%4*.16f+Math.Max(0,1-d)*.95f+(((x&1)*2+(y&1)*3)&3)*.24f-.36f;
            string ink=iron[Math.Clamp((int)light,0,4)];
            if(u==0||v==0)ink=(u<3||u>37)&&(v<3||v>31)?"0d0b12":iron[Math.Clamp((int)light-1,0,3)];else if(u==1||v==1)ink=iron[Math.Clamp((int)light+1,0,4)];
            // A raised pattern against slipping.
            else if((col+row)%3!=1 && u>5 && u<36 && v>5 && v<30 && ((x+y)%12==0 && (x-y+400)%12<5 || (x-y+400)%12==0 && (x+y)%12>6))ink=iron[Math.Clamp((int)light+1,0,4)];
            if((u is 3 or 4 or 37 or 38)&&(v is 3 or 4 or 31 or 32))ink=u is 3 or 37&&v is 3 or 31?"827f88":"120f17";
            b.Box(x,y,1,1,ink);
        }
        // Two channels are sunk into the floor. The melt lies deep down, under bars.
        foreach(int cx in SlagRuns){
            for(int y=Foot;y<=Arena.Bottom+2;y++)for(int i=-9;i<=9;i++){
                float flow=MathF.Sin(y*.09f+i*.35f)+MathF.Sin(y*.041f-i*.2f);int bar=(y-Foot)%SlagBar;
                string ink=i==-9?"9a969c":i==-8?"5a5662":i<-5?"17101a":i==-5?"2c1720":i<4?flow>1.35f?"a83a1c":flow>.1f?"862417":flow>-1.1f?"6c1c16":"4e1615":i==4?"54231e":i<7?"2e1a22":i==7?"3a3542":"1a1620";
                // The left wall keeps the light off the melt beside it.
                if(i==-4)ink="4e1615";
                if(Math.Abs(i)<8){if(bar==0)ink="6a6674";else if(bar==1)ink="3c3946";else if(bar is 2 or 3)ink=i is >-5 and <4?"3a1214":"110c14";}
                b.Box(cx+i,y,1,1,ink);
            }
            for(int y=Foot+10;y<Arena.Bottom;y+=26)b.Sheet.Glow(cx,y,24,18,Canvas.Ink("c8401c"),.16f);
        }
        // Slag, bolts and burnt lines where it has looked before.
        for(int i=0;i<5;i++){
            float x=random.Next(80,400),y=random.Next(110,250),a=(float)random.NextDouble()*6;
            for(int k=0;k<70;k++){a+=((float)random.NextDouble()-.5f)*.4f;x+=MathF.Cos(a)*2;y+=MathF.Sin(a)*1.4f;if(x<60||x>420||y<96||y>Arena.Bottom-8)break;for(int q=0;q<9;q++){int px=(int)(x+random.Next(-5,6)),py=(int)(y+random.Next(-3,4));if((px+py)%2==0)b.Box(px,py,1,1,q<5?"1c161d":"2a1c20");}if(k%9==0)b.Box((int)x,(int)y,2,1,"8a3a22");}
        }
        for(int i=0;i<90;i++){
            int x=random.Next(L+4,R-8),y=random.Next(Foot+4,Arena.Bottom-2);if(Math.Abs(x-26)<12||Math.Abs(x-454)<12)continue;
            int w=random.Next(1,4);b.Box(x,y+1,w+1,1,"0d0b12");b.Box(x,y,w,1,i%6==0?"cf8a4e":i%2==0?"827f88":"4d4a5a");
        }
        // Tongs, a cold ingot, a stool. One worker's place is still laid out.
        b.Set(66,246,54,40,c=>{c.Plate(Bestiary.CastRamp,2,-16,0,16,0,16,-8,-16,-8);c.Plate(Bestiary.CastRamp,3,-20,-8,20,-8,17,-14,-17,-14);c.Plate(Bestiary.CopperRamp,2,-7,-14,8,-14,6,-19,-5,-19);c.Line(-14,-15,-2,-24,"827f88");c.Line(-13,-16,-6,-24,"c6bfb8");},16);
        b.Set(420,250,40,40,c=>{for(int d=-1;d<=1;d+=2)c.Tube("1c1218 3a2424 5e3c30 8a5e42 bb8f62",d*4,-14,2,d*8,0,2);c.Ball(0,-15,11,4,"1c1218 3a2424 5e3c30 8a5e42 bb8f62");c.Ball(-2,-19,5,2.6f,"2a2736 6a5a5a a89888 d8ccb8 f6eedc");},10);
    }
}
static partial class Bestiary{internal const string CastRamp=Cast,CopperRamp=Copper;}
