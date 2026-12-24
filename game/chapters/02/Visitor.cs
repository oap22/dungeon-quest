using System;

static partial class Bestiary
{
    // The forest's try at a visitor. The visitor is the traveller, so the hair, the mantle and the sword are theirs.
    static void Visitor(Clay c,Pose p)
    {
        const string cape="33171b 5e2a28 8b4538 b36a50 d99a78",hair="2a1a16 4a2c1e 70452a 99683b c49254";
        float lean=-2*p.Wind+5*p.Hit,sink=1.5f*p.Wind+p.Hit+p.Breath*.5f,step=p.Step*3,hip=-14+sink*.5f,chest=-23+sink;
        // A stiff mantle. It does not blow in the wind.
        c.Plate(cape,1,Slats,lean-6,chest-5,lean+3,chest-5,-2-p.Hit*4,-5,-6-p.Hit*5,-7,-9-p.Hit*5,-4,-14-p.Hit*5,-8);
        void Leg(int d)
        {
            float foot=d*3.5f+d*-step+(d>0?6:-4)*p.Hit,up=Math.Max(0,-p.Lift*d)*2;
            Pegged(c,2.5f,d>0,d*2.6f,hip,(d*2.6f+foot)/2+1.2f,hip*.52f-up*.6f,foot,-3-up);
            c.Tube(d>0?Limb:hair,Rings,foot-.4f,-4-up,2.6f,foot+2.4f,-1.6f-up,1.9f);
        }
        Leg(1);
        float fx=lean+8-3*p.Wind,fy=chest+9-p.Step;
        Pegged(c,2.1f,true,lean+4,chest-2,lean+8,chest+4,fx,fy);
        Leg(-1);
        c.Tube(Carved,Rings,0,hip-1,4.6f,lean*.6f,chest+2,5.4f,lean,chest-2,5.6f);
        c.Tube(Wood,-4.6f,hip-1.5f,1.4f,4.8f,hip-1.5f,1.4f);
        c.Ball(lean+.5f,chest-4,7.6f,3.8f,cape,.05f,Turned);
        float hx=lean+1.4f,hy=chest-12.5f;
        c.Ball(hx,hy,6.4f,6.8f,Carved,0,(u,v)=>v>-.1f && u<.7f?1:Turned(u,v));
        c.Ball(hx-1,hy-4.2f,6.9f,4.4f,hair,-.12f,Fell,.35f);
        c.Tube(hair,Fell,hx-5.6f,hy-3,2,hx-5.9f,hy+1,1.2f);
        for(int i=0;i<3;i++)c.Spike(hair,hx-4+i*3.4f,hy-6,-1.9f+i*.35f,4.5f,3,2+i%2);
        c.Leaf(hx-2,hy-8,-2.1f,6,Leafy);c.Leaf(hx+3,hy-7.5f,-.9f,5,Leafy);
        // The face is almost right. It never moves.
        foreach(int i in new[]{0,4})c.Dot(hx+i-.4f,hy,1,2,"1c0f12");
        c.Line(hx,hy+4,hx+3,hy+4,"5a3022");
        // A wooden sword in the near hand.
        float sx=lean-5,sy=chest-2,x,y,a;
        if(p.Hit>.9f){x=lean+11;y=chest+2;a=-.1f;}
        else if(p.Hit>0){x=lean+8;y=chest+7;a=.6f;}
        else{x=sx-3-p.Wind;y=sy+9-17*p.Wind;a=.75f-2.3f*p.Wind;}
        float u=MathF.Cos(a),v=MathF.Sin(a);
        c.Spike(Carved,x+u*3,y+v*3,a,20,4,3);
        c.Tube(Limb,x+u*3-v*3.4f,y+v*3+u*3.4f,1.2f,x+u*3+v*3.4f,y+v*3-u*3.4f,1.2f);
        Pegged(c,2.3f,false,sx,sy,(sx+x)/2-2*(1-p.Hit),(sy+y)/2+1.5f,x,y);
        Horns(c,p,hx,hy-7);
    }
    static int Slats(float u,float v)=>(int)MathF.Floor(u*.45f+v*.12f+90)%3==0?-1:0;
}
