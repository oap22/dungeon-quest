using System;

/// <summary>The great foes of Chapter III, painted around their feet. Light falls from the upper left.</summary>
internal static class ThirdGuardians
{
    internal const string
        Steel="1a2138 3a4c69 6583a0 9dbdcc e6f8fb",Gold="2f1a2a 7a4426 c08138 ecb95a fff2b4",
        Bronze="2a1c26 6d4430 a86f42 d8a063 ffe3a6",Hurt="8a6a5a e8d8c0 fff3df fffdf4 ffffff",
        Lapis="171731 24375c 34587f 4f86a3 93c9cf",Linen="35242f 8b6a5c c5a47c ead3a2 fff5d6",
        Wrap="35242f 7d6250 b99a72 dfc493 fff0c8",Skin="2a1a24 6b4237 96623f be8a55 e9bd80",
        Ice="16243f 335b82 5c9abb 9cdcea f2ffff",Scale="142038 34506f 5782a0 8fbccd e2f8fb",
        Tide="0d2433 17495a 26808b 48b3a8 9fe6c9",Rust="301626 6a2b36 9c4240 cf6f50 f6b47c",
        Dusk="241530 53315f 85559a b98ac0 ecc9ec";

    static string Or(bool hurt,string hues)=>hurt?Hurt:hues;

    internal static void Knight(ThirdForm g,string metal,string cloth,string trim)
    {
        g.Robe(3,-52,-3,11,22,cloth,5,4);
        g.Limb(9,-26,10,-7,6,5,metal);g.Limb(-8,-26,-10,-6,6.5f,5.5f,metal);
        g.Orb(12,-4,8,5,metal);g.Orb(-12,-3,9,5,metal);
        g.Orb(10,-16,5,5,trim);g.Orb(-9,-16,6,5,trim);
        g.Robe(0,-32,-15,11,15,cloth,0,3);
        g.Plate(-5,-31,11,19,trim);g.Box(-3,-27,7,1,trim.Split(' ')[1]);g.Box(-3,-22,7,1,trim.Split(' ')[1]);
        g.Orb(0,-41,16,14,metal);
        g.Line(0,-51,0,-32,1,metal.Split(' ')[1]);g.Line(-9,-38,0,-33,1,metal.Split(' ')[1]);g.Line(9,-38,0,-33,1,metal.Split(' ')[1]);
        g.Line(-10,-39,-1,-34,1,metal.Split(' ')[4]);
        g.Plate(-13,-32,27,6,trim);g.Gem(0,-29,trim.Split(' ')[4]);
    }
    static void Shoulders(ThirdForm g,string metal,string trim)
    {
        foreach(int s in new[]{1,-1}){
            g.Orb(s*17,-46,9,6,metal);g.Orb(s*16,-51,10,8,metal);
            for(int i=-7;i<=7;i++)g.Box(s*16+i,-47+Math.Abs(i)/3*-1,1,2,trim.Split(' ')[i<-2?4:i<3?3:2]);
        }
    }
    static void Helm(ThirdForm g,string metal,string trim,string eyes)
    {
        g.Orb(0,-61,10,11,metal);
        g.Box(-8,-62,17,5,"100d1c");g.Box(-6,-61,4,2,eyes);g.Box(3,-61,4,2,eyes);
        g.Box(-1,-71,3,21,trim.Split(' ')[2]);g.Box(-1,-71,1,20,trim.Split(' ')[4]);
        g.Box(-9,-64,19,2,trim.Split(' ')[3]);g.Box(-9,-64,9,1,trim.Split(' ')[4]);
        for(int i=0;i<3;i++){g.Box(-6,-55+i*2,3,1,"241d2c");g.Box(4,-55+i*2,3,1,"241d2c");}
    }

    /// <summary>A mask, a tide shield and the plates of a drowned guard.</summary>
    internal static void Sentry(ThirdForm g,bool hurt,bool shield,bool raised)
    {
        string metal=Or(hurt,Bronze),cloth=Or(hurt,Tide);
        Knight(g,metal,cloth,Or(hurt,Gold));
        g.Limb(16,-48,raised?26:22,raised?-62:-31,5.5f,4.5f,metal);
        g.Orb(raised?27:22,raised?-65:-28,5,5,metal);
        g.Limb(-16,-48,-20,-34,5.5f,4.5f,metal);
        Shoulders(g,metal,Or(hurt,Gold));Helm(g,metal,Or(hurt,Gold),"8ffff0");
        // A tall fan of green bronze stands on the helm.
        for(int k=-4;k<=4;k++)g.Limb(k,-71,k*3,-83+Math.Abs(k),1.6f,2.2f,k%2==0?cloth:metal);
        if(!shield){g.Orb(-21,-31,5,5,metal);return;}
        g.Orb(-14,-29,18,19,metal);g.Orb(-15,-30,14,15,cloth);g.Orb(-15,-30,7,7,Or(hurt,Gold));
        for(int i=0;i<10;i++){
            double a=i*Math.PI/5;
            g.Orb(-14+(int)(16*Math.Cos(a)),-29+(int)(17*Math.Sin(a)),1,1,"6d4430 d8a063 ffe3a6 ffe3a6 ffffff");
        }
    }

    /// <summary>One wing panel after another turns rotten as the corruption grows.</summary>
    internal static void Dragon(ThirdForm g,bool hurt,string pose,int flap,int tier,bool open)
    {
        string scale=Or(hurt,Scale),rot=tier switch{0=>"241533 4d3a68 7a5a93 a582b0 d9bfe0",1=>"26122e 5a2b5c 8a447a b9689a eda6cc",_=>"260d27 4e173f 7d2458 b13f78 f084a8"};
        string sound="152240 2f4a6b 4a7191 76a4b8 bfe3ea",bone="1a2744 56789a 9cc4d3 d3f0f5 ffffff";
        bool down=pose=="down",fly=pose=="fly";
        int rise=down?-26:fly?flap:0,sink=down?13:0;
        foreach(int s in new[]{1,-1}){
            int sx=s*13,sy=-42+sink,wx=s*42,wy=-72-rise+sink;
            int[] u={s*92,s*83,s*61,s*32},v={-58-rise*2+sink,-24-rise+sink,-9-rise/2+sink,-13+sink};
            if(down){v[0]=-14;v[1]=-4;v[2]=-1;v[3]=-3;wy=-36;}
            for(int i=0;i<3;i++)g.Sail(wx,wy,u[i],v[i],u[i+1],v[i+1],Or(hurt,i>=2-tier?rot:sound));
            g.Sail(sx,sy,wx,wy,u[3],v[3],Or(hurt,sound));
            for(int i=1;i<4;i++)g.Limb(wx,wy,u[i],v[i],2.2f,1,bone);
            g.Limb(wx,wy,u[0],v[0],3,1,bone);g.Limb(sx,sy,wx,wy,5.5f,3.6f,scale);
            g.Orb(wx,wy,4,4,scale);g.Limb(wx,wy-2,wx-s*2,wy-12,2.4f,.8f,bone);
            for(int j=0;j<=tier;j++)g.Orb(s*(50+j*12),(wy+v[1])/2+j*3,3,3,"5a1f4c a83a70 ef6193 ff9fbc ffffff");
        }
        // Tail, haunches and a deep plated chest.
        int px=16,py=-8;
        for(int i=0;i<16;i++){
            int qx=18+i*3,qy=-8+(int)(7*Math.Sin(i*.42));
            g.Limb(px,py,qx,qy,9-i*.5f,8.5f-i*.5f,scale);px=qx;py=qy;
        }
        g.Limb(px,py,px+7,py-7,3,1,bone);
        foreach(int s in new[]{1,-1}){
            g.Orb(s*19,-15,11,13,scale);
            g.Limb(s*21,-10,s*25,-3,6,5,scale);
            for(int j=-1;j<=1;j++)g.Limb(s*25+j*5,-2,s*26+j*6,2,2.2f,.8f,bone);
        }
        g.Orb(0,-28+sink/2,21,down?15:22,scale);
        for(int j=0;j<6;j++){
            int w=11-Math.Abs(j-2)*3/2,y=-42+j*6+sink;
            if(y>-7)break;
            g.Orb(0,y,w,4,"2c4560 6f98ad a9cfd8 dcf4f4 ffffff");
        }
        foreach(int s in new[]{1,-1}){
            int step=fly?s*17:s*13,foot=fly?-9:-2;
            g.Limb(s*15,-33+sink,step,-15+sink/2,7,5,scale);g.Limb(step,-15+sink/2,step+s,foot-2,5,5,scale);
            for(int j=-1;j<=1;j++)g.Limb(step+s+j*4,foot,step+s+j*5,foot+(fly?6:4),2.2f,.8f,bone);
        }
        int hx=down?-6:0,hy=down?-26:-64;
        for(int i=0;i<=8;i++){
            float t=i/8f;
            g.Orb((int)(hx*t),(int)(-42+sink+(hy+42-sink+4)*t),11-(int)(3*t),8,scale);
        }
        foreach(int s in new[]{1,-1}){
            g.Limb(hx+s*8,hy-6,hx+s*19,hy-17,4,3,bone);g.Limb(hx+s*19,hy-17,hx+s*17,hy-31,3,.8f,bone);
            for(int j=0;j<3;j++)g.Limb(hx+s*11,hy+j*4,hx+s*(21-j*2),hy-3+j*7,2.4f,.8f,bone);
        }
        g.Orb(hx,hy,14,12,scale);
        for(int j=0;j<4;j++)g.Limb(hx,hy-9+j*3,hx,hy-20+j*5,2.4f,.8f,bone);
        int gape=pose=="bite"?9:0;
        g.Orb(hx,hy+13+gape,9,5,scale);
        if(gape>0){
            g.Oval(hx,hy+13,9,8,"2a1230");g.Oval(hx,hy+17,5,4,"b2486c");
            for(int j=-2;j<=2;j++)g.Limb(hx+j*4,hy+20,hx+j*4,hy+15,1.4f,.5f,bone);
        }
        g.Orb(hx,hy+8,10,8,scale);g.Orb(hx-1,hy+4,7,6,"34506f 5782a0 8fbccd c2e4ea ffffff");
        foreach(int s in new[]{1,-1}){
            g.Box(hx+s*4-1,hy+9,3,2,"16243f");
            for(int j=0;j<2;j++)g.Limb(hx+s*(4+j*4),hy+13,hx+s*(4+j*4),hy+18-j,1.5f,.5f,bone);
            g.Limb(hx+s*3,hy-1,hx+s*13,hy-7,2.6f,2,bone);
            g.Box(hx+s*8-3,hy-2,7,4,"121a30");g.Box(hx+s*8-2,hy-1,5,2,open?"93fdf4":"ff759a");g.Box(hx+s*8-2,hy-1,2,1,"ffffff");
        }
    }

    internal static void Brazier(ThirdForm g)
    {
        g.Limb(-6,0,-3,-14,2.4f,2,Bronze);g.Limb(7,0,3,-14,2.4f,2,Bronze);g.Limb(0,2,0,-14,2.4f,2,Bronze);
        g.Orb(0,-17,14,8,Bronze);g.Box(-15,-24,31,5,"2a1c26");g.Box(-14,-23,29,2,"ffe3a6");g.Box(-6,-23,21,2,"d8a063");
        g.Oval(0,-24,11,3,"3a2028");for(int i=-2;i<=2;i++)g.Orb(i*4,-24,3,2,"24141f 4b2c2c 6d4430 8c5936 bd8450");
    }
    internal static void Pillar(ThirdForm g,bool broken)
    {
        for(int i=-3;i<=3;i++){
            int h=broken?8+Math.Abs(i*5)%7:58-Math.Abs(i)*9+Math.Abs(i*7)%5,a=i*6;
            for(int j=0;j<h;j++){
                int w=Math.Min(5,1+j/3);
                g.Box(a-w,-h+j,2*w+1,1,"16243f");
                g.Box(a-w+1,-h+j,w,1,i<0?"9cdcea":"7dbfd4");g.Box(a+1,-h+j,w-1,1,i<1?"5c9abb":"447a9f");
                if(w>3)g.Box(a-w+1,-h+j,1,1,"f2ffff");
            }
        }
        for(int j=-3;j<=4;j++)for(int i=-26;i<=26;i++)
            if(j>-3+(int)(1.5*Math.Sin(i*.5)+Math.Abs(i)/11) && Math.Abs(i)<26-j*j/2)g.Box(i,j,1,1,j>2?"7f9db5":i<8?"e4f4f8":"c3dbe6");
    }
}
