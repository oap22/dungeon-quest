using Godot;
using System;

// Sky colour for a whole scene. Multiplying keeps the contrast that a flat wash removes.
public sealed partial class Canvas
{
    public void Grade(float red,float green,float blue)
    {
        uint r=(uint)(red*256),g=(uint)(green*256),b=(uint)(blue*256);
        for(int i=0;i<pixels.Length;i++){
            uint p=pixels[i];
            uint R=Math.Min(255,(p&255)*r>>8),G=Math.Min(255,(p>>8&255)*g>>8),B=Math.Min(255,(p>>16&255)*b>>8);
            pixels[i]=R|G<<8|B<<16|p&0xff000000;
        }
    }
}

public partial class Room
{
    static int Hash(int x,int y)
    {
        uint h=(uint)(x*374761393+y*668265263);
        h=(h^h>>13)*1274126177;
        return (int)((h^h>>16)&0x7fffffff);
    }
    /// <summary>Slow patches from 0 to 1.</summary>
    static float Noise(int x,int y,int cell)
    {
        int a=(int)MathF.Floor(x/(float)cell),b=(int)MathF.Floor(y/(float)cell);
        float u=x/(float)cell-a,v=y/(float)cell-b;
        u=u*u*(3-2*u);v=v*v*(3-2*v);
        float N(int i,int j)=>(Hash(a+i,b+j)&1023)/1023f;
        return (N(0,0)*(1-u)+N(1,0)*u)*(1-v)+(N(0,1)*(1-u)+N(1,1)*u)*v;
    }
    static void Dab(Canvas g,int x,int y,int w,int h,string hex)=>g.FillRect(new(x,y,w,h),Canvas.Ink(hex));
    static void Disc(Canvas g,int x,int y,int rx,int ry,string hex)
    {
        for(int j=-ry;j<=ry;j++){
            int r=(int)(rx*MathF.Sqrt(1-j*j/(ry*ry+.7f)));
            Dab(g,x-r,y+j,r*2+1,1,hex);
        }
    }
    // A clump of grass in the same strokes as the painted meadow.
    static void Tuft(Canvas g,int x,int y,int seed,string light="bcc552",string mid="86a640",string dark="355a3a")
    {
        int w=4+seed%4;
        Dab(g,x-1,y,w+2,1,dark);
        Dab(g,x,y-1,w,1,mid);
        for(int i=0;i<w;i+=2){
            int tall=1+(seed>>i&1)+(i>0 && i<w-1?1:0);
            Dab(g,x+i,y-1-tall,1,tall,i%4==0?light:mid);
        }
    }
    static void Rock(Canvas g,int x,int y,int rx,int ry)
    {
        g.Contact(x+1,y+ry/2+1,rx+1,Math.Max(1,ry/2+1),.4f);
        Disc(g,x,y,rx,ry,"33414b");
        Disc(g,x,y-1,rx-1,Math.Max(1,ry-1),"5b6970");
        if(rx<3)return;
        Disc(g,x-1,y-ry/2-1,Math.Max(1,rx-2),Math.Max(1,ry/2),"87958f");
        Dab(g,x-rx/2,y-ry,Math.Max(2,rx/2),1,"b3bca6");
    }
    static void Reeds(Canvas g,int x,int y,int seed)
    {
        for(int i=0;i<4+seed%3;i++){
            int a=x+i*2-4,h=7+(seed>>i)%7;
            Dab(g,a,y-h,1,h,i%2==0?"6f9040":"486c3c");
            if((seed>>i&1)==0)Dab(g,a,y-h-1,1,4,"8a5a34");
            else Dab(g,a+1,y-h+2,1,2,"a9b957");
        }
        Dab(g,x-5,y,11,1,"2b4d45");
    }
    // Standing rain: a damp rim, the far bank mirrored on top and pale sky below.
    static void Puddle(Canvas g,int x,int y,int rx,int ry)
    {
        for(int j=-ry-2;j<=ry+2;j++)for(int i=-rx-4;i<=rx+4;i++){
            float d=MathF.Sqrt(i*i/(float)(rx*rx)+j*j/(float)(ry*ry))+(Noise(x+i,(y+j)*2,7)-.5f)*.34f;
            if(d>1.22f)continue;
            if(d>1){g.Tint(x+i,y+j,Canvas.Ink("4c3a35"),.42f);continue;}
            bool rim=d>.84f;
            string ink=rim?j<0?"3a4a52":"8fa9a2":j<-ry/3?"4e6b75":(i-j*3+Hash(j,x)%5)/9%3==0?"a3c0be":"7298a0";
            g.SetPixel(x+i,y+j,Canvas.Ink(ink));
        }
        Dab(g,x-rx/2,y-1,rx/2,1,"d3e3d2");
        Dab(g,x+rx/4,y+ry/2,rx/4,1,"b9d3cc");
    }
    // Shadow of a prop described by a few upright rectangles. Row 0 of the cell is its top.
    static void Shadow(Canvas g,int x,int y,int height,float amount,params Rect2I[] parts)
    {
        var shape=new Canvas(200,height);
        foreach(var part in parts)shape.FillRect(part,Colors.White);
        g.Cast(shape.Image,new(0,0,200,height),new(x,y-height),height,amount);
    }
    static bool Watery(Color c)=>c.B>c.R+.1f;

    Canvas village;
    // Depth, borders and planting for the painted town. Baked once over a copy of the plate.
    Canvas Village()
    {
        var g=new Canvas(art["meadow"]);
        Fields(g);
        // Eaves hang over the walls, so a house is no longer one flat rectangle.
        void House(int x,int top,int eave,int width,int foot,int reach,string sun="c08a72",string dim="94645c")
        {
            g.CastBlock(x,foot,width,58,reach,.4f);
            var plate=art["meadow"];
            for(int side=0;side<2;side++){
                int from=side==0?x:x+width-9;
                g.BlitRect(plate,new(from,top,9,eave-top),new(from+(side==0?-4:4),top));
            }
            for(int i=x-4;i<x+width+4;i++){
                // Ridge tiles catch the sky. The wall below the eave does not.
                Dab(g,i,top-2,1,1,"2a2438");
                Dab(g,i,top-1,1,2,(i-x)%7==0?"4a3548":i<x+width*2/3?sun:dim);
                if(i<x || i>=x+width)continue;
                for(int j=0;j<5;j++)g.Tint(i,eave+j,Canvas.Ink("14152c"),.5f-j*.09f);
            }
            for(int j=eave;j<foot;j++)for(int i=0;i<4;i++)g.Tint(x+width-1-i,j,Canvas.Ink("14152c"),.3f-i*.06f);
        }
        House(110,109,184,160,271,40);
        House(494,111,177,126,267,36,"8fb0a4","5f8580");
        House(131,343,421,158,506,42);
        foreach(var (x,foot,width,door) in new[]{(110,272,160,193),(494,268,126,588),(131,507,158,210)})
            Footing(g,x,foot,width,door);

        // Bread stand, market stalls and handcart.
        Shadow(g,113,298,22,.4f,new Rect2I(0,2,47,20));
        g.Contact(136,299,25,2,.4f);
        g.BlitRect(art["meadow"],new(113,275,46,22),new(113,275));
        foreach(var (x,y) in new[]{(499,437),(659,423)}){
            Shadow(g,x,y,66,.42f,new Rect2I(0,2,79,24),new Rect2I(5,26,5,40),new Rect2I(69,26,5,40),new Rect2I(2,46,74,20));
            // The awning keeps its own counter dry and dark.
            for(int j=y-40;j<y-20;j++)for(int i=x+2;i<x+76;i++){
                var c=g.GetPixel(i,j);
                if(c.G>c.R && c.G>c.B)g.Tint(i,j,Canvas.Ink("26263a"),.55f);
                else if(j<y-32)g.Tint(i,j,Canvas.Ink("26263a"),.3f);
            }
            for(int i=0;i<3;i++){
                Dab(g,x+31+i*13,y-25,11,5,"6d4129");Dab(g,x+31+i*13,y-25,11,1,"c08a50");
                for(int k=0;k<4;k++){
                    string fruit=i==0?"c9b14a":i==1?"7fa04a":"a8568a";
                    Dab(g,x+32+i*13+k*2+k/2,y-28,2,3,fruit);
                    Dab(g,x+32+i*13+k*2+k/2,y-28,1,1,"f0dc9a");
                }
            }
        }
        Shadow(g,670,514,30,.42f,new Rect2I(0,2,42,22),new Rect2I(2,18,8,12),new Rect2I(32,18,9,12));
        g.Contact(704,290,24,8,.42f);
        Shadow(g,682,290,42,.4f,new Rect2I(0,4,44,5),new Rect2I(2,4,5,38),new Rect2I(37,4,5,38),new Rect2I(0,26,44,16));

        Puddle(g,409,259,23,6);Puddle(g,575,346,23,6);Puddle(g,337,376,23,6);
        Puddle(g,100,523,22,6);
        Pond(g);
        // Loose stones and flowers follow the road edges, away from the lanes.
        for(int i=0;i<420;i++){
            int x=Hash(i,3)%800,y=172+Hash(i,5)%360;
            Color c=g.GetPixel(x,y),d=g.GetPixel(x,y+5);
            bool grass=c.G>c.R*1.08f && c.G>c.B*1.3f && c.G>.3f,road=d.R>d.G*1.12f && d.R>.55f;
            if(grass && road && i%3==0){Rock(g,x,y+2,2+i%2,2);Tuft(g,x+3,y+3,i);}
            else if(grass && i%5==0){
                string petal=i%4==0?"f0e6c4":i%4==1?"e6b64c":i%4==2?"b98bc0":"d8705a";
                for(int k=0;k<4;k++){
                    int a=x+Hash(i,k)%13,b=y+Hash(k,i)%7;
                    if(g.GetPixel(a,b).G<g.GetPixel(a,b).R)continue;
                    Dab(g,a,b+1,1,2,"3f6a38");Dab(g,a-1,b,3,1,petal);Dab(g,a,b-1,1,1,"fff2c0");
                }
            }
        }
        foreach(var tree in Visit.Trees)
            g.Cast(art[Kind(tree)],new(0,0,64,63),new((int)tree.X-32,(int)tree.Y-63),63,.4f,.5f);
        return g;
    }
    // Banks for the irrigation channel and ragged edges for the crops.
    void Fields(Canvas g)
    {
        void Shrub(int x,int y)
        {
            g.Contact(x+3,y,17,4,.4f);
            g.BlendRect(art["bush"],new(0,0,40,24),new(x-20,y-22));
        }
        void Bank(int x,int y,int dx,int dy,int inward)
        {
            // Walk one shore. Earth and grass spill into the water by a varying amount.
            int along=x*dx+y*dy,grow=1+(int)(Noise(along,x+y*7,9)*4);
            for(int k=-1;k<grow+3;k++){
                int a=x+(dx==0?k*inward:0),b=y+(dy==0?k*inward:0);
                if(!Watery(g.GetPixel(a,b)))continue;
                string ink=k<grow-1?Hash(a,b/2)%3==0?"87a243":"5f8a3b":k==grow-1?"3d5f38":k==grow?"5c4636":"";
                if(ink!="")g.SetPixel(a,b,Canvas.Ink(ink));
                else if(inward>0)g.Tint(a,b,Canvas.Ink("18304a"),.45f);
            }
        }
        for(int x=0;x<282;x++){Bank(x,62,1,0,1);if(x<264)Bank(x,79,1,0,-1);}
        for(int y=62;y<166;y++){if(y>79)Bank(264,y,0,1,1);Bank(281,y,0,1,-1);}
        for(int x=266;x<800;x++){Bank(x,148,1,0,1);Bank(x,165,1,0,-1);}
        // Fence shadows ripple on the channel.
        foreach(var (from,to) in new[]{(284,360),(427,494),(620,626)})
            for(int x=from;x<to;x++)for(int j=0;j<3;j++)
                if((x-from)%24<5 || j==0){
                    int a=x+4+j*2,b=161+j;
                    if(Watery(g.GetPixel(a,b)))g.Tint(a,b,Canvas.Ink("18304a"),.5f);
                }
        g.CastBlock(365,181,45,40,7,.34f);
        for(int i=0;i<64;i++){
            int x=290+i*8+Hash(i,1)%7;
            bool path=x is >356 and <420 or >484 and <630;
            if(!path){
                Tuft(g,x,147+Hash(i,2)%3,i);
                if(Hash(i,8)%4==0)Rock(g,x+2,167,2+Hash(i,6)%4,2);
                else if(Hash(i,8)%4==1)Reeds(g,x,167,Hash(i,7));
                else Tuft(g,x,169,i);
            }
            int c=i*5;
            if(c<262){Tuft(g,c,61,i);if(Hash(i,8)%5==0)Rock(g,c+2,81,2+Hash(i,6)%4,2);else Tuft(g,c,82+Hash(i,5)%3,Hash(i,4));}
        }
        // Furrows cast onto the grass. Loose stalks break the straight crop edges.
        var plate=art["meadow"];
        for(int y=0;y<140;y+=4){
            int s=Hash(y,9);
            for(int k=0;k<6;k++)g.Tint(354+k+s%3,y+3,Canvas.Ink("1d3140"),.3f);
            if(y<130){
                g.BlendRect(plate,new(560+s%60,8+s%50,5+s%4,8),new(427+s%5,y-3));
                Dab(g,428+s%5,y+5,6,1,"5b4030");
                Tuft(g,421+s%6,y+4,s);
            }
        }
        for(int x=436;x<800;x+=5){
            int s=Hash(x,4);
            if(x is >486 and <626)continue;
            Dab(g,x,139+s%2,6,2,"4a3a34");
            if(x>640)g.BlendRect(plate,new(660+s%90,60+s%40,6,9),new(x,132+s%4));
            Tuft(g,x,143+s%3,s);
        }
        for(int x=0;x<280;x+=6){Tuft(g,x,56+Hash(x,2)%4,Hash(x,1));}
        foreach(var (x,y) in new[]{(20,99),(92,98),(306,134),(338,132),(452,176),(640,176),(716,175),(772,177),(655,133)})Shrub(x,y);
    }
    // Foundation stones, worn earth and planting tie a wall to the road.
    static void Footing(Canvas g,int x,int foot,int width,int door)
    {
        for(int i=x-7;i<x+width+9;i++){
            int deep=4+(int)(Noise(i,foot,11)*6);
            for(int j=0;j<deep;j++){
                var c=g.GetPixel(i,foot+j);
                if(c.G>c.R)g.Tint(i,foot+j,Canvas.Ink("6e5238"),j<deep-2?.62f:.34f);
            }
            g.Tint(i,foot,Canvas.Ink("14152c"),.5f);
            g.Tint(i,foot+1,Canvas.Ink("14152c"),.28f);
        }
        for(int i=0;i<width/7;i++){
            int a=x+i*7+Hash(i,x)%5;
            if(Math.Abs(a-door)<25)continue;
            if(i%3==0)Rock(g,a,foot+1,2+Hash(i,foot)%3,2);
            else if(i%3==1)Tuft(g,a,foot+3,Hash(i,x));
        }
        // Broad steps with a lit tread.
        for(int j=0;j<3;j++){
            int half=20+j*3;
            Dab(g,door-half,foot+j*4-3,half*2,4,"3a3542");
            Dab(g,door-half,foot+j*4-3,half*2,2,j==0?"8d8790":"9c948f");
            Dab(g,door-half,foot+j*4-3,half,1,"c9bda8");
            for(int k=0;k<4;k++)Dab(g,door-half+7+k*11+j*3,foot+j*4-3,1,3,"5a5360");
        }
        g.Contact(door+3,foot+10,27,2,.3f);
    }
    void Pond(Canvas g)
    {
        // Deck edge, posts and the dark water below the boards.
        for(int x=119;x<296;x++){
            bool finger=x is >134 and <173 || x is >242 and <281;
            if(finger)continue;
            Dab(g,x,565,1,4,x%9==0?"3b2530":"5c3830");
            for(int j=0;j<9;j++)g.Tint(x+3,569+j,Canvas.Ink("12142b"),.5f-j*.045f);
        }
        foreach(int x in new[]{135,243}){
            Dab(g,x,614,37,4,"5c3830");Dab(g,x,617,37,1,"32202c");
            for(int k=0;k<2;k++){Dab(g,x+2+k*29,617,4,7,"43292c");Dab(g,x+2+k*29,617,1,7,"85563a");}
            for(int j=0;j<40;j++)for(int i=0;i<9;i++)
                if(g.GetPixel(x+37+i,582+j).B>.3f || j<8)g.Tint(x+37+i,582+j,Canvas.Ink("12142b"),.42f-i*.03f);
            for(int i=0;i<40;i++)for(int j=0;j<7;j++)g.Tint(x+4+i,618+j,Canvas.Ink("12142b"),.42f-j*.04f);
        }
        // The bank drops to a pale waterline with stones, reeds and lilies.
        for(int x=0;x<800;x++)for(int y=530;y<638;y++){
            if(!Watery(g.GetPixel(x,y)) || Watery(g.GetPixel(x,y-1)))continue;
            if(x is >116 and <300 && y<575)break;
            for(int j=0;j<6;j++)g.Tint(x,y+j,Canvas.Ink("16283f"),.5f-j*.07f);
            if((x/5+Hash(x/5,1))%3!=0)g.Tint(x,y+7+Hash(x/6,2)%3,Canvas.Ink("a8cfc8"),.55f);
            int s=Hash(x,8);
            if(x%13==0 && x is <120 or >300){
                if(s%3==0)Rock(g,x,y+1,4+s%3,3);
                else if(s%3==1)Reeds(g,x,y+3,s);
            }
            break;
        }
        for(int i=0;i<17;i++){
            int x=310+Hash(i,12)%440,y=572+Hash(i,13)%56;
            if(!Watery(g.GetPixel(x,y-16)) || !Watery(g.GetPixel(x+9,y-12)))continue;
            g.Contact(x+2,y+2,6,2,.35f);
            Disc(g,x,y,5,2,"2f5f45");Disc(g,x-1,y-1,4,1,"6f9a4b");Dab(g,x+1,y,4,1,"21414a");
            if(i%3==0){Dab(g,x-2,y-3,4,2,"e8b8c8");Dab(g,x-1,y-4,2,1,"fff0e0");}
        }
    }
    // Light that spills from windows, doors and lanterns, laid over the evening tone.
    void WindowLight(bool bridge)
    {
        float dusk=visit.Progress.Blessed?0:Math.Min(1,.4f+visit.Fallen*.1f);
        if(dusk==0)return;
        float breath=1+.05f*MathF.Sin(clock*5)+.03f*MathF.Sin(clock*13);
        Color warm=new("ffb45a");
        void Pool(int x,int y,int rx,int ry,float amount)
        {
            x-=cx;y-=cy;
            if(x+rx<View.Left || x-rx>View.Right || y+ry<View.Top || y-ry>View.Bottom)return;
            frame.Glow(x,y,rx,ry,warm,amount*dusk*breath);
            // Broken streaks on the wet ground below the light.
            for(int j=0;j<4;j++){
                int w=rx/3-j*2;
                if(w>1)for(int i=-w;i<w;i++)
                    if((i+j*3+100)%7<5)frame.Tint(x+i+(int)(MathF.Sin(clock*2+j)*1.5f),y+ry/3+j*3,warm,.2f*amount*dusk);
            }
        }
        if(bridge){
            Pool(546,206,58,24,1.1f);Pool(546,170,34,30,.8f);
            Pool(490,166,26,22,.8f);Pool(600,166,26,22,.8f);
            Pool(108,146,42,34,1);Pool(362,146,42,34,1);
        }else{
            Pool(193,284,58,22,1.6f);Pool(190,244,74,30,.9f);Pool(154,196,22,16,.9f);
            Pool(540,240,54,28,.9f);Pool(584,280,46,18,1.2f);Pool(517,190,24,16,.9f);
            Pool(222,516,58,18,1.5f);Pool(210,474,74,28,1);Pool(187,433,18,14,.8f);Pool(240,433,18,14,.8f);
            foreach(int side in new[]{0,1}){
                // A lantern hangs from each market awning.
                int x=573+side*160,y=404-side*14;
                Pool(x-34,y+38,50,17,1.3f);Pool(x,y,24,20,1.1f);
                Box(x-1-cx,y-9-cy,1,5,"2f2234");Box(x-3-cx,y-4-cy,6,8,"3a2a30");
                Box(x-2-cx,y-3-cy,4,6,"ffc25e");Box(x-1-cx,y-2-cy,2,3,"fff3b8");
            }
        }
    }
    void Well(int x,int y)
    {
        if(x<View.Left-30 || x>View.Right+30 || y<View.Top-10 || y>View.Bottom+60)return;
        // Round shaft: lit left stones, dark right side, thick rim around the water.
        for(int j=0;j<13;j++)for(int i=-20;i<=20;i++){
            int b=y-10+j+(int)(6*MathF.Sqrt(1-i*i/441f));
            int block=(i+40+(j/4%2)*5)/10;
            bool joint=j%4==3 || (i+40+(j/4%2)*5)%10==0;
            Box(x+i,b,1,1,joint?"3d3a44":i<-9?block%2==0?"a39a8a":"958c80":i<8?block%2==0?"857d78":"79726f":"585460");
        }
        Oval(x,y-11,21,9,"4a4650");Oval(x,y-12,21,9,"8f887f");Oval(x-1,y-13,19,7,"b9ae98");
        Oval(x,y-12,15,6,"241f33");
        Oval(x,y-11,13,4,visit.AldrenFallen?"2f8c94":"262237");
        if(visit.AldrenFallen){
            Box(x-8,y-12,9,1,"8fe0d6");Box(x+1+(int)(MathF.Sin(clock*2)*2),y-10,6,1,"62bcbb");
        }
        // Posts, windlass and a small shingled roof.
        for(int d=-1;d<=1;d+=2){
            Box(x+d*19-2,y-42,5,31,"3c2529");Box(x+d*19-1,y-42,3,30,"8a5a38");Box(x+d*19-1,y-42,1,30,"c08a55");
        }
        Box(x-17,y-31,34,3,"5b382b");Box(x-17,y-31,34,1,"b17c4b");
        Box(x-4,y-33,8,6,"a88a5e");Box(x-4,y-31,8,1,"6d5238");Box(x-4,y-28,8,1,"6d5238");
        Box(x,y-28,1,10,"d8b382");
        Box(x-4,y-19,9,7,"3c2529");Box(x-3,y-18,7,5,"8a5a38");Box(x-3,y-18,2,5,"b98350");Box(x-3,y-16,7,1,"4e4e59");
        for(int j=0;j<13;j++){
            int half=17+j;
            Box(x-half-1,y-55+j,half*2+3,1,"2f2234");
            Box(x-half,y-55+j,half*2+1,1,j==0?"d19a7c":j%4==3?"4c3040":j<5?"94574c":"7d484a");
            if(j%4!=3)for(int i=-half+(j/4%2)*4;i<half;i+=8)Box(x+i,y-55+j,1,1,"4c3040");
        }
        Box(x-30,y-42,61,2,"2f2234");Box(x-29,y-42,40,1,"b9705c");
    }
    void Outfall(int u,int v)
    {
        // The spring breaks through mossy stones into the pond.
        for(int i=-24;i<=24;i++){
            int top=v+24+i*i/90,length=15-i*i/70;
            Box(u+i,top,1,length,(i+48)%7==0?"4f8b91":(i+48)%5<2?"6fb0b0":"5c9ea3");
            Box(u+i,top+(int)(clock*19+Hash(i,3)%17)%Math.Max(1,length-2),1,3,"c4ebe4");
        }
        for(int i=0;i<11;i++){
            float t=(clock*.7f+i*.091f)%1;
            int x=u+(int)((i-5)*5*(1+t*.6f));
            for(int k=-4;k<=4;k++)frame.Tint(x+k,v+40+(int)(t*9)-Math.Abs(k)/3,Canvas.Ink("d8f2ea"),.75f*(1-t));
        }
        for(int i=-5;i<=5;i++){
            int x=u+i*7,y=v+24+i*i/3,r=6+Hash(i,9)%3;
            Oval(x,y+1,r+1,6,"26323a");Oval(x,y,r,5,"53605f");Oval(x-1,y-2,r-2,3,"7f8b7c");
            Box(x-r/2,y-5,r-1,1,"b4b996");
            if(i%2!=0){Oval(x+1,y-3,3,1,"6f8f45");Box(x-1,y-4,3,1,"a9b957");}
        }
    }
    void Smoke(int x,int y)
    {
        for(int i=0;i<7;i++){
            float t=(clock*.13f+i/7f)%1;
            int r=2+(int)(t*6);
            int a=x-cx+(int)(t*26+MathF.Sin(clock*.8f+i*2)*3*t),b=y-cy-(int)(t*44);
            for(int j=-r;j<=r;j++)for(int k=-r;k<=r;k++)
                if(k*k+j*j*2<=r*r)frame.Tint(a+k,b+j,Canvas.Ink(j<0 && k<1?"b6b3bd":"77748a"),.34f*(1-t));
        }
    }

    // Small moving accents. Keep them out of the walk lanes.
    void VillageWeatherDetails(bool bridge)
    {
        WindowLight(bridge);
        if(bridge)Smoke(604,36);
        else{Smoke(140,114);Smoke(593,114);Smoke(212,347);}
        if(!bridge || visit.Progress.Blessed)return;
        // Beads of rain fall from the inn eave.
        for(int i=0;i<19;i++){
            float phase=(clock*1.5f+i*.37f)%1;
            if(phase<.4f)Box(446+i*10-cx,118-cy+(int)(phase*phase*380),1,3,"b7d7dc");
        }
    }

    void GreenLifeDetails()
    {
        // Fireflies drift over the grassy margins once the evenings turn dark.
        if(visit.Fallen<1 && !visit.Progress.Blessed)return;
        for(int i=0;i<26;i++){
            float phase=(clock*.28f+i*.143f)%1;
            if(phase>.55f)continue;
            int x=20+Hash(i,31)%760+(int)(MathF.Sin(clock*.7f+i)*6)-cx;
            int y=180+Hash(i,32)%350+(int)(MathF.Sin(clock*1.1f+i*2)*5)-cy;
            frame.Tint(x-1,y,Canvas.Ink("f5d985"),.35f);frame.Tint(x+1,y,Canvas.Ink("f5d985"),.35f);
            Box(x,y,1,1,phase<.32f?"fff0a8":"bb9f59");
        }
    }

    void ShopLifeDetails()
    {
        if (visit.Map == Visit.Place.Bakery)
        {
            // Slow oven heat shimmer above the bread shelf, kept clear of Nella.
            for (int i=0; i<4; i++)
            {
                float phase=(clock*.48f+i*.24f)%1f;
                int x=93+i*11+(int)(MathF.Sin(clock*1.4f+i)*2);
                int y=91-(int)(phase*10);
                Box(x,y,2,1,phase<.5f?"e7a35d":"b87a4a");
            }
            for (int i=0; i<3; i++)
            {
                int x=168+i*8, y=142+(int)(MathF.Sin(clock*1.3f+i)*1.5f);
                Box(x,y,3,1,"d7a653");
            }
        }
        else if (visit.Map == Visit.Place.Apothecary)
        {
            // A slow colored pulse travels through the cauldron surface.
            int beat=(int)(clock*3f)%7;
            Box(365+beat*3,94+beat%2,2,1,beat%2==0?"d6ffb1":"83d48b");
            Box(381-beat*2,99-beat%3,1,1,"f1ffd1");
        }
        else if (visit.Map == Visit.Place.Store)
        {
            // Oswin's brass scale and coin tray catch brief points of lantern light.
            int glint=(int)(clock*1.8f)%5;
            Box(312+glint*2,132,1,1,"eacb78");
            Box(164-glint,127,1,1,"c9a75e");
        }
    }

    void TavernMaterialDetails()
    {
        // Firelight pools on the floorboards and catches the brass without washing
        // out the silhouettes around the bar.
        int flicker = (int)(MathF.Sin(clock*8f) * 2f);
        for (int i=0; i<8; i++)
        {
            int x = 52 + i*8;
            int y = 91 + i%3*2;
            Box(x, y, 5, 1, i%2==0 ? "9b5935" : "754438");
        }
        Oval(72, 84, 37+flicker, 7, "4a302d");
        Oval(72, 83, 24+flicker, 3, "a9653c");
        Box(63, 48, 2, 17, "bd8b55");
        Box(414, 47, 2, 16, "bd8b55");
        // A few damp boot marks by the entrance make the rain feel carried inside.
        for (int i=0; i<4; i++)
        {
            int x = 208 + i*14;
            int y = 247 - i%2*4;
            Oval(x, y, 4, 2, i%2==0 ? "49505a" : "596068");
            Box(x-1, y-1, 2, 1, "89909a");
        }
    }
}
