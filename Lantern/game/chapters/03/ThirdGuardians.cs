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

    /// <summary>The crescent axe of the court. It hangs over the shoulder until a blow comes.</summary>
    internal static void Executioner(ThirdForm g,bool hurt,bool strike)
    {
        string metal=Or(hurt,Gold),cloth=Or(hurt,Rust);
        void Axe(int a,int b,int u,int v){
            g.Limb(a,b,u,v,2.4f,2.4f,"24141f 5b3528 8c5936 bd8450 e9bd80");
            for(int j=-19;j<=19;j++)for(int i=-12;i<=19;i++){
                double edge=Math.Sqrt(i*i+j*j),inner=Math.Sqrt((i+13)*(i+13)+j*j*1.1);
                if(edge>19 || inner<13.5)continue;
                g.Box(u+i,v+j,1,1,edge>18 || inner<14.5?"3a2030":edge>15.5?"fffbe0":edge>12?"ecb95a":j<0?"c08138":"7a4426");
            }
            g.Limb(u,v,u-9,v-2,4,1.5f,metal);
        }
        Knight(g,metal,cloth,metal);
        if(strike){
            g.Limb(16,-48,24,-63,5,4.5f,metal);
            Axe(16,-46,29,-83);
            g.Orb(24,-65,5,5,metal);g.Limb(-16,-48,-21,-32,5,4,metal);g.Orb(-21,-29,5,5,metal);
        }else{
            Axe(26,-8,24,-66);
            g.Limb(17,-48,25,-35,5.5f,4.5f,metal);g.Orb(26,-32,5,5,metal);
            g.Limb(-16,-48,-21,-32,5.5f,4.5f,metal);g.Orb(-21,-29,5,5,metal);
        }
        Shoulders(g,metal,cloth);
        g.Orb(0,-61,10,11,"1a1020 33203a 523250 7a4c68 a8748a");
        for(int i=-2;i<=2;i++)g.Box(i*5-1,-72+Math.Abs(i)*2,3,24-Math.Abs(i)*3,i%2==0?metal.Split(' ')[3]:metal.Split(' ')[2]);
        g.Box(-9,-64,19,3,metal.Split(' ')[3]);g.Box(-9,-64,19,1,metal.Split(' ')[4]);
        g.Box(-7,-60,15,4,"140d1c");g.Box(-6,-59,4,2,"ffb35c");g.Box(3,-59,4,2,"ffb35c");
        g.Orb(0,-74,4,4,metal);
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

    internal static void Eirik(ThirdForm g,bool hurt,bool parry)
    {
        string metal=Or(hurt,Steel),cloth=Or(hurt,"20162f 4a2847 7d3a55 a8566a dc93a0"),gold=Or(hurt,Gold);
        void Sword(int a,int b,int u,int v){
            g.Limb(a,b,u,v,4.2f,2.2f,"1f3150 7ba6bf b9dce6 e6f8fb ffffff");
            g.Line(a,b,u,v,1,"7ba6bf");
            double turn=Math.Atan2(v-b,u-a)+Math.PI/2;
            int x=(int)(10*Math.Cos(turn)),y=(int)(10*Math.Sin(turn));
            g.Limb(a-x,b-y,a+x,b+y,2.4f,2.4f,gold);
        }
        Knight(g,metal,cloth,gold);
        for(int i=-13;i<=13;i++)g.Orb(i,-54+Math.Abs(i)/4,4,4,"33405c 8397ae c4d5dc ecf6f6 ffffff");
        if(!parry){
            Sword(27,-37,38,-88);
            g.Limb(17,-48,26,-32,5.5f,4.5f,metal);g.Orb(26,-30,5,5,metal);
        }
        Shoulders(g,metal,gold);Helm(g,metal,gold,"a9f2ff");
        foreach(int s in new[]{1,-1})for(int j=3;j>=0;j--)
            g.Limb(s*9,-65+j*3,s*(25-j*3),-85+j*6,2.8f,1.2f,Or(hurt,"3a4866 91a9bd cfe2e8 f4fdff ffffff"));
        g.Limb(-16,-48,-20,-34,5.5f,4.5f,metal);
        g.Orb(-17,-29,17,19,metal);g.Orb(-18,-30,14,16,Or(hurt,Lapis));
        g.Line(-18,-44,-18,-16,3,gold.Split(' ')[2]);g.Line(-30,-30,-6,-30,3,gold.Split(' ')[2]);g.Orb(-18,-30,5,5,gold);
        if(parry){
            // The blade lies across the shield and dares the traveller to strike.
            Sword(20,-26,-34,-56);
            g.Limb(17,-48,24,-30,5.5f,4.5f,metal);g.Orb(22,-27,5,5,metal);
        }
    }

    internal static void Trident(ThirdForm g,int x)
    {
        g.Limb(x,0,x,-66,2.3f,2.3f,"27182a 5f3c34 936d43 c79a5c f3d28c");
        g.Limb(x-10,-60,x+10,-60,2.6f,2.6f,Gold);
        for(int j=-1;j<=1;j++)g.Limb(x+j*10,-60,x+j*10,-80+Math.Abs(j)*5,2.6f,1f,Gold);
        g.Orb(x,-60,4,4,"17495a 26808b 48b3a8 9fe6c9 ffffff");
    }
    /// <summary>A deep sea fish in a drowned knight's mail.</summary>
    internal static void Lancer(ThirdForm g,bool hurt,bool armed)
    {
        string fish=Or(hurt,Tide),brass=Or(hurt,Bronze);
        g.Limb(6,-18,30,-9,7,2,fish);
        for(int j=-1;j<=1;j++)g.Limb(30,-9,40,-12+j*7,2.5f,1,fish);
        g.Limb(9,-24,11,-7,7,6,fish);g.Limb(-8,-24,-10,-6,7.5f,6.5f,fish);
        g.Orb(13,-4,9,5,brass);g.Orb(-12,-3,10,5,brass);
        g.Orb(0,-32,18,17,brass);
        for(int row=0;row<4;row++)for(int i=-2;i<=2;i++)g.Orb(i*6+row%2*3-1,-38+row*6,3,3,brass);
        g.Robe(0,-23,-11,14,17,Or(hurt,Rust),0,4);g.Plate(-15,-26,31,5,Or(hurt,Gold));
        g.Limb(18,-38,26,-25,6,5,fish);g.Orb(27,-22,6,5,fish);
        for(int s=1;s>=-1;s-=2)for(int j=0;j<4;j++)g.Limb(s*18,-55+j*4,s*(34-j*2),-67+j*9,2.6f,1,fish);
        for(int j=-3;j<=3;j++)g.Limb(j*3,-67,j*5,-82+Math.Abs(j)*3,2.4f,1,fish);
        g.Orb(0,-55,24,18,fish);
        // The jaw is wider than the helm that once covered it.
        g.Orb(0,-46,21,10,fish);g.Oval(0,-49,18,6,"160f22");
        for(int i=-4;i<=4;i++){
            int h=6-Math.Abs(i)%2*2;
            for(int k=0;k<h;k++){int w=(h-k)/3;g.Box(i*4-w,-54+k,2*w+1,1,"f4f7dc");g.Box(i*4+2-w,-43-k,2*w+1,1,"c9d8b8");}
        }
        for(int s=-1;s<=1;s+=2){
            g.Orb(s*13,-62,7,7,"0d2433 8a6a34 e8c85c ffef96 fffbe0");
            g.Box(s*13-1,-66,3,9,"201426");g.Box(s*13-3,-65,2,2,"ffffff");
        }
        g.Orb(-18,-37,9,7,brass);g.Orb(19,-38,8,7,brass);
        g.Line(0,-72,5,-88,2,"48b3a8");g.Line(5,-88,18,-85,2,"48b3a8");
        g.Orb(20,-82,6,6,"9a7a34 e8c85c f7f6aa fffbd8 ffffff");
        if(armed)Trident(g,-29);
        g.Limb(-19,-37,-28,-28,6,5,fish);g.Orb(-29,-27,6,5,fish);
    }

    internal static void Pharaoh(ThirdForm g,string gold,string cloth,bool cracked,bool living=false)
    {
        string[] shine=gold.Split(' '),blue=cloth.Split(' ');
        g.Robe(3,-54,0,17,31,cloth,3,5);
        for(int y=-9;y<-3;y++)for(int i=-26;i<28;i++)if(Math.Abs(i)<25+y/4)g.Box(i+3,y,1,1,shine[y==-9?4:y>-5?1:i<-8?3:2]);
        g.Robe(0,-50,-4,13,19,Linen,0,4);
        g.Plate(-6,-37,13,34,gold);
        for(int j=0;j<6;j++){g.Box(-4,-34+j*5,9,2,j%2==0?blue[2]:"a2434a");g.Box(-4,-34+j*5,4,1,j%2==0?blue[4]:"e07a62");}
        g.Orb(0,-46,17,12,Linen);
        // Headcloth first, so the collar and mask rest over it.
        for(int j=0;j<43;j++){
            int w=j<9?7+j:Math.Min(23,15+(j-9)/3);
            for(int i=-w;i<=w;i++){
                bool band=(j+Math.Abs(i)/4)%6<3;
                int tone=i<-w/2?4:i<0?3:i<w/2?2:1;
                g.Box(i,-91+j,1,1,Math.Abs(i)==w || j==0 || j==42?shine[0]:band?shine[tone]:blue[Math.Max(1,tone-1)]);
            }
        }
        for(int r=5;r>=0;r--){
            g.Oval(0,-49,13+r*2,5+r*2,r==5?shine[0]:r%2==0?shine[3]:r==3?blue[2]:"a2434a");
            if(r%2==0)g.Line(-10-r*2,-47,-4,-42+r*2,1,shine[4]);
        }
        g.Orb(0,-70,11,14,living?Skin:gold);
        g.Box(-11,-84,23,5,shine[1]);g.Box(-11,-84,23,3,shine[3]);g.Box(-11,-84,13,1,shine[4]);
        g.Limb(0,-84,0,-94,2.5f,2,gold);g.Orb(0,-95,3,3,gold);
        g.Box(-1,-96,1,1,"e0484a");g.Box(1,-96,1,1,"e0484a");
        for(int s=-1;s<=1;s+=2){
            g.Box(s*5-3,-75,7,1,"23182c");g.Box(s*5-3,-73,7,3,"23182c");g.Box(s*5+(s<0?-4:3),-72,2,1,"23182c");
            g.Box(s*5-1,-72,3,1,living?"c9fff0":"fb97a3");
        }
        g.Box(0,-72,2,6,shine[living?1:2]);g.Box(-1,-72,1,5,living?"e9bd80":shine[4]);
        g.Box(-3,-63,7,1,"5a2f35");g.Box(-2,-61,5,1,living?"6b4237":shine[1]);
        g.Limb(0,-57,0,-48,2.5f,3.2f,cloth);
        for(int j=0;j<3;j++)g.Box(-2,-56+j*3,5,1,shine[3]);
        if(cracked){
            g.Line(3,-84,-1,-77,2,"23182c");g.Line(-1,-77,7,-70,2,"23182c");g.Line(7,-70,3,-60,2,"23182c");
            g.Box(6,-74,4,5,"23182c");g.Box(7,-72,2,2,"ff5f7c");
        }
        // Crook and flail cross the breast.
        const string rod="1c1a34 2c5c78 e0ad50 f6d684 fff5c8";
        g.Limb(-17,-12,20,-62,1.8f,1.8f,rod);g.Limb(20,-62,27,-66,1.8f,1.8f,rod);g.Limb(27,-66,30,-59,1.8f,1.6f,rod);
        g.Limb(17,-12,-21,-62,1.8f,1.8f,rod);
        for(int j=0;j<3;j++)g.Limb(-21,-62,-32+j*4,-47+j,1.6f,1.8f,j==1?cloth:gold);
        foreach(int s in new[]{1,-1}){
            g.Limb(s*19,-46,s*20,-32,6,5,cloth);g.Limb(s*20,-32,s*7,-27,5,4,living?Skin:Linen);
            g.Limb(s*14,-29,s*10,-28,5,4.6f,gold);g.Orb(s*5,-27,4,4,living?Skin:gold);
        }
        g.Gem(0,-39,"7de1c0");
    }

    internal static void Mummy(ThirdForm g,string wrap,int role,int step)
    {
        // role 0 servant, 1 soldier, 2 priest
        string dark=wrap.Split(' ')[1];
        int lean=step==0?-1:1;
        g.Limb(5,-15,6+lean,-4,4,3.6f,wrap);g.Limb(-4,-15,-5+lean,-3,4.4f,4,wrap);
        g.Orb(7+lean,-2,5,3,wrap);g.Orb(-6+lean,-1,5,3,wrap);
        if(role==2)g.Robe(0,-26,-4,8,12,Dusk,2,3);
        g.Orb(0,-22,9,10,wrap);
        for(int j=0;j<4;j++)g.Line(-7,-26+j*4,7,-29+j*5,1,dark);
        g.Limb(8,-27,14,-20+lean,3.6f,3,wrap);g.Orb(16,-19+lean,3,3,wrap);
        g.Orb(0,-37,8,9,wrap);
        g.Line(-6,-44,6,-40,1,dark);g.Line(-7,-32,6,-35,1,dark);g.Line(-5,-30,5,-30,1,dark);
        g.Box(-7,-40,14,4,"1d1626");g.Box(-5,-39,3,2,"ffc468");g.Box(2,-39,3,2,"ffc468");
        g.Limb(-6,-30,-13,-24,1.4f,1,wrap,false);g.Line(9,-14,13,-7-lean,2,wrap.Split(' ')[3]);
        if(role==1){
            for(int j=0;j<3;j++)g.Box(-8+j,-46+j,16-j*2,1,"c08138");
            g.Limb(17,-6,17,-41,1.6f,1.4f,Skin);g.Limb(17,-41,17,-50,3,.8f,Bronze);
            g.Limb(-8,-27,-13,-19,3.6f,3,wrap);
            g.Orb(-11,-17,10,12,Gold);g.Orb(-11,-17,6,8,Lapis);g.Orb(-11,-17,3,3,Gold);
        }else if(role==2){
            g.Robe(0,-55,-42,3,10,Dusk,0,3);g.Box(-8,-44,17,2,"ecb95a");
            g.Limb(18,0,18,-44,1.6f,1.6f,Skin);g.Orb(18,-48,5,5,Dusk);g.Box(16,-50,2,2,"ffffff");
            g.Limb(-8,-27,-14,-21,3.6f,3,wrap);
        }else{g.Limb(-8,-27,-17,-22+lean,3.8f,3.2f,wrap);g.Orb(-19,-22+lean,3,3,wrap);}
    }
    internal static void Coffin(ThirdForm g,string glow)
    {
        for(int j=0;j<38;j++){
            int w=j<8?6+j:j<13?14:14-(j-13)/5;
            for(int i=-w-2;i<=w+4;i++)g.Box(i,-39+j,1,1,i>w?"4b2c2c":Math.Abs(i)>w-1 || j==0?"2f1a2a":i<-w+4?"fff2b4":i>w-4?"7a4426":"c08138");
            int inner=w-4;
            if(j>3 && j<35)for(int i=-inner;i<=inner;i++)g.Box(i,-39+j,1,1,i<-inner+2?"150f1e":j%11<2?"2b2038":"21182d");
        }
        g.Box(-14,-3,31,4,"2f1a2a");g.Box(-13,-3,27,2,"c08138");g.Box(-13,-3,14,1,"fff2b4");
        for(int j=0;j<4;j++){g.Box(-13+j/2,-26+j*5,3,3,"2f958f");g.Box(11-j/2,-26+j*5,3,3,"24505f");}
        g.Orb(0,-36,4,3,Gold);
        if(glow!="")for(int j=0;j<3;j++){g.Box(-7+j,-24+j*7,15-j*2,2,glow);g.Box(-4+j,-25+j*7,9-j*2,1,"ffffff");}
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

    internal static void Kraken(ThirdForm g,bool hurt,int thorns,bool calm)
    {
        string skin=calm?"145060 21918e 3fc3b4 8cf0cf e6fff0":Or(hurt,Tide),pale=calm?"21918e 45d8bf 84efd1 c8ffe4 ffffff":Or(hurt,"113544 26808b 3fa79f 73d0b4 c9f5d8");
        string brow=calm?"8a6a34 e0b04c ffe378 fff3b0 ffffff":Bronze;
        foreach(int s in new[]{1,-1})for(int i=0;i<4;i++){
            g.Limb(s*36,-28-i*9,s*(66-i*4),-40-i*12,4,1,skin);
            if(i<3)g.Sail(s*32,-24-i*9,s*(64-i*4),-39-i*12,s*(61-i*4),-51-i*12,skin);
        }
        g.Orb(0,-52,40,34,skin);
        for(int j=0;j<4;j++)foreach(int s in new[]{1,-1})g.Limb(0,-78+j*9,s*(26+j*3),-72+j*10,2.6f,1.2f,pale);
        g.Limb(0,-86,0,-54,4,3,pale);
        for(int j=0;j<9;j++)g.Orb(-27+j*37%55,-70+j*13%24,2,2,pale);
        g.Orb(0,-24,46,22,skin);
        foreach(int s in new[]{1,-1})for(int i=0;i<3;i++)g.Limb(s*(30+i*4),-16+i*4,s*(38+i*3),-23+i*4,1.8f,1,pale);
        g.Oval(0,-11,17,9,"0a1626");g.Oval(0,-9,12,5,calm?"21918e":"5e2347");
        if(!calm)for(int i=-3;i<=3;i++){
            int h=8-Math.Abs(i);
            for(int k=0;k<h;k++){int w=(h-k)/3;g.Box(i*5-w,-19+k,2*w+1,1,k<2?"a9cbb0":"eefbe0");}
        }
        foreach(int s in new[]{1,-1}){
            g.Oval(s*21,-30,14,11,"0a1b2a");
            g.Orb(s*21,-30,11,8,calm?"21918e ffcf70 ffeda5 fff8d0 ffffff":"5e3a2c d79a3c fbd96a fff3a4 ffffff");
            g.Box(s*21-1,-36,3,13,"1a1428");g.Box(s*21-5,-35,3,3,"ffffff");
            g.Limb(s*7,calm?-40:-35,s*34,calm?-41:-46,3.6f,2,brow);
            for(int i=0;i<thorns;i++)g.Limb(s*(9+i*10),-60+i*3,s*(15+i*13),-88+i*9,4,1,"241033 5a2459 8a3c7c bd6aa4 f0b0d4");
        }
        g.Gem(0,-50,calm?"ffe378":"bd7ed8");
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
