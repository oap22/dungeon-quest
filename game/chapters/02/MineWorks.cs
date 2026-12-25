using System;

// Machines and floors of the Sunken Foundry, and what moves in the halls of the Weald.
internal sealed partial class RiverPaint
{
    /// <summary>The gears of the Copper Press: place, size, teeth and way of turning. Those that touch turn against each other.</summary>
    internal static readonly (int X,int Y,int R,int Teeth,int Way)[] PressGears={
        (50,T-20,12,0,1),(115,T-18,17,16,1),(141,T-11,9,8,-1),(430,T-20,12,0,-1),(365,T-18,17,16,-1),(339,T-11,9,8,1)};
    // An iron bracket and an axle block carry each wheel. The wheel itself is drawn live.
    void Mount(int x,int y,int r,bool rope)
    {
        for(int j=-r;j<=r;j++){int w=(int)Math.Sqrt(r*r-j*j)+2;Dusk(x+5-w,y+6+j,w*2,1,.42);}
        if(rope){Rect(x-r,Crown,3,y-Crown,Ink);Rect(x-r+1,Crown,1,y-Crown,0xa58c66);Rect(x+r-2,Crown,3,y-Crown,Ink);Rect(x+r-1,Crown,1,y-Crown,0x84694c);}
        Rect(x-r-4,y-4,r*2+9,9,Ink);Rect(x-r-3,y-3,r*2+7,7,0x474250);Rect(x-r-3,y-3,r*2+7,1,0x8a8492);Rect(x-r-3,y+3,r*2+7,1,0x2f2a36);
        foreach(int a in new[]{x-r-2,x+r+1}){Rect(a,y-1,2,3,0x1b161e);Rect(a,y-1,1,1,0xa8a2ac);}
    }
    // Flat things on the floor. All of them are low in contrast and none has a height.
    void MineFloor(string room)
    {
        switch(room){
            case "Mine Lift":{
                const int c=0x54433f;
                // Rails let into the boards, from the cart to the north side.
                (int X,int Y) Track(float t){
                    if(t<.62f)return(418,(int)(T+39+t/.62f*150));
                    double a=(t-.62f)/.38f*Math.PI/2;
                    return((int)(456-38*Math.Cos(a)),(int)(T+189+30*Math.Sin(a)));
                }
                for(int i=0;i<=26;i++){
                    float t=i/26f;var (x,y)=Track(t);var (u,v)=Track(Math.Min(1,t+.02f));bool up=Math.Abs(v-y)>=Math.Abs(u-x);
                    if(up){Rect(x-10,y,22,5,Shade(c,-26));Rect(x-10,y,22,1,Shade(c,6));}else{Rect(x,y-10,5,22,Shade(c,-26));Rect(x,y-10,1,22,Shade(c,6));}
                }
                foreach(int d in new[]{-7,7})for(int i=0;i<=420;i++){
                    float t=i/420f;var (x,y)=Track(t);
                    double a=t<.62f?0:(t-.62f)/.38f*Math.PI/2;
                    int u=x+(int)Math.Round(d*Math.Cos(a)),v=y-(int)Math.Round(d*Math.Sin(a));
                    Rect(u,v,2,2,0x3a3640);Rect(u,v,1,1,0x7d7882);
                }
                // The platform of the lift lies level with the floor. Its boards run the other way.
                int x0=188,y0=112,w=104,h=70;
                Rect(x0-1,y0-1,w+2,h+2,Shade(c,-84));Rect(x0,y0,w,h,0x4a4550);
                Rect(x0,y0,w,1,0x7a7480);Rect(x0,y0,1,h,0x6a6470);Rect(x0+w-1,y0,1,h,0x302b36);Rect(x0,y0+h-1,w,1,0x302b36);
                Rect(x0+4,y0+4,w-8,h-8,Shade(c,-84));
                for(int i=0;i<12;i++){int a=x0+5+i*8,t=Shade(c,Math.Abs(i*37%13)-3);Rect(a,y0+5,7,h-10,t);Rect(a,y0+5,1,h-10,Shade(t,14));Rect(a+6,y0+5,1,h-10,Shade(t,-14));Rect(a+3,y0+12+i*17%37,1,13,Shade(t,-10));}
                foreach(int b in new[]{y0+21,y0+h-26}){Rect(x0+4,b,w-8,5,0x3f3a45);Rect(x0+4,b,w-8,1,0x676170);for(int i=0;i<6;i++)Rect(x0+12+i*16,b+2,2,1,0x807a88);}
                foreach(int a in new[]{x0+3,x0+w-10})foreach(int b in new[]{y0+3,y0+h-10}){Rect(a,b,7,7,0x2b2630);Rect(a+1,b+1,5,5,0x5b5562);Rect(a+2,b+2,2,2,0x8d8794);}
                break;}
            case "Survey Office":{
                // Chalk lines of an old survey, half worn away by boots.
                // The traces stay close to the walls and to the colour of the boards. Long pale lines in the middle would look like a warning.
                static bool Bare(int u,int v)=>u is >L+76 and <R-76 && v is >T+76 and <B-64;
                void Chalk(int x,int y,int a,int b,int q){
                    int n=Math.Max(Math.Abs(a-x),Math.Abs(b-y));
                    for(int i=0;i<=n;i++){int u=x+(a-x)*i/n,v=y+(b-y)*i/n;if(Lattice(u/5,v/5+q)<-.1f || Bare(u,v))continue;Rect(u,v,1,1,0x6b5d56);}
                }
                for(int x=72;x<440;x+=56)Chalk(x,T+42,x,B-34,1);
                for(int y=T+66;y<B-34;y+=44)Chalk(L+38,y,R-38,y,2);
                for(int x=72;x<440;x+=56)for(int y=T+66;y<B-34;y+=44)if((x/56+y/44)%3!=0 && !Bare(x,y)){Rect(x-3,y,7,1,0x776a61);Rect(x,y-3,1,7,0x776a61);}
                // One gallery is traced as a crooked line with its bearings.
                (int X,int Y)[] way={(94,204),(128,176),(150,190),(184,206),(300,206),(338,170),(372,182),(398,118)};
                for(int i=0;i+1<way.Length;i++){Chalk(way[i].X,way[i].Y,way[i+1].X,way[i+1].Y,3);Chalk(way[i].X,way[i].Y+1,way[i+1].X,way[i+1].Y+1,4);}
                foreach(var (x,y) in way)if(!Bare(x,y)){Rect(x-2,y-2,5,1,0x71635b);Rect(x-2,y+2,5,1,0x71635b);Rect(x-2,y-2,1,5,0x71635b);Rect(x+2,y-2,1,5,0x71635b);}
                // Torn paper by the desks.
                foreach(var (x,y,w) in new[]{(22,T+36,8),(38,T+45,6),(12,T+48,7),(436,T+37,8),(452,T+47,6),(426,T+50,7),(58,T+60,5)}){Rect(x+1,y+2,w,4,Shade(0x54433f,-50));Rect(x,y,w,5,0x9a8f7c);Rect(x,y,w-2,1,0xb8ac94);Rect(x+w-2,y,2,2,0x7a705f);Rect(x+1,y+2,w-4,1,0x6f665a);}
                break;}
            case "Lower Smelter":
                foreach(int x in Bays){
                    // Soot fans out from the grate. Dead slag has dripped and set.
                    for(int j=0;j<34;j++)for(int i=-14-j*2/3;i<=14+j*2/3;i++){float n=Lattice((x+i)/5,j/3+7);if(n>j/22f-.75f)Dim(x+i,T+2+j,j<14?.42:.25);}
                    for(int i=0;i<8;i++){int a=x-20+Next(44),b=T+12+Next(26),w=3+Next(5);Rect(a,b+1,w+1,3,0x1c161e);Rect(a,b,w,3,0x4a434e);Rect(a,b,w-1,1,0x7c7480);}
                }
                break;
            case "Copper Press":
                // The stamp has bitten round marks into the ground on both sides.
                foreach(var (x,y) in new[]{(46,T+62),(82,T+76),(52,B-54),(90,B-62),(434,T+60),(398,T+78),(428,B-56),(390,B-60)}){
                    // Shallow rings: one thin dark edge toward the light, one lit edge away from it, and floor between.
                    Disc(x+1,y+1,15,9,0x5a3a42);Disc(x,y,15,9,0x2e1a24);Disc(x+1,y+1,14,8,0x3b232c);
                    Disc(x+1,y+1,9,5,0x4c3039);Disc(x,y,9,5,0x331e28);Disc(x+1,y+1,8,4,0x3f262f);
                }
                for(int i=0;i<54;i++){
                    int a=i%2==0?L+16+Next(96):R-112+Next(96),b=T+36+Next(B-T-66),w=3+Next(5);
                    if(Math.Abs(b-146)<22)continue;
                    Rect(a+1,b+1,w,2,0x1f141b);if(i%3==0){Rect(a,b,w,1,0x8a5a48);Rect(a+w-1,b-1,1,2,0x8a5a48);}else{Rect(a,b,w,2,0x70483e);Rect(a,b,w-1,1,0x94644e);}
                }
                break;
            case "The Anvil":
                // Grey scale has sprung from the hammer. It lies thickest near the blocks.
                foreach(int x in new[]{87,394})for(int i=0;i<70;i++){double a=Next(628)/100.0,r=10+Next(10)*Next(8);int u=x+(int)(Math.Cos(a)*r),v=T+26+(int)(Math.Abs(Math.Sin(a))*r*.7);if(u<L+3 || u>R-5)continue;Rect(u,v+1,2,1,0x1f141b);Rect(u,v,i%4==0?3:2,1,i%3==0?0x857d8c:0x5d5663);}
                break;
        }
    }
    /// <summary>Ground like the roof of a mouth: soft wet folds that bend around a calm middle.</summary>
    void Palate(int c)
    {
        // The colour of the wall, sunk into shade. Broad flat stains keep the skin from looking like boards.
        int skin=Shade(Blend(c,0x5e2a35,.62),-22),mid=Shade(Blend(c,0x74323d,.6),-19),under=Blend(skin,0x24121f,.42);
        for(int y=T;y<=B;y++)for(int x=L;x<=R;x++){
            float n=Noise(x*.7f,y*1.1f,41);
            Pix(x,y,Shade(skin,n>.34f?5:n<-.36f?-7:0));
        }
        for(int row=-3;row<18;row++)for(int x=L-Next(80);x<R;){
            int len=46+Next(76),shift=Next(5)-2,rank=Next(3),gap=12+Next(42),from=x;
            x+=len+gap;
            float middle=(from+len/2f-240)/240f;
            int at=T+row*16+shift+(int)((145-T-row*16)*middle*middle*.36f);
            // The fight has the middle to itself. Only a few faint folds cross it.
            bool calm=Math.Abs(from+len/2-240)<116 && Math.Abs(at-T-(B-T)/2)<64;
            if(calm && (row+from/40)%3!=0)continue;
            int high=rank==0?4:5;
            int Back(int i){float u=(from+i-240)/240f;return T+row*16+shift+(int)((145-T-row*16)*u*u*.36f+1.2f*MathF.Sin(i*.08f+from));}
            // A fold ends in the room. Before the wall it sinks back into the skin.
            int stop=6+((row*5+from/9)%5+5)%5,first=0,last=len-1;
            bool Room(int i)=>from+i>=L+stop && from+i<=R-stop && Back(i)>=T+6 && Back(i)+high+2<=B-stop+2;
            while(first<=last && !Room(first))first++;
            while(last>=first && !Room(last))last--;
            if(last-first<12)continue;
            for(int i=first;i<=last;i++){
                int a=from+i,y=Back(i);
                if(!Room(i))continue;
                // Round ends, a lit back, and a dark plum edge below.
                int near=Math.Min(i-first,last-i),cut=near<1?2:near<3?1:0;
                for(int j=cut;j<high+2-cut;j++){
                    int b=y+j;
                    if(b<T || b>B)continue;
                    bool low=j>=high-cut;
                    int tone=low?under:j==cut && near>3?Shade(mid,calm?4:12):Shade(mid,j>=high-1-cut?-12:0);
                    Pix(a,b,calm?Blend(skin,tone,.5):tone);
                }
                // A wet spot sits on the back of some folds.
                if(!calm && rank==2 && i>len/4 && i<len/4+7)Pix(a,y+1,Shade(mid,24));
            }
        }
    }
}

public partial class Room
{
    // The fittings are part of the baked hall. Fire, water, wheels and small lights move.
    void RiverMotion(bool wood)
    {
        BodyMotion();
        var hall=visit.Chamber;
        bool done=visit.Has(hall.Object);
        switch(hall.Name){
            case "The Anvil":foreach(int x in new[]{43,437})HearthFire(x,"8e2f22","e8622c","ffb46a","4a1a1c");break;
            case "Lower Smelter":
                foreach(int x in new[]{43,125,355,437})if(done)HearthWater(x);else HearthFire(x,"8e2f22","e8622c","ffb46a","4a1a1c");
                MeltChannels(done);
                break;
            case "Mine Lift":
                for(int i=0;i<4;i++){
                    int x=new[]{43,125,355,437}[i],way=i%2==0?1:-1;
                    Wheel(x,Arena.Top-18,17,0,clock*.4f*way,true);
                    // The lay of the rope creeps up on one side and down on the other.
                    for(int y=Arena.Top-41;y<Arena.Top-19;y++){int s=(int)(clock*5);if(Godot.Mathf.PosMod(y+s*way,4)==0)Box(x-16,y,1,1,"d8c49c");if(Godot.Mathf.PosMod(y-s*way,4)==0)Box(x+16,y,1,1,"b39a74");}
                }
                break;
            case "Copper Press":
                foreach(var (x,y,r,teeth,way) in RiverPaint.PressGears){float turn=done?clock*(teeth==8?.8f:teeth==16?.4f:.55f)*way:0;Wheel(x,y,r,teeth,turn+(teeth==8?.2f:0));}
                break;
            case "Obsidian Bridge":
                foreach(int x in new[]{43,125,355,437}){
                    int slide=done?(int)(clock*6)%8:0;
                    foreach(int d in new[]{-13,12})for(int y=Arena.Top-46+(d<0?slide:8-slide);y<Arena.Top-(d<0?4:12);y+=4){if(y<Arena.Top-41)continue;bool flat=(y-slide*(d<0?1:-1))/4%2==0;Box(x+d-1,y,flat?4:3,4,"100b18");Box(x+d,y,flat?2:1,3,d<0?"9a92a8":"6f6880");}
                    Wheel(x,Arena.Top-19,13,0,done?clock*.45f:.3f);
                }
                break;
        }
        if(done && hall.Object=="Water release"){
            for(int i=0;i<24;i++){
                int x=i%2==0?Arena.Left+6:Arena.Right-9;
                int y=(i*11+(int)(clock*43))%98;
                Box(x+i*7%4,y<50?y+36:y+146,2,4,"b9f0ea");
            }
        }
        if(wood)SanctumLife();
        for(int i=0;i<18;i++){
            int x=(i%2==0?Arena.Left+8:Arena.Right-46)+i*31%38,y=246-(int)(clock*14+i*37)%212;
            Box(x,y,1,2,wood?"90ae6f":"d88449");
        }
    }
    /// <summary>Eight pictures a second, so the fire leaps instead of sliding.</summary>
    void HearthFire(int x,string edge,string body,string core,string ember)
    {
        const int floor=Arena.Top;
        int step=(int)(clock*8)+x;
        Box(x-15,floor-27,30,25,"1d0f18");Box(x-15,floor-27,2,25,"120910");
        HearthFlame.Draw(x,floor-2,step&3,(a,b,w,h,c)=>Box(a,b,w,h,c switch{0=>edge,1=>body,2=>core,_=>ember}));
        for(int i=0;i<2;i++){float t=(clock*.9f+i*.5f+x*.13f)%1;Box(x-8+(int)(i*13+4*MathF.Sin(clock*4+i)),floor-12-(int)(t*13),1,1,t<.5f?core:body);}
        for(int i=-12;i<=12;i+=6){Box(x+i,floor-13,2,11,"231821");Box(x+i,floor-13,1,11,"4a2a2c");}
        frame.Glow(x,floor+2,40,22,Canvas.Ink("ff7a3c"),.07f+.05f*(step*7%4)/3f);
    }
    void HearthWater(int x)
    {
        const int floor=Arena.Top;
        Box(x-3,floor-27,6,14,"3f8698");Box(x-2,floor-27,2,14,"8fd3dc");
        for(int i=0;i<3;i++){int y=(int)(clock*17+i*5)%14;Box(x-3+i*2,floor-27+y,2,Math.Min(3,14-y),"e4fbf6");}
        Box(x-15,floor-12,30,10,"2f6474");
        for(int i=0;i<3;i++){float t=(clock*.7f+i/3f)%1;int w=3+(int)(11*t);string ink=t<.5f?"b9ece8":"5aa4b2";Box(x-w,floor-12+(int)(t*8),3,1,ink);Box(x+w-3,floor-12+(int)(t*8),3,1,ink);}
        int foam=(int)(clock*6)%2;
        Box(x-7+foam,floor-14,14,2,"d8f6f0");
        for(int i=-12;i<=12;i+=6)Box(x+i,floor-13,2,11,"231821");
    }
    void MeltChannels(bool cool)
    {
        foreach(int x in new[]{Arena.Left+3,Arena.Right-11})foreach(var (a,b) in new[]{(Arena.Top+22,92),(192,Arena.Bottom-34)}){
            int length=b-a-4,slide=(int)(clock*(cool?16:4));
            Box(x+1,a+2,6,length,cool?"4a93a8":"e0622a");
            if(cool){for(int i=0;i<length/9;i++){int y=(i*9+slide)%length;Box(x+2+i%3,a+2+y,1,Math.Min(5,length-y),"b9ece8");}continue;}
            for(int i=0,n=length/9+1;i<n;i++){
                // A slab of crust with a hot seam before and behind it.
                int y=(i*9+slide)%(n*9)-6,from=Math.Max(0,y),to=Math.Min(length,y+6+i%2);
                if(to<=from)continue;
                Box(x+1+i%2,a+2+from,5,to-from,"5f261f");Box(x+1+i%2,a+2+from,5,1,"8e3a26");
                if(y+8<length && y+7>=0)Box(x+2,a+2+y+7,4,1,"ffc06a");
            }
        }
    }
    static readonly System.Collections.Generic.Dictionary<(int R,int Teeth,bool Rope,int Step),Canvas> wheels=new();
    // Half a turn has sixteen steps and then looks the same again. Each step is painted once.
    void Wheel(int x,int y,int r,int teeth,float turn,bool rope=false)
    {
        int step=Godot.Mathf.PosMod((int)MathF.Round(turn*16/MathF.PI),16);
        if(!wheels.TryGetValue((r,teeth,rope,step),out var art)){
            var brush=new Brush(art=new Canvas(56,56));
            if(teeth==0)Drum(brush,27,27,r,step*MathF.PI/16,rope);else Gear(brush,27,27,r,teeth,step*MathF.PI/16);
            wheels[(r,teeth,rope,step)]=art;
        }
        frame.BlendRect(art,new(0,0,56,56),new(x-27,y-27));
    }
    /// <summary>A plain wheel with a groove for a rope, belt or chain. It turns in eight steps to a quarter.</summary>
    static void Drum(Brush b,int x,int y,int r,float turn,bool rope)
    {
        b.Oval(x+2,y+2,r,r,"150e15");b.Oval(x,y,r+1,r+1,"1b131b");b.Oval(x+1,y+1,r-1,r-1,"5b3a30");b.Oval(x,y,r-1,r-1,"8a583e");b.Oval(x-1,y-1,r-2,r-2,"a56c48");
        b.Oval(x,y,r-3,r-3,rope?"6e5a42":"4d332c");if(rope)b.Oval(x-1,y-1,r-4,r-4,"94795a");
        b.Oval(x,y,r-5,r-5,"231821");
        for(int i=0;i<3;i++){
            float a=turn+i*MathF.PI/3;int u=(int)MathF.Round(MathF.Cos(a)*(r-5)),v=(int)MathF.Round(MathF.Sin(a)*(r-5));
            b.Line(x-u+1,y-v+1,x+u+1,y+v+1,2,"3f2a28");b.Line(x-u,y-v,x+u,y+v,2,"b57a50");
        }
        b.Oval(x,y,4,4,"1b131b");b.Oval(x,y,3,3,"6b6472");b.Oval(x-1,y-1,1,1,"b9b2bc");
    }
    static void Gear(Brush b,int x,int y,int r,int teeth,float turn)
    {
        b.Oval(x+2,y+2,r,r,"150e15");
        for(int i=0;i<teeth;i++){
            float a=turn+i*MathF.Tau/teeth;
            int u=x+(int)MathF.Round(MathF.Cos(a)*(r+1)),v=y+(int)MathF.Round(MathF.Sin(a)*(r+1));
            bool lit=u-x+v-y<0;
            b.Box(u-2,v-2,6,6,"1b131b");b.Box(u-1,v-1,4,4,lit?"6b4232":"4a2f2a");b.Box(u-1,v-1,3,3,lit?"c98a5c":"8a583e");
        }
        b.Oval(x,y,r,r,"1b131b");b.Oval(x+1,y+1,r-1,r-1,"5b3a30");b.Oval(x,y,r-1,r-1,"a0683f");b.Oval(x-1,y-1,r-2,r-2,"b57a50");
        b.Oval(x,y,r-5,r-5,"231821");
        for(int i=0;i<(r>12?3:2);i++){
            float a=turn+i*MathF.PI/(r>12?3:2);int u=(int)MathF.Round(MathF.Cos(a)*(r-4)),v=(int)MathF.Round(MathF.Sin(a)*(r-4));
            b.Line(x-u+1,y-v+1,x+u+1,y+v+1,2,"4a2f2a");b.Line(x-u,y-v,x+u,y+v,2,"c98a5c");
        }
        int hub=r>12?5:3;
        b.Oval(x,y,hub,hub,"1b131b");b.Oval(x,y,hub-1,hub-1,"6b6472");b.Oval(x-1,y-1,1,1,"b9b2bc");
    }
    partial void SanctumLife();
}
