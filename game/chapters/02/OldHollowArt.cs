using Godot;
using System;
using System.Collections.Generic;
using Vector3=Point3;
using V=System.Numerics.Vector2;

static partial class Bestiary
{
    internal const string Trunk="331d27 63392d 9a643f c8935a ebca8a",TrunkFar="22151f 432724 6d4431 96683f bd9058";
    /// <summary>A bent, hollow tree with a sewn mouth. Rank 0 is shut, 1 ajar, 2 open, 3 beaten.</summary>
    /// <remarks>The sewing root and the sweeping branch move freely, so <see cref="Room"/> draws them.</remarks>
    static void OldHollow(Clay c,Pose p)
    {
        bool beaten=p.Rank==3;
        float sway=p.Step,turn=p.Lift,open=p.Rank==0?0:p.Rank==1?.45f:1;
        float wind=p.Wind-.8f*p.Hit,bow=beaten?1:0;
        int Grown(float u,float v)=>Ridges(u,v);
        var hooks=new List<(float X,float Y,bool Far)>();
        int Shaded(float u,float v)=>Grown(u,v)-1;
        // A bare branch that kinks at every joint. Twigs leave on alternate sides.
        void Branch(float x,float y,float angle,float length,float thick,float bend,float beat,bool far,int twigs)
        {
            const int joints=6;
            var line=new float[(joints+1)*3];
            var forks=new List<Action>();
            for(int i=0;i<=joints;i++){
                float t=i/(float)joints;
                line[i*3]=x;line[i*3+1]=y;line[i*3+2]=Math.Max(.8f,thick*(1-t*.9f));
                angle+=bend/joints+(i%2==0?.26f:-.24f)+MathF.Sin(beat+t*3)*.035f;
                x+=MathF.Cos(angle)*length/joints;y+=MathF.Sin(angle)*length/joints;
                if(twigs>0 && i is 1 or 3 or 4){
                    float a=x,b=y,side=i==3?1:-1,way=angle+side*.8f,size=length*(.5f-i*.06f),thin=line[i*3+2]*.6f;
                    forks.Add(()=>Branch(a,b,way,size,thin,-side*.7f,beat+a,far,twigs-1));
                }
            }
            foreach(var fork in forks)fork();
            c.Tube(far?TrunkFar:Trunk,far?Shaded:Grown,line);
            Moss(c,line,(int)(length+thick*3),far);
            if(thick>4)foreach(int i in new[]{3,5})hooks.Add((line[i*3],line[i*3+1]+line[i*3+2]*.6f,far));
        }
        float lift=.12f*wind-.16f*bow;
        Branch(-8,-88,-2.35f-lift,74,6,-.1f,sway,true,2);
        Branch(14,-94,-.85f+lift,66,5.5f,.2f,turn,true,2);
        Branch(-18,-74,-2.85f-lift,122,9,.35f,turn,false,2);
        Branch(24,-84,-.38f+lift,116,8,-.1f,sway,false,2);
        Branch(0,-98,-1.75f,42,4.5f,.4f,sway+1,false,1);

        // What it has carved hangs in the branches. They all turn the same way.
        int number=0;
        foreach(var (x,y,far) in hooks){
            number++;
            if(Math.Abs(x)<30||y<-128)continue;
            Puppet(c,x,y,far?8+number%3*3:9+number*5%11,(number%2==0?sway:turn)*(far?.7f:1.2f),number,far);
        }
        // Roots grip the ground on both sides.
        for(int d=-1;d<=1;d+=2)for(int i=3;i>=0;i--)
            c.Tube(i>1?TrunkFar:Trunk,i>1?Shaded:Grown,d*(12+i*3),-16-i,9-i,d*(30+i*9),-9-i*2.4f,6.4f-i*.7f,d*(48+i*13),-7+i%2*3-i*1.6f,3.6f,d*(62+i*17),-1-i*3+i%2*4,1);
        // One heavy trunk. It leans left and then bends over its work.
        float hx=20+3*wind-6*bow+sway*.7f,hy=-96+20*bow+4*p.Hit+turn*.5f;
        int Furrow(float u,float v)
        {
            // Long furrows part around the knots and close again.
            float knot=MathF.Exp(-60*(u-.33f)*(u-.33f)-9*(v+.45f)*(v+.45f))+MathF.Exp(-70*(u-.62f)*(u-.62f)-9*(v-.3f)*(v-.3f));
            float k=(v*6.5f+MathF.Sin(u*9+v)*.55f+MathF.Sin(u*23+v*3)*.2f+knot*2.2f+40)%1;
            return k<.17f?-2:k<.34f?-1:k>.86f && u*31%3>1?1:0;
        }
        c.Tube(Trunk,Furrow,0,-15,31,-4,-32,29,-8,-54,25,-6,-74,20.5f,4,-88,17,hx-6,hy-2,15.5f,hx+4,hy+3,13.5f);
        c.Soft=true;
        for(int i=-3;i<=3;i++)c.Tube(Trunk,Grown,i*7,-19+Math.Abs(i)*2,6,i*12,-7,5,i*17,-2+(3-Math.Abs(i))*.8f,3.2f,i*24,3-Math.Abs(i)*.6f,1.1f);
        c.Ball(-26,-44,7,10,Trunk,.2f,Grown);c.Ball(17,-66,6,8,Trunk,-.3f,Grown);
        c.Soft=false;

        BarkFace(c,-25,-47,0);BarkFace(c,18,-66,1);BarkFace(c,23,-34,2);
        // Pale shelves of fungus, and moss between the roots.
        foreach(var (x,y,w) in new[]{(-29f,-27f,6f),(-31f,-22f,4.4f),(27f,-22f,5f),(-23f,-68f,4.4f),(-24f,-64f,3f)}){c.Ball(x,y,w,2.8f,"3a2c34 5e4a4c 8a6c5c b89670 dcc090",0,(u,v)=>v>.05f?-2:(int)((u+2)*5)%3==0?1:0,.45f);}
        for(int i=0;i<26;i++){float x=-64+i*5.1f+MathF.Sin(i*2.7f)*3,y=-4+MathF.Sin(i*1.9f)*3-MathF.Max(0,16-Math.Abs(x)*.35f)*.2f;if(Math.Abs(x+5)<18)continue;c.Dot(x,y,3,1,i%3==0?"a4ac62":"6f7c3e");c.Dot(x+1,y+1,2,1,"55602f");}
        // The door. It is the shape of a doorway in Willowbrook, cut into living wood.
        const float mid=-5,foot=-5,top=-62;
        float Half(float t)=>16.5f*(t>.62f?MathF.Sqrt(Math.Max(0,1-(t-.62f)*(t-.62f)/.1444f)):1);
        if(open>0){
            var frameRing=new List<float>();
            for(int i=0;i<=22;i++){
                // Up the left side, over the point and down the right side.
                float t=i<=11?i/11f:(22-i)/11f,x=mid+(i<=11?-1:1)*(Half(t)+1.5f)*(i==11?0:1);
                frameRing.Add(x);frameRing.Add(foot+(top-foot)*t);frameRing.Add(2.6f);
            }
            var inside=new List<float>();
            for(int i=0;i<=22;i++){float t=i<=11?i/11f:(22-i)/11f;inside.Add(mid+(i<=11?-1:1)*Half(t)*(i==11?0:1));inside.Add(foot+(top-foot)*t);}
            c.Plate("0a0610 0f0914 160d1b 1e1222 2a1a2a",1,(u,v)=>(v+u*.3f+200)%9<1&&Math.Abs(u-mid)>9?1:Math.Abs(u-mid)<8?-1:0,inside.ToArray());
            c.Tube(Carved,Turned,frameRing.ToArray());
            // Two leaves of bark fold back against the frame.
            for(int d=-1;d<=1;d+=2){
                float edge=mid+d*17,wide=open>.9f?6:-10;
                c.Plate(d<0?Trunk:TrunkFar,d<0?2:1,(u,v)=>(int)MathF.Floor(u*.6f+90)%2==0?-1:0,edge,foot+1,edge,top+20,edge+d*wide,top+26,edge+d*wide,foot+4);
            }
        }else{
            // Shut, the door is only a line that somebody could miss.
            float px=mid-Half(0),py=foot;
            for(int i=1;i<=22;i++){
                float t=i<=11?i/11f:(22-i)/11f,x=mid+(i<=11?-1:1)*Half(t)*(i==11?0:1),y=foot+(top-foot)*t;
                c.Line(px,py,x,y,"331d27");c.Line(px+1,py,x+1,y,i<=11?"63392d":"c8935a");px=x;py=y;
            }
            c.Line(mid,foot,mid,top,"331d27");c.Line(mid+1,foot,mid+1,top+3,"63392d");
            for(int i=0;i<4;i++)c.Line(mid-3,-15-i*12,mid+4,-17-i*12,"ebca8a");
        }

        // Two tall knotholes and a mouth that was sewn shut. The face looks down at the seam.
        float ex=hx-1,ey=hy-4;
        void Hole(float x,float y,float w,float h)
        {
            // Bark curls around the rim, thicker on the lit side.
            c.Soft=true;c.Ball(x-.7f,y,w+2.2f,h+2.2f,Trunk,.12f,(u,v)=>v<-.5f?1:0);c.Soft=false;
            c.Ball(x,y,w,h,"07040c 0a0610 0f0914 160d1b 24161f",.12f);
        }
        Hole(ex-6,ey+1,2.6f,beaten?1.4f:5.4f);Hole(ex+9,ey+2,2.1f,beaten?1.2f:4.8f);
        // Deep in the dark there are lights, as there are in the tear below.
        if(!beaten)for(int i=0;i<6;i++){bool one=i<3;float a=i*2.1f+.5f;if((p.Frame+i*3)%8<3)continue;c.Dot(ex+(one?-6:9)+MathF.Cos(a)*1.2f,ey+(one?1:2)+MathF.Sin(a)*3.4f,1,1,i%3==0?"8d86c8":"4e4878");}
        if(p.Wind>0||p.Hit>0){c.Dot(ex-6,ey+3,1,2,"fff3c8");c.Dot(ex+9,ey+4,1,2,"fff3c8");}
        // Heavy brows slope down at the outer ends. It has been sad for a very long time.
        c.Tube(Trunk,Grown,ex-13,ey-2,1.4f,ex-7,ey-7,2.4f,ex-1,ey-9,2);c.Tube(Trunk,Grown,ex+5,ey-8,1.8f,ex+10,ey-6,2.1f,ex+15,ey-1,1.1f);
        // Rot has run down from the holes.
        for(int i=0;i<3;i++){c.Line(ex-7+i,ey+6,ex-8+i,ey+9+i*3%5,"331d27");c.Line(ex+8+i,ey+6,ex+9+i,ey+9+i*2%4,"331d27");}
        float gape=p.Hit>0?4:2*p.Wind;
        c.Ball(ex+1,ey+15,5,6+gape,"07040c 0a0610 0f0914 160d1b 24161f",-.1f);
        for(int i=0;i<3;i++){
            // Each stitch is pulled at its own angle.
            float y=ey+11.5f+i*(3.6f+gape*.5f),skew=i==1?-1.5f:1;
            c.Line(ex-6,y+skew,ex+8,y-skew,"9a643f");c.Dot(ex-7,y+skew-1,2,2,"331d27");c.Dot(ex+8,y-skew-1,2,2,"331d27");
        }
        // The ends of the thread hang down from the mouth.
        for(int i=0;i<4;i++){float x=ex-7+(i%2)*15,y=ey+12+i*2.4f,l=9+i*5%7,q=(i%2==0?sway:turn)*1.1f;c.Line(x,y,x+q*.4f,y+l*.5f,"d8b45c");c.Line(x+q*.4f,y+l*.5f,x+q,y+l,"b8965a");}
        // Wrinkles in the wood around the face.
        foreach(int d in new[]{-1,1})for(int i=0;i<3;i++){float x=ex+1+d*(10+i*2.4f);c.Line(x,ey+7+i*2,x-d*2,ey+14+i*2,"63392d");c.Line(x-d,ey+7+i*2,x-d*3,ey+13+i*2,"c8935a");}
    }
}

public partial class Room
{
    static bool Late(float progress)=>progress>.75f;
    string Warning(float progress)=>Late(progress) && (int)(clock*16)%2==0?"fff6d0":"ffb754";

    /// <summary>The tear in the ground. Open runs from 0, a dark line, to 1, wide enough to fall into.</summary>
    void HollowTear(float open)
    {
        for(int x=26;x<=454;x++){
            float t=(x-44)/392f,end=Math.Clamp(Math.Min(x-26,454-x)/46f,0,1);
            float jag=MathF.Sin(x*.31f)*.5f+MathF.Sin(x*.83f+2)*.35f+MathF.Sin(x*.11f)*.6f;
            float half=(1.6f+8.5f*open)*end*(1+.38f*jag)+.4f;
            // Near its ends the tear breaks into short cracks.
            if(end<.35f && (x/7)%3==0)continue;
            int y=(int)MathF.Round(HollowSeam.At(t).Y+jag*1.6f),up=(int)half,down=(int)(half*.8f);
            Box(x,y-up-2,1,1,"1a1716");Box(x,y-up-1,1,1,"6a5a4a");
            Box(x,y-up,1,up+down+1,"050309");
            if(up>2)Box(x,y-up,1,2,"1d141c");
            Box(x,y+down+1,1,1,"231c1a");Box(x,y+down+2,1,1,"57493c");
            // Far below there are small lights. They are not a reflection.
            if(up>1 && x*37%23==0 && MathF.Sin(clock*1.3f+x)>-.4f)Box(x,y-up/2+x%3,1,1,x%2==0?"8d86c8":"b8b0a0");
        }
    }
    void HollowThrow(int x,int y,float age,int seed)
    {
        // Earth and dust leave the hole in short arcs.
        for(int i=0;i<9;i++){
            float a=(i*2.4f+seed)%MathF.Tau,far=5+i%4*4;
            Box(x+(int)(MathF.Cos(a)*far*age),y+(int)(MathF.Sin(a)*far*.45f*age-(8+i%3*7)*4*age*(1-age)),i%3==0?3:2,2,i%2==0?"7a6650":"4a3c32");
        }
    }
    /// <summary>One stitch: the dust before it, the loop as it comes up, and what is left when it is cut.</summary>
    void HollowStitch(HollowLoop loop)
    {
        int x=(int)MathF.Round(loop.At.X),y=(int)MathF.Round(loop.At.Y);
        float p=loop.Progress,reach=HollowSeam.Reach;
        if(loop.State==Stitch.Dust){
            for(int i=0;i<48;i++)if(i%4!=0){float a=i*MathF.Tau/48;Box(x+(int)(reach*MathF.Cos(a)),y+(int)(reach*.6f*MathF.Sin(a)),2,2,Warning(p));}
            // The ground swells and grains run off it.
            int rise=(int)(2+6*p);
            for(int j=0;j<=rise;j++){int w=(int)(13*MathF.Sqrt(1-j*j/(float)((rise+1)*(rise+1))));Box(x-w,y+2-j,w*2,1,j==rise?"d8c49a":j>rise/2?"a08662":"745e48");}
            for(int i=0;i<4;i++)Stroke(x,y,x+(int)(MathF.Cos(i*1.5f+.4f)*12*p),y+(int)(MathF.Sin(i*1.5f+.4f)*5*p),1,"16100f");
            for(int i=0;i<8;i++){float run=(clock*(1.4f+p)+i*.31f)%1;Box(x+(i%2*2-1)*(int)(4+13*run),y-(int)(6*run*(1-run)*4)+i%3,2,1,"d8c49a");}
            return;
        }
        int kind=loop.Flash>.09f?2:3;
        frame.Contact(x,y+4,13,5,.4f);
        if(loop.State==Stitch.Cut){
            // Two frayed ends. The thread has gone slack.
            Bone(5,true,new(x-9,y+5,2.6f),new(x-10,y-2,2.4f),new(x-7,y-6,1.6f));Bone(5,true,new(x+9,y+5,2.6f),new(x+11,y,2.4f),new(x+14,y-2,1.6f));
            foreach(var (u,v) in new[]{(-6,-8),(-4,-6),(-7,-9),(16,-4),(17,-2),(15,-5)})Box(x+u,y+v,2,1,"ebca8a");
            return;
        }
        float high=loop.State==Stitch.Rise?p<.5f?4+52*p:30-20*(p-.5f):loop.State==Stitch.Stuck?20+MathF.Sin(clock*26)*.8f:15,wide=loop.State==Stitch.Stuck?10:9;
        if(loop.State==Stitch.Rise)HollowThrow(x,y,p,x);
        if(loop.State==Stitch.Stuck)for(int i=0;i<30;i++){
            // The gold ring marks the time when the sword can cut it.
            float a=i*MathF.Tau/30+clock*.8f;
            Box(x+(int)(20*MathF.Cos(a))-1,y+3+(int)(9*MathF.Sin(a)),2,1,(i+(int)(clock*8))%4==0?"fffbe0":"ffd25e");
        }
        Box(x-(int)wide-4,y+4,8,2,"16100f");Box(x+(int)wide-4,y+4,8,2,"16100f");
        HollowLimb(kind,x/7,stackalloc Vector3[]{new(x-wide,y+5,3),new(x-wide+1,y-high*.62f,3.1f),new(x,y-high,3),new(x+wide-1,y-high*.62f,3),new(x+wide,y+5,2.8f)});
    }
    /// <summary>The one long root that sews. It leaves the trunk at the shoulder and ends in a needle.</summary>
    /// <param name="tip">Where the needle points on the ground.</param>
    /// <param name="height">How high the tip is above the ground. Below 0 it is in the ground.</param>
    void HollowNeedle(V body,V tip,float height,bool hurt=false)
    {
        bool left=tip.X<body.X-10;
        // It leaves the trunk on the side of its work and always swings clear of the face and the door.
        float d=left?-1:1,sx=body.X+d*20,sy=body.Y-(left?66:48),x=tip.X,y=tip.Y-Math.Max(0,height);
        float breath=MathF.Sin(clock*1.6f)*1.5f,far=d*Math.Max(d*(x-body.X),58),neck=y-27;
        int wood=hurt?2:3;
        frame.Contact((int)x,(int)tip.Y+2,(int)Math.Max(4,12-height*.12f),4,.4f);
        var shoulder=new V(body.X+far*.52f,sy-15-.04f*MathF.Abs(far)+breath*.6f);
        var knee=new V(body.X+far+d*8,Math.Min(sy-4,neck-14)+breath);
        HollowLimb(wood,1,stackalloc Vector3[]{new(sx-8*d,sy+5,9),new(shoulder.X,shoulder.Y,7.4f),new((shoulder.X*.4f+knee.X*.6f),(shoulder.Y+knee.Y)/2-7,6.2f),new(knee.X,knee.Y,5.6f),new((knee.X+x)/2+d*5,(knee.Y+neck)/2+4,4.4f),new(x+d*2,neck,3.3f)});
        // Old burls and a few hair roots.
        Bone(wood,false,new(knee.X+d*3,knee.Y,2),new(knee.X+d*12,knee.Y-5,1.4f),new(knee.X+d*17,knee.Y-3,.6f));
        Bone(wood,false,new(shoulder.X,shoulder.Y+5,2),new(shoulder.X+d*4,shoulder.Y+14,1.3f),new(shoulder.X+d*1,shoulder.Y+20,.6f));
        // Pale, smooth and far too straight for a root.
        float sunk=Math.Max(0,-height);
        Bone(4,false,new(x+d*2,neck,3),new(x+d,(neck+y)/2,2.2f),new(x,y-sunk*.2f,.7f));
        Box((int)(x+d*2)-1,(int)neck+3,2,4,"2a1a1c");
        // Four signs are cut into the needle. One is the shape of a door.
        for(int i=0;i<4;i++){float t=.28f+i*.13f;int u=(int)MathF.Round(x+d*(2-t*1.6f)),v=(int)(neck+(y-neck)*t);Box(u-1,v,i==1?1:2,1,"8a6a58");}
        for(int i=0;i<3;i++)Stroke((int)(x+d*2)-4,(int)neck-4+i*2,(int)(x+d*2)+4,(int)neck-5+i*2,1,i==1?"f2dc98":"9a7440");
        Stroke((int)(x+d*2)-3,(int)neck+1,(int)(x+d*2)+3,(int)neck,1,"d8b45c");
        // The thread trails behind it over the ground.
        float px=x+d*2,py=neck+5;
        for(int i=1;i<=34;i++){
            float t=i/34f,fall=Math.Min(1,t*2.6f),u=x+d*(2+t*70),v=neck+5+(tip.Y+6-neck-5)*fall*fall+(fall>=1?MathF.Sin(t*13+clock*1.2f)*4*t:0);
            Stroke((int)px,(int)py,(int)u,(int)v,1,i%5==0?"f2dc98":"b8965a");px=u;py=v;
        }
        if(height<0)for(int i=0;i<5;i++)Box((int)x-7+i*3,(int)tip.Y+1+i%2*2,3,2,i%2==0?"7a6650":"4a3c32");
    }
    /// <summary>The bent branch on the other side. Swing runs from -1, bent far back, to 1, across the hall.</summary>
    void HollowBranch(V body,V tip,float swing,bool hurt=false)
    {
        float back=Math.Max(0,-swing),sx=body.X-20,sy=body.Y-74;
        int wood=hurt?2:3;
        var end=new V(tip.X-26*back,tip.Y-46*back);
        bool low=end.Y>body.Y+20;
        if(low)frame.Contact((int)end.X,(int)end.Y+4,20,6,.35f);
        var elbow=new V(sx+(end.X-sx)*.5f-8-10*back,Math.Min(sy,end.Y)-6-14*back+MathF.Sin(clock*1.4f));
        var last=new V(sx+(end.X-sx)*.88f-6,(elbow.Y+end.Y)/2+(low?8:2));
        HollowLimb(wood,4,stackalloc Vector3[]{new(sx+10,sy+6,7.4f),new((sx+elbow.X)/2,(sy+elbow.Y)/2+3,6.6f),new(elbow.X,elbow.Y,5.4f),new((elbow.X+last.X)/2-3,(elbow.Y+last.Y)/2-4,4.8f),new(last.X,last.Y,4),new(end.X,end.Y-3,2.8f)});
        // Side twigs, and a rake of them at the end.
        Bone(wood,false,new(elbow.X,elbow.Y-2,2.8f),new(elbow.X-8,elbow.Y-13,2),new(elbow.X-5,elbow.Y-24,.7f));
        Bone(wood,false,new(last.X,last.Y,2.4f),new(last.X-13,last.Y+1,1.6f),new(last.X-21,last.Y+8,.6f));
        var way=V.Normalize(end-last+new V(.01f,0));
        for(int i=-2;i<=2;i++){
            float a=i*.42f,c=MathF.Cos(a),s=MathF.Sin(a),u=way.X*c-way.Y*s,v=way.X*s+way.Y*c,n=28-Math.Abs(i)*3-(i&1)*4;
            Bone(wood,false,new(end.X,end.Y-3,1.9f),new(end.X+u*n*.45f+s*4,end.Y-3+v*n*.4f-3,1.4f),new(end.X+u*n*.75f-s*3,end.Y-2+v*n*.6f,1),new(end.X+u*n,end.Y-1+v*n*.8f,.5f));
        }
    }
    /// <summary>Where the branch hangs when it does nothing.</summary>
    static readonly V branchRest=new(74,62);
    /// <summary>Small chips fall first. The rim is the exact ground that the splinters hurt.</summary>
    void HollowChips(V at,float radius,float progress)
    {
        int x=(int)at.X,y=(int)at.Y;
        for(int i=0;i<60;i++)if(i%4!=0){float a=i*MathF.Tau/60;Box(x+(int)(radius*MathF.Cos(a)),y+(int)(radius*.6f*MathF.Sin(a)),2,1,Warning(progress));}
        frame.Contact(x,y,(int)(radius*progress*.9f)+1,(int)(radius*progress*.5f)+1,.35f);
        for(int i=0;i<10;i++){
            float fall=(clock*1.7f+i*.37f)%1;
            int u=x+(int)((i*37%100/50f-1)*radius*.8f),v=y+(i%3-1)*4-(int)((1-fall)*70);
            Box(u,v,i%2==0?3:1,i%2==0?1:3,i%3==0?"f0c98f":"b0764a");
        }
    }
    /// <summary>The splinters themselves, for a moment after the warning.</summary>
    void HollowSplinters(V at,float radius,float age)
    {
        for(int i=0;i<13;i++){
            float a=i*2.4f,r=radius*.86f*MathF.Sqrt((i+.5f)/13);
            int x=(int)(at.X+MathF.Cos(a)*r),y=(int)(at.Y+MathF.Sin(a)*r*.6f),down=(int)(Math.Max(0,.3f-age)*180);
            float lean=(i%3-1)*4;
            Bone(4,false,new(x+lean,y-17-down,.8f),new(x+lean*.4f,y-8-down,2.2f),new(x,y-down,1.2f));
        }
    }

    readonly Outfit carver=new();
    readonly Dictionary<uint,Color> woodTones=new();
    static readonly string[] copyWood="24131a 4a2a26 7d4b34 b0764a d29f63 f0c98f".Split(' ');
    /// <summary>The wooden you. It wears what you wear and holds what you hold.</summary>
    /// <param name="mistakes">2 is a rough copy, 1 is better and 0 has none.</param>
    void HollowCopy(StreetRun run,Inventory gear,V at,int mistakes,bool hurt=false,float shown=1)
    {
        var picture=carver.Pose(run,gear,idle,jog,run.Clock);
        int ox=(int)MathF.Round(at.X)-Outfit.Width/2,oy=(int)MathF.Round(at.Y)-Outfit.Foot,mid=Outfit.Width/2;
        frame.Contact((int)at.X,(int)at.Y,11,4,.45f);
        const int neck=Outfit.Top+16;
        for(int y=0;y<Outfit.Height;y++){
            // A bad copy is stacked from blocks that do not quite line up. Its head sits crooked.
            int slip=mistakes<2?0:y<neck?2:(y/9)%3==0?-1:(y/9)%3==1?1:0;
            for(int x=0;x<Outfit.Width;x++){
                var ink=picture.GetPixel(x,y);
                if(ink.A<.5f)continue;
                float light=ink.R*.35f+ink.G*.45f+ink.B*.2f;
                int tone=light<.13f?0:light<.24f?1:light<.36f?2:light<.5f?3:light<.68f?4:5;
                if(tone>0){
                    // The grain gets finer with each try, and the last one has only the shape of you.
                    if(mistakes==2){tone=Math.Max(2,tone);if((x*2+y/5)%5==0)tone-=2;}
                    else if(mistakes==1 && (x*2+y/7)%7==0)tone--;
                    if(y>Outfit.Top+4 && y<neck-2 && mistakes==2 && Math.Abs(x-mid)<8)tone=Math.Max(3,tone);
                }
                // Fresh wood is paler than the ground, so that the copy stands out from it.
                if(tone>0){tone=Math.Min(5,tone+1);if(tone<3 && (picture.GetPixel(Math.Max(0,x-1),y).A<.5f || y>0 && picture.GetPixel(x,y-1).A<.5f))tone=4;}
                if(mistakes>0 && (y==neck || mistakes==2 && y==neck+15) && Math.Abs(x-mid)<9)tone=0;
                if(shown<1 && (x*7+y*13)%17/17f>shown)continue;
                frame.SetPixel(ox+x+slip,oy+y,hurt?new Color(1,.95f,.8f):Canvas.Ink(copyWood[Math.Clamp(tone,0,5)]));
            }
        }
        if(hurt || shown<1)return;
        int hx=ox+mid,hy=oy+Outfit.Top;
        if(mistakes==2){
            // Bark and a twig were left on. Pegs hold the knees and shoulders.
            Stroke(hx+4,hy+2,hx+8,hy-5,1,"7d4b34");Stroke(hx+7,hy-3,hx+11,hy-5,1,"7d4b34");Box(hx+10,hy-7,3,2,"7fa847");
            foreach(var (u,v) in new[]{(-6,21),(6,21),(-4,37),(4,37)}){Box(hx+u-1,hy+v-1,3,3,"24131a");Box(hx+u,hy+v,1,1,"f0c98f");}
        }else if(mistakes==1){Box(hx+3,hy-1,1,3,"7d4b34");Box(hx+4,hy-3,2,2,"7fa847");}
    }

    /// <summary>The tree and everything it sews with, from the ground up.</summary>
    /// <param name="open">The trunk: 0 shut, 1 open. A copy stands inside while it opens.</param>
    /// <param name="tear">How wide the tear is, from 0 to 1. Each cut stitch lets it widen a little.</param>
    /// <param name="inside">Drawn in the doorway, behind its frame but in front of the dark.</param>
    void OldHollow(V body,Pose pose,float open,float tear,IReadOnlyList<HollowLoop> loops,V needle,float height,V branch,float swing,bool hurt=false,bool beaten=false,Action inside=null)
    {
        HollowTear(tear);
        if(!beaten && needle.X<body.X-10)HollowNeedle(body,needle,height,hurt);
        int rank=beaten?3:open<.25f?0:open<.75f?1:2;
        Pedestal("Old Hollow",pose with {Rank=rank},1,(int)body.X,(int)body.Y,0,hurt);
        if(rank>=2)inside?.Invoke();
        if(!beaten)HollowBranch(body,branch,swing,hurt);
        foreach(var loop in loops)HollowStitch(loop);
        if(!beaten && needle.X>=body.X-10)HollowNeedle(body,needle,height,hurt);
    }
}
