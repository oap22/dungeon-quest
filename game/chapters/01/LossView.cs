using Godot;
using System;
using System.Collections.Generic;

// What the player sees when Willowbrook forgets: a blank sign, a garden, an apron on a hook,
// and wheat that turns to whoever stands beside it.
public partial class Room
{
    // Pixels of a stalk, kept by shape, so a whole field can move every frame. Each place holds only the ink that ends on top.
    // Flat is the same list for the game window: the step from the foot, and the finished colour.
    sealed record Stem(int Left,int Right,int Top,int Bottom,(short X,short Y,uint Ink)[] Parts)
    {
        (int Step,uint Ink)[] flat;
        public (int Step,uint Ink)[] Flat=>flat??=Array.ConvertAll(Parts,p=>(p.Y*View.Width+p.X,litInks[p.Ink]));
    }
    static readonly Dictionary<int,Stem> stalks=new();
    // The shapes that every field uses, by lean, height and seed.
    static readonly Stem[] common=new Stem[64*64*12];
    static Stem Field(int lean,int tall,int seed)=>(uint)(lean+32)<64 && (uint)tall<64?
        common[((lean+32)*64+tall)*12+seed]??=StalkParts(lean,tall,seed):StalkParts(lean,tall,seed);
    static readonly string[] stalkInks={"5b4128","80602f","b98d3f","a67c36","93713a","ffe697","eebb50","d79d3b","9d6b2b","f3cd6c","f8dc8c"};
    static readonly uint[] litInks=Array.ConvertAll(stalkInks,Canvas.Bits);
    // How far a stalk of each height has bent at every step up, as a part of its lean.
    static readonly float[][] bows=new float[200][];
    static float[] Bow(int tall)
    {
        var bow=new float[tall+2];
        for(int k=0;k<bow.Length;k++)bow[k]=MathF.Pow(k/(float)tall,1.8f);
        return bow;
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveOptimization)]
    static Stem StalkParts(int lean,int tall,int seed)
    {
        int key=(lean+512)*65536+(tall+512)*16+seed;
        // Two threads may paint fields at once.
        lock(stalks)if(stalks.TryGetValue(key,out var stem))return stem;
        // A stalk has one dot for each step up and fewer than eighty more.
        Span<(int X,int Y,int Ink)> made=tall<200?stackalloc (int,int,int)[tall<0?80:tall+80]:new (int,int,int)[tall+80];
        int count=0;
        var bow=tall is >0 and <200?bows[tall]??=Bow(tall):null;
        int At(int k)=>(int)MathF.Round(lean*(bow!=null && (uint)k<(uint)bow.Length?bow[k]:MathF.Pow(k/(float)tall,1.8f)));
        for(int k=0;k<tall;k++)
            made[count++]=(At(k),-k,k<tall/4?0:k<tall/2?1:seed%3==0?2:3);
        if(seed%4==0)for(int k=0;k<9;k++)made[count++]=(At(tall/2)-k/2-1,-tall/2-k,4);
        int head=10+seed%4,side=lean>0?1:-1;
        for(int k=0;k<head;k++){
            int a=At(tall-head+k+2)+side*k/5,b=-tall-k/2+head/2-(k-head/2);
            int half=k==0 || k==head-1?0:1;
            for(int i=-half;i<=half;i++)made[count++]=(a+i,b,i<0?5:i==0?k%2==0?6:7:8);
            if(k%3==1)made[count++]=(a+side*2,b-1,9);
        }
        for(int k=0;k<4;k++)made[count++]=(At(tall)+side*(2+k/2),-tall-head/2-k,10);
        int left=0,right=0,top=0,bottom=0;
        made=made[..count];
        foreach(var (a,b,_) in made){left=Math.Min(left,a);right=Math.Max(right,a);top=Math.Min(top,b);bottom=Math.Max(bottom,b);}
        // Walk back from the last dot. The first one met in a place is the one on top.
        int wide=right-left+1;
        var seen=new bool[wide*(bottom-top+1)];
        Span<(short X,short Y,uint Ink)> kept=new (short,short,uint)[count];
        int n=0;
        for(int i=count-1;i>=0;i--){
            var (a,b,ink)=made[i];
            ref bool taken=ref seen[(b-top)*wide+a-left];
            if(!taken){taken=true;kept[n++]=((short)a,(short)b,(uint)ink);}
        }
        // A slow drift through every shape must not fill the memory.
        lock(stalks){
            if(stalks.Count>=20000)stalks.Clear();
            return stalks[key]=new(left,right,top,bottom,kept[..n].ToArray());
        }
    }
    // Fields use a few fixed shades, one for each row at most.
    static readonly System.Collections.Concurrent.ConcurrentDictionary<float,uint[]> shadeInks=new();
    /// <summary>One stalk taller than the traveller. No wind moves it.</summary>
    internal static void Stalk(Canvas g,int x,int y,int tall,float lean,int seed,float shade=0)
    {
        if(shade<=0){Stalk(g,x,y,Field((int)MathF.Round(lean),tall,seed%12),litInks);return;}
        var inks=shadeInks.GetOrAdd(shade,part=>Array.ConvertAll(stalkInks,ink=>Canvas.Bits(Canvas.Ink(ink).Lerp(Canvas.Ink("2a2030"),part))));
        Stalk(g,x,y,Field((int)MathF.Round(lean),tall,seed%12),inks);
    }
    static void Stalk(Canvas g,int x,int y,Stem stem,ReadOnlySpan<uint> inks)
    {
        x+=g.OffsetX;y+=g.OffsetY;
        int width=g.Width,height=g.Height;
        if(x+stem.Right<0 || x+stem.Left>=width || y+stem.Bottom<0 || y+stem.Top>=height)return;
        var pixels=g.Pixels;
        bool whole=x+stem.Left>=0 && x+stem.Right<width && y+stem.Top>=0 && y+stem.Bottom<height;
        if(whole && width==View.Width && inks==litInks){
            int foot=y*width+x;
            foreach(var (step,ink) in stem.Flat)pixels[foot+step]=ink;
            return;
        }
        foreach(var (a,b,ink) in stem.Parts){
            int u=x+a,v=y+b;
            if((uint)u<(uint)width && (uint)v<(uint)height)pixels[v*width+u]=inks[(int)ink];
        }
    }

    // The fields of the green: both sides of the mill road. Roofs and water stay clear.
    static void GreenWheat(int from,int to,Action<int,int,int> plant)
    {
        for(int y=10;y<=140;y+=6)for(int x=-6+Hash(y,5)%5;x<902;x+=3+Hash(x,y)%2){
            if(x<from || x>to)continue;
            bool left=x<356,mine=left?x>286?y<136:y<54:x is >430 and <814 && y<134;
            if(!mine || RiverDepth(x,y)>-12 || y>104 && x is >486 and <628)continue;
            plant(x,y,Hash(x*3,y));
        }
    }
    const int FieldFrom=Woods+62,FieldTo=1022;
    static void RoadWheat(bool front,int from,int to,Action<int,int,int> plant)
    {
        from=Math.Max(from,FieldFrom);to=Math.Min(to,FieldTo);
        if(front){
            for(int y=334;y<424;y+=7)for(int x=Woods+40+Hash(y,6)%7;x<Village1-34;x+=3+Hash(x,y)%2)
                if(x>=from && x<=to)plant(x,y,Hash(x*3,y));
            return;
        }
        for(int y=52;y<=196;y+=6)for(int x=Woods+6+Hash(y,5)%9;x<Village1;x+=3+Hash(x,y)%2)
            if(x>=from && x<=to && !(y>184 && x is >722 and <756))plant(x,y,Hash(x*3,y));
    }
    // Where every stalk of a field stands, from back to front. The fields never move.
    static (int X,int Y,int Seed)[] greenField,roadField,roadFrontField;
    static (int X,int Y,int Seed)[] Sown(Action<Action<int,int,int>> sow)
    {
        var all=new List<(int,int,int)>();
        sow((x,y,s)=>all.Add((x,y,s)));
        return all.ToArray();
    }
    // Draw the stalks that move over the still field: a few, then a ring, then every one of them.
    void LeaningWheat(bool front=false)
    {
        bool green=visit.Map==Visit.Place.Green,wind=green && visit.Restored;
        float pull=visit.WheatLean;
        if(pull<=0 && !wind || green && cy+View.Top>140)return;
        bool few=visit.WheatFew,all=visit.WheatAll || wind;
        int px=(int)visit.Feet.X,py=(int)visit.Feet.Y,reach=few?150:120;
        int from=all?cx+View.Left-30:px-reach,to=all?cx+View.Right+30:px+reach;
        var field=green?greenField??=Sown(plant=>GreenWheat(-6,902,plant)):
            front?roadFrontField??=Sown(plant=>RoadWheat(true,FieldFrom,FieldTo,plant)):roadField??=Sown(plant=>RoadWheat(false,FieldFrom,FieldTo,plant));
        foreach(var (x,y,s) in field){
            if(x<from || x>to)continue;
            float dx=px-x,dy=py-y;
            if(few && s/16%6!=0)continue;
            float near=all?1:Math.Clamp((reach-MathF.Sqrt(dx*dx+dy*dy*.4f))/45,0,1);
            if(near<=0)continue;
            int tall=50+s%11,lean;
            if(wind)lean=(int)(3+4*MathF.Sin(clock*1.7f-x*.021f+y*.012f));
            else{
                // Stalks beside the traveller bend sideways. Those behind bow their heads.
                float turn=pull*near;
                lean=(int)MathF.Round(Math.Clamp(dx*.5f,-24,24)*turn);
                tall-=(int)(12*turn*(1-Math.Clamp(Math.Abs(dx)/60,0,1)));
            }
            if(green)tall=Math.Min(tall,y+30);
            Stalk(frame,x-cx,y-cy,Field(lean/2*2,tall,s%12),litInks);
        }
    }

    /// <summary>The house with the blue door was never here. Only its bowl is left.</summary>
    static void Garden(Canvas g,int x,int foot)
    {
        const int wide=HouseWide;
        static bool Path(int i)=>i is >66 and <93;
        // Old, dark beds. Somebody has worked this ground for years.
        for(int row=0;row<4;row++){
            int y=foot-55+row*14;
            g.Contact(x+wide/2+2,y+5,wide/2,4,.25f);
            for(int i=4;i<wide-4;i++){
                if(Path(i))continue;
                int deep=7+(int)(Noise(i,y,7)*3);
                Dab(g,x+i,y,1,deep,"4a3329");Dab(g,x+i,y,1,2,"76543a");Dab(g,x+i,y+deep,1,1,"2f2126");
                if(Hash(i,y)%4==0)Dab(g,x+i,y+3+Hash(y,i)%3,2,1,"33232a");
            }
        }
        for(int j=foot-56;j<foot;j++)for(int i=68;i<92;i++)if(Noise(i,j,6)>.3f)g.Tint(x+i,j,Canvas.Bits("b19264"),Canvas.Weight(.7f));
        void Flower(int a,int b,int tall,int s,string petal){
            Dab(g,a,b-tall,1,tall+1,"3f6a38");Dab(g,a-3,b-tall/2,3,2,"7fb04a");Dab(g,a+1,b-tall/2-3,3,2,"5f8a3b");Dab(g,a-2,b-2,5,2,"486c3c");
            Disc(g,a,b-tall-2,3,3,"3a2526");Disc(g,a,b-tall-2,2,2,petal);Dab(g,a-1,b-tall-4,2,1,"fff0c8");Dab(g,a,b-tall-2,1,1,"5e3526");
        }
        // Bean poles at the back.
        for(int i=12;i<wide-8;i+=13){
            if(Path(i))continue;
            int a=x+i,b=foot-50;
            for(int k=0;k<30;k++){Dab(g,a-6+k/5,b-k,1,1,"8a5f40");Dab(g,a+6-k/5,b-k,1,1,"6b4430");}
            for(int k=0;k<15;k++){int s=Hash(i,k);Dab(g,a-6+s%12,b-2-k*2,4,3,k%3==0?"a9d06c":k%3==1?"6f9643":"3f6a38");if(k%5==2)Dab(g,a-5+s%11,b-3-k*2,2,2,"d8604a");}
        }
        for(int i=11;i<wide-8;i+=12)if(!Path(i))Flower(x+i+Hash(i,2)%3,foot-37,9+Hash(i,1)%6,i,i%24<12?"e6b64c":"d8705a");
        for(int i=12;i<wide-8;i+=13){
            if(Path(i))continue;
            int a=x+i,b=foot-23;
            Disc(g,a,b,6,5,"24432f");Disc(g,a,b,5,4,"5c9a48");Disc(g,a-1,b-1,3,2,"a9d06c");Dab(g,a-1,b-3,1,5,"dcecae");
        }
        for(int i=9;i<wide-8;i+=9)if(!Path(i))Flower(x+i+Hash(i,5)%3,foot-7,6+Hash(i,3)%5,i,(i/9%3) switch{0=>"b98bc0",1=>"f0e6c4",_=>"d8604a"});
        // A low fence with a gap where a door would be.
        for(int i=0;i<=wide-4;i+=7){
            if(i is >62 and <94)continue;
            Dab(g,x+i+2,foot-10,7,3,"33222a");Dab(g,x+i+2,foot-10,7,2,"94664a");
            Dab(g,x+i-1,foot-14,6,16,"33222a");Dab(g,x+i,foot-13,4,14,"b5835e");Dab(g,x+i,foot-13,1,14,"e2b484");Dab(g,x+i+1,foot-15,2,2,"c9986e");
        }
        Bowl(g,x+79+16,foot+3);
    }
    /// <summary>Boards over the only window of the inn that faces the mill.</summary>
    static void BoardedWindow(Canvas g,int x,int y)
    {
        Dab(g,x-2,y-2,32,28,"1a1420");
        for(int i=0;i<4;i++){
            int slip=Hash(i,17)%3-1;
            string wood=i%2==0?"7a5236":"8a5f40";
            for(int k=0;k<34;k++){
                int b=y-1+i*7+(i==2?k/9:-k/14);
                Dab(g,x-3+slip+k,b,1,6,"2b1b20");Dab(g,x-3+slip+k,b,1,5,wood);Dab(g,x-3+slip+k,b,1,1,"b07a4a");
            }
            foreach(int k in new[]{1,29})Dab(g,x-2+slip+k,y+1+i*7+(i==2?k/9:-k/14),1,2,"c5bcae");
        }
    }
    /// <summary>Shut the bakery and the apothecary: planks in the door, no light, nothing on the shelves.</summary>
    static void ShutShops(Canvas g)
    {
        void Dark(int left,int top,int right,int bottom)
        {
            for(int y=top;y<bottom;y++)for(int x=left;x<right;x++)if(g.GetPixel(x,y) is {R:>.74f,G:>.5f,B:<.72f})g.FillRect(x,y,1,1,Canvas.Bits("343a52"));
        }
        Dark(114,184,266,204);Dark(163,226,220,244);Dark(498,177,560,216);Dark(558,235,574,256);
        Dab(g,174,230,34,33,"1c1420");
        for(int i=0;i<5;i++){Dab(g,175+i*7-(i>2?1:0),231,i==2?5:6,32,i%2==0?"6b4530":"77503a");Dab(g,175+i*7-(i>2?1:0),231,1,32,"94664a");}
        foreach(int y in new[]{237,254}){Dab(g,174,y,34,3,"2c2433");Dab(g,174,y,34,1,"4a4256");}
        Dab(g,202,247,2,2,"d8a24c");Dab(g,178,271,26,1,"6b6878");
        foreach(var (x,wide) in new[]{(125,42),(221,34)}){
            Dab(g,x,232,wide,20,"17121c");Dab(g,x,240,wide,1,"4a3430");Dab(g,x,251,wide,1,"5b3b30");
            for(int i=0;i<wide;i+=7)Dab(g,x+i,232,1,20,"241b28");
        }
    }
    // Nobody wears it, and nobody asks whose it is.
    void Apron(int x,int y)
    {
        Box(x+5,y-3,3,2,"c5bcae");Box(x+6,y-1,1,3,"6d6a70");
        for(int i=0;i<4;i++){Box(x+6-i,y+1+i,1,2,"b9ae98");Box(x+6+i,y+1+i,1,2,"b9ae98");}
        Box(x+2,y+5,9,8,"6b5a58");Box(x+3,y+5,7,8,"e9dcc0");
        for(int j=0;j<19;j++){
            int grow=j/5;
            Box(x-1-grow/2,y+12+j,15+grow,1,"6b5a58");Box(x-grow/2,y+12+j,13+grow,1,"dccba8");
            Box(x+1,y+12+j,2,1,"fff3d8");Box(x+8,y+12+j,1,1,"b7a58a");
        }
        Box(x+3,y+17,7,5,"c4b190");Box(x+3,y+17,7,1,"8d7c68");
        Box(x-3,y+12,2,9,"b9ae98");Box(x+14,y+12,2,11,"b9ae98");
    }
    /// <summary>The wooden stag on the green. Its antlers have too many points, and they bend like fingers.</summary>
    void StagCarving(int x,int y)
    {
        if(!art.ContainsKey("carving")){
            var c=new Canvas(72,84,36,78);
            void Line(float ax,float ay,float bx,float by,float from,float to,string hex)
            {
                int n=(int)(MathF.Max(MathF.Abs(bx-ax),MathF.Abs(by-ay))*2)+1;
                for(int i=0;i<=n;i++){
                    float t=i/(float)n,r=from+(to-from)*t;
                    int w=Math.Max(1,(int)MathF.Round(r));
                    Dab(c,(int)MathF.Round(ax+(bx-ax)*t-w/2f),(int)MathF.Round(ay+(by-ay)*t-w/2f),w,w,hex);
                }
            }
            void Limb(float ax,float ay,float bx,float by,float from,float to)
            {
                Line(ax,ay,bx,by,from+2,to+2,"2b1e20");
                Line(ax,ay,bx,by,from,to,"8a6d56");
                Line(ax-1,ay-1,bx-1,by-1,Math.Max(1,from/2),1,"c9ab86");
            }
            // Stone foot with moss.
            Dab(c,-19,-9,39,11,"1e1820");Dab(c,-18,-8,37,9,"6d6a70");Dab(c,-18,-8,37,2,"a39a90");Dab(c,-18,-2,37,3,"4b4852");
            for(int i=0;i<9;i++)Dab(c,-17+Hash(i,3)%33,-8+Hash(i,4)%7,3,1,"6f8f45");
            // Legs, body, neck and head, worn smooth.
            foreach(var (a,b) in new[]{(-10,-11),(-6,-5),(6,7),(10,12)})Limb(a,-24,b,-10,3,3);
            Limb(-10,-27,10,-28,10,9);Limb(9,-30,14,-43,7,5);Limb(14,-44,20,-41,5,3);
            Limb(12,-46,9,-48,2,1);Limb(-14,-29,-16,-26,2,2);
            Dab(c,15,-45,1,2,"120d16");
            for(int i=0;i<7;i++)Dab(c,-13+i*4,-28+Hash(i,6)%6,3,1,"5f4a3d");
            // Two long wrists. Each one ends in too many jointed fingers.
            foreach(int side in new[]{-1,1}){
                float wx=12+side*9,wy=-57;
                Limb(13,-46,wx,wy,2,3);
                foreach(bool rim in new[]{true,false})for(int f=0;f<6;f++){
                    float spread=(f-2.2f)*.42f*side,kx=wx+MathF.Sin(spread)*9,ky=wy-MathF.Cos(spread)*8;
                    float bend=spread+side*(.5f+f*.11f),tx=kx+MathF.Sin(bend)*7,ty=ky-MathF.Cos(bend)*6;
                    float curl=bend+side*.9f;
                    float ex=tx+MathF.Sin(curl)*4,ey=ty-MathF.Cos(curl)*3;
                    if(rim){Line(wx,wy,kx,ky,3,3,"1e1820");Line(kx,ky,tx,ty,3,3,"1e1820");Line(tx,ty,ex,ey,3,2,"1e1820");continue;}
                    Line(wx,wy,kx,ky,1,1,"c9b090");Line(kx,ky,tx,ty,1,1,"b0977a");Line(tx,ty,ex,ey,1,1,"94795f");
                    Dab(c,(int)kx,(int)ky,1,1,"e4d0b0");
                }
            }
            art["carving"]=c.Image;
        }
        if(visit.Target=="Old carving")Outline("carving",x-36,y-78,new(0,0,72,84));
        frame.Contact(x+4-cx,y+2-cy,22,5,.45f);
        Stamp("carving",x-36,y-78);
    }

    // The wheat goes on for one second after the steps stop.
    AudioStreamPlayer wheatVoice;
    float wheatLevel;
    static AudioStreamWav WheatLoop()
    {
        var random=new Random(23);
        var samples=new float[SoundRate*3];
        float low=0,slow=0;
        var brush=Shape(samples.Length,i=>.45f+.55f*MathF.Pow(MathF.Abs(MathF.Sin(i/(float)SoundRate*MathF.PI*2.6f)),3));
        for(int i=0;i<samples.Length;i++){
            float white=(float)random.NextDouble()*2-1;
            low+=(white-low)*.32f;slow+=(low-slow)*.1f;
            samples[i]=(low-slow)*brush[i]*.3f;
        }
        return Loop(samples);
    }
    void Rustle(float dt)
    {
        wheatLevel=Toward(wheatLevel,!titleActive && visit.Rustling?.3f:0,dt*4);
        Play(ref wheatVoice,wheatLevel,WheatLoop,"Effects");
    }
}
