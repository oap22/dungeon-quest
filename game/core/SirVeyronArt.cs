using Godot;
using System;
using V=System.Numerics.Vector2;

// Sir Veyron, the Unbroken. He taught a king, and he still sweeps the floor of the hall himself.
static partial class Bestiary
{
    internal const string Mail="1c2036 414a68 7484a2 b4c4d4 f6fcff",MailFar="151829 2e3552 525e80 8492ac b6c4d2",Beard="6a6c88 a0a4b8 d2d6de f2f4f2 ffffff",
        Face="5a2f30 98593f cc8a5c eab784 ffdfb0",Blues="121c3e 1f3566 335a92 5a8cc0 9ccbe8",Sun="6a3a1a a8702a dfa53e f8d368 fff4b8",Hide="2c1a1c 4c2e26 784a34 a8704a d8a474",
        Edge="2c3450 6a7c9c a8bccc e0ecf2 ffffff";
    /// <summary>One moment of the old knight. Angles run in the picture, with +x to the front.</summary>
    internal readonly record struct VeyronPose(SirVeyron.Arm Arm,float A=-1.2f,float HandX=14,float HandY=-34,float OffX=-9,float OffY=-31,
        float Lean=0,float Sink=0,float Step=0,float Breath=0,float Shield=0,float Kneel=0,bool Laugh=false,bool Bare=false,bool Shut=false,
        float Braid=0,float Hem=0,float Slide=0);

    internal static void Weapon(Clay c,SirVeyron.Arm arm,float x,float y,float a)
    {
        float u=MathF.Cos(a),v=MathF.Sin(a);
        void Rod(string ramp,Func<float,float,int> mark,float p,float q,float r)=>c.Tube(ramp,mark,x+u*p,y+v*p,r,x+u*q,y+v*q,r);
        void Blade(float p,float q,float half)
        {
            c.Plate(Edge,3,x+u*p-v*half,y+v*p+u*half,x+u*p,y+v*p,x+u*q,y+v*q,x+u*(q-6)-v*half*.9f,y+v*(q-6)+u*half*.9f);
            c.Plate(Edge,1,x+u*p+v*half,y+v*p-u*half,x+u*p,y+v*p,x+u*q,y+v*q,x+u*(q-6)+v*half*.9f,y+v*(q-6)-u*half*.9f);
            c.Line(x+u*(p+2),y+v*(p+2),x+u*(q-9),y+v*(q-9),"6a7c9c");
            // Small nicks. Every one of them is a lesson.
            for(int i=0;i<3;i++)c.Dot(x+u*(p+(q-p)*(.35f+i*.2f))-v*half,y+v*(p+(q-p)*(.35f+i*.2f))+u*half,1,1,"414a68");
        }
        switch(arm){
            case SirVeyron.Arm.Sword:
                Rod(Hide,Bands,-5,5,1.7f);c.Ball(x-u*6,y-v*6,2.6f,2.6f,Sun);
                Blade(7,42,2.8f);c.Tube(Sun,x+u*6-v*7,y+v*6+u*7,1.7f,x+u*6+v*7,y+v*6-u*7,1.7f);break;
            case SirVeyron.Arm.Spear:
                Rod(Wood,Grain,-34,40,1.6f);Rod(Blues,null,34,39,2.2f);
                c.Spike(Edge,x+u*39,y+v*39,a,19,8,3);c.Line(x+u*42,y+v*42,x+u*54,y+v*54,"6a7c9c");c.Ball(x-u*35,y-v*35,2.2f,2.2f,Sun);
                // A strip of an old blue flag.
                c.Plate(Blues,2,x+u*36,y+v*36,x+u*31,y+v*31,x+u*29-2,y+v*29+13,x+u*33-3,y+v*33+10,x+u*37-4,y+v*37+12);break;
            case SirVeyron.Arm.Greatsword:
                Rod(Hide,Bands,-9,9,1.9f);c.Ball(x-u*11,y-v*11,3.4f,3.4f,Sun);c.Dot(x-u*11,y-v*11,1,1,"335a92");
                Blade(12,66,4.4f);c.Tube(Sun,x+u*11-v*12,y+v*11+u*12,2,x+u*11+v*12,y+v*11-u*12,2);
                c.Ball(x+u*11,y+v*11,2.8f,2.8f,Sun);break;
            case SirVeyron.Arm.Staff:
                Rod(Wood,Grain,-42,42,1.8f);
                for(int d=-1;d<=1;d+=2){c.Tube(Sun,x+u*36*d,y+v*36*d,2.7f,x+u*43*d,y+v*43*d,2.7f);c.Line(x+u*33*d-v*2,y+v*33*d+u*2,x+u*33*d+v*2,y+v*33*d-u*2,"335a92");}
                Rod(Hide,Bands,-6,6,2.1f);break;
        }
    }
    static void Kite(Clay c,float x,float y,float turn)
    {
        float s=MathF.Cos(turn);
        c.Plate(Mail,2,x-13*s,y-17,x,y-20,x+13*s,y-17,x+13*s,y-2,x+8*s,y+12,x,y+20,x-8*s,y+12,x-13*s,y-2);
        c.Plate(Blues,2,(u,v)=>u<x?1:0,x-11*s,y-15,x,y-18,x+11*s,y-15,x+11*s,y-2,x+7*s,y+11,x,y+17,x-7*s,y+11,x-11*s,y-2);
        for(int i=0;i<8;i++){float a=i*MathF.PI/4+.4f;c.Line(x+MathF.Cos(a)*5*s,y-3+MathF.Sin(a)*5,x+MathF.Cos(a)*9*s,y-3+MathF.Sin(a)*9,i%2==0?"dfa53e":"a8702a");}
        c.Ball(x,y-3,5*s,5,Sun);
        c.Line(x-8*s,y+2,x-3*s,y+9,"121c3e");c.Line(x+4*s,y-14,x+8*s,y-9,"121c3e");
        foreach(var (p,q) in new[]{(-11f,-16f),(11f,-16f),(-11f,-3f),(11f,-3f),(0f,17f)})c.Dot(x+p*s,y+q,1,1,"f6fcff");
    }
    internal static void Veyron(Clay c,VeyronPose p)
    {
        float s=p.Step,l=p.Lean,k=p.Kneel,y=p.Sink+p.Breath+k*13;
        // The cloak. He patched it himself, and the stitches show.
        c.Plate(Blues,1,(u,v)=>{
                float fold=MathF.Cos((u+v*.2f)*.62f+s*.6f);
                return (fold>.45f?1:fold<-.5f?-1:0)+(v>-7+k*3?1:0);
            },-7+l,-55+y,4+l,-55+y,2+l*.6f,-26+y,-4-s,-3,-10-s*2,-6,-15-s*2,-1,-19-s*3-k*4,-5,-20-s*2-k*3,-17,-14+l*.5f,-40+y);
        c.Plate(Hide,2,-17-s*2,-20+y*.5f,-12-s*2,-21+y*.5f,-11-s*2,-15+y*.5f,-16-s*2,-14+y*.5f);
        for(int i=0;i<3;i++)c.Dot(-16-s*2+i*2,-21+y*.5f+(i&1)*6,1,2,"d8a474");
        Leg(5+s*6,Math.Max(0,-s)*3,true);
        bool two=p.Arm is SirVeyron.Arm.Spear or SirVeyron.Arm.Greatsword or SirVeyron.Arm.Staff;
        float ax=p.OffX,ay=p.OffY;
        if(two && !p.Bare){
            float gap=p.Arm==SirVeyron.Arm.Greatsword?-8:p.Arm==SirVeyron.Arm.Staff?15:13;
            gap+=p.Slide*.6f;
            ax=p.HandX+MathF.Cos(p.A)*gap;ay=p.HandY+MathF.Sin(p.A)*gap;
        }
        Limb(8+l,-48+y,ax,ay,MailFar,true);
        Leg(-5-s*6,Math.Max(0,s)*3,false);
        // Steel over mail over a padded coat. The sun on the cloth was gold once.
        c.Plate(Mail,1,(u,v)=>((int)MathF.Floor(u)+(int)MathF.Floor(v))%2==0?-1:0,-10+l*.5f,-31+y,11+l*.5f,-31+y,13,-19+y*.8f,-12,-19+y*.8f);
        c.Plate(Blues,2,(u,v)=>MathF.Cos(u*.8f)<-.5f?-1:0,-6+l*.5f,-31+y,9+l*.5f,-31+y,10+s+p.Hem,-13+y*.7f,2+p.Hem,-10+y*.7f,-7+s+p.Hem,-13+y*.7f);
        c.Line(2,-26+y,2+p.Hem,-13+y*.7f,"dfa53e");
        c.Ball(1+l*.8f,-42+y,12,12.6f,Mail);
        c.Soft=true;c.Ball(2.5f+l*.8f,-45+y,9.4f,7.6f,Mail);c.Soft=false;
        c.Line(-8+l*.7f,-35+y,11+l*.7f,-35+y,"414a68");c.Line(-7+l*.7f,-34+y,10+l*.7f,-34+y,"b4c4d4");
        for(int i=0;i<8;i++){float a=i*MathF.PI/4;c.Line(3+l*.8f+MathF.Cos(a)*3,-42+y+MathF.Sin(a)*3,3+l*.8f+MathF.Cos(a)*5.4f,-42+y+MathF.Sin(a)*5.4f,"a8702a");}
        c.Ball(3+l*.8f,-42+y,2.8f,2.8f,Sun);
        // Three old cuts across the plate.
        c.Line(-6+l*.8f,-45+y,-2+l*.8f,-39+y,"414a68");c.Line(9+l*.8f,-47+y,7+l*.8f,-40+y,"414a68");c.Dot(-7+l*.8f,-40+y,2,1,"f6fcff");
        c.Tube(Hide,Bands,-11+l*.5f,-31+y,2,11+l*.5f,-31+y,2);c.Dot(1+l*.5f,-33+y,4,4,"dfa53e");c.Dot(2+l*.5f,-32+y,2,2,"6a3a1a");
        // At his belt hangs a wooden sword, the right size for a child.
        c.Tube(Wood,Grain,-10+l*.4f,-31+y,1.3f,-17-s,-14+y*.6f,1.1f);c.Tube(Wood,-14+l*.4f,-29+y,1,-8+l*.4f,-26+y,1);
        Head();
        if(!p.Bare && p.Arm==SirVeyron.Arm.Sword)Kite(c,ax+3,ay-1-p.Shield*4,.35f-p.Shield*.35f);
        if(!p.Bare && p.Arm!=SirVeyron.Arm.Hands)Weapon(c,p.Arm,p.HandX,p.HandY,p.A);
        Limb(-9+l,-48+y,p.HandX+MathF.Cos(p.A)*p.Slide,p.HandY+MathF.Sin(p.A)*p.Slide,Mail,false);

        void Leg(float x,float raise,bool back)
        {
            string steel=back?MailFar:Mail;
            float hip=back?4:-4,foot=x-raise*.4f,kneeY=-15+y*.75f;
            if(k>.5f && !back){
                // One knee is on the floor.
                c.Tube(steel,hip,-26+y,5.4f,1,-7,5);c.Tube(steel,0,-5,4.6f,-14,-3,3.6f);c.Ball(1,-6,4.4f,4.4f,Sun);return;
            }
            if(k>.5f){foot=13;}
            c.Tube(steel,hip+l*.3f,-27+y,6,(hip+foot)/2+2,kneeY,4.8f,foot,-5-raise,3.9f);
            c.Ball((hip+foot)/2+3,kneeY,4.4f,4.2f,steel);c.Dot((hip+foot)/2+3,kneeY-1,2,1,back?"a8702a":"f8d368");
            c.Line(foot-3,-8-raise,foot+3,-8-raise,back?"2e3552":"414a68");
            c.Tube(steel,foot-1,-2.6f-raise,3,foot+6,-2.2f-raise,2.6f,foot+9,-1.6f-raise,1.6f);
        }
        void Limb(float sx,float sy,float hx,float hy,string steel,bool back)
        {
            float dx=hx-sx,dy=hy-sy,far=MathF.Sqrt(dx*dx+dy*dy),bend=MathF.Sqrt(Math.Max(0,26*26-far*far))*.42f;
            float ex=(sx+hx)/2-dy/Math.Max(1,far)*(dy>0?-bend:bend)*(back?-.6f:1),ey=(sy+hy)/2+Math.Abs(dx)/Math.Max(1,far)*bend+1;
            if(dy>0)ex-=back?0:bend;
            c.Tube(steel,(u,v)=>u>.42f && u<.5f?-1:0,sx,sy,5,ex,ey,4,hx,hy,3.3f);
            c.Ball(ex,ey,3.7f,3.7f,steel);
            // Three plates on the shoulder, with a gold edge.
            c.Ball(sx-(back?-1:1),sy+2,7,6.4f,steel);c.Ball(sx-(back?-1:1),sy-.5f,7.4f,5.6f,steel);
            if(!back){c.Line(sx-7,sy+3,sx+5,sy+4,"dfa53e");c.Line(sx-7,sy+7,sx+4,sy+8,"414a68");}
            c.Ball(hx,hy,3.6f,3.4f,p.Arm==SirVeyron.Arm.Hands||p.Bare?Face:Hide);
            if(p.Arm==SirVeyron.Arm.Hands && !p.Bare){
                // An open hand, wrapped in linen.
                c.Plate(Face,3,hx+1,hy-3,hx+6,hy-5,hx+7,hy-3,hx+4,hy+3);c.Line(hx-2,hy-3,hx-1,hy+3,"d2d6de");c.Line(hx-4,hy-2,hx-3,hy+3,"f2f4f2");
            }else for(int i=0;i<3;i++)c.Dot(hx+1,hy-3+i*2,2,1,back?"784a34":"a8704a");
        }
        void Head()
        {
            float hx=5+l*1.15f,hy=-62+y+(p.Laugh?-1:0);
            // A fur collar, then white hair that he ties back.
            c.Tube("5a5068 8a8098 b8aebc ded6d8 fffaf4",(u,v)=>(int)MathF.Floor(u*14+v*4)%3==0?-1:0,-9+l,-52+y,4.6f,2+l,-49+y,4.8f,11+l,-52+y,3.6f);
            c.Tube(Beard,hx-7,hy-1,4.6f,hx-11,hy+7,3.6f,hx-12-s,hy+15,1.8f);c.Dot(hx-13,hy+8,4,2,"335a92");
            c.Ball(hx,hy,8.4f,9.2f,Face);
            c.Ball(hx-3.4f,hy-7,7.4f,4,Beard,-.25f,(u,v)=>(int)MathF.Floor(v*6+u*2+20)%3==0?-1:0);
            c.Ball(hx-7,hy-1,3,6,Beard);
            c.Ball(hx-4.4f,hy+.6f,2,2.8f,Face);c.Dot(hx-4.4f,hy+1,1,2,"98593f");
            // Heavy brows, kind eyes and a line through the left one.
            c.Dot(hx+7.6f,hy+1,2,3,"eab784");c.Dot(hx+8,hy+3,2,1,"98593f");
            if(p.Laugh||p.Shut){c.Line(hx,hy-1,hx+2,hy-2,"5a2f30");c.Line(hx+5,hy-2,hx+7,hy-1,"5a2f30");}
            else{c.Dot(hx,hy-2,3,3,"fffdf0");c.Dot(hx+5,hy-2,3,3,"fffdf0");c.Dot(hx+1.4f,hy-2,2,3,"1f3566");c.Dot(hx+6.2f,hy-2,2,3,"1f3566");c.Dot(hx+1.4f,hy-2,1,1,"9ccbe8");c.Dot(hx+6.2f,hy-2,1,1,"9ccbe8");}
            c.Line(hx-1,hy-4,hx+3,hy-3.4f,"d2d6de");c.Line(hx+5,hy-3.4f,hx+8,hy-4,"d2d6de");c.Line(hx-1,hy-5,hx+3,hy-4.4f,"ffffff");c.Line(hx+5,hy-4.4f,hx+8,hy-5,"ffffff");
            c.Line(hx+3,hy-7,hx+4,hy+2,"cc8a5c");c.Dot(hx-1,hy+2,3,1,"dc9a72");
            // The beard has one braid with a gold ring.
            c.Tube(Beard,(u,v)=>(int)MathF.Floor(v*5+u*8+20)%3==0?-1:0,hx+2,hy+6,6.6f,hx+4,hy+12,5.4f,hx+4+s*.6f+p.Braid*.5f,hy+19+p.Braid,2.2f);
            c.Plate(Beard,3,hx-1,hy+4,hx+4,hy+3,hx+9,hy+4,hx+9,hy+6,hx+4,hy+5,hx-1,hy+7);
            if(p.Laugh){c.Dot(hx+2,hy+6,5,3,"5a2f30");c.Dot(hx+3,hy+6,3,1,"fffdf0");}else c.Dot(hx+3,hy+6,3,1,"98593f");
            c.Dot(hx+3+p.Braid*.5f,hy+17+p.Braid,3,2,"f8d368");c.Dot(hx+3+p.Braid*.5f,hy+18+p.Braid,3,1,"a8702a");
        }
    }
}

public partial class Room
{
    void DrawVeyron(SirVeyron man)
    {
        Candles();
        foreach(var blow in man.Blows)MarkGround(blow);
        // One stand is empty: he uses that weapon now.
        for(int i=0;i<5;i++){
            var arm=(SirVeyron.Arm)i;var at=SirVeyron.Stand(arm);
            bool away=man.Weapon==arm && !man.Past && !(man.State==SirVeyron.Do.Change && man.Part is >.36f and <.62f);
            int shown=away?0:1;
            Sorted(at.Y,()=>Plant(Sculpt($"stand{i}{shown}",120,140,126,1,c=>Rack(c,arm,shown==1)),126,at.X,at.Y,11));
        }
        if(man.Past){
            // He sits by the wall with his back to it, and mends a strap.
            Sorted(100,()=>Plant(Sculpt("rests",240,200,130,1,c=>Bestiary.Veyron(c,new(SirVeyron.Arm.Hands,HandX:12,HandY:-22,OffX:15,OffY:-24,Kneel:1,Laugh:true,Bare:true))),130,240,100,18));
            return;
        }
        var at0=Shaken(man.Body);
        var (key,pose)=VeyronStance(man);
        float x=at0.X,y=at0.Y;
        Sorted(y,()=>{
            Plant(Sculpt(key,240,200,130,man.Side,c=>Bestiary.Veyron(c,pose)),130,x,y,17,man.Body.Flash>.09f);
            if(man.Rang>0){
                int px=(int)x+man.Side*15,py=(int)y-36;float t=1-man.Rang/.25f;
                for(int i=0;i<8;i++){float a=i*MathF.PI/4+.3f,r=5+t*14;Streak(px+MathF.Cos(a)*r,py+MathF.Sin(a)*r,px+MathF.Cos(a)*(r+5*(1-t)),py+MathF.Sin(a)*(r+5*(1-t)),1,i%2==0?"fffbe0":"f8d368");}
            }
            if(man.Dizzy>0)Stars(x,y-74);
        });
        foreach(var blow in man.Blows)if(blow.Landed)Swoosh(blow);
        Shouted(man,x+man.Side*4,y-82);
    }
    /// <summary>The candles beside the wall burn, and their light moves on it.</summary>
    void Candles()
    {
        for(int side=0;side<2;side++){
            int x=side==0?176:304,step=((int)(clock*7)+side*2)%3;
            frame.Glow(x,18,22+step*2,18+step,Canvas.Ink("ffb052"),.13f+.035f*step);
            // Two wicks. The flame on the tall one is a step behind.
            foreach(var (wx,wy,late) in new[]{(x-4,15,0),(x+2,20,1)}){
                int s=(step+late)%3,tip=s-1;
                Box(wx,wy-2,1,3,"ff9a3a");Box(wx+(s==1?0:tip),wy-3,1,1,"ffe482");Box(wx,wy-1,1,1,"fff8d8");
                if(s==1)Box(wx,wy-4,1,1,"ffb052");
            }
        }
    }
    /// <summary>The trail of a blow that has just landed.</summary>
    void Swoosh(Danger blow)
    {
        float t=blow.Age/.3f;
        if(t>=1)return;
        var white=Canvas.Ink("ffffff");var pale=Canvas.Ink("9ccbe8");
        int size=(int)blow.Size+2;
        if(blow.Shape==Danger.Form.Fan){
            // The blade passes from one edge of the fan to the other.
            float lead=blow.Angle-blow.Half+Math.Min(1,t*2.2f)*2*blow.Half;
            nearer.Add(()=>{
                for(int j=-size;j<=size;j++)for(int i=-size;i<=size;i++){
                    float r=MathF.Sqrt(i*i+j*j)/blow.Size;
                    if(r is <.45f or >1)continue;
                    float behind=MathF.IEEERemainder(lead-MathF.Atan2(j,i),MathF.Tau);
                    if(behind<0 || behind>1.5f*(1-t*.6f) || !blow.Holds(blow.At+new V(i,j)))continue;
                    float power=(1-behind/1.5f)*(r-.45f)/.55f*(1-t);
                    if(power<.12f)continue;
                    frame.Tint((int)blow.At.X+i,(int)blow.At.Y+j-14,power>.5f?white:pale,Math.Min(.9f,power*1.6f));
                }
            });
        }else if(blow.Shape==Danger.Form.Lane){
            var way=V.Normalize(blow.To-blow.At);var cross=new V(-way.Y,way.X);float length=V.Distance(blow.To,blow.At);
            nearer.Add(()=>{
                for(int i=-3;i<=3;i++){
                    float from=length*(.2f+t*.6f)+(i*i)*3,to=Math.Min(length,length*(.6f+t));
                    var a=blow.At+way*from+cross*i*blow.Size*.28f-new V(0,20);var b=blow.At+way*to+cross*i*blow.Size*.28f-new V(0,20);
                    if(to>from)Streak(a.X,a.Y,b.X,b.Y,1,i==0?"ffffff":Math.Abs(i)==1?"d8f0f4":"9ccbe8");
                }
            });
        }else{
            // The floor breaks.
            for(int i=0;i<9;i++){
                float a=i*MathF.Tau/9+.2f,r=blow.Size*(.4f+t*.6f);
                var b=blow.At+new V(MathF.Cos(a),MathF.Sin(a)*.8f)*r;
                Streak(blow.At.X,blow.At.Y,(blow.At.X+b.X)/2+3,(blow.At.Y+b.Y)/2-2,2,"2c1a1c");Streak((blow.At.X+b.X)/2+3,(blow.At.Y+b.Y)/2-2,b.X,b.Y,1,"2c1a1c");
            }
            nearer.Add(()=>{for(int i=0;i<10;i++){float a=i*2.4f;Dust((int)(blow.At.X+MathF.Cos(a)*blow.Size*(.3f+t*.6f)),(int)(blow.At.Y+MathF.Sin(a)*blow.Size*.7f*(.3f+t*.6f)),t,i%2==0?1:-1);}});
        }
    }
    /// <summary>How the last stroke looked when it was drawn last, and which way it went.</summary>
    (Bestiary.VeyronPose Pose,int Turn) lastSwing;
    (string,Bestiary.VeyronPose) VeyronStance(SirVeyron man)
    {
        var arm=man.Weapon;
        int beat=(int)(clock*5)&7,stride=(int)(man.Travel/6)&7;
        float wave=MathF.Sin(beat*MathF.Tau/8),step=MathF.Sin(stride*MathF.Tau/8);
        // Turn the aim so that +x is his front. Thirty-two directions are enough.
        float aim=man.Side>0?man.Aim:MathF.PI-man.Aim;
        int turn=(int)MathF.Round(aim/MathF.Tau*32)&31;aim=turn*MathF.Tau/32;
        float u=MathF.Cos(aim),v=MathF.Sin(aim);
        float part=man.Part;
        if(man.Beaten){
            float t=Math.Clamp(man.After/.6f,0,1);int q=(int)(t*3);
            bool laughs=man.After>1.1f;
            return ($"kneel{q}-{(laughs?beat:0)}{arm}",new(arm==SirVeyron.Arm.Hands?SirVeyron.Arm.Hands:arm,HandX:11,HandY:-24+(laughs?wave:0),OffX:13,OffY:-22,Lean:2,Kneel:q/3f,Breath:laughs?wave*.8f:0,Laugh:laughs,Bare:true));
        }
        if(man.Dizzy>0)return ($"dizzy{arm}{beat}",Carry(arm,0,wave) with{Lean=wave*2,Shut=true});
        switch(man.State){
            case SirVeyron.Do.Greet:
                // He bows his head to each new pupil.
                int g=part is >.25f and <.7f?1:0;
                // He bows much lower to her sword.
                int low=visit.Gear.Item(Inventory.WeaponSlot)=="rapier"?13:5;
                return ($"greet{g*low}{beat}",Carry(arm,0,wave*.6f) with{Lean=g*low,Shut=g==1});
            case SirVeyron.Do.Wind:case SirVeyron.Do.Swing:
                bool swing=man.State==SirVeyron.Do.Swing;
                // Before the last frame of the windup he holds still for a moment, pressed down like a spring.
                int f=swing?Math.Min(4,(int)(part*7)):part*7<4?(int)(part*7):part*7<5?5:4;float t=f==5?.85f:f/4f;
                Bestiary.VeyronPose act=arm switch{
                    SirVeyron.Arm.Sword=>swing?new(arm,aim-.95f+1.9f*t,8+u*11,-35+v*9,-8,-31,u*4,3,1.1f):new(arm,aim-1.9f-.35f*t,-8-4*t,-49-3*t,17,-34,-3*t,2,.6f,Shield:1-t*.6f),
                    SirVeyron.Arm.Spear=>swing?new(arm,aim,6+u*15,-33+v*13,Lean:u*7,Sink:4,Step:1.4f):new(arm,aim,-2-u*13*t,-35-v*9*t,Lean:-u*4*t,Sink:2+t*2,Step:.9f),
                    SirVeyron.Arm.Greatsword=>swing?new(arm,-MathF.PI/2+(MathF.IEEERemainder(aim+MathF.PI/2,MathF.Tau))*Math.Min(1,t*2),8+u*8*t,-44+(12+v*7)*t,Lean:6*t,Sink:2+5*t,Step:1.4f*t):new(arm,-MathF.PI/2-.75f*t,1-3*t,-46-16*t,Lean:-4*t,Sink:-t,Step:.5f),
                    SirVeyron.Arm.Staff=>swing?new(arm,aim-MathF.PI/2+MathF.PI*t,6+u*6,-35+v*6,Lean:u*4,Sink:3,Step:MathF.Sin(t*3)):new(arm,aim-MathF.PI/2-.5f*t,2-u*5*t,-38,Lean:-u*3*t,Sink:2,Step:-.4f),
                    _=>swing?((man.Stroke&1)==0?new(arm,0,8+u*18,-37+v*14,-4,-34,u*7,5,1.5f):new(arm,0,-6,-33,10+u*17,-37+v*14,u*7,5,-1.5f)):((man.Stroke&1)==0?new(arm,0,-6-8*t,-37,16,-41,-3*t,6,.9f):new(arm,0,13,-41,-2-6*t,-37,-3*t,6,-.9f)),
                };
                if(swing)lastSwing=(act,turn);
                if(!swing && man.T<.07f){
                    // Inside a series the next stroke grows out of the last one. The blade comes up in front of him, the short way.
                    if(man.Stroke>0 && lastSwing.Pose.Arm==arm){
                        var end=lastSwing.Pose;
                        return ($"{arm}next{lastSwing.Turn}-{turn}-{man.Stroke&1}",act with{A=end.A+MathF.IEEERemainder(act.A-end.A,MathF.Tau)*.5f,HandX=end.HandX*.65f+act.HandX*.35f,HandY=(end.HandY+act.HandY)/2,OffX=(end.OffX+act.OffX)/2,OffY=(end.OffY+act.OffY)/2,Lean=(end.Lean+act.Lean)/2,Sink=(end.Sink+act.Sink)/2,Step=(end.Step+act.Step)/2});
                    }
                    // Halfway from the way he carries it to the way he lifts it.
                    var rest=Carry(arm,0,0);
                    float lift=MathF.IEEERemainder(act.A-rest.A,MathF.Tau);
                    // A sword goes up behind him, not across the shield.
                    if(arm==SirVeyron.Arm.Sword && lift<-1.4f)lift+=MathF.Tau;
                    return ($"{arm}in-{turn}-{man.Stroke&1}",act with{A=rest.A+lift*.5f,HandX=(rest.HandX+act.HandX)/2-2,HandY=(rest.HandY+act.HandY)/2+2,OffX=(rest.OffX+act.OffX)/2,OffY=(rest.OffY+act.OffY)/2,Lean=(rest.Lean+act.Lean)/2,Step=act.Step/2});
                }
                return ($"{arm}{(swing?"s":"w")}{f}-{turn}-{man.Stroke&1}",f==5?act with{Sink=act.Sink+2.4f,Breath=.4f}:act);
            case SirVeyron.Do.Rest:
                // After a long series he breathes hard and leans on what he holds.
                return ($"rest{arm}{beat}",arm switch{
                    SirVeyron.Arm.Greatsword=>new(arm,MathF.PI/2-.12f,14,-36+wave,Lean:6,Sink:4,Breath:wave,Shut:beat<3),
                    SirVeyron.Arm.Spear or SirVeyron.Arm.Staff=>new(arm,-MathF.PI/2+.12f,13,-32+wave,Lean:4,Sink:3,Breath:wave),
                    SirVeyron.Arm.Sword=>new(arm,.9f,13,-27+wave,-11,-24+wave,4,3,Breath:wave),
                    _=>new(arm,0,9,-24+wave,12,-26+wave,5,4,Breath:wave)});
            case SirVeyron.Do.Change:
                int h=part<.36f?0:part<.62f?1:2;
                return ($"change{arm}{h}",h==1?new(arm,HandX:15,HandY:-40,OffX:12,OffY:-44,Lean:1,Bare:true):Carry(arm,0,0) with{Lean=1});
            default:
                if(Bearing(3,new(man.Travel,0),0).Still)return VeyronStands(arm);
                return ($"walk{arm}{stride}{beat/4}",Carry(arm,step,beat<4?.4f:-.3f));
        }
    }
    /// <summary>He waits. The chest goes first, and what hangs from him follows one beat later.</summary>
    (string,Bestiary.VeyronPose) VeyronStands(SirVeyron.Arm arm)
    {
        int beat=(int)(clock*5)&7,roll=(int)(clock%3.2f*7.5f);
        float a=beat*MathF.Tau/8,late=a-MathF.Tau/8,chest=.5f-.8f*MathF.Cos(a),braid=-.9f*MathF.Cos(late)-chest*.4f,hem=MathF.Sin(late-.6f);
        // The point of the weapon goes round in a small, slow circle.
        var pose=Carry(arm,0,chest);
        pose=pose with{A=pose.A+.035f*MathF.Sin(a),HandX=pose.HandX+.6f*MathF.Cos(a),HandY=pose.HandY+chest*.7f,OffY=pose.OffY+(arm is SirVeyron.Arm.Sword or SirVeyron.Arm.Hands?-.9f*MathF.Cos(late):0),Braid=braid,Hem=hem};
        bool heavy=arm==SirVeyron.Arm.Greatsword,shaft=arm is SirVeyron.Arm.Spear or SirVeyron.Arm.Staff;
        if(roll>5 || !heavy && !shaft)return ($"stand{arm}{beat}",pose);
        // Every three seconds he lets the weight roll over his shoulder, or he takes a new hold on the shaft.
        float turn=MathF.Sin((roll+.5f)/6*MathF.PI);
        pose=heavy?pose with{A=pose.A+.13f*turn,HandY=pose.HandY-3*turn,Lean=pose.Lean-2*turn,Sink=pose.Sink+(roll>3?1:0)}:pose with{A=pose.A-.06f*turn,Slide=(arm==SirVeyron.Arm.Staff?-7:6)*turn,HandY=pose.HandY-turn};
        return ($"roll{arm}{beat}-{roll}",pose);
    }
    static Bestiary.VeyronPose Carry(SirVeyron.Arm arm,float step,float breath)=>arm switch{
        SirVeyron.Arm.Sword=>new(arm,2.2f+step*.06f,-13,-31,15,-29,1,1,step,breath,1),
        SirVeyron.Arm.Spear=>new(arm,-.5f+step*.04f,2,-34,Lean:1,Sink:1,Step:step,Breath:breath),
        SirVeyron.Arm.Greatsword=>new(arm,-2.45f+step*.04f,4,-39,Lean:1,Step:step,Breath:breath),
        SirVeyron.Arm.Staff=>new(arm,-.75f+step*.05f,3,-34,Lean:1,Sink:1,Step:step,Breath:breath),
        _=>new(arm,0,14,-41,8,-35,2,3,step,breath)};
    static void Rack(Clay c,SirVeyron.Arm arm,bool full)
    {
        const string wood="2c1a1c 54301f 8a5630 bd8448 e8bd7c";
        for(int d=-1;d<=1;d+=2)c.Tube(wood,d*12,-1,2.4f,d*7,-34,1.8f);
        if(full)switch(arm){
            case SirVeyron.Arm.Sword:Bestiary.Weapon(c,arm,-4,-46,MathF.PI/2);Shield(c);break;
            case SirVeyron.Arm.Spear:Bestiary.Weapon(c,arm,0,-37,-MathF.PI/2);break;
            case SirVeyron.Arm.Greatsword:Bestiary.Weapon(c,arm,0,-68,MathF.PI/2);break;
            case SirVeyron.Arm.Staff:Bestiary.Weapon(c,arm,0,-44,-MathF.PI/2);break;
            default:
                // The last stand holds only two rolls of linen.
                c.Tube(Bestiary.Linen,-6,-20,3,-6,-14,3);c.Tube(Bestiary.Linen,5,-20,3,5,-14,3);c.Line(5,-14,9,-6,"ead3ab");break;
        }
        c.Tube(wood,-10,-33,2.2f,10,-33,2.2f);c.Tube(wood,-13,-11,2.4f,13,-11,2.4f);
        for(int d=-1;d<=1;d+=2){c.Dot(d*9-1,-34,2,2,"f8d368");c.Dot(d*12-1,-12,2,2,"f8d368");}
        static void Shield(Clay c)
        {
            c.Plate("1c2036 414a68 7484a2 b4c4d4 f6fcff",2,-3,-37,7,-39,17,-37,17,-24,12,-13,7,-8,2,-13,-3,-24);
            c.Plate("121c3e 1f3566 335a92 5a8cc0 9ccbe8",2,-1,-35,7,-37,15,-35,15,-24,11,-14,7,-10,3,-14,-1,-24);c.Ball(7,-25,4,4,"6a3a1a a8702a dfa53e f8d368 fff4b8");
        }
    }

    // An old practice hall. The boards are worn pale where people have stood for a hundred years.
    static void MasteryHall(Brush b)
    {
        const int T=Arena.Top;
        string[] board={"3a2620","4f3428","644333","7a543d","916948"};
        var random=new Random(4);
        var tone=new int[40,24];var end=new int[40];
        for(int j=0;j<40;j++){end[j]=random.Next(90);for(int i=0;i<24;i++)tone[j,i]=random.Next(3);}
        for(int y=T+2;y<=Arena.Bottom+2;y++)for(int x=Arena.Left;x<Arena.Right;x++){
            int j=(y-T)/13,in1=(y-T)%13,i=(x+100+end[j])/92,u=(x+100+end[j])%92;
            float d=MathF.Sqrt((x-240)*(x-240)/3.4f+(y-168)*(y-168)*1.3f);
            // Worn wood in the ring, candle light by the wall and dark corners.
            float light=1.1f+tone[j,i]*.32f+Math.Max(0,1.15f-d/95)+Math.Max(0,1.1f-MathF.Sqrt((x-240)*(x-240)*.7f+(y-20)*(y-20)*2)/120)-Math.Max(0,(MathF.Abs(x-240)-170)/90f)-(y-T<12?.6f:0);
            light+=MathF.Sin(x*.11f+j*3+MathF.Sin(x*.035f+in1*.5f)*2.4f)>.82f?-.45f:0;
            light+=(((x&1)*2+(y&1)*3)&3)*.22f-.33f;
            if(in1==0)light=.0f;else if(in1==1)light+=.7f;
            if(u==0)light=0;else if(u is 3 or 89 && in1 is 4 or 9 && (u is 3 or 89))light=0;
            b.Box(x,y,1,1,board[Math.Clamp((int)light,0,4)]);
        }
        // The boards end at a dark skirting. The wall and the columns throw their shade on them.
        void Shade(int x,int y,float keep){var c=b.Sheet.GetPixel(x,y);b.Sheet.SetPixel(x,y,new Color(c.R*keep,c.G*keep,c.B*(keep+(1-keep)*.35f),1));}
        for(int y=T+2;y<=Arena.Bottom+2;y++)for(int x=Arena.Left;x<Arena.Right;x++){
            // A column stands at the left wall from 17 to 105 and from 181 to 275. Its shade falls down and to the right.
            int dx=x-Arena.Left,near=Math.Min(dx,y-T);bool cast=false;
            foreach(int foot in new[]{105,275}){int run=y-foot+8;cast|=run is >=0 and <12 && dx<24-Math.Abs(run-6)*2;}
            if(near<6)Shade(x,y,.56f);else if(near<10 || cast)Shade(x,y,.7f);else if(near<14)Shade(x,y,.86f);
        }
        for(int y=T;y<=Arena.Bottom+2;y++){b.Box(Arena.Left,y,4,1,"241620");b.Box(Arena.Left+3,y,1,1,"3a2620");b.Box(Arena.Left+1,y,1,1,"4f3428");b.Box(Arena.Right-3,y,3,1,"2a1a20");b.Box(Arena.Right-3,y,1,1,"4f3428");}
        foreach(var (x,w) in new[]{(Arena.Left,186-Arena.Left),(295,Arena.Right-295)}){b.Box(x,T,w,4,"241620");b.Box(x,T,w,1,"644333");b.Box(x,T+1,w,1,"3a2620");}
        // The ring, painted over many times. There are footprints of a master and of a child.
        for(int i=0;i<900;i++){
            float a=i*MathF.Tau/900;
            for(int r=0;r<2;r++){
                float w=r==0?136:129;int x=240+(int)(MathF.Cos(a)*w),y=172+(int)(MathF.Sin(a)*w*.6f);
                if((i*7+r*13)%23<19 && y<Arena.Bottom)b.Sheet.SetPixel(x,y,Canvas.Ink(r==0?"dfb878":"a8743c").Lerp(Canvas.Ink("7a543d"),(i*31%10)/22f));
            }
        }
        for(int i=0;i<9;i++){
            float a=.3f+i*.23f;
            int x=240+(int)(MathF.Cos(a)*104),y=172+(int)(MathF.Sin(a)*62);
            b.Oval(x,y,3,1,"54382a");b.Box(x+4,y,2,1,"54382a");
            int p=240+(int)(MathF.Cos(a)*84),q=172+(int)(MathF.Sin(a)*49);
            b.Box(p,q,3,1,"5a3d2d");b.Box(p+3,q,1,1,"5a3d2d");
        }
        for(int i=0;i<26;i++){int x=random.Next(130,350),y=random.Next(120,250),w=random.Next(5,17);b.Line(x,y,x+w,y+random.Next(-4,5),1,i%3==0?"b58a5c":"4f3428");}
        // The pale wall. It is newer than the hall, and it already has a crack.
        for(int y=-45;y<T;y++)for(int x=196;x<285;x++){
            int row=(y+45)/9,u=(x+(row%2)*9)%18;
            bool joint=(y+45)%9==0||u==0;
            float light=joint?1:(y+45)%9==1||u==1?3.4f:2.4f+((x*7+row*13)/18%3)*.35f;
            light+=(((x&1)*2+(y&1)*3)&3)*.2f-.3f;
            b.Box(x,y,1,1,new[]{"5a5a6c","7c7c8a","a0a0a4","c0beb8","dcd8cc"}[Math.Clamp((int)light,0,4)]);
        }
        for(int d=-1;d<=1;d+=2){
            int x=d<0?186:285;
            for(int y=-45;y<T+4;y++)for(int k=0;k<10;k++)b.Box(x+k,y,1,1,k is 0 or 9?"241a20":new[]{"916948","7a543d","644333","4f3428"}[Math.Min(3,k/2)]);
            for(int k=0;k<3;k++){b.Box(x,-34+k*20,10,3,"2c3450");b.Box(x+1,-34+k*20,8,1,"8492ac");b.Box(x+2,-33+k*20,1,1,"f6fcff");}
        }
        b.Box(186,T,109,4,"3a2620");b.Box(186,T,109,1,"a87c50");
        float cx=243;
        for(int y=-45;y<T-2;y++){
            cx+=MathF.Sin(y*1.7f)*.9f+(y%7==0?(y%2==0?2:-2):0);
            float w=y<-30?2.6f:y<-12?1.8f:1;
            b.Box((int)(cx-w)-1,y,(int)(2*w)+3,1,"6a6876");b.Box((int)(cx-w),y,(int)(2*w)+1,1,"0a0716");
            if(y%9==0){b.Line(cx,y,cx+(y%2==0?9:-8),y+6,1,"4a4858");}
        }
        // Behind it there are stars. He knows. He never looks.
        b.Box(244,-37,1,1,"ffffff");b.Box(242,-29,1,1,"9fb4e8");b.Box(243,-20,1,1,"c8d4ff");
        // Candles on both sides of the wall, and a broom.
        foreach(var x in new[]{176,304})
            for(int j=-26;j<=26;j++)for(int i=-34;i<=34;i++){
                float r=MathF.Sqrt(i*i/1.7f+j*j);
                if(r<26 && (((i&1)*2+(j&1)*3)&3)<(1-r/26)*5 && T+26+j>T+1){int px=x+i,py=T+26+j;var under=b.Sheet.GetPixel(px,py);b.Sheet.SetPixel(px,py,under.Lerp(Canvas.Ink("ffb052"),.3f*(1-r/26)+.05f));}
            }
        foreach(var x in new[]{176,304})b.Set(x,T+24,30,46,c=>{
            c.Ball(0,-2,8,3,"3a2620 6a4a30 a8702a dfa53e f8d368");c.Tube(Bestiary.Bone,-3,-3,2.4f,-3,-15,2.2f);c.Tube(Bestiary.Bone,3,-2,2.2f,3,-10,2);c.Dot(-5,-9,1,5,"fff5d3");c.Dot(-4,-19,2,3,"ffe482");c.Dot(-4,-20,1,1,"ffffff");c.Dot(2,-14,2,3,"ffe482");});
        b.Set(484,T+24,50,70,c=>{c.Tube(Bestiary.Wood,0,-12,1.4f,9,-54,1.3f);c.Plate("5a3a1c 8a5f2c bb8c42 e0ba68 f8e4a0",2,(u,v)=>(int)MathF.Floor(u+50)%2==0?-1:0,-6,-1,5,0,4,-14,-1,-15);c.Line(-3,-11,4,-10,"98293a");});
        // Straw figures for beginners. One of them is very small.
        foreach(var (x,y,size) in new[]{(20,88,1f),(462,96,1f),(12,120,.62f)})b.Set(x,y,60,80,c=>{
            const string straw="5a3a1c 8a5f2c bb8c42 e0ba68 f8e4a0";
            c.Scale=size;c.Tube(Bestiary.Wood,0,0,2.4f,0,-20,2.2f);c.Tube(Bestiary.Wood,-10,0,2,10,0,2);
            c.Ball(0,-28,10,13,straw,0,(u,v)=>(int)MathF.Floor(u*9+v*3+40)%3==0?-1:0);c.Tube(straw,-20,-34,3.4f,20,-34,3.4f);c.Ball(0,-47,7,7.4f,straw,0,(u,v)=>(int)MathF.Floor(u*8+40)%3==0?-1:0);
            c.Line(-9,-31,9,-29,"98293a");c.Line(-9,-25,9,-24,"98293a");c.Line(-4,-33,3,-22,"3a2620");c.Dot(-3,-48,2,2,"2c1a1c");c.Dot(3,-48,2,2,"2c1a1c");
        },10);
    }
}
