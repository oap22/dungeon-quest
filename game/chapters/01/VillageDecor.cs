using Godot;
using System;

public partial class Room
{
    internal static int Hash(int x,int y)
    {
        uint h=(uint)(x*374761393+y*668265263);
        h=(h^h>>13)*1274126177;
        return (int)((h^h>>16)&0x7fffffff);
    }
    /// <summary>Slow patches from 0 to 1.</summary>
    // The first pictures ask for it a million times before the runtime would tune it.
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    internal static float Noise(int x,int y,int cell)
    {
        int a=(int)MathF.Floor(x/(float)cell),b=(int)MathF.Floor(y/(float)cell);
        float u=x/(float)cell-a,v=y/(float)cell-b;
        u=u*u*(3-2*u);v=v*v*(3-2*v);
        // The four corners as Hash makes them.
        uint k=(uint)(a*374761393+b*668265263);
        float n00=Corner(k),n10=Corner(k+374761393),n01=Corner(k+668265263),n11=Corner(k+374761393+668265263);
        return (n00*(1-u)+n10*u)*(1-v)+(n01*(1-u)+n11*u)*v;
    }
    /// <summary>A row or a column of Noise: every point is some steps after the last one. The numbers are the same.</summary>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    static void NoiseLine(Span<float> to,int x,int y,int cell,int step,bool down)
    {
        const uint Right=374761393,Below=668265263;
        int still=down?x:y,move=down?y:x;
        int b=(int)MathF.Floor(still/(float)cell),last=int.MinValue;
        float v=still/(float)cell-b,n00=0,n10=0,n01=0,n11=0;
        v=v*v*(3-2*v);
        for(int i=0;i<to.Length;i++,move+=step){
            float part=move/(float)cell;
            int a=(int)MathF.Floor(part);
            float u=part-a;
            u=u*u*(3-2*u);
            if(a!=last){
                last=a;
                uint k=down?(uint)b*Right+(uint)a*Below:(uint)a*Right+(uint)b*Below;
                n00=Corner(k);n10=Corner(k+Right);n01=Corner(k+Below);n11=Corner(k+Right+Below);
            }
            to[i]=down?(n00*(1-v)+n10*v)*(1-u)+(n01*(1-v)+n11*v)*u:(n00*(1-u)+n10*u)*(1-v)+(n01*(1-u)+n11*u)*v;
        }
    }
    static float Corner(uint h)
    {
        h=(h^h>>13)*1274126177;
        return (int)((h^h>>16)&1023)/1023f;
    }
    // Paint rows or columns that do not touch each other on every core.
    static void Spread(int from,int to,Action<int> paint)=>System.Threading.Tasks.Parallel.For(from,to,paint);
    internal static void Dab(Canvas g,int x,int y,int w,int h,string hex)=>g.FillRect(x,y,w,h,Canvas.Bits(hex));
    internal static void Disc(Canvas g,int x,int y,int rx,int ry,string hex)
    {
        uint ink=Canvas.Bits(hex);
        for(int j=-ry;j<=ry;j++){
            int r=(int)(rx*MathF.Sqrt(1-j*j/(ry*ry+.7f)));
            g.FillRect(x-r,y+j,r*2+1,1,ink);
        }
    }
    // A clump of grass in the same strokes as the painted meadow.
    internal static void Tuft(Canvas g,int x,int y,int seed,string light="bcc552",string mid="86a640",string dark="355a3a")
    {
        int w=4+seed%4;
        Dab(g,x-1,y,w+2,1,dark);
        Dab(g,x,y-1,w,1,mid);
        for(int i=0;i<w;i+=2){
            int tall=1+(seed>>i&1)+(i>0 && i<w-1?1:0);
            Dab(g,x+i,y-1-tall,1,tall,i%4==0?light:mid);
        }
    }
    internal static void Rock(Canvas g,int x,int y,int rx,int ry)
    {
        g.Contact(x+1,y+ry/2+1,rx+1,Math.Max(1,ry/2+1),.4f);
        Disc(g,x,y,rx,ry,"33414b");
        Disc(g,x,y-1,rx-1,Math.Max(1,ry-1),"5b6970");
        if(rx<3)return;
        Disc(g,x-1,y-ry/2-1,Math.Max(1,rx-2),Math.Max(1,ry/2),"87958f");
        Dab(g,x-rx/2,y-ry,Math.Max(2,rx/2),1,"b3bca6");
    }
    internal static void Reeds(Canvas g,int x,int y,int seed)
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
            if(d>1){g.Tint(x+i,y+j,Canvas.Bits("4c3a35"),Canvas.Weight(.42f));continue;}
            bool rim=d>.84f;
            string ink=rim?j<0?"3a4a52":"8fa9a2":j<-ry/3?"4e6b75":(i-j*3+Hash(j,x)%5)/9%3==0?"a3c0be":"7298a0";
            g.FillRect(x+i,y+j,1,1,Canvas.Bits(ink));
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
    // Most pixels have less blue than red, and that shows without the floats.
    static bool Watery(uint p)=>(p>>16&255)>(p&255) && Watery(Canvas.Unpack(p));

    readonly record struct Town(bool Harvest,bool Lowered,bool Shut);
    Town TownNow=>new(visit.AldrenFallen,visit.Progress.BridgeDown,visit.DoorsShut);
    Early<Town,Canvas> village;
    Canvas Willowbrook()
    {
        var state=TownNow;
        village??=new(Village);
        if(state.Lowered && village.Shows(state with {Lowered=false})){
            // Lay the leaf on the finished picture. A new picture would stall the landing.
            PaintLeaf(village.For(state with {Lowered=false}),0,0,0);
            village.Mend(state);
        }
        return village.For(state);
    }
    // Depth, borders and planting for the painted town. Baked once over a copy of the plate.
    Canvas Village(Town state)
    {
        var g=Meadow();
        if(state.Harvest)Regrow(g);
        Crossing(g,state.Lowered);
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
                for(int j=0;j<5;j++)g.Tint(i,eave+j,Canvas.Bits("14152c"),Canvas.Weight(.5f-j*.09f));
            }
            for(int j=eave;j<foot;j++)for(int i=0;i<4;i++)g.Tint(x+width-1-i,j,Canvas.Bits("14152c"),Canvas.Weight(.3f-i*.06f));
        }
        House(110,109,184,160,271,40);
        House(494,111,177,126,267,36,"8fb0a4","5f8580");
        House(131,343,421,158,506,42);
        foreach(var (x,foot,width,door) in new[]{(110,272,160,193),(494,268,126,588),(131,507,158,210)})
            Footing(g,x,foot,width,door);

        // Bread stand, market stalls and handcart.
        Shadow(g,113,298,22,.4f,new Rect2I(0,2,47,20));
        g.Contact(136,299,25,2,.4f);
        bool sold=state.Harvest;
        // The bread stand always looks full. While the village starves, that bread is painted wood.
        g.BlitRect(art["meadow"],new(113,275,46,22),new(113,275));
        string[] empty={"","","",""};
        Stall(g,537,440,sold?new[]{"loaf","apple","cabbage","carrot"}:empty);
        Stall(g,697,426,sold?new[]{"cabbage","carrot","apple","loaf"}:empty);
        Shadow(g,670,514,30,.42f,new Rect2I(0,2,42,22),new Rect2I(2,18,8,12),new Rect2I(32,18,9,12));
        g.Contact(704,290,24,8,.42f);
        // One solid shadow. The outline of the posts looked like a fence on the grass.
        g.CastBlock(684,293,41,12,26,.4f);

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
        if(state.Harvest){
            // Full heads on straight stalks.
            GreenWheat(-6,902,(x,y,s)=>Stalk(g,x,y+s%4,Math.Min(50+s%11,y+30),s%5-2,s));
            Harvest(g);
            if(state.Shut)ShutShops(g);
        }else HungryFields(g);
        return g;
    }
    // A market stall: awning, dark shelter and crates tilted towards the customer.
    // The counter reaches the traveller's waist.
    static void Stall(Canvas g,int x,int y,params string[] goods)
    {
        const int half=42;
        g.CastBlock(x-half,y,half*2,18,34,.42f);
        g.Contact(x+2,y,half+5,5,.5f);
        // Shelter behind the counter, with a shelf of jars.
        Dab(g,x-half+2,y-56,half*2-4,42,"1d1624");
        for(int i=0;i<10;i++)Dab(g,x-half+4+i*8,y-52,7,32,i%2==0?"2c2030":"271c2b");
        Dab(g,x-half+4,y-42,half*2-8,2,"5b3b30");
        for(int i=0;i<9;i++){
            int a=x-half+8+i*8,h=3+Hash(i,x)%4;
            Dab(g,a,y-42-h,4,h,i%3==0?"6f8a86":i%3==1?"8a5a3c":"7a6a4c");Dab(g,a,y-42-h,1,h,"b9ae98");
        }
        // Counter: a lit ledge over upright boards.
        Dab(g,x-half,y-17,half*2,17,"2b1b20");
        for(int i=0;i<12;i++){
            int a=x-half+1+i*7;
            Dab(g,a,y-15,i==11?5:6,14,i%3==0?"7a4c34":i%3==1?"84543a":"6f4430");Dab(g,a,y-15,1,14,"a8714a");
        }
        for(int i=x-half+1;i<x+half-1;i++)for(int j=0;j<3;j++)g.Tint(i,y-13+j,Canvas.Bits("14102a"),Canvas.Weight(.42f-j*.12f));
        Dab(g,x-half-2,y-18,half*2+4,5,"2b1b20");Dab(g,x-half-1,y-17,half*2+2,3,"b07a4a");Dab(g,x-half-1,y-17,half*2+2,1,"e8b87c");
        // Crates.
        for(int k=0;k<goods.Length;k++)Crate(g,x-half+3+k*20,y-17,goods[k],k+x);
        // Posts and awning come last, in front of the shelter.
        foreach(int a in new[]{x-half,x+half-4}){Dab(g,a-1,y-58,6,58,"2b1b20");Dab(g,a,y-58,4,57,"7a4c34");Dab(g,a,y-58,1,57,"c08a55");}
        const int rows=22;
        for(int j=0;j<rows;j++){
            int wide=half-1+j*5/rows;
            for(int i=-wide;i<=wide;i++){
                int stripe=(int)MathF.Floor((i+wide)*11f/(wide*2+1));
                bool red=stripe%2==0;
                // Each stripe hangs in a small round fold.
                float along=(i+wide)*11f/(wide*2+1)-stripe;
                if(j>=rows-3 && Math.Abs(along-.5f)>.5f-(rows-1-j)*.12f-.12f)continue;
                string ink=j==0?"2b1b20":j<3?red?"d8604a":"fff0cc":j>=rows-6?red?"8d342c":"c9ae84":red?"b5402f":"efd9a6";
                Dab(g,x+i,y-76+j,1,1,ink);
            }
        }
        Dab(g,x-half,y-78,half*2,3,"2b1b20");Dab(g,x-half+1,y-78,half*2-2,2,"b07a4a");Dab(g,x-half+1,y-78,half*2-2,1,"e8b87c");
        for(int i=x-half+4;i<x+half-4;i++)for(int j=0;j<4;j++)g.Tint(i,y-54+j,Canvas.Bits("0e0b18"),Canvas.Weight(.5f-j*.1f));
    }
    // An open crate 19 wide. The back is higher, so the goods face the street.
    static void Crate(Canvas g,int x,int y,string goods,int seed)
    {
        Dab(g,x-1,y-19,20,20,"2b1b20");Dab(g,x,y-18,18,2,"96694a");Dab(g,x,y-16,18,12,"3a2526");
        void Row(int step,int count,int shift,int b,Action<int,int,int> draw){for(int i=0;i<count;i++)draw(x+shift+i*step,b,i+seed+b);}
        switch(goods){
            case "":break;
            case "loaf":
                void Loaf(int a,int b,int i){
                    Disc(g,a,b,5,3,"5b2f1f");Disc(g,a,b-1,4,2,"c57a34");Dab(g,a-3,b-3,5,1,"f0b765");
                    foreach(int c in new[]{-2,1})Dab(g,a+c,b-2,1,2,"f7d9a0");
                }
                Row(8,2,5,y-14,Loaf);Row(9,2,5,y-8,Loaf);break;
            case "apple":
                void Apple(int a,int b,int i){
                    Disc(g,a,b,3,3,"4d1420");Disc(g,a,b,2,2,i%4==0?"9fae3c":"c8322e");Dab(g,a-1,b-2,2,2,i%4==0?"d7dc7a":"f07a5a");Dab(g,a,b-4,1,2,"5b3b22");
                }
                Row(6,3,3,y-15,Apple);Row(6,2,6,y-11,Apple);Row(6,3,3,y-7,Apple);break;
            case "cabbage":
                void Cabbage(int a,int b,int i){
                    Disc(g,a,b,5,4,"24432f");Disc(g,a,b,4,3,"5c9a48");Disc(g,a-1,b-1,2,2,"a9d06c");
                    Dab(g,a-4,b+1,3,1,"8cbc5c");Dab(g,a+2,b-1,1,3,"3f7a3c");Dab(g,a-1,b-2,1,4,"dcecae");
                }
                Row(9,2,4,y-14,Cabbage);Row(9,2,5,y-8,Cabbage);break;
            default:
                // Bunches with their tops at the back and roots towards the street.
                for(int i=0;i<5;i++){
                    int a=x+1+i*3+i/2;
                    for(int j=0;j<4;j++)Dab(g,a-1+(j+i)%3,y-18+j,2,1,j%2==0?"7fb04a":"3f7a3c");
                    Dab(g,a-1,y-14,4,10,"6d2c18");Dab(g,a,y-14,2,10,"e8792c");Dab(g,a,y-14,1,8,"ffb05c");Dab(g,a+1,y-10,1,1,"a84c1c");Dab(g,a+1,y-7,1,1,"a84c1c");
                }
                break;
        }
        // Front board.
        Dab(g,x-1,y-5,20,6,"2b1b20");Dab(g,x,y-4,18,4,"8a5a3c");Dab(g,x,y-4,18,1,"d9a268");Dab(g,x+2,y-2,1,1,"3a2526");Dab(g,x+15,y-2,1,1,"3a2526");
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
                if(ink!="")g.FillRect(a,b,1,1,Canvas.Bits(ink));
                else if(inward>0)g.Tint(a,b,Canvas.Bits("18304a"),Canvas.Weight(.45f));
            }
        }
        for(int x=0;x<282;x++){Bank(x,62,1,0,1);if(x<264)Bank(x,79,1,0,-1);}
        for(int y=62;y<166;y++){if(y>79)Bank(264,y,0,1,1);Bank(281,y,0,1,-1);}
        for(int x=266;x<892;x++){Bank(x,148,1,0,1);Bank(x,165,1,0,-1);}
        // Fence shadows ripple on the channel.
        foreach(var (from,to) in new[]{(284,360),(427,494),(620,626)})
            for(int x=from;x<to;x++)for(int j=0;j<3;j++)
                if((x-from)%24<5 || j==0){
                    int a=x+4+j*2,b=161+j;
                    if(Watery(g.GetPixel(a,b)))g.Tint(a,b,Canvas.Bits("18304a"),Canvas.Weight(.5f));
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
            for(int k=0;k<6;k++)g.Tint(354+k+s%3,y+3,Canvas.Bits("1d3140"),Canvas.Weight(.3f));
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
                if(c.G>c.R)g.Tint(i,foot+j,Canvas.Bits("6e5238"),Canvas.Weight(j<deep-2?.62f:.34f));
            }
            g.Tint(i,foot,Canvas.Bits("14152c"),Canvas.Weight(.5f));
            g.Tint(i,foot+1,Canvas.Bits("14152c"),Canvas.Weight(.28f));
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
            for(int j=0;j<9;j++)g.Tint(x+3,569+j,Canvas.Bits("12142b"),Canvas.Weight(.5f-j*.045f));
        }
        foreach(int x in new[]{135,243}){
            Dab(g,x,614,37,4,"5c3830");Dab(g,x,617,37,1,"32202c");
            for(int k=0;k<2;k++){Dab(g,x+2+k*29,617,4,7,"43292c");Dab(g,x+2+k*29,617,1,7,"85563a");}
            for(int j=0;j<40;j++)for(int i=0;i<9;i++)
                if(g.GetPixel(x+37+i,582+j).B>.3f || j<8)g.Tint(x+37+i,582+j,Canvas.Bits("12142b"),Canvas.Weight(.42f-i*.03f));
            for(int i=0;i<40;i++)for(int j=0;j<7;j++)g.Tint(x+4+i,618+j,Canvas.Bits("12142b"),Canvas.Weight(.42f-j*.04f));
        }
        // The bank drops to a pale waterline with stones, reeds and lilies.
        for(int x=0;x<800;x++)for(int y=530;y<638;y++){
            if(!Watery(g.Pixels[y*g.Width+x]) || Watery(g.Pixels[(y-1)*g.Width+x]))continue;
            if(x is >116 and <300 && y<575)break;
            for(int j=0;j<6;j++)g.Tint(x,y+j,Canvas.Bits("16283f"),Canvas.Weight(.5f-j*.07f));
            if((x/5+Hash(x/5,1))%3!=0)g.Tint(x,y+7+Hash(x/6,2)%3,Canvas.Bits("a8cfc8"),Canvas.Weight(.55f));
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
        uint streak=Canvas.Bits(warm);
        void Pool(int x,int y,int rx,int ry,float amount)
        {
            x-=cx;y-=cy;
            if(x+rx<View.Left || x-rx>View.Right || y+ry<View.Top || y-ry>View.Bottom)return;
            frame.Glow(x,y,rx,ry,warm,amount*dusk*breath);
            // Broken streaks on the wet ground below the light.
            for(int j=0;j<4;j++){
                int w=rx/3-j*2,sway=(int)(MathF.Sin(clock*2+j)*1.5f),part=Canvas.Weight(.2f*amount*dusk);
                if(w>1)for(int i=-w;i<w;i++)
                    if((i+j*3+100)%7<5)frame.Tint(x+i+sway,y+ry/3+j*3,streak,part);
            }
        }
        if(visit.Starving){
            // One lamp behind the shutters of the inn, and the only open door in Willowbrook.
            if(bridge)Pool(546,170,26,22,.5f);
            else{Pool(222,516,58,18,1.5f);Pool(210,474,74,28,1);Pool(187,433,18,14,.8f);Pool(240,433,18,14,.8f);Pool(Lamp.X,Lamp.Y,46,40,1.5f);}
        }else if(bridge){
            Pool(546,206,58,24,1.1f);Pool(546,170,34,30,.8f);
            Pool(490,166,26,22,.8f);Pool(600,166,26,22,.8f);
            Pool(108,146,42,34,1);Pool(362,146,42,34,1);
        }else{
            if(!visit.DoorsShut){
                Pool(193,284,58,22,1.6f);Pool(190,244,74,30,.9f);Pool(154,196,22,16,.9f);
                Pool(540,240,54,28,.9f);Pool(584,280,46,18,1.2f);Pool(517,190,24,16,.9f);
            }
            Pool(222,516,58,18,1.5f);Pool(210,474,74,28,1);Pool(187,433,18,14,.8f);Pool(240,433,18,14,.8f);
            foreach(int side in new[]{0,1}){
                // A lantern hangs from each market awning.
                int x=573+side*160,y=397-side*14;
                Pool(x-34,y+38,50,17,1.3f);Pool(x,y,24,20,1.1f);
                Box(x-1-cx,y-9-cy,1,5,"2f2234");Box(x-3-cx,y-4-cy,6,8,"3a2a30");
                Box(x-2-cx,y-3-cy,4,6,"ffc25e");Box(x-1-cx,y-2-cy,2,3,"fff3b8");
            }
        }
    }
    /// <summary>The lantern on the leaning post at the mill road.</summary>
    static readonly Vector2I Lamp=new((int)Visit.Post.X+22,(int)Visit.Post.Y-36);
    static Canvas shaft;
    void Well(int x,int y)
    {
        if(x<View.Left-30 || x>View.Right+30 || y<View.Top-10 || y>View.Bottom+60)return;
        // Round shaft: lit left stones, dark right side, thick rim around the water.
        if(shaft==null){
            shaft=new Canvas(41,24,20,10);
            for(int j=0;j<13;j++)for(int i=-20;i<=20;i++){
                int b=-10+j+(int)(6*MathF.Sqrt(1-i*i/441f));
                int block=(i+40+(j/4%2)*5)/10;
                bool joint=j%4==3 || (i+40+(j/4%2)*5)%10==0;
                Dab(shaft,i,b,1,1,joint?"3d3a44":i<-9?block%2==0?"a39a8a":"958c80":i<8?block%2==0?"857d78":"79726f":"585460");
            }
        }
        frame.BlendRect(shaft,new(-20,-10,41,24),new(x-20,y-10));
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
            for(int k=-4;k<=4;k++)frame.Tint(x+k,v+40+(int)(t*9)-Math.Abs(k)/3,Canvas.Bits("d8f2ea"),Canvas.Weight(.75f*(1-t)));
        }
        for(int i=-5;i<=5;i++){
            int x=u+i*7,y=v+24+i*i/3,r=6+Hash(i,9)%3;
            Oval(x,y+1,r+1,6,"26323a");Oval(x,y,r,5,"53605f");Oval(x-1,y-2,r-2,3,"7f8b7c");
            Box(x-r/2,y-5,r-1,1,"b4b996");
            if(i%2!=0){Oval(x+1,y-3,3,1,"6f8f45");Box(x-1,y-4,3,1,"a9b957");}
        }
    }
    [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    void Smoke(int x,int y)
    {
        for(int i=0;i<7;i++){
            float t=(clock*.13f+i/7f)%1;
            int r=2+(int)(t*6);
            // Smoke from every chimney on the green finds the mill road.
            float drift=visit.Map==Visit.Place.Green && !visit.Progress.Blessed?Math.Clamp((387-x)*.32f,-60,60):26;
            int a=x-cx+(int)(t*drift+MathF.Sin(clock*.8f+i*2)*3*t),b=y-cy-(int)(t*44);
            uint lit=Canvas.Bits("b6b3bd"),dull=Canvas.Bits("77748a");int part=Canvas.Weight(.34f*(1-t));
            for(int j=-r;j<=r;j++)for(int k=-r;k<=r;k++)
                if(k*k+j*j*2<=r*r)frame.Tint(a+k,b+j,j<0 && k<1?lit:dull,part);
        }
    }

    // Small moving accents. Keep them out of the walk lanes.
    void VillageWeatherDetails(bool bridge)
    {
        WindowLight(bridge);
        if(bridge){if(!visit.Starving)Smoke(604,36);}
        else if(visit.Starving)Smoke(212,347);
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
            frame.Tint(x-1,y,Canvas.Bits("f5d985"),Canvas.Weight(.35f));frame.Tint(x+1,y,Canvas.Bits("f5d985"),Canvas.Weight(.35f));
            Box(x,y,1,1,phase<.32f?"fff0a8":"bb9f59");
        }
    }
}
