using Godot;
using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Numerics;
using V=System.Numerics.Vector2;

static partial class Bestiary
{
    internal const string DiveSuit="14282e 21464c 35696a 5a9490 a2ccb8",DiveBrass="2c1a1e 6a3a2a a8683a dca456 ffeaa8",DiveLead="14161f 2c323f 4a5363 737f8c b4c2c4",
        DiveRope="2a2220 57483a 8a7656 bba57a ece0b0",TineGold="35201c 7a4a22 b87c30 e8bc58 fff4b8";
    /// <summary>The Abyssal Trident, along an angle. (0,0) is the hand.</summary>
    internal static void Tines(Clay c,float angle)
    {
        float u=MathF.Cos(angle),v=MathF.Sin(angle);
        V P(float along,float over)=>new(u*along-v*over,v*along+u*over);
        void Bar(string ramp,float a,float s,float r,float b,float t,float q){var p=P(a,s);var w=P(b,t);c.Tube(ramp,p.X,p.Y,r,w.X,w.Y,q);}
        c.Tube("241a22 4f3830 80573c b58a58 e6c88c",(t,_)=>(int)(t*22)%3==0?-1:0,P(-44,0).X,P(-44,0).Y,1.9f,P(38,0).X,P(38,0).Y,1.9f);
        // Rope is wound around the grip, and weed hangs from it.
        for(int i=-2;i<=2;i++)Bar(DiveRope,i*3.4f,-2.4f,1.5f,i*3.4f+1.5f,2.4f,1.5f);
        c.Ball(P(-46,0).X,P(-46,0).Y,3.4f,3.4f,TineGold);
        for(int s=-1;s<=1;s+=2){
            var a=P(37,0);var b=P(39,s*8);var d=P(45,s*11);var e=P(63,s*9.5f);
            c.Tube(TineGold,a.X,a.Y,2.6f,b.X,b.Y,2.5f,d.X,d.Y,2.3f,e.X,e.Y,1f);
            var hook=P(57,s*10);var barb=P(52,s*14.5f);c.Tube(TineGold,hook.X,hook.Y,1.6f,barb.X,barb.Y,.8f);
        }
        Bar(TineGold,37,0,2.8f,72,0,1f);
        for(int s=-1;s<=1;s+=2)Bar(TineGold,65,0,1.5f,59,s*4.4f,.8f);
        c.Ball(P(37,0).X,P(37,0).Y,4.4f,4.4f,TineGold);c.Ball(P(37,0).X,P(37,0).Y,2.7f,2.7f,"0f3a40 1f7276 3fb8a8 9cf0d0 ffffff");
    }
    /// <summary>The drowned diver.</summary>
    /// <param name="sag">0 when he hangs straight, 1 when the line is slack, -1 when it pulls him up.</param>
    /// <param name="near">Where the front hand is, and the other one.</param>
    internal static void Diver(Clay c,int beat,float sag,float tilt,V near,V far,float? spear,bool behind,int light=1)
    {
        float s=MathF.Sin(beat*MathF.PI/4),low=sag>0?sag*13:0,stretch=sag<0?-sag*4:0;
        // The middle of the body swings under the helmet.
        float hip=s*2.2f+sag*3,neck=s*.8f+(sag>0?sag*5:0);
        V hat=new(neck+tilt*8,-91+low*1.2f-stretch),chest=new(neck*.7f+hip*.2f,-62+low),waist=new(hip,-40+low*.8f);
        void Arm(V from,V to,bool front)
        {
            var mid=(from+to)*.5f+new V(from.X<to.X?-3:3,10-Math.Min(9,V.Distance(from,to)*.13f));
            c.Tube(DiveSuit,(t,k)=>(int)(t*13+k*.6f)%3==0?-1:0,from.X,from.Y,7.4f,mid.X,mid.Y,6.6f,to.X,to.Y,5.6f);
            c.Tube(DiveBrass,to.X-3.4f,to.Y-1,4.2f,to.X+2.6f,to.Y+1,4.2f);
            // The glove is too full. Something else may be in it.
            c.Ball(to.X,to.Y+4,5.4f,5.2f,DiveLead);
            for(int k=-1;k<=1;k++)c.Tube(DiveLead,to.X+k*3,to.Y+5,2.3f,to.X+k*3.6f,to.Y+10,1.9f);
        }
        void Pole(){if(spear is float a){var u=near+new V(0,4);Shifted(u,()=>Tines(c,a));}}
        void Shifted(V by,Action draw){c.Shift(by.X,by.Y);draw();c.Shift(-by.X,-by.Y);}
        V left=chest+new V(-17,-8),right=chest+new V(17,-8);
        if(behind)Pole();
        Arm(left,far,false);
        // The boots hang. They are made of lead, and they do not carry him.
        for(int d=-1;d<=1;d+=2){
            float x=hip+d*8+s*1.5f*d,y=-4+(sag>0?sag*2:0)-stretch*.4f;
            c.Tube(DiveSuit,waist.X+d*7,waist.Y+4,7.6f,hip+d*(8+low*.3f),-22+low*.4f,6.8f,x,-11,5.8f);
            c.Ball(x+d*1.5f,y,8.6f,5.4f,DiveLead,d*.08f);c.Ball(x+d*1.5f,y+3,9,2.6f,DiveLead);c.Tube(DiveBrass,x-5,-11,2.3f,x+5,-11,2.3f);
            c.Dot(x-3,y-3,2,1,"d8e6dc");
        }
        // Long torn strips of canvas. Small hooks are sewn into the ends.
        for(int i=-5;i<=5;i++){
            float x=waist.X+i*3.5f,wave=MathF.Sin(beat*MathF.PI/4+i*.9f)*2.4f,end=-13+low*.55f+(i*i*7%9)*1.2f-(Math.Abs(i)==5?6:0);
            c.Tube(DiveSuit,(t,k)=>k>.35f?-1:t>.86f?-1:0,x,waist.Y-2,3.7f,x*1.05f+wave*.5f+i*.7f,(waist.Y+end)/2,3.5f,x*1.08f+wave+i*1.5f,end,2.1f);
            if((i&1)==0){float hx=x*1.08f+wave+i*1.5f;c.Tube(DiveLead,hx,end,.9f,hx+.5f,end+5,.9f,hx+3.5f,end+6,.8f,hx+4.5f,end+3,.6f);}
        }
        // The body of the suit, with folds that are pulled up toward the neck.
        c.Tube(DiveSuit,(t,k)=>MathF.Sin(t*26+k*4)>.72f?-1:MathF.Abs(k)>.82f?-1:0,chest.X,chest.Y-6,16.5f,(chest.X+waist.X)/2,(chest.Y+waist.Y)/2,14.5f,waist.X,waist.Y,14.5f);
        // The belt with its weights.
        for(int i=-3;i<=3;i++){float x=waist.X+i*4.7f,y=waist.Y+1+3-i*i*.36f;c.Plate(DiveLead,2,x-2.4f,y-4,x+2.4f,y-4,x+2.8f,y+4,x-2.8f,y+4);}
        // Barnacles and weed have moved in.
        foreach(var (x,y,r) in new[]{(-11f,8f,2.4f),(-8f,11f,1.9f),(-12f,13f,1.7f),(10f,15f,2.2f),(12f,11f,1.6f)}){c.Ball(chest.X+x,chest.Y+y,r,r*.9f,"3a3a40 6d6a66 a29c8c d2cab0 fff8dc");c.Dot(chest.X+x,chest.Y+y,1,1,"2a2430");}
        // The corselet: a brass yoke with bolts.
        c.Ball(chest.X,chest.Y-10,18.5f,11,DiveBrass,0,(u,v)=>v>.55f?-1:0);
        c.Ball(chest.X,chest.Y-13,14,6.4f,DiveBrass,0,(u,v)=>v>.2f?-1:0);
        for(int i=-4;i<=4;i++){float a=i*.34f,x=chest.X+MathF.Sin(a)*17,y=chest.Y-10+MathF.Cos(a)*8.2f;c.Dot(x-1,y-1,3,3,"3a201c");c.Dot(x-1,y-1,2,2,"ffeaa8");}
        // The barb comes out through the front of the brass. This is what he hangs on.
        {
            float x=chest.X+3,y=chest.Y;
            c.Ball(x,y-2,4.2f,3.4f,"0c1016 141c22 1f2c30 2c3e40 3c5250");
            c.Tube(DiveLead,x,y-3,2.4f,x+2,y+6,2.6f,x+8,y+11,2.5f,x+14,y+7,2.1f,x+15.5f,y-2,1.1f);
            c.Tube(DiveLead,x+14.6f,y+2,1.6f,x+10.5f,y+1,.7f);c.Dot(x+3,y+8,2,1,"ffffff");c.Dot(x+13,y+5,1,3,"e8f4f0");
            // Not blood. It only drips.
            c.Line(x-1,y+1,x-1,y+9,"0f3a40");c.Line(x,y+1,x,y+6,"1f7276");
        }
        Arm(right,near,true);
        if(!behind)Pole();
        if(!behind && spear!=null)for(int k=-1;k<=1;k++)c.Tube(DiveLead,near.X+k*3-1,near.Y+2,2.3f,near.X+k*3+1,near.Y+7,2.1f);
        // The helmet.
        float hx0=hat.X,hy=hat.Y;
        c.Ball(hx0,hy+11,11.5f,5,DiveBrass,0,(u,v)=>v>.1f?-1:0);
        c.Ball(hx0,hy,15.5f,16.5f,DiveBrass,0,(u,v)=>MathF.Abs(MathF.Abs(u)-.52f)<.05f && v<-.1f?-1:MathF.Abs(v+.52f)<.05f?-1:0);
        for(int d=-1;d<=1;d+=2){c.Ball(hx0+d*14,hy+1,3.4f,6.2f,DiveBrass);c.Ball(hx0+d*15.2f,hy+1,2,4,"0a1218 123038 1c5054 2f7a78 70c4b4");}
        // Green salt has run down from every bolt.
        foreach(var (x,y,h) in new[]{(-9f,-10f,8),(-5f,-13f,4),(7f,-12f,6),(11f,-7f,9),(-12f,-3f,7)})for(int k=0;k<h;k++)c.Dot(hx0+x,hy+y+k,k<h/2?2:1,1,k%2==0?"4c9a88":"2f7068");
        float px=hx0+tilt*5,py=hy+2;
        c.Ball(px,py,10.6f,10.6f,DiveBrass);
        // Behind the glass there is water. Two lights float in it, and they are not at the height of eyes.
        c.Ball(px,py,8.2f,8.2f,"04070d 08121a 0c1f28 12343a 1c5054",0,(u,v)=>v>.3f?-1:0);
        if(light>0){
            float f=MathF.Sin(beat*MathF.PI/4)*1.5f;
            foreach(var (x,y) in new[]{(-3f,1.5f+f),(3f,-1.5f-f*.6f)}){c.Dot(px+x-1,py+y-1,3,3,light>1?"4a1c1c":"0f4a4c");c.Dot(px+x-1,py+y,3,1,light>1?"ff8a4a":"5ce0c8");c.Dot(px+x,py+y-1,1,3,light>1?"ff8a4a":"5ce0c8");c.Dot(px+x,py+y,1,1,"ffffff");}
            c.Dot(px-1+f,py+5,1,1,"8adcd0");c.Dot(px+4,py+4-f,1,1,"8adcd0");
        }
        c.Dot(px-6,py-5,3,1,"d8fff0");c.Dot(px-6,py-5,1,3,"d8fff0");
        for(int i=0;i<8;i++){float a=i*MathF.PI/4+.4f;c.Dot(px+MathF.Cos(a)*9.4f-1,py+MathF.Sin(a)*9.4f-1,2,2,i is >2 and <7?"ffeaa8":"6a3a2a");}
        // The ring on top. Here the line is tied.
        c.Tube(DiveBrass,hx0-3,hy-16,1.6f,hx0-3,hy-21,1.6f,hx0+3,hy-21,1.6f,hx0+3,hy-16,1.6f);
        for(int i=0;i<3;i++)c.Tube("4a4a50 8a8e8c c0ccc4 e8f4ea ffffff",hx0-3,hy-19-i*1.8f,1.2f,hx0+3,hy-20-i*1.8f,1.2f);
        // A strand of weed over the shoulder.
        c.Tube("0f2a24 1c4a38 2f7048 5a9c5c a4d084",(t,k)=>(int)(t*12)%2==0?-1:0,hx0-10,hy+4,2.2f,chest.X-14,chest.Y-6,2.8f,chest.X-15+s*2,chest.Y+12,2.2f,chest.X-12+s*4,chest.Y+26,1);
    }
    internal static void SeaChair(Clay c,int way)
    {
        const string wood="22161c 4f3024 85553a bd8654 e8c488";
        if(way==0){
            // Seen from behind: it faces the deep.
            foreach(int d in new[]{-1,1}){c.Tube(wood,d*8,-14,1.8f,d*8,-31,1.7f);c.Tube(wood,d*7,-15,1.5f,d*7,-4,1.5f);}
            c.Plate(wood,2,-9,-15,9,-15,10,-10,-10,-10);
            foreach(int d in new[]{-1,1})c.Tube(wood,d*9,-9,1.9f,d*9.4f,0,1.8f);
            for(int i=-1;i<=1;i++)c.Tube(wood,i*4.4f,-29,1.2f,i*4.4f,-15,1.2f);
            c.Plate(wood,3,-10,-34,10,-34,10,-28,-10,-28);c.Plate(TineGold,3,-4,-33,4,-33,4,-29,-4,-29);c.Line(-2,-31,2,-31,"6a3a2a");
        }else{
            foreach(int d in new[]{-1,1})c.Tube(wood,d*8,-10,1.7f,d*8.4f,0,1.7f);
            c.Tube(wood,-8,-10,1.9f,-10,-32,1.7f);c.Tube(wood,-2,-13,1.7f,-4,-34,1.6f);
            c.Plate(wood,3,-10,-13,7,-15,10,-10,-8,-8);c.Plate(wood,2,-11,-33,-4,-36,-3,-30,-10,-26);
            c.Tube("0f2a24 1c4a38 2f7048 5a9c5c a4d084",6,-12,1.8f,8,-6,1.6f,7,-1,1);
        }
        c.Dot(5,-9,2,2,"d2cab0");c.Dot(-8,-5,2,2,"d2cab0");
    }
}

public partial class Room
{
    /// <summary>The north wall of the court is gone. Behind it the sea has no water, only fog.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    static void AnchorCourt(Brush b)
    {
        const int L=Arena.Left,T=Arena.Top,R=Arena.Right;
        var random=new Random(208);
        bool Gap(int x,int y)
        {
            float jag=MathF.Sin(y*.31f)*5+MathF.Sin(y*.77f+1)*3+(y+45)/9*3%7;
            return x>38+jag && x<442-jag && y<T;
        }
        // Fog in slow layers. Far away stand things that could be masts, and could be legs.
        string[] fog={"0b1820","122831","1b3b44","2a5358","437472","6c9a90","a2c6b4"};
        Parallel.For(View.Top,T,[MethodImpl(MethodImplOptions.AggressiveOptimization)] (y)=>{for(int x=30;x<450;x++){
            if(!Gap(x,y))continue;
            float h=(y+45)/56f,n=MathF.Sin(x*.021f+MathF.Sin(y*.11f)*1.5f)+MathF.Sin(x*.043f-y*.09f+2)*.6f;
            float light=.4f+h*3.6f+n*.55f+(((x&1)*2+(y&1)*3)&3)*.25f-.37f;
            b.Box(x,y,1,1,fog[Math.Clamp((int)light,0,6)]);
        }});
        void Leg(float x,float w,float bend,string hex,string lit){for(int y=View.Top;y<T-3;y++){float t=(y+45)/52f,c=x+bend*MathF.Sin(t*2.4f)*12;int r=(int)(w*(1.2f-t*.7f));b.Box((int)c-r,y,2*r+1,1,hex);if((y&1)==0)b.Box((int)c-r,y,1,1,lit);}}
        Leg(78,5,.6f,"1b3b44","2a5358");Leg(101,4,-.5f,"1f444b","2a5358");Leg(392,6,-.7f,"1b3b44","2a5358");Leg(414,3,.5f,"24494f","2a5358");Leg(168,2,.4f,"2a5358","437472");
        // The ground outside: sand, and a row of sunken window lights that leads to the deep.
        for(int y=T-7;y<T;y++)for(int x=40;x<440;x++)if(Gap(x,y) && y>T-6+MathF.Sin(x*.07f)*1.8f)b.Box(x,y,1,1,(x+y&1)==0?"7fa898":"5d877e");
        foreach(var (x,y) in new[]{(196,2),(217,-1),(232,-3)}){b.Box(x-2,y,5,2,"2a4a48");b.Box(x-1,y,3,1,"ffd98a");}
        // What is left of the wall: courses of stone with a lit break.
        for(int y=View.Top;y<T;y++)for(int side=0;side<2;side++)for(int k=0;k<9;k++){
            int x=0;
            for(int u=30;u<66;u++){x=side==0?u:480-u;if(Gap(x,y))break;}
            int w=side==0?x-1-k:x+1+k;
            string ink=k==0?side==0?"0b1820":"b7d8cc":k<3?side==0?"3f6a6c":"7ba39c":k<5?"2e4f56":"";
            if(ink!="" && !(((y+45)%13==0)&&k>0))b.Box(w,y,1,1,ink);
        }
        for(int i=0;i<34;i++){int side=random.Next(2),x=side==0?random.Next(30,92):random.Next(388,448),y=T+random.Next(-4,12),w=random.Next(3,11);b.Box(x,y+3,w+1,2,"0e1c24");b.Box(x,y,w,4,i%3==0?"3b626a":"4d7b7f");b.Box(x,y,w,1,"8ab4a6");}
        // The floor: old slabs under sand and a hand of clear water.
        string[] slab={"0f1f28","18323a","214349","2d575a","44756f","6f9c8c","a4c4a8"};
        Parallel.For(T,Arena.Bottom,[MethodImpl(MethodImplOptions.AggressiveOptimization)] (y)=>{for(int x=L;x<R;x++){
            int row=(y-T)/17,v=(y-T)%17,off=row*67%53,u=(x+80+off)%53,tile=(x+80+off)/53;
            float n=MathF.Sin(x*.031f+MathF.Sin(y*.05f+1)*2)+MathF.Sin(y*.057f-x*.013f+MathF.Sin(x*.04f)*1.4f)*.8f;
            float d=(x-240)*(x-240)/60000f+(y-150)*(y-150)/16000f;
            float light=1.9f+((row*5+tile*7)%5-2)*.12f+Math.Max(0,1-d)*1.05f-(d>1?(d-1)*.8f:0)+(((x&1)*2+(y&1)*3)&3)*.25f-.37f;
            // The sand lies in drifts along the walls. The middle is swept clean.
            float deep=MathF.Pow(MathF.Max(MathF.Abs(x-240)/262f,MathF.Abs(y-146)/140f),3)*1.25f+n*.2f+MathF.Sin(x*.11f+y*.07f)*.05f-.62f;
            bool sand=deep>0;
            if(sand){light=1.6f+Math.Min(1.2f,deep*2.2f)+.5f*MathF.Sin(y*.8f+MathF.Sin(x*.05f)*3+x*.05f)+(((x&1)*2+(y&1)*3)&3)*.25f;if(deep<.05f)light-=1.2f;}
            else{if(v==0||u==0)light-=1.5f;else if(v==1||u==1)light+=.7f;if((x*13+y*7+row)%211<2)light-=1;}
            if(y<T+4)light-=1;
            // Pale sand has blown in, and the wind that turns has combed it both ways.
            string[] dune={"142a30","2a4444","45605a","66806f","93a888","c4cda4"};
            b.Box(x,y,1,1,sand?dune[Math.Clamp((int)light,0,5)]:slab[Math.Clamp((int)light,0,6)]);
            // Standing water shows the fog. Its edge is soft, and the joints go on under it.
            float wet=sand?-1:-1.12f-n+MathF.Sin(x*.21f+y*.33f)*.06f;
            if(wet>0){
                float glow=MathF.Sin(y*.7f+MathF.Sin(x*.045f)*2.4f)+MathF.Sin(x*.09f+y*.2f)*.5f;int d4=((x&1)*2+(y&1)*3)&3;
                b.Box(x,y,1,1,wet<.05f?(x+y&1)==0?"18323a":"2d575a":glow+d4*.2f>1.35f?"5f9a94":glow+d4*.25f>.5f?"2d6068":v==0||u==0?"183a44":"245058");
            }
        }});
        // The great anchor, lying where it fell, and its chain that goes out into the fog.
        for(int i=0;i<13;i++){float t=i/12f;int x=(int)(52+t*66+MathF.Sin(t*5)*8),y=(int)(44-t*46);b.Set(x,y,26,24,c=>{if(i%2==0){c.Ball(0,-4,6,4,Bestiary.DiveLead);c.Ball(0,-4,3,1.6f,"0f1f28 0f1f28 14282e 18323a 214349");}else c.Tube(Bestiary.DiveLead,-5,-4,2,5,-4,2);},6);}
        b.Set(34,86,110,96,c=>{
            const string iron="16161e 33343e 585b62 8c8f8c c8cab4";
            Func<float,float,int> rust=(t,k)=>(int)(t*31+k*3)%5==0?-1:0;
            c.Tube(iron,rust,-20,-66,4,0,-34,4.6f,14,-10,5.4f);
            c.Tube(iron,rust,-30,-50,3.4f,-8,-70,3.4f);c.Ball(-31,-49,4.4f,4.4f,iron);c.Ball(-7,-71,4.4f,4.4f,iron);
            c.Tube(iron,rust,-18,-6,3,-6,0,5,14,-8,6.4f,30,-24,5,33,-42,3);
            c.Plate(iron,3,-26,-14,-12,-12,-16,2,-25,0);c.Plate(iron,3,26,-50,40,-46,38,-34,30,-36);
            c.Tube(iron,-24,-72,2.4f,-30,-78,2.4f,-24,-84,2.4f,-17,-80,2.4f,-19,-72,2.4f);
            foreach(var (x,y,r) in new[]{(4f,-20f,2.6f),(8f,-16f,2f),(-14f,-56f,2.4f),(22f,-14f,2.2f),(-4f,-1f,2f)})c.Ball(x,y,r,r,"3a3a40 6d6a66 a29c8c d2cab0 fff8dc");
            c.Tube("0f2a24 1c4a38 2f7048 5a9c5c a4d084",-18,-62,2.6f,-22,-40,2.4f,-18,-26,1.2f);
        },34);
        // Weed, shells and small bones along the walls.
        for(int i=0;i<46;i++){
            int side=random.Next(4),x=side==0?random.Next(L+2,L+26):side==1?random.Next(R-26,R-4):random.Next(L+6,R-8),y=side<2?random.Next(T+6,Arena.Bottom-4):side==2?random.Next(T+4,T+20):random.Next(Arena.Bottom-18,Arena.Bottom-3);
            if(x>R-20 && y is >108 and <182)continue;
            if(i%3==0){for(int k=0;k<9;k++)b.Box(x+(int)(MathF.Sin(k*.8f+i)*2),y-k,k<6?2:1,1,k%2==0?"2f7048":"5a9c5c");}
            else if(i%3==1){b.Box(x,y+2,5,1,"0f1f28");b.Box(x,y,4,2,"d2cab0");b.Box(x+1,y,1,1,"fff8dc");b.Box(x+3,y+1,1,1,"a29c8c");}
            else{b.Box(x,y+1,3,1,"0f1f28");b.Box(x,y,2,1,"e8c0a8");}
        }
    }

    float watch,watchClock=-9;
    void DrawLancer(AbyssalLancer man)
    {
        bool gone=man.Beaten;float after=man.Past?99:man.After;
        var state=man.State;float p=man.Part;
        DeepFog(gone?after<5?1:.15f:man.Taut?1:state==AbyssalLancer.Do.Slack?.3f:.55f);
        foreach(var blow in man.Blows)MarkGround(blow);
        // Kitchen chairs. They face the deep, and all of them are empty.
        foreach(var chair in AbyssalLancer.Chairs){
            int way=chair.Y>220 && chair.X>240?1:0;
            Sorted(chair.Y,()=>{frame.Contact((int)chair.X,(int)chair.Y,11,4,.5f);Lay(Sculpt("chair"+way,50,50,42,1,c=>Bestiary.SeaChair(c,way)),42,(int)chair.X,(int)chair.Y);});
        }
        if(gone && after>3.4f)return;
        int beat=(int)(clock*2.6f)&7;
        var at=Shaken(man.Body);
        bool hurt=man.Body.Flash>.09f && !gone;
        float sag=0,tilt=Math.Clamp((visit.Feet.X-at.X)*man.Side/90f,-.5f,1)*.7f,lift=6+MathF.Sin(clock*1.7f)*2,pull=0;
        V near=new(24,-44),far=new(-23,-38);float? spear=-1.25f;bool behind=true;int light=1;
        var aim=(man.Goal-man.At)*new V(man.Side,1);float angle=MathF.Atan2(aim.Y,aim.X);
        switch(state){
            case AbyssalLancer.Do.Aim:
                // The points show the way of the thrust long before it comes.
                light=2;behind=false;spear=angle;near=new V(8,-46)-V.Normalize(aim+new V(.01f,0))*(6+10*Math.Min(1,p*1.6f));far=near+V.Normalize(aim+new V(.01f,0))*22;break;
            case AbyssalLancer.Do.Stab:
                light=2;behind=false;spear=angle;near=new V(8,-46)+V.Normalize(aim+new V(.01f,0))*(p<.4f?30:30-30*(p-.4f)/.6f);far=near-V.Normalize(aim+new V(.01f,0))*20;tilt=.6f;break;
            case AbyssalLancer.Do.Throw:
                light=2;behind=false;spear=angle;near=new V(14,-84)-V.Normalize(aim+new V(.01f,0))*(12*Math.Min(1,p*1.5f));far=new V(-6,-54)+V.Normalize(aim+new V(.01f,0))*14;break;
            case AbyssalLancer.Do.Stuck:
                spear=null;var to=(man.Spear-man.At)*new V(man.Side,1);var reach=V.Normalize(to+new V(.01f,0));near=new V(17,-62)+reach*new V(24,16)+new V(0,MathF.Sin(clock*5)*2);far=new V(-12,-58)+reach*new V(18,12);sag=.35f;break;
            case AbyssalLancer.Do.Empty:
                spear=null;sag=-.3f;lift=17+MathF.Sin(clock*2.4f)*3;pull=1;near=new(20+MathF.Sin(clock*2)*2,-34);far=new(-20-MathF.Sin(clock*2)*2,-34);tilt=.5f*MathF.Sin(clock*1.3f);break;
            case AbyssalLancer.Do.Tight:
                sag=-Math.Min(1,p*2);pull=1;lift=6+(p<.62f?MathF.Sin(clock*50)*1.2f:(p-.62f)/.38f*190);near=new(22,-40);far=new(-22,-40);spear=1.35f;light=2;break;
            case AbyssalLancer.Do.Gone:{
                // The shadow on the ground is his. He comes down with the points first.
                float warn=man.Blows.Find(b=>b.Kind=="drop")?.Progress ?? 1;
                pull=1;sag=-1;spear=MathF.PI/2;near=new(6,-34);far=new(-8,-46);light=2;at=man.Goal;lift=warn<.86f?400:(1-(warn-.86f)/.14f)*190;
                frame.Contact((int)at.X,(int)at.Y,(int)(8+warn*22),(int)(3+warn*8),.25f+warn*.4f);
                if(lift>220){LineUp(at+new V(0,-300),1);return;}
                break;}
            case AbyssalLancer.Do.Slack:
                sag=p<.12f?p/.12f:p>.88f?(1-p)/.12f:1;lift=2;light=p>.85f?1:0;near=new(25,-26);far=new(-22,-22);spear=.32f;behind=false;break;
        }
        if(gone){
            // The line takes him back. The trident stays behind, on the stone.
            pull=1;light=0;spear=null;near=new(17,-30);far=new(-17,-30);sag=after<.7f?1-after/.7f:-1;tilt=.8f;
            lift=after<.9f?2:2+MathF.Pow(after-.9f,2)*46+MathF.Sin(clock*40)*1;
        }
        // Quantize the pose, so that each one is baked once.
        float q(float v,float by)=>MathF.Round(v*by)/by;
        near=new(q(near.X,.5f),q(near.Y,.5f));far=new(q(far.X,.5f),q(far.Y,.5f));sag=q(sag,4);tilt=q(tilt,4);
        if(spear is float turn)spear=q(turn,32/MathF.Tau);
        var model=Sculpt($"diver{near}{far}{sag}{tilt}{spear}{behind}{light}",beat,240,220,160,man.Side,(c,k)=>Bestiary.Diver(c,k,sag,tilt,near,far,spear,behind,light));
        int x=(int)MathF.Round(at.X),y=(int)MathF.Round(at.Y);
        Sorted(at.Y,()=>{
            if(state!=AbyssalLancer.Do.Gone)frame.Contact(x,y,(int)Math.Max(6,24-lift*.1f),(int)Math.Max(2,8-lift*.04f),Math.Clamp(.55f-lift*.002f,.15f,.55f));
            float low=sag>0?sag*13:0;
            LineUp(new(x+man.Side*(MathF.Sin(beat*MathF.PI/4)*.8f+(sag>0?sag*5:0)+tilt*8),y-lift-112+low*1.2f),pull);
            Lay(model,160,x,(int)(y-lift),hurt);
            // Water runs from the suit.
            for(int i=0;i<5;i++){float t=(clock*.9f+i*.23f)%1;Box(x-16+i*8,(int)(y-lift-24+t*(24+lift)),1,2,"7fc4bc");}
        });
        if(state==AbyssalLancer.Do.Stuck)Planted(man.Spear);
        if(state==AbyssalLancer.Do.Empty && p<.12f){
            // The hook takes it, and it lies far away for a while.
            float t=p/.12f;var way=V.Lerp(man.Spear,visit.Feet+new V(0,4),t);Streak(visit.Feet.X,visit.Feet.Y-16,way.X,way.Y-20,1,"d8c090");Lay(Sculpt("tines-fly"+(int)(t*8),180,180,90,1,c=>Bestiary.Tines(c,t*8)),90,(int)way.X,(int)way.Y-24);
        }
        if(state==AbyssalLancer.Do.Throw && p>.96f || state==AbyssalLancer.Do.Stuck && man.T<.08f){var d=V.Normalize(man.Goal-man.At);for(int i=-1;i<=1;i++)Streak(man.At.X+d.X*20-d.Y*i*5,man.At.Y-40+d.Y*20+d.X*i*5,man.Goal.X-d.Y*i*5,man.Goal.Y-18+d.X*i*5,1,i==0?"ffffff":"bfe8dc");}
        foreach(var blow in man.Blows)if(blow.Landed && blow.Age<.28f){
            float t=blow.Age/.28f;
            if(blow.Kind=="drop")nearer.Add(()=>{for(int i=0;i<42;i++){float a=i*MathF.Tau/42,r=AbyssalLancer.DropSize*(.6f+t*.6f);Box((int)(blow.At.X+MathF.Cos(a)*r),(int)(blow.At.Y+MathF.Sin(a)*r*.6f-MathF.Sin(t*MathF.PI)*(8+i*5%12)),2,3,i%3==0?"ffffff":"8ed4c8");}});
            else if(blow.Kind=="thrust"){var way=V.Normalize(blow.To-blow.At);for(int i=-2;i<=2;i++)Streak(blow.At.X+way.X*(40+t*30)-way.Y*i*6,blow.At.Y-10+way.Y*(40+t*30)+way.X*i*6,blow.To.X-way.Y*i*(6-t*3),blow.To.Y-6+way.X*i*(6-t*3),i==0?2:1,i==0?"ffffff":"bfe8dc");}
        }
        if(state is AbyssalLancer.Do.Slack && !gone)Stars(at.X+man.Side*6,at.Y-106);

        void LineUp(V from,float tight)
        {
            // One thread, up into the fog. Nobody sees who holds it.
            V last=from;float end=View.Top-4;
            for(int i=1;i<=26;i++){
                float t=i/26f,bend=(1-tight)*MathF.Sin(t*MathF.PI)*(16+6*MathF.Sin(clock*1.1f))+MathF.Sin(t*9+clock*2)*(1-tight)*2+(tight>.5f?MathF.Sin(clock*70+i)*.7f:0);
                var next=new V(from.X+bend,from.Y+(end-from.Y)*t);
                if(from.Y>end){Streak(last.X+1,last.Y,next.X+1,next.Y,1,"16323a");Streak(last.X,last.Y,next.X,next.Y,1,tight>.5f && (i+(int)(clock*30))%7==0?"ffffff":"cfe6da");}
                last=next;
            }
        }
        void Planted(V spot)
        {
            if(spot==default)return;
            Sorted(spot.Y,()=>{
                frame.Contact((int)spot.X,(int)spot.Y,9,4,.5f);
                float hum=man.State==AbyssalLancer.Do.Stuck && man.T<.5f?MathF.Sin(clock*60)*.06f:0;
                // The points are deep in the stone.
                var tines=Sculpt($"tines{(int)(hum*50)}",180,180,90,1,c=>Bestiary.Tines(c,MathF.PI/2-.18f+hum)).Body;
                frame.BlendRect(tines,new(0,0,180,148),new((int)spot.X-99,(int)spot.Y-146));
                Box((int)spot.X-8,(int)spot.Y-2,17,1,"0f1f28");Box((int)spot.X-6,(int)spot.Y,12,2,"2d575a");Box((int)spot.X-10,(int)spot.Y-3,3,2,"6f9c8c");Box((int)spot.X+7,(int)spot.Y-3,4,2,"6f9c8c");
            });
        }
    }
    /// <summary>The fog moves in front of the deep. Now and then it is open for a moment, and something looks in.</summary>
    [Ready,MethodImpl(MethodImplOptions.AggressiveOptimization)]
    void DeepFog(float open)
    {
        // A picture starts with the eye where it should be. In play it opens slowly.
        watch=Math.Abs(clock-watchClock)>.5f?open:watch+Math.Clamp(open-watch,-.02f,.02f);
        watchClock=clock;
        if(courtJag==null){
            var jags=new float[Arena.Top-View.Top];
            for(int i=0;i<jags.Length;i++){int y=i+View.Top;jags[i]=MathF.Sin(y*.31f)*5+MathF.Sin(y*.77f+1)*3+(y+45)/9*3%7;}
            courtJag=jags;
        }
        static bool Hole(int x,int y){float jag=courtJag[y-View.Top];return x>40+jag && x<440-jag;}
        uint wool=Canvas.Bits("8fb8aa"),lash=Canvas.Bits("060d12"),brow=Canvas.Bits("10232b"),dim=Canvas.Bits("0b1820"),floor=Canvas.Bits("a2c6b4");
        const int ex=334,ey=-21;
        float blink=clock%7.3f is var b0 && b0<.24f?MathF.Abs(b0/.12f-1):1,lid=Math.Clamp((watch-.2f)*1.5f,0,1)*blink*13;
        float look=Math.Clamp((visit.Feet.X-ex)/200f,-1,1)*24;
        for(int y=ey-24;y<=ey+24;y++)for(int x=ex-84;x<=ex+84;x++){
            if(y>=Arena.Top-6 || !Hole(x,y))continue;
            float u=(x-ex)/62f,v=y-ey-MathF.Abs(u)*1.5f,half=lid*MathF.Sqrt(Math.Max(0,1-u*u)),skin=(x-ex)*(x-ex)/7000f+(y-ey)*(y-ey)/560f;
            int d=((x&1)*2+(y&1)*3)&3;
            if(MathF.Abs(v)>half){if(skin<1 && d*.25f<1.1f-skin)frame.Tint(x,y,MathF.Abs(v)<half+2.5f?lash:brow,Canvas.Weight(MathF.Abs(v)<half+2.5f?.9f:.62f));continue;}
            float p=(x-ex-look)/(3+lid*.12f),r=MathF.Sqrt((x-ex-look)*(x-ex-look)/520f+v*v/190f);
            string ink=MathF.Abs(p)<1-MathF.Abs(v)/Math.Max(1,half)*.5f?"05080c":r<.5f+d*.05f?"fff2b0":r<.8f+d*.06f?"e8bc58":r<1.05f+d*.05f?"a8823e":"5c6a50";
            frame.FillRect(x,y,1,1,Canvas.Bits(ink));
            if(v<-half+3)frame.Tint(x,y,dim,Canvas.Weight(.5f));
        }
        if(lid>4)frame.Glow(ex,ey,90,30,Canvas.Ink("e8d890"),.12f*watch);
        Vector<float> F(float v)=>new(v);
        bool Close(Vector<float> a,float b)=>Vector.LessThanAny(Vector.Abs(a-F(b)),F(3e-6f));
        Vector<uint> thick=new((uint)Canvas.Weight(.42f)),thin=new((uint)Canvas.Weight(.24f)),veil=new(wool);
        uint[] to=frame.Pixels;
        for(int y=View.Top;y<Arena.Top;y++){
            float jag=courtJag[y-View.Top],sway=MathF.Sin(y*.12f+clock*.2f)*1.3f;
            int row=(y-View.Top)*View.Width-View.Left;
            for(int x=44;x<436;x+=Vector<float>.Count){
                var u=F(x)+Wave.Steps;
                var inside=Vector.GreaterThan(u,F(40+jag))&Vector.LessThan(u,F(440-jag))&Vector.LessThan(u,F(436));
                if(inside==Vector<int>.Zero)continue;
                Vector<float> one=u*.027f+F(clock*.35f)+F(sway),two=u*.011f-F(clock*.22f)+F(y*.07f);
                // The pattern repeats every two pixels.
                var grain=Vector.ConditionalSelect(Vector.Equals(Vector.ConvertToInt32(u)&Vector<int>.One,Vector<int>.Zero),F(((y&1)*3&3)*.16f),F((2+(y&1)*3&3)*.16f));
                var n=Wave.Near(one)+Wave.Near(two)*.9f;
                if(Close(n,1.2f)||Close(n+grain,.75f))n=Wave.Exact(one)+Wave.Exact(two)*.9f;
                var seen=Vector.AsVectorUInt32(inside&Vector.GreaterThan(n+grain,F(.75f)));
                if(seen==Vector<uint>.Zero)continue;
                var under=new Vector<uint>(to,row+x);
                Canvas.Mix(under,veil,Vector.ConditionalSelect(Vector.AsVectorUInt32(Vector.GreaterThan(n,F(1.2f))),thick,thin)&seen).CopyTo(to,row+x);
            }
        }
        // A little of it comes in over the floor.
        for(int i=0;i<5;i++){float t=(clock*.03f+i*.21f)%1;Mist((int)(-40+t*560),Arena.Top+8+i*13%26,60,7);}
        [Ready,System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
        void Mist(int x,int y,int w,int h)
        {
            int weight=Canvas.Weight(.13f);
            for(int k=-w;k<=w;k++){
                if(x+k<=Arena.Left || x+k>=Arena.Right)continue;
                float edge=1-.3f*MathF.Sin(k*.1f+clock);
                for(int j=-h;j<=h;j++)if(k*k/(float)(w*w)+j*j/(float)(h*h)<edge && (k+j&1)==0 && y+j>=Arena.Top)frame.Tint(x+k,y+j,floor,weight);
            }
        }
    }
    // How far the broken wall reaches in on each row.
    static float[] courtJag;
}
