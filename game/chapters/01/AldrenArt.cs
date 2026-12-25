using Godot;
using System;
using System.Collections.Generic;
using V=System.Numerics.Vector2;

static partial class Bestiary
{
    internal const string Pallor="1c2238 46557a 8b9db6 c8d6dc f6f8ee",Bruised="121526 2a3350 4a5878 71819c a3b2c0";
}

public partial class Room
{
    static readonly V boneLight=new(-.52f,-.66f);
    // Pale flesh, broken, struck, bark, bare wood, dead bark, purple cloth, red cloth, white skin, flesh that is just broken.
    static readonly string[] boneRamps={Bestiary.Pallor,Bestiary.Bruised,"8a6a5a e8d0b0 fff3d8 ffffff ffffff","331d27 63392d 9a643f c8935a ebca8a","7a5a48 b89a78 e2cca0 f8ecc8 fffdf0","24171a 452c26 6b4836 8f6848 b58c62",
        "160a22 321a48 54306e 7c5296 b48ec4","2a0a14 581824 8c2c34 c05048 f0967a","6a5a68 a898a0 dccfcc f6eee4 ffffff","171d30 384465 6a7a97 9cabbc ccd5d7"};
    readonly Color[][] boneInks=new Color[boneRamps.Length][];
    Color[] Bones(int kind)=>boneInks[kind]??=Array.ConvertAll(boneRamps[kind].Split(' '),Canvas.Ink);
    /// <summary>A round limb along a curve through the joints. X, Y and Z are the place on the screen and the radius.</summary>
    void Bone(int kind,bool ribs,params Vector3[] p)
    {
        var ink=Bones(kind);
        var night=Canvas.Ink("10111e");
        Vector3 At(int i)=>p[Math.Clamp(i,0,p.Length-1)];
        Vector3 Curve(int k,float t)
        {
            Vector3 a=At(k-1),b=At(k),c=At(k+1),d=At(k+2);
            return .5f*(2*b+(c-a)*t+(2*a-5*b+4*c-d)*t*t+(3*b-a-3*c+d)*t*t*t);
        }
        for(int pass=0;pass<2;pass++){
            float run=0;
            for(int k=0;k<p.Length-1;k++){
                var gap=p[k+1]-p[k];
                int steps=Math.Max(2,(int)(1.7f*MathF.Sqrt(gap.X*gap.X+gap.Y*gap.Y)));
                var last=Curve(k,0);
                for(int i=1;i<=steps;i++){
                    var here=Curve(k,i/(float)steps);
                    float dx=here.X-last.X,dy=here.Y-last.Y,length=MathF.Max(.001f,MathF.Sqrt(dx*dx+dy*dy));
                    run+=length;last=here;
                    float nx=-dy/length,ny=dx/length,r=Math.Max(.5f,here.Z)+(pass==0?1:0);
                    for(float v=-r;v<=r;v+=.6f){
                        int x=(int)MathF.Round(here.X+nx*v),y=(int)MathF.Round(here.Y+ny*v);
                        if(pass==0){frame.SetPixel(x,y,night);continue;}
                        float q=v/r,l=(nx*boneLight.X+ny*boneLight.Y)*q+MathF.Sqrt(Math.Max(0,1-q*q))*.54f;
                        int tone=l>.78f?4:l>.5f?3:l>.14f?2:l>-.2f?1:0;
                        if(ribs && run%6<1.1f)tone--;
                        // Bark has furrows that run along the limb and waver.
                        if(kind is 3 or 5 && !ribs && (q*3.2f+MathF.Sin(run*.11f)*.7f+MathF.Sin(run*.037f+q)*.8f+20)%1<.3f)tone--;
                        frame.SetPixel(x,y,ink[Math.Clamp(tone,0,4)]);
                    }
                }
            }
        }
    }
    void Knuckle(int kind,float x,float y,float rx,float ry)
    {
        var ink=Bones(kind);
        for(int j=-(int)ry-1;j<=ry+1;j++)for(int i=-(int)rx-1;i<=rx+1;i++){
            float a=i/rx,b=j/ry,d=a*a+b*b;
            if(d>1){if(i*i/((rx+1)*(rx+1))+j*j/((ry+1)*(ry+1))<=1)Box((int)MathF.Round(x)+i,(int)MathF.Round(y)+j,1,1,"10111e");continue;}
            float l=a*boneLight.X+b*boneLight.Y+MathF.Sqrt(1-d)*.54f;
            frame.SetPixel((int)MathF.Round(x)+i,(int)MathF.Round(y)+j,ink[l>.78f?4:l>.5f?3:l>.14f?2:l>-.2f?1:0]);
        }
    }

    /// <summary>The way from the shoulder to the palm, over two elbows that bend where an antler would fork.</summary>
    void AldrenArm(V body,AldrenHand hand,int kind)
    {
        int d=hand.Arm%2==0?-1:1,pair=hand.Arm/2;
        float breath=MathF.Sin(clock*1.7f+hand.Arm)*1.2f,sx=body.X+d*(9+pair*3),sy=body.Y-62+pair*6;
        if(hand.Grip==Grip.Hold){
            // Each pair bends its own way, so that six arms read as one crown of antlers.
            var (hx,hy,ex,ey,fx,fy)=pair switch{0=>(20f,2f,49f,48f,46f,14f),1=>(36f,21f,56f,56f,74f,24f),_=>(27f,42f,48f,64f,64f,47f)};
            float strain=hand.Strain*MathF.Sin(clock*31+hand.Arm)*1.2f;
            // Under the last strain the elbows sink to where a sword can reach them.
            if(pair==0){float sunk=Sinking(hand.Strain);ex-=8*sunk;ey+=36*sunk;fx+=6*sunk;fy+=12*sunk;}
            hx=body.X+d*(hx+strain);
            AldrenAlive(hand,kind,new Vector3[]{new(sx,sy,5.6f),new(body.X+d*ex,ey+breath,5),new(body.X+d*fx,fy+breath*.5f,4.2f),new(hx+d*8,hy,3.4f)},new(hx,hy),new(-d,-.12f+pair*.1f));
            return;
        }
        if(hand.Grip==Grip.Broken){
            float ex=body.X+d*(24+pair*13),ey=body.Y-42+pair*3,hx=body.X+d*(31+pair*21),hy=body.Y+5+pair*3;
            var rest=new Vector3[]{new(sx,sy+4,5),new(ex,ey,4.4f),new((ex+hx)/2+d*2,(ey+hy)/2+4,3.8f),new(hx,hy,2.8f)};
            if(AldrenFalling(hand,rest,new(d,.35f)))return;
            AldrenLimb(1,hand.Arm,1,rest);
            AldrenFingers(hand,new(hx,hy),new(d,.35f),1);
            return;
        }
        float palmX=hand.At.X,palmY=hand.At.Y-hand.Height,reach=palmX-sx,drop=palmY-sy,arch=Math.Max(16,46-.18f*Math.Abs(reach))-Math.Max(0,-drop)*.4f;
        // The upper arm lifts, and the long forearm falls onto the palm.
        var up=new V(sx+reach*.42f+d*6,Math.Min(sy,palmY)-arch*.55f+breath);
        var low=new V(sx+reach*.86f+d*8,sy+drop*.42f-arch*.3f+breath);
        var way=new V(palmX-low.X,(palmY-low.Y)*1.2f);
        way=way.LengthSquared()<1?V.UnitY:V.Normalize(way);
        if(way.Y<.35f)way=V.Normalize(new V(way.X,.35f));
        AldrenAlive(hand,kind,new Vector3[]{new(sx,sy,5.8f),new(up.X,up.Y,5.2f),new(low.X,low.Y,4.6f),new((low.X+palmX)/2+d*2,(low.Y+palmY)/2,4),new(palmX,palmY-5,3.2f)},new(palmX,palmY),way);
    }
    // The fight is read from the fingers. Closed fingers are one spear. Open fingers are a wide fan with floor between them.
    void AldrenFingers(AldrenHand hand,V palm,V way,int kind)
    {
        var side=new V(-way.Y,way.X);
        void Finger(float angle,float length,float wide,float curl,float from=0)
        {
            float c=MathF.Cos(angle),s=MathF.Sin(angle);
            var a=palm+side*from;
            V Turn(float k)=>way*(c*k)+side*(s*k);
            var b=a+Turn(length*.55f)+new V(0,-curl);var e=a+Turn(length);
            AldrenDigit(kind,new(a.X,a.Y,wide),new(b.X,b.Y,wide*.9f),new(e.X,e.Y,wide*.4f));
        }
        switch(hand.Grip){
            case Grip.Hold:
                for(int i=-2;i<=2;i++)Finger(i*.52f,13-Math.Abs(i),1.4f,1);
                AldrenPalm(kind,palm+new V(-way.X*3,0),4.6f,4.4f,way);
                break;
            case Grip.Closed:
                // Four fingers press together into one point.
                foreach(float f in new[]{-4.2f,4.2f,-1.4f,1.4f}){
                    var a=palm+side*f;var e=palm+way*(26-Math.Abs(f)*.8f);
                    AldrenDigit(kind,new(a.X,a.Y,2.5f),new((a.X+e.X)/2,(a.Y+e.Y)/2,2),new(e.X,e.Y,.5f));
                }
                AldrenPalm(kind,palm+new V(0,-2),7,5.4f,way);
                break;
            case Grip.Open:
                for(int i=-2;i<=2;i++)Finger(i*.66f,25-Math.Abs(i)*1.5f,1.9f,5,i*2);
                AldrenPalm(kind,palm+new V(0,-2),8,5.4f,way);
                break;
            case Grip.Flat:
                // The side of the hand lies on the floor, and all fingers point the same way.
                int d=hand.Way>=0?1:-1;
                for(int i=0;i<4;i++)AldrenDigit(kind,new(palm.X+d*3,palm.Y-5+i*3.4f,2.1f),new(palm.X+d*15,palm.Y-6+i*3.8f,2),new(palm.X+d*(26-i%3*2),palm.Y-5+i*3.7f,1.1f));
                AldrenPalm(kind,palm+new V(0,-.5f),7.4f,7,way);
                break;
            case Grip.Stuck:
                Oval((int)palm.X,(int)palm.Y+5,13,5,"0c0a12");
                for(int i=0;i<6;i++){
                    float a=i*1.05f+.3f;
                    Stroke((int)palm.X,(int)palm.Y+5,(int)(palm.X+MathF.Cos(a)*(17+i%2*6)),(int)(palm.Y+5+MathF.Sin(a)*(6+i%2*2)),1,"0c0a12");
                }
                for(int i=-1;i<=2;i++)Bone(kind,false,new(palm.X-2+i*3,palm.Y-1,1.7f),new(palm.X-2.5f+i*3.6f,palm.Y+4+i%2,1.4f));
                for(int i=0;i<7;i++){
                    int u=(int)palm.X-13+i*4,v=(int)palm.Y+7+(i*5%7-3);
                    Box(u,v,4,3,"221d2a");Box(u,v,3,2,i%2==0?"786456":"5c5058");Box(u,v,2,1,"aa9a80");
                }
                AldrenPalm(kind,palm+new V(0,-4),6.2f,4.8f,way);
                break;
            case Grip.Pull:
                // Fingers close around the stone.
                for(int i=0;i<4;i++)AldrenDigit(kind,new(palm.X-12,palm.Y-6+i*4,1.6f),new(palm.X,palm.Y-4+i*4,1.9f),new(palm.X+12,palm.Y-7+i*4,1));
                break;
            default:
                for(int i=-1;i<=2;i++)AldrenDigit(kind,new(palm.X,palm.Y,1.6f),new(palm.X+way.X*5+i*2,palm.Y+3+i%2,1.2f),new(palm.X+way.X*7+i*3,palm.Y+6,.6f));
                AldrenPalm(kind,palm+new V(0,0),4.4f,3,way);
                break;
        }
    }

    /// <summary>The scrape that warns of a reach. The two edges are the exact ground that hurts.</summary>
    void AldrenScratch(V from,V to,float half,bool open,float progress)
    {
        var way=to-from;
        float length=way.Length();
        if(length<1)return;
        way/=length;
        var side=new V(-way.Y,way.X);
        float shown=length*Math.Min(1,progress*1.4f);
        bool near=progress>.75f && (int)(clock*16)%2==0;
        void Row(float across,int dash,int fill,string ink)
        {
            for(float t=0;t<shown;t++)if((int)(t+Math.Abs(across)*2+40)%dash<fill){
                var p=from+way*t+side*across;
                Box((int)p.X,(int)p.Y,2,1,ink);
            }
        }
        // Amber means that this ground will hurt. The false line never does, so its edges stay pale.
        string edge=open?"c9bda4":near?"fff6d0":"ffb754";
        Row(-half,6,4,edge);Row(half,6,4,edge);
        if(open){
            // Five faint, broken lines: the fingers are not together.
            for(int k=-2;k<=2;k++)Row(k*half*.38f,7,2,"c9bda4");
            return;
        }
        for(float t=0;t<shown;t++){
            // One deep cut, with dust thrown to both sides.
            var p=from+way*t;
            float jag=((int)t/6)%2;
            Box((int)(p.X+side.X*jag)-1,(int)(p.Y+side.Y*jag),4,2,"0c0a12");Box((int)(p.X+side.X*jag),(int)(p.Y+side.Y*jag),2,1,near?"fff6d0":"e8dcc0");
            if((int)t%7==0){int d=(int)t%14==0?1:-1;Box((int)(p.X+side.X*4*d),(int)(p.Y+side.Y*4*d),2,1,"9a8f80");}
        }
    }
    /// <summary>The floor that a sweep covers. The dust slides the way that the hand will go.</summary>
    void AldrenSwath(float x0,float x1,int way,float progress)
    {
        int left=(int)Math.Min(x0,x1),right=(int)Math.Max(x0,x1);
        bool near=progress>.75f && (int)(clock*16)%2==0;
        string edge=near?"fff6d0":"ffb754";
        for(int y=Arena.Top+68;y<224;y+=9)for(int i=0;i<(right-left)/22;i++){
            float slide=(clock*(30+60*progress)+i*22+y*7%22)%(right-left);
            int x=way>0?left+(int)slide:right-(int)slide,wide=4+(int)(9*progress);
            x=Math.Clamp(x,left,right-wide);
            Box(x,y+(i*5+y)%6,wide,1,i%3==0?"e8dcc0":"9a8f80");
        }
        foreach(int x in new[]{left,right})for(int y=Arena.Top+66;y<226;y++)if(y%6<4)Box(x,y,1,1,edge);
        for(int k=0;k<3;k++){
            int x=(left+right)/2+way*(k*13-13),y=156;
            for(int i=0;i<6;i++){Box(x-way*i,y-i,2,1,edge);Box(x-way*i,y+i,2,1,edge);}
        }
    }
    /// <summary>The shadow of a falling pillar. The rim is the exact ground that hurts.</summary>
    void AldrenShadow(V center,float radius,float progress)
    {
        int x=(int)center.X,y=(int)center.Y;
        float dark=radius*(.35f+.65f*progress);
        for(int j=-(int)(radius*.6f);j<=radius*.6f;j++)for(int i=-(int)radius;i<=radius;i++)
            if(i*i/(dark*dark)+j*j/(dark*dark*.36f)<=1)frame.Tint(x+i,y+j,Canvas.Ink("07060d"),.35f+.35f*progress);
        bool near=progress>.75f && (int)(clock*16)%2==0;
        for(int i=0;i<72;i++)if(i%4!=0){float a=i*MathF.Tau/72;Box(x+(int)(radius*MathF.Cos(a)),y+(int)(radius*.6f*MathF.Sin(a)),2,1,near?"fff6d0":"ffb754");}
        for(int i=0;i<8;i++){float fall=(clock*2+i*.37f)%1;Box(x-(int)(radius*.7f)+i*(int)(radius*.2f),y-60+(int)(fall*60),2,2,i%2==0?"9a8f80":"6d6470");}
    }
    /// <summary>What is left of a pillar.</summary>
    void AldrenRubble(V at)
    {
        int x=(int)at.X,y=(int)at.Y;
        Oval(x,y,25,9,"131323");
        Box(x-15,y-9,31,11,"211e2a");Box(x-14,y-8,29,8,"49404a");Box(x-13,y-8,18,7,"786456");Box(x-14,y-9,27,2,"c2ad86");
        (int,int,int,int)[] stones={(-24,2,11,7),(9,4,14,8),(-8,6,10,6),(-19,-12,12,7),(1,-15,13,8),(20,-3,9,6),(-3,-9,8,5)};
        foreach(var (u,v,w,h) in stones){
            Box(x+u-1,y+v-1,w+2,h+2,"17141f");Box(x+u,y+v,w,h,"5c5058");Box(x+u,y+v,w-3,h-2,"786456");Box(x+u,y+v,w-1,1,"c2ad86");Box(x+u,y+v,1,h-1,"aa906c");
        }
        for(int i=0;i<4;i++)Box(x-9+i*6,y-19-(int)((clock*9+i*5)%14),2,2,"3b3440");
    }

    Canvas doorway;
    // The opening between the two stones of the frame, in stage coordinates.
    const int DoorLeft=182,DoorRight=298,DoorTop=-37,DoorFoot=74;
    void BuildDoorway()
    {
        const int left=DoorLeft,right=DoorRight,top=DoorTop,foot=DoorFoot;
        if(doorway==null){
            doorway=new Canvas(180,130,0,0);
            void Fill(int x,int y,int w,int h,string ink)=>doorway.FillRect(new Rect2I(x-150,y+40,w,h),Canvas.Ink(ink));
            // A stone frame, and a step that covers the old pool.
            Fill(left-12,top-3,right-left+24,foot-top+5,"14121d");
            for(int side=0;side<2;side++)for(int i=0;i<8;i++){
                int x=side==0?left-10:right,y=top+i*14;
                Fill(x,y,10,13,i%2==0?"4d4754":"443e4b");Fill(x,y,10,1,"6f6672");Fill(x,y,1,13,"5f5763");Fill(x+8,y+2,2,11,"332e3a");
            }
            for(int row=0;row<3;row++){
                int y=foot-10+row*7,wide=right-left+28+row*12;
                Fill(240-wide/2,y,wide,8,"191621");
                Fill(240-wide/2+1,y,wide-2,6,row==0?"4a4450":row==1?"554d59":"5f5662");Fill(240-wide/2+1,y,wide-2,1,"7d7380");
                for(int i=0;i<wide/22;i++)Fill(240-wide/2+9+i*22+row*7%22,y+1,1,5,"38323e");
            }
            // Two leaves of old planks. No two planks end at the same height.
            for(int i=0;i<16;i++){
                int x=left+i*7+(i>=8?4:0),tone=(i*5+3)%4;
                Fill(x,top,7,foot-top-10,"15131f");
                Fill(x,top,6,foot-top-10-(i*7)%3,tone==0?"2c2836":tone==1?"332e3d":tone==2?"2f2b3a":"383243");
                Fill(x,top,1,foot-top-12,"453e50");
                for(int j=0;j<4;j++)Fill(x+2+(i+j)%3,top+9+(i*13+j*27)%88,1,9+(i+j)%5,"221e2c");
            }
            // Antlers are carved into both leaves, from the step up to the lintel. Long hands have worn the middle smooth.
            void Cut(float x0,float y0,float x1,float y1,int wide)
            {
                int steps=(int)MathF.Ceiling(Math.Max(Math.Abs(x1-x0),Math.Abs(y1-y0)))+1;
                for(int d=-1;d<=1;d+=2)for(int i=0;i<=steps;i++){
                    int x=(int)MathF.Round(240+d*(x0+(x1-x0)*i/steps)),y=(int)MathF.Round(y0+(y1-y0)*i/steps);
                    if(x<left+1||x>=right-1||y<top+1||y>foot-13)continue;
                    Fill(x+1,y+1,wide,1,"100e18");Fill(x,y,wide,1,"5d5468");Fill(x,y-1,1,1,"857a90");
                }
            }
            Cut(6,60,12,34,3);Cut(12,34,30,12,3);Cut(30,12,42,-12,3);Cut(42,-12,40,-34,2);
            Cut(14,30,38,34,2);Cut(38,34,52,24,2);Cut(24,19,20,-6,2);Cut(20,-6,26,-26,2);Cut(20,-6,9,-20,2);Cut(37,-2,54,-8,2);Cut(54,-8,56,-24,1);Cut(47,27,54,8,1);Cut(41,-22,30,-34,1);
            for(int d=-1;d<=1;d+=2)foreach(var (hx,hy) in new[]{(20,1),(36,20),(27,41)})for(int k=0;k<5;k++)for(int t=0;t<9+k%3*4;t++)if((t*7+k*3+hx)%11>1)
                Fill(240+d*(hx-9+k*3)+(t/6)*d,hy-4+t+k%2*2,1,1,t<2?"b0a4a4":"756a74");
            foreach(int y in new[]{-24,14,48}){
                Fill(left,y,right-left,7,"0f0e18");
                Fill(left,y+1,right-left,4,"3d4456");Fill(left,y+1,right-left,1,"68738a");
                for(int i=0;i<9;i++)Fill(left+4+i*13,y+2,2,2,"8c98ac");
            }
        }
    }
    /// <summary>The door that he holds shut. Open runs from 0, shut, over 1, a crack, to 2, one finger wide.</summary>
    void AldrenDoor(float open,float knock)
    {
        const int left=DoorLeft,top=DoorTop,foot=DoorFoot;
        BuildDoorway();
        int shake=knock>.05f?(int)MathF.Round(MathF.Sin(clock*60)*knock*2):0;
        frame.BlendRect(doorway,new Rect2I(0,0,180,130),new(150+shake,-40));
        // Something on the other side leans on it.
        int gap=(int)MathF.Round(open<=1?open*2:2+(open-1)*4);
        Box(240-Math.Max(1,gap),top,Math.Max(1,gap)*2,foot-top-10,"030208");
        if(gap>0){
            frame.Glow(240,18,16+gap*5,58,Canvas.Ink("8f86e8"),.16f+.08f*open+.1f*MathF.Sin(clock*2.3f));
            Box(240-gap-1,top,1,foot-top-10,"8f86c8");Box(240+gap,top,1,foot-top-10,"6a629c");
        }
        if(knock>.05f)for(int i=0;i<10;i++){
            float fall=(1-knock)*30;
            Box(left+8+i*11,(int)(top+6+fall*(1+i%3*.6f)),1+i%2,2,i%2==0?"9a8f80":"6d6470");
        }
    }

    /// <summary>Aldren, his six arms and his door.</summary>
    /// <param name="body">Where he stands.</param>
    /// <param name="gone">0 while he stands, 1 when nothing is left of him.</param>
    void Aldren(V body,AldrenHand[] hands,float door,float knock,float gone=0)
    {
        AldrenDoor(door,knock);
        if(gone>=1)return;
        var behind=gone>0?frame.Duplicate():null;
        int Kind(AldrenHand h)=>h.Flash>.09f?2:0;
        bool Near(AldrenHand h)=>h.Grip is not (Grip.Hold or Grip.Broken) || FallsInFront(h);
        for(int pair=2;pair>=0;pair--)foreach(var hand in hands)if(hand.Arm/2==pair && !Near(hand))AldrenArm(body,hand,Kind(hand));
        Pedestal("Doorkeeper",new((int)(clock*4)%8),1,(int)body.X,(int)body.Y);
        float flicker=.9f+.1f*MathF.Sin(clock*11)+.06f*MathF.Sin(clock*17);
        foreach(int d in new[]{-1,1})frame.Glow((int)body.X+d*14,(int)body.Y-66,26,20,Canvas.Ink("ffb060"),.42f*flicker);
        foreach(var hand in hands)if(Near(hand)){
            if(hand.Grip==Grip.Broken){AldrenArm(body,hand,1);continue;}
            int x=(int)hand.At.X,y=(int)hand.At.Y;
            float near=1-Math.Clamp(hand.Height/70,0,.75f);
            frame.Contact(x,y+3,(int)(15*near)+3,(int)(5*near)+2,.3f+.25f*near);
            if(hand.Grip==Grip.Stuck)for(int i=0;i<30;i++){
                // The gold ring marks the time when the sword can hurt.
                float a=i*MathF.Tau/30+clock*.8f;
                Box(x+(int)(20*MathF.Cos(a))-1,y+4+(int)(9*MathF.Sin(a)),2,1,(i+(int)(clock*8))%4==0?"fffbe0":"ffd25e");
            }
            AldrenArm(body,hand,Kind(hand));
        }
        if(behind==null)return;
        // He comes apart like dust, from the hem up to the hands. Whole tatters go first, and each leaves a pale breath that drifts off.
        float front=gone*200;
        int foot=(int)body.Y+30;
        var breath=new System.Collections.Generic.List<(int X,int Y,Color Ink,float Fade)>();
        for(int j=View.Top&~1;j<foot;j+=2)for(int i=(int)body.X-110&~1;i<=body.X+110;i+=2){
            int grain=Hash(i>>1,j>>1);
            float age=front-(foot-j)-(Noise(i,j,11)*.68f+(grain&15)/15f*.32f)*44;
            if(age<=0)continue;
            var skin=frame.GetPixel(i,j);
            bool his=age<20 && grain/16%5<2 && skin!=behind.GetPixel(i,j);
            for(int n=0;n<2;n++)for(int m=0;m<2;m++)frame.SetPixel(i+m,j+n,behind.GetPixel(i+m,j+n));
            if(his)breath.Add((i+2+(int)(age*.2f),j-1-(int)(age*(.15f+grain/80%4*.06f)),skin,age/20));
        }
        foreach(var (x,y,skin,fade) in breath){
            var pale=skin.Lerp(Canvas.Ink("dfe4f2"),.55f);
            int size=fade<.5f?2:1;
            for(int n=0;n<size;n++)for(int m=0;m<size;m++)frame.Tint(x+m,y+n,pale,fade<.6f?.95f:.6f);
        }
    }
}
