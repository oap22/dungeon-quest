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

    internal static void Brazier(ThirdForm g)
    {
        g.Limb(-6,0,-3,-14,2.4f,2,Bronze);g.Limb(7,0,3,-14,2.4f,2,Bronze);g.Limb(0,2,0,-14,2.4f,2,Bronze);
        g.Orb(0,-17,14,8,Bronze);g.Box(-15,-24,31,5,"2a1c26");g.Box(-14,-23,29,2,"ffe3a6");g.Box(-6,-23,21,2,"d8a063");
        g.Oval(0,-24,11,3,"3a2028");for(int i=-2;i<=2;i++)g.Orb(i*4,-24,3,2,"24141f 4b2c2c 6d4430 8c5936 bd8450");
    }
}
