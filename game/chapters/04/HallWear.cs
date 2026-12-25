using System;
using System.Collections.Generic;

// How each hall of the cathedral, the crypts and the armory was used. All of it is worn into the floor:
// a few tones of the same stone, no edge that could be a step, and nothing brighter than a slab.
internal partial class Stonework
{
    /// <summary>What lies under the cuts and carpets. False leaves the plain slabs.</summary>
    bool Ground(string hall)
    {
        const int w=Rt-L,h=B-T;
        switch(hall){
            case "Memorial Hall":
                // Nobody ever fought in here. The stone is still smooth.
                Slabs(L,T,w,h,ground,24,true);Border(16,Tone(ground,-8));
                return true;
            case "Trial Register":
                Boards(L,T,w,h,ground=dawn?0x7a6c60:0x51494c);
                return true;
            case "Adaptation":
                Slabs(L,T,w,h,ground,20);
                Mended();
                return true;
            case "Grand Cathedral":
                Slabs(L,T,w,h,ground,20);
                CarpetBands();
                return true;
            case "Empty Throne":
                // Colder than the rooms around it. Nobody has lit a fire here since he left.
                // The marks of the Castellan's weapons need a deep floor, by night and by day.
                Slabs(L,T,w,h,ground=dawn?0x67596a:0x4a4153,28,true);Border(18,Tone(ground,-8));
                return true;
        }
        return false;
    }
    /// <summary>What people did here for years.</summary>
    void Used(Visit.Hall h)
    {
        switch(h.Name){
            case "Precision":
                // Lines to shoot from. The farther ones are worn by better archers.
                foreach(int y in new[]{47,178,228,262})RangeLine(y);
                foreach(var (x,n) in new[]{(12,9),(64,5),(116,12),(168,4),(312,8),(364,11),(416,5),(468,7)})
                    for(int i=0;i<n;i++)Nick(x+R(30)-15,T+5+R(26));
                break;
            case "Defense":
                // They stood here behind their shields, and gave way one foot at a time.
                for(int k=0;k<5;k++)HalfScrape(240,196,128+k*11,42+k*7,k);
                foreach(var (x,y) in new[]{(150,232),(186,246),(290,248),(330,234),(240,252)})Heel(x,y);
                break;
            case "Mobility":
                Track(9,.10,24,34,120,176,240,206,372,186,470,250);
                Track(9,.10,456,34,352,176,240,206,112,186,10,250);
                Steps(30,42,226,200);Steps(452,42,254,200);Steps(252,214,452,240);Steps(228,214,28,240);
                break;
            case "Endurance":
                // Round and round, for a whole day.
                Lap(240,150,206,106);
                break;
            case "Prison":
                Track(9,.10,41,36,139,38,240,42,341,38,439,36);
                Damp(66,192,58,30,.24);Damp(414,192,58,30,.24);
                foreach(var (x,y) in new[]{(118,60),(364,230),(230,250),(20,140)})Damp(x,y,20,9,.18);
                Dragged(139,42,78,172);Dragged(341,42,402,172);
                break;
            case "Forbidden Archives":
                Track(8,.10,-4,34,90,36,200,34,280,34,380,36,484,34);
                Track(7,.08,-12,146,40,146,72,120,74,40);Track(7,.08,492,146,440,146,408,120,406,40);
                break;
            case "Hall of Records":
                Track(8,.10,-4,34,90,36,186,34);Track(8,.10,294,34,380,36,484,34);
                Track(6,.07,48,36,38,120,60,220);
                break;
            case "Knight's Chapel":
                // One night on both knees, below the helm.
                foreach(int x in new[]{12,64,116,168,312,416,468})Knees(x,T+15);
                break;
            case "Hall of Heroes":
                foreach(int x in new[]{12,168,312,468})Label(x,T+9);
                break;
            case "Cathedral Gates":
                // Everybody came in here, and turned to one of the two aisles.
                Track(10,.07,196,250,120,232,40,226,22,120,26,46);Track(10,.07,284,250,360,232,440,226,458,120,454,46);
                break;
        }
    }
    /// <summary>The slabs of the floor, as they were laid.</summary>
    readonly List<(int X,int Y,int W,int H)> laid=new();
    /// <summary>A path along a line of points. A slab is worn as a whole, so the path ends at the joints.</summary>
    void Track(int half,double amount,params int[] p)
    {
        for(int i=0;i+3<p.Length;i+=2){
            int px=p[i],py=p[i+1];
            float u=p[i+2]-px,v=p[i+3]-py,size=u*u+v*v;
            Rub(Math.Min(px,p[i+2])-half,Math.Min(py,p[i+3])-half,Math.Max(px,p[i+2])+half,Math.Max(py,p[i+3])+half,amount,(x,y)=>{
                float t=Math.Clamp(((x-px)*u+(y-py)*v)/size,0,1),a=x-px-u*t,b=(y-py-v*t)*1.35f;
                return a*a+b*b<half*half;
            });
        }
        worn.Clear();
        // Heels have scraped it here and there, always the way people went.
        var own=new Random(p[0]*31+p[1]*7+p.Length);
        for(int k=0;k<9;k++){
            int i=own.Next(p.Length/2-1)*2;
            double t=own.NextDouble(),u=p[i+2]-p[i],v=p[i+3]-p[i+1],far=Math.Sqrt(u*u+v*v),off=own.Next(half*2)-half;
            Scuff((int)(p[i]+u*t-v/far*off),(int)(p[i+1]+v*t+u/far*off),u/far,v/far,3+own.Next(3));
        }
    }
    readonly HashSet<int> worn=new();
    /// <summary>Each slab with enough of the path on it gets one paler tone, once. Joints and cracks stay dark.</summary>
    void Rub(int left,int top,int right,int bottom,double amount,Func<int,int,bool> trodden)
    {
        var pale=Hue(0xd8c8b4);
        float dull=Hue(ground).G*.88f;
        for(int k=0;k<laid.Count;k++){
            var (x,y,w,h)=laid[k];
            if(x>right || y>bottom || x+w<left || y+h<top || worn.Contains(k))continue;
            int hit=0,all=0;
            for(int j=y+2;j<y+h;j+=4)for(int i=x+2;i<x+w;i+=4){all++;if(trodden(i,j))hit++;}
            if(hit*100<all*36)continue;
            worn.Add(k);
            // At night only a trace of it is left.
            float ink=(float)(hit*100<all*62?amount*.6:amount)*(dawn?1.25f:.8f);
            for(int j=y;j<y+h;j++)for(int i=x;i<x+w;i++)
                if(!(aisle && i is >188 and <294) && c.GetPixel(i,j).G>dull)c.Tint(i,j,pale,ink);
        }
    }
    /// <summary>A carpet covers the middle of the floor.</summary>
    bool aisle;
    void Scuff(int x,int y,double a,double b,int n)
    {
        if(x<L+12 || x>Rt-12 || y<T+6 || y>B-8 || aisle && x is >184 and <296)return;
        for(int i=0;i<n;i++){
            int u=x+(int)Math.Round(a*i),v=y+(int)Math.Round(b*i);
            Rect(u,v,1,1,Tone(ground,-25));Rect(u,v+1,1,1,Tone(ground,17));
        }
    }
    void Lap(int x,int y,int rx,int ry)
    {
        Rub(L,T,Rt,B,.12,(i,j)=>{
            double u=(i-x)/(double)rx,v=(j-y)/(double)ry;
            return Math.Abs(Math.Sqrt(u*u+v*v)-1)<.10;
        });
        worn.Clear();
        for(int k=0;k<22;k++){
            double a=k*Math.Tau/22+R(20)/100.0,far=1+(R(17)-8)/100.0,u=-rx*Math.Sin(a),v=ry*Math.Cos(a),size=Math.Sqrt(u*u+v*v);
            Scuff(x+(int)(rx*far*Math.Cos(a)),y+(int)(ry*far*Math.Sin(a)),u/size,v/size,3+R(3));
        }
    }
    /// <summary>Single prints along a line, left and right in turn.</summary>
    void Steps(int x,int y,int u,int v)
    {
        double far=Math.Sqrt((u-x)*(u-x)+(v-y)*(v-y)),a=(u-x)/far,b=(v-y)/far;
        for(int k=0;k*17<far;k++){
            int side=k%2==0?4:-4,px=(int)(x+a*k*17-b*side),py=(int)(y+b*k*17+a*side*.7);
            if(R(5)==0)continue;
            Rect(px-1,py-1,4,2,Tone(ground,-15));Rect(px,py-2,2,4,Tone(ground,-15));Rect(px-1,py+1,4,1,Tone(ground,11));
        }
    }
    void RangeLine(int y)
    {
        for(int x=4;x<476;){
            int n=Math.Min(24+R(46),476-x);
            if(R(6)>0){Rect(x,y,n-2,1,Tone(ground,-20));Rect(x,y+1,n-2,1,Tone(ground,11));}
            x+=n;
        }
        for(int x=20;x<470;x+=50){Rect(x,y-3,1,3,Tone(ground,-20));Rect(x+1,y-3,1,3,Tone(ground,9));}
    }
    void Nick(int x,int y)
    {
        Rect(x,y,2,1,Tone(ground,-32));Rect(x+1,y+1,1,2,Tone(ground,-24));Rect(x+2,y,1,1,Tone(ground,18));
    }
    void HalfScrape(int x,int y,int rx,int ry,int k)
    {
        for(int i=0;i<rx*3;i++){
            double a=.16+(Math.PI-.32)*i/(rx*3);
            // Broken where they lifted a foot
            if(Cloud((int)(a*160)+k*50,k*70,12)>.62)continue;
            int u=x+(int)(rx*Math.Cos(a)),v=y+(int)(ry*Math.Sin(a));
            if(v>B-6)continue;
            Rect(u,v,1,1,Tone(ground,-17));Rect(u,v+1,1,1,Tone(ground,11));
        }
    }
    void Heel(int x,int y)
    {
        foreach(int d in new[]{-8,7}){Rect(x+d,y+(d>0?2:0),6,2,Tone(ground,-24));Rect(x+d+1,y+(d>0?2:0)+2,6,1,Tone(ground,13));Rect(x+d+2,y+(d>0?2:0)-3,1,3,Tone(ground,-13));Rect(x+d+4,y+(d>0?2:0)-4,1,4,Tone(ground,-13));}
    }
    void Knees(int x,int y)
    {
        Worn(x,y+4,17,8,.09);
        foreach(int d in new[]{-5,5}){Disc(x+d,y+2,3,2,Tone(ground,17));Rect(x+d-2,y,5,1,Tone(ground,-13));Rect(x+d-1,y+4,3,1,Tone(ground,25));}
    }
    /// <summary>A name stone in front of a figure. The name is gone.</summary>
    void Label(int x,int y)
    {
        Rect(x-15,y-1,31,13,Tone(ground,-28));Rect(x-14,y,29,11,Tone(ground,5));Rect(x-14,y,29,1,Tone(ground,18));Rect(x-14,y+10,29,1,Tone(ground,-10));
        for(int i=-10;i<9;i+=5)if(i!=0)Rect(x+i,y+4+(i&1),2+R(2),1,Tone(ground,-13));
    }
    /// <summary>Two bands of other stone go with the carpet from door to door.</summary>
    void CarpetBands()
    {
        foreach(int side in new[]{-1,1})foreach(var (far,wide,tone) in new[]{(44,14,-11),(58,5,9),(63,12,-7)}){
            int x=side<0?240-far-wide:240+far;
            for(int y=T;y<B;){
                int n=Math.Min(wide<8?31:wide==14?22:27,B-y),f=Tone(ground,tone+Patch(x*3,y,40,3));
                Rect(x,y,wide,n,Tone(ground,-24));Rect(x,y,wide-1,n-1,f);Rect(x,y,wide-1,1,Tone(f,8));Rect(x,y,1,n-1,Tone(f,5));
                if(wide==14)for(int k=-3;k<=3;k++)Rect(x+6-(3-Math.Abs(k)),y+n/2+k,2*(3-Math.Abs(k))+1,1,Tone(f,k<0?-9:-13));
                y+=n;
            }
        }
        // The same two stones cross the aisles, so that the nave has a measure.
        foreach(int y in new[]{T+72,T+158,T+244})foreach(var (x,right) in new[]{(L,165),(315,Rt)})
            for(int i=x;i<right;i+=26){
                int n=Math.Min(26,right-i),f=Tone(ground,-10+Patch(i,y,40,3));
                Rect(i,y,n,11,Tone(ground,-24));Rect(i,y,n-1,10,f);Rect(i,y,n-1,1,Tone(f,8));
            }
    }
    void Boards(int x,int y,int w,int h,int color)
    {
        Rect(x,y,w,h,Tone(color,-22));
        for(int j=y;j<y+h;j+=9)for(int i=x-R(70);i<x+w;){
            int span=56+R(52),a=Math.Max(x,i),n=Math.Min(i+span,x+w)-a-1,b=Math.Min(8,y+h-j),f=Tone(color,Patch(i,j,56,4)+R(3)*3-3);
            if(n>4){
                Rect(a,j,n,b,f);Rect(a,j,n,1,Tone(f,8));
                if(n>26)for(int k=0;k<2;k++)Rect(a+4+R(n-22),j+3+k*2,10+R(8),1,Tone(f,-8));
                Rect(a+1,j+2,1,1,Tone(f,-26));Rect(a+n-2,j+5,1,1,Tone(f,-26));
            }
            i+=span;
        }
    }
    /// <summary>Broken places were filled with whatever stone was there.</summary>
    void Mended()
    {
        foreach(var (x,y,w,h,kind) in new[]{(6,40,56,40,0),(92,178,70,50,1),(396,176,64,60,2),(334,30,60,30,1),(18,214,48,40,2),(214,30,54,28,0),(300,238,58,28,0)}){
            int f=Tone(ground,kind==0?-4:kind==1?8:3);
            // A crooked joint of old mortar around the patch
            for(int j=-1;j<=h;j++)Rect(x-1-(j/7&1),y+j,w+2+(j/9&1),1,Tone(ground,-27));
            if(kind==0)Cobbles(x,y,w,h,f);
            else if(kind==1)Tiles(x,y,w,h,12,f);
            else for(int j=0;j<h;j+=8)for(int i=-(j/8%2)*8;i<w;i+=16){int a=Math.Max(0,i),n=Math.Min(i+15,w)-a;if(n>1){int g=Tone(f,Patch(x+i,y+j,30,3)+R(3)*3-3);Rect(x+a,y+j,n,Math.Min(7,h-j),g);Rect(x+a,y+j,n,1,Tone(g,8));}}
        }
    }

    // ---- The back walls of the trials ----
    void Butt(int x,int size,int arrows)
    {
        // Straw boss on two pegs, with a painted cloth
        int r=size==0?12:size==1?16:20,y=-17;
        Disc(x+3,y+4,r,r,Tone(face,-40));
        Disc(x,y,r,r,Ink);Disc(x,y,r-1,r-1,0x8f7148);Disc(x-1,y-1,r-2,r-2,0xcdb890);Disc(x+1,y+1,r-3,r-3,0xb89f76);
        Disc(x,y,r*7/10,r*7/10,0x8a343a);Disc(x-1,y-1,r*7/10-1,r*7/10-1,0xa8423f);
        Disc(x,y,r*45/100,r*45/100,0xdccba4);Disc(x,y,Math.Max(2,r/5),Math.Max(2,r/5),0xa8423f);
        for(int i=0;i<r/3;i++){double a=R(628)/100.0;int u=x+(int)((r-2)*Math.Cos(a)),v=y+(int)((r-2)*Math.Sin(a));Rect(u,v,2,1,0x6d5438);}
        for(int k=0;k<4+size*2;k++)Rect(x+R(r)-r/2,y+R(r)-r/2,1,1,Ink);
        for(int k=0;k<arrows;k++){
            int u=x+new[]{-2,7,-8,1,9}[k]*r/18,v=y+new[]{-1,-6,-5,-10,3}[k]*r/18,lean=k%2==0?1:-1;
            // It comes from below, out of the hall, so the feathers hang low.
            Rect(u-1,v-1,3,2,Ink);
            for(int j=0;j<9;j++)Rect(u+lean*j/4,v+j,1,1,j<2?0x8f7f68:0xf0e4c4);
            for(int j=0;j<9;j++)Rect(u+1+lean*j/4,v+j,1,1,0x4a3230);
            int a=u+lean*2,hue=k%2==0?0xf0ebe0:0xc0605c;
            Rect(a-2,v+8,5,4,Ink);Rect(a-1,v+8,1,3,hue);Rect(a+1,v+8,1,3,Tone(hue,-34));
        }
    }
    /// <summary>A pale round on the wall, where something hung for a long time, and its nail.</summary>
    void Gap(int x,int r)
    {
        Disc(x,-17,r,r,Tone(face,-9));Disc(x,-17,r-1,r-1,Tone(face,11));
        Rect(x-1,-18-r/2,3,3,Ink);Rect(x-1,-18-r/2,2,2,Brass);
    }
    void DentedShield(int x,int hue)
    {
        Shield(x,-17,17,hue);
        // Three blows from the same side, and a piece out of the rim
        foreach(var (a,b,n) in new[]{(3,-10,7),(-10,2,8),(3,5,7)}){Line(x+a,-17+b,x+a+n,-17+b+3,Tone(hue,-52));Line(x+a,-16+b,x+a+n,-16+b+3,0xd8d0d4);}
        for(int k=0;k<6;k++)Rect(x+12-k/2,-32+k,8,1,Tone(face,k<5?-6:-40));
        Line(x+9,-32,x+13,-26,Ink);
        Disc(x-7,-9,3,3,Tone(hue,-28));Disc(x-6,-8,2,2,Tone(hue,20));
    }
    /// <summary>Stones to step up on, in three heights. Feet have hollowed the lower ones.</summary>
    void StepBlock(int x,int steps)
    {
        int rise=9,wide=32;
        Shade(x+10,-6*steps,10,8*steps,.3);
        for(int j=0;j<steps;j++){
            int w=wide-j*7,y=3-(j+1)*rise;
            Rect(x-w/2-1,y-1,w+2,rise+1,Ink);Rect(x-w/2,y,w,3,Tone(Stone,24+j*4));Rect(x-w/2,y,w,1,Tone(Stone,52));Rect(x-w/2,y+3,w,rise-3,Tone(Stone,-8-j%2*6));Rect(x-w/2,y+3,2,rise-3,Tone(Stone,14));Rect(x+w/2-3,y+3,3,rise-3,Tone(Stone,-34));
            if(j<steps-1)Rect(x-6,y+1,11,1,Tone(Stone,4));
            for(int i=8+R(5);i<w-4;i+=11)Rect(x-w/2+i,y+4,1,rise-4,Tone(Stone,-34));
        }
        // A rope hangs beside the tallest, for the last pull up.
        if(steps==4){Rect(x+15,-40,3,40,Ink);for(int j=0;j<39;j++)Rect(x+15+(j&1),-39+j,2,1,j%3==0?0xc8ac7c:0x927650);foreach(int j in new[]{-26,-12}){Disc(x+16,j,2,2,Ink);Disc(x+16,j,1,1,0xc8ac7c);}}
    }
    /// <summary>A rail with four torn threads. Somebody took this one with him.</summary>
    void BareRail(int x,int half)
    {
        Rect(x-half-4,-36,half*2+9,3,Tone(Brass,-40));Rect(x-half-4,-36,half*2+9,1,Tone(Brass,20));
        for(int j=0;j<37;j++)Rect(x-half,-33+j,2*half+1,1,Tone(face,(j%11==10?-12:9)));
        foreach(var (i,n) in new[]{(-9,5),(-4,2),(3,7),(8,3)})Rect(x+i,-33,1,n,0x4d6088);
    }
}
