using Godot;
using System;
using System.Threading.Tasks;
using V=System.Numerics.Vector2;
using System.Runtime.CompilerServices;

// Captain Silas Blackwake: drowned, polite and very patient. His ship sails, but not on water.
static partial class Bestiary
{
    const string SeaCoat="0b0c20 1a2046 2f3a72 5361a4 96a4dc",CoatOld="0a0b1a 15183a 262e5c 414c86 6f7cb4",Weed="0c2630 1c484e 357674 68b0a2 b8ecd2",
        Drowned="21404c 48747c 7fb0ac b8dcd0 ecfff4",SeaBrass="331f18 74461f b87c30 e6b655 fff0a8",Pearl="2e5566 5e93a0 9fd6d2 dcf8ee ffffff",HatPlume="3a0f1c 74202a b5403a e27a54 ffc08a";
    internal readonly record struct SilasPose(float HandX=25,float HandY=-46,float Blade=.95f,float OffX=-25,float OffY=-42,float Lean=0,float Drop=0,float Sway=0,int Hat=0,bool Asleep=false,int Glow=0);
    static int CoatFolds(float u,float v)=>MathF.Cos(u*.62f+v*.03f)>.62f?1:MathF.Cos(u*.62f+v*.03f)<-.55f?-1:0;
    internal static void Silas(Clay c,SilasPose p)
    {
        float l=p.Lean,y=p.Drop,s=p.Sway;
        // The coat has no feet under it, only wet rags that never touch the deck.
        for(int i=-5;i<=5;i++)c.Spike(i%2==0?CoatOld:SeaCoat,i*5+l*.1f,-10,MathF.PI/2+s*.1f*MathF.Sin(i*1.3f)+i*.03f,12+(i*i*7%6),7,1);
        c.Plate(CoatOld,1,CoatFolds,-13+l*.8f,-66+y,13+l*.8f,-66+y,27,-9,20,-4,0,-8,-20,-4,-27,-9);
        Arm(-1,p.OffX,p.OffY);
        // Front panels, with the lining between them.
        c.Plate(Weed,0,-5+l*.6f,-54+y,5+l*.6f,-54+y,9,-8,-9,-8);
        c.Plate(SeaCoat,2,CoatFolds,-15+l*.8f,-70+y,-1+l*.8f,-70+y,-4+l*.3f,-36,-8,-7,-25,-7,-19+l*.4f,-38);
        c.Plate(SeaCoat,2,CoatFolds,1+l*.8f,-70+y,15+l*.8f,-70+y,19+l*.4f,-38,25,-7,8,-7,4+l*.3f,-36);
        for(int d=-1;d<=1;d+=2){
            c.Line(d*(1.5f+l*.0f)+l*.7f,-66+y,d*5+l*.25f,-34,"e6b655");c.Line(d*5+l*.25f,-34,d*8.5f,-8,"b87c30");
            for(int i=0;i<6;i++){float t=i/5f;float bx=d*(5.5f+t*6)+l*(.7f-t*.6f),by=-62+y*(1-t)+t*48;c.Ball(bx,by,1.7f,1.7f,SeaBrass);c.Dot(bx-1,by-1,1,1,"fff0a8");}
        }
        // A belt, a buckle, and a purse that is still full.
        c.Plate(SeaBrass,0,-17+l*.5f,-43+y*.5f,17+l*.5f,-43+y*.5f,18+l*.45f,-38+y*.5f,-18+l*.45f,-38+y*.5f);
        c.Plate(SeaBrass,3,-4+l*.5f,-44+y*.5f,4+l*.5f,-44+y*.5f,4+l*.5f,-37+y*.5f,-4+l*.5f,-37+y*.5f);c.Dot(-2+l*.5f,-42+y*.5f,4,3,"1a2046");
        // Shells grow on him.
        foreach(var (bx,by,r) in new[]{(-19f,-20f,3f),(-15f,-15f,2.2f),(-21f,-14f,2f),(17f,-26f,2.6f),(20f,-21f,2f),(12f,-12f,2.4f)}){c.Ball(bx,by,r,r,Drowned);c.Dot(bx-.5f,by-.5f,1,1,"0b0c20");}
        for(int d=-1;d<=1;d+=2){
            c.Ball(d*15+l*.85f,-69+y,8,5.4f,SeaBrass);
            for(int i=0;i<5;i++)c.Line(d*(10+i*2.4f)+l*.85f,-66+y,d*(10+i*2.4f)+l*.85f+s*.4f,-61+y,i%2==0?"e6b655":"b87c30");
        }
        c.Tube(Drowned,l*.9f,-68+y,5,l,-77+y,4.6f);
        c.Plate(SeaCoat,3,-9+l*.85f,-71+y,-3+l,-79+y,-1+l,-69+y);c.Plate(SeaCoat,2,9+l*.85f,-71+y,3+l,-79+y,1+l,-69+y);
        // The face is far away under the hat.
        float fx=l+(p.Hat>0?1:0),fy=-83+y;
        c.Ball(fx,fy,9.4f,11,Drowned);
        c.Soft=true;c.Ball(fx-4,fy+3,3.4f,3,Drowned);c.Ball(fx+4,fy+3,3.4f,3,Drowned);c.Soft=false;
        for(int d=-1;d<=1;d+=2){
            c.Ball(fx+d*4,fy-1,2.8f,p.Asleep?1.2f:2.8f,"05060f 080a18 0c0f22 11152c 171c38");
            if(p.Asleep)c.Line(fx+d*4-2,fy,fx+d*4+2,fy,"48747c");else{c.Dot(fx+d*4,fy-1,1,1,"ffffff");c.Dot(fx+d*4-1,fy,1,1,"8fe0e0");}
        }
        c.Line(fx,fy,fx+1,fy+4,"48747c");c.Dot(fx-1,fy+4,3,1,"48747c");
        c.Dot(fx-6,fy-5,1,1,"ffffff");c.Dot(fx+6,fy+4,1,1,"b8ecff");c.Dot(fx+2,fy-7,1,1,"ffe8b0");
        // A beard of weed. It moves as if he were still under water.
        for(int i=0;i<11;i++){
            int k=i%2==0?i/2:10-i/2;float u=(k-5)*1.9f,long_=22+(k*k*5%11)-Math.Abs(k-5)*1.4f,w=s*(1.4f+k%3*.7f)*MathF.Sin(k*1.1f+s);
            c.Tube(Weed,fx+u,fy+5+Math.Abs(k-5)*-.5f,2.6f,fx+u*1.35f+w*.5f,fy+5+long_*.5f,2.2f,fx+u*1.5f+w*1.5f,fy+5+long_,.9f);
            if(k%3==1)c.Ball(fx+u*1.35f+w*.5f,fy+6+long_*.5f,1.5f,1.5f,Pearl);
        }
        c.Tube(Weed,fx-1,fy+7,2.4f,fx-8,fy+9+s*.3f,2,fx-12,fy+7+s,1);c.Tube(Weed,fx+1,fy+7,2.4f,fx+8,fy+9-s*.3f,2,fx+12,fy+7-s,1);
        if(p.Hat==0)Hat(c,fx,fy-12,0);
        else for(int i=-3;i<=3;i++)c.Tube(Weed,fx+i*2,fy-8+Math.Abs(i)*.8f,2,fx+i*3.2f,fy-2+Math.Abs(i),1);
        Arm(1,p.HandX,p.HandY);
        if(p.Hat==1)Hat(c,p.HandX+4,p.HandY-1,.5f);

        void Arm(int d,float hx,float hy)
        {
            float sx=l*.85f+d*15,sy=-66+y,ex=(sx+hx)/2+d*5,ey=(sy+hy)/2+5;
            if(d>0 && p.Hat==0)Saber(c,hx,hy,p.Blade,p.Glow);
            c.Tube(SeaCoat,(u,v)=>(int)(u*11)%4==0?-1:0,sx,sy,6.4f,ex,ey,5.6f,hx-(hx-ex)*.22f,hy-(hy-ey)*.22f,6);
            c.Ball(hx-(hx-ex)*.25f,hy-(hy-ey)*.25f,5.6f,5,CoatOld);
            c.Ball(hx-(hx-ex)*.12f,hy-(hy-ey)*.12f,4.4f,4,SeaBrass);
            c.Ball(hx,hy,4,3.6f,Drowned);
            for(int i=0;i<3;i++)c.Dot(hx-1+i,hy+1+i%2,1,2,"48747c");
        }
    }
    /// <summary>The Corsair's Fang. It gets brighter with each step of the wait.</summary>
    internal static void Saber(Clay c,float x,float y,float a,int glow)
    {
        float cos=MathF.Cos(a),sin=MathF.Sin(a);
        (float,float) At(float u,float v)=>(x+cos*u-sin*v,y+sin*u+cos*v);
        string ramp=glow==2?"7fd8e0 c8fff4 f4fffc ffffff ffffff":glow==1?"3f8c9c 7fd8d8 c4fff0 f4fffc ffffff":Pearl;
        var p=new float[36];int n=0;
        void Add(float u,float v){var (a1,b1)=At(u,v);p[n++]=a1;p[n++]=b1;}
        for(int i=0;i<=8;i++){float t=i/8f;Add(4+t*50,-2.6f-MathF.Sin(t*2.1f)*7+t*t*3);}
        for(int i=8;i>=0;i--){float t=i/8f;Add(4+t*50,(i==8?-2.6f-MathF.Sin(2.1f)*7+3:2.4f-MathF.Sin(t*2.1f)*6+t*t*1.5f));}
        c.Plate(ramp,2,p);
        for(int i=1;i<8;i++){float t=i/8f;var (u,v)=At(4+t*48,-.4f-MathF.Sin(t*2.1f)*6.4f+t*t*2);c.Dot(u,v,1,1,i%2==0?"ffffff":"48747c");}
        var (g1,g2)=At(3,-6);var (h1,h2)=At(3,6);var (k1,k2)=At(-6,5);
        c.Tube(SeaBrass,g1,g2,2,h1,h2,2.2f,k1,k2,1.6f);
    }
    internal static void Hat(Clay c,float x,float y,float turn)
    {
        float t=turn*10;
        c.Ball(x-1,y-1+t*.2f,24,6.4f,SeaCoat,-.06f+turn*.4f,(u,v)=>MathF.Abs(u*u+v*v-.74f)<.12f?1:0);
        c.Plate(SeaCoat,2,(u,v)=>(int)MathF.Floor(u*.5f+40)%5==0?-1:0,x-12,y-3,x+11,y-3,x+14,y-19,x+4,y-22,x-6,y-20,x-14,y-22);
        c.Plate(SeaBrass,2,x-13,y-4,x+12,y-4,x+12,y-9,x-13,y-9);
        c.Ball(x,y-7,4.4f,4.4f,Pearl);c.Dot(x-2,y-8,2,2,"0b0c20");c.Dot(x+1,y-8,2,2,"0b0c20");c.Dot(x-1,y-5,3,1,"0b0c20");
        c.Tube(HatPlume,(u,v)=>(int)(u*22)%3==0?-1:v>0?-1:0,x+9,y-9,2,x+20,y-24,5,x+33,y-27,4,x+41,y-20,1);
        c.Line(x+10,y-10,x+20,y-24,"ffc08a");c.Line(x+20,y-24,x+34,y-27,"ffc08a");
    }
    /// <param name="a">The way that the point flies.</param>
    internal static void Grapnel(Clay c,float a)
    {
        float cos=MathF.Cos(a),sin=MathF.Sin(a);
        float X(float u,float v)=>cos*u-sin*v;float Y(float u,float v)=>sin*u+cos*v;
        c.Tube(Pearl,X(-16,0),Y(-16,0),2.2f,X(0,0),Y(0,0),2.8f,X(9,3),Y(9,3),3.2f,X(12,10),Y(12,10),3,X(6,16),Y(6,16),2.6f,X(-2,13),Y(-2,13),1.4f);
        c.Spike(Pearl,X(-1,13),Y(-1,13),a-2.5f,8,5,4);
        c.Ball(X(-17,0),Y(-17,0),3.4f,3.4f,SeaBrass);c.Ball(X(-17,0),Y(-17,0),1.4f,1.4f,"05060f 080a18 0c0f22 11152c 171c38");
    }
    internal static void Mast(Clay c)
    {
        Func<float,float,int> grain=(u,v)=>(int)(u*40)%9==0?-1:MathF.Abs(v+.2f)<.08f?-1:MathF.Sin(u*60+v*9)>.9f?-1:0;
        c.Ball(0,-1,15,6,"1c1016 34201e 573428 805238 b07e52");
        c.Tube("1f1118 3f2320 6b3d2a 9a6240 cc9a68",grain,0,0,9,0,-90,8,0,-200,7);
        foreach(int y in new[]{-12,-15,-18,-74,-77})c.Tube("2a2220 57483a 8a7656 bba57a e6d6a6",-9,y,1.8f,0,y+2,2.2f,9,y,1.8f);
        c.Plate(Cast,2,-10,-44,10,-44,10,-38,-10,-38);c.Dot(-7,-42,2,2,"c6bfb8");c.Dot(5,-42,2,2,"827f88");
        // Older cuts: he has stood here before.
        for(int i=0;i<4;i++)c.Line(-6+i%2*3,-30-i*3,2+i%2*3,-32-i*3,"1f1118");
    }
}

public partial class Room
{
    /// <summary>Fog: pale, woven, and never the same twice.</summary>
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    void Mist(float cx,float cy,float rx,float ry,float amount,string hex="9fc4cc")
    {
        uint ink=Canvas.Bits(hex);
        for(int j=(int)-ry;j<=ry;j++)for(int i=(int)-rx;i<=rx;i++){
            float d=1-(i*i/(rx*rx)+j*j/(ry*ry));if(d<=0)continue;
            int x=(int)cx+i,y=(int)cy+j;
            float level=MathF.Floor(d*5+(((x&1)*2+(y&1)*3)&3)*.25f+MathF.Sin(x*.09f+clock)*.4f)/5;
            if(level>0)frame.Tint(x,y,ink,Canvas.Weight(Math.Min(1,level)*amount));
        }
    }
    void DrawSilas(SilasBlackwake man)
    {
        bool gone=man.Beaten;float after=man.Past?99:man.After;
        // The deck stays broken.
        for(int i=0;i<man.Broken;i++){
            var blow=man.Blows.Find(b=>b.Kind=="deck");
            if(blow!=null && !blow.Landed && i==man.Broken-1 || sculpts.ContainsKey("hole"+i))continue;
            sculpts["hole"+i]=default;
            StarHole(new(bossHall),SilasBlackwake.Holes[i].At,SilasBlackwake.Holes[i].Half,i);
        }
        foreach(var blow in man.Blows)Broadside(blow);
        // The helm turns by itself.
        Helm(240,-8,clock*.35f+MathF.Sin(clock*.7f)*.5f);
        foreach(var mast in SilasBlackwake.Masts)Sorted(mast.Y,()=>{
            frame.Contact((int)mast.X,(int)mast.Y,17,7,.6f);
            Lay(Sculpt("mast",40,214,204,1,Bestiary.Mast),204,(int)mast.X,(int)mast.Y+3);
            // A green lantern that burns without oil.
            float swing=MathF.Sin(clock*1.3f+mast.X)*2;int lx=(int)(mast.X+(mast.X<240?15:-15)+swing),ly=(int)mast.Y-78;
            Streak(mast.X,ly-10,lx,ly-6,1,"8a7656");Box(lx-3,ly-6,7,2,"b87c30");Box(lx-4,ly-4,9,9,"331f18");Box(lx-3,ly-3,7,7,"68b0a2");Box(lx-1,ly-2,3,5,"ecfff4");Box(lx-3,ly+5,7,2,"74461f");
            frame.Glow(lx,ly,34,28,Canvas.Ink("7fe8d0"),.55f+.06f*MathF.Sin(clock*7+mast.X));
        });
        if(gone && after>8.5f)Keepsake(man);
        else Captain(man,after);
        // Fog drifts over the planks.
        nearer.Add(()=>{
            for(int i=0;i<6;i++){float t=(clock*.013f+i*.173f)%1;Mist(-90+t*680,30+i*47%250,70+i*9%40,11+i%3*4,.17f);}
        });
    }
    void Captain(SilasBlackwake man,float after)
    {
        bool gone=man.Beaten;
        var at=Shaken(man.Body);
        float bob=man.State==SilasBlackwake.Do.Still?0:MathF.Sin(clock*2)*1.5f;
        int beat=(int)(clock*4)&7;float s=MathF.Sin(beat*MathF.Tau/8)*1.6f;
        int q=Math.Min(3,(int)(man.Part*4));float t=q/3f;
        var state=man.State;
        // In the wait nothing on him moves. That is the warning.
        string key;Bestiary.SilasPose pose;
        if(gone){
            int b=after<1?0:after<2.2f?1:after<4.6f?2:3;
            key="end"+b+(b==1||b==3?0:beat);pose=b switch{0=>new(26,-20,1.3f,-20,-26,6,6,s,0,true),1=>new(18,-76,1.3f,-24,-40,0,0,0,0),2=>new(27,-46,0,-22,-40,9,7,s,1,true),_=>new(27,-50,0,-24,-40,1,0,0,1)};
        }else if(man.Dizzy>0){key="dizzy"+beat;pose=new(24+s,-24,1.4f,-24-s,-26,s*3,5,s,0,true);}
        else switch(state){
            case SilasBlackwake.Do.Still:key="still"+man.Depth;pose=new(-6,-50,-2.75f,-22,-46,-3,2,0,0,false,man.Depth);break;
            case SilasBlackwake.Do.Draw:key=$"draw{man.Depth}{q}";pose=new(-6-10*t,-50-8*t,-2.75f+.35f*t,14*t-22,-46,-3+9*t,2+2*t,1,0,false,man.Depth);break;
            case SilasBlackwake.Do.Cut:key="cut"+man.Depth;pose=new(37,-50,-.08f,-26,-54,11,3,-2,0,false,man.Depth);break;
            case SilasBlackwake.Do.Sunk:key="sunk"+beat;pose=new(31,-32,1.12f,20,-36,12,7,s,0,false);break;
            case SilasBlackwake.Do.Rattle:key=$"rattle{beat}{(int)(clock*20)%2}";pose=new(-14,-38,2.3f,-30+(int)(clock*20)%2*2,-74,-2,0,s,0,false);break;
            case SilasBlackwake.Do.Stuck:key="stuck"+beat;pose=new(-10,-34,2.2f,28,-60,-6+s,3,s,0,false);break;
            case SilasBlackwake.Do.Drag:key="drag"+q;pose=new(-10,-34,2.2f,28-34*t,-62,4-10*t,2,1,0,false);break;
            case SilasBlackwake.Do.Guns:key="guns"+beat;pose=new(20,-92,-1.25f,-25,-42,-2,0,s,0,false);break;
            case SilasBlackwake.Do.Break:key="stamp"+q;pose=new(24,-60+22*t,1.5f,-25,-60+20*t,2,3*t,s,0,false);break;
            default:key="walk"+beat;pose=new(25,-46+s*.6f,.95f,-25,-42-s*.6f,s*.8f,0,s,0,false);break;
        }
        var model=Sculpt("silas"+key,170,164,140,man.Side,c=>Bestiary.Silas(c,pose));
        int fade=gone?(int)(Math.Clamp((after-5.6f)/2.8f,0,1)*7):0;
        if(fade>0)model=Fading("silas"+key+man.Side,model,fade);
        int x=(int)at.X,y=(int)(at.Y-3+bob);
        // The chain leaves his hand.
        var hook=man.Blows.Find(b=>b.Kind=="hook");
        V hand=new(x+man.Side*(state==SilasBlackwake.Do.Rattle?-30:28),y-62);
        V? point=null;float angle=0;bool taut=false;
        if(!gone && state==SilasBlackwake.Do.Rattle)point=null;
        else if(!gone && (state is SilasBlackwake.Do.Stuck or SilasBlackwake.Do.Drag)){
            var goal=man.Goal-new V(0,man.Caught!=null?34:10);
            if(state==SilasBlackwake.Do.Drag)goal=man.Pulls?visit.Feet-new V(0,14):V.Lerp(goal,hand,man.Part);
            point=goal;angle=MathF.Atan2(goal.Y-hand.Y,goal.X-hand.X);taut=true;
        }
        Sorted(man.Body.Enemy.Y,()=>{
            frame.Contact(x,(int)at.Y,30,9,.38f);
            Mist(x,at.Y,38,8,.34f,"a8e0dc");
            if(state==SilasBlackwake.Do.Cut)for(int i=3;i>0;i--){
                // He leaves himself behind on the way.
                var old=V.Lerp(man.From,at,1-i*.28f);
                Lay(Fading("silas"+key+man.Side,model,3+i),140,(int)old.X,(int)old.Y-3);
            }
            Lay(model,140,x,y,man.Body.Flash>.09f && !gone);
            if(man.Dizzy>0)Stars(x,y-122);
        });
        if(state==SilasBlackwake.Do.Rattle && !gone)Sorted(man.Body.Enemy.Y+1,()=>{
            // It swings faster and faster over his head.
            float turn=clock*(9+man.Part*9)*man.Side;var top=hand+new V(MathF.Cos(turn)*30,-20+MathF.Sin(turn)*11);
            Links(hand,top,2);Lay(Hook(turn+(man.Side>0?1.4f:-1.4f)),24,(int)top.X,(int)top.Y);
        });
        if(point is {} end)Sorted(Math.Max(man.Body.Enemy.Y,man.Goal.Y)+2,()=>{
            Links(hand,end,taut && state==SilasBlackwake.Do.Stuck?2+MathF.Sin(clock*30)*1.5f:3);
            Lay(Hook(angle),24,(int)end.X,(int)end.Y);
            if(man.Caught!=null)for(int i=0;i<4;i++)Box((int)end.X-7+i*4,(int)(end.Y+6+(clock*3+i*.3f)%1*16),2,1,"cc9a68");
        });
        if(state is SilasBlackwake.Do.Still or SilasBlackwake.Do.Draw && !gone){
            // Each step of the wait lights one more ring, and the air goes quiet.
            int depth=man.Depth;
            frame.Glow(x,y-52,26+depth*14,24+depth*12,Canvas.Ink(depth==2?"d8fff8":"7fe8e0"),.3f+depth*.3f);
            nearer.Add(()=>{
                float since=man.State==SilasBlackwake.Do.Still?depth==2?man.T-2:depth==1?man.T-1:man.T:1;
                if(since<.3f){float r=8+since*150;for(int i=0;i<28;i++){float a=i*MathF.Tau/28;Box((int)(x+MathF.Cos(a)*r),(int)(y-52+MathF.Sin(a)*r*.6f),2,1,depth==2?"ffffff":"b8ecd2");}}
                for(int i=0;i<=depth;i++){int gx=x-8+i*8,gy=y-134;Box(gx-1,gy,3,1,"ffffff");Box(gx,gy-1,1,3,"ffffff");Box(gx-2,gy,5,1,"7fd8d8");Box(gx,gy-2,1,5,"7fd8d8");Box(gx,gy,1,1,"ffffff");}
            });
        }
        (Image Body,int Crown) Hook(float a){int k=(int)MathF.Round(a/(MathF.Tau/24))&0xffff;k=((int)MathF.Round(a/(MathF.Tau/24))%24+24)%24;return Sculpt("hook"+k,48,48,24,1,c=>Bestiary.Grapnel(c,k*MathF.Tau/24));}
    }
    void Links(V a,V b,float sag)
    {
        int count=Math.Max(2,(int)(V.Distance(a,b)/5));
        for(int i=0;i<=count;i++){
            float t=i/(float)count;int x=(int)(a.X+(b.X-a.X)*t),y=(int)(a.Y+(b.Y-a.Y)*t+4*t*(1-t)*sag);
            if(i%2==0){Box(x-2,y-1,5,4,"21404c");Box(x-1,y,3,2,"b8dcd0");Box(x-1,y,1,1,"ffffff");}else{Box(x-1,y-1,3,3,"21404c");Box(x,y,1,1,"7fb0ac");}
        }
    }
    /// <summary>The same picture with more and more holes: 0 is whole, 7 is gone.</summary>
    (Image Body,int Crown) Fading(string key,(Image Body,int Crown) model,int step)
    {
        key+="fade"+step;
        if(sculpts.TryGetValue(key,out var made))return made;
        var copy=(Image)model.Body.Duplicate();
        for(int y=0;y<copy.GetHeight();y++)for(int x=0;x<copy.GetWidth();x++){
            var ink=copy.GetPixel(x,y);if(ink.A==0)continue;
            int hash=((x&3)*5+(y&3)*11+(x>>2)*3+(y>>2)*7)%8;
            copy.SetPixel(x,y,hash<step?new Color(0,0,0,0):new Color(ink.R*.8f,Math.Min(1,ink.G*.9f+.08f),Math.Min(1,ink.B*.9f+.1f),ink.A));
        }
        return sculpts[key]=(copy,model.Crown);
    }
    // Only the hat stays, on the planks where he bowed.
    void Keepsake(SilasBlackwake man)
    {
        var at=man.Past?new V(240,104):man.Body.Enemy;
        Sorted(at.Y,()=>{
            frame.Contact((int)at.X,(int)at.Y,22,6,.5f);
            Lay(Sculpt("hat",100,60,48,1,c=>Bestiary.Hat(c,0,-4,0)),48,(int)at.X,(int)at.Y+2);
            Mist(at.X,at.Y+3,34,6,.25f,"a8e0dc");
        });
    }
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    void Helm(int cx,int cy,float turn)
    {
        for(int y=-23;y<=23;y++)for(int x=-23;x<=23;x++){
            float d=MathF.Sqrt(x*x+y*y);if(d>23)continue;
            float a=MathF.Atan2(y,x)-turn,near=MathF.Abs(MathF.IEEERemainder(a,MathF.Tau/8))*d;
            bool rim=d is >11.5f and <16.5f,spoke=near<1.7f && d<23,hub=d<4.6f;
            if(!rim && !spoke && !hub)continue;
            bool line=rim && (d<12.4f||d>15.6f)||spoke && !rim && !hub && near>1;
            string ink=line?"1f1118":hub?d<2?"fff0a8":"b87c30":x+y<-6?"cc9a68":x+y<8?"9a6240":"6b3d2a";
            Box(cx+x,cy+y,1,1,ink);
        }
    }
    void Broadside(Danger blow)
    {
        float t=blow.Age;
        if(blow.Kind=="guns"){
            int x=(int)blow.At.X;
            if(!blow.Landed){
                MarkGround(blow);
                // The ports light up in the order in which they fire.
                float hot=blow.Progress;
                frame.Glow(x,17,(int)(12+hot*26),(int)(10+hot*20),Canvas.Ink("ffa04a"),.3f+hot*.7f);
                if(hot>.35f)nearer.Add(()=>{Box(x-3,12,7,5,hot>.8f?"fff4c8":"ffc25a");Box(x-2,11,5,7,hot>.8f?"fff4c8":"ee7a22");for(int i=0;i<3;i++)Box((int)(x-5+i*5+MathF.Sin(clock*20+i)*2),(int)(9-(clock*2+i*.4f)%1*9),1,1,"ffc25a");});
            }else if(t<.5f)nearer.Add(()=>{
                // One ball of cold fire runs down the deck, with smoke behind it.
                float far=Math.Min(1,t/.16f);int by=(int)(18+far*(Arena.Bottom-26));
                for(int i=0;i<12;i++){int sy=(int)(20+i/12f*far*250);Mist(x+MathF.Sin(i*2.1f+clock*3)*7,sy,15+t*22,9+t*10,.6f*(1-t*2),i<4?"f0d8b0":"a8b8c0");}
                if(t<.2f){frame.Glow(x,by,40,30,Canvas.Ink("bff8f0"),.8f);for(int j=-9;j<=9;j++){int r=(int)MathF.Sqrt(81-j*j);Box(x-r,by+j,2*r+1,1,"5e93a0");if(Math.Abs(j)<7){r=(int)MathF.Sqrt(49-j*j);Box(x-r-1,by+j-1,2*r+1,1,"dcf8ee");}}}
                if(t<.12f){Box(x-13,14,27,10,"fff4c8");Box(x-9,22,19,10,"ffc25a");Box(x-5,31,11,9,"ee7a22");}
            });
            return;
        }
        if(blow.Kind=="deck"){
            MarkGround(blow,"8fe0ff");
            if(!blow.Landed){
                // Light from under the planks.
                for(int i=0;i<9;i++){float a=i*2.4f,r=blow.Size*blow.Progress*(.4f+i%4*.18f);Streak(blow.At.X,blow.At.Y,blow.At.X+MathF.Cos(a)*r,blow.At.Y+MathF.Sin(a)*r*.6f,1,i%2==0?"dcf8ff":"0a0714");}
            }else if(t<.5f)nearer.Add(()=>{for(int i=0;i<26;i++){float a=i*2.399f,r=t*(70+i%5*30);Box((int)(blow.At.X+MathF.Cos(a)*r),(int)(blow.At.Y+MathF.Sin(a)*r*.6f-MathF.Sin(Math.Min(1,t*2)*MathF.PI)*26),i%3+2,2,i%3==0?"cc9a68":"74402c");}});
            return;
        }
        MarkGround(blow);
        var way=blow.To-blow.At;float length=way.Length();if(length<1)return;way/=length;var side=new V(-way.Y,way.X);
        if(blow.Kind=="cut" && blow.Landed && t<.34f)nearer.Add(()=>{
            // One long pale line. Then the wood opens.
            float w=blow.Size*(1-t*2.6f);
            for(float d=0;d<length;d+=1){float p=d/length,h=Math.Max(0,w*MathF.Sin(p*MathF.PI)*.3f);var c=blow.At+way*d-new V(0,14);Streak(c.X-side.X*h,c.Y-side.Y*h,c.X+side.X*h,c.Y+side.Y*h,1,h>w*.2f?"ffffff":"b8ecd2");}
        });
        if(blow.Kind=="cut" && blow.Landed)for(float d=6;d<length;d+=3){var c=blow.At+way*d+side*MathF.Sin(d);Box((int)c.X,(int)c.Y,2,1,"140a10");}
        if(blow.Kind=="hook" && !blow.Landed && blow.Progress>.86f){
            // It flies.
            var tip=blow.At+way*(length*(blow.Progress-.86f)/.14f)-new V(0,14);int k=((int)MathF.Round(MathF.Atan2(way.Y,way.X)/(MathF.Tau/24))%24+24)%24;
            nearer.Add(()=>{Links(blow.At-new V(0,50),tip,1);Lay(Sculpt("hook"+k,48,48,24,1,c=>Bestiary.Grapnel(c,k*MathF.Tau/24)),24,(int)tip.X,(int)tip.Y);});
        }
    }
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static void StarHole(Brush b,V at,V half,int seed)
    {
        // Planks break along their length, so the edge is a row of teeth.
        float Edge(int y)=>half.X*MathF.Sqrt(Math.Max(0,1-(y-at.Y)*(y-at.Y)/(half.Y*half.Y)));
        float Tooth(int y,int d)=>((int)MathF.Floor(y/5f)*37+d*11+seed*5+500)%13-5+(y%5==0?-2:0);
        bool In(int x,int y){float w=Edge(y);if(w<=0)return false;return x>at.X-w-Tooth(y,1) && x<at.X+w+Tooth(y,3);}
        b.Sky(In,(int)(at.X-half.X-14),(int)(at.Y-half.Y),(int)(at.X+half.X+14),(int)(at.Y+half.Y),seed+4,"04040c","26215a");
        for(int y=(int)(at.Y-half.Y-2);y<=at.Y+half.Y+2;y++)for(int x=(int)(at.X-half.X-16);x<=at.X+half.X+16;x++){
            bool me=In(x,y);
            if(!me && (In(x,y+1)||In(x,y+2)))b.Box(x,y,1,1,In(x,y+1)?"8a5236":"b9764c");
            else if(!me && (In(x+1,y)||In(x-1,y)))b.Box(x,y,1,1,"1a0d12");
            else if(!me && In(x,y-1))b.Box(x,y,1,1,"dca878");
            // The cut side of the thick planks.
            else if(me && (!In(x,y-1)||!In(x,y-2)||!In(x,y-3)))b.Box(x,y,1,1,!In(x,y-1)?"5a3026":"341a1c");
        }
        // One far spiral, and nothing that explains it.
        for(int i=0;i<70;i++){float a=i*.17f,r=1+i*.2f;for(int d=0;d<2;d++){int x=(int)(at.X+(seed==0?8:-10)+MathF.Cos(a+d*MathF.PI)*r),y=(int)(at.Y+3+MathF.Sin(a+d*MathF.PI)*r*.45f);if(In(x,y))b.Box(x,y,1,1,i<12?"fff6dc":i<36?"b9c4ff":"6a6ab8");}}
    }

    // The deck of the Blackwake at night. Behind the rail there is fog, and the fog has stars in it.
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static void DrownedDeck(Brush b)
    {
        const int L=Arena.Left,T=Arena.Top,R=Arena.Right;
        var random=new Random(33);
        // There is no wall around the ship, only the night.
        bool Out(int x,int y)=>y<T || (x<L || x>=R || y>Arena.Bottom+6) && !(y>Arena.Bottom && x is >202 and <278);
        var fog=Brush.Inks("0a0f22","111c34","1a2f48","28485c","3d6672","5a8a8c");
        Parallel.For(-45,View.Bottom,[MethodImpl(MethodImplOptions.AggressiveOptimization)](y)=>{for(int x=View.Left;x<View.Right;x++){
            if(!Out(x,y))continue;
            float bank=MathF.Sin(x*.018f+MathF.Sin(y*.08f)*1.4f)+MathF.Sin(x*.041f-y*.1f+2)*.6f;
            float light=(y<T?(y+45)/52f*2.6f:2.6f-MathF.Min(2.3f,(x<L?L-x:x>=R?x-R:20)/26f))+bank*.7f+(((x&1)*2+(y&1)*3)&3)*.24f;
            b.Dot(x,y,fog[Math.Clamp((int)light,0,5)]);
        }});
        for(int i=0;i<520;i++){int x=random.Next(View.Left,View.Right),y=random.Next(-45,View.Bottom);if(!Out(x,y)||y>T-14&&y<T)continue;b.Box(x,y,1,1,i%5==0?"ffffff":i%3==0?"ffd9a0":"8fa8d8");if(i%17==0){b.Box(x-1,y,3,1,"b9c4ff");b.Box(x,y-1,1,3,"b9c4ff");b.Box(x,y,1,1,"ffffff");}}
        // Another ship, far away. Nobody has ever reached it.
        for(int i=0;i<3;i++){int x=404+i*11,h=20-Math.Abs(i-1)*5;b.Box(x,-16-h,1,h,"16263c");for(int k=0;k<h-4;k++)b.Box(x+1,-14-h+k,(int)(2+MathF.Sin(k*.3f)*4+3),1,k%4==0?"1a2f48":"20384f");}
        for(int k=0;k<7;k++)b.Box(396+k,-16+k,42-k*2,1,"16263c");b.Box(436,-12,1,1,"ffd9a0");
        // Yards and torn sails.
        foreach(int m in new[]{128,352}){
            for(int side=-1;side<=1;side+=2)for(int x=6;x<62;x++){
                float hang=26-MathF.Pow((x-34)/28f,2)*7+MathF.Sin(x*.9f+m)*2+((x*7+m)%11==0?-9:0);
                for(int y=-36;y<-36+hang;y++){
                    float light=1.6f+MathF.Sin(x*.35f+y*.05f)*.9f+(((x&1)*2+(y&1)*3)&3)*.24f;
                    if((x*13+y*7+m)%97<3 && y>-30)continue;
                    b.Box(m+side*x,y,1,1,new[]{"23333c","3a5058","5a7474","849c92","aebfa8"}[Math.Clamp((int)light,0,4)]);
                }
            }
            for(int y=-41;y<-35;y++)b.Box(m-68,y,136,1,y==-41?"1f1118":y==-40?"cc9a68":y<-37?"9a6240":y==-36?"1f1118":"6b3d2a");
        }
        // Rigging runs down to the rail.
        foreach(int m in new[]{128,352})for(int d=-1;d<=1;d+=2){for(int k=0;k<4;k++)b.Line(m+d*(8+k*5),-45,m+d*(60+k*9),T-10,1,"8a7656");for(int j=0;j<8;j++){float t=.2f+j*.1f;b.Line(m+d*(8+t*52),-45+t*46,m+d*(23+t*64),-45+t*46,1,"57483a");}}
        // The bulwark.
        string[] hull={"1f1118","3f2320","6b3d2a","9a6240","cc9a68"};
        Parallel.For(T-18,T+8,[MethodImpl(MethodImplOptions.AggressiveOptimization)](y)=>{for(int x=L;x<R;x++){
            int v=y-T+18;float light=v<3?4:v<5?3:v is 5 or 6?0:1.7f+MathF.Sin(x*.12f+v)*.3f+(((x&1)*2+(y&1)*3)&3)*.2f-(v>20?.8f:0);
            if(v>6 && (v-6)%6==0)light-=1.2f;
            if(v<5 && (x+80)%46==0)light=0;
            b.Box(x,y,1,1,hull[Math.Clamp((int)light,0,4)]);
        }});
        for(int x=L+10;x<R;x+=34){b.Box(x,T-14,5,22,"1f1118");b.Box(x+1,T-14,3,22,"6b3d2a");b.Box(x+1,T-14,1,22,"cc9a68");b.Box(x+1,T-10,2,2,"e6b655");}
        // The deck: long planks, tarred seams, a tree nail at each end. Salt has bleached the middle.
        var deck=Brush.Inks("24141b","3a2022","56302a","784834","9c684a","c09068");
        uint seam=Canvas.Bits("190e15");
        Parallel.For(T+8,Arena.Bottom+3,[MethodImpl(MethodImplOptions.AggressiveOptimization)](y)=>{for(int x=L;x<R;x++){
            int row=(y-T-8)/11,v=(y-T-8)%11,off=row*53%131,u=(x+100+off)%131,plank=(x+100+off)/131;
            float n=MathF.Sin(x*.06f+row*3+MathF.Sin(y*.9f+x*.02f)*.7f)*.35f+((row*7+plank*5)%5-2)*.17f;
            float d=(x-240)*(x-240)/56000f+(y-150)*(y-150)/17000f;
            float light=1.75f+n+Math.Max(0,1.1f-d)*.95f+(((x&1)*2+(y&1)*3)&3)*.24f-.36f;
            if((int)(x*.5f+MathF.Sin(y*2.1f+row)*9+400)%23==0 && v is >2 and <9)light-=.7f;
            if(v==1)light+=.8f;
            uint ink=v==0||u==0?seam:deck[Math.Clamp((int)light,0,5)];
            if((u is 4 or 126)&&v is 3 or 8 && u is 4 or 126)ink=seam;
            b.Dot(x,y,ink);
        }});
        // Side rails: seen from above, with posts.
        foreach(int side in new[]{L-7,R}){
            for(int y=T-18;y<=Arena.Bottom+6;y++)for(int k=0;k<7;k++)b.Box(side+k,y,1,1,k is 0 or 6?"1f1118":(y+60)%30<4?k<4?"e6b655":"b87c30":k==1?"cc9a68":k<4?"9a6240":"6b3d2a");
            for(int y=T;y<=Arena.Bottom;y++)for(int k=0;k<5;k++)b.Sheet.Tint(side==R?R-1-k:L+k,y,Canvas.Ink("140a10"),.5f-k*.1f);
        }
        for(int x=L-7;x<R+7;x++)if(x is <206 or >274)for(int k=0;k<7;k++)b.Box(x,Arena.Bottom+1+k,1,1,k is 0 or 6?"1f1118":(x+60)%34<5?"b87c30":k==1?"cc9a68":k<4?"9a6240":"6b3d2a");
        // Wet places hold the green light.
        for(int i=0;i<13;i++){
            int x=random.Next(L+30,R-40),y=random.Next(T+40,Arena.Bottom-12),w=random.Next(9,25);
            for(int j=-w/4;j<=w/4;j++)for(int k=-w;k<=w;k++)if(k*k/(float)(w*w)+j*j*16f/(w*w)<1-.2f*MathF.Sin(k*.7f+i)){b.Sheet.Tint(x+k,y+j,Canvas.Ink("2f6a74"),(k+j&1)==0?.42f:.26f);if((k*3+j*7+i)%29==0)b.Box(x+k,y+j,2,1,"b8ecd2");}
        }
        // Five guns wait behind the bulwark.
        foreach(float port in SilasBlackwake.Ports)b.Set((int)port,T+15,56,56,c=>{
            const string carriage="1f1118 3f2320 6b3d2a 9a6240 cc9a68";
            c.Plate(carriage,1,-17,-24,17,-24,17,-2,-17,-2);c.Plate(carriage,3,-18,-26,18,-26,18,-23,-18,-23);
            c.Ball(0,-13,12,12,Bestiary.CastRamp);c.Ball(0,-11,10,10,Bestiary.CastRamp);c.Ball(0,-10,6,6,"05040b 0a0814 100c18 17121f 201a2a");
            for(int d=-1;d<=1;d+=2){c.Ball(d*15,-3,4.6f,4.6f,carriage);c.Dot(d*15-1,-4,2,2,"1f1118");c.Line(d*13,-22,d*17,-10,"bba57a");}
        },16);
        // What is left of the crew: their things.
        void Barrel(int x,int y)=>b.Set(x,y,40,44,c=>{
            const string oak="1f1118 47281f 7a4a2e a87448 d8ac74";
            c.Ball(0,-13,11,14,oak,0,(u,v)=>MathF.Abs(MathF.IEEERemainder(u*4,1))<.1f?-1:0);c.Ball(0,-25,9,3.4f,oak,0,(u,v)=>-1);
            foreach(int k in new[]{-20,-8})c.Tube(Bestiary.CastRamp,-10,k,1.6f,0,k+2.4f,1.9f,10,k,1.6f);
        },12);
        Barrel(6,52);Barrel(27,60);Barrel(476,54);Barrel(8,258);Barrel(474,262);Barrel(453,268);
        void Coil(int x,int y)=>b.Set(x,y,44,30,c=>{for(int k=0;k<4;k++)c.Tube("2a2220 57483a 8a7656 bba57a e6d6a6",(u,v)=>(int)(u*30)%3==0?-1:0,-13+k,-2-k*3,2.6f,0,3-k*3,2.8f,13-k,-2-k*3,2.6f,0,-6-k*3,2.4f,-13+k,-2-k*3,2.6f);},14);
        Coil(462,170);Coil(16,160);
        b.Set(240,266,60,44,c=>{
            // A chest with a chart on it. The chart shows no land.
            c.Plate("1f1118 47281f 7a4a2e a87448 d8ac74",2,(u,v)=>(int)v%5==0?-1:0,-19,0,19,0,19,-14,-19,-14);c.Plate("1f1118 47281f 7a4a2e a87448 d8ac74",3,-21,-14,21,-14,17,-22,-17,-22);
            for(int d=-1;d<=1;d++)c.Plate("331f18 74461f b87c30 e6b655 fff0a8",2,d*14-2,0,d*14+2,0,d*13+2,-21,d*13-2,-21);
            c.Plate("6a5a4a a08c6c cdb98c ece0b8 fffbe6",3,-11,-16,10,-15,8,-22,-8,-23);c.Line(-6,-19,5,-18,"4a5a8a");c.Dot(1,-20,2,1,"a12748");
        },20);
        for(int i=0;i<44;i++){int x=random.Next(L+6,R-8),y=random.Next(T+34,Arena.Bottom-2);b.Box(x,y+1,3,1,"190e15");b.Box(x,y,2,1,i%3==0?"68b0a2":i%3==1?"357674":"dcf8ee");}
    }
}
