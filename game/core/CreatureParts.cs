using System;

// Fighters, wings and coils that species of several chapters are built from.
static partial class Bestiary
{
    static int Far(float u,float v)=>-1;
    static int Grain(float u,float v)=>(int)MathF.Floor(u*5+MathF.Sin(v*5)*.7f+20)%3==0?-1:0;
    static int Fell(float u,float v)=>(int)MathF.Floor(u*17+v*4+90)%4==0?-1:0;
    static int Bands(float u,float v)=>(int)MathF.Floor((v+u*.3f)*4+20)%2==0?-1:0;
    const string Horn="4b1c3d 7a2a50 aa4470 d6759a f7b7c9";

    /// <summary>Colours and size of an upright fighter.</summary>
    readonly record struct Suit(string Cloth,string Plate,float Bulk=1,float Rise=0,Func<float,float,int> Weave=null);
    // The near hand carries the weapon from a high guard, back, then across the body.
    static void Guard(Clay c,Pose p,Suit s,Action<float,float> head,Action<float,float> far,Action<float,float,float> near,float? aim=null)
    {
        float b=s.Bulk,lean=-3*p.Wind+6*p.Hit,sink=3*p.Wind+2*p.Hit+p.Breath,step=p.Step*3;
        float hip=-15-s.Rise*.55f+sink*.6f,chest=-25-s.Rise+sink,neck=-36-s.Rise-(b-1)*7+sink;
        void Leg(float x,float foot,float raise,bool back)
        {
            Func<float,float,int> mark=back?Far:s.Weave;
            c.Tube(s.Cloth,mark,x,hip,3.5f*b,x+(foot-x)*.6f+1.5f,hip*.5f-raise,2.9f*b,foot,-5-raise,2.3f*b);
            c.Tube(s.Plate,back?Far:null,foot-.5f,-7-raise,2.5f*b,foot,-3-raise,2.6f*b,foot+4.2f*b,-1.9f-raise,1.9f);
        }
        Leg(3*b,4*b-step+6*p.Hit+2*p.Wind,Math.Max(0,-p.Lift)*2,true);
        float fx=lean+13*b+3*p.Breath-5*p.Wind-9*p.Hit,fy=chest+5+2*p.Hit;
        if(aim is float up){
            // Both hands work along the line of the shot.
            fx=lean+3+MathF.Cos(up)*12;fy=chest-3+MathF.Sin(up)*12;
            c.Tube(s.Cloth,Far,lean+3*b,chest-3,3.2f*b,(lean+3*b+fx)/2,(chest-3+fy)/2+1,3*b,fx,fy,2.6f*b);
        }else c.Tube(s.Cloth,Far,lean+5*b,chest-3,3.2f*b,lean+10*b,chest+2,3*b,fx,fy,2.6f*b);
        Leg(-3*b,-4*b+step-3*p.Hit-3*p.Wind,Math.Max(0,p.Lift)*2,false);
        c.Ball(lean+6*b,chest-4,3.6f*b,3*b,s.Plate,.4f,Far);
        // Coat tails, a narrow waist and a breastplate that widens to the shoulders.
        for(int i=2;i>=0;i--){
            float u=lean*.2f+(i-1)*4.6f*b,w=2.8f*b,sway=(p.Step*.8f-lean*.35f)*(i==1?.6f:1);
            c.Plate(s.Cloth,i==1?3:2,u-w,hip-2,u+w,hip-2,u+w*1.15f-sway,hip+6+i%2*2,u-sway,hip+8+i%2*2,u-w*1.15f-sway,hip+6+i%2*2);
        }
        c.Tube(s.Plate,s.Weave??((u,v)=>Math.Abs(v)<.12f?1:0),lean*.2f,hip-3,5*b,lean*.4f,chest+4,6.4f*b,lean*.55f,chest-2,7.2f*b);
        c.Tube(Wood,lean*.2f-5*b,hip-2,1.5f,lean*.2f+5.4f*b,hip-2,1.5f);c.Ball(lean*.2f+1.5f,hip-2,1.9f,1.8f,Brass);
        far?.Invoke(fx,fy);
        head(lean+1.5f,neck);
        float sx=lean-6.5f*b,sy=chest-3,hx,hy,angle;
        if(p.Hit>0){hx=lean+11*b+2*p.Hit;hy=chest+(p.Hit>.9f?0:5);angle=p.Hit>.9f?-.15f:.6f;}
        else{
            hx=sx-3*b-2*p.Wind;hy=chest+8-17*p.Wind;
            angle=-1.35f-1.3f*p.Wind+p.Breath*.06f;
        }
        if(aim is float pull){
            float back=p.Hit>0?-3:3+8*p.Wind;
            hx=fx-MathF.Cos(pull)*back;hy=fy-MathF.Sin(pull)*back;
        }
        near(hx,hy,angle);
        c.Tube(s.Cloth,s.Weave,sx,sy,3.3f*b,(sx+hx)/2-1.5f*(1-p.Hit),(sy+hy)/2+1.5f,3*b,hx,hy,2.6f*b);
        c.Ball(sx-.6f,sy+1.4f,3.7f*b,2.6f*b,s.Plate,-.5f);
        c.Ball(sx+.4f,sy-1.4f,4.4f*b,3*b,s.Plate,-.45f);
        c.Ball(hx,hy,2.1f*b,2*b,s.Plate);
    }
    static void Horns(Clay c,Pose p,float x,float y)
    {
        for(int i=0;i<p.Rank;i++)for(int d=-1;d<=1;d+=2)
            c.Spike(Horn,x+d*(3+i*2),y+i*2,-1.57f+d*(.45f+i*.45f),9-i*2,3.6f);
    }
    static void Slit(Clay c,float x,float y,string glow)
    {
        c.Dot(x-3,y-1,10,3,"150d1c");
        c.Dot(x-1,y,2,1,glow);c.Dot(x+4,y,2,1,glow);
    }
    static void Sword(Clay c,float x,float y,float angle,float length,string metal,float broad=4.4f)
    {
        float u=MathF.Cos(angle),v=MathF.Sin(angle);
        c.Spike(metal,x+u*3,y+v*3,angle,length,broad);
        c.Line(x+u*5,y+v*5,x+u*(length-4),y+v*(length-4),metal.Split(' ')[2]);
        c.Tube(Brass,x+u*3-v*4,y+v*3+u*4,1.4f,x+u*3+v*4,y+v*3-u*4,1.4f);
    }

    static void Wing(Clay c,int d,float x,float y,float flap,float span,string skin,string bone,bool far)
    {
        // Three fingers hold a scalloped sail.
        float ex=x+d*span*.38f,ey=y-span*(.18f+.42f*flap),tx=x+d*span,ty=y-span*(.05f+.75f*flap);
        float ax=x+d*span*.86f,ay=y+span*(.42f-.3f*flap),bx=x+d*span*.52f,by=y+span*(.52f-.12f*flap),gx=x+d*span*.2f,gy=y+span*.42f;
        c.Plate(skin,far?1:2,(u,v)=>(int)MathF.Floor((u-ex)*.32f+(v-ey)*.12f+40)%3==0?-1:0,
            x,y-2,ex,ey,tx,ty,(tx+ax)/2-d*span*.12f,(ty+ay)/2,ax,ay,(ax+bx)/2,(ay+by)/2-span*.13f,bx,by,(bx+gx)/2,(by+gy)/2-span*.12f,gx,gy,x,y+4);
        c.Tube(bone,x,y,2.2f,ex,ey,1.8f,tx,ty,.8f);
        c.Line(ex,ey,ax,ay,bone.Split(' ')[3]);c.Line(ex,ey,bx,by,bone.Split(' ')[3]);
        c.Spike(Bone,ex,ey,-1.57f+d*.4f,5,2.4f);
    }
    static void Bat(Clay c,Pose p,string skin,string fur,string eye)
    {
        // The feet of the body hang above the ground. Beast adds the height.
        float flap=p.Wind>0?.75f+.25f*p.Wind:p.Hit>0?-.75f:p.Lift,y=-20-p.Step*1.5f+2*p.Wind,lean=5*p.Hit;
        Wing(c,1,lean+5,y-3,flap,30,skin,fur,true);
        Wing(c,-1,lean-5,y-3,flap,30,skin,fur,false);
        for(int d=-1;d<=1;d+=2)c.Spike(Bone,lean+d*3,y+8,1.57f-.3f*d+(p.Hit>0?-.7f:0),6,2.4f);
        c.Ball(lean,y+2,7,8.5f,fur,0,Fell);
        for(int d=1;d>=-1;d-=2){
            c.Plate(fur,2,lean+d*2,y-8,lean+d*8,y-20,lean+d*8,y-6);
            c.Plate(skin,1,lean+d*4,y-9,lean+d*7,y-16,lean+d*7,y-7);
        }
        c.Ball(lean+1,y-5,7.5f,6.5f,fur,0,Fell);
        c.Ball(lean+3,y-2,4,2.8f,fur);
        c.Eye(lean-2,y-6,eye);c.Eye(lean+5,y-6,eye);
        c.Dot(lean+1,y,6,p.Hit>0?4:1,"2a0e1d");
        c.Dot(lean+1,y,1,3,"fff5d3");c.Dot(lean+6,y,1,3,"fff5d3");
        Horns(c,p,lean,y-9);
    }
    // A body that rises from its own pool. The fins open before a bite.
    static void Serpent(Clay c,Pose p,string skin,string belly,string eye,bool lure)
    {
        float lean=-6*p.Wind+13*p.Hit,sway=p.Step*2,rise=4*p.Wind-9*p.Hit,hx=9+lean,hy=-37-rise+p.Breath*2;
        if(belly==Brass){
            // A land snake rests on two coils.
            c.Tube(skin,Bands,-19,-4,3,-4,-7,4.5f,13,-5,4);c.Tube(skin,Bands,14,-5,4.5f,0,-3,5,-16,-3.5f,4.5f);
        }else for(int i=0;i<2;i++)c.Ball(-1,-1.5f,17-i*5,4-i,i==0?"16324a 22566e 347f92 6ab7bf c5f3ec":skin,0,Far);
        c.Tube(skin,Bands,-19,-3,1.5f,-24,-12-sway,2.6f,-19,-17-sway,1);
        c.Plate(belly,2,-22,-13-sway,-32,-19-sway*2,-27,-10-sway);
        float mx=-8+lean*.3f-sway,my=-20-rise*.5f;
        c.Plate(belly,2,(u,v)=>(int)MathF.Floor(v*.5f+90)%2==0?-1:0,mx-4,my-9,mx-15-3*p.Wind,my-14-3*p.Wind,mx-13,my-3,mx-16,my+4,mx-5,my+8);
        c.Tube(skin,(u,v)=>v>.35f?1:(int)MathF.Floor(u*14)%2==0?-1:0,3,-3,8,-7+lean*.1f-sway,-13,8,mx,my-5,7,hx-6,hy+3,6);
        for(int i=0;i<5;i++)c.Dot(-1-i*1.6f+lean*.1f,-7-i*4-rise*.1f*i,4,1,belly.Split(' ')[3]);
        float jaw=2+3*p.Wind+6*p.Hit;
        c.Tube(skin,hx,hy+4,4,hx+11,hy+4+jaw,2);
        if(p.Wind>0||p.Hit>0){
            c.Plate("2a0e1d 4a1830 7a2a44 a8485a d67a78",1,hx+2,hy+2,hx+14,hy+1,hx+12,hy+2+jaw);
            for(int i=0;i<3;i++)c.Dot(hx+6+i*3,hy+1+jaw,1,2,"fff5d3");
        }
        for(int d=0;d<2;d++)c.Plate(belly,2-d,hx-5,hy-1+d*3,hx-15-4*p.Wind,hy-9+d*9,hx-13-2*p.Wind,hy+1+d*9,hx-3,hy+5);
        c.Ball(hx,hy,8,6.5f,skin,.1f);
        c.Tube(skin,hx+3,hy-1,4.8f,hx+13,hy,2.8f);
        for(int i=0;i<4;i++)c.Dot(hx+6+i*3,hy+3,1,2+i%2,"fff5d3");
        c.Dot(hx+14,hy-2,1,1,"0f1424");
        c.Eye(hx+3,hy-2,eye);
        if(lure){
            float lx=hx+14+3*p.Hit,ly=hy-13+p.Step*1.5f;
            c.Tube(skin,hx,hy-6,1.5f,hx+7,hy-15,1,lx,ly,.8f);
            c.Ball(lx+1,ly+2,3.2f,3.2f,"a8542a e0903c ffc75c ffeb9c ffffe8");
        }else for(int i=0;i<4;i++)c.Spike(belly,hx-6+i*3,hy-4,-2.3f+i*.25f,9-i,3.6f);
        Horns(c,p,hx-1,hy-4);
    }
}
