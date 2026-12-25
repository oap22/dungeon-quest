using Godot;
using System;
using V=System.Numerics.Vector2;

static partial class Bestiary
{
    /// <summary>What the Perfect Knight does. The frames of <see cref="Pose"/> still give the breath, the windup and the blow.</summary>
    internal const int Reflects=0,Blocks=32,Cracks=64,FromBehind=96,Shatters=128;
    /// <summary>The pieces that broke off, as bits of the rank. NoShield is for a traveller who came without one.</summary>
    internal const int LostShield=1,LostCape=2,LostChest=4,LostWeapon=8,NoShield=16;
    /// <summary>The rank for a number of broken pieces, from 0 to 4: shield, cape, breastplate, weapon.</summary>
    internal static int GlassRank(int state,int gone,bool shield)=>state+((1<<Math.Clamp(gone,0,4))-1|(shield?0:NoShield));
    const string Pane="24406a 5680ac 96c0dc d6eefa ffffff",PaneFar="182c4e 3a5e88 6c98bc a4cce4 d8f0fc",Chrome="1e2a4a 5a6e94 a4b8d0 e4eef8 ffffff",
        RosePane="4a1c4c 8a4878 c890b4 f0ccde ffffff",RoseFar="32143a 623460 98688e c89cba ecd4e4",Halo="6a4a5c a88a80 dcc8a4 f8ecc8 ffffff",Sky="03030a 05060f 090b1a 101630 1c2850";
    static readonly string[] GlassArms={"sword","rusty-sword","briar","axe","hammer","trident","crescent","winter","saber","rapier","thornlash","maul","fang","sting","starfall","dawnbringer","needle"};
    /// <summary>The first of eight frames in which a fighter only breathes.</summary>
    internal const int Calm=16;
    /// <summary>One moment between the rest and the windup. The blade passes the hip and points back.</summary>
    internal const int Halfway=28;
    static void Glass()
    {
        foreach(string arm in GlassArms)All["Glass "+arm]=new(190,150,128,14,(c,p)=>GlassKnight(c,p,arm));
    }
    /// <summary>A gleam that runs over glass at one slant.</summary>
    static Func<float,float,int> Gleam(float at)=>(u,v)=>{float k=(u*9+v*4+at+400)%11;return k<1.1f?2:k is >2.2f and <2.9f?1:0;};
    /// <summary>A copy of the traveller that is much too good. It has no face.</summary>
    static void GlassKnight(Clay c,Pose p,string arm)
    {
        int state=p.Rank/32*32,gone=p.Rank%32;
        bool noShield=(gone&LostShield)>0,noCape=(gone&LostCape)>0,noChest=(gone&LostChest)>0,noWeapon=(gone&LostWeapon)>0,never=(gone&NoShield)>0;
        bool block=state==Blocks,open=state==Cracks,back=state==FromBehind,ends=state==Shatters;
        // The eight steps of its breath. The chest goes first. The shield arm and the hair come one step later.
        bool calm=p.Frame is >=Calm and <Calm+8,mid=p.Frame==Halfway;
        float Swell(float late,float size)=>calm?size*.5f*(1-MathF.Cos((p.Frame-late)*MathF.Tau/8)):0;
        float Drift(float late,float size)=>calm?size*MathF.Sin((p.Frame-late)*MathF.Tau/8):0;
        float s=p.Step,w=mid?.3f:p.Wind,h=p.Hit,lean=ends?6:open?-5:-5*w+11*h+(block?3:0),dip=(ends?18:open?4:block?4:0)+3*w+5*h+p.Breath*.4f;
        float hip=-28+dip*.7f,sx=lean,sy=-50+dip+Swell(0,1.5f);
        string body=noChest?Sky:Pane,far=noChest?Sky:PaneFar;
        void Stars(float x,float y,float rx,float ry,int count,int seed)
        {
            for(int i=0;i<count;i++){
                float a=i*2.4f+seed,r=MathF.Sqrt((i+.5f)/count);
                c.Dot(x+rx*r*MathF.Cos(a),y+ry*r*MathF.Sin(a),1,1,(i+p.Frame/2)%4==0?"ffffff":i%3==0?"b8a8ff":"8ab0e8");
            }
        }
        // The cape stands out to one side, as if a painter had placed it.
        if(!noCape&&!back)for(int i=0;i<5;i++){
            float hx=sx-19-i*4.4f-9*h+4*w+s*(1+.3f*i)+Drift(1+i*.9f,1.7f),hy=sy+33-i*6.6f-5*h+(ends?6:0)+s*(i%2)+Drift(2+i*.9f,1.1f),ax=hx-sx+4,ay=hy-sy,l=MathF.Sqrt(ax*ax+ay*ay),nx=-ay/l,ny=ax/l,wide=5.6f;
            // Each fold is one long pane with a cut end.
            c.Plate(i%2==0?RosePane:RoseFar,2,(u,v)=>{float k=(u-sx)*nx+(v-sy)*ny;return k>1.6f?1:k<-2.4f?-1:0;},sx-4+nx*2,sy+ny*2,sx-4-nx*2,sy-ny*2,hx-nx*wide*.8f-ax/l*7,hy-ny*wide*.8f-ay/l*7,hx,hy,hx+nx*wide-ax/l*4,hy+ny*wide-ay/l*4);
            c.Line(sx-5,sy+1,hx-ax/l*3,hy-ay/l*3,i%2==0?"ffffff":"ecd4e4");
        }
        void Leg(bool isFar)
        {
            string glass=isFar?far:body,boot=noChest?Sky:isFar?RoseFar:Chrome;
            float d=isFar?1:-1,foot=ends?(isFar?13:-13):d*6.5f+(isFar?8:-9)*h+(isFar?2:-4)*w,knee=ends?(isFar?15:-3):(lean*.5f+d*4+foot)*.5f+2,rise=ends?(isFar?-15:-5):-14,up=ends||calm?0:Math.Max(0,p.Lift*-d)*1.8f*(1-w)*(1-h)*(open||block?0:1);
            c.Tube(glass,Gleam(isFar?2:6),lean*.5f+d*3.6f,hip,4.9f,knee,rise-up*.5f,4);
            c.Tube(boot,Gleam(4),knee,rise+2-up*.5f,3.9f,foot,-5-up,3.5f);
            c.Tube(boot,foot-2,-3.2f-up,3.1f,foot+3,-2.6f-up,2.8f,foot+7.5f,-1.8f-up,1.8f);
            c.Tube(noChest?Sky:Halo,knee-3,rise+2-up*.5f,1.2f,knee+3.6f,rise+2-up*.5f,1.2f);
            if(noChest)Stars((knee+foot)/2,-10,3,8,5,isFar?1:4);
        }
        Leg(true);
        float bx,by;
        if(ends)(bx,by)=(sx+17,-8);
        else if(block)(bx,by)=(sx+13,sy+13);
        else if(open)(bx,by)=(sx+17,sy+24+s*.5f);
        else if(h>0)(bx,by)=(sx-8,sy+14);
        else if(w>0)(bx,by)=(sx+18,sy+9-2*w);
        else(bx,by)=(sx+15,sy+14+s*.5f);
        by+=Swell(1,1.6f)-Swell(0,1.5f);
        bool two=WeaponCombat.For(arm).Hands==2&&!noWeapon;
        var (gx,gy,angle)=Grip();
        if(two&&!open&&!ends)(bx,by)=(gx+MathF.Cos(angle)*8,gy+MathF.Sin(angle)*8);
        string farArm=noShield&&!never?Sky:PaneFar;
        c.Tube(farArm,Gleam(1),sx+8,sy+3,3.9f,(sx+8+bx)/2+3,(sy+3+by)/2+4,3.4f,bx,by,2.8f);c.Ball(bx,by,2.9f,2.8f,farArm);
        if(farArm==Sky)Stars((sx+8+bx)/2+2,(sy+3+by)/2+2,6,7,8,2);
        Leg(false);
        // The coat and the breastplate, cut from one clear piece.
        for(int i=-1;i<=1;i++)c.Plate(noChest?Sky:i==0?Pane:PaneFar,2,Gleamed(i*4),lean*.5f+i*4.6f-3,hip-4,lean*.5f+i*4.6f+3,hip-4,lean*.4f+i*6.4f+4-s*.4f,hip+11,lean*.4f+i*6.4f-3.6f-s*.4f,hip+12-Math.Abs(i)*2);
        c.Tube(body,Gleam(3),lean*.5f,hip-2,7.2f,(lean*.5f+sx)/2,(hip+sy)/2,7.2f,sx,sy+4,9.6f);
        if(noChest)Stars(sx-1,(sy+hip)/2+3,7,12,17,1);
        else{
            c.Line(sx-7,sy+2,sx,sy+12,"5680ac");c.Line(sx+7,sy+2,sx,sy+12,"5680ac");c.Line(sx,sy+12,lean*.5f,hip-4,"5680ac");c.Line(sx-6,sy+3,sx,sy+13,"ffffff");
            c.Tube(Chrome,lean*.5f-7.4f,hip-3,1.8f,lean*.5f,hip-2,2,lean*.5f+7.4f,hip-3,1.8f);c.Ball(lean*.5f+1,hip-2,2.6f,2.5f,Halo);
        }
        for(int d=1;d>=-1;d-=2){string glass=noCape||d<0&&noWeapon?Sky:d>0?PaneFar:Pane;c.Ball(sx+d*9.4f,sy+1,5.4f,4.6f,glass,d*.4f,glass==Sky?null:(u,v)=>u+v is >-.5f and <-.2f?2:0);if(glass==Sky)Stars(sx+d*9.4f,sy+1,4,3,4,d+3);}
        if(!noCape&&!back){
            // The scarf, with a knot that no hand could tie.
            c.Tube(RosePane,Gleam(2),sx-8,sy-2,4,sx,sy+1.5f,4.6f,sx+8,sy-3,3.8f);c.Tube(RoseFar,sx+3,sy+1,3,sx+7,sy+8,2.4f,sx+6+s*.5f,sy+16,1.2f);c.Ball(sx+3,sy+1,3,2.7f,RosePane);c.Ball(sx+3,sy+.6f,1.2f,1.2f,Halo);
        }
        Head(sx+1+(ends?5:0)+2*h,sy-12+(ends?6:0)+h+Swell(1,1.5f)-Swell(0,1.5f));
        if(back){
            // From behind you see only the cape and your own hair.
            for(int i=-3;i<=3;i++){float hx=sx+i*5+s*(.5f+.1f*i);c.Tube(i%2==0?RosePane:RoseFar,Gleam(i*4+20),sx+i*2.6f,sy-1,4,sx+i*3.8f,sy+15,4.4f,hx,-10-(i*i%3)*2,4.2f);c.Spike(RosePane,hx,-9-(i*i%3)*2,1.57f,6,5,2);}
            c.Tube(RosePane,Gleam(2),sx-8,sy-2,4,sx,sy-3,4.4f,sx+8,sy-2,4);
        }
        // The near arm and the weapon.
        float ox=sx-9,oy=sy+3,mx=(ox+gx)/2-(h>0?0:w>0?5:3),my=(oy+gy)/2+(w>0?1:5);
        string near=noWeapon?Sky:Pane;
        if(w>0&&!noWeapon)GlassWeapon(c,arm,gx,gy,angle);
        c.Tube(near,Gleam(5),ox,oy,4,mx,my,3.5f,gx,gy,2.9f);
        if(noWeapon)Stars(mx,my,5,8,9,5);
        else{c.Ball(mx,my,3.4f,3.2f,Chrome);if(w<=0)GlassWeapon(c,arm,gx,gy,angle);}
        c.Ball(gx,gy,3,2.9f,near);
        if(!noShield&&!never&&!two)Shield(ends?bx+3:bx,by+(ends?2:0),ends?1.2f:open?.4f:w*-.12f);
        if(open||ends)foreach(var (x,y,a) in new[]{(sx-4f,sy+6f,.7f),(sx+5f,sy+13f,2.4f),(lean*.5f-3,hip+2f,1.3f),(sx+2f,sy-11f,-.8f)})for(int k=0;k<3;k++){float b=a+k*2.1f;c.Line(x,y,x+MathF.Cos(b)*(6+k*2),y+MathF.Sin(b)*(6+k*2),"1e2a4a");c.Line(x+1,y,x+1+MathF.Cos(b)*(5+k*2),y+MathF.Sin(b)*(5+k*2),"ffffff");}

        Func<float,float,int> Gleamed(float at)=>(u,v)=>{float k=(u+v*.7f+at+400)%13;return k<1.3f?2:0;};
        (float,float,float) Grip()
        {
            bool bow=arm=="starfall",pole=arm=="trident";
            if(ends)return (sx-12,-9,.2f);
            if(block)return (sx-13,sy+20,2.2f);
            if(open)return (sx-15,sy+25+s*.5f,1.75f);
            if(back)return (sx-14,sy+24,1.9f);
            if(mid)return bow?(sx-1,sy+13,.25f):pole?(sx-15,sy+13,-.6f):(sx-17,sy+18,3.1f);
            if(bow)return h>0?(sx+17,sy+5,0):w>0?(sx+15,sy+5-3*w,0):(sx-12,sy+20,.5f);
            if(pole)return h>0?(sx+15,sy+9,.05f):w>0?(sx-13-5*w,sy+8,.02f-.1f*w):(sx-13,sy+16,-1.2f);
            if(h>=1)return (sx+20,sy+7,.08f);
            if(h>0)return (sx+18,sy+17,.75f);
            if(w>0)return (sx-11-6*w,sy+10-20*w,-1.4f-1.1f*w);
            return (sx-14+Drift(2,.4f),sy+22+s*.7f,2.1f+Drift(0,.05f));
        }
        void Head(float x,float y)
        {
            c.Tube(PaneFar,sx,sy-1,3.8f,x,y+6,3.6f);
            for(int i=0;i<5;i++)c.Ball(x-6+i*2.8f,y-3-(i is >0 and <4?2:0),4,4,Halo);
            c.Ball(x,y,7.8f,8.8f,back?Halo:Pane,0,back?(u,v)=>(int)(u*9+v*3+40)%3==0?-1:0:(u,v)=>{float k=u*.8f+v*.5f;return k is >-.30f and <-.12f?2:k is >.02f and <.08f?1:0;});
            // Hair that no wind has ever moved.
            for(int i=0;i<8;i++){float a=-2.95f+i*.40f,l=7+i*3%4;c.Tube(Halo,(u,v)=>v>.3f?-1:0,x+MathF.Cos(a)*4.5f,y-1+MathF.Sin(a)*5,3,x+MathF.Cos(a)*8.6f,y-1+MathF.Sin(a)*8.6f,2.3f,x+MathF.Cos(a+.35f)*(8.4f+l*.6f),y-1+MathF.Sin(a+.35f)*(8.2f+l*.45f),.6f);}
            if(back)return;
            c.Tube(Halo,x-6,y-5,2,x-1,y-6,2.3f,x+5,y-5,2,x+7.4f,y-2,1);
        }
        void Shield(float x,float y,float tilt)
        {
            float cos=MathF.Cos(tilt),sin=MathF.Sin(tilt);
            float[] At(params float[] q){var o=new float[q.Length];for(int i=0;i<q.Length;i+=2){o[i]=x+q[i]*cos-q[i+1]*sin;o[i+1]=y+q[i]*sin+q[i+1]*cos;}return o;}
            c.Plate(Halo,2,At(-12,-14,12,-14,12.6f,3,8,11,0,18,-8,11,-12.6f,3));
            c.Plate(Pane,2,(u,v)=>{float k=(u-x+(v-y)*.6f+60)%60;return k is >52 and <56?2:k is >1 and <3?1:u>x+.5f?-1:0;},At(-10,-12,10,-12,10.4f,2,6.4f,9.4f,0,15,-6.4f,9.4f,-10.4f,2));
            c.Plate(Chrome,3,At(0,-7,6,0,0,7,-6,0));c.Plate(PaneFar,2,At(0,-4,3.4f,0,0,4,-3.4f,0));
        }
    }
    static void GlassWeapon(Clay c,string arm,float gx,float gy,float a)
    {
        float cos=MathF.Cos(a),sin=MathF.Sin(a);
        float[] At(params float[] q){var o=new float[q.Length];for(int i=0;i<q.Length;i+=2){o[i]=gx+q[i]*cos-q[i+1]*sin;o[i+1]=gy+q[i]*sin+q[i+1]*cos;}return o;}
        int Run(float u,float v){float k=(u-gx)*-sin+(v-gy)*cos;return k<-.3f?1:k>1?-1:0;}
        void Haft(float from,float to){var q=At(from,0,to,0);c.Tube(Chrome,(u,v)=>(int)(u*12)%3==0?-1:0,q[0],q[1],1.7f,q[2],q[3],1.7f);}
        void Guard(float wide){var q=At(4,-wide,4,0,4,wide);c.Tube(Halo,q[0],q[1],1.3f,q[2],q[3],2,q[4],q[5],1.3f);}
        void Blade(float length,float wide,float guard)
        {
            Haft(-7,4);var end=At(-9,0);c.Ball(end[0],end[1],2.2f,2.2f,Halo);
            c.Plate(Pane,2,Run,At(4,-wide,length-7,-wide*.8f,length,0,length-7,wide*.8f,4,wide));
            var q=At(8,0,length-9,0);c.Line(q[0],q[1],q[2],q[3],"ffffff");Guard(guard);
        }
        switch(arm){
            case "axe":Haft(-13,30);c.Plate(Pane,2,Run,At(19,-3,15,-16,24,-19,33,-15,29,-3));c.Plate(Pane,2,Run,At(20,3,18,10,24,12,30,9,28,3));break;
            case "hammer" or "maul":Haft(-13,31);c.Plate(Pane,2,Run,At(22,-13,34,-13,34,13,22,13));c.Plate(Halo,2,At(20,-15,36,-15,36,-11,20,-11));c.Plate(Halo,2,At(20,11,36,11,36,15,20,15));break;
            case "trident":Haft(-26,34);foreach(int d in new[]{-1,0,1})c.Plate(Pane,2,Run,At(34,d*7-1.4f,d==0?52:47,d*7,34,d*7+1.4f));{var q=At(33,-8,31,0,33,8);c.Tube(Halo,q[0],q[1],1.4f,q[2],q[3],2.2f,q[4],q[5],1.4f);}break;
            case "crescent":Haft(-16,30);c.Plate(Pane,2,Run,At(18,-2,14,-16,20,-26,33,-29,45,-22,34,-22,27,-15,30,-2));break;
            case "saber":Haft(-6,4);Saber(c,gx,gy,a,44);Guard(4);break;
            case "rapier":Blade(50,1.3f,4.5f);break;
            case "needle":Blade(62,1,1.6f);break;
            case "fang":Blade(30,3,4);break;
            case "sting":Blade(22,2,3.4f);break;
            case "winter":Blade(56,4,9);break;
            case "thornlash":{
                Haft(-7,5);var q=new float[24];
                for(int i=0;i<8;i++){var e=At(5+i*7.2f,MathF.Sin(i*1.05f)*(2+i*1.1f));q[i*3]=e[0];q[i*3+1]=e[1];q[i*3+2]=2-i*.2f;}
                c.Tube(Pane,q);for(int i=1;i<7;i++)c.Spike(Pane,q[i*3],q[i*3+1],a+(i%2==0?1.4f:-1.4f),5,2,4);
                break;}
            case "starfall":{
                var q=new float[27];
                for(int i=0;i<9;i++){float t=(i-4)*.36f;var e=At(9*MathF.Cos(t)-6-Math.Abs(i-4)*1.6f,29*MathF.Sin(t)*.95f);q[i*3]=e[0];q[i*3+1]=e[1];q[i*3+2]=2.5f-Math.Abs(i-4)*.35f;}
                c.Tube(Pane,q);c.Line(q[0],q[1],q[24],q[25],"d6eefa");
                break;}
            default:Blade(42,2.9f,7);break;
        }
    }
}

// The Perfect Knight: your own reflection steps out of the glass, in new gear and without a face.
public partial class Room
{
    /// <summary>The copy itself.</summary>
    /// <param name="weapon">The weapon that the traveller walked in with.</param>
    void DrawGlassKnight(string weapon,V at,int side,Pose pose,bool hurt=false)
    {
        string name="Glass "+weapon;
        if(!Bestiary.All.TryGetValue(name,out var kind))kind=Bestiary.All[name="Glass sword"];
        // Between its blows it breathes. The chapter gives only two frames for that.
        var (still,held)=Bearing(2,at,pose.Frame);
        if(pose.Frame==8 && held<.07f)pose=new(Bestiary.Halfway,pose.Rank);
        bool calm=pose.Frame is 2 or 3 && (still || pose.Frame!=((int)(clock*8)&7));
        if(calm)pose=new(Bestiary.Calm+((int)(clock*6)&7),pose.Rank);
        var body=Model(name,pose,side).Body;
        if(hurt)body=Flash(body);
        int x=(int)at.X,y=(int)at.Y;
        // Glass throws light on the floor, not a shadow. A small dark line keeps its feet down.
        frame.Glow(x+6,y+3,34,11,Canvas.Ink("cfe8ff"),.34f);
        frame.Contact(x,y,13,4,.45f);
        frame.BlendRect(body,new(0,0,kind.Width,kind.Height),new(x-kind.Width/2,y-kind.Foot));
        float sweep=clock%2.4f/.6f;
        if(!calm || hurt || sweep>=1)return;
        // One gleam goes over the glass from the upper left to the lower right.
        int band=(int)(sweep*170)-10;
        for(int v=kind.Foot-84;v<kind.Foot+6;v++)for(int k=0;k<6;k++){
            int u=kind.Width/2-46+band-(v-kind.Foot+84)*3/4+k;
            if(k==4 || u<0 || u>=kind.Width || v<0 || v>=kind.Height)continue;
            var ink=body.GetPixel(u,v);
            if(ink.A>.9f && ink.R+ink.G+ink.B>1.05f)frame.Tint(x-kind.Width/2+u,y-kind.Foot+v,Canvas.Ink("ffffff"),k==5?.35f:.6f);
        }
    }
    /// <summary>The glass sings: thin rings in the air before each blow.</summary>
    void GlassSings(V at,float progress)
    {
        for(int k=0;k<3;k++){
            float r=52*(1-progress)+8+k*7;
            for(int i=0;i<220;i++)if((i+k*7)%20<13){float a=i*MathF.Tau/220;frame.Tint((int)(at.X+r*MathF.Cos(a)),(int)(at.Y-34+r*MathF.Sin(a)),Canvas.Ink("d6eefa"),(.5f+.5f*progress)*(1-k*.22f));}
        }
    }
    /// <summary>A star on the blade. It shines on the side that the blow comes from.</summary>
    /// <param name="from">-1 is left, 1 is right.</param>
    void GlassGlint(V at,int from,float progress)
    {
        int x=(int)at.X+from*46,y=(int)at.Y-76,r=2+(int)(11*progress);
        for(int i=-r;i<=r;i++){
            string ink=Math.Abs(i)<r/2?"ffffff":progress>.75f?"fff6d0":"ffb754";
            Box(x+i,y,1,1,ink);Box(x,y+i,1,1,ink);
            if(Math.Abs(i)<r/2){Box(x+i,y+i,1,1,"ffffff");Box(x+i,y-i,1,1,"ffffff");}
        }
        frame.Glow(x,y,30,24,Canvas.Ink("ffe9b0"),.7f*progress);
    }
    /// <summary>A piece breaks off. The bits fly, turn and catch the light.</summary>
    /// <param name="age">0 to 1.</param>
    void GlassBreaks(V at,int count,float age,int seed=0)
    {
        for(int i=0;i<count;i++){
            float a=Fleck(i,seed)*MathF.Tau,far=(16+50*Fleck(i,seed+9))*(1-(1-age)*(1-age)),x=at.X+far*MathF.Cos(a),y=at.Y+far*.6f*MathF.Sin(a)-30*MathF.Sin(MathF.PI*age)*Fleck(i,seed+3)+26*age*age,turn=age*9*(Fleck(i,seed+5)-.5f)+i,size=(2.5f+5*Fleck(i,seed+7))*(1-.5f*age);
            V p=new(x+size*MathF.Cos(turn),y+size*MathF.Sin(turn)),q=new(x+size*MathF.Cos(turn+2.2f),y+size*MathF.Sin(turn+2.2f)),r=new(x+size*.7f*MathF.Cos(turn+4.1f),y+size*.7f*MathF.Sin(turn+4.1f));
            string ink=(i+(int)(age*14))%4==0?"ffffff":i%3==0?"d6eefa":"96c0dc";
            int x0=(int)Math.Min(p.X,Math.Min(q.X,r.X)),x1=(int)Math.Max(p.X,Math.Max(q.X,r.X)),y0=(int)Math.Min(p.Y,Math.Min(q.Y,r.Y)),y1=(int)Math.Max(p.Y,Math.Max(q.Y,r.Y));
            float Cross(V m,V n,float u,float v)=>(n.X-m.X)*(v-m.Y)-(n.Y-m.Y)*(u-m.X);
            for(int v=y0;v<=y1;v++)for(int u=x0;u<=x1;u++){float d=Cross(p,q,u,v),e=Cross(q,r,u,v),f=Cross(r,p,u,v);if(d>=0&&e>=0&&f>=0||d<=0&&e<=0&&f<=0)frame.Tint(u,v,Canvas.Ink(ink),.95f-.3f*age);}
            Box((int)p.X,(int)p.Y,1,1,"ffffff");
        }
    }
    Canvas mirror;
    internal const int MirrorHalf=50,MirrorHigh=104;
    /// <summary>The great mirror on the back wall.</summary>
    /// <param name="foot">The middle of its lower edge.</param>
    /// <param name="cracked">0 is whole. 1 is a star of cracks from the middle.</param>
    void GreatMirror(V foot,float cracked)
    {
        const int w=MirrorHalf,h=MirrorHigh;
        if(mirror==null){
            mirror=new Canvas(w*2+40,h+34,0,0);
            void Set(int x,int y,string ink){if(x>=-w-20&&x<w+20&&y>=-h-22&&y<12)mirror.SetPixel(x+w+20,y+h+22,Canvas.Ink(ink));}
            // An arch of gold leaves around cold glass.
            float Edge(int x,int y){float top=-h+w*.62f;return y>top?Math.Abs(x)-w:MathF.Sqrt(x*x+(y-top)*(y-top)*2.4f)-w;}
            for(int y=-h-22;y<12;y++)for(int x=-w-20;x<w+20;x++){
                float e=Math.Max(Edge(x,y),y+4);
                if(e>13)continue;
                if(e>12){Set(x,y,"1a0e18");continue;}
                if(e>0){
                    float run=y>-h+30?y:MathF.Atan2(y+h-31,x)*46,leaf=MathF.Abs(MathF.Sin(run*.23f))*5;
                    int tone=e>11||e<1.5f?1:e>9.5f?3:e<3?4:Math.Abs(e-6)<leaf-3?4:Math.Abs(e-6)<leaf?3:Math.Abs(e-6)<leaf+1?0:2;
                    if(x+y*.6f>w*.7f)tone=Math.Max(0,tone-1);
                    Set(x,y,new[]{"3a2010","7a4c1c","b8842e","e8bc58","fff0b4"}[tone]);
                    continue;
                }
                // The glass holds a dim room that is longer than this one.
                float d=(y+h)/(float)h,sheen=(x+y*.8f+400)%47;
                int t=d<.62f?(int)(2+2*d):3;
                string[] cold={"0c1630","122044","1a2e5c","244278","34588e","5680ac"};
                if(d>.62f){float k=(d-.62f)/.38f;int tile=(int)MathF.Floor(x/(8+20*k))+(int)(k*k*9);t=(tile&1)==0?3:2;}
                else if(Math.Abs(x)<9-0*d&&d is >.34f and <.62f)t=4;
                if(sheen<5||sheen is >8 and <10)t++;
                // The frame stands proud of the glass and throws a dark edge on it from the left and the top.
                if(e>-3 || x<0 && Edge(x,y)>-6)t=0;
                if(((x&1)*2+(y&1)*3&3)==0&&sheen is >5 and <8)t++;
                Set(x,y,cold[Math.Clamp(t,0,5)]);
            }
            for(int d=-1;d<=1;d+=2)for(int i=0;i<7;i++){int x=d*(w+7);Set(x+i-3,-h/2-3+Math.Abs(i-3),"fff0b4");Set(x+i-3,-h/2+3-Math.Abs(i-3),"7a4c1c");}
        }
        int left=(int)foot.X-w-20,top=(int)foot.Y-h-22;
        // The light comes from the upper left, so the shade lies on the wall at the right and under the foot.
        for(int j=0;j<h+4;j++){int y=(int)foot.Y+3-j,run=j<h-34?w+13:(int)((w+13)*MathF.Sqrt(Math.Max(0,1-(j-h+34)*(j-h+34)/1700f)));for(int i=0;i<6;i++)frame.Tint((int)foot.X+run+i,y+5,Canvas.Ink("0a0a20"),i<4?.5f:.3f);}
        for(int j=0;j<6;j++)for(int i=-w-8+j;i<w+18-j;i++)frame.Tint((int)foot.X+i,(int)foot.Y+12+j,Canvas.Ink("0a0a20"),j<4?.5f:.3f);
        frame.BlendRect(mirror,new Rect2I(0,0,w*2+40,h+34),new(left,top));
        if(cracked<=0)return;
        V heart=foot-new V(0,48);
        for(int i=0;i<13;i++){
            float a=i*MathF.Tau/13+.4f*(Fleck(i,2)-.5f),reach=(26+46*Fleck(i,4))*cracked;
            V p=heart,way=new(MathF.Cos(a),MathF.Sin(a));
            for(float t=0;t<reach;t++){
                if((int)t%11==10)way=V.Normalize(way+new V(-way.Y,way.X)*(.7f*(Fleck(i,(int)t)-.5f)));
                p+=way;
                if(Math.Abs(p.X-foot.X)>w-2||p.Y>foot.Y-6||p.Y<foot.Y-h+8)break;
                Box((int)p.X+1,(int)p.Y,1,1,"0c1630");Box((int)p.X,(int)p.Y,1,1,"e4f4ff");
            }
        }
        for(int k=1;k<3;k++)for(int i=0;i<60;i++){float a=i*MathF.Tau/60,r=k*13*cracked*(1+.2f*MathF.Sin(i*1.3f));if(i%5<3)Box((int)(heart.X+r*MathF.Cos(a)),(int)(heart.Y+r*MathF.Sin(a)),1,1,"bcdcf0");}
    }
    /// <summary>The reflection inside the mirror. First you see your own back, then it comes to the glass.</summary>
    /// <param name="near">0 is far away in the glass, and 1 stands at the frame.</param>
    void InTheMirror(string weapon,V foot,float near,bool turned)
    {
        string name=Bestiary.All.ContainsKey("Glass "+weapon)?"Glass "+weapon:"Glass sword";
        var kind=Bestiary.All[name];
        // Three sizes, each one modelled again. A pixel of the reflection is as large as a pixel of the room.
        int step=near<.34f?0:near<.8f?1:2,beat=(int)(clock*5)&7;
        float size=.6f+.2f*step;
        var body=Sculpt($"mirror{name}{turned}{step}{beat}",kind.Width,kind.Height,kind.Foot,1,c=>{c.Scale=size;kind.Build(c,new(Bestiary.Calm+beat,turned?Bestiary.Reflects:Bestiary.FromBehind));}).Body;
        int left=(int)foot.X-kind.Width/2,top=(int)(foot.Y-7-22*(1-near))-kind.Foot;
        for(int y=Math.Max(0,(int)foot.Y-MirrorHigh+4-top);y<kind.Height && y+top<=foot.Y-6;y++)for(int x=0;x<kind.Width;x++){
            var ink=body.GetPixel(x,y);
            if(ink.A<=0 || Math.Abs(x+left-foot.X)>MirrorHalf-3)continue;
            frame.Tint(x+left,y+top,ink,.62f+.3f*near);
        }
    }
}
