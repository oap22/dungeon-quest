using System;

// The first enemy. It wears what every scarecrow on the mill road wears, but it got down from its pole.
static partial class Bestiary
{
    const string Coat="2a1f36 43334f 5f4a6e 7b628c a48bb0",Straw="6b4426 a5742f d3a044 f3cc6a fff0b0",Sack="5a3a2c 8d6340 bd8f58 dcb47c f4dba8",Felt="24161b 3d2726 5a3b30 80573f b07f55";
    static void Strawman(Clay c,Pose p)
    {
        // Two stiff poles for legs. It rocks from one to the other.
        float rock=p.Step*2.2f,lean=-3*p.Wind+7*p.Hit,dip=1.5f*p.Wind+3*p.Hit,hip=-17;
        float Up(int d)=>Math.Max(0,p.Lift*d)*3;
        c.Tube(Wood,Far,4,hip,2.2f,6+rock-2*p.Hit,-2-Up(-1),2);
        c.Tube(Wood,Grain,-4,hip,2.3f,-6-rock-3*p.Hit,-2-Up(1),2.1f);
        float sx=lean+rock*.5f,sy=-37+dip;
        // Straw for a hand. The fingers spread before a blow.
        void Hand(float x,float y,float angle,float open,float length)
        {
            for(int i=-2;i<=2;i++)c.Spike(Straw,x,y,angle+i*open,length-Math.Abs(i),2.4f,i%2==0?3:2);
        }
        // The far arm hangs and swings.
        float fx=sx+17+2*p.Hit,fy=sy+17-p.Step*2;
        c.Tube(Coat,Far,sx+7,sy+2,3.2f,sx+14,sy+6,3,fx,fy,2.7f);
        Hand(fx,fy,1.35f,.3f,8);
        // A coat with a torn hem that opens over the legs.
        float sway=p.Step*1.4f-lean*.35f;
        c.Plate(Coat,2,(u,v)=>{
                float middle=sx*(-v-12)/28;
                return (Math.Abs(u-middle)<.8f?-2:0)+((int)MathF.Floor((u-middle)*.34f+90)%3==0?-1:0);
            },
            sx-9,sy-1,sx+9,sy-1,12-sway,-14,9-sway,-9,6-sway,-13,2-sway,-8,-2-sway,-13,-6-sway,-8,-9-sway,-13,-13-sway,-11);
        for(int i=0;i<4;i++)c.Dot(-9+i*6-sway,-11+i%2*2,1,3,"d3a044");
        c.Plate("33401f 4d6034 71864a 93a862 bccb8a",3,sx*.4f-9,-22+dip*.4f,sx*.4f-4,-21+dip*.4f,-5-sway*.6f,-16,-10-sway*.6f,-17);
        c.Plate(Sack,2,sx*.5f+3,-27+dip*.5f,sx*.5f+9,-28+dip*.5f,sx*.5f+10,-21+dip*.4f,sx*.5f+4,-20+dip*.4f);
        for(int i=0;i<3;i++)c.Dot(sx*(1-i*.25f)-2,sy+6+i*5,2,2,"fbd687");
        // Straw at the neck.
        for(int i=-4;i<=4;i++)c.Spike(Straw,sx+i*.9f,sy-2,1.57f-i*.24f,8-Math.Abs(i)*.4f,2.6f,i%2==0?3:2);
        // A stitched sack looks out from under the hat.
        float hx=sx+2.5f+p.Wind,hy=sy-9+p.Breath*.4f,tilt=.1f*p.Step+.18f*p.Wind-.12f*p.Hit;
        c.Ball(hx,hy,8.8f,8.8f,Sack,tilt,(u,v)=>v>.8f?0:u<.55f?1:0);
        for(int d=0;d<2;d++){
            float ex=hx-3.4f+d*7;
            c.Dot(ex-1,hy-3,3,5,"150d1c");c.Dot(ex-2,hy-2,5,3,"150d1c");
            c.Dot(ex,hy-2,p.Wind>0||p.Hit>0?2:1,p.Wind>0||p.Hit>0?2:1,"fffbe0");
        }
        c.Line(hx-5,hy+5,hx+6,hy+4.4f,"24161b");
        for(int i=0;i<3;i++)c.Dot(hx-3+i*4,hy+4,1,3,"24161b");
        // The hat.
        c.Ball(hx,hy-7,13,3.2f,Felt,tilt-.06f);
        c.Ball(hx-.5f,hy-10,7.4f,8,Felt,tilt,null,.35f);
        c.Tube("24161b 24161b 3a2329 4d3030 6b4231",hx-7,hy-7.6f,1.3f,hx+6.5f,hy-8,1.3f);
        // The near arm is far too long. It creaks up a notch at a time, then falls like a gate.
        float ax=sx-7,ay=sy+2,ex2,ey2,nx,ny,way;
        if(p.Hit>.9f){ex2=ax+15;ey2=ay+1;nx=ax+31;ny=ay+17;way=.7f;}
        else if(p.Hit>0){ex2=ax+11;ey2=ay+7;nx=ax+22;ny=ay+24;way=1.2f;}
        else if(p.Wind>0){ex2=ax-9+3*p.Wind;ey2=ay+3-13*p.Wind;nx=ax-14+11*p.Wind;ny=ay+9-39*p.Wind;way=-.4f-1.5f*p.Wind;}
        else{ex2=ax-7;ey2=ay+6;nx=ax-10+p.Step;ny=ay+18+p.Step*1.5f;way=1.75f;}
        Hand(nx,ny,way,p.Wind>0||p.Hit>0?.42f:.26f,p.Wind>0||p.Hit>0?10:8);
        c.Tube(Coat,Bands,ax,ay,3.8f,ex2,ey2,3.5f,nx,ny,3);
        c.Ball(nx,ny,3.4f,2.4f,Straw,way+1.57f);
        Horns(c,p,hx,hy-14);
    }
}

public partial class Room
{
    /// <summary>A strawman of the mill road. It keeps the timing of the small foes in <see cref="Encounter"/>.</summary>
    void MillRoadFoe(Foe foe)
    {
        float ready=foe.Attack>Encounter.Recovery?1.01f-(foe.Attack-Encounter.Recovery)/Encounter.Windup:0;
        float hit=ready<=0?Math.Max(0,(foe.Attack-Encounter.Recovery*.35f)/(Encounter.Recovery*.65f)):0;
        int turn=foe.Facing%8,side=turn is 2 or 6?foe.Enemy.X<=visit.Feet.X?1:-1:turn is 0 or 1 or 7?1:-1;
        Beast("Strawman",foe,Pose.At(clock*.8f+foe.Enemy.X*.01f,Math.Max(0,ready),hit),side);
    }
}
