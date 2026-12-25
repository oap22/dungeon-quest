using Godot;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public partial class BeyondTheRiver : CountryLayer
{
    internal override Image Terrain(Visit visit,Image tree,Image meadow)
    {
        int seed=0;
        foreach(char c in visit.Current.Name)seed=unchecked(seed*31+c);
        return new RiverPaint(Visit.District.Width,Visit.District.Height,seed).Landscape(visit);
    }
}

internal sealed partial class RiverPaint
{
    bool relieved,blight,dawn;
    // Distance to the edge of the walkable shape, positive inside and softly rounded.
    float[] edge;
    readonly List<(int Y,Action Draw)> standing=new();
    void Stand(int y,Action draw)=>standing.Add((y,draw));
    float Edge(int x,int y)=>edge[Math.Clamp(y,0,height-1)*width+Math.Clamp(x,0,width-1)];

    float Lattice(int x,int y)
    {
        uint h=(uint)(x*374761393+y*668265263+seed*69069);
        h=(h^h>>13)*1274126177;
        return ((h^h>>16)&1023)/511.5f-1;
    }
    /// <summary>Smooth value noise from -1 to 1.</summary>
    float Noise(float x,float y,float size)
    {
        x/=size;y/=size;
        int a=(int)MathF.Floor(x),b=(int)MathF.Floor(y);
        float u=x-a,v=y-b;
        u*=u*(3-2*u);v*=v*(3-2*v);
        float top=Lattice(a,b)*(1-u)+Lattice(a+1,b)*u,low=Lattice(a,b+1)*(1-u)+Lattice(a+1,b+1)*u;
        return top*(1-v)+low*v;
    }

    void Survey(Visit visit)
    {
        edge=new float[pixels.Length];solid=new bool[pixels.Length];
        var open=new bool[pixels.Length];
        // Roads run on past the map border.
        for(int y=0;y<height;y++)for(int x=0;x<width;x++)
            open[y*width+x]=visit.Current.Road(new(Math.Clamp(x,8,width-8),Math.Clamp(y,8,height-8)));
        var gap=new float[pixels.Length];
        for(int side=0;side<2;side++){
            for(int i=0;i<gap.Length;i++)gap[i]=open[i]==(side==0)?999:0;
            void Relax(int k,int from,float step){if(gap[from]+step<gap[k])gap[k]=gap[from]+step;}
            for(int y=0;y<height;y++)for(int x=0;x<width;x++){
                int k=y*width+x;
                if(x>0)Relax(k,k-1,1);
                if(y>0){Relax(k,k-width,1);if(x>0)Relax(k,k-width-1,1.4f);if(x<width-1)Relax(k,k-width+1,1.4f);}
            }
            for(int y=height-1;y>=0;y--)for(int x=width-1;x>=0;x--){
                int k=y*width+x;
                if(x<width-1)Relax(k,k+1,1);
                if(y<height-1){Relax(k,k+width,1);if(x>0)Relax(k,k+width-1,1.4f);if(x<width-1)Relax(k,k+width+1,1.4f);}
            }
            for(int i=0;i<gap.Length;i++)if(gap[i]>0)edge[i]=side==0?gap[i]:-gap[i];
        }
        // Two box blurs round off the square corners.
        for(int pass=0;pass<4;pass++){
            bool across=pass%2==0;
            int lines=across?height:width,count=across?width:height,step=across?1:width,r=8;
            for(int line=0;line<lines;line++){
                int start=across?line*width:line;
                float sum=0;
                float At(int i)=>edge[start+Math.Clamp(i,0,count-1)*step];
                for(int i=-r;i<=r;i++)sum+=At(i);
                for(int i=0;i<count;i++){
                    gap[start+i*step]=sum/(2*r+1);
                    sum+=At(i+r+1)-At(i-r);
                }
            }
            (edge,gap)=(gap,edge);
        }
    }

    bool[] Mask(Func<int,int,bool> inside)
    {
        var mask=new bool[pixels.Length];
        Parallel.For(0,height,y=>{for(int x=0;x<width;x++)mask[y*width+x]=inside(x,y);});
        return mask;
    }

    internal Image Landscape(Visit visit)
    {
        string area=visit.Progress.Area;
        Sprigs.Clear();
        bool rock=area is "pass" or "ironhaven" or "mines" or "crucible",town=visit.Current.Settlement;
        bool paved=town || area is "grove" or "mines" or "thorncourt",mixed=area=="crossroads";
        dawn=visit.Progress.Blessed;
        relieved=dawn || Array.Exists(visit.Progress.Victories,v=>v==(rock?"Varkun":"Sylvaran"));
        blight=!dawn && visit.Progress.Victories.Length>=2;
        Survey(visit);
        int grass=dawn?0x587a42:relieved?0x4a6b44:blight?0x3f5546:0x46624a,scree=dawn?0x6e6466:0x574f5b;
        int earth=mixed?0x7f6a52:rock?0x6b5d60:area=="deepwood"?0x5d5344:0x6c5d4a;
        var stones=Mask((x,y)=>rock || mixed && x>478+34*Noise(x,y,46));
        bool Stony(int x,int y)=>stones[Math.Clamp(y,0,height-1)*width+Math.Clamp(x,0,width-1)];
        Ground(grass,scree,earth,paved,Stony);
        if(paved)Paving(rock?0x6e626a:area=="grove"?0x6a7064:0x6d6a62,town?3:9);
        else Ruts(earth,grass,Stony);
        for(int i=0;i<(paved?8:15);i++){
            int x=30+Next(width-60),y=30+Next(height-60);
            if(Edge(x,y)>24)Puddle(x,y,10+Next(17),4+Next(4));
        }
        if(area=="crossroads")River();
        if(area=="pass")Chasm();
        if(rock || mixed)Cliffs(Mask((x,y)=>Stony(x,y) && Edge(x,y)<-7+5*Noise(x,y,15) && !(y>126+7*Noise(x,3,19) && Kept(area,x+(int)(7*Noise(x,y,15)),y+(int)(6*Noise(y,x,13)),-4)) && !(area=="pass" && y>270) && !(mixed && y>418)),area);
        if(area is "pass" or "ironhaven")Snow(area);
        Verge(area,Stony);
        if(!rock)Woods(area,Stony);
        Overgrowth(area);
        // Trees and rocks lay their shade towards the lower right.
        standing.Sort((a,b)=>a.Y.CompareTo(b.Y));
        raised=true;
        foreach(var (_,draw) in standing)draw();
        raised=false;
        Shade();
        switch(area){
            case "elderhollow":Elderhollow();break;
            case "ironhaven":Ironhaven();break;
            case "crossroads":Bridge();break;
            case "grove":Gate(false);TempleFront();break;
            case "mines":Gate(true);break;
        }
        Landmarks(area);
        if(area is "pass" or "ironhaven" or "mines")PeaksMarks(area);
        if(visit.ClosedPass)Rockslide();
        Settle();
        if(blight)Wash(400,230,610,420,0x4e204e,.12);
        return Bake();
    }

    void Ground(int grass,int scree,int earth,bool paved,Func<int,int,bool> stony)
    {
        Parallel.For(0,height,y=>{for(int x=0;x<width;x++){
            int k=y*width+x;
            float d=edge[k],fine=Noise(x,y,7),broad=Noise(x*.7f,y,27);
            int soil=stony(x,y)?scree:grass;
            int step=broad>.3f?7:broad<-.32f?-8:0;
            if(d<-9+5*fine)soil=Shade(soil,Math.Max(stony(x,y)?-24:-54,-22+(int)(d*.55f)));
            // Mown and trodden bands follow the road.
            int c=Shade(soil,step+(fine>.62f?6:0));
            float t=d-(paved?2:9)-(paved?8:11)*Noise(x,y,31)-3*fine;
            if(t>0){
                float worn=Noise(x*.5f,y,19);
                c=Shade(earth,worn>.35f?8:worn<-.35f?-8:0);
                if(t<2)c=Shade(earth,-34);else if(t<4)c=Shade(earth,-15);
                else if(t>13)c=Shade(c,6);
            }else if(t>-1.4f)c=Shade(soil,17);
            pixels[k]=c;
        }});
        for(int i=0;i<1500;i++){
            int x=Next(width),y=Next(height);
            float d=Edge(x,y);
            if(d<-34)continue;
            bool road=d>17,stone=stony(x,y);
            if(road && paved)continue;
            if(road && i%3==0)Rect(x,y,2+Next(6),1,Shade(earth,Next(2)==0?-17:15));
            else if(road && i%11==0){Rect(x,y,4,3,Shade(earth,-40));Rect(x,y-1,3,2,0x8b8178);Rect(x,y-1,2,1,0xb8aa98);}
            else if(!road && !stone)Tuft(x,y,2+Next(4),grass);
            else if(!road && i%3==0){Rect(x,y,4,2,Shade(scree,-32));Rect(x,y-1,3,2,Shade(scree,14));Rect(x,y-1,2,1,Shade(scree,40));}
        }
    }
    void Tuft(int x,int y,int h,int c)
    {
        for(int i=-2;i<=2;i++){
            int tall=h-Math.Abs(i)+Next(2);
            for(int j=0;j<tall;j++)Rect(x+i+(j>h/2?Math.Sign(i):0),y-j,1,1,Shade(c,j==0?-22:j*7-4+(i<0?9:0)));
        }
        if((relieved||dawn) && Next(6)==0)Rect(x,y-h,2,2,new[]{0xf0d072,0xe59aa8,0xe8e6d8,0x9fb2ec}[Next(4)]);
    }
    // Whole stones are laid or left out, so the street has a broken edge.
    void Paving(int stone,int wear)
    {
        for(int y=-4,n=0;y<height;n++){
            int h=11+Next(4);
            for(int x=-Next(20);x<width;){
                int w=15+Next(14),cx=x+w/2,cy=y+h/2;
                float d=Edge(cx,cy)-wear-10*Noise(cx,cy,24);
                bool laid=d>5 || d>0 && Next(4)!=0;
                if(laid && Next(wear>5?22:70)!=0){
                    int c=Shade(stone,Next(15)-8+(d>18?5:0)-(d<6?9:0));
                    Rect(x,y,w,h,Shade(stone,-42));
                    Rect(x,y,w-1,h-1,c);Rect(x+1,y,w-3,1,Shade(c,17));Rect(x,y+1,1,h-3,Shade(c,9));Rect(x+1,y+h-2,w-3,1,Shade(c,-14));
                    Rect(x,y,1,1,Shade(stone,-42));Rect(x+w-2,y+h-2,1,1,Shade(stone,-42));
                    if(Next(11)==0){int a=x+3+Next(w-8);for(int j=1;j<h-2;j++)Rect(a+j/3,y+j,1,1,Shade(c,-30));}
                    if(d<9 && Next(3)==0)Tuft(x+Next(w),y+h,2,dawn?0x587a42:0x48624a);
                }
                x+=w;
            }
            y+=h;
        }
    }
    // Cart wheels wore two grooves along each road.
    void Ruts(int earth,int grass,Func<int,int,bool> stony)
    {
        void Groove(int x,int y,bool across){
            if(Edge(x,y)<17 || Noise(x,y,13)>.5f || Math.Abs(x-410)<58 && Math.Abs(y-260)<50 && Noise(x,y,21)>-.35f)return;
            Rect(x,y,across?1:3,across?2:1,Shade(earth,-24));
            Rect(across?x:x+3,across?y+2:y,1,1,Shade(earth,20));
        }
        for(int d=-1;d<=1;d+=2){
            for(int x=0;x<width;x++)Groove(x,259+d*10+(int)(5*Noise(x,9,60)),true);
            for(int y=0;y<height;y++)Groove(409+d*10+(int)(5*Noise(7,y,52)),y,false);
        }
        // Grass survives between the wheels, and leaves drift onto the forest roads.
        for(int i=0;i<520;i++){
            int x=Next(width),y=253+Next(15);
            if(i%2==0){x=403+Next(15);y=Next(height);}
            if(Edge(x,y)<18 || stony(x,y) || Noise(x,y,23)<.18f || Math.Abs(x-410)<64 && Math.Abs(y-260)<56)continue;
            Tuft(x,y,2+Next(3),Shade(grass,-4));
        }
        for(int i=0;i<330;i++){
            int x=Next(width),y=Next(height);
            if(Edge(x,y)<8 || Edge(x,y)>38 || stony(x,y) || Noise(x,y,31)<.1f)continue;
            int c=dawn?new[]{0xe8c4cc,0xd9d6a0,0x86a85a}[Next(3)]:new[]{0x9a6a3e,0x7c4a38,0x69713f}[Next(3)];
            Rect(x,y+1,3,1,Shade(earth,-28));Rect(x,y,3,1,c);Rect(x+1,y-1,1,1,Shade(c,24));
        }
        for(int i=0;i<90;i++){
            // Footprints wander between the grooves.
            int x=Next(width),y=250+Next(20);
            if(i%3==0){x=400+Next(20);y=Next(height);}
            if(Edge(x,y)>20){Rect(x,y,3,2,Shade(earth,-18));Rect(x+4,y+3,3,2,Shade(earth,-18));}
        }
    }
    void Shade()
    {
        for(int y=height-1;y>=0;y--)for(int x=width-1;x>=0;x--){
            if(solid[y*width+x])continue;
            int near=0;
            for(int k=1;k<=4;k++){int a=x-k*3,b=y-k*2;if(a>=0 && b>=0 && solid[b*width+a]){near=k;break;}}
            if(near>0)Dim(x,y,near<4?.42:.22);
        }
    }

    // Parts of the map that belong to a building or landmark.
    static readonly Dictionary<string,(int X,int Y,int W,int H)[]> plots=new(){
        ["elderhollow"]=new[]{(98,0,262,216),(446,0,258,218),(222,330,142,96),(14,196,86,130),(700,60,120,156),(592,296,94,44)},
        ["ironhaven"]=new[]{(104,34,256,186),(458,16,254,204),(222,336,142,96),(560,336,150,74)},
        ["grove"]=new[]{(296,0,66,186),(458,0,66,186),(236,196,40,140),(546,196,40,140),(214,336,148,172),(458,336,148,172)},
        ["mines"]=new[]{(272,0,90,186),(458,0,92,186),(24,196,72,110),(724,196,74,110)},
        ["crossroads"]=new[]{(330,404,160,120),(0,436,820,84)},
        ["mossroad"]=new[]{(338,86,146,96),(356,446,108,74),(120,150,120,60),(664,70,92,146),(738,170,64,46),(196,300,82,40)},
        ["deepwood"]=new[]{(0,176,104,156),(708,176,108,152),(552,112,136,100),(150,124,130,88),(312,8,48,160),(460,8,52,168),(112,300,166,34),(572,300,170,38)},
        ["pass"]=new[]{(362,8,98,74)},
        ["thorncourt"]=new[]{(362,440,96,80)},
        ["crucible"]=new[]{(560,120,130,96)}
    };
    static bool Kept(string area,int x,int y,int pad=0)=>plots.TryGetValue(area,out var list) &&
        Array.Exists(list,r=>x>r.X-pad && x<r.X+r.W+pad && y>r.Y-pad && y<r.Y+r.H+pad);

    void Woods(string area,Func<int,int,bool> stony)
    {
        bool deep=area=="deepwood";
        // A few places where one can look in between the trunks.
        var gaps=new List<(int X,int Y)>();var random=new Random(seed*13+7);
        for(int y=70;y<height;y+=118)for(int x=60;x<width;x+=190){
            int a=x+random.Next(130)-65,b=y+random.Next(70)-35;
            if(Edge(a,b) is <-34 && Edge(a,b-40)<-20 && !Kept(area,a,b,20) && !stony(a,b))gaps.Add((a,b));
        }
        var trees=new List<(int A,int B,int H,int Hue,bool Fir)>();
        foreach(var (a,b) in gaps)Stand(b-3,()=>Hollow(a,b));
        for(int y=14,row=0;y<height+90;y+=deep?25:21,row++)for(int x=-14,line=0;x<width+30;x+=deep?39:32,line++){
            int a=x+Next(26)-13,b=y+Next(14)-7,h=(deep?74:54)+Next(deep?44:34);
            // Every second tree of a row stands lower, so the crowns lie like bricks. Heights and greens change with it.
            int hue=(line&1)+2*(row&1);
            if((line&1)==1)b+=8+(line*5+row*3)%6;
            h=h*(((line+row*2)%3) switch{0=>84,1=>98,_=>112})/100;
            bool behind=b<116 && area is "elderhollow" or "grove";
            if(Edge(a,b)>-14 || stony(a,b) || area=="crossroads" && b>424)continue;
            if(!behind && (Kept(area,a,b,13) || Kept(area,a,b-h/2,12)))continue;
            // Nothing grows in front of the hollow giant.
            if(deep && a<150 && b>200 && b-h-14<326)continue;
            // A few glades keep the forest from becoming a wall.
            if(Noise(a,b,70)<-.62f && Edge(a,b)<-34){Glade(a,b);continue;}
            bool fir=Noise(a+300,b,58)>(deep?.35f:.12f);
            // A tree stands whole or not at all. Close to the road the undergrowth takes its place.
            while(h>=38 && !(fir?Fits(a,b,h+12,h/3):Fits(a,b,h,h/2+3)))h-=6;
            bool shut=false;
            foreach(var (u,v) in gaps){
                // A crown in front makes room by growing smaller, or by moving to the side.
                if(b<v-6 || b-h>v || Math.Abs(a-u)>h/2+11)continue;
                if(b-v>=44)h=Math.Min(h,b-v);
                else if(h/2+11-Math.Abs(a-u)<13)a+=Math.Sign(a-u)*(h/2+11-Math.Abs(a-u));
                else shut=true;
            }
            if(shut)continue;
            if(h<38){
                int low=7+Next(5);
                if(Edge(a,b-low*2)<-1 && Edge(a-low,b)<-1 && Edge(a+low,b)<-1){if(Next(3)==0)Stand(b,()=>Fern(a,b,low+7));else Stand(b,()=>Bush(a,b,low));}
                continue;
            }
            trees.Add((a,b,h,hue,fir));
        }
        // From the front to the back. A crown that would only show a thin rim is left out.
        trees.Sort((p,q)=>q.B!=p.B?q.B-p.B:p.A-q.A);
        var covered=new bool[pixels.Length];
        foreach(var (a,b,h,hue,fir) in trees){
            int all=0,free=0;
            for(int pass=0;pass<2;pass++){
                int tall=fir?h+12:h;
                for(int j=0;j<tall*7/8;j++){
                    double t=(j-tall*.44)/(tall*.4);
                    int y=b-tall+j,half=fir?j*2/5:(int)((h/2+2)*Math.Sqrt(Math.Max(0,1-t*t)));
                    if(y<0 || y>=height)continue;
                    for(int x=Math.Max(0,a-half);x<=Math.Min(width-1,a+half);x++)
                        if(pass==1)covered[y*width+x]=true;else{all++;if(!covered[y*width+x])free++;}
                }
                if(pass==0 && free<all*(fir?.4:.46))break;
            }
            if(free<all*(fir?.4:.46))continue;
            Ground(a+h/5,b+2,h/3,h/9,.5);
            int far=(int)Math.Clamp((Edge(a,b)+46)*.28f,-17,0);
            Stand(b,()=>{if(fir)Fir(a,b,h+12,far,hue);else Oak(a,b,h,far,false,hue);});
        }
    }
    /// <summary>Dark forest floor between a few trunks. They run up behind the crowns that stand over them.</summary>
    void Hollow(int x,int y)
    {
        var random=new Random(x*31+y*17+seed);
        int floor=Shade(dawn?0x587a42:relieved?0x4a6b44:0x3f5546,-62),leaf=Leaf(false),kind=((x/7+y/5)%4+4)%4,high=24+random.Next(9);
        // Leaves that were painted before stay in front of the trunks.
        const int half=22,up=44;
        var old=new int[half*2+1,up+1];var crown=new bool[half*2+1,up+1];
        for(int j=0;j<=up;j++)for(int i=-half;i<=half;i++){int k=Math.Clamp(y-j,0,height-1)*width+Math.Clamp(x+i,0,width-1);old[i+half,j]=pixels[k];crown[i+half,j]=solid[k] && (pixels[k]>>8&255)>(pixels[k]>>16)+3;}
        // A trunk needs a crown over it. Without one it broke long ago, and pale splinters stand on the stub.
        bool Under(int a){int i=Math.Clamp(a-x+half,1,half*2-1),j=high-2;return crown[i-1,j] && crown[i+1,j] && crown[i,j+4];}
        bool stub=false;
        void Stub(int s,int b,int h,int far)
        {
            if(stub)return;
            stub=true;Bole(s,b,h,7,0,far,true);
            for(int i=-3;i<=3;i++){int t=((i*5+x)%4+4)%4;Rect(s+i,b-h-t,1,t+1,Shade(0x9a7452,i<1?-8:-34));Rect(s+i,b-h-t-1,1,1,Ink);}
        }
        for(int j=-high-3;j<=9;j++)for(int i=-15;i<=15;i++){
            float d=i*i/225f+(j+8)*(j+8)/(j<-8 && Under(x)?high*high*.95f:330f)+.25f*Lattice((x+i)/4,(y+j)/3);
            if(d<1)Rect(x+i,y+j,1,1,d>.75f?Shade(floor,-16):j<-9?Shade(floor,-26):Lattice((x+i)/5,(y+j)/2)>.5f?Shade(floor,12):floor);
        }
        void Bole(int a,int b,int tall,int w,int lean,int far,bool broken=false){
            if(!broken && !Under(a+lean)){Stub(a,b,12+(a+b)%5,-18);return;}
            // A trunk that may lean. The left side is lit.
            int c=Shade(0x6a4a3a,far);
            for(int j=0;j<tall;j++){
                int flare=j<5?(5-j)*(5-j)/8:0,at=a+lean*j/tall,west=w/2+flare,wide=w+flare*2;
                if(Edge(at,b-j)>-3)continue;
                Rect(at-west-1,b-j,wide+2,1,Ink);Rect(at-west,b-j,wide,1,Shade(c,-22));Rect(at-west,b-j,Math.Max(1,wide/2),1,Shade(c,20));
                if(j%6<2 && w>3)Rect(at,b-j,1,1,Shade(c,-34));
            }
        }
        int top=high+8,turn=random.Next(2)*2-1;
        switch(kind){
            case 0:Bole(x-1+turn*3,y-1,top,9,0,-20);break;
            case 1:Bole(x+4+random.Next(3),y-6,top-5,4,-4-random.Next(3),-40);Bole(x-6-random.Next(3),y-1,top,5,4,-22);break;
            case 2:Bole(x-turn*2,y-9,top-8,3,0,-46);Bole(x-9,y-3,top-2,4,1,-30);Bole(x+9,y-1,top,4,-1,-22);break;
            default:
                Bole(x-turn*7,y-5,top-4,4,0,-36);
                Stub(x+turn*5,y-1,11+random.Next(5),-18);
                break;
        }
        // The lower edge of the crowns: ragged, in two dark leaf tones.
        for(int i=-half;i<=half;i++){
            int hem=high-4-(int)(2.6f*Lattice((x+i)/5,y+61)+1.6f*Lattice((x+i)/2,y+62))+i*i/60;
            for(int j=Math.Max(0,hem);j<=up;j++){
                int k=(y-j)*width+x+i;
                if(y-j<0 || (uint)(x+i)>=(uint)width || pixels[k]==old[i+half,j] || !crown[i+half,j])continue;
                pixels[k]=j-hem<1?Shade(leaf,-92):j-hem<4?Shade(leaf,-66):j-hem<7?Shade(leaf,Lattice((x+i)/3,(y-j)/2)>.1f?-44:-60):old[i+half,j];
            }
        }
        Rect(x+1,y+3,4,1,Shade(floor,34));Rect(x+2,y+2,2,1,Shade(floor,46));Rect(x-11,y+4,5,1,Shade(floor,28));
    }
    void Glade(int x,int y)
    {
        for(int i=0;i<4;i++){
            int a=x+Next(30)-15,b=y+Next(18)-9;
            switch(Next(4)){
                case 0:Stand(b,()=>Mushrooms(a,b));break;
                case 1:Stand(b,()=>Stump(a,b));break;
                case 2:Stand(b,()=>Fern(a,b,9+Next(8)));break;
                default:Stand(b,()=>Boulder(a,b,6+Next(6)));break;
            }
        }
    }
    // Bushes, stones and ferns mark where the walkable ground ends.
    void Verge(string area,Func<int,int,bool> stony)
    {
        var used=new List<(int X,int Y)>();
        // Stones lie in groups: a large one, one or two small ones, then a gap.
        var heaps=new Dictionary<(int,int),int>();
        for(int i=0;i<5200;i++){
            int x=Next(width),y=Next(height);
            float d=Edge(x,y);
            if(d>-5 || d<-24 || Kept(area,x,y,3) || area=="pass" && y>262)continue;
            bool stone=stony(x,y);
            int size=5+Next(6);
            if(Edge(x,y-size)>-1 || Edge(x-size,y)>0 || Edge(x+size,y)>0)continue;
            if(used.Exists(p=>Math.Abs(p.X-x)<13 && Math.Abs(p.Y-y)<8))continue;
            used.Add((x,y));
            int pick=Next(10);
            // On bare rock the green keeps to a few places.
            if(stone && pick>=8 && Lattice(x/74,y/44+40)<.1f)continue;
            if(stone && pick<8 || pick==0){
                var heap=(x/46,y/30);
                int laid=heaps.GetValueOrDefault(heap);
                if(stone && (laid>2 || Lattice(x/46,y/30+90)<-.3f))continue;
                heaps[heap]=laid+1;
                int r=!stone?size+1:laid==0?9+size/3:4+size/4;
                Stand(y,()=>Boulder(x,y,r));
            }
            else if(pick<5)Stand(y,()=>Bush(x,y,size+1));
            else if(pick<8)Stand(y,()=>Fern(x,y,size+6));
            else if(area is "deepwood" or "mossroad" or "grove")Stand(y,()=>Mushrooms(x,y));
            else Stand(y,()=>Bush(x,y,size));
        }
    }
    void Puddle(int x,int y,int w,int h)
    {
        for(int j=-h;j<=h;j++)for(int i=-w;i<=w;i++){
            float d=i*i/(float)(w*w)+j*j/(float)(h*h)+.34f*Noise(x+i,y+j,8);
            if(d>1)continue;
            Rect(x+i,y+j,1,1,d>.82f?j<0?0x37454f:0x8795a0:d>.62f?0x4a6370:j<-h/3?0x7693a4:0x587687);
        }
        Rect(x-w/2,y-h/3,w/2,1,0xb5c9d2);Rect(x+w/6,y+h/4,w/3,1,0x9ab2bf);
    }
    void Gate(bool iron)
    {
        for(int d=-1;d<=1;d+=2){
            int x=410+76*d;
            if(iron){
                // Dressed stone in iron straps, with timber props driven into the rock.
                Pillar(x-19,172,38,150,0x6c5a64);
                foreach(int y in new[]{50,92,148}){Beam(x-22,y,44,8,0x474b5e);foreach(int a in new[]{x-17,x-1,x+14}){Rect(a,y+3,3,3,Ink);Rect(a,y+3,2,2,0xa4aab8);}}
                Boulder(x+d*34,174,10);Boulder(x+d*50,176,7);
            }else{
                Pillar(x-17,172,34,124,0x63766c);
                foreach(int y in new[]{70,146}){Rect(x-19,y,38,7,Ink);Rect(x-18,y+1,36,5,0x7f8f80);Rect(x-18,y+1,36,1,0xb7c2a8);}
                Ivy(x-14,46,40+Next(20));Ivy(x+8,52,24+Next(24));
                Mushrooms(x-d*26,176);
            }
            Lamp(x,119);
        }
        Wash(410,0,77,96,Ink,.8);
    }
}
