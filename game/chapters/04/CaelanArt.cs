using Godot;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Threading.Tasks;
using V=System.Numerics.Vector2;

static partial class Bestiary
{
    /// <summary>What Caelan is doing. The frames of <see cref="Pose"/> still give his breath, windup and blow.</summary>
    internal const int Guarded=0,Unguarded=1,Snuffs=2,Listens=3,Hurries=4,Kneels=5,Kindles=6;
    const string Steel1="1c2234 3c485e 6c7c92 a4b4c4 e8f2f8",Steel0="141826 2a3346 4a586e 73839a a4b4c6",Sworn="0f1730 1f2e58 35508c 5b80c0 9cc0ea",SwornFar="0a1022 162242 263a68 3e5c92 6888b8",
        Oath="4a2c18 8a5c28 cf9640 f4cc6c fff4c0",Linen4="3a3036 6a5c5c 9c8c80 c8baa2 ece2cc";
    /// <summary>Where the sword is in one frame: the grip, its angle and its length.</summary>
    internal static (float X,float Y,float Angle,float Length) CaelanSword(Pose p)
    {
        float s=p.Step*.6f;
        return p.Rank switch{
            Snuffs or Kindles=>(-13,-27+s,2.25f,45),
            Listens=>(15,-25,1.32f,45),
            Hurries=>p.Hit>0?(27,-26,-.18f,46):(-15,-21+s,2.98f,46),
            Kneels=>(17,-41,1.57f,45),
            _ when p.Hit>=1=>(28,-31,.12f,47),
            _ when p.Hit>0=>(25,-23,.72f,46),
            _ when p.Wind>0=>(2-14*p.Wind,-38-19*p.Wind,-1.2f-1.35f*p.Wind,46),
            _=>(17,-31+s,.86f,45)};
    }
    static void Oathbound()=>All["Caelan"]=new(210,160,140,18,Caelan);
    /// <summary>The last knight of the kingdom. He has wrapped his boots in cloth, so that nobody hears him.</summary>
    static void Caelan(Clay c,Pose p)
    {
        int mode=p.Rank;
        float s=p.Step,w=p.Wind,h=p.Hit;
        bool kneel=mode==Kneels,run=mode==Hurries;
        float lean=kneel?3:run?9+4*h:-4*w+8*h+(mode is Snuffs or Kindles?4:0),dip=(kneel?17:run?7:0)+2*w+4*h,hip=-27+dip*.75f,sx=lean,sy=-51+dip+p.Breath*.5f;
        var (gx,gy,angle,length)=CaelanSword(p);
        // The cape hangs in deep folds and never touches the ground.
        float flow=run?16:4*h-2*w;
        for(int i=-3;i<=3;i++){
            float hem=sx-7+i*6.4f-flow*(1.1f+.1f*i)+s*(1+.3f*i),low=run?-10-MathF.Abs(i):-3-(i*i%3)*2+(kneel?2:0);
            c.Tube(i%2==0?SwornFar:Sworn,(u,v)=>(int)MathF.Floor(v*3+u+30)%3==0?-1:0,sx-6+i*3.2f,sy-1,4.6f,sx-9+i*4.7f-flow*.4f,(sy+low)*.5f,5.6f,hem,low-4,5.2f);
            c.Line(hem-5,low-1,hem+4,low-1,"cf9640");
        }
        void Leg(int d)
        {
            string metal=d>0?Steel0:Steel1;
            float foot,knee,rise,up=0;
            if(kneel){foot=d>0?14:-15;knee=d>0?15:-2;rise=d>0?-17:-6;}
            else if(run){float a=p.Frame*MathF.Tau/8+(d>0?MathF.PI:0);foot=lean*.3f+MathF.Sin(a)*17;up=Math.Max(0,MathF.Cos(a))*7;knee=(foot+lean)/2+6;rise=-15-up*.6f;}
            else{foot=d*8+(d>0?8:-7)*h-(d<0?5:0)*w;knee=(d*5+foot)/2+2;rise=-14;up=Math.Max(0,-p.Lift*d)*.8f;}
            c.Tube(metal,lean*.5f+d*4.5f,hip,5.6f,knee,rise,4.6f);
            c.Tube(metal,knee,rise,4.4f,foot,-5-up,3.9f);
            c.Ball(knee+1,rise,4.3f,4.2f,metal);c.Spike(Oath,knee+3,rise,-.4f,5,3.2f,3);c.Line(knee-2,rise+4,foot-2,-8-up,d>0?"73839a":"e8f2f8");
            // Cloth, wound round and round.
            c.Tube(Linen4,(u,v)=>(int)(u*9+v)%2==0?-1:0,foot-3,-3.4f-up,3.5f,foot+3,-2.8f-up,3.2f,foot+8,-1.8f-up,2.2f);
            c.Line(foot-4,-6-up,foot-9-s,-5-up,"c8baa2");
        }
        Leg(1);
        bool reach=mode is Snuffs or Kindles;
        // The far arm: a shield, or a hand that goes out to a candle.
        void FarArm()
        {
            float ax=sx+10,ay=sy+3,ex,ey,x,y;
            if(reach)(ex,ey,x,y)=(sx+22,sy+9,sx+37,sy+3+s*.5f);
            else if(mode==Listens)(ex,ey,x,y)=(sx+16,sy+13,sx+9,sy+20);
            else if(kneel)(ex,ey,x,y)=(sx+15,sy+12,gx+1,gy+3);
            else if(mode==Guarded)(ex,ey,x,y)=(sx+16-4*w,sy+13,sx+19-8*w-3*h,sy+15-2*w);
            else(ex,ey,x,y)=(sx+17-8*w,sy+12,h>0?sx+6:w>0?gx+8:sx+17,h>0?sy+17:w>0?gy+5:sy+19);
            c.Tube(Steel0,ax,ay,4.6f,ex,ey,3.9f,x,y,3.2f);c.Ball(ex,ey,4,3.7f,Steel0);c.Spike(Oath,ex+1,ey+2,.9f,4.5f,2.8f,2);
            if(reach){
                // Two fingers and a thumb. He is very careful.
                c.Tube(Steel0,x,y,2,x+5,y-3,1.5f,x+9,y-1,1);c.Tube(Steel0,x,y+1,2,x+5,y+3,1.5f,x+9,y+1,1);
                if(mode==Kindles){c.Tube("3a2018 6e4428 a8703c d8a060 f4d090",x+8,y,1.1f,x+15,y-4,.8f);c.Ball(x+16,y-7,2,3.4f,"c04818 f07828 ffb040 ffe080 fffbe0");}
            }else c.Ball(x,y,3.6f,3.4f,Steel0);
            if(mode!=Guarded||kneel)return;
            // The shield is as high as his chest. The oak on it is worn away.
            c.Plate(Oath,2,x-10,y-17,x+10,y-17,x+11,y+2,x+7,y+13,x,y+20,x-7,y+13,x-11,y+2);
            c.Plate(Sworn,2,(u,v)=>(int)(u*.5f+v*.25f+90)%6==0?-1:0,x-8,y-15,x+8,y-15,x+9,y+2,x+5.5f,y+11,x,y+17,x-5.5f,y+11,x-9,y+2);
            c.Tube(Oath,x,y+10,1.4f,x,y-3,1.3f);foreach(var (a,b,r) in new[]{(0f,-8f,4.4f),(-4f,-4f,3.4f),(4f,-4f,3.4f)})c.Ball(x+a,y+b,r,r*.9f,Oath);
            c.Line(x-6,y-12,x-1,y-6,"1f2e58");c.Line(x+2,y+3,x+6,y+8,"1f2e58");c.Line(x+4,y-13,x+7,y-7,"9cc0ea");
        }
        if(reach)FarArm();
        Leg(-1);
        // Plates over the hips, a tabard with one long gold stripe, and a small bell that is stuffed with cloth.
        for(int d=-1;d<=1;d+=2)c.Plate(d<0?Steel1:Steel0,2,lean*.5f+d*2,hip-5,lean*.5f+d*11,hip-4,lean*.45f+d*13,hip+7,lean*.45f+d*4,hip+9);
        c.Plate(Sworn,2,(u,v)=>(int)MathF.Floor(u*.45f+90)%3==0?-1:0,lean*.6f-6,hip-4,lean*.6f+6,hip-4,lean*.3f+7-s,hip+17,lean*.3f,hip+20,lean*.3f-7-s,hip+17);
        c.Plate(Oath,2,lean*.6f-1.6f,hip-4,lean*.6f+1.6f,hip-4,lean*.3f+1.4f-s*.5f,hip+18,lean*.3f-1.4f-s*.5f,hip+18);
        c.Tube(Steel1,(u,v)=>u is >.40f and <.46f?-2:0,lean*.5f,hip-2,9.6f,(lean*.5f+sx)/2,(hip+sy)/2,9,sx,sy+4,11.8f);
        // Engraved lines follow the breastplate, and old cuts go across them.
        c.Line(sx-7,sy+3,sx-2,sy+11,"3c485e");c.Line(sx+7,sy+3,sx+2,sy+11,"3c485e");c.Line(sx-8,sy+1,sx+8,sy+1,"cf9640");c.Line(sx,sy+3,sx,sy+13,"e8f2f8");
        c.Line(sx-6,sy+9,sx+3,sy+6,"2a3346");c.Line(sx-6,sy+10,sx+3,sy+7,"e8f2f8");
        c.Tube("2a1a18 4a2e24 7a4c34 a87450 d0a078",lean*.5f-9.5f,hip-3,1.8f,lean*.5f,hip-2,2,lean*.5f+9.5f,hip-3,1.8f);c.Ball(lean*.5f,hip-2,2.8f,2.6f,Oath);
        c.Line(lean*.5f-7,hip-1,lean*.5f-8,hip+4,"cf9640");c.Ball(lean*.5f-8,hip+6,2.8f,2.8f,Oath);c.Ball(lean*.5f-8,hip+9,1.6f,1.4f,Linen4);
        if(!reach)FarArm();
        // Broad shoulders with three plates each, and a gold horn on both.
        for(int d=1;d>=-1;d-=2){
            string metal=d>0?Steel0:Steel1;
            c.Tube(Oath,sx+d*12,sy-3,2.2f,sx+d*17,sy-9,1.7f,sx+d*18,sy-15,.6f);
            for(int i=2;i>=0;i--)c.Ball(sx+d*(12+i*1.1f),sy+1+i*2.8f,7.2f-i*.7f,5.2f-i*.4f,metal,d*.35f);
            c.Line(sx+d*7,sy+2,sx+d*17,sy+4,"cf9640");
        }
        // The helm: a flat great helm with a cross of gold and one thin line of light.
        float turn=mode==Listens?-3:reach?1.5f:run?2:1,hx=sx+turn*.8f+(kneel?3:0),hy=sy-13+(kneel?5:0)+2*h;
        c.Tube(Steel0,sx,sy-2,5.4f,hx,hy+7,5);
        // The plume is long, blue, and much too fine for this place.
        for(int i=0;i<6;i++){
            float a=i*.8f,wave=MathF.Sin(p.Frame*MathF.Tau/8-a)*2,back=run?7:h*5-w*3;
            c.Tube(i%2==0?"14304a 24587c 3c88ac 6cbcd4 b8eaf4":"0e2238 1a4260 2c6a8c 4c9ab8 88ccdc",(u,v)=>(int)(u*13+i)%3==0?-1:0,hx-1,hy-9,1.8f,hx-6-i*1.4f,hy-19-i*.7f+i*i*.4f,2.6f,hx-15-i*2-back*.5f,hy-21+i*2.7f+wave*.4f,2.8f,hx-23-i*1.2f-back,hy-14+i*4.6f+wave,1.2f);
        }
        c.Tube(Oath,hx-3,hy-9,1.8f,hx+1,hy-11,2.4f,hx+4,hy-9,1.8f);
        c.Plate(Steel1,2,(u,v)=>u<hx-5?1:u>hx+5?-1:0,hx-8,hy-7,hx-4,hy-10,hx+5,hy-10,hx+9,hy-7,hx+9.5f,hy+5,hx+5,hy+10,hx-4,hy+10,hx-8.5f,hy+5);
        c.Plate(Oath,2,hx+turn-1.3f,hy-10,hx+turn+1.7f,hy-10,hx+turn+1.7f,hy+9,hx+turn-1.3f,hy+9);
        c.Plate(Oath,2,hx-8,hy-4,hx+9,hy-4,hx+9,hy-2.4f,hx-8,hy-2.4f);
        c.Dot(hx-7+turn*.5f,hy-1,14,3,"06060c");
        string eye=w>0||h>0||run?"ffffff":"ffe6a8";
        if(!kneel){c.Dot(hx-5+turn,hy,4,1,eye);c.Dot(hx+2+turn,hy,4,1,eye);}
        for(int i=0;i<3;i++)for(int d=0;d<2;d++)c.Dot(hx-5+d*8+turn*.5f,hy+4+i*2,1,1,"141826");
        // Near arm and sword.
        float ox=sx-10,oy=sy+4,mx=(ox+gx)/2-(w>0?6:3),my=(oy+gy)/2+(w>0?-1:7);
        void Blade()
        {
            float ca=MathF.Cos(angle),sa=MathF.Sin(angle);
            c.Tube("2a1a18 4a2e24 7a4c34 a87450 d0a078",gx-ca*8,gy-sa*8,1.7f,gx+ca*3,gy+sa*3,1.7f);c.Ball(gx-ca*10,gy-sa*10,2.6f,2.6f,Oath);
            c.Plate("28334a 5a6c88 98acc4 d4e4f0 ffffff",2,(u,v)=>{float k=(u-gx)*-sa+(v-gy)*ca;return k<-.4f?1:k>.8f?-1:0;},
                gx+ca*4-sa*2.7f,gy+sa*4+ca*2.7f,gx+ca*(length-7)-sa*2,gy+sa*(length-7)+ca*2,gx+ca*length,gy+sa*length,gx+ca*(length-7)+sa*2,gy+sa*(length-7)-ca*2,gx+ca*4+sa*2.7f,gy+sa*4-ca*2.7f);
            c.Tube(Oath,gx+ca*4-sa*8,gy+sa*4+ca*8,1.5f,gx+ca*4,gy+sa*4,2.2f,gx+ca*4+sa*8,gy+sa*4-ca*8,1.5f);
        }
        if(w>0)Blade();
        c.Tube(Steel1,ox,oy,4.8f,mx,my,4.1f,gx,gy,3.3f);c.Ball(mx,my,4.1f,3.9f,Steel1);c.Spike(Oath,mx-1,my+1,2.4f,4.5f,2.8f,3);
        if(w<=0)Blade();
        c.Ball(gx,gy,3.7f,3.4f,Steel1);
    }
}

// Sir Caelan: he fights in a room that is set for dinner, and he is careful with every plate.
public partial class Room
{
    /// <summary>Caelan himself. Draw his sword's edge again with <see cref="SwordEdge"/> after the dark.</summary>
    void DrawCaelan(V at,int side,Pose pose,bool hurt=false)
    {
        Loom((int)at.X,(int)at.Y,17,62);
        var kind=Bestiary.All["Caelan"];
        var body=Model("Caelan",pose,side).Body;
        frame.BlendRect(hurt?Flash(body):body,new(0,0,kind.Width,kind.Height),new((int)at.X-kind.Width/2,(int)at.Y-kind.Foot));
    }
    /// <summary>The edge of his sword shines in any light. This is the one thing that the dark never hides.</summary>
    /// <param name="shine">1 just before a hard swing: the light runs along the blade.</param>
    void SwordEdge(V at,int side,Pose pose,float shine=0)
    {
        var (gx,gy,angle,length)=Bestiary.CaelanSword(pose);
        float c=MathF.Cos(angle),s=MathF.Sin(angle);
        V grip=at+new V(gx*side,gy),way=new(c*side,s);
        for(float t=6;t<=length;t+=.5f){
            var p=grip+way*t;
            float glint=MathF.Abs(t-6-(clock*46%(length*2.2f)));
            Box((int)MathF.Round(p.X),(int)MathF.Round(p.Y),1,1,glint<4||shine>.5f?"ffffff":"cfe4f6");
        }
        var tip=grip+way*length;
        if(shine>0){
            float t=length*MathF.Min(1,shine*1.1f);var q=grip+way*t;
            int r=3+(int)(6*shine);
            for(int i=-r;i<=r;i++){Box((int)q.X+i,(int)q.Y,1,1,Math.Abs(i)<r/2?"ffffff":"a8d0f0");Box((int)q.X,(int)q.Y+i,1,1,Math.Abs(i)<r/2?"ffffff":"a8d0f0");}
            frame.Glow((int)q.X,(int)q.Y,34,26,Canvas.Ink("d8ecff"),.9f*shine);
        }else{Box((int)tip.X-1,(int)tip.Y,3,1,"ffffff");Box((int)tip.X,(int)tip.Y-1,1,3,"ffffff");}
    }
    /// <summary>One candle on a table.</summary>
    /// <param name="lit">1 burns, 0 is out.</param>
    /// <param name="gust">Bends the flame, from -1 to 1.</param>
    void DinnerCandle(int index,float lit,float gust=0)
    {
        var p=SetTables.Candles[index];
        int x=(int)p.X,y=(int)p.Y;
        // A silver foot, wax with long runs, and a black wick.
        Box(x-5,y+1,11,2,"1a1626");Box(x-4,y,9,2,"8a92a4");Box(x-4,y,4,1,"e4eaf2");Box(x-1,y-4,3,4,"a8b0c0");Box(x-3,y-5,7,2,"8a92a4");Box(x-3,y-5,3,1,"e4eaf2");
        Box(x-2,y-17,5,12,"2c2430");Box(x-1,y-17,4,12,"e8dcc0");Box(x-1,y-17,1,12,"fff8e4");Box(x+2,y-17,1,12,"b0a088");
        Box(x+3,y-14,1,6,"d8ccb0");Box(x-2,y-11,1,5,"f0e6cc");Box(x,y-19,1,2,"1a1018");
        if(lit<=0)return;
        float beat=MathF.Sin(clock*9+index*2)*.6f+MathF.Sin(clock*15+index)*.4f;
        for(int j=0;j<12*lit;j++){
            float t=j/12f,w=(t<.3f?1.4f+t*5:2.9f*(1-t)/.7f)*lit,lean=(gust*7+beat)*t*t;
            for(float k=-w;k<=w;k+=.7f)Box((int)MathF.Round(x+.3f+k+lean),y-19-j,1,1,t<.16f?"6a8ae0":MathF.Abs(k)<w*.45f&&t<.72f?"fffbe0":t<.62f?"ffd060":"f08a30");
        }
        frame.Glow(x,y-20,(int)(52*lit+3*beat),(int)(40*lit+2*beat),Canvas.Ink("ffb050"),.75f*lit);
        frame.Glow(x,y+14,(int)(96*lit),(int)(66*lit),Canvas.Ink("ff9c44"),.30f*lit);
    }
    /// <summary>Smoke from a candle that has just gone out. It leans the way that he went.</summary>
    /// <param name="lean">-1 for left, 1 for right.</param>
    /// <param name="age">Time since it went out, from 0 to 1.</param>
    void CandleSmoke(int index,float lean,float age)
    {
        var p=SetTables.Candles[index]+new V(0,-19);
        if(age<.5f){Box((int)p.X,(int)p.Y,1,1,"ff8040");Box((int)p.X,(int)p.Y-1,1,1,"c04020");}
        float tall=62*MathF.Min(1,age*3+.25f);
        uint core=Canvas.Bits("e8e2ec"),edge=Canvas.Bits("a49cb4");
        for(float t=0;t<tall;t+=.6f){
            float u=t/62,bend=lean*46*u*u+4*u*MathF.Sin(t*.16f-clock*2.6f+index),w=.8f+u*2.4f;
            int weight=Part((1-age)*(1-u*.7f)*.85f);
            for(float k=-w;k<=w;k+=.8f)frame.Tint((int)(p.X+bend+k),(int)(p.Y-t),MathF.Abs(k)<w*.5f?core:edge,weight);
        }
    }
    /// <summary>An amount from 0 to 1 as the weight of a tint.</summary>
    static int Part(float amount)=>(int)(Math.Clamp(amount,0,1)*256);
    static readonly float[] steam=System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(System.Linq.Enumerable.Range(0,17),j=>{float t=j/17f;return .34f*MathF.Sin(t*MathF.PI);}));
    /// <summary>Steam from a plate. The dinner is still warm.</summary>
    void DinnerSteam()
    {
        uint ink=Canvas.Bits("d8d0dc");
        for(int n=0;n<SetTables.Plates.Length;n++)for(int i=0;i<2;i++){
            var p=SetTables.Plates[n];
            float thick=.6f+.4f*MathF.Sin(clock+n*2+i);
            for(int j=0;j<17;j++){float x=p.X-3+i*5+2.4f*MathF.Sin(j*.45f-clock*2+n+i);frame.Tint((int)x,(int)p.Y-5-j,ink,Part(steam[j]*thick));}
        }
    }
    /// <summary>A plate that has been broken.</summary>
    /// <param name="age">0 to 1 while the pieces fly.</param>
    void BrokenPlate(int index,float age)
    {
        var p=SetTables.Plates[index];
        for(int y=-5;y<=3;y++)for(int x=-10;x<=10;x++)if(x*x/110f+y*y/20f<1)Box((int)p.X+x,(int)p.Y+y,1,1,(x^y&1)==0?"5e2032":"6c2438");
        for(int i=0;i<9;i++){
            float a=i*.7f+index,d=(5+Speck(i,index+7)*13)*MathF.Min(1,age*2),hop=age<1?14*MathF.Sin(MathF.PI*MathF.Min(1,age*1.4f))*Speck(i,3):0;
            int x=(int)(p.X+d*MathF.Cos(a)),y=(int)(p.Y+d*.45f*MathF.Sin(a)-MathF.Max(0,hop)),w=3+i%3;
            for(int j=0;j<3;j++)Box(x-w/2+j*(i%2),y+j,Math.Max(1,w-j*2),1,j==0?"fffaf0":"c4bcb0");
            Box(x-w/2,y+3,w,1,"2c1420");
        }
    }
    /// <summary>A noise. The rings run out over the floor, and he hears where they began.</summary>
    /// <param name="age">0 to 1.</param>
    void NoiseRings(V at,float age)
    {
        for(int k=0;k<4;k++){
            float r=(age*1.25f-k*.14f)*170;
            if(r<=2)continue;
            float fade=1-age*.75f-k*.12f;
            if(fade<=0)continue;
            int n=(int)(r*4.4f),weight=Part(fade),less=Part(fade*.6f);
            uint ink=Canvas.Bits(k==0?"fff2d0":"e8c890"),low=Canvas.Bits("d8b888");
            for(int i=0;i<n;i++){
                if(i%9>5)continue;
                float a=i*MathF.Tau/n;
                int x=(int)(at.X+r*MathF.Cos(a)),y=(int)(at.Y+r*.62f*MathF.Sin(a));
                if(y>SetTables.WallFoot){frame.Tint(x,y,ink,weight);frame.Tint(x+1,y,ink,weight);}
                if(k==0&&y>SetTables.WallFoot)frame.Tint(x,y+1,low,less);
            }
        }
    }
    // The light of the candles for every pixel, and how far each pixel then goes towards the night and towards orange.
    readonly float[] candleLight=new float[View.Width*View.Height],candleFire=new float[View.Width*View.Height];
    readonly uint[] candleShade=new uint[View.Width*View.Height],heroShade=new uint[View.Width];
    readonly float[] heroLight=new float[View.Width];
    readonly float[] shadePowers=new float[6];
    float shadeAmount=-1;
    /// <summary>The dark in the room. Each candle keeps a pool of its own, and yours is small but never goes out.</summary>
    /// <param name="amount">0 is the room as painted. 1 is the last part.</param>
    /// <param name="hero">Where the traveller's own light is. It reaches 58 and never burns like a candle.</param>
    /// <param name="powers">How strong each candle is.</param>
    void CandleDark(float amount,V hero,float[] powers)
    {
        const float Reach=58,Power=.72f;
        uint night=Canvas.Bits("06050e"),warm=Canvas.Bits("ff9a48");
        bool same=powers.AsSpan().SequenceEqual(shadePowers);
        // The candles stand still, so their light changes only when one goes out or is lit.
        if(!same || shadeAmount!=amount){
            powers.CopyTo(shadePowers,0);
            bool light=!same || shadeAmount<0;
            shadeAmount=amount;
            Parallel.For(0,View.Height,j=>{
                int at=j*View.Width;
                var pool=candleLight.AsSpan(at,View.Width);var fire=candleFire.AsSpan(at,View.Width);
                if(light){
                    pool.Clear();fire.Clear();
                    for(int i=0;i<6;i++)if(powers[i]>.05f)Pool(j,SetTables.Candles[i]+new V(0,8),SetTables.Light,powers[i],pool,powers[i]>=1?fire:default);
                }
                Shades(j,amount,pool,fire,candleShade.AsSpan(at,View.Width));
            });
        }
        var pixels=frame.Pixels;
        for(int j=0;j<View.Height;j++){
            int at=j*View.Width;
            var shade=candleShade.AsSpan(at,View.Width);
            float dy=(j+View.Top-hero.Y)/.72f;
            if(MathF.Abs(dy)<Reach+1){
                // His own light moves with him. Whole vectors of 16 pixels keep the ordered edge in step.
                int from=Math.Clamp((int)(hero.X-Reach-View.Left)-2,0,View.Width)&~15,to=Math.Min(View.Width,Math.Clamp((int)(hero.X+Reach-View.Left)+3,0,View.Width)+15&~15);
                if(to>from){
                    shade.CopyTo(heroShade);
                    candleLight.AsSpan(at,View.Width).CopyTo(heroLight);
                    Pool(j,hero,Reach,Power,heroLight,default);
                    Shades(j,amount,heroLight.AsSpan(from,to-from),candleFire.AsSpan(at+from,to-from),heroShade.AsSpan(from,to-from));
                    shade=heroShade;
                }
            }
            Canvas.Mix(pixels.AsSpan(at,View.Width),night,warm,shade);
        }
    }
    // One light on one row of the window.
    static void Pool(int j,V at,float reach,float power,Span<float> pool,Span<float> fire)
    {
        int wide=Vector<float>.Count;
        float dy=(j+View.Top-at.Y)/.72f;
        if(MathF.Abs(dy)>=reach+1)return;
        int from=Math.Clamp((int)(at.X-reach-View.Left)-2,0,View.Width)&~15,to=Math.Min(View.Width,Math.Clamp((int)(at.X+reach-View.Left)+3,0,View.Width)+15&~15);
        Span<float> across=stackalloc float[wide];
        for(int i=0;i<wide;i++)across[i]=View.Left+from+i;
        var x=new Vector<float>(across);
        Vector<float> cx=new(at.X),high=new(dy*dy),far=new(reach),one=Vector<float>.One;
        for(int i=from;i<to;i+=wide,x+=new Vector<float>(wide)){
            var dx=x-cx;
            var d=one-Vector.SquareRoot(dx*dx+high)/far;
            Vector.Max(new Vector<float>(pool[i..]),Vector.Min(one,d*1.9f)*power).CopyTo(pool[i..]);
            // A full light is a candle, and a candle is orange.
            if(!fire.IsEmpty)Vector.Max(new Vector<float>(fire[i..]),d).CopyTo(fire[i..]);
        }
    }
    // Flat steps with an ordered edge, like the other light in the game.
    static void Shades(int j,float amount,ReadOnlySpan<float> pool,ReadOnlySpan<float> fire,Span<uint> shade)
    {
        int wide=Vector<float>.Count,down=j+View.Top&1;
        Span<float> steps=stackalloc float[wide];
        for(int i=0;i<wide;i++)steps[i]=((i&1)*2+down*3&3)*.25f;
        Vector<float> grain=new(steps),soft=grain*.2f,one=Vector<float>.One,strong=new(amount),none=Vector<float>.Zero;
        for(int i=0;i<pool.Length;i+=wide){
            var light=Vector.Min(one,Vector.Floor(new Vector<float>(pool[i..])*6f+grain)/new Vector<float>(6));
            var dark=Vector.Min(one,Vector.Max(none,strong*(one-light)*.93f))*256f;
            var glow=Vector.Min(one,Vector.Max(none,Vector.Floor(Vector.Min(one,new Vector<float>(fire[i..])*1.7f+soft)*5f)*.034f*strong))*256f;
            (Vector.AsVectorUInt32(Vector.ConvertToInt32(dark))|Vector.AsVectorUInt32(Vector.ConvertToInt32(glow))<<8).CopyTo(shade[i..]);
        }
    }
    /// <summary>He is waiting in the dark, and only his sword gives him away.</summary>
    void WaitingEdge(V at,int side,Pose pose)
    {
        SwordEdge(at,side,pose);
        var kind=Bestiary.All["Caelan"];
        // A rim of light along his shape, as faint as it can be and still be seen.
        var body=Canvas.Read(Model("Caelan",pose,side).Body);
        var bits=body.Pixels;
        uint rim=Canvas.Bits("6c7ca4");
        for(int y=1;y<kind.Height-1;y++)for(int x=1,i=y*body.Width+1;x<kind.Width-1;x++,i++){
            if(bits[i]>>24==0||bits[i-side]>>24>0&&bits[i-body.Width]>>24>0)continue;
            frame.Tint((int)at.X-kind.Width/2+x,(int)at.Y-kind.Foot+y,rim,(int)(.34f*256));
        }
    }
}
