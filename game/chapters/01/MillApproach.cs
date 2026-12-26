using Godot;
using System;

// The mill seen from the road: dry banks, the river, and a wheel that Aldren's magic holds still.
partial class Mill
{
    static readonly Early<bool,Canvas> approach=new(Approach);
    static readonly string[] dry={"59582f","66643a","757040","857d44","9a8f4e","b1a35c"},
        fresh={"4b6533","5a7439","698440","7f9548","9aa754","b9bb64"};
    static readonly string[] rapids={"28546a","2d5c70","336779","3b7480"};

    // The lawn takes the colours of the riverside road that leads here.
    static Color Ground(Color c,int x,int y,bool free)
    {
        if(c.G<c.R*1.07f || c.G<c.B*1.45f)return c;
        if(c.G<.3f)return y>150 && x is >164 and <440?Canvas.Ink(free?"40582f":"4e4c2e"):c;
        float light=c.R*.3f+c.G*.59f+c.B*.11f;
        int tone=Math.Clamp((int)((light-.27f)*13+Room.Noise(x,y,23)*1.6f-.6f),0,5);
        return Canvas.Ink((free && Room.Noise(x+90,y,37)>.38f?fresh:dry)[tone]);
    }
    static int Bank(int y)=>418+(int)((315-y)*.86f+Room.Noise(4,y,29)*20+Room.Noise(9,y,7)*5);

    static Canvas Approach(bool free)
    {
        // The wheel is a very large picture, so another core unpacks it while this one paints.
        var wheel=System.Threading.Tasks.Task.Run(()=>Canvas.Read(Art("mill/wheel")));
        var plate=Art("mill/approach");
        var g=new Canvas(plate.GetWidth(),plate.GetHeight(),-View.Left,-View.Top);
        g.BlitRect(plate,new(Vector2I.Zero,plate.GetSize()),Canvas.Window.Position);
        System.Threading.Tasks.Parallel.For(View.Top,View.Bottom,[System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)] (y)=>{int bank=Bank(y);for(int x=View.Left;x<View.Right;x++){
            int out_=x-bank;
            if(out_<-74 || y<138){g.SetPixel(x,y,Ground(g.GetPixel(x,y),x,y,free));continue;}
            if(out_<-10){
                // Open bank between the clearing and the water.
                if(y<198-out_/3 && out_<-40){g.SetPixel(x,y,Ground(g.GetPixel(x,y),x,y,free));continue;}
                int tone=Math.Clamp((int)(Room.Noise(x+(y>>1),y*3/2,31)*4+(Room.Hash(x>>2,y>>1)&7)*.13f),0,4);
                g.FillRect(x,y,1,1,Canvas.Bits((free && Room.Noise(x+90,y,37)>.38f?fresh:dry)[tone]));
            }else if(out_<0)g.FillRect(x,y,1,1,Canvas.Bits(out_<-6?"6e5a3a":out_<-3?"54452f":"33383c"));
            else{
                bool foam=out_<3 && Room.Noise(x,y,6)>.36f;
                int tone=Math.Clamp((int)(Room.Noise(x,y*2,34)*3.4f),0,3);
                g.FillRect(x,y,1,1,Canvas.Bits(foam?"7fb0ac":out_<8?"234a5a":rapids[tone]));
            }
        }});
        for(int i=0;i<90;i++){
            int y=140+Room.Hash(i,21)%172,x=Bank(y)+12+Room.Hash(i,22)%150;
            if(x<View.Right-14)Room.Dab(g,x,y,5+i%9,1,i%4==0?"7fb0ac":"437a8a");
        }
        for(int y=150;y<314;y+=9){
            int x=Bank(y)-3+Room.Hash(y,5)%5;
            if(y%4==0)Room.Reeds(g,x-7,y+2,Room.Hash(y,2));
            Room.Rock(g,x,y,3+Room.Hash(y,3)%4,3);
        }
        for(int i=0;i<120;i++){
            int x=175+Room.Hash(i,31)%270,y=184+Room.Hash(i,32)%128;
            var c=g.GetPixel(x,y);
            if(x>Bank(y)-14 || c.R>c.G*1.12f)continue;
            Room.Tuft(g,x,y,Room.Hash(i,33),free?"c3c069":"b7a75e",free?"8a9c4a":"8f854a",free?"4b6533":"59582f");
        }
        // The race below the wheel takes the light of the moving water above it.
        var spin=wheel.Result;
        for(int x=70;x<166;x++){
            Color above=default,below=default;
            for(int k=-5;k<=5;k++)for(int j=0;j<4;j++){
                int a=Math.Clamp(x+k,72,163);
                above+=Canvas.Unpack(spin.Pixels[(146+j)*spin.Width+a-52])/44f;below+=g.GetPixel(a,190+j)/44f;
            }
            for(int y=190;y<222;y++){
                var c=g.GetPixel(x,y);
                float t=1-(y-190)/32f;
                if(c.B>c.R*1.2f)g.SetPixel(x,y,new(c.R+(above.R-below.R)*t,c.G+(above.G-below.G)*t,c.B+(above.B-below.B)*t));
            }
        }
        Building(g,free);
        // Single crowns replace the flat edge of the wood.
        foreach(var (x,y) in new[]{(476,64),(530,92),(428,96),(-40,60),(8,34),(498,132),(446,142),(546,150),(-62,122),(24,96),(-22,150),(16,206),(-54,214),(36,268),(-14,276),(-66,300),(20,318)}){
            var tree=Art((x&3)==1?"town/elm":"town/tree");
            g.Cast(tree,new(0,0,64,63),new(x-32,y-63),63,.38f,.5f);
            g.BlendRect(tree,new(0,0,64,80),new(x-32,y-75));
        }
        return g;
    }

    static void Building(Canvas g,bool free)
    {
        void Box(int x,int y,int w,int h,string hex)=>Room.Dab(g,x,y,w,h,hex);
        // Stone chimney with a lit left side.
        for(int y=-20;y<28;y++)for(int x=366;x<388;x++){
            int row=(y+40)/6,block=(x+row%2*5)/10;
            bool joint=(y+40)%6==5 || (x+row%2*5)%10==0;
            Box(x,y,1,1,x is 366 or 387?"231d28":joint?"413d48":x<373?"a39a90":block%2==0?"7f7a7c":"6b666d");
        }
        Box(362,-25,30,6,"231d28");Box(363,-24,28,4,"8d8788");Box(363,-24,28,1,"c5bcae");
        for(int i=0;i<14;i++)for(int j=0;j<20-i;j++)g.Tint(388+i,6+i/2+j,Canvas.Bits("15121f"),Canvas.Weight(.4f));
        // A gap in the roof shows rafters until the mill runs again.
        for(int j=0;j<23;j++){
            int l=212+Room.Hash(j/3,4)%6,r=243-Room.Hash(j/3,6)%7;
            for(int x=l;x<r;x++){
                int y=30+j;
                string ink=free?(j%6==0?"5a3a2c":x%11==0?"7a5238":"b78350"):(x-212)%10<3?"6b4630":j%8==0?"4a3028":"17121d";
                Box(x,y,1,1,ink);
            }
            if(j%6==5){Box(l-2,30+j,3,2,"8f4b48");Box(r-1,28+j,3,2,"5f2d33");}
        }
        // Braces under the eave.
        foreach(var (x,side) in new[]{(188,1),(241,-1),(251,1),(323,-1),(334,1),(378,-1)})
            for(int i=0;i<11;i++){Box(x+i*side-1,118-i,4,3,"2b1b20");Box(x+i*side,118-i,2,2,"96643f");}
        // Hoist beam, rope and one last sack below the loft.
        Box(283,56,8,8,"2b1b20");Box(284,57,6,6,"96643f");Box(284,57,6,1,"d0a070");
        Box(287,64,1,27,"c9ac78");
        Box(281,90,13,13,"2b1b20");Box(282,91,11,11,"b99a68");Box(282,91,4,11,"dcc391");Box(285,89,5,3,"8f7348");Box(286,95,4,4,"7a5a34");
        // Lanterns beside the arch and the loft window.
        foreach(int x in new[]{259,314}){
            Box(x-1,117,3,4,"2b1b20");Box(x-3,121,7,10,"2b1b20");Box(x-2,122,5,8,free?"ffc25e":"4d4a50");
            if(free)Box(x-1,123,3,5,"fff3b8");
        }
        if(free){
            foreach(int x in new[]{200,341}){
                Box(x,112,28,26,"2b1b20");Box(x+2,114,24,22,"e39a45");Box(x+2,114,24,9,"ffc668");
                Box(x+13,114,2,22,"5a3a2c");Box(x+2,124,24,2,"5a3a2c");Box(x-1,137,30,4,"96643f");Box(x-1,137,30,1,"d0a070");
                Box(x+1,133,26,4,"5f8a3e");for(int k=0;k<5;k++)Box(x+3+k*5,131,2,2,k%2==0?"d8604a":"f0dc9a");
                g.Glow(x+14,148,34,20,new("ffb45a"),.5f);
            }
            Box(277,66,20,26,"2b1b20");Box(279,68,16,22,"ffc668");Box(286,68,2,22,"5a3a2c");Box(287,64,1,27,"c9ac78");
            g.Glow(287,150,44,24,new("ffb45a"),.55f);
        }
        // Worn flagstones join the steps to the road.
        for(int i=0;i<15;i++){
            int y=181+i*5,x=286+(y-178)*20/82+(i%3-1)*15+Room.Hash(i,7)%5;
            Room.Disc(g,x+1,y+1,8,3,"6a5642");Room.Disc(g,x,y,8,3,i%2==0?"958c80":"a49a8b");Room.Dab(g,x-5,y-2,8,1,"c9bda8");
        }
        // Barrel, flour sacks and two spent millstones.
        void Barrel(int x,int y){
            g.Contact(x+3,y,11,3,.5f);Box(x-8,y-19,16,20,"2b1b20");
            for(int i=0;i<7;i++)Box(x-7+i*2,y-18,2,18,i<2?"b07a4a":i<4?"8f5d39":"65412f");
            foreach(int h in new[]{15,5}){Box(x-8,y-h,16,2,"7d7a7c");Box(x-7,y-h,5,1,"c5bcae");}
            Box(x-6,y-19,12,2,"4a2f2b");
        }
        void Sack(int x,int y,int tone){
            g.Contact(x+2,y,9,3,.45f);Room.Disc(g,x,y-6,8,7,"2b1b20");Room.Disc(g,x,y-6,7,6,tone==0?"a88c60":"96794f");Room.Disc(g,x-2,y-8,4,4,"cdb283");
            Box(x-2,y-15,5,4,"2b1b20");Box(x-1,y-15,3,3,"b99a68");
        }
        void Stone(int x,int y,int r){
            g.Contact(x+5,y,r+3,4,.5f);Room.Disc(g,x+2,y-r,r,r,"35323b");Room.Disc(g,x,y-r,r,r,"6d6a70");Room.Disc(g,x-1,y-r-1,r-2,r-2,"99938f");
            for(int k=0;k<8;k++)for(int d=5;d<r-2;d++)Box(x-1+(int)(d*Math.Cos(k*.785+.2)),y-r-1+(int)(d*Math.Sin(k*.785+.2)),1,1,"6d6a70");
            Room.Disc(g,x-1,y-r-1,3,3,"231d28");
        }
        Stone(402,184,15);Stone(420,190,12);Barrel(384,172);
        Sack(352,172,1);Sack(366,174,0);if(free){Sack(359,167,0);Sack(230,172,0);Sack(243,173,1);}
        Barrel(196,174);
        // Wheat has grown up the steps and presses on the door.
        if(!free)for(int y=170;y<=188;y+=4)for(int x=252+Room.Hash(y,6)%4;x<326;x+=4){
            int s=Room.Hash(x,y),off=287-x;
            if(Math.Abs(off)<9)continue;
            Room.Stalk(g,x,y,34+s%9,Math.Clamp(off*.7f,-20,20),s,.12f);
        }
    }

    // Thorned roots pin the wheel. Each one is a path from a bank across the rim.
    static readonly (int X,int Y,int U,int V,int Bend)[] roots={
        (58,186,104,52,-22),(182,184,132,58,24),(62,70,168,146,18),(92,192,96,104,-14),(166,44,92,156,-20),(186,112,112,122,10),(70,150,150,60,16)};
    static Vector2I Along((int X,int Y,int U,int V,int Bend) r,float t)=>
        new((int)(r.X+(r.U-r.X)*t+4*r.Bend*t*(1-t)),(int)(r.Y+(r.V-r.Y)*t+5*MathF.Sin(t*9+r.X)));
    Canvas grip;
    void Bound(Canvas img,int f)
    {
        float breath=.5f+.5f*MathF.Sin(f*.07f);
        img.Glow(120,116,88,86,new("8a4fd0"),.42f+.2f*breath);
        if(grip==null){
            grip=new Canvas(160,190);
            for(int layer=0;layer<3;layer++)foreach(var r in roots)for(int i=0;i<=150;i++){
                float t=i/150f;
                var p=Along(r,t)-new Vector2I(44,20);
                int w=1+(int)(6*(1-t)*Math.Min(1,t*9));
                if(layer==0)Room.Dab(grip,p.X-w/2-1,p.Y-w/2-1,w+2,w+2,"150e1c");
                if(layer==1){
                    Room.Dab(grip,p.X-w/2,p.Y-w/2,w,w,"4b2937");
                    if(i%14==5){
                        int d=i%28<14?-1:1;
                        for(int k=0;k<5;k++)Room.Dab(grip,p.X+d*(w/2+k),p.Y-k,2,1,k>3?"e2a45e":"7a4040");
                    }
                }
                if(layer==2 && i%5<3)Room.Dab(grip,p.X-w/2,p.Y-w/2,1,1,"9c5a48");
            }
        }
        img.BlendRect(grip,new(0,0,160,190),new(44,20));
        // Light crawls up every root and gathers at its tip.
        for(int k=0;k<roots.Length;k++){
            for(int j=0;j<3;j++){
                var p=Along(roots[k],(f*.006f+k*.17f+j*.33f)%1);
                Room.Dab(img,p.X-1,p.Y-1,3,3,"8a4fd0");Room.Dab(img,p.X,p.Y,1,1,"f2dcff");
            }
            var tip=Along(roots[k],1);
            Room.Disc(img,tip.X,tip.Y,3,3,"5a2f86");Room.Disc(img,tip.X,tip.Y,2,2,breath>.5f?"d6a4ff":"a86fe8");Room.Dab(img,tip.X-1,tip.Y-1,1,1,"ffffff");
        }
        for(int i=0;i<26;i++){
            int rise=(f+i*23)%120;
            int x=72+i*37%100+(int)(5*Math.Sin(i+f*.05)),y=190-rise;
            img.Tint(x,y,Canvas.Bits("c79bff"),Canvas.Weight(.8f*(1-rise/120f)));img.Tint(x,y+1,Canvas.Bits("8a4fd0"),Canvas.Weight(.5f*(1-rise/120f)));
        }
    }

    // The race lies flat and scummed while the wheel is held.
    static void StillRace(Canvas img,int f)
    {
        for(int i=0;i<34;i++){
            int x=74+i*37%88,y=192+i*53%118;
            for(int k=0;k<5+i%6;k++)img.Tint(x+k+(int)(2*Math.Sin(f*.02+i)),y,Canvas.Bits("7f8f4e"),Canvas.Weight(.5f));
        }
    }
    void Freed(Canvas img,int f)
    {
        for(int i=0;i<8;i++){
            float t=(f*.004f+i/8f)%1;
            int r=2+(int)(t*7);
            int a=377+(int)(t*30+Math.Sin(f*.03+i*2)*3*t),b=-26-(int)(t*30);
            for(int y=-r;y<=r;y++)for(int x=-r;x<=r;x++)
                if(x*x+y*y*2<=r*r)img.Tint(a+x,b+y,Canvas.Bits(y<0?"d2ced2":"8d8a9a"),Canvas.Weight(.3f*(1-t)));
        }
    }
}
